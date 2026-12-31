# sub39 · Pantalla inicial, elegir modo y pantallas de carga

Rama `claude/sub39-menus` (base `57cd097a`). Fase 2 del pedido, puntos 3, 4, 5 y 7, más el criterio de textos en voseo.

## Qué había

- Menú principal con una columna de botones en el centro (CONTINUAR, JUGAR, TUTORIAL, TUTORIAL COMPLETO a un costado, CONFIGURACIONES, SALIR) y MODOS como botón chico al lado de JUGAR.
- JUGAR abría directo "ELEGI EL NIVEL". MODOS abría "ELEGI EL MODO": 13 tarjetas de solo texto (nombre + párrafo), grilla fija de 4 columnas.
- Pantalla de carga: "CARGANDO...", barra y porcentaje; mapa con recorrido solo en los niveles de campaña. Nada que explique cómo se juega.
- Todo dibujado para un lienzo de 960x540; en un celular parado se veía entero pero en miniatura.
- Textos mezclados ("Aprende a jugar", "Empieza por el TUTORIAL", "ELEGI", "MANTEN", "Toca una opcion", junto a "TOMÁ", "LLEGÁ").

Capturas de antes: `sub39_capturas/antes_*.jpg`.

## Qué cambié

1. **Dibujos por código** (`Assets/_Project/Scripts/UI/Inicio/Dibujo.cs`, `Laminas.cs`). Un elemento de interfaz que pinta formas planas (triángulos en su propia malla): sin texturas, sin material de terceros, nítido a cualquier tamaño. 13 miniaturas de modo y 30 viñetas de "cómo se juega"; las de controles tienen variante de teclado/mouse y variante táctil.
2. **Pantalla inicial con todo** (`PantallaInicial.cs`). A la izquierda las acciones; a la derecha un acceso con miniatura a cada uno de los 13 modos, con MODOS como cabecera (abre la pantalla completa). En vertical se apila y todo se agranda 1,7x. Los botones son los mismos objetos de la escena (mismos nombres), solo se reparten.
3. **JUGAR pregunta** "¿QUERÉS JUGAR EL TUTORIAL?" (`PreguntaDeTutorial.cs`): SÍ carga el tutorial simple; NO abre los modos; ESC o B del mando la cierra. Mouse, toque, flechas + ENTER y mando. La primera vez queda elegido SÍ; con el tutorial hecho, NO.
4. **Modos con miniatura** (`TarjetaDeModo.cs`, `PantallaDeModos.cs`): cada tarjeta es la miniatura + el nombre; el párrafo pasó a un renglón que muestra el del modo elegido. La grilla se calcula según la pantalla (5 columnas a 16:9, 3 en vertical). NUEVO / COMPLETADO van en una insignia en la esquina.
5. **Ficha de carga por modo** (`FichasDeCarga.cs` + `LoadingScreenController`): un solo sistema con datos; 2 a 4 viñetas con un rótulo de hasta 4 palabras. Mínimo 2,2 s en pantalla, salteable con cualquier tecla, clic, toque o botón del mando. Usa la misma corrutina de carga asíncrona que ya había (sin hilos). El mapa de los niveles de campaña se conserva, más chico.
6. **Voseo**: menú, tarjetas de nivel, catálogo de modos, tutoriales por modo, carteles y avisos (84 archivos, unos 240 textos). Detalle abajo.
7. **Botón CRÉDITOS** (agregado del usuario, hecho por la sesión principal): traje sus dos commits con cherry-pick (`0c1f5d01` y el del .meta de Plugins) sin cambiar el componente `CreditosDeMenu` ni sus datos. El choque en `MainMenuController.Awake` se resolvió conservando su línea. En la pantalla inicial va en el último renglón, al lado de SALIR.
8. **Pruebas y pilotos**: 4 pruebas de coherencia nuevas; `RecorridoDeModos` adaptado (ver "Pruebas tocadas"); el piloto `-bot menu` ahora entra por JUGAR → NO y prueba un acceso de la pantalla inicial.

## Inventario: cada destino y cómo se llega

Pasos contados desde la pantalla inicial (un paso = un toque o ENTER).

