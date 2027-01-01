#!/usr/bin/env python3
"""Ranking de los archivos de juego de mas de 600 lineas: lineas x commits que lo tocaron x archivos que dependen de sus tipos.
Uso: ranking.py [--salida DIR]. Los commits se cuentan hasta refactor-base para que el orden no cambie con la fase."""
import argparse, collections, os, re, subprocess
import metricas as m

ap = argparse.ArgumentParser()
ap.add_argument("--salida", default="Docs/FASE_5")
a = ap.parse_args()
fs = [f for f in m.archivos(".") if m.es_juego(f)]
cod = {f: m.limpiar(m.leer(".", f)) for f in fs}
lineas = {f: m.leer(".", f).count("\n") for f in fs}
log = subprocess.check_output(["git", "log", "--format=", "--name-only", "refactor-base", "--", m.CARPETA], text=True)
commits = collections.Counter(log.split("\n"))
# Solo tipos de primer nivel: los anidados (Paso, Estado...) tienen nombres comunes e inflan los dependientes.
NIVEL1 = re.compile(r"^(?: {4})?(?! )[a-z ]*?\b(?:class|struct|interface|enum)\s+([A-Z]\w{2,})", re.M)
declara = {f: set(NIVEL1.findall(cod[f])) for f in fs}
palabras = {f: set(re.findall(r"\b[A-Z]\w+\b", c)) for f, c in cod.items()}
filas = []
for f in fs:
    if lineas[f] <= 600:
        continue
    propios = declara[f]
    dep = sum(1 for g in fs if g != f and not (declara[g] & propios) and palabras[g] & propios)
    filas.append((lineas[f] * max(commits[f], 1) * max(dep, 1), f, lineas[f], commits[f], dep))
filas.sort(reverse=True)
with open(os.path.join(a.salida, "ranking.tsv"), "w") as h:
    h.write("puesto\tarchivo\tlineas\tcommits\tdependientes\tpuntaje\n")
    for i, (p, f, l, c, d) in enumerate(filas, 1):
        h.write("%d\t%s\t%d\t%d\t%d\t%d\n" % (i, f[len(m.CARPETA):], l, c, d, p))
print(len(filas), "archivos")
for p, f, l, c, d in filas[:20]:
    print(f[len(m.CARPETA):], l, c, d)
