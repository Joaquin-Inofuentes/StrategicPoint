# sub11 · MOBA "Cruce de Vias"

## Que es ahora
Playa de cargas: 2 carriles y una via de tren que parte el mapa con horario (avisa 4 s, arrolla a quien este). 3 contra 3,
relevo entre los heroes del equipo (TAB / F1 / F2), convoy en el cruce (quien lo lleva a su muelle recibe refuerzos del
tren siguiente), campamentos de chatarreros, tope de 30 tropas por bando. Bots con el planificador GOAP del juego.
El jugador elige habilidades (Ctrl+1-4) y tiene niebla de guerra.

## Como se prueba
- `-coh COH-MOBA` (01-09) y `ChecksTotal.CorrerTodos -tot TOT-MOBA` (PARTIDA, PAREJO, HEROES, RELEVO, TOPE, TREN).
- `XVFB=1 ... BuilderMoba.Jugar -mobaauto <carpeta>`: partida sola con capturas (`sub11_capturas/`).

## Medido (ultima vuelta)
- Coherencia completa: 419 OK y 6 fallas ajenas (TOT-BES-RESPUESTA; TOT-REN de bandera x2, galeria, olas_bestiario, RTS). Suite: exit 0.
- Heroes en espejo (`TOT-MOBA-HEROES-PAREJOS`, 80 semillas x 2 lados, en Unity): 39 % (Savia) a 61 % (Vigia). Antes: Lince 73,
  Aguja 34, Lastre 35. Arnes con 1000 partidas: 44-58 %. Lo que movio a Lince, Aguja y Lastre fue la velocidad, no el dano.
  Interpretacion: "espejo" = cada par de equipos juega de los dos lados; no son duelos 1 contra 1.
- Equilibrio por bando en esas 160: Aurora 94 (59 %, dentro de 35-65; en el arnes 47 %). Dificil contra normal 33/40.
- Basura con el contador corregido de sub06 (f80c050b, usado solo para medir): moba y moba_tarde 0 B.
- Porton del MOBA: ~105 s (antes 42 s): la muestra que distingue son 160 partidas (71 s), compartidas con COH-MOBA-08.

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

## Neutrales (para sub14)
`NeutralesMoba.cs`: `NeutralesMoba.Proveedor = (puesto, aparicion) => new NeutralMoba { ... }`; cuerpo opcional con
`VistaMoba.CuerpoDeNeutral`. Tope 12 (3 por campamento). Prueba `TOT-MOBA-NEUTRAL`.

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
| A04-05 | no aplica | ya no hay Coloso; la foto se reemplazo por 08_tren, 08c_convoy y 08d_chatarrero |
| A04-08 | arreglado | TOT-MOBA-PARTIDA (20 semillas, tope 30 min, mediana 15-20), COH-MOBA-08 con 100 partidas, arnes en `Tools/Moba/` |
| A04-11 | arreglado | COH-MOBA-01: ningun heroe se repite |
| A03-03 | atendido | mapa y reglas propias (arriba); quedan del genero torres, nucleo, tropas y tienda. Lo debe juzgar la auditoria |
| A03-04 | arreglado | Trueno eliminado |
| A03-05 | arreglado | Vigia rehecho |
| A03-06 | arreglado | Ancla eliminado |

## Limites
- Raton y teclado probados solo con dispositivos virtuales (`-mobamanual`); nadie jugo a mano. Mando sin probar.
- La niebla no oscurece el terreno 3D.
- A04.md no estaba en coord-total al cerrar: los ids A04 salen del resumen del coordinador.
- Sin voces ni musica propias.

## Niebla, orden de habilidades y GOAP
| Punto | Estado | Con que |
|---|---|---|
| Los bots veian todo | arreglado: deciden con lo que ve su equipo; al perder el blanco van a donde lo vieron; campamentos solo se saben vacios si se miraron | TOT-MOBA-NIEBLA |
| Disparos y zonas ocultos se dibujaban | arreglado | `VistaMoba.Oculto` (sin prueba automatica) |
| Bots subian Q2 antes que W | no era buscado; corregido | COH-MOBA-09 |
| Sin linea `[GOAP]` ni `-goapoff` | arreglado: misma linea e `InterruptorGoap` que los demas modos | TOT-MOBA-GOAP |

Siguen siendo publicos para ambos: tren, convoy y estructuras. El comentario de `ChecksCoherencia.GoapModos.cs` (sub01) que
dice que el MOBA no escribe lineas quedo viejo.

