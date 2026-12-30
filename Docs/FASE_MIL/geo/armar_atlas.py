#!/usr/bin/env python3
"""Arma atlas_NNNN.jpg (10x10, 2560 px, calidad 85) y siluetas_NNNN.jpg con las celdas de Logs/mil_geo_celdas.
El orden es el de aparicion (atlas_orden.txt), asi un atlas ya enviado no cambia. Imprime los atlas nuevos.
Uso: armar_atlas.py [--final]  (--final incluye la hoja incompleta)."""
import os, sys
from PIL import Image, ImageDraw, ImageFont
aqui = os.path.dirname(os.path.abspath(__file__)); os.chdir(os.path.join(aqui, "..", "..", ".."))
celdas = "Logs/mil_geo_celdas"
ids = [l.strip() for l in open(aqui + "/atlas_indice.txt") if l.strip()]
ruta_orden = aqui + "/atlas_orden.txt"
orden = [l.strip() for l in open(ruta_orden)] if os.path.exists(ruta_orden) else []
vivos = set(ids)
orden = [i for i in orden if i in vivos]
ya = set(orden); orden += [i for i in ids if i not in ya]
open(ruta_orden, "w").write("".join(i + "\n" for i in orden))
letra = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 15)
for n in range(0, len(orden), 100):
    grupo = orden[n:n + 100]
    if len(grupo) < 100 and "--final" not in sys.argv: break
    num = "%04d" % (n + len(grupo))
    hoja = Image.new("RGB", (2560, 2560), (10, 12, 16)); sil = hoja.copy()
    d, ds = ImageDraw.Draw(hoja), ImageDraw.Draw(sil)
    for k, i in enumerate(grupo):
        x, y = (k % 10) * 256, (k // 10) * 256
        c = Image.open(os.path.join(celdas, i + ".png")).convert("RGB")
        hoja.paste(c, (x, y))
        fondo = c.getpixel((1, 1))
        m = Image.new("L", c.size, 0)
        m.putdata([255 if max(abs(p[0]-fondo[0]), abs(p[1]-fondo[1]), abs(p[2]-fondo[2])) > 3 else 0 for p in c.getdata()])
        sil.paste((225, 228, 232), (x, y), m)
        for dib in (d, ds): dib.text((x + 6, y + 236), i, fill=(230, 210, 120), font=letra)
    for nombre, img in (("atlas_" + num, hoja), ("siluetas_" + num, sil)):
        p = "%s/%s.jpg" % (aqui, nombre)
        img.save(p, quality=85); print(os.path.relpath(p))
