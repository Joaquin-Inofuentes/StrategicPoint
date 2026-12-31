# Banco de sintesis propio de StrategicPoint (sub37). Solo numpy: nada grabado, nada de terceros.
# Cada sonido se arma con capas (ruido de banda, tonos con barrido, modos metalicos, voz por formantes),
# envolventes, filtros por FFT, saturacion y convolucion con respuestas generadas aca mismo.
import numpy as np, zlib

ESCALA = [293.66, 349.23, 392.0, 440.0, 523.25, 587.33, 698.46, 783.99, 880.0, 1046.5, 1174.66]  # re dorico (re fa sol la do)


class C:
    """Contexto de UNA variante: frecuencia de muestreo, azar propio y ejes de variacion."""

    def __init__(s, clave, v, sr):
        s.clave, s.v, s.sr = clave, v, sr
        s.rng = np.random.default_rng((zlib.crc32(clave.encode()) * 16 + v) & 0x7FFFFFFF)
        cero = v == 0
        s.tilt = 0.0 if cero else float(s.rng.uniform(-2.5, 2.5))       # dB por octava alrededor de 1 kHz
        s.drive = 1.0 if cero else float(2 ** s.rng.uniform(-0.7, 0.7))  # saturacion relativa
        s.tr = 1.0 if cero else float(2 ** (s.rng.choice([-2, -1, 0, 0, 1, 2, 3]) / 12))  # transporte de lo tonal
        s.largo = 1.0 if cero else float(2 ** s.rng.uniform(-0.3, 0.3))  # escala de caidas
        s.sello = 0.14 if cero else float(s.rng.uniform(0.05, 0.3))      # reflexiones tempranas de la casa

    def j(s, x, e=0.12):  # variacion multiplicativa de +-e octavas (la variante 0 es la receta tal cual)
        return x if s.v == 0 else x * 2 ** (s.rng.uniform(-1, 1) * e)

    def a(s, x):  # balance de capas
        return s.j(x, 0.4)

    def n(s, seg):
        return max(1, int(round(seg * s.sr)))


def buf(c, seg):
    return np.zeros(c.n(seg))


def pon(b, c, t0, x):
    i = int(round(t0 * c.sr))
    if i >= len(b):
        return b
    m = min(len(x), len(b) - i)
    b[i:i + m] += x[:m]
    return b


def env(c, n, atk, dec, hold=0.0):
    t = np.arange(n) / c.sr
    e = np.minimum(1.0, t / max(atk, 1e-5))
    return e * np.exp(-6.9 * np.maximum(0.0, t - atk - hold) / max(dec * c.largo, 1e-4))


def campana(c, n, pot=1.0):  # envolvente de arco (entra y sale)
    return np.clip(np.sin(np.pi * np.arange(n) / max(1, n - 1)), 0.0, 1.0) ** pot


def filt(c, x, lo=0.0, hi=0.0, orden=4):
    X = np.fft.rfft(x)
    f = np.fft.rfftfreq(len(x), 1.0 / c.sr)
    f[0] = 1e-3
    g = np.ones_like(f)
    if lo > 0:
        g *= 1.0 / np.sqrt(1.0 + (lo / f) ** (2 * orden))
    if hi > 0:
        g *= 1.0 / np.sqrt(1.0 + (f / hi) ** (2 * orden))
    return np.fft.irfft(X * g, len(x))


def pico1(x):
    return x / (np.abs(x).max() + 1e-12)


def ruido(c, seg, lo, hi, amp=1.0, atk=0.001, dec=0.1, hold=0.0, orden=4):
    n = c.n(seg)
    x = pico1(filt(c, c.rng.standard_normal(n), c.j(lo), c.j(hi), orden))
    return c.a(amp) * x * env(c, n, atk, c.j(dec, 0.25), hold)


def ruido_plano(c, seg, lo, hi, amp=1.0, orden=4):  # sin envolvente (para lazos y barridos)
    n = c.n(seg)
    return amp * pico1(filt(c, c.rng.standard_normal(n), lo, hi, orden))


