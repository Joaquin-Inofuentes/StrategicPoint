#!/usr/bin/env python3
"""Compila los ensamblados de Assets/ con el Roslyn de Unity, sin abrir el Editor.
Uso: compilar_sombra.py [--worktree DIR]. Toma referencias y defines de los .rsp del checkout principal."""
import glob, json, os, re, subprocess, sys, tempfile
MAIN = os.environ.get("SP_MAIN", "/home/user/StrategicPoint")
work = os.path.realpath(sys.argv[sys.argv.index("--worktree") + 1]) if "--worktree" in sys.argv else MAIN
U = "/opt/unity/Editor/Data/DotNetSdk"
CSC = [U + "/dotnet", sorted(glob.glob(U + "/sdk/*/Roslyn/bincore/csc.dll"))[-1]]
dags = sorted(glob.glob(MAIN + "/Library/Bee/artifacts/*E.dag"), key=os.path.getmtime)
dag = dags[-1]

# asmdef por carpeta (en el arbol que se compila)
asm = {}
for f in glob.glob(work + "/Assets/**/*.asmdef", recursive=True):
    asm[os.path.dirname(f)] = json.load(open(f, encoding="utf-8-sig"))["name"]
def dueno(cs):
    d = os.path.dirname(cs)
    while d.startswith(work + "/Assets"):
        if d in asm: return asm[d]
        d = os.path.dirname(d)
    return "Assembly-CSharp-Editor" if "/Editor/" in cs[len(work):] else "Assembly-CSharp"
fuentes = {}
for cs in glob.glob(work + "/Assets/**/*.cs", recursive=True):
    if any(p.endswith("~") or p.startswith(".") for p in cs[len(work):].split("/") if p): continue
    fuentes.setdefault(dueno(cs), []).append(cs)

rsp = {}
for n in fuentes:
    f = f"{dag}/{n}.rsp"
    if os.path.exists(f): rsp[n] = open(f, encoding="utf-8-sig").read().splitlines()
    else: print(f"[sombra] sin .rsp para {n}: se omite")
def deps(n):
    return {m for l in rsp[n] if l.startswith("-r") for m in rsp if re.search(r'[/"]' + re.escape(m) + r'(\.ref)?\.dll', l)} - {n}
orden, hecho = [], set()
def visitar(n):
    if n in hecho: return
    hecho.add(n)
    for d in deps(n): visitar(d)
    orden.append(n)
for n in rsp: visitar(n)

tmp = tempfile.mkdtemp(prefix="sombra_"); errores = 0
for n in orden:
    lineas = []
    for l in rsp[n]:
        if re.match(r'"?Assets/.*\.cs"?$', l) or l.startswith(("-out:", "-refout:", "-analyzer:", "/additionalfile:", "-additionalfile:")): continue
        for m in rsp:
            l = re.sub(r'"[^"]*/' + re.escape(m) + r'(\.ref)?\.dll"', f'"{tmp}/{m}.dll"', l)
        lineas.append(l)
    lineas.append(f'-out:"{tmp}/{n}.dll"')
    lineas += [f'"{cs}"' for cs in sorted(fuentes[n])]
    open(f"{tmp}/{n}.rsp", "w").write("\n".join(lineas))
    r = subprocess.run(CSC + ["-noconfig", f"@{tmp}/{n}.rsp"], cwd=MAIN, capture_output=True, text=True)
    err = [l for l in r.stdout.splitlines() if re.search(r"error [A-Z]+\d+", l)]
    if r.returncode:
        errores += 1
        print("\n".join(l.replace(work + "/", "") for l in (err or r.stdout.splitlines())[:40]))
        print(f"[sombra] FALLA {n}")
        break
print(f"[sombra] {len(orden)} ensamblados, {'CON ERRORES' if errores else 'OK'}")
import shutil; shutil.rmtree(tmp, ignore_errors=True)
sys.exit(1 if errores else 0)
