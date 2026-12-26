# -*- coding: utf-8 -*-
"""Mapas RTS v2: 768 x 768 m, infanteria + vehiculos + construccion, mucho juego de alturas.
Uso:  python generar_v2.py           (los 100)
      python generar_v2.py 1 17 61   (muestra -> prueba.pdf)"""
import sys, os, math, heapq, io, random, json
from multiprocessing import Pool
import numpy as np
from PIL import Image, ImageDraw
from reportlab.pdfgen import canvas as rl
from reportlab.lib.pagesizes import A3, landscape
from reportlab.lib.utils import ImageReader
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont

N, CEL, LV = 192, 4, 1.25        # celdas por lado, metros por celda, alto de un nivel (5 m) en celdas
AQUI = os.path.dirname(os.path.abspath(__file__))
PW, PH = landscape(A3)
TIERRA, AGUA, PUENTE, VADO = 0, 1, 2, 3
CIMA = 6.6                       # por encima no se transita

TEMAS = [
 ("macizo","Macizo central","templada","Un macizo de 35 m domina el centro: se rodea con vehículos y se escala a pie."),
 ("anillo","Anillo de cumbres","rocosa","Un anillo montañoso con pocos pasos anchos y varias sendas de infantería."),
 ("canon","Gran cañón","desertica","Un cañón con río entre mesetas altas: puentes, vados y cornisas."),
 ("mesetas","Mesetas gemelas","desertica","Mesetas escalonadas con rampas para tanques y escaleras para infantería."),
 ("crater","Cráter de impacto","volcanica","El botín está en el fondo del cráter, bajo fuego de todo el borde."),
 ("terrazas","Terrazas escalonadas","templada","Seis niveles concéntricos: cada escalón es una línea de defensa."),
 ("cruz","Valles cruzados","selva","Dos grandes valles se cruzan entre sierras; el cruce decide la partida."),
 ("islas","Archipiélago","templada","Islas unidas por puentes destruibles y vados someros."),
 ("cordillera","Cordillera divisoria","rocosa","Una cadena de 35 m separa las mitades: tres pasos y varias sendas."),
 ("ciudadela","Ciudadela","templada","Una fortaleza escalonada en el centro, con accesos opuestos."),
 ("delta","Delta de brazos","selva","Brazos de río dejan lenguas de tierra: puentes y vados como claves."),
 ("riscos","Laberinto de riscos","rocosa","Riscos de distinta altura: emboscadas, atajos y desfiladeros."),
 ("volcan","Volcán y ríos de lava","volcanica","Cono volcánico con foso de lava; se cruza por pasarelas."),
 ("ciudad","Ciudad en terrazas","urbana","Barrios a distinta altura, avenidas para blindados y callejones."),
 ("carriles","Tres desfiladeros","desertica","Tres corredores hundidos entre murallas naturales transitables a pie."),
 ("lago","Lago de montaña","templada","Un gran lago con istmo: rodear es seguro, cruzar es rápido."),
 ("colinas","Sierras dispersas","templada","Campo abierto con lomas escalonadas: maniobra y flanqueo de blindados."),
 ("espiral","Loma en espiral","rocosa","Se sube dando la vuelta, siempre a tiro de quien está arriba."),
 ("altiplano","Altiplano y bajos","desertica","Media cancha alta y media baja, unidas por cuestas largas."),
 ("presa","Presa y embalse","templada","La presa es el paso corto y alto; el fondo del valle, el largo."),
]
CONFIGS = [("rot180","1 vs 1 · simetría rotacional",2),("mirror","1 vs 1 · simetría espejo",2),
           ("rot90","4 jugadores (FFA o 2 vs 2)",4),("tri","3 jugadores · simetría radial",3),
           ("asym","Asedio asimétrico: atacante vs defensor",2)]
EPITETOS = ["Alfa","Bruma","Cóndor","Delta","Eco","Fénix","Gavilán","Hierro","Ícaro","Jaguar","Kilo","Lince",
            "Mistral","Nómade","Orión","Puma","Quebracho","Relámpago","Sierra","Trueno","Umbral","Víbora","Wayra","Xilón","Yunque","Zonda"]
BIOMAS = {
 "templada":  dict(n=[(96,132,72),(118,150,80),(142,166,88),(168,176,100),(184,166,112),(166,140,106),(150,132,116)], lad=(118,98,74), cima=(214,212,208), agua=(66,120,170), veg=(56,98,56)),
 "desertica": dict(n=[(190,152,100),(208,174,118),(222,190,134),(214,168,110),(198,142,94),(180,120,84),(158,106,80)], lad=(148,98,66), cima=(232,208,176), agua=(64,128,156), veg=(116,124,66)),
 "rocosa":    dict(n=[(118,128,104),(134,140,118),(150,150,134),(164,160,150),(176,172,164),(150,146,142),(132,128,128)], lad=(100,96,92), cima=(228,230,234), agua=(64,106,146), veg=(70,96,72)),
 "volcanica": dict(n=[(92,82,80),(108,94,90),(124,104,96),(140,112,100),(156,118,102),(124,92,84),(104,78,74)], lad=(70,56,54), cima=(170,128,108), agua=(234,108,36), veg=(98,88,60)),
 "selva":     dict(n=[(62,112,62),(80,130,70),(100,146,78),(126,160,84),(150,166,94),(140,136,92),(122,114,88)], lad=(98,80,58), cima=(182,180,160), agua=(54,120,128), veg=(34,82,46)),
 "urbana":    dict(n=[(138,136,132),(154,151,146),(170,166,158),(184,180,170),(196,190,178),(170,162,150),(150,142,132)], lad=(114,108,100), cima=(206,202,196), agua=(72,112,144), veg=(88,112,74)),
}
EQUIPO = [(50,104,200),(200,58,50),(224,166,30),(128,76,176)]
COL = {"EDIFICIO":(182,174,162),"RUINAS":(150,136,118),"ESCOMBROS":(114,106,98),"HOSPITAL":(232,232,228),"IGLESIA":(200,188,162),
 "RADAR":(112,146,164),"BUNKER":(98,108,86),"SILO":(186,190,196),"ANTENA":(176,86,62),"HANGAR":(128,142,156),"REFINERÍA":(170,128,88),
 "MERCADO":(196,152,108),"ESTACIÓN":(154,118,132),"PUENTE DESTRUIBLE":(190,150,100),"ROCA DESTRUIBLE":(204,104,40),"MURO":(140,134,124),
 "MINERAL":(56,196,220),"PETRÓLEO":(40,38,46),"PUNTO DE CONTROL":(244,200,44),"TORRE DE VIGÍA":(232,232,232),"SACOS (COBERTURA)":(176,160,108),
 "TRINCHERA":(92,74,54),"VEHÍCULO DESTRUIDO":(96,72,62),"POSICIÓN DE ARTILLERÍA":(120,128,70),"PUESTO DE MANDO":(208,158,56),
 "TALLER DE CAMPAÑA":(126,156,150),"BOSQUE":None,"ROCA":None,"FÁBRICA ABANDONADA":(146,118,102),"MONUMENTO":(216,200,152),"PRESA":(176,176,170)}
FORMAS = {"ANTENA":(3,3,9),"SILO":(3,3,6),"HANGAR":(8,6,3.2),"BUNKER":(4,3,1.6),"IGLESIA":(4,7,4.8),"MERCADO":(7,5,2.2),"HOSPITAL":(8,5,4.6),
 "REFINERÍA":(7,6,3.8),"RADAR":(4,4,5.6),"MONUMENTO":(3,3,5.5),"ESTACIÓN":(10,3,2.6),"RUINAS":(5,4,1.6),"EDIFICIO":(5,5,3.4),"FÁBRICA ABANDONADA":(9,6,3.0)}
DECOR = ("ESCOMBROS","BOSQUE","ROCA","MURO","SACOS (COBERTURA)","TRINCHERA")

# ------------------------------------------------------------------ utilidades numericas
def fbm(seed, X, Y, freq, oct=3):
    rng = np.random.RandomState(seed); out = np.zeros_like(X); amp, tot = 1.0, 0.0
    for o in range(oct):
        t = rng.rand(64,64); x = X*freq*2**o + 11.3*o; y = Y*freq*2**o + 7.7*o
        xi = np.floor(x).astype(int); yi = np.floor(y).astype(int); xf, yf = x-xi, y-yi
        sx, sy = xf*xf*(3-2*xf), yf*yf*(3-2*yf)
        a, b = t[yi%64, xi%64], t[yi%64, (xi+1)%64]; c, d = t[(yi+1)%64, xi%64], t[(yi+1)%64, (xi+1)%64]
        out += amp*((a+(b-a)*sx)*(1-sy) + (c+(d-c)*sx)*sy); tot += amp; amp *= .5
    return out/tot

def vecino(A, dx, dy, relleno):
    """A desplazado: resultado[y,x] = A[y+dy, x+dx]."""
    out = np.full_like(A, relleno)
    ys = slice(max(0,-dy), N-max(0,dy)); xs = slice(max(0,-dx), N-max(0,dx))
    out[ys,xs] = A[slice(max(0,dy), N-max(0,-dy)), slice(max(0,dx), N-max(0,-dx))]
    return out

def dilatar(M, r):
    for _ in range(r):
        M = M | vecino(M,1,0,False) | vecino(M,-1,0,False) | vecino(M,0,1,False) | vecino(M,0,-1,False)
    return M

def inundar(libre, H, paso, inicio):
    """Celdas alcanzables desde inicio moviendose a 4 vecinos con desnivel <= paso (frente de onda vectorizado)."""
    d = np.full((N,N), -1, np.int32); lib = libre.ravel(); h = H.ravel(); dist = d.ravel()
    ini = inicio[1]*N + inicio[0]; dist[ini] = 0; frente = np.array([ini]); k = 0
    while frente.size:
        k += 1; nuevos = []
        fx = frente % N
        for off, ok in ((1, fx < N-1), (-1, fx > 0), (N, frente < N*(N-1)), (-N, frente >= N)):
            a = frente[ok]; b = a+off
            sel = lib[b] & (dist[b] < 0) & (np.abs(h[b]-h[a]) <= paso)
            if sel.any():
                b = np.unique(b[sel]); dist[b] = k; nuevos.append(b)
        frente = np.concatenate(nuevos) if nuevos else np.array([], int)
    return d

# ------------------------------------------------------------------ simetria
def imagenes(modo):
    c = (N-1)/2; Y, X = np.mgrid[0:N,0:N]
    if modo == "rot180": L = [(X,Y),(N-1-X,N-1-Y)]
    elif modo == "mirror": L = [(X,Y),(N-1-X,Y)]
    elif modo == "rot90": L = [(X,Y),(N-1-Y,X),(N-1-X,N-1-Y),(Y,N-1-X)]
    elif modo == "tri":
        L = []
        for k in range(3):
            a = k*2*math.pi/3; dx, dy = X-c, Y-c
            L.append((np.clip(np.rint(c+dx*math.cos(a)-dy*math.sin(a)),0,N-1).astype(int),
                      np.clip(np.rint(c+dx*math.sin(a)+dy*math.cos(a)),0,N-1).astype(int)))
    else: L = [(X,Y)]
    return L

def xy(u, v): return int(round((u+1)*(N-1)/2)), int(round((v+1)*(N-1)/2))
def dentro(x, y): return 0 <= x < N and 0 <= y < N

