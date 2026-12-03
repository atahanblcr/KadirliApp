import java.util.Base64
import java.util.Properties

plugins {
    id("com.android.application")
    // Faz 11.13 — FCM (google-services.json'u okur, Firebase kimliklerini gömer).
    id("com.google.gms.google-services")
    // The Flutter Gradle Plugin must be applied after the Android and Kotlin Gradle plugins.
    id("dev.flutter.flutter-gradle-plugin")
}

// ── Yayın imzalama (Faz 11.16) ───────────────────────────────────────────────
// Anahtar deposu bilgileri `android/key.properties` dosyasından okunur; o dosya
// da .jks anahtarı da **git'e girmez** (bkz. .gitignore + secrets/README.md).
//
// 🔑 Anahtar YOKSA derleme kırılmaz, debug imzasına düşer. Sebep: CI ve yeni
// katılan geliştirici anahtara sahip değil; `flutter build apk` onlarda da
// çalışmalı. Ama debug imzalı bir yapı **mağazaya yüklenemez** — bu yüzden
// aşağıda ayrıca uyarı basılıyor, sessizce debug'a düşmek en tehlikeli hâl olurdu.
val keystoreProperties = Properties().apply {
    val file = rootProject.file("key.properties")
    if (file.exists()) file.inputStream().use { load(it) }
}
val hasReleaseKeystore = keystoreProperties.getProperty("storeFile") != null

// 🔑 Mağazaya YALNIZ app bundle (.aab) yüklenir. Bu yüzden kapıyı tam oraya
// koyuyoruz: anahtarsız `bundleRelease` **derlenmez**.
//
// ⚠️ Neden `assembleRelease` (APK) serbest bırakılıyor: geliştirici yayın
// modunu yerelde denemek isteyebilir (küçültme doğru mu, performans nasıl) ve
// CI de `flutter build apk --debug` koşuyor — ikisini de kırmanın faydası yok.
// Yüklenemeyecek olan APK zaten zarar veremez; tehlikeli olan **AAB**'dir.
//
// 🐛 Bu kapı neden gerekli: önce yalnız `logger.warn` yazılmıştı, ama
// `flutter build` Gradle'ın uyarılarını yutuyor — uyarı hiç görünmedi.
// Yani "sessizce debug anahtarıyla imzalanmış yayın yapısı" riski duruyordu.
val isBundlingRelease = gradle.startParameter.taskNames.any {
    it.contains("bundleRelease", ignoreCase = true)
}
// ── Flavor kapısı (Play 🚀 0 / Y2 — 1 Ara 2026) ────────────────────────────────
// 🔴 `lib/core/config/env.dart` FLAVOR'ı varsayılan olarak `dev` okur. `--dart-define=FLAVOR=prod`
// unutulan bir AAB **`http://10.0.2.2:5005`**'e bağlanır: uygulama açılır, her ekran "bağlantı yok"
// der ve hiçbir şey durdurmaz — imza kapısının (aşağıda) kapattığı sınıfın aynısı: anahtarsız
// `bundleRelease` derlenmiyordu ama **flavorsuz** derleniyordu.
//
// Flutter `--dart-define` değerlerini Gradle'a `-Pdart-defines=` ile, her biri base64 kodlu ve
// virgülle ayrılmış olarak geçirir (FlutterPlugin aynı özelliği `findProperty` ile okur).
// ⚠️ Kapı yalnız `bundleRelease`'te: yerelde `flutter build apk --release` (dev flavor, yerel API)
// meşru bir kullanım ve APK mağazaya yüklenemez. Tehlikeli olan **AAB**'dir.
// 🔑 Bu kontrol imza kontrolünden ÖNCE: ikisi birden eksikse önce bu görünür — anahtar, flavor
// doğru olduktan sonra da gerekir; ters sırada flavor hatası anahtar alınana kadar gizlenirdi.
val dartDefines: List<String> = (project.findProperty("dart-defines") as String?)
    ?.split(",")
    ?.filter { it.isNotBlank() }
    ?.map { String(Base64.getDecoder().decode(it), Charsets.UTF_8) }
    ?: emptyList()
if (isBundlingRelease && "FLAVOR=prod" !in dartDefines) {
    throw GradleException(
        "\n\n❌ Yayın app bundle'ı FLAVOR=prod olmadan üretilemez.\n" +
            "   Varsayılan flavor `dev`: bu AAB 10.0.2.2:5005'e bağlanır ve mağazadan inen\n" +
            "   uygulamada her ekran \"bağlantı yok\" der.\n" +
            "   Yapılacak: flutter build appbundle --release --dart-define=FLAVOR=prod --build-number=<artan>\n"
    )
}

