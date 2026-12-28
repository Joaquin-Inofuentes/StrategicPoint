# Rendimiento (sub06)

## Resumen en 10 palabras
Todo bajo 16 ms; quince medianas empeoran contra base.

## Estado al 2026-12-28 (lo vigente)
Máquina única: 4 núcleos, arranque `0952a73d`. CPU sin dibujar, Editor en Play: **no se afirman cuadros por segundo**. Todo lo que está más abajo bajo «Historial» es de mediciones anteriores y no se mezcla con esto.

### Tabla versionada (41 escenas, `0554c5c6` = coord-total `a3c2f72d`, 2026-12-28 21:22 UTC)
`gc_nuevos` = B por cuadro pedidos por sistemas nuevos. **De fábrica: Operación CON civiles.** Mediana de p50 0.99 veces la de la tabla de las 17:40 UTC (`f41ae561`), mismo arranque (mezcla de máquina y código). Todavía no incluye sub18 (efectos Mil/Vfx) ni la cuarta vuelta de sub27.

| Escena | p50 ms | p95 ms | máx ms | gc_nuevos B | pico B | recarga ms |
|---|---|---|---|---|---|---|
| operacion | 5.87 | 8.93 | 111.24 | 30 | 1290562 | 10205 |
| derrumbe_nivel3 | 2.56 | 5.64 | 51.02 | 36 | 863521 | 776 |
| rts | 3.58 | 5.38 | 110.33 | 54 | 697782 | 661 |
| dominio | 3.60 | 4.63 | 9.58 | 90 | 350865 | 867 |
| derrumbe_nivel5 | 2.43 | 4.39 | 72.91 | 35 | 863968 | 776 |
| nivel5 | 2.27 | 3.94 | 49.50 | 10 | 415784 | 677 |
| bandera_cantera | 2.91 | 3.78 | 10.78 | 88 | 23804 | 860 |
| gameplay | 3.10 | 3.63 | 10.24 | 1 | 50958 | 1621 |
| bandera_rio | 2.84 | 3.63 | 8.53 | 77 | 23091 | 869 |
| nivel3 | 2.37 | 3.62 | 23.93 | 2 | 15134 | 714 |
| nivel4 | 2.37 | 3.30 | 25.90 | 3 | 16520 | 824 |
| bruma | 2.41 | 3.20 | 29.59 | 56 | 227352 | 999 |
| derrumbe_nivel4 | 2.11 | 2.58 | 21.89 | 0 | 15782 | 924 |
| horda | 2.09 | 2.47 | 3.95 | 112 | 24772 | 1008 |
| tutorial | 1.75 | 2.38 | 4.67 | 0 | 14505 | 548 |
| prueba | 1.70 | 2.32 | 43.24 | 0 | 146552 | 570 |
| zombi_n3 | 1.47 | 1.84 | 11.07 | 0 | 22627 | 608 |
| olas_playa | 1.09 | 1.73 | 16.52 | 0 | 201028 | 454 |
| olas_bestiario | 1.35 | 1.68 | 9.01 | 6 | 28162 | 452 |
| zombi_n6 | 1.24 | 1.49 | 6.79 | 0 | 358815 | 707 |
| zombi_n4 | 1.24 | 1.46 | 7.61 | 0 | 267534 | 599 |
| olas_estacion | 1.26 | 1.46 | 12.89 | 22 | 6273 | 440 |
| ambiente_temporal | 1.09 | 1.41 | 5.01 | 29 | 2087 | 354 |
| zombi_n2 | 1.06 | 1.37 | 8.87 | 0 | 75538 | 751 |
| zombi_n1 | 1.09 | 1.35 | 8.44 | 0 | 2908 | 731 |
| zombi_n7 | 1.10 | 1.29 | 9.64 | 0 | 514894 | 640 |
| olas_represa | 1.00 | 1.23 | 12.55 | 0 | 45246 | 475 |
| zombi_n5 | 1.03 | 1.22 | 8.41 | 0 | 56418 | 703 |
| bestiario | 0.89 | 1.16 | 1.71 | 0 | 2148 | 585 |
| galeria_vfx | 0.74 | 1.16 | 53.99 | 20 | 11804 | 372 |
| moba | 0.91 | 1.15 | 9.81 | 1 | 22162 | 334 |
| moba_tarde | 0.92 | 1.15 | 2.81 | 0 | 7720 | 430 |
| ambiente_vias | 0.83 | 1.05 | 4.31 | 0 | 1583 | 503 |
| secuencia_lancha | 0.62 | 0.86 | 2.65 | 6 | 1600 | 457 |
| operacion_ciudad | 0.64 | 0.83 | 54.81 | 0 | 25772 | 2795 |
| secuencia_moto | 0.55 | 0.75 | 5.02 | 5 | 1640 | 504 |
| secuencia_artillero | 0.47 | 0.57 | 2.09 | 6 | 1753 | 508 |
| operacion_cuarteles | 0.50 | 0.57 | 11.56 | 0 | 5298 | 2467 |
| operacion_ruta | 0.47 | 0.53 | 11.56 | 0 | 2426 | 1116 |
| menu | 0.44 | 0.50 | 14.97 | 0 | 2996 | 421 |
| galerias | 0.32 | 0.45 | 9.93 | 0 | 3823 | 359 |

