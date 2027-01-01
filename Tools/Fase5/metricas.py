#!/usr/bin/env python3
"""Metricas de la fase 5, sin IA ni Unity. Uso: metricas.py [--salida ARCHIVO.json] [--raiz DIR]
"juego" = Assets/_Project/Scripts sin Editor ni pruebas: es el alcance de todos los umbrales."""
import argparse, collections, json, os, re, subprocess, sys

CARPETA = "Assets/_Project/Scripts/"
AJENO = re.compile(r"/(Editor|Tests|ZzGrabador|TutorialInfo)/|Assets/ZzGrabador/")
CONTROL = {"if", "for", "foreach", "while", "switch", "using", "lock", "catch", "when", "fixed", "else", "return", "new"}
# Carpetas duenas de cada canal: dentro de ellas la llamada es la implementacion, no una llamada directa.
CANALES = {
    "audio": (re.compile(r"\b(?:AudioDirector\.Play\w*|AudioTotal\.Tocar\w*|\w+\.PlayOneShot|AudioSource\.PlayClipAtPoint|"
                         r"SonidosDe\w+\.(?!Clip|Precalentar)\w+|SonidoDeCampo\.Golpe|\w*(?:[Aa]udio|[Ff]uente|[Vv]oz|[Mm]usica)\w*\.Play)\s*\("),
              re.compile(r"/Sonido/|/AudioDirector[\w.]*\.cs$|/Presentation/Sonidos?[A-Z]\w*\.cs$")),
    "analytics": (re.compile(r"\bMetricasBus\.Publicar\s*\(|\bAnalyticsService\b|\bCustomEvent\b"), re.compile(r"/Metricas/")),
    "vfx": (re.compile(r"\b(?:SpriteFx|Vfx|ImpactFx|OrderMarkerFx|SparkleBurstFx|SelectionRingFx)\.(?:Lanzar|Spawn\w*|Explosion|Aviso\w+|"
                       r"Impacto|Habilidad|Rayo|Estado|Caida|Trazador|Texto)\s*\("),
            re.compile(r"/Vfx/|/Efectos/|/Mil/Vfx/|/[\w.]*Fx[\w.]*\.cs$")),
}
CARPETAS_RED = re.compile(r"/Red/")
BUSQUEDA = re.compile(r"\b(?:FindAnyObjectByType|FindFirstObjectByType|FindObjectsByType|FindObjectOfType|FindObjectsOfType|"
                      r"FindObjectsOfTypeAll|FindGameObjectsWithTag|FindWithTag|FindGameObjectWithTag)\b|\bGameObject\.Find\s*\(")
SINGLETON = re.compile(r"\bstatic\s+(?:readonly\s+)?[\w<>.]+\s+(?:Instance|Instancia|Current|Actual)\b\s*(?:[;={]|$)", re.M)
MODELO = re.compile(r"/Scripts/(Core|Combat|Actors|Ai|Vehicles|Dominio)/")
VISTA = re.compile(r"\bSP\.(Presentation|UI|Efectos|Vfx|Sonido|CameraRig)\b")
TIPO = re.compile(r"\b(?:class|struct|interface|enum|record)\s+([A-Z]\w*)")
LEXICO = re.compile(r'//[^\n]*|/\*.*?\*/|(?:\$@|@\$|@)"(?:""|[^"])*"|\$?"(?:\\.|[^"\\\n])*"|\'(?:\\.|[^\'\\\n])+\'', re.S)


def limpiar(texto):
    """Saca comentarios y cadenas conservando los saltos de linea."""
    return LEXICO.sub(lambda m: ('""' if m.group(0)[0] in '"@$\'' else "") + "\n" * m.group(0).count("\n"), texto)


def bloques(codigo):
    """Bloques { } con su cabecera: (tipo, linea_ini, linea_fin, pos_ini, pos_fin). tipo: metodo, update, bucle u otro."""
    salida, pila, corte, linea, parentesis = [], [], 0, 1, 0
    for i, c in enumerate(codigo):
        if c == "\n":
            linea += 1
        elif c == "(":
            parentesis += 1
        elif c == ")":
            parentesis -= 1
        elif c == "{":
            cab = codigo[corte:i].strip()
            cab = re.sub(r"^(?:\s*\[[^\]]*\])+", "", cab).strip()
            tipo, ini = "otro", linea
            if re.match(r"(?:for|foreach|while|do)\b", cab):
                tipo = "bucle"
            else:
                m = re.search(r"([\w>\]\)?]+)\s+([A-Za-z_]\w*)\s*(?:<[^<>()]*>)?\s*\(.*\)\s*(?:where\b[^{]*)?$", cab, re.S)
                ctor = re.match(r"(?:public|private|protected|internal)\s+[A-Z]\w*\s*\(.*\)\s*(?::\s*(?:base|this)\s*\(.*\))?$", cab, re.S)
                if (m and m.group(2) not in CONTROL and m.group(1) not in CONTROL and "=" not in cab.split("(")[0]) or ctor:
                    tipo = "update" if m and m.group(2) in ("Update", "LateUpdate", "FixedUpdate") else "metodo"
            pila.append((tipo, ini, i))
            corte = i + 1
        elif c == "}":
            if pila:
                tipo, ini, pos = pila.pop()
                salida.append((tipo, ini, linea, pos, i))
            corte = i + 1
        elif c == ";" and parentesis <= 0:
            corte = i + 1
    return salida


