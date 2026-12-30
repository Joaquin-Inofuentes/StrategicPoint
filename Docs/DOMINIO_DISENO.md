# Dominio: crítica de diseño y plan

Niveles de toma de banderas: `SC_Dominio` (Cruce de Caminos, 160x160 m) y `SC_DominioBruma` (Ciudadela Bruma, 400x400 m).
Medidas con `SP.EditorTools.MedidasDeDominio` (recorridos por NavMesh, rayos a 1,5 m de altura, a pie a 5 m/s).
Objetivo de partida: 7 a 10 minutos, disputada y ganable.

## Medidas antes de los cambios

| Cruce de Caminos | desde el cuartel aliado | desde el rival | líneas > 30 m | cobertura a 7 m |
|---|---|---|---|---|
| A | 30 m (6 s) | 106 m (21 s) | 84 % | 0 |
| B / D | 84 m (17 s) | 84 m (17 s) | 75 % | 0 |
| C | 68 m (14 s) | 68 m (14 s) | 86 % | 0 |
| E | 106 m (21 s) | 30 m (6 s) | 86 % | 0 |

| Ciudadela Bruma | desde el cuartel aliado | desde el rival | líneas > 30 m | cobertura a 7 m |
|---|---|---|---|---|
| A | 100 m (20 s) | 297 m (59 s) | 75 % | 0 |
| B | 306 m (61 s) | 176 m (35 s) | 69 % | 0 |
| C | 199 m (40 s) | 198 m (40 s) | 100 % | 0 |
| D | 176 m (35 s) | 297 m (59 s) | 63 % | 0 |
| E | 302 m (60 s) | 99 m (20 s) | 65 % | 0 |

Los dos mapas son parejos (diferencia entre bandos menor al 4 % en cada par de banderas espejo).

## Problemas, por gravedad

1. **Ninguna bandera tiene cobertura dentro del radio de captura** (0 piezas a 7 m en las 10 banderas). Capturar es quedar al
   descubierto: gana quien ve primero y la defensa no existe.
2. **La salida del cuartel se ve desde las banderas** (Cruce): las cuatro entregas de infantería quedan a la vista desde la
   bandera propia (25 m), el centro (63 m) y la bandera rival (101 m). Quien toma A dispara a los reclutas al aparecer.
3. **Bola de nieve y partidas cortas.** La partida grabada terminó en 2:26 de 12 min por Dominio total. Esa grabación es
   anterior al arreglo del vehículo (las compras de vehículo fallaban con una excepción en los dos bandos), así que no
   sirve para medir la economía actual. El ajuste de dificultad posterior (defensores, ayuda al que va atrás,
   Dominio total a 45/60/75 s, meta 4000 por defecto) ya corrige la mayor parte; la medición previa a su último ajuste
   daba 4:26.
4. **Caminata larga en Bruma:** 40 a 60 s a pie desde el cuartel hasta el centro o las banderas lejanas, más 4 s de
   entrega. Con 14 soldados de tope, una baja tarda un minuto en reponerse en el frente.
5. **Líneas de tiro muy largas:** entre 63 y 100 % de las direcciones desde cada bandera superan 30 m (los soldados de la IA
   ven 16 a 22 m): el jugador con rifle o francotirador domina sin respuesta.
6. **Cruce es chico:** se cruza entero en 30 s y la bandera propia está a 6 s. Se acepta como mapa rápido; Bruma es el largo.

## Plan y cambios hechos

| Problema | Cambio |
|---|---|
| 1 | Cruce: 2 piezas de cobertura dentro de cada bandera. Bruma: 2 pares de sacos a 5 m del mástil, simétricos. |
| 2 | Cruce: muros de salida y entregas corridas detrás de ellos (x = ±11 y ±16). |
| 4 | Puesto avanzado (solo para el bando que no va ganando en banderas): un recluta mandado a más de 130 m llega a la bandera propia sin rivales a 30 m que le ahorre al menos 60 m. En Cruce nunca se activa. Vehículos y especiales no cambian. |
| 5 | Cruce: chatarra simétrica al borde de los dos caminos. |
| 3 | Cruce: sin cambios de números, se respeta el ajuste de dificultad. Bruma: apertura y Dominio total propios (abajo). |

## Partidas automáticas (`PartidaDeDominio`, piloto contra el comandante, dificultad normal)

- Cruce, con los cambios: 8:24, 3211 a 3912 (gana el rival por Dominio total); el aliado llegó a ir 2840 a 1080.
- Bruma, primera medición: 3:07, el rival arrasa (4 banderas a los 60 s): su guarnición aparecía en el centro al segundo 0
  (el aliado tarda 40 s en llegar), abría con vehículo y el Dominio total de 60 s no daba tiempo a volver.
  Cambios en mapas grandes (cuarteles a más de 250 m): el aliado recibe el mismo extra inicial, la guarnición del centro sale
  caminando del cuartel y el Dominio total dura 1,6 veces más. Además cada bando arranca con su bandera propia.
- Bruma con la apertura pareja (antes de dar la bandera A al aliado): 7:07, 1336 a 4000, el aliado sostuvo A y D.
- Bruma, versión final: 9:42, gana el aliado por meta, 4000 a 2636, con las banderas cambiando de dueño toda la partida.
- Es una sola partida por mapa y el piloto no juega como una persona: orienta, no demuestra el equilibrio.

## Comprobaciones nuevas (`ChecksCoherencia.Equilibrio.cs`)

- COH-DOM-22: cada bando tarda lo mismo (5 %) a sus banderas espejo, en los dos mapas.
- COH-DOM-23: al menos 2 coberturas dentro del radio de cada bandera.
- COH-DOM-24: desde una bandera a menos de 60 m no se ve ninguna entrega de infantería.
- COH-DOM-25: el puesto avanzado funciona y no aparece en banderas amenazadas.

## Falta probar jugando

- Que las coberturas nuevas no estorben a los vehículos en los cruces.
- Duración real y si se puede ganar en cada dificultad, en los dos mapas.
- Puesto avanzado: si se entiende dónde aparece el recluta (no hay aviso propio en pantalla).
