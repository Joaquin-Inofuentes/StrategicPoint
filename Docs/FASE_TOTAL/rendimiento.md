# Rendimiento (sub06)

## Resumen en 10 palabras
Tiempos y picos cumplen; ocho escenas todavía piden memoria.

## Qué se midió y qué no
- CPU sin dibujar, en el Editor en Play, batchmode, 4 núcleos, sin GPU. **No se afirman cuadros por segundo ni tiempos de un player compilado.**
- Por escena: 30 cuadros + adelanto, 300 de calentamiento, 600 de tiempo (profiler apagado) y 600 con profiler (basura y reparto).
- Bots jugando donde el modo tiene uno (zombis, olas, secuencias, catástrofes, MOBA, RTS, Dominio, bandera). En la campaña la escuadra se planta a 18 m del enemigo en modo dios; el tutorial no recibe órdenes, así que se mide casi quieto.
- `-nographics` en todas salvo cuatro: `dominio`, `bruma` y las dos de `bandera` con pantalla virtual (XVFB): con el dispositivo gráfico nulo Dominio tira el Editor (SIGSEGV en URP). En ambos casos `OnDemandRendering` saltea el dibujo; algo de URP sigue apareciendo en el profiler.
- Medir Operación con XVFB daba p95 38,66 ms: son partículas de GPU emuladas por software, no simulación. No se usa.
- No se midieron: `SC_Loading` (solo carga la siguiente) ni los modos de historia. El menú, la escena de prueba, la galería y las subescenas sueltas de Operación se miden quietos, sin nadie jugando.
- La medición tiene 39 filas: las escenas de la build (menos `SC_Loading`) más `moba_tarde`, `olas_bestiario` y los tres `derrumbe_*`.

## Cómo repetirlo
```
a=<lista de escenarios, sin dominio, bruma ni bandera_*>
Tools/Linux/unity_cola.sh rend -nographics -executeMethod SP.EditorTools.MedirEscenas.Correr -escenarios $a -salida Logs/rendimiento/x     # sin -quit
XVFB=1 Tools/Linux/unity_cola.sh rend2 -executeMethod SP.EditorTools.MedirEscenas.Correr -escenarios dominio,bruma,bandera_rio,bandera_cantera -salida Logs/rendimiento/x -versionar $(git rev-parse --short HEAD)
```
`-versionar` escribe `Docs/FASE_TOTAL/rendimiento_medicion.tsv`. Volver a medir una escena en la misma salida reemplaza su fila. `-perfilcarga si` anota además la recarga. Después de cada corrida: `git checkout -- Assets Registros ProjectSettings` (con lo propio ya commiteado).

**Por qué la medición está versionada:** una comprobación no puede depender de un archivo que no está en el repo. Las `TOT-REN-*` leen ese TSV (su primera línea dice commit y fecha) y `TOT-REN-COMPLETA` falla si una escena de la build no está. Límite: no detectan que el código cambió después de medir; hay que volver a medir al integrar.

## Medición versionada (ordenada por p95)
Sobre `claude/coord-total` `7f3a03f2`, 2026-12-28 00:36 UTC.

