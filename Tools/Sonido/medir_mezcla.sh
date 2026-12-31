#!/bin/bash
# Mide la mezcla de una grabacion del piloto (mp4 con audio): sonoridad integrada, rango, pico real, pico de muestra y silencios.
# Uso: Tools/Sonido/medir_mezcla.sh archivo.mp4 [desde_s]   -> una linea separada por tabuladores
f=$1; ss=${2:-0}
e=$(ffmpeg -hide_banner -nostats -ss "$ss" -i "$f" -vn -af ebur128=peak=true -f null - 2>&1 | sed -n '/Summary/,$p')
I=$(echo "$e" | awk '/I:/{print $2; exit}'); LRA=$(echo "$e" | awk '/LRA:/{print $2; exit}'); TP=$(echo "$e" | awk '/Peak:/{print $2; exit}')
a=$(ffmpeg -hide_banner -nostats -ss "$ss" -i "$f" -vn -af astats=metadata=0:measure_perchannel=none -f null - 2>&1)
PK=$(echo "$a" | awk '/Peak level dB/{print $NF; exit}'); RMS=$(echo "$a" | awk '/RMS level dB/{print $NF; exit}')
S=$(ffmpeg -hide_banner -nostats -ss "$ss" -i "$f" -vn -af silencedetect=noise=-50dB:d=5 -f null - 2>&1 | grep -c silence_start)
D=$(ffprobe -v error -show_entries format=duration -of csv=p=0 "$f")
printf "%s\t%s\t%s\t%s\t%s\t%s\t%s\t%s\n" "$(basename "$(dirname "$f")")/$(basename "$f")" "$D" "$I" "$LRA" "$TP" "$PK" "$RMS" "$S"
