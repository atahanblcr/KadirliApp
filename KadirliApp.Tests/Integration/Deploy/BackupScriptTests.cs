using DotNet.Testcontainers.Configurations;
using FluentAssertions;
using Testcontainers.PostgreSql;
using Xunit;

namespace KadirliApp.Tests.Integration.Deploy;

/// <summary>
/// Play Gün 4 (3 Ara 2026) — üretim yedeğinin (<c>deploy/backup/</c>) DAVRANIŞI.
/// </summary>
/// <remarks>
/// <para>
/// Betikler, üretimdekiyle <b>aynı imajda</b> (<c>postgres:15</c> — bkz.
/// <c>ProductionStackTests.Backup_UsesTheSamePostgresImage_AsTheDatabase</c>) ve gerçek bir
/// Postgres'e karşı koşar. Kaynak taraması yetmezdi: bu dosyanın kilitlediği en değerli
/// iddia bir <b>kabuk anlamı</b> (<c>set -e</c>) ve onu metinden okumak mümkün değil.
/// </para>
/// <para>
/// 🐛 <b>Ölçülen hata (yazım sırasında yakalandı):</b> ilk taslak koşuyu <c>if run_once</c>
/// biçiminde çağırıyordu. Bash, <c>if</c> bağlamında çağrılan fonksiyonun içinde
/// <c>set -e</c>'yi <b>devre dışı bırakır</b> → görsel dizini yokken <c>tar</c> düştü, betik
/// devam etti, boş bir arşivi <i>yedek adıyla</i> bıraktı ve <c>last-success</c> yazıp
/// <b>0</b> ile çıktı. <see cref="AFailingStep_AfterASuccessfulDump_IsStillAFailure"/> o
/// vakayı kurar: pg_dump sağlam, yalnız ikinci adım düşüyor — yani başarısızlığı ilk adımın
/// tesadüfen yakaladığı bir vaka DEĞİL (§7 madde 70'in dersi).
/// </para>
/// </remarks>
public class BackupScriptTests : IAsyncLifetime
{
    private const string Db = "kadirliapp";
    private readonly PostgreSqlContainer _pg;

    public BackupScriptTests()
    {
        _pg = new PostgreSqlBuilder()
            .WithImage("postgres:15")
            .WithDatabase(Db)
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithBindMount(Path.Combine(FindRoot(), "deploy", "backup"), "/opt/backup", AccessMode.ReadOnly)
            .Build();
    }

