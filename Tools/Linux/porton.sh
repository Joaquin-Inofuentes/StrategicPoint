#!/bin/bash
# Porton de integracion: compila, corre suite, coherencia y ChecksTotal, y resume leyendo Logs/cola/*.log (Unity borra Temp/ al salir).
# Uso: porton.sh <etiqueta> [--guardar]     --guardar reescribe la linea base con lo medido (despues de revisarlo).
# Sale con 1 si algo empeora respecto de Docs/FASE_TOTAL/linea_base.tsv o si la corrida ensucia el repositorio.
P="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$P" || exit 2
e=$1; guardar=$2
[ -n "$e" ] || { echo "uso: porton.sh <etiqueta> [--guardar]"; exit 2; }
BASE=Docs/FASE_TOTAL/linea_base.tsv
L=Logs/cola; mkdir -p "$L"
medido=$L/$e-medido.tsv; : > "$medido"
mal=()
antes=$(git status --porcelain)

correr() { local t=$1; shift; rm -f "$L/$e-$t.log"; XVFB= Tools/Linux/unity_cola.sh "$e-$t" -nographics "$@" >/dev/null; }

echo "== compilacion"
correr compila -quit; r=$?
cs=$(grep -hE "error CS[0-9]+" "$L/$e-compila.log" 2>/dev/null | sort -u)
ncs=$(printf '%s' "$cs" | grep -c .)
printf 'errores_cs\t%s\n' "$ncs" >> "$medido"
echo "errores CS: $ncs"; [ -n "$cs" ] && echo "$cs"
if [ $r != 0 ] || [ "$ncs" != 0 ]; then echo "PORTON FALLA: no compila (exit $r); no se corren las pruebas"; exit 1; fi

echo "== suite"
correr suite -executeMethod SP.EditorTools.HeadlessTestRunner.RunAll; r=$?
fallas=$(awk '/^\[TEST FALLIDO\]/{f=1;next} f && /^UnityEngine/{exit} f && /^  - /{sub(/^  - /,""); print}' "$L/$e-suite.log" | tr '\t' ' ')
if [ $r = 0 ]; then echo "suite: OK"
elif [ -n "$fallas" ]; then
  echo "suite: $(printf '%s\n' "$fallas" | wc -l) checks fallidos"; printf '%s\n' "$fallas" | sed 's/^/  - /'
  # Se compara sin el detalle ni los numeros medidos: "(157 de 144)" y "(150 de 143)" son la misma falla.
  printf '%s\n' "$fallas" | sed -E 's/ :: .*//; s/[0-9]+ de [0-9]+/N de N/; s/^/suite_falla\t/' >> "$medido"
else
  echo "suite: NO TERMINO (exit $r), ver $L/$e-suite.log"; printf 'suite_falla\tNO TERMINO\n' >> "$medido"
fi

echo "== coherencia"
correr coh -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos; r=$?
total=$(grep -cE "^\[Coherencia\] (OK|FALLA)" "$L/$e-coh.log")
rojas=$(grep -E "^\[Coherencia\] FALLA" "$L/$e-coh.log" | sed 's/^\[Coherencia\] FALLA //')
nrojas=$(printf '%s' "$rojas" | grep -c .)
echo "coherencia: $total comprobaciones, $nrojas fallas"
[ -n "$rojas" ] && printf '%s\n' "$rojas" | cut -c1-300 | sed 's/^/  FALLA /'
printf 'coh_total\t%s\n' "$total" >> "$medido"
[ -n "$rojas" ] && printf '%s\n' "$rojas" | sed -E 's/[: ].*//; s/^/coh_falla\t/' >> "$medido"
if [ "$total" = 0 ] || { [ $r != 0 ] && [ "$nrojas" = 0 ]; }; then mal+=("coherencia no termino (exit $r)"); fi

echo "== ChecksTotal"
rm -f Logs/total_checks.tsv
correr total -executeMethod SP.EditorTools.ChecksTotal.CorrerTodos; r=$?
if [ -f Logs/total_checks.tsv ]; then
  ttot=$(tail -n +2 Logs/total_checks.tsv | wc -l)
  trojas=$(awk -F'\t' 'NR>1 && $2=="FALLA"' Logs/total_checks.tsv)
  echo "total: $ttot comprobaciones, $(printf '%s' "$trojas" | grep -c .) fallas"
  [ -n "$trojas" ] && printf '%s\n' "$trojas" | cut -f1,4 | cut -c1-300 | sed 's/^/  FALLA /'
  printf 'tot_total\t%s\n' "$ttot" >> "$medido"
  [ -n "$trojas" ] && printf '%s\n' "$trojas" | cut -f1 | sed 's/^/tot_falla\t/' >> "$medido"
else mal+=("ChecksTotal no escribio Logs/total_checks.tsv (exit $r)"); fi

echo "== repositorio"
sucio=$(comm -13 <(printf '%s\n' "$antes" | sort) <(git status --porcelain | sort) | grep .)
if [ -n "$sucio" ]; then echo "la corrida ensucio el repositorio:"; echo "$sucio"; mal+=("repositorio sucio"); else echo "sin cambios nuevos"; fi

if [ "$guardar" = "--guardar" ]; then
  { echo "# Linea base del porton (Tools/Linux/porton.sh <etiqueta> --guardar). clave<TAB>valor"; cat "$medido"; } > "$BASE"
  echo "linea base guardada en $BASE"
fi

if [ ! -f "$BASE" ]; then mal+=("falta $BASE")
else
  # Fallas nuevas: las que no estaban en la base.
  while IFS=$'\t' read -r k v; do
    case $k in *_falla) grep -qxF "$k"$'\t'"$v" "$BASE" || mal+=("falla nueva: $v") ;; esac
  done < "$medido"
  # Comprobaciones que desaparecen tambien son empeorar.
  for k in coh_total tot_total; do
    a=$(awk -F'\t' -v k=$k '$1==k{print $2}' "$BASE"); b=$(awk -F'\t' -v k=$k '$1==k{print $2}' "$medido")
    [ "${b:-0}" -lt "${a:-0}" ] && mal+=("$k bajo de $a a ${b:-0}")
  done
fi

echo "== resultado"
if [ ${#mal[@]} = 0 ]; then echo "PORTON OK (igual o mejor que la linea base)"; exit 0; fi
printf 'PORTON FALLA: %s\n' "${mal[@]}"; exit 1
