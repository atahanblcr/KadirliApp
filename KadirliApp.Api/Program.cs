using KadirliApp.Application;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Api.Filters;
using KadirliApp.Api.Middleware;
using KadirliApp.Api.Services;
using KadirliApp.Infrastructure;
using KadirliApp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Hangfire;
using KadirliApp.Infrastructure.Health;
using KadirliApp.Infrastructure.Http;
using KadirliApp.Infrastructure.Jobs;
using Microsoft.Extensions.FileProviders;
using Serilog;
var builder = WebApplication.CreateBuilder(args);

// Faz 9.3: Yapılandırılmış loglama — sink'ler (Console, dosya-JSON, Seq) appsettings "Serilog" bölümünden okunur
builder.Host.UseSerilog((ctx, services, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

// Web ve Api aynı uploads klasörünü paylaşır (../uploads); config'e mutlak yol yazılır
var uploadsDir = Path.GetFullPath(Path.Combine(
    builder.Environment.ContentRootPath,
    builder.Configuration["FileStorage:UploadDirectory"] ?? "wwwroot/uploads"));
Directory.CreateDirectory(uploadsDir);
builder.Configuration["FileStorage:UploadDirectory"] = uploadsDir;

// Faz 12.2 — panel süper admin parolası: secrets/ altında, git'e GİRMEYEN dosyadan.
// 🔑 "Her oturumda parola ne?" sorusunu kapatır: kaynaktaki sabit 11.18'de değiştirildiği
// an yalan söylemeye başlamıştı ve doğrusu hiçbir yere yazılamıyordu (depo herkese açık).
// optional: true — dosya yoksa hiçbir şey değişmez, davranış 12.2 öncesiyle aynı kalır.
builder.Configuration.AddJsonFile(
    Path.Combine(builder.Environment.ContentRootPath, "..", "secrets", "panel-admin.json"),
    optional: true, reloadOnChange: false);

builder.Services.AddApplication();
// 🔴 Arka plan işlerinin TEK sahibi API'dir (ProductionReadinessGuard'ın denetlediği süreç).
builder.Services.AddInfrastructure(builder.Configuration, runsBackgroundJobs: true);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<KadirliApp.Application.Common.Auditing.IAuditContext, HttpAuditContext>();
// Flutter kontratı: tüm yanıtlar {success, data, meta} zarfıyla döner
builder.Services.AddControllers(o =>
{
    o.Filters.Add<ApiResponseWrapperFilter>();
    // Faz 10.13: `[controller]` token'lı route'ları kebab-case yap (public path tutarlılığı — Flutter kontratı)
    o.Conventions.Add(new Microsoft.AspNetCore.Mvc.ApplicationModels.RouteTokenTransformerConvention(new KadirliApp.Api.SlugifyParameterTransformer()));
});

var jwtConfig = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtConfig["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtConfig["Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            // Secret yoksa tahmin edilebilir fallback'le AYAKTA KALMAK yerine startup'ta patla (Faz 10.2)
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig["AccessSecret"]
                ?? throw new InvalidOperationException("Jwt:AccessSecret yapılandırılmamış"))),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("AdminPanel", p => p.RequireRole("admin", "super_admin", "moderator"));
    o.AddPolicy("SuperAdmin", p => p.RequireRole("super_admin"));
});

// [RequirePermission(module, action)] — dinamik "perm:*" policy'leri (masterclass 12.5)
builder.Services.AddSingleton<Microsoft.AspNetCore.Authorization.IAuthorizationPolicyProvider, KadirliApp.Api.Authorization.PermissionPolicyProvider>();
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, KadirliApp.Api.Authorization.PermissionHandler>();

builder.Services.AddEndpointsApiExplorer();
// Faz 10.13: Swagger'a JWT Bearer tanımı — Authorize butonu + openapi.json'da güvenlik şeması.
// (Microsoft.OpenApi 2.x: tipler artık `Microsoft.OpenApi` namespace'inde, eski `.Models` düzleştirildi.)
builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "JWT access token — sadece token'ı yapıştırın ('Bearer' öneki otomatik)."
    });
});

