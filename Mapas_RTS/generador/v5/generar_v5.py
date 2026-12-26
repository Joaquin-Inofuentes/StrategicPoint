# -*- coding: utf-8 -*-
"""v5: ciudades y caminos densos, tren, aeropuerto, hospitales, astillero destruido, portaaviones, lanchas,
lagos, rios, cascadas, mansiones en riscos, civiles y vehiculos a escala. Un solo PDF.
Uso:  python generar_v5.py          -> 11_Mapas_RTS_v5.pdf
      python generar_v5.py 49 37    -> prueba.pdf"""
import sys, os, math, io, random, json
from multiprocessing import Pool
import numpy as np
from PIL import Image, ImageDraw
AQUI = os.path.dirname(os.path.abspath(__file__))
for d in ("v2","v3","v4"): sys.path.insert(0, os.path.join(AQUI, "..", d))
import generar_v2 as g
import generar_v3 as v3
import generar_v4 as v4
import interiores as it
from interiores import R
from reportlab.pdfgen import canvas as rl
from reportlab.lib.utils import ImageReader

N, CEL, LV, PW, PH = v4.N, v4.CEL, v4.LV, v4.PW, v4.PH
REFS = os.path.join(AQUI, "..", "v4", "referencias")

# ------------------------------------------------------------------ nuevos edificios transitables
it.prefab("A","TERMINAL DE AEROPUERTO",80,28,"Capturarla habilita refuerzos aéreos. Vestíbulo amplio: combate a media distancia; la azotea domina la pista.",
 [dict(h=0, rooms=[R(0,0,28,12,"Arribos"),R(28,0,24,12,"Hall central"),R(52,0,28,12,"Partidas"),R(0,12,20,16,"Cintas de equipaje"),R(20,12,20,16,"Aduana"),R(40,12,20,16,"Control"),R(60,12,20,16,"Preembarque")],
       doors=[(x,0,"h") for x in (12,13,38,39,40,41,66,67)]+[(28,6,"v"),(52,6,"v"),(10,12,"h"),(30,12,"h"),(50,12,"h"),(70,12,"h"),(20,20,"v"),(40,20,"v"),(60,20,"v"),(68,28,"h"),(72,28,"h")]),
  dict(h=5, rooms=[R(0,0,80,8,"Balcón de salidas"),R(0,8,40,20,"Patio de comidas"),R(40,8,40,20,"Salas VIP")], doors=[(20,8,"h"),(60,8,"h"),(40,18,"v")]),
  dict(h=10, rooms=[R(0,0,80,28,"Azotea")], doors=[])],
 [(2,2,0,"escalera"),(77,2,0,"escalera"),(2,25,1,"marinera")], (188,200,212))
it.prefab("K","TORRE DE CONTROL",10,10,"Radar y visión de todo el aeropuerto; frágil.",
 [dict(h=0, rooms=[R(1,1,8,8,"Acceso")], doors=[(4,1,"h")])] + [dict(h=7*k, rooms=[R(2,2,6,6,f"Descanso {k}")], doors=[]) for k in (1,2,3)] +
 [dict(h=28, rooms=[R(0,0,10,10,"Cabina")], doors=[])],
 [(3,6,0,"escalera"),(6,6,1,"marinera"),(6,3,2,"marinera"),(3,3,3,"marinera")], (226,226,230))
it.prefab("H","HOSPITAL GENERAL",60,40,"Cura a la infantería cercana; 4 plantas y helipuerto. Demolerlo penaliza puntos.",
 [dict(h=0, rooms=[R(24,0,12,40,"Hall y pasillo"),R(0,0,24,14,"Guardia"),R(0,14,24,12,"Rayos"),R(0,26,24,14,"Terapia"),R(36,0,24,14,"Consultorios"),R(36,14,24,12,"Farmacia"),R(36,26,24,14,"Quirófanos")],
       doors=[(29,0,"h"),(30,0,"h"),(12,0,"h"),(24,7,"v"),(24,20,"v"),(24,33,"v"),(36,7,"v"),(36,20,"v"),(36,33,"v"),(29,40,"h"),(60,20,"v")])] +
 [dict(h=4*k, rooms=[R(24,0,12,40,"Pasillo"),R(0,0,24,20,f"Sala {k}A"),R(36,0,24,20,f"Sala {k}B"),R(0,20,24,20,f"Sala {k}C"),R(36,20,24,20,f"Sala {k}D")],
       doors=[(24,10,"v"),(36,10,"v"),(24,30,"v"),(36,30,"v")]) for k in (1,2,3)] +
 [dict(h=16, rooms=[R(0,0,60,40,"Azotea y helipuerto")], doors=[])],
 [(26,37,0,"escalera"),(33,37,1,"escalera"),(26,37,2,"escalera"),(33,37,3,"escalera")], (236,236,232))
it.prefab("E","ESTACIÓN DE TREN",48,16,"Por el tren llegan refuerzos; quien tiene las dos estaciones mueve tropas entre ellas.",
 [dict(h=0, rooms=[R(0,0,14,10,"Boletería"),R(14,0,20,10,"Hall"),R(34,0,14,10,"Depósito"),R(0,10,48,6,"Andén")],
       doors=[(22,0,"h"),(23,0,"h"),(24,0,"h"),(14,5,"v"),(34,5,"v"),(20,10,"h"),(27,10,"h"),(0,13,"v"),(48,13,"v")]),
  dict(h=4, rooms=[R(0,0,48,10,"Oficinas")], doors=[]), dict(h=8, rooms=[R(0,0,48,16,"Techo")], doors=[])],
 [(1,1,0,"escalera"),(46,8,1,"marinera")], (198,150,108))
it.prefab("M","MANSIÓN DEL RISCO",28,24,"Puesto de mando en altura: se ve todo el valle y sólo se sube por un camino.",
 [dict(h=0, rooms=[R(0,0,28,6,"Terraza al vacío"),R(0,6,12,10,"Salón"),R(12,6,6,18,"Vestíbulo"),R(18,6,10,10,"Biblioteca"),R(0,16,12,8,"Cocina"),R(18,16,10,8,"Cochera")],
       doors=[(6,6,"h"),(14,6,"h"),(22,6,"h"),(12,11,"v"),(18,11,"v"),(12,20,"v"),(18,20,"v"),(14,24,"h"),(15,24,"h"),(23,24,"h")]),
  dict(h=4, rooms=[R(0,6,12,18,"Suite"),R(12,6,6,18,"Galería"),R(18,6,10,18,"Huéspedes"),R(0,0,28,6,"Balcón")], doors=[(12,14,"v"),(18,14,"v"),(14,6,"h")]),
  dict(h=8, rooms=[R(0,6,28,18,"Azotea")], doors=[])],
 [(13,22,0,"escalera"),(16,8,1,"marinera")], (240,226,196))
it.prefab("Y","NAVE DE ASTILLERO EN RUINAS",60,30,"Restos de un casco en grada: cobertura densa y grúas caídas como pasarelas.",
 [dict(h=0, rooms=[R(0,0,40,30,"Grada"),R(40,0,20,15,"Talleres"),R(40,15,20,15,"Fundición")],
       doors=[(x,0,"h") for x in range(14,24)]+[(x,30,"h") for x in range(14,24)]+[(40,7,"v"),(40,22,"v"),(60,8,"v")]),
  dict(h=8, rooms=[R(0,0,40,3,"Pasarela norte"),R(0,3,3,27,"Pasarela oeste"),R(40,0,20,30,"Altillo")], doors=[(2,3,"h"),(40,1,"v")]),
  dict(h=14, rooms=[R(0,0,60,30,"Techo roto")], doors=[])],
 [(1,1,0,"escalera"),(58,28,0,"escalera"),(50,28,1,"marinera")], (140,110,96))
it.prefab("V","PORTAAVIONES: CUBIERTA HANGAR",200,40,"Se aborda desde el muelle o con lanchas. Hangar, isla y cubierta de vuelo.",
 [dict(h=0, rooms=[R(0,0,40,40,"Popa: talleres"),R(40,0,60,40,"Hangar 1"),R(100,0,60,40,"Hangar 2"),R(160,0,40,40,"Proa: alojamientos")],
       doors=[(x,0,"h") for x in range(60,68)]+[(40,20,"v"),(100,20,"v"),(160,20,"v"),(0,20,"v"),(120,40,"h"),(121,40,"h")]),
  dict(h=10, rooms=[R(0,0,200,40,"Cubierta de vuelo")], doors=[]),
  dict(h=16, rooms=[R(110,0,24,10,"Isla: mando")], doors=[]), dict(h=22, rooms=[R(114,0,14,8,"Isla: radar")], doors=[])],
 [(10,4,0,"escalera"),(150,36,0,"escalera"),(112,2,1,"marinera"),(116,2,2,"marinera")], (112,122,134))

for _p in it.P.values():
    for _k,_n in enumerate(_p["niveles"]): _n["h"] = 3*_k          # pisos de 3 m, nunca mas de 4 + azotea
TOPE = 3.2                                                        # celdas de 4 m: 12,8 m = 4 pisos
v4.ALTO.update({"A":3.0,"K":3.2,"H":3.2,"E":2.2,"M":3.0,"Y":3.0})
for _k in list(v4.ALTO): v4.ALTO[_k] = min(v4.ALTO[_k], TOPE)
NO_EDIFICIO = ("GRÚA","ANTENA","RADAR","USS","AVIÓN","DESTRUCTOR","ESTELA","CASCADA","ESPUMA","BOSQUE","ARBOL","ROCA","CASCO","PANTALÁN","LANCHA")
NUEVOS = {"CASCADA":(214,236,248),"ESPUMA":(246,250,252),"AVIÓN":(222,224,228),"AVIÓN DE COMBATE":(178,186,198),"LOCOMOTORA":(176,48,40),"VAGÓN":(86,104,136),
          "LANCHA":(232,232,226),"LANCHA PATRULLERA":(84,98,112),"ESTELA":(198,224,236),"CASCO DESTRUIDO":(122,74,52),"GRÚA CAÍDA":(214,150,40),
          "DESTRUCTOR":(124,134,146),"COMERCIO":(196,120,92),"GALERÍA":(160,170,184),"DEPARTAMENTOS":(188,170,150),"PALACIO":(214,196,158),"ARBOL DE PLAZA":(78,132,66)}
g.COL.update(NUEVOS); g.COL.update({p["nombre"]:p["color"] for p in it.P.values()})
v3.CASAS.update({p["nombre"] for c,p in it.P.items() if c != "V"}); v3.CASAS.update({"COMERCIO","GALERÍA","DEPARTAMENTOS","PALACIO"})

