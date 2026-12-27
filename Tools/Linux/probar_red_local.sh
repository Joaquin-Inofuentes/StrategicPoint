#!/bin/bash
# Dos procesos de verdad (anfitrion y cliente, sin graficos) por sockets en loopback. Uso: probar_red_local.sh [partida...]  (1-7, 101-103)
# RED_EXTRA=-redphoton usa Photon en vez del loopback (requiere SP_FUSION y el SDK; sin probar).
P="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$P" || exit 1
"$P/Tools/Linux/unity_cola.sh" redlocal_build -nographics -executeMethod SP.EditorTools.ConstruirRedLocal.Construir || exit 1
BIN="$P/Logs/redlocal/player/redlocal.x86_64"; mal=0
for partida in "${@:-2 101}"; do
  for p in $partida; do
    D="$P/Logs/redlocal/$p"; rm -rf "$D"; mkdir -p "$D"
    for q in anfitrion cliente; do
      timeout 700 "$BIN" -batchmode -nographics -logFile "$D/$q.log" -redlocal $q -redsalida "$D" -redpartida "$p" $RED_EXTRA & eval "pid_$q=\$!"
      sleep 1
    done
    wait "$pid_anfitrion"; a=$?; wait "$pid_cliente"; c=$?
    python3 - "$D" "$p" "$a" "$c" <<'PY' || mal=1
import sys, os
d, partida, a, c = sys.argv[1:]
def leer(n):
    r = os.path.join(d, n)
    return open(r).read().split('\n') if os.path.exists(r) else []
h = dict(l.split() for l in leer('anfitrion_fotos.txt') if l)
k = [l.split() for l in leer('cliente_fotos.txt') if l]
distintas = sum(1 for n, x in k if h.get(n) != x)
ra, rc = ''.join(leer('anfitrion.txt')), ''.join(leer('cliente.txt'))
ok = a == '0' and c == '0' and ra.startswith('OK') and rc.startswith('OK') and k and distintas == 0
print(f"{'OK   ' if ok else 'FALLA'} partida {partida}: anfitrion [{ra}] cliente [{rc}] fotos del anfitrion {len(h)}, recibidas {len(k)}, distintas entre procesos {distintas}")
sys.exit(0 if ok else 1)
PY
  done
done
exit $mal
