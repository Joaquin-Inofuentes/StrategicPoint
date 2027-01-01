#!/usr/bin/env python3
"""Mueve rangos de lineas de un tipo gigante a archivos nuevos, sin reescribir.

Uso: mover.py PLAN.tsv              llena los esqueletos y recorta el origen
     mover.py PLAN.tsv --verificar  comprueba que cada rango sigue identico en su destino (sirve despues de retocar a mano)
     mover.py --reenvios A.cs ...   expande las marcas de reenvios en archivos ya divididos
     mover.py PLAN.tsv --acoplamiento SALIDA.tsv  cuenta los reenvios de cada parte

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
"//@accesos campo Parte.cs" genera un reenvio privado, con el mismo nombre y firma, por cada metodo internal de Parte.cs
que el archivo usa de verdad ("void X(int a) => campo.X(a);"; si es estatico, "=> Clase.X(a)" y no hace falta inyectarla).
La ruta de Parte.cs es relativa al archivo de la marca. El campo y el constructor se escriben a mano en el esqueleto.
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


METODO = re.compile(r"^\s*internal\s+(static\s+)?(?!class\b)([\w.]+(?:<[^()]*?>)?(?:\[\])?)\s+(\w+)\((.*?)\)\s*(?:=>|\{|$)")
MARCA_REENVIOS = re.compile(r"^(\s*)//@accesos\s+(\w+)\s+(\S+\.cs)\s*$")
REENVIO = re.compile(r"^\s*(?:static\s+)?[\w.<>\[\]]+\s+(\w+)\(.*\)\s*=>\s*(\w+)\.\1\(.*\);")


def partir(params):
    """Los parametros separados por las comas de primer nivel."""
    salida, nivel, actual = [], 0, ""
    for ch in params:
        nivel += (ch in "<([") - (ch in ">)]")
        if ch == "," and not nivel:
            salida.append(actual)
            actual = ""
        else:
            actual += ch
    return [x.strip() for x in salida + [actual] if x.strip()]


def usa(codigo, nombre):
    """El archivo llama al metodo o lo pasa como delegado, sin calificar y sin declararlo el mismo."""
    if re.search(r"^\s*(?:(?:public|private|protected|internal|static)\s+)*(?!(?:new|return|else)\b)[\w.<>\[\]]+\s+%s\(" % nombre, codigo, re.M):
        return False
    return re.search(r"(?<![\w.])%s\b(?=\s*[(,;)}])" % nombre, codigo) is not None


def reenvios(ruta, campo, parte, sangria):
    crudo = open(os.path.join(RAIZ, ruta), encoding="utf-8-sig").read()
    # limpiar() borra las cadenas: se agregan los huecos de las interpoladas, que tambien llaman metodos
    huecos = [h for linea in crudo.split("\n") if '$"' in linea for h in re.findall(r"\{([^{}]*)\}", linea)]
    codigo = m.limpiar(crudo) + "\n" + ";\n".join(huecos) + ";"
    fuente = open(os.path.join(RAIZ, os.path.dirname(ruta), parte), encoding="utf-8-sig").read()
    clase = re.search(r"\bclass\s+(\w+)", m.limpiar(fuente)).group(1)
    salida = []
    for linea in fuente.split("\n"):
        g = METODO.match(linea)
        if not g or not usa(codigo, g.group(3)):
            continue
        estatico, tipo, nombre, params = g.groups()
        pasar = []
        for x in partir(params):
            decl = x.split("=")[0].split()
            pasar.append((decl[0] + " " if decl[0] in ("ref", "out", "in") else "") + decl[-1])
        salida.append("%s%s%s %s(%s) => %s.%s(%s);" % (sangria, "static " if estatico else "", tipo, nombre, params,
                                                     clase if estatico else campo, nombre, ", ".join(pasar)))
    if not salida:
        sys.exit("%s: no usa ningun metodo de %s (sobra la marca)" % (ruta, parte))
    return salida


def expandir(rutas):
    for ruta in rutas:
        lineas = open(os.path.join(RAIZ, ruta), encoding="utf-8-sig").read().split("\n")
        salida, total = [], 0
        for linea in lineas:
            g = MARCA_REENVIOS.match(linea)
            nuevas = reenvios(ruta, g.group(2), g.group(3), g.group(1)) if g else [linea]
            total += len(nuevas) if g else 0
            salida += nuevas
        if total:
            open(os.path.join(RAIZ, ruta), "w", encoding="utf-8").write("\n".join(salida))
            print("%s: %d reenvios" % (ruta.split("/")[-1], total))


def acoplamiento(filas, salida):
    """Reenvios por parte (todos los destinos del plan y sus hermanos del mismo prefijo): a quien llama y que."""
    carpeta = os.path.dirname(filas[0]["destino"])
    prefijo = os.path.commonprefix([os.path.basename(f["destino"]) for f in filas]).split(".")[0]
    tabla = []
    for archivo in sorted(os.listdir(os.path.join(RAIZ, carpeta))):
        if not archivo.startswith(prefijo) or not archivo.endswith(".cs"):
            continue
        texto = open(os.path.join(RAIZ, carpeta, archivo), encoding="utf-8-sig").read()
        clase = re.search(r"\bclass\s+(\w+)", m.limpiar(texto))
        if not clase or not re.search(r"sealed class %s\s*:" % clase.group(1), texto):
            continue
        destinos = {}
        for linea in texto.split("\n"):
            g = REENVIO.match(linea)
            if g:
                a = g.group(2)
                a = "fachada" if a == "m" else a[len(prefijo):] if a.startswith(prefijo) else a[0].upper() + a[1:]
                destinos.setdefault(a, []).append(g.group(1))
        nombre = clase.group(1)[len(prefijo):]
        total = sum(len(v) for v in destinos.values())
        detalle = "; ".join("%s: %s" % (k, " ".join(v)) for k, v in sorted(destinos.items()))
        tabla.append((total, nombre, len(destinos), detalle))
    with open(os.path.join(RAIZ, salida), "w", encoding="utf-8") as s:
        s.write("# Reenvios por parte (mover.py --acoplamiento). No cuenta el estado compartido ni los miembros de Contexto.\n")
        s.write("parte\treenvios\tdestinos\tdetalle\n")
        for total, nombre, n, detalle in sorted(tabla, key=lambda x: (-x[0], x[1])):
            s.write("%s\t%d\t%d\t%s\n" % (nombre, total, n, detalle))
        s.write("total\t%d\t\t\n" % sum(x[0] for x in tabla))
    print("%d partes, %d reenvios -> %s" % (len(tabla), sum(x[0] for x in tabla), salida))


def contiene(destino, trozo):
    a = [x.strip() for x in destino if x.strip()]
    b = [x.strip() for x in trozo if x.strip()]
    return any(a[i:i + len(b)] == b for i in range(len(a) - len(b) + 1))


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    if sys.argv[1] == "--reenvios":
        return expandir([os.path.relpath(os.path.abspath(a), RAIZ) for a in sys.argv[2:]])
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

    if "--acoplamiento" in sys.argv:
        return acoplamiento(filas, sys.argv[sys.argv.index("--acoplamiento") + 1])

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
            g = re.match(r"^(\s*)//@(mover|accesos)\s+(\S+)\s*$", linea)   # las de reenvios van en la segunda pasada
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
    expandir(destinos)   # segunda pasada: las firmas y los usos ya estan en su sitio
    print("%d rangos movidos (%d lineas) a %d archivos" % (len(filas), sum(f["hasta"] - f["desde"] + 1 for f in filas), len(destinos)))


if __name__ == "__main__":
    main()
