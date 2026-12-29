#!/usr/bin/env python3
"""Mide el vaiven de camara de un video: cuadros que se parecen al de DOS atras pero no al anterior (A-B-A-B).

Es lo que se ve cuando un piloto o un bot alterna entre dos blancos o entre dos rumbos cuadro por medio.
Uso:
    vaiven_video.py clip.mp4                 -> total y los peores tramos (segundos del clip)
    vaiven_video.py final.mp4 INDICE.md      -> ademas, por capitulo del indice del video final
Solo mira el centro del cuadro (la interfaz no cuenta). Un destello de disparo aislado puede contar 1 cuadro:
lo que importa son los tramos de varios cuadros seguidos. Necesita ffmpeg y numpy.
"""
import re
import subprocess
import sys

import numpy as np

W, H, FPS = 96, 54, 12
SALTO, VUELTA = 6.0, 0.45   # diferencia media minima con el cuadro anterior; parecido exigido con el de dos atras


def hms(x):
    return "%02d:%02d:%04.1f" % (x // 3600, x % 3600 // 60, x % 60)


def medir(video):
    p = subprocess.Popen(['ffmpeg', '-v', 'error', '-i', video, '-vf', f'fps={FPS},scale={W}:{H},format=gray', '-f', 'rawvideo', '-'],
                         stdout=subprocess.PIPE)
    antes = [None, None]
    n, marcas = 0, []
    while True:
        b = p.stdout.read(W * H)
        if len(b) < W * H:
            break
        f = np.frombuffer(b, dtype=np.uint8).reshape(H, W)[8:46, 16:80].astype(np.int16)
        if antes[0] is not None:
            d1 = np.abs(f - antes[1]).mean()
            d2 = np.abs(f - antes[0]).mean()
            if d1 > SALTO and d2 < d1 * VUELTA:
                marcas.append(n / FPS)
        antes = [antes[1], f]
        n += 1
    return n, marcas


def tramos(ts):
    g = []
    for t in ts:
        if g and t - g[-1][1] <= 1.0:
            g[-1][1] = t
            g[-1][2] += 1
        else:
            g.append([t, t, 1])
    return sorted(g, key=lambda x: -x[2])


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 2
    n, ts = medir(sys.argv[1])
    print(f"cuadros {n}  con vaiven {len(ts)}  ({1000 * len(ts) / max(n, 1):.1f} por mil)")
    print("peores tramos: " + ", ".join(f"{hms(a)}-{hms(b)} ({c})" for a, b, c in tramos(ts)[:8]))
    if len(sys.argv) > 2:
        for linea in open(sys.argv[2], encoding='utf-8'):
            m = re.match(r'\| (\d+):(\d+):([\d.]+) \| (.+?) \| (\S+) \| (\d+) \|', linea)
            if not m:
                continue
            a = int(m[1]) * 3600 + int(m[2]) * 60 + float(m[3])
            b = a + int(m[6])
            suyos = [t for t in ts if a <= t < b]
            if suyos:
                print(f"{m[5]:14s} {len(suyos):5d}  {m[4][:44]:44s} " + ", ".join(f"{hms(x)}-{hms(y)} ({c})" for x, y, c in tramos(suyos)[:3]))
    return 0


if __name__ == '__main__':
    sys.exit(main())
