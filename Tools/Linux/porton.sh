#!/bin/bash
# Porton de integracion: compila, corre suite, coherencia y ChecksTotal, y resume leyendo Logs/cola/*.log (Unity borra Temp/ al salir).
# Uso: porton.sh <etiqueta> [--rapido | --guardar | --rendimiento]
#   sin opcion  completa (integracion): todas las pruebas y ChecksTotal.
#   --rapido    porton de cada rama: saltea las de Docs/FASE_TOTAL/coherencia_lentas.txt y ChecksTotal (ya van dentro de coherencia).
#   --rendimiento  mide el commit base y HEAD en esta maquina (rendimiento.py, varias horas; reanudable: repetir la orden) y corre TOT-REN-MEDIANA. Nada mas.
#   --guardar   reescribe la linea base con lo medido (solo completa, despues de revisarlo).
# Sale con 1 si hay una roja que no esta en Docs/FASE_TOTAL/linea_base.tsv, si desaparecen pruebas o si la corrida ensucia el repositorio.
P="$(cd "$(dirname "$0")/../.." && pwd)"; cd "$P" || exit 2
e=$1; opcion=$2
[ -n "$e" ] || { echo "uso: porton.sh <etiqueta> [--rapido | --guardar | --rendimiento]"; exit 2; }
case $opcion in ""|--rapido|--guardar|--rendimiento) ;; *) echo "opcion desconocida: $opcion"; exit 2 ;; esac
rapido=(); [ "$opcion" = --rapido ] && rapido=(-rapida)
inicio=$(date +%s)
BASE=Docs/FASE_TOTAL/linea_base.tsv
L=Logs/cola; mkdir -p "$L"
medido=$L/$e-medido.tsv; : > "$medido"
mal=()
antes=$(git status --porcelain)

# Quien ensucia: cada etapa anota lo que aparecio durante ella; dentro de coherencia y ChecksTotal, RastroDeArchivos nombra la prueba.
rastro=$L/$e-ensuciados.tsv; : > "$rastro"; rm -f Logs/ensuciados.tsv
sucios() { git -c core.quotepath=off status --porcelain --untracked-files=all | cut -c4- | tr -d '"' | sort; }
correr() {
  local t=$1 previos r; shift; rm -f "$L/$e-$t.log" Logs/ensuciados.tsv; previos=$(sucios)
  # pantalla=1: con dispositivo grafico (Xvfb); si no, sin graficos.
  if [ "$pantalla" = 1 ]; then XVFB=1 Tools/Linux/unity_cola.sh "$e-$t" "$@" >/dev/null; r=$?
  else XVFB= Tools/Linux/unity_cola.sh "$e-$t" -nographics "$@" >/dev/null; r=$?; fi
  [ -f Logs/ensuciados.tsv ] && sed "s/^/$t\t/" Logs/ensuciados.tsv >> "$rastro"
  comm -13 <(printf '%s\n' "$previos") <(sucios) | grep . | sed "s/^/$t\t-\tetapa\t/" >> "$rastro"
  return $r
}

echo "== compilacion"
correr compila -quit; r=$?
cs=$(grep -hE "error CS[0-9]+" "$L/$e-compila.log" 2>/dev/null | sort -u)
ncs=$(printf '%s' "$cs" | grep -c .)
printf 'errores_cs\t%s\n' "$ncs" >> "$medido"
echo "errores CS: $ncs"; [ -n "$cs" ] && echo "$cs"
if [ $r != 0 ] || [ "$ncs" != 0 ]; then echo "PORTON FALLA: no compila (exit $r); no se corren las pruebas"; exit 1; fi

