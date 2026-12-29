#!/usr/bin/env python3
"""Vaiven A-B-A en el rastro de PartidaDeSalNegra (-rastro archivo -paso 0.0833): quien lo causa, el soldado o la camara.

Cuenta cuadros que vuelven a donde estaban dos atras: rumbo (mas de 8 grados) y lugar (mas de 0,25 m) del soldado y de la camara.
"""
import sys
f = [l.strip().split(';') for l in open(sys.argv[1])]
v = [(float(x[0]), x[1], x[2], [float(y) for y in x[3:]]) for x in f if len(x) == 10]
def ang(a, b): return (b - a + 180) % 360 - 180
def dist(a, b, i): return sum((a[k] - b[k]) ** 2 for k in i) ** 0.5
cuenta = {}; donde = {}
for a, b, c in zip(v, v[1:], v[2:]):
    if a[1] != c[1]: continue
    A, B, C = a[3], b[3], c[3]
    for nombre, i in (('rumbo soldado', 2), ('rumbo camara', 6)):
        if abs(ang(A[i], B[i])) > 8 and abs(ang(A[i], C[i])) < 0.45 * abs(ang(A[i], B[i])): cuenta[nombre] = cuenta.get(nombre, 0) + 1; donde.setdefault(nombre, []).append(b[0])
    for nombre, i in (('lugar soldado', (0, 1)), ('lugar camara', (3, 4, 5))):
        if dist(A, B, i) > 0.25 and dist(A, C, i) < 0.45 * dist(A, B, i): cuenta[nombre] = cuenta.get(nombre, 0) + 1; donde.setdefault(nombre, []).append(b[0])
print('cuadros', len(v))
for k in ('rumbo soldado', 'rumbo camara', 'lugar soldado', 'lugar camara'): print(f'{k:14s} {cuenta.get(k, 0):4d}  ', ' '.join('%.1f' % t for t in donde.get(k, [])[:14]))
