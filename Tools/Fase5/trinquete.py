#!/usr/bin/env python3
"""Prueba trinquete de la fase 5: falla si algo empeora respecto de Tools/Fase5/umbrales.json. Sin Unity.
Uso: trinquete.py            comprueba; sale con 1 si hay empeoramientos
     trinquete.py --bajar    baja los umbrales a lo medido (nunca sube ninguno; exige estar en verde)"""
import json, os, sys
import metricas as m

AQUI = os.path.dirname(os.path.abspath(__file__))
RAIZ = os.path.abspath(os.path.join(AQUI, "../.."))
UMBRALES = os.path.join(AQUI, "umbrales.json")
# La sesion de musica trabaja ahi (rama claude/musica): sin tope hasta que se una; despues se quita la excepcion.
EXENTOS = ("Assets/_Project/Scripts/Sonido/Usuario/",)
CONTEOS = ("singletons", "busquedas", "busquedas_calientes", "capas_violaciones")


def actual():
    r = m.medir(RAIZ)
    grandes = {f: n for f, n in r["lineas_por_archivo"].items() if n > 300 and "/Tests/" not in f and not f.startswith(EXENTOS)
               and f.startswith((m.CARPETA, "Assets/E_VFX/"))}
    j = r["tamano"]["juego"]
    topes = {"mas_de_300": j["mas_de_300"], "mas_de_600": j["mas_de_600"], "maximo": j["maximo"],
             "metodos_mas_de_60": r["metodos_mas_de_60"]["total"], "parciales_repartidas": r["clases_parciales_repartidas"]["total"]}
    por_archivo = {}
    for k in CONTEOS:
        topes[k], por_archivo[k] = r[k]["total"], r[k]["por_archivo"]
    for k, v in r["directas"].items():
        topes["directas_" + k], por_archivo["directas_" + k] = v["total"], v["por_archivo"]
    return {"topes": topes, "minimos": {"coherencia_atributos": r["pruebas"]["coherencia_atributos"]},
            "rojas": sorted(r["pruebas"]["rojas_conocidas"]), "grandes": grandes, "por_archivo": por_archivo}


def comparar(u, a):
    mal = []
    for f, n in sorted(a["grandes"].items()):
        tope = u["grandes"].get(f, 300)
        if n > tope:
            mal.append("%s: %d lineas, tope %d" % (f.replace("Assets/", ""), n, tope))
    for k, n in a["topes"].items():
        if n > u["topes"][k]:
            antes = u["por_archivo"].get(k, {})
            donde = [f.split("/")[-1] for f, v in a["por_archivo"].get(k, {}).items() if v > antes.get(f, 0)]
            mal.append("%s: %d, tope %d %s" % (k, n, u["topes"][k], " ".join(donde[:3])))
    for k, n in a["minimos"].items():
        if n < u["minimos"][k]:
            mal.append("%s bajo de %d a %d (pruebas borradas)" % (k, u["minimos"][k], n))
    nuevas = sorted(set(a["rojas"]) - set(u["rojas"]))
    if nuevas:
        mal.append("rojas agregadas a la linea base: " + " ".join(nuevas))
    return mal


def guardar(u):
    with open(UMBRALES, "w") as h:
        json.dump(u, h, indent=1, sort_keys=True)
        h.write("\n")


if __name__ == "__main__":
    a = actual()
    if not os.path.exists(UMBRALES):
        guardar(a)
        sys.exit("umbrales creados")
    u = json.load(open(UMBRALES))
    mal = comparar(u, a)
    for x in mal[:12]:
        print("FALLA", x)
    if mal:
        sys.exit("TRINQUETE FALLA: %d" % len(mal))
    if "--bajar" in sys.argv:
        a["topes"] = {k: min(v, u["topes"][k]) for k, v in a["topes"].items()}
        a["grandes"] = {f: min(n, u["grandes"].get(f, n)) for f, n in a["grandes"].items()}
        a["minimos"] = {k: max(v, u["minimos"][k]) for k, v in a["minimos"].items()}
        guardar(a)
        print("umbrales bajados")
    print("TRINQUETE OK")
