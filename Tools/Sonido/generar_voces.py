#!/usr/bin/env python3
"""Genera las voces del juego con Piper (local). Fase 4, area H. Antes, el manifiesto (que hay que decir):
  unity -batchmode -projectPath . -executeMethod SP.EditorTools.ManifiestoDeVoces.Exportar -quit   (escribe Logs/voces.tsv)
Uso:  python3 Tools/Sonido/generar_voces.py <carpeta-con-los-modelos> [--solo-faltantes]
Modelos (rhasspy/piper-voices en Hugging Face, ver Resources/Audio/Voces/CREDITOS.txt): es_ES-davefx-medium,
es_MX-ald-medium, es_ES-sharvard-medium (.onnx y .onnx.json). Necesita: pip install piper-tts numpy; ffmpeg.
Rioplatense: ninguno es argentino; se fuerza el yeismo con "sh" cambiando el fonema de ll/y."""
import glob, os, re, subprocess, sys
import numpy as np
from piper import PiperVoice, SynthesisConfig

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
AUDIO = os.path.join(RAIZ, 'Assets/_Project/Resources/Audio')
MODELOS = {'davefx': 'es_ES-davefx-medium', 'ald': 'es_MX-ald-medium', 'sharvard': 'es_ES-sharvard-medium'}
HZ = 22050

# personaje: (modelo, hablante, tono, ritmo)   tono > 1 = mas agudo; ritmo > 1 = mas lento
REPARTO = {
    'Aldana': ('davefx', None, 0.92, 1.02), 'Vega': ('ald', None, 1.05, 0.93), 'Kes': ('sharvard', 1, 1.05, 1.02),
    'Doc': ('sharvard', 1, 0.93, 1.06), 'Tadeo': ('sharvard', 0, 1.09, 0.90), 'Krell': ('davefx', None, 0.82, 1.14),
    'Narrador': ('davefx', None, 0.97, 1.08), 'Ines': ('sharvard', 1, 1.00, 1.00), 'Vera': ('sharvard', 1, 0.97, 0.96),
    'Tano': ('ald', None, 0.93, 0.96), 'Elias': ('sharvard', 0, 0.87, 1.08), 'Malena': ('sharvard', 1, 1.11, 0.97),
    'Aviso': ('sharvard', 1, 0.95, 0.94), 'Instructor': ('davefx', None, 0.95, 0.96), 'Soldado': ('ald', None, 0.97, 0.90), 'Soldado2': ('sharvard', 0, 0.95, 0.90),
}


def textos():
    """El manifiesto que arma el proyecto (SP.EditorTools.ManifiestoDeVoces.Exportar): ruta, personaje, radio, maximo, texto."""
    for linea in open(os.path.join(RAIZ, 'Logs/voces.tsv'), encoding='utf-8'):
        ruta, personaje, radio, maximo, texto = linea.rstrip('\n').split('\t')
        yield ruta, personaje, texto, radio == '1', float(maximo) or None


ARREGLOS = {  # palabras que en el codigo van sin tilde: sin ella la voz acentua mal
    'volvio': 'volvió', 'salto': 'saltó', 'revento': 'reventó', 'llamo': 'llamó', 'subio': 'subió', 'vacio': 'vació', 'cayo': 'cayó',
    'porton': 'portón', 'galpon': 'galpón', 'corto': 'cortó', 'presion': 'presión', 'ultima': 'última', 'ultimo': 'último',
    'helicoptero': 'helicóptero', 'artilleria': 'artillería', 'posicion': 'posición', 'municion': 'munición', 'vehiculo': 'vehículo',
    'proximo': 'próximo', 'cuna': 'cuña', 'cuadricula': 'cuadrícula', 'smg': 'subfusil', 'sniper': 'francotirador', 'heavy': 'ametralladora pesada', 'shotgun': 'escopeta',
    'rocket': 'lanzacohetes', 'pistol': 'pistola', 'rifle': 'fusil', 'line': 'línea', 'wedge': 'cuña', 'column': 'columna', 'metros': 'metros', 'max': 'máximo', 'esta': 'está', 'estan': 'están', 'aqui': 'aquí', 'mas': 'más', 'metodo': 'método', 'boton': 'botón',
    'extraccion': 'extracción', 'operacion': 'operación', 'refugiense': 'refúgiense', 'capitulo': 'capítulo',
}


