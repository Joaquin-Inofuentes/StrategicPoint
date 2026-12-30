# sub12 · clima y ambiente

## Hecho
- COH-AMB-06 y 07: ver "Como quedaron en verde".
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
- CharacterController en otros modulos: ver la seccion final (se corrige lo dicho en la primera entrega).

## Hallazgos A02 / A03 de ambiente
| Id | Estado | Con que |
|---|---|---|
| A02-48 niveles se ganan | arreglado | COH-AMB-06 y 07; auto.txt de ambos niveles |
| A02-49 avisos de 3 s | arreglado | TOT-AMB-AVISO: tren 4,73, tornado 3,23, escombros 3,03, helicoptero 3,10 (los dos bandos), helicoptero que cae 3,20 |
| A02-50 resguardo evita el dano | arreglado | TOT-AMB-REFUGIO (`Resguardo`, tres sotanos marcados en el temporal; los escombros tambien respetan la pared) |
| A02-51 ojo y pared | arreglado salvo el agua | TOT-AMB-FASES (niebla, oido y empuje por fase). Agua que sube: no aplica, ningun nivel con huracan tiene agua. El oido solo lo leen los saqueadores de la demo |
| A02-52 NavMesh | arreglado | TOT-AMB-NAV, 20 corridas; sin la proteccion la prueba falla (comprobado) |
| A02-53 parejo | arreglado | TOT-AMB-PAREJO. El helicoptero sigue sin APUNTAR a su bando, pero en la franja marcada dana a cualquiera |
| A02-54 viento | arreglado salvo vehiculos | granadas (TOT-AMB-VIENTO), humo y lo que lee `CB28_Viento` (TOT-AMB-HUMO). FALTA: los vehiculos no sienten viento ni tornado (tocaria `Vehicles/*`, sin dueña asignada: que lo decida el coordinador); ningun enemigo tiene rasgo de viento |
| A02-55 peligros en modos viejos | arreglado | `ClimaEnModos`: bandera, Nivel 3, Nivel 5 y olas (tabla abajo, COH-AMB-10); mas la cuenca opcional |
| A02-56 pool y costo | arreglado | estallidos (tope 24) y sonidos puntuales (tope 12) reutilizados; entrada de las demos en `ComandoDeJugador` (saltar y correr van aparte: la estructura de red no los tiene); TOT-AMB-COSTO. FALTA medir en el player (solo medido en Editor sin graficos) |
| A02-57 menores | arreglado | estaticos se reinician; HUD en mayusculas sin tilde (capturas) |
| A02-01 pruebas TOT | arreglado en este modulo | 8 `TOT-AMB-*` |
| A02-02 `SimulacionTotal.Tick` | sigue | es de `WorldSimulationDriver` (integrador); los peligros avanzan con su `Update` |

Tambien: el tren perdia una fraccion de cuadro por fase (0,73 s de atraso en 10 pasadas); ahora 0,033 s (TOT-AMB-TREN). El tornado no rompe coberturas destructibles (plan §9, sigue).

Archivos compartidos: `S/Efectos/CB28_Viento.cs` (una linea en `VientoEn`: suma el viento de los peligros) y `S/Combat/Granada.cs`, dos lineas (viento en la vista previa y en el vuelo; sin peligros es cero).

## Corrida final (con coord-total 63296f23 ya fusionado)
- Suite: pasa (exit 0). Coherencia: 282 OK, 1 falla (COH-BES-12, de sub14). ChecksTotal: 24 de 24.

## Como quedaron en verde COH-AMB-06 y 07 (para el auditor)
No se toco ningun umbral ni el cuerpo de esas dos pruebas.
- **07 (temporal)**: ya pasaba en mi primera corrida sobre `coord-total` d9491e84, antes de cambiar nada. No la arregle yo.
- **06 (vias)**: fallaba con el bot "Jugando" 420 s en z=23,19. Causa: en `NivelVias.Destino` el bot oscilaba entre la barrera y la via
  (exigia estar a 1,2 m del punto de cruce). Es codigo del bot: lo usan las pruebas y `-ambauto`, **la persona que juega no lo ejecuta**.
