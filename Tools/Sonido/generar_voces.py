#!/usr/bin/env python3
"""Genera las voces del juego con Piper (local) a partir de los textos del codigo. Fase 4, area H.
Uso:  python3 Tools/Sonido/generar_voces.py <carpeta-con-los-modelos> [--solo-faltantes]
Modelos (rhasspy/piper-voices en Hugging Face, ver Resources/Audio/Voces/CREDITOS.txt): es_ES-davefx-medium,
es_MX-ald-medium, es_ES-sharvard-medium (.onnx y .onnx.json). Necesita: pip install piper-tts numpy; ffmpeg.
Rioplatense: ninguno es argentino; se fuerza el yeismo con "sh" cambiando el fonema de ll/y."""
import glob, os, re, subprocess, sys
import numpy as np
from piper import PiperVoice, SynthesisConfig

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
S = os.path.join(RAIZ, 'Assets/_Project/Scripts')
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
ORDENES = ['Entendido.', 'Voy.', 'Listo, jefe.', 'En camino.', 'Recibido.', 'Dale, voy.']


def clave(texto):
    """La misma clave que SP.Sonido.VocesGrabadas.Clave: FNV-1a de 32 bits sobre las letras y numeros."""
    h = 2166136261
    for c in texto.lower():
        if c.isalnum():
            for b in c.encode('utf-8'):
                h = ((h ^ b) * 16777619) & 0xffffffff
    return 'v_%08x' % h


def leer(ruta):
    return open(os.path.join(S, ruta), encoding='utf-8').read()


def cadena(s):
    return s.replace('\\n', ' ').replace('\\"', '"')


Q = r'"((?:[^"\\]|\\.)*)"'


def quien_de(nombre, texto):
    n = nombre.upper()
    for trozo, p in (('ALDANA', 'Aldana'), ('VEGA', 'Vega'), ('KES', 'Kes'), ('DOC', 'Doc'), ('TADEO', 'Tadeo'), ('KRELL', 'Krell'),
                     ('IN', 'Ines'), ('VERA', 'Vera'), ('TANO', 'Tano'), ('EL', 'Elias'), ('MALENA', 'Malena')):
        if trozo in n:
            return p
    return 'Vera' if texto.startswith('VERA:') else 'Narrador'


def textos():
    """(carpeta, nombre, personaje, texto, radio, maximo de segundos o None)."""
    r = []
    g = leer('Historia/GuionDeCampana.cs')
    for bloque in g.split('new CapituloDeCampana')[1:]:
        cap = re.search(r'Id = "(\w+)"', bloque).group(1)
        for momento, letra in (('Antes', 'a'), ('Despues', 'd')):
            m = re.search(r'\b%s = new\[\]\s*\{(.*?)\n\s*\},' % momento, bloque, re.S)
            for i, (t, quien, texto) in enumerate(re.findall(r'\b([LR])\(Quien\.(\w+), ' + Q, m.group(1) if m else '')):
                r.append(('Historia', f'{cap}_{letra}{i + 1}', quien, cadena(texto), t == 'R', None))
        for quien, texto in re.findall(r'new Aviso\([^,]+, [^,]+, Quien\.(\w+), ' + Q + r'\)', bloque):
            r.append(('Voces', None, quien, cadena(texto), True, None))
    for f in glob.glob(S + '/Zombis/**/Historia*.cs', recursive=True):
        for m in re.finditer(r'new Toma\("(\w+)", ([\d.]+)f,.*?' + Q + r',\s*' + Q + r'\)', open(f, encoding='utf-8').read(), re.S):
            vid, seg, quien, texto = m.groups()
            r.append(('Zombis', vid, quien_de(quien, texto) if quien else 'Narrador', cadena(texto), 'radio' in quien, float(seg)))
    for f in ('MisionMoto', 'MisionLancha', 'MisionArtillero'):
        for m in re.finditer(r'new Plano\(([\d.]+)f,.*?' + Q + r', ' + Q + r'\)', leer(f'Secuencias/{f}.cs')):
            seg, quien, texto = m.groups()
            r.append(('Voces', None, quien_de(quien, texto), cadena(texto), False, float(seg)))
    v = leer('Operacion/VozDeCinematica.cs')
    for vid, ventana, texto in re.findall(r'new Linea\("(\w+)", ([\d.]+)f,\s*' + Q, v + leer('Operacion/OperacionDirector.Mansion.cs')):
        r.append(('Cine', vid, 'Aldana', cadena(texto), True, float(ventana)))
    avisos = re.compile(r'(?:\bAvisar(?:DeCombate)?|\.Aviso|\bAviso|AlertQueue\.Push|AvisoUnico\.Mostrar|RejectOrder|AvisoDeCombate)\s*\(\s*(?:TeamId\.\w+,\s*)?' + Q + r'\s*[,)]')
    vistos = set()
    for f in sorted(glob.glob(S + '/**/*.cs', recursive=True)):
        rel = os.path.relpath(f, S).replace(os.sep, '/')
        if '/Editor/' in '/' + rel or rel.split('/')[0] in ('Metricas', 'Tutorial', 'Core', 'Red'):
            continue
        for texto in avisos.findall(open(f, encoding='utf-8').read()):
            t = cadena(texto)
            if len(re.findall(r'\w', t)) < 6 or '{' in t or clave(t) in vistos:
                continue
            vistos.add(clave(t))
            r.append(('Voces', None, 'Vera' if t.startswith('VERA:') else 'Aviso', t, t.startswith('VERA:'), None))
    # tanda 2: tutorial (instruccion y ayuda), diario, fichas, pistas y las frases genericas de los textos armados
    for f in sorted(glob.glob(S + '/Tutorial/**/*.cs', recursive=True)):
        if '/Editor/' in f.replace(os.sep, '/'):
            continue
        t = open(f, encoding='utf-8-sig').read()
        for m in re.finditer(r'(?<![\w.])S\(\s*' + Q + r',\s*' + Q + r',\s*' + Q, t):
            r.append(('Voces', None, 'Instructor', cadena(m.group(2)), True, None))
            r.append(('Voces', None, 'Instructor', cadena(m.group(3)), True, None))
        for texto in re.findall(r'MensajeVivo\s*=\s*\(\)\s*=>\s*' + Q, t):
            r.append(('Voces', None, 'Instructor', cadena(texto), True, None))
    for texto in re.findall(r'\bDiario = ' + Q, g):
        r.append(('Voces', None, 'Doc', cadena(texto), False, None))
    for texto in re.findall(r'\bFicha = ' + Q, g):
        r.append(('Voces', None, 'Narrador', cadena(texto), False, None))
    for f in sorted(glob.glob(S + '/Zombis/**/*.cs', recursive=True)):
        for texto in re.findall(r'override string Pista => ' + Q, open(f, encoding='utf-8-sig').read()):
            r.append(('Voces', None, 'Vera', 'PISTA: ' + cadena(texto), True, None))
    for linea in open(os.path.join(AUDIO, 'Voces', 'genericas.txt'), encoding='utf-8'):
        p = linea.rstrip('\r\n').split('\t')
        if len(p) == 2 and not linea.startswith('#'):
            r.append(('Voces', None, 'Aviso', p[1], False, None))
    for i, t in enumerate(ORDENES):
        r.append(('Voces', f'orden_{i + 1}', 'Soldado' if i % 2 == 0 else 'Soldado2', t, True, None))
    return r