### Contra la base `2ec99a9e` (`porton.sh sub06r --rendimiento`, HEAD `8542c4c3`, anterior a la reserva de soldados)
36 de 36 escenas medidas en los dos; 19 repetidas con 10 pares. Cifras completas en `sub/sub06_base_vs_head.tsv`. La corrida se cortó una vez por el límite de 2 h de la sesión y se retomó con las pasadas terminadas (misma máquina y arranque).

**`TOT-REN-MEDIANA` roja** (p50 > base + 15 %); ningún p95 llega a 16 ms:

| escena | base ms | HEAD ms | subida |
|---|---|---|---|
| zombi_n2 | 0,80 | 1,19 | +49 % |
| olas_bestiario | 0,82 | 1,15 | +40 % |
| rts | 2,71 | 3,58 | +32 % |
| olas_playa | 0,80 | 1,03 | +29 % |
| galeria_vfx | 0,52 | 0,67 | +29 % |
| bestiario | 0,59 | 0,73 | +24 % |
| zombi_n7 / olas_represa | 0,80 | 0,97 | +21 % |
| ambiente_vias | 0,65 | 0,78 | +20 % |
| menu / ambiente_temporal | 0,32 / 0,79 | 0,38 / 0,94 | +19 % |
| zombi_n5 | 0,95 | 1,12 | +18 % |
| zombi_n1 / operacion_ruta | 0,92 / 0,36 | 1,08 / 0,42 | +17 % |
| zombi_n6 | 1,05 | 1,21 | +15 % |

No separé cuánto pone cada contenido nuevo (plaga, fauna, efectos y décor de Mil, civiles): es la diferencia total entre los dos commits. Salvo `rts`, son menos de 0,4 ms. `zombi_n3`, `olas_bestiario` y `galeria_vfx` se habían visto ruidosas antes (ver historial). No cambié el umbral ni la base.

### Operación, con y sin civiles (`0554c5c6`, forzados con `-civiles` / `-sinciviles`, pares alternados)
| pasada | civiles | p50 ms | p95 ms | máx ms |
|---|---|---|---|---|
| 1 | con (24) | 5.62 | 9.09 | 31.48 |
| 1 | sin | 5.55 | 8.93 | 30.50 |
| 2 | con (24) | 6.00 | 9.67 | 110.61 |
| 2 | sin | 4.89 | 7.27 | 106.30 |
| 3 | con (24) | 6.42 | 10.82 | 114.72 |
| 3 | sin | 5.34 | 8.64 | 30.40 |

Peor p95 de las seis: 10.82 ms (tope 16). sub25 midió 17,4–21,1 ms en otra máquina, antes de la limpieza. **Corrección:** una versión anterior daba 8,29 ms como «con civiles»; eran sin ellos.