- **Tambien cambiado en el mismo commit (753c420f)**, por los tiros que atravesaban a los saqueadores:
  - `NivelAmbiente.Paso` corre `Physics.Simulate` **solo fuera de Play**. Cambia la prueba, no el juego.
  - `Afectables.Refrescar` al crear jugador y saqueadores: solo tiene efecto en modo edicion.
  - Se quito la "prueba de caja a mano" de las balas. Esto si es codigo del juego: ahora los tiros usan solo el rayo de fisica
    (en Play los rayos ven a los CharacterController, medido).
- Conclusion: el atravesar saqueadores era del modo edicion (pruebas); no hay evidencia de que pasara jugando.
- En Play, `-ambauto` gana los dos niveles (vias 50 s, vida minima 114; temporal 73 s, vida minima 132). No lo jugo una persona.
- Pruebas propias que SI edite despues: COH-AMB-04 (solo el titulo: "no apunta a su bando", porque el disparo ahora es parejo) y
  COH-AMB-09 (fija `RafagasAntesDelOjo = 99` para medir una rafaga sin ojo).

## Partida automatica (`-ambauto`)
Sobre `coord-total` 86e72506 las vias terminan solas (con graficos 45-79 s, con `-vfxoff`, y con `-nographics` 29 s). No pude reproducir el
cuelgue de sub18; supongo que uso una version con el bot oscilando (hasta 420 s de juego con render por software), sin confirmar.
Ahora cierra siempre: a los 300 s reales (`-ambtope`) escribe FALLO y sale con 1 (probado con `-ambtope 5`).

## CharacterController y rayos (corrige la primera entrega)
Medido en 6000.6.2f1. **En Play no pasa** (6 combinaciones: mismo cuadro, tras 5 pasos de fisica y tras Move, todas vistas).
En **modo edicion**: (a) cambiar `center` tras `AddComponent` -> ni `Raycast` ni `OverlapSphere` lo ven (`height`/`radius` solos si);
(b) tras `Move`, ningun CC se ve donde esta hasta `Physics.Simulate`.
| Donde | Que ajusta | Efecto |
|---|---|---|
| `Zombis/NivelZombi.cs:167` | height, radius | (a) no. (b) si, en pruebas en modo edicion |
| `Zombis/Olas/ArenaDeOlas.cs:105` | height, radius | idem |
| `Zombis/Editor/BuilderZombiPrototipo.cs:62` | height, radius | se guarda en la escena; sin efecto |
| `Bestiario/Editor/ChecksCoherencia.Bestiario.cs:125` | height, radius | (a) no |
| `Editor/BlockoutArtDresser.cs:678,910` | center incluido | herramienta de armado de escenas; lo guardado se recarga bien (no medido aparte) |
| MOBA | no usa CharacterController | - |
Ninguna falla observada en esos modulos por esto. Riesgo concreto: una prueba en modo edicion que busque supervivientes por fisica
despues de moverlos no los encuentra (por ejemplo, un peligro de ambiente con `Afectables`).

## Tercera vuelta: peligros en modos que ya existen
`Ambiente/Modos/ClimaEnModos.cs` se cuelga al cargar la escena. **No agregue ninguna linea en archivos de sub10, sub13 ni sub19** ni edite escenas.
Interruptor por nivel: PlayerPrefs `sp_amb_<escena>` (1/0) y `-ambclima si|no`. Prueba: COH-AMB-10. Los cuatro quedan PRENDIDOS; la cuenca (cap. 6) apagada.
Nota para los pilotos y el video de otras sesiones: en esas cuatro escenas ahora aparece el peligro (`-ambclima no` lo saca).

Medido con las partidas automaticas (bot que no esquiva los peligros; nadie lo jugo a mano). Campana sin modo dios (`MedirClima`, `-sindios`).
| Modo (dueña) | Peligro | Sin | Con | Decision |
|---|---|---|---|---|
| Bandera Cantera (sub13), 3 partidas | tren en z=0 cada 40 s | 439, 604, 476 s; gana Jugador x3 | 332, 455, 551 s; gana Jugador x3; 12-17 arrollados. Una corrida anterior: 825 s y gano Enemigo (29 arrollados) | prendido |
| Nivel 3 (sub10), 3-4 | tornado que cruza junto al jugador cada 60 s | gana; 144-150 s; dano 656-919; 0 caidas | gana; 149-157 s; dano 665-1111; 0 caidas | prendido |
| Nivel 5 (sub10), 4 sin y 5 con | pasada de helicoptero cada 50 s | gana; 267-510 s; dano 628-2281; 0 caidas | gana; 298-376 s; dano 780-1284; 0 caidas | prendido |
| Olas Estacion (sub19), 2+2 (repetibles) | huracan por fases | 10/10 olas; 571 s; 0 reanimados | 10/10 olas; 565 s; 1 reanimado; 14 rafagas | prendido |

