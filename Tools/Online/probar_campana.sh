#!/bin/bash
# Partida cooperativa de campana con procesos de verdad. Uso: probar_campana.sh <partida 201..205> [jugadores 2] [quien sale: invitado|anfitrion] [segundos de juego 40]
# Por defecto en loopback; RED_EXTRA="-redphoton" usa Photon por UDP y RED_EXTRA="-redphoton -redwss" Photon por WebSocket (redes sin UDP).
# TODO=1 muestra todos los hitos (quedan en Logs/online/<prueba>/<quien>.txt). Necesita el player de Tools/Linux/probar_red_local.sh (metodo SP.EditorTools.ConstruirRedLocal.Construir).
P="$(cd "$(dirname "$0")/../.." && pwd)"; BIN="$P/Logs/redlocal/player/redlocal.x86_64"
p=${1:-201}; n=${2:-2}; fin=${3:-invitado}; seg=${4:-40}
D="$P/Logs/online/${p}_${n}_$fin${RED_ETIQUETA:-}"; rm -rf "$D"; mkdir -p "$D"; git -C "$P" log -1 --format=%h -- Assets/_Project/Scripts > "$D/commit"
quienes="anfitrion"; for ((i=1;i<n;i++)); do quienes="$quienes cliente$i"; done
for q in $quienes; do
  timeout $((seg+400)) "$BIN" -batchmode -nographics -logFile "$D/$q.log" -redcampana $q -redsalida "$D" -redpartida "$p" -redjugadores "$n" -redfin "$fin" -redjugar "$seg" $RED_EXTRA >/dev/null 2>&1 &
  sleep 1
done
wait
for q in $quienes; do echo "== $p $q: $(cat "$D/$q.txt" 2>/dev/null || echo 'FALLA sin resultado')" | { [ -n "$TODO" ] && cat || grep -E "^==|FALLA|EXCEPCION|RENDIMIENTO|RED |MUNDO|TIROS|dano hecho|anfitrion vuelve|victoria"; }; done
python3 "$P/Tools/Online/comparar_campana.py" "$D" 2>&1 | tail -4
