# sub08 · suite y coherencia en verde

## Antes / después (principal `4a18fe5c` incluida)
| | Antes | Después |
|---|---|---|
| Suite `HeadlessTestRunner.RunAll` | FALLO, 4 fallas (exit 1) | OK (exit 0) |
| Coherencia, 264 comprobaciones | 2 fallas | las mismas 2 |
| `ChecksTotal.CorrerTodos` | no existía | 7 de 7 `TOT-DDA-*` OK |
| Errores de compilación C# | 0 | 0 |

Quedan `COH-AMB-06` (sub12, clima) y `COH-BES-12` (sub14, bestiario): por indicación del coordinador no las toqué. Línea base: `sub08_linea_base.md`.

## Causas y arreglos (archivos ajenos o compartidos, para resolver conflictos)
| Falla | Archivo (dueña) | Cambio |
|---|---|---|
| `Resources.Load` directo | `Historia/EscenaDeHistoria.cs` (sub17), 1 línea; `Ambiente/Peligros/KitDeAmbiente.cs` (sub12), 1 línea | pasan por `RecursosCache.Cargar` |
| Búsquedas globales 41/39 y 1 reintento por cuadro | `Historia/DirectorDeHistoria.cs` (sub17), 2 líneas | `MainMenuController.Activo` y `GuiaDeNivel.Actual` |
| (idem) | `Presentation/MainMenuController.cs` (compartido), +7 | `Activo` con reinicio de estático, y `BotonJugar` |
| `Transform.Find` por nombre | `Historia/DiarioDeHistoria.cs` (sub17), `Rts/MenuRts.cs` (sub15), `Secuencias/MenuDeSecuencias.cs` (sub16) | guardan la referencia al botón y a la ventana |
| (idem) | `Secuencias/MenuDeSecuencias.cs` | `Agregar` recibe JUGAR como 3.er parámetro opcional |
| (idem) | `Historia/Editor/CapturasDeHistoria.cs` (sub17), 1 línea | pasa JUGAR a `Agregar` |
| (idem) | `Estandarte/BanderaDirector.cs` (sub13), 1 línea; `Dominio/DominioHud.cs` (sub20), 2 líneas | propiedad `BarraDelMarcador` en vez de `Find("Barra")` |

## Prueba mal planteada (cambiada, con evidencia)
`HeadlessTestRunner.BusquedasGlobales.cs`: el patrón de "Transform.Find por nombre" contaba también `List<T>.Find(x => ...)`.
Medido: 157 coincidencias, de las cuales 8 eran lambdas (`Rts/RtsAuto.cs` 3, `Rts/RtsControles.cs` 2, `Moba/AutoPartidaMoba.cs` 1,
`Vfx/VfxSeguidos.cs` 1, `Operacion/OperacionDirector.Mando.cs` 1). Esta última ya estaba en `70047be2`, dentro del cupo de 144.
Ahora se excluyen las lambdas y el cupo baja de 144 a 143 (la base contada igual): no queda más floja.

## Corredor TOT
`S/Editor/ChecksTotal.cs`: corre las `[Coherencia("TOT-...")]` donde estén, `-tot PREFIJO` filtra, escribe `Logs/total_checks.tsv`.

## Advertencias de compilación
`suite1.log`: 266 advertencias C# distintas. Ninguna cae en un archivo creado después de `70047be2` ni en una línea cambiada desde entonces (git blame).

## Vistos, sin arreglar
- Primer arranque con `Library` vacía: se reescriben `SC_Blockout_01..05` y `SC_Simulacion` (binarias). El log muestra `Unknown error occurred while loading` para las seis justo después de importar, sin ningún script del proyecto en la traza. **No determiné la causa.** Se revierten con `git checkout`.
- Las corridas ensucian `M_Op_Texto.mat` y `LiberationSans SDF.asset` (revertidos, no versionados).
- `verificar_estatico.py`: 2 `meta-huerfano` (`Assets/Resources.meta`, `Assets/Validacion.meta`) en este checkout.
- `unity_cola.sh`: Unity borra `Temp/` al salir, así que `Temp/suite_result.txt` y `coherencia_result.txt` no sobreviven; leer `Logs/cola/<etiqueta>.log`.

## Sin verificar
No probé en player ni con gráficos los menús tocados (RTS, misiones en vehículo, diario) ni la voz y radio de la historia: solo compilación, suite y coherencia.

