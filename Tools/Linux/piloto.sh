#!/bin/bash
# Uso: piloto.sh <tutorial|n1|n2|...> <tope_seg_juego> [build_dir] [salida_dir]. Player bajo Xvfb, graba video+audio+log sincronizados.
m=$1; tope=$2; B=${3:-/opt/spbuild2}; O=${4:-$B/out}; mkdir -p "$O"; export DISPLAY=:99
pgrep -x Xvfb >/dev/null || { nohup Xvfb :99 -screen 0 1280x720x24 >/dev/null 2>&1 & sleep 2; }
pactl info >/dev/null 2>&1 || { pulseaudio --start --exit-idle-time=-1; pactl load-module module-null-sink sink_name=v; pactl set-default-sink v; }
"$B/StrategicPoint.x86_64" -screen-width 960 -screen-height 540 -screen-fullscreen 0 -logFile "$O/$m.player.log" -bot "$m" -video "$O/$m.video.mp4" -tope "$tope" >/dev/null 2>&1
read hz ch < "$O/$m.video.mp4.audio"; [ -n "$ch" ] || exit 1   # el archivo no termina en salto de linea
ffmpeg -loglevel error -y -i "$O/$m.video.mp4" -f f32le -ar $hz -ac $ch -i "$O/$m.video.mp4.f32" -c:v copy -c:a aac -b:a 96k -shortest -movflags +faststart "$O/$m.mp4" && rm "$O/$m.video.mp4.f32"
cp "$O/$m.video.mp4.log" "$O/$m.log"; echo "LISTO $m"