def hablado(t):
    if re.fullmatch(r'\s*([WASD]\s*)+', t):   # teclas sueltas: se deletrean
        return ', '.join({'W': 'doble ve', 'A': 'a', 'S': 'ese', 'D': 'de'}[c] for c in t if c.strip())
    t = re.sub(r'^VERA:\s*', '', t).replace('·', '.').replace('\n', ' ')
    t = re.sub(r'\[([^\]]*)\]', lambda m: 'la tecla ' + {'Ñ': 'eñe', 'Y': 'i griega'}.get(m.group(1), m.group(1).lower()), t)
    letras = [c for c in t if c.isalpha()]
    mayus = letras and sum(c.isupper() for c in letras) > 0.7 * len(letras)
    if mayus:
        t = t.lower()
    t = re.sub(r'\b(\w+)\b', lambda m: ARREGLOS.get(m.group(1).lower(), m.group(1)), t)
    t = re.sub(r'\bm\b(?=\s*[\(\)·]|\s*$)', 'metros', t)
    t = re.sub(r'\bs\b(?=\s*[:\)·]|\s*$)', 'segundos', t)
    t = t.replace('Cmte.', 'comandante').replace('Sgto.', 'sargento').replace('...', ', ')
    return re.sub(r'\s+', ' ', t).strip(' ,')


voces = {}


def fonemas_rioplatenses(v, texto):
    fr = v.phonemize(texto)
    for frase in fr:
        junto = ''.join(frase).replace('ɟʝ', 'ʃ').replace('ʝ', 'ʃ').replace('ʎ', 'ʃ').replace('θ', 's')
        yield list(junto)


def sintetizar(carpeta_modelos, personaje, texto, ritmo_extra=1.0):
    modelo, hablante, tono, ritmo = REPARTO[personaje]
    v = voces.get(modelo)
    if v is None:
        v = voces[modelo] = PiperVoice.load(os.path.join(carpeta_modelos, MODELOS[modelo] + '.onnx'))
    cfg = SynthesisConfig(speaker_id=hablante, length_scale=ritmo * ritmo_extra * tono, noise_scale=0.55, noise_w_scale=0.7)
    trozos = []
    for f in fonemas_rioplatenses(v, texto):
        a = v.phoneme_ids_to_audio(v.phonemes_to_ids(f), cfg)
        trozos.append(np.asarray(a[0] if isinstance(a, tuple) else a, dtype=np.float32))
        trozos.append(np.zeros(int(0.12 * v.config.sample_rate), np.float32))
    x = np.concatenate(trozos[:-1])
    sr = v.config.sample_rate
    # tono: remuestrear (cambia tambien el timbre, que ayuda a separar personajes); la duracion ya se compenso arriba
    n = int(len(x) / tono * HZ / sr)
    return np.interp(np.linspace(0, len(x) - 1, n), np.arange(len(x)), x).astype(np.float32)


def radio(x):
    f = np.fft.rfft(x)
    hz = np.fft.rfftfreq(len(x), 1 / HZ)
    f *= np.clip((hz - 250) / 150, 0, 1) * np.clip((3900 - hz) / 600, 0, 1)
    y = np.fft.irfft(f, len(x))
    y = np.tanh(2.2 * y / (np.max(np.abs(y)) + 1e-9))
    ruido = np.random.default_rng(len(x)).standard_normal(len(x)) * 0.006
    return (y + ruido).astype(np.float32)


def nivelar(x):
    activo = x[np.abs(x) > 0.02 * np.max(np.abs(x))]
    g = 10 ** (-18 / 20) / (np.sqrt(np.mean(activo ** 2)) + 1e-9)
    x = x * min(g, 0.84 / (np.max(np.abs(x)) + 1e-9))
    n = int(0.008 * HZ)
    x[:n] *= np.linspace(0, 1, n)
    x[-n:] *= np.linspace(1, 0, n)
    return x


