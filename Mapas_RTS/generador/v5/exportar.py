# -*- coding: utf-8 -*-
"""Exporta los 11 mapas como datos para el juego.  Uso: python exportar.py [carpeta_destino]"""
import sys, os, json
from multiprocessing import Pool
import numpy as np
from PIL import Image
import generar_v5 as v

def plano_(o):
    if isinstance(o, np.generic): return o.item()
    if isinstance(o, (set, tuple)): return list(o)
    raise TypeError(type(o))

def guardar(ruta, dato, **k):
    with open(ruta, "w", encoding="utf-8", newline="\n") as f: json.dump(dato, f, ensure_ascii=False, default=plano_, **k)

def capa(*canales):
    a = [(c.astype(np.uint8)*255) for c in canales]
    return Image.fromarray(np.dstack(a), "RGB")

def exportar(tarea):
    n, num, destino = tarea
    m = v.Mapa(num)
    d = os.path.join(destino, f"{n:02d}"); os.makedirs(d, exist_ok=True)
    Image.fromarray(np.round((m.H+2)*20).astype(np.uint8), "L").save(os.path.join(d, "alturas.png"))
    Image.fromarray(m.T.astype(np.uint8), "L").save(os.path.join(d, "terreno.png"))
    Image.fromarray(np.asarray(m.S).astype(np.uint8), "L").save(os.path.join(d, "superficie.png"))
    capa(m.calle, m.via, m.senda).save(os.path.join(d, "caminos.png"))
    capa(m.cercos, m.ocupado, m.avenida).save(os.path.join(d, "extras.png"))
    puestos = [dict(x=x, y=y, **{k: m.puestos_info[i].get(k) for k in ("perfil","pro","contra","compensa")}) for i,(x,y) in enumerate(m.bases)]
    guardar(os.path.join(d, "mapa.json"), dict(
        id=f"{n:02d}", id_original=num, nombre=m.nombre, bioma=m.bio, celdas=v.N, metros_por_celda=v.CEL,
        puestos=puestos, puestos_por_jugadores={str(k): list(c) for k,c in m.combos.items()},
        lugares=[{k: l[k] for k in ("tipo","nombre","x","y","r")} for l in m.lugares],
        expansiones=m.exps, puntos_control=m.puntos, muelles=m.muelles, barcos=m.barcos,
        rutas=[dict(nombre=r["nombre"], clase=r["clase"], ancho=r["ancho"], puntos=r["cam"][::4]+[r["cam"][-1]]) for r in m.rutas],
        tren=dict(via=m.trenes[0] if m.trenes else [], estaciones=[{k: p[k] for k in ("nombre","x","y","k")} for p in m.paradas]),
        entrables=[{k: e[k] for k in ("cod","x","y","w","d")} for e in m.entrables],
        objetos=[dict(tipo=b["t"], x=b["x"], y=b["y"], w=b["w"], d=b["d"], base_m=round(b["z"]*v.CEL, 2), alto_m=round(b["a"]*v.CEL, 2), color=list(b["c"])) for b in m.bloques]),
        separators=(",", ":"))
    print(f"{n:02d} {m.nombre}: {len(m.bloques)} objetos", flush=True)
    return dict(id=f"{n:02d}", nombre=m.nombre, bioma=m.bio, carpeta=f"{n:02d}")

if __name__ == "__main__":
    destino = sys.argv[1] if len(sys.argv) > 1 else os.path.join(v.AQUI, "datos")
    os.makedirs(destino, exist_ok=True)
    with Pool(5) as p: indice = p.map(exportar, [(i+1, num, destino) for i,num in enumerate(v.v3.ELEGIDAS)], chunksize=1)
    guardar(os.path.join(destino, "indice.json"), indice, indent=1)
    guardar(os.path.join(destino, "edificios.json"), v.it.P, indent=1)
