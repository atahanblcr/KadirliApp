#!/usr/bin/env bash
# Play Gün 4 (3 Ara 2026) — GERİ YÜKLEMENİN TEK SAHİBİ.
#
# backup.sh her yedeği aldıktan hemen sonra bu betiğin `verify` kipini çağırır: yedek, karalama
# bir veritabanına GERÇEKTEN geri yüklenir ve ancak o geçerse "yedek" sayılır. Elle geri yükleme
# de aynı betikten geçer — yani her gece sınanan yol, felaket günü koşulacak yolun KENDİSİDİR.
# (İki ayrı yol olsaydı sınanan yol çalışır, çalışması gereken çürürdü.)
#
# Kullanım (docker-compose.prod.yml'in `backup` servisi içinde; PG* ortamı oradan gelir):
#   restore.sh verify   <dump>             → karalama veritabanına yükle, say, sil (canlıya DOKUNMAZ)
#   restore.sh database <dump> <db-adı>    → canlı veritabanını yedekle DEĞİŞTİR (eskisi silinmez,
#                                            yeniden adlandırılır → geri dönüş yolu açık kalır)
#   restore.sh uploads  <tar.gz> <dizin>   → görselleri dizine aç (mevcut dosyalar korunur/üzerine yazılır)
#
# Adım adım felaket kurtarma: deploy/backup/README.md
set -Eeuo pipefail

# Günlük stderr'e: stdout yalnız sayımları taşır (backup.sh onları manifeste yazar).
log() { echo "[$(date -u +%FT%TZ)] restore: $*" >&2; }
die() { log "HATA: $*"; exit 1; }

: "${PGHOST:?PGHOST yok}" "${PGUSER:?PGUSER yok}" "${PGDATABASE:?PGDATABASE yok}"

# Bakım bağlantısı: veritabanı oluşturma/yeniden adlandırma hedef veritabanının İÇİNDEN yapılamaz.
admin() { psql -X -v ON_ERROR_STOP=1 -d postgres -qtA "$@"; }

db_exists() { [ "$(admin -c "SELECT 1 FROM pg_database WHERE datname = '$1'")" = "1" ]; }

# Bir yedeği BOŞ ve yeni bir veritabanına yükler. --exit-on-error: yarım kalan bir geri yükleme
# "başarılı" görünmesin (pg_restore varsayılan olarak hataları sayar ama devam eder).
restore_into() {
  local dump="$1" db="$2"
  db_exists "$db" && admin -c "DROP DATABASE \"$db\" WITH (FORCE)"
  admin -c "CREATE DATABASE \"$db\" TEMPLATE template0"
  pg_restore --exit-on-error --no-owner --no-privileges -d "$db" "$dump"
}

# Geri yüklenen veritabanının "uygulamanın açabileceği bir şema" olduğuna dair asgari kanıt.
# 🔑 Satır SAYMAK yetmez, şemanın kimliği de bakılır: EF'in migration geçmişi boşsa API ilk
# açılışta her şeyi baştan kurmaya kalkar — veri "geri yüklenmiş" görünür ama uygulama onu açamaz.
check_restored() {
  local db="$1"
  local migrations users consents
  migrations=$(psql -X -d "$db" -qtA -c 'SELECT count(*) FROM "__EFMigrationsHistory"') \
    || die "$db: __EFMigrationsHistory okunamadı — bu bir KadirliApp yedeği değil"
  [ "$migrations" -gt 0 ] || die "$db: migration geçmişi BOŞ"
  users=$(psql -X -d "$db" -qtA -c 'SELECT count(*) FROM users') || die "$db: users tablosu yok"
  # Rıza defteri KVKK kanıtıdır (12.16) — onu taşımayan bir yedek eksik bir yedektir.
  consents=$(psql -X -d "$db" -qtA -c 'SELECT count(*) FROM user_consents') || die "$db: user_consents tablosu yok"
  log "$db: migration=$migrations · users=$users · user_consents=$consents"
  echo "migrations=$migrations users=$users user_consents=$consents"
}

cmd="${1:-}"; shift || true
case "$cmd" in
  verify)
    dump="${1:?kullanım: restore.sh verify <dump>}"
    [ -s "$dump" ] || die "$dump yok ya da boş"
    scratch="${PGDATABASE}_restore_check"
    log "$dump → $scratch (karalama) geri yükleniyor"
    trap 'admin -c "DROP DATABASE IF EXISTS \"$scratch\" WITH (FORCE)" >/dev/null 2>&1 || true' EXIT
    restore_into "$dump" "$scratch"
    check_restored "$scratch"
    log "doğrulandı: yedek geri yüklenebilir"
    ;;

  database)
    dump="${1:?kullanım: restore.sh database <dump> <db-adı>}"
    confirm="${2:-}"
    [ -s "$dump" ] || die "$dump yok ya da boş"
    # Canlı veritabanını değiştiren tek komut: adı İKİNCİ KEZ yazılmadan koşmaz.
    [ "$confirm" = "$PGDATABASE" ] || die "onay için veritabanı adını ikinci argüman olarak yazın: '$PGDATABASE'"
    # 🔴 Uygulama açıkken değiştirmek: açık bağlantılar ESKİ veritabanına yazmaya devam eder,
    # yazılanlar yeniden adlandırılan kopyada kalır ve kimse fark etmez.
    others=$(admin -c "SELECT count(*) FROM pg_stat_activity WHERE datname = '$PGDATABASE' AND pid <> pg_backend_pid()")
    [ "$others" = "0" ] || die "$PGDATABASE'e $others açık bağlantı var — önce: docker compose -f docker-compose.prod.yml stop api web"
    incoming="${PGDATABASE}_incoming"
    log "$dump → $incoming"
    restore_into "$dump" "$incoming"
    check_restored "$incoming" >/dev/null
    replaced="${PGDATABASE}_replaced_$(date -u +%Y%m%dT%H%M%SZ)"
    # İki yeniden adlandırma tek işlemde: arada "veritabanı yok" anı olmaz.
    if db_exists "$PGDATABASE"; then
      admin -c "BEGIN; ALTER DATABASE \"$PGDATABASE\" RENAME TO \"$replaced\"; ALTER DATABASE \"$incoming\" RENAME TO \"$PGDATABASE\"; COMMIT;"
      log "eski veritabanı SİLİNMEDİ: $replaced (geri dönmek için aynı iki RENAME'i ters yönde yapın; işiniz bitince DROP)"
    else
      admin -c "ALTER DATABASE \"$incoming\" RENAME TO \"$PGDATABASE\""
    fi
    log "tamam — şimdi: docker compose -f docker-compose.prod.yml start api web"
    ;;

  uploads)
    archive="${1:?kullanım: restore.sh uploads <tar.gz> <dizin>}"
    target="${2:?hedef dizin gerekli}"
    [ -s "$archive" ] || die "$archive yok ya da boş"
    [ -d "$target" ] && [ -w "$target" ] || die "$target yazılabilir bir dizin değil"
    gzip -t "$archive" || die "$archive bozuk"
    tar -xzf "$archive" -C "$target"
    log "$(find "$target" -type f | wc -l) dosya → $target"
    ;;

  *)
    sed -n '2,16p' "$0"; exit 2 ;;
esac
