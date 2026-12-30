#!/bin/bash
# Cola de Unity: un solo Editor a la vez. Uso: unity_cola.sh <etiqueta> <args de Unity...>  (XVFB=1 si necesita dispositivo grafico)
P="$(cd "$(dirname "$0")/../.." && pwd)"; e=$1; shift; mkdir -p "$P/Logs/cola"
exec 9>/tmp/sp_unity.lock; flock 9
# Si a una corrida anterior la mataron (timeout), su Editor puede seguir vivo sin el candado: esperarlo.
while pgrep -f "Editor/Unity -batchmode -projectPath $P " >/dev/null; do sleep 5; done
ini=$(date +%s); pre=(); [ "$XVFB" = 1 ] && pre=(xvfb-run -a)
"${pre[@]}" /opt/unity/Editor/Unity -batchmode -projectPath "$P" -logFile "$P/Logs/cola/$e.log" "$@" 9>&-; r=$?   # 9>&-: un Xvfb que sobreviva no retiene el candado
echo -e "$(date -Is)\t$e\t$(( $(date +%s)-ini ))s\texit=$r" >> "$P/Logs/cola/historial.tsv"
echo "[cola] $e exit=$r $(( $(date +%s)-ini ))s"; exit $r