## Auditoría A02 (leída de `claude/coord-total`)
| Id | Estado en esta rama |
|---|---|
| A02-82 (suite en rojo) | **Arreglado y medido** sobre `4a18fe5c`: `suite2.log`, exit 0; Transform.Find 143/143, búsquedas globales 39/39, reintentos 0/0, sin `Resources.Load` directo. Ningún cupo subió. No medido sobre la integración de `coord-total` |
| A02-01 (sin `ChecksTotal` ni pruebas `TOT-*`) | **Parcial**: el corredor y `Logs/total_checks.tsv` existen y corren las 7 `TOT-DDA-*`. Las pruebas `TOT-*` de los demás módulos son de sus sesiones. Usa el atributo `[Coherencia]`, no un `[Total]` como dice el plan §4 |

## Segunda vuelta (sobre `claude/coord-total`)
Medido con `Tools/Linux/porton.sh porton4`: 0 errores CS, suite OK, coherencia 290 con 0 fallas, `ChecksTotal` 21 con 0, repositorio sin cambios. `verificar_estatico.py`: 0 hallazgos.

### Por qué correr Unity ensuciaba el repositorio
| Qué se ensuciaba | Causa | Arreglo |
|---|---|---|
| `SC_Blockout_01..05`, `SC_Simulacion` (primer arranque) | Estaban **rotas en git desde su primer commit**: un `CRLF`→`LF` sobre binarios les quitó 15–17 bytes. Unity no podía cargarlas (0 objetos) y las reescribía vacías | Blockout regeneradas con `BlockoutScenesBuilder`. `SC_Simulacion` apartada como `.unity.roto~` (no tiene generador) |
| `M_Op_Texto.mat` | `OperacionTextoMundo` escribía la textura dinámica de la fuente en el material versionado | jugando usa una copia; en el editor, bloque de propiedades |
| `LiberationSans SDF.asset` | formato viejo que TMP actualizaba al cargarlo | guardada en el formato actual |

Comprobado con `Library` vacía: el primer arranque deja `git status` limpio. `porton.sh` comprueba que suite y coherencia también (el primer arranque no, porque exige borrar `Library`).

### Para el usuario
- **`SC_Simulacion`**: si en su PC abre bien, conviene volver a subir esa copia (junto con su `.meta`) y borrar los `.roto~`.
- **`Terrains/TerrainData_Fondo.asset` también está roto** (faltan 6 bytes): el terreno lejano no carga en un clon. No lo toqué; lo marqué binario en `.gitattributes`. Hace falta su copia sana o regenerarlo con `FondoDelMundoBuilder` sobre `SC_Gameplay`.
- Las Blockout regeneradas salen del generador: si tenían retoques a mano, esos solo pueden estar en su PC.

### Capturas (`SP.EditorTools.CapturasDeMenus`, Play bajo Xvfb, miradas una por una)
- Menú principal: **CATÁSTROFES tapaba al botón del MOBA**. Sub11 lo arregló a la vez moviendo su botón; queda su arreglo, más `TOT-INT-MENU` sobre el menú real.
- RTS y misiones en vehículo: ventanas completas, una sola aunque el botón se pulse dos veces. El diario devuelve siempre el mismo botón.
- Dominio y bandera: HUD completo; en bandera la barra de Dominio queda oculta.
- Entrar en Play además reescribe `Post_DitherEffect.mat` y tres `M_Vestido_Marco_*.mat` (no lo hacen suite ni coherencia): sin arreglar.
- Menú final (con el arreglo de sub11) capturado de nuevo: los seis botones de modo se ven enteros.

## Recuperación de los binarios rotos: NO se pudo
Faltan bytes (17 en `SC_Simulacion`, 6 en `TerrainData_Fondo`). Buscado y sin copia sana:
- **Git**: tras `fetch` de las 24 ramas y las referencias de PR (1103 commits), una sola versión de `SC_Simulacion` y una de `TerrainData_Fondo`, las dos rotas. Las Blockout tienen dos versiones viejas, también rotas.
- **`My project.rar`**: no contiene `Assets/` (trae `Library`, `Builds`, `Docs`, registros). Ningún archivo coincide por nombre ni por tamaño.
- No intenté reconstruir los `\r` a mano: formato 23 sin documentar, `binary2text` no viene en la instalación, y habría que adivinar posiciones.

`SC_Simulacion` sigue apartada como `.unity.roto~` (nada borrado). No se volvió a poner en la compilación: nunca estuvo.

**Blockout originales contra regeneradas** (solo se pueden comparar las cadenas, las originales no cargan): difieren textos de HUD (`SPACE`→`ESPACIO`, `1,00`→`1.00`) y colores; no vi nombres de objetos que falten o sobren. Posiciones: sin comparar.