# Plan §13: medicion por escena. Las de Dominio y Bandera necesitan Xvfb (con -nographics el editor cae con SIGSEGV), igual que las mide rendimiento.
if [ "$opcion" = --rendimiento ]; then
  echo "== rendimiento"
  seguidos=$(git ls-files --others --exclude-standard Registros Assets | sort)
  python3 -I Tools/Linux/rendimiento.py || mal+=("la medicion no quedo completa")
  correr coh -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh TOT-REN-MEDIANA; r=$?
  grep -E "^\[Coherencia\] (OK|FALLA)" "$L/$e-coh.log" | tr ';' '\n' | cut -c1-200
  [ $r = 0 ] || mal+=("TOT-REN-MEDIANA en rojo")
  # Jugar en el Editor reescribe materiales y deja registros de sesion: se devuelve lo que ensucio ESTA medicion.
  comm -13 <(printf '%s\n' "$antes" | grep '^ M' | cut -c4- | tr -d '"' | sort) <(git diff --name-only -- Assets Registros | sort) | while read -r f; do git checkout -q -- "$f"; done
  comm -13 <(printf '%s\n' "$seguidos") <(git ls-files --others --exclude-standard Registros Assets | sort) | while read -r f; do [ -n "$f" ] && rm -f "$f"; done
  echo "== resultado ($(( $(date +%s) - inicio )) s)"
  if [ ${#mal[@]} = 0 ]; then echo "RENDIMIENTO OK"; exit 0; fi
  printf 'RENDIMIENTO FALLA: %s\n' "${mal[@]}"; exit 1
fi

rm -f Logs/rendimiento/medido.txt Logs/tut_jugar.commit   # ninguna corrida juzga con una medicion o partida vieja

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

# TOT-TUT-02B: los tutoriales se juegan en Play (~6 min) antes de la coherencia; con pantalla, porque bandera cierra el Editor sin ella. Los fallos los juzga esa prueba.
if [ "$opcion" != --rapido ]; then
  echo "== tutoriales jugados"
  seguidos=$(git ls-files --others --exclude-standard Registros | sort)
  pantalla=1 correr tutj -executeMethod SP.EditorTools.JugarTutoriales.Jugar -tutjugar -tutsolo moba,rts,bandera,moto,lancha,artillero,vias,temporal,bestiario,poligono; r=$?
  # Las partidas de RTS y bandera dejan su registro de sesion: se saca el que escribio esta etapa.
  comm -13 <(printf '%s\n' "$seguidos") <(git ls-files --others --exclude-standard Registros | sort) | while read -r f; do [ -n "$f" ] && rm -f "$f"; done
  echo "exit $r; pasos OK: $(grep -cP '\tOK\t' Logs/tut_jugar.tsv 2>/dev/null)"
fi

echo "== coherencia"
correr coh -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos "${rapido[@]}"; r=$?
total=$(grep -cE "^\[Coherencia\] (OK|FALLA)" "$L/$e-coh.log")
rojas=$(grep -E "^\[Coherencia\] FALLA" "$L/$e-coh.log" | sed 's/^\[Coherencia\] FALLA //')
nrojas=$(printf '%s' "$rojas" | grep -c .)
salteadas=$(grep -oE "^\[Coherencia\] salteadas [0-9]+" "$L/$e-coh.log" | grep -oE "[0-9]+$"); salteadas=${salteadas:-0}
echo "coherencia: $total comprobaciones, $nrojas fallas$([ "$salteadas" != 0 ] && echo ", $salteadas lentas salteadas")"
[ -n "$rojas" ] && printf '%s\n' "$rojas" | cut -c1-300 | sed 's/^/  FALLA /'
printf 'coh_total\t%s\n' "$((total + salteadas))" >> "$medido"
[ -n "$rojas" ] && printf '%s\n' "$rojas" | sed -E 's/[: ].*//; s/^/coh_falla\t/' >> "$medido"
if [ "$total" = 0 ] || { [ $r != 0 ] && [ "$nrojas" = 0 ]; }; then mal+=("coherencia no termino (exit $r)"); fi

if [ "$opcion" != --rapido ]; then
echo "== ChecksTotal"
rm -f Logs/total_checks.tsv
correr total -executeMethod SP.EditorTools.ChecksTotal.CorrerTodos; r=$?
if [ -f Logs/total_checks.tsv ]; then
  ttot=$(tail -n +2 Logs/total_checks.tsv | wc -l)
  trojas=$(awk -F'\t' 'NR>1 && $2=="FALLA"' Logs/total_checks.tsv)
  echo "total: $ttot comprobaciones, $(printf '%s' "$trojas" | grep -c .) fallas"
  [ -n "$trojas" ] && printf '%s\n' "$trojas" | cut -f1,4 | cut -c1-300 | sed 's/^/  FALLA /'
  printf 'tot_total\t%s\n' "$ttot" >> "$medido"
  [ -n "$trojas" ] && printf '%s\n' "$trojas" | cut -f1 | sed -E 's/[: ].*//; s/^/tot_falla\t/' >> "$medido"
else mal+=("ChecksTotal no escribio Logs/total_checks.tsv (exit $r)"); fi
fi

echo "== trinquete de la fase 5"
PYTHONDONTWRITEBYTECODE=1 python3 Tools/Fase5/trinquete.py || mal+=("trinquete de la fase 5")

echo "== repositorio"
sucio=$(comm -13 <(printf '%s\n' "$antes" | sort) <(git status --porcelain | sort) | grep .)
if [ -n "$sucio" ]; then
  echo "la corrida ensucio el repositorio (archivo <- responsable):"
  printf '%s\n' "$sucio" | cut -c4- | tr -d '"' | while read -r f; do
    quien=$(awk -F'\t' -v f="$f" '$4==f && $2!="-"{print $2 " (" $3 ")"} ' "$rastro" | sort -u | tr '\n' ' ')
    [ -n "$quien" ] || quien="sin prueba identificada, etapa $(awk -F'\t' -v f="$f" '$4==f{print $1; exit}' "$rastro")"
    echo "  $f <- $quien"
  done
  mal+=("repositorio sucio")
else echo "sin cambios nuevos"; fi

# Linea base: clave<TAB>id<TAB>dueña<TAB>commit para las rojas conocidas; clave<TAB>valor para los totales.
if [ "$opcion" = --guardar ]; then
  previa=$(cat "$BASE" 2>/dev/null); hoy=$(git rev-parse --short HEAD)
  vistas=" "
  { echo "# Linea base del porton. Rojas conocidas: clave<TAB>id<TAB>dueña<TAB>roja desde el commit. Solo entran pruebas NUEVAS que miden"
    echo "# un umbral del plan todavia no alcanzado, con dueña asignada. Se regenera con porton.sh <etiqueta> --guardar (respeta dueña y commit)."
    while IFS=$'\t' read -r k v; do
      case $k in
        # La misma prueba sale en coherencia y en ChecksTotal: se anota una sola vez.
        *_falla) case "$vistas" in *" $v "*) continue ;; esac; vistas="$vistas$v "
                 claves="$k"; case $k in coh_falla|tot_falla) claves="coh_falla|tot_falla" ;; esac
                 fila=$(printf '%s\n' "$previa" | awk -F'\t' -v c="$claves" -v v="$v" '$1 ~ "^("c")$" && $2==v{print; exit}')
                 if [ -n "$fila" ]; then echo "$fila"; else printf '%s\t%s\t%s\t%s\n' "$k" "$v" "SIN-DUEÑA" "$hoy"; fi ;;
        *) printf '%s\t%s\n' "$k" "$v" ;;
      esac
    done < "$medido"; } > "$BASE"
  echo "linea base guardada en $BASE"
