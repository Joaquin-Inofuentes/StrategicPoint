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
| operacion | 6.98 | 9.98 | 37.75 | 28 317 | 1 238 894 | 10647 | 87 | 1 |
| bandera_rio | 3.91 | 8.30 | 14.69 | 3 793 | 97 616 | 782 | 24 | 1 |
| bandera_cantera | 3.87 | 5.68 | 17.01 | 3 997 | 791 030 | 889 | 24 | 1 |
| bruma | 3.91 | 5.44 | 14.03 | 5 412 | 998 322 | 959 | 21 | 1 |
| dominio | 3.47 | 5.31 | 70.08 | 2 509 | 266 919 | 1011 | 21 | 2 |
| rts | 3.82 | 5.26 | 15.55 | 2 592 | 69 383 | 528 | 48 | 0 |
| gameplay | 3.13 | 4.33 | 22.42 | 964 | 50 804 | 1685 | 44 | 0 |
| nivel3 | 2.35 | 3.48 | 267.68 | 3 337 | 865 032 | 641 | 12 | 2 |
| nivel5 | 2.20 | 3.28 | 51.44 | 2 303 | 422 201 | 609 | 11 | 0 |
| nivel4 | 2.45 | 3.24 | 33.17 | 5 961 | 856 880 | 740 | 10 | 0 |
| prueba | 1.81 | 2.62 | 42.06 | 5 413 | 855 596 | 570 | 6 | 0 |
| tutorial | 1.76 | 2.09 | 10.94 | 966 | 14 782 | 567 | 4 | 0 |
| olas_bestiario | 1.14 | 1.64 | 16.72 | 2 751 | 249 646 | 455 | 9 | 0 |
| zombi_n4 | 1.23 | 1.54 | 7.86 | 1 416 | 32 268 | 628 | 31 | 0 |
| zombi_n3 | 1.10 | 1.48 | 4.34 | 1 116 | 55 087 | 730 | 20 | 0 |
| ambiente_temporal | 0.90 | 1.38 | 4.61 | 784 | 2 466 | 336 | 0 | 0 |
| zombi_n6 | 1.11 | 1.34 | 10.30 | 1 235 | 55 316 | 708 | 16 | 0 |
| moba_tarde | 0.99 | 1.21 | 8.59 | 525 | 6 552 | 328 | 75 | 0 |
| zombi_n1 | 0.92 | 1.20 | 8.08 | 1 322 | 179 605 | 806 | 14 | 0 |
| olas_represa | 0.85 | 1.16 | 5.33 | 1 353 | 13 795 | 428 | 5 | 0 |
| zombi_n2 | 0.84 | 1.13 | 2.11 | 1 582 | 189 963 | 819 | 7 | 0 |
| zombi_n5 | 0.90 | 1.12 | 8.37 | 2 489 | 29 358 | 695 | 8 | 0 |
| olas_estacion | 0.88 | 1.12 | 7.90 | 1 372 | 13 822 | 460 | 5 | 0 |
| ambiente_vias | 0.79 | 1.10 | 4.10 | 1 222 | 63 638 | 394 | 0 | 0 |
| zombi_n7 | 0.87 | 1.09 | 3.24 | 3 226 | 528 226 | 645 | 9 | 0 |
| olas_playa | 0.89 | 1.08 | 7.08 | 1 358 | 13 798 | 438 | 5 | 0 |
| bestiario | 0.74 | 1.08 | 1.41 | 55 | 2 148 | 604 | 0 | 0 |
| moba | 0.84 | 1.01 | 8.53 | 499 | 5 784 | 318 | 70 | 0 |
| secuencia_artillero | 0.65 | 0.95 | 44.43 | 3 212 | 1 437 418 | 462 | 0 | 0 |
| secuencia_lancha | 0.63 | 0.90 | 21.90 | 1 658 | 19 404 | 435 | 0 | 0 |
| secuencia_moto | 0.53 | 0.82 | 21.41 | 1 066 | 16 872 | 597 | 0 | 0 |
| galeria_vfx | 0.60 | 0.75 | 11.98 | 5 799 | 2 941 470 | 322 | 0 | 0 |
| operacion_ruta | 0.55 | 0.69 | 12.01 | 5 784 | 2 941 470 | 1063 | 0 | 0 |
| operacion_cuarteles | 0.51 | 0.61 | 11.86 | 889 | 4 829 | 2474 | 0 | 0 |
| operacion_ciudad | 0.56 | 0.61 | 11.83 | 923 | 25 303 | 2680 | 0 | 0 |
| menu | 0.38 | 0.49 | 9.40 | 52 | 2 996 | 367 | 0 | 0 |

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

## Pruebas
- Suite: pasa. Coherencia: 7 fallas, todas `TOT-REN-*` de basura por cuadro (tope 0).

| Prueba | B por cuadro antes → ahora | Dueña |
|---|---|---|
| TOT-REN-MOBA-TARDE | 24 513 → 466 | sub11 |
| TOT-REN-MOBA | 18 473 → 442 | sub11 |
| TOT-REN-RTS | 10 869 → 428 | sub15 |
| TOT-REN-GALERIA-VFX | 70 → 1 | sub18 |
| TOT-REN-BANDERA-RIO / CANTERA | 35 y 31 → 1 | sub13 |
| TOT-REN-OLAS-BESTIARIO | 1 → 1 | sub14 |

Lo que queda: uGUI necesita una cadena nueva cuando cambia un dato (reloj, contadores) y cada unidad nueva crea sus piezas y mallas. Llegar a 0 exacto pide pool de unidades y texto por dígitos.

## Picos de física en niveles 3 a 5 (localizados, sin arreglar)
`-picos 70` anota cada cuadro lento con el tiempo por fase y el de la simulación de física.
- Es la física: en un cuadro de 271 ms, 264 ms son `PhysicsFixedUpdate`, con 64 a 192 trozos de `Fragmentador` recién activos.
- **Sin el `TerrainCollider` no aparecieron picos** (nivel 3 máx. 36 ms, nivel 5 sin cuadros de física > 70 ms; una corrida de cada uno).
- Sin choque de los trozos entre sí, el nivel 5 siguió en 248 ms. El terreno no tiene árboles (513×513, 308 m).
- No es un primer contacto: apoyar 1 o 64 cajas en el terreno al cargar no lo evita.
- Arreglos posibles (cambian cómo caen los escombros, por eso no los hice): que los trozos no choquen con el terreno y se apoyen en un plano o se asienten por altura, o lanzar muchos menos cuerpos cuando el suelo es terreno. Lanzar 16 por cuadro en vez de 256 no bastó.

## Operación al borde
Las últimas corridas dieron p95 10,5 a 14,6 ms (antes 11,6 a 16,3). La base cambió entretanto y no puedo atribuir la mejora a un cambio concreto. La basura de `SpBridgeHost` y `Vigilante` y la carga de ~11 s siguen sin tocar.

## Lo que pedía la auditoría A02
- **MOBA con más de 300 unidades:** no aplica igual desde el MOBA nuevo (3 contra 3); máximo visto 77 unidades, p95 1,06–1,28 ms.
- **Bestiario sin pool:** supervivencia con bestiario, p95 0,91 ms, pico de basura 193 KB. No medí olas altas.
- **Rehorneos del NavMesh:** entre 0 y 2 por cada 10 s de juego (tabla). No medí cuánto tarda cada uno.
