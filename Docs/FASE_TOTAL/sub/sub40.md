# sub40 · Pantalla inicial nueva, elegir modo y mapa, récords a la vista

Rama `claude/sub40-menu` (base `380a7601`). Fase 3 del pedido, secciones 1, 3 y 6 ("Está mal. Debe ser así").

## Qué había

- Pantalla inicial de la fase 2: columna de seis acciones (CONTINUAR, JUGAR, TUTORIAL, TUTORIAL COMPLETO, CONFIGURACIONES, SALIR), CRÉDITOS y 13 miniaturas de modo a la vista.
- JUGAR preguntaba por el tutorial **cada vez**, con SÍ y NO; cerrarla no recordaba nada.
- Cada modo abría su propia ventana (elegir capítulo, mapa, dificultad, EMPEZAR): entre el modo y la partida había una o dos pantallas.
- CRÉDITOS no cerraba con ESC. Ningún récord por mapa a la vista (solo algunos tiempos sueltos).

## Qué cambié

1. **Pantalla inicial** (`UI/Inicio/PantallaInicial.cs`): solo JUGAR, CONFIGURACIONES y CRÉDITOS, centrados, y abajo `ConsentimientoDeMetricas.Aviso` en cuerpo 13. TUTORIAL y SALIR de la escena se apagan; CONTINUAR y TUTORIAL COMPLETO ya no se crean.
2. **Pregunta del tutorial** (`PreguntaDeTutorial.cs`): SÍ / NO / ATRÁS. La respuesta se guarda en PlayerPrefs (`sp_pregunta_tutorial` = si | no | atras) y no se vuelve a preguntar: JUGAR va directo a los modos. ESC o B = ATRÁS (también queda recordado).
3. **Catálogo único de modos y mapas** (`UI/Modos/CatalogoDeModos.cs`): 15 modos (se suman TUTORIAL y SUPERVIVENCIA POR OLAS) y, por modo, sus niveles o mapas con id, escena, qué deja preparado, bloqueo, marca de completado y, si hace falta, cómo carga. `CatalogoDeModos.Entrar(modo, mapa)` prepara, llama a `PartidaActual.Elegir` y carga.
4. **Modos** (`PantallaDeModos.cs`): un botón por modo con su miniatura; brillo, marco dorado, escala y sonido al pasar el cursor, al tocar y con el foco. Al elegir: **animación de logro**.
5. **Animación de logro** (`AnimacionDeLogro.cs`): 0,8 s, por código: destello blanco, 12 rayos que giran, medalla dorada con el emblema del modo que entra con rebote, su nombre y el sonido `SfxKind.Logro`. Sin imágenes ni material de terceros.
6. **Mapas** (`PantallaDeMapas.cs`): una ficha por nivel o mapa con `Records.Texto(Records.Mejor(modo, mapa))`, o el motivo si está bloqueado, y "(COMPLETADO)" si ya se ganó. Tocar una ficha entra directo. Los ajustes que tenían pantalla propia (dificultad del nivel 1; duración, meta, dificultad y especialistas de puestos; capturas, rondas, minutos y dificultad de bandera; rival del RTS) son botones de esta misma pantalla. Lo que no entra pasa a otra página (ANTERIORES / MÁS, RePág / AvPág, gatillos del mando).
7. **ESC / B / VOLVER vuelve un paso** (`Atras.cs`): mapas → modos → inicial. Un mismo toque lo atiende una sola pantalla. CRÉDITOS cierra con ESC y con CERRAR (`CreditosDeMenu.cs`, clase `PanelDeCreditos`); nombre y teléfono no se tocaron.
8. **Transiciones y bus**: pregunta, modos, mapas y créditos usan `Transiciones.Aparecer/Desaparecer`. Se publica `pantalla_vista` (inicio, pregunta_tutorial, modos, mapas + modo, ventana + modo, creditos, configuraciones), `tutorial_respuesta`, `modo_elegido` y `mapa_elegido`.
9. **Tamaño de botones**: todo botón mide 60 unidades de alto o más; en vertical todo se agranda 1,8. Ninguno baja de 40 px reales en los nueve tamaños medidos.

