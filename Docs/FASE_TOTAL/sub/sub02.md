# sub02 · dificultad adaptativa (rama claude/sub02-dda-modos)

Detalle y mediciones: `Docs/FASE_TOTAL/dda.md`. Propio: `S/Adaptativa/`.

**La adaptativa viene APAGADA POR DEFECTO** (coordinador, segunda revisión): ACERCA y BANDA quedan rojas a nombre de sub02 hasta que pasen con datos reales.

## Enganches en archivos de otros módulos (para resolver conflictos)

| Archivo (bajo S/) | Qué | Por qué |
|---|---|---|
| `Moba/SimMoba.cs` | campo `Palancas`; 1 línea en `Danar`; 1 en la reaparición (`Matar`) | palancas de daño y ayuda (null = sin cambios) |
| `Moba/BotMoba.cs` | 1 línea en `Paso`, 1 en `Apuntar` | reacción y puntería de los bots rivales (Ceniza) |
| `Player/MunicionPickup.cs` | `ProbabilidadDeSoltarAhora` y su uso | palanca de munición en campaña |
| `Player/PedidoDeCuracion.cs` | `CuracionPorSegundoDe` x Ayuda (solo bando jugador) | palanca de botiquines en campaña |
| `Core/DificultadAdaptativa.cs` | `RelojDeLaOla` (pruebas), `Maximo` 1,6 → 1,4 | medir la ola sin Play; tope nuevo |
| `Zombis/Olas/ArenaDeOlas.cs` | `Bot(i)`; intervalo de aparición / Agresividad | bots de habilidad fija; ritmo de tandas |
| `Zombis/Olas/BotDeOlas.cs` | habilidad en campos públicos (mismos valores por defecto) y `Retroceso` (0 por defecto) | novato/medio/experto |

`SimMoba` usa `SP.Adaptativa.IPalancasDeRival`; si el MOBA cambia, lo conocen `S/Adaptativa/MedibleMoba.cs` (lectura y relevos) y `S/Adaptativa/EngancheMoba.cs` (engancha cada partida nueva). `JuegoMoba.cs` ya no tiene enganche.

## Enganches agregados después

| Archivo (bajo S/) | Qué |
|---|---|
| `Secuencias/Secuencia.cs` | `MedibleSecuencia.Enganchar(this)` en `Armar`; daño, ritmo, puntería y duración del aviso por las palancas; campo `Blanco.DuracionDeAviso` |
| `Core/DificultadAdaptativa.cs` | la ola no usa `Time.time` en batch |

## Auditoría A02 (hallazgos de la adaptativa)

| Id | Estado | Con qué / por qué |
|---|---|---|
| A02-32 | arreglado | ACERCA/BANDA/ESTABLE/JUSTA juegan olas reales con bots; el modelo propio se borró. ACERCA y BANDA quedan en rojo |
| A02-33 | arreglado | `TOT-DDA-MODOS` y `TOT-DDA-MOBA` |
| A02-34 | arreglado en batch; la ola sigue fuera de ESTABLE a propósito | `TOT-DDA-OLA` (justificación en `dda.md`) |
| A02-35 | arreglado | `TOT-DDA-APAGADA-PARTIDA`: dos olas con la misma semilla, idénticas, y daño x1 |
| A02-36 | arreglado en parte | el medidor corre sin gráficos (`Paso`); sigue sin engancharse a `WorldSimulationDriver` (es de A02-02) |
| A02-37 | arreglado | `TOT-DDA-CALMA` |
| A02-38 | arreglado en parte | el ajuste se recuerda; el CSV se sigue escribiendo en el hilo principal (una línea cada 10 s), ahora sin cortar por permisos |

## Verificado (con claude/coord-total 916adb40 fusionada, commit 8812f555)

- Coherencia completa: 371 OK y 2 fallas, `TOT-DDA-ACERCA` y `TOT-DDA-BANDA` (umbrales del plan sin cambiar; propuesta en `dda.md`, sección "Umbrales").
- Suite `HeadlessTestRunner.RunAll`: pasa.
- ACERCA, BANDA y JUSTA leen `dda_campana.tsv` (180 partidas, medidas antes de traer el MOBA nuevo); ESTABLE juega 30 partidas de olas.
- El enganche del MOBA se probó en el Editor (`TOT-DDA-MOBA`), no en una partida en Play.
- Aparte: `COH-NIV-N3-05` deja `AiBrain.IAPausada`, coberturas y zonas puestas para las pruebas siguientes.