| Destino | Camino | Pasos |
|---|---|---|
| Continuar la partida guardada | CONTINUAR (solo si hay partida) | 1 |
| Tutorial simple | TUTORIAL, o JUGAR → SÍ | 1 o 2 |
| Tutorial completo | TUTORIAL COMPLETO | 1 |
| Configuraciones (el mismo panel de ajustes de la pausa) | CONFIGURACIONES | 1 |
| Contenido (clima, tormenta, IA, adaptativa, bestiario) | CONFIGURACIONES → CONTENIDO | 2 |
| Salir | SALIR → confirmar | 2 |
| Créditos (autor, WhatsApp y botón para escribirle) | CRÉDITOS | 1 |
| Pantalla de modos completa | MODOS, o JUGAR → NO | 1 o 2 |
| Campaña: elegir nivel (tutorial, niveles 1 a 5) | acceso CAMPAÑA → tarjeta del nivel (el nivel 1 pide además dificultad) | 2 (3) |
| La Libreta (5 actos, 45 misiones) | acceso LA LIBRETA → misión → EMPEZAR | 3 |
| Zombis por capítulos y arenas de olas | acceso ZOMBIS → capítulo o arena | 2 |
| Cooperativo | acceso COOPERATIVO → ventana de sala | 2 |
| Captura la bandera (2 mapas) | acceso CAPTURA LA BANDERA → EMPEZAR | 2 |
| Captura de puestos (Dominio y Ciudadela Bruma) | acceso CAPTURA DE PUESTOS → EMPEZAR (Bruma: CAMPAÑA → DOMINIO II) | 2 |
| Cruce de vías (MOBA) | acceso CRUCE DE VIAS (carga directo) | 1 |
| Estrategia RTS | acceso ESTRATEGIA RTS → botón de comenzar de su ventana | 2 |
| En vehículo (moto, lancha, helicóptero) | acceso EN VEHICULO → misión | 2 |
| Catástrofes (vías, temporal) | acceso CATASTROFES → nivel | 2 |
| Diario de historia | acceso DIARIO DE HISTORIA | 1 |
| Bestiario | acceso BESTIARIO (→ VER DESFILE) | 1 (2) |
| Galerías | acceso GALERIAS → galería | 2 |

No encontré desde el menú una entrada propia al polígono de tiro (`ModoPoligono`, piloto `poligono`): no la busqué a fondo y no la agregué.

## Qué medí

| Prueba | Resultado |
|---|---|
| Compilación (`compilar_sombra.sh`) | 26 ensamblados, OK |
| Suite `HeadlessTestRunner.RunAll` | exit 0 (repetida al final, con créditos: exit 0). La primera corrida dio exit 1: "Los Transform.Find por nombre no crecen (149 de 143)", por 6 búsquedas mías; las quité (el presupuesto no se tocó) |
| Coherencia `TOT-INICIO` (5 nuevas, con la de créditos) | 5 OK |
| Coherencia `TOT-UI` (7 que ya estaban, de modos y contenido) | 7 OK |
| `ChecksBugs065` #130 en Play (pantalla de carga con mapa) | OK: SC_Gameplay 75 puntos, 3 hitos, revelados 9→38; SC_Operacion 79 puntos, 6 hitos, 12→41; menú sin mapa |
| `RecorridoDeModos` en Play (entra y vuelve de cada modo, 960x540 y 1920x1080) | primera pasada 46 OK y 2 FALLA (libreta y galerías, sin caso en el recorrido); con sus casos, las dos OK en corridas `-solo`. No repetí la pasada completa de los 13 después del arreglo |
| Lo mismo en la base `57cd097a` (`-solo historia`) | FALLA "las flechas llegan a 12 de 13 tarjetas"; en esta rama llega a 13 de 13 |
| Ejecutable Linux + `piloto.sh menu 200` | completo, 116 s de video, 0 excepciones: JUGAR → pregunta (elegido SÍ) → flecha → NO → 13 tarjetas → acceso ZOMBIS de la pantalla inicial → configuraciones → contenido |
| `piloto.sh zolas 60` | completo: carga con ficha, 2 olas superadas, 34 bajas, 0 excepciones |
| `piloto.sh n1 60` | entra a SC_Gameplay y llega al objetivo "Resistir", 0 excepciones; lo corté yo a los 500 s reales, antes de que cerrara el video (no hay `n1.mp4` final) |
| Build del ejecutable | 74 min (sombreadores) |

