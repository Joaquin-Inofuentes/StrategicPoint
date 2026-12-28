#!/usr/bin/env python3
"""Arma el atlas JPG 10x10 (2560 px) y el video 720p a partir de los cuadros de GaleriaMilFx.
Uso: componer.py atlas <dir> <salida.jpg> <desde> | componer.py video <dir> <salida.mp4> <desde>"""
import os, subprocess, sys
from PIL import Image, ImageDraw, ImageFont
modo, d, salida, desde = sys.argv[1], sys.argv[2], sys.argv[3], int(sys.argv[4])
ids = open(os.path.join(d, "ids.txt")).read().split()
F = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
def rotular(dib, x, y, texto, fuente):
    dib.text((x, y), texto, font=fuente, fill=(235, 235, 235), stroke_width=2, stroke_fill=(0, 0, 0))
if modo == "atlas":
    im = Image.new("RGB", (2560, 2560), (10, 12, 16)); dib = ImageDraw.Draw(im); fu = ImageFont.truetype(F, 13)
    for i, id_ in enumerate(ids):
        x, y = i % 10 * 256, i // 10 * 256
        im.paste(Image.open(f"{d}/c{i:03d}.png").convert("RGB"), (x, y))
        rotular(dib, x + 4, y + 238, f"{desde + i} {id_}", fu)
        dib.rectangle([x, y, x + 255, y + 255], outline=(50, 55, 65))
    im.save(salida, quality=85)
else:
    fu = ImageFont.truetype(F, 11)
    ff = subprocess.Popen(["ffmpeg", "-v", "error", "-y", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", "1280x720", "-r", "12", "-i", "-",
                           "-c:v", "libx264", "-preset", "slow", "-crf", "28", "-pix_fmt", "yuv420p", "-movflags", "+faststart", salida], stdin=subprocess.PIPE)
    for pagina in range((len(ids) + 19) // 20):
        for c in range(72):
            im = Image.new("RGB", (1280, 720), (10, 12, 16)); dib = ImageDraw.Draw(im)
            for j, id_ in enumerate(ids[pagina * 20:pagina * 20 + 20]):
                i = pagina * 20 + j; x, y = j % 5 * 256, j // 5 * 180
                im.paste(Image.open(f"{d}/e{i:03d}_{c:03d}.png").convert("RGB"), (x, y))
                rotular(dib, x + 4, y + 163, f"{desde + i} {id_}", fu)
                dib.rectangle([x, y, x + 255, y + 179], outline=(50, 55, 65))
            ff.stdin.write(im.tobytes())
    ff.stdin.close(); ff.wait()
print(salida, os.path.getsize(salida) // 1024, "KB")
