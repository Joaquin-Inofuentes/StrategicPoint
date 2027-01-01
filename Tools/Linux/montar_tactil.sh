#!/bin/bash
# Pasa a mp4 lo que graba GrabadorDeJuego. Uso: montar_tactil.sh <salida.mp4> <carpeta> [<carpeta>...]  (cada una con .jpg, audio.f32 y audio.txt)
# TITULOS=1 pone arriba el nombre de la carpeta (sin el numero).
set -e
out=$1; shift; tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT; i=0
for c in "$@"; do
  read -r hz can < "$c/audio.txt" || true; vf=format=yuv420p
  if [ "$TITULOS" = 1 ]; then n=$(basename "$c"); printf %s "${n#*_}" | tr _ ' ' > "$tmp/t$i.txt"
    vf="drawtext=fontfile=/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf:textfile=$tmp/t$i.txt:fontsize=30:fontcolor=white:box=1:boxcolor=black@0.6:boxborderw=10:x=(w-tw)/2:y=h-th-18,$vf"; fi
  ffmpeg -nostdin -v error -framerate 30 -i "$c/%05d.jpg" -f f32le -ar "$hz" -ac "$can" -i "$c/audio.f32" -vf "$vf" -af apad -shortest \
    -c:v libx264 -preset veryfast -crf 24 -c:a aac -b:a 128k -ar 48000 -ac 2 "$tmp/$i.mp4"
  echo "file '$tmp/$i.mp4'" >> "$tmp/l.txt"; i=$((i+1))
done
ffmpeg -nostdin -v error -y -f concat -safe 0 -i "$tmp/l.txt" -c copy -movflags +faststart "$out"
