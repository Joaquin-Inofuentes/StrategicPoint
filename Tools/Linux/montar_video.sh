#!/bin/bash
# Monta el video final a partir de cortes.tsv: archivo<TAB>inicio<TAB>fin<TAB>capitulo (segundos; fin "-" = hasta el final).
# Uso: montar_video.sh <cortes.tsv> <salida.mp4>. Un capitulo nuevo agrega un cartel de 3 s.
# Sonido: loudnorm a -17 LUFS y despues un limitador (el AAC sube los picos; con 0,63 el pico real queda bajo -1,5 dBFS).
# Cierra con un cartel de 3 s (variable CIERRE, por defecto "Fin").
set -e
tsv=$1; out=$2
[ -f "$tsv" ] && [ -n "$out" ] || { echo "uso: $0 cortes.tsv salida.mp4" >&2; exit 2; }
tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT
FONT=/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf
ENC=(-r 12 -c:v libx264 -preset veryfast -crf 27 -pix_fmt yuv420p -c:a aac -b:a 128k -ar 48000 -ac 2)
i=0; previo=""
while IFS=$'\t' read -r src ini fin cap; do
  [ -z "$src" ] || [ "${src:0:1}" = "#" ] && continue
  [ -f "$src" ] || { echo "falta $src" >&2; exit 1; }
  if [ "$cap" != "$previo" ]; then
    printf '%s' "$cap" > "$tmp/t.txt"
    ffmpeg -nostdin -v error -f lavfi -i color=c=0x101418:s=960x540:r=12:d=3 -f lavfi -i anullsrc=r=48000:cl=stereo \
      -vf "drawtext=fontfile=$FONT:textfile=$tmp/t.txt:fontsize=40:fontcolor=white:x=(w-tw)/2:y=(h-th)/2" \
      -t 3 "${ENC[@]}" "$tmp/$(printf %03d $i).mp4"
    previo=$cap; i=$((i+1))
  fi
  dur=(); [ "$fin" != "-" ] && dur=(-t "$(awk -v a="$ini" -v b="$fin" 'BEGIN{print b-a}')")
  ffmpeg -nostdin -v error -ss "$ini" "${dur[@]}" -i "$src" -vf "scale=960:540,setsar=1" \
    -af "loudnorm=I=-17:TP=-1.5:LRA=11,aresample=48000,alimiter=limit=0.63:attack=2:release=40:level=false" "${ENC[@]}" "$tmp/$(printf %03d $i).mp4"
  i=$((i+1))
done < "$tsv"
# Cartel de cierre (3 s): el video no corta en seco.
printf '%s' "${CIERRE:-Fin}" > "$tmp/t.txt"
ffmpeg -nostdin -v error -f lavfi -i color=c=0x101418:s=960x540:r=12:d=3 -f lavfi -i anullsrc=r=48000:cl=stereo \
  -vf "drawtext=fontfile=$FONT:textfile=$tmp/t.txt:fontsize=40:fontcolor=white:x=(w-tw)/2:y=(h-th)/2" \
  -t 3 "${ENC[@]}" "$tmp/$(printf %03d $i).mp4"
for f in "$tmp"/*.mp4; do echo "file '$f'"; done > "$tmp/lista.txt"
ffmpeg -nostdin -v error -y -f concat -safe 0 -i "$tmp/lista.txt" -c copy -movflags +faststart "$out"
echo "$out"
