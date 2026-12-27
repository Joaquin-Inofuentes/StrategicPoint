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
