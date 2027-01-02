#!/bin/bash
# Arma el mp4 de lo que graba GrabarTutorialRts. Uso: montar_tutorial_rts.sh <salida.mp4> <carpeta>
# En <carpeta> hay una subcarpeta por parte (1_PC, 2_CELULAR) con los .jpg, sonidos.tsv y rotulos.tsv.
set -e
out=$1; dir=$2; [ -n "$out" ] && [ -d "$dir" ] || { echo "uso: $0 <salida.mp4> <carpeta>"; exit 1; }
tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT
font=/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf

cat > "$tmp/mezclar.py" <<'PY'
import subprocess, sys, wave
import numpy as np
HZ, FPS = 48000, 30
tsv, cuadros, salida = sys.argv[1], int(sys.argv[2]), sys.argv[3]
total = cuadros * HZ // FPS
mezcla = np.zeros((total, 2), np.float32)
leidos = {}
def leer(ruta):
    if ruta not in leidos:
        b = subprocess.run(["ffmpeg", "-nostdin", "-v", "error", "-i", ruta, "-f", "f32le", "-ar", str(HZ), "-ac", "2", "-"],
                           check=True, capture_output=True).stdout
        leidos[ruta] = np.frombuffer(b, np.float32).reshape(-1, 2)
    return leidos[ruta]
for linea in open(tsv, encoding="utf-8-sig"):
    cuadro, ruta, vol, tono, bucle, fin = linea.rstrip("\r\n").split("\t")
    try:
        a = leer(ruta)
    except subprocess.CalledProcessError:
        print("AVISO: no se pudo leer (punteros de git lfs?):", ruta, file=sys.stderr)
        continue
    t = abs(float(tono)) or 1.0
    if abs(t - 1) > 0.001 and len(a):
        x = np.arange(0, len(a), t)
        a = np.stack([np.interp(x, np.arange(len(a)), a[:, i]) for i in (0, 1)], 1).astype(np.float32)
    ini = int(cuadro) * HZ // FPS
    hasta = total if int(fin) < 0 else min(total, int(fin) * HZ // FPS)
    if not len(a) or ini >= hasta:
        continue
    if bucle == "1":
        a = np.tile(a, ((hasta - ini) // len(a) + 1, 1))
    a = a[:total - ini if bucle != "1" else hasta - ini] * float(vol)
    mezcla[ini:ini + len(a)] += a
pico = float(np.abs(mezcla).max()) if total else 0.0
if pico > 0:
    mezcla *= min(4.0, 0.89 / pico)
with wave.open(salida, "wb") as w:
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(HZ)
    w.writeframes((np.clip(mezcla, -1, 1) * 32767).astype("<i2").tobytes())
PY

i=0
for c in "$dir"/*/; do
  c=${c%/}; [ -f "$c/sonidos.tsv" ] || continue
  n=$(find "$c" -name '*.jpg' | wc -l)
  python3 -I "$tmp/mezclar.py" "$c/sonidos.tsv" "$n" "$tmp/$i.wav"
  vf=""; r=0
  while IFS=$'\t' read -r ini fin tipo texto; do
    IFS='|' read -r -a lineas <<< "${texto%$'\r'}"; k=0; total=${#lineas[@]}
    for l in "${lineas[@]}"; do
      printf %s "$l" > "$tmp/r${i}_${r}_$k.txt"
      # portada: grande al centro; paso: abajo, entre el minimapa y los botones de orden.
      if [ "$tipo" = portada ]; then tam=54; y="(h-$total*80)/2+$k*80"; elif [ "$tipo" = titulo ]; then tam=34; y="16+$k*46"; else tam=28; y="h-14-($total-$k)*46"; fi
      vf+="drawtext=fontfile=$font:textfile=$tmp/r${i}_${r}_$k.txt:expansion=none:fontsize=$tam:fontcolor=white:box=1:boxcolor=black@0.72:boxborderw=9:x=(w-tw)/2:y=$y:y_align=font:enable='between(n,$ini,$fin)',"
      k=$((k+1))
    done
    r=$((r+1))
  done < "$c/rotulos.tsv"
  printf '%sformat=yuv420p' "$vf" > "$tmp/vf$i.txt"
  ffmpeg -nostdin -v error -framerate 30 -i "$c/%05d.jpg" -i "$tmp/$i.wav" -filter_script:v "$tmp/vf$i.txt" -shortest \
    -c:v libx264 -preset veryfast -crf 23 -c:a aac -b:a 160k -ar 48000 -ac 2 "$tmp/$i.mp4"
  echo "file '$tmp/$i.mp4'" >> "$tmp/l.txt"; i=$((i+1))
done
[ "$i" -gt 0 ] || { echo "no hay partes grabadas en $dir"; exit 1; }
ffmpeg -nostdin -v error -y -f concat -safe 0 -i "$tmp/l.txt" -c copy -movflags +faststart "$out"
echo "Volumen de $out:"
ffmpeg -nostdin -hide_banner -i "$out" -vn -af volumedetect -f null - 2>&1 | grep -E 'mean_volume|max_volume'
