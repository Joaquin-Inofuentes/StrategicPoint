# Rendimiento (sub06)

## Resumen en 10 palabras
Tiempos cumplen; once escenas piden memoria cada cuadro todavía.

## Qué se midió y qué no
- CPU sin dibujar, en el Editor en Play, batchmode, 4 núcleos, sin GPU. **No se afirman cuadros por segundo ni tiempos de un player compilado.**
- Por escena: 30 cuadros + adelanto, 300 de calentamiento, 600 de tiempo (profiler apagado) y 600 con profiler (basura y reparto).
- Bots jugando donde el modo tiene uno (zombis, olas, secuencias, catástrofes, MOBA, RTS, Dominio, bandera). En la campaña la escuadra se planta a 18 m del enemigo en modo dios; el tutorial no recibe órdenes, así que se mide casi quieto.
- `-nographics` en todas salvo cuatro: `dominio`, `bruma` y las dos de `bandera` con pantalla virtual (XVFB): con el dispositivo gráfico nulo Dominio tira el Editor (SIGSEGV en URP). En ambos casos `OnDemandRendering` saltea el dibujo; algo de URP sigue apareciendo en el profiler.
- Medir Operación con XVFB daba p95 38,66 ms: son partículas de GPU emuladas por software, no simulación. No se usa.
- No se midieron: `SC_Loading` (solo carga la siguiente) ni los modos de historia. El menú, la escena de prueba, la galería y las subescenas sueltas de Operación se miden quietos, sin nadie jugando.
- La medición tiene 36 filas: las escenas de la build (menos `SC_Loading`) más `moba_tarde` y `olas_bestiario`.

## Cómo repetirlo
```
a=<lista de escenarios, sin dominio, bruma ni bandera_*>
Tools/Linux/unity_cola.sh rend -nographics -executeMethod SP.EditorTools.MedirEscenas.Correr -escenarios $a -salida Logs/rendimiento/x     # sin -quit
XVFB=1 Tools/Linux/unity_cola.sh rend2 -executeMethod SP.EditorTools.MedirEscenas.Correr -escenarios dominio,bruma,bandera_rio,bandera_cantera -salida Logs/rendimiento/x -versionar $(git rev-parse --short HEAD)
```
`-versionar` escribe `Docs/FASE_TOTAL/rendimiento_medicion.tsv`. Volver a medir una escena en la misma salida reemplaza su fila. `-perfilcarga si` anota además la recarga. Después de cada corrida: `git checkout -- Assets Registros ProjectSettings` (con lo propio ya commiteado).

**Por qué la medición está versionada:** una comprobación no puede depender de un archivo que no está en el repo. Las `TOT-REN-*` leen ese TSV (su primera línea dice commit y fecha) y `TOT-REN-COMPLETA` falla si una escena de la build no está. Límite: no detectan que el código cambió después de medir; hay que volver a medir al integrar.

## Medición versionada (ordenada por p95)
Sobre la base `claude/coord-total` fusionada. «vivos» = máximo de unidades vivas visto durante el tramo cronometrado; «rehechos» = veces que `NavMeshViva.Version` subió en esos 600 cuadros (10 s de juego).

