#!/usr/bin/env python3
"""Arma el atlas JPG (2560 px, id y codigo bajo cada celda) con los PNG de HerramientasAnimales.Atlas.
Uso: atlas.py <carpeta_de_png> <salida.jpg> [desde] [cantidad]"""
import os, sys
from PIL import Image, ImageDraw, ImageFont

carpeta, salida = sys.argv[1], sys.argv[2]
desde = int(sys.argv[3]) if len(sys.argv) > 3 else 0
cant = int(sys.argv[4]) if len(sys.argv) > 4 else 100000
filas = [l.rstrip("\n").split("\t") for l in open(os.path.join(carpeta, "lista.tsv"), encoding="utf-8") if l.strip()]
filas = filas[desde:desde + cant]
cols = 10
celda = 2560 // cols
alto = celda + 40
hoja = Image.new("RGB", (2560, alto * ((len(filas) + cols - 1) // cols)), (28, 32, 40))
d = ImageDraw.Draw(hoja)
try:
    f = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 15)
except OSError:
    f = ImageFont.load_default()
for i, (png, ident, codigo, nombre) in enumerate(filas):
    x, y = (i % cols) * celda, (i // cols) * alto
    hoja.paste(Image.open(os.path.join(carpeta, png)).convert("RGB").resize((celda - 2, celda - 2)), (x + 1, y + 1))
    d.text((x + 5, y + celda + 2), codigo + "  " + ident, font=f, fill=(255, 214, 120))
    d.text((x + 5, y + celda + 20), nombre[:30], font=f, fill=(235, 235, 235))
hoja.save(salida, quality=88)
print(salida, len(filas))
