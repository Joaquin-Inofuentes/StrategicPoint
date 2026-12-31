#!/usr/bin/env python3
# Genera las 10 variantes de cada sonido, las mide, elige y escribe:
#   Assets/_Project/Resources/Audio/Propio/<Clave>/vNN/<Clave>.wav   (mono, 16 bits)
#   Assets/_Project/Resources/Audio/Propio/indice.txt                (clave|familia|elegidas|medidas por variante)
#   Docs/FASE_TOTAL/sub/sub37_medidas.tsv                            (todas las medidas y el puntaje)
# Uso: python3 Tools/Sonido/generar_sonidos.py [filtro_de_clave]     (determinista: mismo codigo -> mismos archivos)
# CRITERIO DE ELECCION (medido, NADIE lo escucho): ver puntuar().
import os, sys, wave
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from dsp import C, cerrar
from recetas import R

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
SAL = os.path.join(RAIZ, 'Assets/_Project/Resources/Audio/Propio')
VARIANTES = 10

# familia: sonoridad momentanea objetivo (LUFS aprox.), tope de energia en la banda de la voz (1-4 kHz), cuantas elegidas rotan
FAM = {
    'disparo':   (-13.0, 0.55, 1), 'explosion': (-11.0, 0.35, 1), 'impacto': (-17.0, 0.60, 3), 'paso': (-25.0, 0.50, 4),
    'cuerpo':    (-22.0, 0.50, 1), 'cuchillo':  (-18.0, 0.55, 1), 'mecanico': (-21.0, 0.60, 1), 'ui': (-22.0, 0.70, 1),
    'aviso':     (-16.0, 0.75, 1), 'fanfarria': (-17.0, 0.65, 1), 'voz': (-17.0, 0.80, 3), 'zombi': (-16.0, 0.70, 3),
    'motor':     (-21.0, 0.40, 1), 'ambiente':  (-27.0, 0.30, 1),
}
# sonidos que NO rotan aunque su familia rote (su prueba o su uso pide un solo clip)
UNA_SOLA = {'ImpactMetal', 'ImpactDirt', 'ImpactStone', 'Zombi_grito', 'Zombi_caida', 'Zombi_revienta', 'Zombi_salto', 'RadioOficial', 'LadridoCorto', 'Death'}


def k_ponderar(x, sr):
    """Ponderacion K de BS.1770 aproximada en frecuencia: pasa-altos de 38 Hz y realce de +4 dB sobre ~1,7 kHz."""
    X = np.fft.rfft(x)
    f = np.fft.rfftfreq(len(x), 1.0 / sr)
    f[0] = 1e-3
    hp = 1.0 / np.sqrt(1.0 + (38.0 / f) ** 4)
    g = 10 ** (4.0 / 20.0)
    sh = np.sqrt((1.0 + (g * f / 1681.0) ** 2) / (1.0 + (f / 1681.0) ** 2))
    return np.fft.irfft(X * hp * sh, len(x))


def medir(x, sr):
    n = len(x)
    pico = float(np.abs(x).max()) + 1e-12
    y = k_ponderar(np.concatenate([x, np.zeros(max(0, int(0.4 * sr) - n))]), sr)
    v = int(0.4 * sr)
    cs = np.concatenate([[0.0], np.cumsum(y * y)])
    paso = max(1, int(0.05 * sr))
    ms = (cs[v::paso] - cs[:-v:paso]) / v if len(cs) > v else np.array([cs[-1] / v])
    lmom = -0.691 + 10 * np.log10(ms.max() + 1e-12)                       # sonoridad momentanea maxima (400 ms)
    lint = -0.691 + 10 * np.log10(np.mean(y[:n] ** 2) + 1e-12)            # integrada sin puerta
    P = np.abs(np.fft.rfft(x)) ** 2
    f = np.fft.rfftfreq(n, 1.0 / sr)
    tot = P.sum() + 1e-20
    cent = float((P * f).sum() / tot)
    banda = lambda a, b: float(P[(f >= a) & (f < b)].sum() / tot)
    e = np.abs(x)
    act = np.where(e > pico * 10 ** (-40 / 20.0))[0]
    dur = (act[-1] - act[0] + 1) / sr if len(act) else 0.0
    rms = float(np.sqrt(np.mean(x * x)) + 1e-12)
    return dict(pico_db=20 * np.log10(pico), lmom=float(lmom), lint=float(lint), cent=cent, sub=banda(0, 120), grave=banda(120, 500),
                voz=banda(1000, 4000), agudo=banda(6000, sr), dur=float(dur), cresta=float(20 * np.log10(pico / rms)), dc=float(x.mean()))


