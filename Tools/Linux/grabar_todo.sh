#!/bin/bash
# Un solo comando para el video final: compila el player, graba todos los modos (uno por vez), monta
# StrategicPoint_video_total.mp4 y arma logs_total.zip e indice.tsv.
#   Tools/Linux/grabar_todo.sh [--sin-build] [--modos "n1 moba ..."] [--salida DIR] [--factor-tope 0.5] [--solo-montar]
# Antes: bash Tools/Linux/instalar_unity.sh (instala Unity, ffmpeg, Xvfb y pulseaudio).
P="$(cd "$(dirname "$0")/../.." && pwd)"; B=/opt/spbuild2; O=""; build=1; modos=""; factor=1; grabar=1
while [ $# -gt 0 ]; do case $1 in
  --sin-build) build=0;; --solo-montar) build=0; grabar=0;; --modos) modos=$2; shift;; --salida) O=$2; shift;;
  --factor-tope) factor=$2; shift;; --build-dir) B=$2; shift;; *) echo "opcion desconocida: $1" >&2; exit 2;;
esac; shift; done
O=${O:-$B/out}; mkdir -p "$O"

# modo | tope en segundos de video | capitulo del video | argumentos extra
LISTA='menu|12|Menu principal|
tutorial|420|Tutorial|
n1.sindios|300|Nivel 1 (sin modo dios)|-sindios
n1|420|Nivel 1|
n2|600|Nivel 2: Operacion Cuartel|
n3|300|Nivel 3: Puente cortado|
n4|300|Nivel 4: Refineria en llamas|
n5|300|Nivel 5: La antena|
historia|760|Historia de la campana|
dominio|300|Dominio|-dominiocorto
bruma|300|Dominio: Ciudadela Bruma|-dominiocorto
bandera_rio|300|Captura la bandera: Rio|-banderacorta
bandera_cantera|300|Captura la bandera: Cantera|-banderacorta
moto|200|Mision en vehiculo: moto|
lancha|200|Mision en vehiculo: lancha|
artillero|200|Mision en vehiculo: artillero|
vias|200|Clima: las vias|
temporal|200|Clima: el temporal|
moba|360|MOBA|
rts|360|RTS|-velocidad 3
zombi1|300|Sal Negra 1|
zombi2|300|Sal Negra 2|
zombi3|300|Sal Negra 3|
zombi4|300|Sal Negra 4|
zombi5|300|Sal Negra 5|
zombi6|300|Sal Negra 6|
zombi7|300|Sal Negra 7|
olas_estacion|240|Olas: Estacion|
olas_playa|240|Olas: Playa|
olas_represa|240|Olas: Represa|
desfile|80|Bestiario: desfile|'

libre() { df -BM --output=avail "$O" | tail -1 | tr -dc 0-9; }
if [ $build = 1 ]; then
  [ "$(libre)" -ge 4096 ] || { echo "menos de 4 GB libres: limpiar antes de seguir" >&2; exit 1; }
  rm -rf "$B"/StrategicPoint* "$B"/UnityPlayer.so
  antes=$(git -C "$P" status --porcelain)
  echo "build (la primera vez compila shaders y puede tardar horas; log: Logs/cola/build.log) $(date -u +%T)"
  XVFB=1 "$P/Tools/Linux/unity_cola.sh" build -executeMethod SP.EditorTools.BuildGrabador.Linux -salida "$B/StrategicPoint.x86_64"; r=$?
  # Lo que el build toco en lo versionado se devuelve (solo lo que no estaba cambiado de antes).
  git -C "$P" status --porcelain | while read -r e f; do
    grep -qF -- "$f" <<< "$antes" && continue
    case $e in M) git -C "$P" checkout -q -- "$f";; '??') case $f in Assets/Resources*) rm -rf "$P/$f";; esac;; esac
  done
  [ $r = 0 ] || { grep -E "error CS|Error building|BuildGrabador" "$P/Logs/cola/build.log" | head -20; exit 1; }
fi

en_lista() { [ -z "$modos" ] && return 0; for x in $modos; do [ "$x" = "$1" ] && return 0; done; return 1; }
if [ $grabar = 1 ]; then
  while IFS='|' read -r m tope cap extra; do
    en_lista "$m" || continue
    [ "$(libre)" -ge 2048 ] || { echo "menos de 2 GB libres: se corta la grabacion en $m" >&2; break; }
    t=$(awk -v t="$tope" -v f="$factor" 'BEGIN{v=int(t*f); print v<8?8:v}')
    echo "== $m (tope ${t}s) $(date -u +%T)"
    ini=$(date +%s)
    "$P/Tools/Linux/piloto.sh" "$m" "$t" "$B" "$O" $extra </dev/null
    echo -e "$m\t$(( $(date +%s)-ini ))" >> "$O/tiempos_de_pared.tsv"
  done <<< "$LISTA"
fi

# Montaje: cada modo con su cartel; el indice dice donde cae cada uno dentro del video final.
: > "$O/cortes_total.tsv"
printf 'modo\tinicio\tfin\tresultado\n' > "$O/indice.tsv"
pos=0
while IFS='|' read -r m tope cap extra; do
  if [ ! -s "$O/$m.mp4" ]; then
    en_lista "$m" && printf '%s\t-\t-\t%s\n' "$m" "SIN VIDEO: $(head -1 "$O/$m.resultado" 2>/dev/null)" >> "$O/indice.tsv"
    continue
  fi
  printf '%s\t0\t-\t%s\n' "$O/$m.mp4" "$cap" >> "$O/cortes_total.tsv"
  d=$(ffprobe -v error -show_entries format=duration -of csv=p=0 "$O/$m.mp4")
  read -r a b pos <<< "$(awk -v p="$pos" -v d="$d" 'BEGIN{printf "%.1f %.1f %.1f", p+3, p+3+d, p+3+d}')"
  printf '%s\t%s\t%s\t%s\n' "$m" "$a" "$b" "$(tr '\n' ' ' < "$O/$m.resultado")" >> "$O/indice.tsv"
done <<< "$LISTA"
[ -s "$O/cortes_total.tsv" ] || { echo "no hay ningun video para montar" >&2; exit 1; }
"$P/Tools/Linux/montar_video.sh" "$O/cortes_total.tsv" "$O/StrategicPoint_video_total.mp4" || exit 1

( cd "$O" && rm -f logs_total.zip && python3 -I - <<'PY'
import glob, zipfile
with zipfile.ZipFile("logs_total.zip", "w", zipfile.ZIP_DEFLATED) as z:
    for p in sorted(glob.glob("*.log") + glob.glob("*.resultado") + glob.glob("*.tsv")):
        z.write(p)
PY
)
echo; cat "$O/indice.tsv"
ls -l "$O/StrategicPoint_video_total.mp4" "$O/logs_total.zip"
echo "duracion: $(ffprobe -v error -show_entries format=duration -of csv=p=0 "$O/StrategicPoint_video_total.mp4") s"