# ------------------------------------------------------------------ formas de terreno (vectorizadas)
def terreno(tema, U, V, seed, p):
    wx = fbm(seed+1, U, V, 2.2)-.5; wy = fbm(seed+2, U, V, 2.2)-.5
    u, v = U + wx*.34, V + wy*.34
    r = np.hypot(u,v); a = np.arctan2(v,u); k = fbm(seed+3, U, V, 4.5)-.5
    H = np.zeros((N,N)); W = np.zeros((N,N), bool); Z = np.zeros((N,N))
    R, t, g, f = p["r"], p["t"], p["g"], p["f"]
    if tema == "macizo":
        H = np.clip((R+.22-r)*13 + k*2, 0, 8)
    elif tema == "anillo":
        d = np.abs(r-(R+.22)); paso = np.abs(((a*g/(2*math.pi)+f) % 1)-.5) < .09
        H = np.where(paso, 0, np.clip((.15-d)*46, 0, 7))
    elif tema == "canon":
        d = np.abs(u*math.cos(t)+v*math.sin(t))
        H = np.select([d < .10, d < .24, d < .42], [Z, Z+4, Z+3], 2.0 + (k > .1))
        W = d < .045
    elif tema == "mesetas":
        H = 1.0*(k > .14)
        for cx,cy,rr,hh in p["discos"]:
            d = np.hypot(u-cx, v-cy)
            H = np.where(d < rr, np.maximum(H, hh), H); H = np.where(d < rr*.45, np.maximum(H, hh+1.0), H)
    elif tema == "crater":
        R2 = R+.2
        H = np.select([r < R2-.3, r < R2-.2, r < R2-.1, r < R2+.1, r < R2+.2, r < R2+.3], [Z, Z+1, Z+3, Z+5, Z+3, Z+2], 1.0)
    elif tema == "terrazas":
        H = np.clip(np.floor((1.05-r)*(5.5+g*.3)), 0, 6)
    elif tema == "cruz":
        d = np.minimum(np.abs(u-v*.6), np.abs(u*.6+v)); H = np.clip(np.floor((d-.09)*13), 0, 5)
    elif tema == "islas":
        d = np.full((N,N), 9.0)
        for cx,cy,rr in p["islas"]: d = np.minimum(d, np.hypot(u-cx, v-cy)-rr)
        W = d > 0; H = np.select([d > -.07, d > -.13, d > -.19], [Z, Z+1, Z+2], 3.0*(k > 0)+1)
    elif tema == "cordillera":
        tt = t*.4
        d = np.abs(u*math.cos(tt)+v*math.sin(tt)); s = -u*math.sin(tt)+v*math.cos(tt)
        paso = np.minimum(np.minimum(np.abs(s), np.abs(s-.62)), np.abs(s+.62)) < .085
        H = np.where(paso, np.where(d < .1, 2.0, 1.0*(d < .24)), np.clip((.27-d)*28 + k*3, 0, 8))
    elif tema == "ciudadela":
        c = np.maximum(np.abs(u), np.abs(v)) if g % 2 else r
        H = np.select([c < R*.3, c < R*.62, c < R*.85, c < R], [Z+6, Z+4, Z+1, Z], 1.0 + 1.0*(k > .14))
    elif tema == "delta":
        s = np.sin(a*g + r*(6+f*5) + wx*5)
        W = (r > .12) & (r < .9) & (np.abs(s) < .2); H = np.clip(np.floor((np.abs(s)-.3)*3 + k*4), 0, 3)
    elif tema == "riscos":
        m = fbm(seed+9, U, V, 5.2, 2); H = np.select([m > .7, m > .63, m > .56, m > .5], [Z+5, Z+3, Z+2, Z+1], 0.0)
    elif tema == "volcan":
        R2 = R*.75
        H = np.where(r < R2, np.clip(1+(R2-r)*20, 1, 7), np.clip(np.floor(k*7), 0, 3))
        W = (r < .07) | ((r >= R2) & (r < R2+.085))
    elif tema == "ciudad":
        H = np.clip(np.floor((fbm(seed+9, np.round(U*7)/7, np.round(V*7)/7, 2.4, 2)-.38)*11), 0, 4)
    elif tema == "carriles":
        d = np.min([np.abs(v-c) for c in (-.6,0.0,.6)], axis=0)
        H = np.where((d > .15) & (np.abs(u) < .7), np.clip(np.floor((d-.15)*26)+2, 0, 5), 0)
        H = np.where(np.abs(u - k*.3) < .045, np.minimum(H, 1), H)
    elif tema == "lago":
        R2 = R*.98; W = r < R2
        istmo = np.abs(v*math.cos(t)-u*math.sin(t)) < .055
        W &= ~istmo; H = np.where(W, 0, np.clip(np.floor((r-R2-.05)*7 + k*3), 0, 5))
    elif tema == "colinas":
        H = np.clip(np.floor((fbm(seed+9, u, v, 2.7)-.43)*17), 0, 5)
    elif tema == "espiral":
        s = (r*(2.1+g*.1) - a/(2*math.pi)) % 1
        H = np.where(r < .68, np.round((.68-r)*7), 0.0); H = H + 2.0*((r > .14) & (r < .68) & (s < .17))
    elif tema == "altiplano":
        lado = u*math.cos(t)+v*math.sin(t)
        H = np.select([lado > .28, lado > .08, lado > -.12], [Z+4, Z+3, Z+1], 0.0) + 1.0*(k > .17)
    elif tema == "presa":
        d = np.abs(u); emb = (d < .26) & (np.abs(v) < .72)
        H = np.clip(np.floor((d-.3)*7 + 2 + k*3), 0, 5); H = np.where(emb, 0, H)
        W = emb & (np.abs(v) > .045); H = np.where(emb & (np.abs(v) <= .045), 2, H)
    # relieve secundario comun: lomas, hondonadas y escalones para que ninguna zona quede plana
    if tema not in ("terrazas","ciudadela","espiral"):
        d1 = fbm(seed+21, U, V, 4.2, 2); d2 = fbm(seed+22, U, V, 3.4, 2)
        H = H + 1.0*(d1 > .69) + 1.0*(d1 > .78) + 1.0*(d2 > .72)
        H = H - 1.0*((d2 < .27) & (H >= 1))
    # sierra perimetral: sube hacia el borde y cae en la ultima franja
    borde = np.maximum(np.abs(U), np.abs(V)); ini = .9 - np.maximum(0, wx)*.14
    sierra = 1 + (borde-ini)*42 + np.maximum(0, fbm(seed+23, U, V, 6.5, 2)-.45)*9
    sierra = np.minimum(sierra, 8.0) - np.maximum(0, borde-.962)*90 + k*3
    H = np.where((borde > ini) & ~W, np.maximum(H, np.maximum(1, sierra)), H)
    return np.clip(np.round(H), 0, 8).astype(float), W

