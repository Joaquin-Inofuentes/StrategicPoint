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