def archivos(raiz):
    r = subprocess.check_output(["git", "-C", raiz, "ls-files", "--cached", "--others", "--exclude-standard", "--", "Assets/*.cs"], text=True)
    return [f for f in r.splitlines() if os.path.isfile(os.path.join(raiz, f))]


def leer(raiz, f):
    with open(os.path.join(raiz, f), encoding="utf-8-sig", errors="replace") as h:
        return h.read()


def es_juego(f):
    return f.startswith(CARPETA) and not AJENO.search(f)


def tamanos(lineas):
    v = sorted(lineas.values())
    return {"archivos": len(v), "lineas": sum(v), "mas_de_300": sum(x > 300 for x in v), "mas_de_600": sum(x > 600 for x in v),
            "maximo": v[-1] if v else 0, "p90": v[int(0.9 * (len(v) - 1))] if v else 0}


def duplicacion(codigos, ventana=12):
    """% de lineas con contenido que caen en un tramo de `ventana` lineas repetido (en el mismo u otro archivo)."""
    vistas, utiles, total = collections.defaultdict(list), {}, 0
    for f, c in codigos.items():
        u = [x for x in (" ".join(l.split()) for l in c.split("\n")) if x not in ("", "{", "}", "};") and not x.startswith(("using ", "namespace "))]
        utiles[f] = u
        total += len(u)
        for i in range(len(u) - ventana + 1):
            vistas[hash(tuple(u[i:i + ventana]))].append((f, i))
    marcadas = {(f, j) for sitios in vistas.values() if len(sitios) > 1 for f, i in sitios for j in range(i, i + ventana)}
    return round(100.0 * len(marcadas) / max(total, 1), 2)


