#!/usr/bin/env python3
"""Mueve rangos de lineas de un tipo gigante a archivos nuevos, sin reescribir.

Uso: mover.py PLAN.tsv              llena los esqueletos y recorta el origen
     mover.py PLAN.tsv --verificar  comprueba que cada rango sigue identico en su destino (sirve despues de retocar a mano)

PLAN.tsv (columnas separadas por tabulador; # comenta):
  base <commit>                                   de donde se leen los originales (los numeros de linea son de ese commit)
  estado <archivo.cs>                             clase de estado compartido (para //@accesos)
  <nombre> <origen> <desde> <hasta> <destino> [sustituciones]
Sustituciones, separadas por ";;":
  "viejo=>nuevo" o "viejo -> nuevo"   texto literal, solo dentro del rango (usar -> si el texto ya trae =>)
  "+texto"                            antepone texto a cada declaracion (rangos de campos)
  "@texto"                            antepone texto a los miembros del rango (metodos que pasan a una clase base: @protected)
Esqueletos: el destino se escribe a mano con una linea "//@mover <nombre>" donde va cada rango (toma la sangria de la marca).
"//@accesos e" genera, desde la clase de estado, un acceso por campo con el mismo nombre ("ref T x => ref e.x;").
El origen que no es destino queda igual al original menos los rangos movidos (despues se retoca a mano)."""
import os, re, subprocess, sys

sys.dont_write_bytecode = True
import metricas as m

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../.."))
CAMPO = re.compile(r"^\s*internal\s+(const\s+|readonly\s+)?([\w.]+(?:<[^;=]*?>)?(?:\[\])?)\s+([^;]+);")


def leer_plan(ruta):
    base, estado, filas = None, None, []
    for n, linea in enumerate(open(ruta, encoding="utf-8"), 1):
        c = linea.rstrip("\n").split("\t")
        if not c[0] or c[0].startswith("#"):
            continue
        if c[0] == "base":
            base = c[1]
        elif c[0] == "estado":
            estado = c[1]
        else:
            if len(c) < 5:
                sys.exit("%s:%d faltan columnas" % (ruta, n))
            filas.append({"nombre": c[0], "origen": c[1], "desde": int(c[2]), "hasta": int(c[3]), "destino": c[4],
                          "sust": [s for s in (c[5].split(";;") if len(c) > 5 else []) if s]})
    nombres = [f["nombre"] for f in filas]
    repetidos = sorted({x for x in nombres if nombres.count(x) > 1})
    if not base or repetidos:
        sys.exit("plan sin 'base' o con nombres repetidos: %s" % repetidos)
    return base, estado, filas


def original(base, ruta):
    return subprocess.check_output(["git", "-C", RAIZ, "show", "%s:%s" % (base, ruta)]).decode("utf-8-sig").split("\n")


def bloque(fila, lineas):
    """El rango con sus sustituciones, sin la sangria comun. Falla si las llaves o parentesis no cierran."""
    trozo = lineas[fila["desde"] - 1:fila["hasta"]]
    limpio = m.limpiar("\n".join(trozo))
    for a, b in ("{}", "()"):
        if limpio.count(a) != limpio.count(b):
            sys.exit("rango '%s' (%d-%d) no cierra %s%s" % (fila["nombre"], fila["desde"], fila["hasta"], a, b))
    for s in sorted(fila["sust"], key=lambda x: x.startswith("@")):
        if s.startswith("@"):
            sangria = min(len(x) - len(x.lstrip()) for x in trozo if x.strip())
            trozo = [x[:sangria] + s[1:] + " " + x[sangria:] if re.match(r"(?!(public|private|protected|internal)\b)[A-Za-z_]", x[sangria:]) else x for x in trozo]
        elif s.startswith("+"):
            def declarar(x):   # cada declaracion de la linea (puede haber varias), sin tocar el comentario del final
                codigo, barra, nota = x.partition("//")
                return re.sub(r"(^\s*|;\s+)(?=[A-Za-z_])", lambda g: g.group(1) + s[1:] + " ", codigo) + barra + nota
            trozo = [declarar(x) for x in trozo]
        else:
            viejo, nuevo = s.split("=>", 1) if s.count("=>") == 1 else s.split(" -> ", 1)
            if not any(viejo in x for x in trozo):
                sys.exit("rango '%s': no aparece '%s'" % (fila["nombre"], viejo))
            trozo = [x.replace(viejo, nuevo) for x in trozo]
    while trozo and not trozo[-1].strip():
        trozo.pop()
    while trozo and not trozo[0].strip():
        trozo.pop(0)
    sangria = min(len(x) - len(x.lstrip()) for x in trozo if x.strip())
    return [x[sangria:] if x.strip() else "" for x in trozo]


