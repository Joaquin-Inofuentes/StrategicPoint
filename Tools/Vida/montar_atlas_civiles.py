#!/usr/bin/env python3
"""Monta las celdas de Logs/civiles/atlas en un JPG de 2560 px. Uso: montar_atlas_civiles.py salida.jpg [--ciego] [--familia x] [--desde N --hasta M]"""
import os, sys, random
from PIL import Image, ImageDraw, ImageFont
a = sys.argv[1:]
salida = a[0]; ciego = '--ciego' in a
def op(n): return a[a.index(n) + 1] if n in a else None
base = 'Logs/civiles/atlas'
filas = [l.rstrip('\n').split('\t') for l in open(base + '/indice.tsv') if l.strip()]
if op('--familia'): filas = [f for f in filas if f[3] == op('--familia')]
if op('--desde'): filas = filas[int(op('--desde')):int(op('--hasta') or len(filas))]
if ciego: random.Random(7).shuffle(filas)
col = 8 if len(filas) > 4 else max(1, len(filas))
w = 2560 // 8; h = 400; rot = 52
img = Image.new('RGB', (w * col, (h + rot) * ((len(filas) + col - 1) // col)), (24, 28, 36))
d = ImageDraw.Draw(img)
f1 = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 18)
f2 = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', 15)
for i, (id_, cod, nom, fam) in enumerate(filas):
    x, y = i % col * w, i // col * (h + rot)
    img.paste(Image.open(f'{base}/{id_}.png').resize((w, h)), (x, y))
    if ciego:
        d.text((x + 8, y + h + 8), f'celda {i + 1}', font=f1, fill='white')
        continue
    d.text((x + 8, y + h + 4), cod + '  ' + id_, font=f1, fill='white')
    d.text((x + 8, y + h + 28), nom[:36], font=f2, fill=(170, 200, 230))
img.save(salida, quality=88)
if ciego:
    open(salida + '.clave', 'w').write(''.join(f'{i + 1}\t{f[0]}\t{f[2]}\n' for i, f in enumerate(filas)))
    open(salida + '.nombres', 'w').write('\n'.join(sorted(f[2] for f in filas)) + '\n')
print(salida, img.size, len(filas))
