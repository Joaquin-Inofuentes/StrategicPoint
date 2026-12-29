#!/usr/bin/env python3
"""Plan §13: mide el commit base y HEAD en la misma maquina y en la misma corrida, para que la maquina no cuente.

La base es el commit anotado en Docs/FASE_TOTAL/rendimiento_base.tsv ("# commit <sha>"), en un worktree aparte (Logs/rend_base), medido
con la misma herramienta que HEAD. Por escena: mediana de 3 pasadas cortas; las que superen +10 % se repiten completas, 10 pares de 600
cuadros (con 3, una escena sin cambios salia roja entre 3 % y 18 % de las veces; medido por rendimiento). Se alterna quien va primero.
Reanudable: repetir la orden sobre los mismos commits conserva las pasadas terminadas.
Deja Logs/rendimiento/{base.tsv,resumen.tsv,medido.txt}; el umbral (+15 % de mediana, p95 16 ms) lo juzga TOT-REN-MEDIANA.
Uso: rendimiento.py [--escenas a,b]   (--escenas acota para probar)
"""
import os
import re
import shutil
import statistics
import subprocess
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
os.chdir(RAIZ)
ARBOL_BASE = os.path.join(RAIZ, "Logs", "rend_base")
SALIDA = os.path.join(RAIZ, "Logs", "rendimiento")
CON_PANTALLA = ["dominio", "bruma", "bandera_rio", "bandera_cantera"]   # con -nographics el editor cae con SIGSEGV
CORTA, COMPLETA, SOSPECHA = 200, 600, 1.10
PARES_CORTOS, PARES_COMPLETOS = 3, 10
INTENTOS = 4
fallas = []


def correr(*orden, **kw):
    return subprocess.run(orden, capture_output=True, text=True, **kw)


def git(arbol, *a):
    r = correr("git", "-C", arbol, *a)
    if r.returncode != 0:
        sys.exit("git %s: %s" % (" ".join(a), r.stderr.strip()))
    return r.stdout


def preparar_base(sha):
    entorno = dict(os.environ, GIT_LFS_SKIP_SMUDGE="1")
    if not os.path.isdir(ARBOL_BASE):
        git(RAIZ, "worktree", "prune")
        r = correr("git", "worktree", "add", "--detach", ARBOL_BASE, sha, env=entorno)
        if r.returncode != 0:
            sys.exit("no pude crear el worktree de la base: " + r.stderr.strip())
    else:
        git(ARBOL_BASE, "checkout", "-q", "--force", "--detach", sha)
    git(ARBOL_BASE, "lfs", "pull", "-I", "Assets/**,Packages/**,ProjectSettings/**", "-X", "Assets/Validacion~/**,My project.rar")
    if not os.path.isdir(os.path.join(ARBOL_BASE, "Library")) and os.path.isdir("Library"):
        shutil.copytree("Library", os.path.join(ARBOL_BASE, "Library"), symlinks=True)
    # La misma vara para los dos: la herramienta de medicion de HEAD.
    for f in ("MedirEscenas.cs", "Escenarios.cs"):
        rel = os.path.join("Assets", "_Project", "Scripts", "Editor", "Rendimiento", f)
        shutil.copyfile(rel, os.path.join(ARBOL_BASE, rel))


def leer(ruta):
    r = {}
    if not os.path.exists(ruta):
        return r
    filas = [l.split("\t") for l in open(ruta, encoding="utf-8").read().split("\n") if l and not l.startswith("#")]
    i50, i95 = filas[0].index("ms_p50"), filas[0].index("ms_p95")
    for f in filas[1:]:
        try:
            a, b = float(f[i50]), float(f[i95])
        except (IndexError, ValueError):
            continue
        if a >= 0 and b >= 0:
            r[f[0]] = (a, b)
    return r


def pasada(arbol, escenas, nombre, cuadros):
    """Una pasada de MedirEscenas sobre 'arbol'; devuelve {escena: (p50, p95)}."""
    salida = os.path.join(SALIDA, nombre)
    hecha = leer(os.path.join(salida, "resumen.tsv"))
    if all(e in hecha for e in escenas):
        return hecha
    # El Editor puede caerse al abrir un capitulo de Sal Negra despues de otro (SIGSEGV visto en el 2o, 3o y 4o seguidos). Cada capitulo
    # va en un Editor propio, se conservan las filas ya medidas (plan.txt asegura que son de los mismos commits) y se retoma lo que falte;
    # cada caida queda como FALLA, no se esconde.
    for intento in range(1, INTENTOS + 1):
        falta = [e for e in escenas if e not in leer(os.path.join(salida, "resumen.tsv"))]
        solas = [e for e in falta if e.startswith("zombi_")]
        tandas = [("", [e for e in falta if e not in CON_PANTALLA and e not in solas], ["-nographics"], {})]
        tandas += [("_" + e, [e], ["-nographics"], {}) for e in solas]
        tandas.append(("x", [e for e in falta if e in CON_PANTALLA], [], {"XVFB": "1"}))
        cayo = False
        for sufijo, lista, extra, entorno in tandas:
            if not lista:
                continue
            etiqueta = nombre + sufijo + ("" if intento == 1 else "_i%d" % intento)
            r = correr(os.path.join(arbol, "Tools", "Linux", "unity_cola.sh"), "rend_" + etiqueta, *extra, "-executeMethod",
                       "SP.EditorTools.MedirEscenas.Correr", "-escenarios", ",".join(lista), "-salida", salida, "-cuadros", str(cuadros),
                       env=dict(os.environ, XVFB=entorno.get("XVFB", "")))
            if r.returncode != 0:
                cayo = True
                detalle = "la pasada %s termino con exit %d (ver %s/Logs/cola)" % (etiqueta, r.returncode, arbol)
                if not leer(os.path.join(salida, "resumen.tsv")):   # no midio nada (no compila, no abre): seguir una hora no sirve
                    sys.exit("FALLA " + detalle)
                fallas.append(detalle)
        if not cayo:
            break
    if arbol == ARBOL_BASE:   # jugar reescribe materiales y registros; en HEAD los devuelve porton.sh
        git(ARBOL_BASE, "checkout", "-q", "--", "Assets", "Registros")
        git(ARBOL_BASE, "clean", "-qfd", "Registros")
        preparar_herramienta()
    return leer(os.path.join(salida, "resumen.tsv"))


