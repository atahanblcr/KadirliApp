#!/usr/bin/env bash
# Play Gün 4 (3 Ara 2026) — 12.24d'nin son kalemi: VERİTABANI + YÜKLEMELER YEDEĞİ.
#
# 🔴 Sistemin tek geri alınamaz varlığı: vatandaş verisi, KVKK rıza kanıtı (12.16) ve
# `uploads/` (vatandaş görsellerinin TEK kopyası — §7 madde 61: kaybolan görsel istemcide zarifçe
# gizlenir, yani kaybın hiçbir belirtisi olmaz).
#
# Üç kural, üçü de bir "sessiz yedek" hâlini kapatır:
#   1. Bir yedek ancak GERİ YÜKLENEBİLDİĞİ ÖLÇÜLDÜKTEN sonra yedektir → her koşuda restore.sh verify.
#      Ölçülmeyen yedeğin belirtisi felaket gününe kadar çıkmaz.
#   2. Yarım dosya hiçbir zaman yedek adını taşımaz → önce `.partial`, doğrulanınca `mv`.
#      Rotasyon ESKİYİ yalnız YENİ doğrulandıktan sonra siler.
#   3. Başarısızlık SESSİZ DEĞİLDİR → `last-failure` yazılır ve healthcheck.sh konteyneri
#      "unhealthy" yapar (`docker compose ps` bunu gösterir).
#
# Kullanım:  backup.sh loop   (servisin varsayılanı — açılışta bir kez, sonra her BACKUP_INTERVAL_HOURS)
#            backup.sh once   (elle: docker compose -f docker-compose.prod.yml exec backup bash /opt/backup/backup.sh once)
#
# ⚠️ Yedek SUNUCUNUN DIŞINA çıkmadıkça felakete karşı yedek değildir: BACKUP_DIR bir host dizinidir
# ve oradan sunucu dışına kopyalanmalıdır (deploy/backup/README.md → "sunucu dışı kopya").
set -Eeuo pipefail

OUT="${BACKUP_OUT:-/backups}"
UPLOADS_SRC="${UPLOADS_SRC:-/data/uploads}"
INTERVAL_HOURS="${BACKUP_INTERVAL_HOURS:-24}"
KEEP="${BACKUP_KEEP:-14}"
HERE="$(cd "$(dirname "$0")" && pwd)"

log() { echo "[$(date -u +%FT%TZ)] backup: $*"; }

: "${PGHOST:?PGHOST yok}" "${PGUSER:?PGUSER yok}" "${PGDATABASE:?PGDATABASE yok}"
[[ "$KEEP" =~ ^[1-9][0-9]*$ ]] || { log "BACKUP_KEEP en az 1 olmalı (verilen: '$KEEP')"; exit 2; }

run_once() {
  local ts db_part db_file up_part up_file counts
  ts="$(date -u +%Y%m%dT%H%M%SZ)"
  mkdir -p "$OUT/db" "$OUT/uploads"
  db_part="$OUT/db/.kadirliapp-$ts.dump.partial"
  db_file="$OUT/db/kadirliapp-$ts.dump"
  up_part="$OUT/uploads/.uploads-$ts.tar.gz.partial"
  up_file="$OUT/uploads/uploads-$ts.tar.gz"

  # -Fc: sıkıştırılmış özel biçim — pg_restore ile seçici ve paralel geri yüklenebilir.
  # Tutarlılık: pg_dump tek bir anlık görüntüde (REPEATABLE READ) okur, uygulama açıkken güvenlidir.
  pg_dump -Fc --no-owner --no-privileges -f "$db_part"
  counts="$(bash "$HERE/restore.sh" verify "$db_part" | tail -n 1)"

  # Görseller: arşiv dizinin İÇERİĞİNİ taşır (`.`), böylece herhangi bir hedefe açılabilir.
  tar -C "$UPLOADS_SRC" -czf "$up_part" .
  gzip -t "$up_part"

  mv "$db_part" "$db_file"
  mv "$up_part" "$up_file"
  {
    echo "created_utc=$ts"
    echo "$counts"
    echo "upload_files=$(tar -tzf "$up_file" | grep -vc '/$' || true)"
    (cd "$OUT" && sha256sum "db/$(basename "$db_file")" "uploads/$(basename "$up_file")")
  } > "$OUT/db/kadirliapp-$ts.manifest"

  # Rotasyon — ancak yeni yedek doğrulandıktan SONRA (kural 2).
  ls -1t "$OUT"/db/kadirliapp-*.dump | tail -n +"$((KEEP + 1))" | while read -r old; do
    rm -f -- "$old" "${old%.dump}.manifest"
  done
  ls -1t "$OUT"/uploads/uploads-*.tar.gz | tail -n +"$((KEEP + 1))" | xargs -r rm -f --

  date -u +%FT%TZ > "$OUT/last-success"
  rm -f "$OUT/last-failure"
  log "tamam: $(basename "$db_file") ($(du -h "$db_file" | cut -f1)) + $(basename "$up_file") ($(du -h "$up_file" | cut -f1)) · $counts"
}

attempt() {
  # Elle `once` ile döngü aynı anda koşmasın (iki pg_dump + iki rotasyon birbirini silebilir).
  exec 9>"$OUT/.lock"
  if ! flock -n 9; then log "başka bir yedekleme sürüyor — atlandı"; return 0; fi
  # 🔴 Koşu AYRI BİR SÜREÇTE: bash, `if f` bağlamında çağrılan fonksiyonun içinde `set -e`'yi
  # DEVRE DIŞI bırakır — pg_dump düşse bile fonksiyon devam eder ve sonunda "tamam" yazardı.
  # Yeni bir bash süreci `set -e`'yi baştan ve gerçekten uygular.
  if bash "$0" __run_once; then return 0; fi
  rm -f "$OUT"/db/.*.partial "$OUT"/uploads/.*.partial
  echo "$(date -u +%FT%TZ) yedekleme BAŞARISIZ — ayrıntı: docker compose logs backup" > "$OUT/last-failure"
  log "BAŞARISIZ — last-failure yazıldı, healthcheck konteyneri unhealthy gösterecek"
  return 1
}

mkdir -p "$OUT"
case "${1:-loop}" in
  __run_once) run_once ;;
  once) attempt ;;
  loop)
    log "her ${INTERVAL_HOURS} saatte bir · son $KEEP yedek tutulur · hedef $OUT"
    while true; do
      attempt || true
      sleep "$((INTERVAL_HOURS * 3600))"
    done ;;
  *) sed -n '2,20p' "$0"; exit 2 ;;
esac
