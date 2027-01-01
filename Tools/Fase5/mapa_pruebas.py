#!/usr/bin/env python3
"""Mapa prueba -> archivo de juego, por los tipos y rutas .cs que nombra cada [Coherencia] o metodo de la suite.
Uso: mapa_pruebas.py            reescribe Docs/FASE_5/mapa_pruebas.tsv (archivo, pruebas, inspeccion)
     mapa_pruebas.py ARCHIVO... lista las pruebas que tocan esos archivos"""
import collections, re, sys
import metricas as m

SALIDA = "Docs/FASE_5/mapa_pruebas.tsv"
if len(sys.argv) > 1:
    filas = dict((l.split("\t")[0], l.rstrip("\n").split("\t")[1:]) for l in open(SALIDA) if not l.startswith("#"))
    ids = sorted({i for f in sys.argv[1:] for i in filas.get(f, [""])[0].split(",") if i})
    print(",".join(ids))
    sys.exit()

todos = m.archivos(".")
juego = [f for f in todos if m.es_juego(f)]
dueno = collections.defaultdict(set)
for f in juego:
    for t in m.TIPO.findall(m.limpiar(m.leer(".", f))):
        if len(t) > 2:
            dueno[t].add(f)
# Un nombre declarado en muchos archivos (anidados repetidos) no identifica a ninguno.
dueno = {t: v for t, v in dueno.items() if len(v) <= 8}
mapa, lee = collections.defaultdict(set), collections.defaultdict(set)
for f in todos:
    if "/Editor/" not in f or not f.startswith(m.CARPETA):
        continue
    crudo = m.leer(".", f)
    # Cada trozo va de una declaracion de prueba a la siguiente.
    cortes = [(x.start(), x.group(1) or x.group(2)) for x in re.finditer(
        r'\[Coherencia\("([^"]+)"|^\s*static\s+(?:bool|void)\s+((?:Check|Verificar|Probar|Test)\w*)\s*\(', crudo, re.M)]
    for i, (p, nombre) in enumerate(cortes):
        trozo = crudo[p:cortes[i + 1][0] if i + 1 < len(cortes) else len(crudo)]
        for ruta in re.findall(r'([\w.]+\.cs)"', trozo):
            for g in juego:
                if g.endswith("/" + ruta):
                    mapa[g].add(nombre)
                    lee[g].add(nombre)
        for t in set(re.findall(r"\b[A-Z]\w+\b", m.limpiar(trozo))):
            for g in dueno.get(t, ()):
                mapa[g].add(nombre)
n_lee = len(lee)
with open(SALIDA, "w") as h:
    h.write("# archivo\tpruebas que nombran sus tipos o su ruta\tde ellas, las que leen el codigo fuente\n")
    for g in sorted(mapa):
        h.write("%s\t%s\t%s\n" % (g, ",".join(sorted(mapa[g])), ",".join(sorted(lee[g]))))
print("%d de %d archivos de juego con alguna prueba; %d inspeccionados por ruta" % (len(mapa), len(juego), n_lee))