Capturas en `sub39_capturas/`: `antes_menu_modos_carga.jpg`; `despues_inicio.jpg`, `despues_pregunta.jpg`, `despues_modos.jpg` (cada una a 360x640, 768x1024, 640x360, 1920x1080 y 2560x1440); `despues_carga_apaisado.jpg`, `despues_carga_vertical.jpg`, `despues_carga_otras_pantallas.jpg`; `despues_laminas_todas.jpg`; `despues_en_play.jpg` (Editor en Play) y `despues_en_ejecutable.jpg` (cuadros de los videos de los pilotos). Las de varias pantallas salen de `CapturasDeInicio` (arma cada pantalla como el juego y la dibuja al tamaño pedido, sin Play).

## Pruebas nuevas (avisar a la coordinadora: coh_total 699 → 704)

- `TOT-INICIO-CREDITOS`: el botón CRÉDITOS está a la vista en la pantalla inicial, dentro de pantalla en las cuatro resoluciones, y abre su panel con el autor, el WhatsApp, el botón para escribirle y CERRAR.
- `TOT-INICIO-MINIATURAS`: todo modo tiene miniatura, no vacía y distinta de las demás; la pantalla de modos y la pantalla inicial tienen una tarjeta por modo con su miniatura (más de la mitad de la tarjeta) y su nombre.
- `TOT-INICIO-PREGUNTA`: JUGAR abre la pregunta con ese texto y SÍ / NO; SÍ pide `SC_Tutorial` en modo simple; NO abre los modos (todos con miniatura) y no carga nada; cerrar no hace ninguna de las dos y JUGAR vuelve a preguntar; las flechas pasan de SÍ a NO.
- `TOT-INICIO-FICHAS`: todo modo tiene ficha de 2 a 4 dibujos distintos, que existen y no están vacíos (teclado y táctil), con rótulo de 1 a 4 palabras; toda escena de todo modo muestra la ficha del modo dueño del mapa; la pantalla de carga arma esas viñetas; volver al menú no muestra ficha.
- `TOT-INICIO-RECTANGULOS`: a 360x640, 640x360, 768x1024 y 1920x1080, en la pantalla inicial, la pregunta, los modos y cuatro pantallas de carga (con mapa, sin mapa, con 4 viñetas): nada dibujado sale del lienzo, ningún texto con ajuste automático se corta con su cuerpo mínimo, y botones, tarjetas, viñetas, mapa, barra y encabezado no se pisan. Comprobé que falla cuando debe: corriendo los accesos 84 unidades a la derecha, da FALLA con el nombre del elemento.

## Pruebas tocadas (ninguna relajada)

- `RecorridoDeModos.Teclado`: el recorrido en serpentina tenía escritos "4 columnas por 3 filas"; ahora toma columnas y filas de la pantalla. Mide lo mismo: que las flechas pasen por las 13 tarjetas.
- `RecorridoDeModos.Probar`: LA LIBRETA y GALERIAS no tenían caso y fallaban siempre con "no apareció el botón esperado" (ya fallaban en la base: el recorrido es anterior a esos dos modos). Se agregaron sus casos; galerías sale con ESC como bestiario. No se quitó ninguna comprobación.
- Textos esperados actualizados por el voseo (misma comprobación, texto nuevo): `ChecksBugs065.Wp5a` ("DEBÉS SER ASALTO…", "DEBÉS SER FRANCOTIRADOR PARA ESTO"), `ChecksBugs065.R13_T10` ("DEBÉS VOLVER A LA GUERRA"), `ChecksBugs065.Wp9b` ("NECESITÁS COHETES"), `HeadlessTestRunner.FasePM2` ("Apretá …", "PRESIONÁ UNA TECLA"), `CapturasDeBuild.Mundo` (`TextosActivos("DEBÉS")`), piloto `JugarTutoriales` ("BUSCÁ UN RESGUARDO"). Claves de traducción cambiadas igual en `LocTextos.cs`, `LocAjustes.cs` y `Loc.cs`.

## Voseo: qué quedó sin cambiar