# ------------------------------------------------------------------ mapa
class Mapa:
    def __init__(s, num):
        s.num = num; i = num-1
        s.tema, s.tnombre, s.bio, s.intencion = TEMAS[i//5]
        s.modo, s.cnombre, s.jug = CONFIGS[i % 5]
        s.nombre = f"{s.tnombre} «{EPITETOS[(i*7+3) % len(EPITETOS)]}»"
        rng = random.Random(5000+num); s.rng = rng; seed = num*101+7
        p = dict(g=rng.choice([3,4,5]) if s.modo != "rot90" else 4, r=rng.uniform(.38,.5), f=rng.random(),
                 t=rng.uniform(-.45,.45) + (0 if s.modo in ("mirror","asym") else rng.choice([0,.78,1.57,-.78])))
        p["islas"] = [(rng.uniform(-.85,.85), rng.uniform(-.85,.85), rng.uniform(.13,.27)) for _ in range(13)] + [(0,0,.22)]
        p["discos"] = [(rng.uniform(-.75,-.1), rng.uniform(-.75,.75), rng.uniform(.12,.3), rng.choice([2,3,4])) for _ in range(6)]
        L = imagenes(s.modo); s.im = L; s.K = len(L)
        c = (N-1)/2; Y, X = np.mgrid[0:N,0:N]; U, V = (X-c)/c, (Y-c)/c
        if s.modo == "tri":
            r = np.hypot(U,V); a = np.abs((np.arctan2(V,U) % (2*math.pi/3)) - math.pi/3) + .3
            U, V = r*np.cos(a), r*np.sin(a)
        elif s.modo != "asym":
            llave = np.min([ix*N+iy for ix,iy in L], axis=0); U, V = U[llave % N, llave // N], V[llave % N, llave // N]
        s.H, W = terreno(s.tema, U, V, seed, p)
        s.T = np.where(W, AGUA, TIERRA); s.H[W] = -.5
        suave = (fbm(seed+31, U, V, 3.1, 2) > .40) & ~W
        for it in range(60):
            prom = sum(vecino(s.H,dx,dy,0.0) for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)))/4
            s.H = np.where(suave & (s.H <= 6), np.where(W, s.H, prom), s.H)
        s.H = np.where(W, s.H, np.round(s.H*4)/4)
        s.bloques = []; s.ocupado = np.zeros((N,N), bool)
        s.via = np.zeros((N,N), bool); s.pin = np.zeros((N,N), bool); s.senda = np.zeros((N,N), bool)
        s.rutas = []; s.bases = []; s.exps = []; s.puntos = []; s.vados = 0
        s._lugares(); s._red(); s._construir(); s._metricas()

    # ---------- geometria simetrica
    def img(s, x, y):
        return [(int(ix[y,x]), int(iy[y,x])) for ix,iy in s.im]
    def puntos_de(s, u, v):
        x, y = xy(u, v)
        return s.img(x, y) if s.modo != "asym" else [(x,y)]

    def _plano(s, x, y, r, h, fijar=True):
        Y, X = np.ogrid[0:N,0:N]; D = (X-x)**2 + (Y-y)**2 <= r*r
        s.H[D] = h; s.T[D] = TIERRA
        if fijar: s.pin |= (X-x)**2 + (Y-y)**2 <= (r*.75)**2

    def _lugares(s):
        """Bases, expansiones y puntos de control, con sus mesetas planas para construir."""
        m, rng = s.modo, s.rng
        if m == "rot180": base = rng.choice([(-.7,-.7),(-.72,.05),(-.66,.62),(.02,-.72)]); ex = [(-.72,-.2,"natural"),(-.22,-.72,"tercera"),(-.5,.35,"rica")]; pc = [(-.36,-.36),(-.45,.02),(-.05,-.42)]
        elif m == "mirror": base = rng.choice([(-.73,0),(-.69,-.56),(-.69,.56)]); ex = [(-.7,.62 if base[1] <= 0 else -.12,"natural"),(-.34,-.66,"tercera"),(-.3,.3,"rica")]; pc = [(-.38,-.14),(-.16,.6),(-.14,-.4)]
        elif m == "rot90": base = (-.7,-.7); ex = [(-.72,-.18,"natural"),(-.3,-.36,"tercera")]; pc = [(0,-.62),(0,-.3)]
        elif m == "tri": base = (0,.74); ex = [(-.42,.58,"natural"),(.3,.3,"tercera")]; pc = [(0,.38),(.5,.42)]
        else: base = (-.74,0); ex = [(-.66,-.62,"natural"),(-.66,.62,"natural"),(-.22,-.45,"rica"),(-.22,.5,"tercera")]; pc = [(-.32,0),(.08,-.42),(.08,.42),(.3,0)]
        h_base = rng.choice([2,2,3])
        if s.tema in ("islas","lago","presa","delta","volcan"): h_base = rng.choice([1,2])
        pts = s.puntos_de(*base) if m != "asym" else [xy(*base), xy(.6, rng.uniform(-.12,.12))]
        for k,(x,y) in enumerate(pts):
            x, y = min(N-24,max(23,x)), min(N-24,max(23,y))
            defensor = m == "asym" and k == 1
            s._plano(x, y, 30 if defensor else 21, 4 if defensor else h_base)
            s.bases.append((x,y))
        for (u,v,tipo) in ex:
            for k,(x,y) in enumerate(s.puntos_de(u,v)):
                h = int(min(4, max(0, s.H[y,x])))
                if tipo == "rica": h = min(5, h+1)
                s._plano(x, y, 10, h); s.exps.append((x,y,k % len(s.bases),tipo))
        cx, cy = xy(0,0); s.centro = (cx,cy)
        h = int(min(6, max(0, s.H[cy,cx]))) if s.T[cy,cx] == TIERRA else 2
        s._plano(cx, cy, 8, h); s.puntos.append((cx,cy))
        for (u,v) in pc:
            for x,y in s.puntos_de(u,v):
                if all(math.hypot(x-a,y-b) > 14 for a,b in s.puntos):
                    s._plano(x, y, 6, int(min(5, max(0, s.H[y,x])))); s.puntos.append((x,y))

    # ---------- caminos
    def _astar(s, a, b, cerca=None, clase="v"):
        H = s.H.ravel().tolist(); T = s.T.ravel().tolist(); via = s.via.ravel().tolist()
        ev = cerca.ravel().tolist() if cerca is not None else None
        fin = b[1]*N+b[0]; ini = a[1]*N+a[0]; dist = {ini:0.0}; prev = {}; q = [(0.0,0.0,ini)]
        kd, ka, kp = (5.0, 16.0, 6.0) if clase == "v" else (.8, 22.0, 1.2)
        pasos = ((1,1.0),(-1,1.0),(N,1.0),(-N,1.0),(N+1,1.414),(-N-1,1.414),(N-1,1.414),(-N+1,1.414))
        bx, by = b
        while q:
            _, d, c = heapq.heappop(q)
            if c == fin: break
            if d > dist[c]: continue
            cx = c % N; cy = c // N
            for off, largo in pasos:
                n = c+off; nx = n % N; ny = n // N
                if not (5 <= nx < N-5 and 5 <= ny < N-5) or abs(nx-cx) > 1: continue
                coste = largo*(.55 if via[n] else 1.0) + kd*abs(H[n]-H[c]) + (ka if T[n] == AGUA else 0) + (kp*(H[n]-5) if H[n] > 5 else 0)
                if ev and ev[n]: coste += 4
                nd = d+coste
                if nd < dist.get(n, 1e18):
                    dist[n] = nd; prev[n] = c
                    heapq.heappush(q, (nd + .9*math.hypot(nx-bx, ny-by), nd, n))
        cam = [fin]
        while cam[-1] != ini: cam.append(prev[cam[-1]])
        return [(c % N, c // N) for c in cam[::-1]]

    def _ruta(s, a, b, clase, ancho, cerca=None, nombre=""):
        cam = s._astar(a, b, cerca, "i" if clase == "i" else "v")
        M = np.zeros((N,N), bool)
        for x,y in cam: M[y,x] = True
        for ix,iy in s.im:
            S = np.zeros((N,N), bool); S[iy[M], ix[M]] = True
            ancha = dilatar(S, ancho) & (s.T != AGUA) | dilatar(S, min(ancho,2))
            (s.senda if clase == "i" else s.via).__ior__(ancha)
        s.rutas.append(dict(cam=cam, clase=clase, ancho=ancho, nombre=nombre))
        return cam

    def _red(s):
        b = s.bases
        pares = [(0,k) for k in range(1,len(b))] if s.K <= 2 or s.modo == "asym" else [(0,1)]
        for i,j in pares:
            princ = s._ruta(b[i], b[j], "v", 4, nombre="Ruta principal")
            zona = np.zeros((N,N), bool)
            for x,y in princ[24:-24]: zona[y,x] = True
            zona = dilatar(zona, 22)
            fl = s._ruta(b[i], b[j], "v", 3, zona, "Flanco blindado")
            for x,y in fl[24:-24]: zona[y,x] = True
            s._ruta(b[i], b[j], "i", 1, dilatar(zona, 10), "Senda de infantería")
        if s.K > 2: s._ruta(b[1], b[2], "v", 3, nombre="Anillo")
        for x,y,k,tipo in s.exps:
            s._ruta(b[k], (x,y), "v", 2, nombre="Acceso a expansión")
            if tipo == "rica": s._ruta((x,y), s.centro, "i", 1, nombre="Senda alta")
        for x,y in s.puntos:
            s._ruta(min(b, key=lambda q: math.hypot(q[0]-x, q[1]-y)), (x,y), "v", 2, nombre="Camino de suministro")
        # rotondas: los caminos siguen dando la vuelta al cuartel general y a cada punto de control
        Y, X = np.ogrid[0:N,0:N]
        for lista, r0, r1 in ((b, 6, 12), (s.puntos, 2, 6)):
            for x,y in lista:
                D = (X-x)**2 + (Y-y)**2
                s.via |= (D >= r0*r0) & (D <= r1*r1) & (s.T != AGUA)
        s._pendientes()

    def _pendientes(s):
        """Convierte los caminos en cuestas continuas (<= 1,25 m de desnivel por celda) y sendas escalonadas."""
        agua = s.T == AGUA
        puente = s.via & agua
        M = s.via | s.pin
        H = np.where(puente, 0.0, s.H).astype(float)
        H = np.minimum(H, 6.0) * M + H*(~M)
        fijos = s.pin
        lados = ((1,0),(-1,0),(0,1),(0,-1))
        mascaras = [vecino(M,dx,dy,False) for dx,dy in lados]
        cuenta = sum(m.astype(float) for m in mascaras)
        for it in range(700):
            suma = sum(vecino(H,dx,dy,0.0)*m for (dx,dy),m in zip(lados, mascaras))
            prom = np.where(cuenta > 0, suma/np.maximum(cuenta,1), H)
            H = np.where(M & ~fijos, .25*H + .75*prom, H)
        H = np.where(M, np.round(H*4)/4, s.H)
        s.H = H; s.T[puente] = PUENTE
        # sendas de infanteria: escalones de medio nivel fuera de los caminos
        for r in s.rutas:
            if r["clase"] != "i": continue
            cam = r["cam"]; h = [max(0.0, min(6.0, s.H[y,x])) for x,y in cam]
            for _ in range(2):
                for i in range(1,len(h)-1):
                    x,y = cam[i]
                    if not s.via[y,x]: h[i] = min(h[i-1]+.5, max(h[i-1]-.5, h[i]))
                for i in range(len(h)-2,0,-1):
                    x,y = cam[i]
                    if not s.via[y,x]: h[i] = min(h[i+1]+.5, max(h[i+1]-.5, h[i]))
            for (x,y),v in zip(cam,h):
                for ox in (-1,0,1):
                    for oy in (-1,0,1):
                        for a,b in s.img(min(N-1,max(0,x+ox)), min(N-1,max(0,y+oy))):
                            if s.via[b,a] or s.pin[b,a]: continue
                            if s.T[b,a] in (AGUA,VADO): s.T[b,a] = VADO; s.H[b,a] = -.25 if h else 0; continue
                            s.H[b,a] = round(v*2)/2

    # ---------- construcciones
    def _libre(s, x, y, w, d, margen=1, en_via=False):
        if x < 3 or y < 3 or x+w > N-3 or y+d > N-3: return False
        z = s.H[y:y+d, x:x+w]
        if z.max()-z.min() > .01 or z.max() > 6 or (s.T[y:y+d, x:x+w] != TIERRA).any(): return False
        if not en_via and (s.via[y:y+d, x:x+w].any() or s.senda[y:y+d, x:x+w].any()): return False
        return not s.ocupado[max(0,y-margen):y+d+margen, max(0,x-margen):x+w+margen].any()

    def poner(s, x, y, w, d, alto, color, texto, margen=1, en_via=False):
        if not s._libre(x, y, w, d, margen, en_via): return False
        s.ocupado[y:y+d, x:x+w] = True
        s.bloques.append(dict(x=x, y=y, w=w, d=d, z=float(s.H[y,x])*LV, a=alto, c=color, t=texto))
        return True

    def cerca(s, cx, cy, w, d, alto, color, texto, rmin=0, rmax=20, margen=1):
        for intento in range(140):
            rad = rmin + (rmax-rmin)*(intento/140)**.8 + s.rng.random()*2
            ang = s.rng.random()*6.283 if intento else 0
            x = int(cx + rad*math.cos(ang) - w/2); y = int(cy + rad*math.sin(ang) - d/2)
            if dentro(x,y) and s.poner(x, y, w, d, alto, color, texto, margen): return True
        return False

    def sim(s, x, y, w, d, alto, texto, color=None, rmax=14):
        for a,b in s.img(x,y): s.cerca(a, b, w, d, alto, color or COL[texto], texto, 0, rmax)

    def _construir(s):
        rng = s.rng; cx, cy = s.centro
        s.defensa = []
        for k,(x,y) in enumerate(s.bases):
            col = EQUIPO[k]; tag = f"J{k+1}"; suave = tuple(int(c*.8+44) for c in col)
            defensor = s.modo == "asym" and k == 1
            if not s.poner(x-4, y-4, 8, 8, 7.0, col, f"CUARTEL GENERAL {tag}", 0, True): s.cerca(x, y, 8, 8, 7.0, col, f"CUARTEL GENERAL {tag}", 0, 20, 0)
            lista = [("CUARTEL",6,4,3.2),("FÁBRICA DE VEHÍCULOS",8,6,3.8),("TALLER",5,4,2.8),("DEPÓSITO",4,4,2.2),("ARSENAL",5,5,2.6),
                     ("GENERADOR",3,3,3.6),("GENERADOR",3,3,3.6),("PLATAFORMA AÉREA",7,7,.5),("HOSPITAL DE CAMPAÑA",5,4,2.0)]
            if defensor: lista += [("RADAR",4,4,6.0),("HANGAR",8,6,3.2),("BUNKER",4,3,1.6),("BUNKER",4,3,1.6)]
            for t,w,d,a in lista: s.cerca(x, y, w, d, a, suave, f"{t} {tag}", 7, 22)
            for r in s.rutas:
                if r["clase"] != "v": continue
                cam = r["cam"]
                for punto in ([cam[min(26,len(cam)-1)]] if cam[0] == (x,y) else []) + ([cam[max(0,len(cam)-27)]] if cam[-1] == (x,y) else []):
                    if r["nombre"] in ("Ruta principal","Flanco blindado","Anillo"):
                        s.cerca(*punto, 3, 3, 6.5, col, f"TORRE {tag}", 3, 9)
                        for _ in range(3): s.cerca(*punto, 3, 1, .8, COL["SACOS (COBERTURA)"], "SACOS (COBERTURA)", 4, 11, 0)
            if defensor:
                for a in range(0,360,3):
                    mx, my = int(x+31*math.cos(math.radians(a))), int(y+31*math.sin(math.radians(a)))
                    if s._libre(mx,my,2,2,0): s.poner(mx, my, 2, 2, 2.6, COL["MURO"], "MURO", 0)
        # recursos
        for x,y in s.bases:
            for _ in range(8): s.cerca(x, y, 2, 3, 1.2, COL["MINERAL"], "MINERAL", 16, 28)
            s.cerca(x, y, 4, 4, 2.0, COL["PETRÓLEO"], "PETRÓLEO", 14, 28)
        for x,y,k,tipo in s.exps:
            for _ in range(9 if tipo == "rica" else 6): s.cerca(x, y, 2, 3, 2.0 if tipo == "rica" else 1.2, (120,230,160) if tipo == "rica" else COL["MINERAL"], "MINERAL RICO" if tipo == "rica" else "MINERAL", 2, 14)
            s.cerca(x, y, 4, 4, 2.0, COL["PETRÓLEO"], "PETRÓLEO", 3, 15)
        for i,(x,y) in enumerate(s.puntos):
            if not s.cerca(x, y, 3, 3, 3.0, COL["PUNTO DE CONTROL"], "PUNTO DE CONTROL", 0, 9, 0): s.cerca(x, y, 2, 2, 3.0, COL["PUNTO DE CONTROL"], "PUNTO DE CONTROL", 0, 25, 0)
        s.cerca(cx, cy, 6, 6, 4.0, COL["PUESTO DE MANDO"], "PUESTO DE MANDO", 4, 24)
        # posiciones altas: torres de vigia y artilleria en las cotas dominantes
        llano = np.ones((N,N), bool)
        for dx in range(-2,3):
            for dy in range(-2,3): llano &= (vecino(s.H,dx,dy,-9) == s.H) & (vecino(s.T,dx,dy,-1) == TIERRA)
        cand = np.argwhere(llano & (s.H >= 3) & (s.H <= 6))
        cand = sorted((tuple(c) for c in cand[::17]), key=lambda c: -s.H[c] + rng.random())
        usados = []
        for y,x in cand:
            if len(usados) >= 4: break
            if x > N*.82 or x < N*.18 or y > N*.82 or y < N*.18 or any(math.hypot(x-a,y-b) < 28 for a,b in usados): continue
            if s.modo != "asym" and (x,y) != min(s.img(int(x),int(y))): continue
            usados.append((int(x),int(y)))
            t = "TORRE DE VIGÍA" if len(usados) % 2 else "POSICIÓN DE ARTILLERÍA"
            s.sim(int(x), int(y), 2 if "VIG" in t else 5, 2 if "VIG" in t else 4, 7.0 if "VIG" in t else 1.0, t, rmax=6)
        # atajo cerrado por rocas destruibles y puentes marcados
        pr = next(r for r in s.rutas if r["nombre"] == "Flanco blindado")["cam"]
        for frac in (.34,):
            i = int(len(pr)*frac); x,y = pr[i]; a,b = pr[min(len(pr)-1,i+4)]
            L = math.hypot(a-x,b-y) or 1; px, py = -(b-y)/L, (a-x)/L
            for o in range(-4,5,2):
                for q in s.img(min(N-4,max(3,int(x+px*o))), min(N-4,max(3,int(y+py*o)))):
                    s.poner(q[0], q[1], 2, 2, 2.2, COL["ROCA DESTRUIBLE"], "ROCA DESTRUIBLE", 0, True)
        P = s.T == PUENTE; s.npuentes = 0
        vistos = np.zeros((N,N), bool)
        for y,x in np.argwhere(P):
            if vistos[y,x]: continue
            comp = [(y,x)]; vistos[y,x] = True
            for cy_,cx_ in comp:
                for dy,dx in ((1,0),(-1,0),(0,1),(0,-1)):
                    a,b = cy_+dy, cx_+dx
                    if dentro(b,a) and P[a,b] and not vistos[a,b]: vistos[a,b] = True; comp.append((a,b))
            if len(comp) < 6: continue
            s.npuentes += 1
            yy,xx = comp[len(comp)//2]
            s.bloques.append(dict(x=int(xx)-1, y=int(yy)-1, w=2, d=2, z=float(s.H[yy,xx])*LV, a=1.4, c=COL["PUENTE DESTRUIBLE"], t="PUENTE DESTRUIBLE"))
        # hitos segun tema: estructuras neutrales
        hitos = {"ciudad":["HOSPITAL","IGLESIA","MERCADO","ESTACIÓN","FÁBRICA ABANDONADA"]+["EDIFICIO"]*6,
                 "volcan":["REFINERÍA","RUINAS","ANTENA","FÁBRICA ABANDONADA"], "presa":["REFINERÍA","SILO","ESTACIÓN","ANTENA"],
                 "desertica":["REFINERÍA","RUINAS","ANTENA","ESTACIÓN"], "selva":["RUINAS","MONUMENTO","BUNKER","IGLESIA"]}
        lista = hitos.get(s.tema) or hitos.get(s.bio) or rng.sample(["FÁBRICA ABANDONADA","RADAR","BUNKER","SILO","ANTENA","HANGAR","RUINAS","MERCADO","IGLESIA","ESTACIÓN"], 6)
        for t in lista:
            w,d,a = FORMAS[t]; x,y = xy(rng.uniform(-.75,.15), rng.uniform(-.75,.75))
            s.sim(x, y, w, d, a, t)
        for _ in range(3):      # aldeas: cobertura urbana en campo abierto
            x,y = xy(rng.uniform(-.65,.0), rng.uniform(-.65,.65))
            for _ in range(7):
                t = rng.choice(["EDIFICIO","EDIFICIO","RUINAS"]); w,d = rng.randint(3,5), rng.randint(3,5)
                ox, oy = x+rng.randint(-12,12), y+rng.randint(-12,12)
                if dentro(ox,oy): s.sim(ox, oy, w, d, rng.choice([2.0,2.8,3.6]) if t == "EDIFICIO" else 1.3, t, rmax=5)
        if s.tema == "ciudad":
            for gy in range(14, N-20, 11):
                for gx in range(14, N-20, 11):
                    if s.modo not in ("tri","asym") and (gx,gy) != min(s.img(gx,gy)): continue
                    w,d = rng.randint(4,8), rng.randint(4,8); t = "EDIFICIO" if rng.random() < .7 else "RUINAS"
                    a = rng.choice([2.4,3.6,5.0,7.0]) if t == "EDIFICIO" else 1.5
                    for q in s.img(gx+3,gy+3): s.poner(q[0]-w//2, q[1]-d//2, w, d, a, COL[t], t)
        # cobertura sobre los margenes de las rutas: sacos, trincheras, vehiculos destruidos
        for r in s.rutas:
            if r["nombre"] not in ("Ruta principal","Flanco blindado"): continue
            cam = r["cam"]
            for i in range(30, len(cam)-30, 17):
                t = rng.choice(["SACOS (COBERTURA)","TRINCHERA","VEHÍCULO DESTRUIDO","SACOS (COBERTURA)","ROCA"])
                w,d,a = {"SACOS (COBERTURA)":(3,1,.8),"TRINCHERA":(4,1,.5),"VEHÍCULO DESTRUIDO":(3,2,1.2),"ROCA":(2,2,1.6)}[t]
                if rng.random() < .5: w,d = d,w
                s.cerca(*cam[i], w, d, a, COL[t] or BIOMAS[s.bio]["lad"], t, r["ancho"]+1, r["ancho"]+6, 0)
        cant = {"selva":60,"templada":46,"rocosa":18,"urbana":8}.get(s.bio, 10)
        for tipo,n in (("BOSQUE",cant), ("ROCA",22), ("ESCOMBROS",30 if s.tema == "ciudad" else 8)):
            for _ in range(n):
                x,y = rng.randint(8,N-9), rng.randint(8,N-9)
                for _ in range(rng.randint(6,16)):
                    ox,oy = x+rng.randint(-4,4), y+rng.randint(-4,4)
                    alto = rng.uniform(.5,1.2) if tipo == "ESCOMBROS" else (rng.uniform(1.8,3.4) if tipo == "BOSQUE" else rng.uniform(.9,2.2))
                    col = COL["ESCOMBROS"] if tipo == "ESCOMBROS" else (BIOMAS[s.bio]["veg"] if tipo == "BOSQUE" else BIOMAS[s.bio]["lad"])
                    if not dentro(ox,oy): continue
                    for a,b in s.img(ox,oy): s.poner(a, b, 1 if tipo != "BOSQUE" else 2, 1 if tipo != "BOSQUE" else 2, alto, col, tipo, 0)

    # ---------- analisis
    def _metricas(s):
        tierra = s.T != AGUA
        dura = np.zeros((N,N), bool)
        for b in s.bloques:
            if b["t"] not in ("SACOS (COBERTURA)","TRINCHERA","ROCA DESTRUIBLE","PUENTE DESTRUIBLE"):
                dura[b["y"]:b["y"]+b["d"], b["x"]:b["x"]+b["w"]] = True
        for k,(x,y) in enumerate(s.bases): dura[y-5:y+5, x-5:x+5] = True
        andable = tierra & (s.H <= CIMA) & ~dura
        # vehiculos: necesitan 3 x 3 sin obstaculos ni escalones
        ancho = andable.copy()
        for dx in (-1,0,1):
            for dy in (-1,0,1):
                ancho &= vecino(andable,dx,dy,False) & (np.abs(vecino(s.H,dx,dy,99)-s.H) <= .5)
        s.pasoI, s.pasoV = andable, ancho
        def salida(M, k):
            x,y = s.bases[k]
            for r in range(6,30):
                for a in range(0,360,15):
                    q = (int(x+r*math.cos(math.radians(a))), int(y+r*math.sin(math.radians(a))))
                    if M[q[1],q[0]]: return q
            return (x,y)
        def llega(d, k):
            x,y = s.bases[k]; sub = d[y-16:y+17, x-16:x+17]; v = sub[sub >= 0]
            return int(v.min()) if v.size else -1
        dv = max((inundar(ancho, s.H, .26, q) for q in (salida(ancho,0), salida(ancho & s.via,0))), key=lambda d: (d >= 0).sum())
        di = inundar(andable, s.H, .5, salida(andable,0))
        s.dv = [llega(dv,k) for k in range(1,len(s.bases))]; s.di = [llega(di,k) for k in range(1,len(s.bases))]
        s.okV = all(v >= 0 for v in s.dv); s.okI = all(v >= 0 for v in s.di)
        s.dist = min([v for v in s.dv if v >= 0] or [0])*CEL
        s.alcV = dv >= 0; s.alcI = di >= 0
        llano = tierra & (s.H <= 6)
        for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)): llano &= np.abs(vecino(s.H,dx,dy,99)-s.H) < .01
        s.edificable = float((llano & ~s.ocupado & ~s.via).mean())*100
        s.pct_v = float(s.alcV.mean())*100; s.pct_i = float(s.alcI.mean())*100
        s.agua = float((s.T == AGUA).mean())*100
        s.nmax = float(s.H.max()); s.niveles = len({int(v) for v in np.unique(np.floor(s.H[(s.T == TIERRA)]))})
        s.rampas = int(((s.H % 1 != 0) & (s.T == TIERRA)).sum())
        alta = np.zeros((N,N), bool)
        for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)): alta |= s.H - vecino(s.H,dx,dy,99) >= 1
        s.acantilado = int(alta.sum())*CEL
        s.minerales = sum(1 for b in s.bloques if b["t"].startswith("MINERAL"))
        s.nedif = sum(1 for b in s.bloques if b["t"] not in DECOR and not b["t"].startswith("MINERAL"))
        # cuellos de botella de las rutas principales
        libre = andable & (s.T != VADO)
        cuellos = []
        for r in s.rutas:
            if r["nombre"] not in ("Ruta principal","Flanco blindado"): continue
            cam = r["cam"]; mejor = []
            for i in range(30, len(cam)-30, 4):
                x,y = cam[i]; a,b = cam[i+4]; L = math.hypot(a-x,b-y) or 1; px,py = -(b-y)/L, (a-x)/L
                w = 1
                for sg in (1,-1):
                    for o in range(1,24):
                        qx,qy = int(round(x+px*o*sg)), int(round(y+py*o*sg))
                        if not dentro(qx,qy) or not libre[qy,qx] or abs(s.H[qy,qx]-s.H[y,x]) > .5: break
                        w += 1
                mejor.append((w,x,y,r["nombre"]))
            for w,x,y,nom in sorted(mejor):
                if all(math.hypot(x-c[1], y-c[2]) > 30 for c in cuellos):
                    cuellos.append((w,x,y,nom))
                    if sum(1 for c in cuellos if c[3] == nom) >= 2: break
        s.cuellos = cuellos[:4]