ARREGLOS = {  # palabras que en el codigo van sin tilde: sin ella la voz acentua mal
    'volvio': 'volvió', 'salto': 'saltó', 'revento': 'reventó', 'llamo': 'llamó', 'subio': 'subió', 'vacio': 'vació', 'cayo': 'cayó',
    'porton': 'portón', 'galpon': 'galpón', 'corto': 'cortó', 'presion': 'presión', 'ultima': 'última', 'ultimo': 'último',
    'helicoptero': 'helicóptero', 'artilleria': 'artillería', 'posicion': 'posición', 'municion': 'munición', 'vehiculo': 'vehículo',
    'proximo': 'próximo', 'esta': 'está', 'estan': 'están', 'aqui': 'aquí', 'mas': 'más', 'metodo': 'método', 'boton': 'botón',
    'extraccion': 'extracción', 'operacion': 'operación', 'refugiense': 'refúgiense', 'capitulo': 'capítulo',
}


def hablado(t):
    t = re.sub(r'^VERA:\s*', '', t).replace('·', '.').replace('\n', ' ')
    t = re.sub(r'\[([^\]]*)\]', lambda m: 'la tecla ' + {'Ñ': 'eñe', 'Y': 'i griega'}.get(m.group(1), m.group(1).lower()), t)
    letras = [c for c in t if c.isalpha()]
    mayus = letras and sum(c.isupper() for c in letras) > 0.7 * len(letras)
    if mayus:
        t = t.lower()
    t = re.sub(r'\b(\w+)\b', lambda m: ARREGLOS.get(m.group(1).lower(), m.group(1)), t)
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


def main():
    modelos, faltantes = sys.argv[1], '--solo-faltantes' in sys.argv
    lista, total, largos, hechas = [], 0.0, [], set()
    for carpeta, nombre, quien, texto, es_radio, maximo in textos():
        nombre = nombre or clave(texto)
        if (carpeta, nombre) in hechas:
            continue
        hechas.add((carpeta, nombre))
        ruta = os.path.join(AUDIO, carpeta, nombre + '.ogg')
        if faltantes and os.path.exists(ruta):
            continue
        dicho = hablado(texto)
        x = sintetizar(modelos, quien, dicho)
        factor = 1.0
        for _ in range(3):   # que entre en su toma: se acelera (la duracion no baja en proporcion, por eso se repite)
            if not maximo or len(x) / HZ <= maximo or factor <= 0.6:
                break
            factor = max(0.6, factor * maximo / (len(x) / HZ) * 0.98)
            x = sintetizar(modelos, quien, dicho, factor)
        if maximo and len(x) / HZ > maximo + 0.2:
            largos.append(f'{carpeta}/{nombre}: {len(x) / HZ:.1f} s para {maximo} s')
        x = nivelar(radio(x) if es_radio else x)
        guardar(x, ruta)
        total += len(x) / HZ
        lista.append(f'{carpeta}/{nombre}\t{quien}\t{len(x) / HZ:.1f}\t{texto}')
    if not faltantes:
        with open(os.path.join(AUDIO, 'Voces', 'lista.tsv'), 'w', encoding='utf-8') as f:
            f.write('archivo\tpersonaje\tsegundos\ttexto\n' + '\n'.join(lista) + '\n')
    print(len(lista), 'voces,', round(total), 's;', len(largos), 'no entran en su toma')
    print('\n'.join(largos))


if __name__ == '__main__':
    main()
