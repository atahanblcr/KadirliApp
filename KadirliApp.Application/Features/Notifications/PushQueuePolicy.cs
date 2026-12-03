using System;
using System.Collections.Generic;
using KadirliApp.Domain.Entities;

namespace KadirliApp.Application.Features.Notifications;

/// <summary>
/// 12.24c — push kuyruğunun <b>tek sahibi</b>: hangi bildirim önce gider, bir koşu ne kadar
/// gönderir ve pano kuyruğun ne zaman boşalacağını nasıl tahmin eder.
/// </summary>
/// <remarks>
/// <para>
/// 🔴 <b>Neden var:</b> 12.24c öncesinde <c>SendPushNotificationsJob</c> koşu başına <b>tek</b>
/// 500'lük parti işliyordu (döngü yoktu, <c>Cron.Minutely</c>) ve sıra <b>global FIFO</b>'ydu.
/// İkisi birleşince 20.000 alıcılı rutin bir duyurudan sonra girilen <b>elektrik kesintisi</b>
/// bildirimi kuyruğun arkasında <b>40 dakika</b> bekliyordu — ve pano yalnız "Kuyrukta" diyordu.
/// </para>
/// <para>
/// 🔑 <b>Öncelik bir kaynak özelliğidir, satır özelliği değil.</b> Kesinti bildirimi 12.3'ten
/// beri bir <i>duyurudur</i> (mobil eski sürümler de alsın diye); onu duyurudan ayıran tek
/// şey kampanyanın kaynağıdır (<see cref="PushCampaignSources.PowerOutage"/>). Bu yüzden
/// öncelik ayrı bir kolonda tutulmaz — tutulsaydı kampanya kaynağıyla <b>ayrışabilirdi</b>
/// (yazan unutur, kolon "normal" kalır, kesinti yine arkaya düşer, hiçbir şey hata vermez).
/// </para>
/// <para>
/// 🔑 <b>Öncelik koşunun içinde de geçerlidir:</b> iş her partiyi <b>yeniden sorgular</b>; yani
/// 20.000'lik bir duyurunun ortasında yazılan kesinti bir sonraki partide (saniyeler içinde)
/// gider, koşunun bitmesini beklemez.
/// </para>
/// </remarks>
public sealed record PushQueuePolicy(int BatchSize, int MaxBatchesPerRun, TimeSpan RunTimeBudget)
{
    /// <summary>
    /// Üretim değerleri.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    ///   <item><b>500</b> — FCM <c>SendEachAsync</c>'in tek çağrı tavanı (değiştirilemez).</item>
    ///   <item><b>40 parti = dakikada en fazla 20.000</b> — FCM HTTP v1'in proje kotası dakikada
    ///         600.000 mesajdır; tavan kotaya değil <b>veritabanına</b> göre seçildi: her parti
    ///         500 satırlık tek bir <c>UPDATE</c> işlemidir. Şehrin tamamı (~20.000) tek koşuda biter.</item>
    ///   <item><b>45 sn bütçe</b> — iş her dakika tetiklenir; bütçe koşunun bir sonraki tetiklemeden
    ///         <b>önce</b> bitmesini sağlar. Aşılsaydı <c>DisableConcurrentExecution</c> sonraki
    ///         koşuyu bekletir ve zaman aşımında Hangfire onu <b>hata</b> sayardı.</item>
    /// </list>
    /// </remarks>
    public static PushQueuePolicy Default { get; } = new(500, 40, TimeSpan.FromSeconds(45));

    /// <summary>
    /// Sıranın önüne geçen kaynaklar. Bugün yalnız elektrik kesintisi: acil ve <b>zamana bağlı</b>
    /// (kesinti başladıktan sonra gelen uyarı işe yaramaz).
    /// </summary>
    /// <remarks>
    /// ⚠️ Kümeyi genişletmek bedava görünür ama değildir: her şey acil olursa hiçbir şey acil
    /// değildir. Manuel gönderim bilerek <b>burada değil</b> — yönetici her elle gönderimi acil
    /// sanabilir; gerçekten acil olan kesinti modülünden gider.
    /// </remarks>
    public static IReadOnlySet<string> UrgentSources { get; } =
        new HashSet<string>(StringComparer.Ordinal) { PushCampaignSources.PowerOutage };

    /// <summary>Bir kaynak acil mi? Kampanyasız (12.2b öncesi) satır acil değildir.</summary>
    public static bool IsUrgent(string? campaignSource)
        => campaignSource is not null && UrgentSources.Contains(campaignSource);

    /// <summary>Bir koşunun (= bir dakikanın) gönderebileceği en fazla mesaj.</summary>
    public int PerMinuteCapacity => BatchSize * MaxBatchesPerRun;

    /// <summary>
    /// Kuyruğun boşalması için gereken tahmini dakika — <b>en iyi durum</b>.
    /// </summary>
    /// <remarks>
    /// ⚠️ Tavana göre hesaplanır, yani gerçeğin <b>altını</b> söyleyebilir (FCM yavaş cevap
    /// verirse bütçe dolmadan parti sayısına ulaşılmaz). Pano bu yüzden sayıyı "tahmini" diye
    /// yazar ve asıl ölçülmüş gerçeği — <b>en eski bekleyen satırın yaşı</b> — yanına koyar.
    /// </remarks>
    public int EstimatedDrainMinutes(int pending)
        => pending <= 0 ? 0 : (int)Math.Ceiling(pending / (double)PerMinuteCapacity);

    /// <summary>Tahminin üstüne tanınan pay: iş dakikada bir tetiklenir, ilk koşu bir dakika gecikebilir.</summary>
    public static TimeSpan StallGrace { get; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Kuyruk ilerlemiyor mu? En eski bekleyen satır, tahmini boşalma süresi + pay kadar
    /// beklemişse evet.
    /// </summary>
    /// <remarks>
    /// 🔑 Bu, panonun <b>sessiz duruşu</b> söyleyebilmesi için: gönderim işi koşmuyorsa ya da
    /// FCM yapılandırılmamışsa (<c>Fcm:Provider=None</c>) satırlar sonsuza kadar bekler ve
    /// hiçbir yerde hata oluşmaz. Tahmin tek başına "~1 dk" deyip durur; yaş ise büyür.
    /// </remarks>
    public bool IsStalled(DateTime? oldestPendingAt, DateTime now, int pending)
        => pending > 0
           && oldestPendingAt is { } oldest
           && now - oldest > TimeSpan.FromMinutes(EstimatedDrainMinutes(pending)) + StallGrace;
}
