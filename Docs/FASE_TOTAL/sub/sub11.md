# sub11 · MOBA "Cruce de Vias"

## Que es ahora
Playa de cargas: 2 carriles y una via de tren que parte el mapa con horario (avisa 4 s, arrolla a quien este). 3 contra 3,
relevo entre los heroes del equipo (TAB / F1 / F2), convoy en el cruce (quien lo lleva a su muelle recibe refuerzos del
tren siguiente), campamentos de chatarreros, tope de 30 tropas por bando. Bots con el planificador GOAP del juego.
El jugador elige habilidades (Ctrl+1-4) y tiene niebla de guerra.

## Como se prueba
- `-coh COH-MOBA` (01-09) y `ChecksTotal.CorrerTodos -tot TOT-MOBA` (PARTIDA, PAREJO, HEROES, RELEVO, TOPE, TREN).
- `XVFB=1 ... BuilderMoba.Jugar -mobaauto <carpeta>`: partida sola con capturas (`sub11_capturas/`).

## Medido
- Coherencia completa: 297 OK, 0 fallas. Suite: exit 0.
- Arnes fuera de Unity, 500 semillas por fila: equipos distintos, Aurora 50,7 % (1000 partidas); dificil contra normal 80 %;
  heroes entre 42 % (Aguja) y 61 % (Vigia); duracion media 13-14 min, ninguna de mas de 30.
- En Unity (Mono da otras partidas que .NET con la misma semilla): Aurora 16/30; dificil contra normal 31/40.
- COH-MOBA-08 paso de 20 a 40 partidas de dificultad (mismo 70 %): las 10 primeras semillas daban 9/20 con 74 % real en 80.

## Heroes: que tiene cada uno de propio
- Brasa: maga de fuego. Arquetipo comun del genero; sin cambios.
- Muralla: escudo y aturdir. Arquetipo comun; su golpe de area ahora avisa 0,8 s.
- Lince: salto y remate. Arquetipo comun; sin cambios.
- Vigia (rehecho): marca con bengala, senuelo que atrae torres, se planta para ganar alcance, reflector que revela y marca.
- Savia: curadora. Arquetipo comun; sin cambios.
- Aguja (nuevo, reemplaza a Trueno): empuja hacia las vias, canje de lugar, barrera de paso a nivel, llama al tren.
- Lastre (nuevo, reemplaza a Ancla): arroja bultos que cortan el paso, tira por sobre el hombro, escudo por cercados, cerco de cajones.
- Fragua: ingeniera con torreta. Arquetipo comun; sin cambios.
Brasa, Muralla, Lince, Savia y Fragua: A03 no les hallo coincidencias; yo no hice una busqueda propia.

## Hallazgos de auditoria
| Id | Estado | Con que / por que |
|---|---|---|
| A02-05 | arreglado | COH-MOBA-06 |
| A02-33 | sigue | el MOBA no lee la dificultad adaptativa (enganche de sub02) |
| A02-39 | arreglado | COH-MOBA-02 |
| A02-40 | parcial | via, 3v3, relevo, GOAP, convoy. Faltan: 2 habilidades + definitiva y nivel 1-10 (siguen 4 y 15), catalogo del bestiario, vista tactica, reusar torretas/economia |
| A02-41 | arreglado | TOT-MOBA-TOPE |
| A02-42 | arreglado en parte | TOT-MOBA-PARTIDA, -PAREJO; -HEROES prueba el efecto, no duelos espejo |
| A02-43 | arreglado | minimapa a 10 Hz sobre un arreglo fijo |
| A02-44 | sigue | sin reserva de cuerpos, balas ni caminos |
| A02-45 | parcial | tren, definitivas de area, barreras y zonas avisan con sonido y luz; las habilidades basicas no |
| A02-46 | sigue | `ComandoDeJugador` es para primera persona; aca se usan las ordenes de la simulacion |
| A02-47 | arreglado | texto de W/E, orden del desgaste, `Vender` quitado, anuncios en mayusculas |
| A03-03 | atendido | mapa y reglas propias (arriba); quedan del genero torres, nucleo, tropas y tienda. Lo debe juzgar la auditoria |
| A03-04 | arreglado | Trueno eliminado |
| A03-05 | arreglado | Vigia rehecho |
| A03-06 | arreglado | Ancla eliminado |

## Limites
- Nadie jugo con raton, teclado ni mando.
- La niebla no oscurece el terreno 3D; los bots ven todo.
- Plan §8 pide 15-20 min; la media es 13-14.
- Sin voces ni musica propias. COH-MOBA y TOT-MOBA suman unos 4 minutos a la coherencia.

## Archivos fuera de S/Moba
- Ninguno. Usa (sin modificar) `S/Ai/Goap/Planificador.cs`. `MenuMoba` ocupa la columna derecha, dos filas bajo JUGAR (para sub04).
