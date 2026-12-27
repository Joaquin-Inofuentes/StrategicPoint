# sub07 · tutoriales de los modos nuevos

## Qué hace
"Primeros pasos" (4 a 7 pasos) para Cruce de Vías (MOBA), RTS, bandera, moto, lancha, helicóptero, playa de maniobras, temporal,
bestiario (pantalla + olas) y polígono. Cada paso avanza por estado real del juego. Cartel chico contra un borde, se salta con
RETROCESO (o clic), se guarda (`sp_tutmodo_<id>`) y se reactiva en Configuraciones > TUTORIALES DE MODOS. No sale en bots ni
autoplay. Código: `S/Tutorial/Modos/`. El polígono se engancha desde `ModoBestiario` (sin líneas nuevas en archivos ajenos).

## Segunda vuelta (reglas nuevas de cada modo)
- MOBA reescrito: moverse, habilidad, tren, convoy, rango (Ctrl+1), relevo (Tab), torre. Quitados golpe final y compra.
- Moto: vado, rampa y tornado. Helicóptero: tren blindado y rival. Lancha y disparo: minas, oleaje y recalentado en el texto.
- Temporal: resguardo y ojo del huracán. Bandera: rótulo SUYA. Polígono: tutorial nuevo de 4 pasos.

## Cómo se prueba
1. **Jugado en Play** (lo que demuestra que los pasos se pueden cumplir):
   `XVFB=1 Tools/Linux/unity_cola.sh tutjugar -executeMethod SP.EditorTools.JugarTutoriales.Jugar -tutjugar [-tutsolo id,id]`.
   Informe `Logs/tut_jugar.tsv`; copia de la última corrida en `sub07_jugado.tsv`: 62 de 62 pasos, 10 modos.
2. **Rápida, sin Play**: `ChecksTotal.CorrerTodos -tot TOT-TUT`. `TOT-TUT-02` pone el estado a mano (regala recursos, da la obra
   por hecha, quita vida, teletransporta, adelanta el tren) salvo en los vehículos: mira que cada condición se encienda, **no** que
   se pueda cumplir jugando. Su nombre lo dice.
- Capturas: `XVFB=1 ... CapturarTutoriales.Jugar -tutcaptura Docs/FASE_TOTAL/sub/sub07_capturas`.
  El modo bandera reescribe materiales y el minimapa: devolverlos con `git checkout`.

## Qué hace el jugador automático de la prueba jugada
No escribe vida, recursos, posiciones ni avance de obras. El reloj va a 0,1 s por cuadro (más rápido que el real) y no se dibuja.
| Modo | Con qué juega |
|---|---|
| MOBA | órdenes, habilidades, rango y relevo del jugador; para la torre, el bot del módulo en su héroe |
| RTS | selección, órdenes y teclas del panel; para romper la base, la IA del módulo (dificultad FÁCIL) |
| Bandera | camina, compra y ordena; para robar y anotar, el piloto de bandera del módulo |
| Vehículos | `Pilotar` del módulo; fuerza a moverse, tirar o no tirar según el paso |
| Clima | `BotAmbiente`; camina hasta el resguardo |
| Bestiario y polígono | botones de la pantalla y `BotDeOlas`; en el polígono apunta y dispara |
Límites: ninguna persona lo jugó; que el bot lo cumpla no dice que sea claro ni cómodo. Pasos largos para una persona: la torre del
MOBA (658 s de juego desde el paso anterior), romper la base en RTS (cerca de 280 s) y la barcaza (262 s). No son límite de tiempo:
el cartel espera.

## Enganches en archivos de otros (para fusionar)
| Archivo (en `S/`) | Cambio |
|---|---|
| `Moba/JuegoMoba.cs` | 1 línea al final de `Empezar` |
| `Rts/RtsControles.cs` | 1 línea al final de `Iniciar` |
| `Estandarte/BanderaDirector.cs` | 1 línea en `Start`, tras `Desplegar()` |
| `Secuencias/Secuencia.cs` | método virtual `MostrarPrimerosPasos` y su llamada en `Start` |
| `Secuencias/Mision{Moto,Lancha,Artillero}.cs` | 1 línea cada uno (override) |
| `Ambiente/Demo/NivelAmbiente.cs` | método virtual y su llamada en `Start` |
| `Ambiente/Demo/Nivel{Vias,Temporal}.cs` | 1 línea cada uno (override) |
| `Bestiario/PantallaDeBestiario.cs` | 1 línea en `Abrir` |
| `Zombis/Olas/ArenaDeOlas.cs` | 1 línea al final de `Preparar` |
| `UI/PanelAjustesExtra.cs` | 2 líneas (preparar y refrescar el botón) |
| `UI/LayoutDeAjustes.cs` | `"TutorialesDeModos"` en la lista de botones de INTERFAZ |

## Verificado sobre `claude/coord-total` 8e066223
Suite: exit 0. Coherencia: 429 OK, 15 FALLA (la cantidad que la línea base da como rojas conocidas; son `TOT-REN-*`, `TOT-DDA-*`
y `TOT-BES-RESPUESTA`). Jugado en Play: 62 de 62. Lancha y helicóptero jugados también con `Secuencias/` de sub16 (e4e9637e):
13 de 13 pasos.
