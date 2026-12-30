# sub14 · bestiario (rama `claude/sub14-bestiario`)

## Conteo oficial (PLAN_FASE_TOTAL §5.2, R13)
**105 de 112 tipos pasan D1–D4 en la cuarta validación; 7 variantes. Son más de cien. `TOT-BES-RESPUESTA` sigue en rojo (3 tipos).**
Lo escribe `TOT-BES-CONTEO` en `Resources/Bestiario/conteo.txt`, que lee el menú.

| Ronda | Arenas de validación | Resultado | Qué pasó después |
|---|---|---|---|
| 2 | 6, 11, 17 m, semilla 41 | 100 | pasó a selección |
| 3 | 5, 12, 15 m, semilla 97 | **88** | 12 cambios elegidos con 3–9–16 y 6–11–17; no generalizaron. Pasó a selección |
| 4 | 4, 10, 18 m, semilla 173 | **105** | oficial; después de medirla no se tocó ningún dato |

- Cada validación quedó commiteada antes de medirla (`df16abae`, `24a9ebc7`) y los cambios de la ronda 4, antes de la medición.
- Selección final: los tres juegos vistos; cada tipo cambiado pasa D2 en los tres y deja 70 % del daño o menos en cada uno (`BuscarVariantes`,
  en `ChecksCoherencia.BestiarioBusqueda.cs`). Cambios: 12 en la ronda 3 y 24 en la 4, casi todos de una casilla. D1 y D4 sin choques.
- **Límite de la cifra:** depende de las arenas. Entre la ronda 3 y la 4 los diseños cambiaron y el juego de arenas también; 88 y 105 no
  son comparables, y otra validación podría dar otro número. `antena` queda con 71 % del daño en selección (pasa la prueba, sin margen).
- D3 no pasan: `toro` (628 contra 570), `pulpo` (168 contra 208), `chimenea` (1600 contra 1660). D2 no se nota: `compas`, `anguila`,
  `libelula` (movimiento) y `babosa` (defensa). «Fuego directo» 0 de 112.
- D3: dos bots caminan la misma ronda a 5 m/s y disparan de frente; el que responde suma solo las jugadas de la ficha.
- Tabla por tipo: `sub14_respuestas.md`.

**Consejos:** sin recetas numéricas; cuando una ficha pide a quién tirar primero, ya no dice además «dejalo para el final». Quedan frases
repetidas en algunas fichas. Prueba en el Polígono real con entrada de jugador simulada (`ChecksCoherencia.PruebaDeConsejos`, 10 al azar,
30 s): 9 con menos daño siguiendo el consejo y 1 sin daño en ninguno (`sub14_capturas/consejos10.jpg`). Es un jugador simulado, no una persona,
y la escuadra estaba apartada.

**Historia de la cifra:** 55 → 84 → 107 → 112 → 90 → 95 → 111 → 82 → 83 → 111 (selección) → 100 (validación 2) → 88 (validación 3) → 105 (validación 4).

## Quinta validación (arenas 4,5, 8 y 13,5 m, semilla 251): **99 de 112. `TOT-BES-RESPUESTA` sigue en rojo (tendido, anguila, antena)**
- Sobre 282cf6cf. La 173 pasó a selección porque `toro`, `pulpo` y `chimenea` se habían visto ahí. La nueva quedó commiteada antes de medirla (`26c179aa`); después no se tocó nada.
- Cambios, elegidos solo con las cuatro arenas vistas: la embestida fija el rumbo a mitad del aviso; el salto, en el último cuarto; los clavados giran a 40°/s; el grito de la chimenea baja de 13 a 8,25 m (la ficha dice «mantené distancia», 9 m). Este último valor se fijó después de medir, por `COH-BES-05` (tiene que llegar a 8 m); al volver a medir, el conteo no cambió.
- Misma validación con el código anterior: 96 de 112 y 6 fallas de D3 (toro, tendido, anguila, pulpo, antena, ariete). Las 3 que quedan fallan igual con y sin el cambio.
- D2 no se nota en 11 tipos (movimiento o defensa), idénticos con el código anterior: depende de las arenas. El 105 de la ronda 4 y este 99 no son comparables.
- En las arenas vistas quedan sobre el 75 %: cerbero (semilla 0), chimenea (41), toro y antena (97).

