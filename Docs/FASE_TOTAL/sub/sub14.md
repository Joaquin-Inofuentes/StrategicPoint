# sub14 · bestiario (rama `claude/sub14-bestiario`)

## Conteo medido (PLAN_FASE_TOTAL §5.2, R13)
**112 de 112 tipos pasan D1–D4; 0 variantes.** Lo escribe `TOT-BES-CONTEO` en `Resources/Bestiario/conteo.txt`, que lee el menú.
Para INT: `Docs/FASE_TOTAL/ESTADO.md` no existe en esta rama; el número a copiar es este. Son combinaciones de 58 mecánicas base, no 112
mecánicas únicas. Hoja de siluetas: `Docs/FASE_TOTAL/bestiario_siluetas.png`.

**Cómo se llegó, para el auditor:** la primera medición dio 55; corregida la arena de medición (obstáculos fuera de la malla, sin horda,
muy corta, tope de crías), 84; con señas visibles por módulo y arreglos del juego, 107. El resto se logró **cambiando mecánicas de los
tipos que fallaban y volviendo a medir** (ver `git log -p enemigos.txt`). Ningún umbral se aflojó y D4 quedó más estricto, pero el catálogo
está ajustado contra estas pruebas: conviene revisar que la arena de D2/D3 sea razonable.

- D1: difiere en 2 o más de las 5 casillas. D2: cada casilla no común cambia el combate (ablación). Arena: 3 iguales + 2 salados, barricada
  y columna, tirador quieto o de ronda, y una pasada donde los 3 caen a los 6 s.
- D3: bot que aplica la respuesta declarada contra bot quieto de frente, 3 distancias. Contra el cable incluye «un compañero lo suelta».
- D4: máscaras 64×64, lectura estricta (basta **una** vista por encima de 0,80 con altura a menos de 1,3×).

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
| A02-07, -08, -09, A03-01, -02, -11 | arreglado | `TOT-BES-FIRMA/RASGO/RESPUESTA/SILUETA/CONTEO` |
| A02-10 | parcial | Olas, campaña y polígono. Sigue un solo anfitrión: no está en Dominio, RTS ni MOBA |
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

## Archivos ajenos o compartidos (enganches mínimos)
- `Zombis/Infectado.cs`: `AlturaDeBlanco` y `Renumerar`.
- `Zombis/Olas/ArenaDeOlas.cs`: topes, reserva y polígono. `BotDeOlas.cs`: altura de blanco, `Ignorable`, polígono. `MenuDeOlas.cs`: apaga el polígono.
- `Zombis/BotZombi.cs`: altura de blanco. `Zombis/NivelZombi.cs`: una línea para la campaña.
- `COH-BES-11` (propia): la metralla ya no pega al instante; ahora comprueba que avisa y después pega (R10).
- `COH-BES-15` pasó a llamarse `TOT-BES-CONTEO`.

## Sin verificar
Nada se jugó a mano (polígono, campaña, desfile en Play, sonidos, equilibrio con los avisos más largos). Campaña probada solo en el
capítulo 1. Sin GPU.
