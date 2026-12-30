#!/usr/bin/env python3
"""Arma el kit de marketing de StrategicPoint a partir de grabaciones reales del juego.

Uso:  kit.py <carpeta_raw_con_mp4> <carpeta_fuentes> <carpeta_salida> <picks.json> [imagenes|videos]
picks.json elige los momentos: {"nombre": ["archivo.mp4", segundo, cx, cy, zoom]}
(cx, cy entre 0 y 1: centro del recorte; zoom >= 1).
"""
import json, os, subprocess, sys, shutil
from functools import lru_cache
from PIL import Image, ImageDraw, ImageEnhance, ImageFilter, ImageFont

RAW, FUENTES, OUT, PICKS = sys.argv[1:5]
QUE = sys.argv[5] if len(sys.argv) > 5 else "imagenes"
PICKS = json.load(open(PICKS, encoding="utf-8"))

JUEGO, URL, AUTOR = ("STRATEGIC", "POINT"), "mmojoaco.itch.io/strategicpoint", "Joaquin Inofuentes"
GANCHO, LEMA, CTA = "TÁCTICA · ZOMBIS · GRATIS", "MANDA · DISPARA · RESISTE", "JUEGA GRATIS"
ORO, FONDO, FONDO2, TEXTO, BLANCO, NEGRO = (255, 194, 30), (11, 16, 32), (20, 26, 45), (232, 236, 245), (255, 255, 255), (0, 0, 0)


def ruta(*p):
    r = os.path.join(OUT, *p)
    os.makedirs(os.path.dirname(r), exist_ok=True)
    return r


@lru_cache(None)
def fuente(tam, cual="titulo800"):
    return ImageFont.truetype(os.path.join(FUENTES, cual + ".ttf"), int(tam))


@lru_cache(None)
def cuadro(archivo, seg):
    tmp = os.path.join(OUT, ".cuadro.png")
    os.makedirs(OUT, exist_ok=True)
    subprocess.run(["ffmpeg", "-nostdin", "-v", "error", "-y", "-ss", str(seg), "-i", os.path.join(RAW, archivo), "-frames:v", "1", tmp], check=True)
    im = Image.open(tmp).convert("RGB")
    im.load()
    os.remove(tmp)
    return im


def recorte(im, w, h, cx=0.5, cy=0.5, zoom=1.0):
    """Recorta a la proporcion w:h alrededor de (cx, cy) y escala."""
    rw, rh = im.width / zoom, im.height / zoom
    if rw / rh > w / h:
        rw = rh * w / h
    else:
        rh = rw * h / w
    x = min(max(cx * im.width - rw / 2, 0), im.width - rw)
    y = min(max(cy * im.height - rh / 2, 0), im.height - rh)
    return im.resize((w, h), Image.LANCZOS, box=(x, y, x + rw, y + rh))


def pieza(nombre, w, h, zoom=None, cx=None, cy=None):
    a, seg, px, py, pz = PICKS[nombre]
    return recorte(cuadro(a, seg), w, h, px if cx is None else cx, py if cy is None else cy, pz if zoom is None else zoom)


def realce(im, color=1.3, contraste=1.15, brillo=1.08):
    im = ImageEnhance.Color(im).enhance(color)
    im = ImageEnhance.Contrast(im).enhance(contraste)
    return ImageEnhance.Brightness(im).enhance(brillo)


def vineta(im, fuerza=0.75):
    m = Image.new("L", (64, 64), 0)
    ImageDraw.Draw(m).ellipse((-10, -10, 74, 74), fill=255)
    m = m.filter(ImageFilter.GaussianBlur(10)).resize(im.size, Image.BILINEAR)
    oscuro = ImageEnhance.Brightness(im).enhance(1 - fuerza)
    return Image.composite(im, oscuro, m)


def sombra_abajo(im, desde=0.45, fuerza=0.85):
    g = Image.new("L", (1, 256), 0)
    for y in range(256):
        g.putpixel((0, y), int(255 * fuerza * max(0, (y / 255 - desde) / (1 - desde))))
    return Image.composite(Image.new("RGB", im.size, FONDO), im, g.resize(im.size))