def dinamicas(m):
    d = []
    if m.npuentes: d.append(("Puentes destruibles", f"{m.npuentes} puentes: volarlos corta a los blindados y obliga a usar el rodeo; ingenieros los reconstruyen."))
    if (m.T == VADO).any(): d.append(("Vados", "Cruces de agua somera sólo para infantería, lentos (50 %) y sin cobertura."))
    d.append(("Atajo bloqueado", "Las rocas destruibles cierran el flanco blindado: abrirlo a los pocos minutos cambia el mapa."))
    d.append(("Territorio y suministro", f"{len(m.puntos)} puntos de control; dan recursos sólo si conectan con el cuartel general."))
    if m.nmax >= 4: d.append(("Dominio de altura", "Torres de vigía y artillería en cotas altas: +alcance y visión hacia abajo, ciegas hacia arriba."))
    d.append(("Sendas de infantería", "Escalones angostos entre riscos que los vehículos no pueden usar: infiltración por retaguardia."))
    extra = {"volcanica":("Erupción","Cada tanto la lava desborda y deja inservibles los pasos bajos durante un minuto."),
             "desertica":("Tormenta de arena","Reduce la visión a la mitad en las cotas bajas; las mesetas quedan despejadas."),
             "selva":("Niebla de selva","Los valles se cubren al amanecer: ventaja para emboscar."),
             "rocosa":("Derrumbes","La artillería sobre una cornisa puede tirar rocas y cerrar un paso."),
             "templada":("Lluvia","El barro enlentece a los vehículos fuera de los caminos."),
             "urbana":("Edificios derrumbables","Lo que cae deja escombros que son cobertura y cortan calles.")}
    d.append(extra[m.bio])
    d.append(("Restos de vehículos", "Cada blindado destruido queda como cobertura y puede rescatarse pasado un tiempo."))
    return d[:7]