| Escena | p50 ms | p95 ms | máx ms | basura media B | sistemas nuevos B | pico B | recarga ms |
|---|---|---|---|---|---|---|---|
| operacion | 5.36 | 8.27 | 109.64 | 29 306 | 20 | 1 251 704 | 10165 |
| dominio | 3.57 | 6.61 | 14.05 | 3 168 | 7 | 126 450 | 717 |
| bandera_cantera | 3.53 | 4.56 | 29.78 | 3 298 | 924 | 97 514 | 774 |
| rts | 2.84 | 4.42 | 10.90 | 2 493 | 515 | 68 751 | 446 |
| bandera_rio | 2.97 | 3.51 | 7.01 | 1 817 | 261 | 96 718 | 784 |
| nivel3 | 2.28 | 3.38 | 195.44 | 3 705 | 412 | 864 840 | 634 |
| nivel5 | 2.13 | 3.31 | 49.05 | 4 073 | 364 | 864 109 | 596 |
| bruma | 2.61 | 3.31 | 18.04 | 7 269 | 0 | 832 214 | 790 |
| gameplay | 2.77 | 3.26 | 9.42 | 919 | 0 | 50 293 | 1564 |
| prueba | 1.74 | 2.36 | 38.39 | 5 318 | 0 | 857 000 | 513 |
| nivel4 | 1.99 | 2.24 | 3.21 | 3 530 | 0 | 382 800 | 740 |
| tutorial | 1.68 | 1.90 | 10.61 | 970 | 0 | 14 505 | 516 |
| zombi_n4 | 1.23 | 1.54 | 4.21 | 1 481 | 24 | 9 508 | 595 |
| ambiente_temporal | 0.89 | 1.36 | 5.68 | 66 | 13 | 2 127 | 311 |
| zombi_n6 | 1.12 | 1.33 | 7.73 | 2 712 | 24 | 432 472 | 645 |
| zombi_n3 | 1.01 | 1.28 | 5.55 | 790 | 24 | 8 318 | 553 |
| olas_estacion | 1.04 | 1.27 | 9.81 | 171 | 0 | 6 273 | 400 |
| zombi_n5 | 1.00 | 1.22 | 7.83 | 2 198 | 24 | 55 765 | 639 |
| zombi_n1 | 0.93 | 1.16 | 7.62 | 1 176 | 24 | 160 334 | 672 |
| olas_bestiario | 0.83 | 1.14 | 6.95 | 149 | 0 | 2 396 | 391 |
| moba_tarde | 0.86 | 1.12 | 20.10 | 690 | 640 | 55 058 | 294 |
| olas_playa | 0.83 | 1.07 | 6.77 | 168 | 0 | 6 290 | 408 |
| olas_represa | 0.81 | 1.05 | 6.39 | 164 | 0 | 6 290 | 378 |
| zombi_n2 | 0.83 | 1.04 | 6.34 | 1 361 | 24 | 174 902 | 732 |
| secuencia_lancha | 0.70 | 1.04 | 23.12 | 438 | 387 | 52 288 | 380 |
| ambiente_vias | 0.71 | 1.03 | 4.19 | 298 | 245 | 107 238 | 367 |
| moba | 0.84 | 1.02 | 8.06 | 574 | 517 | 23 075 | 305 |
| zombi_n7 | 0.80 | 0.99 | 1.90 | 2 634 | 24 | 512 284 | 599 |
| bestiario | 0.68 | 0.99 | 3.28 | 48 | 1 | 498 | 547 |
| secuencia_moto | 0.51 | 0.74 | 28.61 | 164 | 113 | 5 332 | 471 |
| operacion_ciudad | 0.57 | 0.72 | 11.71 | 5 825 | 0 | 2 941 934 | 3017 |
| galeria_vfx | 0.56 | 0.64 | 11.28 | 898 | 0 | 11 804 | 329 |
| secuencia_artillero | 0.42 | 0.63 | 20.95 | 193 | 143 | 35 920 | 433 |
| operacion_cuarteles | 0.44 | 0.50 | 14.24 | 887 | 0 | 5 298 | 2198 |
| menu | 0.37 | 0.48 | 8.29 | 50 | 0 | 2 979 | 336 |
| operacion_ruta | 0.42 | 0.47 | 56.32 | 882 | 0 | 2 466 | 994 |

Antes de fusionar la base, con los tres arreglos, el p95 de Operación dio entre 11,65 y 16,28 ms en cinco corridas: **la variación entre corridas es grande** y una de ellas pasó el tope. Las recargas de `operacion_*` son de las subescenas sueltas.