def tono(c, seg, f0, f1=None, amp=1.0, atk=0.002, dec=0.1, arm=(1.0,), curva=1.0, hold=0.0, vib=None, fijo=False):
    n = c.n(seg)
    t = np.arange(n) / c.sr
    k = 1.0 if fijo else c.j(1.0, 0.1)
    f1 = f0 if f1 is None else f1
    f = f0 * k * (f1 / f0) ** ((t / max(seg, 1e-6)) ** curva)
    if vib:
        f = f * (1.0 + vib[1] * np.sin(2 * np.pi * vib[0] * t))
    ph = 2 * np.pi * np.cumsum(f) / c.sr
    x = np.zeros(n)
    for i, a_ in enumerate(arm):
        if a_ and (i + 1) * max(f0, f1) * k < c.sr * 0.45:
            x += a_ * np.sin((i + 1) * ph)
    return (amp if fijo else c.a(amp)) * x * env(c, n, atk, dec if fijo else c.j(dec, 0.25), hold)


def modal(c, seg, parciales, amp=1.0, dec=0.2, atk=0.0004):
    """Golpe de metal/vidrio: suma de parciales inarmonicos, cada uno con su caida."""
    n = c.n(seg)
    t = np.arange(n) / c.sr
    x = np.zeros(n)
    kk = c.j(1.0, 0.1)
    for p in parciales:
        f, a_ = p[0] * kk * c.j(1.0, 0.03), p[1]
        d = dec * (p[2] if len(p) > 2 else 1.0) * c.largo
        if f < c.sr * 0.45:
            x += a_ * np.sin(2 * np.pi * f * t + c.rng.uniform(0, 6.28)) * np.exp(-6.9 * t / d)
    return c.a(amp) * x * np.minimum(1.0, t / atk)


def clic(c, amp=1.0, lo=1500, hi=9000, ms=1.5):
    return ruido(c, ms / 1000.0 * 4, lo, hi, amp, 0.0002, ms / 1000.0)


TIMBRES = {
    'radio': (1, 0, .33, 0, .2, 0, .14, 0, .1),      # onda casi cuadrada: el "equipo de campaña"
    'suave': (1, .25, .08),
    'corneta': (1, .7, .5, .38, .28, .2, .14, .1),
    'hueco': (1, 0, .12),
    'sierra': (1, .5, .33, .25, .2, .17, .14, .12, .11, .1),
}


def nota(c, f, seg, timbre='radio', amp=1.0, atk=0.004, dec=None, fijo=False, chasquido=0.12):
    """Nota de la interfaz: dos osciladores desafinados 7 cents, banda de radio y un chasquido de portadora."""
    tr = 1.0 if fijo else c.tr
    arm = TIMBRES[timbre]
    dec = seg * 1.1 if dec is None else dec
    x = tono(c, seg, f * tr, None, 1.0, atk, dec, arm, fijo=True)
    x += 0.6 * tono(c, seg, f * tr * 1.004, None, 1.0, atk, dec, arm, fijo=True)
    if timbre == 'radio':
        x = filt(c, x, 320, 3600, 2)
    if chasquido:
        x[:c.n(0.006)] += chasquido * ruido(c, 0.006, 1800, 6000, 1.0, 0.0003, 0.004)[:c.n(0.006)]
    return amp * pico1(x)


def frase(c, notas, seg=0.09, timbre='radio', solape=0.3, amp=1.0, dec=None, fijo=False):
    """Varias notas seguidas; 0 = silencio. Devuelve el tramo completo."""
    total = seg * len(notas) + seg * solape + 0.02
    b = buf(c, total)
    for i, f in enumerate(notas):
        if f:
            pon(b, c, i * seg, nota(c, f, seg * (1 + solape), timbre, amp, dec=dec, fijo=fijo))
    return b


