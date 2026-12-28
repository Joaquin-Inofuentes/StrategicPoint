#!/bin/bash
# Graba el banco de civiles en Play y le quema los rotulos. Uso: video_civiles.sh <familias|ids|todas> <salida.mp4> [mas argumentos del banco]
set -e
cd "$(dirname "$0")/../.."
que=$1; out=$2; shift 2
tmp=Logs/civiles/crudo_$$.mp4
XVFB=1 Tools/Linux/unity_cola.sh "video_civiles" -executeMethod SP.EditorTools.HerramientasCiviles.Play -civ "$que" -video "$tmp" "$@"
git checkout -q Assets/Settings/UniversalRenderPipelineGlobalSettings.asset 2>/dev/null || true
/usr/local/bin/ffmpeg -nostdin -loglevel error -y -i "$tmp" -vf "ass=$tmp.ass" -c:v libx264 -preset veryfast -crf 30 -pix_fmt yuv420p -movflags +faststart "$out"
rm -f "$tmp" "$tmp.ass"
echo "$out"
