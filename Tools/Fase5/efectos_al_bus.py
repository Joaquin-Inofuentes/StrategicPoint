#!/usr/bin/env python3
"""Pasa los pedidos directos de efectos a la fachada del bus (Dibuja.*). Sin IA ni Unity.
Uso: efectos_al_bus.py [--lista] [ARCHIVO.cs ...]   sin archivos: todos los pendientes.
Solo cambia codigo (no comentarios ni cadenas). Lo que devuelve un objeto que se sigue usando (SelectionRingFx, SpawnPlan) queda directo."""
import re, sys
sys.dont_write_bytecode = True
import metricas as m

CLASES = {
    "SpriteFx": ("Sprites", "Lanzar|Explosion"),
    "ImpactFx": ("Choque", "Spawn|SpawnImpactoDeMetralla|SpawnArmorSparks|SpawnExplosion|SpawnMuzzleBlast|SpawnShockwaveRing"),
    "OrderMarkerFx": ("Marca", "Spawn"),
    "SparkleBurstFx": ("Brillo", "Spawn"),
    "Vfx": ("Zona", "Impacto|Explosion|Caida|AvisoCircular|AvisoCono|AvisoLinea|Rayo|Texto"),
}
PATRONES = [(re.compile(r"(?<![\w.])%s%s\.(%s)(?=\s*\()" % (r"(?:SP\.Vfx\.)?" if c == "Vfx" else r"(?:SP\.Presentation\.)?", c, metodos)),
             r"Dibuja.%s.\1" % nuevo) for c, (nuevo, metodos) in CLASES.items()]
# Sesiones en paralelo: estos los pasa el coordinador al final.
AJENOS = re.compile(r"/Combat/Projectile[\w.]*\.cs$|/Camera/|/Player/(PlayerInputDriver|Mando)[\w.]*\.cs$|/Operacion/OperacionDirector[\w.]*\.cs$")
USO = "using SP.Mensajeria;"


def convertir(texto):
    # Un tipo de mas de 300 lineas no puede crecer: ahi (y donde ya se escribia el nombre completo) va SP.Mensajeria.Dibuja sin using.
    tiene = bool(re.search(r"^\s*%s" % re.escape(USO), texto, re.M))
    chico = texto.count("\n") <= 290 and not re.search(r"\bpartial\s+class\b", texto)
    # Los huecos (comentarios y cadenas) se copian tal cual.
    partes, fin, total, cortos = [], 0, 0, 0
    for hueco in list(m.LEXICO.finditer(texto)) + [None]:
        codigo = texto[fin:hueco.start() if hueco else len(texto)]
        for patron, nuevo in PATRONES:
            def cambiar(c):
                nonlocal total, cortos
                total += 1
                if not tiene and (c.group(0).startswith("SP.") or not chico):
                    return "SP.Mensajeria." + c.expand(nuevo)
                cortos += 1
                return c.expand(nuevo)
            codigo = patron.sub(cambiar, codigo)
        partes.append(codigo)
        if hueco:
            partes.append(hueco.group(0))
            fin = hueco.end()
    texto = "".join(partes)
    if cortos and not tiene:
        usos = list(re.finditer(r"^using [\w.]+;[^\n]*?(\r?\n)", texto, re.M))
        if usos:
            texto = texto[:usos[-1].end()] + USO + usos[-1].group(1) + texto[usos[-1].end():]
        else:
            bom = "\ufeff" if texto.startswith("\ufeff") else ""
            texto = bom + USO + ("\r\n" if "\r\n" in texto else "\n") + texto[len(bom):]
    return texto, total


def pendientes():
    duena = m.CANALES["vfx"][1]
    for f in m.archivos("."):
        if m.es_juego(f) and not duena.search(f) and not AJENOS.search(f):
            with open(f, encoding="utf-8", newline="") as h:
                if convertir(h.read())[1]:
                    yield f


if __name__ == "__main__":
    args = [a for a in sys.argv[1:] if a != "--lista"]
    for f in args or sorted(pendientes()):
        with open(f, encoding="utf-8", newline="") as h:
            texto, n = convertir(h.read())
        if "--lista" not in sys.argv:
            with open(f, "w", encoding="utf-8", newline="") as h:
                h.write(texto)
        print("%3d %s" % (n, f))
