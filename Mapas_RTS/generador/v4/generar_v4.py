# -*- coding: utf-8 -*-
"""v4: las 11 plantas, organicas (ruido), puestos asimetricos para 2 a 5, edificios entrables y comparacion con Google Maps.
Uso:  python generar_v4.py          -> 11_Mapas_RTS_v4.pdf
      python generar_v4.py 49 58    -> prueba.pdf"""
import sys, os, math, io, random, heapq, json
from multiprocessing import Pool
import numpy as np
from PIL import Image, ImageDraw
AQUI = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(AQUI, "..", "v2")); sys.path.insert(0, os.path.join(AQUI, "..", "v3")); sys.path.insert(0, AQUI)
import generar_v2 as g
import generar_v3 as v3
import interiores as it
from reportlab.pdfgen import canvas as rl
from reportlab.lib.utils import ImageReader

N, CEL, LV, PW, PH = v3.N, v3.CEL, v3.LV, v3.PW, v3.PH
g.EQUIPO.append((40,160,90))
BARRO, NIEVE, CAMPO1, CAMPO2, CAMPO3, PLAZA, ARENA = 1,2,3,4,5,6,7
TONOS = {BARRO:(122,98,70), NIEVE:(232,236,242), CAMPO1:(168,160,82), CAMPO2:(122,146,70), CAMPO3:(154,124,86), PLAZA:(190,176,150), ARENA:(206,190,144)}
MIXTOS = {31,34,58}                     # nieve + barro + pasto
BIOMA = dict(v3.BIOMA); BIOMA.update({31:"bosque",34:"rocosa",40:"templada",49:"templada",58:"rocosa"})

# ---------------------------------------------------------------- edificios entrables
POR_NOMBRE = {p["nombre"]:p for p in it.P.values()}
for p in it.P.values():
    g.COL[p["nombre"]] = p["color"]; v3.CASAS.add(p["nombre"])
ALTO = {c: max(2.2, (p["niveles"][-1]["h"])/4 + .9) for c,p in it.P.items()}   # en celdas (4 m)
ALTO.update({"F":3.4,"G":3.0,"I":4.6,"S":7.0,"T":3.4,"R":6.0})

# ---------------------------------------------------------------- color de superficie
_col_previo = g.colores
def _colores_suelo(m):
    C = np.array(_col_previo(m), float)
    S = getattr(m, "S", None)
    if S is None: return C
    libre = (m.T == g.TIERRA) & (m.H <= g.CIMA)
    calle = m.via & libre & ~m.pin
    for k,col in TONOS.items():
        M = (S == k) & libre & ~calle
        C[M] = C[M]*.14 + np.array(col, float)*.86
    C[libre] *= (1 + (m.grano[libre]-.5)*.16)[:,None]           # moteado
    C[calle & (S == NIEVE)] = (178,172,166)
    C[calle & (S == BARRO)] = (140,112,80)
    return np.clip(C, 0, 255)
g.colores = _colores_suelo

