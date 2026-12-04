using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace KadirliApp.Web.Common;

/// <summary>
/// 12.24e — panelin form doğrulama mesajlarının <b>tek sahibi</b> (Değişmez Kural #6: arayüz Türkçe,
/// kullanıcıya İngilizce/teknik mesaj gösterilmez).
/// </summary>
/// <remarks>
/// <para>
/// Bulgu (canlıda yeniden üretildi): duyuru formu gövdesiz gönderilince alanın altında
/// <c>"The Body field is required."</c> yazıyordu. Kaynak tek bir form değil <b>çatının varsayılanları</b>:
/// (1) null-olmayan başvuru tiplerine MVC'nin <b>örtük</b> eklediği <see cref="RequiredAttribute"/> ve mesajsız
/// yazılmış DataAnnotations öznitelikleri · (2) model bağlamanın kendi mesajları
/// (<c>"The value 'abc' is not valid for X."</c> gibi). İkisi de yarın yazılacak her formda kendiliğinden
/// yeniden doğardı → düzeltme form başına değil <b>burada</b>, bir kez.
/// </para>
/// <para>
/// Mesajlar alan adını <b>bilerek</b> içermez: <c>{0}</c> İngilizce özellik adıdır (<c>Body</c>,
/// <c>Priority</c>) ve panel alanların hatasını alanın <b>altında</b> gösterir (<c>asp-validation-for</c>).
/// Bir özniteliğe <c>ErrorMessage</c> yazılmışsa (ör. <c>"Başlık zorunludur."</c>) ona <b>dokunulmaz</b>.
/// Kilit: <c>PanelValidationMessagesTests</c> (sağlayıcının <b>her</b> erişimcisi yansımayla taranır).
/// </para>
/// </remarks>
public static class PanelValidationMessages
{
    public const string Required = "Bu alan zorunludur.";
    public const string Invalid = "Girilen değer geçersiz.";
    public const string MustBeNumber = "Bu alana bir sayı girilmelidir.";

    public static void Configure(MvcOptions o)
    {
        var p = o.ModelBindingMessageProvider;
        p.SetMissingBindRequiredValueAccessor(_ => Required);
        p.SetMissingKeyOrValueAccessor(() => Required);
        p.SetMissingRequestBodyRequiredValueAccessor(() => Required);
        p.SetValueMustNotBeNullAccessor(_ => Required);
        p.SetAttemptedValueIsInvalidAccessor((_, _) => Invalid);
        p.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => Invalid);
        p.SetUnknownValueIsInvalidAccessor(_ => Invalid);
        p.SetNonPropertyUnknownValueIsInvalidAccessor(() => Invalid);
        p.SetValueIsInvalidAccessor(_ => Invalid);
        p.SetValueMustBeANumberAccessor(_ => MustBeNumber);
        p.SetNonPropertyValueMustBeANumberAccessor(() => MustBeNumber);

        // Örtük [Required]'ı DataAnnotationsMetadataProvider ekler; bu sağlayıcı ondan SONRA koşmalı.
        o.ModelMetadataDetailsProviders.Add(new DataAnnotationMessages());
    }

    /// <summary>Mesajsız bir öznitelik için Türkçe varsayılan; mesajı yazılmışsa <c>null</c> (dokunulmaz).</summary>
    internal static string? DefaultMessageFor(ValidationAttribute a)
    {
        if (a.ErrorMessage is not null || a.ErrorMessageResourceName is not null) return null;
        return a switch
        {
            RequiredAttribute => Required,
            StringLengthAttribute { MinimumLength: > 0 } => "{2}-{1} karakter olmalıdır.",
            StringLengthAttribute => "En fazla {1} karakter olabilir.",
            MaxLengthAttribute => "En fazla {1} karakter olabilir.",
            MinLengthAttribute => "En az {1} karakter olmalıdır.",
            RangeAttribute => "{1} ile {2} arasında olmalıdır.",
            EmailAddressAttribute => "Geçerli bir e-posta adresi girin.",
            PhoneAttribute => "Geçerli bir telefon numarası girin.",
            UrlAttribute => "Geçerli bir adres (URL) girin.",
            CompareAttribute => "Değerler eşleşmiyor.",
            _ => Invalid
        };
    }

    private sealed class DataAnnotationMessages : IValidationMetadataProvider
    {
        public void CreateValidationMetadata(ValidationMetadataProviderContext context)
        {
            // Null-olmayan DEĞER tiplerinin (int Priority) örtük "zorunlu"su metadata'da durmaz: istemci
            // doğrulayıcı sağlayıcısı onu kendisi `new RequiredAttribute()` ile üretir ve İngilizce
            // `data-val-required="The Priority field is required."` basar (testin ilk koşusu yakaladı).
            // Açık bir [Required] koyunca sağlayıcı onu kullanır. Sunucu tarafında etkisizdir: değer tipi
            // hiçbir zaman null değildir, boş gönderim bağlama mesajına (ValueMustNotBeNull) düşer.
            var type = context.Key.ModelType;
            // ⚠️ Yalnız `Property` değil: konum kayıtlarında (`record CreatePharmacyDto(bool IsActive, …)`) alanın
            // doğrulama meta verisi kurucu PARAMETRESİNDEN gelir — ilk sürüm yalnız Property'ye bakıyordu ve
            // smoke taraması üç formda (eczane · işletme · vefat) dört İngilizce mesajı hâlâ buldu.
            if (context.Key.MetadataKind != Microsoft.AspNetCore.Mvc.ModelBinding.Metadata.ModelMetadataKind.Type
                && type.IsValueType && Nullable.GetUnderlyingType(type) is null
                && !context.ValidationMetadata.ValidatorMetadata.OfType<RequiredAttribute>().Any())
            {
                context.ValidationMetadata.ValidatorMetadata.Add(new RequiredAttribute { ErrorMessage = Required });
            }

            foreach (var a in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
            {
                var message = DefaultMessageFor(a);
                if (message is not null) a.ErrorMessage = message;
            }
        }
    }
}
