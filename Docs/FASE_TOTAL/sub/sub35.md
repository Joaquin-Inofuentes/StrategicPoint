# sub35 — Techos e interiores

Rama `claude/sub35-techos`. Pedido: "si el jugador está dentro de una casa o lugar, ocultar el techo (y lo que tape la cámara) y que se vea bien. Revisar TODOS los interiores de todos los mapas."

## Qué había

| Pieza | Qué hacía | Por qué no alcanzaba |
|---|---|---|
| `TransparenciaDeOclusores` (bug #219) | Aclara lo que corta el rayo cámara→soldado | Solo ve piezas **con collider** y descarta las de menos de 1 m de alto ("pisos y cosas bajas no tapan"): una chapa de techo de 0,16 m no entra nunca |
| `TechoOcultable` (bug #289) | Ocultaba el techo de la sala del centro de datos en vista táctica o con la cámara a más de 8,6 m | Un solo techo, con su propio `Update` |
| `PlantasDeLaMansion` (bug #336) | Recorta las plantas de arriba de la mansión | Solo la mansión; guardaba su propia copia del modo de sombra |
| `SalaDespejadaEnRts` | Oculta vigas y luces de la sala de servidores en vista táctica | Solo esa sala |

Causa de la captura del usuario (casa de Sal Negra vista desde arriba, el soldado no se ve): los techos de Sal Negra son chapas de decorado **sin collider** (`BuilderZombiNivel1.Techo` → `Deco`), así que ningún rayo las encontraba, y lo que llevan encima (vigas, antena, tanque) estaba fundido en la malla de decorado de toda la celda de 24 m. El inventario mostró que lo mismo pasa en casi todo el juego: de 293 piezas que hacen de techo sobre un lugar donde se puede estar parado (escenas guardadas de la build), 272 no tienen collider.

## Qué cambié

Un solo sistema en `Assets/_Project/Scripts/Presentation/Interiores/`, el mismo para todos los modos:

- **Modelo** — `ReglasDeInteriores`: reglas puras. Un techo se oculta si el soldado que maneja el jugador está debajo **y** la cámara lo mira desde arriba. Con la cámara adentro (primera persona, tercera persona baja), parado sobre el techo, o sin soldado, no. Histéresis al entrar/salir (0,1 m / 0,7 m) y retención de 0,45 s para que no parpadee en la puerta.
- **Vista** — `OcultacionDeRenders`: la única mano que deja de dibujar una pieza. Cada sistema pide con su motivo (techo registrado, techo detectado, planta de mansión); la pieza vuelve **exactamente** a como estaba cuando se va el último motivo. No toca colliders ni activa/desactiva objetos. La pieza que daba sombra la sigue dando (`ShadowsOnly`); la que no, deja de dibujarse (`forceRenderingOff`).
- **Controlador** — `ControladorDeInteriores` (+ clase `Interiores` con la lógica, separada para poder probarla sin Play). Un sondeo cada 0,1 s:
  1. **Techos registrados** (`TechoOcultable`, ahora solo una marca con zona): casas de Sal Negra y arenas de olas, y el techo del centro de datos con su regla de vista alta de siempre.
  2. **Techos detectados**: toda pieza chata, opaca y quieta que está *entera* por encima del cuerpo del soldado (≥ 1,5 m sobre los pies) y lo cubre, o corta la línea cámara→soldado. Se buscan en un **índice por escena** (grilla de 8 m, se arma una vez por carga de escena) que no depende de la física, más un rayo de física para lo que aparezca después. Con cada techo se va lo que tiene apoyado encima (planta de arriba, tanques, antenas).
  3. Las paredes del lado de la cámara las sigue aclarando `TransparenciaDeOclusores` (nacen en el piso, no son techo); ahora saltea lo que ya está oculto.
- **Sal Negra / olas** — `VestuarioZombi` registra cada chapa `Techo…` sin collider con la zona de la casa de abajo; `Lienzo` saca el decorado que va sobre cada techo en mallas propias (una tanda por techo) para poder ocultarlo junto con la chapa; los faldones de teja sueltos sobre la chapa también se suman.
- **Mansión** — `PlantasDeLaMansion` oculta y devuelve por la vista común (ya no guarda su copia de sombras) y comparte el barrido de piezas del controlador.

Se restituye todo al salir, al morir o quedarse sin soldado, al cambiar de soldado (el sondeo sigue al nuevo) y al cambiar de escena (`Vaciar`).

Interruptor para comparar: el ejecutable con `-sininteriores` no crea el controlador (así se sacaron las capturas de "antes" en juego).

## Pruebas

IDs nuevos (5): `COH-INT-01` reglas e histéresis · `COH-INT-02` vista (motivos, restitución exacta, colliders intactos) · `COH-INT-03` controlador sobre una casa armada a mano (losa con y sin collider, lo apoyado encima, pared que no se oculta, algo que se mueve, cámara adentro, salir, morir, cambio de escena) · `COH-INT-04` Sal Negra y olas: **falla si un techo registrado no se oculta con el soldado adentro**, si queda oculto al salir o si cambia un collider · `COH-INT-05` todas las escenas de la build: falla si una pieza que hace de techo sobre un lugar donde se puede estar parado no se oculta, o si al salir queda algo oculto / no vuelve a dibujarse igual / cambia la cantidad de colliders activos.

| Qué | Resultado |
|---|---|
| Compilación (`compilar_sombra.sh`) | 26 ensamblados, OK |
| Suite (`HeadlessTestRunner.RunAll`) | exit 0, 964 comprobaciones, 0 sin cumplir (corrida `s4`, 65 s, con el código final) |
| `COH-INT-01..05` (`-coh COH-INT`) | 5 de 5 OK (corrida `c5`, 79 s, con el código final; la 05 abre las 36 escenas de la build) |
| Inventario | 293 piezas-techo en 16 escenas: 32 registradas, 258 detectadas, 3 sobre una cubierta fija (no se tocan, ver n3), **0 sin ocultar**, 0 con falla al restituir, colliders activos iguales antes y después en las 36 escenas |
| Build Linux del ejecutable | Succeeded, 4 veces (el primero 4785 s por los shaders; los siguientes 205–255 s). La partida de "después" es del último, con el código final |

La primera corrida de la suite falló en una sola comprobación: "Las búsquedas globales de escena no crecen (40 de 39)", por el barrido que arma el índice. No toqué la prueba: `PlantasDeLaMansion` tenía su propia búsqueda global para lo mismo y ahora usa el barrido del controlador (`ControladorDeInteriores.PiezasDeLaEscena`), así que el total volvió a 39.

No corrí la coherencia entera (80 min; queda para la unión) ni las `TOT-REN` (leen la medición versionada, que no rehice).

### Jugado (piloto, ejecutable real)

`piloto.sh z1` (Sal Negra capítulo 1 con la escuadra). En tercera persona la cámara queda *debajo* del techo, así que ahí no hay nada que ocultar (y no se oculta: 100 s jugados sin eventos). La captura del usuario es de la vista desde arriba, así que agregué al piloto `-vistatactica 0,12` (`Assets/ZzGrabador/VistaTacticaDePrueba.cs`: pone la vista táctica sobre el soldado durante esos segundos; sin el argumento no existe) y jugué dos veces el mismo capítulo, con `-sininteriores` (antes) y sin él (después):

- Registro del "después" (`sub35_capturas/juego/z1_despues.log`): `SC_Zombi_N1: 1030 piezas en el indice, 6 techos registrados`; `t=0.1 bajo techo en (0.00, 0.80, 5.25): 7 piezas sin dibujar` (el refugio); `t=10.2 bajo techo en (-7.52, 0.80, 27.70): 8 piezas sin dibujar` (la casa de la calle, donde está el primer fusible).
- Capturas: `sub35_capturas/juego/z1_comparacion.jpg` (izquierda antes, derecha después; arriba el refugio, abajo la casa de la calle) y los cuatro cuadros sueltos.

También jugados con el piloto, en la cámara de siempre, para ver que no se oculta nada de más: `n3` (40 s, índice de 884 piezas, 0 eventos), `n1` (36 s grabados, índice de 5326 piezas, 0 eventos) y `zolas` Estación (índice de 134 piezas).

## Inventario de interiores

Herramienta: `InventarioDeInteriores.Escribir` (tabla completa en `sub35_inventario.tsv`, una fila por tipo de pieza) y `CapturasDeInteriores.Sacar` (fotos de antes/después con la cámara arriba y un muñeco naranja donde estaría el soldado; en `sub35_capturas/`).

Estados: **mal → bien** = con el soldado adentro y la cámara arriba el techo tapaba y ahora no se dibuja (hay foto de antes y después); **no comprobado** = dice por qué. "Piezas" = piezas que hacen de techo sobre un lugar donde entra un soldado de pie.

| Modo | Escena | Lugares techados (piezas) | Estado |
|---|---|---|---|
| Sal Negra z1 | SC_Zombi_N1 | 6 casas con chapa (refugio, casa de la calle, taller, minimercado y dos más) + su decorado de techo (13 piezas registradas); 103 faldones de teja; marquesina | **mal → bien**. Las 6 casas con foto (`escenas/SC_Zombi_N1_01..06`) y dos de ellas jugadas (`juego/`). Faldones y marquesina: los oculta la prueba, foto solo de la marquesina |
| Sal Negra z2 | SC_Zombi_N2 | 3 casas (6 piezas registradas); 1 plataforma | **mal → bien**, 3 fotos |
| Sal Negra z3 | SC_Zombi_N3 | 2 casas (4 registradas); 12 faldones | **mal → bien**, 2 fotos |
| Sal Negra z4 | SC_Zombi_N4 | 1 casa (5 registradas, con 2 faldones); 4 faldones | **mal → bien**, 1 foto |
| Sal Negra z5 | SC_Zombi_N5 | 1 casa (3 registradas); 7 tramos de bóveda del túnel | casa **mal → bien** (foto); bóvedas: las oculta la prueba, sin foto |
| Sal Negra z6 | SC_Zombi_N6 | 2 bóvedas, 3 capiteles de torre, techo del depósito | bóveda y depósito **mal → bien** (fotos). Capitel: es el cono de una torre maciza (no se entra); el cono se oculta cuando el soldado se para bajo el alero y queda el cuerpo de la torre, que es una pared. No es un interior |
| Sal Negra z7 | SC_Zombi_N7 | bóveda, 2 capiteles, pabellón, toldo del camión | bóveda y pabellón **mal → bien** (fotos). Capitel: igual que en z6, no es un interior |
| Arenas de olas | SC_ZombiOlas_Estacion | 2 aleros del andén | **mal → bien**, 1 foto |
| Arenas de olas | SC_ZombiOlas_Playa, _Represa | ninguno en la escena | nada que ocultar |
| Operación | SC_Operacion | techo de la sala del centro de datos (registrado, regla de vista alta de siempre); 2 torres (techo y plataforma), 4 plataformas de reflector, 2 redes de camuflaje, 2 reservas de búnker | centro de datos: **ya se veía bien** (bug #289; ahora por el sistema común). El resto **mal → bien**, 3 fotos |
| Operación | SC_Operacion_Cuarteles | chapa de un galpón, red de camuflaje | **mal → bien**, 2 fotos |
| Operación | SC_Operacion_Ciudad (mansión) | 80 piezas: 16 losas, rellanos de las torres, mármoles del piso de arriba, helipuerto, pabellón de la plaza | En vista táctica **ya se veía bien** (recorte de plantas, bug #336, que sigue). Lo nuevo: con cámara alta fuera de la vista táctica y en el pabellón. 3 fotos (se oculta la planta de arriba entera, ~320 piezas). No jugado |
| Operación | SC_Operacion_Ruta | ninguno | nada que ocultar |
| Campaña n3 | SC_Nivel3 | debajo del puente: tablero, huellas y barricadas de encima (15) | **No se resuelve, a propósito**: el puente es una cubierta de una sola malla con el piso y no se puede quitar. La primera versión ocultaba las barricadas y parapetos de encima y dejaba el puente (quedaba peor); ahora, si sobre la cabeza hay una cubierta fija ancha (≥ 4 m), no se oculta nada de lo que esté por encima (caso en `COH-INT-03`). Bajo el puente el soldado sigue tapado como antes. Las 12 huellas del borde sí se ocultan |
| Campaña n4 | SC_Nivel4 | 1 mata de vegetación en altura | se oculta (foto); no es un interior |
| Campaña n1, n2 | SC_Gameplay | — | **No comprobado**: el nivel se arma al entrar, la escena guardada no tiene lugares techados. En juego el índice toma 5326 piezas; 36 s jugados en tercera persona sin eventos. No probé la vista desde arriba dentro de un lugar techado |
| Tutorial, n5 | SC_Tutorial, SC_Nivel5 | ninguno en la escena guardada | **No comprobado** en juego (mismo motivo) |
| Dominio | SC_Dominio | 8 techitos y 2 marcos de los puestos | **mal → bien**, 2 fotos |
| Dominio | SC_DominioBruma | ninguno | nada que ocultar |
| Bandera | SC_Bandera_Rio, _Cantera | ninguno en la escena guardada | **No comprobado** en juego |
| RTS | SC_RTS | ninguno en la escena guardada (el mapa se genera) | **No comprobado** en juego |
| Horda | (no encontré una escena propia en la build) | — | **No comprobado** |
| Moba | SC_Moba | ninguno | **No comprobado** en juego |
| Vehículos / secuencias | Secuencia_Moto, _Lancha, _Artillero | ninguno | nada que ocultar en la escena guardada |
| Catástrofes | Amb_Temporal, Amb_Vias | ninguno | nada que ocultar en la escena guardada |
| Galerías, menú, carga, desfile, nivel de prueba | SC_Galeria, SC_GaleriaVfx, SC_MainMenu, SC_Loading, SC_Zombi_Desfile, SC_TestLevel | ninguno | no aplica |

Las fotos de `escenas/` son del Editor (escena real abierta y vestida, el sistema real decidiendo, cámara 8–9 m por encima), no de una partida; `escenas/indice.tsv` dice qué pieza es cada una y cuántas piezas se dejaron de dibujar. Miré las 34 de "después": en 30 el muñeco naranja queda a la vista; las 4 que no son las dos de capitel (torre maciza) y las dos de debajo del puente de n3.

## Lo que no está bien o no se sabe

- **`COH-INT-05` mide que la pieza candidata deja de dibujarse, no que el soldado quede a la vista.** No detecta que otra pieza (más alta que ancha, o que nace en el piso) lo siga tapando; eso lo vi mirando las fotos (así apareció lo del puente). Además exime a las piezas que están sobre una cubierta fija (3 en n3). Es una debilidad de la prueba que dejo declarada.
- **Debajo del puente de n3** el soldado sigue sin verse desde arriba (ver tabla).
- **Una estructura hecha de una sola malla** (paredes y techo juntos, o un puente con sus pilares) no se oculta: "nace en el piso", así que no cuenta como techo. Si tiene collider la aclara `TransparenciaDeOclusores` como antes; no medí cuántas hay.
- **Niveles que se arman al entrar** (campaña 1 y 2, tutorial, RTS, bandera, Horda, Moba): el inventario en escena guardada no ve nada. El índice se arma cuando aparece el soldado (una vez por carga), así que toma lo que haya en ese momento; lo que se construya después solo se detecta si tiene collider. No los jugué en vista desde arriba dentro de un lugar techado.
- **Solo jugué z1 en vista táctica.** El resto de la evidencia son las fotos del Editor y las pruebas. La comparación de antes/después en juego son dos partidas distintas del bot (no cuadro a cuadro idénticas).
- **Rendimiento sin medir en juego.** No hay basura por cuadro en el sondeo (sin `new`, tablas reusadas), pero no corrí el medidor: lo afirmo por lectura del código, no por medición. Costo por sondeo (10 Hz): 81 celdas de la grilla + 2 consultas de física. Hay **una** búsqueda global por carga de escena (el índice) y un pico único al armarlo (5326 piezas en SC_Gameplay; no medí cuántos ms). Dos líneas de registro `[Interiores]` por escena más hasta 8 avisos de "bajo techo".
- **Carga aditiva de escenas** (Operación): al cargar o descargar una escena se devuelve todo y se rearma el índice; si el soldado está bajo techo en ese instante el techo reaparece hasta el sondeo siguiente (≤ 0,1 s). No lo vi en juego.
- **`SalaDespejadaEnRts` no pasó a la vista común** (sus pruebas cuentan piezas por modo de sombra y no quise moverlas). Si una misma viga la ocultan ese sistema y el mío a la vez, al salir de la vista táctica puede quedar visible un momento antes de tiempo. No reproducido.
- **Cambio de comportamiento en la mansión**: las piezas que no daban sombra, al recortarse la planta, antes pasaban a dar sombra (`ShadowsOnly`) y ahora dejan de dibujarse sin dar sombra. Las pruebas de la suite pasan; no corrí las `ChecksBugs065` de la mansión por separado.
- **Lo que se oculta de más, a propósito**: cualquier pieza chata y opaca sobre el soldado con la cámara arriba (una red de camuflaje, un alero, la copa chata de un árbol, una pasarela). Si hay enemigos parados en la planta de arriba quedan "flotando".
- **Paredes**: no las toqué. Con el techo oculto y la cámara baja, la pared del lado de la cámara la sigue aclarando el sistema viejo (alfa 0,22), que no ve el decorado de fachada sin collider (marcos, cornisas): puede quedar un marco de ventana visible sobre una pared translúcida.
- **Build**: `BuildGrabador` informa "Succeeded | Errores: 1" en los tres builds; no miré cuál es ese error (no sé si ya estaba en la base).
- **WebGL**: no probado. El código no usa hilos ni `Parallel.For`.
- `pactl` no está en este contenedor: el piloto grabó igual (audio offline).