def ancho_de(texto, f, borde=0):
    b = f.getbbox(texto, stroke_width=borde)
    return b[2] - b[0]


def ajustar(texto, max_w, tam, cual="titulo800", borde=0.08):
    while tam > 8 and ancho_de(texto, fuente(tam, cual), int(tam * borde)) > max_w:
        tam -= 2
    return tam


def texto(im, xy, t, tam, color=BLANCO, borde=0.08, cual="titulo800", ancla="mm"):
    d = ImageDraw.Draw(im)
    f = fuente(tam, cual)
    b = max(1, int(tam * borde))
    d.text((xy[0] + b, xy[1] + b), t, font=f, fill=NEGRO, anchor=ancla, stroke_width=b, stroke_fill=NEGRO)
    d.text(xy, t, font=f, fill=color, anchor=ancla, stroke_width=b, stroke_fill=NEGRO)


def titulo_juego(im, cx, cy, tam, una_linea=True):
    """Primera palabra blanca, segunda dorada, borde negro."""
    b = max(1, int(tam * 0.09))
    if not una_linea:
        texto(im, (cx, cy - tam * 0.55), JUEGO[0], tam, BLANCO, 0.09)
        texto(im, (cx, cy + tam * 0.55), JUEGO[1], tam, ORO, 0.09)
        return
    f = fuente(tam)
    a, s, c = ancho_de(JUEGO[0], f, b), tam * 0.35, ancho_de(JUEGO[1], f, b)
    x = cx - (a + s + c) / 2
    texto(im, (x, cy), JUEGO[0], tam, BLANCO, 0.09, ancla="lm")
    texto(im, (x + a + s, cy), JUEGO[1], tam, ORO, 0.09, ancla="lm")


def cinta(im, cx, cy, t, tam, fondo=ORO, color=FONDO):
    d = ImageDraw.Draw(im)
    f = fuente(tam, "exo700")
    w, h = ancho_de(t, f) + tam * 1.6, tam * 1.7
    k = h * 0.3
    d.polygon([(cx - w / 2 + k, cy - h / 2), (cx + w / 2 + k, cy - h / 2), (cx + w / 2 - k, cy + h / 2), (cx - w / 2 - k, cy + h / 2)], fill=fondo, outline=NEGRO)
    d.text((cx, cy), t, font=f, fill=color, anchor="mm")


