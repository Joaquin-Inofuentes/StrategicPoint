"""Genera el arte del menu (fondo, marcos, iconos, miniaturas) en Assets/_Project/Resources/UI/Estilo.
Uso, desde la raiz del repo: python3 Tools/Arte/estilo_menu.py   (antes: SP.EditorTools.RenderDeFondo.Correr)."""
import math, os, random
from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter, ImageFont

OUT = "Assets/_Project/Resources/UI/Estilo"
os.makedirs(OUT, exist_ok=True)
AMBAR, NARANJA, VERDE, ROJO = (255, 176, 0), (230, 126, 0), (52, 199, 89), (229, 57, 53)
FONDO, PANEL, ELEVADO, BORDE = (11, 15, 22), (18, 24, 32), (28, 35, 45), (58, 71, 86)
S = 4  # se dibuja grande y se reduce (bordes suaves)


def degradado(tam, paradas):
    w, h = tam
    col = Image.new("RGBA", (1, h))
    for y in range(h):
        t = y / max(1, h - 1)
        for (a, ca), (b, cb) in zip(paradas, paradas[1:]):
            if a <= t <= b:
                k = (t - a) / max(1e-6, b - a)
                col.putpixel((0, y), tuple(int(ca[i] + (cb[i] - ca[i]) * k) for i in range(3)) + (255,))
                break
    return col.resize((w, h))


def ochava(w, h, c):
    return [(c, 0), (w - 1 - c, 0), (w - 1, c), (w - 1, h - 1 - c), (w - 1 - c, h - 1), (c, h - 1), (0, h - 1 - c), (0, c)]


