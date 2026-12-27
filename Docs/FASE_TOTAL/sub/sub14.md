# sub14 · bestiario (rama `claude/sub14-bestiario`)

## Conteo medido (PLAN_FASE_TOTAL §5.2, R13)
**95 de 112 tipos pasan D1–D4; 17 son variantes. No llega a los 100 pedidos.** Lo escribe `TOT-BES-CONTEO` en
`Resources/Bestiario/conteo.txt` (con el motivo de cada variante), que lee el menú («95 TIPOS · 17 VARIANTES»).

- D1: difiere en 2 o más de las 5 casillas. 112 pasan.
- D2: cada rasgo declara su medida (`Modulos.cs`, `MedidasDeRasgo`: daño, tiempo, llegada, bajas, recorrido o arrastre) y la arena con y sin
  él tiene que diferir en **esa** medida. Fallan 17: 9 por movimiento en tipos que pegan desde lejos (no cambia cuándo llega el primer golpe),
  el resto por `Acelera`, `Alarido` o una defensa que no alarga el combate.
- D3: bot que aplica la respuesta contra bot quieto de frente, 25 % o más. 112 pasan. Ningún tipo declara «fuego directo» (0 %, tope 15 %).
- D4: máscaras 64×64 de frente y perfil, **lectura estricta** (basta una vista por encima de 0,80 con altura a menos de 1,3×). 112 pasan.

**Contra el 79 de A03:** no cambió la vara (64×64, ventana 4×4 m, 0,80 y 1,3×, como el plan; la lectura quedó más dura). Cambiaron los
modelos: `Senas.cs` pone una pieza grande por movimiento, ataque, defensa y habilidad.

**Historia de la cifra, para el auditor:** 55 → 84 (arena de medición corregida) → 107 (señas y arreglos) → 112 (cambiando mecánicas de los que
fallaban, con D2 «cualquier medida») → 90 (A04-10: medida declarada) → 95 (las bajas contaban muertos finales y no caídas; corregido).
El catálogo se ajustó contra estas pruebas (ver `git log -p enemigos.txt`). `TOT-BES-RASGO` comprueba ahora una vez por mecánica, como dice el
plan («una por rasgo»); los tipos donde un rasgo no se nota no la hacen fallar: se descuentan como variantes en `TOT-BES-CONTEO`.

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
| A02-10 | parcial | Olas, Sal Negra, polígono, Dominio y campaña de soldados (`COH-BES-18/19`). Falta RTS y MOBA |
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

## Qué hace falta para RTS y MOBA
- sub15 (RTS): si sus unidades son `Soldier` registradas en `ActorRegistry`, alcanza con sumar la escena a `EsEscenaDeSoldados`; hace falta que
  diga en qué puntos del mapa van los campamentos y si las unidades deben atacarlas (un «es blanco» en su selección de objetivos).
- sub11 (MOBA): su simulación es propia (`SimMoba`). Hace falta una interfaz de neutral ahí (posición, vida, daño recibido y hecho) o que sus
  campamentos pidan al bestiario solo ficha y cuerpo (`CatalogoDeEnemigos` + `CuerpoDeBestiario.Armar`, que ya se pueden usar).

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