# ------------------------------------------------------------------ colores y planta raster
def colores(m):
    B = BIOMAS[m.bio]; H = m.H
    niv = np.clip(np.floor(np.maximum(H,0)), 0, 6).astype(int)
    C = np.array(B["n"], float)[niv]
    frac = np.maximum(H,0) - np.floor(np.maximum(H,0))
    sig = np.array(B["n"], float)[np.clip(niv+1,0,6)]
    C = C + (sig-C)*frac[...,None]
    C[H > CIMA] = B["cima"]
    camino = m.via & (m.T == TIERRA) & ~m.pin
    C[camino] = C[camino]*.45 + np.array((176,164,140))*.55
    s = m.senda & ~m.via & (m.T == TIERRA); C[s] = C[s]*.6 + np.array((224,214,186))*.4
    C[m.T == AGUA] = B["agua"]; C[m.T == PUENTE] = (176,140,96); C[m.T == VADO] = np.array(B["agua"])*.45 + np.array((200,196,170))*.55
    return C

def planta_raster(m, esc=8, modo="color"):
    H = m.H; tierra = m.T != AGUA
    if modo == "color":
        C = colores(m)
        gy, gx = np.gradient(np.where(tierra, H, -.5))
        sombra = np.clip(1 + (gx+gy)*.16, .72, 1.22)
        C = C*sombra[...,None]*(1 + .022*np.clip(H,0,8))[...,None]
    elif modo == "altura":
        rampa = np.array([(40,70,110),(44,110,130),(70,150,100),(150,180,90),(222,190,90),(214,128,70),(176,70,60),(130,50,90),(240,236,236)], float)
        v = np.clip(H+1, 0, 8); i = np.clip(v.astype(int), 0, 7); C = rampa[i] + (rampa[i+1]-rampa[i])*(v-i)[...,None]
    else:   # movilidad
        C = np.zeros((N,N,3)) + (150,72,66)
        C[m.pasoI] = (224,190,90); C[m.alcV] = (112,168,104); C[m.via & (m.T != AGUA)] = (168,206,150)
        C[m.T == AGUA] = (84,128,176); C[m.T == VADO] = (150,196,210); C[m.ocupado & (m.T == TIERRA)] = (80,72,70)
    C = np.clip(C,0,255).astype(np.uint8)
    im = Image.fromarray(C).resize((N*esc, N*esc), Image.NEAREST)
    d = ImageDraw.Draw(im)
    for dx,dy in ((1,0),(0,1)):
        dif = np.abs(H - vecino(H,dx,dy,0.0))
        agua = (m.T == AGUA) != (vecino(m.T,dx,dy,0) == AGUA)
        for y,x in np.argwhere((dif >= .75) | agua):
            w = max(1, int(esc*(.34 if dif[y,x] >= 1.75 else .2)))
            if dx: d.line([((x+1)*esc, y*esc), ((x+1)*esc, (y+1)*esc)], fill=(38,28,20), width=w)
            else:  d.line([(x*esc, (y+1)*esc), ((x+1)*esc, (y+1)*esc)], fill=(38,28,20), width=w)
    return im

def jpgim(im, q=78):
    b = io.BytesIO(); im.convert("RGB").save(b, "JPEG", quality=q, optimize=True, progressive=True); return b.getvalue()

# ------------------------------------------------------------------ render 3D
SOL = np.array([-.45,-.62,.64]); SOL /= np.linalg.norm(SOL)

def sombras(m):
    top = m.H*LV
    alt = top.copy()
    for b in m.bloques:
        z = alt[b["y"]:b["y"]+b["d"], b["x"]:b["x"]+b["w"]]; np.maximum(z, b["z"]+b["a"], out=z)
    sx, sy = SOL[0], SOL[1]; hor = math.hypot(sx,sy); sx, sy = sx/hor, sy/hor; sube = SOL[2]/hor
    yy, xx = np.mgrid[0:N,0:N]; S = np.zeros((N,N), bool)
    for t in np.arange(1.0, 22, .8):
        px = np.clip(np.round(xx+sx*t).astype(int), 0, N-1); py = np.clip(np.round(yy+sy*t).astype(int), 0, N-1)
        S |= alt[py,px] > top + sube*t + .25
    return S

def caja(F, x0,y0,x1,y1,z0,z1, col, gid):
    F.append(([(x0,y0,z1),(x1,y0,z1),(x1,y1,z1),(x0,y1,z1)], (0,0,1), col, gid))
    F.append(([(x0,y0,z0),(x1,y0,z0),(x1,y0,z1),(x0,y0,z1)], (0,-1,0), col, gid+1))
    F.append(([(x1,y1,z0),(x0,y1,z0),(x0,y1,z1),(x1,y1,z1)], (0,1,0), col, gid+2))
    F.append(([(x0,y1,z0),(x0,y0,z0),(x0,y0,z1),(x0,y1,z1)], (-1,0,0), col, gid+3))
    F.append(([(x1,y0,z0),(x1,y1,z0),(x1,y1,z1),(x1,y0,z1)], (1,0,0), col, gid+4))