## Arreglos (medidos antes de fusionar la base)
| Arreglo | Medido antes → después |
|---|---|
| Fragmentador: cortes sobre buffers fijos | Operación, cuadro con más basura 6 914 444 → 1 238 116 B |
| Mira con punto y anillo creados al armar el HUD | Nivel 5, cuadro con más basura 4 197 076 → 864 578 B; desaparece el cuadro de 69,6 ms en `PID.AimUi` |
| Minimapa del MOBA sin clonar y a 10 Hz | MOBA, media 119 338 → 26 929 B por cuadro |

## Pendiente (medido, sin arreglar)
1. **Picos de física** en niveles 3 a 5: `PxScene.simulate` de 220–250 ms en un cuadro (máx. del cuadro 284 ms en nivel 3, 162 en nivel 4). No sé la causa.
2. **Granada:** `Fragmentador.Romper` y el rehacer de navegación siguen dando cuadros de 50–150 ms en Operación con profiler.
3. **855 KB una vez por nivel** en `AiBrain.Tick` (dentro de `WorldSimulationDriver`). Probé reservar el heap de A* al armar la grilla y no cambió nada; lo revertí.
4. **Grilla de `NavService` en Operación:** 398×398 nodos (algún collider estira el área a ±400 m) y `OperacionDirector` la invalida en los cambios de fase: se rehace entera en juego (visto un cuadro con 60 ms en `OverlapBoxNonAlloc`). Los derrumbes ya no la rehacen (A01).
5. **Basura continua en campaña:** `SpBridgeHost.Update` 10 KB/cuadro y `Vigilante.PasarPorLotes` (`AjustesDeNivelNov08`: `FindObjectsByType<Transform>` de toda la escena en cada cambio de fase, 1,2 MB) en Operación.
6. **Carga de Operación:** en la recarga con profiler (14,3 s): `sceneLoaded` 2,4 s, `GameplaySceneBootstrap.Start` más de 2 s, `OperacionDirector.Start` 0,8 s.
7. **Para la sesión principal:** `HudMoba.Refrescar` arma todos sus textos cada cuadro (guardar el último valor y asignar solo si cambia); `RtsDirector.Update` pide ~10 KB/cuadro (sin desglosar) y `RtsHud.LateUpdate` ~840 B.

## Cómo se cuenta la basura de «sistemas nuevos»
Todo pedido de memoria cuya pila de llamadas pasa por `Moba`, `Rts`, `Estandarte`, `Historia`, `Bestiario`, `Ambiente`, `Secuencias` o `Vfx`. **Hasta el commit 2492ec06 se contaba de menos** (se atribuía por el método del cuadro: se escapaban el `Update` que la bandera hereda de Dominio y todo lo que corría bajo mi bot). Las secuencias y el ambiente daban 0 B sin ser cierto; las cifras de arriba no se comparan con las anteriores.

## Pruebas (porton.sh sub06, base coord-total 1e99f203)
Suite OK. Coherencia 418 con 12 fallas; ChecksTotal 131 con las mismas 12. Quedan en `linea_base.tsv` como rojas conocidas:

| Prueba | B por cuadro | Dueña | Qué asigna lo que queda |
|---|---|---|---|
| TOT-REN-BANDERA-CANTERA | 924 | sub13 | Líneas de `GameLog` de GOAP, `Feedback` y navegación que dispara `BanderaDirector`; estelas de VFX |
| TOT-REN-MOBA-TARDE | 640 | sub11 | Piezas y mallas de unidades y balas nuevas (`VistaMoba`, `KitDeEnemigo`, `MallaProcedural.Revolucion`), rutas de los bots (`MapaMoba.LineaLibre`), textos del HUD al cambiar |
| TOT-REN-MOBA | 517 | sub11 | Lo mismo |
| TOT-REN-RTS | 515 | sub15 | Lambdas de `RtsControles.Comandos`/`Limpiar`, mensajes de `Health`/órdenes, materiales por disparo, textos al cambiar |
| TOT-REN-SEC-LANCHA / ARTILLERO / MOTO | 387 / 143 / 113 | secuencias | Piezas de cada blanco o efecto nuevo (`PiezasDeSecuencia`, `KitDeEnemigo`) |
| TOT-REN-BANDERA-RIO | 261 | sub13 | Como la cantera |
| TOT-REN-AMB-VIAS / TEMPORAL | 245 / 13 | sub12 | Síntesis de sonidos la primera vez (`SintesisTotal`) |
| TOT-REN-BESTIARIO | 1 | sub14 | Texto al cambiar de fila |
| TOT-BES-RESPUESTA | (no es de rendimiento) | sub14 | Falla igual sin mis cambios |

