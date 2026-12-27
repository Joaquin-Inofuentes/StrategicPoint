#!/bin/sh
# Compila la simulacion del MOBA con el .NET que trae Unity y corre N partidas por fila (500 por defecto).
P="$(cd "$(dirname "$0")/../.." && pwd)"; U=${UNITY:-/opt/unity/Editor/Data}; S="$P/Assets/_Project/Scripts"
T=$(mktemp -d); trap 'rm -rf "$T"' EXIT
cp "$P/Tools/Moba/Arnes.cs" "$T/"
cat > "$T/Arnes.csproj" <<FIN
<Project Sdk="Microsoft.NET.Sdk">
 <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems></PropertyGroup>
 <ItemGroup>
  <Compile Include="$S/Moba/DatosMoba.cs;$S/Moba/MapaMoba.cs;$S/Moba/UnidadMoba.cs;$S/Moba/SimMoba*.cs;$S/Moba/BotMoba.cs;$S/Moba/NeutralesMoba.cs;$S/Ai/Goap/Planificador.cs;$S/Core/WaypointGraph.cs;Arnes.cs"/>
  <Reference Include="UnityEngine.CoreModule"><HintPath>$U/PlaybackEngines/LinuxStandaloneSupport/Variations/mono/Managed/UnityEngine.CoreModule.dll</HintPath></Reference>
  <Reference Include="UnityEngine.ScriptingModule"><HintPath>$U/PlaybackEngines/LinuxStandaloneSupport/Variations/mono/Managed/UnityEngine.ScriptingModule.dll</HintPath></Reference>
 </ItemGroup>
</Project>
FIN
"$U/DotNetSdk/dotnet" build "$T/Arnes.csproj" -c Release -v q --nologo -o "$T/bin" >"$T/build.log" 2>&1 || { grep error "$T/build.log" | head; exit 1; }
"$U/DotNetSdk/dotnet" "$T/bin/Arnes.dll" "${1:-500}"
