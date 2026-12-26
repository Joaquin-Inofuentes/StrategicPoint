# -*- coding: utf-8 -*-
"""Edificios a los que se puede entrar: plantas por nivel en grilla de 1 m, escaleras y validacion de recorrido."""
from collections import deque

def R(x, y, w, d, n): return (x, y, w, d, n)

def _pisos(n, rooms, doors, desde=1, alto=3.0): return [dict(h=(desde+i)*alto, rooms=rooms, doors=doors) for i in range(n)]

# puerta: (x, y, "h"|"v") = borde superior / izquierdo de la celda (x, y)
P = {}
def prefab(cod, nombre, w, d, uso, niveles, escaleras, color):
    P[cod] = dict(cod=cod, nombre=nombre, w=w, d=d, uso=uso, niveles=niveles, escaleras=escaleras, color=color)

prefab("C","CASA ABANDONADA",12,16,"Guarnición de 1 escuadra; azotea para francotirador.",
 [dict(h=0, rooms=[R(0,0,12,4,"Galería"),R(0,4,7,7,"Sala"),R(7,4,5,7,"Cocina"),R(0,11,8,5,"Dormitorio"),R(8,11,4,5,"Baño")],
       doors=[(5,0,"h"),(6,0,"h"),(3,4,"h"),(7,7,"v"),(3,11,"h"),(8,13,"v"),(6,16,"h")]),
  dict(h=3, rooms=[R(0,4,6,6,"Dormitorio 2"),R(6,4,6,6,"Dormitorio 3"),R(0,10,12,6,"Estar alto"),R(0,0,12,4,"Balcón")],
       doors=[(6,7,"v"),(2,10,"h"),(9,10,"h"),(4,4,"h")]),
  dict(h=6, rooms=[R(0,4,12,12,"Azotea")], doors=[])],
 [(10,9,0,"escalera"),(1,14,1,"marinera")], (176,150,120))

prefab("D","EDIFICIO ABANDONADO",20,20,"4 plantas: ametralladoras a distintas alturas; se derrumba con artillería.",
 [dict(h=0, rooms=[R(0,0,8,8,"Local 1"),R(12,0,8,8,"Local 2"),R(8,0,4,20,"Hall"),R(0,8,8,12,"Depósito"),R(12,8,8,12,"Cochera")],
       doors=[(9,0,"h"),(10,0,"h"),(3,0,"h"),(16,0,"h"),(8,4,"v"),(12,4,"v"),(8,12,"v"),(12,12,"v"),(10,20,"h"),(16,20,"h")])] +
 [dict(h=3*k, rooms=[R(0,0,8,10,f"Depto {k}A"),R(12,0,8,10,f"Depto {k}B"),R(8,0,4,20,"Palier"),R(0,10,8,10,f"Depto {k}C"),R(12,10,8,10,f"Depto {k}D")],
       doors=[(8,5,"v"),(12,5,"v"),(8,15,"v"),(12,15,"v")]) for k in (1,2,3)] +
 [dict(h=12, rooms=[R(0,0,20,20,"Azotea")], doors=[])],
 [(9,17,0,"escalera"),(10,17,1,"escalera"),(9,17,2,"escalera"),(10,17,3,"escalera")], (158,148,140))

prefab("F","FÁBRICA ABANDONADA",52,36,"Combate interior de infantería; pasarelas dominan la nave; un tanque liviano entra por el portón.",
 [dict(h=0, rooms=[R(0,0,36,28,"Nave de máquinas"),R(36,0,16,14,"Depósito"),R(36,14,16,14,"Sala de calderas"),R(0,28,14,8,"Oficinas"),R(14,28,12,8,"Vestuarios"),R(26,28,26,8,"Muelle de carga")],
       doors=[(x,0,"h") for x in range(15,20)]+[(36,7,"v"),(36,8,"v"),(36,20,"v"),(6,28,"h"),(20,28,"h"),(30,28,"h"),(31,28,"h"),(44,14,"h"),(40,36,"h"),(41,36,"h"),(0,32,"v"),(52,7,"v")]),
  dict(h=5, rooms=[R(0,0,4,28,"Pasarela oeste"),R(4,24,32,4,"Pasarela sur"),R(32,0,4,24,"Pasarela este"),R(36,0,16,28,"Entrepiso"),R(0,28,14,8,"Gerencia")],
       doors=[(2,24,"h"),(4,25,"v"),(4,26,"v"),(34,24,"h"),(32,25,"v"),(36,12,"v"),(36,25,"v"),(2,28,"h")]),
  dict(h=9, rooms=[R(0,0,52,36,"Techo")], doors=[])],
 [(1,1,0,"escalera"),(50,26,0,"escalera"),(12,34,0,"escalera"),(50,1,1,"marinera"),(12,34,1,"escalera")], (150,112,92))

