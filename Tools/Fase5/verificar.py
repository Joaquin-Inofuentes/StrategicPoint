#!/usr/bin/env python3
"""Verificacion rapida (N1), 20 lineas como mucho: compilacion, trinquete, guardia de diff y pruebas que tocan lo cambiado.
Uso: verificar.py [--pruebas]   (--pruebas corre ademas en Unity hasta 5 de las comprobaciones que leen lo tocado)"""
import os, re, subprocess, sys

AQUI = os.path.dirname(os.path.abspath(__file__))
os.chdir(os.path.join(AQUI, "../.."))
os.environ["PYTHONDONTWRITEBYTECODE"] = "1"
mal = []


def sh(*a):
    p = subprocess.run(a, capture_output=True, text=True)
    return p.returncode, (p.stdout + p.stderr).rstrip()


if os.path.isdir("Library/Bee/artifacts"):
    r, s = sh("python3", "Tools/Linux/compilar_sombra.py")
    errores = [l for l in s.split("\n") if re.search(r"error CS\d+", l)]
    print("compilacion: %s" % ("OK" if r == 0 and not errores else "%d errores (exit %d)" % (len(errores), r)))
    for l in errores[:3]:
        print(" ", l[-150:])
    if r or errores:
        mal.append("compilacion")
else:
    print("compilacion: NO VERIFICADA (falta Library: abrir Unity una vez)")
    mal.append("compilacion sin verificar")

r, s = sh("python3", "Tools/Fase5/trinquete.py")
lineas = s.split("\n")
for l in (lineas if len(lineas) <= 7 else lineas[:6] + lineas[-1:]):
    print(l[:170])
if r:
    mal.append("trinquete")

# Guardia: lo propio de la rama (sin lo que llega por uniones) mas lo que esta sin commitear.
_, hecho = sh("git", "log", "--first-parent", "--no-merges", "--name-status", "--format=", "refactor-base..HEAD")
_, suelto = sh("git", "status", "--porcelain", "--untracked-files=all")
cambios = [(l.split("\t")[0], l.split("\t")[-1]) for l in hecho.split("\n") if l]
cambios += [(l[:2].strip(), l[3:].split(" -> ")[-1].strip('"')) for l in suelto.split("\n") if l]
prohibidos = sorted({f for e, f in cambios if (f.endswith((".unity", ".prefab", ".asset")) and e[:1] not in ("A", "?"))
                     or (f.endswith(".meta") and e[:1] in ("M", "D", "R"))
                     or f.endswith("csc.rsp") or "/Photon/" in f})
print("guardia de diff: %s" % ("OK" if not prohibidos else "FALLA %d: %s" % (len(prohibidos), " ".join(prohibidos[:3]))))
if prohibidos:
    mal.append("guardia")

tocados = sorted({f for _, f in cambios if f.startswith("Assets/") and f.endswith(".cs")})
if tocados:
    _, ids = sh("python3", "Tools/Fase5/mapa_pruebas.py", *tocados)
    ids = [i for i in ids.split(",") if i]
    print("tocados %d .cs; pruebas que los nombran %d: %s" % (len(tocados), len(ids), ",".join(ids[:8])))
    if "--pruebas" in sys.argv:
        conocidas = open("Docs/FASE_5/antes/rojas_conocidas.txt").read().split()
        for i in [x for x in ids if re.match(r"(COH|TOT|MIL|UNI)-", x)][:5]:
            r, s = sh("Tools/Linux/unity_cola.sh", "f5-" + i, "-nographics", "-executeMethod", "SP.EditorTools.ChecksCoherencia.CorrerTodos", "-coh", i)
            rojas = re.findall(r"^\[Coherencia\] FALLA ([\w-]+)", open("Logs/cola/f5-%s.log" % i).read(), re.M)
            nuevas = [x for x in rojas if x not in conocidas]
            print("  %s: %s" % (i, "ROJA " + " ".join(nuevas) if nuevas else "OK" if r == 0 or rojas else "NO TERMINO"))
            if nuevas or (r and not rojas):
                mal.append(i)
else:
    print("sin .cs tocados")

print("VERIFICACION OK" if not mal else "VERIFICACION FALLA: " + ", ".join(mal))
sys.exit(1 if mal else 0)
