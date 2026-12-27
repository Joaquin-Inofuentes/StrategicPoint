# Rendimiento (sub06)

## Resumen en 10 palabras
Las 28 escenas cumplen 16 ms; queda basura y picos.

## Qué se midió y qué no
- CPU sin dibujar, en el Editor en Play, batchmode, 4 núcleos, sin GPU. **No se afirman cuadros por segundo ni tiempos de un player compilado.**
- Por escena: 30 cuadros + adelanto, 300 de calentamiento, 600 de tiempo (profiler apagado) y 600 con profiler (basura y reparto).
- Bots jugando donde el modo tiene uno (zombis, olas, secuencias, catástrofes, MOBA, RTS, Dominio, bandera). En la campaña la escuadra se planta a 18 m del enemigo en modo dios; el tutorial no recibe órdenes, así que se mide casi quieto.
- `-nographics` en 24 escenas. `dominio`, `bruma` y las dos de `bandera` con pantalla virtual (XVFB): con el dispositivo gráfico nulo Dominio tira el Editor (SIGSEGV en URP). En ambos casos `OnDemandRendering` saltea el dibujo; algo de URP sigue apareciendo en el profiler.
- Medir Operación con XVFB daba p95 38,66 ms: son partículas de GPU emuladas por software, no simulación. No se usa.
- No se midieron: `SC_Moba` como archivo (se arma en memoria), la galería de VFX, las tres subescenas de Operación por separado, los modos de historia.
- Las 28 escenas son: tutorial, gameplay, operación, niveles 3–5, Dominio, Bruma, zombis N1–N7, 3 arenas de olas, MOBA, RTS, 2 de bandera, 3 secuencias, 2 catástrofes y bestiario.

## Cómo repetirlo
```
Tools/Linux/unity_cola.sh rend -nographics -executeMethod SP.EditorTools.MedirEscenas.Correr [-escenarios a,b]     # sin -quit
XVFB=1 Tools/Linux/unity_cola.sh rend2 -executeMethod SP.EditorTools.MedirEscenas.Correr -escenarios dominio,bruma,bandera_rio,bandera_cantera
Tools/Linux/unity_cola.sh totren -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh TOT-REN
```
Sin `-escenarios` se mide todo y se reescribe `Logs/rendimiento/resumen.tsv`; con `-escenarios` se agregan filas. Cada escena deja `Logs/rendimiento/<escena>.txt` con el reparto, el peor cuadro y el cuadro con más basura. `-perfilcarga si` anota además la recarga.
Después de cada corrida: `git checkout -- Assets/E_VFX Assets/_Project/Materials Registros "Assets/TextMesh Pro"` (Unity los reescribe).

