"""Sube a itch.io la ultima compilacion WebGL que haya en Builds/WebGL. No compila.

python Tools/publicar_itch.py            sube si la compilacion cambio desde la ultima subida
python Tools/publicar_itch.py --probar   hace las comprobaciones y muestra que subiria, sin subir

La compilacion sale de Unity con CliBuilder.BuildWebGL (ya deja Brotli con fallback, se sube tal cual).
Lo llama el hook pre-push cuando se pushea main.
"""
import hashlib, os, shutil, subprocess, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, 'Builds', 'WebGL')
MARCA = os.path.join(ROOT, 'Builds', '.itch_publicado')
CHANNEL = 'mmojoaco/strategicpoint:html5'


def aviso(texto):
    print('[itch] ' + texto, flush=True)


def butler():
    local = os.path.join(os.path.dirname(ROOT), '_herramientas', 'butler', 'butler.exe')
    return shutil.which('butler') or (local if os.path.exists(local) else None)


def huella(carpeta):
    h = hashlib.sha256()
    for base, dirs, files in os.walk(carpeta):
        dirs.sort()
        for nombre in sorted(files):
            ruta = os.path.join(base, nombre)
            h.update(os.path.relpath(ruta, carpeta).encode('utf-8'))
            with open(ruta, 'rb') as f:
                for bloque in iter(lambda: f.read(1 << 20), b''):
                    h.update(bloque)
    return h.hexdigest()


def main(probar):
    index = os.path.join(SRC, 'index.html')
    build = os.path.join(SRC, 'Build')
    if not os.path.isfile(index) or not os.path.isdir(build) or not os.listdir(build):
        aviso('No hay compilacion completa en Builds/WebGL: no se subio nada.')
        aviso('Generala en Unity (CliBuilder.BuildWebGL) y corre: python Tools/publicar_itch.py')
        return 0
    with open(index, encoding='utf-8', errors='replace') as f:
        html = f.read()
    # La pagina publicada usa el index adaptado al marco, con su boton de pantalla completa (el de itch esta apagado).
    ajustar = os.path.join(ROOT, 'Tools', 'Web', 'ajustar_web.py')
    if 'id="completa"' not in html:
        if os.path.isfile(ajustar):
            if subprocess.call([sys.executable, ajustar, SRC]) != 0:
                aviso('Fallo Tools/Web/ajustar_web.py: no se subio nada.')
                return 1
        else:
            aviso('Ojo: falta Tools/Web/ajustar_web.py, se sube el index.html de Unity.')
    actual = huella(SRC)
    if os.path.isfile(MARCA):
        with open(MARCA, encoding='ascii') as f:
            if f.read().strip() == actual:
                aviso('La compilacion no cambio desde la ultima subida: no se subio nada.')
                return 0
    exe = butler()
    if not exe:
        aviso('No esta butler: no se subio nada.')
        return 1
    commit = subprocess.run(['git', '-C', ROOT, 'rev-parse', '--short', 'HEAD'],
                            capture_output=True, text=True).stdout.strip()
    orden = [exe, 'push', SRC, CHANNEL] + (['--userversion', commit] if commit else [])
    if probar:
        aviso('Prueba: subiria ' + SRC + ' a ' + CHANNEL + ' (version ' + commit + ').')
        return 0
    codigo = subprocess.call(orden)
    if codigo == 0:
        with open(MARCA, 'w', encoding='ascii') as f:
            f.write(actual)
        aviso('Subido a https://mmojoaco.itch.io/strategicpoint')
    return codigo


if __name__ == '__main__':
    sys.exit(main('--probar' in sys.argv))