- Descartado: tornado permanente en la otra orilla del Nivel 3 (147 s -> 330 s y dano x3).
- El ruido entre corridas es grande en bandera y Nivel 5: las muestras son chicas y no prueban que no haya efecto.
- En campana el tren y las olas no se midieron con modo dios desactivado por humano; "caidas" en bandera y olas salen de su propio informe.
- El helicoptero ahora dana sin bando en la marca tambien a soldados (atacante -1; con -3 el fuego amigo enemigo lo anulaba).
- Capturas: `sub12_capturas/modos_tren_tornado.jpg` y `modos_heli_huracan.jpg` (`-ambfotos <carpeta>`). Corregido al mirarlas: las salpicaduras
  del huracan salian como aros a la altura de los ojos (tambien pasaba en Amb_Temporal), y la pasada del helicoptero no se anunciaba en pantalla.
- Herramientas: `MedirClima` juega campana/Operacion en el Editor con el piloto de `Assets/ZzGrabador` (con graficos; sin ellos el Editor se cae).

### Muestra de 20 partidas (pedida por el coordinador; codigo 5f848851)
Criterio: apagado por defecto si la finalizacion del bot empeora MAS de 10 puntos.
| Modo | Con peligro | Sin peligro | Decision |
|---|---|---|---|
| Bandera Cantera, tren | 20/20 terminadas (gana Jugador 20); 297-638 s, mediana 395; arrollados 1-26, mediana 14,5 | no se corrio: con 20/20 no puede haber caida. Por eso no se sabe si cambia la duracion o quien gana | prendido |
| Nivel 5, helicoptero (bot sin modo dios) | 17/20 ganadas (85 %); mediana 298 s, dano 1158 | 19/20 (95 %); mediana 260 s, dano 1212 | prendido: la caida es de 10 puntos, justo en el limite, no lo supera |

- Nivel 5 es un caso al borde: con 20 partidas, 17 contra 19 no se distingue del azar, pero tampoco descarta una caida mayor. Las 4 derrotas
  (3 con, 1 sin) son por quedarse sin defensores en la antena. Para apagarlo: `Encendido = false` en `ClimaEnModos.Tabla` o `sp_amb_SC_Nivel5 = 0`.

## Grabación (player de f203c409)

`Video/vias.mp4` (63 s, el bot gana en 50 s) y `Video/temporal.mp4` (89 s, gana en 73 s), con `.log.txt` y `.tsv`. Hojas de cuadros revisadas,
sin excepciones en el log del player, volumen medio -16 / -15 dB (pico 0 dB). El audio no se escuchó.

## A08-07: costo con una oleada entera

`TOT-AMB-COSTO-OLEADA`: 56 cuerpos (4 con `CharacterController`, como en el juego) sobre NavMesh; mediana de los p95 de tres tandas de 600 pasos,
Editor sin gráficos, ms por paso:

| | antes | después |
|---|---|---|
| huracán | p95 0,44 | 0,19 a 0,24 |
| tornado | p95 1,09 | 0,25 a 0,29 |

Cambios: con más de 10 cuerpos, los que no tienen `CharacterController` se mueven de a tandas con el tramo acumulado (`Afectables.PasosDe`); la
pared se busca con un rayo y 0,4 m de margen en vez de un barrido de esfera. Consecuencias: en una multitud de 56 cada cuerpo se mueve 1 de cada 6
pasos (se puede notar a tirones; no se miró jugando); el jugador y los supervivientes siguen en cada paso. No se midió con 56 cuerpos todos con
`CharacterController` después del cambio (antes: tornado p95 2,6 ms); el juego no crea esa mezcla.

## A08-04: el tope de "2 peligros activos"

No se impone por cantidad. El §13 es un presupuesto de CPU (0,3 ms cada uno, 2 a la vez = 0,6 ms) y los dos niveles que colocan más se miden
enteros (`TOT-AMB-COSTO-NIVEL`, 2700 pasos): vías, 4 peligros (hasta 4 amenazando a la vez), p95 0,06 ms; temporal, 3, p95 0,11 a 0,19 ms. La
prueba fija además esas cantidades. Imponer turnos cambiaría los niveles: los tres trenes ocupan casi siempre los dos lugares y el helicóptero
quedaría sin atacar. Umbral del plan sin tocar.

