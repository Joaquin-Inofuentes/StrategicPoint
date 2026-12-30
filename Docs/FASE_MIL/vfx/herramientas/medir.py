#!/usr/bin/env python3
"""Mide sin Unity (CPU, orientativo; la cuenta oficial es MIL-VFX-CONTEO).
Uso: medir.py [familia...]   Sin argumentos: todo el catalogo.
Compila Modelo + Vista pura + familias. Una familia ajena que no compila se excluye sola."""
import glob, os, re, shutil, subprocess, sys, tempfile
AQUI = os.path.dirname(os.path.abspath(__file__))
RAIZ = os.path.abspath(os.path.join(AQUI, "..", "..", "..", ".."))
U = "/opt/unity/Editor/Data"
DOTNET = U + "/DotNetSdk/dotnet"
CSC = glob.glob(U + "/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll")[0]
RT = sorted(glob.glob(U + "/DotNetSdk/shared/Microsoft.NETCore.App/*"))[-1]
CORE = U + "/Managed/UnityEngine/UnityEngine.CoreModule.dll"
M = RAIZ + "/Assets/_Project/Scripts/Mil"
pedidas = sys.argv[1:]
fuentes = [M + "/Comun/Modelo/ModeloMil.cs"] + glob.glob(M + "/Vfx/Modelo/*.cs")
fuentes += [f for f in glob.glob(M + "/Vfx/Vista/*.cs") if os.path.basename(f) not in ("NucleoMil.cs", "LienzoNucleo.cs", "FamiliaFx.Juego.cs")]
familias = sorted(glob.glob(M + "/Vfx/Vista/Familias/*.cs"))

def propia(f):
    t = open(f, encoding="utf-8-sig").read()
    return any(f'FamiliaMil("{p}"' in t for p in pedidas)

tmp = tempfile.mkdtemp(prefix="milarnes_")
try:
    shutil.copy(AQUI + "/Arnes.cs.txt", tmp + "/Arnes.cs")
    refs = [f'-r:"{d}"' for d in glob.glob(RT + "/*.dll")
            if os.path.basename(d).startswith(("System.", "netstandard", "mscorlib", "Microsoft.Win32")) and not os.path.basename(d).endswith(".Native.dll")]
    excluidas = []
    while True:
        args = ["-noconfig", "-nostdlib", "-nologo", "-target:exe", "-optimize+", "-nowarn:1701,1702",
                f'-out:"{tmp}/MilArnes.dll"', f'-r:"{CORE}"'] + refs + [f'"{f}"' for f in fuentes + familias + [tmp + "/Arnes.cs"]]
        open(tmp + "/a.rsp", "w").write("\n".join(args))
        r = subprocess.run([DOTNET, CSC, "@" + tmp + "/a.rsp"], capture_output=True, text=True)
        if r.returncode == 0: break
        errores = [l for l in r.stdout.splitlines() if ": error " in l]
        malas = {f for f in familias for l in errores if l.startswith(f + "(")}
        ajenas = [f for f in malas if not propia(f)] if pedidas else []
        if ajenas and not any(not l.startswith(tuple(a + "(" for a in ajenas)) for l in errores):
            excluidas += ajenas; familias = [f for f in familias if f not in ajenas]; continue
        print("\n".join(l.replace(RAIZ + "/", "") for l in (errores or r.stdout.splitlines())[:30]))
        sys.exit("NO COMPILA")
    for f in excluidas: print("aviso: excluida (no compila):", os.path.basename(f))
    shutil.copy(CORE, tmp)
    v = os.path.basename(RT)
    open(tmp + "/MilArnes.runtimeconfig.json", "w").write('{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' % v)
    sys.exit(subprocess.run([DOTNET, tmp + "/MilArnes.dll", RAIZ] + pedidas, timeout=900).returncode)
finally:
    shutil.rmtree(tmp, ignore_errors=True)
