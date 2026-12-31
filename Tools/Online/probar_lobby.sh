#!/bin/bash
# El lobby con cuatro procesos de verdad que tocan los botones (PruebaDeLobby.cs). Uso: probar_lobby.sh [etiqueta] [caida]
# Por defecto por sockets de esta maquina; RED_EXTRA="-redphoton -redwss" lo hace sobre Photon (requiere el SDK).
# Necesita el player: Tools/Linux/unity_cola.sh red -nographics -executeMethod SP.EditorTools.ConstruirRedLocal.Construir
P="$(cd "$(dirname "$0")/../.." && pwd)"; BIN="$P/Logs/redlocal/player/redlocal.x86_64"
D="$P/Logs/lobby/${1:-prueba}"; rm -rf "$D"; mkdir -p "$D"
C=$(head -c6 /dev/urandom | od -An -tx1 | tr -d " \n")   # canal y nombres propios: varias corridas a la vez (o en otra maquina) no se ven
abrir() { timeout 240 "$BIN" -batchmode -nographics -logFile "$D/$1${2:+_vuelta}.log" -redlobby "$1" -redsalida "$D" -redcanal "$C" ${2:+-redvuelta $2} $RED_EXTRA >/dev/null 2>&1; }
if [ "$2" = caida ]; then   # el creador se cae con uno adentro y otro por contestar
  RED_EXTRA="$RED_EXTRA -redcaida"; todos="anfitrion cliente1 cliente2"; for q in $todos; do abrir $q & sleep 1; done
else
todos="anfitrion cliente1 cliente1_vuelta cliente2 cliente3"
abrir anfitrion & sleep 1; abrir cliente2 & sleep 1; abrir cliente3 & sleep 1
{ abrir cliente1; abrir cliente1 2; } &   # cuando se cae, vuelve a abrirse con el mismo id
fi
wait
mal=0; for f in $todos; do echo "== $f"; cat "$D/$f.txt" 2>/dev/null || echo "FALLA sin resultado"; grep -q "^OK$" "$D/$f.txt" 2>/dev/null || mal=1; done
exit $mal
