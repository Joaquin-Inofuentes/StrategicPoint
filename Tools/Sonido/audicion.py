#!/usr/bin/env python3
# Arma UNA pista con la variante elegida de cada sonido (22.050 Hz, mono) y su indice de tiempos, para escuchar fuera del juego.
# Los lazos largos se recortan a 3 s. Escribe Docs/FASE_TOTAL/sub/sub37_audicion.wav y .txt.
import os, wave, numpy as np
RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
P = RAIZ + '/Assets/_Project/Resources/Audio/Propio'
SR = 22050
pista, lineas, t = [], [], 0.0
for l in open(P + '/indice.txt', encoding='utf-8'):
    if not l.strip() or l.startswith('#'): continue
    clave, fam, eleg = l.strip().split('|')[:3]
    v = int(eleg.split(',')[0])
    w = wave.open('%s/%s/v%02d/%s.wav' % (P, clave, v, clave))
    x = np.frombuffer(w.readframes(w.getnframes()), '<i2').astype(float) / 32768.0
    sr = w.getframerate()
    if sr != SR:
        x = np.interp(np.arange(0, len(x), sr / SR), np.arange(len(x)), x)
    if len(x) > 3 * SR:
        x = x[:3 * SR]; x[-2205:] *= np.linspace(1, 0, 2205)
    lineas.append('%7.2f s  %-28s %-10s v%02d' % (t, clave, fam, v))
    pista += [x, np.zeros(int(0.35 * SR))]
    t += len(x) / SR + 0.35
d = np.concatenate(pista)
with wave.open(RAIZ + '/Docs/FASE_TOTAL/sub/sub37_audicion.wav', 'wb') as w:
    w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes(np.round(d * 32767).astype('<i2').tobytes())
open(RAIZ + '/Docs/FASE_TOTAL/sub/sub37_audicion.txt', 'w', newline='\n', encoding='utf-8').write(
    'Audicion de las variantes elegidas (sub37). Nadie las escucho: es para que las escuches vos.\n' + '\n'.join(lineas) + '\n')
print('%.1f s' % t)
