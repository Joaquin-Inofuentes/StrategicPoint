**Resumen:** vaca sin piezas flotando, tanques del juego rehechos, civiles medidos.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| 4.º soldado solo con armas | La causa era `SalNegraDirector.AlTerminarCine`: ocultaba el cuerpo del poseído y después el mando pasaba a Inés. | `PartidaDeSalNegra -salnegra 1 -teclado`, paso 2: antes «sin cuerpo: Tano», después OK. `F4-G-CUERPO`. | — |
| Animales a escala | 68 fichas de cuadrúpedos ajustadas contra tallas reales (de conocimiento general, sin fuente citada). Vaca del ordeñe rehecha. | Láminas y `VIDA-ANI-*`. | — |
| Piezas flotando | La mancha del lomo de la Holstein y piezas de otros 180 animales (orejas, colas, patas, rayas) apoyadas en el cuerpo. Los corrimientos son datos (`Resources/Vida/Animales/ajustes.txt`), sin costo en juego; se regeneran con `PiezasDespegadas.Ajustar`. | `F4-G-ANIMALES-ENTEROS`: 354 sin piezas despegadas, posados quietos. | No se mira en plena animación. |
| Pose de bovinos | Barril lleno en la Holstein y patas más derechas cuando están parados (`erguido` y 2.º dato de `patas`). | `capturas/G-bovinos.jpg`, `VIDA-ANI-*`. | Al caminar y correr doblan la rodilla como antes: con la pata más corta saltaba la pose. |
| Animales reciben daño | Balas, cuchillo y explosiones de los soldados desde `AnimalVida`, sin tocar `Combat/`. | `F4-G-DANO`. | Una bala puede herir a dos animales en fila. `Projectile.AlExplotar` en cooperativo lo corrige la coordinadora. |
| Tanques de Mil | Sin piezas sueltas ni sólidos invertidos. | `F4-G-TANQUES`. | — |
| Tanque de arte y blindado | Orugas cerradas con tacos, ruedas con llanta y maza, panza cerrada; ametralladora lateral con pedestal, horquilla, cajón y caño. Mismas medidas; colisiones y bocas de fuego sin tocar. | `capturas/G-tanques-del-juego.jpg`, `F4-G-TANQUES`. | El casco pasa de 720 a 1.928 triángulos (los de Mil tienen entre 2.000 y 4.000); la ametralladora y el pedestal, de 12 a 300. |
| Aves, peces, reptiles | Pico del kiwi visible y tiburón zorro gris pizarra. | Láminas. | Las alas plegadas de las aves grandes siguen viéndose como paneles cuadrados: es la forma de cada familia. |
| Civiles (`VIDA-CIV-EMPEORA`) | 6 pares nuevos sobre `d4555230`. p50 sin/con: Gameplay 3,50 / 3,77 ms (+8 %), Operación 7,98 / 7,84 ms (−2 %). p95 con: 5,04 y 13,29 ms (tope 16). | La prueba quedó verde. | — |

## Portón `--rapido` (con `claude/fase4` ya unida)

Compila, suite OK y 803 comprobaciones. Fuera de la lista queda `TOT-HIS-CAMPANA`: la partida registrada es de otra versión del código. La huella de las carpetas de capítulos es la misma con y sin mi rama (`2dc09011`), o sea que ya está roja en `claude/fase4`; hay que correr `JugarCampana`.

## Archivos fuera de mi área

`Zombis/Escuadra/SalNegraDirector.cs`, `Zombis/Editor/PartidaDeSalNegra.cs`, `Prefabs/P_Vehicle_Blindado.prefab`, `Prefabs/ArteMundo/P_Veh_Tanque*.prefab` y `Docs/FASE_TOTAL/sub/sub25_datos/rendimiento_pares.tsv`. Si se vuelve a correr `WorldArtPipeline` sobre el FBX, hay que correr después `MallaDeTanque.Armar`.
