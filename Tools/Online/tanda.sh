#!/bin/bash
# Varias partidas de probar_campana.sh a la vez, sobre Photon (cada una tiene su sala). Uso: tanda.sh "203 2 invitado 12" "301 2 anfitrion 15" ...
cd "$(dirname "$0")/../.."; T=$(mktemp -d); i=0
export RED_EXTRA="${RED_EXTRA:--redphoton -redwss}" RED_ETIQUETA="${RED_ETIQUETA:-_photon}"
for a in "$@"; do Tools/Online/probar_campana.sh $a > $T/$i 2>&1 & i=$((i+1)); done; wait
for ((k=0;k<i;k++)); do cat $T/$k; done
