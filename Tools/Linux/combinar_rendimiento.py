#!/usr/bin/env python3
"""Junta varias corridas de MedirEscenas: por escena, la MEDIANA de los p50 (el +15 % del plan) y el PEOR p95 (el tope de 16 ms,
asi repetir no lo afloja). Una escena que falto o fallo en cualquiera de las corridas queda sin numeros.
Uso: combinar_rendimiento.py <salida.tsv> <corrida1.tsv> <corrida2.tsv> ..."""
import statistics
import sys


def leer(ruta):
    filas = [l.split("\t") for l in open(ruta, encoding="utf-8").read().split("\n") if l and not l.startswith("#")]
    col = filas[0]
    i50, i95 = col.index("ms_p50"), col.index("ms_p95")
    r = {}
    for f in filas[1:]:
        try:
            a, b = float(f[i50]), float(f[i95])
        except (IndexError, ValueError):
            a = b = -1
        r[f[0]] = (a, b) if a >= 0 and b >= 0 else None
    return r


salida, entradas = sys.argv[1], sys.argv[2:]
corridas = [leer(r) for r in entradas]
escenas = []
for c in corridas:
    escenas += [e for e in c if e not in escenas]
with open(salida, "w", encoding="utf-8") as f:
    f.write("escenario\tms_p50\tms_p95\tcorridas_p50\n")
    for e in escenas:
        v = [c.get(e) for c in corridas]
        if any(x is None for x in v):
            f.write("%s\tsin medir en alguna corrida\n" % e)
            continue
        p50 = [x[0] for x in v]
        f.write("%s\t%.2f\t%.2f\t%s\n" % (e, statistics.median(p50), max(x[1] for x in v), "/".join("%.2f" % x for x in p50)))
