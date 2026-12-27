#!/bin/sh
# Uso (desde cualquier lado): previsualizar.sh --familias a,b [--png /ruta/salida.png] [--detalle] [--contra-todo]
# Compila las familias pedidas SIN Unity y muestra conteo (distintos/variantes/fallas) y una hoja de contactos.
# Solo compila las familias pedidas (mas las que pida --contra-todo), asi un archivo ajeno a medio escribir no molesta.
set -e
H=$(cd "$(dirname "$0")" && pwd); P=$(cd "$H/.." && pwd); R=$(cd "$P/../../../../.." && pwd)
U=/opt/unity/Editor/Data/DotNetSdk
CSC="$U/dotnet $(ls "$U"/sdk/*/Roslyn/bincore/csc.dll | tail -1)"
REF=$(ls -d "$U"/shared/Microsoft.NETCore.App/*/ | tail -1)
T=$(mktemp -d /tmp/milprev.XXXXXX); trap 'rm -rf "$T"' EXIT
fams=""; todo=0; prev=""
for a in "$@"; do [ "$prev" = "--familias" ] && fams="$a"; [ "$a" = "--contra-todo" ] && todo=1; prev="$a"; done
if [ -z "$fams" ] || [ $todo = 1 ]; then src=$(ls "$P"/Vista/Familias/*.cs 2>/dev/null)
else
  src=""
  for f in $(echo "$fams" | tr ',' ' '); do
    x=$(grep -l "FamiliaMil(\"$f\"" "$P"/Vista/Familias/*.cs | head -1); [ -n "$x" ] && src="$src $x"
  done
  src=$(echo $src | tr ' ' '\n' | sort -u)
fi
refs=""; for d in "$REF"System.*.dll "$REF"netstandard.dll "$REF"mscorlib.dll; do case "$d" in *Native*) ;; *) refs="$refs -r:$d";; esac; done
$CSC -nologo -noconfig -nostdlib+ -nowarn:CS1701,CS8019 -target:exe -out:"$T/prev.dll" $refs "$H/Stub.cs" "$H/Program.cs" \
  "$R/Assets/_Project/Scripts/Mil/Comun/Modelo/ModeloMil.cs" "$P"/Modelo/*.cs "$P/Vista/Plano.cs" "$P/Vista/ConstructorDePieza.cs" \
  "$P/Vista/RegistroDeFamilias.cs" "$P/Vista/Descriptor.cs" "$P/Vista/Calidad.cs" "$P/Vista/Conteo.cs" $src
v=$(basename "$REF")
printf '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' "$v" > "$T/prev.runtimeconfig.json"
$U/dotnet "$T/prev.dll" --fichas "$R/Assets/_Project/Resources/Mil/Prefabs/fichas" "$@"