**Otros dañados:** de 29 archivos serializados binarios versionados, solo esos dos.

### Qué tiene que hacer el usuario (en su PC, **en este orden**)
1. **Antes de hacer `git pull`**, copiar fuera del proyecto: `Assets/_Project/Scenes/SC_Simulacion.unity` y `.meta`, `Assets/_Project/Terrains/TerrainData_Fondo.asset` y `.meta`, y las `SC_Blockout_0*.unity`. El `pull` renombra la primera y reemplaza las Blockout.
2. `git pull` (trae el `.gitattributes` que impide la conversión).
3. Copiar de vuelta `SC_Simulacion` (y `.meta`) y el terreno; borrar los dos `.roto~`.
4. Comprobar en Unity que abren con contenido; recién entonces `git add` y commit.

Si sus copias también están rotas: el terreno se regenera con `FondoDelMundoBuilder` sobre `SC_Gameplay`, y la simulación se rehace como copia de `SC_Gameplay` con la misión desactivada más `SimulacionBatallaBootstrap` (así la describe el commit `e5c2bb31`).

## Última medición
`porton5`: 0 errores CS, suite OK, coherencia 306 con 0 fallas, `ChecksTotal` 30 con 0. Marcó "repositorio sucio" solo por el `.meta` de la prueba recién creada, ya versionado. La coherencia pasó de ~2 a ~10 minutos tras la última integración.

## Tercera vuelta: portón
| Pedido | Qué quedó | Medido |
|---|---|---|
| Rojas conocidas | `linea_base.tsv`: `clave, id, dueña, commit`. Falla solo una roja **no** listada o pruebas que desaparecen; avisa si una listada ya pasa | `porton7`: OK con `TOT-BES-RESPUESTA` (sub14) |
| `SesionLog` | el bloque de 5 s se corta si cambia la escena; `COH-LOG-01/02` reproducen la `MissingReferenceException` sin el guardia | rojo → verde |
| Estado entre pruebas | `GuardaDeEstado`: reinicia los registros estáticos antes de cada prueba; la que deja cambiado `IAPausada`, `timeScale`, modo dios, regeneración o dificultad falla con su nombre (`COH-GUARDA-01`) | ninguna de las actuales deja un interruptor cambiado; 59 dejan coberturas/actores (línea `[Estado]` del log). No reproduje que `COH-NIV-N3-05` deje `IAPausada` |
| Rápida / completa | `porton.sh <et> --rapido` saltea las de `coherencia_lentas.txt` (32) y `ChecksTotal`; sin opción corren todas | rápida **234 s**; completa **1362 s** (coherencia 826 s) |

Para el integrador: la rápida **no** corre las 32 lentas (entre ellas la evaluación D1–D4 del bestiario y las partidas MOBA y de vehículos); un cambio en esos módulos solo se ve en la completa. Al agregar una prueba de más de 3 s, sumarla a la lista. `COH-MOBA-08` sola tarda ~5 minutos: si su dueña la acorta, la completa baja mucho.

La suite además reescribía `P_Soldier_Base.prefab` (campo nuevo `CuerpoDeGoap`): ahora lo respalda y restaura.

## A08-01 (presupuesto §13, primer renglón)
**Antes:** `TOT-REN-MEDIANA` comparaba la medición de HEAD contra `rendimiento_base.tsv`, medida por sub06 en otro contenedor. En este, 34 de 36 escenas daban más de +15 % (razón mediana 1,37, `sub08_rendimiento_rend1.tsv`), incluido el menú; y sin medir de nuevo, pasaba comparando un archivo contra su propia copia.

**Ahora:** `porton.sh <et> --rendimiento` mide la base (`2ec99a9e`) y HEAD en la misma máquina y corrida, con la misma `MedirEscenas`. 3 pares de 200 cuadros; las escenas con más de +10 % o p95 > 16 ms se repiten con 10 pares de 600, alternando quién va primero (idea y tasas de falsa roja de sub06: 3 %, 18 % y 12 % con 3 pares; 0,1 %, 6 % y 4 % con 10). Sin medición fresca del commit actual, la prueba da roja `NO VERIFICADA`.

**Por qué no es más floja:** mismos umbrales (mediana ≤ base +15 %, p95 ≤ 16 ms); el p95 es el peor de todas las pasadas; hay más muestras; ya no puede pasar sin medir.

**Resultado** (HEAD `305eb201`, `sub08_rendimiento_rendfinal.tsv`): 36 de 36 escenas, `TOT-REN-MEDIANA` verde. La que más sube es `nivel3`, +8 %. p95 más alto: `operacion`, 15,45 ms (margen de 0,55 ms). Repetidas con 10 pares: `operacion`, `zombi_n3`, `zombi_n5`, `bestiario`; quedaron entre -4 % y -1 %.

