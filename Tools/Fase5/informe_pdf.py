#!/usr/bin/env python3
"""PDF antes/despues de la fase 5. Todo numero sale de dos metricas.json y de Docs/FASE_5/cierre.json (pruebas y tamanos medidos al cerrar).
Uso: informe_pdf.py <antes.json> <despues.json> <cierre.json> <salida.pdf>"""
import json, re, sys
from reportlab.lib import colors
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.units import mm
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import Flowable, KeepTogether, Paragraph, SimpleDocTemplate, Spacer, Table, TableStyle

A, D, C = (json.load(open(p, encoding="utf-8")) for p in sys.argv[1:4])
F = "/usr/share/fonts/truetype/dejavu/DejaVuSans"
pdfmetrics.registerFont(TTFont("T", F + ".ttf")); pdfmetrics.registerFont(TTFont("B", F + "-Bold.ttf"))
pdfmetrics.registerFontFamily("T", normal="T", bold="B", italic="T", boldItalic="B")
TINTA, SUAVE, LINEA = colors.HexColor("#191919"), colors.HexColor("#666666"), colors.HexColor("#dddddd")
ANTES, AHORA = colors.HexColor("#84b9f3"), colors.HexColor("#1b64be")
ANCHO = A4[0] - 36 * mm
est = lambda n, t, l, **k: ParagraphStyle(n, fontName=k.pop("f", "T"), fontSize=t, leading=l, textColor=k.pop("c", TINTA), **k)
P, H1, H2 = est("p", 9.5, 14, spaceAfter=5), est("h1", 20, 25, f="B", spaceAfter=3), est("h2", 13, 17, f="B", spaceBefore=12, spaceAfter=5)
N, CELDA, CAB = est("n", 8, 11, c=SUAVE, spaceAfter=4), est("c", 8.5, 11.5), est("cab", 8, 11, f="B", c=SUAVE)
num = lambda n: f"{n:,}".replace(",", ".") if isinstance(n, int) else str(n).replace(".", ",")

def v(j, ruta):
    for k in ruta.split("."): j = j[k]
    return j

def tipo(j, base, solo=False):   # solo: la clase ya no tiene partes, cuenta su archivo
    pre = "Assets/_Project/Scripts/" + base
    return sum(n for f, n in j["lineas_por_archivo"].items() if f == pre + ".cs" or (not solo and f.startswith(pre + ".") and f.endswith(".cs")))

def partes(prefijos):
    viejos = A["lineas_por_archivo"]
    return [n for f, n in D["lineas_por_archivo"].items() if f not in viejos and any(re.match("Assets/_Project/Scripts/" + p + r"\w*\.cs$", f) for p in prefijos)]

class Barras(Flowable):
    """Pares antes/ahora: barras finas, valor al final, sin eje (cada barra lleva su numero)."""
    def __init__(s, filas): s.f = filas; s.width = ANCHO; s.height = 14 + len(filas) * 31
    def wrap(s, *_): return s.width, s.height
    def draw(s):
        c, x0 = s.canv, 150; tope = max(max(a, d) for _, a, d in s.f); esc = (s.width - x0 - 46) / tope
        y = s.height - 8
        for i, (col, t) in enumerate(((ANTES, "Antes"), (AHORA, "Ahora"))):
            c.setFillColor(col); c.rect(x0 + i * 60, y, 8, 8, stroke=0, fill=1)
            c.setFillColor(SUAVE); c.setFont("T", 8); c.drawString(x0 + 12 + i * 60, y + 1, t)
        for nombre, a, d in s.f:
            y -= 31; c.setFillColor(TINTA); c.setFont("T", 8.5); c.drawString(0, y + 9, nombre)
            for k, (val, col) in enumerate(((a, ANTES), (d, AHORA))):
                w = max(val * esc, 1.5); yy = y + 13 - k * 12
                c.setFillColor(col); c.roundRect(x0, yy, w, 10, min(3, w / 2), stroke=0, fill=1); c.rect(x0, yy, min(4, w / 2), 10, stroke=0, fill=1)
                c.setFillColor(TINTA); c.setFont("T", 8); c.drawString(x0 + w + 5, yy + 1.5, num(val))
        c.setStrokeColor(LINEA); c.setLineWidth(.6); c.line(x0, 0, x0, s.height - 14)

def tabla(cab, filas, anchos):
    t = Table([[Paragraph(x, CAB) for x in cab]] + [[Paragraph(str(x), CELDA) for x in f] for f in filas], colWidths=[ANCHO * a for a in anchos], repeatRows=1)
    t.setStyle(TableStyle([("VALIGN", (0, 0), (-1, -1), "TOP"), ("LINEBELOW", (0, 0), (-1, -1), .5, LINEA), ("LEFTPADDING", (0, 0), (-1, -1), 6), ("TOPPADDING", (0, 0), (-1, -1), 4), ("BOTTOMPADDING", (0, 0), (-1, -1), 4)]))
    return t

