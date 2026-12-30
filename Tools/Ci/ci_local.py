#!/usr/bin/env python3
"""CI local: hace en tu PC lo que hacia GitHub Actions.

    py -3 Tools/Ci/ci_local.py            comprobaciones estaticas + indice
    py -3 Tools/Ci/ci_local.py --suite    ademas compila y corre la suite en Unity (cerrar el Editor antes)

Sale con 0 si todo pasa. Unity se busca en la ruta de Unity Hub; otra ruta: variable UNITY_EXE.
"""
import os
import re
import subprocess
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def correr(nombre, orden):
    print("\n== " + nombre, flush=True)
    codigo = subprocess.call(orden, cwd=RAIZ)
    print(("OK   " if codigo == 0 else "FALLA ") + nombre)
    return codigo == 0


def buscar_unity():
    if os.environ.get("UNITY_EXE"):
        return os.environ["UNITY_EXE"]
    with open(os.path.join(RAIZ, "ProjectSettings", "ProjectVersion.txt"), encoding="utf-8") as f:
        version = re.search(r"m_EditorVersion: (\S+)", f.read()).group(1)
    if os.name == "nt":
        return r"C:\Program Files\Unity\Hub\Editor\%s\Editor\Unity.exe" % version
    if sys.platform == "darwin":
        return "/Applications/Unity/Hub/Editor/%s/Unity.app/Contents/MacOS/Unity" % version
    return os.path.expanduser("~/Unity/Hub/Editor/%s/Editor/Unity" % version)


def main():
    resultados = [
        correr("Comprobaciones estaticas", [sys.executable, "Tools/Ci/verificar_estatico.py"]),
        correr("Indice para IA al dia", [sys.executable, "Tools/Indice/indexar_ia.py", "--check"]),
    ]
    if "--suite" in sys.argv[1:]:
        unity = buscar_unity()
        if not os.path.isfile(unity):
            print("\nFALLA no encuentro Unity en %s (defini UNITY_EXE)" % unity)
            resultados.append(False)
        else:
            os.makedirs(os.path.join(RAIZ, "Logs"), exist_ok=True)
            resultados.append(correr("Suite del juego (log en Logs/ci_local_suite.log)", [
                unity, "-batchmode", "-nographics", "-projectPath", RAIZ,
                "-executeMethod", "SP.EditorTools.HeadlessTestRunner.RunAll",
                "-logFile", os.path.join(RAIZ, "Logs", "ci_local_suite.log")]))
    bien = all(resultados)
    print("\nRESULTADO: " + ("OK" if bien else "FALLA"))
    return 0 if bien else 1


if __name__ == "__main__":
    sys.exit(main())