**Límites:** tardó unas 2 h 20 min y el límite de 2 h de la sesión la cortó una vez; se reanudó sobre los mismos commits. Las otras 32 escenas tienen 3 pasadas cortas. La base es `2ec99a9e`, no E0 (nunca se midió). No cubre cambios posteriores a `305eb201`. En la corrida completa del portón la prueba sigue roja a propósito (borra la medición), así que **debe seguir en `linea_base.tsv`**.

Otros arreglos de esta vuelta: la primera corrida cayó con SIGSEGV en Dominio y mi paso no lo marcaba (ahora dos tandas y falla si cae); la medición ensuciaba materiales y `Registros/` (ahora los devuelve); `--guardar` duplicaba cada roja como `SIN-DUEÑA`.

Totales medidos en `porton8`: coherencia 445, `ChecksTotal` 150, 16 rojas, todas listadas con dueña.

## Portón: «repositorio sucio» (sobre `coord-total` 7f3a03f2)
- **Causa:** `COH-CTF-04` juega en Play y Unity guardaba 7 materiales de `Materials/Vestido/` (cargados con la escena; `CtfNoGuardarMateriales` corría antes de abrirla). Con esa prueba sola: 7 archivos modificados y la prueba en verde.
- **Arreglo** (archivo de Estandarte, `ChecksCoherencia.BanderaEnPlay.cs`): respalda los `.mat` de `Assets/` antes del tramo en Play y los devuelve al cerrar; lo anota como `[Ensucia]` en el log.
- **Quién ensucia:** `RastroDeArchivos` compara disco y materiales marcados antes y después de cada prueba; el portón lista `archivo <- responsable` (o la etapa, si fue fuera de una prueba).
- `RunAll` restaura sus generados (incluido `P_Soldier_Base.prefab`) también si sale por excepción; esa rama no la probé provocando una.
- **Medido:** `porton.sh rastro2`: PORTON OK, «sin cambios nuevos», suite OK, coherencia 511 (13 rojas listadas), `ChecksTotal` 164 (13).
- **Intermitente, de sub12:** `TOT-AMB-COSTO-OLEADA` salió roja en `rastro1` (tornado, mediana de p95 0,309 ms; tope 0,3) y verde en `rastro2`. No está en la línea base ni toqué el tope.
- sub20 habló de 60 archivos; reproduje 7 (hay 30 materiales en esa carpeta).

## A12: tutoriales jugados (A05-08) y pruebas del plan que faltaban (A02-01)
**Tutoriales.** `TOT-TUT-02` (estado puesto a mano) **no cambió**. Se suma `TOT-TUT-02B`: exige que `JugarTutoriales` haya cumplido jugando cada paso de 8 modos sobre el commit actual; sin eso da `NO VERIFICADA`. El portón completo juega antes de la coherencia (~5 min). La rápida no juega y saltea la prueba (`coherencia_lentas.txt`). `COH-TUT-JUGADO` prueba la comparación.
- Medido antes de cablearlo: 51 de 51 pasos en 275 s; `vias` cumple los 7.
- **Unificación:** RTS y bandera quedan fuera de `TOT-TUT-02B` (Dominio no tiene tutorial). Sus filas en `sub07_jugado.tsv` son las anteriores, sin volver a jugar.

**De las 7 que faltaban:**
| Prueba | Estado |
|---|---|
| `TOT-GOAP-SINPLAN` | escrita: meta imposible da «sin plan» dentro del tope de 256 nodos; el agente suelta el plan y sigue la IA de siempre |
| `TOT-MOBA-ORIGINAL` | escrita: nombres y carriles iguales a `originalidad_moba.txt` (revisados en A03/A10). No juzga originalidad: hace que un nombre nuevo quede rojo hasta que una auditoría lo revise |
| `TOT-INT-VIA` | escrita: 6 héroes sobre las vías, 3 semillas; sin piloto arrolla 6, con piloto NORMAL y DIFICIL arrolla 0. No cubre FACIL (no cuida la vía a propósito) |
| `TOT-INT-CABEZA`, `-VIENTO`, `-MODOS`, `-AVISOS` | **unificación**: dependen de `Enemigos/` (y `-MODOS` además de Dominio). Sin escribir |
- Medido sobre `21f71f9a`: portón completo OK (2289 s; 51 pasos jugados, `TOT-TUT-02B` verde) y `--rapido` OK (654 s), los dos sin ensuciar el repositorio.