// Faz 10.13: CORS. Mobil native istemci CORS KULLANMAZ; bu policy yalnız Flutter WEB / tarayıcı-tabanlı
// istemciler içindir. Origin listesi Cors:Origins'ten okunur (boşsa hiçbir origin'e izin verilmez = etkisiz).
var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(o => o.AddPolicy("Default", p =>
{
    if (corsOrigins.Length > 0)
        p.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod();
}));

// Faz 9.2: .NET 8 yerleşik rate limiting — Brute-Force/DDoS koruması. Limitler appsettings
// "RateLimiting" bölümünden. IP bazlı fixed-window; reverse proxy arkasında çalıştırılacaksa
// RemoteIpAddress'in gerçek istemci IP'si olması için ForwardedHeaders middleware'i eklenmelidir.
var rateLimitCfg = builder.Configuration.GetSection("RateLimiting");
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.OnRejected = async (context, ct) =>
    {
        var http = context.HttpContext;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            http.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

        // Flutter kontratı: hata zarfı {success:false, error:{code,message}, meta} (ExceptionMiddleware ile aynı şema)
        http.Response.ContentType = "application/json";
        await http.Response.WriteAsJsonAsync(new
        {
            success = false,
            error = new { code = "RATE_LIMITED", message = "Çok fazla istek. Lütfen daha sonra tekrar deneyin." },
            meta = new
            {
                timestamp = DateTime.UtcNow.ToString("o"),
                path = http.Request.Path.Value,
                traceId = System.Diagnostics.Activity.Current?.Id ?? http.TraceIdentifier
            }
        }, ct);
    };

    // Genel taban limit: IP başına tüm uçlar (statik /uploads dosyaları middleware sırası gereği hariç)
    var globalPermit = rateLimitCfg.GetValue("Global:PermitLimit", 300);
    var globalWindow = rateLimitCfg.GetValue("Global:WindowSeconds", 60);
    o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = globalPermit,
                Window = TimeSpan.FromSeconds(globalWindow),
                QueueLimit = 0
            }));

    // IP başına sabit pencere — auth ailesinin üç politikası aynı biçimi paylaşır.
    void AddIpPolicy(string name, string section, int defaultPermit, int defaultWindow)
    {
        var permit = rateLimitCfg.GetValue($"{section}:PermitLimit", defaultPermit);
        var window = rateLimitCfg.GetValue($"{section}:WindowSeconds", defaultWindow);
        o.AddPolicy(name, ctx =>
            RateLimitPartition.GetFixedWindowLimiter(
                ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permit,
                    Window = TimeSpan.FromSeconds(window),
                    QueueLimit = 0
                }));
    }

    // 🔴 Play 🚀 0 / Y12 (1 Ara 2026) — auth uçları ÜÇ ayrı kovada. Eskiden tek "auth" kovası (5/dk/IP)
    // sınıf düzeyindeydi ve refresh/logout/register/social da ona düşüyordu: aynı Wi-Fi'daki (ya da
    // operatör CGNAT'ı arkasındaki) birkaç testçi aynı dakikada kayıt olunca 429 alıyordu — tam ilk
    // izlenim anında; refresh de aynı kovayı tükettiği için oturum yenilemesi de düşüyordu.
    //  • "auth"         — kimlik DENEMESİ (login, verify-otp): brute-force yüzeyi, sıkı kalır.
    //  • "auth-signup"  — social + register: Google jetonu zaten imzalı ve sunucuda doğrulanıyor.
    //  • "auth-session" — refresh + logout: elinde geçerli refresh jetonu olanın işi; sık ve meşru.
    AddIpPolicy("auth", "Auth", 5, 60);
    AddIpPolicy("auth-signup", "AuthSignup", 30, 60);
    AddIpPolicy("auth-session", "AuthSession", 60, 60);

    // Faz 10.7: anonim/kullanıcı yazma uçları için hedefli limit ([EnableRateLimiting("public-write")]) —
    // complaints/ads POST'ları (vatandaşın deaths POST'u Y21'de kalktı), track-phone/whatsapp ve files upload. Global 300/dk tek başına
    // pending kuyruğu doldurmayı / sayaç şişirmeyi engellemiyordu.
    var publicWritePermit = rateLimitCfg.GetValue("PublicWrite:PermitLimit", 15);
    var publicWriteWindow = rateLimitCfg.GetValue("PublicWrite:WindowSeconds", 60);
    o.AddPolicy("public-write", ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = publicWritePermit,
                Window = TimeSpan.FromSeconds(publicWriteWindow),
                QueueLimit = 0
            }));
});

