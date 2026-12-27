# sub02 · dificultad adaptativa (rama claude/sub02-dda-modos)

Detalle y mediciones: `Docs/FASE_TOTAL/dda.md`. Propio: `S/Adaptativa/`.

## Enganches en archivos de otros módulos (para resolver conflictos)

| Archivo (bajo S/) | Qué | Por qué |
|---|---|---|
| `Moba/SimMoba.cs` | campo `Palancas`; 1 línea en `Danar`; 1 en la reaparición (`Matar`) | palancas de daño y ayuda (null = sin cambios) |
| `Moba/BotMoba.cs` | 1 línea en `Paso`, 1 en `Apuntar` | reacción y puntería de los bots rivales (Ceniza) |
| `Moba/JuegoMoba.cs` | 1 línea en `Empezar`: `MedibleMoba.Enganchar(Sim, Yo)` | registro y palancas |
| `Player/MunicionPickup.cs` | `ProbabilidadDeSoltarAhora` y su uso | palanca de munición en campaña |
| `Player/PedidoDeCuracion.cs` | `CuracionPorSegundoDe` x Ayuda (solo bando jugador) | palanca de botiquines en campaña |
| `Core/DificultadAdaptativa.cs` | `RelojDeLaOla` (pruebas), `Maximo` 1,6 → 1,4 | medir la ola sin Play; tope nuevo |
| `Zombis/Olas/ArenaDeOlas.cs` | `Bot(i)`; intervalo de aparición / Agresividad | bots de habilidad fija; ritmo de tandas |
| `Zombis/Olas/BotDeOlas.cs` | habilidad en campos públicos (mismos valores por defecto) y `Retroceso` (0 por defecto) | novato/medio/experto |

`SimMoba` usa `SP.Adaptativa.IPalancasDeRival`; si el MOBA cambia, lo único que conoce su interior es `S/Adaptativa/MedibleMoba.cs`.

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

## Verificado (sobre claude/coord-total 1a7bbe92 fusionada)

- Coherencia completa: 332 OK y 2 fallas, `TOT-DDA-ACERCA` y `TOT-DDA-BANDA` (umbrales del plan sin cambiar; medición en `dda.md`). Antes de sub02 pasaban sobre el modelo propio.
- Suite `HeadlessTestRunner.RunAll`: pasa.
- `TOT-DDA-` juega 50 partidas de olas: suma 2–3 min a `CorrerTodos`.
- Aparte: `COH-NIV-N3-05` deja `AiBrain.IAPausada`, coberturas y zonas puestas para las pruebas siguientes.
