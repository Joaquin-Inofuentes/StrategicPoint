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

## Tercera vuelta: controlador nuevo (con claude/coord-total 1258985c)

Detalle y tabla en `dda.md`. Señales adelantadas, subida lenta y solo tras respiro, endurecer menos que ayudar, ayuda por reposición, avisos y puntería enemiga, nivel entre capítulos, `t=` en tiempo de juego, ADAPT en Dominio. `Moba/JuegoMoba.cs` sigue sin enganche.

## Cuarta vuelta: ayuda que llega (A06-02, sobre claude/coord-total 7f3a03f2)

Reposición de la escuadra, cantidad en los asaltos, bajada más rápida y aviso en pantalla; tabla limpia en `dda.md`. La adaptativa sigue apagada de fábrica: BANDA y JUSTA no pasan.

Enganche nuevo en otro módulo: `Niveles/Asalto.cs`, en `Tick` (cantidad por oleada = `Adaptacion.Escalar`; apagada no cambia nada).

## Verificado (cuarta vuelta, sobre claude/coord-total 7f3a03f2)

- Coherencia completa: 499 OK y 13 fallas. Mías: `TOT-DDA-BANDA` y `TOT-DDA-JUSTA` (Dominio). Ajenas: `TOT-BES-RESPUESTA` y 10 `TOT-REN-*` (leen una medición guardada; no las toqué ni volví a medir rendimiento).
- Suite `HeadlessTestRunner.RunAll`: pasa. `verificar_estatico.py`: pasa.
- ACERCA, BANDA y JUSTA leen `dda_campana.tsv` (180 partidas, cada combinación en su proceso).
- El aviso en pantalla y la reposición se probaron en batch (`TOT-DDA-REPOSICION` y el calibrador), no mirando una partida con ventana. No medí el costo por cuadro con la adaptativa prendida.

## Quinta vuelta (sobre claude/coord-total 29d7fddc)

Dominio 0/10 era el calibrador (la partida terminaba al caer el manejado). CONVERGE, CAMBIO y CALMA juegan olas reales; la cantidad ya no cambia en plena ola (A06-11). Tabla nueva en `dda.md`.

Enganches nuevos en otros módulos (generador propio para los sonidos, que consumían el azar de la partida):

| Archivo (bajo S/) | Qué |
|---|---|
| `Presentation/AudioDirector.cs` | `AzarDeSonido`; `NextPitch` lo usa |
| `Presentation/GenericSfx.cs` | variante del clip |
| `Presentation/AmbienteDeBioma.cs` | `Entre()` con `AzarDeSonido` |
| `Presentation/SonidosDeOperacion.cs` | `src.time` |

### Verificado (quinta vuelta)

- Coherencia completa: 585 OK y 8 fallas. Mías: `TOT-DDA-BANDA` y `TOT-DDA-CONVERGE`. Ajenas: `TOT-BES-RESPUESTA`, `TOT-TUT-02B` y 4 `TOT-REN-*`; no las toqué.
- Suite `HeadlessTestRunner.RunAll`: pasa.
- `verificar_estatico.py`: **falla** por 1 meta huérfano, `Scripts/Vida/Civiles/Vista/Esqueletos.meta`. Viene así en coord-total (carpeta sin archivos en git); no es mío y no lo toqué.
- Sin verificar: partida con ventana y costo por cuadro con la adaptativa prendida.