### Tirón de efectos Mil: arreglado
Sobre `29d7fddc` había un cuadro de 230–280 ms (una vez) en nivel5, derrumbe 3 y 5, prueba y secuencia de artillero; sin efectos Mil daba 46–63 ms. Arreglado por sub23; sobre `88771d13` los peores cuadros son: derrumbe 3/4/5 60/24/71 ms, prueba 79, nivel5 56.

### Pruebas nuevas
- `TOT-REN-HORDA`: el modo Horda entra en las escenas medidas (p95 2,46 ms; pide 358 B/cuadro).
- `TOT-REN-BASURA-NUEVA`: basura de sistemas nuevos en escenas sin prueba propia. `gc_nuevos` ahora cuenta también `Vida`, `Mil`, `Galerias`, `Campana`, `Tropa` y `Horda`, así que las cifras no se comparan con las anteriores.
- `TOT-REN-MEDIANA-VERSIONADA`: falla si una medición nueva es más de 15 % y 0,5 ms peor que la tabla versionada (corrigiendo la velocidad de la máquina). **Hoy roja** en `nivel3` (2,82 contra 2,18 esperado) y `dominio` (3,21 contra 2,51). La base da 2,73 y 3,24 en esas dos, así que lo más probable es que sea la tabla, de una sola pasada, la que salió baja. **Límite de la prueba:** con una tabla de una pasada puede dar rojo sin regresión; para que sea firme la tabla debería ser la mediana de tres.

## Historial (mediciones anteriores)

### Qué se midió y qué no
- CPU sin dibujar, en el Editor en Play, batchmode, 4 núcleos, sin GPU. **No se afirman cuadros por segundo ni tiempos de un player compilado.**
- Por escena: 30 cuadros + adelanto, 300 de calentamiento, 600 de tiempo (profiler apagado) y 600 con profiler (basura y reparto).
- Bots jugando donde el modo tiene uno (zombis, olas, secuencias, catástrofes, MOBA, RTS, Dominio, bandera). En la campaña la escuadra se planta a 18 m del enemigo en modo dios; el tutorial no recibe órdenes, así que se mide casi quieto.
- `-nographics` en todas salvo cuatro: `dominio`, `bruma` y las dos de `bandera` con pantalla virtual (XVFB): con el dispositivo gráfico nulo Dominio tira el Editor (SIGSEGV en URP). En ambos casos `OnDemandRendering` saltea el dibujo; algo de URP sigue apareciendo en el profiler.
- Medir Operación con XVFB daba p95 38,66 ms: son partículas de GPU emuladas por software, no simulación. No se usa.
- No se midieron: `SC_Loading` (solo carga la siguiente) ni los modos de historia. El menú, la escena de prueba, la galería y las subescenas sueltas de Operación se miden quietos, sin nadie jugando.
- La medición tiene 41 filas: las escenas de la build (menos `SC_Loading`) más `moba_tarde`, `olas_bestiario` y los tres `derrumbe_*`.

### Cómo repetirlo
```
a=<lista de escenarios, sin dominio, bruma ni bandera_*>
Tools/Linux/unity_cola.sh rend -nographics -executeMethod SP.EditorTools.MedirEscenas.Correr -escenarios $a -salida Logs/rendimiento/x     # sin -quit
XVFB=1 Tools/Linux/unity_cola.sh rend2 -executeMethod SP.EditorTools.MedirEscenas.Correr -escenarios dominio,bruma,bandera_rio,bandera_cantera -salida Logs/rendimiento/x -versionar $(git rev-parse --short HEAD)
```
`-versionar` escribe `Docs/FASE_TOTAL/rendimiento_medicion.tsv`. Volver a medir una escena en la misma salida reemplaza su fila. `-perfilcarga si` anota además la recarga. Después de cada corrida: `git checkout -- Assets Registros ProjectSettings` (con lo propio ya commiteado).

**Por qué la medición está versionada:** una comprobación no puede depender de un archivo que no está en el repo. Las `TOT-REN-*` leen ese TSV (su primera línea dice commit y fecha) y `TOT-REN-COMPLETA` falla si una escena de la build no está. Límite: no detectan que el código cambió después de medir; hay que volver a medir al integrar.