10. **Ajustes pedidos por el coordinador tras ensayar la unión** (commit `784e21ff`): el MOBA entra directo a la partida desde su mapa (`JuegoMoba.EntrarDirecto`; héroe y dificultad son opciones recordadas de la pantalla de mapas; la pantalla "elegí tu héroe" sigue para la red, las pruebas y ELEGIR OTRO HÉROE de la pausa); `pantalla_vista` viaja solo con `pantalla`; las pruebas del menú corren con las partidas guardadas reales apartadas (`GuardadoZombi.RutaDePrueba`, `PartidaGuardada.ModoPrueba`).

11. **Correcciones pedidas al ver las capturas** (commits `89fe3125` y siguiente):
    - COOPERATIVO: la sala es de otro módulo y no la toqué por dentro; `PantallaDeModos.Vestir` le pone el fondo, el título y los botones de las pantallas nuevas y cambia el aviso de desarrollo por "Armá una sala y practicá con compañeros en esta compu. El juego por internet todavía no está disponible." No se tocó nada de Photon.
    - Tildes: subtítulo "COMANDO TÁCTICO EN PRIMERA PERSONA"; los nombres que llegan sin tilde de otros módulos (CORDÓN, VÍA MUERTA, GALERÍA 9, ESTACIÓN, RÍO, HELICÓPTERO, FÁCIL, DIFÍCIL, SÍ, CÓDIGO…) se corrigen al mostrarlos con `CatalogoDeModos.Tildes`; los ids no cambian.
    - NUEVO: ya dependía de las marcas de modo abierto (en las capturas todos decían NUEVO porque el contenedor nunca había abierto ninguno); ahora tiene prueba, `TOT-INICIO-NUEVO`.
    - Vertical: la escala sale del alto disponible (2,6 en 390x844; 1,8 en una tableta parada). Modos en dos columnas con el nombre grande, aviso en varios renglones. Medido en 390x844: toda letra para leer a 13,5 px o más y todo botón de 48 px o más.
    - El modo de olas pasó a llamarse SUPERVIVENCIA (el nombre largo no entraba legible en vertical); su id sigue siendo `olas`.

## Ids de modo y de mapa (para `PartidaActual` y `Records`)

| Modo | Mapas |
|---|---|
| `tutorial` | `simple`, `completo` |
| `campana` | `nivel1`, `nivel2`, `nivel3`, `nivel4`, `nivel5` (la entrada `continuar` anota en `nivel2`) |
| `libreta` | `mision_01` … `mision_45` |
| `zombis` | `sal_negra_1` … `sal_negra_7` (la entrada `continuar` anota en el capítulo que retoma) |
| `olas` | `escuadra_la_cantera`, `escuadra_el_cruce`, `escuadra_el_rio`, `escuadra_el_valle`, `arena_estacion`, `arena_playa`, `arena_represa` |
| `bandera` | `paso_del_rio`, `la_cantera` |
| `puestos` | `dominio`, `ciudadela_bruma` |
| `moba` | `cruce_de_vias` |
| `rts` | `valle_partido`, `cantera_roja` |
| `vehiculos` | `moto`, `lancha`, `artillero` |
| `catastrofes` | `playa_de_maniobras`, `ojo_del_temporal` |
| `cooperativo`, `historia`, `bestiario`, `galerias` | de consulta: abren su ventana, sin mapas ni récord |

Para el fin de partida: `PartidaActual` solo la pone el menú. Si la partida sigue a otra escena sin pasar por el menú (SIGUIENTE NIVEL, capítulo siguiente), `CatalogoDeModos.MapaDeEscena(modo, escena)` da el id del mapa de ese modo que carga esa escena.

## Inventario: cada destino y cómo se llega