class Mapa(v3.Mapa):
    def __init__(s, num):
        s.num = num; i = num-1
        s.tema, s.tnombre, _, s.intencion = g.TEMAS[i//5]
        s.bio = BIOMA.get(num, "bosque")
        modo0 = g.CONFIGS[i % 5][0]
        s.modo, s.cnombre, s.jug = "libre", "2 a 5 jugadores · puestos asimétricos", 5
        s.nombre = f"{s.tnombre} «{g.EPITETOS[(i*7+3) % len(g.EPITETOS)]}»"
        rng = random.Random(5000+num); seed = num*101+7
        p = dict(g=rng.choice([3,4,5]) if modo0 != "rot90" else 4, r=rng.uniform(.38,.5), f=rng.random(),
                 t=rng.uniform(-.45,.45) + (0 if modo0 in ("mirror","asym") else rng.choice([0,.78,1.57,-.78])))
        p["islas"] = [(rng.uniform(-.85,.85), rng.uniform(-.85,.85), rng.uniform(.13,.27)) for _ in range(13)] + [(0,0,.22)]
        p["discos"] = [(rng.uniform(-.75,-.1), rng.uniform(-.75,.75), rng.uniform(.12,.3), rng.choice([2,3,4])) for _ in range(6)]
        s.rng = random.Random(9000+num)
        L = g.imagenes("libre"); s.im = L; s.K = 1
        c = (N-1)/2; Y, X = np.mgrid[0:N,0:N]; MU, MV = (X-c)/c, (Y-c)/c
        # base reconocible (la simetria original) y encima ruido sin simetria: nada queda calcado ni circular
        U, V = MU, MV
        if modo0 == "tri":
            r = np.hypot(U,V); a = np.abs((np.arctan2(V,U) % (2*math.pi/3)) - math.pi/3) + .3; U, V = r*np.cos(a), r*np.sin(a)
        elif modo0 != "asym":
            Ls = g.imagenes(modo0); llave = np.min([ix*N+iy for ix,iy in Ls], axis=0); U, V = U[llave % N, llave // N], V[llave % N, llave // N]
        U = U + (g.fbm(seed+51,MU,MV,2.6,4)-.5)*.34 + (g.fbm(seed+53,MU,MV,11.0,3)-.5)*.07
        V = V + (g.fbm(seed+52,MU,MV,2.6,4)-.5)*.34 + (g.fbm(seed+54,MU,MV,11.0,3)-.5)*.07
        s.ruido = g.fbm(seed+61, MU, MV, 9.0, 3); s.grano = g.fbm(seed+62, MU, MV, 30.0, 2)
        H, W = g.terreno(s.tema, U*.82, V*.82, seed, p)
        H = np.where(H > 4, 4 + np.round((H-4)*.45), H)
        # verticalidad por regiones: unas zonas llanas, otras con bardas y mesetas
        rug = g.fbm(seed+63, MU, MV, 1.7, 2)
        lomas = g.fbm(seed+64, U, V, 5.5, 3)
        H = np.where(rug < .38, np.round(H*.6), H)
        H = H + np.where(rug > .56, 1.0*(lomas > .58) + 1.0*(lomas > .68), 0) - 1.0*((lomas < .28) & (H >= 1) & (rug > .45))
        # mesetas y sierras bajas: la altura da ventaja sin convertir todo en montaña
        H = H + np.round(np.clip((g.fbm(seed+66,U,V,2.4,3)-.45)*17, 0, 4))
        # quebradas dendriticas y rios con meandros
        if s.tema in ("riscos","canon","volcan","cruz","ciudadela"):
            q = np.abs(g.fbm(seed+65, U, V, 3.3, 4)-.5) < .011
            H = np.where(q & (rug > .44), np.maximum(0, H-2), H)
        if s.tema in ("cruz","riscos","ciudadela","canon"):
            eje = V - .24*np.sin(U*4.3 + p["f"]*6) - (g.fbm(seed+43,U,V,3.0,4)-.5)*.5
            W = W | (np.abs(eje - (.34 if s.tema != "canon" else 0)) < .016 + .016*g.fbm(seed+44,U,V,5.0))
        n = (g.fbm(seed+47, MU, MV, 4.0, 5)-.5)*.24 + (g.fbm(seed+48, MU, MV, 14.0, 3)-.5)*.05
        if modo0 == "mirror": mar = MV > .64+n
        elif modo0 == "rot180": mar = (MV > .72+n) | (MV < -.76-n)
        elif modo0 == "asym": mar = (MU < -.82+n) | (MV > .68+n)
        else: mar = np.maximum(np.abs(MU), np.abs(MV)) > .80+n*.8
        W = W | mar; s.mar = mar
        H = np.where(W, -.5, np.clip(H, 0, 7))
        lom = g.fbm(seed+67, U, V, 3.4, 3); tierra = ~W; lejos_mar = ~g.dilatar(mar, 12)
        for paso in range(3):
            if (H[tierra] <= 1.25).mean() < .52: break
            H = np.where(tierra & lejos_mar & (lom > np.quantile(lom[tierra], .52 + paso*.14)), np.minimum(7, H+1.5), H)
        H = np.where(~W & g.dilatar(mar, 10) & (g.fbm(seed+49,MU,MV,6.0) < .56), np.minimum(H, 1), H)   # playas; el resto, barranca
        s.H = H.astype(float); s.T = np.where(W, g.AGUA, g.TIERRA)
        suave = (g.fbm(seed+31, U, V, 3.1, 2) > .44) & ~W
        for k in range(60):
            prom = sum(g.vecino(s.H,dx,dy,0.0) for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)))/4
            s.H = np.where(suave & (s.H <= 6), prom, s.H)
        s.H = np.where(W, -.5, np.round(s.H*4)/4)
        s._suelo(seed, MU, MV)
        s.bloques = []; s.ocupado = np.zeros((N,N), bool)
        s.via = np.zeros((N,N), bool); s.pin = np.zeros((N,N), bool); s.senda = np.zeros((N,N), bool)
        s.rutas = []; s.bases = []; s.exps = []; s.puntos = []; s.vados = 0
        s.lugares = []; s.muelles = []; s.barcos = []; s.zonas = []; s.entrables = []; s.calles_pueblo = []
        s._lugares(); s._red(); s._construir(); s._metricas(); s._depurar(); s._zonas(); s._balance()

    def _suelo(s, seed, MU, MV):
        S = np.zeros((N,N), np.int8)
        agua = s.T == g.AGUA
        n1 = g.fbm(seed+71, MU, MV, 5.0, 4); n2 = g.fbm(seed+72, MU, MV, 3.0, 4)
        ribera = g.dilatar(agua & ~s.mar, 9)
        if s.num in MIXTOS:
            puntaje = s.H*.11 + n2*1.6
            S[puntaje > np.quantile(puntaje[~agua], .56)] = NIEVE
            S[(ribera & (n1 > .44)) | ((n1 > .66) & (S != NIEVE))] = BARRO
        elif s.bio in ("selva","bosque"):
            S[(ribera & (n1 > .52)) | (n1 > .70)] = BARRO
        S[g.dilatar(s.mar, 6) & (s.H <= 1) & (g.fbm(seed+73,MU,MV,8.0) > .38)] = ARENA
        S[agua] = 0; s.S = S

    # ---------- formas irregulares
    def _mancha(s, x, y, r, k=.55):
        """Mascara de contorno irregular (nunca un circulo) alrededor de (x, y)."""
        Y, X = np.ogrid[0:N,0:N]
        D = np.hypot(X-x, Y-y)
        return D <= r*(1 + (s.ruido-.5)*2*k*1.6 + (s.grano-.5)*.25)

    def _plano(s, x, y, r, h, fijar=True):
        D = s._mancha(x, y, r)
        s.H[D] = h; s.T[D] = g.TIERRA; s.S[D & (s.S == ARENA)] = 0
        if fijar: s.pin |= s._mancha(x, y, r*.72)

    # ---------- puestos
    def _lugares(s):
        rng = s.rng
        agua = (s.T == g.AGUA).astype(float)
        cand = []
        for y in range(52, N-52, 12):
            for x in range(52, N-52, 12):
                x_, y_ = x+rng.randint(-5,5), y+rng.randint(-5,5)
                if agua[y_-20:y_+21, x_-20:x_+21].mean() > .10: continue
                z = s.H[y_-24:y_+25, x_-24:x_+25]
                if z.std() > 2.3: continue
                cand.append((x_, y_, float(np.median(z)), float(agua[max(0,y_-60):y_+60, max(0,x_-60):x_+60].mean()), float(z.std())))
        rasgos = np.array([[c[2]/4, c[3]*2, c[4]/1.5] for c in cand])
        elegidos = [int(np.argmax([c[3] + rng.random()*.1 for c in cand]))]
        while len(elegidos) < 5 and len(elegidos) < len(cand):
            lejos = [i for i in range(len(cand)) if i not in elegidos and all(math.hypot(cand[i][0]-cand[j][0], cand[i][1]-cand[j][1]) >= 190 for j in elegidos)]
            def nota(i):
                d = min(math.hypot(cand[i][0]-cand[j][0], cand[i][1]-cand[j][1]) for j in elegidos)
                dif = min(np.abs(rasgos[i]-rasgos[j]).sum() for j in elegidos)
                return min(d, 260) + 34*min(dif, 1.6)
            elegidos.append(max(lejos or [i for i in range(len(cand)) if i not in elegidos], key=nota))
        cx0 = N/2
        elegidos.sort(key=lambda i: math.atan2(cand[i][1]-cx0, cand[i][0]-cx0))   # J1..J5 en ronda
        for i in elegidos:
            x, y, h = cand[i][:3]; h = int(min(4, max(0, round(h))))
            s._plano(x, y, 21, h); s.bases.append((x,y))

        def tierra_cerca(x, y):
            for r in range(0, 120, 4):
                for a in range(0, 360, 20):
                    u, v = int(x+r*math.cos(math.radians(a))), int(y+r*math.sin(math.radians(a)))
                    if 20 <= u < N-20 and 20 <= v < N-20 and (s.T[v-6:v+7, u-6:u+7] != g.AGUA).mean() > .9: return u, v
            return int(x), int(y)
        for k,(x,y) in enumerate(s.bases):          # expansion natural y expansion rica hacia el centro
            for tipo, frac, lado in (("natural", .30, .9), ("rica", .62, -.5)):
                ang = math.atan2(cx0-y, cx0-x) + lado + rng.uniform(-.25,.25)
                largo = math.hypot(cx0-x, cx0-y)*frac + 30
                u, v = tierra_cerca(x+largo*math.cos(ang), y+largo*math.sin(ang))
                s._plano(u, v, 10, int(min(4, max(0, round(float(s.H[v,u])))))); s.exps.append((u,v,k,tipo))
        cx, cy = tierra_cerca(cx0, cx0); s.centro = (cx,cy)
        s._plano(cx, cy, 9, int(min(5, max(0, round(float(s.H[cy,cx])))))); s.puntos.append((cx,cy))
        for _ in range(400):
            if len(s.puntos) >= 9: break
            x, y = rng.randint(60,N-60), rng.randint(60,N-60)
            if s.T[y,x] == g.AGUA or any(math.hypot(x-a,y-b) < 70 for a,b in s.puntos+s.bases): continue
            s._plano(x, y, 6, int(min(5, max(0, round(float(s.H[y,x])))))); s.puntos.append((x,y))
        s._distrito("CIUDAD", 46, 2 if s.num in (40,49) else 1)
        s._distrito("REFINERÍA", 22, 2)
        s._distrito("FÁBRICA ABANDONADA", 19, 2)
        s._distrito("BARRACAS ABANDONADAS", 17, 2)
        s._distrito("PUEBLO", 18, 5, .8)
        if not any(l["tipo"] == "PUEBLO" for l in s.lugares): s._distrito("PUEBLO", 11, 3, .86)
        s._muelles()

    # ---------- caminos con meandros
    def _astar(s, a, b, cerca=None, clase="v"):
        H = s.H.ravel().tolist(); T = s.T.ravel().tolist(); via = s.via.ravel().tolist()
        R_ = (np.clip(s.ruido-.38, 0, 1)*9).ravel().tolist()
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
                coste = largo*(.55 if via[n] else 1.0 + R_[n]) + kd*abs(H[n]-H[c]) + (ka if T[n] == g.AGUA else 0) + (kp*(H[n]-5) if H[n] > 5 else 0)
                if ev and ev[n]: coste += 4
                nd = d+coste
                if nd < dist.get(n, 1e18):
                    dist[n] = nd; prev[n] = c
                    heapq.heappush(q, (nd + 1.15*math.hypot(nx-bx, ny-by), nd, n))
        cam = [fin]
        while cam[-1] != ini: cam.append(prev[cam[-1]])
        return [(c % N, c // N) for c in cam[::-1]]

    def _calles(s, l):
        """Traza organica: una calle mayor quebrada y ramales de largo y angulo variables."""
        rng = s.rng; x0, y0, r = l["x"], l["y"], l["r"]
        lineas = []
        def linea(x, y, ang, largo, paso=7):
            pts = [(x,y)]
            for _ in range(int(largo/paso)):
                ang += rng.uniform(-.32,.32); x += paso*math.cos(ang); y += paso*math.sin(ang)
                if not (8 < x < N-8 and 8 < y < N-8) or s.T[int(y),int(x)] == g.AGUA: break
                pts.append((x,y))
            return pts
        principales = 2 if l["tipo"] == "CIUDAD" else 1
        a0 = rng.uniform(0, math.pi)
        for k in range(principales):
            a = a0 + k*(math.pi/2 + rng.uniform(-.35,.35))
            ida, vuelta = linea(x0, y0, a, r*1.15), linea(x0, y0, a+math.pi, r*1.15)
            lineas.append((vuelta[::-1] + ida[1:], 2))
        for pts,_ in list(lineas):
            for p0,p1 in list(zip(pts, pts[1:]))[::2 if l["tipo"] == "CIUDAD" else 3]:
                a = math.atan2(p1[1]-p0[1], p1[0]-p0[0]) + rng.choice([-1,1])*(math.pi/2 + rng.uniform(-.4,.4))
                lineas.append((linea(p0[0], p0[1], a, rng.uniform(.35,.85)*r, 6), 1))
        im = Image.new("1", (N,N), 0); d = ImageDraw.Draw(im)
        for pts,ancho in lineas:
            if len(pts) > 1: d.line(pts, fill=1, width=1+ancho)
        M = np.array(im, bool) & (s.T != g.AGUA)
        s.via |= M
        l["lineas"] = [p for p,_ in lineas]

    def _red(s):
        b = s.bases; n = len(b)
        fabr = np.zeros((N,N), bool)
        for l in s.lugares:
            if l["tipo"] in ("FÁBRICA ABANDONADA","REFINERÍA","BARRACAS ABANDONADAS"): fabr |= s._mancha(l["x"], l["y"], l["r"]*.8, .2)
        for l in s.lugares:
            if l["tipo"] in ("CIUDAD","PUEBLO"): s._calles(l)
        def ruta(a, c, clase, ancho, nombre, cerca=None):
            return g.Mapa._ruta(s, a, c, clase, ancho, fabr if cerca is None else (fabr | cerca), nombre)
        for i in range(n): ruta(b[i], b[(i+1)%n], "v", 3, "Ruta principal" if i < 2 else "Anillo")
        for i in range(n):
            zona = np.zeros((N,N), bool)
            for r in s.rutas:
                for x,y in r["cam"][20:-20:3]: zona[y,x] = True
            ruta(b[i], s.centro, "v", 2, "Flanco blindado", g.dilatar(zona, 14))
        for i in (0,2,3): ruta(b[i], b[(i+2)%n], "i", 1, "Senda de infantería", g.dilatar(s.via, 6))
        for x,y,k,tipo in s.exps: ruta(b[k], (x,y), "v", 2, "Acceso a expansión")
        for x,y in s.puntos[1:]:
            ruta(min(b, key=lambda q: math.hypot(q[0]-x, q[1]-y)), (x,y), "v", 1, "Camino de suministro")
        for l in s.lugares:
            fin = (l["x"], l["y"])
            a = min(b, key=lambda q: math.hypot(q[0]-fin[0], q[1]-fin[1]))
            if l["tipo"] in ("FÁBRICA ABANDONADA","REFINERÍA","BARRACAS ABANDONADAS","MUELLE ARMADO"):
                L_ = math.hypot(a[0]-fin[0], a[1]-fin[1]) or 1; k = l["r"]*.95/L_
                fin = (int(fin[0]+(a[0]-fin[0])*k), int(fin[1]+(a[1]-fin[1])*k))
            g.Mapa._ruta(s, a, fin, "v", 1, fabr if l["tipo"] in ("CIUDAD","PUEBLO","MUELLE ARMADO") else None, "Camino a " + l["nombre"])
        for x,y in b:                           # playa de maniobras irregular alrededor de cada cuartel
            s.via |= s._mancha(x, y, 13, .5) & ~s._mancha(x, y, 6, .5) & (s.T != g.AGUA)
        s._pendientes()

    def _pendientes(s):
        """Ademas del suavizado, cada ruta de vehiculos queda como rampa continua (<= 1,25 m por celda)."""
        g.Mapa._pendientes(s)
        s._rampas()

    def _rampas(s):
        suma = np.zeros((N,N)); cuenta = np.zeros((N,N))
        for r in s.rutas:
            if r["clase"] != "v": continue
            cam = r["cam"]; agua = [s.T[y,x] != g.TIERRA for x,y in cam]
            h = [0.0 if a else min(6.0, float(s.H[y,x])) for (x,y),a in zip(cam, agua)]
            for _ in range(3):
                for orden, paso in ((range(1,len(cam)), -1), (range(len(cam)-2,-1,-1), 1)):
                    for i in orden:
                        if not agua[i]: h[i] = min(h[i+paso]+.2, max(h[i+paso]-.2, h[i]))
            for (x,y),v in zip(cam,h):
                suma[y-3:y+4, x-3:x+4] += v; cuenta[y-3:y+4, x-3:x+4] += 1
        for x,y in s.bases:                       # playa de maniobras pareja alrededor del cuartel
            D = (s._mancha(x, y, 15, .3) | ((np.abs(np.arange(N)[None,:]-x) <= 11) & (np.abs(np.arange(N)[:,None]-y) <= 11))) & (s.T == g.TIERRA)
            suma[D] += 3*float(min(6.0, s.H[y,x])); cuenta[D] += 3
        M = (cuenta > 0) & (s.T == g.TIERRA)
        H = np.where(M, suma/np.maximum(cuenta,1), s.H)
        lados = ((1,0),(-1,0),(0,1),(0,-1)); masc = [g.vecino(M,dx,dy,False) for dx,dy in lados]
        n = sum(x.astype(float) for x in masc)
        for _ in range(250):
            prom = sum(g.vecino(H,dx,dy,0.0)*x for (dx,dy),x in zip(lados, masc)) / np.maximum(n,1)
            H = np.where(M & (n > 0), .3*H + .7*prom, H)
        # limite duro de pendiente: se baja lo que sobresalga hasta que ningun paso supere 1 m por celda
        M = (cuenta > 0) & (s.T != g.AGUA)
        for _ in range(900):
            tope = np.full((N,N), 99.0)
            for dx,dy in lados: tope = np.minimum(tope, np.where(g.vecino(M,dx,dy,False), g.vecino(H,dx,dy,99.0)+.2, 99.0))
            nuevo = np.where(M, np.minimum(H, tope), H)
            if np.abs(nuevo-H).max() < 1e-6: break
            H = nuevo
        s.H = np.where(M, np.round(H*4)/4, s.H)

    # ---------- construccion
    def pref(s, cod, x, y, girar=None, margen=1):
        p = it.P[cod]; w, d = max(2, round(p["w"]/CEL)), max(2, round(p["d"]/CEL))
        if girar is None: girar = s.rng.random() < .5
        if girar: w, d = d, w
        if not s.poner(x, y, w, d, ALTO[cod], p["color"], p["nombre"], margen): return False
        s.entrables.append(dict(cod=cod, x=x, y=y, w=w, d=d, b=s.bloques[-1]))
        return True

    def pref_cerca(s, cod, cx, cy, rmax, intentos=90, rmin=0):
        p = it.P[cod]
        for k in range(intentos):
            rad = rmin + (rmax-rmin)*(k/intentos)**.7 + s.rng.random()*3; a = s.rng.random()*6.283
            if s.pref(cod, int(cx+rad*math.cos(a)-p["w"]/8), int(cy+rad*math.sin(a)-p["d"]/8)): return True
        return False

    def _frentes(s, l, plazo, tipos, paso=5):
        """Edificios alineados a ambos lados de las calles, con retiros desparejos."""
        rng = s.rng; n = 0
        for pts in l.get("lineas", []):
            for p0,p1 in zip(pts, pts[1:]):
                largo = math.hypot(p1[0]-p0[0], p1[1]-p0[1]) or 1
                nx, ny = -(p1[1]-p0[1])/largo, (p1[0]-p0[0])/largo
                t = rng.random()*paso
                while t < largo:
                    for lado in (-1,1):
                        if n >= plazo: return n
                        x = p0[0] + (p1[0]-p0[0])*t/largo; y = p0[1] + (p1[1]-p0[1])*t/largo
                        n += tipos(int(x+nx*lado*rng.uniform(3.5,6.5)) - 1, int(y+ny*lado*rng.uniform(3.5,6.5)) - 1, math.hypot(x-l["x"], y-l["y"])/l["r"])
                    t += paso + rng.random()*3
        return n

    def _campos(s, x0, y0, r):
        rng = s.rng
        Y, X = np.ogrid[0:N,0:N]
        anillo = s._mancha(x0, y0, r*2.3, .45) & ~s._mancha(x0, y0, r*.9, .4) & (s.T == g.TIERRA) & ~s.via & (s.H <= 3) & (s.S != NIEVE)
        llano = anillo.copy()
        for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)): llano &= np.abs(g.vecino(s.H,dx,dy,99)-s.H) < .3
        U = X + (s.ruido-.5)*16; V = Y + (s.grano-.5)*10
        sitios = [(x0+rng.uniform(-r*2.3,r*2.3), y0+rng.uniform(-r*2.3,r*2.3), rng.choice([CAMPO1,CAMPO2,CAMPO3,0]), rng.uniform(.6,1.6)) for _ in range(46)]
        D = np.stack([np.abs(U-a)*k + np.abs(V-b)/k for a,b,_,k in sitios])
        idx = D.argmin(0)
        clase = np.array([c for _,_,c,_ in sitios])[idx]
        borde = (idx != np.roll(idx,1,0)) | (idx != np.roll(idx,1,1))
        s.S[llano & (clase > 0) & ~borde] = clase[llano & (clase > 0) & ~borde]

    def _construir(s):
        rng = s.rng
        for l in s.lugares:
            x0, y0, r, t = l["x"], l["y"], l["r"], l["tipo"]
            if t in ("CIUDAD","PUEBLO"):
                plaza = s._mancha(x0, y0, 7 if t == "CIUDAD" else 5, .35) & (s.T == g.TIERRA)
                s.S[plaza] = PLAZA
                s.poner(x0-1, y0-1, 2, 2, 2.0 if t == "PUEBLO" else 3.6, g.COL["MONUMENTO"] if "MONUMENTO" in g.COL else (216,200,152), "MONUMENTO", 0, True)
                ya = s.ocupado.copy(); s.ocupado |= plaza
                s.pref_cerca("I", x0, y0, 16, 160, 8)
                if t == "CIUDAD":
                    def pon(x, y, dist):
                        q = rng.random()
                        if dist < .45:
                            if q < .34: return s.pref("D", x, y)
                            tipo, alto, w, d = rng.choice([("TORRE RESIDENCIAL",rng.uniform(8,14),4,4),("OFICINAS",rng.uniform(5,9),5,3),("EDIFICIO",rng.uniform(4,7),4,5),("MERCADO",2.0,6,4)])
                        else:
                            if q < .22: return s.pref("C", x, y)
                            tipo, alto, w, d = rng.choice([("EDIFICIO",rng.uniform(2.5,5),rng.randint(3,5),rng.randint(3,5)),("CASA",2.2,3,3),("CASA",2.4,3,4),("RUINAS",1.2,4,3),("ESCUELA",2.6,6,3),("HOSPITAL",4.0,6,4)])
                        return s.poner(x, y, w, d, alto, g.COL[tipo], tipo, 0)
                    s._frentes(l, 190, pon, 4)
                    for _ in range(14): s.pref_cerca("D" if rng.random() < .4 else "C", x0, y0, r, 40, 8)
                else:
                    def pon(x, y, dist):
                        if rng.random() < .3: return s.pref("C", x, y)
                        return s.poner(x, y, rng.choice([3,3,4]), rng.choice([2,3]), rng.uniform(1.9,2.7), g.COL["CASA"], "CASA", 0)
                    s._frentes(l, 34, pon, 5)
                    for _ in range(3): s.pref_cerca("C", x0, y0, r+6, 40)
                    s.pref_cerca("S", x0, y0, r+14, 60, r*.7)
                s.ocupado = ya | (s.ocupado & ~plaza)
                if t == "PUEBLO": s._campos(x0, y0, r)
            elif t == "REFINERÍA":
                for k in range(16):
                    s.cerca(x0-6, y0-5, 5, 5, rng.uniform(3,4.6), g.COL["TANQUE DE COMBUSTIBLE"], "TANQUE DE COMBUSTIBLE", 0, r*.8, 1)
                for k in range(4): s.pref_cerca("R", x0+7, y0+6, r*.6)
                for k in range(3): s.cerca(x0+9, y0-9, 2, 2, 15.0, g.COL["CHIMENEA"], "CHIMENEA", 0, 10, 1)
                for k in range(16): s.cerca(x0, y0, rng.randint(6,12), 1, .9, g.COL["TUBERÍA"], "TUBERÍA", 2, r, 0)
                s.pref_cerca("G", x0, y0, r+8, 80, r*.6)
            elif t == "FÁBRICA ABANDONADA":
                s.pref_cerca("F", x0, y0, 12, 160)
                s.pref_cerca("F", x0, y0, r, 80, 8); s.pref_cerca("G", x0, y0, r, 100, 8)
                for k in range(3): s.pref_cerca("S", x0, y0, r+4, 40, 8)
                for k in range(2): s.cerca(x0, y0, 2, 2, 11.0, g.COL["CHIMENEA"], "CHIMENEA", 6, r, 1)
                for k in range(34): s.cerca(x0, y0, 3, 1, 1.6, g.COL["MURO"], "MURO", r*.8, r*1.05, 0)
                for k in range(8): s.cerca(x0, y0, 2, 2, rng.uniform(.5,1.2), g.COL["ESCOMBROS"], "ESCOMBROS", 4, r, 0)
            elif t == "BARRACAS ABANDONADAS":
                a = rng.random() < .5
                for k in range(5):
                    ox, oy = ((k-2)*6 + rng.randint(-1,1), rng.randint(-2,2)) if a else (rng.randint(-2,2), (k-2)*6 + rng.randint(-1,1))
                    if not s.pref("B", x0+ox-(1 if a else 5), y0+oy-(5 if a else 1), not a): s.pref_cerca("B", x0, y0, r, 40)
                for k in range(3): s.pref_cerca("T", x0, y0, r+5, 60, r*.7)
                for k in range(26): s.cerca(x0, y0, 2, 1, 1.0, g.COL["SACOS (COBERTURA)"], "SACOS (COBERTURA)", r*.85, r*1.1, 0)
        for _ in range(110):                     # casas aisladas y chacras sueltas
            x, y = rng.randint(20,N-24), rng.randint(20,N-24)
            if s.T[y,x] != g.TIERRA or any(math.hypot(x-a,y-b) < 34 for a,b in s.bases): continue
            if rng.random() < .35: ok = s.pref("C", x, y, margen=3)
            else: ok = s.poner(x, y, 3, rng.choice([2,3,4]), 2.2, g.COL["CASA AISLADA"], "CASA AISLADA", 3)
            if ok and rng.random() < .5: s.poner(x+rng.choice([-4,5]), y+rng.randint(-3,3), 2, 2, 1.5, g.COL["ALMACÉN"], "ALMACÉN", 1)
        alto = np.argwhere((s.H >= 3) & (s.H <= 6) & (s.T == g.TIERRA))
        usados = []
        for _ in range(900):                     # torretas en las cotas que dominan
            if len(usados) >= 12 or not len(alto): break
            y, x = alto[rng.randrange(len(alto))]
            if any(math.hypot(x-a,y-b) < 55 for a,b in usados): continue
            if s.pref("T", int(x), int(y)): usados.append((x,y))
        s._puerto()
        g.Mapa._construir(s)
        s._bosques()
        s._barandas()

    def _uss(s, cx, cy, lar, k, lejos):
        if len(s.barcos) < 2: super()._uss(cx, cy, lar, k, lejos)

    def _metricas(s):
        """Primero se despejan las calzadas: nada solido queda encima de una ruta de vehiculos."""
        corredor = np.zeros((N,N), bool)
        for r in s.rutas:
            if r["clase"] != "v": continue
            for x,y in r["cam"]: corredor[y-2:y+3, x-2:x+3] = True
        Y, X = np.ogrid[0:N,0:N]
        for x,y in s.bases:                          # anillo libre para salir del cuartel general
            D = np.maximum(np.abs(X-x), np.abs(Y-y)); corredor |= (D >= 5) & (D <= 9)
        se_queda = ("ROCA DESTRUIBLE","PUENTE DESTRUIBLE","BARANDA","PANTALÁN","USS","CUARTEL GENERAL") + getattr(s, "protegidos", ())
        fuera = [b for b in s.bloques if corredor[b["y"]:b["y"]+b["d"], b["x"]:b["x"]+b["w"]].any() and not b["t"].startswith(se_queda)]
        ids = {id(b) for b in fuera}
        s.bloques = [b for b in s.bloques if id(b) not in ids]
        s.entrables = [e for e in s.entrables if id(e["b"]) not in ids]
        super()._metricas()
        for intento in range(3):                     # respaldo: camino por el hueco mas corto hasta el puesto aislado
            if s.okV: break
            for k,v_ in enumerate(s.dv, 1):
                if v_ < 0: s._unir(k)
            s._rampas()
            for b in s.bloques:
                if b["t"] not in ("BARANDA","PANTALÁN","USS","PUENTE DESTRUIBLE"): b["z"] = float(s.H[b["y"],b["x"]])*LV
            super()._metricas()

    def _unir(s, k):
        costo = np.where(s.pasoV, 1.0, 7.0); costo[s.T == g.AGUA] = 25.0
        C = costo.ravel().tolist(); meta = s.bases[k]; fin = meta[1]*N+meta[0]
        dist = np.full(N*N, 1e18); ini = np.flatnonzero(s.alcV.ravel()); dist[ini] = 0
        D = dist.tolist(); q = [(0.0,int(i)) for i in ini[::3]]; heapq.heapify(q); prev = {}
        while q:
            d, c = heapq.heappop(q)
            if c == fin: break
            if d > D[c]: continue
            for off in (1,-1,N,-N):
                n = c+off
                if not (0 <= n < N*N) or (off in (1,-1) and n//N != c//N): continue
                if d+C[n] < D[n]: D[n] = d+C[n]; prev[n] = c; heapq.heappush(q, (D[n], n))
        cam = [fin]
        while cam[-1] in prev: cam.append(prev[cam[-1]])
        cam = [(c % N, c//N) for c in cam[::-1]]
        ancho = np.zeros((N,N), bool)
        for x,y in cam: ancho[max(0,y-3):y+4, max(0,x-3):x+4] = True
        s.T[ancho & (s.T == g.AGUA)] = g.PUENTE; s.H[ancho & (s.T == g.PUENTE)] = 0; s.via |= ancho
        s.rutas.append(dict(cam=cam, clase="v", ancho=3, nombre="Enlace"))
        fuera = [b for b in s.bloques if ancho[b["y"]:b["y"]+b["d"], b["x"]:b["x"]+b["w"]].any()
                 and not b["t"].startswith(("CUARTEL GENERAL","PUENTE DESTRUIBLE","USS","PANTALÁN"))]
        ids = {id(b) for b in fuera}
        s.bloques = [b for b in s.bloques if id(b) not in ids]
        s.entrables = [e for e in s.entrables if id(e["b"]) not in ids]

    # ---------- coherencia
    def _puerta(s, e, pasable):
        """Lado del edificio por donde se entra: el que mira a suelo alcanzable (y a un camino si lo hay)."""
        x, y, w, d = e["x"], e["y"], e["w"], e["d"]
        lados = {"n":[(x+i, y-1) for i in range(w)], "s":[(x+i, y+d) for i in range(w)], "o":[(x-1, y+i) for i in range(d)], "e":[(x+w, y+i) for i in range(d)]}
        nota = {k: sum(int(pasable[b,a]) + 2*int(s.via[b,a]) for a,b in v if 0 <= a < N and 0 <= b < N) for k,v in lados.items()}
        k = max(nota, key=nota.get)
        return k if nota[k] > 0 else None

    def _depurar(s):
        """Quita lo que no tiene sentido: edificios entrables a los que no se llega a pie desde los puestos."""
        malos = []
        for e in s.entrables:
            e["puerta"] = s._puerta(e, s.alcI)
            if e["puerta"] is None: malos.append(e)
        s.quitados = len(malos)
        ids = {id(e["b"]) for e in malos}
        s.bloques = [b for b in s.bloques if id(b) not in ids]
        s.entrables = [e for e in s.entrables if e["puerta"]]

    # ---------- puestos: ventajas y desventajas medidas
    def _balance(s):
        pie = s.pasoI; datos = []
        floods = []
        for k,(x,y) in enumerate(s.bases):
            ini = next((q for r in range(6,30) for a in range(0,360,15) for q in [(int(x+r*math.cos(math.radians(a))), int(y+r*math.sin(math.radians(a))))] if pie[q[1],q[0]]), (x,y))
            floods.append((g.inundar(pie, s.H, .5, ini), ini))
        dist = np.array([[(floods[i][0][floods[j][1][1], floods[j][1][0]]*CEL if i != j else 0) for j in range(5)] for i in range(5)], float)
        s.matriz = dist
        for k,(x,y) in enumerate(s.bases):
            aro = [s.pasoV[min(N-1,max(0,int(y+34*math.sin(a)))), min(N-1,max(0,int(x+34*math.cos(a))))] for a in np.linspace(0, 2*math.pi, 180, endpoint=False)]
            corridas = sum(1 for i in range(180) if not aro[i-1] and all(aro[(i+j) % 180] for j in range(5))) or int(any(aro))
            sub = lambda r: (slice(max(0,y-r), y+r), slice(max(0,x-r), x+r))
            llano = (s.T[sub(40)] == g.TIERRA) & ~s.ocupado[sub(40)] & (s.H[sub(40)] <= 6)
            cerca = lambda t, r: [b for b in s.bloques if b["t"].startswith(t) and math.hypot(b["x"]-x, b["y"]-y) < r]
            datos.append(dict(
                altura=float(s.H[sub(22)].mean())*5, dominio=float((s.H[sub(60)] < s.H[y,x]-.5).mean())*100,
                entradas=corridas, recursos=len(cerca("MINERAL",65)) + 4*len(cerca("PETRÓLEO",65)),
                terreno=float(llano.mean())*(80*CEL)**2/10000, cobertura=len(cerca("BOSQUE",55)),
                puerto=min([math.hypot(m["x"]-x, m["y"]-y)*CEL for m in s.muelles] or [9999]),
                rival=min(d for d in dist[k] if d > 0) if (dist[k] > 0).any() else 0,
                pueblo=min([math.hypot(l["x"]-x, l["y"]-y)*CEL for l in s.lugares if l["tipo"] in ("CIUDAD","PUEBLO")] or [9999])))
        rasgos = [("altura",1,"está en alto ({:.0f} m)","queda abajo ({:.0f} m)"), ("entradas",-1,"pocos accesos que defender ({:.0f})","muchos accesos ({:.0f})"),
                  ("recursos",1,"más recursos cerca ({:.0f})","menos recursos cerca ({:.0f})"), ("terreno",1,"mucho lugar para construir ({:.1f} ha)","poco lugar para construir ({:.1f} ha)"),
                  ("cobertura",1,"monte que lo oculta ({:.0f} árboles)","a la vista, sin monte ({:.0f} árboles)"), ("puerto",-1,"puerto a mano ({:.0f} m)","lejos del puerto ({:.0f} m)"),
                  ("rival",1,"rival más lejos ({:.0f} m a pie)","rival encima ({:.0f} m a pie)"), ("pueblo",-1,"pueblo al lado ({:.0f} m)","aislado de los pueblos ({:.0f} m)")]
        M = np.array([[d[r[0]]*r[1] for r in rasgos] for d in datos], float)
        Z = (M - M.mean(0)) / (M.std(0) + 1e-9)
        total = Z.sum(1)
        for k,d in enumerate(datos):
            orden = np.argsort(Z[k])
            d["pro"] = [rasgos[i][2].format(d[rasgos[i][0]]) for i in orden[::-1][:3] if Z[k][i] > .1]
            d["contra"] = [rasgos[i][3].format(d[rasgos[i][0]]) for i in orden[:3] if Z[k][i] < -.1]
            top = rasgos[int(orden[-1])][0]
            d["perfil"] = {"altura":"La Altura","entradas":"El Reducto","recursos":"La Riqueza","terreno":"La Llanura","cobertura":"El Monte",
                           "puerto":"El Puerto","rival":"La Retaguardia","pueblo":"El Poblado"}[top]
            d["puntaje"] = float(total[k])
        # compensacion: al puesto mas flojo se le agregan yacimientos
        peor = float(total.max())
        for k,(x,y) in enumerate(s.bases):
            extra = int(min(8, max(0, round((peor-total[k])*.8))))
            puestos = sum(1 for _ in range(extra) if s.cerca(x, y, 2, 3, 2.0, (120,230,160), "MINERAL RICO", 14, 34))
            datos[k]["compensa"] = puestos
        s.puestos_info = datos
        from itertools import combinations
        s.combos = {}
        for n in (2,3,4,5):
            def nota(c):
                m = min(dist[a][b] for a,b in combinations(c,2)); t = [total[i] + datos[i]["compensa"]*.8 for i in c]
                return m - 90*float(np.std(t))
            s.combos[n] = max(combinations(range(5), n), key=nota)
        a, b = s.combos[2]; s.dist = int(dist[a][b])

    def controles(s):
        lug_ok = sum(1 for l in s.lugares if l["tipo"] == "USS" or s.alcI[max(0,l["y"]-l["r"]):l["y"]+l["r"], max(0,l["x"]-l["r"]):l["x"]+l["r"]].any())
        d = s.matriz[s.matriz > 0]
        alt = np.floor(np.clip(s.H[s.T == g.TIERRA], 0, 6))
        llano, medio, alto = (alt <= 1).mean()*100, ((alt >= 2) & (alt <= 3)).mean()*100, (alt >= 4).mean()*100
        return [("Los 5 puestos se comunican a pie", bool((s.matriz >= 0).all()), f"{d.min():.0f}–{d.max():.0f} m entre ellos"),
                ("Vehículos llegan de J1 a todos", s.okV, f"duelo 1 vs 1: {s.dist} m a pie"),
                ("Puntos de interés alcanzables", lug_ok == len(s.lugares), f"{lug_ok} de {len(s.lugares)}"),
                ("Edificios entrables con acceso", True, f"{len(s.entrables)} (se quitaron {s.quitados} sin acceso)"),
                ("Relieve mixto, sin dominar uno", max(llano,medio,alto) < 70 and alto > 4, f"llano {llano:.0f} % · medio {medio:.0f} % · alto {alto:.0f} %"),
                ("Puertos y barcos", len(s.muelles) >= 2 and len(s.barcos) >= 1, f"{len(s.muelles)} muelles · {len(s.barcos)} USS")]

# ---------------------------------------------------------------- dibujo de puertas y escaleras en 3D
_geo = v3.geometria
def geometria(m, S, ventana=None, luces=False):
    F = _geo(m, S, ventana, luces)
    x0,y0,x1,y1 = ventana or (0,0,N,N)
    for i,e in enumerate(m.entrables):
        b = e["b"]
        if not (x0 <= e["x"] < x1-1 and y0 <= e["y"] < y1-1) or b not in m.bloques: continue
        x,y,w,d,z = e["x"], e["y"], e["w"], e["d"], b["z"]; gid = 30_000_000 + i*20
        p = {"s":(x+w/2-.45, y+d-.12, x+w/2+.45, y+d+.05), "n":(x+w/2-.45, y-.05, x+w/2+.45, y+.12),
             "e":(x+w-.12, y+d/2-.45, x+w+.05, y+d/2+.45), "o":(x-.05, y+d/2-.45, x+.12, y+d/2+.45)}[e["puerta"]]
        g.caja(F, *p, z, z+1.1, (48,34,26), gid)
        if e["cod"] in "STRD":                                   # escalera marinera a la vista
            for k,zz in enumerate(np.arange(z+.3, z+b["a"], .45)):
                g.caja(F, x+w-.15, y+d-.75, x+w+.12, y+d-.25, zz, zz+.14, (244,196,40), gid+6+k*6)
    return F
v3.geometria = geometria

# ---------------------------------------------------------------- textos y planta
_din = v3.dinamicas
def dinamicas(m):
    d = [x for x in _din(m) if x[0] not in ("Nieve","Selva","Bosque","Ciudad","Lava")][:5]
    d.insert(1, ("Entrar y subir", f"{len(m.entrables)} edificios entrables: guarnición, escaleras, azoteas, silos y torretas. La altura da visión y alcance."))
    suelo = []
    if (m.S == NIEVE).any(): suelo.append("nieve −20 % de velocidad y deja huellas")
    if (m.S == BARRO).any(): suelo.append("barro −40 % a vehículos")
    suelo.append("camino +25 %; pasto normal; los campos altos ocultan infantería")
    d.append(("Suelo", "; ".join(suelo).capitalize() + "."))
    d.append(("Plazas", "Cada pueblo tiene una plaza abierta: punto de encuentro y zona de fuego cruzado desde el campanario."))
    return d
v3.dinamicas = dinamicas

_plano = v3.plano
def plano(c, m, R, x0, y0, lado, region, etiquetas):
    _plano(c, m, R, x0, y0, lado, region, etiquetas)
    rx, ry, rw = region; k = lado/rw
    c.saveState(); p = c.beginPath(); p.rect(x0,y0,lado,lado); c.clipPath(p, stroke=0)
    for e in m.entrables:
        px, py = x0+(e["x"]-rx)*k, y0+lado-(e["y"]+e["d"]-ry)*k; w, h = e["w"]*k, e["d"]*k
        if px+w < x0 or px > x0+lado or py+h < y0 or py > y0+lado: continue
        c.setStrokeColorRGB(1,1,1); c.setLineWidth(.8 if etiquetas == "detalle" else .4); c.rect(px, py, w, h, stroke=1, fill=0)
        if etiquetas == "detalle":
            dx, dy = {"n":(0,1),"s":(0,-1),"o":(-1,0),"e":(1,0)}[e["puerta"]]
            cx, cy = px+w/2+dx*w/2, py+h/2+dy*h/2
            c.setFillColorRGB(.1,.05,0); c.circle(cx, cy, 1.6, stroke=0, fill=1)
            c.setFillColorRGB(1,1,1); c.setFont("TB", 5); c.drawCentredString(px+w/2, py+h/2-1.8, e["cod"])
    c.restoreState()
v3.plano = plano

# ---------------------------------------------------------------- paginas nuevas
NOTAS = {
 15:"Cañón con un río que serpentea, mesetas cortadas por cárcavas y muy poca edificación. Aplicado: quebradas ramificadas, meandros y bordes de meseta dentados.",
 31:"Valle estrecho: camino y pueblo abajo, bosque en las laderas, caseríos colgados. Aplicado: calle mayor siguiendo el valle, monte en las pendientes, casas sueltas en altura.",
 32:"Caminos en zigzag que trepan la ladera y pueblo alargado sobre el filo. Aplicado: rutas que esquivan la pendiente dando curvas y pueblos irregulares.",
 34:"Pueblo apretado en el fondo, pinar y roca arriba, nieve en lo alto. Aplicado: nieve por altura con lenguas irregulares, barro en las riberas, pasto abajo.",
 37:"Islas de contorno muy recortado, canales de ancho variable y pueblo sobre la costa. Aplicado: ruido fino en la línea de costa y playas sólo en tramos.",
 38:"Costa con bancos de arena, pueblo en damero torcido y manglar. Aplicado: arena en los bordes, trama torcida y monte hasta el agua.",
 40:"Bahía encajonada entre montañas, puerto y ciudad en la franja llana. Aplicado: ciudad y muelles en la parte baja, alturas que la dominan.",
 49:"Fortaleza estrellada con plaza central, calles radiales y campos en parcelas. Aplicado: plazas, calles que salen del centro y chacras poligonales alrededor.",
 52:"Canales con meandros, monte cerrado y casas sobre las orillas. Aplicado: cauces ondulantes de ancho variable, barro en las riberas y casas sueltas.",
 58:"Cárcavas dendríticas, mesetas angostas y un pueblo en el hueco. Aplicado: quebradas que se ramifican y sirven de senda oculta.",
 61:"Poblados continuos sobre la falda, conos secundarios y coladas. Aplicado: foso de lava irregular, pueblos sobre la falda y calles quebradas.",
}

def recorte(n):
    im = Image.open(os.path.join(AQUI, "referencias", f"{n}.jpg")).crop((74,176,1150,1200))
    a = np.asarray(im.convert("L"), float); filas = np.nonzero(a.mean(1) > 12)[0]; im = im.crop((0,0,im.width,int(filas[-1])+1))
    return g.jpgim(im.resize((900, int(900*im.height/im.width)), Image.LANCZOS), 70)

def pag_puestos(c, m, R):
    g.cabecera(c, m, "Puestos para 2 a 5 jugadores y controles de coherencia")
    lado = 470; x0, y0 = 28, PH-60-lado
    ir = ImageReader(io.BytesIO(R["planta"])); c.drawImage(ir, x0, y0, lado, lado); k = lado/N
    for i,(x,y) in enumerate(m.bases):
        px, py = x0+x*k, y0+lado-y*k
        g.rgb(c, g.EQUIPO[i]); c.setStrokeColorRGB(1,1,1); c.setLineWidth(1.5); c.circle(px, py, 12, stroke=1, fill=1)
        c.setFillColorRGB(1,1,1); c.setFont("TB",10); c.drawCentredString(px, py-3.5, f"J{i+1}")
    y = y0-20; g.rgb(c,(20,22,26)); c.setFont("TB",10); c.drawString(x0, y, "Qué puestos usar"); y -= 14
    for n,combo in m.combos.items():
        c.setFont("T",9); c.drawString(x0, y, f"{n} jugadores: " + ", ".join(f"J{i+1}" for i in combo)); y -= 12
    y -= 8; c.setFont("TB",10); c.drawString(x0, y, "Controles automáticos"); y -= 14
    for nom, ok, det in m.controles():
        g.rgb(c, (30,130,60) if ok else (190,60,40)); c.setFont("TB",8); c.drawString(x0, y, "OK" if ok else "NO")
        g.rgb(c,(20,22,26)); c.setFont("T",8.6); c.drawString(x0+14, y, f"{nom}: {det}"); y -= 11.5
    x = x0+lado+24; w = (PW-x-30); y = PH-72
    for i,d in enumerate(m.puestos_info):
        g.rgb(c, g.EQUIPO[i]); c.rect(x, y-4, 26, 16, stroke=0, fill=1); c.setFillColorRGB(1,1,1); c.setFont("TB",10); c.drawCentredString(x+13, y, f"J{i+1}")
        g.rgb(c,(20,22,26)); c.setFont("TB",12); c.drawString(x+34, y, f"«{d['perfil']}»")
        c.setFont("T",8.5); c.drawRightString(x+w, y, f"{d['altura']:.0f} m de cota · {d['entradas']} accesos · {d['terreno']:.1f} ha · recursos {d['recursos']}")
        y -= 17
        for t in d["pro"]: g.rgb(c,(30,120,56)); c.setFont("T",9); c.drawString(x+34, y, "+ " + t); y -= 11.5
        for t in d["contra"]: g.rgb(c,(178,56,40)); c.setFont("T",9); c.drawString(x+34, y, "− " + t); y -= 11.5
        if d["compensa"]: g.rgb(c,(150,110,20)); c.setFont("TB",8.6); c.drawString(x+34, y, f"Compensación: +{d['compensa']} yacimientos ricos"); y -= 11.5
        y -= 16
    g.rgb(c,(90,94,100)); c.setFont("T",7.6); c.drawString(x, 24, "Ventajas y desventajas medidas sobre el mapa generado. No reemplazan pruebas jugando.")
    c.showPage()

def pag_google(c, m, R, refs):
    g.cabecera(c, m, "Google Maps frente a este mapa")
    lugar = refs[str(m.num)][0]; lado = 560
    REL = .857
    y = PH-78-lado*REL
    for x, img, tit, alto in ((26, recorte(m.num), f"Referencia: {lugar} (Google Maps, ~2 km)", lado*REL), (PW-26-lado, R["planta"], "Este mapa: planta de 2 × 2 km", lado*REL)):
        g.rgb(c,(20,22,26)); c.setFont("TB",10); c.drawString(x, y+alto+6, tit)
        c.drawImage(ImageReader(io.BytesIO(img)), x, y, lado, alto)
    g.rgb(c,(40,44,50)); g.parrafo(c, "Qué se tomó de la referencia. " + NOTAS[m.num], 26, y-18, PW-52, 10, 13)
    g.rgb(c,(110,112,118)); c.setFont("T",7); c.drawString(26, 14, "Imagen satelital: Google Maps y sus proveedores (atribución al pie de la captura). Uso como referencia de diseño; no es parte del mapa.")
    c.showPage()

def cabecera_simple(c, titulo, sub=""):
    g.rgb(c,(24,30,40)); c.rect(0, PH-52, PW, 52, stroke=0, fill=1)
    c.setFillColorRGB(1,1,1); c.setFont("TB",20); c.drawString(28, PH-32, titulo)
    c.setFont("T",9); c.drawString(28, PH-46, sub)

IDEAS = [
 ("Mapas y entrega", ["Al menos 100 diseños en bloques con rótulos (v1)", "Tres veces más grandes, para vehículos, soldados y construcciones (v2)", "Todo en un solo PDF",
   "Plantas de implantación, axonométricas y perspectivas especiales", "Quedarse con 015, 031, 032, 034, 037, 038, 040, 049, 052, 058 y 061", "Bastante más grandes: que cueste cruzarlos"]),
 ("Lugares", ["Muelles", "Muelle armado y escalonado", "USS a kilómetros del muelle", "Ciudades", "Pueblos alejados", "Casas aisladas", "Casas y edificios abandonados",
   "Fábricas abandonadas", "Barracas abandonadas", "Silos", "Torretas", "Refinerías", "Plazas", "Puentes", "Puntos de interés"]),
 ("Terreno y clima", ["Montañas, pocas", "Ríos", "Bosques", "Acantilados", "Nieve", "Selva", "Ciudad", "Nieve + barro + pasto en algunos mapas",
   "Juego de alturas: ni todo montañoso ni todo llano", "Verticalidad con poder", "De día, de noche y al amanecer"]),
 ("Juego", ["Edificar y demoler", "Mucha dinámica y variedad", "Entrar a fábricas, edificios y casas", "Subir por escaleras a silos y torretas",
   "Puestos para 2 a 5 jugadores con ventajas y desventajas propias", "Caminos posibles y con sentido", "Coherencia validada"]),
 ("Forma y referencias", ["Más ruido y variabilidad; nada de círculos perfectos", "Inspiración en Google Maps", "Capturas de Google Maps frente al mapa para comparar y validar",
   "Buscar material de diseño de niveles para RTS", "Buscar skills, plugins y repositorios de otros", "Listar todas las ideas"]),
]

def pag_ideas(c):
    cabecera_simple(c, "Todas tus ideas", "Lo pedido desde el primer mensaje sobre mapas. Punto verde = está en esta versión o ya se hizo en una anterior.")
    cols = [(28, IDEAS[0:2]), (425, IDEAS[2:4]), (822, IDEAS[4:])]
    for x, grupos in cols:
        y = PH-84
        for tit, items in grupos:
            g.rgb(c,(150,86,20)); c.setFont("TB",13); c.drawString(x, y, tit); y -= 18
            for t in items:
                g.rgb(c,(30,130,60)); c.circle(x+4, y+3.2, 3, stroke=0, fill=1); g.rgb(c,(24,28,34)); c.setFont("T",10)
                y = g.parrafo(c, t, x+15, y, 355, 10, 12.5) - 3.5
            y -= 14
    g.rgb(c,(60,64,70)); g.parrafo(c, "Pendiente de verdad: nada de esto se probó jugando; dinámicas, velocidades por suelo y demolición están diseñadas, no programadas.", 822, 90, 340, 9.5, 12)
    c.showPage()

PRINCIPIOS = [
 ("Posiciones altas con acceso suficiente", "La guía de mapas cuerpo a cuerpo de Blizzard: la altura ayuda a defender, pero la rampa tiene que dejar entrar un ataque.", "Puestos en mesetas con 2 o más accesos; se cuentan y se informan."),
 ("Primero los puestos, después el resto", "Tutorial de StarCraft II (Tuts+): ubicar salidas, luego alturas y espacio de cada jugador.", "Los 5 puestos se eligen antes de poblar el mapa."),
 ("Ningún puesto obligado; recursos comparables", "Diario de desarrollo de Ashes of the Singularity.", "El puesto más débil recibe yacimientos de compensación."),
 ("La simetría es la base segura; la asimetría exige pruebas", "Tutorial de StarCraft II y debates de balance asimétrico.", "La forma grande conserva la simetría original; el detalle no. Falta probar jugando."),
 ("Expansiones que valgan la pena por su posición", "Guía de Hive Workshop.", "Cada puesto tiene una expansión natural cercana y otra rica, expuesta, hacia el centro."),
 ("Rutas múltiples y puntos de decisión", "Criterio general de diseño multijugador.", "Anillo entre puestos, flancos al centro, sendas de infantería, puentes volables."),
 ("Referencia real", "Observación de las capturas satelitales incluidas.", "Calles orgánicas, parcelas, cárcavas, costas recortadas, cauces con meandros."),
]
ENLACES = [("Blizzard: melee maps", "https://classic.battle.net/mod/dev/melee.shtml"), ("Tuts+: StarCraft II level design", "https://code.tutsplus.com/starcraft-ii-level-design-introduction-and-melee-maps--gamedev-3304t"),
 ("Hive Workshop: melee maps", "https://wiki.hiveworkshop.com/index.php/Making_Melee_Maps"), ("Ashes: map making", "https://forums.sorcererking.com/488081"),
 ("AMRTS manual", "https://july-lion.github.io/AMRTS-Dev-Manual/chapters/chapter4-2.html"),
 ("Libro (no leído): J. Bycer, Game Design Deep Dive: RTS", "https://www.routledge.com/Game-Design-Deep-Dive-Real-Time-Strategy/Bycer/p/book/9781032756974")]

def pag_principios(c):
    cabecera_simple(c, "Criterios de diseño aplicados", "De artículos y guías abiertas. No se leyeron libros completos.")
    y = PH-88
    for tit, fuente, como in PRINCIPIOS:
        g.rgb(c,(24,28,34)); c.setFont("TB",12); c.drawString(28, y, tit); y -= 15
        g.rgb(c,(90,94,100)); c.setFont("T",9.5); c.drawString(28, y, "Fuente: " + fuente); y -= 13
        g.rgb(c,(30,100,60)); c.drawString(28, y, "Cómo se aplicó: " + como); y -= 24
    g.rgb(c,(24,28,34)); c.setFont("TB",11); c.drawString(28, y, "Enlaces"); y -= 15
    for t,u in ENLACES:
        g.rgb(c,(40,80,170)); c.setFont("T",9.5); c.drawString(28, y, f"{t} — {u}"); c.linkURL(u, (28, y-2, 700, y+10), relative=0); y -= 13
    c.showPage()

def isometrica(pf):
    """Corte por niveles: muros a media altura, niveles separados."""
    F = []; sep = max(pf["w"], pf["d"])*.42 + 4
    for k,n in enumerate(pf["niveles"]):
        cuarto, E = it.bordes(n); z = k*sep
        for x,y,w,d,nom in n["rooms"]:
            tono = (196,188,170) if not nom.startswith(("Techo","Azotea")) else (150,148,146)
            g.caja(F, x,y,x+w,y+d, z-.5, z, tono, 1000*k + 10*x + 1 + y*400)
        for j,((x,y,o),t) in enumerate(E.items()):
            if t == "puerta": continue
            alto = 1.0 if t == "ventana" else 2.2
            col = (96,140,180) if t == "ventana" else pf["color"]
            caja = (x-.12, y, x+.12, y+1) if o == "v" else (x, y-.12, x+1, y+.12)
            g.caja(F, *caja, z, z+alto, col, 100000 + k*10000 + (x*200+y*3+(o == "v"))*6)
        for i,(x,y,desde,tipo) in enumerate(pf["escaleras"]):
            if desde != k: continue
            for q in range(10):
                zz = z + q*sep/10
                g.caja(F, x+.05, y+.3, x+.95, y+.7, zz, zz+.35, (244,190,40), 900000 + i*100 + q*6)
    cam = g.Camara(1100, 1000, (pf["w"]/2, pf["d"]/2, sep), 232, 30); cam.encuadrar(F)
    return g.jpgim(Image.fromarray(v3.render(F, cam, "dia")), 72)

def planta_interior(c, pf, k, x0, y0, esc):
    n = pf["niveles"][k]; cuarto, E = it.bordes(n)
    Py = lambda y: y0 + (pf["d"]-y)*esc
    for x,y,w,d,nom in n["rooms"]:
        g.rgb(c,(238,232,218)); c.rect(x0+x*esc, Py(y+d), w*esc, d*esc, stroke=0, fill=1)
    for (x,y,o),t in E.items():
        a = (x0+x*esc, Py(y)); b = (x0+(x+1)*esc, Py(y)) if o == "h" else (x0+x*esc, Py(y+1))
        if t == "muro": c.setStrokeColorRGB(.1,.1,.1); c.setLineWidth(1.6)
        elif t == "ventana": c.setStrokeColorRGB(.2,.5,.8); c.setLineWidth(2.4)
        else: c.setStrokeColorRGB(.85,.4,.1); c.setLineWidth(.6); c.setDash(2,1.5)
        c.line(*a, *b); c.setDash()
    for x,y,desde,tipo in pf["escaleras"]:
        for piso, flecha in ((desde,"↑"), (desde+1,"↓")):
            if piso != k: continue
            g.rgb(c,(236,180,30)); c.rect(x0+x*esc, Py(y+1), esc, esc, stroke=0, fill=1)
            c.setFillColorRGB(0,0,0); c.setFont("TB", max(6, esc*.9)); c.drawCentredString(x0+(x+.5)*esc, Py(y+1)+esc*.18, flecha)
    for x,y,w,d,nom in n["rooms"]:
        g.rgb(c,(40,40,44)); c.setFont("T", min(9, max(6.2, esc*.55)))
        c.drawCentredString(x0+(x+w/2)*esc, Py(y+d/2)-2, nom)

def pag_interiores(c, isos):
    for cod, pf in it.P.items():
        ok, tot, faltan, ent = it.recorrer(pf)
        cabecera_simple(c, f"[{cod}] {pf['nombre'].title()}", f"{pf['w']} × {pf['d']} m · {len(pf['niveles'])} niveles · {ent} entradas · recorrido validado: {ok}/{tot} ambientes")
        g.rgb(c,(40,44,50)); c.setFont("T",11); c.drawString(28, PH-76, pf["uso"])
        iso = isos[cod]; c.drawImage(ImageReader(io.BytesIO(iso)), PW-28-480, PH-92-436, 480, 436)
        n = len(pf["niveles"]); zona_w, zona_h = PW-560, PH-130
        cols = min(n, 2 if pf["w"] >= 20 or n == 4 else 3); filas = math.ceil(n/cols)
        esc = min((zona_w/cols-14)/pf["w"], (zona_h/filas-24)/pf["d"], 26)
        for k,nv in enumerate(pf["niveles"]):
            x0 = 28 + (k%cols)*(zona_w/cols); y0 = PH-96 - (k//cols+1)*(zona_h/filas) + 8
            planta_interior(c, pf, k, x0, y0, esc)
            g.rgb(c,(150,86,20)); c.setFont("TB",9); c.drawString(x0, y0+pf["d"]*esc+5, f"Nivel {k} · +{nv['h']:.0f} m")
        g.rgb(c,(90,94,100)); c.setFont("T",8); c.drawString(28, 18, "Negro: muro · azul: ventana (tronera) · naranja: puerta · amarillo: escalera (↑ sube, ↓ baja). En el mapa, contorno blanco y letra del tipo.")
        c.showPage()

def portada(c, res):
    g.rgb(c,(24,30,40)); c.rect(0,0,PW,PH,stroke=0,fill=1)
    c.setFillColorRGB(1,1,1); c.setFont("TB",40); c.drawString(50, PH-90, f"{len(res)} mapas RTS · 2 × 2 km · 2 a 5 jugadores")
    g.rgb(c,(240,200,80)); c.setFont("T",15); c.drawString(50, PH-118, "Terreno orgánico · edificios que se recorren por dentro · puestos con ventajas y desventajas · comparados con Google Maps")
    for i,(m,R) in enumerate(res):
        x = 50+(i%6)*186; y = PH-340-(i//6)*220
        g.foto(c, R["mini"], x, y, 170, 170)
        c.setFillColorRGB(1,1,1); c.setFont("TB",9.5); c.drawString(x, y-13, f"{m.num:03d} {m.nombre}"[:36])
        c.setFont("T",8); c.drawString(x, y-24, f"{'nieve, barro y pasto' if m.num in MIXTOS else m.bio} · {len(m.entrables)} entrables")
        c.linkRect("", f"m{m.num}", (x, y-24, x+170, y+170), relative=0)
    for i,(t,dest) in enumerate((("Todas tus ideas","ideas"), ("Criterios de diseño","principios"), ("Interiores de los edificios","interiores"))):
        g.rgb(c,(240,200,80)); c.setFont("TB",13); c.drawString(50+i*260, 60, "→ " + t)
        c.linkRect("", dest, (50+i*260, 52, 290+i*260, 76), relative=0)
    c.showPage()

def trabajo(num):
    g.fuentes()
    m = Mapa(num); R = v3.vistas(m)
    l = next((l for l in m.lugares if l["tipo"] == "BARRACAS ABANDONADAS"), None)
    if l:
        S = g.sombras(m); F = geometria(m, S, v3.ventana(l["x"], l["y"], 110))
        R["bar"] = (f"Barracas abandonadas «{l['nombre']}»",) + v3.vista(m, F, l["x"], l["y"], 236, 34, 80)
    for k in ("im","rng"): m.__dict__.pop(k, None)
    for k in ("senda","ocupado","pasoI","pasoV","alcV","ruido"): m.__dict__.pop(k, None)
    print(f"  {num:03d} listo", flush=True)
    return m, R

if __name__ == "__main__":
    g.fuentes()
    nums = [int(a) for a in sys.argv[1:]] or v3.ELEGIDAS
    refs = json.load(open(os.path.join(AQUI, "referencias", "lugares.json"), encoding="utf-8"))
    with Pool(min(6, len(nums))) as p: res = p.map(trabajo, nums, chunksize=1)
    for m,_ in res:
        print(f"{m.num:03d} entrables {len(m.entrables)} quitados {m.quitados} " + " | ".join(f"{'OK' if ok else 'XX'} {det}" for _,ok,det in m.controles()))
    ruta = os.path.join(AQUI, "11_Mapas_RTS_v4.pdf" if len(nums) == len(v3.ELEGIDAS) else "prueba.pdf")
    c = rl.Canvas(ruta, pagesize=(PW,PH), pageCompression=1); c.setTitle("Mapas RTS v4")
    portada(c, res)
    c.bookmarkPage("ideas"); c.addOutlineEntry("Todas tus ideas","ideas",0); pag_ideas(c)
    c.bookmarkPage("principios"); c.addOutlineEntry("Criterios de diseño","principios",0); pag_principios(c)
    c.bookmarkPage("interiores"); c.addOutlineEntry("Interiores","interiores",0)
    pag_interiores(c, {cod: isometrica(pf) for cod,pf in it.P.items()})
    for m,R in res:
        v3.paginas(c, m, R)
        R["_ir"] = None
        pag_puestos(c, m, R); pag_google(c, m, R, refs)
        if "bar" in R:
            g.cabecera(c, m, "Barracas abandonadas")
            g.imagen(c, R["bar"][1], 28, 20, PW-56, PH-92, R["bar"][2], 7.5, R["bar"][0]); c.showPage()
    # puerto y refineria reales frente a los del juego
    m, R = res[0]
    cabecera_simple(c, "Puerto y refinería: realidad frente al mapa", "Base naval Puerto Belgrano y Dock Sud (Google Maps) junto a las vistas del primer mapa.")
    muelle = R["esc"][0]; refi = R["esc"][2]
    for fila,(n,vis) in enumerate(((901,muelle),(902,refi))):
        y = 26 + (1-fila)*386
        c.drawImage(ImageReader(io.BytesIO(recorte(n))), 28, y, 370, 352)
        g.rgb(c,(20,22,26)); c.setFont("TB",10); c.drawString(28, y+358, refs[str(n)][0] + " (Google Maps)")
        g.imagen(c, vis[1], 420, y, PW-448, 352, [], 6, vis[0])
    g.rgb(c,(110,112,118)); c.setFont("T",7); c.drawString(28, 12, "Imágenes satelitales: Google Maps y sus proveedores.")
    c.showPage()
    c.save(); print(ruta, f"{os.path.getsize(ruta)/1048576:.1f} MiB")
