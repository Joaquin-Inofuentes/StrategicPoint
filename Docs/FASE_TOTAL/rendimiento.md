# Rendimiento (sub06)

## Resumen en 10 palabras
Tiempos y picos cumplen; diez escenas todavía piden memoria.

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
| operacion | 5.76 | 8.51 | 109.31 | 28 903 | 0 | 1 238 018 | 10683 |
| dominio | 3.06 | 4.68 | 39.73 | 2 968 | 17 | 124 070 | 756 |
| derrumbe_nivel5 | 2.38 | 4.62 | 67.05 | 3 606 | 364 | 863 778 | 720 |
| bandera_cantera | 3.23 | 4.24 | 10.72 | 2 952 | 816 | 113 382 | 732 |
| derrumbe_nivel3 | 2.42 | 4.19 | 85.77 | 2 143 | 410 | 235 668 | 710 |
| rts | 2.88 | 4.06 | 12.16 | 2 500 | 524 | 68 556 | 487 |
| nivel3 | 2.46 | 4.01 | 32.89 | 4 026 | 432 | 864 994 | 640 |
| nivel5 | 2.15 | 3.73 | 53.78 | 3 558 | 295 | 864 126 | 608 |
| bandera_rio | 2.98 | 3.57 | 9.56 | 2 821 | 583 | 95 412 | 719 |
| gameplay | 2.93 | 3.52 | 11.28 | 1 097 | 0 | 50 294 | 1713 |
| bruma | 2.52 | 3.28 | 25.94 | 3 715 | 7 | 382 132 | 744 |
| nivel4 | 2.06 | 2.63 | 23.73 | 3 508 | 0 | 382 816 | 744 |
| derrumbe_nivel4 | 1.99 | 2.54 | 25.06 | 3 130 | 0 | 382 700 | 903 |
| prueba | 1.77 | 2.44 | 37.86 | 6 598 | 0 | 856 762 | 577 |
| tutorial | 1.62 | 1.84 | 4.48 | 965 | 0 | 14 117 | 505 |
| zombi_n3 | 1.32 | 1.65 | 5.75 | 898 | 14 | 32 430 | 614 |
| zombi_n4 | 1.22 | 1.50 | 4.46 | 1 450 | 24 | 3 718 | 581 |
| olas_bestiario | 1.27 | 1.48 | 2.92 | 341 | 202 | 62 403 | 418 |
| zombi_n5 | 1.05 | 1.35 | 8.19 | 2 075 | 24 | 56 866 | 700 |
| olas_estacion | 1.05 | 1.30 | 10.27 | 169 | 0 | 6 754 | 399 |
| zombi_n6 | 1.05 | 1.23 | 6.60 | 1 733 | 24 | 356 944 | 701 |
| ambiente_temporal | 0.84 | 1.17 | 5.16 | 65 | 13 | 1 600 | 321 |
| zombi_n1 | 0.90 | 1.11 | 10.31 | 1 010 | 24 | 160 321 | 741 |
| zombi_n2 | 0.82 | 1.10 | 1.71 | 1 477 | 24 | 175 078 | 760 |
| zombi_n7 | 0.89 | 1.10 | 9.30 | 2 872 | 24 | 512 284 | 567 |
| moba_tarde | 0.90 | 1.10 | 2.75 | 49 | 0 | 534 | 337 |
| olas_represa | 0.87 | 1.07 | 5.41 | 167 | 0 | 6 273 | 379 |
| olas_playa | 0.86 | 1.06 | 6.56 | 161 | 0 | 6 436 | 439 |
| moba | 0.85 | 1.05 | 3.41 | 99 | 0 | 21 844 | 328 |
| bestiario | 0.68 | 0.99 | 3.33 | 54 | 1 | 2 148 | 543 |
| ambiente_vias | 0.73 | 0.98 | 3.76 | 298 | 245 | 107 278 | 374 |
| galeria_vfx | 0.67 | 0.94 | 11.75 | 917 | 0 | 11 879 | 377 |
| secuencia_lancha | 0.54 | 0.77 | 22.51 | 298 | 248 | 5 320 | 412 |
| operacion_ciudad | 0.59 | 0.73 | 53.84 | 924 | 0 | 25 772 | 2545 |
| secuencia_moto | 0.52 | 0.72 | 21.44 | 168 | 116 | 5 315 | 499 |
| menu | 0.42 | 0.64 | 4.74 | 56 | 0 | 3 567 | 420 |
| secuencia_artillero | 0.42 | 0.63 | 21.58 | 214 | 165 | 28 040 | 414 |
| operacion_cuarteles | 0.48 | 0.58 | 11.93 | 5 789 | 0 | 2 941 934 | 2431 |
| operacion_ruta | 0.44 | 0.50 | 53.04 | 882 | 0 | 2 426 | 1019 |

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

## Pruebas (porton.sh sub06, base coord-total 1258985c + sub11 7c709686)
Suite OK. Coherencia 429 con 11 fallas; ChecksTotal 137 con las mismas 11. Están en `linea_base.tsv` como rojas conocidas. Los bytes varían entre corridas según cuántos eventos caen en los 600 cuadros.