## Antes → después
| Escena | p50 ms | p95 ms | máx ms | basura media B/cuadro | cuadro con más basura B | recarga ms |
|---|---|---|---|---|---|---|
| tutorial | 1.87 → 2.06 | 2.27 → 3.23 | 5.48 → 10.25 | 949 → 948 | 14 845 → 14 246 | 552 → 609 |
| gameplay | 3.30 → 2.97 | 3.89 → 3.44 | 13.10 → 12.70 | 1 146 → 959 | 50 760 → 50 506 | 2021 → 1848 |
| operacion | 6.91 → 7.22 | 11.65 → 15.55 | 42.88 → 49.28 | 44 590 → 28 120 | 6 914 444 → 1 252 616 | 11409 → 12526 |
| nivel3 | 2.48 → 3.25 | 3.69 → 4.55 | 264.97 → 283.67 | 3 197 → 3 351 | 714 405 → 864 392 | 621 → 802 |
| nivel4 | 2.56 → 2.90 | 4.04 → 4.22 | 141.31 → 161.51 | 4 334 → 4 159 | 855 432 → 860 182 | 793 → 858 |
| nivel5 | 2.88 → 2.44 | 6.93 → 4.24 | 78.99 → 79.81 | 12 024 → 2 451 | 4 197 076 → 433 246 | 630 → 669 |
| zombi_n1 | 1.13 → 1.19 | 1.43 → 1.45 | 8.83 → 7.22 | 1 808 → 1 285 | 160 270 → 28 460 | 786 → 824 |
| zombi_n2 | 1.13 → 0.82 | 1.52 → 1.19 | 4.07 → 6.39 | 1 140 → 1 218 | 189 876 → 47 645 | 756 → 826 |
| zombi_n3 | 1.07 → 1.11 | 1.33 → 1.49 | 3.64 → 5.80 | 631 → 755 | 2 720 → 63 264 | 627 → 702 |
| zombi_n4 | 1.13 → 0.82 | 1.39 → 1.05 | 7.64 → 12.49 | 1 904 → 937 | 419 220 → 28 162 | 595 → 641 |
| zombi_n5 | 1.16 → 0.96 | 2.46 → 1.68 | 10.51 → 11.08 | 1 795 → 2 280 | 56 034 → 56 298 | 730 → 729 |
| zombi_n6 | 1.29 → 1.12 | 1.52 → 1.37 | 11.99 → 7.71 | 2 634 → 2 419 | 373 001 → 373 005 | 733 → 711 |
| zombi_n7 | 0.89 → 0.89 | 1.29 → 1.23 | 2.07 → 13.59 | 2 421 → 2 568 | 528 381 → 528 586 | 604 → 686 |
| olas_estacion | 0.95 → 0.90 | 1.28 → 1.18 | 7.17 → 14.97 | 1 338 → 1 346 | 28 396 → 28 378 | 401 → 432 |
| olas_playa | 1.02 → 0.90 | 1.42 → 1.18 | 9.26 → 7.77 | 1 273 → 1 276 | 13 740 → 13 922 | 415 → 450 |
| olas_represa | 1.03 → 0.86 | 1.40 → 1.11 | 10.47 → 6.98 | 1 268 → 1 268 | 13 710 → 13 728 | 399 → 424 |
| moba | 1.15 → 1.01 | 1.42 → 1.22 | 13.07 → 11.90 | 119 338 → 26 923 | 1 541 603 → 82 229 | — |
| rts | 4.78 → 2.76 | 8.45 → 4.98 | 18.11 → 12.95 | 13 048 → 13 166 | 186 047 → 186 309 | 467 → 469 |
| secuencia_moto | 0.58 → 0.45 | 0.87 → 0.64 | 26.51 → 21.06 | 856 → 858 | 17 812 → 17 812 | 411 → 400 |
| secuencia_lancha | 0.67 → 0.50 | 1.03 → 0.92 | 23.55 → 21.13 | 1 615 → 1 614 | 19 248 → 19 248 | 352 → 358 |
| secuencia_artillero | 0.49 → 0.57 | 0.73 → 1.03 | 25.91 → 22.62 | 3 118 → 765 | 1 427 810 → 56 466 | 328 → 348 |
| ambiente_vias | 0.73 → 0.68 | 1.04 → 1.01 | 3.01 → 2.34 | 422 → 420 | 62 716 → 62 716 | — |
| ambiente_temporal | 0.95 → 0.70 | 1.30 → 0.87 | 5.06 → 4.05 | 483 → 480 | 2 026 → 2 026 | — |
| bestiario | 0.85 → 0.66 | 1.01 → 0.75 | 2.49 → 3.22 | 159 → 190 | 876 → 18 372 | — |
| dominio | 4.25 → 2.94 | 7.17 → 4.48 | 19.80 → 49.47 | 12 779 → 4 281 | 3 564 510 → 487 897 | 810 → 735 |
| bruma | 2.67 → 2.67 | 3.73 → 3.90 | 31.29 → 17.08 | 3 734 → 2 053 | 382 114 → 246 966 | 722 → 718 |
| bandera_rio | 4.10 → 3.14 | 5.42 → 3.98 | 16.58 → 9.32 | 9 910 → 3 607 | 3 017 960 → 98 024 | 626 → 598 |
| bandera_cantera | 3.78 → 3.00 | 5.97 → 3.72 | 17.87 → 10.98 | 4 835 → 2 055 | 1 442 212 → 96 932 | 650 → 539 |

Los cambios entre las dos columnas que no salen de un arreglo (ver abajo) son **variación entre corridas**, que en este contenedor es grande: el p95 de Operación dio 11,65 · 12,72 · 14,58 · 15,55 · 16,28 ms en cinco corridas del mismo día. Está al borde del tope y una de ellas lo pasó.

## Contra el presupuesto del plan §13
- **p95 ≤ 16 ms:** las 28 cumplen en la corrida final (la mayor, Operación, 15,55 ms; ver arriba).
- **0 B por cuadro en sistemas nuevos:** no cumplen MOBA (26 865 B), RTS (10 833), bestiario (55), bandera Cantera (33) y bandera Río (29). Sus pruebas quedan fallando.
- **Carga ≤ 1,2 × la más lenta de hoy:** cumple; la más lenta es Operación (unos 11–12 s en el Editor).
- **Mediana no más de 15 % peor que la línea base:** la columna «antes» es la línea base. Hay diferencias de más de 15 % en los dos sentidos sin cambios de código que las expliquen, así que con una sola corrida por escena este tope no se puede juzgar.

## Arreglos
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

## Pruebas corridas en esta rama
- `TOT-REN-*`: 29, de las que 5 fallan (basura en sistemas nuevos: MOBA, RTS, bestiario y las dos banderas). Leen `Logs/rendimiento/resumen.tsv`, que no se versiona: hay que medir antes. La última corrida usó la medición «después» copiada a esa ruta.
- Coherencia completa: además de esas 5, fallan `COH-AMB-05/06/07`, `COH-BES-07/12/13`, `COH-MOBA-06` y `COH-ZOM-01`. Las 6 de Ambiente y Bestiario repetidas con mis cuatro archivos devueltos a la versión de la principal fallan igual. `MOBA-06` (escena sin construir) y `ZOM-01` (archivos de RTS) no las repetí.
- Suite (`HeadlessTestRunner.RunAll`): 4 chequeos fallan (`Resources.Load` directo en Historia y Ambiente, y topes de `Transform.Find`, búsquedas globales y reintentos). No la repetí sin mis cambios; mi código de juego no agrega ninguna búsqueda ni `Resources.Load` (revisado en el diff).
