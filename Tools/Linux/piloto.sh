#!/bin/bash
# Uso: piloto.sh <modo> <tope_seg_de_video> [build_dir] [salida_dir] [argumentos extra del juego...]
# Player bajo Xvfb; graba video+audio+log sincronizados (Assets/ZzGrabador). Modos: ver Tools/Linux/grabar_todo.sh.
# Un nombre "<modo>.<variante>" (p. ej. n1.sindios) graba <modo> con otro nombre de archivo.
[ $# -ge 2 ] || { echo "uso: $0 <modo> <tope_seg> [build_dir] [salida_dir] [extra...]" >&2; exit 2; }
n=$1; tope=$2; B=${3:-/opt/spbuild2}; O=${4:-$B/out}; [ $# -ge 4 ] && shift 4 || shift $#
mkdir -p "$O"; export DISPLAY=:55
m=${n%%.*}; extra=("$@")
case $m in bandera_*) extra+=(-mapa "${m#bandera_}"); m=bandera;; esac
pgrep -f 'Xvfb :55' >/dev/null || { rm -f /tmp/.X55-lock /tmp/.X11-unix/X55; nohup Xvfb :55 -screen 0 960x540x24 >/dev/null 2>&1 & }
for i in $(seq 30); do [ -S /tmp/.X11-unix/X55 ] && break; sleep 1; done; sleep 1
rm -f "$O/$n".video.mp4* "$O/$n".mp4 "$O/$n".log   # nunca dar por buena una grabacion anterior
pactl info >/dev/null 2>&1 || { pulseaudio --start --exit-idle-time=-1 ${SP_PULSE_ARGS}; pactl load-module module-null-sink sink_name=v >/dev/null; pactl set-default-sink v; }
# Reloj de pared: si el juego se cuelga no se traba la tanda entera.
# Cada modo arranca sin partida guardada ni preferencias de corridas anteriores (y sin tocar las del usuario).
rm -rf "$O/.config_juego"; XDG_CONFIG_HOME="$O/.config_juego" timeout -k 30 $(( tope * ${SP_PARED_POR_SEG:-30} + 600 )) "$B/StrategicPoint.x86_64" -screen-width 960 -screen-height 540 -screen-fullscreen 0 \
  -logFile "$O/$n.player.log" -bot "$m" -video "$O/$n.video.mp4" -tope "$tope" "${extra[@]}" >/dev/null 2>&1
salida=$?
cp "$O/$n.video.mp4.log" "$O/$n.log" 2>/dev/null
cp "$O/$n.video.mp4.resultado" "$O/$n.resultado" 2>/dev/null || echo "FALLO el player salio sin resultado (codigo $salida)" > "$O/$n.resultado"
[ -f "$O/$n.video.mp4" ] || { echo "SIN VIDEO $n (codigo $salida)" >&2; exit 1; }
read -r hz ch < "$O/$n.video.mp4.audio"
if [ -n "$ch" ] && [ -s "$O/$n.video.mp4.f32" ]; then
  ffmpeg -nostdin -loglevel error -y -i "$O/$n.video.mp4" -f f32le -ar $hz -ac $ch -i "$O/$n.video.mp4.f32" -c:v copy -c:a aac -b:a 96k -shortest -movflags +faststart "$O/$n.mp4"
else   # sin audio capturado (queda dicho en el resultado): pista muda para que el montaje no se rompa
  echo "SIN AUDIO" >> "$O/$n.resultado"
  ffmpeg -nostdin -loglevel error -y -i "$O/$n.video.mp4" -f lavfi -i anullsrc=r=48000:cl=stereo -c:v copy -c:a aac -shortest -movflags +faststart "$O/$n.mp4"
fi
[ -s "$O/$n.mp4" ] || { echo "FALLO al unir audio y video de $n" >&2; exit 1; }
rm -f "$O/$n".video.mp4*   # crudos fuera (plan 13)
echo "LISTO $n: $(head -1 "$O/$n.resultado")"
