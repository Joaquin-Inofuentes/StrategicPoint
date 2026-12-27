#!/bin/bash
# Atlas y videos por bloques de 100 distintos. Uso: evidencia.sh atlas|video <primer_bloque> <ultimo_bloque>
cd "$(dirname "$0")/../../../.." || exit 1
total=$(grep '^distintos=' Assets/_Project/Resources/Mil/Vfx/conteo.txt | cut -d= -f2)
for b in $(seq "$2" "$3"); do
  desde=$(( (b-1)*100+1 )); hasta=$(( b*100 )); [ $hasta -gt $total ] && hasta=$total
  n=$(printf %04d $hasta)
  if [ "$1" = atlas ]; then
    XVFB=1 bash Tools/Linux/unity_cola.sh mil_vfx_atlas$b -executeMethod SP.EditorTools.GaleriaMilFx.Atlas -desde $desde -salida Logs/mil/a$b >/dev/null &&
      python3 Docs/FASE_MIL/vfx/herramientas/componer.py atlas Logs/mil/a$b Docs/FASE_MIL/vfx/atlas_$n.jpg $desde
  else
    XVFB=1 bash Tools/Linux/unity_cola.sh mil_vfx_video$b -executeMethod SP.EditorTools.GaleriaMilFx.Cuadros -desde $desde -salida Logs/mil/v$b >/dev/null &&
      python3 Docs/FASE_MIL/vfx/herramientas/componer.py video Logs/mil/v$b Docs/FASE_MIL/vfx/video_$n.mp4 $desde
    rm -rf Logs/mil/v$b
  fi
done