var app = builder.Build();

// 🔴 Faz 12.2 — ForwardedHeaders EN BAŞTA. IP'ye bakan her şey (hız sınırı, giriş denemesi
// kaydı, hata kaydı, Hangfire pano filtresi) bundan SONRA gelir; sonraya konursa ara katman
// çalışır ama kimse değişmiş IP'yi görmez — tamamen sessiz bir arıza.
// 12.2 öncesinde burada yalnız bir yorum satırı vardı ve proxy arkasında R2 herkeste yanıp
// R3 hiç yanmadığı için bu alt-fazın ürettiği veri gürültüden ibaret kalırdı.
app.UseConfiguredForwardedHeaders(
    app.Configuration,
    app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("ForwardedHeaders"));

// Her isteği tek satır yapılandırılmış olayla loglar (method, path, status, süre).
// ⚠️ ExceptionMiddleware'DEN ÖNCE (yani DIŞTA) olmalı: aksi halde iş kuralı
// hataları (AppException → 400 INVALID_OTP/VALIDATION_ERROR gibi) Serilog'a
// yakalanmamış istisna gibi görünür ve Seq'e "500 ERR" olarak düşer —
// istemciye doğru 400 gitse bile loglar yanıltıcı olur (30 Tem 2026'da mobil
// canlı testinde yakalandı). Gerçek 500'lerin istisna ayrıntısı yine
// ExceptionMiddleware'in kendi LogError'ından geliyor.
app.UseSerilogRequestLogging();

// Hataları {success:false, error:{code,message}, meta} kontratına çevirir
// Faz 12.24d/B5: güvenlik başlıkları — hata yanıtları da dahil her yanıtta (ExceptionMiddleware'den ÖNCE).
app.UseMiddleware<KadirliApp.Api.Middleware.SecurityHeadersMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

// Faz 11.16 — yayın yapılandırması kapısı. Production'da güvensiz ayar varsa
// uygulama BURADA durur (bkz. ProductionReadinessGuard). Veritabanına
// dokunmadan önce koşuyor: yanlış yapılandırılmış bir sistem seed bile etmemeli.
ProductionReadinessGuard.Validate(
    app.Configuration,
    app.Environment,
    app.Services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(ProductionReadinessGuard)));

// Migration + idempotent başlangıç verisi (super_admin ve lookup tabloları)
await DbSeeder.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

// Mobil istemci yüklenen görselleri /uploads/... yolundan çeker
app.UseStaticFiles(KadirliApp.Infrastructure.Files.UploadsStaticFiles.Options(uploadsDir)); // 12.24a: yalnız görsel + nosniff + sandbox

// Faz 9.2: statik dosyalardan SONRA — /uploads görselleri limite dahil edilmez
app.UseRateLimiter();

// Faz 10.13: CORS auth'tan önce (config'te origin yoksa etkisiz)
app.UseCors("Default");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// 12.24e: `dotnet new` iskelesinden kalan `MapGet("/", () => "Hello KadirliApp .NET 8 API!")` silindi —
// kimliksiz 200 + İngilizce + çatı sürümünü ilan ediyordu. Mobil kontrat /v1/* altında; dışındaki her uç
// sayılı (EndpointAuthorizationSweepTests.EndpointsOutsideV1_AreExactlyTheDeliberateOnes).

// Faz 9.3: /health (detay), /health/live, /health/ready
app.MapInfrastructureHealthEndpoints();

// Faz 10.14/(2): dashboard artık korumalı — Hangfire'ın "yalnız yerel istek" varsayılanı
// reverse-proxy arkasında çöker (her istek localhost'tan gelir). Ayrıntı ve yapılandırma:
// HangfireDashboardAuthorizationFilter.
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireDashboardAuthorizationFilter(app.Configuration) }
});
app.Services.UseInfrastructureJobs();

app.Run();

public partial class Program { }
