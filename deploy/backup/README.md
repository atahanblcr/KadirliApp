# Yedek ve geri yükleme (Play Gün 4 — 3 Ara 2026)

> Bu dosya **felaket günü** okunmak için yazıldı: adımlar sırayla, kopyala-yapıştır.
> Neden böyle tasarlandığı: `Memory_Bank/Progress.md` → `# ✅ PLAY GÜN 4 TESLİM`.

## Ne yedekleniyor, ne yedeklenmiyor

| Varlık | Yedekleniyor mu? | Neden |
|---|---|---|
| Postgres (`pgdata`) | ✅ `pg_dump -Fc` | Vatandaş verisi, **KVKK rıza kanıtı**, Hangfire işleri |
| `uploads` volume'ü | ✅ `tar.gz` | Vatandaş görsellerinin **tek** kopyası |
| Redis | ❌ | Yalnız önbellek + hız sınırı sayaçları; boş açılması zararsız |
| `dpkeys` (panel anahtarları) | ❌ | Kaybı = yöneticiler bir kez yeniden giriş yapar |
| Seq | ❌ | Günlük; kaybı geçmiş logların kaybı |
| `caddy_data` | ❌ | Sertifika Let's Encrypt'ten yeniden alınır |

## Nasıl çalışır

`docker-compose.prod.yml` → `backup` servisi, açılışta bir kez ve sonra her `BACKUP_INTERVAL_HOURS`
(varsayılan 24) saatte:

1. `pg_dump` → `BACKUP_DIR/db/.kadirliapp-<zaman>.dump.partial`
2. **Doğrulama:** yedek karalama bir veritabanına (`<db>_restore_check`) **gerçekten geri yüklenir**,
   migration geçmişi + `users` + `user_consents` okunur, karalama silinir. Geçmezse yedek **yoktur**.
3. `uploads` → `BACKUP_DIR/uploads/.uploads-<zaman>.tar.gz.partial`, `gzip -t`
4. İkisi doğrulandıktan sonra `.partial` adlarından çıkar, bir `.manifest` (sayımlar + SHA-256) yazılır
5. **Ancak şimdi** en eski yedekler silinir (son `BACKUP_KEEP`, varsayılan 14, tutulur)

Sağlık: `docker compose -f docker-compose.prod.yml ps backup` → `healthy` olmalı. **`unhealthy`**
ise son deneme başarısız ya da son başarılı yedek iki aralıktan eski demektir:
`docker compose -f docker-compose.prod.yml logs backup`.

Elle bir yedek: `docker compose -f docker-compose.prod.yml exec backup bash /opt/backup/backup.sh once`

## 🔴 Sunucu dışı kopya — kurulumda BİR KEZ yapılmalı

`BACKUP_DIR` sunucunun diskindedir; disk ya da sunucu kaybolursa yedek de kaybolur. Host'ta bir
zamanlayıcıyla dizini başka bir yere kopyalayın. Örnek (rclone ile bir nesne deposuna, yedekten
bir saat sonra):

```bash
# crontab -e   (root — yedek dosyaları root'a aittir)
0 4 * * *  rclone sync /srv/kadirliapp/backups uzak:kadirliapp-yedek --max-age 72h
```

⚠️ Hedef **KVKK** açısından bir veri aktarımıdır: yurt dışındaysa hukukçuya verilen girdilere
eklenmeli (`Memory_Bank/Progress.md` → 🚀 0b, hukuki metinler satırı). Uzak kopya **şifrelenmeli**
(rclone `crypt`).

## Geri yükleme

### 0. Önce doğrula (canlıya dokunmaz)

```bash
docker compose -f docker-compose.prod.yml run --rm --no-deps backup \
  bash /opt/backup/restore.sh verify /backups/db/kadirliapp-<zaman>.dump
```

### 1. Veritabanı

```bash
docker compose -f docker-compose.prod.yml stop api web          # açık bağlantı varken betik REDDEDER
docker compose -f docker-compose.prod.yml run --rm --no-deps backup \
  bash /opt/backup/restore.sh database /backups/db/kadirliapp-<zaman>.dump kadirliapp
docker compose -f docker-compose.prod.yml start api web
```

- Son argüman veritabanının adıdır ve **onaydır** — yazılmazsa betik koşmaz.
- Eski veritabanı **silinmez**: `kadirliapp_replaced_<zaman>` adıyla kalır. Geri dönmek için
  iki `ALTER DATABASE … RENAME` ters yönde; işiniz bitince `DROP DATABASE`.
- Yeni bir sunucuda (boş `pgdata`) aynı komut çalışır; önce `postgres` servisi ayağa kalkmalı:
  `docker compose -f docker-compose.prod.yml up -d postgres`.

### 2. Görseller

`backup` servisinde `uploads` **salt-okunur** bağlı (yedekleyici görsellere yazamasın diye) — geri
yükleme için volume'ü ayrı bir yola yazılabilir bağlayın:

```bash
docker compose -f docker-compose.prod.yml run --rm --no-deps \
  -v kadirliapp-prod_uploads:/restore/uploads backup \
  bash /opt/backup/restore.sh uploads /backups/uploads/uploads-<zaman>.tar.gz /restore/uploads
```

Mevcut dosyalar silinmez, aynı adlılar üzerine yazılır (adlar GUID önekli — çakışma beklenmez).

### 3. Doğrula

- `curl -s https://<API_DOMAIN>/health/ready` → 200
- Panel → Rıza Defteri: kayıtlar görünüyor mu?
- Mobilde birkaç görselli ilan/haber açılıyor mu?

## Ölçülen (3 Ara 2026, geliştirme veritabanı — gerçek içerik)

Yedek + doğrulama + 161 MB görsel arşivi **6 sn**. Boş bir Postgres'e geri yüklendi, API onun
üstünde açıldı: **61 tablonun tamamı satır satır aynı** (2.467 satır), 1.060 görsel `diff -r` ile
birebir, aynı görsel iki API'den aynı baytlarla servis edildi. Karşı yönler: onaysız geri yükleme ·
açık bağlantılı veritabanı · yanlış parola · KadirliApp olmayan veritabanı · eksik görsel dizini →
hepsi **reddedildi**, yarım dosya yedek adı almadı, eski yedek silinmedi, sağlık `unhealthy` oldu.
