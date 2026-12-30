# Rendimiento (sub06)

## Resumen en 10 palabras
Todo bajo 16 ms; dieciséis medianas empeoran contra base.

## Estado al 2026-12-29 (lo vigente)
Máquina única: 4 núcleos, arranque `0952a73d`. CPU sin dibujar, Editor en Play: **no se afirman cuadros por segundo**. Todo lo que está más abajo bajo «Historial» es de mediciones anteriores y no se mezcla con esto.

### Tabla versionada (45 escenas, `258080e4` = coord-total `57d5ef12` congelada, 2026-12-29 02:18 UTC)
`gc_nuevos` = B por cuadro pedidos por sistemas nuevos. Arranque de máquina `c9891c69`: no comparar con cifras de otros arranques. `zombi_n*` es Sal Negra con escuadra; `libreta_*`, el arranque de una misión de La Libreta por mapa. La tabla se armó en tres corridas por las dos caídas de abajo.

| Escena | p50 ms | p95 ms | máx ms | gc_nuevos B | pico B | recarga ms |
|---|---|---|---|---|---|---|
| rts | 5.26 | 12.02 | 97.44 | 53 | 268718 | 761 |
| operacion | 7.12 | 10.85 | 36.04 | 1 | 1283200 | 10943 |
| derrumbe_nivel3 | 3.39 | 7.24 | 48.93 | 5 | 863781 | 779 |
| bandera_cantera | 4.40 | 6.63 | 19.77 | 39 | 23318 | 1188 |
| derrumbe_nivel5 | 3.15 | 6.58 | 60.62 | 4 | 863060 | 787 |
| dominio | 4.42 | 5.67 | 13.60 | 303 | 997168 | 977 |
| gameplay | 4.40 | 5.51 | 12.22 | 1 | 50946 | 1792 |
| nivel5 | 3.21 | 5.22 | 66.23 | 5 | 417384 | 916 |
| zombi_n3 | 3.69 | 5.12 | 37.10 | 5 | 20194 | 952 |
| bandera_rio | 3.99 | 5.03 | 14.27 | 42 | 27086 | 1146 |
| bruma | 3.60 | 4.72 | 33.43 | 29 | 59955 | 1007 |
| derrumbe_nivel4 | 2.96 | 4.65 | 25.31 | 0 | 25365 | 879 |
| nivel3 | 2.79 | 4.62 | 28.97 | 0 | 15280 | 820 |
| zombi_n6 | 2.98 | 4.28 | 12.13 | 28 | 571644 | 831 |
| zombi_n2 | 3.17 | 4.26 | 5.72 | 19 | 33168 | 1061 |
| nivel4 | 3.12 | 4.17 | 27.57 | 0 | 16728 | 920 |
| zombi_n1 | 2.81 | 3.96 | 5.64 | 12 | 161588 | 1066 |
| libreta_dominiobruma | 2.68 | 3.72 | 26.45 | 1 | 534194 | 906 |
| zombi_n5 | 2.78 | 3.54 | 6.33 | 9 | 572614 | 861 |
| zombi_n7 | 2.67 | 3.42 | 9.38 | 14 | 571812 | 774 |
| zombi_n4 | 2.50 | 3.40 | 8.89 | 12 | 162124 | 773 |
| horda | 2.85 | 3.39 | 5.10 | 87 | 15434 | 872 |
| prueba | 2.35 | 3.33 | 43.38 | 0 | 585522 | 599 |
| libreta_bandera_cantera | 2.80 | 3.32 | 7.96 | 1 | 14610 | 813 |
| libreta_dominio | 2.74 | 3.31 | 8.58 | 1 | 21829 | 955 |
| libreta_bandera_rio | 2.71 | 3.13 | 5.22 | 1 | 14779 | 757 |
| tutorial | 2.20 | 2.70 | 6.08 | 0 | 14100 | 605 |
| olas_estacion | 1.55 | 2.22 | 10.15 | 0 | 6223 | 496 |
| olas_bestiario | 1.57 | 2.15 | 5.03 | 617 | 375229 | 477 |
| olas_playa | 1.31 | 1.92 | 12.63 | 0 | 6298 | 490 |
| galeria_vfx | 1.00 | 1.62 | 74.51 | 0 | 12112 | 392 |
| ambiente_temporal | 1.29 | 1.61 | 5.30 | 0 | 2064 | 364 |
| olas_represa | 1.23 | 1.60 | 12.78 | 0 | 6704 | 446 |
| bestiario | 1.15 | 1.54 | 2.07 | 0 | 2148 | 518 |
| moba | 1.14 | 1.41 | 3.40 | 0 | 21844 | 346 |
| moba_tarde | 1.06 | 1.34 | 11.19 | 0 | 7580 | 412 |
| ambiente_vias | 0.91 | 1.28 | 4.05 | 0 | 2064 | 389 |
| secuencia_lancha | 0.80 | 1.08 | 3.18 | 0 | 498 | 440 |
| operacion_ciudad | 0.86 | 1.04 | 14.04 | 0 | 25772 | 2373 |
| operacion_cuarteles | 0.70 | 0.93 | 63.32 | 0 | 481714 | 2110 |
| menu | 0.56 | 0.86 | 9.30 | 0 | 3567 | 413 |
| galerias | 0.45 | 0.80 | 3.41 | 0 | 4409 | 362 |
| secuencia_moto | 0.58 | 0.77 | 4.80 | 6 | 2642 | 495 |
| secuencia_artillero | 0.54 | 0.73 | 25.28 | 0 | 1600 | 389 |
| operacion_ruta | 0.53 | 0.63 | 12.27 | 0 | 2426 | 1019 |