# ------------------------------------------------------------------ superficies nuevas
CIUDAD_PISO, RIEL, PISTA, MARCA = 8, 9, 10, 11
v4.TONOS.update({CIUDAD_PISO:(182,176,164), RIEL:(116,104,96), PISTA:(74,78,86), MARCA:(232,232,226)})
_col = g.colores
def _colores_v5(m):
    C = np.array(_col(m), float)
    calle = getattr(m, "calle", None)
    if calle is None: return C
    libre = (m.T == g.TIERRA)
    C[calle & libre] = (92,94,102); C[m.avenida & libre] = (232,196,88)
    C[m.cercos & libre & ~calle] = (104,72,44)
    for k in (RIEL, PISTA, MARCA):
        M = (m.S == k) & libre; C[M] = v4.TONOS[k]
    return C
g.colores = _colores_v5

PIEL = [(232,190,160),(198,150,112),(150,104,76)]
ROPA = [(208,60,50),(50,100,190),(240,200,50),(60,150,90),(150,80,160),(236,236,236),(40,40,46),(230,130,40)]

class Mapa(v4.Mapa):
    protegidos = ("HOSPITAL GENERAL","ESTACIÓN DE TREN","TERMINAL DE AEROPUERTO","TORRE DE CONTROL","MANSIÓN DEL RISCO","IGLESIA CON CAMPANARIO","AVIÓN","CASCADA")
    def _suelo(s, seed, MU, MV):
        s.seed = seed
        s.calle = np.zeros((N,N), bool); s.avenida = np.zeros((N,N), bool); s.evitar = np.zeros((N,N), bool)
        s.props = []; s.sitios = {}; s.trenes = []; s.paradas = []
        s.cercos = np.zeros((N,N), bool); s.ncampos = 0
        if s.tema not in ("delta","volcan"):                      # un rio con meandros en cada mapa
            eje = MV - (.12 + .2*np.sin(MU*3.1 + seed) + (g.fbm(seed+81,MU,MV,2.6,4)-.5)*.55)
            rio = (np.abs(eje) < .011 + .02*g.fbm(seed+82,MU,MV,4.0)) & ~s.mar
            borde = g.dilatar(rio, 7) & (s.T != g.AGUA)
            s.H = np.where(borde, np.minimum(s.H, 2), s.H)
            s.H = np.where(rio, -.5, s.H); s.T = np.where(rio, g.AGUA, s.T)
        super()._suelo(seed, MU, MV)

    def _astar(s, a, b, cerca=None, clase="v"):
        base = s.ruido
        s.ruido = np.where(s.evitar, 2.0, base)                  # el costo sube en pista, lagos y mesetas
        try: return super()._astar(a, b, cerca, clase)
        finally: s.ruido = base

    # ---------- grandes elementos (antes que ciudades y caminos)
    def _sitio(s, w, h, rng_, agua=.04, borde=40, lejos=14):
        """Rectangulo w x h con poca agua, lejos de puestos y de otros elementos."""
        mejor = None
        for y in range(borde, N-borde-h, 10):
            for x in range(borde, N-borde-w, 10):
                if any(x-lejos < bx < x+w+lejos and y-lejos < by < y+h+lejos for bx,by in s.bases): continue
                if s.evitar[y:y+h, x:x+w].any(): continue
                fa = (s.T[y:y+h, x:x+w] == g.AGUA).mean()
                if fa > agua: continue
                nota = fa*300 + float(s.H[y:y+h, x:x+w].std())*8 + rng_.random()*6
                if mejor is None or nota < mejor[0]: mejor = (nota, x, y)
        return mejor[1:] if mejor else None

    def _lugar(s, tipo, x, y, r):
        nombre = v3.NOMBRES[(s.num*5 + len(s.lugares)*3) % len(v3.NOMBRES)]
        s.lugares.append(dict(tipo=tipo, nombre=nombre, x=int(x), y=int(y), r=r)); return nombre

    def _lago(s, x, y, r):
        D = s._mancha(x, y, r, .6); aro = s._mancha(x, y, r+6, .4) & ~D
        z = int(max(1, min(4, round(float(np.median(s.H[y-r:y+r, x-r:x+r]))))))
        s.H[aro] = z; s.T[aro] = g.TIERRA; s.pin |= aro
        s.H[D] = z-.5; s.T[D] = g.AGUA; s.pin |= D; s.evitar |= D
        for k in range(5):
            a = s.rng.random()*6.28; q = s.rng.random()*r*.5
            s.bloque(int(x+q*math.cos(a)), int(y+q*math.sin(a)), 2, 1, .35, "LANCHA", z=(z-.5)*LV)
        s.S[D] = 0

    def _meseta(s, x, y, r, alto=6):
        D = s._mancha(x, y, r, .35)
        s.H[D] = alto; s.T[D] = g.TIERRA; s.pin |= D; s.S[D] = 0
        s.evitar |= s._mancha(x, y, r*.72, .2)
        return D

    def _cascada(s, x, y):
        D = s._meseta(x, y, 24)
        lago = s._mancha(x, y-7, 8, .4)
        s.H[lago] = 5.5; s.T[lago] = g.AGUA; s.evitar |= lago
        s.H[y-7:y+30, x-3:x+4] = np.where(D[y-7:y+30, x-3:x+4], 5.5, s.H[y-7:y+30, x-3:x+4])
        s.T[y-7:y+30, x-3:x+4] = np.where(D[y-7:y+30, x-3:x+4], g.AGUA, s.T[y-7:y+30, x-3:x+4])
        col = np.flatnonzero(D[y:y+40, x]); borde = y + (int(col.max()) if col.size else 24) + 1
        zona = (slice(borde, borde+22), slice(x-16, x+17))                      # poza abajo
        s.H[zona] = 1; s.T[zona] = g.TIERRA; s.pin[zona] = True
        poza = s._mancha(x, borde+8, 9, .5); poza[:borde,:] = False
        s.H[poza] = .5; s.T[poza] = g.AGUA; s.evitar[zona] = True
        for i in range(-3,4):
            s.bloque(x+i, borde, 1, 1, (5.5-.5)*LV, "CASCADA", z=.5*LV, color=(214,236,248) if i % 2 else (176,214,238))
        for i in range(-4,5,2):
            s.bloque(x+i, borde+1+s.rng.randint(0,2), 2, 2, s.rng.uniform(.5,1.3), "ESPUMA", z=.5*LV)
        s.sitios["cascada"] = (x, borde+4)

    def _mansion(s, x, y):
        s._meseta(x, y, 18)
        s.H[y-9:y+10, x-9:x+10] = 6
        lado = s.rng.random() < .5
        s.pref("M", x-3, y-3, False, 0)
        for dx in range(-9,10,2):
            for dy in (-9,9): s.bloque(x+dx, y+dy, 2, 1, .7, "MURO")
        for dy in range(-7,8,2):
            for dx in (-9,9): s.bloque(x+dx, y+dy, 1, 2, .7, "MURO")
        for k in range(14): s.poner(x+s.rng.randint(-8,7), y+s.rng.randint(-8,7), 1, 1, 1.6, (52,104,60), "ARBOL DE PLAZA", 0)
        s.sitios.setdefault("mansion", (x,y))

    def _aeropuerto(s):
        W, H = 122, 50
        p = s._sitio(W, H, s.rng, agua=.12, borde=34, lejos=6) or s._sitio(W, H, s.rng, agua=.5, borde=26, lejos=0)
        if not p: return
        x0, y0 = p; z = (slice(y0, y0+H), slice(x0, x0+W))
        h = int(max(1, min(3, round(float(np.median(s.H[z]))))))
        s.H[z] = h; s.T[z] = g.TIERRA; s.pin[z] = True; s.S[z] = 0
        s.S[y0+3:y0+13, x0+2:x0+W-2] = PISTA; s.S[y0+18:y0+21, x0+6:x0+W-6] = PISTA
        for xx in (x0+10, x0+W//2, x0+W-12): s.S[y0+13:y0+18, xx:xx+3] = PISTA
        s.S[y0+21:y0+35, x0+24:x0+W-24] = PISTA
        for xx in range(x0+8, x0+W-8, 7): s.S[y0+7:y0+9, xx:xx+4] = MARCA
        for xx in (x0+4, x0+W-8):
            for yy in range(y0+4, y0+12, 2): s.S[yy, xx:xx+4] = MARCA
        s.ocupado[y0:y0+36, x0:x0+W] = True; s.evitar[y0:y0+36, x0:x0+W] = True
        def avion(cx, cy, c="AVIÓN", e=1.0):
            zz = h*LV
            s.bloque(cx, cy-5, 2, 10, 1.1*e, c, z=zz+.3); s.bloque(cx-5, cy-1, 12, 2, .35, c, z=zz+.8); s.bloque(cx-2, cy+3, 6, 1, .3, c, z=zz+1.0)
            s.bloque(cx, cy+4, 1, 1, 1.6, c, z=zz+1.0, color=(196,60,50))
        for k in range(4): avion(x0+36+k*17, y0+28)
        avion(x0+22, y0+7, e=1.2)
        for k in range(3): avion(x0+W-40+k*11, y0+28, "AVIÓN DE COMBATE", .7) if k < 1 else None
        yt = y0+37
        s.ocupado[yt:y0+H, x0:x0+W] = False
        s.pref("A", x0+W//2-10, yt, False, 0); s.pref("K", x0+W//2+14, yt, False, 0)
        for k in range(2): s.pref("G", x0+4+k*11, yt-1, False, 0)
        for k in range(14): s.poner(x0+W//2-10+k*3, yt+9, 2, 1, .4, s.rng.choice(ROPA), "AUTO", 0)
        s.sitios["aeropuerto"] = (x0+W//2, y0+24)
        s._lugar("AEROPUERTO", x0+W//2, y0+H+1, 6)

    def _distrito(s, tipo, r, cuantos, rmax=.72):
        if tipo == "CIUDAD" and not s.sitios.get("_grandes"):
            s.sitios["_grandes"] = True; s._grandes()
        if tipo == "CIUDAD": r, cuantos = 50, 3
        if tipo == "PUEBLO": r, cuantos = 26, 6
        antes = len(s.lugares)
        super()._distrito(tipo, r, cuantos, rmax)
        if tipo == "CIUDAD":
            for rr in (42, 36, 30):                               # si no entran tan grandes, mas chicas
                if sum(l["tipo"] == "CIUDAD" for l in s.lugares) >= 2: break
                super()._distrito(tipo, rr, 2, .8)

    def _sitio_libre(s, x, y, r):
        if not (r+8 <= x < N-r-8 and r+8 <= y < N-r-8): return False
        if any(math.hypot(x-a, y-b) < r+22 for a,b in s.bases): return False
        if any(math.hypot(x-l["x"], y-l["y"]) < r+l["r"]+4 for l in s.lugares): return False
        sub = (slice(y-r, y+r+1), slice(x-r, x+r+1))
        return (s.T[sub] == g.AGUA).mean() < .16 and s.evitar[sub].mean() < .05

    def _grandes(s):
        rng = s.rng
        s._aeropuerto()
        def buscar(r, filtro_agua=.06):
            p = s._sitio(2*r, 2*r+8, rng, agua=filtro_agua, borde=24, lejos=4)
            return (p[0]+r, p[1]+r) if p else None
        for k in range(2):
            p = buscar(27, .15)
            if p: s._cascada(p[0], p[1]-6); s._lugar("CASCADA", p[0]-22, p[1]+24, 5)
        for k in range(2):
            p = buscar(21, .2)
            if p: s._mansion(*p); s._lugar("MANSIÓN DEL RISCO", p[0], p[1]+20, 5)
        for k in range(2):
            p = buscar(22, .05)
            if p: s._lago(p[0], p[1], 17); s._lugar("LAGO", p[0]+24, p[1], 4); s.sitios.setdefault("lago", p)

    def _muelles(s):
        super()._muelles()
        # astillero destruido sobre otro tramo de costa
        borde = ~s.mar & g.dilatar(s.mar, 1); ys, xs = np.nonzero(borde)
        orden = list(range(0, len(xs), 29)); s.rng.shuffle(orden)
        for i in orden:
            x, y = int(xs[i]), int(ys[i])
            if not (46 < x < N-46 and 46 < y < N-46): continue
            if any(math.hypot(x-l["x"], y-l["y"]) < 46 for l in s.lugares) or any(math.hypot(x-a,y-b) < 40 for a,b in s.bases): continue
            vec = [(dx,dy, int(sum(s.mar[min(N-1,max(0,y+dy*j)), min(N-1,max(0,x+dx*j))] for j in range(3,34,3)))) for dx,dy in ((1,0),(-1,0),(0,1),(0,-1))]
            dx, dy, f = max(vec, key=lambda t: t[2])
            if f < 8: continue
            s._astillero(x, y, dx, dy); break

    def _astillero(s, x, y, dx, dy):
        rng = s.rng; px, py = -dy, dx
        def rect(t0, t1, q0, q1):
            a0, b0 = x+dx*t0+px*q0, y+dy*t0+py*q0; a1, b1 = x+dx*t1+px*q1, y+dy*t1+py*q1
            return min(a0,a1), min(b0,b1), abs(a1-a0)+1, abs(b1-b0)+1
        for t in range(-30, 2):
            for q in range(-32, 33):
                a, b = x+dx*t+px*q, y+dy*t+py*q
                if 3 <= a < N-3 and 3 <= b < N-3: s.H[b,a] = 1; s.T[b,a] = g.TIERRA; s.pin[b,a] = True; s.S[b,a] = CIUDAD_PISO
        for q in (-20, 4):                                     # gradas con cascos a medio armar y hundidos
            a,b,w,d = rect(-4, 26, q, q+8); s.bloque(a,b,w,d,.5,"PANTALÁN", z=-.6*LV)
            for t in range(-2, 24, 4):
                a,b,w,d = rect(t, t+2, q+2, q+6); s.bloque(a,b,w,d,rng.uniform(.5,2.6),"CASCO DESTRUIDO", z=-.5*LV)
                a,b,w,d = rect(t, t, q+1, q+1); s.bloque(a,b,w,d,rng.uniform(2,4.2),"CASCO DESTRUIDO", z=-.5*LV)
        for q in (-27, -9, 17, 27):                            # gruas en pie y caidas
            a,b,w,d = rect(-4, -2, q, q+1); s.bloque(a,b,w,d,rng.uniform(3,9),"GRÚA CAÍDA")
            a,b,w,d = rect(-2, rng.randint(6,14), q+2, q+2); s.bloque(a,b,w,d,.6,"GRÚA CAÍDA", z=LV+rng.uniform(0,.8))
        for q in (-26, 14):
            a,b,w,d = rect(-25, -11, q, q+14)
            s.pref("Y", a, b, d > w, 0)
        for k in range(50):
            a, b = x-dx*rng.randint(2,28)+px*rng.randint(-30,30), y-dy*rng.randint(2,28)+py*rng.randint(-30,30)
            if 3 <= a < N-4 and 3 <= b < N-4: s.poner(a, b, rng.choice([1,2]), rng.choice([1,2]), rng.uniform(.3,1.1), g.COL["ESCOMBROS"], "ESCOMBROS", 0)
        s.sitios["astillero"] = (x, y, dx, dy)
        s._lugar("ASTILLERO DESTRUIDO", x-dx*28, y-dy*28, 8)

    # ---------- flota
    def _uss(s, cx, cy, lar, k, lejos):
        if len(s.barcos) >= 2: return
        def cabe(L, A, x, y): return 3 <= x-L//2 and x+L//2 < N-3 and 3 <= y-A//2 and y+A//2 < N-3 and s.mar[y-A//2:y+A//2+1, x-L//2:x+L//2+1].mean() > .985 and not s.ocupado[y-A//2:y+A//2+1, x-L//2:x+L//2+1].any()
        lugar = None
        for L, A in ((88,22), (72,18), (56,14)):
            cand = [(math.hypot(x-cx, y-cy), x, y, h) for y in range(12,N-12,6) for x in range(12,N-12,6) for h in (True,False)
                    if cabe(L if h else A, A if h else L, x, y)]
            if cand: lugar = (min(cand)[1:], L, A); break
        if not lugar: return
        (x, y, h), L, A = lugar; z = -.5*LV; col = g.EQUIPO[k % 5]
        def b(t, q, w, d, alto, texto, zz, color=None):
            if h: s.bloque(x+t, y+q, w, d, alto, texto, zz, color)
            else: s.bloque(x+q, y+t, d, w, alto, texto, zz, color)
        e = L/88
        b(-L//2+4, -A//2+4, L-12, A-8, 2.4, "USS", z); b(L//2-8, -A//2+6, 6, A-12, 2.3, "USS", z); b(L//2-2, -1, 2, 2, 2.2, "USS", z)
        b(-L//2, -A//2+1, L-8, A-3, .6, "CUBIERTA USS", z+2.4); b(L//2-8, -A//2+5, 7, A-10, .6, "CUBIERTA USS", z+2.4)
        b(int(4*e), -A//2+1, int(14*e), 5, 3.0, "PUENTE DE MANDO USS", z+3.0); b(int(8*e), -A//2+2, 5, 3, 2.4, "PUENTE DE MANDO USS", z+6.0); b(int(10*e), -A//2+3, 1, 1, 4.0, "ANTENA", z+8.4)
        for t in range(-L//2+4, L//2-14, 6): b(t, 0, 3, 1, .08, "ESTELA", z+3.02, (236,236,232))
        def caza(t, q):
            b(t, q, 4, 1, .4, "AVIÓN DE COMBATE", z+3.0); b(t+1, q-1, 1, 3, .25, "AVIÓN DE COMBATE", z+3.2)
        for t in range(-L//2+4, -6, 8): caza(t, A//2-5); caza(t+3, -A//2+4)
        for t in (L//2-22, L//2-14): caza(t, -A//2+4)
        b(-L//2+2, -2, 2, 2, 1.6, "TORRETA", z+3.0, col); b(L//2-11, A//2-5, 2, 2, 1.6, "TORRETA", z+3.0, col)
        s.barcos.append((x, y, k, int(min([math.hypot(x-m["x"], y-m["y"]) for m in s.muelles if m["equipo"] != k] or [lejos/CEL])*CEL)))
        s.lugares.append(dict(tipo="USS", nombre=f"USS J{k+1} (portaaviones {L*CEL} m)", x=x, y=y, r=24))

    def _flota(s):
        rng = s.rng
        def agua(x0, y0, w, d): return 2 <= x0 and x0+w < N-2 and 2 <= y0 and y0+d < N-2 and s.mar[y0-1:y0+d+1, x0-1:x0+w+1].all() and not s.ocupado[y0:y0+d, x0:x0+w].any()
        puestos = {"DESTRUCTOR":0, "LANCHA PATRULLERA":0, "LANCHA":0}
        for _ in range(4000):
            x, y = rng.randint(4,N-40), rng.randint(4,N-40); h = rng.random() < .5
            if puestos["DESTRUCTOR"] < 3:
                w, d = (36,5) if h else (5,36)
                if agua(x,y,w,d):
                    z = -.5*LV; s.bloque(x,y,w,d,1.3,"DESTRUCTOR", z=z)
                    for t in (6, 14, 24):
                        a = (x+t, y+1, 5, 3) if h else (x+1, y+t, 3, 5); s.bloque(*a, 1.2 if t != 14 else 2.8, "DESTRUCTOR", z=z+1.3, color=(150,158,168))
                    puestos["DESTRUCTOR"] += 1
                    continue
            tipo = "LANCHA PATRULLERA" if puestos["LANCHA PATRULLERA"] < 8 else "LANCHA"
            if puestos[tipo] >= (8 if tipo != "LANCHA" else 26):
                if puestos["LANCHA"] >= 26: break
                continue
            L = 7 if tipo == "LANCHA PATRULLERA" else 3
            w, d = (L,2) if h else (2,L)
            if agua(x,y,w+(10 if h else 0),d+(0 if h else 10)):
                s.bloque(x,y,w,d,.6,tipo, z=-.5*LV)
                for i in range(1, 5):
                    a = (x+w+i*2-1, y+(i%2), 1, 1) if h else (x+(i%2), y+d+i*2-1, 1, 1); s.bloque(*a, .05, "ESTELA", z=-.48*LV)
                puestos[tipo] += 1
        for q in list(s.props):
            pass

    # ---------- trama urbana densa
    def _calles(s, l):
        rng = s.rng; x0, y0, r = l["x"], l["y"], l["r"]
        ciudad = l["tipo"] == "CIUDAD"
        ang = rng.uniform(-.7,.7); l["ang"] = ang
        Y, X = np.mgrid[0:N,0:N]; dx, dy = X-x0, Y-y0
        u = dx*math.cos(ang) + dy*math.sin(ang) + (s.ruido-.5)*7
        v = -dx*math.sin(ang) + dy*math.cos(ang) + (s.grano-.5)*3 + (s.ruido-.5)*5
        zona = s._mancha(x0, y0, r, .42) & (s.T != g.AGUA)
        paso_u, paso_v = (17, 22) if ciudad else (16, 20)
        calles = zona & (((u % paso_u) < 2) | ((v % paso_v) < 2))
        av = np.zeros((N,N), bool)
        if ciudad:
            av = zona & ((np.abs(v) < 1.7) | (np.abs(u - v*.8) < 1.4))
            calles |= av
        s.via |= calles; s.calle |= calles; s.avenida |= av; l["zona"] = zona; l["calles"] = calles; l["lineas"] = []
        s.S[zona] = 0

    def _cercar(s, x0, y0, x1, y1):
        """Cerco en el borde del rectangulo [x0,x1] x [y0,y1], con una tranquera. No bloquea el paso."""
        if x0 < 1 or y0 < 1 or x1 >= N-1 or y1 >= N-1: return
        M = s.cercos
        M[y0, x0:x1+1] = True; M[y1, x0:x1+1] = True; M[y0:y1+1, x0] = True; M[y0:y1+1, x1] = True
        xm = (x0+x1)//2; M[y1, xm:xm+2] = False

    def _ciudad(s, l):
        rng = s.rng; x0, y0, r, zona = l["x"], l["y"], l["r"], l["zona"]
        ciudad = l["tipo"] == "CIUDAD"
        plaza = s._mancha(x0, y0, 9 if ciudad else 6, .25) & zona
        s.S[plaza] = CIUDAD_PISO; ya = s.ocupado.copy(); s.ocupado |= plaza
        def arbol(a, b):
            s.bloques.append(dict(x=a, y=b, w=1, d=1, z=float(s.H[b,a])*LV, a=rng.uniform(.9,1.7), c=g.COL["ARBOL DE PLAZA"], t="ARBOL DE PLAZA"))
        for _ in range(55 if ciudad else 24):
            a, b = x0+rng.randint(-9,9), y0+rng.randint(-9,9)
            if plaza[b,a] and not s.via[b,a]: arbol(a, b)
        s.pref_cerca("I", x0, y0, 22, 200, 9)
        if ciudad:
            s._manzana_grande("H", x0, y0, r, plaza)
            for _ in range(3): s.pref_cerca("D", x0, y0, r*.4, 80, 8)
        for _ in range(3): s.pref_cerca("C", x0, y0, r, 60, r*.4)
        ys, xs = np.nonzero(zona & ~s.via & g.dilatar(s.calle, 5))
        orden = np.argsort(np.hypot(xs-x0, ys-y0) + np.array([rng.random()*9 for _ in xs]))
        techos = [(196,112,84),(206,200,190),(226,214,190),(168,98,76),(188,178,168),(214,170,128),(150,80,62),(96,118,146)]
        for i in orden:
            x, y = int(xs[i]), int(ys[i])
            if s.ocupado[y,x]: continue
            centro = ciudad and math.hypot(x-x0, y-y0) < r*.3
            q = rng.random()
            if centro and q < .45: tipo, alto = rng.choice([("EDIFICIO",rng.uniform(2.4,3.2)),("DEPARTAMENTOS",rng.uniform(2.4,3.2)),("COMERCIO",1.8),("GALERÍA",1.8)])
            elif q < .06: tipo, alto = "COMERCIO", 1.4
            elif q < .09: tipo, alto = "RUINAS", .8
            else: tipo, alto = "CASA", rng.choice([1.3,1.5,1.7,2.0])
            col = g.COL["RUINAS"] if tipo == "RUINAS" else rng.choice(techos)
            for w,d in ((rng.randint(2,3), rng.randint(2,3)), (2,2)):
                if s.poner(x, y, w, d, alto, col, tipo, 1 if centro or rng.random() < .35 else 2):
                    if tipo == "CASA" and rng.random() < .8:
                        s._cercar(x-1, y-1, x+w, y+d)
                        if rng.random() < .5 and not s.via[y+d, x-1] and not s.ocupado[y+d, x-1]: arbol(x-1, y+d)
                    break
        s.ocupado = ya | (s.ocupado & ~plaza)

    def _agro(s):
        """Campos cercados alrededor de los poblados, algunos con casa de chacra."""
        rng = s.rng
        ocup = s.ocupado | s.via | s.senda | (s.T != g.TIERRA) | ~np.isin(s.S, (0, v4.BARRO, v4.PLAZA if False else 0)) | s.evitar
        for l in s.lugares:
            if "zona" in l: ocup |= l["zona"]
        for _ in range(40000):
            if s.ncampos >= 170: break
            w, h = rng.randint(8,20), rng.randint(7,15); x, y = rng.randint(12,N-36), rng.randint(12,N-36)
            a = rng.uniform(-.35,.35); ca, sa = math.cos(a), math.sin(a)
            pts = [(14+ca*u-sa*v, 14+sa*u+ca*v) for u,v in ((-w/2,-h/2),(w/2,-h/2),(w/2,h/2),(-w/2,h/2))]
            im = Image.new("1", (29,29), 0); ImageDraw.Draw(im).polygon(pts, fill=1); M = np.array(im, bool)
            z = (slice(y, y+29), slice(x, x+29))
            if ocup[z][M].any(): continue
            hh = s.H[z][M]
            if hh.max()-hh.min() > 1.6 or hh.max() > 5.5: continue
            s.S[z][M] = rng.choice([v4.CAMPO1, v4.CAMPO2, v4.CAMPO3])
            dentro = M & np.roll(M,1,0) & np.roll(M,-1,0) & np.roll(M,1,1) & np.roll(M,-1,1)
            borde = M & ~dentro; borde[14+int(h/2)-2:, 13:16] = False
            s.cercos[z] |= borde; ocup[z] |= M | np.roll(M,1,0) | np.roll(M,-1,0) | np.roll(M,1,1) | np.roll(M,-1,1); s.ncampos += 1
            if rng.random() < .45:
                for _ in range(12):
                    cx, cy = x+rng.randint(0,26), y+rng.randint(0,26)
                    if not ocup[cy-1:cy+4, cx-1:cx+4].any() and s.poner(cx, cy, 3, 2, rng.choice([1.3,1.6]), (206,200,190), "CASA AISLADA", 1):
                        s._cercar(cx-1, cy-1, cx+3, cy+2); ocup[cy-2:cy+4, cx-2:cx+5] = True; break

        # mapas sin poblados grandes (archipielago): caserios sueltos con cerco
        casas = sum("CASA" in b["t"] for b in s.bloques)
        for _ in range(60000):
            if casas >= 380: break
            x, y = rng.randint(14,N-18), rng.randint(14,N-18)
            w, d = rng.randint(2,3), 2
            if s.evitar[y,x] or (s.S[y,x] == RIEL): continue
            if s.poner(x, y, w, d, rng.choice([1.3,1.6,2.0]), rng.choice([(196,112,84),(226,214,190),(150,80,62),(96,118,146)]), "CASA", 2):
                casas += 1
                if rng.random() < .7: s._cercar(x-1, y-1, x+w, y+d)

    def _pisos4(s):
        for b in s.bloques:
            if any(k in b["t"] for k in NO_EDIFICIO): continue
            suelo = float(s.H[b["y"], b["x"]])*LV
            if b["z"]+b["a"]-suelo > TOPE:
                b["z"] = min(b["z"], suelo+TOPE-.4); b["a"] = max(.4, suelo+TOPE-b["z"])

    def _manzana_grande(s, cod, x0, y0, r, plaza):
        """Une manzanas: borra las calles de adentro y planta un edificio grande rodeado de calle."""
        p = it.P[cod]; w, d = round(p["w"]/CEL), round(p["d"]/CEL)
        for k in range(300):
            a = s.rng.random()*6.283; q = 12 + (r-16)*(k/300)
            x, y = int(x0+q*math.cos(a))-w//2, int(y0+q*math.sin(a))-d//2
            z = (slice(y-2, y+d+2), slice(x-2, x+w+2))
            if (s.T[z] != g.TIERRA).any() or s.ocupado[z].any() or plaza[z].any() or (s.S[z] == RIEL).any(): continue
            h = float(round(float(np.median(s.H[z]))))
            if np.abs(s.H[z]-h).max() > 1: continue
            s.H[z] = h; s.pin[z] = True
            for M in (s.via, s.calle, s.avenida, s.senda):
                sub = M[z]; sub[2:-2, 2:-2] = False
            borde = np.ones((d+4, w+4), bool); borde[2:-2, 2:-2] = False
            s.via[z] |= borde; s.calle[z] |= borde
            return s.pref(cod, x, y, False, 0)
        return False

    def _construir(s):
        for l in s.lugares:
            if l["tipo"] in ("CIUDAD","PUEBLO") and "zona" in l:
                self_pin = l["zona"] & (s.T == g.TIERRA)
                s._ciudad(l)
                if l["tipo"] == "PUEBLO": s._campos(l["x"], l["y"], l["r"])
        todos = s.lugares
        s.lugares = [l for l in todos if l["tipo"] not in ("CIUDAD","PUEBLO")]
        super()._construir()
        s.lugares = todos
        s._agro()
        for b in [b for b in s.bloques if b["t"] in ("CASA AISLADA","CASA ABANDONADA")]:
            s._cercar(b["x"]-2, b["y"]-2, b["x"]+b["w"]+1, b["y"]+b["d"]+1)
        s.cercos &= (s.T == g.TIERRA) & ~s.via & ~s.senda

    # ---------- caminos, rutas y tren
    def _red(s):
        for l in s.lugares:
            if l["tipo"] in ("CIUDAD","PUEBLO"):                       # la ciudad se asienta en un nivel parejo
                Z = s._mancha(l["x"], l["y"], l["r"], .42) & (s.T != g.AGUA) & ~s.evitar
                h = float(max(1, min(3, round(float(np.median(s.H[Z]))))))
                s.H[Z] = h; s.pin |= Z
        super()._red()
        fabr = s.evitar.copy()
        def ruta(a, b, ancho, nombre):
            g.Mapa._ruta(s, a, b, "v", ancho, fabr, nombre)
        P = [(l["x"], l["y"]) for l in s.lugares if l["tipo"] in ("CIUDAD","PUEBLO","AEROPUERTO","ASTILLERO DESTRUIDO","MANSIÓN DEL RISCO","CASCADA","LAGO","FÁBRICA ABANDONADA","REFINERÍA")]
        hechas = set()
        ciudades = [(l["x"], l["y"]) for l in s.lugares if l["tipo"] == "CIUDAD"]
        for i in range(len(ciudades)):
            for j in range(i+1, len(ciudades)): ruta(ciudades[i], ciudades[j], 2, "Autopista");
        for i,p in enumerate(P):
            cerca = sorted(range(len(P)), key=lambda j: math.hypot(P[j][0]-p[0], P[j][1]-p[1]))[1:3]
            for j in cerca:
                if (min(i,j), max(i,j)) not in hechas: hechas.add((min(i,j), max(i,j))); ruta(p, P[j], 1, "Camino vecinal")
        for l in s.lugares:                                 # subida en rampa hasta la puerta de cada mansion
            if l["tipo"] == "MANSIÓN DEL RISCO":
                g.Mapa._ruta(s, (l["x"], l["y"]), (l["x"], l["y"]-15), "v", 1, None, "Subida a la mansión")
        puente = s.via & (s.T == g.AGUA); s.T[puente] = g.PUENTE; s.H[puente] = 0
        s._rampas()
        s._tren()
        s._ramales()

    def _ramales(s):
        """Huellas de tierra hasta chacras y parajes: muchos caminos chicos, como en una foto satelital."""
        rng = s.rng; ys, xs = np.nonzero(s.via)
        if not len(xs): return
        im = Image.new("1", (N,N), 0); d = ImageDraw.Draw(im)
        for _ in range(240):
            x, y = rng.randint(24,N-25), rng.randint(24,N-25)
            if s.T[y,x] != g.TIERRA: continue
            i = int(np.argmin((xs-x)**2 + (ys-y)**2)); a, b = int(xs[i]), int(ys[i])
            L = math.hypot(a-x, b-y)
            if not (10 < L < 75): continue
            pts = [(a,b)]
            for k in range(1,6):
                t = k/6; j = rng.uniform(-4,4)
                pts.append((a+(x-a)*t - (y-b)/L*j, b+(y-b)*t + (x-a)/L*j))
            pts.append((x,y)); d.line(pts, fill=1, width=1)
        s.senda |= np.array(im, bool) & (s.T == g.TIERRA) & ~s.evitar & ~s.via

    def _tren(s):
        """Una linea continua: entra por un extremo de la tierra, para en las ciudades y sale por el otro."""
        ciud = [l for l in s.lugares if l["tipo"] == "CIUDAD"]
        stops = [(l["x"]+3, l["y"] + int(l["r"]*.55), l["nombre"]) for l in ciud]
        for l in s.lugares:
            if len(stops) >= 3: break
            if l["tipo"] in ("PUEBLO","REFINERÍA","FÁBRICA ABANDONADA") and all(math.hypot(l["x"]-a, l["y"]-b) > 90 for a,b,_ in stops):
                stops.append((l["x"]+2, l["y"] + int(l["r"]*.55), l["nombre"]))
        if len(stops) < 2: return
        stops = [(min(N-20,max(20,x)), min(N-20,max(20,y)), n) for x,y,n in stops]
        P = np.array([(x,y) for x,y,_ in stops], float); med = P.mean(0)
        eje = np.linalg.svd(P-med)[2][0]; nor = np.array((-eje[1], eje[0]))
        stops.sort(key=lambda q: (q[0]-med[0])*eje[0] + (q[1]-med[1])*eje[1])
        ys, xs = np.mgrid[14:N-14:6, 14:N-14:6]; xs, ys = xs.ravel(), ys.ravel()
        ok = (s.T[ys,xs] == g.TIERRA) & ~s.evitar[ys,xs]; xs, ys = xs[ok], ys[ok]
        def extremo(q, sg):
            pr = sg*((xs-q[0])*eje[0] + (ys-q[1])*eje[1]); pe = np.abs((xs-q[0])*nor[0] + (ys-q[1])*nor[1])
            i = int(np.argmax(pr - 1.1*pe)); return (int(xs[i]), int(ys[i]))
        nodos = [extremo(stops[0], -1)] + [(x,y) for x,y,_ in stops] + [extremo(stops[-1], 1)]
        cam, idx = [], []
        for i in range(len(nodos)-1):
            tramo = np.array(s._astar(nodos[i], nodos[i+1], None, "v"), float)
            n = len(tramo)
            suave = [tramo[max(0,k-min(9,k,n-1-k)):k+min(9,k,n-1-k)+1].mean(0) for k in range(n)]
            for a,b in zip(suave, suave[1:]):
                pasos = int(max(abs(b[0]-a[0]), abs(b[1]-a[1]))*2)+1
                for j in range(pasos+1):
                    q = (int(round(a[0]+(b[0]-a[0])*j/pasos)), int(round(a[1]+(b[1]-a[1])*j/pasos)))
                    if not cam or q != cam[-1]: cam.append(q)
            idx.append(len(cam)-1)
        agua = [s.T[y,x] != g.TIERRA for x,y in cam]
        h = [0.0 if a else float(s.H[y,x]) for (x,y),a in zip(cam, agua)]
        for _ in range(4):
            for orden, paso in ((range(1,len(cam)), -1), (range(len(cam)-2,-1,-1), 1)):
                for k in orden:
                    if not agua[k]: h[k] = min(h[k+paso]+.12, max(h[k+paso]-.12, h[k]))
        for (x,y),v,a in zip(cam,h,agua):
            zona = (slice(y-1,y+2), slice(x-1,x+2))
            if a: s.T[zona] = np.where(s.T[zona] == g.AGUA, g.PUENTE, s.T[zona]); s.H[zona] = np.where(s.T[zona] == g.PUENTE, 0, s.H[zona])
            else: s.H[zona] = np.where(s.T[zona] == g.TIERRA, round(v*4)/4, s.H[zona])
            s.S[zona] = RIEL; s.senda[zona] = True; s.pin[zona] = True; s.calle[zona] = False; s.avenida[zona] = False
        s.trenes = [cam]
        for (x0,y0,nombre),k in zip(stops, idx[:-1]):
            s._estacion(cam, k, nombre)

    def _estacion(s, cam, k, nombre):
        """Explanada y edificio de estacion pegados a la via."""
        x, y = cam[k]; a, b = cam[max(0,k-8)], cam[min(len(cam)-1,k+8)]
        horiz = abs(b[0]-a[0]) >= abs(b[1]-a[1])
        w, d = (12,4) if horiz else (4,12)
        for sep in (3, 5, 8):
            for lado in (1,-1):
                ex, ey = (x-w//2, y+sep if lado > 0 else y-sep-d) if horiz else (x+sep if lado > 0 else x-sep-w, y-d//2)
                if not (8 < ex < N-w-8 and 8 < ey < N-d-8): continue
                z = (slice(ey-1,ey+d+1), slice(ex-1,ex+w+1))
                if (s.T[z] != g.TIERRA).any() or s.ocupado[z].any() or (s.S[z] == RIEL).any(): continue
                alt = float(round(float(s.H[y,x])))
                s.H[z] = alt; s.pin[z] = True; s.S[z] = CIUDAD_PISO
                for M in (s.via, s.senda, s.calle, s.avenida): M[z] = False
                if s.pref("E", ex, ey, not horiz, 0):
                    s.paradas.append(dict(nombre=nombre, x=x, y=y, k=k, ex=ex+w/2, ey=ey+d/2, horiz=horiz)); return
        s.paradas.append(dict(nombre=nombre, x=x, y=y, k=k, ex=x, ey=y, horiz=horiz))

    def _poner_trenes(s):
        for cam in s.trenes:
            ks = [p["k"] for p in s.paradas]
            for i in [max(0, ks[0]-14), int(len(cam)*.82)] + ([max(0, ks[-1]-14)] if len(ks) > 2 else []):
                for v in range(6):
                    for k in range(5):
                        j = i + v*6 + k
                        if j >= len(cam): break
                        x, y = cam[j]; loco = v == 0
                        s.bloques.append(dict(x=x, y=y, w=1, d=1, z=float(s.H[y,x])*LV+.15, a=1.15 if loco else .95,
                                              c=g.COL["LOCOMOTORA"] if loco else [(86,104,136),(120,86,60),(96,118,84)][v % 3], t="LOCOMOTORA" if loco else "VAGÓN"))

    # ---------- gente y vehiculos (no cambian la movilidad)
    def _vida(s):
        rng = random.Random(s.num*13)
        def meter(tipo, x, y, ang, color):
            s.props.append((tipo, x, y, float(s.H[int(y),int(x)])*LV, ang, color))
        vereda = g.dilatar(s.calle, 1) & ~s.calle & ~s.ocupado & (s.T == g.TIERRA)
        plaza = (s.S == 0) & g.dilatar(s.calle, 6) & ~s.calle & ~s.ocupado & (s.T == g.TIERRA)
        for M, n in ((vereda, 2200), (s.calle & (s.T == g.TIERRA), 350), (plaza, 500), (s.via & (s.T == g.TIERRA) & ~s.calle, 250)):
            ys, xs = np.nonzero(M)
            for i in rng.sample(range(len(xs)), min(n, len(xs))):
                meter("persona", xs[i]+rng.uniform(.1,.9), ys[i]+rng.uniform(.1,.9), rng.random()*6.28, rng.choice(ROPA))
        ys, xs = np.nonzero(s.calle & (s.T == g.TIERRA))
        for i in rng.sample(range(len(xs)), min(650, len(xs))):
            y, x = int(ys[i]), int(xs[i])
            horiz = s.calle[y, max(0,x-3):x+4].sum() >= s.calle[max(0,y-3):y+4, x].sum()
            meter("bus" if rng.random() < .06 else "auto", x+.5, y+.5, 0 if horiz else 1, rng.choice(ROPA))

    def _balance(s):
        super()._balance()
        s._flota(); s._pisos4(); s._poner_trenes(); s._vida()

    def controles(s):
        base = super().controles()
        hay = lambda t: sum(l["tipo"] == t for l in s.lugares)
        ent = lambda c: sum(e["cod"] == c for e in s.entrables)
        base.append(("Ciudad densa", True, f"{sum(b['t'] in v3.CASAS for b in s.bloques)} construcciones · {int((s.calle).sum()*CEL*CEL/10000)} ha de calles"))
        cam = s.trenes[0] if s.trenes else []
        cont = len(cam) > 1 and all(max(abs(a[0]-b[0]), abs(a[1]-b[1])) <= 1 for a,b in zip(cam, cam[1:]))
        base.append(("Tren con vía continua", cont and len(s.paradas) >= 2, f"{len(cam)*CEL/1000:.1f} km · {len(s.paradas)} estaciones"))
        base.append(("Nada supera 4 pisos", s.max_alto <= TOPE+.01, f"máximo {s.max_alto*CEL:.1f} m"))
        base.append(("Predominan las casas", s.pct_casas >= 60, f"{s.pct_casas:.0f} % casas · {s.ncampos} campos cercados"))
        base.append(("Grandes obras", hay("AEROPUERTO") >= 1 and ent("H") >= 1, f"aeropuertos {hay('AEROPUERTO')} · hospitales {ent('H')} · estaciones {ent('E')} · astillero {hay('ASTILLERO DESTRUIDO')}"))
        base.append(("Agua y altura", hay("CASCADA") >= 1 and hay("MANSIÓN DEL RISCO") >= 1, f"cascadas {hay('CASCADA')} · mansiones {hay('MANSIÓN DEL RISCO')} · lagos {hay('LAGO')}"))
        return base

# ------------------------------------------------------------------ gente y vehiculos en 3D
def figura(F, tipo, x, y, z, ang, color, gid):
    c = g.caja
    if tipo in ("persona","soldado"):
        col = (86,100,62) if tipo == "soldado" else color
        c(F, x-.06,y-.04, x-.01,y+.04, z, z+.2, (52,56,72), gid); c(F, x+.01,y-.04, x+.06,y+.04, z, z+.2, (52,56,72), gid+6)
        c(F, x-.08,y-.055, x+.08,y+.055, z+.2, z+.36, col, gid+12); c(F, x-.04,y-.04, x+.04,y+.04, z+.36, z+.44, PIEL[gid % 3], gid+18)
        if tipo == "soldado": c(F, x+.08,y-.015, x+.11,y+.2, z+.24, z+.28, (40,40,40), gid+24)
        return
    horiz = int(round(ang)) % 2 == 0
    def r(a0,b0,a1,b1,z0,z1,cc,k):
        if horiz: c(F, x+a0,y+b0, x+a1,y+b1, z+z0, z+z1, cc, gid+k*6)
        else: c(F, x+b0,y+a0, x+b1,y+a1, z+z0, z+z1, cc, gid+k*6)
    if tipo == "auto":
        r(-.56,-.23,.56,.23,.06,.24,color,0); r(-.3,-.21,.24,.21,.24,.38,(70,90,110),1)
    elif tipo == "bus":
        r(-1.5,-.32,1.5,.32,.1,.78,color,0); r(-1.42,-.33,1.42,.33,.45,.66,(60,80,104),1)
    elif tipo == "camion":
        r(-1.0,-.32,.45,.32,.18,.82,(104,112,80),0); r(.5,-.3,1.0,.3,.1,.6,(84,92,66),1)
    elif tipo == "tanque":
        r(-1.0,-.45,1.0,.45,0,.3,(48,52,40),0); r(-.85,-.4,.85,.4,.3,.52,(96,108,70),1); r(-.3,-.27,.35,.27,.52,.74,(108,120,80),2); r(.35,-.05,1.5,.05,.6,.68,(60,64,48),3)

_geo = v3.geometria
def geometria(m, S, ventana=None, luces=False):
    F = _geo(m, S, ventana, luces)
    if ventana and ventana[2]-ventana[0] <= 300:
        x0,y0,x1,y1 = ventana
        M = m.cercos; mad = (112,78,48)
        ys, xs = np.nonzero(M[y0+2:y1-2, x0+2:x1-2])
        for j,(y,x) in enumerate(zip(ys+y0+2, xs+x0+2)):
            z = float(m.H[y,x])*LV; gid = 60_000_000 + j*18; cx, cy = x+.5, y+.5
            g.caja(F, cx-.07,cy-.07, cx+.07,cy+.07, z, z+.34, mad, gid)
            if M[y,x+1]: g.caja(F, cx,cy-.03, cx+1,cy+.03, z+.2, z+.27, mad, gid+6)
            if M[y+1,x]: g.caja(F, cx-.03,cy, cx+.03,cy+1, z+.2, z+.27, mad, gid+12)
        for i,(tipo,x,y,z,ang,col) in enumerate(m.props):
            if x0+2 <= x < x1-2 and y0+2 <= y < y1-2: figura(F, tipo, x, y, z, ang, col, 40_000_000 + i*40)
    return F
v3.geometria = geometria

_din = v3.dinamicas
def dinamicas(m):
    d = [x for x in _din(m) if x[0] not in ("Pueblos y casas aisladas","Territorio","Plazas")][:8]
    d.append(("Tren y aeropuerto", "El tren mueve tropas entre estaciones; volar la vía lo detiene. El aeropuerto da refuerzos aéreos."))
    d.append(("Civiles", "Pasean por veredas y plazas; huyen de los disparos. Sirven de referencia de escala."))
    return d
v3.dinamicas = dinamicas
_din_v4_ajustado = dinamicas

_vista = v3.vista
def vista(*a, **k):
    return _vista(*a, **k)

v4.NOTAS[49] += " Ahora: trama urbana densa y avenidas diagonales."
for _k, _v in (("Versión nueva", ["Ciudades abiertas y muchos caminos","Trenes","Ríos y lagos","Cascadas","Mansiones en riscos","Hospitales","Astilleros destruidos","USS más grandes","Lanchas","Aeropuertos y edificios transitables según Google Maps","Ciudadanos caminando, para ver la escala","Todo en el mismo PDF"]),):
    v4.IDEAS[4] = (v4.IDEAS[4][0], v4.IDEAS[4][1])
v4.IDEAS[1] = (v4.IDEAS[1][0], v4.IDEAS[1][1] + ["Ningún edificio de más de 4 pisos","Más casas que nada, campos y cercos","Ruta del ferrocarril a la vista","Mapas numerados del 01 al 11 e índice"])
v4.IDEAS[0] = ("Mapas y entrega", v4.IDEAS[0][1] + ["Ciudades y caminos densos como en Google Maps","Trenes","Ríos y lagos","Cascadas","Mansiones en riscos"])
v4.IDEAS[4] = ("Forma y referencias", v4.IDEAS[4][1] + ["Hospitales y aeropuertos transitables","Astilleros destruidos","USS más grandes y lanchas","Ciudadanos caminando, para ver la escala"])

# ------------------------------------------------------------------ vistas y laminas nuevas
def trazo_via(c, m, x0, y0, lado, region, grueso):
    qx, qy, s_ = region; k = lado/s_
    if not m.trenes: return
    cam = m.trenes[0]; pts = [(x0+(x+.5-qx)*k, y0+lado-(y+.5-qy)*k) for x,y in cam[::3]+[cam[-1]]]
    c.saveState()
    r = c.beginPath(); r.rect(x0, y0, lado, lado); c.clipPath(r, stroke=0, fill=0)
    ph = c.beginPath(); ph.moveTo(*pts[0])
    for q in pts[1:]: ph.lineTo(*q)
    c.setLineJoin(1); c.setStrokeColorRGB(1,1,1); c.setLineWidth(grueso*1.9); c.drawPath(ph, stroke=1, fill=0)
    c.setStrokeColorRGB(.08,.08,.1); c.setLineWidth(grueso); c.drawPath(ph, stroke=1, fill=0)
    c.setStrokeColorRGB(1,1,1); c.setLineWidth(grueso*.45); c.setDash(3,3); c.drawPath(ph, stroke=1, fill=0)
    c.restoreState()

_plano = v3.plano
def plano(c, m, R, x0, y0, lado, region, etiquetas):
    _plano(c, m, R, x0, y0, lado, region, etiquetas)
    trazo_via(c, m, x0, y0, lado, region, 1.6 if region[2] == N else 2.6)
v3.plano = plano

def pag_tren(c, m, R):
    g.cabecera(c, m, "Recorrido del ferrocarril")
    lado = PH-46-34; x0, y0 = 30, 16
    c.drawImage(ImageReader(io.BytesIO(R["planta"])), x0, y0, lado, lado)
    c.setFillColorRGB(1,1,1); c.setFillAlpha(.38); c.rect(x0,y0,lado,lado,stroke=0,fill=1); c.setFillAlpha(1)
    trazo_via(c, m, x0, y0, lado, (0,0,N), 4.2)
    k = lado/N; cam = m.trenes[0]
    P = lambda x,y: (x0+(x+.5)*k, y0+lado-(y+.5)*k)
    c.setStrokeColorRGB(.1,.45,.95); c.setLineWidth(3.4)
    for j in m.puente_cel[::2]:
        a, b = P(*cam[j]), P(*cam[min(len(cam)-1,j+2)]); c.line(a[0],a[1],b[0],b[1])
    marcas = [("A", cam[0])] + [(str(i+1), (p["x"],p["y"])) for i,p in enumerate(m.paradas)] + [("B", cam[-1])]
    for txt,(x,y) in marcas:
        X, Y = P(x,y); g.rgb(c,(200,44,36) if txt.isdigit() else (30,34,40)); c.setStrokeColorRGB(1,1,1); c.setLineWidth(1.6)
        c.circle(X, Y, 9, stroke=1, fill=1); c.setFillColorRGB(1,1,1); c.setFont("TB",10); c.drawCentredString(X, Y-3.4, txt)
    x = x0+lado+22; w = PW-x-24; y = PH-72
    y = g.titulo_sec(c, x, y, "Itinerario")
    largo = [0.0]
    for a,b in zip(cam, cam[1:]): largo.append(largo[-1] + math.hypot(b[0]-a[0], b[1]-a[1])*CEL)
    filas = [("A", "Entrada de la línea", 0.0)] + [(str(i+1), f"Estación «{p['nombre']}»", largo[p["k"]]) for i,p in enumerate(m.paradas)] + [("B", "Fin de la línea", largo[-1])]
    for n_,txt,d in filas:
        g.rgb(c,(200,44,36) if n_.isdigit() else (30,34,40)); c.circle(x+8, y+3, 7.5, stroke=0, fill=1)
        c.setFillColorRGB(1,1,1); c.setFont("TB",9); c.drawCentredString(x+8, y, n_)
        g.rgb(c,(20,22,26)); c.setFont("T",10); c.drawString(x+22, y, txt); c.setFont("TB",10); c.drawRightString(x+w, y, f"km {d/1000:.2f}"); y -= 22
    y -= 8; y = g.titulo_sec(c, x, y, "Datos")
    for t_ in (f"Largo total: {largo[-1]/1000:.2f} km, una sola línea continua.", f"Estaciones: {len(m.paradas)}. Puentes ferroviarios: {m.puentes_tren} (azul en la planta).",
               f"Un tren a 20 m/s la recorre en {largo[-1]/20/60:.1f} min.", "Volar un puente o la vía corta el traslado de tropas entre estaciones."):
        g.rgb(c,(40,44,50)); y = g.parrafo(c, t_, x, y, w, 9.5, 13) - 6
    c.showPage()
    if R["tren"]:
        g.cabecera(c, m, "Ferrocarril: estaciones y puentes")
        wd, hd = (PW-70)/2, (PH-46-60)/2
        for i,(tit,img,et) in enumerate(R["tren"][:4]):
            g.imagen(c, img, 28+(i%2)*(wd+14), 16+(1-i//2)*(hd+18), wd, hd, et, 6.2, tit)
        c.showPage()

def lamina_escala():
    """Todos a la misma escala sobre un piso de referencia."""
    F = []
    def c(x0,y0,x1,y1,z0,z1,col,gid): g.caja(F,x0,y0,x1,y1,z0,z1,col,gid)
    for i in range(46):
        c(i, -3, i+1, 9, -.3, 0, (176,172,162) if i % 2 else (188,184,174), 10+i*6)
    rot = []
    def nombre(x, z, t): rot.append((x, 1.0, z, t))
    figura(F,"persona",1.0,2,0,0,(208,60,50),1000); nombre(1.0,.8,"Persona 1,75 m")
    figura(F,"soldado",2.6,2,0,0,(86,100,62),1100); nombre(2.6,1.6,"Soldado 1,75 m")
    figura(F,"auto",4.6,2,0,0,(50,100,190),1200); nombre(4.6,.9,"Auto 4,5 m")
    figura(F,"camion",7.2,2,0,0,(104,112,80),1300); nombre(7.2,2.0,"Camión 8 m")
    figura(F,"tanque",10.4,2,0,0,(96,108,70),1400); nombre(10.4,1.3,"Tanque 9 m")
    figura(F,"bus",14.2,2,0,0,(230,130,40),1500); nombre(14.2,1.7,"Colectivo 12 m")
    c(17,1,20.5,2.4,.15,1.1,(176,48,40),1600); c(20.8,1,24,2.4,.15,.95,(86,104,136),1610); nombre(20.5,2.0,"Tren: 14 m por vagón")
    c(25.5,0,28.5,4,0,1.7,(214,188,150),1700); c(25.4,.6,28.6,3.4,1.7,2.4,(150,80,62),1710); nombre(27,3.2,"Casa 12 × 16 m, 9,5 m")
    c(30,0,35,5,0,3.2,(236,236,232),1800)
    for k in range(4):
        for q in range(6): c(30.4+q*.75, -.05, 30.9+q*.75, 0, .25+k*.75, .65+k*.75, (70,100,130), 1900+k*60+q*6)
    nombre(32.5,5.6,"Hospital 4 pisos, 13 m")
    c(37,1,39.5,3.5,0,3.0,(150,160,176),2600); nombre(38.2,3.9,"Máximo: 4 pisos")
    c(41.5,.5,43,3,.3,1.4,(222,224,228),2700); c(39.8,1.4,44.8,2.2,.8,1.1,(222,224,228),2710); nombre(42.3,2.6,"Avión 40 m (recortado)")
    cam = g.Camara(2400, 900, (22, 2, 4), 270+8, 14); cam.encuadrar(F)
    img = Image.fromarray(v3.render(F, cam, "dia"))
    et = [(float(p[0])/cam.W, float(p[1])/cam.H, t, (40,40,48)) for x,y,z,t in rot for p in [cam.proyectar((x,y,z))]]
    return g.jpgim(img, 80), et

def trabajo(num):
    g.fuentes()
    m = Mapa(num); R = v3.vistas(m)
    S = g.sombras(m)
    def v(x, y, az, el, dist, r, luz="dia", W=1600, H=960, ancho=1000, et=0):
        F = geometria(m, S, v3.ventana(x, y, r), luces=(luz == "noche"))
        cam = g.Camara(W, H, (x, y, float(m.H[int(y),int(x)])*LV+.6), az, el, dist=dist, fov=46)
        img = v3.render(F, cam, luz, .4)
        et_ = g.anclas(m, cam, maximo=et, filtro=lambda b: b["t"] in ("TERMINAL DE AEROPUERTO","TORRE DE CONTROL","HOSPITAL GENERAL","ESTACIÓN DE TREN","MANSIÓN DEL RISCO","NAVE DE ASTILLERO EN RUINAS")) if et else []
        return (v3.jpg(img, ancho, 66), et_)
    ciud = [l for l in m.lugares if l["tipo"] == "CIUDAD"]
    c = ciud[0] if ciud else next(l for l in m.lugares if l["tipo"] == "PUEBLO")
    # punto de calle cercano al centro para la vista a nivel de peaton
    ys, xs = np.nonzero(m.calle & (m.T == g.TIERRA) & ~m.ocupado)
    i = int(np.argmin(np.hypot(xs-c["x"]-14, ys-c["y"]-6))); sx, sy = float(xs[i])+.5, float(ys[i])+.5
    ang = math.degrees(c.get("ang", 0))
    for k,(dx,dy,t) in enumerate((("persona",0,0),)): pass
    rng = random.Random(num)
    horiz = m.calle[int(sy), int(sx)-4:int(sx)+5].sum() >= m.calle[int(sy)-4:int(sy)+5, int(sx)].sum()
    az = 180 if horiz else 270
    for k in range(26):
        d_, q = rng.uniform(-9,6), rng.uniform(-1.4,1.4)
        x, y = (sx+d_, sy+q) if horiz else (sx+q, sy+d_)
        if m.T[int(y),int(x)] == g.TIERRA and not m.ocupado[int(y),int(x)]:
            m.props.append(("persona" if k % 7 else "soldado", x, y, float(m.H[int(y),int(x)])*LV, 0, rng.choice(ROPA)))
    for tipo, off in (("auto",-3.5),("tanque",-6.5),("bus",-11)):
        x, y = (sx+off, sy+.3) if horiz else (sx+.3, sy+off)
        m.props.append((tipo, x, y, float(m.H[int(y),int(x)])*LV, 0 if horiz else 1, rng.choice(ROPA)))
    R["peaton"] = v(sx, sy, az, 6, 7.5, 70, W=1900, H=900, ancho=1300)
    R["vereda"] = v(sx, sy, az+28, 24, 17, 70)
    R["barrio"] = v(sx, sy, az+40, 34, 44, 90)
    R["densa"] = v(c["x"], c["y"], 250, 40, 115, 130, W=1900, H=960, ancho=1300)
    R["obras"] = []
    def agregar(titulo, x, y, az_, el, dist, r=110, et=4): R["obras"].append((titulo,) + v(x, y, az_, el, dist, r, et=et))
    if "aeropuerto" in m.sitios: agregar("Aeropuerto: pista, plataforma, terminal y torre", *m.sitios["aeropuerto"], 256, 32, 105, 130)
    else: agregar("Ciudad", c["x"], c["y"], 215, 30, 90)
    est = next((e for e in m.entrables if e["cod"] == "E"), None)
    if m.trenes:
        cam_ = m.trenes[0]; j = min(len(cam_)-1, int(len(cam_)*.35)+16); agregar("Tren y vía", *cam_[j], 238, 46, 44, 80)
    hos = next((e for e in m.entrables if e["cod"] == "H"), None)
    if hos: agregar("Hospital general", hos["x"]+hos["w"]/2, hos["y"]+hos["d"]/2, 244, 30, 38, 80)
    if "astillero" in m.sitios:
        x,y,dx,dy = m.sitios["astillero"]; agregar("Astillero destruido", x, y, math.degrees(math.atan2(dy,dx))+32, 30, 80, 110)
    if "cascada" in m.sitios: agregar("Cascada", *m.sitios["cascada"], 74, 18, 52, 90, 0)
    if "mansion" in m.sitios: agregar("Mansión en el risco", *m.sitios["mansion"], 68, 24, 46, 80)
    if "lago" in m.sitios: agregar("Lago", *m.sitios["lago"], 230, 30, 66, 90, 0)
    if m.barcos:
        x,y = m.barcos[0][:2]; agregar("Portaaviones, destructores y lanchas", x, y, 222, 24, 100, 150, 0)
    l = next((l for l in m.lugares if l["tipo"] == "BARRACAS ABANDONADAS"), None)
    if l: agregar(f"Barracas abandonadas «{l['nombre']}»", l["x"], l["y"], 236, 34, 60, 90, 0)
    R["tren"] = []
    cam_ = m.trenes[0] if m.trenes else []
    for p in m.paradas[:3]:
        R["tren"].append((f"Estación «{p['nombre']}»",) + v(p["ex"], p["ey"], 250 if p["horiz"] else 200, 30, 36, 70))
    puente = [j for j,(x,y) in enumerate(cam_) if m.T[y,x] == g.PUENTE]
    for tit, j in ([("Puente ferroviario", puente[len(puente)//2])] if puente else []) + [("La formación en viaje", int(len(cam_)*.27)+14), ("Vía en campo abierto", int(len(cam_)*.5))]:
        if len(R["tren"]) >= 4 or not cam_: break
        j = min(len(cam_)-1, j); R["tren"].append((tit,) + v(*cam_[j], 232, 34, 30, 60))
    m.puentes_tren = sum(1 for a,b in zip([0]+puente, puente) if b-a > 1)
    m.puente_cel = puente
    edif = [b for b in m.bloques if b["t"] in v3.CASAS or "ABANDONAD" in b["t"]]
    m.pct_casas = 100*sum("CASA" in b["t"] for b in edif)/max(1,len(edif))
    m.max_alto = max(b["z"]+b["a"]-float(m.H[b["y"],b["x"]])*LV for b in m.bloques if not any(k in b["t"] for k in NO_EDIFICIO) and b["t"] not in ("LOCOMOTORA","VAGÓN"))
    for k in ("im",): m.__dict__.pop(k, None)
    m.n_gente = sum(p[0] == "persona" for p in m.props); m.props = []
    for k in ("ocupado","pasoI","pasoV","alcV","ruido","seed","evitar"): m.__dict__.pop(k, None)
    for l in m.lugares: l.pop("zona", None); l.pop("calles", None)
    print(f"  {num:03d} listo", flush=True)
    return m, R

def pag_escala(c, m, R):
    g.cabecera(c, m, "Escala humana: la calle")
    g.imagen(c, R["peaton"][0], 28, PH-46-24-470, PW-56, 470, [], 6, "A la altura de la calle: civiles, soldados, auto, tanque y colectivo (una persona mide 1,75 m)")
    w = (PW-70)/2; h = PH-46-24-470-44
    g.imagen(c, R["vereda"][0], 28, 18, w, h, [], 6, "La misma esquina desde un balcón (17 celdas = 68 m)")
    g.imagen(c, R["barrio"][0], 42+w, 18, w, h, [], 6, f"El barrio · {m.n_gente} civiles repartidos en el mapa")
    c.showPage()
    g.cabecera(c, m, "La ciudad: casas, patios y cercos")
    g.imagen(c, R["densa"][0], 28, 20, PW-56, PH-92, [], 6, "Casas bajas con patio y cerco, pocas construcciones altas en el centro, plaza y avenidas")
    c.showPage()

def pag_obras(c, m, R):
    obras = R["obras"]
    wd, hd = (PW-70)/2, (PH-46-60)/2
    for p in range(0, len(obras), 4):
        g.cabecera(c, m, "Obras, paisaje y flota")
        for i,(tit,img,et) in enumerate(obras[p:p+4]):
            g.imagen(c, img, 28+(i%2)*(wd+14), 16+(1-i//2)*(hd+18), wd, hd, et, 6.2, tit)
        c.showPage()

def recorte(n):
    im = Image.open(os.path.join(REFS, f"{n}.jpg")).crop((74,176,1150,1200))
    a = np.asarray(im.convert("L"), float); f = np.nonzero(a.mean(1) > 12)[0]; im = im.crop((0,0,im.width,int(f[-1])+1))
    return g.jpgim(im.resize((800, int(800*im.height/im.width)), Image.LANCZOS), 68)

def pag_refs(c, res, lugares):
    R = res[0][1]
    obra = {t: (t, i, e) for t,i,e in R["obras"]}
    def busca(pref):
        for _, Rm in res:
            for t,i,e in Rm["obras"]:
                if t.startswith(pref): return (t,i,e)
    pares = [(908, ("Ciudad del mapa", R["densa"][0], [])), (903, busca("Aeropuerto")), (905, busca("Tren")), (904, busca("Hospital")),
             (906, busca("Astillero")), (907, busca("Cascada")), (909, busca("Mansión")), (911, busca("Lago")), (910, busca("Portaaviones")),
             (901, ("Muelle armado y escalonado", R["esc"][0][1], [])), (902, ("Refinería", R["esc"][2][1], []))]
    pares = [p for p in pares if p[1]]
    for i in range(0, len(pares), 2):
        v4.cabecera_simple(c, "Google Maps frente al juego: obra por obra", "Izquierda: captura satelital real. Derecha: cómo quedó en el mapa.")
        for fila,(n,vis) in enumerate(pares[i:i+2]):
            y = 26 + (1-fila)*386
            c.drawImage(ImageReader(io.BytesIO(recorte(n))), 28, y, 411, 352)
            g.rgb(c,(20,22,26)); c.setFont("TB",10); c.drawString(28, y+358, lugares[str(n)][0])
            g.imagen(c, vis[1], 458, y, PW-486, 352, [], 6, vis[0])
        g.rgb(c,(110,112,118)); c.setFont("T",7); c.drawString(28, 12, "Imágenes satelitales: Google Maps y sus proveedores (atribución al pie de cada captura). Sólo como referencia de diseño.")
        c.showPage()

def portada(c, res):
    g.rgb(c,(24,30,40)); c.rect(0,0,PW,PH,stroke=0,fill=1)
    c.setFillColorRGB(1,1,1); c.setFont("TB",40); c.drawString(50, PH-90, f"{len(res)} mapas RTS · 2 × 2 km · 2 a 5 jugadores")
    g.rgb(c,(240,200,80)); c.setFont("T",14); c.drawString(50, PH-118, "Pueblos bajos · patios y campos cercados · tren · aeropuerto · hospitales · astillero · portaaviones · cascadas y mansiones · civiles a escala")
    for i,(m,R) in enumerate(res):
        x = 50+(i%6)*186; y = PH-340-(i//6)*220
        g.foto(c, R["mini"], x, y, 170, 170)
        c.setFillColorRGB(1,1,1); c.setFont("TB",9.5); c.drawString(x, y-13, f"{m.num:02d} · {m.nombre}"[:36])
        c.setFont("T",8); c.drawString(x, y-24, f"{'nieve, barro y pasto' if m.num in v4.MIXTOS else m.bio} · antes {m.orig:03d}")
        c.linkRect("", f"m{m.num}", (x, y-24, x+170, y+170), relative=0)
    for i,(t,dest) in enumerate((("Escala comparada","escala"), ("Google Maps vs juego","refs"), ("Interiores","interiores"), ("Tus ideas","ideas"), ("Criterios","principios"))):
        g.rgb(c,(240,200,80)); c.setFont("TB",13); c.drawString(50+i*220, 60, "→ " + t)
        c.linkRect("", dest, (50+i*220, 52, 260+i*220, 76), relative=0)
    c.showPage()

def marca(c, clave, titulo):
    c.bookmarkPage(clave); c.addOutlineEntry(titulo, clave, 0)

def cabecera(c, m, sub):
    g.rgb(c,(24,30,40)); c.rect(0, PH-46, PW, 46, stroke=0, fill=1)
    g.rgb(c,(240,200,80)); c.setFont("TB",24); c.drawString(28, PH-33, f"{m.num:02d}")
    c.setFillColorRGB(1,1,1); c.setFont("TB",17); c.drawString(72, PH-28, m.nombre)
    c.setFont("T",9); c.drawString(72, PH-40, f"{m.cnombre} · bioma {m.bio} · {N*CEL} × {N*CEL} m · {m.niveles} alturas de terreno")
    c.drawRightString(PW-28, PH-28, sub)
g.cabecera = cabecera

class Lienzo(rl.Canvas):
    def addOutlineEntry(s, title, key, level=0, closed=None):
        if key.startswith("m") and key[1:].isdigit(): title = f"{int(key[1:]):02d} · {title[4:]}"
        return super().addOutlineEntry(title, key, level, closed)

def renumerar(res):
    viejo = {}
    for i,(m,_) in enumerate(res): viejo[i+1] = m.num; m.orig = m.num; m.num = i+1
    rec = v4.recorte
    v4.recorte = lambda n: rec(viejo[n])
    globals()["recorte_ref"] = rec
    v4.NOTAS = {k: v4.NOTAS[o] for k,o in viejo.items()}
    v4.MIXTOS = {k for k,o in viejo.items() if o in v4.MIXTOS}
    return viejo

def indice(ruta):
    """Indice despues de la portada y numero en cada pagina."""
    import pymupdf
    d = pymupdf.open(ruta); toc = d.get_toc()
    d.new_page(pno=1, width=PW, height=PH); p = d[1]
    toc = [[n, t, pg+1 if pg > 1 else pg] for n,t,pg in toc]
    total = d.page_count
    mapas = [(t,pg) for n,t,pg in toc if t[:2].isdigit()]
    otros = [(t,pg) for n,t,pg in toc if not t[:2].isdigit()]
    nb, nr = "hebo", "helv"
    p.draw_rect(pymupdf.Rect(0,0,PW,52), color=None, fill=(24/255,30/255,40/255))
    p.insert_text((40,34), "Índice", fontname=nb, fontsize=22, color=(1,1,1))
    def fila(x, y, t, pg, hasta, ancho):
        p.insert_text((x,y), t, fontname=nb, fontsize=12, color=(.08,.09,.1))
        p.insert_text((x+ancho-90,y), f"págs. {pg}–{hasta}" if hasta > pg else f"pág. {pg}", fontname=nr, fontsize=10, color=(.3,.32,.36))
        p.insert_link({"kind": pymupdf.LINK_GOTO, "from": pymupdf.Rect(x, y-13, x+ancho, y+5), "page": pg-1})
    ordenados = sorted(pg for _,_,pg in toc) + [total+1]
    sig = lambda pg: min(q for q in ordenados if q > pg) - 1
    p.insert_text((40,90), "MAPAS", fontname=nb, fontsize=11, color=(.6,.34,.08))
    for i,(t,pg) in enumerate(mapas): fila(40, 116+i*30, t, pg, sig(pg), 440)
    p.insert_text((540,90), "GENERAL", fontname=nb, fontsize=11, color=(.6,.34,.08))
    for i,(t,pg) in enumerate(otros): fila(540, 116+i*30, t, pg, sig(pg), 440)
    p.insert_text((540,330), "Dentro de cada mapa, en este orden:", fontname=nb, fontsize=10, color=(.08,.09,.1))
    for i,t in enumerate(("planta general y 4 cuadrantes","axonométrica, USS, escenarios, horas, demolición","puestos de 2 a 5 jugadores y Google Maps","escala humana y ciudad","ferrocarril: recorrido, estaciones y puentes","obras, paisaje y flota")):
        p.insert_text((540,348+i*15), f"{i+1}. {t}", fontname=nr, fontsize=9.5, color=(.2,.22,.25))
    d.set_toc(toc)
    for i in range(1, total):
        pg = d[i]; marca_ = f"{i+1} / {total}"
        mio = [(t,q) for t,q in mapas if q <= i+1]
        if mio and i+1 <= sig(mio[-1][1]): marca_ = f"Mapa {mio[-1][0][:2]} · lámina {i+2-mio[-1][1]} de {sig(mio[-1][1])-mio[-1][1]+1}   |   {marca_}"
        an = pymupdf.get_text_length(marca_, nr, 8)
        r = pg.rect
        pg.draw_rect(pymupdf.Rect(r.width-an-20, r.height-13, r.width-6, r.height-2), color=None, fill=(1,1,1))
        pg.insert_text((r.width-an-13, r.height-4.5), marca_, fontname=nr, fontsize=8, color=(.2,.2,.24))
    d.save(ruta+".tmp", garbage=4, deflate=True); d.close(); os.replace(ruta+".tmp", ruta)

def comprimir(ruta):
    import pymupdf
    for q, dpi in ((60,96), (52,84), (44,74), (38,66)):
        if os.path.getsize(ruta) <= 29.3*1048576: return
        d = pymupdf.open(ruta); d.rewrite_images(dpi_threshold=dpi+6, dpi_target=dpi, quality=q)
        d.save(ruta+".tmp", garbage=4, deflate=True); d.close(); os.replace(ruta+".tmp", ruta)

if __name__ == "__main__":
    g.fuentes()
    nums = [int(a) for a in sys.argv[1:]] or v3.ELEGIDAS
    lugares = json.load(open(os.path.join(REFS, "lugares.json"), encoding="utf-8"))
    with Pool(min(5, len(nums))) as p: res = p.map(trabajo, nums, chunksize=1)
    for m,_ in res:
        print(f"{m.num:03d} " + " | ".join(f"{'OK' if ok else 'XX'} {det}" for _,ok,det in m.controles()))
    viejo = renumerar(res)
    lugares.update({f"n{k}": lugares[str(o)] for k,o in viejo.items()})
    lugares.update({str(k): lugares[f"n{k}"] for k in viejo})
    ruta = os.path.join(AQUI, "11_Mapas_RTS_v6.pdf" if len(nums) == len(v3.ELEGIDAS) else "prueba.pdf")
    c = Lienzo(ruta, pagesize=(PW,PH), pageCompression=1); c.setTitle("Mapas RTS v6")
    portada(c, res)
    marca(c, "escala", "Escala comparada")
    v4.cabecera_simple(c, "Escala comparada", "Todo dibujado a la misma escala que los mapas (1 celda = 4 m).")
    img, et = lamina_escala(); g.imagen(c, img, 28, 250, PW-56, 440, et, 8.5, "De una persona a un edificio de 4 pisos")
    g.rgb(c,(30,34,40)); y = 220
    for t in ("Mapa: 2048 × 2048 m. Un soldado a 5 m/s tarda casi 7 minutos en cruzarlo; un tanque a 10 m/s, unos 3 y medio.",
              "Manzana de ciudad: 52 × 68 m con calles de 8 m; avenidas de 16 m.", "Portaaviones: 352 m. Destructor: 144 m. Lancha patrullera: 28 m.",
              "Aeropuerto: pista de 470 m. Terminal de 80 × 28 m."):
        c.setFont("T",11); c.drawString(40, y, "• " + t); y -= 19
    c.showPage()
    marca(c, "refs", "Google Maps vs juego"); pag_refs(c, res, lugares)
    marca(c, "ideas", "Todas tus ideas"); v4.pag_ideas(c)
    marca(c, "principios", "Criterios de diseño"); v4.pag_principios(c)
    marca(c, "interiores", "Interiores"); v4.pag_interiores(c, {cod: v4.isometrica(pf) for cod,pf in it.P.items()})
    for m,R in res:
        v3.paginas(c, m, R); R["_ir"] = None
        v4.pag_puestos(c, m, R); v4.pag_google(c, m, R, lugares); pag_escala(c, m, R); pag_tren(c, m, R); pag_obras(c, m, R)
    c.save(); comprimir(ruta); indice(ruta); print(ruta, f"{os.path.getsize(ruta)/1048576:.1f} MiB")
