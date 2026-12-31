#!/usr/bin/env python3
# Inventario de TODOS los sonidos que el juego reproduce: quien los dispara (archivos .cs que los nombran) y su estado.
# Escribe Docs/FASE_TOTAL/sub/sub37_inventario.tsv. Uso: python3 Tools/Sonido/inventario.py
import os, re, glob, collections
RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
S = os.path.join(RAIZ, 'Assets/_Project/Scripts')
fuentes = {}
for f in glob.glob(S + '/**/*.cs', recursive=True) + glob.glob(RAIZ + '/Assets/ZzGrabador/**/*.cs', recursive=True):
    if '/Editor/' in f: continue
    fuentes[os.path.relpath(f, S)] = open(f, encoding='utf-8', errors='ignore').read()
def quien(patron, fuera=()):
    r = re.compile(patron)
    l = [os.path.basename(k)[:-3] for k, v in fuentes.items() if r.search(v) and os.path.basename(k) not in fuera]
    return ', '.join(sorted(l)[:4]) + (' (+%d)' % (len(l) - 4) if len(l) > 4 else '') if l else '(nadie lo llama hoy)'
ind = {}
for l in open(RAIZ + '/Assets/_Project/Resources/Audio/Propio/indice.txt', encoding='utf-8'):
    if l.strip() and not l.startswith('#'):
        p = l.strip().split('|'); ind[p[0]] = p
filas = []
arma = {'Shot_': r'GetWeaponShot\(', 'Reload_': r'GetWeaponReload\(', 'Draw_': r'GetWeaponDraw\(', 'Dry_': r'GetWeaponDry\('}
for clave, p in ind.items():
    if clave.startswith('Total_'): q = quien(r'SonidoTotal\.' + clave[6:] + r'\b', ('CatalogoTotal.cs', 'SintesisTotal.cs'))
    elif clave.startswith('Zombi_'): q = quien(r'"' + clave[6:] + r'"', ('SonidosZombi.cs',))
    elif any(clave.startswith(a) for a in arma): q = quien(next(v for a, v in arma.items() if clave.startswith(a)), ('GenericSfx.cs',))
    else: q = quien(r'SfxKind\.' + clave + r'\b', ('GenericSfx.cs', 'SfxSinteticoDeCampo.cs', 'AudioDirector.cs'))
    filas.append((clave, p[1], 'recreado (10 variantes)', p[2], q, ''))
otros = [
    ('Total_MusicaMoba / Total_MusicaCine', 'musica', 'sin tocar por tiempo', '-', quien(r'SonidoTotal\.Musica(Moba|Cine)'), 'lazos de 16 s sintetizados (SintesisTotal); 10 variantes de musica no entraban en el plazo'),
    ('Musica de campaña (Action, Calm, SA_Accion, SA_Calma, Tension, VictoriaFinal)', 'musica', 'sin tocar por tiempo', '-', 'MusicDirector', 'archivos de Resources/Audio/Music; VictoriaFinal tiene generador propio; el origen de los mp3 no se reviso aca'),
    ('Himno de victoria / himno epico', 'musica', 'igual que antes', '-', quien(r'Himno(DeVictoria|Epico)'), 'sintesis propia ya existente con pruebas de compases (ChecksBugs065.Wp2, ChecksBugs104)'),
    ('Voces del bestiario (llamado, ataque, muerte por enemigo)', 'voz', 'igual que antes', '-', quien(r'Voces\.Sonar\('), 'parametricas por ficha de enemigo (tono, aspereza, vibrato): son cientos de clips derivados, no un sonido; ahora llevan cola de entorno'),
    ('Motores de secuencias (moto, lancha, heli)', 'motor', 'sin tocar por tiempo', '-', quien(r'Piezas\.Motor\('), 'PiezasDeSecuencia.Motor, sintesis propia'),
    ('Ambiente de peligros (bocina, campana, tren, viento, tornado, rotor)', 'ambiente', 'sin tocar por tiempo', '-', quien(r'KitDeAmbiente\.Sonido\('), 'KitDeAmbiente.Sonido, sintesis propia; la bocina del tren entra en la prueba TOT-AUD-AVISOS'),
    ('Radio de historia (chasquido y letras)', 'voz', 'sin tocar por tiempo', '-', quien(r'SonidoDeRadio\.'), 'SonidoDeRadio, sintesis propia'),
    ('Rehen (3 clips)', 'voz', 'sin tocar por tiempo', '-', 'Rehen', 'sintesis propia dentro de Rehen.cs'),
    ('Rotor de helicoptero (Resources/Audio/Heli + sintesis)', 'motor', 'sin tocar por tiempo', '-', 'Helicoptero, HeliDeDescarga', 'una grabacion en Resources/Audio/Heli; origen no revisado aca'),
    ('Chirrido de orugas y lazo de motor del vehiculo', 'motor', 'sin tocar por tiempo', '-', 'VehicleAudioFeedback', 'usa Resources/Audio/Sfx/OrugasChirrido (grabacion) y un lazo sintetico propio'),
    ('Estampido de francotirador, rafaga de helicoptero, agua de fuente, sub-golpe', 'varios', 'igual que antes', '-', quien(r'SfxSintetico\.(EstampidoDeFrancotirador|RafagaDeHeli|AguaDeFuente|SubGolpe)\('), 'SfxSintetico, sintesis propia; no pasan por SfxKind'),
    ('Tonos de mirilla critica y racha de bajas', 'ui', 'igual que antes', '-', quien(r'PlayOneShot2D\('), 'tonos cuyo pitch es informacion (GenericSfx.PlayOneShot2D)'),
    ('Banco Assets/E_VFX/Final/Audio (63 archivos)', 'varios', 'sin tocar', '-', 'modulo E_VFX (otro ensamblado)', 'CC0 segun su archivo de licencias; fuera del alcance de GenericSfx'),
    ('Grabaciones de Resources/Audio/Sfx/<Kind> (qubodup, InMotionAudio, greatmganga...)', 'varios', 'reemplazadas (quedan como "0 = anterior")', '-', 'GenericSfx.PickReal', 'no se borraron: son el sonido anterior que la galeria deja volver a elegir'),
]
with open(RAIZ + '/Docs/FASE_TOTAL/sub/sub37_inventario.tsv', 'w', newline='\n', encoding='utf-8') as f:
    f.write('sonido\tfamilia\testado\telegida(s)\tquien lo dispara\tnota\n')
    for r in filas + otros: f.write('\t'.join(r) + '\n')
c = collections.Counter(r[2] for r in filas + otros)
print(len(filas) + len(otros), dict(c)); print(sum(1 for r in filas if 'nadie' in r[4]), 'sin llamador')