Pasos desde la pantalla inicial, con la pregunta ya contestada (un paso = un toque o ENTER).

| Destino | Camino | Pasos |
|---|---|---|
| Tutorial simple / completo | JUGAR → TUTORIAL → ficha | 3 |
| Tutorial (primera vez) | JUGAR → SÍ | 2 |
| Campaña, niveles 1 a 5 | JUGAR → CAMPAÑA → ficha | 3 |
| CONTINUAR la Operación guardada | JUGAR → CAMPAÑA → CONTINUAR (primera ficha, si hay partida) | 3 |
| Dificultad del nivel 1 | JUGAR → CAMPAÑA → botón DIFICULTAD | 3 |
| La libreta, misiones 1 a 45 | JUGAR → LA LIBRETA → ficha (9 por página en apaisado: 5 páginas) | 3 o 4 |
| La libreta en papel (actos y relato) | JUGAR → LA LIBRETA → LEER LA LIBRETA | 3 |
| Zombis, capítulos 1 a 7 y CONTINUAR | JUGAR → ZOMBIS → ficha | 3 |
| Olas con escuadra (4 mapas) y arenas (3) | JUGAR → SUPERVIVENCIA POR OLAS → ficha | 3 |
| Cooperativo (sala) | JUGAR → COOPERATIVO | 2 |
| Captura la bandera (2 mapas) y sus 4 ajustes | JUGAR → CAPTURA LA BANDERA → ficha | 3 |
| Captura de puestos (2 mapas) y sus 4 ajustes | JUGAR → CAPTURA DE PUESTOS → ficha | 3 |
| Cruce de vías (MOBA), héroe y dificultad | JUGAR → CRUCE DE VÍAS → ficha (entra directo a la partida) | 3 |
| RTS (2 mapas) y dificultad del rival | JUGAR → ESTRATEGIA RTS → ficha | 3 |
| Moto, lancha, helicóptero | JUGAR → EN VEHÍCULO → ficha | 3 |
| Catástrofes (2 niveles) | JUGAR → CATÁSTROFES → ficha | 3 |
| Diario de historia | JUGAR → DIARIO DE HISTORIA | 2 |
| Bestiario (desfile, polígono, olas del bestiario) | JUGAR → BESTIARIO → su ventana | 2 + los de la ventana |
| Galerías (efectos, piezas, sonidos, zombis, animales) | JUGAR → GALERÍAS → su ventana | 2 + los de la ventana |
| Configuraciones | CONFIGURACIONES | 1 |
| Créditos | CRÉDITOS | 1 |

Ya no existe: SALIR (pedido del usuario).

## Qué medí

| Prueba | Resultado |
|---|---|
| Compilación (`compilar_sombra.sh`) | 26 ensamblados, OK |
| Suite (`HeadlessTestRunner.RunAll`), sobre el código final | salida 0; 964 pasos en 81 fases, 0 fallas (65 s) |
| Coherencia `TOT-INICIO` | 11 de 11 OK |
| Coherencia `TOT-UI-MODOS` | 6 de 6 OK |
| `RecorridoDeModos` (Play, teclado de prueba, 960x540 y 1920x1080), sobre el código final | salida 0; 133 comprobaciones OK, 0 fallas, 100 fotos |
| `JugarTutoriales` (moba, rts, bandera, moto, lancha, artillero, vías, temporal, bestiario, polígono) | salida 0; 64 pasos OK, 0 fallas |
| `JugarCampana` entera (26 min) | salida 1: **11 de 12**. Falló el tutorial: el paso DISPARAR no avanzó en 98 s (primer capítulo, Editor recién instalado y todavía indexando). Los otros 11, VICTORIA |
| `JugarCampana -capitulos tutorial` (repetido solo) | salida 0: VICTORIA, 10 de 10 pasos con gesto real |
| Build de Linux (`BuildGrabador.Linux`, clon aparte, importación limpia) | Succeeded; 0 scripts faltantes (33 min) |
| Piloto `menu 400` en el ejecutable | LISTO; 136 s de video: CRÉDITOS y ESC, pregunta, NO, los 15 modos con su animación y sus mapas, segunda vez sin pregunta, CONFIGURACIONES; 0 errores |
| Piloto `zolas 60` | LISTO; carga SC_ZombiOlas_Estacion, 1 ola superada, 33 bajas |
| Piloto `z1 60` | LISTO; carga SC_Zombi_N1, capítulo 1 con la escuadra |
| Piloto `n1 60` | LISTO; carga SC_Gameplay, objetivos Infiltrar y Resistir. Tarda unos 17 min reales (dibujo por software): la primera corrida la cortó mi límite de 15 min justo al cerrar y la repetí con más margen |

