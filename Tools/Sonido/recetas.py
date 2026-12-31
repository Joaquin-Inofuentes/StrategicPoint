# Recetas de TODOS los sonidos recreados (sub37). Una funcion por sonido; la variante 0 es la receta tal cual y las
# variantes 1..9 mueven tono, caidas, balance de capas, inclinacion espectral y saturacion con azar propio y fijo.
# Paleta de la casa (ver Docs/FASE_TOTAL/sub/sub37.md): interfaz y avisos = "equipo de radio" en re dorico;
# combate = golpe en tres capas (chasquido, estampido, cuerpo) con reflexiones tempranas de chapa y hormigon;
# zombis = voz por formantes rota por un subarmonico, grave y humeda.
import numpy as np
from dsp import *

R = {}
D, F, G, A, Cn, D2, F2, G2, A2, C2, D3 = ESCALA
MIb = 311.13   # segunda menor sobre re: el intervalo de peligro


def reg(clave, fam, seg, sr=32000, lazo=False, pico=None, drive=0.0, hi=0.0, lo=25.0, sello=True, piso=None, valida=None):
    def deco(fn):
        # piso: pico minimo. Los llamadores del juego ya traen su volumen ajustado a clips de pico alto; por eso el nivel entre
        # familias se acerca a su objetivo pero nunca baja de 0,56 (-5 dBFS); motores y fondos, 0,3.
        p = piso if piso is not None else (0.3 if fam in ('motor', 'ambiente') else 0.56)
        # tope de pico: los golpes van en ADPCM, que (medido en Unity) infla el pico hasta un 13 %; lo demas, Vorbis.
        pk = pico if pico is not None else (0.78 if fam in ('disparo', 'explosion', 'impacto', 'paso', 'mecanico', 'cuchillo') else 0.85)
        R[clave] = dict(fam=fam, seg=seg, sr=sr, lazo=lazo, pico=pk, piso=p, drive=drive, hi=hi, lo=lo, sello=sello, fn=fn, valida=valida)
        return fn
    return deco


def simple(clave, fam, seg, fn, **k):
    reg(clave, fam, seg, **k)(fn)