def puntuar(ms, fam):
    """Menor = mejor. La mas equilibrada del lote: distancia a la MEDIANA de las diez en sonoridad (a pico igual), centroide y
    duracion efectiva; se castiga pasarse del tope de energia en 1-4 kHz (donde vive la voz y la radio) y, en golpes, se
    premia el factor de cresta (pegada). Todo sale de medidas: ninguna persona escucho las variantes."""
    _, vmax, _ = FAM[fam]
    med = lambda k: float(np.median([m[k] for m in ms]))
    mL, mC, mD, mK = med('lmom'), med('cent'), med('dur'), med('cresta')
    golpe = fam in ('disparo', 'explosion', 'impacto', 'paso', 'cuchillo', 'mecanico')
    out = []
    for m in ms:
        p = abs(m['lmom'] - mL) / 3.0 + abs(np.log2(max(m['cent'], 1) / max(mC, 1))) / 0.5 + abs(np.log2(max(m['dur'], 1e-3) / max(mD, 1e-3))) / 0.5
        p += max(0.0, m['voz'] - vmax) * 6.0
        if golpe:
            p -= (m['cresta'] - mK) / 6.0
        out.append(float(p))
    return out


def escribir_wav(ruta, x, sr):
    os.makedirs(os.path.dirname(ruta), exist_ok=True)
    d = np.clip(np.round(x * 32767.0), -32767, 32767).astype('<i2')
    with wave.open(ruta, 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(sr); w.writeframes(d.tobytes())


def main():
    filtro = sys.argv[1] if len(sys.argv) > 1 else ''
    filas, indice = [], []
    for clave in R:
        r = R[clave]
        if filtro and filtro not in clave:
            continue
        fam = r['fam']
        objetivo, _, rota = FAM[fam]
        xs = []
        for v in range(VARIANTES):
            c = C(clave, v, r['sr'])
            x = np.asarray(r['fn'](c), float)
            n = int(round(r['seg'] * r['sr'] / (0.88 if r['lazo'] else 1.0)))
            x = np.concatenate([x, np.zeros(max(0, n - len(x)))])[:n]
            x = cerrar(c, x, 1.0, r['drive'], r['lo'], r['hi'], r['sello'], r['lazo'])
            if not np.all(np.isfinite(x)):
                raise SystemExit(clave + ': muestras no finitas')
            xs.append(x)
        ms = [medir(x, r['sr']) for x in xs]
        ps = puntuar(ms, fam)
        orden = [i for i in np.argsort(ps) if r['valida'] is None or r['valida'](xs[i], r['sr'])]
        if not orden:
            raise SystemExit(clave + ': ninguna variante cumple la condicion de su prueba')
        cuantas = 1 if clave in UNA_SOLA or clave.startswith('Total_') else rota
        elegidas = [int(i) + 1 for i in orden[:cuantas]]
        # nivel: todas a la sonoridad de la familia, con el pico entre 0,3 y el tope del sonido
        for v, (x, m) in enumerate(zip(xs, ms)):
            g = 10 ** ((objetivo - m['lmom']) / 20.0)
            g = float(np.clip(g, r['piso'], r['pico']))
            y = x * g
            m2 = medir(y, r['sr'])
            m2['p'] = ps[v]
            escribir_wav(os.path.join(SAL, clave, 'v%02d' % (v + 1), clave + '.wav'), y, r['sr'])
            filas.append((clave, fam, v + 1, 'SI' if v + 1 in elegidas else '', m2))
            ms[v] = m2
        indice.append('%s|%s|%s|%s' % (clave, fam, ','.join(map(str, elegidas)),
                                        ';'.join('%.1f/%.1f/%d/%.2f' % (m['lmom'], m['pico_db'], round(m['cent']), m['dur']) for m in ms)))
        print('%-28s %-10s elegida %-8s Lmom %6.1f pico %5.1f cent %5d dur %.2f' % (clave, fam, elegidas, ms[elegidas[0] - 1]['lmom'], ms[elegidas[0] - 1]['pico_db'], ms[elegidas[0] - 1]['cent'], ms[elegidas[0] - 1]['dur']))
    if filtro:
        return
    with open(os.path.join(SAL, 'indice.txt'), 'w', newline='\n') as f:
        f.write('# clave|familia|elegidas (1..10; 0 = sonido anterior)|por variante: sonoridad momentanea LUFS/pico dBFS/centroide Hz/duracion s\n')
        f.write('\n'.join(indice) + '\n')
    with open(os.path.join(RAIZ, 'Docs/FASE_TOTAL/sub/sub37_medidas.tsv'), 'w', newline='\n') as f:
        f.write('clave\tfamilia\tvariante\telegida\tsonoridad_mom_LUFS\tsonoridad_int_LUFS\tpico_dBFS\tcentroide_Hz\tdur_s\tcresta_dB\tsub<120\tgrave120-500\tvoz1k-4k\tagudo>6k\tcontinua\tpuntaje\n')
        for (clave, fam, v, el, m) in filas:
            f.write('%s\t%s\t%d\t%s\t%.2f\t%.2f\t%.2f\t%d\t%.3f\t%.1f\t%.3f\t%.3f\t%.3f\t%.3f\t%.5f\t%.3f\n' % (
                clave, fam, v, el, m['lmom'], m['lint'], m['pico_db'], round(m['cent']), m['dur'], m['cresta'], m['sub'], m['grave'], m['voz'], m['agudo'], m['dc'], m['p']))
    print('%d sonidos x %d variantes' % (len(indice), VARIANTES))


if __name__ == '__main__':
    main()