Pruebas de coherencia **nuevas**: `TOT-INICIO-TRES-BOTONES`, `TOT-INICIO-ATRAS`, `TOT-INICIO-MAPAS`, `TOT-INICIO-RECORD`, `TOT-INICIO-LOGRO`, `TOT-INICIO-DESTINOS`, `TOT-INICIO-NUEVO` (7; `coh_total` pasa de 730 a 737).

Pruebas **reescritas** (en el código de cada una dice qué medía, qué mide y por qué no es más débil):

- `TOT-INICIO-PREGUNTA`: antes se preguntaba siempre y había SÍ y NO; ahora una sola vez, con ATRÁS y memoria de las tres respuestas.
- `TOT-INICIO-MINIATURAS`: igual, con dos modos más; la parte de "un acceso por modo en la pantalla inicial" se invierte (no debe haber ninguno).
- `TOT-INICIO-CREDITOS`: igual en nueve tamaños, más ESC, doble toque y que la pantalla inicial queda idéntica al cerrar.
- `TOT-INICIO-RECTANGULOS`: los cinco tamaños del pedido más los cuatro de la fase 2; pantalla inicial, pregunta, modos, animación y los mapas de cada modo en todas sus páginas; mínimo de 40 px por botón. La parte de la pantalla de carga quedó como estaba.
- `TOT-UI-MODOS-BOTONES`: MODOS pasa a ser un botón recogido más.
- `TOT-UI-MODOS-VUELTA`: se agregaron los dos modos nuevos a la tabla.
- `Bug120z` (ChecksBugs104.Guardado): CONTINUAR con partida válida se busca en JUGAR → CAMPAÑA, con el mismo texto de objetivo. **No la corrí** (es una prueba de Play que no está en la suite).

Tamaños medidos en `TOT-INICIO-RECTANGULOS` y `TOT-INICIO-CREDITOS`: 1280x720, 960x540, 1920x1080, 844x390, 390x844, 360x640, 640x360, 768x1024.

Capturas: `sub40_capturas/` — `piloto_*.jpg` (cuadros del video del ejecutable), `inicio`, `pregunta`, `creditos`, `modos`, `logro`, `mapas_campana`, `mapas_puestos`, `mapas_zombis`, `mapas_libreta`, cada una en los cinco tamaños (armadas sin Play, con la cámara de la escena), y `jugado_*_960x540.jpg` (fotos del recorrido en Play).

## Recorridos adaptados

- `RecorridoDeModos`: entra por JUGAR, juega la pregunta y los créditos con ESC, y por cada modo comprueba animación, mapas, ESC un paso, `PartidaActual` y que la ficha carga su escena.
- `GrabadorMenu` (`-bot menu`): CRÉDITOS → ESC → JUGAR → pregunta → NO → cada modo con su animación y sus mapas → ESC → JUGAR otra vez (ya no pregunta) → CONFIGURACIONES.
- `GrabadorGalerias`, `RecorridoDeGalerias`, `RecorridoSecuencia`: usaban el botón MODOS; ahora entran por JUGAR. **No los corrí.**
- `JugarTutoriales` y `JugarCampana` no navegan el menú por botones: no hizo falta tocarlos.