| Escena | p50 ms | p95 ms | máx ms | basura media B | sistemas nuevos B | pico B | recarga ms |
|---|---|---|---|---|---|---|---|
| operacion | 5.82 | 9.62 | 31.29 | 29 317 | 5 | 1 251 602 | 11662 |
| rts | 4.14 | 8.13 | 108.60 | 9 470 | 907 | 1 466 686 | 528 |
| dominio | 3.60 | 5.64 | 26.20 | 6 034 | 7 | 597 261 | 820 |
| bandera_rio | 3.25 | 4.88 | 10.90 | 3 828 | 1 186 | 103 930 | 774 |
| derrumbe_nivel3 | 2.61 | 4.38 | 61.87 | 2 108 | 410 | 235 668 | 760 |
| bandera_cantera | 3.19 | 4.29 | 12.81 | 5 255 | 1 983 | 108 058 | 779 |
| nivel5 | 2.47 | 4.07 | 73.08 | 4 660 | 270 | 1 656 688 | 768 |
| nivel3 | 2.46 | 3.89 | 34.53 | 3 842 | 420 | 864 128 | 699 |
| derrumbe_nivel5 | 2.45 | 3.76 | 70.99 | 3 481 | 361 | 863 714 | 762 |
| gameplay | 3.18 | 3.74 | 10.49 | 1 074 | 0 | 50 772 | 1804 |
| bruma | 2.77 | 3.52 | 10.07 | 6 207 | 3 | 853 445 | 812 |
| prueba | 1.89 | 2.80 | 46.24 | 4 237 | 0 | 34 218 | 600 |
| derrumbe_nivel4 | 2.15 | 2.74 | 27.53 | 2 507 | 0 | 15 592 | 1031 |
| nivel4 | 2.19 | 2.51 | 4.15 | 2 873 | 0 | 17 682 | 887 |
| tutorial | 1.84 | 2.28 | 5.48 | 1 009 | 0 | 21 144 | 563 |
| zombi_n3 | 1.50 | 2.04 | 6.76 | 944 | 20 | 23 318 | 672 |
| olas_bestiario | 1.08 | 1.98 | 7.57 | 323 | 0 | 2 728 | 483 |
| zombi_n2 | 1.27 | 1.97 | 6.42 | 1 373 | 24 | 174 790 | 966 |
| zombi_n4 | 1.28 | 1.97 | 9.95 | 1 726 | 24 | 9 424 | 719 |
| zombi_n6 | 1.35 | 1.79 | 8.43 | 2 129 | 24 | 357 548 | 859 |
| olas_estacion | 1.16 | 1.64 | 7.90 | 348 | 0 | 6 612 | 453 |
| zombi_n5 | 1.08 | 1.56 | 9.56 | 2 129 | 24 | 55 854 | 877 |
| zombi_n1 | 1.19 | 1.53 | 11.96 | 909 | 24 | 8 324 | 827 |
| zombi_n7 | 0.93 | 1.45 | 4.43 | 2 860 | 24 | 523 051 | 700 |
| moba | 1.00 | 1.40 | 3.49 | 118 | 0 | 21 844 | 340 |
| olas_playa | 0.93 | 1.34 | 11.22 | 363 | 0 | 7 872 | 534 |
| ambiente_temporal | 0.98 | 1.33 | 5.42 | 64 | 5 | 2 173 | 343 |
| olas_represa | 0.98 | 1.30 | 8.76 | 705 | 0 | 212 424 | 466 |
| ambiente_vias | 0.83 | 1.24 | 3.93 | 72 | 16 | 6 026 | 430 |
| moba_tarde | 1.00 | 1.24 | 3.74 | 65 | 0 | 7 720 | 362 |
| bestiario | 0.81 | 1.13 | 1.61 | 56 | 0 | 2 148 | 685 |
| galeria_vfx | 0.61 | 0.80 | 13.28 | 900 | 0 | 11 179 | 411 |
| secuencia_lancha | 0.58 | 0.73 | 2.47 | 80 | 31 | 3 006 | 444 |
| secuencia_moto | 0.53 | 0.70 | 10.87 | 78 | 26 | 4 498 | 547 |
| operacion_ciudad | 0.59 | 0.65 | 62.89 | 928 | 0 | 25 772 | 2953 |
| secuencia_artillero | 0.50 | 0.63 | 15.94 | 287 | 234 | 55 225 | 495 |
| operacion_ruta | 0.46 | 0.58 | 81.35 | 884 | 0 | 2 426 | 1224 |
| operacion_cuarteles | 0.50 | 0.56 | 13.16 | 5 792 | 0 | 2 941 470 | 2836 |
| menu | 0.41 | 0.48 | 4.03 | 53 | 0 | 2 996 | 422 |

## Operación contra la base (2ec99a9e / 7f3a03f2)
Método de sub08, 3 pasadas alternadas: `operacion` p50 5,51 → 5,42 ms, peor p95 10,32 → 9,98 ms. **Los cambios del día no la acercan al tope de 16 ms.** Las tres subescenas tampoco se mueven (p95 < 1 ms). El p95 de 15,45 ms que midió sub08 no lo reproduje; la base medida en su máquina ya daba 14,70.

Lo que más pesa (milisegundos propios por cuadro, con el profiler encendido, así que no suman contra el p50): `ShTr01_VegetacionVientoView.Update` 1,80 (viento en la vegetación), `WorldSimulationDriver.Update` 1,02, `WorldUiDirector.LateUpdate` 0,67, `SpBridgeHost.Update` 0,51. En memoria por cuadro: `SpBridgeHost.Update` 10 106 B, `Vigilante.PasarPorLotes` 5 910 B y `Application.CallLogCallback` 4 997 B.

## RTS: sube 30 % porque ahora pelea dentro del tramo medido
Método de sub08 con 10 pares: p50 2,97 → 3,85 ms (+30 %, sin solaparse), peor p95 4,31 → 8,38 ms. `TOT-REN-MEDIANA` quedaría **roja** en `rts`. Por bisección, entra con la fusión de sub15 `d82a43af` (antes: `e1aacd7d`). Mediana de 3 pasadas alternadas; «valores viejos» es el mismo commit con los tiempos y tamaños de ataque de la IA anteriores a `b8576160`:

| commit | p50 ms | p95 ms | unidades vivas |
|---|---|---|---|
| `e1aacd7d` (antes) | 3,09 | 4,29 | 48 |
| `d82a43af` | 3,93 | 7,42 | 51–52 |
| `d82a43af`, valores viejos | 3,39 | 5,09 | 55–58 |
| `7f3a03f2` | 4,05 | 6,84 | 50–51 |
| `7f3a03f2`, valores viejos | 3,59 | 6,75 | 54–58 |

`b8576160` adelanta el primer ataque NORMAL de 360 s a 240 s, y la escena se mide justo desde los 240 s: antes se medía sin combate. Eso explica unos dos tercios de la subida en `d82a43af`. Queda cerca de 0,3 ms (10 %), con más unidades vivas; no lo separé. No es un sistema que se haya vuelto más lento: se mide otro momento de la partida. Esa medición no tocó umbral ni base.

**Resuelto (28-12, regla del coordinador): base propia para `rts`.** Igual con igual, `2ec99a9e` con el primer ataque NORMAL forzado a 240 s contra `5cfcfb72`, 10 pares: p50 3,43 (3,31–3,54) → 3,85 ms (3,69–4,04), **+12 %**, dentro del +15 %; peor p95 7,55 → 6,97. Unidades vivas 45 → 51, con el mismo costo por unidad (0,076 → 0,075 ms): la diferencia es cuánto hay en pantalla. Límite: en la base forzada las olas siguen siendo de 14, así que puede pelear algo menos. La base de `rts` pasa a ser `7f3a03f2` (línea `# base_propia` de `rendimiento_base.tsv`, que `rendimiento.py` ahora lee). Antes medía la partida sin combate; ahora mide el primer ataque. El umbral es el mismo. Probado con `--escenas menu,rts`: cada una con su base, `rts` 3,94 → 3,82. El portón completo de rendimiento no se corrió.

## Refuerzos: materiales compartidos y buffers reusados (`f76349b9`)
Sirve a todos los modos sin que sus dueñas cambien nada: el arma y el marcador de cada soldado usan `SafeMaterial.Compartido(color)`; `WeaponBackRack` hornea el cuerpo en una malla y listas reusadas; `UnitLabelView.RegistrarTodas` no copia la lista de vivos cada vez.

| B/cuadro de sistemas nuevos (dos corridas) | antes (`ccd66001`) | después |
|---|---|---|
| bandera_rio | 1093 / 1800 | 962 / 971 |
| bandera_cantera | 1506 / 1202 | 879 / 1060 |
| rts | 406 / 1009 | 577 / 443 (no concluyente: varía demasiado) |

`porton.sh`: igual o mejor que la línea base (suite OK, coherencia 523 con 12 rojas conocidas, `COH-CTF-*` y `COH-RTS-*` en verde). La tabla versionada **no** se volvió a medir, así que las `TOT-REN-*` siguen mostrando las cifras anteriores; todas seguirían en rojo (tope 0).

**El reciclado de soldados caídos no se hizo.** En Dominio, bandera y RTS los caídos quedan a la vista y los aliados se pueden revivir: reusar uno cambia lo que se ve y el balance. Falta decidir qué cuerpos se pueden reusar, si alguno.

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

## Pruebas TOT-REN sobre 7f3a03f2
Rojas por basura: ocho. Tres mediciones del mismo commit; la columna «tabla» es la versionada, que es la que leen las pruebas.

| Prueba (TOT-REN-) | tabla B/cuadro | otras dos | Dueña | Qué asigna (por la pila) |
|---|---|---|---|---|
| BANDERA-CANTERA | 1983 | 1426 / 1291 | sub13 | `WeaponBackRack`, `UnitLabelView`, materiales de `SafeMaterial`, coberturas |
| BANDERA-RIO | 1186 | 1113 / 920 | sub13 | los mismos |
| RTS | 907 | 434 / 541 | sub15 | síntesis de sonidos (`GenericSfx`, `SfxSintetico*`), `WeaponBackRack` |
| SEC-ARTILLERO | 234 | 39 / 25 | sub16 | piezas de cada blanco (`KitDeEnemigo`) y sonido |
| SEC-LANCHA | 31 | 37 / 127 | sub16 | igual |
| SEC-MOTO | 26 | 27 / 28 | sub16 | igual |
| AMB-VIAS | 16 | 16 / 16 | sub12 | `LimitadorDeMezcla` (8 B) y eventos sueltos |
| AMB-TEMPORAL | 5 | 5 / 5 | sub12 | textos al cambiar |

El resto de las TOT-REN de escena quedó en verde, también BESTIARIO y OLAS-BESTIARIO. `TOT-REN-MEDIANA` figura NO VERIFICADA mientras no se corra `porton.sh --rendimiento` completo (hoy solo se corrió para Operación y RTS, más abajo). Con un tope de 0 B, cualquier sonido o pieza que se crea una vez en el tramo medido deja la prueba en rojo, y por eso la cifra cambia entre corridas.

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
