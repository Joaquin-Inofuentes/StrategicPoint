#!/usr/bin/env python3
"""Partidas de IA contra IA del RTS, varias a la vez, con el ejecutable de una escena (sin ocupar el Editor).
  Construir:  unity_cola.sh rts -nographics -executeMethod SP.EditorTools.ConstruirRedLocal.UnaEscena -escena SC_RTS -salida <exe>
  Espejos:    espejos_rts.py <exe> --partidas 48 [--nivel 1] [--guardar]      (mitad con las bases cambiadas, mitad en cada mapa)
  Duelos:     espejos_rts.py <exe> --duelo 6 --partidas 16                    (8 contra 8 de esa tropa: TipoDeUnidad)
  Dominio:    espejos_rts.py <exe de SC_Dominio> --dominio 1 --partidas 16    (el piloto del jugador contra el comandante rival)
--guardar escribe Docs/FASE_TOTAL/rts_espejos.tsv, que juzgan TOT-RTS-PARIDAD y TOT-RTS-RIVAL."""
import argparse, hashlib, math, os, re, subprocess, tempfile
from concurrent.futures import ThreadPoolExecutor
RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
TABLA = "Docs/FASE_TOTAL/rts_espejos.tsv"
TABLA_DOMINIO = "Docs/FASE_TOTAL/dominio_partidas.tsv"
COLUMNAS_DOMINIO = "escena semilla dificultad ganador segundos puntos_jugador puntos_rival compras banderas_tomadas contraofensivas".split()
COLUMNAS = "mapa invertidas semilla nivel_azul nivel_rojo ganador segundos por ataques_azul ataques_rojo primer_ataque_azul primer_ataque_rojo bajas_azul bajas_rojo errores".split()

# Lo que decide una partida: la misma lista que ChecksCoherencia.Rts.cs (HuellaDelRts).
CODIGO = ["Rts/RtsIA.cs", "Rts/RtsOrdenes.cs", "Rts/RtsCatalogo.cs", "Rts/RtsDirector.cs", "Rts/RtsMapas.cs", "Combat/Bandos.cs",
          "Rts/Combate/ModeloDeCobertura.cs", "Rts/Combate/ReglasDeCombate.cs", "Rts/Combate/CombateRts.cs", "Rts/Combate/SoldadoEnCombate.cs", "Rts/Combate/EsquivaDeGranada.cs",
            "Rts/Combate/GranadasDelSoldado.cs", "Rts/Combate/TiroDeFrancotirador.cs", "Rts/Combate/CaminoDeCombate.cs"]
def huella(): return hashlib.md5(b"".join(open(os.path.join(RAIZ, "Assets/_Project/Scripts", f), "rb").read() for f in CODIGO)).hexdigest()[:12]

def wilson(k, n, z=1.96):
    if n == 0: return 0, 1
    p = k / n; d = 1 + z * z / n; c = p + z * z / (2 * n); r = z * math.sqrt(p * (1 - p) / n + z * z / (4 * n * n))
    return (c - r) / d, (c + r) / d

