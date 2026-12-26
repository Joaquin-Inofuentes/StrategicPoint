# -*- coding: utf-8 -*-
"""v3: las 11 plantas elegidas, a 2048 x 2048 m, con costa, USS, muelles escalonados, ciudades, pueblos,
fabricas, refinerias, rios y puentes, construccion/demolicion y dia / amanecer / noche.
Uso:  python generar_v3.py          (las 11 -> 11_Mapas_RTS_v3.pdf)
      python generar_v3.py 37 40    (muestra -> prueba.pdf)"""
import sys, os, math, io, random
from multiprocessing import Pool
import numpy as np
from PIL import Image
AQUI = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(AQUI, "..", "v2"))
import generar_v2 as g
from reportlab.pdfgen import canvas as rl

N = g.N = 512                       # 512 celdas de 4 m = 2048 m de lado
CEL, LV, PW, PH = g.CEL, g.LV, g.PW, g.PH
ELEGIDAS = [15,31,32,34,37,38,40,49,52,58,61]
BIOMA = {15:"bosque",31:"nieve",32:"selva",34:"nieve",37:"bosque",38:"selva",40:"urbana",49:"urbana",52:"selva",58:"nieve",61:"volcanica"}
g.BIOMAS["nieve"] = dict(n=[(196,206,214),(212,220,228),(226,232,238),(238,242,246),(246,248,250),(214,220,230),(190,196,210)], lad=(128,128,140), cima=(255,255,255), agua=(62,98,134), veg=(52,88,80))
g.BIOMAS["bosque"] = dict(n=[(82,118,62),(102,136,70),(124,150,78),(146,162,86),(160,160,96),(148,136,94),(134,122,100)], lad=(108,86,60), cima=(200,198,186), agua=(58,108,148), veg=(40,86,44))
NOMBRES = ["Puerto Alba","San Telmo","Las Grietas","Villa Cóndor","El Faro","Los Cipreses","Paso Hondo","Santa Bruma","Aguas Frías","La Cantera",
           "Monte Quieto","Bahía Sorda","Los Tres Silos","Cruz del Sur","El Mirador","Puente Roto","La Ribera","Campo Nevado","Arroyo Negro","Punta Hierro"]
CASAS = {"EDIFICIO","TORRE RESIDENCIAL","CASA","CASA AISLADA","GALPÓN ABANDONADO","CHIMENEA","TANQUE DE COMBUSTIBLE","TORRE DE DESTILACIÓN",
         "IGLESIA","HOSPITAL","MERCADO","ESTACIÓN","RUINAS","OFICINAS","DEPÓSITO PORTUARIO","ALMACÉN","ESCUELA"}
for t, col in {"CASA":(214,188,150),"CASA AISLADA":(206,150,110),"TORRE RESIDENCIAL":(150,160,176),"GALPÓN ABANDONADO":(148,112,92),
               "CHIMENEA":(150,78,64),"TANQUE DE COMBUSTIBLE":(214,214,206),"TORRE DE DESTILACIÓN":(164,170,176),"TUBERÍA":(200,150,60),
               "OFICINAS":(132,166,184),"DEPÓSITO PORTUARIO":(172,120,84),"ALMACÉN":(160,140,110),"ESCUELA":(220,196,120),"ESCOMBRO DE DEMOLICIÓN":(112,102,94),
               "USS":(112,122,134),"CUBIERTA USS":(86,94,104),"PUENTE DE MANDO USS":(148,158,168),"TORRETA":(70,76,84),"HELIPUERTO":(196,170,60),
               "GRÚA PORTUARIA":(232,170,40),"PANTALÁN":(150,118,82),"LANCHA DE DESEMBARCO":(96,110,84),"BATERÍA COSTERA":(96,104,72),
               "BARANDA":(196,186,164),"FAROLA":(255,226,140)}.items():
    g.COL[t] = col

MAR_VOLCAN = (48,88,128)           # en el mapa volcanico el mar es agua; la lava queda tierra adentro
_colores = g.colores
def _colores_con_mar(m):
    C = _colores(m)
    if m.bio == "volcanica": C[m.mar & (m.T == g.AGUA)] = MAR_VOLCAN
    return C
g.colores = _colores_con_mar

