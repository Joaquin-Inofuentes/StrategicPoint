# sub12 · clima y ambiente

## Hecho
- COH-AMB-06 (las vias): el bot oscilaba en la barrera de la primera via. Ademas las balas atravesaban a los saqueadores por dos cosas de Unity 6000.6.2f1
  (medido): un CharacterController recien ajustado (alto/radio/centro) no lo ve ningun rayo hasta apagarlo y prenderlo; y fuera de Play, sin paso de fisica,
  las consultas lo siguen viendo donde estaba antes de Move. Arreglo: `Afectables.Refrescar` y `Physics.Simulate` en `NivelAmbiente.Paso` fuera de Play.
  Se quito la prueba de caja a mano de las balas.
- COH-AMB-07: en verde con lo anterior. COH-AMB-05 ya pasaba en coord-total con las escenas generadas (la linea base lo daba como falla).
- R10: helicoptero avisaba 1,3 s y huracan 1,8 s; ahora 3 s (medido en COH-AMB-08: tren 3,53, huracan 3,03, helicoptero 3,03).
  Avisos sonoros: se dejo de usar PlayClipAtPoint (caia a ~4 % a 25 m). No se pudo escuchar: el contenedor no tiene audio.
- Revision visual: HUD sin objetivo sobre el cartel final, vias menos oscuras, explosion menos maciza. Capturas en `sub12_capturas/`.
- Viento en disparos instantaneos: `Viento.DesviarTiro` (sin viento devuelve la direccion igual), usado por el superviviente de zombis.
  Los demas disparos del juego ya son `Projectile`.
- Peligro en nivel viejo: capitulo 6 de Sal Negra (la cuenca), `TormentaDeCuenca`, APAGADO por defecto (PlayerPrefs `sp_amb_tormenta_cuenca`=1 o `-ambtormenta`).
  El piloto automatico completa el capitulo con la tormenta (98 s, 4 rafagas, 0 caidas). Prueba: COH-AMB-09.

## Archivos ajenos o compartidos
- `S/Zombis/SupervivienteZombi.cs` (sub19): una linea en `Disparar` que llama `Viento.DesviarTiro`.
- La tormenta no edita escena ni codigo de Sal Negra: se engancha al cargar la escena. Para dejarla fija o ponerla en el menu, a coordinar con sub19 / sub04.

## Limites / sin probar
- Los escombros del huracan no golpearon a nadie en la cuenca (0 impactos en 4 rafagas): 10 objetos en 80x160 m. El efecto real es empuje y desvio.
- El viento no desvia a la IA de los infectados (no disparan). Sin jugar a mano con teclado/mando ni probar la posicion del boton CATASTROFES del menu.
- Posible en otros modulos: `NivelZombi` y `ArenaDeOlas` tambien ajustan CharacterController recien creado (no tocado; el rayo del superviviente ya ignora CC).

## Corrida final (rama claude/sub12-clima)
- Coherencia completa: 265 OK, 1 falla (COH-BES-12, ya estaba en la linea base). Las otras fallas de la linea base pasaron en esta corrida; no investigue por que.
- Suite: 4 checks de higiene fallan (sub08). En "Resources.Load directo" figuraba `KitDeAmbiente`, ya corregido (queda `Historia/EscenaDeHistoria.cs`); no se volvio a correr la suite despues.