**Para llegar a 0 (sub11 y sub15):**
- Texto de HUD: armarlo en un `StringBuilder` que se reusa y ponerlo con `SP.UI.TextoSinBasura.Poner(text, sb)`; números con `sb.Num(valor, cifras)`. Solo crea la cadena si cambió.
- Unidades, balas y efectos: pool por tipo (reactivar en vez de crear), materiales en un diccionario por color, y sin lambdas que capturen en lo que corre cada cuadro.
- Para ver quién pide: `MedirEscenas ... -escenarios moba -pilas si` y leer «bytes por cuadro según la pila» en `Logs/rendimiento/<escena>.txt`.

## Picos de física tras un derrumbe (arreglados)
**Causa:** no eran los escombros. El primer derrumbe pide rehacer el NavMesh; el rehorneado ocupaba los 4 hilos y `PxScene.simulate` esperaba su turno. Con todas las colisiones apagadas el pico seguía; pausando el rehorneado desaparecía. Mi explicación anterior («trozos contra el terreno») era errónea: apagar el terreno quitaba el pico porque abarata el rehorneado y cambia el combate.

**Arreglo:** `NavMeshViva.HilosDeHorneado = 1`. Los escombros no cambian (no toqué su código, por eso no hay capturas). La malla tarda algo más en estar lista (hasta 0,59 s frente a 0,37 s).

| Peor cuadro | Todos los hilos | Un hilo |
|---|---|---|
| derrumbe nivel 3 / 4 / 5 | 283 / 115 / 246 ms | 58 / 26 / 54 ms |
| nivel 3 / 4 | 202 / 129 ms | 24 / 15 ms |

Pruebas: `TOT-REN-PICO-N3/4/5` (peor cuadro ≤ 100 ms) y `TOT-REN-PICO-HILOS`. **Una excepción:** en una corrida completa `derrumbe_nivel4` marcó 269 ms; en tres corridas aisladas (24 ms) y en la completa siguiente (25 ms) no se repitió, y no sé qué fue.

## Operación (para sub20, solo medido)
- Grilla 398×398: el suelo `Mundo/Ground` mide 780×780 m. Se rehace entera en cada `NavService.Invalidate` (`OperacionDirector.cs:697,780,824`, `Infiltrar:131`, `Puestos:290`, `Atrincherar:79,137`).
- Carga ~11 s: `sceneLoaded` 2,4 s, `GameplaySceneBootstrap.Start` más de 2 s, `OperacionDirector.Start` 0,8 s.
Las últimas corridas dieron p95 10,5 a 14,6 ms (antes 11,6 a 16,3). La base cambió entretanto y no puedo atribuir la mejora a un cambio concreto. La basura de `SpBridgeHost` y `Vigilante` y la carga de ~11 s siguen sin tocar.

## Lo que pedía la auditoría A02
- **MOBA con más de 300 unidades:** no aplica igual desde el MOBA nuevo (3 contra 3); máximo visto 77 unidades, p95 1,06–1,28 ms.
- **Bestiario sin pool:** supervivencia con bestiario, p95 0,91 ms, pico de basura 193 KB. No medí olas altas.
- **Rehorneos del NavMesh:** entre 0 y 2 por cada 10 s de juego (tabla). No medí cuánto tarda cada uno.