## Entrada simulada
`XVFB=1 Tools/Linux/unity_cola.sh moba_manual -executeMethod SP.EditorTools.BuilderMoba.Jugar -mobamanual <carpeta>`
24 comprobaciones OK (`sub11_capturas/entrada_simulada.txt`, fotos `m0*.jpg`). La experiencia para subir de nivel y el rival al
lado los pone la prueba. Encontro un fallo real (el aro blanco quedaba en el heroe dejado), corregido. El cartel del tutorial
no sale en las fotos (otro lienzo): no se verifico que no tape los retratos.

## Para sub07: a que atar cada paso del tutorial
`Crear(SimMoba sim, UnidadHeroe yo)` recibe un `yo` fijo; con relevo hay que leer el actual (`JuegoMoba.Yo`).
| Paso | Condicion |
|---|---|
| Ver venir el tren | `sim.Tren == FaseDeTren.Aviso` (dura 4 s; `sim.ProximoTren`, `sim.AvisadoEn`) |
| Salir de las vias | durante `sim.TrenCerca`: `MapaMoba.DistanciaAVia(yo.Pos) > 4f`; arrollados en `sim.Arrollados` |
| Llego el convoy | `sim.ConvoyActivo` (posicion `sim.ConvoyPos`) |
| Escoltarlo | `(yo.Pos - sim.ConvoyPos).magnitude < SimMoba.RadioDeEscolta` |
| Entregarlo | `sim.Convoyes[(int)yo.Bando] > 0` (refuerzos en el tren siguiente) |
| Relevar | `sim.Relevos > 0` o `juego.Yo != yoInicial` (TAB, F1, F2; espera 8 s: `sim.ProximoRelevo`) |
| Elegir habilidad | `SimMoba.PuntosLibres(yo) > 0` y luego 0 (Ctrl+1-4 o boton +) |
| Campamento | `sim.VentajaDe(yo) != null` si el tipo da ventaja; con chatarreros, mirar `yo.Oro` |

## Basura por cuadro (encargo sobre la rama de sub06)
Mi rama incluye `claude/sub06-rendimiento` (b2ac68c8). Encima: HUD con un Text por dato y cadenas ya armadas
(`RotulosMoba`), reserva de unidades/balas/zonas/cuerpos (`SimMoba.Reserva`, `VistaMoba.Precalentar`), mallas y sonidos en
cache. Las lineas `[GOAP]` se anotan sin texto y se escriben al pausar o terminar (con su t=mm:ss); `-goaplog` las
escribe al momento, que es lo que conviene para grabar video. No use `TextoSinBasura.Poner` para numeros: crea una cadena
en cada cambio. Las tablas ocupan unos MB, se arman una vez.

## Archivos fuera de S/Moba
- `UI/Modos/CatalogoDeModos.cs` (sub04): nombre y descripcion del modo.
- `Tutorial/Modos/ModoMoba.cs` (sub07): titulo y teclas 1-4. Faltan pasos para tren, convoy y relevo (para sub07).
- `Tools/Moba/` (nuevo). Usa sin modificar `Ai/Goap/Planificador.cs`.

## Video
`Video/moba.mp4` (386 s, 960x540, 12 fps, sonido -26 dB de media), `moba.log.txt` (485 lineas [GOAP], 0 errores), `moba.tsv`.
Tramo para el montaje: 150-235 s. Build a2457f9c. El piloto es `Assets/ZzGrabador/GrabadorMoba.cs` (`-bot moba`): elige a Aguja,
compra, deja jugar al bot, releva hacia la accion y salta el cartel de primeros pasos a los 22 s. No llega al final de la
partida (tope 6 min): bajas 4-1, torres 0-0, convoyes 2-0.

## A08-02 (basura por cuadro)
Las causas citadas (A* que reserva por pedido, lambdas con captura, HUD rearmado, `Clone` de rutas) estan corregidas en esta
rama. Medido con `MedirEscenas` (Editor sin dibujar, un paso por cuadro), no con la herramienta del auditor:
| | antes (sin sub06) | con sub06 | ahora |
|---|---|---|---|
| sistemas nuevos, B/cuadro | 18.473 | 603 | 0 |
| cuadro entero, p50 | (media 18.532) | 98 | 34 |
No medi en el player ni con varios pasos por cuadro, asi que los 166 KB del auditor no los reproduje.