### Re-medición parcial (ambiente y secuencias)
Las filas `ambiente_*` y `secuencia_*` del TSV se volvieron a medir después de quitar su basura por cuadro (`gc_nuevos` 0 en las cinco); el resto sigue siendo de `7f3a03f2`. La tabla de abajo es la medición anterior. Siguen pidiendo memoria `rts`, `bandera_rio` y `bandera_cantera`.

### Operación contra la base (2ec99a9e / 7f3a03f2)
Método de sub08, 3 pasadas alternadas: `operacion` p50 5,51 → 5,42 ms, peor p95 10,32 → 9,98 ms. **Los cambios del día no la acercan al tope de 16 ms.** Las tres subescenas tampoco se mueven (p95 < 1 ms). El p95 de 15,45 ms que midió sub08 no lo reproduje; la base medida en su máquina ya daba 14,70.

Lo que más pesa (milisegundos propios por cuadro, con el profiler encendido, así que no suman contra el p50): `ShTr01_VegetacionVientoView.Update` 1,80 (viento en la vegetación), `WorldSimulationDriver.Update` 1,02, `WorldUiDirector.LateUpdate` 0,67, `SpBridgeHost.Update` 0,51. En memoria por cuadro: `SpBridgeHost.Update` 10 106 B, `Vigilante.PasarPorLotes` 5 910 B y `Application.CallLogCallback` 4 997 B.

### RTS: sube 30 % porque ahora pelea dentro del tramo medido
Método de sub08 con 10 pares: p50 2,97 → 3,85 ms (+30 %, sin solaparse), peor p95 4,31 → 8,38 ms. `TOT-REN-MEDIANA` quedaría **roja** en `rts`. Por bisección, entra con la fusión de sub15 `d82a43af` (antes: `e1aacd7d`). Mediana de 3 pasadas alternadas; «valores viejos» es el mismo commit con los tiempos y tamaños de ataque de la IA anteriores a `b8576160`:

| commit | p50 ms | p95 ms | unidades vivas |
|---|---|---|---|
| `e1aacd7d` (antes) | 3,09 | 4,29 | 48 |
| `d82a43af` | 3,93 | 7,42 | 51–52 |
| `d82a43af`, valores viejos | 3,39 | 5,09 | 55–58 |
| `7f3a03f2` | 4,05 | 6,84 | 50–51 |
| `7f3a03f2`, valores viejos | 3,59 | 6,75 | 54–58 |

`b8576160` adelanta el primer ataque NORMAL de 360 s a 240 s, y la escena se mide justo desde los 240 s: antes se medía sin combate. Eso explica unos dos tercios de la subida en `d82a43af`. Queda cerca de 0,3 ms (10 %), con más unidades vivas; no lo separé. No es un sistema que se haya vuelto más lento: se mide otro momento de la partida. No cambié ni el umbral ni la base.

**Decisión del coordinador (28-12):** la base de `rts` no se rehace; `TOT-REN-MEDIANA` de `rts` queda para re-medir después de la unificación. Dato para entonces: igual con igual (`2ec99a9e` con el primer ataque NORMAL forzado a 240 s contra `5cfcfb72`, 10 pares) da p50 3,43 → 3,85 ms (+12 %), con 45 → 51 unidades vivas.

### Refuerzos: materiales compartidos y buffers reusados (`f76349b9`)
Sirve a todos los modos sin que sus dueñas cambien nada: el arma y el marcador de cada soldado usan `SafeMaterial.Compartido(color)`; `WeaponBackRack` hornea el cuerpo en una malla y listas reusadas; `UnitLabelView.RegistrarTodas` no copia la lista de vivos cada vez.

| B/cuadro de sistemas nuevos (dos corridas) | antes (`ccd66001`) | después |
|---|---|---|
| bandera_rio | 1093 / 1800 | 962 / 971 |
| bandera_cantera | 1506 / 1202 | 879 / 1060 |
| rts | 406 / 1009 | 577 / 443 (no concluyente: varía demasiado) |