def guardar(x, ruta):
    os.makedirs(os.path.dirname(ruta), exist_ok=True)
    subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'f32le', '-ar', str(HZ), '-ac', '1', '-i', '-',
                    '-c:a', 'libvorbis', '-q:a', '1', ruta], input=x.astype('<f4').tobytes(), check=True)


def recortar(x):
    """Sin silencio en las puntas: las piezas se encadenan."""
    fuerte = np.nonzero(np.abs(x) > 0.02 * np.max(np.abs(x)))[0]
    if not len(fuerte):
        return x
    return x[max(0, fuerte[0] - int(0.015 * HZ)):fuerte[-1] + int(0.05 * HZ)]


def main():
    modelos, faltantes = sys.argv[1], '--solo-faltantes' in sys.argv
    anterior = {}
    tsv = os.path.join(AUDIO, 'Voces', 'lista.tsv')
    if os.path.exists(tsv):
        for linea in open(tsv, encoding='utf-8').read().split('\n')[1:]:
            c = linea.split('\t')
            if len(c) == 4:
                anterior[c[0]] = c
    lista, total, largos, hechas, nuevas = [], 0.0, [], set(), 0
    for ruta_rel, quien, texto, es_radio, maximo in textos():
        ruta = os.path.join(AUDIO, ruta_rel + '.ogg')
        hechas.add(os.path.normpath(ruta))
        previa = anterior.get(ruta_rel)
        # se conserva lo que ya dice exactamente ese texto con ese personaje
        if faltantes and previa and previa[1] == quien and previa[3] == texto and os.path.exists(ruta):
            lista.append('\t'.join(previa))
            total += float(previa[2])
            continue
        dicho = hablado(texto) or texto
        x = sintetizar(modelos, quien, dicho)
        factor = 1.0
        for _ in range(3):   # que entre en su toma: se acelera (la duracion no baja en proporcion, por eso se repite)
            if not maximo or len(x) / HZ <= maximo or factor <= 0.5:
                break
            factor = max(0.5, factor * maximo / (len(x) / HZ) * 0.98)
            x = sintetizar(modelos, quien, dicho, factor)
        x = recortar(x)
        if maximo and len(x) / HZ > maximo + 0.2:
            largos.append(f'{ruta_rel}: {len(x) / HZ:.1f} s para {maximo} s')
        guardar(nivelar(radio(x) if es_radio else x), ruta)
        total += len(x) / HZ
        nuevas += 1
        lista.append(f'{ruta_rel}\t{quien}\t{len(x) / HZ:.2f}\t{texto}')
    # lo que ya no dice nadie se borra (solo voces generadas: las grabaciones de zombis van en subcarpetas)
    viejas = 0
    for patron in ('Voces/*.ogg', 'Historia/*.ogg', 'Cine/*.ogg', 'Zombis/*.ogg'):
        for f in glob.glob(os.path.join(AUDIO, patron)):
            if os.path.normpath(f) not in hechas:
                os.remove(f)
                if os.path.exists(f + '.meta'):
                    os.remove(f + '.meta')
                viejas += 1
    with open(tsv, 'w', encoding='utf-8', newline='\n') as f:
        f.write('archivo\tpersonaje\tsegundos\ttexto\n' + '\n'.join(lista) + '\n')
    # la tabla que usa el juego: en web no se puede leer la duracion de un clip hasta que cargo
    with open(os.path.join(AUDIO, 'Voces', 'duraciones.txt'), 'w', encoding='utf-8', newline='\n') as f:
        f.write(''.join(f"{c[0]}\t{c[2]}\n" for c in (linea.split('\t') for linea in lista)))
    print(len(lista), 'voces,', nuevas, 'nuevas,', viejas, 'borradas,', round(total), 's;', len(largos), 'no entran en su toma')
    print('\n'.join(largos))


if __name__ == '__main__':
    main()