def marco(nombre, relleno, borde, grosor=2.5, corte=12, brillo=None, tam=(96, 96), margen=14, esquinas=None):
    """Placa de esquinas cortadas para estirar en nueve partes; 'margen' deja sitio al resplandor."""
    W, H = (tam[0] + margen * 2) * S, (tam[1] + margen * 2) * S
    w, h, c, m = tam[0] * S, tam[1] * S, corte * S, margen * S
    forma = Image.new("L", (w, h), 0)
    ImageDraw.Draw(forma).polygon(ochava(w, h, c), fill=255)
    img = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    if brillo:
        halo = Image.new("L", (W, H), 0)
        halo.paste(forma, (m, m))
        halo = halo.filter(ImageFilter.GaussianBlur(margen * S * 0.42))
        luz = Image.new("RGBA", (W, H), brillo + (0,))
        luz.putalpha(halo.point(lambda v: min(255, int(v * 1.25))))
        img.alpha_composite(luz)
    cuerpo = degradado((w, h), relleno)
    d = ImageDraw.Draw(cuerpo)
    pts = ochava(w, h, c)
    d.line(pts + [pts[0]], fill=borde + (255,), width=int(grosor * S * 2), joint="curve")
    if esquinas:
        g, L = int(grosor * S * 3), 22 * S
        d.line([(0, h - c - L), (0, h - c), (c, h - 1), (c + L, h - 1)], fill=esquinas + (255,), width=g)
        d.line([(w - c - L, 0), (w - c, 0), (w - 1, c), (w - 1, c + L)], fill=esquinas + (255,), width=g)
    cuerpo.putalpha(ImageChops.multiply(cuerpo.getchannel("A"), forma))
    img.alpha_composite(cuerpo, (m, m))
    img.resize((W // S, H // S), Image.LANCZOS).save(f"{OUT}/{nombre}.png")


def marcos():
    marco("btn_primario", [(0, (255, 190, 30)), (0.55, (232, 132, 0)), (1, (150, 68, 0))], (255, 222, 120), brillo=(255, 140, 0))
    marco("btn_secundario", [(0, (44, 53, 66)), (1, (17, 22, 30))], (112, 126, 146), grosor=1.8)
    marco("btn_si", [(0, (46, 120, 40)), (1, (10, 44, 18))], (130, 235, 90), brillo=(70, 210, 60))
    marco("btn_no", [(0, (122, 32, 30)), (1, (40, 10, 14))], (235, 80, 66), brillo=(190, 40, 30))
    marco("panel", [(0, (22, 29, 40)), (1, (9, 13, 19))], BORDE, grosor=1.8, esquinas=NARANJA)
    marco("banner", [(0, (30, 26, 24)), (1, (12, 12, 16))], (214, 130, 20), grosor=1.8, corte=18)
    # marcos de tarjeta: centro transparente (van encima de la ilustracion)
    for nombre, color, brillo, g in (("marco_tarjeta", (150, 162, 180), None, 2.0), ("marco_elegido", AMBAR, AMBAR, 3.2)):
        m, t = 14 * S, 96 * S
        W = t + 2 * m
        img = Image.new("RGBA", (W, W), (0, 0, 0, 0))
        pts = [(x + m, y + m) for x, y in ochava(t, t, 10 * S)]
        if brillo:
            halo = Image.new("L", (W, W), 0)
            ImageDraw.Draw(halo).line(pts + [pts[0]], fill=255, width=9 * S, joint="curve")
            luz = Image.new("RGBA", (W, W), brillo + (0,))
            luz.putalpha(halo.filter(ImageFilter.GaussianBlur(5 * S)).point(lambda v: min(255, int(v * 1.6))))
            img.alpha_composite(luz)
        ImageDraw.Draw(img).line(pts + [pts[0]], fill=color + (255,), width=int(g * S), joint="curve")
        img.resize((W // S, W // S), Image.LANCZOS).save(f"{OUT}/{nombre}.png")
    # etiqueta NUEVO y franjas decorativas
    e = Image.new("RGBA", (96 * S, 40 * S), (0, 0, 0, 0))
    ImageDraw.Draw(e).polygon([(8 * S, 0), (96 * S, 0), (88 * S, 40 * S), (0, 40 * S)], fill=(255, 196, 10, 255))
    e.resize((96, 40), Image.LANCZOS).save(f"{OUT}/etiqueta.png")
    f = Image.new("RGBA", (120 * S, 20 * S), (0, 0, 0, 0))
    for i in range(5):
        x = i * 24 * S
        ImageDraw.Draw(f).polygon([(x + 10 * S, 0), (x + 22 * S, 0), (x + 12 * S, 20 * S), (x, 20 * S)], fill=NARANJA + (255,))
    f.resize((120, 20), Image.LANCZOS).save(f"{OUT}/franjas.png")


# ---------------------------------------------------------------- iconos blancos 128x128
def icono(nombre, pintar):
    img = Image.new("RGBA", (512, 512), (0, 0, 0, 0))
    pintar(ImageDraw.Draw(img))
    img.resize((128, 128), Image.LANCZOS).save(f"{OUT}/ico_{nombre}.png")


B, N = (255, 255, 255, 255), (0, 0, 0, 0)


def persona(d, cx, cy, k):
    d.ellipse([cx - 42 * k, cy - 120 * k, cx + 42 * k, cy - 36 * k], fill=B)
    d.pieslice([cx - 80 * k, cy - 22 * k, cx + 80 * k, cy + 190 * k], 180, 360, fill=B)


def bandera(d, x, y, k):
    d.rectangle([x, y, x + 22 * k, y + 330 * k], fill=B)
    d.polygon([(x + 22 * k, y), (x + 260 * k, y + 70 * k), (x + 22 * k, y + 160 * k)], fill=B)


def engranaje(d):
    for i in range(8):
        a = math.radians(i * 45)
        d.line([(256, 256), (256 + 205 * math.cos(a), 256 + 205 * math.sin(a))], fill=B, width=78)
    d.ellipse([106, 106, 406, 406], fill=B)
    d.ellipse([190, 190, 322, 322], fill=N)


def iconos():
    icono("jugar", lambda d: d.polygon([(130, 70), (440, 256), (130, 442)], fill=B))
    icono("engranaje", engranaje)
    def credencial(d):
        d.rounded_rectangle([50, 110, 462, 402], 36, outline=B, width=34)
        persona(d, 165, 265, 0.75)
        for y in (200, 256, 312):
            d.rectangle([272, y - 14, 408, y + 14], fill=B)
    icono("creditos", credencial)
    icono("atras", lambda d: d.line([(330, 90), (170, 256), (330, 422)], fill=B, width=66, joint="curve"))
    def diana(d):
        d.ellipse([86, 86, 426, 426], outline=B, width=34)
        d.ellipse([216, 216, 296, 296], fill=B)
        for r in ([236, 30, 276, 150], [236, 362, 276, 482], [30, 236, 150, 276], [362, 236, 482, 276]):
            d.rectangle(r, fill=B)
    icono("tutorial", diana)
    icono("campana", lambda d: (d.polygon([(30, 420), (200, 130), (370, 420)], fill=B), d.polygon([(250, 420), (360, 220), (480, 420)], fill=B)))
    def libreta(d):
        d.rounded_rectangle([120, 60, 400, 452], 30, fill=B)
        for y in (150, 220, 290, 360):
            d.rectangle([170, y, 350, y + 24], fill=N)
    icono("libreta", libreta)
    def biologico(d):
        for i in range(3):
            a = math.radians(-90 + i * 120)
            x, y = 256 + 100 * math.cos(a), 270 + 100 * math.sin(a)
            d.ellipse([x - 105, y - 105, x + 105, y + 105], outline=B, width=40)
        d.ellipse([216, 230, 296, 310], fill=N)
        d.ellipse([232, 246, 280, 294], fill=B)
    icono("zombis", biologico)
    def torre(d):
        d.polygon([(150, 150), (256, 40), (362, 150)], fill=B)
        d.rectangle([160, 165, 352, 250], fill=B)
        for a, b in (((190, 250), (140, 470)), ((322, 250), (372, 470)), ((178, 300), (355, 400)), ((334, 300), (157, 400))):
            d.line([a, b], fill=B, width=26)
    icono("olas", torre)
    icono("cooperativo", lambda d: (persona(d, 110, 290, 0.8), persona(d, 402, 290, 0.8), persona(d, 256, 300, 1.15)))
    icono("bandera", lambda d: bandera(d, 120, 80, 1.1))
    def puestos(d):
        fuente = ImageFont.truetype("Assets/_Project/Resources/UI/Fuentes/Exo2-ExtraBoldItalic.ttf", 140)
        for x, y, c in ((95, 300, "A"), (256, 210, "B"), (417, 300, "C")):
            d.ellipse([x - 90, y - 90, x + 90, y + 90], fill=B)
            d.text((x - 4, y), c, font=fuente, fill=N, anchor="mm")
    icono("puestos", puestos)
    def moba(d):
        d.line([(150, 460), (230, 50)], fill=B, width=34)
        d.line([(362, 460), (282, 50)], fill=B, width=34)
        for i, y in enumerate((110, 200, 300, 410)):
            d.line([(150 - i * 14, y), (362 + i * 14, y)], fill=B, width=28)
    icono("moba", moba)
    def mapa(d):
        d.polygon([(40, 130), (180, 80), (332, 140), (472, 90), (472, 382), (332, 432), (180, 372), (40, 422)], outline=B, width=30)
        d.line([(180, 80), (180, 372)], fill=B, width=24)
        d.line([(332, 140), (332, 432)], fill=B, width=24)
    icono("rts", mapa)
    def tanque(d):
        d.rounded_rectangle([50, 300, 462, 420], 60, fill=B)
        d.rectangle([110, 240, 400, 300], fill=B)
        d.rounded_rectangle([180, 160, 340, 250], 30, fill=B)
        d.rectangle([330, 186, 490, 216], fill=B)
        for x in range(110, 450, 70):
            d.ellipse([x - 24, 336, x + 24, 384], fill=N)
    icono("vehiculos", tanque)
    def tornado(d):
        for i, (x0, x1) in enumerate(((60, 452), (110, 420), (150, 370), (195, 340), (225, 300), (250, 285))):
            d.rounded_rectangle([x0, 70 + i * 68, x1, 112 + i * 68], 20, fill=B)
    icono("catastrofes", tornado)
    def libro(d):
        d.polygon([(40, 110), (246, 140), (246, 430), (40, 392)], fill=B)
        d.polygon([(472, 110), (266, 140), (266, 430), (472, 392)], fill=B)
    icono("historia", libro)
    icono("bestiario", lambda d: (d.ellipse([60, 60, 340, 340], outline=B, width=50), d.line([(300, 300), (450, 450)], fill=B, width=66)))
    def fotos(d):
        d.rounded_rectangle([130, 70, 470, 330], 24, outline=B, width=26)
        d.rounded_rectangle([42, 160, 382, 440], 24, fill=B)
        d.polygon([(70, 410), (170, 280), (240, 370), (285, 320), (355, 410)], fill=N)
        d.ellipse([270, 205, 320, 255], fill=N)
    icono("galerias", fotos)


def emblema():
    img = Image.new("RGBA", (512, 320), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    pts = []
    for i in range(10):
        r = 92 if i % 2 == 0 else 38
        a = math.radians(-90 + i * 36)
        pts.append((256 + r * math.cos(a), 108 + r * math.sin(a)))
    d.polygon(pts, fill=(236, 240, 246, 255))
    for y, c in ((150, AMBAR), (206, NARANJA)):
        d.polygon([(96, y), (256, y + 74), (416, y), (396, y + 40), (256, y + 112), (116, y + 40)], fill=c + (255,))
    img.resize((256, 160), Image.LANCZOS).save(f"{OUT}/emblema.png")


# ---------------------------------------------------------------- fondo y miniaturas
def fondo():
    random.seed(11)
    w, h = 1920, 1080
    cielo = degradado((w, h), [(0, (10, 16, 32)), (0.28, (38, 40, 68)), (0.47, (128, 66, 62)), (0.6, (236, 126, 48)), (0.68, (255, 186, 92)), (1, (60, 32, 28))])
    nubes = Image.new("L", (w // 8, h // 8), 0)
    d = ImageDraw.Draw(nubes)
    for _ in range(90):
        x, y, rw = random.randrange(-20, 250), random.randrange(10, 78), random.randrange(18, 70)
        d.ellipse([x, y, x + rw, y + rw // 5], fill=random.randrange(40, 130))
    nubes = nubes.filter(ImageFilter.GaussianBlur(4)).resize((w, h), Image.BICUBIC)
    cielo = Image.composite(Image.new("RGBA", (w, h), (62, 36, 52, 255)), cielo, nubes)
    sol = Image.new("L", (w, h), 0)
    ImageDraw.Draw(sol).ellipse([1020, 560, 1380, 800], fill=255)
    cielo = Image.composite(Image.new("RGBA", (w, h), (255, 214, 130, 255)), cielo, sol.filter(ImageFilter.GaussianBlur(90)))
    bruma = Image.new("L", (w, h), 0)   # claridad detras de la escuadra, para que se recorte
    ImageDraw.Draw(bruma).ellipse([1180, 700, 1900, 990], fill=150)
    cielo = Image.composite(Image.new("RGBA", (w, h), (214, 120, 70, 255)), cielo, bruma.filter(ImageFilter.GaussianBlur(70)))
    escena = Image.open("Logs/fondo_menu.png").convert("RGBA").resize((w, h))
    cielo.alpha_composite(escena)
    d = ImageDraw.Draw(cielo)
    # estandarte rojo de la torre (a contraluz casi no se veia)
    d.polygon([(137, 350), (262, 350), (262, 625), (200, 590), (137, 625)], fill=(128, 26, 20, 255))
    d.polygon([(137, 350), (262, 350), (262, 368), (137, 368)], fill=(70, 34, 24, 255))
    d.polygon([(200 + (38 if i % 2 == 0 else 15) * math.cos(math.radians(-90 + i * 36)), 450 + (38 if i % 2 == 0 else 15) * math.sin(math.radians(-90 + i * 36))) for i in range(10)], fill=(226, 190, 150, 255))
    for _ in range(240):   # brasas
        x, y, r = random.randrange(w), random.randrange(520, h), random.choice((1, 1, 2, 2, 3))
        d.ellipse([x, y, x + r, y + r], fill=(255, random.randrange(130, 200), 60, 255))
    vin = Image.new("L", (w, h), 0)
    ImageDraw.Draw(vin).ellipse([-300, -200, w + 300, h + 420], fill=255)
    vin = vin.filter(ImageFilter.GaussianBlur(220))
    final = Image.composite(cielo, Image.new("RGBA", (w, h), (4, 6, 12, 255)), vin).convert("RGB")
    final.save(f"{OUT}/fondo.jpg", quality=90)
    ImageEnhance.Brightness(final.filter(ImageFilter.GaussianBlur(6))).enhance(0.45).save(f"{OUT}/fondo_suave.jpg", quality=88)


def miniaturas():
    """Ilustracion de cada modo: recorte de una captura real del juego, con color de atardecer (o del tono del modo)."""
    cap = "Marketing/capturas_sin_titulo/captura_%s.png"
    #        modo: captura, centro x, centro y, zoom, tono
    modos = {
        "tutorial": ("8_artillero", .45, .40, 1.3, (80, 110, 150)), "campana": ("8_artillero", .35, .30, 1.7, (90, 130, 190)),
        "libreta": ("3_zombis", .25, .45, 1.6, (190, 140, 70)), "zombis": ("3_zombis", .62, .45, 1.5, (170, 40, 30)),
        "olas": ("4_horda", .60, .45, 1.5, (220, 110, 40)), "cooperativo": ("1_campana", .30, .55, 1.6, (90, 100, 130)),
        "bandera": ("7_bandera", .63, .70, 1.8, (70, 100, 170)), "puestos": ("7_bandera", .40, .55, 1.3, (120, 90, 140)),
        "moba": ("6_moba", .60, .45, 1.6, (200, 130, 60)), "rts": ("5_rts", .40, .55, 1.3, (60, 140, 80)),
        "vehiculos": ("8_artillero", .72, .72, 1.9, (210, 120, 40)), "catastrofes": ("2_puente", .55, .25, 1.7, (70, 90, 130)),
        "historia": ("3_zombis", .80, .35, 2.0, (150, 110, 60)), "bestiario": ("2_puente", .75, .55, 2.0, (110, 80, 130)),
        "galerias": ("4_horda", .40, .55, 1.3, (180, 130, 60)),
    }
    for modo, (c, cx, cy, z, tono) in modos.items():
        img = Image.open(cap % c).convert("RGB")
        W, H = img.size
        rw = W / z
        rh = rw / 1.4
        if rh > H:
            rh, rw = H, H * 1.4
        x, y = min(max(cx * W - rw / 2, 0), W - rw), min(max(cy * H - rh / 2, 0), H - rh)
        img = img.crop((int(x), int(y), int(x + rw), int(y + rh))).resize((420, 300), Image.LANCZOS)
        img = ImageEnhance.Contrast(img).enhance(1.15)
        img = Image.blend(img, ImageChops.overlay(img, Image.new("RGB", img.size, tono)), 0.55)
        img = ImageEnhance.Brightness(img).enhance(1.12).convert("RGBA")
        sombra = degradado((420, 300), [(0, (0, 0, 0)), (1, (0, 0, 0))])
        alfa = Image.new("L", (1, 300))
        for yy in range(300):
            alfa.putpixel((0, yy), int(235 * max(0, yy / 299 - 0.45) / 0.55))
        sombra.putalpha(alfa.resize((420, 300)))
        img.alpha_composite(sombra)
        img.convert("RGB").save(f"{OUT}/modo_{modo}.jpg", quality=88)


if __name__ == "__main__":
    marcos(); iconos(); emblema(); miniaturas(); fondo()