// ── Giriş yolu kapısı (Play 🚀 0 / Y19 — KARAR 1) ─────────────────────────────
// 🔴 Prod'da telefon girişi KAPALI (`Env.phoneLoginEnabled`), tek giriş yolu Google. Google'ın
// web client id'si (`GOOGLE_SERVER_CLIENT_ID`) verilmeden alınan bir AAB'de giriş butonu
// "henüz etkin değil" der → mağazadan inen uygulamada **hiç kimse hesap açamaz** ve bunu
// ancak bir kullanıcı görür. Telefon bilinçli açılmışsa (`PHONE_LOGIN=true`) kapı geçer.
val hasGoogleClientId = dartDefines.any {
    it.startsWith("GOOGLE_SERVER_CLIENT_ID=") && it.length > "GOOGLE_SERVER_CLIENT_ID=".length
}
if (isBundlingRelease && "PHONE_LOGIN=true" !in dartDefines && !hasGoogleClientId) {
    throw GradleException(
        "\n\n❌ Yayın app bundle'ı GOOGLE_SERVER_CLIENT_ID olmadan üretilemez.\n" +
            "   Prod'da telefon girişi kapalı; Google girişi de yapılandırılmazsa uygulamada\n" +
            "   hiçbir giriş yolu kalmaz.\n" +
            "   Yapılacak: --dart-define=GOOGLE_SERVER_CLIENT_ID=<web client id> (Y20; sunucudaki\n" +
            "   Auth__Social__Google__ClientIds__0 ile AYNI değer — aud kilidi, §7 madde 68)\n"
    )
}

if (isBundlingRelease && !hasReleaseKeystore) {
    throw GradleException(
        "\n\n❌ android/key.properties yok — yayın imzası olmadan app bundle üretilemez.\n" +
            "   Debug anahtarıyla imzalanmış bir .aab Play Store'a yüklenemez;\n" +
            "   sessizce üretilmesindense derleme burada durur.\n" +
            "   Yapılacak: android/key.properties.example dosyasını key.properties\n" +
            "   olarak kopyalayıp doldurun (adımlar: secrets/README.md).\n"
    )
}

android {
    namespace = "app.kadirli"
    compileSdk = flutter.compileSdkVersion
    ndkVersion = flutter.ndkVersion

    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }

    defaultConfig {
        // Mağaza kimliği — YAYINDAN SONRA DEĞİŞTİRİLEMEZ (Faz 11.15).
        applicationId = "app.kadirli"
        // You can update the following values to match your application needs.
        // For more information, see: https://flutter.dev/to/review-gradle-config.
        minSdk = flutter.minSdkVersion
        targetSdk = flutter.targetSdkVersion
        versionCode = flutter.versionCode
        versionName = flutter.versionName
    }

    signingConfigs {
        if (hasReleaseKeystore) {
            create("release") {
                storeFile = rootProject.file(keystoreProperties.getProperty("storeFile"))
                storePassword = keystoreProperties.getProperty("storePassword")
                keyAlias = keystoreProperties.getProperty("keyAlias")
                keyPassword = keystoreProperties.getProperty("keyPassword")
            }
        }
    }

    buildTypes {
        release {
            signingConfig = if (hasReleaseKeystore) {
                signingConfigs.getByName("release")
            } else {
                // Yalnız APK yolu buraya düşebilir (AAB yukarıda durduruldu).
                println(
                    "⚠️  android/key.properties yok → release APK'sı DEBUG anahtarıyla " +
                        "imzalanıyor. Yerel deneme için uygundur, mağazaya YÜKLENEMEZ."
                )
                signingConfigs.getByName("debug")
            }
            // Yayın yapısında kod küçültme + kaynak temizliği. Flutter'ın kendi
            // ProGuard kuralları eklenti sınıflarını zaten koruyor.
            isMinifyEnabled = true
            isShrinkResources = true
            proguardFiles(
                getDefaultProguardFile("proguard-android-optimize.txt"),
                "proguard-rules.pro"
            )
        }
    }
}

kotlin {
    compilerOptions {
        jvmTarget = org.jetbrains.kotlin.gradle.dsl.JvmTarget.JVM_17
    }
}

flutter {
    source = "../.."
}
