# Rendimiento (sub06)

## Resumen en 10 palabras
Todas cumplen 16 ms; 8 fallan por basura por cuadro.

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

| Escena | p50 ms | p95 ms | máx ms | basura media B | pico B | recarga ms | vivos | rehechos NavMesh |
|---|---|---|---|---|---|---|---|---|
| operacion | 8.41 | 13.12 | 35.14 | 29 723 | 1 248 756 | 12610 | 88 | 1 |
| rts | 3.62 | 6.53 | 16.89 | 13 140 | 208 427 | 499 | 48 | 0 |
| nivel5 | 2.64 | 6.16 | 59.27 | 3 828 | 863 926 | 703 | 11 | 0 |
| dominio | 3.97 | 5.73 | 12.48 | 3 251 | 335 454 | 819 | 23 | 2 |
| bandera_cantera | 3.67 | 5.65 | 19.88 | 3 284 | 97 924 | 649 | 24 | 1 |
| moba_tarde | 1.60 | 4.87 | 17.20 | 25 179 | 126 853 | 322 | 94 | 0 |
| gameplay | 3.50 | 4.83 | 14.81 | 1 090 | 50 310 | 1978 | 44 | 0 |
| bandera_rio | 3.55 | 4.78 | 10.37 | 2 865 | 99 618 | 702 | 24 | 1 |
| nivel4 | 2.99 | 4.46 | 162.55 | 4 414 | 856 492 | 891 | 10 | 1 |
| nivel3 | 2.53 | 3.51 | 33.61 | 3 770 | 923 342 | 651 | 12 | 1 |
| bruma | 2.61 | 3.42 | 26.27 | 3 667 | 381 758 | 799 | 17 | 2 |
| prueba | 1.94 | 3.10 | 41.32 | 5 667 | 615 541 | 545 | 6 | 0 |
| tutorial | 1.75 | 2.11 | 5.63 | 968 | 14 345 | 607 | 4 | 0 |
| zombi_n4 | 1.26 | 2.03 | 4.90 | 1 537 | 63 862 | 551 | 31 | 0 |
| moba | 1.16 | 1.50 | 13.27 | 26 883 | 85 454 | 335 | 107 | 0 |
| zombi_n3 | 1.10 | 1.49 | 7.27 | 803 | 28 250 | 663 | 16 | 0 |
| olas_bestiario | 1.00 | 1.38 | 4.55 | 2 645 | 185 752 | 442 | 11 | 0 |
| zombi_n6 | 1.06 | 1.35 | 6.90 | 2 799 | 373 046 | 768 | 10 | 0 |
| zombi_n2 | 0.88 | 1.34 | 3.20 | 2 094 | 189 883 | 712 | 12 | 0 |
| olas_estacion | 0.94 | 1.29 | 6.32 | 1 345 | 28 378 | 430 | 5 | 0 |
| zombi_n5 | 0.88 | 1.27 | 7.27 | 2 218 | 56 769 | 724 | 7 | 0 |
| ambiente_temporal | 0.85 | 1.24 | 6.35 | 439 | 1 946 | 330 | 0 | 0 |
| zombi_n7 | 0.79 | 1.18 | 2.88 | 2 884 | 528 146 | 569 | 8 | 0 |
| olas_represa | 0.84 | 1.18 | 9.71 | 1 264 | 13 792 | 386 | 5 | 0 |
| ambiente_vias | 0.81 | 1.14 | 4.30 | 927 | 63 350 | 436 | 0 | 0 |
| olas_playa | 0.82 | 1.13 | 5.89 | 1 266 | 13 800 | 414 | 6 | 0 |
| bestiario | 0.73 | 1.09 | 1.56 | 165 | 2 131 | 660 | 0 | 0 |
| zombi_n1 | 0.86 | 1.06 | 7.88 | 1 384 | 160 117 | 718 | 14 | 0 |
| operacion_ciudad | 0.58 | 0.90 | 12.07 | 927 | 25 303 | 2981 | 0 | 0 |
| secuencia_lancha | 0.55 | 0.85 | 21.40 | 1 732 | 19 404 | 455 | 0 | 0 |
| secuencia_moto | 0.54 | 0.82 | 21.69 | 1 044 | 16 872 | 714 | 0 | 0 |
| secuencia_artillero | 0.50 | 0.82 | 46.36 | 789 | 16 146 | 401 | 0 | 0 |
| galeria_vfx | 0.58 | 0.80 | 53.66 | 968 | 11 648 | 352 | 0 | 0 |
| menu | 0.44 | 0.64 | 12.93 | 52 | 2 856 | 349 | 0 | 0 |
| operacion_ruta | 0.44 | 0.62 | 12.92 | 5 781 | 2 941 001 | 1091 | 0 | 0 |
| operacion_cuarteles | 0.46 | 0.59 | 53.65 | 1 690 | 481 714 | 2368 | 0 | 0 |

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

## Pruebas (base fusionada, esta medición)
- Suite (`HeadlessTestRunner.RunAll`): pasa (exit 0).
- Coherencia completa: 334 OK y 8 fallas, todas `TOT-REN-*` de presupuesto: MOBA 26 822 B por cuadro, MOBA avanzado 25 117 (dueña sub11); RTS 10 850 (sub15); galería de VFX 70 (sub18); bestiario 55 y olas con bestiario 1 (sub14); bandera Río 44 y Cantera 40 (sub13). Ninguna escena falla por tiempo ni por carga.

## Lo que pedía la auditoría A02
- **MOBA con más de 300 unidades:** no lo alcancé. Máximo visto 107 (a los ~2,5 min de partida) y 94 (a los ~12 min), p95 1,50 y 4,87 ms. **El costo con 300 queda sin medir.**
- **Bestiario sin pool:** con la supervivencia y el bestiario activo (11 vivos), p95 1,38 ms, pico de basura 186 KB. No medí olas altas.
- **Rehorneos del NavMesh:** entre 0 y 2 por cada 10 s de juego en las escenas con combate (tabla). No medí cuánto tarda cada uno.
