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
| operacion | 6.88 | 10.80 | 38.70 | 28 239 | 1 251 404 | 10958 | 87 | 1 |
| gameplay | 3.60 | 5.41 | 22.78 | 1 043 | 50 293 | 1743 | 44 | 0 |
| rts | 2.87 | 5.19 | 14.64 | 13 215 | 191 441 | 475 | 47 | 0 |
| nivel4 | 2.91 | 4.60 | 155.79 | 4 426 | 856 890 | 811 | 10 | 1 |
| bandera_rio | 3.36 | 4.09 | 12.57 | 1 817 | 104 754 | 702 | 24 | 1 |
| dominio | 3.07 | 4.08 | 26.14 | 5 265 | 861 574 | 731 | 24 | 0 |
| bandera_cantera | 3.00 | 4.02 | 11.29 | 2 657 | 162 580 | 678 | 24 | 0 |
| nivel3 | 2.60 | 3.90 | 281.86 | 3 383 | 864 155 | 654 | 12 | 2 |
| nivel5 | 2.46 | 3.85 | 70.97 | 3 798 | 864 979 | 630 | 11 | 0 |
| bruma | 2.39 | 3.01 | 23.35 | 3 538 | 394 667 | 734 | 17 | 2 |
| tutorial | 2.03 | 2.81 | 9.10 | 927 | 14 569 | 534 | 4 | 0 |
| prueba | 1.67 | 2.52 | 30.30 | 5 295 | 603 984 | 563 | 7 | 0 |
| zombi_n4 | 1.21 | 1.67 | 7.70 | 1 578 | 63 952 | 610 | 31 | 0 |
| zombi_n7 | 0.91 | 1.66 | 6.45 | 2 660 | 528 038 | 599 | 8 | 0 |
| bestiario | 0.81 | 1.65 | 2.19 | 164 | 2 148 | 568 | 0 | 0 |
| zombi_n3 | 1.20 | 1.51 | 11.27 | 698 | 2 764 | 576 | 34 | 0 |
| zombi_n6 | 1.17 | 1.48 | 6.69 | 2 604 | 373 126 | 733 | 16 | 0 |
| zombi_n5 | 1.02 | 1.38 | 8.56 | 2 419 | 55 678 | 703 | 19 | 0 |
| moba | 0.93 | 1.28 | 21.65 | 18 532 | 93 585 | 346 | 68 | 0 |
| olas_playa | 0.94 | 1.26 | 9.13 | 1 399 | 28 580 | 437 | 5 | 0 |
| zombi_n1 | 0.99 | 1.21 | 1.77 | 1 935 | 160 214 | 815 | 12 | 0 |
| ambiente_temporal | 0.85 | 1.16 | 4.63 | 783 | 2 449 | 324 | 0 | 0 |
| olas_represa | 0.88 | 1.12 | 5.49 | 1 353 | 13 773 | 416 | 5 | 0 |
| moba_tarde | 0.86 | 1.06 | 10.09 | 24 560 | 85 958 | 282 | 77 | 0 |
| zombi_n2 | 0.79 | 1.04 | 2.95 | 1 656 | 189 963 | 797 | 8 | 0 |
| olas_estacion | 0.83 | 1.02 | 6.51 | 1 375 | 13 968 | 436 | 5 | 0 |
| secuencia_lancha | 0.60 | 0.94 | 34.28 | 1 759 | 19 404 | 456 | 0 | 0 |
| secuencia_moto | 0.50 | 0.91 | 24.14 | 1 067 | 16 872 | 576 | 0 | 0 |
| olas_bestiario | 0.73 | 0.91 | 2.67 | 2 315 | 192 652 | 417 | 1 | 0 |
| ambiente_vias | 0.72 | 0.89 | 3.96 | 1 221 | 63 638 | 381 | 0 | 0 |
| secuencia_artillero | 0.49 | 0.77 | 25.86 | 837 | 16 146 | 463 | 0 | 0 |
| galeria_vfx | 0.55 | 0.64 | 11.24 | 965 | 11 804 | 329 | 0 | 0 |
| menu | 0.54 | 0.62 | 10.41 | 50 | 2 996 | 330 | 0 | 0 |
| operacion_ciudad | 0.53 | 0.58 | 11.43 | 921 | 25 772 | 2301 | 0 | 0 |
| operacion_cuarteles | 0.45 | 0.51 | 52.60 | 879 | 1 402 | 2147 | 0 | 0 |
| operacion_ruta | 0.42 | 0.48 | 53.25 | 877 | 1 664 | 948 | 0 | 0 |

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

## Pruebas (base con el MOBA «Cruce de Vías», medición versionada)
- Suite: pasa (exit 0). Coherencia: 376 OK y 8 fallas, todas `TOT-REN-*` de basura por cuadro (tope 0). Ninguna por tiempo ni por carga.

| Prueba | B por cuadro (sistemas nuevos) | Dueña |
|---|---|---|
| TOT-REN-MOBA-TARDE | 24 513 | sub11 (MOBA) |
| TOT-REN-MOBA | 18 473 | sub11 (MOBA) |
| TOT-REN-RTS | 10 869 | sub15 (RTS) |
| TOT-REN-GALERIA-VFX | 70 | sub18 (efectos) |
| TOT-REN-BESTIARIO | 56 | sub14 (bestiario) |
| TOT-REN-BANDERA-RIO | 35 | sub13 (bandera) |
| TOT-REN-BANDERA-CANTERA | 31 | sub13 (bandera) |
| TOT-REN-OLAS-BESTIARIO | 1 | sub14 (bestiario) |

## Picos de física (investigación, sin resolver)
`-picos 70` anota los cuadros lentos. En niveles 3 a 5 los cuadros de juego de 110 a 250 ms coinciden con la **primera rotura** (64 o 128 trozos de `Fragmentador` activos). No hay colliders de malla (0), así que no es su rehorneo. Lanzar 16 trozos por cuadro en vez de 256 **no** quitó esos cuadros (206 y 114 ms en ambos casos): la cantidad por cuadro no es la causa. `PxScene.simulate` de 150–250 ms solo lo vi con el profiler prendido. No está aislado.

## Lo que pedía la auditoría A02
- **MOBA con más de 300 unidades:** no aplica igual desde el MOBA nuevo (3 contra 3); máximo visto 77 unidades, p95 1,06–1,28 ms.
- **Bestiario sin pool:** supervivencia con bestiario, p95 0,91 ms, pico de basura 193 KB. No medí olas altas.
- **Rehorneos del NavMesh:** entre 0 y 2 por cada 10 s de juego (tabla). No medí cuánto tarda cada uno.