| Prueba | B por cuadro | Dueña | Qué asigna lo que queda |
|---|---|---|---|
| TOT-REN-BANDERA-CANTERA / RIO | 816 / 583 | sub13 | Líneas de `GameLog` de GOAP, `Feedback` y navegación que dispara `BanderaDirector`; estelas de VFX |
| TOT-REN-RTS | 524 | sub15 | Lambdas de `RtsControles`, mensajes de salud y órdenes, materiales por disparo, textos al cambiar |
| TOT-REN-SEC-LANCHA / ARTILLERO / MOTO | 248 / 165 / 116 | sub16 | Piezas de cada blanco o efecto nuevo (`PiezasDeSecuencia`, `KitDeEnemigo`) |
| TOT-REN-AMB-VIAS / TEMPORAL | 245 / 13 | sub12 | Síntesis de un sonido la primera vez (`SintesisTotal`) |
| TOT-REN-OLAS-BESTIARIO | 202 | sub14 | Sonido y piezas de cada bicho nuevo (`Voces`, `Siluetas`), texto de `HudPulido` |
| TOT-REN-BESTIARIO | 1 | sub14 | Texto al cambiar de fila |
| TOT-BES-RESPUESTA | (no es de rendimiento) | sub14 | Falla también sin mis cambios |

MOBA y MOBA tarde quedaron en verde con los cambios de sub11.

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

Pruebas: `TOT-REN-PICO-N3/4/5` (peor cuadro ≤ 100 ms) y `TOT-REN-PICO-HILOS`. **Una excepción:** en una corrida completa `derrumbe_nivel4` marcó 269 ms; en tres corridas aisladas (24 ms) y en la completa siguiente (25 ms) no se repitió, y no sé qué fue. Repetido después 10 veces seguidas con la máquina libre: peor cuadro 22,7–26,7 ms; no apareció (queda como no explicado).

## Los tres avisos de TOT-REN-MEDIANA: ruido, no regresión
Base `2ec99a9e` (en un worktree) contra HEAD, misma máquina, 10 pares alternados, mediana de `ms_p50`:

| escenario | base | HEAD | diferencia | p50 mínimo–máximo (base / HEAD) | falso rojo con 3 / 10 corridas |
|---|---|---|---|---|---|
| zombi_n3 | 1,015 | 1,055 | +4 % | 0,95–1,52 / 0,87–1,18 | 3 % / 0,1 % |
| olas_bestiario | 0,85 | 0,805 | −5 % | 0,73–1,07 / 0,71–1,19 | 18 % / 6 % |
| galeria_vfx | 0,51 | 0,53 | +4 % | 0,48–0,80 / 0,48–0,69 | 12 % / 4 % |

El p95 más alto fue 2,07 ms (tope 16). La última columna es un remuestreo de esos 20 valores: probabilidad de superar +15 % sin que nada haya cambiado.

**Método de `porton.sh --rendimiento` (sub08, `9a760f2e`):** usa la misma herramienta y el mismo cronometrado, así que mide lo mismo. No corrí su script entero. Tenía un defecto: la copia de `MedirEscenas` de HEAD no compilaba en el commit base (arreglado). **Propuesta, sin tocar el umbral:** hoy decide con la mediana de 3 `p50`; para las escenas sospechosas, usar la mediana de 10 y alternar quién corre primero. Es la misma estadística y el mismo +15 %, con más muestras: baja los falsos rojos y no esconde una regresión mayor que el umbral.

**«Repositorio sucio» por `P_Soldier_Base.prefab`:** lo reescribe la suite (`HeadlessTestRunner.RunAll` → `BuildAndSaveSoldierPrefab()`). Desde `2dd8069a` (sub08) lo respalda y restaura; en `672916c9` suite, coherencia completa y ChecksTotal lo dejan igual. Queda un hueco: si la suite termina por una excepción, no restaura.

## Operación (para sub20, solo medido)
- Grilla 398×398: el suelo `Mundo/Ground` mide 780×780 m. Se rehace entera en cada `NavService.Invalidate` (`OperacionDirector.cs:697,780,824`, `Infiltrar:131`, `Puestos:290`, `Atrincherar:79,137`).
- Carga ~11 s: `sceneLoaded` 2,4 s, `GameplaySceneBootstrap.Start` más de 2 s, `OperacionDirector.Start` 0,8 s.
Las últimas corridas dieron p95 10,5 a 14,6 ms (antes 11,6 a 16,3). La base cambió entretanto y no puedo atribuir la mejora a un cambio concreto. La basura de `SpBridgeHost` y `Vigilante` y la carga de ~11 s siguen sin tocar.

## Lo que pedía la auditoría A02
- **MOBA con más de 300 unidades:** no aplica igual desde el MOBA nuevo (3 contra 3); máximo visto 77 unidades, p95 1,06–1,28 ms.
- **Bestiario sin pool:** supervivencia con bestiario, p95 0,91 ms, pico de basura 193 KB. No medí olas altas.
- **Rehorneos del NavMesh:** entre 0 y 2 por cada 10 s de juego (tabla). No medí cuánto tarda cada uno.