class Mapa(g.Mapa):
    def __init__(s, num):
        s.num = num; i = num-1
        s.tema, s.tnombre, _, s.intencion = g.TEMAS[i//5]
        s.bio = BIOMA.get(num, "bosque")
        s.modo, s.cnombre, s.jug = g.CONFIGS[i % 5]
        s.nombre = f"{s.tnombre} «{g.EPITETOS[(i*7+3) % len(g.EPITETOS)]}»"
        # mismos parametros y semilla que en la v2: la planta elegida se reconoce
        rng = random.Random(5000+num); seed = num*101+7
        p = dict(g=rng.choice([3,4,5]) if s.modo != "rot90" else 4, r=rng.uniform(.38,.5), f=rng.random(),
                 t=rng.uniform(-.45,.45) + (0 if s.modo in ("mirror","asym") else rng.choice([0,.78,1.57,-.78])))
        p["islas"] = [(rng.uniform(-.85,.85), rng.uniform(-.85,.85), rng.uniform(.13,.27)) for _ in range(13)] + [(0,0,.22)]
        p["discos"] = [(rng.uniform(-.75,-.1), rng.uniform(-.75,.75), rng.uniform(.12,.3), rng.choice([2,3,4])) for _ in range(6)]
        s.rng = random.Random(9000+num)
        L = g.imagenes(s.modo); s.im = L; s.K = len(L)
        c = (N-1)/2; Y, X = np.mgrid[0:N,0:N]; MU, MV = (X-c)/c, (Y-c)/c
        U, V = MU, MV
        if s.modo == "tri":
            r = np.hypot(U,V); a = np.abs((np.arctan2(V,U) % (2*math.pi/3)) - math.pi/3) + .3
            U, V = r*np.cos(a), r*np.sin(a)
        elif s.modo != "asym":
            llave = np.min([ix*N+iy for ix,iy in L], axis=0); U, V = U[llave % N, llave // N], V[llave % N, llave // N]
        H, W = g.terreno(s.tema, U*.82, V*.82, seed, p)
        H = np.where(H > 4, 4 + np.round((H-4)*.45), H)          # pocas montañas
        d = g.fbm(seed+41, U, V, 9.0, 2)                          # relieve fino para que 2 km no queden planos
        H = H + 1.0*((d > .70) & ~W) - 1.0*((d < .28) & (H >= 1) & ~W)
        # rios sinuosos donde la planta original no tenia agua
        if s.tema in ("cruz","riscos","ciudadela") or s.tema == "canon":
            eje = V - .24*np.sin(U*4.3 + p["f"]*6) - (g.fbm(seed+43,U,V,3.0)-.5)*.2
            rio = np.abs(eje - (.34 if s.tema != "canon" else 0)) < .022
            W = W | rio
        # costa: hacia donde esta el mar depende de la simetria para que sea justo
        n = (g.fbm(seed+47, MU, MV, 5.0)-.5)*.09
        if s.modo == "mirror": mar = MV > .62+n
        elif s.modo == "rot180": mar = np.abs(MV) > .73+n
        elif s.modo == "asym": mar = (MU < -.82+n) | (MV > .66+n)
        else: mar = np.maximum(np.abs(MU), np.abs(MV)) > .79+n
        if s.modo in ("rot180","rot90","tri"):
            for ix,iy in L: mar = mar | mar[iy,ix]
        W = W | mar; s.mar = mar
        H = np.where(W, -.5, np.clip(H, 0, 7)); H = np.where(mar, -.5, H)
        H = np.where(~W & g.dilatar(mar, 14), np.minimum(H, 1), H)          # playa
        s.H = H.astype(float); s.T = np.where(W, g.AGUA, g.TIERRA)
        suave = (g.fbm(seed+31, U, V, 3.1, 2) > .42) & ~W
        for it in range(60):
            prom = sum(g.vecino(s.H,dx,dy,0.0) for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)))/4
            s.H = np.where(suave & (s.H <= 6), prom, s.H)
        s.H = np.where(W, -.5, np.round(s.H*4)/4)
        s.bloques = []; s.ocupado = np.zeros((N,N), bool)
        s.via = np.zeros((N,N), bool); s.pin = np.zeros((N,N), bool); s.senda = np.zeros((N,N), bool)
        s.rutas = []; s.bases = []; s.exps = []; s.puntos = []; s.vados = 0
        s.lugares = []; s.muelles = []; s.barcos = []; s.zonas = []
        s._lugares(); s._red(); s._construir(); s._metricas(); s._zonas()

    # ---------- donde va cada cosa
    def _sitio_libre(s, x, y, r):
        if not (r+8 <= x < N-r-8 and r+8 <= y < N-r-8): return False
        if any(math.hypot(x-a, y-b) < r+44 for a,b in s.bases): return False
        if any(math.hypot(x-l["x"], y-l["y"]) < r+l["r"]+12 for l in s.lugares): return False
        sub = s.T[y-r:y+r+1, x-r:x+r+1]
        return (sub == g.AGUA).mean() < .07

    def _distrito(s, tipo, r, cuantos, rmax=.72):
        hechos = 0
        for intento in range(500):
            if hechos >= cuantos: break
            u, v = s.rng.uniform(-rmax, rmax), s.rng.uniform(-rmax, rmax)
            pts = list(dict.fromkeys(s.puntos_de(u, v)))
            if not all(s._sitio_libre(x, y, r) for x,y in pts): continue
            if any(math.hypot(a[0]-b[0], a[1]-b[1]) < 2*r+12 for i,a in enumerate(pts) for b in pts[i+1:]): continue
            nombre = NOMBRES[(s.num*3 + len(s.lugares)) % len(NOMBRES)]
            for x,y in pts:
                h = int(min(3, max(0, round(float(np.median(s.H[y-r:y+r+1, x-r:x+r+1]))))))
                s._plano(x, y, r, h)
                s.lugares.append(dict(tipo=tipo, nombre=nombre, x=x, y=y, r=r))
            hechos += 1

    def _lugares(s):
        super()._lugares()
        Kf = 1 if s.K <= 2 else 0
        urbano = s.bio == "urbana"
        s._distrito("CIUDAD", 46, (2 if urbano else 1) + (Kf and 0))
        s._distrito("REFINERÍA", 22, 1)
        s._distrito("FÁBRICA ABANDONADA", 19, 1 + Kf)
        s._distrito("PUEBLO", 17, 2 + Kf*2, .8)
        if not any(l["tipo"] == "PUEBLO" for l in s.lugares): s._distrito("PUEBLO", 11, 2, .86)
        s._muelles()

    def _muelles(s):
        """Muelles armados y escalonados sobre la costa, frente a cada bando."""
        costa = s.mar == False
        borde = costa & g.dilatar(s.mar, 1)
        ys, xs = np.nonzero(borde)
        objetivos = s.bases if s.modo != "asym" else [s.bases[0], (int(N*.80), int(N*.84)), (int(N*.45), int(N*.86))]
        for k,(bx,by) in enumerate(objetivos):
            d2 = (xs-bx)**2 + (ys-by)**2
            for i in np.argsort(d2)[::37]:
                x, y = int(xs[i]), int(ys[i])
                if not (30 < x < N-30 and 30 < y < N-30): continue
                if any(math.hypot(x-m["x"], y-m["y"]) < 70 for m in s.muelles): continue
                if any(math.hypot(x-a, y-b) < 30 for a,b in s.bases): continue
                # direccion hacia el mar, ajustada a un eje
                vec = [(dx,dy, int(sum(s.mar[min(N-1,max(0,y+dy*j)), min(N-1,max(0,x+dx*j))] for j in range(4,30,3)))) for dx,dy in ((1,0),(-1,0),(0,1),(0,-1))]
                dx, dy, fuerza = max(vec, key=lambda t: t[2])
                if fuerza < 7: continue
                s.muelles.append(dict(x=x, y=y, dx=dx, dy=dy, equipo=k if s.modo != "asym" else (0 if k == 0 else 1)))
                break
        for m in s.muelles:
            x,y,dx,dy = m["x"],m["y"],m["dx"],m["dy"]; px,py = -dy,dx
            for t in range(-34, 3):           # t: hacia el mar; tres escalones que bajan al agua
                h = 0 if t > -10 else (1 if t > -22 else 2)
                for q in range(-24, 25):
                    a, b = x+dx*t+px*q, y+dy*t+py*q
                    if 3 <= a < N-3 and 3 <= b < N-3:
                        s.H[b,a] = h; s.T[b,a] = g.TIERRA
                        if abs(q) <= 4: s.via[b,a] = True
                        else: s.pin[b,a] = True
            s.lugares.append(dict(tipo="MUELLE ARMADO", nombre=NOMBRES[(s.num+len(s.lugares)*7) % len(NOMBRES)], x=x-dx*14, y=y-dy*14, r=26))

    def _ruta(s, a, b, clase, ancho, cerca=None, nombre=""):
        if not nombre.startswith("Camino a "):
            Y, X = np.ogrid[0:N,0:N]; z = np.zeros((N,N), bool) if cerca is None else cerca.copy()
            for l in s.lugares:
                if l["tipo"] in ("FÁBRICA ABANDONADA","REFINERÍA"): z |= (X-l["x"])**2 + (Y-l["y"])**2 <= l["r"]**2
            cerca = z
        return super()._ruta(a, b, clase, ancho, cerca, nombre)

    def _red(s):
        s._pendientes = lambda: None
        super()._red()
        del s._pendientes
        for l in s.lugares:
            b = min(s.bases, key=lambda q: math.hypot(q[0]-l["x"], q[1]-l["y"]))
            fin = (l["x"], l["y"])
            if l["tipo"] in ("FÁBRICA ABANDONADA","REFINERÍA","MUELLE ARMADO"):
                L_ = math.hypot(b[0]-fin[0], b[1]-fin[1]) or 1; k_ = l["r"]*.95/L_
                fin = (int(fin[0]+(b[0]-fin[0])*k_), int(fin[1]+(b[1]-fin[1])*k_))
            if l["tipo"] != "USS": s._ruta(b, fin, "v", 2, nombre="Camino a " + l["nombre"])
        Y, X = np.ogrid[0:N,0:N]
        for l in s.lugares:
            D = (X-l["x"])**2 + (Y-l["y"])**2; r = l["r"]
            if l["tipo"] == "CIUDAD":      # calles en damero
                calles = (((X - l["x"]) % 13 < 3) | ((Y - l["y"]) % 13 < 3)) & (D <= (r-2)**2)
                s.via |= calles
            if l["tipo"] == "PUEBLO": s.via |= (D <= 16) & (D >= 4)
        s._pendientes()

    # ---------- construccion
    def bloque(s, x, y, w, d, alto, texto, z=None, color=None):
        """Coloca sin validar (barcos, pantalanes, barandas)."""
        if x < 1 or y < 1 or x+w >= N-1 or y+d >= N-1: return
        s.bloques.append(dict(x=x, y=y, w=w, d=d, z=float(s.H[y,x])*LV if z is None else z, a=alto, c=color or g.COL.get(texto,(150,150,150)), t=texto))
        s.ocupado[y:y+d, x:x+w] = True

    def poner_en(s, x, y, w, d, alto, texto, color=None, margen=1):
        return s.poner(x, y, w, d, alto, color or g.COL.get(texto) or (150,150,150), texto, margen)

    def _construir(s):
        rng = s.rng
        for l in s.lugares:
            x0, y0, r, t = l["x"], l["y"], l["r"], l["tipo"]
            if t == "CIUDAD":
                s.poner_en(x0-4, y0-4, 9, 7, 6.0, "HOSPITAL")
                for _ in range(1100):
                    w, d = rng.randint(3,7), rng.randint(3,7); a, b = x0+rng.randint(-r,r-6), y0+rng.randint(-r,r-6)
                    dist = math.hypot(a-x0, b-y0)
                    if dist > r-3: continue
                    if dist < r*.45: tipo, alto = rng.choice([("TORRE RESIDENCIAL",rng.uniform(8,15)),("OFICINAS",rng.uniform(6,11)),("EDIFICIO",rng.uniform(5,8))])
                    else: tipo, alto = rng.choice([("EDIFICIO",rng.uniform(3,6)),("CASA",2.4),("EDIFICIO",4.0),("RUINAS",1.4),("MERCADO",2.2),("ESCUELA",3.0)])
                    s.poner_en(a, b, w, d, alto, tipo, margen=0)
                for a in range(-r, r, 13):
                    for b in range(-r, r, 13):
                        if math.hypot(a,b) < r-3: s.bloque(x0+a+3, y0+b+3, 1, 1, 2.6, "FAROLA")
            elif t == "PUEBLO":
                s.poner_en(x0+5, y0-8, 4, 7, 5.5, "IGLESIA")
                n = 0
                for _ in range(120):
                    if n >= 18: break
                    n += s.poner_en(x0+rng.randint(-r,r-4), y0+rng.randint(-r,r-4), rng.choice([3,4]), rng.choice([3,4]), rng.uniform(2.0,2.8), "CASA")
                for k in range(6): s.bloque(x0+int(7*math.cos(k)), y0+int(7*math.sin(k)), 1, 1, 2.4, "FAROLA")
            elif t == "REFINERÍA":
                for i in range(3):
                    for j in range(2):
                        s.poner_en(x0-17+i*9, y0-16+j*9, 6, 6, 4.4, "TANQUE DE COMBUSTIBLE")
                for i in range(4): s.poner_en(x0-14+i*7, y0+5, 3, 3, rng.uniform(8,14), "TORRE DE DESTILACIÓN")
                for i in range(3): s.poner_en(x0+12, y0-12+i*8, 2, 2, 16.0, "CHIMENEA")
                for j in (3, 10): s.poner_en(x0-17, y0+j, 30, 1, 1.0, "TUBERÍA", margen=0)
                for i in (-9, 0): s.poner_en(x0+i, y0-18, 1, 30, 1.0, "TUBERÍA", margen=0)
                s.poner_en(x0-12, y0+12, 9, 5, 3.0, "OFICINAS")
            elif t == "FÁBRICA ABANDONADA":
                s.poner_en(x0-12, y0-10, 13, 9, 4.2, "GALPÓN ABANDONADO")
                s.poner_en(x0+3, y0-9, 9, 12, 3.4, "GALPÓN ABANDONADO")
                s.poner_en(x0-11, y0+3, 11, 7, 3.0, "ALMACÉN")
                for i in range(2): s.poner_en(x0+4+i*5, y0+7, 2, 2, 11.0, "CHIMENEA")
                for a in range(-r+2, r-2, 2):
                    if abs(a) < 6: continue
                    for q in ((x0+a, y0-r+2), (x0+a, y0+r-3), (x0-r+2, y0+a), (x0+r-3, y0+a)): s.poner_en(*q, 2, 1, 1.8, "MURO", margen=0)
        for _ in range(90):                  # casas aisladas, con su galpon
            u, v = rng.uniform(-.86,.86), rng.uniform(-.86,.86)
            for x,y in s.puntos_de(u,v):
                if s.poner_en(x, y, 3, 4, 2.3, "CASA AISLADA", margen=3):
                    s.poner_en(x+5, y+1, 2, 2, 1.6, "ALMACÉN")
        s._puerto()
        super()._construir()
        s._bosques()
        s._barandas()

    def _puerto(s):
        rng = s.rng
        for m in s.muelles:
            x,y,dx,dy,k = m["x"],m["y"],m["dx"],m["dy"],m["equipo"]; px,py = -dy,dx
            col = g.EQUIPO[k % 4]
            def rect(t0, t1, q0, q1):
                a0, b0 = x+dx*t0+px*q0, y+dy*t0+py*q0; a1, b1 = x+dx*t1+px*q1, y+dy*t1+py*q1
                return min(a0,a1), min(b0,b1), abs(a1-a0)+1, abs(b1-b0)+1
            for q in (-18, 0, 18):           # pantalanes mar adentro
                bx,by,w,d = rect(3, 30, q-1, q+1); s.bloque(bx,by,w,d,.8,"PANTALÁN", z=-.6*LV)
                bx,by,w,d = rect(14, 22, q+3, q+5); s.bloque(bx,by,w,d,1.6,"LANCHA DE DESEMBARCO", z=-.6*LV)
            for q in (-14, -7, 8, 15):
                bx,by,w,d = rect(-5, -3, q, q+2); s.bloque(bx,by,w,d,8.0,"GRÚA PORTUARIA")
                bx,by,w,d = rect(-2, 6, q+1, q+1); s.bloque(bx,by,w,d,.8,"GRÚA PORTUARIA", z=float(s.H[y,x])*LV+7.4)
            for q in (-20, -9, 9):
                bx,by,w,d = rect(-20, -14, q, q+7); s.bloque(bx,by,w,d,3.0,"DEPÓSITO PORTUARIO")
            for q in (-22, 20):              # armamento: baterias, bunkeres y torres por escalon
                bx,by,w,d = rect(-7, -4, q, q+3); s.bloque(bx,by,w,d,1.6,"BATERÍA COSTERA")
                bx,by,w,d = rect(-18, -16, q, q+2); s.bloque(bx,by,w,d,1.8,"BUNKER")
                bx,by,w,d = rect(-31, -29, q, q+2); s.bloque(bx,by,w,d,6.0,"TORRE DEL MUELLE", color=col)
            for q in range(-23, 24, 3):
                if abs(q) > 6: bx,by,w,d = rect(-23, -23, q, q+1); s.bloque(bx,by,w,d,1.2,"MURO")
        # el USS de cada bando: mar abierto, lo mas lejos posible del muelle enemigo
        libre = s.mar.copy()
        for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)):
            for j in (8,18,26): libre &= g.vecino(s.mar,dx*j,dy*j,False) if j < 18 else libre
        cand = np.argwhere(libre)[::29]
        bandos = [0] if s.modo == "asym" else list(range(len(s.bases)))
        for k in bandos:
            enemigos = [m for m in s.muelles if m["equipo"] != k] or s.muelles
            mejor = None
            for yy,xx in cand:
                xx, yy = int(xx), int(yy)
                horiz = s.mar[yy, max(0,xx-24):min(N,xx+25)].mean(); vert = s.mar[max(0,yy-24):min(N,yy+25), xx].mean()
                lar = (46,12) if horiz >= vert else (12,46)
                if not (2 <= xx-lar[0]//2 and xx+lar[0]//2 < N-2 and 2 <= yy-lar[1]//2 and yy+lar[1]//2 < N-2): continue
                if not s.mar[yy-lar[1]//2:yy+lar[1]//2+1, xx-lar[0]//2:xx+lar[0]//2+1].all(): continue
                if any(math.hypot(xx-b[0], yy-b[1]) < 70 for b in s.barcos): continue
                if not enemigos: break
                lejos = min(math.hypot(xx-m["x"], yy-m["y"]) for m in enemigos)
                propio = min(math.hypot(xx-m["x"], yy-m["y"]) for m in s.muelles)
                nota = min(lejos, 300) + 1.6*min(propio, 130) - .1*math.hypot(xx-s.bases[k][0], yy-s.bases[k][1])
                if mejor is None or nota > mejor[0]: mejor = (nota, xx, yy, lar, lejos)
            if mejor: s._uss(mejor[1], mejor[2], mejor[3], k, mejor[4])

    def _uss(s, cx, cy, lar, k, lejos):
        L, A = max(lar), min(lar); h = lar[0] > lar[1]
        def b(t, q, w, d, alto, texto, z, color=None):
            if h: s.bloque(cx+t, cy+q, w, d, alto, texto, z, color)
            else: s.bloque(cx+q, cy+t, d, w, alto, texto, z, color)
        z = -.5*LV; col = g.EQUIPO[k % 4]
        b(-L//2+4, -A//2, L-10, A, 3.2, "USS", z); b(L//2-6, -A//2+2, 4, A-4, 3.0, "USS", z); b(L//2-2, -1, 3, 2, 2.6, "USS", z)
        b(-L//2, -A//2+2, 4, A-4, 3.0, "USS", z)
        b(-L//2+6, -A//2+1, 12, A-2, .4, "HELIPUERTO", z+3.2)
        b(-4, -3, 10, 6, 3.4, "PUENTE DE MANDO USS", z+3.2); b(-1, -2, 4, 4, 3.0, "PUENTE DE MANDO USS", z+6.6); b(1, -1, 1, 1, 6.0, "ANTENA", z+9.6)
        for t in (8, 15):
            b(t, -2, 4, 4, 1.6, "TORRETA", z+3.2); b(t+4, -1, 5, 1, .6, "TORRETA", z+3.9)
        b(-7, -A//2, 2, 2, 2.0, "TORRETA", z+3.2); b(-7, A//2-2, 2, 2, 2.0, "TORRETA", z+3.2)
        b(6, -1, 1, 2, 1.0, "FAROLA", z+3.2, col)
        s.barcos.append((cx, cy, k, int(lejos*CEL)))
        s.lugares.append(dict(tipo="USS", nombre=f"USS J{k+1}", x=cx, y=cy, r=24))

    def _bosques(s):
        rng = s.rng
        dens = {"selva":240,"bosque":200,"nieve":150,"urbana":40,"volcanica":35}.get(s.bio, 110)
        orilla = g.dilatar(s.T == g.AGUA, 6)
        for _ in range(dens):
            x,y = rng.randint(10,N-11), rng.randint(10,N-11)
            if rng.random() < .35:                       # bosque de ribera
                cand = np.argwhere(orilla[max(0,y-20):y+20, max(0,x-20):x+20])
                if len(cand): dy_,dx_ = cand[rng.randrange(len(cand))]; x, y = max(10,x-20+int(dx_)), max(10,y-20+int(dy_))
            for _ in range(rng.randint(10,28)):
                ox,oy = x+rng.randint(-8,8), y+rng.randint(-8,8)
                if 4 <= ox < N-6 and 4 <= oy < N-6:
                    for a,b in s.img(ox,oy): s.poner(a, b, 2, 2, rng.uniform(2.0,4.0), g.BIOMAS[s.bio]["veg"], "BOSQUE", 0)

    def _barandas(s):
        P = s.T == g.PUENTE
        borde = P & (g.vecino(s.T,1,0,0) == g.AGUA) | P & (g.vecino(s.T,-1,0,0) == g.AGUA) | P & (g.vecino(s.T,0,1,0) == g.AGUA) | P & (g.vecino(s.T,0,-1,0) == g.AGUA)
        for y,x in np.argwhere(borde)[::2]:
            s.bloques.append(dict(x=int(x), y=int(y), w=1, d=1, z=float(s.H[y,x])*LV, a=1.0, c=g.COL["BARANDA"], t="BARANDA"))

    def _metricas(s):
        todos = s.bloques          # barandas y farolas no cortan el paso
        s.bloques = [b for b in todos if b["t"] not in ("BARANDA","FAROLA")]
        super()._metricas()
        s.bloques = todos

    def _zonas(s):
        """Rectangulos llanos y libres donde se puede edificar."""
        arbol = np.zeros((N,N), bool)        # el monte se puede desmontar para edificar
        for b in s.bloques:
            if b["t"] in ("BOSQUE","ROCA","ESCOMBROS"): arbol[b["y"]:b["y"]+b["d"], b["x"]:b["x"]+b["w"]] = True
        libre = (s.T == g.TIERRA) & (~s.ocupado | arbol) & ~s.via & (s.H <= 6)
        for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)): libre &= np.abs(g.vecino(s.H,dx,dy,99)-s.H) < .01
        for w,d in ((28,20),(22,16),(16,12),(12,9),(9,7)):
            I = np.zeros((N+1,N+1), np.int32); I[1:,1:] = libre.cumsum(0).cumsum(1)
            suma = I[d:,w:] - I[:-d,w:] - I[d:,:-w] + I[:-d,:-w]
            for y,x in np.argwhere(suma == w*d)[::53]:
                if len(s.zonas) >= 14: return
                x, y = int(x), int(y)
                if all(math.hypot(x+w/2-(a+c/2), y+d/2-(b+e/2)) > 62 for a,b,c,e in s.zonas):
                    s.zonas.append((x,y,w,d)); libre[y:y+d, x:x+w] = False
                    s.bloques = [b for b in s.bloques if not (b["t"] in ("BOSQUE","ROCA","ESCOMBROS") and x-1 <= b["x"] < x+w and y-1 <= b["y"] < y+d)]

# ------------------------------------------------------------------ render con luz
LUCES = {"dia":     dict(sol=(-.45,-.62,.64), amb=(.52,.52,.54), dif=(.58,.56,.52), cielo=((134,170,212),(230,232,228))),
         "amanecer":dict(sol=(.85,-.30,.28), amb=(.42,.37,.45), dif=(.86,.56,.34), cielo=((92,98,160),(255,176,120))),
         "noche":   dict(sol=(-.30,.50,.70), amb=(.27,.33,.54), dif=(.20,.26,.42), cielo=((8,12,30),(30,40,70)))}
EMISIVO = 2_000_000_000

def render(F, cam, luz="dia", bruma=0.0):
    P_ = LUCES[luz]; sol = np.array(P_["sol"],float); sol /= np.linalg.norm(sol)
    W, H = cam.W, cam.H
    t = np.linspace(0,1,H)[:,None,None]
    img = np.broadcast_to(np.array(P_["cielo"][0])*(1-t) + np.array(P_["cielo"][1])*t, (H,W,3)).astype(np.float32).copy()
    fondo = img.copy(); Z = np.full((H,W), -1e18); I = np.zeros((H,W), np.int64)
    V = np.array([f[0] for f in F], float); P = cam.proyectar(V); q = V - cam.eye; nn = np.array([f[1] for f in F], float)
    if cam.persp: vis = (np.einsum("ij,ij->i", nn, -q[:,0]) > 0) & ((q @ cam.f).min(1) > 1.0)
    else: vis = nn @ cam.f < -1e-6
    xs, ys = P[...,0], P[...,1]; vis &= (xs.max(1) >= 0) & (xs.min(1) < W) & (ys.max(1) >= 0) & (ys.min(1) < H)
    cols = np.array([f[2] for f in F], float)
    ilum = np.array(P_["amb"]) + np.array(P_["dif"])*np.maximum(0, nn @ sol)[:,None] + (nn[:,2:3] > 0)*.03
    gids = np.array([f[3] for f in F], np.int64); emi = gids >= EMISIVO
    final = np.where(emi[:,None], cols, np.minimum(255, cols*ilum))
    Pl = P.tolist()
    for i in np.flatnonzero(vis):
        c = final[i]; Q = Pl[i]; gid = gids[i]
        for a_,b_,c_ in ((0,1,2),(0,2,3)):
            x0,y0,z0 = Q[a_]; x1,y1,z1 = Q[b_]; x2,y2,z2 = Q[c_]
            det = (y1-y2)*(x0-x2) + (x2-x1)*(y0-y2)
            if -1e-9 < det < 1e-9: continue
            ax, bx = max(0,int(min(x0,x1,x2))), min(W-1,int(max(x0,x1,x2))+1)
            ay, by = max(0,int(min(y0,y1,y2))), min(H-1,int(max(y0,y1,y2))+1)
            if ax > bx or ay > by: continue
            X = np.arange(ax,bx+1)+.5; Y = (np.arange(ay,by+1)+.5)[:,None]
            l0 = ((y1-y2)*(X-x2) + (x2-x1)*(Y-y2))/det; l1 = ((y2-y0)*(X-x2) + (x0-x2)*(Y-y2))/det; l2 = 1-l0-l1
            den = (l0 >= -1e-6) & (l1 >= -1e-6) & (l2 >= -1e-6)
            if not den.any(): continue
            z = l0*z0 + l1*z1 + l2*z2; vz = Z[ay:by+1, ax:bx+1]; gana = den & (z > vz); vz[gana] = z[gana]
            img[ay:by+1, ax:bx+1][gana] = c; I[ay:by+1, ax:bx+1][gana] = gid
    borde = np.zeros((H,W), bool); borde[:,1:] |= I[:,1:] != I[:,:-1]; borde[1:,:] |= I[1:,:] != I[:-1,:]
    img[borde] *= .66
    if luz == "noche":                      # halo de las luces
        brillo = np.where((I >= EMISIVO)[...,None], img, 0)
        chico = Image.fromarray(brillo.astype(np.uint8)).resize((W//12,H//12), Image.BILINEAR).resize((W,H), Image.BICUBIC)
        img = np.minimum(255, img + np.asarray(chico, np.float32)*1.6)
    if bruma and cam.persp:
        dist = 1/np.maximum(Z,1e-9); f = np.clip((dist-140)/420, 0, bruma); f[I == 0] = 0
        img = img*(1-f[...,None]) + fondo*f[...,None]
    return img.astype(np.uint8)

def geometria(m, S, ventana=None, luces=False):
    """Caras del terreno (recortadas a una ventana) y de los bloques."""
    x0,y0,x1,y1 = ventana or (0,0,N,N)
    top = m.H*LV; C = (g.colores(m)//6*6).astype(int); C[S] = (C[S]*.74).astype(int)
    llave = (np.round(top*16).astype(np.int64)+200)*2**24 + C[...,0]*65536 + C[...,1]*256 + C[...,2]
    K = llave[y0:y1, x0:x1].tolist(); w_, h_ = x1-x0, y1-y0
    hecho = bytearray(w_*h_); F = []
    for j in range(h_):
        Kj = K[j]
        for i in range(w_):
            if hecho[j*w_+i]: continue
            k = Kj[i]; w = 1
            while i+w < w_ and w < 14 and Kj[i+w] == k and not hecho[j*w_+i+w]: w += 1
            d = 1
            while j+d < h_ and d < 14 and all(K[j+d][i+q] == k and not hecho[(j+d)*w_+i+q] for q in range(w)): d += 1
            for q in range(d): hecho[(j+q)*w_+i:(j+q)*w_+i+w] = b"\x01"*w
            x, y = x0+i, y0+j; z = float(top[y,x])
            F.append(([(x,y,z),(x+w,y,z),(x+w,y+d,z),(x,y+d,z)], (0,0,1), tuple(C[y,x].tolist()), 1+int((z+3)*4)))
    B = g.BIOMAS[m.bio]; piso = -4.0
    sub = top[y0:y1, x0:x1]; H_ = m.H[y0:y1, x0:x1].tolist(); T_ = m.T[y0:y1, x0:x1].tolist(); tl = sub.tolist()
    for k,(dx,dy) in enumerate(((0,-1),(0,1),(-1,0),(1,0))):
        vec = np.full_like(sub, piso)
        ys = slice(max(0,-dy), h_-max(0,dy)); xs = slice(max(0,-dx), w_-max(0,dx))
        vec[ys,xs] = sub[slice(max(0,dy), h_-max(0,-dy)), slice(max(0,dx), w_-max(0,-dx))]
        baja = vec < sub - 1e-9; vl = vec.tolist()
        lineas = np.nonzero(baja.any(axis=1 if dy else 0))[0]
        for a in lineas.tolist():
            largo = w_ if dy else h_; run = None
            for b in range(largo+1):
                seg = None
                if b < largo:
                    i, j = (b, a) if dy else (a, b)
                    zb, zt = vl[j][i], tl[j][i]
                    if zb < zt - 1e-9:
                        col = (MAR_VOLCAN if m.bio == "volcanica" and m.mar[y0+j, x0+i] else B["agua"]) if T_[j][i] == g.AGUA else (B["cima"] if H_[j][i] > 6.5 else B["lad"])
                        seg = (zb, zt, col)
                if run and (seg != run[1] or b-run[0] >= 14):
                    b0,(zb,zt,col) = run
                    if dy:
                        yy = y0+a+(1 if dy > 0 else 0); Pq = [(x0+b0,yy,zb),(x0+b,yy,zb),(x0+b,yy,zt),(x0+b0,yy,zt)]
                    else:
                        xx = x0+a+(1 if dx > 0 else 0); Pq = [(xx,y0+b0,zb),(xx,y0+b,zb),(xx,y0+b,zt),(xx,y0+b0,zt)]
                    F.append((Pq, (dx,dy,0), col, 1000+k*N+a+int((zt+5)*4)*1000)); run = None
                if seg and not run: run = (b, seg)
    rng = random.Random(m.num)
    for i,b in enumerate(m.bloques):
        if not (x0 <= b["x"] < x1-1 and y0 <= b["y"] < y1-1): continue
        e = 0 if b["t"] in ("MURO","BARANDA","USS","PANTALÁN","TUBERÍA") else .1
        ax,ay,bx,by = b["x"]+e, b["y"]+e, b["x"]+b["w"]-e, b["y"]+b["d"]-e; z0, z1 = b["z"], b["z"]+b["a"]
        gid = 10_000_000 + i*20; col = b["c"]; t = b["t"]
        if t == "BOSQUE":
            g.caja(F, ax+.7,ay+.7,bx-.7,by-.7, z0, z0+b["a"]*.3, (104,80,56), gid)
            g.caja(F, ax,ay,bx,by, z0+b["a"]*.3, z0+b["a"]*.72, col, gid+6)
            g.caja(F, ax+.45,ay+.45,bx-.45,by-.45, z0+b["a"]*.72, z1+.3, tuple(min(255,c+(70 if m.bio == "nieve" else 14)) for c in col), gid+12)
            continue
        if t == "FAROLA":
            g.caja(F, ax+.3,ay+.3,bx-.3,by-.3, z0, z1-.6, (70,74,80), gid)
            g.caja(F, ax,ay,bx,by, z1-.6, z1, col, (EMISIVO+gid) if luces else gid+6)
            continue
        g.caja(F, ax,ay,bx,by,z0,z1, col, gid)
        if luces and (t in CASAS or "CUARTEL" in t or "USS" in t):       # ventanas encendidas
            nv = 0
            for zz in np.arange(z0+.8, z1-.4, 1.7):
                for q in np.arange(ax+.5, bx-.7, 1.6):
                    if rng.random() < .5: g.caja(F, q, ay-.06, q+.7, ay, zz, zz+.7, (255,214,130), EMISIVO+gid+nv); nv += 1
                for q in np.arange(ay+.5, by-.7, 1.6):
                    if rng.random() < .5:
                        g.caja(F, bx, q, bx+.06, q+.7, zz, zz+.7, (255,214,130), EMISIVO+gid+nv); nv += 1
                        g.caja(F, ax-.06, q, ax, q+.7, zz, zz+.7, (255,214,130), EMISIVO+gid+nv); nv += 1
        if t in ("CASA","CASA AISLADA"):
            g.caja(F, ax-.15,ay+.6,bx+.15,by-.6, z1, z1+.7, (150,80,62), gid+6)
        elif b["w"] >= 4 and b["d"] >= 4 and b["a"] > 1 and t not in ("USS","DEPÓSITO PORTUARIO","TUBERÍA"):
            techo = (236,240,246) if m.bio == "nieve" else tuple(int(c*.74) for c in col)
            g.caja(F, ax+.8,ay+.8,ax+(bx-ax)*.55,ay+(by-ay)*.55, z1, z1+.8, techo, gid+6)
    return F

def jpg(arr, ancho, q=68):
    im = Image.fromarray(arr); im = im.resize((ancho, int(im.height*ancho/im.width)), Image.LANCZOS)
    return g.jpgim(im, q)

def vista(m, F, x, y, az, el, dist, luz="dia", W=1700, H=960, ancho=1100, etiquetas=12, q=68):
    z = float(m.H[int(y),int(x)])*LV
    cam = g.Camara(W, H, (x, y, z+2), az, el, dist=dist, fov=46)
    img = render(F, cam, luz, .55 if luz != "noche" else .35)
    return jpg(img, ancho, q), g.anclas(m, cam, maximo=etiquetas, filtro=lambda b: b["t"] not in ("PUNTO DE CONTROL","ROCA DESTRUIBLE","PUENTE DESTRUIBLE","DEPÓSITO PORTUARIO","BOSQUE","BARANDA","FAROLA","MURO","PANTALÁN","HELIPUERTO","PUENTE DE MANDO USS","TORRETA","TUBERÍA","SACOS (COBERTURA)")) if etiquetas else []

def ventana(x, y, r=120):
    return (max(0,int(x)-r), max(0,int(y)-r), min(N,int(x)+r), min(N,int(y)+r))

def demolido(m, x0, y0, radio):
    """Copia del mapa con edificios derribados y puentes volados alrededor de (x0,y0)."""
    n = object.__new__(Mapa); n.__dict__.update(m.__dict__)
    n.H = m.H.copy(); n.T = m.T.copy(); n.via = m.via.copy(); rng = random.Random(m.num*3); bl = []
    for b in m.bloques:
        cerca = math.hypot(b["x"]-x0, b["y"]-y0) < radio
        if cerca and b["t"] == "BARANDA": continue
        if cerca and b["t"] in CASAS and rng.random() < .82:
            for _ in range(max(3, b["w"]*b["d"]//4)):
                w, d = rng.choice([1,2]), rng.choice([1,2])
                bl.append(dict(x=b["x"]+rng.randint(0,max(0,b["w"]-w)), y=b["y"]+rng.randint(0,max(0,b["d"]-d)), w=w, d=d, z=b["z"],
                               a=rng.uniform(.3,1.4), c=g.COL["ESCOMBRO DE DEMOLICIÓN"], t="ESCOMBRO DE DEMOLICIÓN"))
            if rng.random() < .4:
                bl.append(dict(b, a=b["a"]*.35, w=1, t="RUINAS", c=tuple(int(v*.7) for v in b["c"])))
            continue
        bl.append(b)
    Y, X = np.ogrid[0:N,0:N]
    volado = (m.T == g.PUENTE) & ((X-x0)**2 + (Y-y0)**2 < radio*radio)
    n.T[volado] = g.AGUA; n.H[volado] = -.5; n.bloques = bl
    return n

def vistas(m):
    S = g.sombras(m); R = {}
    F = geometria(m, S)
    cam = g.Camara(2900, 2020, (N/2,N/2,3), 232, 40); cam.encuadrar(F)
    R["axo"] = (jpg(render(F, cam), 1900, 70), [])
    R["axo_cam"] = [(float(p[0])/cam.W, float(p[1])/cam.H, l["nombre"] if l["tipo"] == "USS" else f'{l["tipo"]} · {l["nombre"]}', g.COL.get("PUNTO DE CONTROL"))
                    for l in m.lugares for p in [cam.proyectar((l["x"], l["y"], float(m.H[l["y"],l["x"]])*LV+12))]]
    R["axo_cam"] += [(float(p[0])/cam.W, float(p[1])/cam.H, f"BASE J{k+1}", g.EQUIPO[k]) for k,(x,y) in enumerate(m.bases) for p in [cam.proyectar((x,y,float(m.H[y,x])*LV+12))]]
    del F
    R["planta"] = g.jpgim(g.planta_raster(m, 4), 62)
    R["movil"] = g.jpgim(g.planta_raster(m, 2, "movil"), 74)
    R["altura"] = g.jpgim(g.planta_raster(m, 1, "altura"), 80)
    R["mini"] = g.jpgim(g.planta_raster(m, 1).resize((300,300), Image.LANCZOS), 70)
    def de(tipo):
        c = [l for l in m.lugares if l["tipo"] == tipo]
        return c[0] if c else dict(x=m.centro[0], y=m.centro[1], nombre="centro", tipo=tipo, r=10)
    bx, by = m.centro
    az = lambda x,y: math.degrees(math.atan2(y-by, x-bx))
    # los cuatro escenarios
    R["esc"] = []
    muelle = m.muelles[0] if m.muelles else dict(x=bx, y=by, dx=0, dy=1)
    am = math.degrees(math.atan2(muelle["dy"], muelle["dx"]))
    for l, titulo, ang in ((dict(x=muelle["x"]-muelle["dx"]*6, y=muelle["y"]-muelle["dy"]*6, nombre=""), "Muelle armado y escalonado", am+28),
                           (de("CIUDAD"), "Ciudad", 236), (de("REFINERÍA"), "Refinería", 222), (de("PUEBLO"), "Pueblo alejado", 248)):
        Fv = geometria(m, S, ventana(l["x"], l["y"], 130))
        R["esc"].append((titulo + (f" «{l['nombre']}»" if l["nombre"] else ""),) + vista(m, Fv, l["x"], l["y"], ang, 27, 105))
    # USS mirando hacia el muelle
    if m.barcos:
        cx, cy, k, lejos = m.barcos[0]
        ob = min([q for q in m.muelles if q["equipo"] != k] or m.muelles, key=lambda q: math.hypot(q["x"]-cx, q["y"]-cy))
        ang = math.degrees(math.atan2(cy-ob["y"], cx-ob["x"]))
        Fv = geometria(m, S, ventana(cx, cy, 170))
        R["uss"] = vista(m, Fv, cx, cy, ang+32, 17, 95, W=2200, H=900, ancho=1500, etiquetas=8, q=70) + (lejos,)
    # fabrica
    l = de("FÁBRICA ABANDONADA"); Fv = geometria(m, S, ventana(l["x"], l["y"], 120))
    R["fab"] = (f"Fábrica abandonada «{l['nombre']}»",) + vista(m, Fv, l["x"], l["y"], 214, 30, 92)
    # tres momentos del dia sobre la ciudad
    l = de("CIUDAD"); Fn = geometria(m, S, ventana(l["x"], l["y"], 150), luces=True)
    R["horas"] = [(nom,) + vista(m, Fn, l["x"], l["y"], 256, 23, 140, luz=clave, W=2100, H=800, ancho=1400, etiquetas=0, q=70)
                  for clave,nom in (("amanecer","Amanecer"),("dia","Día"),("noche","Noche"))]
    # antes y despues de demoler
    puente = next((b for b in m.bloques if b["t"] == "PUENTE DESTRUIBLE"), None)
    R["demo"] = []
    for nombre, x, y, radio in (("Ciudad", l["x"], l["y"], 48),) + ((("Puente", puente["x"], puente["y"], 34),) if puente else (("Pueblo", de("PUEBLO")["x"], de("PUEBLO")["y"], 30),)):
        par = []
        for mm, estado in ((m, "antes"), (demolido(m, x, y, radio), "después de demoler")):
            Fv = geometria(mm, S, ventana(x, y, 100))
            par.append((f"{nombre}: {estado}",) + vista(mm, Fv, x, y, 238, 34, 72 if nombre != "Ciudad" else 98, W=1500, H=900, ancho=950, etiquetas=0))
        R["demo"].append(par)
    return R

# ------------------------------------------------------------------ PDF
def dinamicas(m):
    d = [("Construir y demoler", f"{len(m.zonas)} parcelas edificables marcadas. Todo edificio se puede demoler: deja escombros (cobertura, frenan vehículos) y libera la parcela."),
         ("Desembarco", "El USS dispara y lanza lanchas; hay que callar las baterías costeras antes de tomar el muelle escalonado."),
         ("Puentes", f"{m.npuentes} tramos destruibles sobre agua: volarlos aísla blindados; ingenieros los reconstruyen."),
         ("Refinería", "Da combustible para vehículos; si se incendia, deja humo y corta el paso durante varios minutos."),
         ("Ciclo del día", "Amanecer: niebla baja y sol rasante. Día: alcance completo. Noche: visión a la mitad; las ventanas, farolas y disparos delatan."),
         ("Pueblos y casas aisladas", "Guarniciones para infantería, emboscadas y puestos de radio lejos de las bases."),
         ("Territorio", f"{len(m.puntos)} puntos de control; sólo abastecen si conectan con el cuartel general.")]
    d.append({"nieve":("Nieve","Hielo en los ríos: la infantería cruza, los blindados pueden quebrarlo."),
              "selva":("Selva","La espesura oculta infantería; el fuego abre claros."),
              "bosque":("Bosque","Los tanques derriban árboles y abren caminos nuevos."),
              "urbana":("Ciudad","Azoteas para francotiradores; las calles canalizan a los blindados."),
              "volcanica":("Lava","La erupción corta los pasos bajos durante un minuto.")}.get(m.bio, ("Riscos","Derrumbes provocados cierran pasos.")))
    return d

def plano(c, m, R, x0, y0, lado, region, etiquetas):
    """Planta (norte arriba) recortada a la region (celdas)."""
    rx, ry, rw = region; k = lado/rw
    px = lambda x: x0+(x-rx)*k; py = lambda y: y0+lado-(y-ry)*k
    c.saveState(); p = c.beginPath(); p.rect(x0,y0,lado,lado); c.clipPath(p, stroke=0)
    c.drawImage(R["_ir"], px(0), py(N), N*k, N*k)
    for b in m.bloques:
        if b["x"]+b["w"] < rx or b["x"] > rx+rw or b["y"]+b["d"] < ry or b["y"] > ry+rw or b["t"] == "BARANDA": continue
        g.rgb(c, b["c"])
        borde = b["t"] != "BOSQUE" and etiquetas != "general"
        c.setStrokeColorRGB(.08,.08,.08); c.setLineWidth(.3)
        c.rect(px(b["x"]), py(b["y"]+b["d"]), b["w"]*k, b["d"]*k, stroke=1 if borde else 0, fill=1)
    for r in m.rutas:
        col = {"Ruta principal":((255,255,255),(6,4),1.4),"Flanco blindado":((255,255,255),(2,3),1.0),"Senda de infantería":((255,214,60),(1,2),.9)}.get(r["nombre"])
        if col:
            g.trazo(c, col[0]); c.setLineWidth(col[2]); c.setDash(*col[1]); path = c.beginPath()
            path.moveTo(px(r["cam"][0][0]), py(r["cam"][0][1]))
            for x,y in r["cam"][1::5]+[r["cam"][-1]]: path.lineTo(px(x), py(y))
            c.drawPath(path, stroke=1, fill=0); c.setDash()
    c.setStrokeColorRGB(1,.85,.1); c.setLineWidth(1.1); c.setDash(4,2)
    for x,y,w,d in m.zonas:
        c.rect(px(x), py(y+d), w*k, d*k, stroke=1, fill=0)
    c.setDash(); c.restoreState()
    E = g.Etiquetas(); lim = (x0,y0,x0+lado,y0+lado)
    dentro_ = lambda x,y: rx <= x < rx+rw and ry <= y < ry+rw
    for i,(x,y) in enumerate(m.bases):
        if dentro_(x,y):
            r = 9 if etiquetas == "general" else 13
            g.rgb(c, g.EQUIPO[i]); c.setStrokeColorRGB(1,1,1); c.setLineWidth(1.3); c.circle(px(x), py(y), r, stroke=1, fill=1)
            c.setFillColorRGB(1,1,1); c.setFont("TB", r); c.drawCentredString(px(x), py(y)-r*.36, f"J{i+1}")
            E.cajas.append((px(x)-r, py(y)-r, px(x)+r, py(y)+r))
    if etiquetas == "general":
        for l in m.lugares:
            txt = l["nombre"] if l["tipo"] == "USS" else f'{l["tipo"]} {l["nombre"].upper()}'
            E.poner(c, px(l["x"]), py(l["y"]), txt, (30,30,30) if l["tipo"] != "USS" else (40,90,170), 7, lim)
    else:
        for x,y,w,d in m.zonas:
            if dentro_(x+w/2, y+d/2): E.poner(c, px(x+w/2), py(y+d/2), f"EDIFICABLE {w*CEL}×{d*CEL} m", (214,170,20), 6.4, lim)
        for l in m.lugares:
            if dentro_(l["x"], l["y"]): E.poner(c, px(l["x"]), py(l["y"]), l["nombre"].upper(), (30,30,30), 9.5, lim)
        vistos = {}
        orden = sorted((b for b in m.bloques if dentro_(b["x"], b["y"]) and b["t"] not in ("BARANDA","FAROLA","BOSQUE","MURO","USS","CUBIERTA USS")),
                       key=lambda b: -b["w"]*b["d"])
        cuenta = 0
        for b in orden:
            cx, cy = b["x"]+b["w"]/2, b["y"]+b["d"]/2; t = b["t"]
            lim_t = {"EDIFICIO":26,"CASA":22,"CASA AISLADA":26,"ALMACÉN":60,"TUBERÍA":40,"SACOS (COBERTURA)":70,"ROCA":90,"ESCOMBROS":80,"MINERAL":30,
                     "TORRE RESIDENCIAL":24,"OFICINAS":26,"RUINAS":30,"TANQUE DE COMBUSTIBLE":30,"TORRETA":60}.get(t, 16)
            if any(math.hypot(cx-a, cy-b_) < lim_t for a,b_ in vistos.get(t,[])): continue
            vistos.setdefault(t,[]).append((cx,cy))
            cuenta += E.poner(c, px(cx), py(cy), t, b["c"], 5.2, lim)
            if cuenta > 95: break
    c.setStrokeColorRGB(.1,.1,.1); c.setLineWidth(1); c.rect(x0,y0,lado,lado, stroke=1, fill=0)

def paginas(c, m, R):
    from reportlab.lib.utils import ImageReader
    R["_ir"] = ImageReader(io.BytesIO(R["planta"]))
    lado = PH-46-34
    # 1 planta general
    g.cabecera(c, m, "Planta general de implantación")
    c.bookmarkPage(f"m{m.num}"); c.addOutlineEntry(f"{m.num:03d} {m.nombre}", f"m{m.num}", level=0)
    plano(c, m, R, 30, 16, lado, (0,0,N), "general")
    x = 30+lado+20; w = PW-x-22; y = PH-68
    y = g.titulo_sec(c, x, y, "La idea"); y = g.parrafo(c, m.intencion + " Ahora a escala de 2 km, con costa, puerto y poblados.", x, y, w) - 6
    y = g.titulo_sec(c, x, y, "Dinámicas")
    for nom,txt in dinamicas(m):
        g.rgb(c,(150,86,20)); c.setFont("TB",9); c.drawString(x, y, nom); y -= 10.5
        g.rgb(c,(40,44,50)); y = g.parrafo(c, txt, x, y, w, 8.2, 10) - 2.5
    y -= 6; y = g.titulo_sec(c, x, y, "Datos")
    lejos = max([b[3] for b in m.barcos] or [0])
    for a,v in (("Cruce blindado entre bases", f"{m.dist/1000:.2f} km · {m.dist/10/60:.1f} min"), ("USS a muelle enemigo", f"{lejos/1000:.2f} km"),
                ("Lugares habitados", str(sum(l["tipo"] in ("CIUDAD","PUEBLO") for l in m.lugares))), ("Construcciones demolibles", str(sum(b["t"] in CASAS for b in m.bloques))),
                ("Árboles", str(sum(b["t"] == "BOSQUE" for b in m.bloques))), ("Terreno para vehículos", f"{m.pct_v:.0f} %"),
                ("Bases unidas (vehículo / a pie)", ("sí" if m.okV else "NO")+" / "+("sí" if m.okI else "NO"))):
        c.setFont("T",8.2); g.rgb(c,(70,74,80)); c.drawString(x, y, a); c.setFont("TB",8.2); g.rgb(c,(20,22,26)); c.drawRightString(x+w, y, v); y -= 11
    g.rgb(c,(60,64,70)); g.parrafo(c, "Amarillo punteado: parcelas edificables. Las 4 láminas siguientes amplían cada cuadrante con todos los rótulos.", x, y-4, w, 7.4, 9)
    e = 250/CEL*lado/N; c.setStrokeColorRGB(0,0,0); c.setLineWidth(3); c.line(x, 20, x+e, 20); g.rgb(c,(0,0,0)); c.setFont("T",7); c.drawString(x+e+4, 18, "250 m")
    c.showPage()
    # 2-5 cuadrantes
    for i,(qx,qy,nom) in enumerate(((0,0,"noroeste"),(N//2,0,"noreste"),(0,N//2,"suroeste"),(N//2,N//2,"sureste"))):
        g.cabecera(c, m, f"Planta ampliada · cuadrante {nom} (1024 × 1024 m)")
        plano(c, m, R, 30, 16, lado, (qx,qy,N//2), "detalle")
        x = 30+lado+40; s = 190
        c.drawImage(R["_ir"], x, PH-86-s, s, s); c.setStrokeColorRGB(1,.2,.1); c.setLineWidth(2.5)
        c.rect(x+(i%2)*s/2, PH-86-s+(1-i//2)*s/2, s/2, s/2, stroke=1, fill=0)
        g.rgb(c,(40,44,50)); c.setFont("TB",9); c.drawString(x, PH-74, "Ubicación del cuadrante")
        yy = PH-86-s-22
        yy = g.titulo_sec(c, x, yy, "En este cuadrante")
        for l in [l for l in m.lugares if qx <= l["x"] < qx+N//2 and qy <= l["y"] < qy+N//2][:14]:
            c.setFont("T",8.5); g.rgb(c,(40,44,50)); c.drawString(x, yy, l["nombre"] if l["tipo"] == "USS" else f'{l["tipo"].title()} «{l["nombre"]}»'); yy -= 12
        c.showPage()
    # 6 axonometria
    g.cabecera(c, m, "Axonométrica general")
    g.imagen(c, R["axo"][0], 24, 14, PW-48, PH-78, R["axo_cam"], 7.0, "Axonometría completa: 2 × 2 km")
    c.showPage()
    # 7 USS y analisis
    g.cabecera(c, m, "USS, muelle y análisis táctico")
    if "uss" in R:
        g.imagen(c, R["uss"][0], 28, PH-46-24-420, PW-56, 420, R["uss"][1], 7, f"El USS frente a la costa · a {R['uss'][2]/1000:.2f} km del muelle armado enemigo")
    h = PH-46-24-420-40
    g.foto(c, R["movil"], 28, 18, h, h); g.foto(c, R["altura"], 28+h+20, 18, h, h)
    g.rgb(c,(24,30,40)); c.setFont("TB",9); c.drawString(28, 18+h+4, "Movilidad: verde vehículos · ocre infantería"); c.drawString(28+h+20, 18+h+4, "Alturas (azul bajo → rojo alto)")
    g.corte(c, m, 28+2*h+60, 40, PW-(28+2*h+60)-70, h-50)
    c.showPage()
    # 8 escenarios
    g.cabecera(c, m, "Escenarios")
    wd, hd = (PW-70)/2, (PH-46-60)/2
    for i,(tit,img,et) in enumerate(R["esc"]):
        g.imagen(c, img, 28+(i%2)*(wd+14), 16+(1-i//2)*(hd+18), wd, hd, et, 6.4, tit)
    c.showPage()
    # 9 horas del dia
    g.cabecera(c, m, "Amanecer · día · noche")
    hh = (PH-46-70)/3
    for i,(nom,img,_) in enumerate(R["horas"]):
        g.imagen(c, img, 28, 14+(2-i)*(hh+18), PW-56, hh, [], 6, nom)
    c.showPage()
    # 10 demolicion
    g.cabecera(c, m, "Construir y demoler")
    for fila,par in enumerate(R["demo"]):
        for col,(tit,img,_) in enumerate(par):
            g.imagen(c, img, 28+col*(wd+14), 16+(1-fila)*(hd+18), wd, hd, [], 6, tit)
    c.showPage()
    # 11 fabrica
    g.cabecera(c, m, "Fábrica abandonada")
    g.imagen(c, R["fab"][1], 28, 20, PW-56, PH-92, R["fab"][2], 7.5, R["fab"][0])
    c.showPage()
    del R["_ir"]

def portada(c, res):
    g.rgb(c,(24,30,40)); c.rect(0,0,PW,PH,stroke=0,fill=1)
    c.setFillColorRGB(1,1,1); c.setFont("TB",40); c.drawString(50, PH-90, f"{len(res)} mapas RTS · 2 × 2 km")
    g.rgb(c,(240,200,80)); c.setFont("T",15); c.drawString(50, PH-118, "USS y muelles armados · ciudades, pueblos y casas aisladas · fábricas y refinerías · ríos y puentes · demolición · día, amanecer y noche")
    for i,(m,R) in enumerate(res):
        x = 50+(i%6)*186; y = PH-340-(i//6)*220
        g.foto(c, R["mini"], x, y, 170, 170)
        c.setFillColorRGB(1,1,1); c.setFont("TB",9.5); c.drawString(x, y-13, f"{m.num:03d} {m.nombre}"[:36])
        c.setFont("T",8); c.drawString(x, y-24, f"{m.bio} · {m.jug} jug. · cruce {m.dist/1000:.1f} km")
        c.linkRect("", f"m{m.num}", (x, y-24, x+170, y+170), relative=0)
    c.showPage()

def trabajo(num):
    g.fuentes()
    m = Mapa(num); R = vistas(m); del m.im, m.rng
    for k in ("senda","ocupado","pasoI","pasoV","alcV","alcI"): m.__dict__.pop(k, None)
    print(f"  {num:03d} listo", flush=True)
    return m, R

if __name__ == "__main__":
    g.fuentes()
    nums = [int(a) for a in sys.argv[1:]] or ELEGIDAS
    with Pool(min(6, len(nums))) as p: res = p.map(trabajo, nums, chunksize=1)
    for m,_ in res:
        print(f"{m.num:03d} veh {m.pct_v:.0f}% inf {m.pct_i:.0f}% cruce {m.dist} m ok {m.okV}/{m.okI} muelles {len(m.muelles)} USS {[b[3] for b in m.barcos]} puentes {m.npuentes} "
              f"lugares {sorted({l['tipo'] for l in m.lugares})} zonas {len(m.zonas)} bloques {len(m.bloques)}")
    ruta = os.path.join(AQUI, "11_Mapas_RTS_v3.pdf" if len(nums) == len(ELEGIDAS) else "prueba.pdf")
    c = rl.Canvas(ruta, pagesize=(PW,PH), pageCompression=1); c.setTitle("Mapas RTS v3")
    portada(c, res)
    for m,R in res: paginas(c, m, R)
    c.save(); print(ruta, f"{os.path.getsize(ruta)/1048576:.1f} MiB")
