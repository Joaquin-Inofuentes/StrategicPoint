# Estado Vida/Zombis (rama claude/vida-zombis)

## Visto funcionar
- 60 tipos (ataques 1 a 60 del plan) pasan la prueba en Play (play.tsv): caminan, corren, atacan, reciben dano, mueren, sin errores. Atlas y video: atlas_60.jpg, video_60.mp4.
- 8 de 8 pruebas VIDA-ZOM de edicion (huellas, contras, siluetas, animacion, MVC...).
- 100 a la vez: 3,2 ms por cuadro de logica y pose (tope 8), 0 B de basura.

## Desvios del plan
- Nubes, proyectiles y minas en `CampoDeEfectos` propio (tope 48), no en CampoDePeligros.
- 52 materiales compartidos (el plan pedia 32) y hasta unos 6 por tipo (pedia 3).
- El banco corre en el editor en modo Play (`-botvida zombis`), no en una build.
- Varios contras de §7 se tradujeron a lo que el bot puede hacer (p. ej. "cambiar de arma" paso a flanquear).
- Sordera no baja el audio; "los bots pierden la orden" no esta; en red los clientes no ven zonas ni objetos, ni el hundirse/ocultarse.

## Falta
- Revision ciega (emparejar atlas sin rotulos), escena SC_Vida_Plaga, ficha y olas probadas por una persona, porton.sh.