## Lo que no está bien o no se sabe

- **Botones recogidos**: en el lienzo siguen existiendo, invisibles y sin poder tocarse ni navegarse, los botones de fase 2 que los módulos usan de molde para sus ventanas (ZombiButton, MobaButton, RtsButton, AmbienteButton, SecuenciasButton, DiarioButton y ModosButton). A la vista y tocables hay exactamente tres; la prueba cuenta esos.
- **Vertical (390x844)**: corregido (ver punto 11). Queda que en la pantalla de modos la marca NUEVO / COMPLETADO tapa parte de la miniatura, porque las tarjetas son anchas y bajas. Las letras dentro de los dibujos (A, B, C) no entran en la medida de lectura.
- **ESC en BESTIARIO y COOPERATIVO**: esas ventanas no atienden ESC; lo hace la pantalla de modos apretando su VOLVER. Jugado solo en COOPERATIVO; en BESTIARIO está medido fuera de Play (que ESC aprieta su VOLVER).
- **Botón atrás del navegador** en el celular: no lo atiende el juego (sale de la página). Cada pantalla tiene su VOLVER / ATRÁS / CERRAR táctil.
- **Récords**: hoy todos los mapas dicen "SIN RÉCORD TODAVÍA" hasta que sub43 llame a `Records.Anotar` con estos ids. Lo comprobado es que un récord guardado se ve.
- **`PartidaActual` en partidas encadenadas**: si el jugador pasa a otra escena desde el fin de partida, `PartidaActual` sigue diciendo el mapa elegido en el menú. Quedó `MapaDeEscena` para resolverlo del lado del fin de partida (sub43).
- **`Transiciones.CambiarDeEscena`**: el menú carga con `Transiciones.CambiarDeEscena(() => SceneLoader.Cargar(...))`. Si sub41 engancha el fundido también dentro de `SceneLoader`, se avisaría dos veces: hay que elegir uno al unir.
- **Fichas de carga**: sumé las de `tutorial` y `olas` en `FichasDeCarga.cs` (archivo de la pantalla de carga) porque las pruebas piden una por modo.
- **WebGL y táctil real**: no hice ese build ni lo probé en un celular; el táctil está comprobado como puntero.
- **Mando**: la navegación es por foco (la misma del teclado, comprobada); no lo probé con un mando físico.
- **Primer commit** (`ffbb8fa4`): su línea de coautoría lleva un nombre de modelo. Ya estaba empujado cuando lo vi y no se puede corregir sin reescribir la historia; los siguientes no lo llevan.
- **Un build inválido antes del bueno**: el primero lo hice copiando la carpeta Library mientras otro Editor la usaba y salió con 10.706 componentes sin script. Lo descarté y rehice el clon con importación limpia; los pilotos de arriba son del build bueno.
- **Pantallas intermedias que quedan, con su motivo**: COOPERATIVO abre la sala (hay que crear o unirse antes de jugar: no es un mapa); las misiones con historia pasan por su escena "Antes de la misión" (no es del menú); LEER LA LIBRETA abre la libreta en papel, que tiene su propio EMPEZAR. Tutorial completo, libreta por ficha y el resto entran directo.
- **Después de `784e21ff`** corrí: TOT-INICIO 11/11, TOT-UI-MODOS 6/6, suite salida 0 y el recorrido en Play solo de MOBA y RTS (18 OK, 0 fallas). El build y los pilotos son del commit anterior (`543e8daf`); no rehice el build.
- **Estado final medido (último commit)**: compilar 26 OK; TOT-INICIO 12/12 y TOT-UI-MODOS 6/6 (corridas antes del último retoque del título de la sala); suite salida 0 (964 pasos); RecorridoDeModos completo 132 OK y 1 falla (el título de la sala no entraba en su caja), corregida y repetido solo cooperativo y olas: 30 OK, 0 fallas. No repetí el recorrido completo después de ese retoque.
- La coherencia entera (80 min) no la corrí.