## Qué cambió en el juego
- Señas grandes por movimiento, ataque, defensa y habilidad (`Senas.cs`). No hay chasis nuevos: siguen 14 cuerpos base.
- Todo ataque avisa 0,8 s o más (zarpa, drena, topetazo, ráfaga, zarpazo defensivo, explota, metralla, implosión, charcos y fuego).
- Rayo y cable no atraviesan paredes; el grito queda apuntado en la segunda mitad del aviso; la regeneración ya no pisa el mordisco.
- Topes: 6 bestias vivas, 1 o 2 por tipo, 32 peligros. Bestias y dibujos de peligros se reusan.
- Polígono: botón «ENFRENTARLO EN EL POLIGONO» (arena sin olas, ficha en pantalla). Campaña: botón «EN LA CAMPAÑA» (apagado de fábrica).
- «Hinchado» → «Levadura»; «El Patriarca de Sal» → «El Primer Turno».

## Hallazgos de las auditorías
| Id | Estado | Con qué / por qué |
|---|---|---|
| A02-07, -08, -09, A03-02, -11 | arreglado | `TOT-BES-FIRMA/RASGO/RESPUESTA/SILUETA/CONTEO` |
| A03-01 | parcial | El número oficial existe y es el del menú, pero son 95, menos de 100 |
| A04-10 | arreglado | Medida declarada por rasgo (`MedidasDeRasgo`) |
| D3 «respuesta declarada» (adelanto del auditor) | arreglado | Jugadas por ficha y tope del 15 %; la medición no pasa en todos |
| A02-10 | parcial | Olas, Sal Negra, polígono, Dominio y campaña de soldados (`COH-BES-18/19`). MOBA: neutrales por `NeutralesDelMoba` (`COH-BES-20`, solo números y cuerpo). Falta RTS |
| A02-11 | sigue | Los 23 enemigos anteriores no están en el catálogo (112 fichas propias) |
| A02-12 | parcial | Hay respuesta, voz y tope por ficha. Vida y velocidad salen de la silueta; no hay `costoDeDirector` |
| A02-13 | arreglado | `TOT-BES-AVISO` |
| A02-14, A03-14 | arreglado | `TOT-BES-RESPUESTA` |
| A02-15 | arreglado | `TOT-BES-TOPE` |
| A02-16 | parcial | Bestias y peligros reusados; las voces siguen con `PlayClipAtPoint`; basura por cuadro sin medir |
| A02-18 | arreglado | Contador propio para la regeneración (sin prueba aparte) |
| A02-19 | parcial | Todos los daños avisan 0,8 s; los peligros no tienen sonido propio |
| A02-20 | arreglado | `COH-BES-07`, `COH-BES-12` |
| A02-21 | parcial | `COH-BES-06` ahora retira; la de voces sigue siendo por fórmula |
| A02-22 | parcial | Título en mayúsculas y `Por(id)` quitado; quedan voseos con tilde en los textos |
| A02-79 | no aplica aquí | Réplica del bestiario: la hizo sub03 |
| A03-07 | arreglado | Dos nombres cambiados. «La Novia Blanca», «Lloron» y «Chillon» quedan: son arquetipos, no nombres tomados |
| A03-13 | sigue | Las 14 familias siguen siendo de infectados |
| §5.4 Polígono | arreglado | `TOT-BES-POLIGONO` y `sub14_capturas/poligono.jpg` |

## Ola que no terminaba (aviso de sub18)
`COH-BES-17`: con la escuadra invulnerable, los 112 se pueden matar en la arena. Había 6 que cavan frenados por las barricadas estando
enterrados (no se les puede tirar) y la Novia Blanca, oculta, que los bots ignoraban. Se prueban de a uno: combinaciones no.

## Dominio y campaña de soldados (`NeutralesDeBestiario.cs`, apagado por defecto)
Botón «EN DOMINIO Y CAMPAÑA DE SOLDADOS». Tope 2, neutrales. Cada soldado cercano tiene una sombra de superviviente; hornea su propia malla
de navegación. Límites: la IA de los soldados **no las busca**, las explosiones no les hacen daño, no dan puntos ni botín y no se jugó.

## MOBA y RTS
- MOBA: `NeutralesDelMoba.cs` usa la interfaz de sub11 desde mi carpeta, con el mismo interruptor apagado. No se jugó una partida.
- RTS: queda para el final (pedido del coordinador). Hace falta de sub15 los puntos de campamento y que sus unidades las tomen por blanco.

