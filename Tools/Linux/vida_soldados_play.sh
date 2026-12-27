#!/bin/bash
# Prueba en Play de la tropa. Uso: vida_soldados_play.sh <etiqueta> [tipos|familias separados por coma] [--sin-build]
# Construye el player del banco (solo esa escena), corre -bot vidasol bajo Xvfb, escribe Docs/FASE_VIDA/soldados/play.tsv y graba el video.
set -u
P="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$P" || exit 2
e=${1:?uso: vida_soldados_play.sh etiqueta [tipos] [--sin-build]}; tipos=${2:-}; B=/opt/spvida; O=$B/out
mkdir -p "$O" Docs/FASE_VIDA/soldados
exec 8>/tmp/sp_vida_play.lock; flock 8   # un solo build+corrida a la vez
if [ "${3:-}" != --sin-build ]; then
  XVFB=1 Tools/Linux/unity_cola.sh "$e-build" -quit -executeMethod SP.EditorTools.ConstruirBancoDeTropa.Construir -salida $B/Banco.x86_64 || { echo BUILD_FALLO; grep -E "error CS|\[VidaSol\]" "Logs/cola/$e-build.log" | head; exit 1; }
  git checkout -q Assets/_Project/Scenes/Vida/SC_Vida_Soldados_Banco.unity 2>/dev/null
  git checkout -q Assets/Settings/UniversalRenderPipelineGlobalSettings.asset ProjectSettings/ProjectSettings.asset ProjectSettings/UnityConnectSettings.asset 2>/dev/null
fi
export DISPLAY=:56
pgrep -f 'Xvfb :56' >/dev/null || { (nohup Xvfb :56 -screen 0 1280x720x24 >/dev/null 2>&1 8>&- &); sleep 3; }
crudo="$O/$e.video.mp4"
: > "$crudo.f32"
"$B/Banco.x86_64" -screen-width 960 -screen-height 540 -screen-fullscreen 0 -logFile "$O/$e.player.log" -bot vidasol -tipos "$tipos" -tsv "$P/Docs/FASE_VIDA/soldados/play.tsv" -video "$crudo" -tope 3000 ${VIDA_TRAZA:+-traza 1} ${VIDA_ATLAS:+-atlas "$VIDA_ATLAS"} ${VIDA_CIEGO:+-sinRotulos 1} >/dev/null 2>&1
ffmpeg -loglevel error -y -i "$crudo" -c:v copy -movflags +faststart "$O/$e.mp4" && : > "$crudo" && : > "$crudo.f32"
grep -E "\[BOT\] (FILA|ERROR)|Exception" "$O/$e.player.log" | cut -c1-300
echo "video: $O/$e.mp4"