prefab("B","BARRACAS ABANDONADAS",12,40,"Refugio de 2 escuadras; la armería se puede saquear.",
 [dict(h=0, rooms=[R(0,0,12,6,"Guardia"),R(0,6,12,20,"Cuadra de literas"),R(0,26,6,8,"Armería"),R(6,26,6,8,"Baños"),R(0,34,12,6,"Comedor")],
       doors=[(5,0,"h"),(6,0,"h"),(5,6,"h"),(2,26,"h"),(8,26,"h"),(5,34,"h"),(6,34,"h"),(6,30,"v"),(5,40,"h"),(12,15,"v")]),
  dict(h=3, rooms=[R(0,0,12,26,"Altillo"),R(0,26,12,14,"Depósito alto")], doors=[(5,26,"h"),(6,26,"h")]),
  dict(h=6, rooms=[R(0,0,12,40,"Techo")], doors=[])],
 [(10,2,0,"escalera"),(1,38,0,"escalera"),(1,2,1,"marinera")], (132,128,96))

prefab("S","SILO",12,12,"Observatorio: la cúpula ve 400 m; subida expuesta por escalera marinera.",
 [dict(h=0, rooms=[R(2,2,8,8,"Tolva")], doors=[(5,2,"h")])] +
 [dict(h=6*k, rooms=[R(2,2,8,8,f"Plataforma {k}")], doors=[]) for k in (1,2,3)] +
 [dict(h=24, rooms=[R(1,1,10,10,"Cúpula")], doors=[])],
 [(3,8,0,"marinera"),(8,8,1,"marinera"),(8,3,2,"marinera"),(3,3,3,"marinera")], (196,198,200))

prefab("T","TORRETA DE VIGÍA",8,8,"1 tirador; +50 % de visión; cae con 2 impactos de tanque.",
 [dict(h=0, rooms=[R(1,1,6,6,"Base")], doors=[(3,1,"h")]), dict(h=4, rooms=[R(1,1,6,6,"Descanso")], doors=[]), dict(h=8, rooms=[R(0,0,8,8,"Puesto")], doors=[])],
 [(2,5,0,"marinera"),(5,5,1,"marinera")], (214,210,196))

prefab("R","TORRE DE DESTILACIÓN",12,12,"Pasarelas de refinería; explota si recibe fuego sostenido.",
 [dict(h=0, rooms=[R(1,1,10,10,"Sala de bombas")], doors=[(5,1,"h"),(11,6,"v")])] +
 [dict(h=5*k, rooms=[R(1,1,10,10,f"Pasarela {k}")], doors=[]) for k in (1,2,3)],
 [(2,9,0,"escalera"),(9,9,1,"marinera"),(9,2,2,"marinera")], (170,176,182))

prefab("I","IGLESIA CON CAMPANARIO",16,28,"Hito del pueblo; el campanario es el mejor punto de tiro de la plaza.",
 [dict(h=0, rooms=[R(0,0,6,6,"Campanario"),R(6,0,10,6,"Atrio"),R(0,6,16,16,"Nave"),R(0,22,10,6,"Altar"),R(10,22,6,6,"Sacristía")],
       doors=[(10,0,"h"),(11,0,"h"),(6,3,"v"),(10,6,"h"),(11,6,"h"),(4,22,"h"),(10,25,"v"),(16,25,"v")]),
  dict(h=5, rooms=[R(0,0,6,6,"Coro alto"),R(0,6,16,4,"Galería")], doors=[(2,6,"h")]),
  dict(h=10, rooms=[R(0,0,6,6,"Campanas")], doors=[])],
 [(1,4,0,"escalera"),(4,1,1,"marinera")], (222,206,172))