def tres_franjas(w, h, zoom=1.0):
    """Composicion de tres escenas en franjas inclinadas: soldado, batalla y zombi."""
    base = Image.new("RGB", (w, h), FONDO)
    k = int(h * 0.12)
    tercio = w / 3
    for i, n in enumerate(("franja_soldado", "franja_batalla", "franja_zombi")):
        x0, x1 = i * tercio, (i + 1) * tercio
        ancho = int(tercio + k + 2)
        im = realce(pieza(n, ancho, h, zoom=PICKS[n][4] * zoom))
        capa = Image.new("RGB", (w, h))
        capa.paste(im, (int(x0 - k / 2), 0))
        m = Image.new("L", (w, h), 0)
        pts = [(x0 + (k / 2 if i else -k), 0), (x1 + (k / 2 if i < 2 else k), 0), (x1 - (k / 2 if i < 2 else -k), h), (x0 - (k / 2 if i else k), h)]
        ImageDraw.Draw(m).polygon(pts, fill=255)
        base.paste(capa, (0, 0), m)
        if i:
            ImageDraw.Draw(base).line([(x0 + k / 2, 0), (x0 - k / 2, h)], fill=ORO, width=max(3, w // 250))
    return base


def portada(w, h, sub, titulo_y=0.64, tam=None):
    im = sombra_abajo(vineta(tres_franjas(w, h), 0.45), 0.35, 0.92)
    tam = tam or ajustar(" ".join(JUEGO), w * 0.84, h * 0.2)
    titulo_juego(im, w / 2, h * titulo_y, tam)
    cinta(im, w / 2, h * titulo_y + tam * 1.05, sub, ajustar(sub, w * 0.82, tam * 0.36, "exo700"))
    return im


def guardar(im, *p, **kw):
    r = ruta(*p)
    if r.endswith(".jpg"):
        kw.setdefault("quality", 90)
    im.save(r, optimize=True, **kw)


EPICAS = [
    ("epica_1_zombis", "¡NO ENTRAN!", "AGUANTA CON TU ESCUADRA", (255, 170, 20)),
    ("epica_2_rts", "MANDA TU EJÉRCITO", "CONSTRUYE, RECLUTA Y ARRASA", (255, 90, 60)),
    ("epica_3_bandera", "¡ROBA LA BANDERA!", "Y VUELVE CON VIDA", (255, 194, 30)),
    ("epica_4_moba", "¡A LA CARGA!", "DERRIBA SU BASE", (190, 130, 255)),
    ("epica_5_campana", "RESCATA Y ESCAPA", "CAMPAÑA CON HISTORIA", (90, 200, 255)),
    ("epica_6_lancha", "A TODA MÁQUINA", "DISPARA DESDE LA LANCHA", (90, 230, 220)),
    ("epica_7_horda", "OLEADA TRAS OLEADA", "¿CUÁNTO AGUANTAS?", (150, 235, 90)),
    ("epica_8_dominio", "TOMA EL PUNTO", "50 TIPOS DE SOLDADO", (255, 140, 30)),
]
NORMALES = ["campana", "puente", "zombis", "horda", "rts", "moba", "bandera", "artillero"]


def imagenes():
    for n, titulo, bajada, color in EPICAS:
        im = sombra_abajo(vineta(realce(pieza(n, 1920, 1080), 1.4, 1.2, 1.12), 0.6), 0.55, 0.8)
        tam = ajustar(titulo, 1650, 150)
        texto(im, (960, 850), titulo, tam, color, 0.1)
        cinta(im, 960, 985, bajada, 48)
        titulo_juego(im, 1690, 60, 38)
        guardar(im, "capturas_con_titulo", n + ".jpg")
    for i, n in enumerate(NORMALES, 1):
        guardar(pieza("captura_" + n, 1280, 720), "capturas_sin_titulo", f"captura_{i}_{n}.png")

    guardar(portada(630, 500, "GRATIS · ZOMBIS"), "itch", "cover_630x500.png")
    guardar(portada(1200, 630, "TÁCTICA · ZOMBIS · JUEGA GRATIS"), "itch", "social_1200x630.png")
    guardar(portada(2520, 1080, "CAMPAÑA · ZOMBIS · ESTRATEGIA · GRATIS EN TU NAVEGADOR", 0.66), "itch", "wide_2520x1080.png")

    b = vineta(tres_franjas(960, 260), 0.55)
    titulo_juego(b, 480, 108, ajustar(" ".join(JUEGO), 800, 76))
    cinta(b, 480, 196, "CAMPAÑA · ZOMBIS · ESTRATEGIA · GRATIS", 24)
    guardar(b, "itch", "banner_960x260.png")

    logo = Image.new("RGBA", (960, 304), (0, 0, 0, 0))
    titulo_juego(logo, 480, 152, ajustar(JUEGO[0], 900, 130), una_linea=False)
    guardar(logo, "itch", "logo_960x304.png")

    fav = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    ImageDraw.Draw(fav).rounded_rectangle((4, 4, 251, 251), 44, fill=FONDO, outline=ORO, width=10)
    texto(fav, (88, 128), "S", 130, BLANCO, 0.06)
    texto(fav, (170, 128), "P", 130, ORO, 0.06)
    guardar(fav, "itch", "favicon_256.png")

    bg = pieza("fondo", 1920, 1080)
    bg = ImageEnhance.Brightness(vineta(bg.filter(ImageFilter.GaussianBlur(2)), 0.85)).enhance(0.35)
    guardar(bg, "itch", "background_1920x1080.jpg", quality=82)
    guardar(ImageEnhance.Brightness(vineta(pieza("fondo_alt", 1920, 1080), 0.7)).enhance(0.55), "itch", "fondo_1920x1080.jpg", quality=85)
    e = ImageEnhance.Brightness(vineta(realce(pieza("embed", 1280, 760)), 0.6)).enhance(0.55)
    titulo_juego(e, 640, 170, 82)
    cinta(e, 640, 610, "¡ENTRA EN COMBATE!", 46)
    guardar(e, "itch", "embed_bg_1280x760.jpg")

    for w, h, nombre in ((2000, 3000, "poster_2000x3000.jpg"), (1440, 2160, "poster_itch_1440x2160.jpg")):
        k = w / 2000
        p = sombra_abajo(vineta(realce(pieza("poster", 2000, 3000)), 0.55), 0.55, 0.95)
        titulo_juego(p, 1000, 420, ajustar(JUEGO[0], 1840, 300), una_linea=False)
        cinta(p, 1000, 800, GANCHO, 70)
        franjas = tres_franjas(1760, 760)
        p.paste(franjas, (120, 1500))
        ImageDraw.Draw(p).rectangle((120, 1500, 1880, 2260), outline=ORO, width=10)
        texto(p, (1000, 2390), "CAMPAÑA · ZOMBIS · ESTRATEGIA", ajustar("CAMPAÑA · ZOMBIS · ESTRATEGIA", 1800, 110), BLANCO)
        texto(p, (1000, 2520), "50 TIPOS DE SOLDADO · +100 ENEMIGOS", ajustar("50 TIPOS DE SOLDADO · +100 ENEMIGOS", 1800, 80), ORO)
        cinta(p, 1000, 2700, CTA, 120)
        texto(p, (1000, 2850), URL, 64, BLANCO, 0.06, "exo700")
        texto(p, (1000, 2940), "PC · TECLADO Y MOUSE", 46, TEXTO, 0.06, "exo700")
        guardar(p.resize((w, h), Image.LANCZOS), "posters", nombre)

    m = sombra_abajo(vineta(realce(pieza("miniatura", 1280, 720), 1.4, 1.2, 1.12), 0.5), 0.5, 0.9)
    titulo_juego(m, 640, 560, ajustar(" ".join(JUEGO), 1180, 120))
    cinta(m, 640, 665, GANCHO, 40)
    guardar(m, "youtube", "miniatura_1280x720.jpg")


# ---------------------------------------------------------------- videos
FPS = 30
PLANOS = [  # (clip, segundos, titulo, bajada)
    ("v_gancho", 1.9, "JUEGO GRATIS", "EN TU NAVEGADOR"),
    ("v_marca", 1.9, "STRATEGIC POINT", LEMA),
    ("v_zombis", 1.8, "SOBREVIVE A LOS ZOMBIS", "con tu escuadra"),
    ("v_rts", 1.8, "MANDA TU EJÉRCITO", "construye y recluta"),
    ("v_lancha", 1.8, "DISPARA EN MOVIMIENTO", "lancha, moto y helicóptero"),
    ("v_bandera", 1.8, "CAPTURA LA BANDERA", ""),
    ("v_campana", 1.9, "CAMPAÑA CON HISTORIA", "cinco niveles"),
    ("v_moba", 1.8, "MOBA", "derriba la base"),
    ("v_horda", 1.8, "OLEADAS SIN FIN", "¿cuánto aguantas?"),
    ("v_dominio", 1.8, "50 TIPOS DE SOLDADO", "toma los puntos"),
    ("v_puente", 1.8, "TOMA EL PUENTE", "cada orden cuenta"),
]
CIERRE_SEG = 4.7
BEAT = 60 / 128


def cuadros_de(clip, dur, w, h, vertical):
    a, ini, cx, cy, z = PICKS[clip]
    tmp = os.path.join(OUT, ".plano")
    shutil.rmtree(tmp, ignore_errors=True)
    os.makedirs(tmp)
    subprocess.run(["ffmpeg", "-nostdin", "-v", "error", "-ss", str(ini), "-i", os.path.join(RAW, a), "-t", str(dur), "-r", str(FPS), "-qscale:v", "2", f"{tmp}/%04d.jpg"], check=True)
    n = int(round(dur * FPS))
    disponibles = sorted(os.listdir(tmp))
    assert disponibles, f"{clip}: {a} no tiene imagen en {ini}s"
    for i in range(n):
        im = Image.open(f"{tmp}/{disponibles[min(i, len(disponibles) - 1)]}").convert("RGB")
        t = i / FPS
        golpe = max(0, 1 - t / 0.18)  # golpe de corte
        zoom = z * (1.03 + 0.07 * i / n + 0.12 * golpe * golpe)
        yield i, t, recorte(im, w, h, cx, cy, zoom), golpe
    shutil.rmtree(tmp)


def trailer(w, h, salida, musica):
    vertical = h > w
    p = subprocess.Popen(["ffmpeg", "-nostdin", "-v", "error", "-y", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{w}x{h}", "-r", str(FPS), "-i", "-",
                          "-i", musica, "-c:v", "libx264", "-preset", "medium", "-b:v", "6M", "-pix_fmt", "yuv420p",
                          "-af", "loudnorm=I=-14:TP=-1.5:LRA=11,volume=1.8dB,alimiter=limit=0.76:level=false", "-c:a", "aac", "-b:a", "160k", "-ar", "48000", "-shortest", "-movflags", "+faststart", salida], stdin=subprocess.PIPE)
    lado = min(w, h)
    for clip, dur, titulo, bajada in PLANOS:
        for i, t, im, golpe in cuadros_de(clip, dur, w, h, vertical):
            im = sombra_abajo(realce(im, 1.25, 1.12, 1.08), 0.55, 0.75)
            if golpe > 0.5:
                im = Image.blend(im, Image.new("RGB", im.size, BLANCO), (golpe - 0.5) * 0.7)
            esc = 1 + 0.35 * golpe
            y = h * (0.72 if vertical else 0.78)
            if titulo == "STRATEGIC POINT":
                titulo_juego(im, w / 2, y, min(int(ajustar(titulo, w * 0.86, lado * 0.13) * esc), ajustar(titulo, w * 0.93, lado * 0.2)), una_linea=not vertical)
            else:
                tam = ajustar(titulo, w * 0.9, lado * (0.1 if vertical else 0.095))
                texto(im, (w / 2, y), titulo, ajustar(titulo, w * 0.96, int(tam * esc), borde=0.1), ORO if i % (FPS * 2) < FPS else BLANCO, 0.1)
            if bajada and t > 0.12:
                cinta(im, w / 2, y + lado * (0.14 if vertical and titulo == "STRATEGIC POINT" else 0.1), bajada, ajustar(bajada, w * 0.8, lado * 0.042, "exo700"))
            p.stdin.write(im.tobytes())
    a, ini, cx, cy, z = PICKS["v_cierre"]
    fondo = ImageEnhance.Brightness(recorte(cuadro(a, ini), w, h, cx, cy, z).filter(ImageFilter.GaussianBlur(14))).enhance(0.45)
    n = int(CIERRE_SEG * FPS)
    for i in range(n):
        im = fondo.copy()
        golpe = max(0, 1 - i / FPS / 0.25)
        titulo_juego(im, w / 2, h * 0.3, int(ajustar(" ".join(JUEGO), w * 0.86, lado * 0.16) * (1 + 0.3 * golpe)), una_linea=not vertical)
        pulso = 1 + 0.05 * max(0, 1 - ((i / FPS) % BEAT) / 0.15)
        cinta(im, w / 2, h * 0.52, CTA, int(lado * 0.075 * pulso))
        texto(im, (w / 2, h * 0.66), URL, ajustar(URL, w * 0.9, lado * 0.05, "exo700"), BLANCO, 0.08, "exo700")
        texto(im, (w / 2, h * 0.74), "PC · TECLADO Y MOUSE", int(lado * 0.036), TEXTO, 0.08, "exo700")
        texto(im, (w / 2, h * 0.88), "Creado por " + AUTOR, int(lado * 0.032), TEXTO, 0.08, "exo400")
        p.stdin.write(im.tobytes())
    p.stdin.close()
    assert p.wait() == 0


def musica(salida, dur):
    """Base propia a 128 BPM sintetizada aqui (sin material de terceros)."""
    import numpy as np, wave
    sr = 48000
    mix = np.zeros(int(dur * sr) + sr)
    rng = np.random.default_rng(7)

    def pon(t, s):
        i = int(t * sr)
        s = s[: max(0, len(mix) - i)]
        mix[i:i + len(s)] += s

    def env(d, k):
        x = np.arange(int(d * sr)) / sr
        return x, np.exp(-x * k)

    x, e = env(0.35, 11)
    bombo = 0.9 * np.sin(2 * np.pi * (45 * x + 110 / 30 * (1 - np.exp(-x * 30)))) * e
    x, e = env(0.2, 22)
    caja = 0.35 * rng.standard_normal(len(x)) * e
    x, e = env(0.05, 90)
    plato = 0.16 * np.diff(rng.standard_normal(len(x) + 1)) * e
    notas = [55.0, 55.0, 65.41, 49.0]  # la, la, do, sol
    b = 0
    while b * BEAT < dur:
        t = b * BEAT
        pon(t, bombo)
        if b % 2:
            pon(t, caja)
        for k in (0.5, 0.75):
            pon(t + k * BEAT, plato)
        f = notas[(b // 8) % 4]
        x, e = env(BEAT * 0.48, 4)
        sierra = sum(np.sin(2 * np.pi * f * h * x) / h for h in range(1, 9))
        pon(t + BEAT / 2, 0.22 * sierra * e)
        if b % 16 >= 8:
            x, e = env(BEAT * 0.22, 9)
            pon(t + BEAT * 0.25, 0.1 * np.sign(np.sin(2 * np.pi * f * [8, 9.51, 12, 9.51][b % 4] * x)) * e)
        b += 1
    mix = mix[: int(dur * sr)]
    mix[-sr:] *= np.linspace(1, 0, sr)
    mix = np.tanh(mix * 0.9)
    with wave.open(salida, "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(sr)
        w.writeframes((mix * 30000).astype("<i2").tobytes())


def videos():
    dur = sum(p[1] for p in PLANOS) + CIERRE_SEG
    wav = ruta("videos", ".musica.wav")
    musica(wav, dur)
    trailer(1920, 1080, ruta("videos", "StrategicPoint_trailer_1920x1080.mp4"), wav)
    trailer(1080, 1920, ruta("videos", "StrategicPoint_reel_1080x1920.mp4"), wav)
    os.remove(wav)
    gif()


def gif():
    w, h = 630, 500
    quieto = portada(w, h, "TÁCTICA · ZOMBIS · GRATIS")
    cuadros, duras = [quieto], [1400]
    for clip, cartel in (("v_zombis", "¡BOOM!"), ("v_rts", "¡AL ATAQUE!"), ("v_lancha", "¡FUEGO!"), ("v_horda", "¡RESISTE!"), ("v_bandera", None)):
        for i, t, im, golpe in cuadros_de(clip, 0.8, w, h, False):
            if i % 3:
                continue
            im = realce(im, 1.2, 1.1, 1.08)
            if cartel:
                texto(im, (w / 2, h * 0.8), cartel, int(64 * (1 + 0.4 * golpe)), ORO, 0.11)
            cuadros.append(im); duras.append(100)
    fin = ImageEnhance.Brightness(quieto.filter(ImageFilter.GaussianBlur(9))).enhance(0.5)
    titulo_juego(fin, w / 2, 170, ajustar(" ".join(JUEGO), 560, 70))
    cinta(fin, w / 2, 270, "¡JUEGA GRATIS!", 42)
    texto(fin, (w / 2, 360), "CAMPAÑA · ZOMBIS · ESTRATEGIA", 24, BLANCO, 0.1, "exo700")
    cuadros.append(fin); duras.append(1300)
    destino = ruta("itch", "cover_animado_630x500.gif")
    for colores, paso in ((128, 1), (96, 1), (64, 1), (64, 2), (48, 2), (32, 2)):
        sel = [0] + list(range(1, len(cuadros) - 1, paso)) + [len(cuadros) - 1]
        pal = [cuadros[i].quantize(colores, Image.MEDIANCUT, dither=Image.NONE) for i in sel]
        pal[0].save(destino, save_all=True, append_images=pal[1:], duration=[duras[i] * (paso if 0 < i < len(cuadros) - 1 else 1) for i in sel], loop=0, optimize=True)
        if os.path.getsize(destino) <= 3_000_000:
            break
    assert os.path.getsize(destino) <= 3_000_000, "el GIF pasa de 3 MB"


{"imagenes": imagenes, "videos": videos}[QUE]()
