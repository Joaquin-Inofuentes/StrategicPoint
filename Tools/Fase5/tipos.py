"""Vista por tipo: lineas sumando partials, y miembros publicos y campos serializados de cada tipo."""
import collections, re
import metricas as m

NS = re.compile(r"^\s*namespace\s+([\w.]+)", re.M)
NIVEL1 = re.compile(r"^(?: {4}|\t)?(?![ \t])(?:\[[^\]\n]*\]\s*)*((?:[a-z]+ )*)(?:class|struct|interface|enum|record)\s+([A-Z_]\w*)", re.M)
DECL = re.compile(r"\b(class|struct|interface|enum|record)\s+([A-Za-z_]\w*)")


def duenio(ruta, codigo):
    """(tipo dueño del archivo, es_partial): el de primer nivel que coincide con el nombre del archivo, o el primero."""
    ns = NS.search(codigo)
    ns = ns.group(1) + "." if ns else ""
    nombre = ruta.split("/")[-1].split(".")[0]
    hallados = NIVEL1.findall(codigo)
    if not hallados:
        return ns + nombre, False
    mods, tipo = next((x for x in hallados if x[1] == nombre), hallados[0])
    return ns + tipo, "partial" in mods.split()


def agrupar(codigos):
    """{tipo: [archivos]} y {tipo: cantidad de archivos que lo declaran partial}."""
    archivos, parciales = collections.defaultdict(list), collections.Counter()
    for f, c in codigos.items():
        t, p = duenio(f, c)
        archivos[t].append(f)
        if p:
            parciales[t] += 1
    return archivos, parciales


def _sin_atributos(cab):
    atributos = ""
    while cab.startswith("["):
        nivel = 0
        for i, ch in enumerate(cab):
            nivel += (ch == "[") - (ch == "]")
            if not nivel:
                break
        atributos += cab[:i + 1]
        cab = cab[i + 1:].lstrip()
    return atributos, cab


def miembros(codigo):
    """{tipo: set de "publico ..." y "serializado ..."}. El codigo llega ya sin comentarios ni cadenas."""
    codigo = re.sub(r"^[ \t]*#.*$", "", codigo, flags=re.M)
    ns = NS.search(codigo)
    ns = ns.group(1) + "." if ns else ""
    salida = collections.defaultdict(set)
    pila, corte, par, inicial = [], 0, 0, 0   # pila de (nombre|None, clase)

    def anotar(cab, bloque):
        if not pila or pila[-1][0] is None:
            return
        atr, cab = _sin_atributos(cab.strip())
        firma = re.split(r"=>|(?<![=!<>+\-*/])=(?![=>])", cab)[0] if "operator" not in cab else cab
        firma = " ".join(firma.split())
        if not firma:
            return
        nombre, clase = pila[-1]
        publico = re.search(r"\bpublic\b", firma) or (clase == "interface")
        campo = not bloque and "(" not in firma and "=>" not in cab and not re.search(r"\b(static|const|readonly|event)\b", firma)
        if publico:
            salida[nombre].add("publico " + firma)
        if re.search(r"\bSerialize(Field|Reference)\b", atr) or (publico and campo and clase in ("class", "struct") and "NonSerialized" not in atr):
            salida[nombre].add("serializado " + firma)

    for i, ch in enumerate(codigo):
        if ch == "(":
            par += 1
        elif ch == ")":
            par -= 1
        elif ch == "{":
            cab = codigo[corte:i].strip()
            d = DECL.search(_sin_atributos(cab)[1].split("(")[0])
            if d and (not pila or pila[-1][0] is not None or pila[-1][1] == "namespace"):
                padre = pila[-1][0] if pila and pila[-1][0] else ns.rstrip(".")
                nombre = (padre + "." if padre else "") + d.group(2)
                if pila and pila[-1][0]:
                    anotar(cab, True)
                salida[nombre].add("declara " + " ".join(_sin_atributos(cab)[1].split()).replace("partial ", ""))
                pila.append((nombre, d.group(1)))
                inicial = i + 1
            elif re.match(r"namespace\b", cab):
                pila.append((None, "namespace"))
            else:
                anotar(cab, True)
                pila.append((None, "otro"))
            corte, par = i + 1, 0
        elif ch == "}":
            if pila:
                nombre, clase = pila.pop()
                if clase == "enum":
                    salida[nombre].add("publico valores " + " ".join(codigo[inicial:i].split()))
            corte = i + 1
        elif ch == ";" and par <= 0:
            anotar(codigo[corte:i], False)
            corte = i + 1
    return salida
