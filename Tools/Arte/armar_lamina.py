#!/usr/bin/env python3
"""Compone las fotos de SP.EditorTools.LaminaDeModelos en laminas con nombres.

Uso: armar_lamina.py CARPETA SALIDA.jpg --grupo animal [--desde N --cuantos N] [--columnas 7] [--celda 240] [--titulo T] [--ids a,b]
Cada celda: el modelo y la figura de 1,80 m a la misma escala; los chicos llevan ademas un recuadro de cerca.
"""
import argparse
import glob
import io
import os

from PIL import Image, ImageDraw, ImageFont


def fuente(tam):
    for ruta in ("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", "/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf"):
        if os.path.exists(ruta):
            return ImageFont.truetype(ruta, tam)
    return ImageFont.load_default()


def leer(carpeta, grupo):
    filas = []
    for tsv in sorted(glob.glob(os.path.join(carpeta, "medidas-*.tsv"))):
        with open(tsv, encoding="utf-8") as f:
            for linea in f.read().splitlines():
                c = linea.split("\t")
                if c[0] == grupo:
                    filas.append(c)
    return filas


def celda(carpeta, fila, lado):
    grupo, ident, nombre, ancho, alto, largo = fila[:6]
    base = os.path.join(carpeta, f"{grupo}_{ident}")
    im = Image.open(base + ".png").convert("RGB").resize((lado, lado), Image.LANCZOS)
    if os.path.exists(base + "_zoom.png"):
        z = Image.open(base + "_zoom.png").convert("RGB").resize((lado // 2, lado // 2), Image.LANCZOS)
        ImageDraw.Draw(z).rectangle((0, 0, z.width - 1, z.height - 1), outline=(40, 40, 50), width=2)
        im.paste(z, (lado - z.width, 0))
    d = ImageDraw.Draw(im)
    f = fuente(max(11, lado // 19))
    texto = nombre
    medida = f"alto {alto} · largo {largo} m"
    h = f.size + 4
    con = Image.new("RGB", (lado, lado + 2 * h + 2), (24, 28, 36))
    con.paste(im, (0, 0))
    d = ImageDraw.Draw(con)
    d.text((5, lado + 1), texto, font=f, fill=(255, 255, 255))
    d.text((5, lado + h), medida, font=f, fill=(180, 200, 220))
    return con


def guardar(im, ruta, tope_kb=295):
    for q in (90, 84, 78, 72, 66, 60, 54, 48, 42, 36):
        b = io.BytesIO()
        im.save(b, "JPEG", quality=q, optimize=True, progressive=True)
        if b.tell() <= tope_kb * 1024:
            break
    with open(ruta, "wb") as f:
        f.write(b.getvalue())
    return b.tell() // 1024, q


def main():
    p = argparse.ArgumentParser()
    p.add_argument("carpeta")
    p.add_argument("salida")
    p.add_argument("--grupo", required=True)
    p.add_argument("--desde", type=int, default=0)
    p.add_argument("--cuantos", type=int, default=10000)
    p.add_argument("--columnas", type=int, default=7)
    p.add_argument("--celda", type=int, default=240)
    p.add_argument("--titulo", default="")
    p.add_argument("--ids", default="")
    a = p.parse_args()
    filas = leer(a.carpeta, a.grupo)
    if a.ids:
        ids = a.ids.split(",")
        filas = [f for i in ids for f in filas if f[1] == i]
    filas = filas[a.desde:a.desde + a.cuantos]
    cols = a.columnas
    renglones = (len(filas) + cols - 1) // cols
    cab = 34 if a.titulo else 0
    alto_celda = celda(a.carpeta, filas[0], a.celda).height
    hoja = Image.new("RGB", (cols * a.celda + (cols - 1) * 3, renglones * alto_celda + (renglones - 1) * 3 + cab), (24, 28, 36))
    if a.titulo:
        ImageDraw.Draw(hoja).text((8, 7), a.titulo, font=fuente(20), fill=(255, 255, 255))
    for i, fila in enumerate(filas):
        hoja.paste(celda(a.carpeta, fila, a.celda), ((i % cols) * (a.celda + 3), cab + (i // cols) * (alto_celda + 3)))
    kb, q = guardar(hoja, a.salida)
    print(f"{a.salida}: {len(filas)} modelos, {hoja.width}x{hoja.height}, {kb} KB (calidad {q})")


if __name__ == "__main__":
    main()
