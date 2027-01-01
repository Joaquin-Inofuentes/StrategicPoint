#!/usr/bin/env python3
"""Ranking de los TIPOS de juego de mas de 600 lineas (suma de sus partials): lineas x commits x archivos que lo nombran.
Dependientes: archivos distintos que usan su nombre como palabra completa, sin comentarios ni cadenas.
Uso: ranking.py [--salida DIR]. Los commits se cuentan hasta refactor-base para que el orden no cambie con la fase."""
import argparse, os, re, subprocess
import metricas as m
import tipos

ap = argparse.ArgumentParser()
ap.add_argument("--salida", default="Docs/FASE_5")
a = ap.parse_args()
fs = [f for f in m.archivos(".") if m.es_juego(f)]
cod = {f: m.limpiar(m.leer(".", f)) for f in fs}
lineas = {f: m.leer(".", f).count("\n") for f in fs}
log = subprocess.check_output(["git", "log", "--format=@%H", "--name-only", "refactor-base", "--", m.CARPETA], text=True)
commits = {}
for trozo in log.split("@")[1:]:
    h, *rutas = trozo.split("\n")
    for r in rutas:
        commits.setdefault(r, set()).add(h)
palabras = {f: set(re.findall(r"\b\w+\b", c)) for f, c in cod.items()}
filas = []
for t, propios in tipos.agrupar(cod)[0].items():
    n = sum(lineas[f] for f in propios)
    if n <= 600:
        continue
    nombre = t.split(".")[-1]
    dep = sum(1 for g in fs if g not in propios and nombre in palabras[g])
    c = len(set().union(*(commits.get(f, set()) for f in propios)))
    filas.append((n * max(c, 1) * max(dep, 1), t, n, len(propios), c, dep, max(propios, key=lineas.get)))
filas.sort(reverse=True)
with open(os.path.join(a.salida, "ranking.tsv"), "w") as h:
    h.write("puesto\ttipo\tlineas\tarchivos\tcommits\tdependientes\tpuntaje\tarchivo_mayor\n")
    for i, (p, t, n, k, c, d, f) in enumerate(filas, 1):
        h.write("%d\t%s\t%d\t%d\t%d\t%d\t%d\t%s\n" % (i, t, n, k, c, d, p, f[len(m.CARPETA):]))
print(len(filas), "tipos")
for i, (p, t, n, k, c, d, f) in enumerate(filas[:15], 1):
    print(i, t, n, k, c, d)
print([(i, t) for i, (p, t, *_) in enumerate(filas, 1) if t.endswith(("TutorialManager", "GenericSfx", "AudioDirector"))])
