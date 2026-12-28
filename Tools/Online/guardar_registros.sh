#!/bin/bash
# Copia a Docs/ONLINE/registros los resultados de Logs/online (una carpeta por partida): hitos de cada maquina y la comparacion.
# Quita el codigo de sala, rutas de la maquina y cualquier cosa con forma de App ID. Uso: guardar_registros.sh [carpeta de Logs/online...]
cd "$(dirname "$0")/../.."; S=Docs/ONLINE/registros; mkdir -p "$S"
limpiar() { sed -E "s#$PWD/##g; s/[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}/<oculto>/g; s/con el codigo [A-Z0-9]{4,8}/con el codigo ****/g"; }
for d in "${@:-$(ls -d Logs/online/*/)}"; do for c in $d; do
  n=$(basename "$c"); ls "$c"/anfitrion.txt "$c"/cliente1.txt >/dev/null 2>&1 || continue
  { echo "# $n · $(date -u -r "$c/anfitrion.txt" +%FT%TZ) · código $(cat "$c/commit" 2>/dev/null || echo sin anotar)"
    for f in "$c"/anfitrion.txt "$c"/cliente[0-9].txt; do [ -f "$f" ] && { echo; echo "== $(basename "$f" .txt)"; cat "$f"; }; done
    echo; echo "== comparacion"; python3 Tools/Online/comparar_campana.py "$c" 2>/dev/null || true; } | limpiar > "$S/$n.txt"
done; done
ls "$S" | wc -l