## TOT-REN-AMB-VIAS / -TEMPORAL (memoria por cuadro)

Medido con `MedirEscenas -escenarios ambiente_vias,ambiente_temporal`: vías 245 → 16 B, temporal 13 → 2 B. Los sonidos se sintetizan al armar el
nivel y el HUD reusa cada texto. Lo que queda son creaciones de una sola vez (grupos de sonidos y partículas, textos en mayúsculas nuevos, código
compartido); no llega a 0. Las dos pruebas siguen en rojo y muestran los valores viejos hasta que se regenere `rendimiento_medicion.tsv` (sub06/sub08).

Coherencia completa: 444 en verde, 12 rojas, todas de la línea base.

## Tres pedidos tras las auditorías

**Salto por cuadro en multitudes** (`TOT-AMB-SALTO`, 56 cuerpos a 60 cuadros/s): antes, huracán 0,42 m y tornado 1,15 m en un cuadro; ahora
0,07 y 0,19 m (sin turnos el tope es 0,07 y 0,31). Las consultas siguen por turnos; el movimiento, en todos los cuadros. Costo p95: 0,13 y 0,17 ms.

**Cartel de fin:** las marcas verdes de llegada se ocultan al ganar (lo comprueban `COH-AMB-06/07`; no se miró en video).

**A10-01, largo de los capítulos (aplicado, acordado con sub17).** Tiempos del bot; una persona no se midió. `COH-AMB-06/07` exigen 120 s o más.

| | antes | ahora | cambio |
|---|---|---|---|
| temporal | 73 s | 125 s | 5 bidones (nuevos en (24, 68) y (-24, 34)) y aguantar 75 s. Los 189 s informados antes incluían ~60 s con el bot trabado contra paredes; ahora rodea (`NivelTemporal.Rodear`, solo bot) |
| vías | 50 s | 174 s | 4 balizas, helicóptero con 1100 de vida y segunda fase: palancas de agujas en (-24, 19) y (24, 80), y cabina de señales en (0, 59) durante 40 s con 4 hostiles más |

La ayuda en pantalla (`Tutorial/Modos/ModoAmbiente.cs`) y su prueba siguen los niveles nuevos. Los videos `Video/vias` y `Video/temporal` son de los
niveles cortos; para regrabar, `piloto.sh` necesita tope 240 o más.

## TOT-AMB-COSTO-OLEADA intermitente

El tope no cambió (0,3 ms), ni los 56 cuerpos, ni la estadística (p95 por tanda de 600 pasos y mediana entre tandas).

| | antes | ahora |
|---|---|---|
| calentamiento | 60 pasos | 600: todas las tandas miden la multitud ya apiñada, el caso caro |
| tandas | 3 (la primera con la multitud todavía dispersa) | 5 |
| memoria | `GC.Collect` una vez | limpieza completa antes de cada tanda |

No es más débil: mismo tope sobre la misma estadística, con más muestras y sin contar la fase dispersa. Además se bajó el costo real: tandas de
8 cuerpos en vez de 10 (`Afectables.CuerposPorPaso`); consultan paredes menos seguido (cada 7 pasos con 56) y se mueven igual en todos.
Cinco corridas aisladas: tornado 0,195 a 0,219 ms, huracán 0,131 a 0,145 (antes, cuatro corridas: tornado 0,20 a 0,28; sub08 llegó a 0,309).

## A02-51: agua y fases del huracán

- **Agua:** `Huracan.Agua` pone una lámina que sube y baja por fase (calma 0,04 m, aviso 0,12, ráfaga 0,26, ojo 0,10; 0,12 m/s). Puesta en el
  caserío (`NivelTemporal`). Solo se ve: no frena ni daña. Los otros huracanes (olas en la estación, cuenca) no la tienen. Mirada en una captura
  del Editor, no en el video (los clips v3 son anteriores).
- **`TOT-AMB-FASES`:** además de comparar cada fase con lo declarado, exige que niebla, oído y agua sean distintos entre fases, que la lámina esté
  a esa altura y que el temporal la tenga puesta.
- **Pendiente, de la unificación (no tocado):** los enemigos reales (`Scripts/Enemigos`) no leen `Peligro.FactorDeOido(posición)`; hoy solo lo lee
  `Ambiente/Demo/Hostil`.
