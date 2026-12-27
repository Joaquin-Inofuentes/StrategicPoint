# Estado Vida/Zombis (rama claude/vida-zombis)

## Visto funcionar
- 60 tipos (ataques 1 a 60 del plan) pasan la prueba en Play (play.tsv): caminan, corren, atacan, reciben dano, mueren, sin errores. Atlas y video: atlas_60.jpg, video_60.mp4.
- 8 de 8 pruebas VIDA-ZOM de edicion (huellas, contras, siluetas, animacion, MVC...).
- 100 a la vez: 3,2 ms por cuadro de logica y pose (tope 8), 0 B de basura.
- Partida real de olas (bots solos, plaga prendida): 21 zombis, 12 a 20 ataques, 175 a 411 de dano, 0 errores propios. Capitulo 2 de Sal Negra: 2 zombis, 4 ataques, 96 de dano, 0 errores.
- porton.sh --rapido: igual o mejor que la linea base. Revision ciega del atlas: 58 de 60.

## Desvios del plan
- Nubes, proyectiles y minas en `CampoDeEfectos` propio (tope 48), no en CampoDePeligros.
- 52 materiales compartidos (el plan pedia 32) y hasta unos 6 por tipo (pedia 3).
- El banco corre en el editor en modo Play (`-botvida zombis`), no en una build.
- Varios contras de §7 se tradujeron a lo que el bot puede hacer (p. ej. "cambiar de arma" paso a flanquear).
- Sordera no baja el audio; "los bots pierden la orden" no esta; en red los clientes no ven zonas ni objetos, ni el hundirse/ocultarse.

## Sin probar
- Una persona jugando (todo se probo con bots), red entre dos maquinas, pantalla LA PLAGA del bestiario y escena SC_Vida_Plaga a mano, porton completo (sin --rapido).

## Como prenderlo
Menu del bestiario -> LA PLAGA -> EN OLAS Y EN SAL NEGRA: SI (apagada de fabrica).
