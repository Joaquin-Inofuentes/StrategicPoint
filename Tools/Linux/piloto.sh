#!/bin/bash
# Uso: piloto.sh <tutorial|n1|n2|...> <tope_seg_juego> [build_dir] [salida_dir]. Player bajo Xvfb, graba video+audio+log sincronizados.
# La pantalla virtual mide lo mismo que la captura (960x540): con una mas grande el player puede volver a 1280x720 y el video sale recortado (aviso de sub19).
m=$1; tope=$2; B=${3:-/opt/spbuild2}; O=${4:-$B/out}; mkdir -p "$O"; export DISPLAY=:55
pgrep -f 'Xvfb :55' >/dev/null || { rm -f /tmp/.X55-lock /tmp/.X11-unix/X55; nohup Xvfb :55 -screen 0 960x540x24 >/dev/null 2>&1 & }
for i in $(seq 30); do [ -S /tmp/.X11-unix/X55 ] && break; sleep 1; done; sleep 2
rm -f "$O/$m".video.mp4* "$O/$m".mp4   # nunca dar por buena una grabacion anterior
pactl info >/dev/null 2>&1 || { pulseaudio --start --exit-idle-time=-1; pactl load-module module-null-sink sink_name=v; pactl set-default-sink v; }
"$B/StrategicPoint.x86_64" -screen-width 960 -screen-height 540 -screen-fullscreen 0 -logFile "$O/$m.player.log" -bot "$m" -video "$O/$m.video.mp4" -tope "$tope" $PILOTO_EXTRA >/dev/null 2>&1
read hz ch < "$O/$m.video.mp4.audio"; [ -n "$ch" ] || exit 1   # el archivo no termina en salto de linea
ffmpeg -loglevel error -y -i "$O/$m.video.mp4" -f f32le -ar $hz -ac $ch -i "$O/$m.video.mp4.f32" -c:v copy -c:a aac -b:a 96k -shortest -movflags +faststart "$O/$m.mp4" && rm "$O/$m.video.mp4.f32"
cp "$O/$m.video.mp4.log" "$O/$m.log"; [ -f "$O/$m.mp4" ] || exit 1; echo "LISTO $m"
