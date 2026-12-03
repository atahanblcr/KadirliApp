#!/usr/bin/env bash
# Play Gün 4 — yedeğin sağlığı (docker-compose.prod.yml → backup.healthcheck).
#
# "unhealthy" üç hâlde: son deneme başarısız · hiç başarılı yedek yok · son başarılı yedek
# iki aralıktan eski (döngü takıldı ya da konteyner uzun süre durdu). Üçü de, kontrol
# edilmezse ancak felaket günü fark edilecek hâllerdir.
set -euo pipefail
OUT="${BACKUP_OUT:-/backups}"
max_minutes=$(( ${BACKUP_INTERVAL_HOURS:-24} * 2 * 60 ))

[ -f "$OUT/last-failure" ] && { cat "$OUT/last-failure"; exit 1; }
[ -f "$OUT/last-success" ] || { echo "henüz başarılı yedek yok"; exit 1; }
[ -n "$(find "$OUT/last-success" -mmin "-$max_minutes")" ] || { echo "son başarılı yedek $(cat "$OUT/last-success") — çok eski"; exit 1; }
echo "son başarılı yedek: $(cat "$OUT/last-success")"