## Archivos ajenos o compartidos (enganches mínimos)
- `Zombis/Infectado.cs`: `AlturaDeBlanco` y `Renumerar`.
- `Zombis/Olas/ArenaDeOlas.cs`: topes, reserva y polígono. `BotDeOlas.cs`: altura de blanco, `Ignorable`, polígono. `MenuDeOlas.cs`: apaga el polígono.
- `Zombis/BotZombi.cs`: altura de blanco. `Zombis/NivelZombi.cs`: una línea para la campaña.
- `Combat/Projectile.cs` (compartido): una línea, `NeutralesDeBestiario.Bala`; sin neutrales devuelve false.
- `Zombis/Vision.cs`: los soldados tampoco tapan la línea de vista.
- `COH-BES-11` (propia): la metralla ya no pega al instante; ahora comprueba que avisa y después pega (R10).
- `COH-BES-15` pasó a llamarse `TOT-BES-CONTEO`.

## Sin verificar
Nada se jugó a mano (polígono, campaña, desfile en Play, sonidos, equilibrio con los avisos más largos). Campaña probada solo en el
capítulo 1. Sin GPU.

## Auditoría A05
- A05-01 (ola trabada): arreglado. `AntiTrabas.cs` (a los 15 s sin que cambie ninguna vida trae a la vista al que falta; al 4.º intento lo
  retira) y los voladores no se alejan del piso de la arena. `COH-BES-21` (10 semillas × 6 olas, ola más larga 50 s, 1 rescate) y
  `COH-BES-22`. No reproduje la traba original antes de arreglarla. Enganche: una línea en `ArenaDeOlas`.
- Dificultad del capítulo 1: medido con 10 corridas aisladas por lado. Sin bestiario: 10/10 completados, 133 s, 1,9 caídas, 1 derrota.
  Con bestiario (tope 1): 10/10, 128 s, 1,9 caídas, 0 derrotas. Sin más ajustes.
- A05-10: es el D3 rehecho (arriba).
- Corrección: antes anoté que el capítulo 1 sin bestiario se trababa con las semillas 1–3. Era mi diagnóstico (partidas seguidas en un
  mismo proceso); aisladas, todas completan. No es un problema de sub19.

La hoja de siluetas de las pruebas va a `Logs/`; la versionada se regenera con `-executeMethod SP.EditorTools.BuilderBestiario.Hoja`.

## Ajustes guardados (pedido de sub04)
`BestiarioEnCampana.Activo` y `NeutralesDeBestiario.Activo` se guardan en `PlayerPrefs` (`sp_bestiario_en_sal_negra`,
`sp_bestiario_en_soldados`), apagados de fábrica; la copia en memoria se relee al entrar a jugar (R4).

## COH-BES-19 inestable (aviso del coordinador)
Causa: las bestias neutrales podían aparecer detrás de una pared (camino de navegación parcial) y quedarse contra ella; y **qué** bicho salía y
**dónde** dependía del orden de `ActorRegistry`, que depende de cómo Unity numeró los objetos en esa corrida. Según el orden, tardaba más de
los 60 s de la prueba. No era un interruptor heredado (la prueba ya corre aislada).
Arreglo: aparecen solo donde ven al soldado, y se sortea sobre los soldados ordenados por posición. La prueba limpia navegación, enemigos,
peligros, reserva, adaptativa, sesión, modo dios y ajustes de daño, usa pasos fijos y exige 10 sorteos por escena (antes 1).
Margen: el más lento tarda 48 s de 60 (`atado` en `SC_Blockout_01`, sorteo 1).
`porton.sh --rapido`: COH-BES-18/19 en verde; falla solo por `TOT-AMB-COSTO-OLEADA` (de sub12, medida de tiempo, no listada). `-coh COH-`:
296 OK, 0 fallas. No llegué a reproducir la falla en una corrida completa: reproduje el mecanismo variando el sorteo (2 de 16 a 48–52 s).

## Sonido del desfile (verificado en el ejecutable, commit b3dd3270)
Grabado de nuevo con `piloto.sh desfile 150`: -23,4 LUFS integrados, pico -12,6 dB, silencios solo entre filas (las voces suenan), 0 excepciones.
El mudo (-91 dB) que midió sub21 no se reprodujo en este ejecutable; no sé la causa en el suyo (se grabó acá con PulseAudio y salida nula).