### Contra la base `2ec99a9e` (`porton.sh sub06r4 --rendimiento`, HEAD `2d25c99b` = unión final, 2026-12-29)
36 de 36 escenas medidas en base y HEAD, 22 repetidas completas (10 pares de 600 cuadros). Todas con p95 < 16 ms (peor: `rts`, 10,94). Números en `sub/sub06_base_vs_head.tsv`.

`TOT-REN-MEDIANA` **roja en 16 escenas** (tope +15 % de p50):

| escena | base p50 | HEAD p50 | cambio | HEAD p95 |
|---|---|---|---|---|
| zombi_n1 | 1.23 | 2.57 | +109 % | 4.36 |
| zombi_n2 | 1.21 | 2.96 | +145 % | 4.98 |
| zombi_n3 | 1.32 | 3.33 | +152 % | 4.67 |
| zombi_n4 | 1.50 | 2.67 | +78 % | 4.93 |
| zombi_n5 | 1.23 | 2.76 | +124 % | 4.65 |
| zombi_n6 | 1.40 | 2.85 | +104 % | 4.07 |
| zombi_n7 | 1.08 | 2.63 | +144 % | 5.20 |
| olas_playa | 1.02 | 1.32 | +29 % | 2.56 |
| olas_represa | 1.04 | 1.25 | +20 % | 2.43 |
| rts | 3.83 | 4.85 | +27 % | 10.94 |
| ambiente_vias | 0.92 | 1.09 | +18 % | 1.63 |
| ambiente_temporal | 1.09 | 1.28 | +17 % | 1.88 |
| bestiario | 0.94 | 1.19 | +27 % | 1.89 |
| olas_bestiario | 1.02 | 1.27 | +25 % | 2.46 |
| menu | 0.45 | 0.54 | +20 % | 0.85 |
| galeria_vfx | 0.76 | 0.95 | +25 % | 1.81 |

- `zombi_n1..n7` **no son comparables igual con igual**: en HEAD son los capítulos de Sal Negra con escuadra (`Escenarios.Nuevos.cs`, que no se copia a la base); la base mide la escena zombi anterior. La subida es contenido nuevo más lo que haya de costo, y esta medición no separa las dos cosas.
- En las otras 9 la causa no está investigada.
- `TOT-REN-MEDIANA-VERSIONADA` roja en una: `nivel3`, p50 3,88 ms contra 2,69 esperado (la tabla versionada es de una sola pasada, `258080e4`). Contra la base en la misma corrida `nivel3` da +7 %.

### Operación, con y sin civiles (`258080e4`, pares alternados)
| par | civiles | p50 ms | p95 ms | máx ms |
|---|---|---|---|---|
| 1 | con (12) | 7.30 | 11.95 | 130.75 |
| 1 | sin | 7.96 | 12.23 | 135.94 |
| 2 | con (12) | 8.61 | 13.16 | 35.63 |
| 2 | sin | 7.46 | 12.79 | 50.20 |
| 3 | con (12) | 8.97 | 13.64 | 57.98 |
| 3 | sin | 7.88 | 12.44 | 38.23 |

Ninguna pasa de 16 ms de p95. Las dos variantes se solapan: el costo de los 12 civiles no se distingue del ruido.

### El Editor se cae tras tres capítulos de Sal Negra seguidos
Dos de dos veces, `SIGSEGV` al abrir el cuarto capítulo en el mismo proceso (`zombi_n4` después de 1–3, y `zombi_n7` después de 4–6). No sé la causa ni si pasa en un player. `rendimiento.py` ahora retoma las escenas que faltan y anota cada caída como FALLA.

Sobre `2d25c99b` (unión final) **sigue pasando y más seguido**: 12 pasadas HEAD terminaron con exit 139 (signo 11) entre las rondas largas 3 y 10, algunas al abrir el 2.º capítulo seguido; ninguna pasada base cayó. La salida final del portón no las lista (solo cuenta las de su última ejecución). `rendimiento.py` abre ahora un Editor por capítulo de Sal Negra (`93c734d0`); con eso se completó la ronda 10 sin caídas. Las rondas 1 a 9 se midieron antes de ese cambio. Es un rodeo de la medición, no un arreglo: la caída sigue sin causa conocida y solo se vio en el Editor.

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