def jugar(a, i):
    carpeta = tempfile.mkdtemp(prefix="rts_")
    orden = [a.exe, "-batchmode", "-nographics", "-logFile", carpeta + "/log.txt", "-rtsauto", carpeta, "-rtsmapa", str(i % 2), "-rtsbalance",
             "-rtssemilla", str(a.semilla + i), "-rtsazul", str(a.nivel), "-rtsrojo", str(a.rival if a.rival is not None else a.nivel)]
    if (i // 2) % 2: orden.append("-rtsinvertir")
    if a.dominio is not None:
        orden = [a.exe, "-batchmode", "-nographics", "-logFile", carpeta + "/log.txt", "-dominioauto", carpeta, "-dominiosemilla", str(a.semilla + i), "-dominiodificultad", str(a.dominio)]
    if a.duelo is not None: orden += ["-rtsduelo", str(a.duelo)]
    try: subprocess.run(orden, stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=a.limite)
    except subprocess.TimeoutExpired: return i, None, "TIEMPO " + carpeta
    texto = "".join(open(carpeta + "/" + f).read() for f in os.listdir(carpeta) if f.startswith("auto_"))
    if a.duelo is not None:
        m = re.search(r"quedan AZUL (\d+) \((\d+) hp\) ROJO (\d+) \((\d+) hp\)", texto)
        return i, m and [int(x) for x in m.groups()], carpeta
    m = re.search(r"^FILA\t(.*)$", texto, re.M)
    return i, m and m.group(1).split("\t"), carpeta

def main():
    p = argparse.ArgumentParser()
    p.add_argument("exe"); p.add_argument("--partidas", type=int, default=48); p.add_argument("--nivel", type=int, default=1); p.add_argument("--rival", type=int)
    p.add_argument("--dominio", type=int, help="piloto contra comandante en Dominio, en esa dificultad (0 a 2)"); p.add_argument("--duelo", type=int); p.add_argument("--semilla", type=int, default=100); p.add_argument("--a-la-vez", type=int, default=os.cpu_count())
    p.add_argument("--limite", type=int, default=1500); p.add_argument("--guardar", action="store_true")
    a = p.parse_args()
    filas = []
    with ThreadPoolExecutor(a.a_la_vez) as grupo:
        for i, fila, donde in grupo.map(lambda i: jugar(a, i), range(a.partidas)):
            print(i, "\t".join(map(str, fila)) if fila else "SIN RESULTADO " + donde, flush=True)
            if fila: filas.append(fila)
    if a.duelo is not None:
        az = sum(f[0] > f[2] or f[0] == f[2] and f[1] > f[3] for f in filas); n = len(filas)
        print(f"duelo {a.duelo}: azul {az} de {n}; quedan en promedio azul {sum(f[0] for f in filas)/n:.1f} rojo {sum(f[2] for f in filas)/n:.1f}")
        return
    if a.dominio is not None:
        n = len(filas); az = sum(f[3] == "azul" for f in filas); lo, hi = wilson(az, n)
        print(f"dominio, dificultad {a.dominio}: gana el piloto {az} de {n} ({100*lo:.0f}-{100*hi:.0f} %); puntos medios {sum(int(f[5]) for f in filas)/max(1,n):.0f} a {sum(int(f[6]) for f in filas)/max(1,n):.0f}")
        if a.guardar:   # conserva las filas de las otras dificultades
            ruta = os.path.join(RAIZ, TABLA_DOMINIO); viejas = []
            if os.path.exists(ruta): viejas = [l for l in open(ruta).read().splitlines()[2:] if l and l.split("\t")[2] != str(a.dominio)]
            commit = subprocess.run(["git", "rev-parse", "--short", "HEAD"], cwd=RAIZ, capture_output=True, text=True).stdout.strip()
            todas = sorted(viejas + ["\t".join(f) for f in filas], key=lambda l: (l.split("\t")[2], int(l.split("\t")[1])))
            open(ruta, "w").write(f"# commit {commit}; espejos_rts.py --dominio; el piloto sin nadie jugando contra el comandante rival\n" + "\t".join(COLUMNAS_DOMINIO) + "\n" + "\n".join(todas) + "\n")
            print("guardado", TABLA_DOMINIO)
        return
    n = len(filas); az = sum(f[5] == "azul" for f in filas); lo, hi = wilson(az, n)
    print(f"azul {az} de {n} ({100*az/n:.0f} %, intervalo {100*lo:.0f}-{100*hi:.0f}); por puntos {sum(f[7]=='puntos' for f in filas)}; "
          f"sin atacar azul {sum(f[8]=='0' for f in filas)} rojo {sum(f[9]=='0' for f in filas)}")
    if a.guardar:
        commit = subprocess.run(["git", "rev-parse", "--short", "HEAD"], cwd=RAIZ, capture_output=True, text=True).stdout.strip()
        with open(os.path.join(RAIZ, TABLA), "w") as s:
            s.write(f"# commit {commit}; huella {huella()}; espejos_rts.py, {n} partidas, primera semilla {a.semilla}\n" + "\t".join(COLUMNAS) + "\n")
            for f in filas: s.write("\t".join(f) + "\n")
        print("guardado", TABLA)
main()