- Constructores de escenas de Editor (texto ya guardado en escenas): `MapasDeCarga.cs` ("INFILTRATE, ABRI LOS PUESTOS, HACKEA…", la leyenda del mapa de la Operación), `CinematicaIntroBuilder.cs` ("Debes rescatar al rehen…"), `BlockoutScenesBuilder.cs` ("TOMA LA RADIO"…). La leyenda del mapa del nivel 1 sigue diciendo "RESCATA AL REHEN… Y VUELVE AL HELICOPTERO" y se ve en la carga.
- `MenuSceneBuilder.cs`: "¿Seguro que queres salir del juego?" (en el juego ese cartel se reemplaza por "¿Salir del juego?").
- Galerías (`ExhibidoresMil.cs` "ABORDA y maneja con WASD"): el visor pasa todo por una regla sin tildes.
- Descripciones en tercera persona de `MenuDeOrdenes.cs` ("Manda a la escuadra…"), "CLIC DERECHO EN EL SUELO Y CAMINA", "apunta, dispara" de la ametralladora fija, y textos iguales en tuteo y voseo a los que solo les falta tilde ("ESTAS A…", "Estas caido"). "Volves en N s" quedó sin tilde.
- Sin revisar a fondo: `Bestiario/Modulos.cs`, `Tropa/CatalogoDeTropa*.cs`, `Horda/`, `Campana/Libreta*.cs`.
- La clave de traducción "Tocá una opcion para cambiarla. La dificultad cambia cuanto gana el enemigo." no coincide con el texto del menú ("…gana y aguanta el enemigo"): ya no coincidía antes; en inglés ese renglón no se traduce.

## Lo que no está bien o no se sabe

- **Navegador (WebGL)**: no se probó. El código nuevo no usa hilos ni `Parallel.For` y la carga sigue siendo la corrutina asíncrona que había.
- **Toque y mando**: probados solo como eventos de interfaz (clic, mover, aceptar) en pruebas y pilotos; ningún celular ni mando físico. La variante táctil de las viñetas se elige con `Application.isMobilePlatform` (o pantalla táctil sin mouse ni teclado): no verifiqué que un celular en navegador la active.
- **Vertical, pantallas viejas**: la pantalla inicial, la pregunta, los modos y la carga se reacomodan en vertical. Las ventanas de cada modo (elegir nivel, dificultad, dominio, zombis, sala, configuraciones, etc.) siguen dibujadas para 960x540: en un celular parado se ven enteras pero chicas. No las rehíce.
- **A 640x360 y 768x1024** los accesos de la pantalla inicial y las viñetas con mapa quedan chicos (nombres de 8 a 9 px de alto a 640x360). Entran y no se cortan, pero se leen con esfuerzo.
- **Mínimo de 2,2 s**: se suma a cada carga de una escena de modo (también al reintentar), salvo que se saltee. No medí cuánto alarga las pruebas largas de coherencia.
- **Ficha de cooperativo y de la libreta**: dependen de `Sesion.EnRed` y de `MisionActiva.Actual` en el momento de cargar; no las vi en una partida en red ni en una misión de libreta reales, solo las fichas por separado.
- **Créditos**: llegó después del build; está probado por coherencia, suite y captura del Editor, no en el ejecutable ni en navegador (ahí usa `AbrirEnlace.jslib`, que no toqué ni probé). Su panel sigue dibujado para 960x540 (en vertical se ve entero pero chico).
- **El ejecutable de los pilotos** se construyó antes de dos arreglos chicos (Bandera y Puestos mostraban la ficha de La Libreta; la leyenda del mapa había quedado oculta). Esos dos están probados por coherencia y capturas del Editor, no en el ejecutable.
- **Rótulos de las fichas**: los escribí a partir de los tutoriales de cada modo. "MANDÁ A TU ESCUADRA", "LEVANTÁ AL CAÍDO" y "CUMPLÍ LOS OBJETIVOS" son generales; no comprobé jugando que cada uno describa bien todos los niveles de ese modo.
- **Bordes de los dibujos**: son mallas sin suavizado propio; en pantallas de baja resolución las diagonales se ven dentadas.
- **Polígono de tiro**: no tiene acceso propio que yo haya encontrado (ver inventario).
- **Coherencia entera**: no corrida (queda para la unión). Tampoco el resto de `ChecksBugs065` en Play, salvo #130.
- `MainMenuController.Awake` ahora no limpia el cartel contextual fuera de Play (una línea), para poder armar el menú en las capturas del Editor; en Play hace lo mismo que antes.
