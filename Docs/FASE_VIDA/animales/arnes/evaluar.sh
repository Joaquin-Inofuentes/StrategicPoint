#!/bin/bash
# Uso: bash Docs/FASE_VIDA/animales/arnes/evaluar.sh <familia> [familia2 ...]   (o "todo")
# Compila el nucleo actual + todas las familias que compilen contra un UnityEngine simulado y corre el EvaluadorAnimales real.
# Salida: 0 sin problemas, 1 hay problemas en lo pedido, 2 no se pudo medir. Puede correr en paralelo (maximo 3 a la vez, el resto espera).
set -u
[ $# -ge 1 ] || { echo "uso: evaluar.sh <familia> [familia2 ...]"; exit 2; }
AQUI="$(cd "$(dirname "$0")" && pwd)"
RAIZ="${SP_RAIZ:-$(cd "$AQUI/../../../.." && pwd)}"
S="$RAIZ/Assets/_Project/Scripts"
U=/opt/unity/Editor/Data
CSC=$(ls $U/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll | tail -1)
NET=$(ls -d $U/NetCoreRuntime/shared/Microsoft.NETCore.App/* | tail -1)
DOTNET=$U/NetCoreRuntime/dotnet

T=$(mktemp -d "${TMPDIR:-/tmp}/arnes_vida.XXXXXX") || exit 2
trap 'rm -rf "$T"' EXIT

# turno: 3 cupos. La fila (un solo lock) hace que entren mas o menos por orden de llegada.
exec 8>>/tmp/arnes_vida_fila.lock
flock -n 8 || { echo "[arnes] esperando turno..."; flock 8; }
libre=""
while [ -z "$libre" ]; do
  for i in 1 2 3; do
    exec 9>>"/tmp/arnes_vida_cupo$i.lock"
    flock -n 9 && { libre=$i; break; }
  done
  [ -n "$libre" ] || sleep 0.3
done
exec 8>&-
inicio=$SECONDS

# foto de las fuentes (otros autores estan escribiendo)
mkdir -p "$T/src/familias" "$T/fichas"
cp "$S/Vida/Comun/ContratosVida.cs" "$S/Vida/Comun/Modelo/ModeloVida.cs" "$S/Enemigos/MallaProcedural.cs" \
   "$S/Vida/Animales/Editor/EvaluadorAnimales.cs" "$S"/Vida/Animales/Modelo/*.cs "$S"/Vida/Animales/Vista/*.cs "$S"/Vida/Animales/Vista/Esqueletos/*.cs \
   "$AQUI/UnityStubs.cs" "$AQUI/Programa.cs" "$T/src/" || exit 2
cp "$S"/Vida/Animales/Vista/Familias/*.cs "$T/src/familias/"
cp "$RAIZ"/Assets/_Project/Resources/Vida/Animales/fichas/*.txt "$T/fichas/"

{
  echo "-nologo -nostdlib -nowarn:CS0436,CS0108,CS0109,CS0162,CS0168,CS0219,CS8632 -out:\"$T/arnes.dll\""
  for f in "$NET"/System*.dll "$NET"/netstandard.dll "$NET"/mscorlib.dll; do case $f in *Native*) ;; *) [ -f "$f" ] && echo "-r:\"$f\"";; esac; done
} > "$T/base.rsp"

excluidas=""
for vuelta in $(seq 1 60); do
  { cat "$T/base.rsp"; ls "$T"/src/*.cs "$T"/src/familias/*.cs 2>/dev/null | sed 's/.*/"&"/'; } > "$T/todo.rsp"
  salida=$("$U/DotNetSdk/dotnet" "$CSC" -noconfig "@$T/todo.rsp" 2>&1) && break
  malas=$(echo "$salida" | grep -oE "src/familias/[^(]+\.cs\([0-9]+,[0-9]+\): error" | sed -E 's#src/familias/([^(]+)\(.*#\1#' | sort -u)
  if [ -z "$malas" ]; then
    echo "[arnes] NO COMPILA (error fuera de las familias: nucleo o arnes)"; echo "$salida" | grep error | sed "s#$T/src/##" | head -20; exit 2
  fi
  for m in $malas; do
    nombre=$(basename "$m" .cs); nombre=${nombre#Familia_}
    for p in "$@"; do
      if [ "${nombre,,}" = "${p,,}" ]; then
        echo "[arnes] TU familia no compila ($m):"; echo "$salida" | grep "$m" | sed "s#$T/src/familias/##" | head -20
        echo "[arnes] (si falta algo de UnityEngine en el simulado, esta en $AQUI/UnityStubs.cs: avisalo)"; exit 2
      fi
    done
    excluidas="$excluidas $m"; rm -f "$T/src/familias/$m"
  done
done
[ -f "$T/arnes.dll" ] || { echo "[arnes] no se pudo compilar"; exit 2; }
[ -n "$excluidas" ] && echo "[arnes] excluidas porque no compilan (no se comparan):$excluidas"

printf '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' "$(basename "$NET")" > "$T/arnes.runtimeconfig.json"
timeout 900 "$DOTNET" "$T/arnes.dll" "$T/fichas" "$@"
r=$?
echo "[arnes] tardo $((SECONDS - inicio)) s (sin contar la espera)"
[ $r -gt 1 ] && { echo "[arnes] la medicion fallo (codigo $r)"; exit 2; }
exit $r