`porton.sh`: igual o mejor que la línea base (suite OK, coherencia 523 con 12 rojas conocidas, `COH-CTF-*` y `COH-RTS-*` en verde). La tabla versionada **no** se volvió a medir, así que las `TOT-REN-*` siguen mostrando las cifras anteriores; todas seguirían en rojo (tope 0).

**El reciclado de soldados caídos no se hizo.** En Dominio, bandera y RTS los caídos quedan a la vista y los aliados se pueden revivir: reusar uno cambia lo que se ve y el balance. Falta decidir qué cuerpos se pueden reusar, si alguno.

### Arreglos (medidos antes de fusionar la base)
| Arreglo | Medido antes → después |
|---|---|
| Fragmentador: cortes sobre buffers fijos | Operación, cuadro con más basura 6 914 444 → 1 238 116 B |
| Mira con punto y anillo creados al armar el HUD | Nivel 5, cuadro con más basura 4 197 076 → 864 578 B; desaparece el cuadro de 69,6 ms en `PID.AimUi` |
| Minimapa del MOBA sin clonar y a 10 Hz | MOBA, media 119 338 → 26 929 B por cuadro |

### Pendiente (medido, sin arreglar)
1. **Picos de física** en niveles 3 a 5: `PxScene.simulate` de 220–250 ms en un cuadro (máx. del cuadro 284 ms en nivel 3, 162 en nivel 4). No sé la causa.
2. **Granada:** `Fragmentador.Romper` y el rehacer de navegación siguen dando cuadros de 50–150 ms en Operación con profiler.
3. **855 KB una vez por nivel** en `AiBrain.Tick` (dentro de `WorldSimulationDriver`). Probé reservar el heap de A* al armar la grilla y no cambió nada; lo revertí.
4. **Grilla de `NavService` en Operación:** 398×398 nodos (algún collider estira el área a ±400 m) y `OperacionDirector` la invalida en los cambios de fase: se rehace entera en juego (visto un cuadro con 60 ms en `OverlapBoxNonAlloc`). Los derrumbes ya no la rehacen (A01).
5. **Basura continua en campaña:** `SpBridgeHost.Update` 10 KB/cuadro y `Vigilante.PasarPorLotes` (`AjustesDeNivelNov08`: `FindObjectsByType<Transform>` de toda la escena en cada cambio de fase, 1,2 MB) en Operación.
6. **Carga de Operación:** en la recarga con profiler (14,3 s): `sceneLoaded` 2,4 s, `GameplaySceneBootstrap.Start` más de 2 s, `OperacionDirector.Start` 0,8 s.
7. **Para la sesión principal:** `HudMoba.Refrescar` arma todos sus textos cada cuadro (guardar el último valor y asignar solo si cambia); `RtsDirector.Update` pide ~10 KB/cuadro (sin desglosar) y `RtsHud.LateUpdate` ~840 B.

### Cómo se cuenta la basura de «sistemas nuevos»
Todo pedido de memoria cuya pila de llamadas pasa por `Moba`, `Rts`, `Estandarte`, `Historia`, `Bestiario`, `Ambiente`, `Secuencias` o `Vfx`. **Hasta el commit 2492ec06 se contaba de menos** (se atribuía por el método del cuadro: se escapaban el `Update` que la bandera hereda de Dominio y todo lo que corría bajo mi bot). Las secuencias y el ambiente daban 0 B sin ser cierto; las cifras de arriba no se comparan con las anteriores.

### Pruebas TOT-REN sobre 7f3a03f2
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

### Picos de física tras un derrumbe (arreglados)
**Causa:** no eran los escombros. El primer derrumbe pide rehacer el NavMesh; el rehorneado ocupaba los 4 hilos y `PxScene.simulate` esperaba su turno. Con todas las colisiones apagadas el pico seguía; pausando el rehorneado desaparecía. Mi explicación anterior («trozos contra el terreno») era errónea: apagar el terreno quitaba el pico porque abarata el rehorneado y cambia el combate.

**Arreglo:** `NavMeshViva.HilosDeHorneado = 1`. Los escombros no cambian (no toqué su código, por eso no hay capturas). La malla tarda algo más en estar lista (hasta 0,59 s frente a 0,37 s).