def caras(m, S, niveles=None, dz=0.0, gid0=1):
    F = []
    top = m.H*LV; C = (colores(m)//6*6).astype(int)
    sel = np.ones((N,N), bool) if niveles is None else (m.H >= niveles[0]) & (m.H < niveles[1])
    C[S] = (C[S]*.72).astype(int)
    llave = (np.round(top*16).astype(np.int64)+200) * 2**24 + C[...,0]*65536 + C[...,1]*256 + C[...,2]
    llave[~sel] = -1
    K = llave.tolist(); tl = top.tolist(); Cl = C.tolist(); hecho = bytearray(N*N)
    for y in range(N):
        for x in range(N):
            k = K[y][x]
            if k < 0 or hecho[y*N+x]: continue
            w = 1
            while x+w < N and w < 14 and K[y][x+w] == k and not hecho[y*N+x+w]: w += 1
            d = 1
            while y+d < N and d < 14 and all(K[y+d][x+i] == k and not hecho[(y+d)*N+x+i] for i in range(w)): d += 1
            for j in range(d): hecho[(y+j)*N+x:(y+j)*N+x+w] = b"\x01"*w
            z = tl[y][x]
            F.append(([(x,y,z+dz),(x+w,y,z+dz),(x+w,y+d,z+dz),(x,y+d,z+dz)], (0,0,1), tuple(Cl[y][x]), gid0 + int((z+3)*4)))
    B = BIOMAS[m.bio]
    piso = -3.0 if niveles is None else max(-3.0, niveles[0]*LV - 1.6)
    Hl = m.H.tolist(); Tl = m.T.tolist(); sl = sel.tolist()
    for k,(dx,dy) in enumerate(((0,-1),(0,1),(-1,0),(1,0))):
        for a in range(N):
            run = None
            for b in range(N+1):
                seg = None
                if b < N:
                    x, y = (b, a) if dy else (a, b)
                    if sl[y][x]:
                        nx, ny = x+dx, y+dy; zt = tl[y][x]
                        zb = tl[ny][nx] if 0 <= nx < N and 0 <= ny < N and sl[ny][nx] else piso
                        if zb < zt:
                            col = B["agua"] if Tl[y][x] == AGUA else (B["cima"] if Hl[y][x] > 7.5 else B["lad"])
                            seg = (zb, zt, col)
                if run and (seg != run[1] or b - run[0] >= 14):
                    b0,(zb,zt,col) = run
                    if dy:
                        yy = a + (1 if dy > 0 else 0); P = [(b0,yy,zb+dz),(b,yy,zb+dz),(b,yy,zt+dz),(b0,yy,zt+dz)]
                    else:
                        xx = a + (1 if dx > 0 else 0); P = [(xx,b0,zb+dz),(xx,b,zb+dz),(xx,b,zt+dz),(xx,b0,zt+dz)]
                    F.append((P, (dx,dy,0), col, gid0 + 1000 + k*N + a + int((zt+3)*4)*1000))
                    run = None
                if seg and not run: run = (b, seg)
    for i,b in enumerate(m.bloques):
        if niveles is not None and not (niveles[0] <= b["z"]/LV < niveles[1]): continue
        e = 0 if b["t"] == "MURO" else .1
        x0,y0,x1,y1 = b["x"]+e, b["y"]+e, b["x"]+b["w"]-e, b["y"]+b["d"]-e; z0, z1 = b["z"]+dz, b["z"]+b["a"]+dz
        gid = 10_000_000 + i*20 + gid0; col = b["c"]
        if b["t"] == "BOSQUE":   # arbol: tronco + copa
            caja(F, x0+.6,y0+.6,x1-.6,y1-.6, z0, z0+b["a"]*.35, (104,80,56), gid)
            caja(F, x0,y0,x1,y1, z0+b["a"]*.35, z1, col, gid+6)
            continue
        caja(F, x0,y0,x1,y1,z0,z1, col, gid)
        if b["w"] >= 4 and b["d"] >= 3 and b["a"] > 1:
            caja(F, x0+.8,y0+.7,x0+(x1-x0)*.55,y0+(y1-y0)*.6, z1, z1+.9, tuple(int(c*.74) for c in col), gid+6)
            caja(F, x1-1.4,y1-1.4,x1-.5,y1-.5, z1, z1+1.5, tuple(int(c*.6) for c in col), gid+12)
    return F

class Camara:
    def __init__(s, W, H, objetivo, az, el, dist=None, fov=40):
        az, el = math.radians(az), math.radians(el)
        s.f = -np.array([math.cos(el)*math.cos(az), math.cos(el)*math.sin(az), math.sin(el)])
        s.r = np.cross(s.f, [0,0,1]); s.r /= np.linalg.norm(s.r); s.u = np.cross(s.r, s.f)
        s.W, s.H, s.persp = W, H, dist is not None
        s.eye = np.array(objetivo, float) - s.f*(dist or 900)
        s.F = (H/2)/math.tan(math.radians(fov)/2); s.esc = 1; s.cx, s.cy = W/2, H/2
    def proyectar(s, P):
        q = np.asarray(P, float) - s.eye; z = q @ s.f
        k = s.F/np.maximum(z,1e-3) if s.persp else s.esc
        return np.stack([s.cx + (q@s.r)*k, s.cy - (q@s.u)*k, (1/np.maximum(z,1e-3)) if s.persp else -z], -1)
    def encuadrar(s, F, margen=.02):
        pts = np.array([p for f in F for p in f[0]]); q = pts - s.eye; a, b = q@s.r, q@s.u
        s.esc = min(s.W*(1-2*margen)/np.ptp(a), s.H*(1-2*margen)/np.ptp(b))
        s.cx = s.W/2 - (a.max()+a.min())/2*s.esc; s.cy = s.H/2 + (b.max()+b.min())/2*s.esc

def render(F, cam, cielo=((214,224,234),(246,244,238)), bruma=0.0):
    W, H = cam.W, cam.H
    t = np.linspace(0,1,H)[:,None,None]
    img = np.broadcast_to(np.array(cielo[0])*(1-t) + np.array(cielo[1])*t, (H,W,3)).astype(np.float32).copy()
    fondo = img.copy()
    Z = np.full((H,W), -1e18); I = np.zeros((H,W), np.int64)
    P = cam.proyectar(np.array([f[0] for f in F], float)); q = np.array([f[0] for f in F], float) - cam.eye
    prof = q @ cam.f; normales = np.array([f[1] for f in F], float)
    if cam.persp: visibles = (np.einsum("ij,ij->i", normales, -q[:,0]) > 0) & (prof.min(1) > 1.0)
    else: visibles = normales @ cam.f < -1e-6
    xs, ys = P[...,0], P[...,1]
    visibles &= (xs.max(1) >= 0) & (xs.min(1) < W) & (ys.max(1) >= 0) & (ys.min(1) < H)
    for i in np.flatnonzero(visibles):
        pts, n, col, gid = F[i]
        luz = .52 + .56*max(0, float(n[0]*SOL[0]+n[1]*SOL[1]+n[2]*SOL[2])) + (.03 if n[2] else 0)
        c = np.minimum(255, np.array(col, float)*luz)
        Q = P[i].tolist()
        for tri in ((0,1,2),(0,2,3)):
            (x0,y0,z0),(x1,y1,z1),(x2,y2,z2) = Q[tri[0]], Q[tri[1]], Q[tri[2]]
            det = (y1-y2)*(x0-x2) + (x2-x1)*(y0-y2)
            if abs(det) < 1e-9: continue
            ax, bx = max(0,int(min(x0,x1,x2))), min(W-1,int(max(x0,x1,x2))+1)
            ay, by = max(0,int(min(y0,y1,y2))), min(H-1,int(max(y0,y1,y2))+1)
            if ax > bx or ay > by: continue
            X = np.arange(ax,bx+1)+.5; Yy = (np.arange(ay,by+1)+.5)[:,None]
            l0 = ((y1-y2)*(X-x2) + (x2-x1)*(Yy-y2))/det
            l1 = ((y2-y0)*(X-x2) + (x0-x2)*(Yy-y2))/det
            l2 = 1-l0-l1
            den = (l0 >= -1e-6) & (l1 >= -1e-6) & (l2 >= -1e-6)
            if not den.any(): continue
            z = l0*z0 + l1*z1 + l2*z2
            vz = Z[ay:by+1, ax:bx+1]; gana = den & (z > vz); vz[gana] = z[gana]
            img[ay:by+1, ax:bx+1][gana] = c; I[ay:by+1, ax:bx+1][gana] = gid
    borde = np.zeros((H,W), bool)
    borde[:,1:] |= I[:,1:] != I[:,:-1]; borde[1:,:] |= I[1:,:] != I[:-1,:]
    img[borde] *= .58
    if bruma and cam.persp:
        dist = 1/np.maximum(Z, 1e-9); f = np.clip((dist-90)/260, 0, bruma); f[I == 0] = 0
        img = img*(1-f[...,None]) + fondo*f[...,None]
    return img.astype(np.uint8)

def anclas(m, cam, dz=0.0, maximo=40, filtro=None):
    def prio(b):
        t = b["t"]
        return (0 if "GENERAL" in t else 1 if t in ("PUESTO DE MANDO","PUNTO DE CONTROL") else
                2 if t in ("PUENTE DESTRUIBLE","ROCA DESTRUIBLE","TORRE DE VIGÍA","POSICIÓN DE ARTILLERÍA","MINERAL RICO") else
                4 if t in DECOR or t.startswith("MINERAL") or t in ("PETRÓLEO","VEHÍCULO DESTRUIDO") else 3, -b["w"]*b["d"])
    lim = {"ESCOMBROS":70,"BOSQUE":60,"ROCA":80,"MINERAL":30,"MURO":80,"PETRÓLEO":30,"EDIFICIO":22,"RUINAS":30,"SACOS (COBERTURA)":55,
           "TRINCHERA":60,"VEHÍCULO DESTRUIDO":55,"ROCA DESTRUIBLE":26,"PUENTE DESTRUIBLE":34,"TORRE DE VIGÍA":20,"MINERAL RICO":20,"PUNTO DE CONTROL":6}
    vistos = {}; out = []
    for b in sorted(m.bloques, key=prio):
        t = b["t"]
        if filtro and not filtro(b): continue
        cx, cy = b["x"]+b["w"]/2, b["y"]+b["d"]/2
        if t in lim and any(math.hypot(cx-a, cy-c) < lim[t] for a,c in vistos.get(t, [])): continue
        px, py, _ = cam.proyectar((cx, cy, b["z"]+b["a"]+dz))
        if cam.persp and (np.array((cx,cy,b["z"]))-cam.eye) @ cam.f < 1: continue
        if 0 < px < cam.W and 0 < py < cam.H:
            vistos.setdefault(t, []).append((cx,cy)); out.append((px/cam.W, py/cam.H, t, b["c"]))
        if len(out) >= maximo: break
    return out

def vistas(m):
    S = sombras(m); R = {}
    F = caras(m, S)
    cam = Camara(2600, 1810, (N/2,N/2,3), 232, 39); cam.encuadrar(F)
    R["axo"] = (jpgim(Image.fromarray(render(F, cam)).resize((1800,1253), Image.LANCZOS), 74), anclas(m, cam, maximo=62))
    capas = [(-9,1.5,"NIVELES 0-1 · bajos y agua"),(1.5,3.5,"NIVELES 2-3 · medios"),(3.5,5.5,"NIVELES 4-5 · altos"),(5.5,99,"NIVEL 6+ · cumbres")]
    FE = []; k = 0; marcas = []
    for i,(a,b,nom) in enumerate(capas):
        sub = caras(m, S, (a,b), dz=k*52, gid0=1+i*40_000_000)
        if sub: FE += sub; marcas.append((nom, k*52 + max(0,a)*LV)); k += 1
    cam = Camara(1350, 1700, (N/2,N/2,k*26), 232, 30); cam.encuadrar(FE, .03)
    R["exp"] = (jpgim(Image.fromarray(render(FE, cam, ((236,238,242),(250,249,246)))).resize((800,1007), Image.LANCZOS), 74),
                [(.02, float(cam.proyectar((0,N,z))[1])/cam.H, nom, (60,60,60)) for nom,z in marcas])
    bx, by = m.bases[0]; cx, cy = m.centro
    az = math.degrees(math.atan2(by-cy, bx-cx))
    cam = Camara(1800, 1020, (bx*.55+cx*.45, by*.55+cy*.45, 3), az+16, 30, dist=150, fov=46)
    R["aer"] = (jpgim(Image.fromarray(render(F, cam, ((140,170,206),(232,222,204)), .45)).resize((1200,680), Image.LANCZOS), 76), anclas(m, cam, maximo=20))
    hz = lambda x,y: float(m.H[int(y),int(x)])*LV
    cam = Camara(1800, 1020, (cx, cy, hz(cx,cy)+2), az-34, 25, dist=68, fov=50)
    R["rts"] = (jpgim(Image.fromarray(render(F, cam, ((120,150,188),(240,204,166)), .5)).resize((1200,680), Image.LANCZOS), 76), anclas(m, cam, maximo=14))
    # a ras de terreno: entrada al principal cuello de botella
    _, qx, qy, _ = m.cuellos[0] if m.cuellos else (0, cx, cy, "")
    az2 = math.degrees(math.atan2(by-qy, bx-qx))
    cam = Camara(1800, 1020, (qx, qy, hz(qx,qy)+2.5), az2, 13, dist=46, fov=58)
    R["suelo"] = (jpgim(Image.fromarray(render(F, cam, ((104,140,190),(246,212,176)), .62)).resize((1100,623), Image.LANCZOS), 74), anclas(m, cam, maximo=8))
    R["planta"] = jpgim(planta_raster(m, 8), 80)
    R["movil"] = jpgim(planta_raster(m, 4, "movil"), 82)
    R["altura"] = jpgim(planta_raster(m, 3, "altura"), 82)
    R["mini"] = jpgim(planta_raster(m, 2).resize((300,300), Image.LANCZOS), 72)
    return R

# ------------------------------------------------------------------ PDF
def fuentes():
    for nombre, arch in (("T","segoeui.ttf"),("TB","segoeuib.ttf")):
        pdfmetrics.registerFont(TTFont(nombre, os.path.join(os.environ.get("WINDIR","C:/Windows"), "Fonts", arch)))

def rgb(c, col): c.setFillColorRGB(col[0]/255, col[1]/255, col[2]/255)
def trazo(c, col): c.setStrokeColorRGB(col[0]/255, col[1]/255, col[2]/255)
def foto(c, datos, x, y, w, h): c.drawImage(ImageReader(io.BytesIO(datos)), x, y, w, h)

class Etiquetas:
    def __init__(s): s.cajas = []
    def poner(s, c, ax, ay, texto, color, tam, lim):
        w = pdfmetrics.stringWidth(texto, "TB", tam) + 5; h = tam+2.6
        x0,y0,x1,y1 = lim
        for dy,dx in ((6,0),(15,0),(6,-w*.6),(6,w*.6),(24,0),(-12,0),(17,-w*.8),(17,w*.8),(34,0),(-22,0),(28,-w),(28,w),(45,0)):
            x = min(max(ax-w/2+dx, x0), x1-w); y = min(max(ay+dy, y0), y1-h)
            if not any(x < a2 and x+w > a1 and y < b2 and y+h > b1 for a1,b1,a2,b2 in s.cajas):
                s.cajas.append((x,y,x+w,y+h))
                c.setStrokeColorRGB(.1,.1,.1); c.setLineWidth(.4); c.line(ax, ay, x+w/2, y if y > ay else y+h)
                c.setFillColorRGB(.1,.1,.1); c.circle(ax, ay, .9, stroke=0, fill=1)
                c.setFillColorRGB(1,1,1); trazo(c, color); c.setLineWidth(.9); c.roundRect(x,y,w,h,1.6, stroke=1, fill=1)
                rgb(c,(18,20,24)); c.setFont("TB",tam); c.drawString(x+2.5, y+2.2, texto)
                return True
        return False

def imagen(c, datos, x, y, w, h, etiquetas, tam, titulo):
    ir = ImageReader(io.BytesIO(datos)); iw, ih = ir.getSize()
    k = min(w/iw, h/ih); dw, dh = iw*k, ih*k; ox, oy = x+(w-dw)/2, y+(h-dh)/2
    c.drawImage(ir, ox, oy, dw, dh)
    E = Etiquetas()
    for nx,ny,t,col in etiquetas: E.poner(c, ox+nx*dw, oy+(1-ny)*dh, t, col, tam, (ox,oy,ox+dw,oy+dh))
    c.setStrokeColorRGB(.2,.2,.2); c.setLineWidth(.6); c.rect(ox,oy,dw,dh, stroke=1, fill=0)
    rgb(c,(30,34,40)); c.setFont("TB",9); c.drawString(ox, oy+dh+4, titulo)

def parrafo(c, texto, x, y, ancho, tam=9, interl=11.6, fuente="T"):
    c.setFont(fuente, tam); linea = ""
    for pal in texto.split():
        if pdfmetrics.stringWidth(linea+" "+pal, fuente, tam) > ancho:
            c.drawString(x, y, linea); y -= interl; linea = pal
        else: linea = (linea+" "+pal).strip()
    if linea: c.drawString(x, y, linea); y -= interl
    return y

def titulo_sec(c, x, y, t):
    rgb(c,(24,30,40)); c.setFont("TB",12); c.drawString(x, y, t); return y-15

def cabecera(c, m, sub):
    rgb(c,(24,30,40)); c.rect(0, PH-46, PW, 46, stroke=0, fill=1)
    rgb(c,(240,200,80)); c.setFont("TB",24); c.drawString(28, PH-33, f"{m.num:03d}")
    c.setFillColorRGB(1,1,1); c.setFont("TB",17); c.drawString(84, PH-28, m.nombre)
    c.setFont("T",9); c.drawString(84, PH-40, f"{m.cnombre} · bioma {m.bio} · {N*CEL} × {N*CEL} m · {m.niveles} niveles")
    c.drawRightString(PW-28, PH-28, sub)

def linea_ruta(c, cam, x0, y0, k, ancho, guion, color):
    trazo(c, color); c.setLineWidth(ancho); c.setDash(*guion) if guion else c.setDash()
    p = c.beginPath(); p.moveTo(x0+(cam[0][0]+.5)*k, y0+(N-cam[0][1]-.5)*k)
    for x,y in cam[1::4]+[cam[-1]]: p.lineTo(x0+(x+.5)*k, y0+(N-y-.5)*k)
    c.drawPath(p, stroke=1, fill=0); c.setDash()

def plano(c, m, R, x0, y0, lado):
    """Planta de implantacion con norte arriba."""
    k = lado/N
    py = lambda y: y0 + (N-y)*k
    foto(c, R["planta"], x0, y0, lado, lado)
    for b in m.bloques:
        rgb(c, b["c"]); c.setStrokeColorRGB(.06,.06,.06); c.setLineWidth(.45 if b["w"] > 2 else .2)
        c.rect(x0+b["x"]*k, py(b["y"]+b["d"]), b["w"]*k, b["d"]*k, stroke=1, fill=1)
    for r in m.rutas:
        if r["nombre"] == "Ruta principal": linea_ruta(c, r["cam"], x0, y0, k, 1.5, (6,4), (255,255,255))
        elif r["nombre"] == "Flanco blindado": linea_ruta(c, r["cam"], x0, y0, k, 1.1, (2,3), (255,255,255))
        elif r["nombre"] == "Senda de infantería": linea_ruta(c, r["cam"], x0, y0, k, .9, (1,2), (255,236,120))
    # reticula de referencia cada 128 m
    c.setStrokeColorRGB(1,1,1); c.setLineWidth(.25); c.setDash(1,5)
    for i in range(1,6):
        c.line(x0+i*lado/6, y0, x0+i*lado/6, y0+lado); c.line(x0, y0+i*lado/6, x0+lado, y0+i*lado/6)
    c.setDash(); rgb(c,(60,60,60)); c.setFont("TB",7)
    for i in range(6):
        c.drawCentredString(x0+(i+.5)*lado/6, y0+lado+2.5, "ABCDEF"[i]); c.drawRightString(x0-3, y0+lado-(i+.5)*lado/6-2, str(i+1))
    E = Etiquetas()
    for i,(x,y) in enumerate(m.bases):
        rgb(c, EQUIPO[i]); c.setStrokeColorRGB(1,1,1); c.setLineWidth(1.4)
        r = 3.4*k; c.circle(x0+x*k, py(y), r, stroke=1, fill=1)
        c.setFillColorRGB(1,1,1); c.setFont("TB", r*1.1); c.drawCentredString(x0+x*k, py(y)-r*.38, f"J{i+1}")
        E.cajas.append((x0+x*k-r, py(y)-r, x0+x*k+r, py(y)+r))
    for nx,ny,t,col in anclas(m, CamPlana(), maximo=105):
        E.poner(c, x0+nx*lado, y0+(1-ny)*lado, t, col, 5.2, (x0,y0,x0+lado,y0+lado))
    c.setStrokeColorRGB(.1,.1,.1); c.setLineWidth(1); c.rect(x0,y0,lado,lado, stroke=1, fill=0)

class CamPlana:
    W = H = N; persp = False
    def proyectar(s, p): return (p[0], p[1], 0)

def corte(c, m, x0, y0, w, h):
    (ax,ay),(bx,by) = m.bases[0], m.bases[1]; mx,my = m.centro
    n = 300; pts = []
    for i in range(n+1):
        t = i/n
        (px,py_),(qx,qy),k = ((ax,ay),(mx,my),t*2) if t < .5 else ((mx,my),(bx,by),t*2-1)
        x = int(round(px+(qx-px)*k)); y = int(round(py_+(qy-py_)*k))
        pts.append((t, float(m.H[y,x]), int(m.T[y,x])))
    top = 8.5
    Yv = lambda v: y0 + (v+1)/(top+1)*h
    p = c.beginPath(); p.moveTo(x0,y0)
    for t,v,_ in pts: p.lineTo(x0+t*w, Yv(v))
    p.lineTo(x0+w,y0); p.close()
    rgb(c, BIOMAS[m.bio]["lad"]); c.setStrokeColorRGB(.1,.08,.06); c.setLineWidth(.8); c.drawPath(p, stroke=1, fill=1)
    for t,v,tipo in pts:
        if tipo == AGUA: rgb(c, BIOMAS[m.bio]["agua"]); c.rect(x0+t*w, y0, w/n+.3, Yv(0)-y0, stroke=0, fill=1)
    c.setDash(1,3); c.setStrokeColorRGB(.45,.45,.45); c.setLineWidth(.35)
    for niv in range(0,9,2):
        c.line(x0, Yv(niv), x0+w, Yv(niv)); rgb(c,(80,80,80)); c.setFont("T",6); c.drawString(x0+w+3, Yv(niv)-2, f"+{niv*5} m")
    c.setDash(); c.setFont("TB",7)
    for t,nom in ((0,"J1"),(.5,"centro"),(1,"J2")): c.drawCentredString(x0+t*w, y0-9, nom)
    rgb(c,(24,30,40)); c.setFont("TB",9); c.drawString(x0, y0+h+4, "Corte J1 → centro → J2 (altura real ×3)")

def referencias(c, m, x, y, w):
    B = BIOMAS[m.bio]
    refs = [(B["n"][0],"Nivel 0"),(B["n"][2],"Nivel 2 (+10 m)"),(B["n"][4],"Nivel 4 (+20 m)"),(B["n"][6],"Nivel 6 (+30 m)"),(B["cima"],"Cumbre"),(B["agua"],"Agua / lava"),
            ((176,164,140),"Camino vehicular"),((224,214,186),"Senda a pie"),(COL["MINERAL"],"Mineral"),((120,230,160),"Mineral rico"),(COL["PETRÓLEO"],"Petróleo"),
            (COL["PUNTO DE CONTROL"],"Punto de control"),(COL["ROCA DESTRUIBLE"],"Roca destruible")] + [(EQUIPO[i], f"Jugador {i+1}") for i in range(m.jug)]
    for i,(col,t) in enumerate(refs):
        xx = x+(i%2)*(w/2); rgb(c,col); c.setStrokeColorRGB(.1,.1,.1); c.setLineWidth(.4); c.rect(xx, y-(i//2)*11.5, 9, 7, stroke=1, fill=1)
        rgb(c,(40,44,50)); c.setFont("T",7.5); c.drawString(xx+13, y-(i//2)*11.5+.5, t)
    return y - ((len(refs)+1)//2)*11.5

def paginas(c, m, R):
    # 1. planta de implantacion
    cabecera(c, m, "Planta de implantación")
    c.bookmarkPage(f"m{m.num}"); c.addOutlineEntry(f"{m.num:03d} {m.nombre}", f"m{m.num}", level=0)
    lado = PH-46-34
    plano(c, m, R, 30, 16, lado)
    x = 30+lado+22; w = PW-x-24; y = PH-70
    y = titulo_sec(c, x, y, "La idea"); y = parrafo(c, m.intencion, x, y, w) - 8
    y = titulo_sec(c, x, y, "Dinámicas")
    for nom,txt in dinamicas(m):
        rgb(c,(150,86,20)); c.setFont("TB",9); c.drawString(x, y, nom); y -= 11
        rgb(c,(40,44,50)); y = parrafo(c, txt, x, y, w, 8.4, 10.4) - 3
    y -= 6; y = titulo_sec(c, x, y, "Referencias"); y = referencias(c, m, x, y, w)
    c.setFont("T",7.5); rgb(c,(60,64,70))
    y = parrafo(c, "Línea gruesa: acantilado. Trazos blancos: ruta principal; punteado blanco: flanco blindado; punteado amarillo: senda de infantería. Cuadrícula A-F / 1-6 cada 128 m. Norte arriba.", x, y-4, w, 7.5, 9.5)
    c.setStrokeColorRGB(0,0,0); c.setLineWidth(3); e = 100/CEL*lado/N; c.line(x, 24, x+e, 24); rgb(c,(0,0,0)); c.setFont("T",7); c.drawString(x+e+4, 22, "100 m")
    c.showPage()
    # 2. analisis tactico
    cabecera(c, m, "Análisis táctico: movilidad, altura y control")
    lm = 470; k = lm/N; x0, y0 = 28, PH-46-24-lm
    foto(c, R["movil"], x0, y0, lm, lm)
    px = lambda x: x0+x*k; py = lambda y: y0+(N-y)*k
    for r in m.rutas:
        if r["nombre"] in ("Ruta principal","Flanco blindado","Anillo"): linea_ruta(c, r["cam"], x0, y0, k, 1.4, None, (255,255,255))
        elif r["clase"] == "i": linea_ruta(c, r["cam"], x0, y0, k, 1.0, (2,2), (30,30,30))
    nodos = m.bases + m.puntos
    trazo(c,(244,200,44)); c.setLineWidth(.9); c.setDash(4,3)
    for i,(x,y) in enumerate(m.puntos):
        otros = sorted((n for n in nodos if n != (x,y)), key=lambda n: math.hypot(n[0]-x, n[1]-y))[:2]
        for a,b in otros: c.line(px(x), py(y), px(a), py(b))
    c.setDash()
    for i,(x,y) in enumerate(m.puntos):
        rgb(c,COL["PUNTO DE CONTROL"]); c.setStrokeColorRGB(0,0,0); c.setLineWidth(.7); c.circle(px(x), py(y), 6, stroke=1, fill=1)
        rgb(c,(0,0,0)); c.setFont("TB",6.5); c.drawCentredString(px(x), py(y)-2.3, str(i+1))
    for i,(x,y) in enumerate(m.bases):
        rgb(c,EQUIPO[i]); c.setStrokeColorRGB(1,1,1); c.setLineWidth(1.4); c.circle(px(x), py(y), 11, stroke=1, fill=1)
        c.setFillColorRGB(1,1,1); c.setFont("TB",10); c.drawCentredString(px(x), py(y)-3.5, f"J{i+1}")
    E = Etiquetas()
    for w_,x,y,nom in m.cuellos:
        E.poner(c, px(x), py(y), f"PASO {w_*CEL} m", (200,40,30), 7, (x0,y0,x0+lm,y0+lm))
    c.setStrokeColorRGB(.1,.1,.1); c.setLineWidth(1); c.rect(x0,y0,lm,lm, stroke=1, fill=0)
    rgb(c,(24,30,40)); c.setFont("TB",9); c.drawString(x0, y0+lm+4, "Movilidad y control de territorio")
    ly = y0-14
    for i,(col,t) in enumerate((((112,168,104),"Vehículos e infantería"),((224,190,90),"Sólo infantería"),((150,72,66),"Intransitable"),((84,128,176),"Agua / lava"),((150,196,210),"Vado"),((80,72,70),"Construcción"))):
        xx = x0+(i%3)*157; yy = ly-(i//3)*12; rgb(c,col); c.rect(xx,yy,9,7, stroke=0, fill=1); rgb(c,(40,44,50)); c.setFont("T",8); c.drawString(xx+13, yy, t)
    y = ly-36
    y = titulo_sec(c, x0, y, "Datos")
    datos = [("Marcha blindada entre bases", f"{m.dist} m · {m.dist/10:.0f} s a 36 km/h"), ("Terreno para vehículos", f"{m.pct_v:.0f} %"),
             ("Terreno para infantería", f"{m.pct_i:.0f} %"), ("Suelo llano edificable", f"{m.edificable:.0f} %"), ("Metros de acantilado", f"{m.acantilado/1000:.1f} km"),
             ("Altura máxima", f"+{m.nmax*5:.0f} m"), ("Vetas de mineral", str(m.minerales)), ("Estructuras", str(m.nedif)),
             ("Conexión vehicular / a pie", ("sí" if m.okV else "NO") + " / " + ("sí" if m.okI else "NO"))]
    for i,(a,v) in enumerate(datos):
        xx = x0+(i%2)*240; yy = y-(i//2)*12.5
        c.setFont("T",8.5); rgb(c,(70,74,80)); c.drawString(xx, yy, a); c.setFont("TB",8.5); rgb(c,(20,22,26)); c.drawRightString(xx+228, yy, v)
    xd = x0+lm+26; wd = PW-xd-28; ha = 300
    foto(c, R["altura"], xd, PH-46-24-ha, ha, ha)
    c.setStrokeColorRGB(.1,.1,.1); c.rect(xd, PH-46-24-ha, ha, ha, stroke=1, fill=0)
    rgb(c,(24,30,40)); c.setFont("TB",9); c.drawString(xd, PH-46-20, "Mapa de alturas")
    cols = [(44,110,130),(70,150,100),(150,180,90),(222,190,90),(214,128,70),(176,70,60),(130,50,90),(240,236,236)]
    for i,col in enumerate(cols):
        yy = PH-46-24-ha+10+i*34; rgb(c,col); c.rect(xd+ha+12, yy, 18, 30, stroke=0, fill=1); rgb(c,(40,44,50)); c.setFont("T",8); c.drawString(xd+ha+36, yy+12, f"+{i*5} m" if i < 7 else "cumbre")
    corte(c, m, xd, PH-46-24-ha-118, wd-34, 92)
    imagen(c, R["suelo"][0], xd, 14, wd, PH-46-24-ha-158, R["suelo"][1], 6.4, "A ras de terreno, frente al paso principal")
    c.showPage()
    # 3. axonometria
    cabecera(c, m, "Axonométrica general")
    imagen(c, R["axo"][0], 24, 14, PW-48, PH-78, R["axo"][1], 6.0, "Axonometría con bloques rotulados")
    c.showPage()
    # 4. perspectivas
    cabecera(c, m, "Perspectivas y despiece por niveles")
    wi = PW*.37; imagen(c, R["exp"][0], 28, 20, wi, PH-92, R["exp"][1], 7.5, "Axonometría explotada por niveles")
    xd = 28+wi+18; wd = PW-xd-28; hd = (PH-46-52)/2
    imagen(c, R["aer"][0], xd, 20+hd+16, wd, hd-4, R["aer"][1], 6.6, "Perspectiva aérea desde la base J1")
    imagen(c, R["rts"][0], xd, 16, wd, hd-4, R["rts"][1], 6.6, "Cámara de juego sobre el centro")
    c.showPage()

def portada_e_indice(c, res, titulo):
    rgb(c,(24,30,40)); c.rect(0,0,PW,PH,stroke=0,fill=1)
    c.setFillColorRGB(1,1,1); c.setFont("TB",54); c.drawString(70, PH-170, titulo)
    rgb(c,(240,200,80)); c.setFont("T",18); c.drawString(70, PH-205, "Infantería · vehículos · construcción · seis niveles de altura")
    c.setFillColorRGB(1,1,1); c.setFont("T",12)
    for i,t in enumerate([f"Cada mapa mide {N*CEL} × {N*CEL} m (celdas de {CEL} m, niveles de 5 m).",
                          "Cuatro láminas por mapa: implantación, análisis táctico, axonométrica y perspectivas.",
                          "Dos redes de movimiento verificadas por recorrido: vehículos (ancho y pendiente) e infantería.",
                          "Las dinámicas son propuestas de diseño: falta probarlas jugando."]):
        c.drawString(70, PH-260-i*20, t)
    for i,(m,R) in enumerate(res[::max(1,len(res)//8)][:8]): foto(c, R["mini"], 70+i*135, 90, 125, 125)
    c.showPage()
    for ini in range(0, len(res), 24):
        rgb(c,(24,30,40)); c.setFont("TB",18); c.drawString(30, PH-34, "Índice visual (clic para ir al mapa)")
        for i,(m,R) in enumerate(res[ini:ini+24]):
            cx = 30+(i%6)*((PW-60)/6); cy = PH-60-(i//6+1)*190
            foto(c, R["mini"], cx+20, cy+30, 145, 145)
            rgb(c,(24,30,40)); c.setFont("TB",8.5); c.drawString(cx+20, cy+19, f"{m.num:03d} {m.nombre}"[:40])
            c.setFont("T",7); c.drawString(cx+20, cy+9, f"{m.jug} jug. · {m.dist} m · +{m.nmax*5:.0f} m · {m.bio}")
            c.linkRect("", f"m{m.num}", (cx+20, cy+8, cx+165, cy+175), relative=0)
        c.showPage()

def armar(ruta, res, titulo):
    c = rl.Canvas(ruta, pagesize=(PW,PH), pageCompression=1); c.setTitle(titulo)
    portada_e_indice(c, res, titulo)
    for m,R in res: paginas(c, m, R)
    c.save(); print(f"{os.path.basename(ruta)}  {os.path.getsize(ruta)/1e6:.1f} MB", flush=True)

def trabajo(num):
    fuentes()
    m = Mapa(num); R = vistas(m); del m.im, m.rng
    return m, R

if __name__ == "__main__":
    fuentes()
    nums = [int(a) for a in sys.argv[1:]] or list(range(1,101))
    with Pool(12) as p: res = p.map(trabajo, nums, chunksize=1)
    print("mapas:", len(res), "| sin paso vehicular:", [m.num for m,_ in res if not m.okV], "| sin paso a pie:", [m.num for m,_ in res if not m.okI],
          "| firmas unicas:", len({(m.H.tobytes(), m.T.tobytes()) for m,_ in res}),
          "| puntos de control min:", min(len(m.puntos) for m,_ in res), "| edificable min/med: %.0f/%.0f" % (min(m.edificable for m,_ in res), np.median([m.edificable for m,_ in res])))
    if len(nums) < 100:
        armar(os.path.join(AQUI,"prueba.pdf"), res, "Prueba")
    else:
        armar(os.path.join(AQUI,"100_Mapas_RTS_v2.pdf"), res, "100 mapas RTS · v2")
        for v in range(5):
            armar(os.path.join(AQUI, f"v2_tomo{v+1}.pdf"), res[v*20:(v+1)*20], f"Mapas RTS v2 · tomo {v+1} de 5")
        json.dump([{k: getattr(m,k) for k in ("num","nombre","cnombre","bio","jug","dist","nmax","niveles","pct_v","pct_i","edificable","minerales","nedif","okV","okI")} for m,_ in res],
                  open(os.path.join(AQUI,"mapas_v2.json"),"w",encoding="utf-8"), ensure_ascii=False, indent=1, default=float)