def preparar_herramienta():
    for f in ("MedirEscenas.cs", "Escenarios.cs"):
        rel = os.path.join("Assets", "_Project", "Scripts", "Editor", "Rendimiento", f)
        shutil.copyfile(rel, os.path.join(ARBOL_BASE, rel))


def comparar(escenas, cuadros, etiqueta, pares):
    """Pares base/HEAD seguidos (la deriva de la maquina les pega a los dos), alternando quien va primero."""
    base, head = [], []
    for n in range(1, pares + 1):
        orden = [(ARBOL_BASE, "base", base), (RAIZ, "head", head)]
        for arbol, quien, lista in (orden if n % 2 else orden[::-1]):
            lista.append(pasada(arbol, escenas, "%s_%s%d" % (quien, etiqueta, n), cuadros))
        print("par %s%d de %d listo" % (etiqueta, n, pares), flush=True)

    def juntar(pasadas):
        r = {}
        for e in escenas:
            v = [p[e] for p in pasadas if e in p]
            if len(v) == pares:   # mediana de los p50 (el +15 %); el peor p95, para que repetir no afloje los 16 ms
                r[e] = (statistics.median(x[0] for x in v), max(x[1] for x in v), "/".join("%.2f" % x[0] for x in v), cuadros)
        return r
    return juntar(base), juntar(head)


def escribir(ruta, datos):
    with open(ruta, "w", encoding="utf-8") as f:
        f.write("escenario\tms_p50\tms_p95\tpasadas_p50\tcuadros\n")
        for e, v in datos.items():
            f.write("%s\t%.2f\t%.2f\t%s\t%d\n" % ((e,) + v))


def main():
    texto = open("Docs/FASE_TOTAL/rendimiento_base.tsv", encoding="utf-8").read()
    m = re.search(r"^#.*\bcommit ([0-9a-f]{7,40})", texto, re.M)
    if not m:
        sys.exit("rendimiento_base.tsv no anota el commit base")
    filas = [l for l in texto.split("\n") if l and not l.startswith("#")][1:]
    escenas = [l.split("\t")[0] for l in filas]
    if "--escenas" in sys.argv:
        escenas = sys.argv[sys.argv.index("--escenas") + 1].split(",")
    # Las pasadas sirven solo para el mismo par de commits y las mismas escenas.
    plan = "%s %s %s" % (git(RAIZ, "rev-parse", "HEAD").strip(), m.group(1), ",".join(escenas))
    marca = os.path.join(SALIDA, "plan.txt")
    if not os.path.exists(marca) or open(marca).read() != plan:
        shutil.rmtree(SALIDA, ignore_errors=True)
        os.makedirs(SALIDA)
        with open(marca, "w") as f:
            f.write(plan)
    preparar_base(m.group(1))
    base, head = comparar(escenas, CORTA, "c", PARES_CORTOS)
    repetir = [e for e in escenas if e in base and e in head and (head[e][0] > base[e][0] * SOSPECHA or head[e][1] > 16)]
    if repetir:
        print("se repiten completas: " + ",".join(repetir), flush=True)
        b, h = comparar(repetir, COMPLETA, "l", PARES_COMPLETOS)
        for e in repetir:   # sin todas las completas la escena queda sin medir, no con la corta
            base.pop(e)
            head.pop(e)
        base.update(b)
        head.update(h)
    for e in escenas:
        if e not in base or e not in head:
            fallas.append("%s sin medir en %s" % (e, "la base" if e not in base else "HEAD"))
    escribir(os.path.join(SALIDA, "base.tsv"), base)
    escribir(os.path.join(SALIDA, "resumen.tsv"), head)
    with open(os.path.join(SALIDA, "medido.txt"), "w") as f:
        f.write("%s\n%s\n%d\n" % (git(RAIZ, "rev-parse", "HEAD").strip(), m.group(1), len(head)))
    print("escenas medidas en base y HEAD: %d de %d; repetidas completas: %d" % (len(set(base) & set(head)), len(escenas), len(repetir)))
    for f in fallas:
        print("FALLA " + f)
    sys.exit(1 if fallas else 0)


if __name__ == "__main__":
    main()