| Peor cuadro | Todos los hilos | Un hilo |
|---|---|---|
| derrumbe nivel 3 / 4 / 5 | 283 / 115 / 246 ms | 58 / 26 / 54 ms |
| nivel 3 / 4 | 202 / 129 ms | 24 / 15 ms |

Pruebas: `TOT-REN-PICO-N3/4/5` (peor cuadro ≤ 100 ms) y `TOT-REN-PICO-HILOS`. **Una excepción:** en una corrida completa `derrumbe_nivel4` marcó 269 ms; en tres corridas aisladas (24 ms) y en la completa siguiente (25 ms) no se repitió, y no sé qué fue. Repetido después 10 veces seguidas con la máquina libre: peor cuadro 22,7–26,7 ms; no apareció (queda como no explicado).

### Los tres avisos de TOT-REN-MEDIANA: ruido, no regresión
Base `2ec99a9e` (en un worktree) contra HEAD, misma máquina, 10 pares alternados, mediana de `ms_p50`:

| escenario | base | HEAD | diferencia | p50 mínimo–máximo (base / HEAD) | falso rojo con 3 / 10 corridas |
|---|---|---|---|---|---|
| zombi_n3 | 1,015 | 1,055 | +4 % | 0,95–1,52 / 0,87–1,18 | 3 % / 0,1 % |
| olas_bestiario | 0,85 | 0,805 | −5 % | 0,73–1,07 / 0,71–1,19 | 18 % / 6 % |
| galeria_vfx | 0,51 | 0,53 | +4 % | 0,48–0,80 / 0,48–0,69 | 12 % / 4 % |

El p95 más alto fue 2,07 ms (tope 16). La última columna es un remuestreo de esos 20 valores: probabilidad de superar +15 % sin que nada haya cambiado.

**Método de `porton.sh --rendimiento` (sub08, `9a760f2e`):** usa la misma herramienta y el mismo cronometrado, así que mide lo mismo. No corrí su script entero. Tenía un defecto: la copia de `MedirEscenas` de HEAD no compilaba en el commit base (arreglado). **Propuesta, sin tocar el umbral:** hoy decide con la mediana de 3 `p50`; para las escenas sospechosas, usar la mediana de 10 y alternar quién corre primero. Es la misma estadística y el mismo +15 %, con más muestras: baja los falsos rojos y no esconde una regresión mayor que el umbral.

**«Repositorio sucio» por `P_Soldier_Base.prefab`:** lo reescribe la suite (`HeadlessTestRunner.RunAll` → `BuildAndSaveSoldierPrefab()`). Desde `2dd8069a` (sub08) lo respalda y restaura; en `672916c9` suite, coherencia completa y ChecksTotal lo dejan igual. Queda un hueco: si la suite termina por una excepción, no restaura.

### Operación (para sub20, solo medido)
- Grilla 398×398: el suelo `Mundo/Ground` mide 780×780 m. Se rehace entera en cada `NavService.Invalidate` (`OperacionDirector.cs:697,780,824`, `Infiltrar:131`, `Puestos:290`, `Atrincherar:79,137`).
- Carga ~11 s: `sceneLoaded` 2,4 s, `GameplaySceneBootstrap.Start` más de 2 s, `OperacionDirector.Start` 0,8 s.
Las últimas corridas dieron p95 10,5 a 14,6 ms (antes 11,6 a 16,3). La base cambió entretanto y no puedo atribuir la mejora a un cambio concreto. La basura de `SpBridgeHost` y `Vigilante` y la carga de ~11 s siguen sin tocar.

### Lo que pedía la auditoría A02
- **MOBA con más de 300 unidades:** no aplica igual desde el MOBA nuevo (3 contra 3); máximo visto 77 unidades, p95 1,06–1,28 ms.
- **Bestiario sin pool:** supervivencia con bestiario, p95 0,91 ms, pico de basura 193 KB. No medí olas altas.
- **Rehorneos del NavMesh:** entre 0 y 2 por cada 10 s de juego (tabla). No medí cuánto tarda cada uno.