fi

echo "== rojas conocidas"
if [ ! -f "$BASE" ]; then mal+=("falta $BASE")
else
  # Falla nueva = roja que no esta listada (una prueba puede estar listada como coh_falla y verse tambien en ChecksTotal).
  while IFS=$'\t' read -r k v; do
    case $k in *_falla)
      claves="$k"; case $k in coh_falla|tot_falla) claves="coh_falla|tot_falla" ;; esac
      awk -F'\t' -v c="$claves" -v v="$v" '$1 ~ "^("c")$" && $2==v{ok=1} END{exit !ok}' "$BASE" || mal+=("roja no listada: $v") ;;
    esac
  done < "$medido"
  # Las listadas que ya pasan se avisan (no fallan): hay que sacarlas de la lista.
  while IFS=$'\t' read -r k v duena desde; do
    case $k in *_falla)
      if grep -qF $'\t'"$v" "$medido"; then echo "  sigue roja: $v (dueña $duena, desde $desde)"
      elif [ "$opcion" != --rapido ]; then echo "  YA NO FALLA: $v (dueña $duena): sacarla de $BASE"; fi ;;
    esac
  done < "$BASE"
  # Comprobaciones que desaparecen tambien son empeorar.
  for k in coh_total tot_total; do
    [ "$opcion" = --rapido ] && [ $k = tot_total ] && continue
    a=$(awk -F'\t' -v k=$k '$1==k{print $2}' "$BASE"); b=$(awk -F'\t' -v k=$k '$1==k{print $2}' "$medido")
    [ "${b:-0}" -lt "${a:-0}" ] && mal+=("$k bajo de $a a ${b:-0}")
  done
fi

echo "== resultado ($(( $(date +%s) - inicio )) s)"
if [ ${#mal[@]} = 0 ]; then echo "PORTON OK (igual o mejor que la linea base)"; exit 0; fi
printf 'PORTON FALLA: %s\n' "${mal[@]}"; exit 1
