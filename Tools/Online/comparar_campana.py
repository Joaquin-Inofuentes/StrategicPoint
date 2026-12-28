#!/usr/bin/env python3
"""Compara lo que vio cada maquina en una prueba de campana en red. Uso: comparar_campana.py <carpeta>
Lugar: para cada invitado busca el retardo que mejor calza y da la distancia que queda. Vida y presencia: ultima muestra comun de cada carga.
Los primeros 10 s de cada carga no cuentan para el lugar: el que termina de cargar mas tarde recibe el mundo atrasado y se pone al dia."""
import csv, glob, os, statistics as st, sys
d = sys.argv[1]
def leer(f):
    r = {}
    for ms, carga, n, x, y, z, vida, act in csv.reader(open(f), delimiter=';'):
        r.setdefault((int(carga), int(ms) // 100), {})[int(n)] = (float(x), float(y), float(z), int(vida), int(act))
    return r
h = leer(os.path.join(d, 'anfitrion_muestras.csv')); mal = 0
for f in sorted(glob.glob(os.path.join(d, 'cliente*_muestras.csv'))):
    k = leer(f); nombre = os.path.basename(f).split('_')[0]
    primero = {}
    for c, t in k: primero[c] = min(primero.get(c, t), t)
    def errores(atras):
        e = []
        for (c, t), cuerpos in k.items():
            a = h.get((c, t - atras)) if t > primero[c] + 100 else None
            if a:
                e += [sum((p[i] - a[n][i]) ** 2 for i in range(3)) ** .5 for n, p in cuerpos.items() if n in a and p[4] == 1 and a[n][4]]   # 2 = el soldado propio: va adelantado a proposito
        return e
    pruebas = [(st.mean(e), a, e) for a in range(-2, 16) for e in [errores(a)] if e]
    if not k and not h: print(f'OK    {nombre}: este modo no replica cuerpos (se compara con la suma de control)'); continue
    if not pruebas: print(f'FALLA {nombre}: sin muestras comunes'); mal = 1; continue
    _, atras, e = min(pruebas); e.sort()
    linea = f'{nombre}: {len(e)} comparaciones, retardo ~{atras * 100} ms, distancia mediana {st.median(e):.2f} m, p95 {e[int(len(e) * .95)]:.2f} m, peor {e[-1]:.1f} m'
    vidas = tot = 0
    for (c, t), cuerpos in k.items():
        a = h.get((c, t - atras)); b = h.get((c, t - atras - 1))
        for n, p in cuerpos.items():
            if a and b and n in a and n in b and a[n][3] == b[n][3]:   # vida quieta en el anfitrion
                tot += 1; vidas += p[3] != a[n][3]
    faltan = [len(set(a) - set(cu)) for (c, t), cu in k.items() for a in [h.get((c, t - atras))] if a]
    pv = 100 * vidas / max(1, tot)
    ok = st.median(e) < .5 and e[int(len(e) * .95)] < 2 and pv < 3 and st.median(faltan) == 0
    mal |= not ok
    print(('OK    ' if ok else 'FALLA ') + linea + f', vida distinta {pv:.2f} % de {tot}, cuerpos que faltan (mediana/max) {st.median(faltan):.0f}/{max(faltan)}')
sys.exit(mal)