def accesos(estado, variable, sangria):
    salida = []
    for linea in open(os.path.join(RAIZ, estado), encoding="utf-8"):
        for sentencia in linea.split("//")[0].split(";"):
            g = CAMPO.match(sentencia + ";")
            if not g or g.group(1) and g.group(1).strip() == "const":
                continue
            mod, tipo = (g.group(1) or "").strip(), g.group(2)
            resto = re.sub(r"=\s*new\b[^,]*(?:\([^()]*\))", "", g.group(3))   # "x = new List<int>()" -> "x "
            for nombre in (p.split("=")[0].strip() for p in resto.split(",")):
                forma = "%s %s => %s.%s;" if mod == "readonly" else "ref %s %s => ref %s.%s;"
                salida.append(sangria + "private protected " + forma % (tipo, nombre, variable, nombre))
    return salida


def contiene(destino, trozo):
    a = [x.strip() for x in destino if x.strip()]
    b = [x.strip() for x in trozo if x.strip()]
    return any(a[i:i + len(b)] == b for i in range(len(a) - len(b) + 1))


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    base, estado, filas = leer_plan(sys.argv[1])
    fuentes = {f["origen"]: None for f in filas}
    for ruta in fuentes:
        fuentes[ruta] = original(base, ruta)
    for ruta in fuentes:
        usados = sorted((f["desde"], f["hasta"], f["nombre"]) for f in filas if f["origen"] == ruta)
        for (_, h, x), (d, _, y) in zip(usados, usados[1:]):
            if d <= h:
                sys.exit("rangos pisados: %s y %s" % (x, y))
    destinos = sorted({f["destino"] for f in filas})

    if "--verificar" in sys.argv:
        mal = []
        for f in filas:
            hoy = open(os.path.join(RAIZ, f["destino"]), encoding="utf-8-sig").read().split("\n")
            if not contiene(hoy, bloque(f, fuentes[f["origen"]])):
                mal.append("%s (%s:%d-%d -> %s)" % (f["nombre"], f["origen"].split("/")[-1], f["desde"], f["hasta"], f["destino"].split("/")[-1]))
        for x in mal:
            print("CAMBIADO " + x)
        print("%d rangos, %d lineas: %s" % (len(filas), sum(f["hasta"] - f["desde"] + 1 for f in filas), "todos identicos" if not mal else "%d distintos" % len(mal)))
        sys.exit(1 if mal else 0)

    por_nombre = {f["nombre"]: f for f in filas}
    usados = set()
    # el estado va primero: los demas lo leen para generar los accesos
    for ruta in sorted(destinos, key=lambda d: d != estado):
        salida = []
        for linea in open(os.path.join(RAIZ, ruta), encoding="utf-8-sig").read().split("\n"):
            g = re.match(r"^(\s*)//@(mover|accesos)\s+(\S+)\s*$", linea)
            if not g:
                salida.append(linea)
            elif g.group(2) == "accesos":
                salida += accesos(estado, g.group(3), g.group(1))
            else:
                f = por_nombre.get(g.group(3))
                if not f or f["destino"] != ruta:
                    sys.exit("%s: marca '%s' sin fila en el plan para este destino" % (ruta, g.group(3)))
                usados.add(f["nombre"])
                salida += [g.group(1) + x if x else "" for x in bloque(f, fuentes[f["origen"]])]
        open(os.path.join(RAIZ, ruta), "w", encoding="utf-8").write("\n".join(salida))
    faltan = [n for n in por_nombre if n not in usados]
    if faltan:
        sys.exit("filas sin marca en su destino: %s" % " ".join(faltan))
    for ruta, lineas in fuentes.items():
        if ruta in destinos:
            continue
        fuera = set()
        for f in filas:
            if f["origen"] == ruta:
                fuera.update(range(f["desde"] - 1, f["hasta"]))
        open(os.path.join(RAIZ, ruta), "w", encoding="utf-8").write("\n".join(x for i, x in enumerate(lineas) if i not in fuera))
    print("%d rangos movidos (%d lineas) a %d archivos" % (len(filas), sum(f["hasta"] - f["desde"] + 1 for f in filas), len(destinos)))


if __name__ == "__main__":
    main()