    private static string FindRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(dir, "KadirliApp.sln"))) dir = Directory.GetParent(dir)!.FullName;
        return dir;
    }

    public async Task InitializeAsync()
    {
        await _pg.StartAsync();
        // KadirliApp şemasının kimliği (restore.sh'in baktığı üç tablo) + bir rıza satırı + iki görsel.
        // ⚠️ `set -e` şart: yoksa bash'in çıkış kodu SON komutunkidir ve düşen bir psql, başarılı bir
        // `echo`nun arkasında kaybolur — bu dosyanın kilitlediği hatanın test tarafındaki aynası.
        await Sh($"""
            set -e
            psql -U postgres -d {Db} -v ON_ERROR_STOP=1 <<'SQL'
              CREATE TABLE "__EFMigrationsHistory" ("MigrationId" text PRIMARY KEY, "ProductVersion" text);
              INSERT INTO "__EFMigrationsHistory" VALUES ('20260101_Init', '8.0.0');
              CREATE TABLE users (id int PRIMARY KEY, username text);
              INSERT INTO users VALUES (1, 'vatandas');
              CREATE TABLE user_consents (id int PRIMARY KEY, user_id int, granted bool);
              INSERT INTO user_consents VALUES (1, 1, true);
            SQL
            mkdir -p /data/uploads /backups && echo a > /data/uploads/a.jpg && echo b > /data/uploads/b.png
            """, expectSuccess: true);
    }

    public Task DisposeAsync() => _pg.DisposeAsync().AsTask();

    private async Task<(long Exit, string Out)> Sh(string script, bool expectSuccess = false)
    {
        var r = await _pg.ExecAsync(new[] { "bash", "-c", script });
        if (expectSuccess) r.ExitCode.Should().Be(0, r.Stdout + r.Stderr);
        return (r.ExitCode ?? -1, r.Stdout + r.Stderr);
    }

    private static string Env(string db = Db, string uploads = "/data/uploads", int keep = 14) =>
        $"PGHOST=localhost PGUSER=postgres PGPASSWORD=postgres PGDATABASE={db} UPLOADS_SRC={uploads} BACKUP_KEEP={keep}";

    private Task<(long Exit, string Out)> Backup(string env) => Sh($"{env} bash /opt/backup/backup.sh once");
    private async Task<long> Health() => (await Sh("bash /opt/backup/healthcheck.sh")).Exit;
    private async Task<string[]> Dumps() =>
        (await Sh("ls -1 /backups/db/*.dump 2>/dev/null || true")).Out.Split('\n', StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public async Task AGoodRun_LeavesAVerifiedDump_AnArchive_AndAHealthyState()
    {
        (await Health()).Should().NotBe(0, "hiç yedek yokken sağlık 'iyi' dememeli");

        var (exit, output) = await Backup(Env());

        exit.Should().Be(0, output);
        output.Should().Contain("doğrulandı: yedek geri yüklenebilir", "her yedek geri yüklenerek SINANIR");
        (await Dumps()).Should().ContainSingle();
        (await Sh("cat /backups/db/*.manifest")).Out.Should().Contain("user_consents=1").And.Contain("upload_files=2");
        (await Health()).Should().Be(0);
        (await Sh("psql -U postgres -tAc \"SELECT count(*) FROM pg_database WHERE datname LIKE '%restore_check'\"")).Out.Trim()
            .Should().Be("0", "karalama veritabanı doğrulamadan sonra silinmeli");
    }

    [Fact]
    public async Task AFailingStep_AfterASuccessfulDump_IsStillAFailure()
    {
        (await Backup(Env())).Exit.Should().Be(0);

        var (exit, _) = await Backup(Env(uploads: "/yok"));

        exit.Should().NotBe(0, "görsel arşivi alınamadıysa yedek EKSİKTİR — set -e gerçekten uygulanmalı");
        (await Dumps()).Should().ContainSingle("yarım koşu yedek adı taşıyan bir dosya bırakmamalı");
        (await Sh("ls -A /backups/db /backups/uploads | grep -c partial || true")).Out.Trim().Should().Be("0");
        (await Health()).Should().NotBe(0, "başarısızlık sessiz değildir: konteyner unhealthy olur");
    }

    [Fact]
    public async Task ADumpThatIsNotOurSchema_IsRejected_AndDoesNotRotateAwayTheGoodOne()
    {
        (await Backup(Env(keep: 1))).Exit.Should().Be(0);
        var good = await Dumps();

        var (exit, output) = await Backup(Env(db: "postgres", keep: 1));

        exit.Should().NotBe(0);
        output.Should().Contain("bu bir KadirliApp yedeği değil");
        (await Dumps()).Should().BeEquivalentTo(good, "rotasyon eskiyi YALNIZ yeni doğrulandıktan sonra siler");
    }

    [Fact]
    public async Task Rotation_KeepsOnlyTheNewest_AfterASuccessfulRun()
    {
        (await Backup(Env(keep: 1))).Exit.Should().Be(0);
        var first = (await Dumps()).Single();
        await Task.Delay(1100); // zaman damgası saniye çözünürlüklü

        (await Backup(Env(keep: 1))).Exit.Should().Be(0);

        (await Dumps()).Should().ContainSingle().Which.Should().NotBe(first);
    }

    /// <summary>
    /// Felaket günü koşulacak yol. İki yönlü: onaysız ve açık bağlantılıyken REDDEDER;
    /// onaylıyken veriyi geri getirir ve eski veritabanını SİLMEZ.
    /// </summary>
    [Fact]
    public async Task DatabaseRestore_RequiresConfirmation_RefusesLiveConnections_AndKeepsTheOldDatabase()
    {
        (await Backup(Env())).Exit.Should().Be(0);
        var dump = (await Dumps()).Single();
        var restore = $"{Env()} bash /opt/backup/restore.sh database {dump}";

        (await Sh(restore)).Exit.Should().NotBe(0, "onay (veritabanı adı) yazılmadan canlı değiştirilmez");

        await Sh($"psql -U postgres -d {Db} -c 'SELECT pg_sleep(8)' >/dev/null 2>&1 &");
        await Task.Delay(1500);
        var busy = await Sh($"{restore} {Db}");
        busy.Exit.Should().NotBe(0);
        busy.Out.Should().Contain("açık bağlantı");
        await Task.Delay(8000);

        await Sh($"psql -U postgres -d {Db} -c 'DELETE FROM user_consents'", expectSuccess: true);
        var ok = await Sh($"{restore} {Db}");

        ok.Exit.Should().Be(0, ok.Out);
        (await Sh($"psql -U postgres -d {Db} -tAc 'SELECT count(*) FROM user_consents'")).Out.Trim()
            .Should().Be("1", "silinen rıza kanıtı yedekten geri gelmeli");
        (await Sh("psql -U postgres -tAc \"SELECT count(*) FROM pg_database WHERE datname LIKE 'kadirliapp_replaced_%'\"")).Out.Trim()
            .Should().Be("1", "eski veritabanı silinmez, yeniden adlandırılır");
    }
}