def medir(raiz):
    todos = archivos(raiz)
    texto = {f: leer(raiz, f) for f in todos}
    lineas = {f: t.count("\n") for f, t in texto.items()}
    juego = [f for f in todos if es_juego(f)]
    codigo = {f: limpiar(texto[f]) for f in juego}

    tipos_red = set()
    for f in juego:
        if CARPETAS_RED.search(f):
            tipos_red.update(TIPO.findall(codigo[f]))
    propios_fuera = set()
    for f in juego:
        if not CARPETAS_RED.search(f):
            propios_fuera.update(TIPO.findall(codigo[f]))
    tipos_red = {t for t in tipos_red - propios_fuera if len(t) > 2}   # P, T, F: parametros genericos
    red = re.compile(r"\b(?:%s)\b" % "|".join(sorted(tipos_red)) if tipos_red else r"(?!)")

    directas = {k: {} for k in list(CANALES) + ["red"]}
    busquedas, calientes, singletons, capas, largos = {}, {}, {}, {}, []
    parciales = collections.defaultdict(set)
    interfaces = eventos = publicar = suscribir = 0
    for f in juego:
        c = codigo[f]
        for canal, (patron, duena) in CANALES.items():
            if not duena.search(f):
                n = len(patron.findall(c))
                if n:
                    directas[canal][f] = n
        if not CARPETAS_RED.search(f):
            n = len(red.findall(c))
            if n:
                directas["red"][f] = n
        bs = bloques(c)
        largos += [(f, ini, fin - ini + 1) for t, ini, fin, _, _ in bs if t in ("metodo", "update") and fin - ini + 1 > 60]
        hallazgos = [m.start() for m in BUSQUEDA.finditer(c)]
        if hallazgos:
            busquedas[f] = len(hallazgos)
            n = sum(any(t in ("update", "bucle") and a < p < b for t, _, _, a, b in bs) for p in hallazgos)
            if n:
                calientes[f] = n
        n = len(SINGLETON.findall(c))
        if n:
            singletons[f] = n
        if MODELO.search(f):
            n = len(VISTA.findall(c))
            if n:
                capas[f] = n
        ns = re.search(r"^\s*namespace\s+([\w.]+)", c, re.M)
        for m in re.finditer(r"\bpartial\s+(?:class|struct)\s+(\w+)", c):
            parciales[(ns.group(1) if ns else "") + "." + m.group(1)].add(f)
        interfaces += len(re.findall(r"\binterface\s+I\w+", c))
        eventos += len(re.findall(r"\b(?:struct|class)\s+\w+(?:Event|Evento)\b", c))
        publicar += len(re.findall(r"EventBus\.Instance\.Publish\b|\bbus\.Publish\b", c))
        suscribir += len(re.findall(r"\.Subscribe<", c))

    lj = {f: lineas[f] for f in juego}
    repartidas = {k: sorted(v) for k, v in parciales.items() if len(v) > 1}
    pruebas = [f for f in todos if "/Editor/" in f and f.startswith(CARPETA)]
    ids = sorted({i for f in pruebas for i in re.findall(r'\[Coherencia\("([^"]+)"', texto[f])})
    rojas = []
    base = os.path.join(raiz, "Docs/FASE_TOTAL/linea_base.tsv")
    totales = {}
    if os.path.exists(base):
        for l in open(base, encoding="utf-8"):
            p = l.rstrip("\n").split("\t")
            if l.startswith("#"):
                continue
            if p[0].endswith("_falla"):
                rojas.append(p[1])
            elif len(p) == 2:
                totales[p[0]] = int(p[1])
    suma = lambda d: {"total": sum(d.values()), "archivos": len(d), "por_archivo": dict(sorted(d.items(), key=lambda x: (-x[1], x[0])))}
    import tipos   # aca para no importar en circulo
    return {
        "commit": subprocess.check_output(["git", "-C", raiz, "rev-parse", "HEAD"], text=True).strip(),
        "tamano": {
            "juego": tamanos(lj),
            "juego_por_tipo": {("tipos" if k == "archivos" else k): v for k, v in tamanos({t: sum(lj[f] for f in fs) for t, fs in tipos.agrupar(codigo)[0].items()}).items()},
            "editor_y_pruebas_propias": tamanos({f: lineas[f] for f in pruebas}),
            "vfx_cursada": tamanos({f: lineas[f] for f in todos if f.startswith("Assets/E_VFX/") and not AJENO.search(f)}),
            "todo_assets": tamanos(lineas),
            "top20": [[f, n] for f, n in sorted(lj.items(), key=lambda x: (-x[1], x[0]))[:20]],
        },
        "metodos_mas_de_60": {"total": len(largos), "lista": sorted(largos, key=lambda x: -x[2])},
        "clases_parciales_repartidas": {"total": len(repartidas), "lista": repartidas},
        "directas": {k: suma(v) for k, v in directas.items()},
        "bus": {"publicaciones": publicar, "suscripciones": suscribir, "tipos_de_evento": eventos},
        "interfaces": interfaces,
        "asmdef_propios": len([1 for d, _, fs in os.walk(os.path.join(raiz, "Assets/_Project")) for x in fs if x.endswith(".asmdef")]),
        "singletons": suma(singletons),
        "busquedas": suma(busquedas),
        "busquedas_calientes": suma(calientes),
        "capas_violaciones": suma(capas),
        "duplicacion_pct": duplicacion(codigo),
        "pruebas": {"coherencia_atributos": len(ids),
                    # Lo que corrio el porton final de la fase 4; linea_base.tsv quedo vieja y sus totales son solo el piso del porton.
                    "porton_final_fase4": {"coherencia": 843, "checks_total": 254, "fuente": "Docs/FASE_4/INFORME.md"},
                    "linea_base_piso": totales, "rojas_conocidas": rojas, "reapuntadas": 0, "borradas": 0},
        "build_publicado": {"peso_mib": 204.66, "archivos": 18, "datos_bytes": 195464732, "itch_build": 3015685, "codigo": "8ccd70045"},
        "no_medido": ["fps", "memoria del web", "basura por cuadro (solo las rojas conocidas)", "tiempo de carga",
                      "tiempo de build", "tiempo de compilacion", "tokens por etapa"],
        "lineas_por_archivo": {f: lineas[f] for f in todos},
    }


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("--salida")
    ap.add_argument("--raiz", default=os.path.join(os.path.dirname(os.path.abspath(__file__)), "../.."))
    a = ap.parse_args()
    r = medir(os.path.abspath(a.raiz))
    if a.salida:
        os.makedirs(os.path.dirname(os.path.abspath(a.salida)), exist_ok=True)
        with open(a.salida, "w", encoding="utf-8") as h:
            json.dump(r, h, ensure_ascii=False, indent=1)
            h.write("\n")
    j = r["tamano"]["juego"]
    print("juego: %(archivos)d archivos, %(lineas)d lineas, >300 %(mas_de_300)d, >600 %(mas_de_600)d, max %(maximo)d, p90 %(p90)d" % j)
    print("directas: " + ", ".join("%s %d" % (k, v["total"]) for k, v in r["directas"].items()))
    print("singletons %d, busquedas %d (calientes %d), metodos>60 %d, capas %d, parciales repartidas %d, duplicacion %s%%" % (
        r["singletons"]["total"], r["busquedas"]["total"], r["busquedas_calientes"]["total"], r["metodos_mas_de_60"]["total"],
        r["capas_violaciones"]["total"], r["clases_parciales_repartidas"]["total"], r["duplicacion_pct"]))
