# sub14 · bestiario (rama `claude/sub14-bestiario`)

## Conteo oficial (PLAN_FASE_TOTAL §5.2, R13)
**111 de 112 tipos pasan D1–D4; 1 variante** (`globo`: se revienta solo y su defensa no se nota). `TOT-BES-*` en verde. Lo escribe
`TOT-BES-CONTEO` en `Resources/Bestiario/conteo.txt`, que lee el menú.

- D1: difiere en 2 o más de las 5 casillas. D4: máscaras 64×64, lectura estricta.
- D2: cada rasgo tiene que cambiar su medida declarada (`MedidasDeRasgo`).
- D3: dos bots caminan la misma ronda a 5 m/s y disparan de frente; el que responde suma solo las jugadas declaradas por la ficha
  (`ManiobrasDeModulo`). «Fuego directo»: 0 de 112 (tope 15 %). El bot y el umbral no se tocaron desde la medición de 83.

**Cómo subió de 83 a 111, para el auditor:** para cada mecánica se **buscó por programa** la jugada que más baja el daño en la arena de D3 y
se reescribió el consejo de la ficha para que diga esa jugada (83 → 110); `centinela` cambió de ataque. La respuesta está elegida contra la
misma arena que la mide. Control: con distancias que no se usaron para elegir (5, 12 y 18 m) pasaban 107 de 112 (medido antes del cambio de
`centinela`). Varias jugadas buenas son «mantené distancia»: conviene revisar si son consejos con gracia, no solo que funcionen.
Si el bot de referencia retrocede al ser encarado, la cifra baja mucho (con las jugadas viejas, 39; no re-medido).

**Historia de la cifra:** 55 → 84 → 107 → 112 → 90 (A04-10) → 95 → 111 → 82 (D3 declarado) → 83 → 111.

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