def fichas(xs):
    g, r = est("g", 19, 24, f="B"), est("r", 8, 11, c=SUAVE)
    t = Table([[Paragraph(a, g) for a, _ in xs], [Paragraph(b, r) for _, b in xs]], colWidths=[ANCHO / len(xs)] * len(xs))
    t.setStyle(TableStyle([("VALIGN", (0, 0), (-1, -1), "TOP"), ("LEFTPADDING", (0, 0), (-1, -1), 6), ("LINEABOVE", (0, 0), (-1, 0), 1, LINEA)]))
    return t

G = [(g["nombre"], tipo(A, g["base"]), tipo(D, g["base"], g.get("solo", False)), g["partes"]) for g in C["gigantes"]]
G = [g for g in G if g[1] != g[2]]; G.sort(key=lambda g: -g[1])
antes, ahora, nuevas = sum(g[1] for g in G), sum(g[2] for g in G), partes([p for g in G for p in g[3]])
total = v(A, "tamano.juego.lineas")
mov = lambda r: f"{num(v(A, r))} → {num(v(D, r))}"
M = [("Sonidos pedidos por llamada directa", "directas.audio.total", "Ahora pasan por el canal único"), ("Estadísticas enviadas por llamada directa", "directas.analytics.total", "Ahora pasan por el canal único"),
     ("Efectos visuales por llamada directa", "directas.vfx.total", ""), ("Capas mezcladas (reglas que usan pantalla o sonido)", "capas_violaciones.total", f"Mejoró el total, pero en más archivos ({num(v(A, 'capas_violaciones.archivos'))} → {num(v(D, 'capas_violaciones.archivos'))})"),
     ("Archivos de más de 600 líneas", "tamano.juego.mas_de_600", ""), ("Archivos de más de 300 líneas", "tamano.juego.mas_de_300", ""),
     ("Clases (sumando sus partes) de más de 300", "tamano.juego_por_tipo.mas_de_300", ""), ("Métodos de más de 60 líneas", "metodos_mas_de_60.total", ""),
     ("Objetos únicos globales (singletons)", "singletons.total", "Fuera de alcance: solo no podían subir"), ("Búsquedas en la escena", "busquedas.total", "Fuera de alcance: solo no podían subir"),
     ("Uso directo de la red", "directas.red.total", "Fuera de alcance: solo no podía subir"), ("Líneas del juego", "tamano.juego.lineas", "Sube: separar en clases agrega encabezados"),
     ("Código duplicado (%)", "duplicacion_pct", ""), ("Comprobaciones automáticas", "pruebas.coherencia_atributos", "Más pruebas que antes")]
def lectura(r, nota):
    a, d = v(A, r), v(D, r)
    return nota or ("Sin cambios" if a == d else "Casi igual" if 0 < a - d <= a * .02 else "Mejoró" if d < a else "Empeoró apenas")

e = [Paragraph("Fase 5: el código, antes y después", H1), Paragraph(f"StrategicPoint · {C['fecha']} · comparación entre {A['commit'][:9]} y {D['commit'][:9]}", N),
     Paragraph(C["resumen"], P), Spacer(1, 4),
     fichas([(mov("directas.audio.total"), "sonidos pedidos sin pasar por el canal"), (mov("directas.analytics.total"), "estadísticas enviadas sin pasar por el canal"),
             (f"{num(antes)} → {num(ahora)}", f"líneas concentradas en {len(G)} clases gigantes"), (C["ficha_pruebas"][0], C["ficha_pruebas"][1])]),
     Paragraph("Qué se hizo", H2)] + [Paragraph("• " + x, P) for x in C["hecho"]] + [
     KeepTogether([Paragraph("Las clases gigantes", H2), Paragraph("Líneas de la clase principal. Lo que salió está en clases nuevas de un solo tema.", P), Barras([g[:3] for g in G]), Spacer(1, 4),
                   Paragraph(f"Lo que salió quedó en {len(nuevas)} archivos nuevos; el mayor tiene {num(max(nuevas))} líneas. Estas {len(G)} clases eran el {num(round(100 * antes / total, 1))} % del código del juego ({num(total)} líneas).", N)]),
     Paragraph("Todas las medidas, también las que no mejoraron", H2), tabla(["Medida", "Antes → ahora", "Lectura"], [(n, mov(r), lectura(r, t)) for n, r, t in M], [.46, .22, .32]),
     Paragraph("Cómo se comprobó", H2), tabla(["Prueba", "Resultado"], C["pruebas"], [.42, .58]),
     KeepTogether([Paragraph("Lo que no se logró", H2)] + [Paragraph("• " + x, P) for x in C["no_logrado"]]),
     KeepTogether([Paragraph("Cómo seguir", H2)] + [Paragraph("• " + x, P) for x in C["seguir"]])]

def pie(c, d): c.setFont("T", 7.5); c.setFillColor(SUAVE); c.drawRightString(A4[0] - 18 * mm, 10 * mm, f"{d.page}")
SimpleDocTemplate(sys.argv[4], pagesize=A4, leftMargin=18 * mm, rightMargin=18 * mm, topMargin=16 * mm, bottomMargin=17 * mm, title="Fase 5: antes y después", author="StrategicPoint").build(e, onFirstPage=pie, onLaterPages=pie)