prefab("G","GALPÓN DE ACOPIO",36,48,"Entran vehículos livianos; taller o depósito capturable.",
 [dict(h=0, rooms=[R(0,0,36,36,"Acopio"),R(0,36,18,12,"Taller"),R(18,36,18,12,"Repuestos")],
       doors=[(x,0,"h") for x in range(15,21)]+[(8,36,"h"),(9,36,"h"),(26,36,"h"),(18,42,"v"),(0,18,"v"),(36,18,"v")]),
  dict(h=5, rooms=[R(0,36,36,12,"Altillo")], doors=[]),
  dict(h=8, rooms=[R(0,0,36,48,"Techo")], doors=[])],
 [(1,35,0,"escalera"),(34,46,1,"marinera")], (146,124,104))
P["G"]["escaleras"] = [(1,37,0,"escalera"),(34,46,1,"marinera")]

def bordes(nivel):
    """Muros como bordes unitarios: {(x,y,'h'|'v'): 'muro'|'puerta'|'ventana'}."""
    cuarto = {}
    for i,(x,y,w,d,_) in enumerate(nivel["rooms"]):
        for a in range(x, x+w):
            for b in range(y, y+d): cuarto[(a,b)] = i
    E = {}
    for (a,b),i in cuarto.items():
        for k,(na,nb),e in (("v",(a-1,b),(a,b,"v")), ("v",(a+1,b),(a+1,b,"v")), ("h",(a,b-1),(a,b,"h")), ("h",(a,b+1),(a,b+1,"h"))):
            j = cuarto.get((na,nb))
            if j != i: E[e] = "muro" if j is not None or (e[0]+e[1]) % 4 < 2 else "ventana"
    for d in nivel["doors"]: E[d] = "puerta"
    return cuarto, E

def recorrer(pf):
    """Desde la calle: alcanza cada ambiente de cada nivel? Devuelve (alcanzados, total, faltantes, entradas)."""
    datos = [bordes(n) for n in pf["niveles"]]
    cuarto0, E0 = datos[0]
    entradas = []
    for (a,b,o),t in E0.items():
        if t != "puerta": continue
        lados = [(a,b), (a,b-1) if o == "h" else (a-1,b)]
        fuera = [c for c in lados if c not in cuarto0]
        if len(fuera) == 1: entradas.append([c for c in lados if c in cuarto0][0])
    q = deque((0,a,b) for a,b in entradas); visto = set(q)
    saltos = {}
    for x,y,k,_ in pf["escaleras"]:
        saltos.setdefault((k,x,y), []).append((k+1,x,y)); saltos.setdefault((k+1,x,y), []).append((k,x,y))
    while q:
        k,a,b = q.popleft(); cuarto, E = datos[k]
        vec = []
        for na,nb,e in ((a-1,b,(a,b,"v")), (a+1,b,(a+1,b,"v")), (a,b-1,(a,b,"h")), (a,b+1,(a,b+1,"h"))):
            if (na,nb) in cuarto and E.get(e) in (None,"puerta"): vec.append((k,na,nb))
        vec += [c for c in saltos.get((k,a,b), []) if (c[1],c[2]) in datos[c[0]][0]]
        for c in vec:
            if c not in visto: visto.add(c); q.append(c)
    total = sum(len(n["rooms"]) for n in pf["niveles"]); ok = 0; faltan = []
    for k,n in enumerate(pf["niveles"]):
        cuarto = datos[k][0]
        for i,r in enumerate(n["rooms"]):
            if any((k,a,b) in visto for (a,b),j in cuarto.items() if j == i): ok += 1
            else: faltan.append(f"{k}:{r[4]}")
    return ok, total, faltan, len(entradas)

if __name__ == "__main__":
    for c,pf in P.items():
        ok,tot,faltan,ent = recorrer(pf)
        print(c, pf["nombre"], f"{ok}/{tot}", "entradas", ent, faltan)
