#!/bin/bash
# Uso: banco.sh [familia ...]   mide esas familias (o todas) sin abrir Unity. Compila en una carpeta temporal propia.
# Solo compila las Familia_*.cs cuyo atributo [FamiliaMil("nombre",...)] está entre las pedidas, más _Comun*.cs.
P="$(cd "$(dirname "$0")/../../../.." && pwd)"; S="$P/Assets/_Project/Scripts/Mil"; U=/opt/unity/Editor/Data
D=$U/DotNetSdk; CSC=$(ls $D/sdk/*/Roslyn/bincore/csc.dll | tail -1)
T=$(mktemp -d /tmp/bancogeo.XXXXXX); trap 'rm -rf "$T"' EXIT
args=(); fams=(); png=""; sig=0
for a in "$@"; do
  if [ $sig = 1 ]; then png="$a"; sig=0; continue; fi
  case $a in -img) sig=1;; -*) args+=("$a");; *) fams+=("$a");; esac
done
src=("$S/Comun/Modelo/ModeloMil.cs" "$S"/Geo/Modelo/*.cs "$S"/Geo/Vista/Nucleo/*.cs "$S/Geo/Editor/Medicion.cs" "$P/Docs/FASE_MIL/geo/banco/Banco.cs")
if [ ${#fams[@]} = 0 ]; then src+=("$S"/Geo/Vista/Familias/*.cs)
else
  for f in "${fams[@]}"; do
    m=$(grep -lF "[FamiliaMil(\"$f\"" "$S"/Geo/Vista/Familias/*.cs) || { echo "no hay clase con [FamiliaMil(\"$f\", ...)]"; exit 2; }
    src+=($m)
  done
  for c in "$S"/Geo/Vista/Familias/_Comun*.cs; do [ -f "$c" ] && src+=("$c"); done
fi
NS=$(ls -d $D/shared/Microsoft.NETCore.App/*/ | tail -1)
refs=(); for d in "$NS"System.*.dll "$NS"mscorlib.dll "$NS"netstandard.dll; do case $d in *Native*) ;; *) refs+=("-r:$d");; esac; done
refs+=("-r:$U/Managed/UnityEngine/UnityEngine.CoreModule.dll")
sal=$($D/dotnet "$CSC" -nologo -noconfig -nostdlib -langversion:9 -nowarn:1701,1702 -target:exe -out:"$T/banco.dll" "${refs[@]}" $(printf '%s\n' "${src[@]}" | sort -u) 2>&1)
if [ ! -f "$T/banco.dll" ]; then echo "$sal" | grep -E "error" | sed "s#$P/##" | head -30; exit 1; fi
cp "$U/Managed/UnityEngine/UnityEngine.CoreModule.dll" "$T/"
v=$(basename "$NS")
printf '{"runtimeOptions":{"tfm":"net%s","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' "${v%.*}" "$v" > "$T/banco.runtimeconfig.json"
[ -n "$png" ] && args+=(-img "$T/hoja.ppm")
$D/dotnet "$T/banco.dll" "$P/Assets/_Project/Resources/Mil/Geo/fichas" "${fams[@]}" "${args[@]}" || exit 1
[ -n "$png" ] && python3 -c 'import sys; from PIL import Image; Image.open(sys.argv[1]).save(sys.argv[2])' "$T/hoja.ppm" "$png" && echo "imagen: $png"
true
