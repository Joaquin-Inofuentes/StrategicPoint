# Reparto de revisión visual

## Revisor 01
acantilado alambre_puas alcantarilla arbol_frondoso arbol_seco arbusto arco_ruinoso bambu_canaveral banco_plaza barrera_jersey barricada barricada_zombi

## Revisor 02
bita_amarre bolardo_reja bote_amarrado boya_faro bunker_hormigon cabina_buzon cabria_redes cactus cajas_suministro calzada_tramo campamento_neutral carpa_militar

## Revisor 03
carreta cartel_vial casillero_armero cerca_madera cesto_contenedor chimenea cinta_transportadora columna_rota columnas_basalto columnata compresor_bomba consola_control

## Revisor 04
contenedor_maritimo crater crater_urbano cueva_boca cupula_torreon diente_dragon dique_espigon ducto_ventilacion edificio_bajo edificio_derrumbado edificio_rts enredadera

## Revisor 05
erizo_checo escalera_exterior escalera_rota escritorio_oficina esquina_edificio estalagmita estanteria fachada_balcones fachada_local fachada_ventanas fardo_heno farola

## Revisor 06
flores_cantero fogata_campamento fuente_monumento fuselaje_derribado garage_cochera generador_transformador granero grua_portuaria grua_torre gaviones kiosco laja_escalonada

## Revisor 07
letrina_cobertizo litera_cama losa_caida marquesina menhir_ruina_natural mesa_laboratorio mesa_mapa mesa_terraza molino monticulo muelle muro_antiexplosion

## Revisor 08
muro_medianera muro_roto nave_industrial nido_ametralladora nucleo_moba palmera parada_colectivo pasarela_peatonal pasto_alto peaje_control pedestal_bandera pila_escombros

## Revisor 09
pino portal_aparicion portal_entrada porton_base pozo_agua puente_arco puente_grua puente_vigas puerta_blindada rampa_elevada recurso_rts roca_musgosa_tronco

## Revisor 10
roca_suelta sacos_terreros sauce_lloron semaforo senal_ferroviaria silo tanque_especimen tanque_horizontal tanque_vertical techo_dos_aguas techo_plano_equipos torre_alta_tension

## Revisor 11
torre_caida torre_destilacion torre_enfriamiento torre_vigilancia torreta_moba trinchera_tramo tronco_caido tuberia_rack tunel_boca valla_publicitaria vehiculo_quemado via_ferrea

## Instrucciones de revisión
Para cada familia tuya: `bash Docs/FASE_MIL/geo/banco/banco.sh <familia> -img <tu_scratch>/<familia>.png` y mirá la imagen.
Marcá como defecto: no se reconoce como lo que dice ser; piezas que se ven flotando o atravesadas; agujeros/caras faltantes; partes
invisibles por color (p. ej. tela oscura sobre fondo oscuro); proporciones absurdas; dos elementos que a la vista son el mismo.
Corregí los defectos en esa familia (solo sus dos archivos), y volvé a correr el banco: deben seguir las mismas filas contando
como distintas (ok). No renombres ids ni cambies otras familias ni el núcleo. Los errores del núcleo, solo informalos.
Sin git, sin Unity. Informe final de máximo 8 líneas: familias revisadas, cuántas corregiste y qué, y lo que quedó mal.
