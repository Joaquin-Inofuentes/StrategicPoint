#!/usr/bin/env python3
"""Fuente de la lista de familias. Escribe ../familias.md y ../lotes/lote_NN.txt (reparto por autor)."""
import os
G = {
"Impactos": """impacto_metal|chapa: abanicos de chispas (PILOTO, ya hecho)
impacto_concreto|cascotes en abanico, polvo pegado a la pared y marca de grieta
impacto_madera|astillas largas que giran y aserrin
impacto_tierra|surtidor de terrones vertical y embudo de polvo
impacto_arena|penacho de arena en cono que cae, anillos bajos
impacto_vidrio|esquirlas en estrella radial y telarana de grietas
impacto_carne|salpicadura corta y direccional, discreta
impacto_vegetacion|hojas que flotan y ramitas
impacto_blindaje|rebote: cinta de trazador desviada y chispas rasantes
impacto_pesado|calibre grande: onda, corona de polvo y esquirlas
impacto_perforante|entrada y chorro de salida a lo largo de la normal
impacto_energia|disipacion hexagonal de escudo""",
"Explosiones": """explosion_hongo|columna y sombrero (PILOTO, ya hecho)
explosion_granada|metralla radial plana y polvo bajo
explosion_mortero|surtidor en V invertida de tierra
explosion_combustible|bola de fuego que rueda y sube, gotas ardiendo
explosion_cadena|varias explosiones encadenadas con retardo, en linea, circulo o zigzag
explosion_racimo|estallidos secundarios que caen en parabola
explosion_aerea|estallido en el aire (Alto) con fragmentos que llueven
explosion_implosion|converge hacia dentro y luego revienta (Velocidad negativa)
explosion_direccional|carga hueca: cono hacia un lado
explosion_termobarica|doble onda, domo que crece
explosion_emp|anillos electricos y cintas sin fuego
explosion_fragmentacion|esquirlas largas en estrella de N puntas""",
"Bocas de fuego": """boca_pistola|fogonazo pequeno en estrella
boca_fusil|lengua de fuego con venteos laterales segun freno de boca
boca_escopeta|cono ancho de postas y humo
boca_ametralladora|rafaga pulsada (Pulsos) con casquillos
boca_canon|anillo de humo, onda en el piso y fogonazo enorme
boca_lanzacohetes|chorro trasero y delantero
casquillos|expulsion de vainas laton en arco, distintos ritmos y patrones
trazadora|cintas rectas/cruzadas que avanzan
silenciador|bocanada contenida de humo en anillos
boca_energia|carga que converge y descarga (anillos, hexagonos)""",
"Proyectiles y estelas": """estela_cohete|chorro a lo largo de un camino con humo que queda
estela_misil_guiado|camino curvo (helice, lazo) con propulsor
estela_granada|parabola punteada
estela_flecha|estela fina con pluma
proyectil_plasma|bolas sucesivas a lo largo de un camino
proyectil_magico|orbitas alrededor de un eje que avanza
bengala|sube, se abre y cuelga
lanzallamas|cono de fuego sostenido con forma variable (barrido, doble, espiral)
morterazo_salida|parabola de salida y humo del tubo
haz_laser|rayos y cintas continuas con pulsos""",
"Fuego, humo y brasas": """fogata|llamas en disco con brasas que suben
incendio_linea|frente de fuego en linea, arco o cruz
pared_de_fuego|muro vertical de llamas en grilla
tornado_de_fuego|helice ascendente
antorcha|llama alta y fina
humo_columna|columnas simples, dobles o en corona
humo_tactico|nube de cobertura con forma (domo, muro, anillo)
granada_humo|rociado por varios venteos
brasas_viento|brasas arrastradas de lado en capas
chimenea|bocanadas pulsadas
combustion_residual|charco ardiente con pequenas lenguas
pirotecnia|fuegos artificiales de distintas figuras""",
"Agua, barro, nieve y clima": """salpicadura_agua|corona de gotas y anillos
geiser|columna de agua pulsada
estela_vadeo|V en la superficie
cascada|cortina que cae y niebla abajo
lluvia_local|lluvia bajo una nube con salpicaduras
charco_ondas|anillos concentricos en distintos puntos
salpicadura_barro|pegotes balisticos y manchas
rafaga_nieve|copos en espiral o racha
granizo|piedras que caen y rebotan
tormenta_arena|pared rasante que avanza
niebla_rastrera|bancos bajos en formas
rayo_meteorologico|descarga de cielo a suelo con quemadura""",
"Electricidad, energia y arcano": """cortocircuito|chispazos cortos en puntos de un panel
arco_voltaico|arcos entre dos o mas postes
jaula_electrica|rayos en cadena formando poligonos
esfera_de_plasma|esfera con filamentos
portal|anillo vertical/horizontal con torbellino
teletransporte|columna de anillos que sube o baja
escudo_energia|domo/panal que aparece y se rompe
runa_flotante|runas que orbitan
vacio_arcano|succion hacia un punto y colapso
haz_orbital|reticula y columna que baja
cristalizacion|cristales que brotan en formas
onda_psionica|ondas ovaladas, cintas en onda""",
"Habilidades de area": """runa_de_area|sello, columnas y cintas (PILOTO, ya hecho)
onda_de_choque_area|anillos con dientes, pinchos o polvo
curacion_area|cruces y hojas que suben en formas
golpe_de_suelo|grietas radiales y rocas
lluvia_de_flechas|caida en patrones
meteorito|cae en diagonal y estalla
nova_de_hielo|pinchos en corona y copos
pozo_toxico|burbujas y vapores en charco
remolino_de_hojas|vortice vegetal
domo_protector|cupula con nervaduras
grito_de_guerra|sectores y arcos expansivos
invocacion|circulo, pilares y criatura de humo
muro_de_piedra|bloques que se levantan en linea/arco
campo_gravitatorio|orbitas que se cierran""",
"Estados sobre unidades": """estado_quemado|llamas alrededor del cuerpo (Alto 1.8, Sigue)
estado_congelado|cristales a los pies y escarcha
estado_envenenado|burbujas que suben en patrones
estado_aturdido|estrellas orbitando la cabeza
estado_electrificado|arcos pegados al cuerpo
estado_curando|cruces y anillos ascendentes
estado_escudo|placas o anillos alrededor
estado_potenciado|flechas y cintas ascendentes
estado_debilitado|gotas y sombras que caen (lentitud, sangrado, silencio)
estado_marcado|marcas sobre la cabeza y reticulas""",
"Avisos y marcadores": """aviso_circular|telegrafico de area circular con relleno
aviso_cono|abanicos de distinto angulo y cantidad
aviso_linea|carriles simples, multiples o en cruz
aviso_impacto|reticula que se cierra
marcador_orden|ordenes RTS: mover, atacar, defender, patrullar (flechas y sellos)
marcador_captura|punto de control con progreso y banderines
marcador_objetivo|balizas y columnas de luz
marcador_peligro|cruces, triangulos y perimetros parpadeantes (Pulsos)""",
"Vehiculos y maquinaria": """escape_motor|bocanadas pulsadas de escape simple/doble
polvo_de_ruedas|dos o cuatro estelas traseras
rotor_downwash|anillos de polvo bajo helicoptero
dano_vehiculo|humo y chispas segun gravedad
derrape|arcos de polvo y marcas
propulsor|toberas en linea/anillo
soldadura_taller|chorros de chispas intermitentes y vapor
derribo_vehiculo|piezas que saltan, fuego y columna""",
"Muertes, apariciones e infeccion": """muerte_disolucion|el cuerpo se deshace en particulas que suben
muerte_colapso|polvo que cae donde estaba
aparicion_refuerzo|paracaidas/humo y anillo
aparicion_suelo|emerge del suelo con tierra
respawn_columna|pilar de luz y anillos
brote_infeccion|esporas que estallan
nube_toxica|nube verde con forma
charco_acido|charco burbujeante con salpicaduras
enjambre|insectos en orbitas
muerte_sombra|humo oscuro que converge y se dispersa""",
"Entorno vivo e interactuables": """vapor_tuberia|fugas de vapor en distintas direcciones
gotera|gotas ritmicas y salpicadura
luciernagas|luces vagando en volumen
hojas_cayendo|hojas desde una copa
recoger_botin|destello y orbitas al recoger
abrir_cofre|haz y confeti segun rareza
activar_mecanismo|chispas, engranaje de anillos y luz
romper_objeto|cajas, barriles, vasijas: fragmentos segun material"""}
aqui = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
os.makedirs(aqui + "/lotes", exist_ok=True)
fams = [(g, *l.split("|", 1)) for g, t in G.items() for l in t.splitlines()]
with open(aqui + "/familias.md", "w") as f:
    f.write(f"# Familias VFX ({len(fams)})\n\nNombre = archivo de fichas y nombre del atributo. El rasgo evita solapes.\n")
    for g, t in G.items():
        f.write(f"\n## {g}\n" + "".join(f"- `{l.split('|')[0]}`: {l.split('|')[1]}\n" for l in t.splitlines()))
pend = [x for x in fams if "PILOTO" not in x[2]]
N = 20
for i in range(N):
    lote = pend[len(pend) * i // N: len(pend) * (i + 1) // N]
    open(f"{aqui}/lotes/lote_{i+1:02d}.txt", "w").write("".join(f"{n} | grupo {g} | {r}\n" for g, n, r in lote))
print(len(fams), "familias,", len(pend), "pendientes")
