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
  El piloto automatico completa el capitulo con la tormenta, pero mas dificil: 4 caidas y 1 derrota (103 s) contra 1 caida y 0 derrotas sin ella (182 s),
  igual en dos corridas. Prueba: COH-AMB-09.

## Archivos ajenos o compartidos
- `S/Zombis/SupervivienteZombi.cs` (sub19): una linea en `Disparar` que llama `Viento.DesviarTiro`.
- La tormenta no edita escena ni codigo de Sal Negra: se engancha al cargar la escena. Para dejarla fija o ponerla en el menu, a coordinar con sub19 / sub04.

## Limites / sin probar
- Los escombros del huracan no golpearon a nadie en la cuenca (0 impactos en 5 rafagas): 10 objetos en 80x160 m. El efecto real es empuje y desvio.
- El viento no desvia a la IA de los infectados (no disparan). Sin jugar a mano con teclado/mando ni probar la posicion del boton CATASTROFES del menu.
- Posible en otros modulos: `NivelZombi` y `ArenaDeOlas` tambien ajustan CharacterController recien creado (no tocado; el rayo del superviviente ya ignora CC).

## Hallazgos A02 / A03 de ambiente
| Id | Estado | Con que |
|---|---|---|
| A02-48 niveles se ganan | arreglado | COH-AMB-06 y 07; auto.txt de ambos niveles |
| A02-49 avisos de 3 s | arreglado | TOT-AMB-AVISO: tren 4,73, tornado 3,23, escombros 3,03, helicoptero 3,10 (los dos bandos), helicoptero que cae 3,20 |
| A02-50 resguardo evita el dano | arreglado | TOT-AMB-REFUGIO (`Resguardo`, tres sotanos marcados en el temporal; los escombros tambien respetan la pared) |
| A02-51 ojo y pared | arreglado salvo el agua | TOT-AMB-FASES (niebla, oido y empuje por fase). Agua que sube: no aplica, ningun nivel con huracan tiene agua. El oido solo lo leen los saqueadores de la demo |
| A02-52 NavMesh | arreglado | TOT-AMB-NAV, 20 corridas; sin la proteccion la prueba falla (comprobado) |
| A02-53 parejo | arreglado | TOT-AMB-PAREJO. El helicoptero sigue sin APUNTAR a su bando, pero en la franja marcada dana a cualquiera |
| A02-54 viento | parcial | granadas: TOT-AMB-VIENTO (1,72 m de 1,75 esperados). Humo, particulas y vehiculos no leen el viento |
| A02-55 peligros en modos viejos | parcial | solo la cuenca, apagada. El empuje ya no depende de la camara |
| A02-56 pool y costo | parcial | estallidos reutilizados (tope 24); TOT-AMB-COSTO: tren 0,006, tornado 0,064, huracan 0,059, helicoptero 0,006 ms (Editor sin graficos). Siguen: entrada directa sin `ComandoDeJugador` y los sonidos puntuales crean un objeto cada uno |
| A02-57 menores | arreglado | estaticos se reinician; HUD en mayusculas sin tilde (capturas) |
| A02-01 pruebas TOT | arreglado en este modulo | 8 `TOT-AMB-*` |
| A02-02 `SimulacionTotal.Tick` | sigue | es de `WorldSimulationDriver` (integrador); los peligros avanzan con su `Update` |

Tambien: el tren perdia una fraccion de cuadro por fase (0,73 s de atraso en 10 pasadas); ahora 0,033 s (TOT-AMB-TREN). El tornado no rompe coberturas destructibles (plan §9, sigue).

Archivo compartido nuevo: `S/Combat/Granada.cs`, dos lineas (viento en la vista previa y en el vuelo; sin peligros es cero).

## Corrida final (con coord-total 63296f23 ya fusionado)
- Suite: pasa (exit 0). Coherencia: 282 OK, 1 falla (COH-BES-12, de sub14). ChecksTotal: 24 de 24.