# ------------------------------------------------------------------ condiciones que ya exigen pruebas del juego
def ladrido_ok(x, sr):
    """ChecksBugs065.Nov13b: el tono del ladrido corto, por autocorrelacion entre 60 y 100 ms, tiene que caer entre 280 y 900 Hz."""
    ini, n = int(0.06 * sr), int(0.04 * sr)
    mejor, lag_m = 0.0, 0
    for lag in range(sr // 1100, sr // 150):
        v = float(np.dot(x[ini:ini + n], x[ini + lag:ini + lag + n]))
        if v > mejor:
            mejor, lag_m = v, lag
    return lag_m > 0 and 310 < sr / lag_m < 850


def revive_ok(x, sr):
    """ChecksBugs065.Wp5a: golpe de 55 Hz al inicio (3x sobre 2,5 kHz) y do-mi-sol entre 0,5 y 1,4 s (4x sobre 410 Hz). Aca, con el doble de margen."""
    def e(a, b, f):
        t = np.arange(int(a * sr), int(b * sr)) / sr
        return abs(np.dot(x[int(a * sr):int(b * sr)], np.exp(-2j * np.pi * f * t))) ** 2
    fondo = e(0.5, 1.4, 410.0)
    return e(0, 0.4, 55.0) > 9 * e(0, 0.4, 2500.0) and all(e(0.5, 1.4, f) > 16 * fondo for f in (523.25, 659.25, 783.99))


# ------------------------------------------------------------------ arquetipos
def disparo(c, seg, cuerpo, crack, cola, mec=0.3, doble=False, peso=1.0, aire=0.28):
    b = buf(c, seg)
    pon(b, c, 0, clic(c, 0.9, 2500, 11000, 0.8))
    pon(b, c, 0, ruido(c, 0.16, crack[0], crack[1], 1.0, 0.0003, 0.06))
    pon(b, c, 0, tono(c, 0.28, cuerpo * 2.4, cuerpo * 0.7, 0.5 * peso, 0.0008, 0.11, (1, .3), curva=0.5))
    pon(b, c, 0.002, ruido(c, 0.32, 70, 700, 0.35 * peso, 0.002, 0.14))
    pon(b, c, 0.01, ruido(c, seg - 0.01, 250, 3200, aire, 0.004, cola * 0.5))
    pon(b, c, 0.02, ruido(c, seg - 0.02, 90, 900, 0.14, 0.01, cola))
    if mec:
        pon(b, c, c.j(0.035, 0.3), modal(c, 0.07, [(2100, 1), (3350, .7), (5200, .5)], mec * 0.25, 0.03))
    if doble:
        pon(b, c, 0, ruido(c, 0.03, 3000, 12000, 0.8, 0.0002, 0.012))
    return b


def estallido(c, seg, f=55.0, escombros=0.5, cuerpo=1.0, brillo=0.5):
    b = buf(c, seg)
    pon(b, c, 0, clic(c, 1.0, 300, 7000, 2.0))
    pon(b, c, 0, ruido(c, 0.09, 400, 6000, brillo * 1.6, 0.0004, 0.035))
    pon(b, c, 0, tono(c, min(seg, 0.9), f * 3.0, f * 0.6, cuerpo, 0.001, 0.5, (1, .4, .15), curva=0.4))
    pon(b, c, 0.004, ruido(c, seg - 0.01, 28, 260, 1.0 * cuerpo, 0.006, seg * 0.55))
    pon(b, c, 0.01, ruido(c, seg - 0.02, 200, 2500, 0.5, 0.01, seg * 0.3))
    k = int(escombros * 14 * seg)
    for _ in range(k):
        t = c.rng.uniform(0.12, seg * 0.8)
        pon(b, c, t, ruido(c, 0.04, 700, 5200, 0.16 * c.rng.uniform(0.3, 1) * (1 - t / seg), 0.001, 0.02))
    return b


def golpe(c, seg, lo, hi, dec, grave=0.0, fgrave=90.0, cl=0.5):
    b = buf(c, seg)
    pon(b, c, 0, clic(c, cl, lo * 2, hi * 1.5, 1.0))
    pon(b, c, 0, ruido(c, seg, lo, hi, 1.0, 0.0008, dec))
    if grave:
        pon(b, c, 0, tono(c, min(seg, 0.25), fgrave * 1.8, fgrave * 0.7, grave, 0.001, dec * 1.2, curva=0.5))
    return b


def ev(c, tipo, amp=1.0):
    """Suceso mecanico suelto: pestillo, deslizamiento, golpe, resorte, tela."""
    if tipo == 'clic':
        x = buf(c, 0.09)
        pon(x, c, 0, clic(c, 1.0, 1800, 9000, 1.2))
        pon(x, c, 0, modal(c, 0.08, [(1650, 1), (2870, .6), (4410, .45), (6900, .2)], 0.5, 0.035))
    elif tipo == 'desliza':
        n = c.n(c.j(0.11, 0.25))
        x = ruido_plano(c, n / c.sr, c.j(1400), c.j(6500), 1.0) * campana(c, n, 1.5) * 0.6
    elif tipo == 'golpe':
        x = buf(c, 0.16)
        pon(x, c, 0, ruido(c, 0.14, 140, 900, 1.0, 0.001, 0.07))
        pon(x, c, 0, clic(c, 0.6, 1200, 5000, 1.5))
    elif tipo == 'resorte':
        x = modal(c, 0.3, [(880, 1, 1), (1763, .6, .8), (2690, .5, .6), (4120, .3, .4)], 1.0, 0.22)
    elif tipo == 'tela':
        n = c.n(c.j(0.16, 0.25))
        x = ruido_plano(c, n / c.sr, 300, 2600, 1.0) * campana(c, n, 2.0) * 0.5
    elif tipo == 'cartucho':
        x = buf(c, 0.12)
        pon(x, c, 0, ruido(c, 0.05, 900, 4200, 0.8, 0.002, 0.03))
        pon(x, c, 0.045, clic(c, 1.0, 1500, 8000, 1.0))
        pon(x, c, 0.045, modal(c, 0.06, [(1320, 1), (2240, .5)], 0.4, 0.03))
    else:
        x = clic(c, 1.0)
    return amp * x


def mecanica(c, seg, eventos):
    b = buf(c, seg)
    for (t, tipo, amp) in eventos:
        pon(b, c, min(seg - 0.05, t * c.j(1.0, 0.05)), ev(c, tipo, c.a(amp)))
    return b


def motor(c, seg, f, pulso, aspero=0.4, banda=(80, 1200), arm=(1, .6, .45, .3, .22, .15, .1), golpes=0.0):
    n = c.n(seg)
    t = np.arange(n) / c.sr
    f = c.j(f, 0.1)
    pulso = c.j(pulso, 0.1)
    ph = 2 * np.pi * f * t
    x = sum(a_ * np.sin((k + 1) * ph + 0.7 * k) for k, a_ in enumerate(arm))
    am = 0.6 + 0.4 * np.abs(np.sin(np.pi * pulso * t)) ** 3
    x = pico1(x) * am
    r = ruido_plano(c, seg, banda[0], banda[1]) * (0.5 + 0.5 * np.abs(np.sin(np.pi * pulso * t)) ** 2)
    x = x + c.a(aspero) * r
    if golpes:
        for i in range(int(seg * pulso)):
            pon(x, c, i / pulso, ruido(c, 0.03, 300, 3000, golpes, 0.0005, 0.015))
    return x


def cama(c, seg, capas, rafagas=0.3):
    """Fondo continuo: capas de ruido de banda con oleaje lento propio."""
    n = c.n(seg)
    t = np.arange(n) / c.sr
    x = np.zeros(n)
    for (lo, hi, amp, vel) in capas:
        ola = 1 - rafagas + rafagas * (0.5 + 0.5 * np.sin(2 * np.pi * c.j(vel, 0.3) * t + c.rng.uniform(0, 6.28)))
        x += c.a(amp) * ruido_plano(c, seg, lo, hi, 1.0, 2) * ola
    return x


def barrido(c, seg, f0, f1, ancho=0.5, amp=1.0, pot=1.0):
    """Soplido que se mueve: ruido de banda cuyo centro recorre f0 -> f1 (por tramos fundidos)."""
    n = c.n(seg)
    tramos = 8
    x = np.zeros(n)
    w = np.zeros(n)
    r = c.rng.standard_normal(n)
    for i in range(tramos):
        fc = f0 * (f1 / f0) ** (i / (tramos - 1.0))
        y = filt(c, r, fc * (1 - ancho * 0.6), fc * (1 + ancho), 3)
        ven = np.clip(1 - np.abs(np.arange(n) / n * (tramos - 1) - i), 0, 1)
        x += y * ven
        w += ven
    return amp * pico1(x) * campana(c, n, pot)


# ------------------------------------------------------------------ ARMAS
ARMAS = {
    #            seg  cuerpo crack          cola  mec  doble peso
    'Rifle':   (0.60, 130, (1200, 7000), 0.42, 0.30, False, 1.0),
    'Pistol':  (0.45, 185, (1800, 8500), 0.26, 0.45, False, 0.8),
    'Heavy':   (0.70, 88,  (800, 5200),  0.50, 0.25, False, 1.35),
    'Smg':     (0.40, 165, (2000, 9500), 0.22, 0.40, False, 0.75),
    'Shotgun': (0.85, 72,  (600, 4600),  0.62, 0.15, False, 1.5),
    'Sniper':  (1.20, 68,  (1500, 9500), 0.95, 0.20, True, 1.4),
    'Minigun': (0.36, 105, (900, 6200),  0.24, 0.50, False, 1.15),
}
for _w, _p in ARMAS.items():
    simple('Shot_' + _w, 'disparo', _p[0], (lambda p: lambda c: disparo(c, p[0], p[1], p[2], p[3], p[4], p[5], p[6]))(_p), drive=3.0)


@reg('Shot_Rocket', 'disparo', 1.9, drive=1.3)
def _(c):
    b = buf(c, 1.9)
    pon(b, c, 0, golpe(c, 0.25, 90, 1400, 0.09, 1.0, 80))                       # carga de salida
    pon(b, c, 0.03, ruido(c, 0.5, 400, 5000, 0.9, 0.02, 0.3))                   # ignicion
    pon(b, c, 0.05, barrido(c, 1.8, 1800, 320, 0.7, 0.9, 0.6) * np.linspace(1, 0.15, c.n(1.8)) ** 1.5)  # fiush que se aleja
    pon(b, c, 0.05, ruido(c, 1.6, 50, 300, 0.5, 0.05, 0.9))
    return b


simple('Shoot', 'disparo', 0.55, lambda c: disparo(c, 0.55, 120, (1000, 6500), 0.4, 0.2), drive=1.5)

RECARGAS = {
    'Rifle': (1.3, [(0.05, 'tela', .4), (0.18, 'clic', .8), (0.3, 'desliza', .7), (0.72, 'desliza', .6), (0.82, 'golpe', .9), (1.05, 'clic', 1), (1.1, 'resorte', .25)]),
    'Pistol': (0.85, [(0.04, 'clic', .7), (0.12, 'desliza', .6), (0.45, 'golpe', .7), (0.5, 'clic', .5), (0.68, 'desliza', .8), (0.74, 'clic', 1)]),
    'Heavy': (1.9, [(0.05, 'clic', .9), (0.2, 'resorte', .4), (0.5, 'golpe', 1), (0.9, 'cartucho', .7), (1.05, 'cartucho', .6), (1.35, 'golpe', .9), (1.6, 'desliza', .9), (1.7, 'clic', 1)]),
    'Smg': (1.35, [(0.04, 'clic', .7), (0.15, 'desliza', .8), (0.6, 'tela', .3), (0.78, 'golpe', .8), (0.84, 'clic', .7), (1.08, 'desliza', .7), (1.15, 'clic', 1)]),
    'Rocket': (2.4, [(0.1, 'tela', .5), (0.4, 'golpe', .7), (0.8, 'desliza', 1), (1.0, 'desliza', .8), (1.5, 'golpe', 1), (1.62, 'resorte', .5), (2.0, 'clic', 1), (2.12, 'clic', .6)]),
    'Shotgun': (2.0, [(0.1, 'cartucho', .9), (0.5, 'cartucho', .9), (0.9, 'cartucho', .9), (1.3, 'cartucho', .9), (1.68, 'desliza', 1), (1.8, 'golpe', .9), (1.84, 'clic', .8)]),
    'Sniper': (2.0, [(0.08, 'clic', .7), (0.2, 'desliza', .9), (0.55, 'cartucho', .5), (0.95, 'golpe', .8), (1.0, 'clic', .6), (1.5, 'desliza', .9), (1.68, 'clic', 1), (1.74, 'resorte', .3)]),
    'Minigun': (4.2, [(0.1, 'clic', .9), (0.3, 'resorte', .5), (0.8, 'golpe', 1), (1.3, 'tela', .5), (1.8, 'cartucho', .8), (2.0, 'cartucho', .7), (2.2, 'cartucho', .7), (2.7, 'golpe', 1), (3.2, 'desliza', 1), (3.5, 'clic', .9), (3.8, 'resorte', .5), (3.95, 'clic', 1)]),
}
for _w, (_s, _e) in RECARGAS.items():
    simple('Reload_' + _w, 'mecanico', _s, (lambda s, e: lambda c: mecanica(c, s, e))(_s, _e))
    _peso = {'Pistol': .6, 'Smg': .7, 'Rifle': .85, 'Sniper': 1, 'Shotgun': 1, 'Heavy': 1.2, 'Rocket': 1.3, 'Minigun': 1.4}[_w]
    simple('Draw_' + _w, 'mecanico', 0.4, (lambda p: lambda c: mecanica(c, 0.4, [(0.0, 'tela', .7 * p), (0.14, 'golpe', .5 * p), (0.24, 'clic', .9), (0.3, 'resorte', .15 * p)]))(_peso))
    simple('Dry_' + _w, 'mecanico', 0.12, (lambda p: lambda c: pon(pon(buf(c, 0.12), c, 0, ev(c, 'clic', 1.0)), c, 0.004, tono(c, 0.05, 2600 / p, 1800 / p, 0.25, 0.0005, 0.02))) (_peso))

simple('EmptyClick', 'mecanico', 0.12, lambda c: pon(pon(buf(c, 0.12), c, 0, ev(c, 'clic', 1.0)), c, 0.03, ev(c, 'clic', .35)))
simple('Reload', 'mecanico', 0.3, lambda c: mecanica(c, 0.3, [(0.0, 'desliza', .8), (0.12, 'golpe', .7), (0.16, 'clic', 1)]))
simple('WeaponSwitch', 'mecanico', 0.2, lambda c: mecanica(c, 0.2, [(0.0, 'tela', .6), (0.08, 'clic', 1)]))
simple('TurretReloaded', 'mecanico', 0.35, lambda c: mecanica(c, 0.35, [(0.0, 'golpe', 1), (0.07, 'clic', .9), (0.1, 'resorte', .5)]))
simple('SeatChange', 'mecanico', 0.3, lambda c: mecanica(c, 0.3, [(0.0, 'tela', .8), (0.12, 'golpe', .7), (0.2, 'clic', .4)]))
simple('Crouch', 'mecanico', 0.22, lambda c: mecanica(c, 0.22, [(0.0, 'tela', 1), (0.1, 'golpe', .25)]))
simple('CoverTake', 'mecanico', 0.3, lambda c: pon(mecanica(c, 0.3, [(0.0, 'tela', .9), (0.07, 'golpe', .8)]), c, 0.1, frase(c, [D2, A2], 0.07, amp=0.35)))
simple('CasquilloSuelo', 'mecanico', 0.5, lambda c: sum_ev(c, 0.5, [(0.0, 1.0), (0.11, .6), (0.19, .4), (0.25, .25), (0.29, .15)], [(3900, 1), (6100, .7), (8700, .4)], 0.05))
simple('GrenadePin', 'mecanico', 0.34, lambda c: pon(mecanica(c, 0.34, [(0.0, 'clic', .8), (0.05, 'desliza', .5)]), c, 0.1, modal(c, 0.22, [(2950, 1), (4700, .6), (7300, .4)], 0.8, 0.16)))
simple('MinaArmada', 'mecanico', 0.6, lambda c: pon(mecanica(c, 0.6, [(0.0, 'clic', 1), (0.14, 'clic', .9)]), c, 0.26, tono(c, 0.3, 700, 1500, 0.5, 0.01, 0.3, (1, 0, .3))))
simple('MorteroCarga', 'mecanico', 0.7, lambda c: pon(pon(mecanica(c, 0.7, [(0.0, 'desliza', 1), (0.12, 'desliza', .7)]), c, 0.34, golpe(c, 0.3, 200, 3000, 0.06, .8, 160)), c, 0.34, modal(c, 0.34, [(318, 1), (871, .5), (1490, .3)], 0.7, 0.3)))
simple('MulaServo', 'mecanico', 0.6, lambda c: pon(pon(buf(c, 0.6), c, 0, tono(c, 0.24, 320, 720, 0.8, 0.01, 0.5, TIMBRES['sierra'])), c, 0.28, tono(c, 0.3, 480, 1100, 0.8, 0.01, 0.5, TIMBRES['sierra'])), hi=5000)
simple('RejaAbriendo', 'mecanico', 1.2, lambda c: pon(pon(mecanica(c, 1.2, [(0.0, 'clic', 1), (0.95, 'golpe', 1)]), c, 0.08, tono(c, 0.9, 190, 310, 0.5, 0.05, 2.0, TIMBRES['sierra'], vib=(23, 0.05))), c, 0.08, ruido(c, 0.9, 900, 4000, 0.3, 0.1, 1.5)))


def sum_ev(c, seg, rebotes, parciales, dec):
    b = buf(c, seg)
    for (t, a_) in rebotes:
        pon(b, c, t * c.j(1.0, 0.1), modal(c, 0.12, parciales, a_, dec))
        pon(b, c, t, clic(c, a_ * 0.4, 3000, 12000, 0.6))
    return b


# ------------------------------------------------------------------ EXPLOSIONES Y CANON
simple('Explosion', 'explosion', 2.0, lambda c: estallido(c, 2.0, 52, 0.6, 1.0, 0.6), drive=2.2)
simple('CannonBody', 'explosion', 0.9, lambda c: estallido(c, 0.9, 58, 0.0, 1.2, 0.3), drive=2.0)
simple('CannonCrack', 'disparo', 0.14, lambda c: pon(pon(buf(c, 0.14), c, 0, clic(c, 1, 2000, 12000, 0.8)), c, 0, ruido(c, 0.13, 1400, 9000, 1, 0.0003, 0.05)), drive=1.5)
simple('CanonCola', 'explosion', 1.6, lambda c: pon(pon(buf(c, 1.6), c, 0, ruido(c, 1.6, 60, 600, 1, 0.08, 1.1)), c, 0.1, ruido(c, 1.4, 300, 1800, 0.35, 0.15, 0.8)))
simple('TankFire', 'explosion', 0.8, lambda c: pon(estallido(c, 0.8, 64, 0.0, 1.0, 0.5), c, 0.05, modal(c, 0.4, [(410, 1), (977, .5), (1630, .3)], 0.25, 0.3)), drive=2.0)
simple('MorteroSalida', 'explosion', 0.7, lambda c: pon(pon(golpe(c, 0.7, 60, 500, 0.2, 1.2, 75), c, 0.0, ruido(c, 0.3, 500, 3500, 0.5, 0.004, 0.12)), c, 0.01, modal(c, 0.5, [(236, 1), (608, .6), (1130, .3)], 0.5, 0.4)), drive=1.5)
simple('MunicionEstalla', 'explosion', 1.4, lambda c: pon(estallido(c, 1.4, 80, 0.2, 0.5, 0.9), c, 0.0, sum_ev(c, 1.4, [(t_, a_) for t_, a_ in zip(np.sort(c.rng.uniform(0.05, 1.1, 9)), c.rng.uniform(0.3, 1, 9))], [(2300, 1), (3900, .6)], 0.03)), drive=1.8)
simple('VoladuraPuente', 'explosion', 4.0, lambda c: pon(pon(pon(pon(buf(c, 4.0), c, 0, estallido(c, 1.6, 50, 0.5)), c, 0.35, estallido(c, 1.6, 44, 0.5)), c, 0.75, estallido(c, 2.4, 38, 0.8, 1.2)), c, 1.3, tono(c, 1.6, 240, 90, 0.35, 0.2, 1.5, TIMBRES['sierra'], vib=(17, 0.06))) + pon(buf(c, 4.0), c, 2.4, ruido(c, 1.5, 500, 6000, 0.35, 0.4, 0.9)), drive=2.0)
simple('DestruccionVehiculo', 'explosion', 2.6, lambda c: pon(pon(estallido(c, 2.6, 48, 0.9, 1.0, 0.7), c, 0.25, modal(c, 1.6, [(173, 1, 1), (419, .8, .8), (733, .6, .6), (1210, .5, .5), (2040, .3, .3)], 0.5, 1.2)), c, 0.6, tono(c, 1.2, 320, 110, 0.25, 0.15, 1.0, TIMBRES['sierra'], vib=(19, 0.07))), drive=2.2)
simple('BombPlant', 'mecanico', 0.45, lambda c: pon(mecanica(c, 0.45, [(0.0, 'golpe', 1), (0.12, 'clic', .9)]), c, 0.2, frase(c, [A2, D2], 0.09, amp=0.5)))
simple('BombTick', 'ui', 0.09, lambda c: nota(c, D3, 0.09, 'radio', dec=0.04), sello=False)
simple('MinaPitido', 'aviso', 0.3, lambda c: frase(c, [D3 * 1.5, 0, D3 * 1.5], 0.08, 'hueco'), sello=False)
simple('DronPitido', 'aviso', 0.35, lambda c: frase(c, [C2 * 2, C2 * 2 * 1.06], 0.14, 'hueco'), sello=False)

# ------------------------------------------------------------------ IMPACTOS
simple('Hit', 'impacto', 0.16, lambda c: pon(golpe(c, 0.16, 180, 1800, 0.06, 0.9, 110), c, 0.004, ruido(c, 0.08, 1500, 5000, 0.35, 0.001, 0.03)), drive=1.4)
simple('BalaImpacto', 'impacto', 0.2, lambda c: pon(golpe(c, 0.2, 300, 3500, 0.05, 0.6, 140), c, 0.01, ruido(c, 0.15, 150, 800, 0.5, 0.004, 0.09)), drive=1.3)
simple('ImpactMetal', 'impacto', 0.3, lambda c: pon(pon(buf(c, 0.3), c, 0, clic(c, 1, 2500, 12000, 0.7)), c, 0, modal(c, 0.3, [(1240, 1, 1), (2087, .8, .8), (3310, .7, .6), (4890, .5, .5), (7100, .3, .3)], 1, 0.2)))
simple('ImpactDirt', 'impacto', 0.2, lambda c: pon(golpe(c, 0.2, 90, 900, 0.08, 0.7, 85, 0.2), c, 0.01, ruido(c, 0.18, 1200, 5000, 0.18, 0.01, 0.1)))
simple('ImpactStone', 'impacto', 0.3, lambda c: pon(golpe(c, 0.3, 500, 6000, 0.035, 0.3, 200, 0.9), c, 0.04, sum_ev(c, 0.25, [(0, .4), (0.05, .3), (0.11, .2)], [(2600, 1), (4100, .5)], 0.015)))
simple('VehicleHit', 'impacto', 0.4, lambda c: pon(golpe(c, 0.4, 150, 2200, 0.05, 0.8, 95), c, 0, modal(c, 0.4, [(310, 1, 1), (742, .8, .8), (1190, .6, .6), (1877, .45, .5), (2950, .3, .3)], 0.9, 0.3)), drive=1.3)
simple('ImpactoPesado', 'impacto', 0.6, lambda c: pon(golpe(c, 0.6, 60, 900, 0.18, 1.3, 62), c, 0.01, modal(c, 0.5, [(196, 1), (467, .5), (905, .3)], 0.4, 0.35)), drive=1.8)
simple('ImpactoEscudo', 'impacto', 0.4, lambda c: pon(pon(buf(c, 0.4), c, 0, clic(c, 1, 1500, 9000, 1)), c, 0, modal(c, 0.4, [(530, 1, 1), (1270, .9, .9), (2210, .6, .7), (3480, .4, .5)], 1, 0.3)), drive=1.2)
simple('ReboteDeBala', 'impacto', 0.5, lambda c: pon(pon(buf(c, 0.5), c, 0, clic(c, 1, 2500, 12000, 0.8)), c, 0.005, tono(c, 0.45, 3400, 1100, 0.8, 0.003, 0.3, (1, .2), curva=0.6, vib=(38, 0.03))))
simple('BulletWhizz', 'impacto', 0.22, lambda c: barrido(c, 0.22, 4200, 1300, 0.35, 1.0, 1.2) + 0.4 * tono(c, 0.22, 2600, 900, 1, 0.06, 0.2, curva=0.8), sello=False)
simple('VidrioRoto', 'impacto', 0.9, lambda c: pon(pon(buf(c, 0.9), c, 0, ruido(c, 0.12, 2500, 12000, 1, 0.0005, 0.05)), c, 0.02, sum_ev(c, 0.88, [(t_, a_) for t_, a_ in zip(np.sort(c.rng.uniform(0, 0.6, 14)), np.linspace(1, .2, 14))], [(3300, 1), (5200, .8), (7900, .6), (10400, .3)], 0.06)))
simple('CrujidoDeCarcasa', 'impacto', 1.0, lambda c: pon(pon(buf(c, 1.0), c, 0, tono(c, 0.9, 140, 260, 0.9, 0.05, 1.5, TIMBRES['sierra'], vib=(27, 0.09))), c, 0.3, sum_ev(c, 0.7, [(0, 1), (0.2, .7), (0.33, .5)], [(410, 1), (980, .7), (1900, .4)], 0.12)), drive=1.5)
simple('ChispasDeRoce', 'impacto', 0.8, lambda c: pon(pon(buf(c, 0.8), c, 0, ruido(c, 0.8, 3000, 12000, 0.6, 0.02, 1.0) * (c.rng.uniform(0, 1, c.n(0.8)) > 0.6)), c, 0, tono(c, 0.7, 3100, 1700, 0.5, 0.02, 0.8, TIMBRES['sierra'], vib=(41, 0.04))))
simple('FogoneroChispa', 'aviso', 0.8, lambda c: pon(sum_ev(c, 0.8, [(i * 0.035, 0.6 + 0.4 * (i % 2)) for i in range(9)], [(5200, 1), (8100, .6)], 0.008), c, 0.33, ruido(c, 0.45, 2800, 8500, 0.5, 0.12, 0.3)))
simple('GrenadeBounce', 'impacto', 0.26, lambda c: pon(golpe(c, 0.26, 300, 2500, 0.04, 0.5, 170), c, 0, modal(c, 0.25, [(1480, 1), (2630, .6), (4170, .3)], 0.6, 0.12)))
simple('GrenadeThrow', 'cuerpo', 0.4, lambda c: barrido(c, 0.4, 500, 1900, 0.6, 1.0, 1.3) + pon(buf(c, 0.4), c, 0, ev(c, 'tela', .5)), sello=False)
simple('Chapoteo', 'cuerpo', 0.6, lambda c: pon(pon(buf(c, 0.6), c, 0, ruido(c, 0.3, 300, 5000, 1, 0.004, 0.14)), c, 0.05, sum_gotas(c, 0.5, 9)))


def sum_gotas(c, seg, k):
    b = buf(c, seg)
    for _ in range(k):
        f = c.rng.uniform(500, 1800)
        pon(b, c, c.rng.uniform(0, seg * 0.7), tono(c, 0.06, f, f * 1.8, c.rng.uniform(0.2, 0.6), 0.002, 0.04, curva=0.7))
    return b


# ------------------------------------------------------------------ PASOS Y CUERPO
simple('FootstepGrass', 'paso', 0.3, lambda c: pon(pon(buf(c, 0.3), c, 0, ruido(c, 0.12, 80, 700, 1, 0.004, 0.06)), c, 0.01, ruido(c, 0.28, 1500, 7000, 0.45, 0.02, 0.16)))
simple('FootstepConcrete', 'paso', 0.2, lambda c: pon(pon(golpe(c, 0.2, 200, 2400, 0.035, 0.6, 120, 0.6), c, 0.07, ruido(c, 0.1, 1800, 6000, 0.18, 0.004, 0.04)), c, 0, ruido(c, 0.05, 90, 400, 0.5, 0.002, 0.03)))
simple('PasoPesado', 'paso', 0.5, lambda c: pon(golpe(c, 0.5, 45, 600, 0.2, 1.4, 55, 0.3), c, 0.03, modal(c, 0.4, [(240, 1), (580, .5), (1320, .25)], 0.3, 0.2)), drive=1.6)
simple('PasoDePerro', 'paso', 0.14, lambda c: pon(pon(buf(c, 0.14), c, 0, ruido(c, 0.08, 150, 1200, 1, 0.002, 0.03)), c, 0.01, clic(c, 0.5, 3000, 9000, 0.8)))
simple('Jump', 'cuerpo', 0.22, lambda c: pon(pon(buf(c, 0.22), c, 0, ev(c, 'tela', 1)), c, 0, voz(c, 0.18, [150, 190, 140], FH, 0.2, 0.6, amp=0.35)))
simple('Land', 'cuerpo', 0.3, lambda c: pon(pon(golpe(c, 0.3, 70, 900, 0.09, 1.0, 80, 0.3), c, 0.02, ev(c, 'tela', .6)), c, 0.03, ruido(c, 0.2, 1500, 6000, 0.15, 0.01, 0.1)))
simple('Heartbeat', 'cuerpo', 0.42, lambda c: pon(pon(buf(c, 0.42), c, 0, tono(c, 0.16, 75, 42, 1, 0.006, 0.12, (1, .25), curva=0.6)), c, 0.2, tono(c, 0.18, 62, 36, 0.7, 0.008, 0.14, (1, .2), curva=0.6)), sello=False, hi=400)
simple('KnifeSwing', 'cuchillo', 0.26, lambda c: barrido(c, 0.26, 900, 5200, 0.45, 1.0, 2.2), sello=False)
simple('KnifeHit', 'cuchillo', 0.34, lambda c: pon(pon(golpe(c, 0.34, 160, 2000, 0.07, 0.9, 100, 0.4), c, 0.0, ruido(c, 0.1, 2500, 8000, 0.4, 0.001, 0.03)), c, 0.03, ruido(c, 0.25, 300, 1500, 0.4, 0.01, 0.12)), drive=1.4)
simple('KnifeBlood', 'cuchillo', 0.5, lambda c: pon(pon(buf(c, 0.5), c, 0, ruido(c, 0.3, 400, 3500, 1, 0.006, 0.14)), c, 0.04, sum_gotas(c, 0.45, 12)) * 1.0)

# voces humanas y animales (formantes: frecuencia, ancho, ganancia)
FH = [(620, 90, 1.0), (1180, 110, .6), (2550, 160, .3), (3400, 200, .12)]        # "a" de pecho
FE = [(480, 80, 1.0), (1750, 130, .55), (2600, 170, .3)]                           # "e"
FO = [(430, 80, 1.0), (850, 100, .6), (2500, 170, .2)]                             # "o"
FZ = [(380, 110, 1.0), (940, 150, .7), (2250, 240, .35), (3100, 300, .15)]         # garganta zombi
FP = [(780, 150, 1.0), (1650, 220, .7), (2900, 300, .35)]                           # hocico de perro
simple('Wounded', 'voz', 0.5, lambda c: voz(c, 0.5, [210, 235, 170, 150], FH, 0.35, 0.2, atk=0.015), drive=1.3)
simple('Death', 'voz', 1.6, lambda c: pon(pon(buf(c, 1.6), c, 0, voz(c, 1.1, [230, 200, 150, 105, 85], FO, 0.5, 0.3, atk=0.02, sal=0.4)), c, 1.05, golpe(c, 0.5, 60, 700, 0.12, 0.8, 70, 0.2) * 0.6), drive=1.2)
simple('OrderBark', 'voz', 0.6, lambda c: pon(pon(buf(c, 0.6), c, 0, voz(c, 0.22, [190, 215, 180], FE, 0.3, 0.15, atk=0.01, sal=0.04)), c, 0.27, voz(c, 0.3, [205, 185, 150], FH, 0.3, 0.15, atk=0.01, sal=0.1)), lo=300, hi=3400, drive=1.5)
simple('Ladrido', 'voz', 0.7, lambda c: pon(pon(buf(c, 0.7), c, 0.0, voz(c, 0.22, [380, 520, 430, 330], FP, 0.55, 0.3, atk=0.012, sal=0.06)), c, 0.33, voz(c, 0.26, [400, 540, 420, 310], FP, 0.55, 0.3, atk=0.012, sal=0.08)), drive=1.6)
simple('LadridoCorto', 'voz', 0.3, lambda c: voz(c, 0.3, [430, 520, 470, 380, 330], FP, 0.0, 0.3, vib=(5, 0.0), atk=0.012, sal=0.08), drive=1.4, valida=lambda x, sr: ladrido_ok(x, sr))
simple('GruniidoDePerro', 'voz', 1.2, lambda c: voz(c, 1.2, [95, 110, 100, 115, 92], FP, 0.85, 0.4, vib=(22, 0.05), atk=0.1, sal=0.25), drive=1.8)

# ------------------------------------------------------------------ INTERFAZ (radio de campaña, re dorico)
UI = {
    'UiHover': (0.05, [D3], 0.05), 'UiClick': (0.07, [A2], 0.07), 'Select': (0.09, [D2, A2], 0.045), 'Order': (0.16, [A2, D2], 0.08),
    'Swap': (0.2, [D2, F2, A2], 0.065), 'HoloOn': (0.16, [D2, A2, D3], 0.05), 'FollowCall': (0.24, [A, D2, A], 0.08),
    'BoardAll': (0.3, [D, F, A, D2], 0.075), 'ExitAll': (0.3, [D2, A, F, D], 0.075), 'EnemySpotted': (0.28, [D2 * 1.0, MIb * 2, D2], 0.09),
    'CoverLost': (0.34, [A, F, MIb], 0.11), 'TutKey': (0.06, [D3], 0.06), 'TutSub': (0.24, [D2, A2], 0.12), 'TutStep': (0.4, [D2, F2, A2], 0.13),
    'TutVictory': (1.3, [D2, F2, A2, D3, A2, D3, F2 * 2], 0.18), 'RadialOpen': (0.2, [A, D2], 0.1), 'RadialTick': (0.04, [A2], 0.04),
    'RadialConfirm': (0.3, [D2, A2, D3], 0.1), 'RadialCancel': (0.18, [F2, MIb * 2], 0.09), 'AmmoPickup': (0.16, [A2, D3], 0.08),
    'CompraHecha': (0.36, [A2, D3, A2 * 2], 0.12), 'CompraRechazada': (0.3, [MIb, 0, MIb], 0.1), 'IngresoDeCreditos': (0.14, [D3, A2 * 2], 0.07),
    'HealStart': (0.5, [D, A, D2], 0.16), 'HealDone': (0.7, [D2, F2, A2, D3], 0.17),
}
for _k, (_s, _n, _d) in UI.items():
    simple(_k, 'ui', _s, (lambda n, d: lambda c: frase(c, n, d))(_n, _d), sello=False)

simple('CameraSwoosh', 'ui', 0.32, lambda c: barrido(c, 0.32, 300, 2400, 0.7, 1.0, 1.4) + 0.25 * pon(buf(c, 0.32), c, 0.05, nota(c, D2, 0.2, 'suave')), sello=False)
simple('Logro', 'fanfarria', 0.9, lambda c: frase(c, [D2, A2, D3, F2 * 2], 0.2, 'corneta', 0.5), sello=False)
simple('ObjetivoCumplido', 'fanfarria', 1.4, lambda c: pon(frase(c, [D, A, D2, A2, D3], 0.24, 'corneta', 0.6), c, 0, golpe(c, 0.4, 60, 400, 0.15, 1, 70) * 0.5), sello=False)
simple('VictoriaDominio', 'fanfarria', 1.8, lambda c: pon(frase(c, [D2, D2, A2, D3, 0, A2, D3 * 1.0], 0.22, 'corneta', 0.5), c, 0, redoble(c, 1.8)), sello=False)
simple('BanderaCapturada', 'fanfarria', 1.0, lambda c: pon(frase(c, [D2, F2, A2], 0.22, 'corneta', 0.6), c, 0.5, ev(c, 'tela', 1.0) * 0.6), sello=False)
simple('BanderaPerdida', 'fanfarria', 0.9, lambda c: pon(frase(c, [A, MIb], 0.3, 'corneta', 0.5), c, 0.55, golpe(c, 0.3, 60, 500, 0.12, 1, 70) * 0.7), sello=False)
simple('RefuerzoLlegando', 'aviso', 2.2, lambda c: pon(barrido(c, 2.2, 140, 420, 0.9, 1.0, 1.0), c, 1.5, ev(c, 'tela', 1.0)) + pon(buf(c, 2.2), c, 1.5, golpe(c, 0.3, 100, 900, 0.1) * 0.6))


def redoble(c, seg):
    b = buf(c, seg)
    t = 0.0
    while t < seg - 0.1:
        pon(b, c, t, ruido(c, 0.05, 250, 4500, 0.25 + 0.2 * (t / seg), 0.001, 0.03))
        t += c.j(0.055, 0.15)
    return b


# Revive: su prueba (ChecksBugs065.Wp5a) exige golpe de 55 Hz al inicio y acorde do-mi-sol entre 0,5 y 1,4 s; se respeta tal cual.
@reg('Revive', 'fanfarria', 1.8, pico=0.8, piso=0.78, sello=False, valida=lambda x, sr: revive_ok(x, sr))
def _(c):
    b = buf(c, 1.8)
    pon(b, c, 0, tono(c, 0.45, 55, 55, 1.0, 0.004, 0.4, (1, .15), fijo=True))
    pon(b, c, 0.0, ruido(c, 0.2, 40, 160, 0.4, 0.003, 0.12))
    for i, f in enumerate((523.25, 659.25, 783.99)):
        pon(b, c, 0.45 + 0.03 * i, 0.5 * nota(c, f, 1.3, 'suave', atk=0.05, dec=1.6, fijo=True, chasquido=0))
    return b


# ------------------------------------------------------------------ VEHICULOS Y LAZOS
LZ = 1 / 0.88   # el cierre del lazo se come el 12 % de la cola
simple('MotorCamioneta', 'motor', 2.0, lambda c: motor(c, 2.0 * LZ, 62, 31, 0.35, (90, 1500)), lazo=True, drive=1.2)
simple('RuedasCamioneta', 'motor', 2.0, lambda c: cama(c, 2.0 * LZ, [(200, 1800, 1, 3.0), (1500, 6000, .35, 5.0)], 0.4), lazo=True)
simple('Orugas', 'motor', 2.0, lambda c: motor(c, 2.0 * LZ, 41, 13, 0.6, (150, 2600), golpes=0.5), lazo=True, drive=1.4)
simple('OrugaBarro', 'motor', 2.0, lambda c: motor(c, 2.0 * LZ, 38, 9, 0.7, (120, 1400), golpes=0.25) + cama(c, 2.0 * LZ, [(300, 1500, .5, 4.5)], 0.8), lazo=True, drive=1.3)
simple('OrugaAsfalto', 'motor', 2.0, lambda c: motor(c, 2.0 * LZ, 44, 16, 0.5, (400, 4500), golpes=0.8), lazo=True, drive=1.4)
simple('EscapeDiesel', 'motor', 2.0, lambda c: motor(c, 2.0 * LZ, 33, 16.5, 0.5, (60, 700), arm=(1, .8, .5, .3, .15)), lazo=True, drive=1.6)
simple('RotorCercano', 'motor', 2.0, lambda c: motor(c, 2.0 * LZ, 21, 21, 0.9, (80, 2200), arm=(1, .7, .6, .5, .4, .3, .2)) + 0.3 * cama(c, 2.0 * LZ, [(2500, 7000, 1, 21.0)], 0.9), lazo=True, drive=1.3)
simple('DronZumbido', 'motor', 2.0, lambda c: sum(motor(c, 2.0 * LZ, f_, 2 * f_, 0.1, (2000, 6000), arm=(1, .5, .6, .2, .3)) for f_ in (181, 187.5, 193, 176)), lazo=True)
simple('LanzallamasChorro', 'motor', 2.0, lambda c: cama(c, 2.0 * LZ, [(600, 6000, 1, 11.0), (50, 300, .9, 7.0), (4000, 11000, .3, 23.0)], 0.5), lazo=True, drive=1.5)
simple('MulaMotor', 'motor', 2.0, lambda c: motor(c, 2.0 * LZ, 74, 37, 0.3, (300, 2500)) + 0.2 * motor(c, 2.0 * LZ, 420, 6, 0.0, (300, 2500), arm=(1, 0, .3)), lazo=True, drive=1.2)
simple('VaporFuga', 'motor', 2.5, lambda c: cama(c, 2.5 * LZ, [(2500, 11000, 1, 0.7), (800, 2500, .3, 1.3)], 0.25), lazo=True)
simple('SirenaDeBase', 'aviso', 4.0, lambda c: tono(c, 4.0 * LZ, 420, 420, 1, 0.3, 50, TIMBRES['sierra'], vib=(0.5 / LZ, 0.32), fijo=True) + 0.15 * ruido_plano(c, 4.0 * LZ, 200, 2000), lazo=True, hi=4500)
simple('AlarmaIndustrial', 'aviso', 1.6, lambda c: np.concatenate([tono(c, 0.4 * LZ, f_, f_, 1, 0.01, 50, TIMBRES['sierra'], fijo=True) for f_ in (D2 * c.tr, MIb * 2 * c.tr, D2 * c.tr, MIb * 2 * c.tr)]), lazo=True, hi=4000)
simple('AmbienteDesierto', 'ambiente', 12.0, lambda c: cama(c, 12.0 * LZ, [(120, 700, 1, 0.13), (600, 2400, .35, 0.21), (2500, 7000, .1, 0.4)], 0.75), sr=22050, lazo=True)
simple('AmbienteBosqueLluvia', 'ambiente', 24.0, lambda c: cama(c, 24.0 * LZ, [(1500, 9000, 1, 0.09), (300, 1500, .45, 0.17), (60, 300, .3, 0.05)], 0.3) + lluvia(c, 24.0 * LZ), sr=22050, lazo=True)
simple('AmbienteIndustria', 'ambiente', 24.0, lambda c: cama(c, 24.0 * LZ, [(40, 220, 1, 0.07), (200, 900, .3, 0.11)], 0.3) + 0.35 * pico1(motor(c, 24.0 * LZ, 50, 100, 0.05, (100, 400), arm=(1, 0, .5, 0, .25))), sr=22050, lazo=True)
simple('AmbienteValleViento', 'ambiente', 24.0, lambda c: cama(c, 24.0 * LZ, [(150, 900, 1, 0.06), (700, 2600, .5, 0.1), (2000, 5200, .15, 0.16)], 0.85), sr=22050, lazo=True)


def lluvia(c, seg):
    b = buf(c, seg)
    for _ in range(int(seg * 14)):
        pon(b, c, c.rng.uniform(0, seg - 0.05), clic(c, c.rng.uniform(0.05, 0.3), 1500, 8000, 1.5))
    return b


simple('MorteroSilbido', 'aviso', 1.4, lambda c: tono(c, 1.4, 2300, 620, 1, 0.3, 30, (1, .15), curva=1.6, vib=(9, 0.01)) * np.linspace(0.15, 1, c.n(1.4)) ** 2 + 0.15 * barrido(c, 1.4, 4000, 1200, 0.4), sello=False)
simple('BengalaSilbido', 'aviso', 1.6, lambda c: pon(pon(golpe(c, 1.6, 200, 2500, 0.05), c, 0.03, tono(c, 0.9, 900, 3200, 0.6, 0.05, 1.2, (1, .2), curva=0.6)), c, 0.8, ruido(c, 0.8, 3500, 11000, 0.4, 0.05, 0.6) * (c.rng.uniform(0, 1, c.n(0.8)) > 0.5)))
simple('Trueno', 'explosion', 4.5, lambda c: pon(pon(pon(buf(c, 4.5), c, 0, ruido(c, 0.2, 800, 9000, 0.9, 0.001, 0.08)), c, 0.05, ruido(c, 4.4, 30, 400, 1, 0.1, 3.5) * (0.6 + 0.4 * np.sin(2 * np.pi * 1.3 * np.arange(c.n(4.4)) / c.sr) ** 2)), c, 0.6, ruido(c, 2.5, 150, 1200, 0.4, 0.3, 1.8)), drive=1.5)
simple('RadioOficial', 'voz', 1.6, lambda c: pon(pon(pon(buf(c, 1.6), c, 0, ruido(c, 0.12, 800, 3200, 0.6, 0.002, 0.2)), c, 0.14, sum_silabas(c, 1.2)), c, 1.42, nota(c, D3, 0.12, 'hueco')), lo=350, hi=3300, drive=2.5, sello=False)


def sum_silabas(c, seg):
    b = buf(c, seg)
    t = 0.0
    while t < seg - 0.2:
        d = c.rng.uniform(0.09, 0.2)
        f = c.rng.uniform(120, 170)
        pon(b, c, t, voz(c, d, [f * 1.1, f, f * 0.9], [FH, FE, FO][int(c.rng.integers(0, 3))], 0.3, 0.2, atk=0.01, sal=0.03))
        t += d + c.rng.uniform(0.01, 0.07)
    return b


# ------------------------------------------------------------------ ZOMBIS (Zombi_<id> de SonidosZombi)
simple('Zombi_gemido', 'zombi', 0.9, lambda c: voz(c, 0.9, [128, 135, 112, 88], FZ, 0.7, 0.35, vib=(4, 0.03), atk=0.12, sal=0.3), drive=1.6)
simple('Zombi_grito', 'zombi', 1.8, lambda c: voz(c, 1.8, [310, 520, 610, 560, 420, 300], FZ, 0.75, 0.45, vib=(7, 0.05), atk=0.08, sal=0.4, caida=0.7), drive=2.2)
simple('Zombi_caida', 'zombi', 0.6, lambda c: pon(golpe(c, 0.6, 60, 800, 0.14, 1.1, 70, 0.2), c, 0.03, voz(c, 0.35, [120, 85], FZ, 0.8, 0.5, atk=0.01, sal=0.2) * 0.4))
simple('Zombi_revienta', 'zombi', 0.9, lambda c: pon(pon(estallido(c, 0.9, 70, 0.0, 0.8, 0.3), c, 0, ruido(c, 0.5, 300, 3000, 0.8, 0.004, 0.25)), c, 0.05, sum_gotas(c, 0.8, 18)), drive=1.8)
simple('Zombi_salto', 'zombi', 0.5, lambda c: barrido(c, 0.5, 400, 2200, 0.6, 0.8, 1.5) + 0.6 * voz(c, 0.5, [160, 260, 210], FZ, 0.8, 0.4, atk=0.03, sal=0.15), drive=1.5)
simple('Zombi_reanimar', 'zombi', 0.7, lambda c: pon(pon(buf(c, 0.7), c, 0, frase(c, [D, A, D2], 0.2, 'suave', 0.6) * 0.8), c, 0, 0.2 * barrido(c, 0.7, 300, 1500, 0.6)), sello=False)
simple('Zombi_zumbido', 'motor', 2.0, lambda c: motor(c, 2.0 * LZ, 98, 1.0, 0.05, (100, 800), arm=(1, .5, .25, 0, .12)), lazo=True)
simple('Zombi_cable', 'impacto', 0.5, lambda c: pon(tono(c, 0.5, 1500, 260, 0.8, 0.002, 0.35, TIMBRES['sierra'], curva=0.6), c, 0, ruido(c, 0.3, 1500, 8000, 0.5, 0.001, 0.12)))
simple('Zombi_chispa', 'impacto', 0.4, lambda c: sum_ev(c, 0.4, [(t_, a_) for t_, a_ in zip(np.sort(c.rng.uniform(0, 0.3, 8)), c.rng.uniform(0.4, 1, 8))], [(5200, 1), (8100, .6), (10300, .3)], 0.01))
simple('Zombi_energia', 'aviso', 1.6, lambda c: tono(c, 1.6, 55, 115, 1, 0.2, 9, (1, .5, .3, .2), fijo=True) * np.linspace(0.3, 1, c.n(1.6)) + 0.3 * tono(c, 1.6, 220 * c.tr, 460 * c.tr, 1, 0.3, 9, TIMBRES['hueco'], fijo=True), sello=False)
# alarma y sirena del modo zombi suenan en lazo y sostenidas y mandan en la mezcla: medido en partida (Sal Negra, 115 s),
# con pico 0,56 la mezcla quedaba +1,1 LU sobre la de antes y con 0,30, -2,1 LU; 0,45 es la interpolacion
simple('Zombi_alarma', 'aviso', 1.0, lambda c: np.concatenate([nota(c, f_, 0.25, 'radio', dec=5, chasquido=0) for f_ in (D2, MIb * 2, D2, MIb * 2)]), sello=False, pico=0.45, piso=0.45)
simple('Zombi_puerta', 'mecanico', 1.0, lambda c: pon(mecanica(c, 1.0, [(0.0, 'golpe', 1), (0.82, 'golpe', .9)]), c, 0.05, motor(c, 0.8, 72, 18, 0.5, (200, 2500), golpes=0.6) * campana(c, c.n(0.8), 0.5) * 0.7))
simple('Zombi_clic', 'mecanico', 0.08, lambda c: ev(c, 'clic', 1.0)[:c.n(0.08)])
simple('Zombi_sirena', 'aviso', 3.0, lambda c: tono(c, 3.0 * LZ, 500, 500, 1, 0.2, 50, TIMBRES['sierra'], vib=(1 / 3.0 / LZ, 0.3), fijo=True), lazo=True, hi=4000, pico=0.42, piso=0.42)
simple('Zombi_viento', 'ambiente', 4.0, lambda c: cama(c, 4.0 * LZ, [(150, 800, 1, 0.25), (700, 2200, .4, 0.5)], 0.8), sr=22050, lazo=True)

# ------------------------------------------------------------------ MODOS NUEVOS (SonidoTotal; 22050 Hz como SintesisTotal)
T = dict(sr=22050, pico=0.74)


def tot(clave, fam, rango, fn, **k):
    kk = dict(T)
    kk.update(k)
    simple('Total_' + clave, fam, round((rango[0] + rango[1]) / 2, 3), fn, **kk)


def hab(c, seg, f0, f1, tim='hueco', soplo=0.4, golpe_=0.0):
    b = buf(c, seg)
    pon(b, c, 0, tono(c, seg, f0 * c.tr, f1 * c.tr, 1, 0.01, seg * 1.2, TIMBRES[tim], curva=0.7, fijo=True))
    if soplo:
        pon(b, c, 0, soplo * barrido(c, seg, f0 * 2, f1 * 2, 0.6))
    if golpe_:
        pon(b, c, 0, golpe_ * golpe(c, min(seg, 0.2), 80, 900, 0.07, 1, 90))
    return b


tot('AvisoTornado', 'aviso', (2.4, 2.8), lambda c: cama(c, 2.6, [(35, 180, 1, 0.9), (150, 420, .5, 1.7)], 0.5) * np.linspace(0.3, 1, c.n(2.6)) + 0.35 * tono(c, 2.6, 73.4, 77.8, 1, 0.3, 30, TIMBRES['sierra'], vib=(3, 0.04), fijo=True), sello=False, hi=900)
tot('AvisoHuracan', 'aviso', (2.6, 3.2), lambda c: barrido(c, 2.9, 380, 1100, 0.5, 1.0, 0.7) + 0.5 * tono(c, 2.9, D2 * c.tr, MIb * 2 * c.tr, 1, 0.4, 30, TIMBRES['corneta'], curva=2.0, fijo=True), sello=False)
tot('AvisoHelicoptero', 'aviso', (0.9, 1.3), lambda c: pon(pico1(motor(c, 1.1, 24, 12, 1.2, (60, 500), arm=(1, .8, .6, .4))) * 0.55, c, 0.1, 1.0 * frase(c, [A2, 0, A2, 0, A2], 0.12, 'radio')[:c.n(0.9)]), sello=False)
tot('AvisoEnemigo', 'aviso', (0.3, 0.6), lambda c: frase(c, [D3 * 2, MIb * 8], 0.19, 'hueco', 0.2), sello=False)
tot('AvisoCohete', 'aviso', (0.6, 0.9), lambda c: tono(c, 0.75, 700 * c.tr, 3300 * c.tr, 1, 0.02, 3, (1, .3, .1), curva=1.5, fijo=True) + 0.3 * barrido(c, 0.75, 1200, 5000, 0.4), sello=False)
tot('HabProyectil', 'ui', (0.2, 0.4), lambda c: hab(c, 0.3, 1400, 500, 'hueco', 0.5))
tot('HabZona', 'ui', (0.4, 0.7), lambda c: hab(c, 0.55, 180, 90, 'sierra', 0.3, 0.8))
tot('HabSalto', 'ui', (0.15, 0.35), lambda c: hab(c, 0.25, 300, 1200, 'suave', 0.7))
tot('HabMejora', 'ui', (0.35, 0.6), lambda c: frase(c, [D2, A2, D3], 0.13, 'suave', 0.6)[:c.n(0.475)])
tot('HabZonaPropia', 'ui', (0.45, 0.8), lambda c: hab(c, 0.625, 220, 440, 'corneta', 0.3))
tot('HabSobreEnemigo', 'ui', (0.15, 0.35), lambda c: hab(c, 0.25, 900, 300, 'sierra', 0.2, 0.5))
tot('HabCurar', 'ui', (0.4, 0.7), lambda c: frase(c, [A, D2, F2, A2], 0.12, 'suave', 0.8)[:c.n(0.55)])
tot('HabTorreta', 'ui', (0.3, 0.55), lambda c: mecanica(c, 0.425, [(0.0, 'golpe', 1), (0.1, 'desliza', .7), (0.22, 'clic', 1)]))
tot('HabTrampa', 'ui', (0.15, 0.3), lambda c: mecanica(c, 0.225, [(0.0, 'clic', 1), (0.06, 'resorte', .6)]))
tot('HabDefinitiva', 'ui', (0.8, 1.3), lambda c: pon(hab(c, 1.05, 110, 440, 'sierra', 0.5, 1.0), c, 0.5, frase(c, [D2, A2, D3], 0.14, 'corneta', 0.6) * 0.6))
tot('HabCanje', 'ui', (0.3, 0.5), lambda c: pon(hab(c, 0.4, 600, 1200, 'hueco', 0.3), c, 0.0, hab(c, 0.4, 1200, 600, 'hueco', 0.0) * 0.7))
tot('HabBarrera', 'ui', (0.4, 0.6), lambda c: pon(hab(c, 0.5, 150, 150, 'corneta', 0.2, 0.9), c, 0, modal(c, 0.5, [(530, 1), (1270, .7), (2210, .4)], 0.5, 0.4)))
tot('HabTren', 'ui', (0.9, 1.3), lambda c: motor(c, 1.1, 55, 8, 0.8, (150, 2500), golpes=0.7) * np.linspace(0.3, 1, c.n(1.1)))
tot('HabSenuelo', 'ui', (0.3, 0.5), lambda c: frase(c, [A2, F2, A2, F2], 0.085, 'hueco', 0.4)[:c.n(0.4)])
tot('HabRevelar', 'ui', (0.5, 0.8), lambda c: hab(c, 0.65, 500, 2400, 'suave', 0.2) + 0.4 * hab(c, 0.65, 750, 3600, 'suave', 0))
tot('MobaRayo', 'impacto', (0.12, 0.3), lambda c: ruido(c, 0.21, 1500, 9000, 1, 0.0005, 0.1) * (c.rng.uniform(0, 1, c.n(0.21)) > 0.3) + 0.5 * tono(c, 0.21, 2400, 700, 1, 0.001, 0.12, TIMBRES['sierra']))
tot('MobaSalto', 'ui', (0.12, 0.3), lambda c: barrido(c, 0.21, 300, 1500, 0.6, 1, 1.2))
tot('MobaCuracion', 'ui', (0.25, 0.5), lambda c: frase(c, [F2, A2, D3], 0.09, 'suave', 0.9)[:c.n(0.375)])
tot('MobaSubeNivel', 'fanfarria', (0.6, 1.0), lambda c: frase(c, [D2, F2, A2, D3], 0.16, 'corneta', 0.9)[:c.n(0.8)])
tot('MobaAnuncio', 'aviso', (0.4, 0.7), lambda c: frase(c, [A, D2], 0.24, 'corneta', 0.2)[:c.n(0.55)])
tot('MobaCompra', 'ui', (0.2, 0.4), lambda c: pon(frase(c, [A2, D3 * 2], 0.1, 'radio', 0.8)[:c.n(0.3)], c, 0, ev(c, 'clic', 0.5)))
tot('MobaCaida', 'fanfarria', (0.8, 1.2), lambda c: frase(c, [A, F, MIb, D * 0.5], 0.22, 'corneta', 0.4)[:c.n(1.0)])
tot('RtsSeleccion', 'ui', (0.04, 0.12), lambda c: nota(c, A2, 0.08, 'radio', dec=0.05))
tot('RtsOrden', 'ui', (0.08, 0.2), lambda c: frase(c, [A2, D2], 0.055, 'radio', 0.3)[:c.n(0.14)])
tot('RtsObraLista', 'ui', (0.4, 0.7), lambda c: pon(frase(c, [D2, A2], 0.2, 'radio', 0.3)[:c.n(0.55)], c, 0, ev(c, 'golpe', 0.8)))
tot('RtsUnidadLista', 'ui', (0.25, 0.45), lambda c: frase(c, [A, D2, A2], 0.1, 'radio', 0.4)[:c.n(0.35)])
tot('RtsMejoraLista', 'fanfarria', (0.6, 1.0), lambda c: frase(c, [D2, F2, A2, D3], 0.17, 'radio', 0.6)[:c.n(0.8)])
tot('RtsBaseAtacada', 'aviso', (1.0, 1.5), lambda c: np.concatenate([nota(c, f_, 0.25, 'corneta', dec=4, chasquido=0) for f_ in (D2, MIb * 2, D2, MIb * 2, D2)]))
tot('RtsEdificioPerdido', 'fanfarria', (0.8, 1.2), lambda c: pon(frase(c, [F, MIb, D * 0.5], 0.28, 'radio', 0.3)[:c.n(1.0)], c, 0, estallido(c, 0.9, 60, 0.6) * 0.6))
tot('RtsRechazo', 'ui', (0.15, 0.35), lambda c: frase(c, [MIb, MIb], 0.11, 'radio', 0.1)[:c.n(0.25)])
tot('RtsAviso', 'ui', (0.15, 0.3), lambda c: frase(c, [D3, A2], 0.1, 'radio', 0.2)[:c.n(0.225)])
tot('RtsTorreta', 'disparo', (0.08, 0.22), lambda c: disparo(c, 0.15, 170, (1500, 7000), 0.1, 0.2), drive=1.4)
tot('BanderaTomada', 'fanfarria', (0.4, 1.0), lambda c: pon(frase(c, [D2, A2], 0.28, 'corneta', 0.4)[:c.n(0.7)], c, 0.1, ev(c, 'tela', 0.6)))
tot('BanderaRobada', 'fanfarria', (0.4, 1.0), lambda c: frase(c, [MIb * 2, D2, MIb * 2], 0.2, 'corneta', 0.4)[:c.n(0.7)])
tot('BanderaCaida', 'fanfarria', (0.4, 1.0), lambda c: pon(frase(c, [A, D], 0.3, 'corneta', 0.2)[:c.n(0.7)], c, 0.35, golpe(c, 0.3, 70, 600, 0.1, 1, 80) * 0.8))
tot('BanderaDevuelta', 'fanfarria', (0.4, 1.0), lambda c: frase(c, [D, A, D2], 0.2, 'suave', 0.6)[:c.n(0.7)])
tot('BanderaCapturada', 'fanfarria', (0.9, 1.5), lambda c: pon(frase(c, [D2, F2, A2, D3, A2 * 2], 0.2, 'corneta', 0.9)[:c.n(1.2)], c, 0, redoble(c, 0.6)))
tot('BanderaCapturaEnemiga', 'fanfarria', (0.9, 1.5), lambda c: pon(frase(c, [D2, MIb * 2, A, MIb], 0.27, 'corneta', 0.4)[:c.n(1.2)], c, 0.8, golpe(c, 0.4, 50, 400, 0.2, 1, 60)))
tot('PuntoDeControl', 'ui', (0.4, 0.7), lambda c: frase(c, [A, D2, A2], 0.16, 'radio', 0.5)[:c.n(0.55)])
tot('Recalentado', 'aviso', (0.6, 1.0), lambda c: ruido(c, 0.8, 2500, 9000, 0.8, 0.02, 0.9) + pon(buf(c, 0.8), c, 0, frase(c, [MIb * 4, 0, MIb * 4], 0.12, 'hueco') * 0.6))
tot('Caida', 'fanfarria', (0.7, 1.1), lambda c: pon(tono(c, 0.9, 420, 70, 0.8, 0.01, 1.2, TIMBRES['corneta'], curva=0.7), c, 0.6, golpe(c, 0.3, 50, 500, 0.12, 1, 65)))
tot('Interaccion', 'ui', (0.2, 0.4), lambda c: pon(frase(c, [D2, A2], 0.12, 'radio', 0.3)[:c.n(0.3)], c, 0, ev(c, 'clic', 0.5)))
tot('Victoria', 'fanfarria', (1.2, 2.0), lambda c: pon(frase(c, [D2, A2, D3, F2 * 2, D3 * 2], 0.27, 'corneta', 0.9)[:c.n(1.6)], c, 0, redoble(c, 0.5)))
tot('Derrota', 'fanfarria', (1.2, 2.0), lambda c: pon(frase(c, [A, F, MIb, D * 0.5], 0.36, 'corneta', 0.6)[:c.n(1.6)], c, 1.1, golpe(c, 0.5, 45, 300, 0.25, 1, 55)))
tot('LechoCampo', 'ambiente', (7.9, 8.1), lambda c: cama(c, 8.0 * LZ, [(150, 700, 1, 0.19), (600, 2200, .3, 0.31), (2500, 6000, .08, 0.5)], 0.6), lazo=True, pico=0.14, piso=0.1)
tot('LechoSala', 'ambiente', (7.9, 8.1), lambda c: cama(c, 8.0 * LZ, [(50, 260, 1, 0.13), (250, 900, .25, 0.23)], 0.25) + 0.12 * pico1(motor(c, 8.0 * LZ, 50, 100, 0.0, (100, 300), arm=(1, 0, .4))), lazo=True, pico=0.14, piso=0.1)