def voz(c, seg, f0s, formantes, aspero=0.2, aire=0.1, vib=(5.5, 0.02), amp=1.0, atk=0.03, sal=0.08, armonicos=36, caida=1.0):
    """Voz por formantes (aditiva): fuente glotal con barrido de tono, aspereza por subarmonico y aire."""
    n = c.n(seg)
    t = np.arange(n) / c.sr
    pts = np.linspace(0, seg, len(f0s))
    f0 = np.interp(t, pts, np.array(f0s, float)) * c.j(1.0, 0.12)
    # temblor: ruido lento sobre el tono
    lento = np.interp(t, np.linspace(0, seg, max(4, int(seg * 40))), c.rng.standard_normal(max(4, int(seg * 40))))
    f0 = f0 * (1 + vib[1] * np.sin(2 * np.pi * vib[0] * t) + 0.04 * aspero * lento)
    ph = 2 * np.pi * np.cumsum(f0) / c.sr
    fs = [(c.j(F, 0.06), B, G) for (F, B, G) in formantes]
    x = np.zeros(n)
    for k in range(1, armonicos + 1):
        fk = k * f0
        if fk.min() > c.sr * 0.45:
            break
        g = np.zeros(n)
        for (F, B, G) in fs:
            g += G / (1.0 + ((fk - F) / B) ** 2)
        g[fk > c.sr * 0.45] = 0
        x += g * np.sin(k * ph) / k ** (0.6 * caida)
    if aspero:
        sub = 0.5 + 0.5 * np.sin(ph / 2.0)                      # subarmonico: voz rota
        gran = 1.0 + aspero * 0.6 * np.sign(np.sin(2 * np.pi * c.j(31.0) * t + 1.3 * lento))  # fritura
        x *= (1 - aspero) + aspero * sub
        x *= gran
    x = pico1(x)
    if aire:
        r = c.rng.standard_normal(n)
        ra = np.zeros(n)
        for (F, B, G) in fs:
            ra += G * pico1(filt(c, r, F - B, F + B, 2))
        x += aire * pico1(ra)
    e = np.minimum(1, t / atk) * np.minimum(1, (seg - t) / sal)
    return c.a(amp) * pico1(x * np.clip(e, 0, 1))


def sat(x, drive):
    return np.tanh(drive * x) / np.tanh(drive)


def conv(x, ir):
    n = len(x) + len(ir) - 1
    m = 1 << (n - 1).bit_length()
    return np.fft.irfft(np.fft.rfft(x, m) * np.fft.rfft(ir, m), m)[:n]


def respuesta_sello(c):
    """Reflexiones tempranas 'de la casa' (chapa y hormigon cerca): tres rebotes apagados. Generada, no grabada."""
    ir = np.zeros(c.n(0.045))
    ir[0] = 1.0
    for ms, g in ((7.3, .5), (13.1, -.36), (23.9, .24), (37.0, -.12)):
        ir[c.n(ms / 1000.0 * c.j(1.0, 0.2))] += g
    cola = c.rng.standard_normal(len(ir)) * np.exp(-np.arange(len(ir)) / (0.012 * c.sr)) * 0.08
    return ir + filt(c, cola, 300, 4500, 2)


def lazo(c, x, cruce=0.12):
    """Cierra un lazo sin costura: funde la cola sobre la cabeza y arranca en el cruce por cero mas quieto."""
    n = len(x)
    m = int(n * cruce)
    y = x[:n - m].copy()
    w = np.linspace(0, np.pi / 2, m)
    y[:m] = x[:m] * np.sin(w) + x[n - m:] * np.cos(w)
    y -= y.mean()
    z = np.where(np.diff(np.signbit(y)))[0]
    if len(z):
        pend = np.abs(y[(z + 1) % len(y)] - y[z])
        y = np.roll(y, -int(z[np.argmin(pend)] + 1))
    return y


def cerrar(c, x, pico=0.89, drive=0.0, lo=25.0, hi=0.0, sello=True, es_lazo=False, fundido=0.006):
    """Terminacion comun: inclinacion espectral de la variante, saturacion, sello, sin continua, sin clic, pico fijo."""
    x = np.asarray(x, float)
    if c.tilt:
        X = np.fft.rfft(x)
        f = np.fft.rfftfreq(len(x), 1.0 / c.sr)
        f[0] = 20.0
        X *= 10 ** (c.tilt * np.log2(np.clip(f, 60, 12000) / 1000.0) / 20.0)
        x = np.fft.irfft(X, len(x))
    x = filt(c, x, lo, hi, 2) if not es_lazo else x
    x = pico1(x)
    if drive:
        x = sat(x, drive * c.drive)
    if sello and not es_lazo:
        n = len(x)
        x = (1 - c.sello) * x + c.sello * pico1(conv(x, respuesta_sello(c))[:n])
    if es_lazo:
        x = lazo(c, x)
    else:
        x = x - x.mean()
        m = min(len(x) // 4, c.n(fundido))
        x[-m:] *= np.linspace(1, 0, m) ** 2
        m0 = min(len(x) // 8, c.n(0.0008))
        x[:m0] *= np.linspace(0, 1, m0)
        x = x - x.mean() * 0   # la media ya es ~0; no se vuelve a quitar para no levantar los bordes
    return pico * pico1(x)
