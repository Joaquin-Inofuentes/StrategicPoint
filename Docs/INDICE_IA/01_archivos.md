# Mapa de archivos
> 3402 scripts. Generado el 2026-12-30 15:36 UTC.

## Actors — 4 scripts, 1,222 lineas

> El soldado: identidad, piezas, motor de movimiento y aspecto.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `SoldierLook.cs` | 470 | SoldierLook, Paleta | Viste al soldado segun su clase: cambia la malla del SkinnedMeshRenderer por la variante armada por SoldierVariantBuilde… |
| `SoldierMotor.cs` | 459 | SoldierMotor | Mueve el transform. Lo usan por igual el jugador y la IA detrás de la misma llamada, sin que a ninguno le importe quién … |
| `Soldier.cs` | 177 | Soldier | Reúne las piezas del GameObject y las expone. No decide nada por sí mismo. Se auto-inicializa en Awake a partir de sus p… |
| `SoldierClasses.cs` | 116 | SoldierClasses, Def | Las clases del juego, en un solo lugar: como se llama, que modelo lleva, que armas trae (las teclas 1/2/3 son sus ranura… |

## Adaptativa — 16 scripts, 2,226 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CalibracionDeEncuentros.cs` | 545 | CalibracionDeEncuentros, Bot, Corrida | Calibracion de la dificultad adaptativa en encuentros de campania y Dominio (plan §7.2), en Play real y con paso fijo. T… |
| `ChecksCoherencia.AdaptativaModos.cs` | 437 | ChecksCoherencia, Escaramuza, PartidaFalsa | TOT-DDA-MODOS: cada modo corre sin graficos con sus bots y tiene que dejar su registro ADAPT. Mas las palancas de campan… |
| `MedidorDeDesempeno.cs` | 268 | MedidorDeDesempeno | Junta las muestras en la partida (campania, Dominio, zombis, olas y MOBA) y cada Periodo mueve el controlador. Un reinte… |
| `ChecksCoherencia.AdaptativaBots.cs` | 224 | ChecksCoherencia, HabilidadDeBot, ResultadoDeBot | Calibracion con los bots del juego (plan §7.2): tres habilidades fijas juegan supervivencia de verdad, misma semilla, ad… |
| `ChecksCoherencia.Adaptativa.cs` | 124 | ChecksCoherencia, JugadorSimulado | Jugador simulado: mas cantidad, agresividad y punteria le hacen mas dano; la ayuda se lo reduce. 'habilidad' 0..1. |
| `ModeloAdaptativo.cs` | 120 | Muestra, Factores, ControladorAdaptativo | Lo que se midio del jugador en un periodo. Sin estado ni escena: lo usan la partida y las pruebas simuladas. |
| `ChecksCoherencia.AdaptativaCampana.cs` | 93 | ChecksCoherencia, Fila | ACERCA, BANDA y JUSTA (plan §7.2) sobre los encuentros de campania y Dominio que juega CalibracionDeEncuentros. Esa corr… |
| `Adaptacion.cs` | 90 | Adaptacion | Lo unico que miran los modos de juego. Apagada (o en la suite en batch) todo vale 1 y la dificultad fija queda igual. |
| `ChecksCoherencia.AdaptativaReal.cs` | 62 | ChecksCoherencia | CONVERGE, CAMBIO y CALMA sobre partidas de olas de verdad (A06-04). Mismos criterios que las versiones sobre modelo (TOT… |
| `MedibleMoba.cs` | 55 | MedibleMoba | Unico punto que sabe como es la partida MOBA: la lee para el medidor y le pasa las palancas. El MOBA no conoce el contro… |
| `ReposicionDeCampana.cs` | 53 | ReposicionDeCampana | La "reposicion de botiquines" del plan §7.1 en campania y Dominio: ahi nadie cura solo a la escuadra y quien juega flojo… |
| `EngancheMoba.cs` | 38 | EngancheMoba | Engancha la dificultad a la partida MOBA sin que el MOBA sepa nada: lo agrega MedidorDeDesempeno en su mismo objeto. |
| `Interfaces.cs` | 35 | Lectura, IPartidaMedible, IPalancasDeRival | Lo que el medidor lee de un modo que no tiene Soldier ni SupervivienteZombi (hoy MOBA). Contadores acumulados desde el a… |
| `ChecksCoherencia.AdaptativaSemillas.cs` | 34 | ChecksCoherencia | TOT-DDA-CAMBIO usa una sola semilla (100). Esto repite la misma partida en 20 semillas para saber cuantas veces la adapt… |
| `MedibleSecuencia.cs` | 24 | MedibleSecuencia | Misiones en vehiculo: lo que el medidor lee de una Secuencia (vida, caidas, dano recibido). Las palancas las consulta el… |
| `MenuAdaptativo.cs` | 24 | PanelAjustesExtra | El interruptor de la dificultad adaptativa en Configuraciones (menu principal y pausa). |

## Ai — 31 scripts, 7,086 lineas

> Cerebro de una unidad no poseida y el driver que avanza la simulacion.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `AiBrain.cs` | 1401 | CombatStance, AiBrain | Postura de combate de una unidad. Libre es el comportamiento historico y por defecto: las otras dos NO son un camino de … |
| `AiBrain.Tactica.cs` | 835 | AiBrain, CoverSubState | Parte "tactica" del cerebro: coberturas (ordenadas por el jugador o buscadas por el propio enemigo en combate), seguir a… |
| `ChecksCoherencia.GoapModos.cs` | 530 | ChecksCoherencia | GOAP en los modos (Ai/Goap/Modos). Cada modo se abre y se corre sin graficos, en modo Editor, con su propio director. |
| `AgenteGoap.cs` | 381 | AgenteGoap | Conducta GOAP opcional de UNA unidad, enganchada a su AiBrain. Solo toma el control en las conductas especiales (cubrirs… |
| `MedidaGoap.cs` | 308 | MedidaGoap | Segunda vuelta de sub01: juega en modo Play, con el mismo bot, partidas alternando GOAP encendido y apagado. Siempre con… |
| `AiBrain.Navegacion.cs` | 287 | AiBrain | AiBrain (parte): navegacion. Simple a proposito: el NavMeshAgent calcula la ruta y el cuerpo la sigue (SoldierMotor apli… |
| `AiBrain.Sentidos.cs` | 253 | AiBrain | AiBrain (parte): linea de tiro, posturas, cobertura y sensado del enemigo mas cercano. |
| `AiBrain.Herido.cs` | 246 | AiBrain | Bug #087 ("un aliado herido se manda al muere"): antes un aliado con poca vida seguia cargando contra el enemigo (Herido… |
| `ChecksCoherencia.GoapAceptacion.cs` | 231 | ChecksCoherencia | Aceptacion del plan 6.3 que faltaba: plan de menor costo, determinismo y las tres conductas de un oficial en juego. |
| `AiBrain.Vehiculos.cs` | 206 | AiBrain | Pedido explicito: "que los enemigos me ataquen si estoy en el tanque". Antes esto era imposible: el jugador (o cualquier… |
| `Planificador.cs` | 204 | AccionGoap, MetaGoap, Busqueda | Nucleo GOAP sin dependencias de Unity. El mundo es un campo de bits (hasta 64 hechos), las acciones son (precondicion, e… |
| `ActivadorGoap.cs` | 202 | ActivadorGoap, Elegido | Da GOAP a los soldados "con cabeza" de los modos con soldados (campaña, Dominio, bandera, RTS). Cada modo llama a Revisa… |
| `WorldSimulationDriver.cs` | 194 | WorldSimulationDriver | Avanza IA, armas y vehículos cada frame en Play mode real. El test automático no usa esto: simula el mismo paso a mano p… |
| `AiBrain.Granadas.cs` | 186 | AiBrain | Granadas para la IA: (57) los aliados las lanzan contra enemigos agrupados, y los enemigos tambien en DIFICIL; (58) cual… |
| `AiBrain.Revivir.cs` | 157 | AiBrain | Ronda 13 (punto 1): "el companero revivido no me sigue ni obedece ninguna orden". Habia cuatro caminos para revivir (tec… |
| `VigilanteDeAtascos.cs` | 139 | VigilanteDeAtascos, Accion, Registro | Bug #79 (2026-12-15, SC_Operacion, fase Resistir): "se quedaron trabados todos los enemigos aqui, solucionalo". En el in… |
| `DominioDeSoldado.cs` | 132 | Hechos, Acto, Meta | Hechos, acciones y metas del soldado. Todo puro (sin Unity) para poder probarlo aparte. |
| `PathPreview.cs` | 126 | PathPreview | Item 218: vista previa de la ruta. Antes de este item el jugador no tenia forma de saber POR DONDE iba a ir la escuadra:… |
| `ServicioGoap.cs` | 125 | ServicioGoap, PlanAnotado | Planificador compartido con presupuesto de nodos por cuadro, registro de agentes y activacion por unidad o por bando. |
| `AiBrain.Disparo.cs` | 124 | AiBrain | Ronda 11 (puntos 3, 12 y 13): como dispara la IA. Antes cada soldado gatillaba en el mismo tick en que entraba en Attack… |
| `AiBrain.Cargas.cs` | 110 | AiBrain | Bug #106: con una carga explosiva a punto de detonar (CargaExplosiva con la mecha encendida) los aliados de la IA no rea… |
| `DemoGoap.cs` | 107 | DemoGoap | Escena de demostracion (SC_GoapDemo): arma una arena con coberturas, dos bandos con GOAP y el visor. Se reinicia sola. |
| `VisorGoap.cs` | 97 | VisorGoap, Ficha | Visor de depuracion ([F9]): panel con meta y plan de cada unidad GOAP, cartel sobre la cabeza y linea al destino. |
| `AiBrain.ImpactosContraParedes.cs` | 91 | AiBrain | AiBrain (parte): "los enemigos disparan a un edificio" (bug #193). Si la linea de tiro dice que hay vista pero las balas… |
| `AiBrain.Goap.cs` | 87 | IConductaDeIA, AiBrain | Conducta externa opcional (GOAP). Con Conducta == null y sin pedidos de refuerzo, el cerebro es identico al de siempre. |
| `AjustesDeEscuadra.cs` | 82 | AjustesDeEscuadra | Ajustes de la escuadra aliada, editables desde el Inspector. GameObject: "Systems/AjustesDeEscuadra" (componente Ajustes… |
| `AiBrain.Influencia.cs` | 74 | AiBrain | AiBrain (parte): reaccion a las zonas de influencia (D6): salir del fuego y acercarse a un ruido. |
| `AiBrain.Separacion.cs` | 67 | AiBrain | Bug #086 ("los enemigos se solapan"): el NavMeshAgent solo planifica (sin evitacion, ver SyncAgentSettings) y NavService… |
| `InterruptorGoap.cs` | 66 | InterruptorGoap | Interruptor de GOAP en los modos: argumento -goapoff (manda) u opcion de Configuraciones (PlayerPrefs "sp_goap", por def… |
| `GoapEnEscena.cs` | 23 | GoapEnEscena | Activacion por modo o escena: pone GOAP a las unidades del bando elegido, incluidas las que aparezcan despues. |
| `AiState.cs` | 15 | AiState | — |

## Ambiente — 26 scripts, 4,209 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `ChecksCoherencia.TotalAmbiente.cs` | 592 | ChecksCoherencia | Las pruebas TOT-AMB-* del plan §9. Corren con ChecksTotal.CorrerTodos -tot TOT-AMB y con la coherencia. |
| `NivelAmbiente.cs` | 336 | EstadoAmbiente, Interaccion, NivelAmbiente | Base de los niveles de demostracion: arma todo por codigo (la escena solo tiene este componente), mueve jugador, enemigo… |
| `HelicopteroDeAtaque.cs` | 270 | FaseDelHeli, HelicopteroDeAtaque | Helicoptero artillado, enemigo o aliado. Orbita Ancla, barre con su reflector y, al encontrar un blanco del otro bando, … |
| `ChecksCoherencia.Temporal.cs` | 251 | ChecksCoherencia | — |
| `NivelTemporal.cs` | 249 | NivelTemporal | Nivel 2, "Ojo del temporal": un caserio bajo un huracan con un tornado suelto. Juntar cinco bidones, encender el generad… |
| `KitDeAmbiente.cs` | 243 | KitDeAmbiente, Sacudida | Materiales, particulas, sonidos sintetizados (originales) y sacudida de camara de las mecanicas de ambiente. |
| `ClimaEnModos.cs` | 242 | PeligroDeModo, ClimaEnModos, Entrada | Los peligros de ambiente dentro de modos que ya existen. No edita escenas ni codigo de esos modos: al cargar la escena s… |
| `Huracan.cs` | 234 | FaseDelHuracan, Huracan | Huracan de zona: rafagas anunciadas que empujan (a cubierto de una pared no), desvian balas y tiran objetos; despues de … |
| `TrenPeligroso.cs` | 211 | FaseDelTren, TrenPeligroso | Tren sobre vias entre Origen y Destino: avisa con barreras de luces rojas, bocina y franja en el piso, pasa y arrolla to… |
| `NivelVias.cs` | 171 | NivelVias | Nivel 1, "Playa de maniobras": de noche, cruzar tres vias con trenes, cortar las cuatro balizas que blindan al helicopte… |
| `HudAmbiente.cs` | 160 | HudAmbiente | Cartelera de los niveles de demostracion (lienzo en espacio de camara: sale en las capturas). |
| `Afectables.cs` | 146 | Bando, IConBando, Afectables | A quien toca un peligro del ambiente: cualquier cosa con Health y collider (soldado, superviviente, infectado, jugador d… |
| `AutoPartidaAmbiente.cs` | 142 | AutoPartidaAmbiente | Solo con "-ambauto <carpeta>": el bot juega el nivel en Play, saca capturas, escribe auto.txt y cierra. Cierra siempre: … |
| `Tornado.cs` | 136 | Tornado | Tornado: recorre sus puntos, arrastra en espiral a todo lo que tiene vida dentro del radio, levanta y dana en el nucleo … |
| `TormentaDeCuenca.cs` | 130 | TormentaDeCuenca | Prueba de un peligro de ambiente en un nivel viejo, detras de un interruptor (apagado por defecto): en el capitulo 6 de … |
| `Hostil.cs` | 106 | Hostil | Saqueador de los niveles de demostracion: avanza hasta tener linea de tiro y dispara. Los peligros lo afectan igual que … |
| `MedirClima.cs` | 91 | MedirClima | Mide un nivel de campana u Operacion jugado por el piloto de grabacion (Assets/ZzGrabador, que en batch juega sin grabar… |
| `Peligro.cs` | 86 | Peligro, Viento | Base de las mecanicas de ambiente. Se colocan en cualquier nivel agregando el componente: avanzan solas en Play; con Man… |
| `FotosDeClima.cs` | 84 | FotosDeClima | "-ambfotos <carpeta>" en cualquier partida automatica en Play: saca una foto desde la camara del jugador y otra de cerca… |
| `JugadorAmbiente.cs` | 67 | MandoAmbiente, JugadorAmbiente | Lo que el jugador (teclado, mando o bot) le pide al personaje en un paso. Lo del personaje viaja en un ComandoDeJugador … |
| `MenuDeTemporal.cs` | 61 | MenuDeTemporal | Boton "CATASTROFES" del menu principal y su panel con los dos niveles. |
| `BotAmbiente.cs` | 60 | BotAmbiente | Juega un nivel solo con lo que puede hacer una persona: moverse, apuntar, disparar y mantener E. |
| `Resguardo.cs` | 45 | Resguardo | Zona techada y cerrada: adentro el huracan y el tornado no empujan, no arrastran y no danan. Se coloca en el centro de l… |
| `BuilderAmbiente.cs` | 41 | BuilderAmbiente | Genera las dos escenas de demostracion (un solo componente cada una) y las suma a la lista de la build. |
| `MallasDeAmbiente.cs` | 36 | MallasDeAmbiente | Superficie de revolucion con uv (vuelta, altura 0..1): radio = perfil(h). |
| `Oido.cs` | 19 | Oido | Una sola respuesta a "oye ese ruido desde donde esta?" para soldados, infectados, civiles y animales: el radio de cada u… |

## Bestiario — 29 scripts, 5,116 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `InfectadoDeBestiario.cs` | 703 | InfectadoDeBestiario, Base, DatosDeAtaque | Un tipo del bestiario en la partida: un Infectado cuyo cuerpo, movimiento, ataque, defensa, habilidad y muerte salen de … |
| `Siluetas.cs` | 570 | CuerpoDeBestiario | Cuerpo armado por codigo de un tipo: silueta (familia) + adorno + paleta, con su animacion procedural. Sirve igual para … |
| `ChecksCoherencia.BestiarioTotal.cs` | 519 | ChecksCoherencia, Juego, Resultado | Conteo oficial (PLAN_FASE_TOTAL §5.2): un tipo cuenta si pasa las cuatro pruebas; el resto son variantes. D1 firma: difi… |
| `ChecksCoherencia.Bestiario.cs` | 497 | ChecksCoherencia, Sala | El superviviente queda mirando para el otro lado (los que acechan avanzan). |
| `PantallaDeBestiario.cs` | 246 | PantallaDeBestiario, VistaDeBestia | Bestiario del menu: familia -> tipo -> modelo girando, mecanicas, descripcion y como ganarle. |
| `NeutralesDeBestiario.cs` | 204 | NeutralesDeBestiario | Bestias sueltas, neutrales, en los modos de soldados (campaña y Dominio). Apagado de fabrica. El bestiario solo sabe ata… |
| `Senas.cs` | 201 | CuerpoDeBestiario | Señas de cada modulo: una pieza grande por movimiento, ataque, defensa y habilidad. Sirven para leer la mecanica de lejo… |
| `Peligros.cs` | 192 | TipoDePeligro, Peligro, CampoDePeligros | Lo que queda suelto en la arena (proyectiles, marcas, charcos, minas, telas) y lo comun a todo el bestiario. Lo avanza l… |
| `BuilderBestiario.cs` | 178 | BuilderBestiario | Escena del desfile y capturas del bestiario (-executeMethod SP.EditorTools.BuilderBestiario.Todo, con dispositivo grafic… |
| `ChecksCoherencia.BestiarioBusqueda.cs` | 177 | ChecksCoherencia | Herramienta de diseño, no es una prueba: mide D2 y D3 SOLO en las arenas de seleccion (nunca en las de validacion) y, pa… |
| `Catalogo.cs` | 165 | Silueta, Adorno, FichaDeEnemigo | Formas de cuerpo (cada una es una familia del bestiario) y piezas que se les cuelgan. |
| `ChecksCoherencia.BestiarioJuez2.cs` | 159 | ChecksCoherencia | SEGUNDO JUEZ del conteo del bestiario (sub28, A14-01). Se midio UNA vez con el catalogo ya congelado (juez2.txt, 106 de … |
| `DesfileDeBestiario.cs` | 148 | DesfileDeBestiario | Escena de desfile (SC_Zombi_Desfile): los tipos formados por familia, una fila cada una; la camara las recorre. |
| `Modulos.cs` | 137 | Locomocion, Ataque, Defensa | Las mecanicas base del bestiario. Cada tipo es una combinacion de una de cada lista; lo unico de cada valor vive en Infe… |
| `ChecksCoherencia.BestiarioConsejos.cs` | 122 | ChecksCoherencia | Prueba de los consejos en el Poligono real, con la entrada de un jugador simulada (ComandoDeJugador): 10 tipos al azar, … |
| `ConteoDeSiluetas.cs` | 106 | SiluetasEnMascara, Mascara | D4 (PLAN §5.2): mascara de frente y de perfil de cada tipo, 64x64 sobre una ventana fija de 4x4 m (metros reales, sacada… |
| `BestiarioPoligono.cs` | 86 | BestiarioPoligono | Poligono (PLAN_FASE_TOTAL §5.4): se elige un tipo en el bestiario y se lo enfrenta en una arena sin olas, con su ficha e… |
| `ChecksCoherencia.BestiarioSoldados.cs` | 85 | ChecksCoherencia | Abre la escena real, suelta las bestias y comprueba las dos direcciones: ellas lastiman soldados y las balas las matan. |
| `ChecksCoherencia.BestiarioJuez.cs` | 84 | ChecksCoherencia | JUEZ INDEPENDIENTE del conteo del bestiario (A13-01, sub26). Quien ajusta fichas o mecanicas NO mira esta arena. El crit… |
| `BestiarioEnCampana.cs` | 81 | BestiarioEnCampana | Algunos tipos del bestiario sueltos en los capitulos de la campaña de zombis. Apagado de fabrica: se prende desde la pan… |
| `Voces.cs` | 77 | Voces | Voz sintetizada (original) de cada tipo: el timbre lo da la familia y la altura el tipo. 0 = llamado, 1 = aviso de ataqu… |
| `AntiTrabas.cs` | 68 | AntiTrabas | Red de seguridad de la supervivencia con bestiario (A05-01): si quedan pocos enemigos y durante 15 s nadie lastima a nad… |
| `ChecksCoherencia.BestiarioAntiTrabas.cs` | 57 | ChecksCoherencia | — |
| `ChecksCoherencia.BestiarioTrabas.cs` | 50 | ChecksCoherencia | Con una escuadra que no puede morir, la ola tiene que terminar igual: ningun tipo queda escondido, inalcanzable o imposi… |
| `BestiarioEnOlas.cs` | 47 | BestiarioEnOlas | La supervivencia con el bestiario: se activa desde la pantalla del bestiario; la partida normal no cambia. |
| `NeutralesDelMoba.cs` | 44 | NeutralesDelMoba | Los campamentos neutrales del MOBA con tipos del bestiario (interfaz SP.Moba.NeutralesMoba). Va con el mismo interruptor… |
| `ChecksCoherencia.BestiarioCampana.cs` | 43 | ChecksCoherencia | La alarma corta las apariciones: el que guia espera a la segunda bestia antes de seguir (el bot, segun lo rapido que jue… |
| `ReservaDeBestias.cs` | 37 | ReservaDeBestias | Las bestias retiradas se guardan apagadas y vuelven a usarse (R5): armar un cuerpo son decenas de objetos. |
| `ChecksCoherencia.BestiarioMoba.cs` | 33 | ChecksCoherencia | — |

## Camera — 2 scripts, 1,164 lineas

> Rig de camara: hombro, RTS, transiciones, sacudidas, zoom.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CameraRig.cs` | 1118 | ControlMode, CameraRig | Posee la cámara y delega su posición en el modo activo (FPS u RTS). |
| `CameraFxSettings.cs` | 46 | CameraFxSettings | Interruptor global de los efectos de camara (sacudida, balanceo al caminar, viñeta de velocidad, destellos, latido). Es … |

## Campana — 15 scripts, 1,916 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `DirectorDeMision.cs` | 366 | DirectorDeMision | Interpreta una mision de la libreta sobre cualquier mapa. No conoce ninguna mision en particular: solo los ocho tipos de… |
| `ChecksCoherencia.Campana.cs` | 358 | ChecksCoherencia, UniCliente | UNI-CAMPANA-*: LA LIBRETA. Todo son datos: las pruebas recorren las misiones que haya. |
| `PobladorDeMision.cs` | 186 | PoblacionDePaisaje, PobladorDeMision | Que vive en cada paisaje. Datos: agregar un paisaje es agregar una fila. Fauna del lugar que huye o ignora, y solo gente… |
| `PantallaDeLibreta.cs` | 153 | PantallaDeLibreta | Menu de LA LIBRETA: actos arriba, las tres campanas del acto con sus misiones y la hoja de la mision elegida. Muestra y … |
| `AmbienteDeMision.cs` | 127 | AmbienteDeMision, Aspecto, Caida | Vista: con el mismo mapa cambia la luz, la bruma, el suelo y lo que cae. No toca colisiones, navegacion ni reglas. |
| `MisionActiva.cs` | 118 | MisionActiva, LugaresDeMapa | La mision elegida en el menu (o por el anfitrion de una sala) y que se termino. Con una mision activa, los mapas compart… |
| `ModeloDeMision.cs` | 116 | TipoDeObjetivo, Lugar, ClimaDeMision | Lugares que tienen todos los mapas con dos bases y cinco puntos. La mision no conoce coordenadas. |
| `MonstruosDeMision.cs` | 108 | MonstruosDeCampana, MonstruosDeMision | Los infectados de las olas sueltos en LA LIBRETA. Que campañas los llevan, cuantos y cuales sale de Resources/Campana/Mo… |
| `Libreta.Acto2.cs` | 65 | Libreta | Malvinas. Se cuenta desde la camilla y desde los conscriptos: frio, cartas, companeros. Sin banderas, sin nombrar unidad… |
| `Libreta.Acto1.cs` | 62 | Libreta | — |
| `Libreta.Acto3.cs` | 57 | Libreta | — |
| `Libreta.Acto4.cs` | 57 | Libreta | — |
| `Libreta.Acto5.cs` | 57 | Libreta | — |
| `SistemasDeCampana.cs` | 57 | SistemasDeCampana | Todo lo que un nivel de campana trae en su escena para poder jugarse (camaras, HUD, mando, pausa, resultado, simulacion … |
| `EstadoDeMision.cs` | 29 | EstadoDeMision | Foto de la mision para la red o para retomar: la toma la autoridad y la aplica quien no simula. Los soldados viajan apar… |

## Catalog — 3 scripts, 182 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaCatalog.cs` | 131 | CursadaCatalog | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaEffectInfo.cs` | 37 | CursadaEffectInfo | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaEffectKind.cs` | 14 | CursadaEffectKind | VFXFinal · WP-28 · efectos de cursada (U-03) |

## Combat — 16 scripts, 3,820 lineas

> Vida, dano, armas, proyectiles y catalogo.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `Projectile.cs` | 1321 | Projectile, EfectoPendiente | Viaja, comprueba su propio impacto por distancia (sin física) y se devuelve solo al pool. Nunca lo instancia nadie salvo… |
| `WeaponHolder.cs` | 1044 | WeaponChangedEvent, WeaponHolder | Un solo evento para "este soldado tiene otra arma puesta", sin importar el camino (recogida del piso, ciclado 1/2/3, IA)… |
| `Health.cs` | 310 | Health | Única responsabilidad: llevar la cuenta de puntos de vida y avisar cuando cambian o llegan a cero. No sabe que existe un… |
| `Granada.cs` | 297 | Granada | Granada de mano (tecla [G], ronda 7). Se tira con una parabola que ella misma calcula: la vista previa que se dibuja al … |
| `HitboxCabeza.cs` | 166 | HitboxCabeza | Bug #044: "si le apunto y disparo en la cabeza deberia decir HEADSHOT; debe haber un cubo de collider especial para la c… |
| `NoFrenaBalas.cs` | 164 | NoFrenaBalas, SuperficieVisible | Marcador (#409/#410, "bug de colliders de disparos"): el collider SIGUE frenando el movimiento (NavService.BlocksMovemen… |
| `WeaponModels.cs` | 142 | WeaponModels | Carga (y cachea) los prefabs de arma real armados por SP.EditorTools.WeaponPrefabBuilder a partir de los FBX de Assets/A… |
| `ProjectilePool.cs` | 128 | ProjectilePool | Dueño del pool de proyectiles. Cero Instantiate en combate: todo pasa por acá. El pool en sí (ObjectPool<T>) es estado d… |
| `WeaponCatalog.cs` | 85 | WeaponCatalog, Spec | Estadísticas y color de cada arma, en un solo lugar. Las armas recogibles del piso (WeaponPickup) y las teclas rápidas 1… |
| `WeaponPickup.cs` | 81 | WeaponPickedUpEvent, WeaponPickup | Cubo en el mundo que representa un arma. Al equiparla (E cerca), cambia el arma del soldado: daño, cadencia y el color d… |
| `TeamCombatState.cs` | 34 | TeamCombatState | — |
| `Bandos.cs` | 13 | Bandos | Una sola pregunta para todo lo que la campana le da a un bando y no al otro. En los modos de bandos iguales (RTS, bander… |
| `IWeapon.cs` | 13 | IWeapon | Contrato mínimo de un arma equipable. Un arma cuerpo a cuerpo puede implementar esto sin implementar recarga (eso vive e… |
| `WeaponKind.cs` | 11 | WeaponKind, ReticleStyle | Los tres primeros se mantienen (los serializa el prefab de armas del piso); los nuevos se agregan al final para no corre… |
| `RoleType.cs` | 6 | RoleType | Flanker se agrega al final: el enum se serializa en las escenas. |
| `TeamId.cs` | 5 | TeamId | — |

## Composition — 1 scripts, 59 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaInstaller.cs` | 59 | CursadaInstaller | VFXFinal · WP-28 · efectos de cursada (U-03) |

## Controller — 3 scripts, 267 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaPostDirector.cs` | 175 | CursadaPostDirector | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaPostController.cs` | 79 | CursadaPostController | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `ICursadaPassOutput.cs` | 13 | ICursadaPassOutput | VFXFinal · WP-28 · efectos de cursada (U-03) |

## Core — 66 scripts, 11,372 lineas

> Servicios sin escena: bus de eventos, registros, grilla espacial, navegacion, pools, idioma, dificultad.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `SesionLog.cs` | 954 | IEstadoGuardable, SnapSoldado, SnapVehiculo | Una mision (o cualquier sistema) con estado propio que entra en el registro de sesion y se puede restaurar. |
| `WaypointGraph.cs` | 724 | WaypointGraph, NodeMinHeap | ITEM 226 -- Grafo de waypoints (grilla + A* sobre el plano XZ). POR QUE EXISTE (y por que NO es una optimizacion). El mo… |
| `CapturasDeBuild.Combate.cs` | 527 | CapturasDeBuild | R13 T0: tomas de combate (cuchillo, cohetes contra el heli, revivir) y del tanque. |
| `GrabadorDePartida.cs` | 437 | GrabadorDePartida, Item, CapturaDeAudio | Graba la partida a un MP4 (con sonido) y deja, junto al video, un registro de eventos con el tiempo EXACTO del video (fa… |
| `CapturasDeBuild.Lista.cs` | 434 | CapturasDeBuild, Grupo, ResPerf | Ronda 13, T0 (2026-11-16): lista ordenada de tomas del arnes "-capturas" y ayudantes comunes. Las tomas viven en Captura… |
| `Coberturas.cs` | 432 | Coberturas | Los puntos de cobertura del mapa: donde pararse para tener un obstaculo entre uno y el enemigo. Que cuenta como obstacul… |
| `SubidaDeBug.cs` | 416 | ReporteSubida, SubidaDeBug, Respuesta | Todo lo que viaja al Sheet en un reporte. imagen: JPG ya comprimido; datosJson: objeto JSON {"Columna":valor,...}. |
| `LocTextos.cs` | 399 | LocTextos | Textos del tutorial y de la mision en ingles (item 27). Loc los suma a su tabla al iniciar; la clave es el texto origina… |
| `BancoDeRafagas.cs` | 379 | BancoDeRafagas, Fila, FisicaMedida | 2026-12-15 (pedido "picos de ms con MUCHOS cohetes y destruir y destruir"): banco REPRODUCIBLE de rafaga de cohetes con … |
| `CapturasDeBuild.cs` | 350 | CapturasDeBuild | Capturas DESDE LA BUILD para validar un cambio de antes/despues (2026-11-13): "StrategicPoint.exe -capturas <carpeta>" e… |
| `PartidaGuardada.cs` | 324 | PartidaGuardadaDatos, PartidaGuardada, Info | v2 (Cola #2, 2026-11-27): resumen legible del progreso de los objetivos al guardar (terminal, salida norte, puestos, tom… |
| `ContextoDeBug.cs` | 310 | ContextoDeBug, Vigilante | Columnas nuevas del reporte de bugs (plan de Opus 5.5: Docs/PLAN_columnas_bugs_opus.md, 2026-11-08). Un solo armador par… |
| `ReporteDeBug.cs` | 296 | ReporteDeBug | Pedido: "cuando apriete U para reportar, que me abra un cuadro de dialogo para escribir, que se ponga en PAUSA hasta que… |
| `NavService.cs` | 287 | NavService | EL PEGAMENTO QUE FALTABA. El proyecto ya tenia WaypointGraph (A*) y FlowField, escritos y cubiertos por la suite headles… |
| `Coberturas.Puntuada.cs` | 275 | CoberturasPuntuadas, Eleccion | Eleccion PONDERADA de cobertura (pedido: "que la IA use las coberturas al atacar con decisiones ponderadas segun su vida… |
| `NavMeshViva.cs` | 251 | NavMeshViva | EL NAVMESH QUE SE QUEDABA CON LOS MUROS EN PIE. El NavMesh se hornea en el editor y en partida no cambiaba nunca. Cuando… |
| `Events.cs` | 238 | DamageTakenEvent, HealedEvent, EntityDiedEvent | Eventos: structs inmutables. Nunca llevan una referencia a un MonoBehaviour, solo ids, posiciones y valores. Es la única… |
| `Dificultad.cs` | 235 | NivelDificultad, Dificultad, Perfil | Dificultad de la partida: se elige al tocar JUGAR y reparte "potenciadores" de vida y dano a tres grupos: los ENEMIGOS, … |
| `CapturasDeBuild.Ronda17.cs` | 233 | CapturasDeBuild | Ronda 17: tomas ANTES/DESPUES del atlas. Usa SOLO APIs que ya existian en la build anterior (lo nuevo se lee por reflexi… |
| `CapturasDeBuild.Mundo.cs` | 229 | CapturasDeBuild | R13 T0: tomas del mundo (inicio, reservas, salida norte, patio del tanque, plaza, camion, desierto, huida, compuerta, al… |
| `FlowField.cs` | 222 | FlowField | Item 227: campo de flujo. ADVERTENCIA HONESTA SOBRE CUANDO USARLO. Este proyecto mueve a los soldados en linea recta (So… |
| `Loc.cs` | 210 | Idioma, Loc, LocTraductor | Localizacion (item 27), espanol -> ingles. El texto original del juego es la CLAVE (no hay tablas de ids que mantener): … |
| `Vegetacion.cs` | 204 | Vegetacion | Arbustos y bosques del terreno jugable (la mancha incluye 1,5 m de margen alrededor de cada arbol y matorral). Pedido ex… |
| `Deslizador.cs` | 198 | Deslizador | Resolucion de colision para cuerpos que se mueven ESCRIBIENDO EL TRANSFORM, que es como se mueve todo en este proyecto: … |
| `SpatialGrid.cs` | 192 | SpatialGrid | ActorRegistry.FindNearest(EnemyInRange) barre linealmente TODOS los soldados en cada llamada. AiBrain.Tick() llama a esa… |
| `ActorRegistry.cs` | 175 | ActorRegistry | Registro simple de soldados vivos en la escena, para consultas de distancia y de sensado. Sustituye a FindObjectOfType. |
| `ValidacionDeBuild.cs` | 162 | ValidacionDeBuild | 2026-11-27: "StrategicPoint.exe -validar <carpeta>" hace UNA corrida directo contra la build: desde el menu elige cada t… |
| `EventBus.cs` | 133 | EventBus, ActionDisposable | Bus de eventos desacoplado: los emisores publican, los oyentes se suscriben. Ninguno de los dos se conoce entre sí. |
| `ApoyoEnElPiso.cs` | 132 | ApoyoEnElPiso | Nadie deberia estar flotando ni enterrado, y habia de los dos. En SC_TestLevel -- la escena que arma la suite headless -… |
| `ObjectPool.cs` | 117 | IPoolable, ObjectPool | Un objeto agrupable sabe reiniciarse al salir del pool y limpiarse al volver. |
| `PruebaEnPlayer.cs` | 109 | PruebaEnPlayer, Mirador | Prueba de la build SIN tocar el mouse ni el foco: "StrategicPoint.exe -pruebaop [-pruebaop-seg 60]" entra solo al nivel … |
| `ModoDios.cs` | 104 | ModoDios, VigilanteDeVelocidadDios | MODO DIOS ([F4]): nadie del bando del jugador recibe dano. Ni el soldado que manejas, ni la escuadra ni el civil. El tan… |
| `DificultadAdaptativa.cs` | 103 | DificultadAdaptativa | Bug #240 ("que vayan variando los danos de los enemigos"): la PALANCA DE DANO de la dificultad adaptativa (SP.Adaptativa… |
| `MetricasDeBuild.cs` | 100 | MetricasDeBuild, Corredor | Modo de medicion para builds: `Juego.exe -spmetrics` carga SC_Gameplay desde el menu (o donde este), espera 6 s de calen… |
| `WorldSystemsRegistry.cs` | 97 | WorldSystemsRegistry | Mismo patron que ActorRegistry, pero para los tres tipos que WorldSimulationDriver necesita recorrer cada frame. Antes e… |
| `AyudaDebugger.cs` | 94 | AyudaDebugger | Bugs #045 y #048: Ctrl+Borrar es el atajo de Unity (URP) para el "Rendering Debugger" (Display Stats, Frequently Used, R… |
| `SueloDeTerreno.cs` | 83 | SueloDeTerreno, Puente | Niveles sobre Unity Terrain (no sobre el piso plano de y=0). Va en el objeto del nivel y contesta, sin fisica ni busqued… |
| `AuditoriaDeCamaras.cs` | 74 | AuditoriaDeCamaras | #53/#54 (2026-12-15): en la Operacion Cuartel la pantalla se veia "tapada" por una camara que no era la del jugador: una… |
| `IluminacionTactica.cs` | 74 | IluminacionTactica | LA LUZ COMO RIESGO (diseño del nivel). De noche, un enemigo solo te ve a distancia completa si estas ILUMINADO: bajo una… |
| `AjustesDeDano.cs` | 73 | AjustesDeDano | Pedido 2026-11-13: "sliders para regular dano propio y dano enemigo; ese coeficiente se aplica global; con sliders y num… |
| `CapturasDeBuild.R15.cs` | 73 | CapturasDeBuild | Ronda 15: capturas del atlas (ANTES con la build del 18/11 14:44, DESPUES con la actual) de lo que se ve en pantalla de … |
| `PisoReal.cs` | 69 | PisoReal | Bugs #287/#294 (cosas que "levitan" tras una explosion; marcas en el aire): el piso REAL bajo un punto, sin contar lo qu… |
| `GameLog.cs` | 67 | GameLog | Log de flujo de juego (menú, pausa, victoria/derrota, ordenes de alto nivel) separado a propósito de TestLog: TestLog es… |
| `CapturasDeBuild.Reportes17.cs` | 66 | CapturasDeBuild | R14: recrea la camara exacta de los 31 reportes del 17/11 (F2 del tester) para tener el ANTES y el DESPUES de cada nota.… |
| `ProgresoDeNiveles.cs` | 64 | ProgresoDeNiveles | Ronda 19 (plan R19 v2, punto 1, tarea A1): que niveles del menu se terminaron y el mejor tiempo de cada uno. Estatico y … |
| `ComandosDeDepuracion.cs` | 57 | ComandosDeDepuracion | Ronda 11 (punto 15): comandos de prueba para reproducir a mano el caso "muere el soldado que manejo" y ver si viene el m… |
| `InteligenciaDeEnemigos.cs` | 54 | InteligenciaDeEnemigos | Pedido explicito: "en rojo los enemigos solamente los que los aliados hayan visto o vos hayas visto o te hayan disparado… |
| `PerfSec.cs` | 50 | PerfSec | 2026-12-15 (pedido "picos de ms con muchos cohetes"): cronometros por SECCION que funcionan tambien en la build (no solo… |
| `ReinicioDeEstaticos.cs` | 43 | ReinicioDeEstaticos | Con "Enter Play Mode sin recarga de dominio" los estaticos sobreviven entre una corrida y la otra (modo dios, regeneraci… |
| `RecursosCache.cs` | 41 | RecursosCache | Resources.Load con memoria: el primer pedido carga, los siguientes salen de un diccionario. No guarda los fallos (un .mp… |
| `BuscarHijo.cs` | 34 | BuscarHijo | Busca un hijo por nombre (o por ruta "A/B/C") recorriendo SOLO los hijos directos de cada nivel. Mismo resultado que Tra… |
| `CargadorDeEntorno.cs` | 33 | CargadorDeEntorno | EL ENTORNO DE SC_Operacion VIVE EN TRES ESCENAS ADITIVAS (cuartel, ruta, ciudad). Cada sector es la raiz de su propia es… |
| `DificultadVigilante.cs` | 33 | DificultadVigilante | C2 (2026-12-14): "todos los coeficientes de dificultad, sin excepcion". La vida solo se escalaba al arrancar la partida … |
| `LocAjustes.cs` | 33 | LocAjustes | PM2: textos nuevos de Configuraciones, de la reasignacion de controles y de los subtitulos, en ingles. Loc los suma a su… |
| `SceneLoader.cs` | 33 | SceneLoader | Unico punto de entrada para cambiar de escena en el juego real. Antes cada pantalla (menu, victoria/derrota, pausa, tuto… |
| `BarreraSoloEnemigos.cs` | 32 | BarreraSoloEnemigos | Collider que bloquea al jugador y a sus aliados pero DEJA PASAR a los enemigos: lo llevan las entradas de las reservas (… |
| `RaicesDeEscena.cs` | 29 | RaicesDeEscena | Busca un objeto que es RAIZ de escena por su nombre. Recorre solo las raices de las escenas cargadas (decenas de objetos… |
| `CapturasDeBuild.Subida.cs` | 28 | CapturasDeBuild | Prueba REAL de la subida al Sheet desde la build: abre el dialogo [U], confirma con una nota de prueba y espera la respu… |
| `WebGlOptimizador.cs` | 27 | WebGlOptimizador | Ajustes de ejecucion solo para la build WebGL, sin tocar los assets de calidad de PC: el navegador corre en un solo hilo… |
| `TestLog.cs` | 25 | TestLog | Logueo con timer para el test de integración. [t=0.00s] mensaje. |
| `CamaraPrincipal.cs` | 22 | CamaraPrincipal | Camara principal cacheada: Camera.main busca por tag en cada llamada; aqui se resuelve una vez y solo se vuelve a buscar… |
| `AjusteDeTiempoFisico.cs` | 17 | AjusteDeTiempoFisico | Pedido "picos de ms con muchos cohetes": Unity recupera el tiempo perdido de un frame lento ejecutando varios pasos de f… |
| `Decorado.cs` | 17 | Decorado | Los primitivos de Unity nacen con colisionador y Destroy recien lo saca al final del cuadro: mientras tanto es solido. U… |
| `RelojDeJuego.cs` | 17 | RelojDeJuego | Unico punto de runtime que escribe Time.timeScale (pausa, camara lenta, cinematicas, modo dios). En una sesion de red no… |
| `PuntoMasCercanoDeCollider.cs` | 14 | PuntoMasCercanoDeCollider | Physics.ClosestPoint solo vale para caja, esfera, capsula y malla convexa: con otro collider avisa en el log y devuelve … |
| `PisoCaminable.cs` | 8 | PisoCaminable | Marca un piso que se camina pero no es terreno (tablero de puente): no cuenta como pared para el motor ni para la grilla… |

## Demo — 1 scripts, 671 lineas

> Corredor de demo automatica.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `AutoDemoRunner.cs` | 671 | AutoDemoRunner | Corre las 4 fases del guion de prueba en Play mode real (no en Edit mode como HeadlessTestRunner): usa las mismas APIs p… |

## Dominio — 22 scripts, 4,536 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `TiendaDeUnidades.cs` | 663 | UnidadDeDominio, PedidoEnCamino, TiendaDeUnidades | Algo comprado que ya esta en el campo. |
| `DominioHud.cs` | 644 | RotulosDePuntos, DominioHud, Ficha | DOMINIO (7.H): barra con las 5 banderas, puntajes, reloj, creditos e ingreso, mando, tienda, resultado y banderas en el … |
| `DominioDirector.cs` | 643 | DominioDirector | DOMINIO (7.H): director de la partida. Une banderas, Marcador, Economia y Tienda, y es la API que usan el mando, el coma… |
| `ComandanteIA.cs` | 440 | ComandanteIA, Escuadra | DOMINIO (7.H): comandante enemigo. Misma economia y catalogo que el jugador (mas los especiales). Cada 3 s compra segun … |
| `Marcador.cs` | 344 | ReglasDeDominio, FaseDePartida, MotivoDeFin | DOMINIO (7.H): reglas de captura y puntaje como logica pura. No usa UnityEngine: el director le pasa la presencia de cad… |
| `MandoDeDominio.cs` | 334 | MandoDeDominio, Orden, Pedido | DOMINIO (7.H): mando del jugador sobre lo que ya existe (posesion, vista tactica, seleccion). Ordenes rapidas a las band… |
| `SimulacionDeDominio.cs` | 186 | ResultadoDeSimulacion, SimulacionDeDominio, Tropa | DOMINIO sin escena: el mismo Marcador, Economia y catalogo, con tropas abstractas que caminan y se disparan. Determinist… |
| `CatalogoDeUnidades.cs` | 184 | TipoDeCompra, CategoriaDeCompra, TipoDeBaja | DOMINIO (7.H): que se puede comprar, cuanto cuesta y con que topes. Datos y validacion puros. |
| `PilotoDeDominio.cs` | 169 | PilotoDeDominio | Juega el bando del jugador en DOMINIO (-bot dominio): compra, reparte la tropa entre banderas y deja constancia. |
| `PuertosDeDominio.cs` | 144 | ITropaDeDominio, ITiendaDeDominio, TropaSoldado | DOMINIO (7.H): lo que el mando, el comandante enemigo y el HUD necesitan del resto del modo. La tienda la conecta el int… |
| `Economia.cs` | 138 | Economia, RescateDeFusilero | DOMINIO (7.H): creditos de los dos bandos. Logica pura: se engancha a un Marcador (de ahi salen las banderas y los premi… |
| `SerieDeDominio.cs` | 120 | SerieDeDominio | Serie de partidas de DOMINIO en modo Play con la IA real (PilotoDeDominio contra el comandante), para medir el equilibri… |
| `Bandera.cs` | 106 | Bandera | DOMINIO (7.H): bandera capturable en la escena. Solo mide presencia y muestra su estado: las reglas viven en Marcador. |
| `OfertaDeReclutamiento.cs` | 100 | SeccionDeTienda, DestinoDeCompra, OfertaDeReclutamiento | Hacia donde van los refuerzos elegidos: cambia que conviene ofrecer primero. |
| `EstrategiaDeDominio.cs` | 60 | EstrategiaDeDominio | Decisiones simples y compartidas por el piloto automatico y la simulacion IA contra IA: que comprar y a donde ir. |
| `DominioAuto.cs` | 59 | DominioAuto | Solo con "-dominioauto <carpeta>": el piloto contra el comandante rival, a paso fijo y sin mirar, hasta que la partida t… |
| `AjustesDePartida.cs` | 43 | AjustesDePartida | DOMINIO (7.H, P5.9): lo que se elige en el menu antes de entrar (duracion y meta; la dificultad es la del juego). |
| `DesafioDeDominio.cs` | 35 | DesafioDeDominio | Cuanto aprieta el rival en una partida real (lo aplica el director al arrancar; las reglas puras no lo ven). |
| `EntradaDeTienda.cs` | 34 | EntradaDeTienda | Teclado de la tienda (controlador): traduce teclas a acciones de DominioHud, que solo muestra. |
| `MapaDeDominio.cs` | 31 | MapaDeDominio | CRUCE DE CAMINOS (7.H): medidas del mapa. Simetrico por giro de 180 grados. Las usan el plano (Editor), la simulacion IA… |
| `Cuartel.cs` | 30 | Cuartel | DOMINIO (7.H): base de un bando. Puntos donde aparecen los reclutas y los vehiculos comprados. |
| `ChecksCoherencia.DominioNavegacion.cs` | 29 | ChecksCoherencia | COH-DOM-OBST (A01, punto 10): vehiculos y torretas de Dominio recortan el NavMesh mientras estan quietos. |

## Editor — 540 scripts, 126,197 lineas

> Herramientas de Editor: suite headless, constructores de escena, pipelines de arte.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `HeadlessTestRunner.cs` | 4392 | HeadlessTestRunner, BenchResult, StressResult | Construye el entorno de prueba (suelo, obstáculos, prefabs, 3 soldados, cámara, UI, pool de proyectiles) y corre las 3 f… |
| `HeadlessTestRunner.Fases8a12.cs` | 1617 | HeadlessTestRunner | HeadlessTestRunner (parte): fases 8 a 12 de la suite. |
| `BlockoutArtDresser.cs` | 1320 | BlockoutArtDresser | "Implementa arte en todo": viste el BLOCKOUT (cubos grises) con los prefabs de arte de Assets/_Project/Prefabs/ArteMundo… |
| `ChecksBugs065.Hoy.cs` | 1314 | ChecksBugs065 | Tanda del 2026-11-06 (bugs #345-#353 + "distinguir asalto y francotirador"). Cada check deja capturas en Assets/Validaci… |
| `ArtSetup.cs` | 1064 | ArtSetup, Prop, RecalibrarAlturaAlReimportar | Pipeline de importacion del arte de Assets/ARTS. Es una herramienta y no un README con pasos a mano a proposito: el arte… |
| `ValidadorJugabilidad.cs` | 966 | ValidadorJugabilidad, Fs | Validador de jugabilidad de la Operacion Cuartel (Informes/11_Validacion_jugabilidad.md). Un "jugador automatico" que re… |
| `WorldArtPipeline.cs` | 915 | WorldArtPipeline, Volumen, ReglaCategoria | Pipeline del pack de arte nuevo (Assets/ARTS/SP_Arte/_FBX_Export): ~90 mallas modulares/ambiente/vehiculos/personajes/ar… |
| `StationBuilder.cs` | 902 | StationBuilder, ShowcaseBuildUtil, ThinAxis | VFXFinal · WP-18 · contrato v1 |
| `Plano_Bruma.cs` | 873 | Plano_Bruma, Objeto, Mapa | DOMINIO en CIUDADELA BRUMA: recorte de 400x400 m jugables del mapa 08 de Mapas_RTS (celdas 90..190 x 214..314) sobre Uni… |
| `VestidorDeNivel.cs` | 859 | VestidorDeNivel, Estilo | Fase Coherencia P4.7: viste la escena abierta de un nivel nuevo DESPUES de que el plano la cerro. Trabaja solo con lo qu… |
| `ArtBuilder.cs` | 812 | ArtBuilder, Volumen, PropDef | Segunda mitad del pipeline de arte: con los FBX ya importados y materializados por ArtSetup, esto arma lo que el juego u… |
| `GenerationPipeline.cs` | 806 | GenerationOptions, GenerationPipeline, BuilderFailedException | VFXFinal · WP-19 · contrato v1 · WP-P4: renderer de efectos resuelto por nombre · WP-27: el catálogo del pipeline son la… |
| `Geometry3D.cs` | 801 | Vec3d, ColorD, RawVertex | VFXFinal · WP-16c · contrato v1 Geometría 3D pura (sin UnityEngine): vectores, malla "cruda" (RawMesh) y poliedros conve… |
| `HeadlessTestRunner.Fase23.cs` | 799 | HeadlessTestRunner | La suite corre en Edit mode, donde Unity NO llama Awake/OnEnable/OnDisable a un MonoBehaviour comun (ver CameraRig.Ensur… |
| `AmbientacionDelNivel.cs` | 778 | AmbientacionDelNivel, EstiloDeFarola | AMBIENTACION del nivel de SC_Gameplay (pedido explicito: "que el camino este iluminado", "mejora la iluminacion" y "la a… |
| `LevelBlockoutBuilder.cs` | 763 | LevelBlockoutBuilder, Bloque, Ronda | "Blockout" del nivel de SC_Gameplay: SOLO pintura de terreno + cubos. Todo el bloqueo es un cubo (BoxCollider + Obstacle… |
| `HeadlessTestRunner.Fases13a17.cs` | 744 | HeadlessTestRunner | HeadlessTestRunner (parte): fases 13 a 17 de la suite. |
| `Geometry2D.cs` | 727 | Vec2d, ForgeRandom, ForgeNoise | VFXFinal · WP-16c · contrato v1 Matemática pura de las forjas (sin UnityEngine): vectores 2D, azar y ruido deterministas… |
| `SuavizadoDeNivel.cs` | 724 | SuavizadoDeNivel, Tema, Llano | "Que no sean tan cuadrados" para SC_Nivel3, 4, 5 y Dominio, sin tocar la logica ni mover objetivos. Curvar (antes del ve… |
| `ArteDeOperacion.cs` | 709 | ArteDeOperacion, CeldaTrim, MapaTrim | Pedido: "agrega arte a todo, no quiero ver blocking, mejora el nivel". Cubos de SC_Operacion que seguian siendo cajas gr… |
| `ChecksBugs065.Wp1.cs` | 704 | ChecksBugs065 | WP1: combate. #094 headshots, #095 municion en el HUD, #079 rachas, #065 cursor de baja, #096 Q con margen y diana. Hay … |
| `OperacionBuilder.CiudadDeCubos.cs` | 682 | OperacionBuilder, OcupacionCc, MallaCc | Ciudad de cubos que puebla el RESTO del mapa (800 x 800) fuera del recorrido jugable: manzanas de edificios-cubo de altu… |
| `OperacionBuilder.cs` | 680 | OperacionBuilder | "Operacion Cuartel": nivel NUEVO de blockout (SC_Operacion). Todo el escenario es cubos (con colliders y NavMesh real); … |
| `ChecksBugs065.Nov08b.cs` | 675 | ChecksBugs065 | Checks de los bugs #396-#414 (2026-11-08, segunda tanda). Plan: Docs/PLAN_bugs_396_414_opus.md. |
| `CatalogValidator.cs` | 671 | ICatalogProbe, AssetDatabaseCatalogProbe, CheckEntry | / <summary>Lo que el validador necesita del proyecto (real: AssetDatabase; en tests, un doble).</summary> |
| `ArteDeOperacion.Pasada2.cs` | 655 | ArteDeOperacion, Lote | Segunda pasada de arte ("mejora todo lo que puedas"): lo que despues de la primera seguia leyendose como blocking. de es… |
| `OperacionBuilder.Huida.cs` | 650 | OperacionBuilder | Zona 4: patio del tanque, autopista, plantilla de la camioneta enemiga y helicoptero (OperacionDirector.Huida/Extraer). |
| `KitDeTerreno.cs` | 648 | KitDeTerreno, Curva, Campo | Kit reutilizable para niveles con relieve y curvas: splines, campo de alturas (suavizar, aplanar, nivelar caminos), Unit… |
| `ChecksBugs065.Wp6.cs` | 644 | ChecksBugs065 | WP6: vehiculos y tanque. #091 giro/anillo/cruceta, #090 el tanque destruye obstaculos, #069/#071 aliados contra vehiculo… |
| `Ec02_GranadaIncendiariaAssets.cs` | 622 | Ec02_GranadaIncendiariaAssets, OwnAssets | VFXFinal · A9 · contrato v1 |
| `ChecksBugs065.Nov08.cs` | 622 | ChecksBugs065 | Checks de los bugs #368-#395 (2026-11-08). |
| `CursadaCodecs.cs` | 617 | ImagenRgba, PngCodec, JpegGrisCodec | VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios Codificadores de imagen sin UnityEngine ni zlib de… |
| `VfxAutoprueba.cs` | 589 | VfxAutoprueba | VFXFinal · WP-18 · contrato v2-SP |
| `HeadlessTestRunner.Fase21.cs` | 587 | HeadlessTestRunner | FASE 21 (Ronda 13): los doce pedidos de la ronda. Cada bloque nombra el punto del pedido que audita. 1 revivido obedece … |
| `ChecksBugs065.Wp10.cs` | 581 | ChecksBugs065 | WP10 (#101): RESISTIR dependiente del RTS, "DIRIGIR LA DEFENSA DESDE LA RADIO". Play FRESCO por check (ChecksBugs065.Cor… |
| `ChecksBugs104.Guardado.cs` | 574 | ChecksBugs065, CasoDeGuardado | P10 (#120): checks del guardado de partida. Todos corren en ModoPrueba (archivo partida_<escena>_prueba.json): la partid… |
| `ChecksBugs065.Wp9a.cs` | 568 | ChecksBugs065 | WP9a: rediseno de los Puestos (#082, #085 parte puestos, #084 con la carga) y la cinematica inicial (#097 parte 1). Hay … |
| `GraphValidator.cs` | 565 | GraphMetrics, IGraphInspector, DslGraphInspector | VFXFinal · WP-19 · contrato v1 |
| `ChecksBugs065.Wp5a.cs` | 560 | ChecksBugs065 | WP5a: interaccion con [E]. #083/#084 rol requerido y cartel, #088 revivir con animacion y bloqueo, #089 sonido y anillos… |
| `BlockoutScenesBuilder.cs` | 554 | BlockoutScenesBuilder | Cinco escenas de PURO BLOCKING para diseno de niveles (SC_Blockout_01..05): solo cubos de color plano, rampas, plataform… |
| `ChecksBugs065.Bugs256a281.cs` | 547 | ChecksBugs065 | Tanda de bugs #256-#281 (pedidos de juego del 2026-10-19). Cada check pide un Play FRESCO sobre SC_Operacion: ChecksBugs… |
| `ChecksBugs065.Wp8.cs` | 542 | ChecksBugs065 | WP8: rediseno del cuartel (#078). Hay que estar en Play sobre SC_Operacion y conviene un Play fresco por check (ChecksBu… |
| `SharedSubGraphs.cs` | 541 | SharedSubGraphs | VFXFinal · WP-16 · contrato v1 |
| `HierarchyPowerTools.cs` | 533 | HierarchyPowerTools | Caches de GUI y GC Alloc |
| `KitDePlano.cs` | 522 | KitDePlano | Kit comun de los planos de niveles nuevos: copia publica del kit de BlockoutScenesBuilder (que no se toca), mas marcador… |
| `EstrategiaDelNivel.cs` | 521 | EstrategiaDelNivel | LA ESTRATEGIA DEL NIVEL: que cada camino pida un ROL distinto y que cambiar de soldado sea la decision clave. ASALTO (Do… |
| `ChecksBugs065.Nov13b.cs` | 518 | ChecksBugs065 | Checks de los tres enemigos nuevos del 2026-11-13: pesado mas grande y violeta (950a), escudero (951a), perro (952a) y s… |
| `AudioForge.cs` | 514 | AudioNames, AudioForge, OnePole | VFXFinal · WP-16c · contrato v1 Forja de audio propia: síntesis por código (osciladores, ruido blanco y rosa con semilla… |
| `ChecksBugs065.Vfx.cs` | 513 | ChecksBugs065 | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs065.R19z.cs` | 512 | ChecksBugs065 | Ronda 19, T0.2 (Docs/PLAN_R19_v2.md, seccion 6.2): tomas ANTES/DESPUES con camara propia a RenderTexture (patron R18bFot… |
| `ChecksBugs104.Rts.cs` | 512 | ChecksBugs065 | Tanda #104-#132, P6: RTS, controles, lectura y ordenes (#116, #121, #124, #117, #119, #112, #118, #115). En RTS no se pu… |
| `Ex02_PropagacionFuegoAssets.cs` | 509 | Ex02_PropagacionFuegoAssets, Parts | VFXFinal · A3 · contrato v1 |
| `ChecksBugs065.R19b.cs` | 509 | ChecksBugs065, R19bMedida | Ronda 19, carril B (plan Docs/PLAN_R19_v2.md, puntos 2 y 9). 994c/994d: el PESADO (marcador sobre la cabeza, parpadeo de… |
| `ValidacionBugs.cs` | 506 | ValidacionBugs | Validacion automatica de los bugs 8-21 + el nivel completo (pedido: "itera 20 veces si o si todo el nivel y sobre los bu… |
| `ChecksBugs065.Wp9b.cs` | 498 | ChecksBugs065, W9bCarrera | WP9b: HUIR rediseñado (#097 parte 2 + #073 ajuste). Hay que estar en Play sobre SC_Operacion y conviene un Play FRESCO p… |
| `OperacionBuilder.Mansion.cs` | 497 | OperacionBuilder | La mansion de la ciudad (ver MansionGeometria): se arma como UN prefab entero (P_Op_8_Mansion) y se instancia en la esce… |
| `ChecksBugs065.Wp4.cs` | 493 | ChecksBugs065, W80Res | WP4: IA de combate. #080 (enemigo que no dispara), #081 (cubrirse para disparar), #074 (aliados usan coberturas), #085 (… |
| `ChecksBugs065.Wp2.cs` | 490 | ChecksBugs065 | WP2: audio. #065 muerte 3D y mas baja, #095 disparos 3D con distorsion y nada 2D salvo musica/ambiente/UI, #072 graves y… |
| `ShowcaseSceneBuilder.cs` | 483 | ShowcaseSceneBuilder, Placed | VFXFinal · WP-18 · contrato v1 · WP-27: 39 estaciones (filas 7 y 8 de logro por catálogo) |
| `OperacionBuilder.Ambiente.cs` | 482 | OperacionBuilder, MallaGen | Ambiente de la Operacion (pedido: "el terreno debe ser tierra, algo de pasto, tiendas de campana y todo militar, y en la… |
| `MedirEscenas.cs` | 482 | MedirEscenas, Etapa, Reloj | Linea base de rendimiento: cada escena jugable en Play, sin dibujar, con bots jugando. unity_cola.sh rend -nographics -e… |
| `SeedImporter.cs` | 481 | SeedDto, SeedChecksDto, SeedStationDto | VFXFinal · WP-19 · contrato v1 · esquema 2 y LoadCatalogV2: WP-10 · contrato v2-SP |
| `OperacionBuilder.Cuartel.cs` | 480 | OperacionBuilder | Zona 1: cuartel militar (OperacionDirector.Infiltrar). Rediseno WP8 (#078): cuatro sectores con su color, divisiones int… |
| `ChecksBugs104.Resistir.cs` | 473 | ChecksBugs065 | Tanda #104-#132, P7: Resistir rediseñado (#120 revivir / radio como rol / cambio con C, #122 cuentas, #114 pasos y guia)… |
| `ChecksBugs065.Wp5b.cs` | 472 | ChecksBugs065, CasoDeAccion | WP5b: feedback de acciones. #066 engranajes sobre el que opera y sobre el interactuable, #067 animacion para toda accion… |
| `ChecksBugs065.cs` | 471 | EscenaDelCheckAttribute, ChecksBugs065 | Escena en la que corre un check (por defecto SC_Operacion). Lo lee la maquina de fases de ChecksBugs065. |
| `SgGraph.cs` | 469 | SgGraph, Scope | / <summary> / Un Shader Graph (o Sub Graph) en construcción. Se obtiene con <c>Sg.NewGraph</c> / <c>Sg.NewSubGraph</c>, … |
| `RendererDataBuilder.cs` | 469 | RendererDataBuilder, FeatureSpec | VFXFinal · WP-17 · contrato v1 · WP-P4: compatibilidad 2022/6000 (useNativeRenderPass) |
| `TutorialSceneBuilder.cs` | 461 | TutorialSceneBuilder, Cubo | Arma SC_Tutorial: una escena NUEVA hecha a partir de SC_Gameplay (asi trae el jugador, los aliados, el tanque, el HUD, l… |
| `ChecksBugs065.VfxGuion.cs` | 457 | ChecksBugs065 | VFXFinal · WP-18 · contrato v2-SP |
| `Ex06_ClimaAssets.cs` | 446 | Ex06_ClimaAssets | / <summary> / Assets de EX-06 (Lluvia o ceniza): 5 materiales de partículas, config de la vista, instalador, escenario, … |
| `ChecksBugs065.Nov11.cs` | 443 | ChecksBugs065 | Checks de los bugs #415-#422 (2026-11-11). Las capturas de los reportes estan en Registros/bug_415..422_*.png; las "desp… |
| `HeadlessTestRunner.Fase19.cs` | 435 | HeadlessTestRunner | FASE 19 (ronda 9, segunda tanda): ayudas del tutorial, radial legible, boton de menu uniforme, zoom, salto agachado, ord… |
| `Ps03_FuegoChispasAssets.cs` | 427 | Ps03_FuegoChispasAssets | VFXFinal · A7 · contrato v1 |
| `ChecksBugs065.AuditoriaDeNivel.cs` | 423 | ChecksBugs065 | Auditoria de nivel (2026-11-06): (a) los puntos donde aparecen los enemigos (reservas de la escena y puntos de la mansio… |
| `ChecksBugs065.R19d.cs` | 423 | ChecksBugs065, R19dResultado | Ronda 19, carriles C y D (PLAN_R19_v2 3.5 y 3.6). #994i  contraste del escudero con la paleta vigente (default A "antidi… |
| `DslSamples.cs` | 422 | DslSamples, Entry, FileReport | VFXFinal · WP-16 · contrato v1 |
| `OperacionBuilder.FusionOrden.cs` | 419 | OperacionBuilder | Orden del ENTORNO de SC_Operacion. Todo lo estatico y solo visual cuelga de UNA raiz ("Environment"), asi se apaga y se … |
| `SgInternals.cs` | 418 | SgInternals | / <summary> / Todo lo que toca tipos internos de Shader Graph o de URP Editor. Los de Shader Graph se usan directo / (In… |
| `ChecksBugs065.Pendientes.cs` | 417 | ChecksBugs065 | Checks de los bugs que habian quedado sin prueba propia (#242 y #251). Un Play FRESCO sobre SC_Operacion cada uno. 242a … |
| `ChecksBugs065.Bugs303a316.cs` | 414 | ChecksBugs065 | Tanda de bugs #303-#316 (reportes con la tecla U del 2026-10-30). La "u" del nombre es de la tecla, para no pisar Bug303… |
| `Lg10_VictoriaGraphs.cs` | 411 | Lg10_VictoriaGraphs | VFXFinal · WP-24 · contrato v2-SP |
| `CueRecorder.cs` | 407 | CueRecorder | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs065.R17.cs` | 404 | ChecksBugs065 | Ronda 17: evidencia medida de la reaccion al dano (pedidos 2/15) y del trigger contra el blindado (pedido 14). |
| `OperacionBuilder.PulidoFinal.cs` | 403 | OperacionBuilder | Pulido final del Nivel 2 (pedido: "modelos de edificio y PC, mas arte en la parte de hackear, rework salida norte, mas a… |
| `ChecksBugs065.Bugs231a255.cs` | 399 | ChecksBugs065 | Tanda de bugs #231-#255 (pedidos de juego del 2026-10-15). Cada check pide un Play FRESCO sobre SC_Operacion: ChecksBugs… |
| `ChecksBugs065.R20a.cs` | 398 | ChecksBugs065, R20Caja, R20Linea | Ronda 20, punto 1 de COLA_PENDIENTES ("disparo a enemigos y la bala se frena por un collider invisible; queda el decal f… |
| `ChecksBugs065.R19a.cs` | 392 | ChecksBugs065, R19aPref | Ronda 19 (Docs/PLAN_R19_v2.md), checks del carril A (G1): puntos 1 (tutorial y NIVEL 1 terminados), 3 (tutorial simple v… |
| `DetalleR13.cs` | 390 | OperacionBuilder, PiezasR13 | Ronda 13 · T16: assets menos primitivos. Se editan los PREFAB ASSETS (Mobiliario, PlazaCivica, Cam2_Patios y los dos cam… |
| `OperacionBuilder.Arte.cs` | 386 | OperacionBuilder, EspecDeTextura, CeldaTrim | Pedido ("no quiero nada de blocking, todo arte"): los cubos del nivel ya no son de color plano. Cada material del nivel … |
| `CapturasDeUiCompletas.cs` | 385 | CapturasDeUiCompletas | Fotos reproducibles de TODAS las pantallas de UI en varias resoluciones (Play Mode real, por lote). XVFB=1 Tools/Linux/u… |
| `SoladoR13.cs` | 384 | OperacionBuilder, CajaR13 | Ronda 13 · T15: la plaza deja de ser un damero de 100 cubos "Adoquin" y pasa a ser un solado real: texturas procedurales… |
| `ShOp04_SangreEscurridaGraphs.cs` | 380 | ShOp04_SangreEscurridaGraphs | VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): chorros sólo desde el borde inferior de la mancha |
| `ChecksBugs065.Azotea.cs` | 378 | ChecksBugs065 | Bugs #326-#341 (2026-11-04): objetivo 5 termina RESISTIENDO EN LA AZOTEA hasta el rescate, el helipad es el techo y los … |
| `ShowcaseSmokeBuild.cs` | 375 | ShowcaseSmokeBuild, Result | VFXFinal · WP-19 · contrato v1 · WP-P5 contrato v2-SP (Unity 6) · WP-27: 39 estaciones y logros pendientes en el reporte |
| `AssetBuildContext.cs` | 371 | AssetBuildContext | VFXFinal · WP-19 · contrato v1 |
| `Ec03_DestruccionEtapasAssets.cs` | 365 | Ec03_DestruccionEtapasAssets, Built, WallData | VFXFinal · A4 · contrato v1 |
| `ChecksBugs065.Nuevos.cs` | 365 | ChecksBugs065 | Bugs 318-325 (reportes con la tecla U del 2026-10-30 16:23 a 16:27). Capturas "despues" en Assets/Validacion/v3_NNN_desp… |
| `OperacionBuilder.Ciudad.cs` | 365 | OperacionBuilder | Bug #063: "mejora el diseño del nivel ... mas casas, que sea una ciudad (esta aislada) ... mejora las luminarias y quier… |
| `OperacionBuilder.Ronda13.cs` | 358 | EscenasR13, OperacionBuilder | Ronda 13, Carril E (herramientas de nivel). NADA de esto se ejecuta solo: la Ola 2 lo corre, de a uno y en orden, con la… |
| `ChecksCoherencia.Dominio.cs` | 356 | ChecksCoherencia | COH-DOM-07..13, 19 y 20: la partida de Dominio con escena, unidades reales, tienda y piloto, mas la simulacion IA contra… |
| `OperacionBuilder.CiudadIntegral.cs` | 354 | OperacionBuilder | Rediseno integral de la ciudad: las cuatro manzanas entre el anillo de calles y la cruz estaban vacias (arena). Se llena… |
| `Ex03_ImpactosBalaGraphs.cs` | 352 | Ex03_ImpactosBalaGraphs | VFXFinal · A6 · contrato v1 |
| `UrpAssetPatcher.cs` | 352 | UrpAssetPatcher | VFXFinal · WP-P4 · contrato v2-SP (antes WP-17 · contrato v1) |
| `ChecksBugs065.R20d.cs` | 352 | ChecksBugs065 | Ronda 20, punto 4 de Docs/COLA_PENDIENTES.md ("emprolijar totalmente la zona final": la azotea de la mansion, objetivo 6… |
| `ChecksBugs065.Wp7.cs` | 347 | ChecksBugs065 | WP7: helicoptero de extraccion y cierre de la mision. #075 ondas de viento y polvo, #076 ametralladoras con artilleros, … |
| `OperacionBuilder.Caminos.cs` | 347 | OperacionBuilder, Callejon | Rediseno de caminos (2026-11-03, 50 pasadas): la ciudad y la mansion ganan rutas alternas y opciones tacticas. callejone… |
| `OperacionBuilder.Decorado.cs` | 346 | OperacionBuilder | Pedido ("agrega arte en todo lado, que no haya nada de blocking"): ademas de las texturas, el nivel se viste con 1) deta… |
| `Ps02_EscombrosGraphs.cs` | 338 | Ps02_EscombrosGraphs | / <summary> / PS-02 · Escombros y polvo por material. Genera: / <list type="bullet"> / <item><c>Shaders/PS-02_Fragmento.… |
| `F2MeshForge.cs` | 335 | F2MeshNames, F2MeshSpecs, F2MeshForge | VFXFinal · WP-17 · contrato v2-SP Forja F2 de mallas: las siete mallas propias de los efectos de logro (anexo D de plan2… |
| `MeshForge.Shards.cs` | 335 | WallPiece, MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas: esquirlas de vidrio, muro prefracturado y escombros (concreto, madera, … |
| `VfxCompat.cs` | 332 | VfxCompat | VFXFinal · WP-P3 · contrato v2-SP |
| `SpVisibilityBuilder.cs` | 331 | SpVisibilityBuilder | VFXFinal · visibilidad en el juego · contrato v2-SP |
| `ChecksBugs104.Combate.cs` | 330 | ChecksBugs065 | Tanda #104-#132, P1: combate. #107/#108 headshot, #110 arma inicial / reservas / ADS, #132 sonido y animacion de recarga… |
| `ChecksBugs065.R20b.cs` | 324 | ChecksBugs065, R20bCheckpoint | Cola de pendientes #2 (2026-11-27): "que mi ultimo guardado guarde tambien el progreso del nivel, no solo aparecer en es… |
| `FichaPrefabBuilder.cs` | 322 | FichaPrefabBuilder | VFXFinal · WP-18 · contrato v1 |
| `HeadlessTestRunner.FasePM2.cs` | 321 | HeadlessTestRunner | FASE PM2 (consigna "Programacion de Mejoras 2"): configuraciones guardadas y teclas dinamicas. PM2.1 idioma Es/En (contr… |
| `TerrainSetupHelper.cs` | 319 | TerrainSetupHelper | 1. Asegurar carpeta para assets de terreno |
| `ChecksCoherencia.SueloYVehiculos.cs` | 313 | ChecksCoherencia, BancoDeEfectos | COH-EFX de CB-03/04/05/06/09/10/11/12 (P2.6, P2.7, P2.9). Sin modo Play: se mueve todo a mano y se llama a Tick. Cada un… |
| `WeaponStatusUiPipeline.cs` | 309 | WeaponStatusUiPipeline | Configura e inicializa el panel de arma y municion (WeaponStatus) en modo edicion para que se vea IDENTICO a como se ve … |
| `PesadoArteBuilder.cs` | 303 | PesadoArteBuilder, Acum, Zona | Arte del enemigo PESADO (pedido 2026-11-07: "que haga referencia a ese soldado [el Heavy de TF2], muy parecido pero con … |
| `ChecksCoherencia.DominioMando.cs` | 301 | ChecksCoherencia, UnidadFalsa, TiendaFalsa | COH-DOM-14..18 (P5.4, P5.5, P5.6) y COH-EFX-33..35 (P5.7): sin modo Play, con tropa y tienda de mentira. |
| `Ec01_BombardeoAereoAssets.cs` | 299 | Ec01_BombardeoAereoAssets | VFXFinal · A8 · contrato v1 |
| `ChecksBugs065.R20c.cs` | 299 | ChecksBugs065 | Ronda 20, carril C (Docs/COLA_PENDIENTES.md punto 3): "balancear parte blindado: casi imposible de ganar, con 5 bombazos… |
| `SoldierVariantBuilder.cs` | 297 | SoldierVariantBuilder, Pieza, Variante | Arma las VARIANTES de soldado (asalto, flanqueador, medico, fusilero y francotirador) a partir de los FBX de arte de Ass… |
| `Ec02_GranadaIncendiariaGraphs.cs` | 296 | Ec02_GranadaIncendiariaGraphs | VFXFinal · A9 · contrato v1 |
| `ShEl01_OutlineGraphs.cs` | 296 | ShEl01_OutlineGraphs | VFXFinal · WP-P3 · contrato v2-SP |
| `VfxEscena.cs` | 296 | VfxEscena | VFXFinal · WP-18 · contrato v2-SP |
| `Lg08_MisionCumplidaGraphs.cs` | 294 | Lg08_MisionCumplidaGraphs | VFXFinal · WP-24 · contrato v2-SP |
| `ChecksBugs065.Wp3.cs` | 294 | ChecksBugs065 | WP3: UI de opciones, controles y minimapa (#098, #099, #100, #065 minimapa). Hay que estar en Play sobre SC_Operacion. |
| `ChecksBugs104.Extraer.cs` | 294 | ChecksBugs065 | Tanda #104-#132, P8: Extraer y Victoria (#127 oleadas + helicoptero que cubre, #128 los milicianos suben, #129 himno nue… |
| `ShTr01_VegetacionVientoGraphs.cs` | 293 | ShTr01_VegetacionVientoGraphs | VFXFinal · A3 · contrato v1 |
| `ShapeBuilders.cs` | 291 | ShapeBuilders | VFXFinal · WP-16c · contrato v1 Primitivas geométricas puras (sin UnityEngine) sobre RawMesh: superficies paramétricas, … |
| `MeshForge.Vegetation.cs` | 289 | MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas: terreno, vegetación (tarjetas y conos con UV de hoja y color de vértice… |
| `Lg06_ObjetivoCumplidoGraphs.cs` | 281 | Lg06_ObjetivoCumplidoGraphs | VFXFinal · WP-22 · contrato v2-SP |
| `CursadaTexturasPropias.cs` | 280 | CursadaTexturasPropias | VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios Texturas procedurales (sin UnityEngine) que reempl… |
| `Ps03_FuegoChispasGraphs.cs` | 280 | Ps03_FuegoChispasGraphs | VFXFinal · A7 · contrato v1 |
| `PielSoldadoAnalisis.cs` | 279 | PielSoldadoAnalisis, Cadena | Analisis y saneado de los pesos de piel de las mallas de soldado (#109). Las mallas del arte son cajas de bajo poligonaj… |
| `Ps01_ExplosionBombardeoGraphs.cs` | 278 | Ps01_ExplosionBombardeoGraphs | VFXFinal · A6 · contrato v1 |
| `CoberturaBench.cs` | 276 | CoberturaBench, Trial, Seguimiento | Banco de la IA de coberturas (pedido: "iterar 5 veces con medicion"). Corre en Play (SC_Gameplay) con el tiempo acelerad… |
| `VfxChecksLauncher.cs` | 274 | VfxChecksLauncher | VFXFinal · WP-18 · contrato v2-SP |
| `BalanceBench.cs` | 273 | BalanceBench, Resultado | Banco de balance: corre en Play mode (SC_Gameplay) y hace pelear a los soldados entre si con el tiempo acelerado, para m… |
| `ShOp02_TerrenoBosqueGraphs.cs` | 270 | ShOp02_TerrenoBosqueGraphs | / <summary> / SH-OP-02 · Terreno de bosque: <c>Shaders/SH-OP-02_TerrenoBosque.shadergraph</c>. URP Lit opaco, todo proce… |
| `SuavizadoDeClasicos.cs` | 270 | SuavizadoDeClasicos | Niveles menos cuadrados (Tutorial, N1, N2, N4) sin tocar colisionadores, NavMesh ni logica: Idempotente: lo ya suavizado… |
| `Pp02_AtmosferaGuerraGraphs.cs` | 269 | Pp02_AtmosferaGuerraGraphs | VFXFinal · A5 · contrato v1 |
| `Lg03_BajaConfirmadaGraphs.cs` | 269 | Lg03_BajaConfirmadaGraphs | VFXFinal · WP-21 · contrato v2-SP |
| `NightLightingBuilder.cs` | 267 | NightLightingBuilder | Pedido explicito: "quiero que de la imagen de noche, una noche medio iluminada por lamparas y estrellas en el cielo" + "… |
| `VfxSystem.cs` | 266 | VfxSystem | VFXFinal · WP-P3 · contrato v2-SP |
| `VfxMiniJson.cs` | 266 | VfxMiniJson | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs104.Guia.cs` | 266 | ChecksBugs065 | Tanda #104-#132, P4: guia y feedback en FPS (fases 1-4). #105 aliados que te siguen + carteles sin superponer + guia de … |
| `ChecksCoherencia.Bruma.cs` | 263 | ChecksCoherencia | COH-BRU-01..06: Dominio en la Ciudadela Bruma (nivel sobre Unity Terrain). |
| `Lg09_MedallaLogroGraphs.cs` | 262 | Lg09_MedallaLogroGraphs | VFXFinal · WP-23 · contrato v2-SP |
| `Ex05_CrateresAssets.cs` | 259 | Ex05_CrateresAssets | / <summary> / Assets de EX-05 (Cráteres del bombardeo): material del cráter (grafo propio) y del humo (reutiliza / <c>Sh… |
| `MeshForge.Props.cs` | 259 | MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas: utilería de escena, íconos de la ficha, muro y proyectiles. Medidas en … |
| `ChecksBugs104.Motor.cs` | 259 | ChecksBugs065 | Tanda #104-#132, P5: motor, efectos y lineas. #126 el soldado que queda apoyado mas alto que su piso baja (no levita a y… |
| `DetectorCarasSolapadas.cs` | 259 | DetectorCarasSolapadas, Cara, Par | Bug #45 (2026-12-14): detector de caras coplanares que se solapan (z-fighting) en las escenas abiertas. Cubos y quads pr… |
| `Escenarios.cs` | 258 | Escenario | Que escenas se miden y como se ponen a jugar solas. Este archivo se copia al commit base para medirlo (rendimiento.py): … |
| `Ex06_ClimaGraphs.cs` | 257 | Ex06_ClimaGraphs | VFXFinal · A7 · contrato v1 |
| `ChecksBugs065.Nov13d.cs` | 257 | ChecksBugs065, ChecksBugs065 | Tanda del 2026-11-13 (2): fotos del HUD del tanque / ruta / plaza, perros de la ciudad y azotea. Sirven para el "antes" … |
| `OperacionBuilder.Puestos.cs` | 255 | OperacionBuilder | Zona 2 (WP9a, #082/#097/#085): MURALLA DE CONTENCION. Una sola capa transversal en z = -170 (x -61..61, 5 m de alto) con… |
| `Lg02_DestelloCabezaGraphs.cs` | 252 | Lg02_DestelloCabezaGraphs | VFXFinal · WP-20 · contrato v2-SP |
| `AuditoriaDeSolapesR13.cs` | 252 | AuditoriaDeSolapesR13, Hallazgo, Clave | / <summary> / Ronda 13 · T11. Auditoria de SOLO LECTURA de solapes de geometria y objetos duplicados en las 4 escenas de… |
| `RosterUiPipeline.cs` | 247 | RosterUiPipeline | Pedido explicito: "en Roster los bloques... quiero un prefab para cada caso y q tenga puntero al soldado... y se sincron… |
| `SkinTransfer.cs` | 247 | SkinTransfer | POR QUE EXISTE ESTO. El soldado del juego venia con la textura ESTIRADA en franjas, y no era un problema del material: s… |
| `OperacionBuilder.Decals.cs` | 246 | OperacionBuilder | Pedido ("hay lineas separadoras entre los tiles; no deberian tener tiles y si decals para emular variedad y que no haya … |
| `CursadaInstallTool.cs` | 245 | CursadaInstallTool | VFXFinal · WP-28 · efectos de cursada (U-03) · herramienta del editor (Assembly-CSharp-Editor, sin asmdef) |
| `ReadmeEditor.cs` | 243 | ReadmeEditor | Match selection color which works nicely for both light and dark skins |
| `ShEl03_DisolucionGraphs.cs` | 242 | ShEl03_DisolucionGraphs | VFXFinal · A2 · contrato v1 |
| `ShTr01_VegetacionVientoSpGraphs.cs` | 242 | ShTr01_VegetacionVientoSpGraphs | VFXFinal · WP-25b · contrato v2-SP |
| `ChecksBugs065.R19e.cs` | 242 | ChecksBugs065 | Ronda 19, punto 4 "Vestir exterior servidores" (Docs/PLAN_R19_v2.md, 3.4; carril F, parte F de G3). Checks deterministas… |
| `GraphShots.cs` | 241 | GraphShots, Shot, GraphShotSession | VFXFinal · WP-19 · contrato v1 |
| `HeadlessTestRunner.Fase20.cs` | 240 | HeadlessTestRunner | FASE 20 (Ronda 11): fin de partida por escuadra caida, IA con dispersion/rafagas/alcance de arma, umbral de Q, E tap/hol… |
| `LogroStationRegistry.cs` | 239 | LogroStationState, LogroStationRecord, LogroStationRegistry | VFXFinal · WP-27 · contrato v2-SP |
| `OperacionBuilder.Servidores.cs` | 239 | OperacionBuilder | Pedido: "la parte de servidores mejorala, que sea mas estilo servidores y que tenga puertas de acceso y computadoras y m… |
| `ShTr03_LlamasGraphs.cs` | 238 | ShTr03_LlamasGraphs | / <summary> / SH-TR-03 · Llamas: <c>Shaders/SH-TR-03_Llamas.shadergraph</c> (URP Unlit transparente aditivo, dos caras, … |
| `F2SubGraphs.Forms.cs` | 238 | F2SubGraphs | VFXFinal · WP-17 · contrato v2-SP Subgrafos de formas: SGS_Polar, SGS_FormaPorDistancia y SGS_SieteSegmentos. |
| `OperacionBuilder.MansionLujo.cs` | 238 | OperacionBuilder | Las veinte pasadas de lujo de la mansion (todo visual, sin colliders: el NavMesh no cambia). Cada Iter* es una pasada. |
| `Lg08_MisionCumplidaAssets.cs` | 237 | Lg08_MisionCumplidaAssets | VFXFinal · WP-24 · contrato v2-SP |
| `ChecksBugs065.R19c.cs` | 234 | ChecksBugs065 | Ronda 19, carril E (PLAN_R19_v2 3.7 y 3.8; G3 parte E). Los de fachada (994g/h) van en R19e.cs (carril F). #994k  anillo… |
| `VfxInternals.cs` | 233 | VfxInternals | VFXFinal · WP-P3 · contrato v2-SP |
| `CursadaReemplazos.cs` | 227 | TipoReemplazo, Reemplazo, CursadaReemplazosCatalogo | VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios Catálogo de los 9 archivos de origen no confirmado… |
| `OperacionBuilder.DistribuirElementos.cs` | 227 | OperacionBuilder | Reparte los ELEMENTOS ENTEROS de Operacion (SC_Operacion) en las escenas de sector (SC_Operacion_<Sector>), siempre como… |
| `ShOp04_SangreEscurridaAssets.cs` | 226 | ShOp04_SangreEscurridaAssets | VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): pared con radio 0,5 y 14 columnas, cámara más cerca |
| `VfxSesionDeCheck.cs` | 226 | VfxSesionDeCheck | VFXFinal · WP-18 · contrato v2-SP |
| `ShEl04_DistorsionCalorAssets.cs` | 224 | ShEl04_DistorsionCalorAssets | / <summary> / SH-EL-04 · assets: material de refracción, config, instalador, copia del GrenadeModel (incendiaria de radi… |
| `Lg10_VictoriaAssets.cs` | 224 | Lg10_VictoriaAssets | VFXFinal · WP-24 · contrato v2-SP |
| `ShEl01_OutlineAssets.cs` | 223 | ShEl01_OutlineAssets | VFXFinal · A8 · contrato v1 |
| `F2StableIds.cs` | 223 | F2StableIds | VFXFinal · G2b (Integrador) · PED-G2a-02 · contrato v2-SP Subgrafos F2 estables al regenerar. Shader Graph le da a cada … |
| `ChecksCoherencia.Huellas.cs` | 222 | ChecksCoherencia | COH-CTX-01/02, COH-VES-01 y COH-EFX-01a..e (P2.3, P2.4, P2.5). Sin modo Play. |
| `OperacionBuilder.Retoque.cs` | 222 | OperacionBuilder | Pulido de SC_Operacion (parte 3), pensado para correr sobre la escena YA construida (reconstruirla entera tarda varios m… |
| `PrimerFramePreview.cs` | 222 | PrimerFramePreview | Deja SC_Gameplay, SIN dar Play, como se ve el primer frame del juego real: camara detras del primer soldado, minimapa mi… |
| `DslVfxSample.cs` | 221 | DslVfxSample, FileReport | VFXFinal · WP-P3 · contrato v2-SP |
| `ChecksCoherencia.DominioNucleo.cs` | 221 | ChecksCoherencia | COH-DOM-01..06 (7.H): reglas puras de Dominio. Cada metodo lanza una excepcion si falla. |
| `CallesR13.cs` | 220 | OperacionBuilder | Ronda 13 · T9: calles con sentido y un comienzo sin ruta. (SIN bidones de gasolina) y un muro de contencion caido. cordo… |
| `ShTr01_VegetacionVientoAssets.cs` | 219 | ShTr01_VegetacionVientoAssets | VFXFinal · A3 · contrato v1 |
| `SpGameCopies.cs` | 219 | SpGameCopies | VFXFinal · visibilidad en el juego · contrato v2-SP |
| `PerfExplosiones.cs` | 217 | PerfExplosiones | 2026-12-15 (bug #80 "se traba mucho"): banco de MEDICION de la sobrecarga de explosiones. Mismo escenario antes y despue… |
| `Ps04_SalpicaduraSangreGraphs.cs` | 216 | Ps04_SalpicaduraSangreGraphs | / <summary> / Grafos de PS-04 (seed: <c>VFXGraphs/PS-04_SalpicaduraSangre.vfx</c> y <c>Shaders/VFX_Sangre2.shadergraph</… |
| `AmbienteDesiertoR13.cs` | 215 | OperacionBuilder | Ronda 13 · T14: ambientacion de desierto con presupuesto de rendimiento (referencia: el nivel 1, que usa arboles de Terr… |
| `Pp03_VinetaDanoGraphs.cs` | 214 | Pp03_VinetaDanoGraphs | VFXFinal · A5 · contrato v1 |
| `SharedAssets.cs` | 212 | SharedAssets | VFXFinal · WP-16c · contrato v1 Punto de entrada del pipeline para las forjas compartidas: genera las mallas (Meshes/*.a… |
| `ShTr02_VidrioRotoGraphs.cs` | 212 | ShTr02_VidrioRotoGraphs | VFXFinal · A4 · contrato v1 |
| `SpRootWiring.cs` | 212 | SpRootWiring | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksCoherencia.AuditoriaR2.cs` | 212 | ChecksCoherencia | COH-DOM-30..32, COH-NIV-PC-01..02, COH-VEH-ATR y COH-NIV-N3-06: hallazgos de la auditoria de la ronda 2. |
| `ChecksCoherencia.EfectosVehiculos.cs` | 211 | ChecksCoherencia, Banco | COH-EFX-07/08/13/14/15/16 (P2.8, P2.14, P2.15): disparador, tope, vida, influencia y apagado, sin modo Play. |
| `PerfilDeNivel.cs` | 211 | PerfilDeNivel | Perfil de un nivel en modo Play, sin interfaz: entra, pone a la escuadra a combatir y suma el costo de cada marcador del… |
| `ChecksBugs065.AyudasC3.cs` | 208 | ChecksBugs065, C3Prefs | Lote C3 (2026-12-14): ayudas contextuales (AyudasContextuales): imagen animada + SOLO la tecla como texto. Bug999a (SC_O… |
| `Ex03_ImpactosBalaAssets.cs` | 207 | Ex03_ImpactosBalaAssets | VFXFinal · A6 · contrato v1 |
| `Ex04_TrazadorasAssets.cs` | 207 | Ex04_TrazadorasAssets | VFXFinal · A9 · contrato v1 |
| `ShOp01_DegradacionSpGraphs.cs` | 207 | ShOp01_DegradacionSpGraphs | VFXFinal · WP-25b · contrato v2-SP |
| `F2SubGraphs.Motion.cs` | 206 | F2SubGraphs | VFXFinal · WP-17 · contrato v2-SP Subgrafos de movimiento y barrido: SGS_BandaBarrido, SGS_LineasEscaneo, SGS_AbsorberHa… |
| `ChecksCoherencia.EfectosDeCombate.cs` | 205 | ChecksCoherencia | COH-EFX-17..25 (P3.7, P3.8, P3.12): disparador, vida, influencia y apagado, sin modo Play. Usan el Banco de P2.8. |
| `HeadlessTestRunner.BusquedasGlobales.cs` | 204 | HeadlessTestRunner | Red de seguridad del plan "eliminar los Find de runtime": el codigo de runtime solo puede BAJAR su cantidad de busquedas… |
| `BuildReport.cs` | 202 | BuildReport, StepEntry, BuilderEntry | VFXFinal · WP-19 · contrato v1 |
| `MenuSceneBuilder.cs` | 200 | MenuSceneBuilder | Arma la escena de menú principal: fondo, título, botón Jugar y botón Salir. Mismo patrón que HeadlessTestRunner: todo po… |
| `Pp01_ShockExplosionGraphs.cs` | 199 | Pp01_ShockExplosionGraphs | VFXFinal · A5 · contrato v1 |
| `ChecksBugs065.NivelOpus.cs` | 199 | ChecksBugs065 | Revision Opus 5.5 (2026-11-11): auditoria de la destructibilidad automatica (#402), de los desplazamientos de 1 cm (#405… |
| `ChecksBugs065.R13_T3.cs` | 199 | ChecksBugs065 | Ronda 13, T3 (decisiones D5): el dano propio / enemigo es un coeficiente global y la tarjeta DAÑO vive DENTRO de Configu… |
| `Ec04_MuerteSoldadoAssets.cs` | 197 | Ec04_MuerteSoldadoAssets | VFXFinal · A2 · contrato v1 |
| `LimpiezaDeNivel.cs` | 196 | LimpiezaDeNivel | Retoques de escena del 2026-11-13 hechos por codigo (la escena SC_Operacion es un artefacto del OperacionBuilder y no se… |
| `ChecksBugs104.Cuartel.cs` | 195 | ChecksBugs065 | Tanda #104-#132, P3: cuartel. #104 visibilidad de los enemigos en altura (torres, reflectores) y faro visible / con efec… |
| `VfxEvaluacion.cs` | 194 | VfxEvaluacion | VFXFinal · WP-18 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoAssets.cs` | 193 | Lg06_ObjetivoCumplidoAssets | VFXFinal · WP-22 · contrato v2-SP |
| `ChecksBugs065.Revision.cs` | 192 | ChecksBugs065 | Revision punto por punto (2026-11-03): comprobaciones que no tenian check propio. |
| `CursadaCupulaPropia.cs` | 191 | CursadaCupulaPropia | VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios Cúpula de niebla generada por código (RawMesh + Sh… |
| `VfxGraph.cs` | 191 | VfxGraph | VFXFinal · WP-P3 · contrato v2-SP |
| `ChecksBugs065.VfxRendimiento.cs` | 190 | ChecksBugs065 | VFXFinal · WP-29 · contrato v2-SP |
| `MapasDeCarga.cs` | 190 | MapasDeCarga | P11 (#130): imagenes del mapa para la pantalla de carga. Renderiza una vista cenital ortografica del nivel (generada loc… |
| `ChecksBugs065.Bugs298a302.cs` | 189 | ChecksBugs065 | Tanda de bugs #298-#302 (pedidos de juego del 2026-10-27). Cada check pide un Play sobre SC_Operacion: ChecksBugs065.Cor… |
| `SpSwapTableBuilder.cs` | 187 | SpSwapTableBuilder | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksCoherencia.AvispaFogonero.cs` | 186 | ChecksCoherencia | Comprobaciones de los paquetes P3.1 (dron) y P3.2 (fogonero). Simulan con Tick(dt), sin modo Play. |
| `LoadingSceneBuilder.cs` | 185 | LoadingSceneBuilder | Arma la escena intermedia de carga: nada mas que fondo oscuro, un texto "CARGANDO" y una barra de progreso. Mismo patron… |
| `ShOp01_DegradacionGraphs.cs` | 184 | ShOp01_DegradacionGraphs | VFXFinal · A1 · contrato v1 |
| `ChecksBugs065.R13_T1.cs` | 184 | ChecksBugs065 | Ronda 13, T1 (decisiones D2 y D3): el cuchillo es LETAL y sangra. Bug970a  letalidad: soldado de espaldas 1 golpe (aun c… |
| `ChecksBugs065.R17b.cs` | 184 | ChecksBugs065, MedidaContraste | Ronda 17b: metrica de contraste enemigo/fondo (el punto 1 de la R17 quedo PARCIAL porque no habia numero). Se renderiza … |
| `HeadlessTestRunner.FaseC2.cs` | 184 | HeadlessTestRunner | FASE C2 (2026-12-14): TODAS las entidades respetan los coeficientes de dificultad (Facil / Medio / Dificil), sin excepci… |
| `Lg09_MedallaLogroAssets.cs` | 183 | Lg09_MedallaLogroAssets | VFXFinal · WP-23 · contrato v2-SP |
| `Lg05_MultibajaGraphs.cs` | 183 | Lg05_MultibajaGraphs | VFXFinal · WP-21 · contrato v2-SP |
| `ChecksBugs065.Wp11.cs` | 183 | ChecksBugs065 | WP11: integracion. Checks que faltaban: #063 (oleadas de la ciudad escalonadas y dispersas) y #064 (los aliados suben al… |
| `SgInspector.cs` | 182 | SgInspector | VFXFinal · WP-16 · contrato v1 |
| `ChecksCoherencia.cs` | 181 | CoherenciaAttribute, ChecksCoherencia | Marca una comprobacion de la Fase Coherencia. El metodo es estatico y sin parametros; falla si lanza una excepcion, si d… |
| `EdicionR14.cs` | 181 | EdicionR14 | Ronda 14 (reportes del 17/11): ediciones de escena que no se pueden hacer a mano. Todo trabaja sobre las 4 escenas abier… |
| `Ex01_HumoBengalaGraphs.cs` | 180 | Ex01_HumoBengalaGraphs | VFXFinal · A6 · contrato v1 |
| `ChecksBugs104.Rapel.cs` | 180 | ChecksBugs065 | Tanda #104-#132, P9: cinematica de apertura con rapel desde el helicoptero (#123). El arnes de checks entra a un Play fr… |
| `Lg07_RecogerItemGraphs.cs` | 179 | Lg07_RecogerItemGraphs | VFXFinal · WP-23 · contrato v2-SP |
| `BuilderDiscovery.cs` | 179 | BuilderDiscovery, Found | VFXFinal · WP-19 · contrato v1 |
| `MapaDestruible.cs` | 179 | MapaDestruible | G2 (2026-12-15): exporta, por escena, cada collider solido con su huella, categoria y estado REAL (la misma logica que e… |
| `SpVariantContract.cs` | 178 | SpVariantContract, Variant | VFXFinal · WP-25b · contrato v2-SP |
| `ChecksCoherencia.Estilos.cs` | 178 | ChecksCoherencia | Variantes por arma/bando/superficie/explosivo, avisos de disparo y granada, y crater, vegetacion alta y vidrio roto. |
| `Ps02_EscombrosAssets.cs` | 177 | Ps02_EscombrosAssets | VFXFinal · A4 · contrato v1 |
| `OperacionBuilder.Mando.cs` | 176 | OperacionBuilder | WP10 (#101): "DIRIGIR LA DEFENSA DESDE LA RADIO". Lo que el objetivo 5 necesita en el nivel (en el grupo 6_Ciudad/Mando,… |
| `AntesProbe.cs` | 175 | AntesProbe, Paso | Ronda 11: instrumento SOLO de medicion (no toca ninguna regla del juego). Sirve para dejar registrado el "antes" de cada… |
| `ShTr03_LlamasAssets.cs` | 174 | ShTr03_LlamasAssets | / <summary> / SH-TR-03 · assets: material de llamas, config, instalador, copia del GrenadeModel (incendiaria de radio 1,… |
| `MeshForge.cs` | 174 | MeshNames, MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas propias: catálogo de nombres y despacho. Cada malla es una función pura … |
| `MedidasDeDominio.cs` | 174 | MedidasDeDominio, Mapa | Medidas de equilibrio de un mapa de Dominio sobre su escena generada: recorridos por NavMesh, lineas de tiro, cobertura … |
| `ChecksCoherencia.Nieve.cs` | 173 | CoherenciaNieve | P2.1 / P2.2 (7.A): sin nieve y los efectos de cursada sobre objetos del nivel. Escenario sintetico, sin Play. Vive del l… |
| `ChecksCoherencia.Variantes.cs` | 172 | CoherenciaVariantes, VarBus, VarAjuste | COH-VAR-A/B/C (7.D): 200 eventos con semillas distintas dan >= 4 variantes por cue; la misma semilla repite. Vive del la… |
| `OperacionBuilder.HeroAssets.cs` | 171 | OperacionBuilder | Pedido "mejorar hero assets: bomba, portones, generador". El portón vive en OperacionBuilder.PortonBlindado.cs. Aca: Cue… |
| `CatalogBuilder.cs` | 169 | CatalogBuilder, Result | VFXFinal · WP-19 · contrato v1 · versión 2 del catálogo con semillas de esquema 2: WP-10 · contrato v2-SP |
| `ChecksCoherencia.Influencia.cs` | 169 | ChecksCoherencia | Comprobaciones del paquete P2.10 (influencia de los efectos en la jugabilidad). No necesitan modo Play. |
| `LimpiadorDeMallasKit.cs` | 169 | LimpiadorDeMallasKit, Quad | Bug #298 ("parpadean esas caras, es porque se solapan las geometrias"): las piezas modulares de muro (SM_Mod_*) estan ar… |
| `OperacionBuilder.Caminos2.cs` | 168 | OperacionBuilder | Rediseno de caminos, segunda tanda (2026-11-03, pasadas 51-100): a diferencia de la primera (rutas que solo usa el jugad… |
| `ShTr02_VidrioRotoAssets.cs` | 167 | ShTr02_VidrioRotoAssets | VFXFinal · A4 · contrato v1 |
| `ShTr04_CharcoSangreGraphs.cs` | 167 | ShTr04_CharcoSangreGraphs | VFXFinal · A2 · contrato v1 |
| `Ps01_ExplosionBombardeoAssets.cs` | 165 | Ps01_ExplosionBombardeoAssets | VFXFinal · A6 · contrato v1 |
| `SharedParticleGraphs.cs` | 165 | SharedParticleGraphs | VFXFinal · WP-16 · contrato v1 |
| `Ec01_BombardeoAereoGraphs.cs` | 164 | Ec01_BombardeoAereoGraphs | VFXFinal · A8 · contrato v1 |
| `ShOp03_CarbonizacionSpGraphs.cs` | 163 | ShOp03_CarbonizacionSpGraphs | VFXFinal · WP-25b · contrato v2-SP |
| `ChecksBugs065.R17c.cs` | 163 | ChecksBugs065 | Ronda 17c: los efectos que quedaron pendientes (polvo y arma caida al morir un enemigo; murmullo y niebla de las fuentes… |
| `Plano_Nivel4.cs` | 163 | Plano_Nivel4 | Plano de N4 REFINERIA EN LLAMAS (140 x 140 m). Se entra por el sur, los 3 tanques estan en el patio y se sale por el por… |
| `OperacionBuilder.PrestigioCalles.cs` | 163 | OperacionBuilder | Farola ornamental: poste, brazo, farol de cristal y luz (opcionalmente con maceta colgante y estandarte). |
| `SondaDeRendimiento.cs` | 163 | SondaDeRendimiento | Sonda de rendimiento por CLI (en Play): eval "return SP.EditorTools.SondaDeRendimiento.Iniciar();"   -> prende el Profil… |
| `Lg04_RachaBajasGraphs.cs` | 162 | Lg04_RachaBajasGraphs | VFXFinal · WP-22 · contrato v2-SP |
| `SpSwapMaterialFactory.cs` | 162 | SpSwapMaterialFactory | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksCoherencia.EnemigosMorteroMula.cs` | 162 | ChecksCoherencia | Comprobaciones de P3.3 (Mortero) y P3.4 (MULA). Sin modo Play ni NavMesh: todo se simula con Tick(dt). |
| `ChecksCoherencia.Goap.cs` | 162 | ChecksCoherencia | Comprobaciones del planificador GOAP y de su enganche con AiBrain. No necesitan modo Play. |
| `DslCapture.cs` | 161 | DslCapture, Result | VFXFinal · WP-P3 · contrato v2-SP |
| `Plano_Dominio.cs` | 161 | Plano_Dominio | Plano de DOMINIO: CRUCE DE CAMINOS, 160x160. Todo se coloca de a pares girados 180 grados (aliado al sur, rival al norte… |
| `OperacionBuilder.SalaCubierta.cs` | 159 | OperacionBuilder | Bugs #289/#290 ("falta el techo, debe estar cubierto, baja el brillo a las barras de los muros" / "dale mas altura"): la… |
| `ChecksCoherencia.Punteria.cs` | 158 | ChecksCoherencia | GRAB-PUNTERIA-*: el piloto de grabacion no va y viene entre dos blancos (pedido del usuario al ver el video v8). Cada si… |
| `Lg03_BajaConfirmadaAssets.cs` | 157 | Lg03_BajaConfirmadaAssets | VFXFinal · WP-21 · contrato v2-SP |
| `SharedBatch.cs` | 157 | SharedBatch, Report, DebugLog | VFXFinal · WP-16 · contrato v1 |
| `CorreccionSolapesR13.cs` | 157 | CorreccionSolapesR13, Plan | / <summary> / Ronda 13 · T11, correccion. MODO PRUEBA por defecto (aplicar = false): solo informa que haria. Con aplicar… |
| `ExitCodes.cs` | 156 | ExitCodes, CommandLineArgs, EffectCodeList | VFXFinal · WP-19 · contrato v1 |
| `CapturasDeMenus.cs` | 155 | CapturasDeMenus | Fotos de los menus y HUD en modo Play (con el Awake real del menu) pulsando sus botones: XVFB=1 Tools/Linux/unity_cola.s… |
| `MinimapaHorneado.cs` | 155 | MinimapaHorneado | Hornea la vista cenital de cada nivel para el minimapa (FondoDeMinimapa). No guarda las escenas. Correr de nuevo cada ve… |
| `WavWriter.cs` | 154 | WavInfo, WavWriter | VFXFinal · WP-16c · contrato v1 Escritor de archivos WAV propio (PCM de 16 bits, mono o estéreo) y lector de cabecera pa… |
| `ModelInstallerAssets.cs` | 154 | ModelInstallerAssets | VFXFinal · WP-19 · contrato v1 |
| `Pp01_ShockExplosionAssets.cs` | 153 | Pp01_ShockExplosionAssets | VFXFinal · A5 · contrato v1 |
| `ChecksBugs065.R13_T10.cs` | 153 | ChecksBugs065 | Ronda 13, T10: los bloqueos de progresion (compuertas de la mansion, retroceso en la huida, lejania) ya no frenan al jug… |
| `ShOp03_CarbonizacionGraphs.cs` | 152 | ShOp03_CarbonizacionGraphs | VFXFinal · A1 · contrato v1 |
| `Lg07_RecogerItemAssets.cs` | 150 | Lg07_RecogerItemAssets | VFXFinal · WP-23 · contrato v2-SP |
| `VfxDescriber.cs` | 150 | VfxDescriber | VFXFinal · WP-P3 · contrato v2-SP |
| `OperacionBuilder.ArteNiveles.cs` | 150 | OperacionBuilder | Arte y entorno para el Nivel 1 (SC_Gameplay) y el Tutorial (SC_Tutorial), igual que el "9_ArteExtra" del Nivel 2: arbole… |
| `Plano_Nivel5.cs` | 149 | Plano_Nivel5 | Plano de N5 LA ANTENA (7.G): 110 x 200 m. Al sur el valle (z -100..0) con dos nidos de francotirador de rampa trasera; a… |
| `OperacionBuilder.Fusion.cs` | 147 | OperacionBuilder, ClaveFusion | Pulido de rendimiento de SC_Operacion (parte 2): la ciudad usa ~6.000 piezas del kit SOLO VISUALES (losetas de piso, asf… |
| `OperacionBuilder.Prestigio.cs` | 147 | OperacionBuilder | "Prestigio": cien pasadas de ambiente, decoracion y juego de luces de la ciudad (todo visual, sin colliders; el NavMesh … |
| `Ex05_CrateresGraphs.cs` | 146 | Ex05_CrateresGraphs | VFXFinal · A7 · contrato v1 |
| `F2GraphOps.cs` | 146 | F2Value, F2GraphOps | VFXFinal · WP-17 · contrato v2-SP Atajos para armar subgrafos con el DSL público (SgGraph / SgNode / SgPort). Cada opera… |
| `MedidorDeFases.cs` | 146 | MedidorDeFases | WP11: medidor de rendimiento por fase que separa lo que cuesta el JUEGO de lo que cuesta el editor. Se usa por CLI en Pl… |
| `ShEl03_DisolucionAssets.cs` | 145 | ShEl03_DisolucionAssets | VFXFinal · A2 · contrato v1 |
| `ShTr04_CharcoSangreAssets.cs` | 145 | ShTr04_CharcoSangreAssets | / <summary> / Assets de SH-TR-04: material plantilla del charco (<c>Materials/SH-TR-04_Charco.mat</c>; cada decal del po… |
| `SgLayout.cs` | 145 | SgLayout | VFXFinal · WP-16 · contrato v1 |
| `ChecksCoherencia.EnemigosZapadorOficial.cs` | 144 | ChecksCoherencia | Comprobaciones de P3.5 (ZAPADOR) y P3.6 (OFICIAL INHIBIDOR). |
| `VfxRendimientoArchivos.cs` | 143 | VfxRendimientoArchivos | VFXFinal · WP-29 · contrato v2-SP |
| `ChecksCoherencia.EfectosAmbiente.cs` | 143 | ChecksCoherencia | COH-EFX-26..30 (P3.13, P3.14): disparador, tope, vida, influencia y apagado, sin modo Play. |
| `ShEl04_DistorsionCalorGraphs.cs` | 142 | ShEl04_DistorsionCalorGraphs | VFXFinal · A3 · contrato v1 · ola 5 (W5_H2): radio de la máscara como propiedad (Radio Mascara) |
| `GraphBuildContext.cs` | 141 | GraphBuildContext | VFXFinal · WP-19 · contrato v1 |
| `HeadlessBuilder.cs` | 141 | HeadlessBuilder | Resuelve el path de salida: variable de entorno (para CI) > EditorPrefs (configurable por herramienta) > default relativ… |
| `Pp02_AtmosferaGuerraAssets.cs` | 140 | Pp02_AtmosferaGuerraAssets | VFXFinal · A5 · contrato v1 |
| `VfxInformeJson.cs` | 140 | VfxInformeJson | VFXFinal · WP-18 · contrato v2-SP |
| `MonedaMunicionBuilder.cs` | 140 | MonedaMunicionBuilder | Ronda 12: la municion que sueltan los enemigos era un cubo amarillo. Ahora es una MONEDA 3D con una bala en relieve, com… |
| `BatchEntry.cs` | 139 | BatchEntry | VFXFinal · WP-19 · contrato v1 |
| `OperacionBuilder.EntornoPorEscenas.cs` | 139 | OperacionBuilder, StringBuilderLite | El entorno de SC_Operacion repartido en tres escenas aditivas: SC_Operacion_Cuarteles, _Ruta y _Ciudad. Cada una tiene c… |
| `ChecksCoherencia.RendimientoTotal.cs` | 138 | ChecksCoherencia, FilaDeRendimiento | TOT-REN-*: presupuesto del plan §13 contra la medicion versionada (Docs/FASE_TOTAL/rendimiento_medicion.tsv). La medicio… |
| `RutasDelNivel.cs` | 138 | TipoDeRuta, RutaDelNivel, RutasDelNivel | Los CAMINOS del nivel de SC_Gameplay como datos (poligonales en XZ): una sola fuente de verdad para El nivel es un corre… |
| `ShEl02_BrasasAssets.cs` | 137 | ShEl02_BrasasAssets, Piece | VFXFinal · A1 · contrato v1 |
| `ChecksCoherencia.Nivel3.cs` | 137 | ChecksCoherencia | COH-NIV-G de N3 PUENTE CORTADO (P4.10). Abren SC_Nivel3 (generarla antes con J2) y no la guardan. |
| `ShEl02_BrasasGraphs.cs` | 135 | ShEl02_BrasasGraphs | VFXFinal · A1 · contrato v1 |
| `FichaPlacementTable.cs` | 135 | FichaPlacementRow, FichaPlacementFile, FichaPlacementTable | VFXFinal · INT-5 · ola 5 |
| `Ex04_TrazadorasGraphs.cs` | 134 | Ex04_TrazadorasGraphs | VFXFinal · A9 · contrato v1 |
| `ChecksCoherencia.VestidorYAmbiente.cs` | 134 | ChecksCoherencia | COH-EFX-31/32/36 (P4.8), COH-AUD-C (P4.11) y COH-NIV-V (P4.7). |
| `Ex01_HumoBengalaAssets.cs` | 132 | Ex01_HumoBengalaAssets | VFXFinal · A6 · contrato v1 |
| `ChecksDeKit.cs` | 132 | ChecksDeKit | COH-KIT-01..03 (P1.2). Cada metodo devuelve null si pasa o el motivo de la falla. El corredor de ChecksCoherencia los en… |
| `HeadlessTestRunner.Fase18.cs` | 132 | HeadlessTestRunner | FASE 18 (ronda 9): reservas de municion, mando, accesibilidad, fuego amigo en DIFICIL, IA con granadas y supresion, esta… |
| `BosqueDeInicioR18.cs` | 131 | BosqueDeInicioR18 | Ronda 18: (1) el punto de arranque queda limpio de arboles y arbustos; (2) el muro sur desaparece y detras del arranque … |
| `WeaponPrefabBuilder.cs` | 131 | WeaponPrefabBuilder | Arma los prefabs de arma REAL (rifle/pistola/pesada/metralleta) a partir de los FBX multi-parte de Assets/ARTS/SP_Arte/_… |
| `Ps04_SalpicaduraSangreAssets.cs` | 130 | Ps04_SalpicaduraSangreAssets | VFXFinal · A6 · contrato v1 |
| `DestruccionTotalGameplay.cs` | 129 | DestruccionTotalGameplay | Bug #037/#038 (2026-12-14): SC_Gameplay "muy muy destruible": muros, casas, torres, contenedores, arboles, farolas y ado… |
| `VfxResultado.cs` | 128 | VfxResultado | VFXFinal · WP-18 · contrato v2-SP |
| `MemoriaDelEditor.cs` | 128 | MemoriaDelEditor | La RAM del editor crecia con cada Play (hasta ~14 GB). Causas medidas fuera de Play (editor parado, SC_Operacion abierta… |
| `Plano_Nivel3.cs` | 128 | Plano_Nivel3 | Plano de N3 PUENTE CORTADO (7.G): valle de 90 x 220 m que se recorre de sur (z = -110) a norte. z -98  salida de la escu… |
| `PartidaDeDominio.cs` | 128 | PartidaDeDominio | Juega DOMINIO entero en modo Play (PilotoDeDominio contra el comandante) para medir la dificultad sin build: XVFB=1 ... … |
| `Pp03_VinetaDanoAssets.cs` | 127 | Pp03_VinetaDanoAssets | VFXFinal · A5 · contrato v1 |
| `ChecksCoherencia.Limpieza.cs` | 127 | ChecksCoherencia | P3.9 y P3.11 (7.F): limpieza en juego, lenguaje de luz y briefing. Escenario sintetico, sin Play. |
| `PlaymodeCleanup.cs` | 127 | PlaymodeCleanup | BUG REAL: decals (agujeros de bala, crateres) y escombros creados en Play mode quedaban manchando la escena despues de f… |
| `ChecksCoherencia.A01.cs` | 126 | ChecksCoherencia | Comprobaciones de los fallos de la auditoria A01. |
| `ChecksCoherencia.NivelN5.cs` | 126 | ChecksCoherencia | COH-NIV-G de N5 LA ANTENA. Las de escena necesitan SC_Nivel5 generada (NivelesNuevosBuilder -nivel 5). |
| `FondoDelMundoBuilder.cs` | 126 | FondoDelMundoBuilder | Pedido explicito: "expandi el mapa, no debo poder ver el vacio, llena el nivel y poblalo de arboles en el fondo muy lejo… |
| `OperacionBuilder.MansionLujo2.cs` | 126 | OperacionBuilder | Pasadas de lujo 11 a 17: salon de baile, celdas, azotea y fachada (todo visual, sin colliders). |
| `OperacionBuilder.PortonBlindado.cs` | 126 | OperacionBuilder | Bug #309: arte del portón blindado (dos hojas de acero con costillas, cruz, banda de peligro, remaches, cerradura y dint… |
| `PerfSpikes.cs` | 126 | PerfSpikes, Marcador | Cazador de picos ("hipo cada X segundos al caminar"). En Play, cada frame de juego mide el tiempo real y, si pasa del um… |
| `AuditoriaDeMansion.cs` | 125 | AuditoriaDeMansion, Fila | D2 (2026-12-15): regla de la mansion pedida por el usuario. Indestructible = muro perimetral (Casco) + escaleras + losas… |
| `MeshForge.Mannequin.cs` | 124 | MannequinLayout, MeshForge | VFXFinal · WP-16c · contrato v1 Forja de mallas: maniquí del soldado (11 piezas con 8 mallas) de unos 1,8 m de pie. El s… |
| `AuditoriaDeColliders.cs` | 124 | AuditoriaDeColliders | R13 T10: cuenta solo los renderers ENCENDIDOS (antes contaba tambien los apagados y no detectaba portones, sacos ni comp… |
| `AuditoriaDeDestruccion.cs` | 124 | AuditoriaDeDestruccion, Fila | C2 (2026-12-14): auditoria de destruccion de TODAS las escenas jugables. "Todo destruible salvo los limites del mundo". … |
| `VfxLayout.cs` | 123 | VfxLayout | VFXFinal · WP-P3 · contrato v2-SP |
| `Lg01_MarcadorImpactoGraphs.cs` | 122 | Lg01_MarcadorImpactoGraphs | VFXFinal · WP-20 · contrato v2-SP |
| `VfxRendimientoConsolidar.cs` | 122 | VfxRendimientoConsolidar | VFXFinal · WP-29 · contrato v2-SP |
| `UsoEnJuego.cs` | 121 | UsoEnJuego | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs065.R13_T5.cs` | 120 | ChecksBugs065 | Ronda 13, T5 (decision D7): al mantener [E] sobre un caido queda UN solo elemento de feedback visual (el engranaje radia… |
| `ChecksCoherencia.PlanFaltantes.cs` | 120 | ChecksCoherencia | Pruebas del plan que faltaban segun A12 (A02-01) y no dependen de las carpetas de la sesion de unificacion. |
| `PruebaDeSupervivientes.cs` | 120 | PruebaDeSupervivientes | Lo que crea una escena de juego no puede seguir vivo en la siguiente, salvo lo anotado en Permanentes con su motivo. Un … |
| `Lg04_RachaBajasAssets.cs` | 119 | Lg04_RachaBajasAssets | VFXFinal · WP-22 · contrato v2-SP |
| `ChecksBugs065.Nov13.cs` | 119 | ChecksBugs065 | Revision del 2026-11-13 de la lista de pendientes de la tanda del 07/11: lo que no tenia medicion propia (snap al dispar… |
| `ChecksBugs065.R13_T9.cs` | 119 | ChecksBugs065 | Ronda 13, T9: calles con sentido. Sin calle de aproximacion, la T existe, los bordes cortos de cada calle nueva tocan ot… |
| `ChecksBugs104.Arte.cs` | 119 | ChecksBugs065 | Tanda #104-#132, P2: arte. #109 pesos de piel de los soldados (astillas mano->cadera con la animacion de accion). |
| `OperacionPrueba.cs` | 119 | OperacionPrueba | Prueba por CLI de la Operacion Cuartel: "arranca desde el objetivo X". Desde la terminal (editor abierto, SC_Operacion e… |
| `TextureForge.cs` | 118 | TextureForge | VFXFinal · WP-16c · contrato v1 Utilidades de textura procedural (sin UnityEngine). El plan no prevé ninguna textura: lo… |
| `Lg05_MultibajaAssets.cs` | 118 | Lg05_MultibajaAssets | VFXFinal · WP-21 · contrato v2-SP |
| `ChecksCoherencia.NivelN5.Recorrido.cs` | 118 | ChecksCoherencia | El NavMesh puede mostrar un camino que el soldado no puede caminar (paredes, bordes, terreno, rampas): esto lo recorre c… |
| `CinematicaIntroBuilder.cs` | 118 | CinematicaIntroBuilder | Arma el camino de camara de la cinematica de apertura en SC_Gameplay: un GameObject raiz "CinematicaDeIntro" (mismo nive… |
| `PulidoNivel2Nov11.cs` | 118 | PulidoNivel2Nov11, Clave | Pulido del nivel 2 (SC_Operacion + 3 sectores aditivos), 2026-11-11. Corre con las 4 escenas abiertas. Todo es IDEMPOTEN… |
| `NivelesNuevosBuilder.cs` | 117 | NivelesNuevosBuilder | Genera las escenas de los niveles nuevos (idempotente). CLI: Sin -nivel genera las cuatro. La base es SC_Gameplay (se ab… |
| `ValidacionR15.cs` | 117 | ValidacionR15, Par | Ronda 15: validaciones de nivel que se corren desde el Editor sobre las escenas abiertas (EscenasR13.Asegurar) sin entra… |
| `ShOp01_DegradacionAssets.cs` | 116 | ShOp01_DegradacionAssets | VFXFinal · A1 · contrato v1 |
| `VfxCriteriosDeNivelPuente.cs` | 116 | VfxCriteriosDeNivelPuente | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs104.Carga.cs` | 116 | ChecksBugs065 | P11 (#130, #131): pantalla de carga con mapa y texto de la intro. Bug130  (SC_MainMenu) SceneLoader.Cargar("SC_Gameplay"… |
| `LimpiezaDePlazaD2.cs` | 116 | LimpiezaDePlazaD2 | D2 (2026-12-15): "limpia un poco mas la plaza, que no haya tantos obstaculos genericos". Retoque EN SITIO e idempotente … |
| `F2SubGraphs.cs` | 115 | F2SubGraphs | VFXFinal · WP-17 · contrato v2-SP Los siete subgrafos compartidos de los efectos de logro (plan2 anexo D, sección 2), en… |
| `Lg01_MarcadorImpactoAssets.cs` | 113 | Lg01_MarcadorImpactoAssets | VFXFinal · WP-20 · contrato v2-SP |
| `SpGameSurface.cs` | 113 | SpGameSurface, Properties, Sample | VFXFinal · WP-25b · contrato v2-SP |
| `OperacionBuilder.PrestigioPlaza.cs` | 113 | OperacionBuilder | Pasadas 41-60: la plaza civica (centro 322, 228; fuente al sur en 322, 215.5). |
| `AzoteaPrueba.cs` | 112 | AzoteaPrueba | D2 (2026-12-15): prueba en Play de que nadie cae al vacio desde la azotea de la mansion. Con el editor en Play (SC_Opera… |
| `F2Forja.cs` | 111 | F2Forja, Report, DebugLog | VFXFinal · WP-17 · contrato v2-SP Punto de entrada de la forja F2: mallas + subgrafos compartidos de los efectos de logr… |
| `ChecksBugs065.R13_T4.cs` | 111 | ChecksBugs065 | Ronda 13, T4: mira del canon fija por defecto en el asiento de artillero de la Operacion (clic derecho alterna) y anillo… |
| `DetectorDeSolapes.cs` | 109 | DetectorDeSolapes, Solape, Cara | Bug #298 ("parpadean esas caras, es porque se solapan las geometrias"): z-fighting = dos caras con la misma normal, en e… |
| `MissionFlowTestRunner.cs` | 109 | MissionFlowTestRunner, MissionFlowTestBehaviour | Pedido explicito: "testea el completar la mision inicial" + "testea el nivel entero hasta terminarlo y quiero que diseñe… |
| `ShOp03_CarbonizacionAssets.cs` | 108 | ShOp03_CarbonizacionAssets | VFXFinal · A1 · contrato v1 |
| `VfxCriteriosDeNivel.cs` | 108 | VfxCriteriosDeNivel | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksBugs065.R13_T8.cs` | 108 | ChecksBugs065 | Ronda 13, T8: enemigos atrapados en los cubiculos de reserva tras la 2.a puerta. Sin sin Barrera_Reserva_SoloEnemigos hu… |
| `SegmentarMuros.cs` | 108 | SegmentarMuros | Bug #047 (2026-12-14): "los muros no deben romperse todos, toda la hilada entera, sino por tramos". Cada muro largo del … |
| `PerfFrames.cs` | 107 | PerfFrames | Captura el profiler del Editor sin abrir la ventana y vuelca, para los frames mas lentos, el camino mas caro del arbol d… |
| `ChecksCoherencia.NivelN4.cs` | 106 | ChecksCoherencia | Comprobaciones de P4.3 y P4.4 (N4) sobre la escena generada. No guarda la escena. |
| `PulidoNivel2R13.cs` | 106 | PulidoNivel2R13 | / <summary> / Ronda 13 · T17, pulido general del nivel 2. A diferencia de PulidoNivel2Nov11 (mismo patron de lista de no… |
| `ShOp02_TerrenoBosqueAssets.cs` | 105 | ShOp02_TerrenoBosqueAssets | VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): cámara sobre los charcos, mezcla de la vista 0,5 s, reflejo del cielo |
| `VfxInspector.cs` | 105 | VfxInspector | VFXFinal · WP-P3 · contrato v2-SP |
| `SpNivelesAssets.cs` | 104 | SpNivelesAssets | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksBugs065.R17d.cs` | 104 | ChecksBugs065 | Ronda 17d: requisito de entrega "menu de opciones modificable en partida: resolucion, calidad grafica, iluminacion y sen… |
| `ChecksBugs104.Comun.cs` | 104 | ChecksBugs065 | Tanda #104-#132, P0: helpers comunes de los checks. Las capturas de validacion usan el prefijo v3_ + numero de bug (Asse… |
| `MinimapIconBakePipeline.cs` | 104 | MinimapIconBakePipeline | Hornea en la escena el icono de minimapa de cada soldado/vehiculo YA colocado a mano (por el level builder), para que el… |
| `OperacionBuilder.Centro.cs` | 104 | OperacionBuilder | Zona 3: centro de datos, computadora, oleadas y torretas de la salida norte (OperacionDirector.Centro). |
| `OperacionBuilder.TerminalDeMando.cs` | 104 | OperacionBuilder | Bug #315 ("mejora la geometria de aqui"): la terminal del Centro de Datos tenia un monitor rojo de 3,2 x 1,5 m y tres pa… |
| `OperacionBuilder.LoteA1214.cs` | 103 | OperacionBuilder | Bugs 21, 22, 27(no, es runtime), 29 y 30 del reporte del 14/12 sobre las escenas de Operacion ya construidas (se corre c… |
| `ChecksBugs065.R13_T2.cs` | 102 | ChecksBugs065 | Ronda 13, T2 (decision D4): el lanzacohetes mata al helicoptero jefe de la azotea con 4 / 4 / 5 cohetes (Facil / Medio /… |
| `OperacionBuilder.SalidaNorte.cs` | 102 | OperacionBuilder | Portón de la SALIDA NORTE del Centro de Datos (el primero del nivel): entre los pilares de franjas amarillas y negras el… |
| `AudioAnalisisReport.cs` | 101 | AudioAnalisisReport, Fila | Item 65 (Ronda 11): "los sonidos se verificaron por metricas y no de oido". Un agente no oye, pero puede medir mas que "… |
| `ChecksBugs065.R13_T6.cs` | 101 | ChecksBugs065 | Ronda 13, T6: liberar milicianos con una cinematica de 2 s (reja que baja, camara corta) y el aviso DESPUES. |
| `F2SegmentTable.cs` | 100 | F2SegmentTable, Bar | VFXFinal · WP-17 · contrato v2-SP Datos puros del dígito de siete segmentos (sin Unity): qué barras se prenden para cada… |
| `TexturasDeTerreno.cs` | 99 | TexturasDeTerreno | Capas extra del terreno del nivel, generadas por codigo (mismo estilo de manchas suaves de 128 px que las de pasto y tie… |
| `NavMeshSetupPipeline.cs` | 98 | NavMeshSetupPipeline | Dejar activa la escena principal |
| `SoundBankBuilder.cs` | 97 | SoundBankBuilder | VFXFinal · WP-15 · contrato v2-SP |
| `Lg02_DestelloCabezaAssets.cs` | 96 | Lg02_DestelloCabezaAssets | VFXFinal · WP-20 · contrato v2-SP |
| `SpNivelesReport.cs` | 96 | SpNivelesReport | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksCoherencia.Equilibrio.cs` | 96 | ChecksCoherencia | COH-DOM-22..25: equilibrio de los dos mapas de Dominio sobre sus escenas generadas, y el puesto avanzado. |
| `PesadoAnimacion.cs` | 95 | PesadoAnimacion | Animacion del enemigo PESADO (pedido 2026-11-07: "su animacion de mixamo tambien sea de alguien pesado con esa metrallet… |
| `CliBuilder.cs` | 94 | CliBuilder | Build de Windows x64 invocable por linea de comandos (-batchmode -executeMethod SP.EditorTools.CliBuilder.BuildWindows64… |
| `OperacionBuilder.EmpaquetarSueltos.cs` | 94 | OperacionBuilder | Lo que el reparto dejo sin prefab (contenedores con NavMesh o luces propias, o de menos de 60 m): cada uno pasa a ser un… |
| `MeshForge.Unity.cs` | 93 | MeshForge | VFXFinal · WP-16c · contrato v1 Última capa de la forja de mallas: convierte el RawMesh puro en UnityEngine.Mesh (único … |
| `SgNaming.cs` | 93 | SgNaming | VFXFinal · WP-16 · contrato v1 |
| `ChecksBugs065.R13_T7.cs` | 93 | ChecksBugs065, MedidaDeManada | Ronda 13, T7: perros en manada sin solaparse. 12 perros contra un jugador quieto e invulnerable: distancia minima entre … |
| `ChecksCoherencia.DominioAuditoria.cs` | 93 | ChecksCoherencia | COH-DOM-26..29: hallazgos de la auditoria de la ronda 1 sobre Dominio. |
| `OperacionBuilder.PortonCuartel.cs` | 93 | OperacionBuilder | Portón norte del cuartel (el primero del nivel, el de la bomba "CARGA PORTON NORTE"): era una barrera lisa roja y blanca… |
| `SgNode.cs` | 92 | SgNode | VFXFinal · WP-16 · contrato v1 |
| `ChecksBugs065.R18b.cs` | 92 | ChecksBugs065 | Ronda 18, BUG #017 ("estan enterrados"): la guarnicion del Centro de datos (y sus refuerzos) nacian con el pivote a piso… |
| `VolumeProfileBuilder.cs` | 88 | VolumeProfileBuilder | VFXFinal · WP-17 · contrato v1 |
| `VfxListaDeChecks.cs` | 88 | VfxListaDeChecks | VFXFinal · WP-18 · contrato v2-SP |
| `F2Assets.cs` | 85 | F2Assets | VFXFinal · WP-17 · contrato v2-SP Escribe en Meshes/ las siete mallas F2. Idempotente: una malla que ya existe se rellen… |
| `CapturasDeLuz.cs` | 85 | CapturasDeLuz | Fotos de cada nivel (a la altura del jugador y tactica desde arriba) para juzgar la luz sin jugar. XVFB=1 ... -quit -exe… |
| `ChecksCoherencia.Visual.cs` | 85 | ChecksCoherencia | COH-VIS: hallazgos visuales de la auditoria que no deben volver. |
| `OperacionBuilder.PrestigioMansion.cs` | 85 | OperacionBuilder | Pasadas 81-100: fachada y entorno de la mansion (norte = +z; la fachada principal mira al sur, z = Z0). |
| `Sg.cs` | 84 | Sg | VFXFinal · WP-16 · contrato v1 |
| `SgTarget.cs` | 83 | SgTarget | VFXFinal · WP-16 · contrato v1 |
| `GoapDemo.cs` | 83 | GoapDemo | Arma SC_GoapDemo y la prueba en modo Play: -executeMethod SP.EditorTools.GoapDemo.ArmarYProbar (sin -quit). |
| `HeadlessTestRunner.FaseG1.cs` | 83 | HeadlessTestRunner | G1 (2026-12-15, bugs #64-#78): regla CORREGIDA de destruccion de la Operacion. Check permanente: |
| `ChecksBugs065.R13_T16.cs` | 82 | ChecksBugs065 | Ronda 13, T16: assets menos primitivos. Cada prop tocado tiene >= 5 piezas visuales o >= 200 triangulos, el collider rai… |
| `OperacionBuilder.Correcciones.cs` | 82 | OperacionBuilder | Correcciones de los bugs #236 / #239 / #252 sobre SC_Operacion ya construida (se corre despues de RetocarEscenaAbierta):… |
| `DslResave.cs` | 81 | DslResave | VFXFinal · WP-P3 · contrato v2-SP |
| `UrpAssetPatcherEntry.cs` | 81 | UrpAssetPatcherEntry | VFXFinal · WP-P4 · contrato v2-SP |
| `VfxPreparadorDeModo.cs` | 81 | VfxPreparadorDeModo | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksCoherencia.RendimientoBase.cs` | 80 | ChecksCoherencia | Plan §13, primer renglon (A08-01): la mediana de simulacion por cuadro de cada escena no empeora mas de 15 % contra la l… |
| `AudicionDeSonidos.cs` | 79 | AudicionDeSonidos | Item 65 (Ronda 12): el analisis de audio mide, pero el timbre y "si queda bien" solo lo juzga un oido. Esta herramienta … |
| `SgSurface.cs` | 78 | SgSurface | VFXFinal · WP-P3 · contrato v2-SP |
| `DslDescribe.cs` | 77 | DslDescribe | VFXFinal · WP-P3 · contrato v2-SP |
| `VfxValue.cs` | 77 | VfxType, VfxSpace, VfxBlend | VFXFinal · WP-16 · contrato v1 |
| `VfxExpectativas.cs` | 77 | VfxExpectativas | VFXFinal · WP-18 · contrato v2-SP |
| `HeadlessTestRunner.Fase25.cs` | 77 | HeadlessTestRunner | FASE 25 (Ronda 19, Docs/PLAN_R19_v2.md, tarea G4): logica pura de la R19, sin Play. H25.1 ProgresoDeNiveles (carril A)  … |
| `AudioImportFix.cs` | 76 | AudioImportFix | WP2 (#065/#095): un clip ESTEREO en una AudioSource 3D no se posiciona bien (los dos canales quedan abiertos a izquierda… |
| `ChecksBugs065.R17e.cs` | 76 | ChecksBugs065 | Ronda 17e: cierre de los huecos de feedback. Lo que se puede medir sin teclado: la orden de mover devuelve false (y no s… |
| `VfxCriterios.cs` | 75 | VfxCriterios | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksBugs065.R13_T12.cs` | 73 | ChecksBugs065 | Ronda 13, T12: sin camion, tambores ni generador junto al inicio; la 1.a puerta se abre solo con la carga del porton nor… |
| `ChecksCoherencia.Composicion.cs` | 73 | ChecksCoherencia | Comprobaciones de P3.10 (composicion de enemigos de N1 y N2). |
| `LimpiezaCoherencia.cs` | 73 | LimpiezaCoherencia | Fase Coherencia P3.9: mide Tutorial, Nivel 1 y Nivel 2 con los auditores existentes, antes y despues del parche de runti… |
| `ShowcaseRendererIndex.cs` | 71 | ShowcaseRendererIndex | VFXFinal · WP-P5 · contrato v2-SP |
| `SpLevelDataAssets.cs` | 71 | SpLevelDataAssets | VFXFinal · WP-25 · contrato v2-SP |
| `SondaA01.cs` | 71 | SondaA01 | Entra en Play sin tocar ningun control y anota las luces puntuales/focales encendidas (por nombre) y los avisos de nivel… |
| `ChecksBugs065.R13_T14.cs` | 69 | ChecksBugs065 | Ronda 13, T14: ambientacion de desierto. Arboles de terreno entre 600 y 1500 (escena Ruta, Ola 2), arbustos rodantes ent… |
| `ChecksCoherencia.RendimientoEmpeora.cs` | 69 | ChecksCoherencia | A13-07: los sistemas nuevos (Vida, Mil, Tropa...) tambien corren en escenas que no son "de sistema nuevo" (zombis con La… |
| `ChecksBugs065.VisualDemolicion.cs` | 68 | ChecksBugs065 | Verificacion visual de lo que quedaba sin mirar: (a) [quitado en R13 T12 con el generador], (b) la trazadora de primera … |
| `SgEnums.cs` | 66 | SgBlend, SgFullscreenBlend, SgZTest | VFXFinal · WP-16 · contrato v1 |
| `VfxModoDeCheck.cs` | 66 | VfxModoDeCheck | VFXFinal · WP-18 · contrato v2-SP |
| `SubirBacklogBugs.cs` | 66 | SubirBacklogBugs | Sube al Sheet los reportes que quedaron solo en Registros/ (los marcados desde el Editor antes de 2026-11-20). Uso: Subi… |
| `ChecksCoherencia.SesionLog.cs` | 65 | ChecksCoherencia | El bloque de 5 s del registro de sesion se arma en varios cuadros: en el medio se pueden destruir soldados o cambiar de … |
| `SgCompat.cs` | 64 | SgCompat | VFXFinal · WP-P3 · contrato v2-SP |
| `CinematicaSonda.cs` | 64 | CinematicaSonda | Sonda de la cinematica inicial (bug #136, "esta solapado"): con el juego en Play, mira cada frame si la camara de la cin… |
| `SoldierPrefabPipeline.cs` | 64 | SoldierPrefabPipeline | Pedido explicito: "Crea un prefab para cada soldado y limpia un poco". Los 3 aliados jugables (Soldado_1_Vega/2_Kes/3_Do… |
| `DslNodeCatalog.cs` | 63 | DslNodeCatalog, NodeInfo, Catalog | VFXFinal · WP-16 · contrato v1 |
| `AjusteDeRendimiento.cs` | 63 | AjusteDeRendimiento | Auditoria de rendimiento (R1, R3, R4): corrige las escenas ya generadas sin rehacerlas. Los generadores hacen lo mismo, … |
| `BuildAndPack.cs` | 62 | BuildAndPack | — |
| `ChecksBugs065.Nov13c.cs` | 62 | ChecksBugs065 | Tanda del 2026-11-13 (tanque, barricadas de la ruta, perros, fuente, azotea). |
| `RastroDeArchivos.cs` | 62 | RastroDeArchivos, Foto | Que comprobacion ensucia el repositorio: compara `git status` y los materiales marcados en memoria antes y despues de ca… |
| `IAssetBuildContext.cs` | 61 | IAssetBuildContext | VFXFinal · WP-19 · contrato v1 |
| `ChecksCoherencia.AudioB.cs` | 60 | ChecksCoherencia | Comprobaciones del paquete P3.15 (audio lote B y conexion del lote A). |
| `ChecksCoherencia.Avisos.cs` | 60 | ChecksCoherencia | Avisos vistos en los logs de juego (SC_RTS y SC_Operacion). |
| `SgReport.cs` | 59 | SgReport | VFXFinal · WP-16 · contrato v1 |
| `OperacionBuilder.Rendimiento.cs` | 59 | OperacionBuilder | Pulido de rendimiento de SC_Operacion: la ciudad tiene ~13.000 renderers y casi ninguno era estatico (9.361 draw calls e… |
| `VfxAutopruebaEditor.cs` | 58 | VfxAutopruebaEditor | VFXFinal · WP-18 · contrato v2-SP |
| `SpNivelesBuilder.cs` | 58 | SpNivelesBuilder | VFXFinal · WP-25 · contrato v2-SP |
| `ChecksBugs065.R13_T13.cs` | 58 | ChecksBugs065 | Ronda 13, T13: el "cuadro gris" del objetivo 4. Dos hipotesis: la losa Plaza_Cemento (cubo liso de 30 x 30 bajo el tanqu… |
| `OperacionBuilder.PlazaUnica.cs` | 57 | OperacionBuilder | Bug #295 (retoque EN SITIO e idempotente de SC_Operacion, nunca reconstruye): los dos sectores de la defensa (A calle no… |
| `TutorialAutoPlayerMenu.cs` | 57 | TutorialAutoPlayerMenu | Menu de Editor para el pedido "quiero un script con timers para el tutorial que de manera mecanica haga todo el tutorial… |
| `ChecksBugs065.R13_T15.cs` | 56 | ChecksBugs065 | Ronda 13, T15: la plaza con solado real. 0 'Adoquin' ni 'Patio_Losa' activos, a lo sumo 12 renderers de piso en la caja … |
| `ArtsUsoReport.cs` | 55 | ArtsUsoReport | Item 89: dice cuanto de Assets/ARTS usa de verdad el juego. Raices = todo lo que vive fuera de ARTS (escenas, prefabs, m… |
| `RespaldoDeEscenas.cs` | 55 | RespaldoDeEscenas | Item 93: SC_TestLevel, SC_Menu y SC_Tutorial se regeneran por codigo (la suite y los builders las reescriben), asi que u… |
| `Vfx.cs` | 52 | Vfx | VFXFinal · WP-P3 · contrato v2-SP |
| `Lg0102_Mannequin.cs` | 52 | Lg0102_Mannequin | VFXFinal · WP-20 · contrato v2-SP |
| `ChecksTotal.cs` | 52 | ChecksTotal | Corredor de las comprobaciones TOT-* de la Fase Total (plan §4). No las define: reusa las de ChecksCoherencia cuyo id em… |
| `OperacionBuilder.CierreCiudad.cs` | 52 | OperacionBuilder | #116: "en el mapa hay sectores no terminados". Vista cenital de los 4 bordes de la ciudad (Assets/Validacion/v3_116_*): … |
| `HeadlessTestRunner.Camaras.cs` | 51 | HeadlessTestRunner | #53/#54 (2026-12-15): check permanente de camaras. Una camara de capturas ("__shotcam", depth 0 como la MainCamera) qued… |
| `HeadlessTestRunner.Fase22.cs` | 51 | HeadlessTestRunner | FASE 22: eliminacion de los Find de runtime. Los servicios unicos exponen "Activo", el tutorial lee un catalogo serializ… |
| `CursadaReemplazosMenu.cs` | 50 | CursadaReemplazosMenu | VFXFinal · WP-28b · menú y entrada por línea de comandos de la herramienta de reemplazos de cursada. Único archivo del p… |
| `ChecksBugs065.Bug317.cs` | 50 | ChecksBugs065 | Bug #317 ("ese no me dispara, quiero que me dispare a mi o a mis aliados"): en la captura la escuadra esta a ~70 m del f… |
| `HeadlessTestRunner.FaseH1.cs` | 49 | HeadlessTestRunner | H1 (2026-12-15, bugs #79 y #80): "se traba mucho" con muchas explosiones + enemigos trabados. Checks permanentes de las … |
| `LogroCatalogSource.cs` | 48 | LogroCatalogSource | VFXFinal · WP-27 · contrato v2-SP |
| `BuildWeb.cs` | 47 | BuildWeb | Build para navegador (WebGL), pensado para subir a una pagina de juegos: comprimido con gzip y con el descompresor de re… |
| `CapturasDeUi.cs` | 47 | CapturasDeUi | Foto de la tarjeta DANO de Configuraciones sin entrar en Play (los objetos son temporales y no se guardan en ninguna esc… |
| `BuildGrabador.cs` | 46 | BuildGrabador | Build de Linux SOLO para grabar: una sola API grafica (OpenGL, la que dibuja llvmpipe bajo Xvfb). Con Vulkan y OpenGL ju… |
| `SgPort.cs` | 45 | SgPort | VFXFinal · WP-16 · contrato v1 |
| `SgStage.cs` | 45 | SgStage | VFXFinal · WP-16 · contrato v1 |
| `GuardaDeEstado.cs` | 45 | GuardaDeEstado | Entre una comprobacion y otra: los registros estaticos (coberturas, actores, zonas) sobreviven al cambio de escena, asi … |
| `HeadlessTestRunner.FaseI1.cs` | 45 | HeadlessTestRunner | I1 (2026-12-15, pedidos #81-#90 del dueno): checks permanentes. Los de comportamiento viven en el codigo fuente (lo visu… |
| `Escenarios.Nuevos.cs` | 45 | Escenario | Escenarios que nombran codigo posterior al commit base: no se copian a ese arbol. |
| `VfxOutput.cs` | 44 | VfxOutput | VFXFinal · WP-16 · contrato v1 |
| `ChecksCoherencia.Outline.cs` | 44 | CoherenciaOutline | PED-W25-04: la torre es objetivo (TorreDestruible) y obstaculo con material de efecto (ObstacleMarker): un solo id. |
| `ChecksCoherencia.Materiales.cs` | 44 | ChecksCoherencia | COH-MAT-01: cachear y repintar el color de un obstaculo o vehiculo con un shader sin _Color no tira errores (daban 7 al … |
| `SgProperty.cs` | 43 | SgProperty | VFXFinal · WP-16 · contrato v1 |
| `VfxBlockAlias.cs` | 43 | VfxBlockAlias | VFXFinal · WP-P3 · contrato v2-SP |
| `ChecksBugs065.R13_Ola3.cs` | 43 | ChecksBugs065 | Ronda 13, T19: la fuente del gameplay sale de FuentesBelicas; la integrada (LegacyRuntime) queda solo como respaldo ahi. |
| `ChecksCoherencia.Enemigos.cs` | 42 | ChecksCoherencia | Comprobaciones del paquete P1.3. |
| `ChecksCoherencia.AudioA.cs` | 41 | ChecksCoherencia | Comprobaciones del paquete P2.17 (audio lote A). |
| `ChecksCoherencia.AudioD.cs` | 41 | ChecksCoherencia | Comprobaciones del paquete P5.10 (audio lote D). |
| `VfxReport.cs` | 40 | VfxReport | VFXFinal · WP-16 · contrato v1 |
| `AjustesDeLuzNov08.cs` | 40 | AjustesDeLuzNov08 | Bugs #382 y #387 (2026-11-08): "baja el brillo de las ventanas, es mucho" y "el resto de luces deberian tener menos inte… |
| `ChecksCoherencia.Menu.cs` | 39 | ChecksCoherencia | Cada modo agrega su boton al menu principal desde su propio archivo: nadie comprueba que no caigan en el mismo lugar. |
| `MisionBuilder.cs` | 38 | MisionBuilder | Arma la mision de rescate en SC_Gameplay: un objeto "Mision" con el MisionDirector y las referencias a los prefabs (enem… |
| `OperacionBuilder.Casas.cs` | 38 | OperacionBuilder | Bug #296 ("se rompio la geometria del edificio, repararlo"): las 16 casas de la ciudad (Casa_1..Casa_16) tenian el MeshR… |
| `UsoEnJuegoEfecto.cs` | 37 | UsoEnJuegoEfecto | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksCoherencia.Carga.cs` | 37 | ChecksCoherencia | COH-CAR-01: el Asalto enviado con [Q] que queda frenado justo afuera del radio (el jugador parado junto a la carga) la c… |
| `HeadlessTestRunner.Guarda.cs` | 36 | HeadlessTestRunner | 2026-12-15: una corrida de la suite lanzada justo al salir de Play se cruzaba con la recarga/limpieza que el editor term… |
| `RunOnLaunch.cs` | 35 | RunOnLaunch | Solo correr si estamos en batchmode y pasamos un argumento especial |
| `ChecksBugs065.R13_T17.cs` | 35 | ChecksBugs065 | Ronda 13, T17: lo que agrega la Ronda 13 al nivel NO agrega choque: ningun renderer Detalle_R13 ni R13_* tiene collider. |
| `ChecksBugs065.R18a.cs` | 35 | ChecksBugs065 | Ronda 18: el arranque queda limpio de arboles, el muro sur no existe y detras hay un bosque poblado; el valle trae decor… |
| `CronometroDeCoherencia.cs` | 35 | CronometroDeCoherencia | Cuanto tarda cada comprobacion de coherencia, de la mas lenta a la mas rapida, en Logs/coherencia_tiempos.tsv. unity_col… |
| `VfxEntradaBatch.cs` | 34 | VfxEntradaBatch | VFXFinal · Integrador G5 · contrato v2-SP |
| `VfxSilencio.cs` | 34 | VfxSilencio | VFXFinal · Integrador G4 · las corridas en batchmode no suenan |
| `ChecksBugs065.R19w.cs` | 34 | ChecksBugs065 | R19, pasada 2 (integracion sin atajos de los checks): recorre los 6 objetivos de la Operacion con OperacionPrueba.Recorr… |
| `ChecksCoherencia.Destruccion.cs` | 33 | ChecksCoherencia | El vigilante de destruccion de una escena con pasada propia (tutorial, N1, blockouts) no puede seguir vivo en la siguien… |
| `CursadaVitrinaMenu.cs` | 32 | CursadaVitrinaMenu | VFXFinal · cursada dentro del juego (G-D) · apagado de los efectos en el escenario para una sesión del Editor |
| `VfxCriterio.cs` | 32 | VfxCriterio | VFXFinal · WP-18 · contrato v2-SP |
| `ChecksCoherencia.Escenas.cs` | 32 | ChecksCoherencia | Una escena binaria danada (git convirtiendo fines de linea) se "abre" vacia y sin excepcion: hay que mirar que traiga ob… |
| `HeadlessTestRunner.FaseH2.cs` | 32 | HeadlessTestRunner | H2 (2026-12-15, "picos de ms con muchos cohetes"): checks permanentes de las salvaguardas que suavizan una rafaga de der… |
| `IGraphBuildContext.cs` | 31 | IGraphBuildContext | VFXFinal · WP-19 · contrato v1 |
| `ChecksBugs065.R13_T11.cs` | 31 | ChecksBugs065 | Ronda 13, T11: una vez limpio en ORIGEN, las redes de seguridad en juego no apagan nada. |
| `ChecksCoherencia.Rendimiento.cs` | 31 | ChecksCoherencia | Auditoria de rendimiento y audio: el limitador no deja pasar nada sobre el techo y no toca lo que esta por debajo. |
| `VfxProperty.cs` | 27 | VfxProperty | VFXFinal · WP-16 · contrato v1 |
| `HeliFix.cs` | 24 | HeliFix | — |
| `TexturasDeAyudas.cs` | 24 | TexturasDeAyudas | Los frames de las ayudas contextuales (Resources/Ayudas/<id>/frame_NN.png) se leen como Texture2D y se convierten en Spr… |
| `VfxBuscar.cs` | 23 | VfxBuscar | VFXFinal · WP-18 · contrato v2-SP |
| `VfxEvent.cs` | 22 | VfxEvent | VFXFinal · WP-16 · contrato v1 |
| `HeadlessTestRunner.MenuAjustes.cs` | 22 | HeadlessTestRunner | PM2: el menu principal usa EXACTAMENTE el mismo panel de Configuraciones que la pausa (SettingsPanel + ControlsPanel + R… |
| `Ec04_MuerteSoldadoGraphs.cs` | 21 | Ec04_MuerteSoldadoGraphs | VFXFinal · A2 · contrato v1 |
| `IEffectAssetBuilder.cs` | 21 | IEffectAssetBuilder | VFXFinal · WP-19 · contrato v1 |
| `Ex02_PropagacionFuegoGraphs.cs` | 20 | Ex02_PropagacionFuegoGraphs | VFXFinal · A3 · contrato v1 |
| `Ec03_DestruccionEtapasGraphs.cs` | 19 | Ec03_DestruccionEtapasGraphs | VFXFinal · A4 · contrato v1 |
| `IEffectGraphBuilder.cs` | 19 | IEffectGraphBuilder | VFXFinal · WP-19 · contrato v1 |
| `ChecksCoherencia.Guarda.cs` | 19 | ChecksCoherencia | — |
| `SeedTuningDto.cs` | 18 | SeedTuningDto | VFXFinal · WP-10 · contrato v2-SP |
| `SeedGameDto.cs` | 17 | SeedGameDto | VFXFinal · WP-10 · contrato v2-SP |
| `VfxResultadoEntrada.cs` | 17 | VfxResultadoEntrada | VFXFinal · WP-18 · contrato v2-SP |
| `VfxTramo.cs` | 16 | VfxTramo | VFXFinal · WP-18 · contrato v2-SP |

## Efectos — 54 scripts, 9,217 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CintaDeSuelo.cs` | 626 | CintaDeSuelo, Cuerpo, EfectoDeCinta | Cintas de huella que siguen a los vehiculos (7.B). Todo Vehicle de Vehicle.Todos entra solo; Registrar sirve para lo que… |
| `InfluenciaDeCampo.cs` | 395 | TipoDeInfluencia, InfluenciaDeCampo, Zona | Zonas que cambian la jugabilidad (D6): aca se guardan, se consultan y se aplica el dano del fuego. La IA (AiBrain), los … |
| `CB08_Charcos.cs` | 346 | CB08_Charcos, Pedido, Sitio | CB-08: charcos reactivos (P2.14). Los sitios los pone el vestido de contexto (P2.4) con AgregarSitio. Ondas por parametr… |
| `CB26_Reflectores.cs` | 280 | CB2630Ojo, CB2630Lamparas, CB26_Reflectores | Comun a CB-26..CB-30: desde donde se mira (la camara principal; las comprobaciones sin camara fijan 'Prueba'). |
| `CB13_DanoDeVehiculo.cs` | 266 | CB13_DanoDeVehiculo, Estado, EmisorDeVehiculo | CB-13: dano progresivo (P2.8). <=75 % de vida: placas colgando; <=50 %: arcos electricos y luz que parpadea; <=25 %: lla… |
| `CB19_Supresion.cs` | 254 | CB19_Supresion, Medidor | CB-19: balas que pasan o pegan a menos de 1,5 m de una unidad cubierta: polvo y astillas en el borde del cubierto, medid… |
| `CB29_FrenteLejano.cs` | 254 | CB29_FrenteLejano, CB29Elemento | CB-29: la guerra en el horizonte: resplandor de incendios, columnas de humo, rafagas antiaereas y fogonazos con su truen… |
| `CB30_Tormenta.cs` | 252 | CB30_Tormenta, CB30Rayo | CB-30: tormenta del bosque y del valle: relampagos que alumbran la escena (zona de luz de 0,4 s que revela), trueno tard… |
| `CB31_Vapor.cs` | 246 | CB31_Vapor, Fuente | CB-31: fugas de vapor y gas, tuberias que revientan al impactarlas, antorcha de chimenea, cables con chispas y lamparas … |
| `CB28_Viento.cs` | 244 | CB28_Viento, CB28Impulso | CB-28: viento compartido (escribe Contexto.Viento, que leen humo, hojas y lluvia) y lo que arrastra segun el bioma: hoja… |
| `CB06_Casquillos.cs` | 239 | CB06_Casquillos, Casquillo, Puesto | CB-06: casquillos con balistica simple y rebote; montones bajo las ametralladoras (de mano y coaxiales). |
| `ContextoDeNivel.cs` | 226 | BiomaDeCampo, ContextoDeNivel, Franja | Donde estamos: bioma, superficie y viento compartido. Primero mandan las coordenadas conocidas del nivel (el asfalto de … |
| `CB32_LucesTacticas.cs` | 217 | CB32_LucesTacticas, Clase, Haz | CB-32: linternas de patrulla (se ve hacia donde mira el enemigo), laser de francotirador (avisa) y faros de los vehiculo… |
| `CB24_Mortero.cs` | 216 | CB24_Anillo, CB24_Mortero, Caida | Circulo apoyado en el suelo (aviso del mortero, marca del tirador de CB-17). |
| `CB27_Insectos.cs` | 209 | CB27_Insectos, CB27Grupo | CB-27: polillas alrededor de las lamparas y luciernagas en el bosque tranquilo. Las luciernagas se apagan con disparos, … |
| `CB36_LenteSucia.cs` | 209 | TipoDeMancha, CB36_LenteSucia, Mancha | CB-36: gotas, barro y polvo sobre la pantalla (explosion cercana, barro al manejar, lluvia del bosque). Se limpian solas… |
| `FabricaDeParticulas.cs` | 205 | FormaDeEmision, RecetaDeParticulas, FabricaDeParticulas | Descripcion de un ParticleSystem armado por codigo (D4: sin compute ni assets). |
| `CB34_Bandera.cs` | 203 | CB34_Bandera, Bandera | CB-34: mastil con tela ondeante, anillo del dueno en el radio de captura, arco de progreso y columna de luz visible de l… |
| `CB33_Marcadores.cs` | 200 | TipoDeOrden, CB33_Marcadores, Marca | CB-33: anillo y flechas que convergen en el punto ordenado y linea de ruta, con el color de la orden (cian = aliado, roj… |
| `RodaduraComun.cs` | 198 | VehiculoSeguido, RastreoDeVehiculos, EmisorCompartido | Ayudas compartidas por CB-03/04/05/06/09/10/11/12: seguimiento de vehiculos, emisor compartido y vidas por Tick (R4). |
| `CB16_LavadoDeRotor.cs` | 196 | CB16_LavadoDeRotor, Anillo | CB-16: lavado de rotor (P2.15). Helicoptero a menos de 15 m del suelo: anillo de polvo, hojas o gotas segun la superfici… |
| `CB07_Aceite.cs` | 189 | CB07_Aceite, Charco, Goteo | CB-07: aceite y combustible (P2.14). Bajo 50 % de vida el vehiculo gotea; al destruirse deja un charco inflamable que se… |
| `CB35_Refuerzos.cs` | 180 | TipoDeRefuerzo, CB35_Refuerzos, Envio | CB-35: humo de senal del color del bando y, para torretas y vehiculos, caja en paracaidas que levanta polvo al tocar sue… |
| `CB25_Bengala.cs` | 179 | CB25_Bengala, Bengala | CB-25: bengala que sube, abre el paracaidas y baja lenta alumbrando con sombras largas; deja estela y chispas. Bajo ella… |
| `CB23_Lanzallamas.cs` | 173 | CB23_Lanzallamas, Parche | CB-23: chorro de llama con gravedad y parches de fuego de 8 s donde cae (zona de Fuego, enciende CB-07). Los barriles de… |
| `CB20_Astillado.cs` | 171 | CB20_Astillado, Material, Fuga | CB-20: astillas pasantes en madera, chorro de arena persistente en sacos, esquirlas en hormigon y agujero incandescente … |
| `VestidoDeContexto.cs` | 169 | TipoDeSitio, SitioDeContexto, VestidoDeContexto | P2.4: donde van el barro, los charcos y la niebla baja, por reglas de bioma y con semilla (misma semilla = mismos lugare… |
| `CB17_EstelaDeCohete.cs` | 168 | CB17_EstelaDeCohete, Vuelo, Marca | CB-17: cono de rebufo, estela en espiral y brillo del motor. El rebufo delata al tirador 3 s: zona de luz (+40 % de dete… |
| `CB05_Pisadas.cs` | 158 | CB05_Pisadas, Caminante, Huella | CB-05: pisadas alternadas sobre barro, tierra, arena, sangre (CB-09) o tras pisar agua. Influencia: las pisadas enemigas… |
| `DirectorDeEfectos.cs` | 155 | DirectorDeEfectos | Uno por escena de juego (ni menu, ni carga, ni con -vfxoff). Se arma solo al cargar la escena; los pedidos de otros sist… |
| `CB03_BarroDeRodadura.cs` | 145 | CB03_BarroDeRodadura | CB-03: terrones, polvo y salpicaduras segun superficie y velocidad, en las dos bandas traseras de cada vehiculo. Influen… |
| `CB15_CarcasaAlRojo.cs` | 142 | CB15_CarcasaAlRojo, Carcasa | CB-15: carcasa al rojo (P2.8). Brillo que se apaga en 60 s, brasas y una columna fina de humo que se ve de lejos y tapa … |
| `CB09_RastroDeSangre.cs` | 134 | CB09_RastroDeSangre, Herido, Gota | CB-09: gotas de una unidad con menos del 30 % de vida que se mueve; cuanto peor, mas grandes y seguidas. Influencia: per… |
| `CB12_ChispasDeRoce.cs` | 133 | CB12_ChispasDeRoce | CB-12: chispas cuando un vehiculo raspa una pared u obstaculo, o gira con orugas sobre piso duro. Influencia: el roce ha… |
| `CB18_Rebotes.cs` | 133 | CB18_GanchoDeImpacto, CB18_Rebotes, Trazo | Suscripcion al gancho de impactos de Projectile (la usan CB-18, CB-19 y CB-20); se suelta al apagar. |
| `SelloDeSuelo.cs` | 117 | SelloDeSuelo, Sello | Pool de quads apoyados en el suelo (pisadas, gotas, manchas). Un material compartido; color y desvanecido por MaterialPr… |
| `CB22_HumoTactico.cs` | 116 | CB22_HumoTactico, Nube | CB-22: volumen de humo que crece, deriva con el viento (y el lavado de rotor), se disipa y mientras tanto bloquea la vis… |
| `PoolDeCampo.cs` | 115 | PoolDeCampo | Pool de tope fijo para todo SP.Efectos. Al llenarse recicla el mas viejo: el tope es real. Despues de llenarse Pedir/Dev… |
| `CB14_MunicionEnCadena.cs` | 111 | CB14_MunicionEnCadena, Cadena | CB-14: municion en cadena (P2.8). Tras destruirse un vehiculo, 6 s de estallidos secundarios y trazadoras sueltas, con z… |
| `CB21_Metralla.cs` | 104 | CB21_Metralla | CB-21: al estallar una granada de fragmentacion, trazos radiales que llegan hasta el radio real de dano (o hasta la pare… |
| `PresupuestoDeEfectos.cs` | 103 | CalidadDeCampo, TopeDeEfecto, PresupuestoDeEfectos | Lo que declara cada efecto (regla R6), a calidad alta. Escalado() lo ajusta a la calidad actual. |
| `SonidoDeCampo.cs` | 101 | VocesDeCampo, SonidoDeCampo | Tope de voces de los efectos CB (7.I: como mucho 6 de las 24 del pool). Datos planos y la hora por parametro (R4), para … |
| `CB11_OndaDeCanon.cs` | 95 | CB11_OndaDeCanon | CB-11: al disparar un canon, anillo de polvo en el suelo, humo que queda en la boca y fogonazo de chispas. Influencia: a… |
| `TexturasDeRastro.cs` | 90 | TexturasDeRastro | Texturas de sellos generadas por codigo (R8), blancas con forma en el alfa; el color lo pone el sello. |
| `CB04_VegetacionAplastada.cs` | 88 | CB04_VegetacionAplastada | CB-04: al pasar un vehiculo por pasto o maleza quedan briznas aplastadas y sale una rafaga de hojas. Sin influencia. |
| `CB10_EscapeDiesel.cs` | 88 | CB10_EscapeDiesel, Regimen | CB-10: ralenti con bocanadas chicas, humo negro al arrancar o acelerar y estela gris al andar. Dos escapes en los de oru… |
| `EfectoDeCampo.cs` | 87 | EfectoDeCampo | Base de los 36 efectos (CB-01..CB-36). Clase comun, no MonoBehaviour: el director la enciende, le reparte Tick(dt) (R4: … |
| `CatalogoDeCampo.cs` | 86 | GrupoDeCampo, FichaDeEfecto, CatalogoDeCampo | El orden es el bit de cada grupo en la mascara del panel (campoOffMask): no reordenar. |
| `PaletaDeCampo.cs` | 84 | PaletaDeCampo | Biblia de contexto (D2): guerra nocturna. Rojo = enemigo/alarma, ambar = objetivo, cian = aliado. |
| `AjustesDeCampo.cs` | 75 | AjustesDeCampo | Que efectos estan encendidos: bloque "CAMPO DE BATALLA" del panel (un bit por grupo apagado y una intensidad, D7), "-cam… |
| `PuntoDeVapor.cs` | 18 | TipoDeVapor, PuntoDeVapor | Sitio de CB-31 en la escena (lo pone el vestidor o un director). Se anota solo; CB-31 decide que dibujar. Direccion del … |
| `CB01_HuellasDeOruga.cs` | 12 | CB01_HuellasDeOruga | CB-01: cintas de huella de los vehiculos de orugas (7.B). El mecanismo esta en CintaDeSuelo.cs. |
| `CB02_Rodadas.cs` | 11 | CB02_Rodadas | CB-02: rodadas finas y derrapes de los vehiculos de ruedas. El mecanismo esta en CintaDeSuelo.cs. |
| `SuperficieDeCampo.cs` | 6 | SuperficieDeCampo | Sobre que se apoya algo: decide color y tipo de huella, polvo o salpicadura. |

## Enemigos — 12 scripts, 3,201 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `KitDeEnemigo.cs` | 414 | KitDeEnemigo, EnemigoDeCampo | Ayudas comunes de los enemigos nuevos (plan de coherencia 7.E), sacadas del patron de PerroEnemigo: un Soldier enemigo a… |
| `EnemigoMula.cs` | 406 | EnemigoMula, Fase | MULA: robot terrestre de orugas (plan 7.E, P3.4). Chasis bajo, dos orugas de eslabones, torreta doble, mastil de sensore… |
| `EnemigoMortero.cs` | 397 | EnemigoMortero, Fase, Granada | MORTERO "YUNQUE": emplazamiento de fuego indirecto (plan 7.E, P3.3). Tubo con bipode y placa base, caja de granadas y un… |
| `EnemigoFogonero.cs` | 392 | EnemigoFogonero, Fase | FOGONERO: lanzallamas pesado (plan 7.E). REPOSO/AVANCE  camina pesado hasta tener el blanco a 8 m. AVISO          levant… |
| `EnemigoOficial.cs` | 316 | EnemigoOficial, Estado | OFICIAL INHIBIDOR: mando y guerra electronica (plan 7.E). Gorra y capote, mochila de radio con antena larga y plato, pis… |
| `EnemigoDron.cs` | 303 | EnemigoDron, Fase | DRON "AVISPA": kamikaze volador (plan 7.E). Vuela sin NavMesh (direccion + rayos), mueve su transform. PATRULLA  sube a … |
| `EnemigoZapador.cs` | 303 | EnemigoZapador, Estado, Carga | ZAPADOR: minas y cargas (plan 7.E). Traje antiexplosivos con cuello alto y visor, mochila de cargas y pala. Planta minas… |
| `MallaProcedural.cs` | 191 | MallaProcedural, Armado | Mallas low-poly de caras planas armadas por codigo, en metros y centradas en el origen. Compartidas: el mismo pedido dev… |
| `MinaDeZapador.cs` | 184 | MinaDeZapador, Explosiones | Mina del ZAPADOR. Armada parpadea despacio; si la pisa alguien del jugador (o un vehiculo suyo) acelera pitidos y luz y … |
| `AnimacionProcedural.cs` | 121 | Oscilador, Resorte, PataDeDosHuesos | Fase de un movimiento repetido: avanza con dt (o con la distancia recorrida), nunca con Time.time. |
| `InterferenciaDeSenal.cs` | 103 | InterferenciaDeSenal | Interferencia del Oficial Inhibidor sobre lo que ve el jugador: estatica en el minimapa y, en la vista tactica, en toda … |
| `CuerpoBipedo.cs` | 71 | CuerpoBipedo | Esqueleto comun del ZAPADOR y el OFICIAL: cadera, torso, cabeza, dos piernas de dos huesos y dos brazos. Cada enemigo cu… |

## Estandarte — 12 scripts, 2,643 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `BanderaDirector.cs` | 659 | BanderaDirector | CAPTURA LA BANDERA en escena. Hereda de Dominio para usar tal cual su tienda, economia, ordenes, entregas y retiro de ca… |
| `ChecksCoherencia.Bandera.cs` | 413 | ChecksCoherencia | COH-CTF-*: captura la bandera. Reglas puras, roles, partidas simuladas, director con unidades reales, escenas y menu. |
| `ChecksCoherencia.BanderaEnPlay.cs` | 300 | ChecksCoherencia | COH-CTF-04: las partidas de bandera se juegan de verdad. Partidas ENTERAS del juego real en Play, sin graficos, con la I… |
| `PartidaDeBandera.cs` | 263 | ReglasDeBandera, EstadoDeEstandarte, FaseDeBandera | CAPTURA LA BANDERA clasica: reglas puras (sin escena ni Time). Cada bando tiene un estandarte que el rival roba, transpo… |
| `PartidaDeBanderaAutomatica.cs` | 245 | PartidaDeBanderaAutomatica | Juega CAPTURA LA BANDERA entera en modo Play, con la IA en los dos bandos, y deja fotos: XVFB=1 Tools/Linux/unity_cola.s… |
| `Plano_Estandarte.cs` | 245 | Plano_Estandarte | Planos de CAPTURA LA BANDERA: PASO DEL RIO (tres puentes) y LA CANTERA (macizos y pasillos). Todo se coloca de a pares g… |
| `HudDeBandera.cs` | 141 | HudDeBandera | Marcador del modo arriba al centro (reemplaza la barra de puestos de Dominio): capturas, rondas, reloj, donde esta cada … |
| `RolesDeBandera.cs` | 110 | RolDeBandera, UnidadDeRol, OrdenDeRol | IA con roles: reparte la tropa de un bando segun el estado de las dos banderas. Puro y determinista. |
| `PanelDeBandera.cs` | 93 | PanelDeBandera | Panel del menu: mapa, capturas, rondas, minutos y dificultad (la de Dominio). Se arma por codigo. |
| `EstandarteVisual.cs` | 78 | EstandarteVisual | La bandera que se ve: pedestal en la base, asta y pano (en la espalda del portador cuando va llevada), luz del color del… |
| `CamaraDeBandera.cs` | 64 | CamaraDeBandera | "-bot bandera" fuera de batch (video): con el control del jugador apagado nadie mueve la camara. Esta sigue al que lleva… |
| `AjustesDeBandera.cs` | 32 | AjustesDeBandera | Lo que se elige en el menu antes de entrar, y los nombres de escena del modo. |

## Galerias — 9 scripts, 1,832 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `VisorDeGaleria.cs` | 367 | VisorDeGaleria | Unico componente de la escena SC_Galeria: camara que orbita, textos en pantalla y manejo. El catalogo lo elige el menu. |
| `ExhibidoresMil.cs` | 338 | ExhibidorDeEfectos, ExhibidorDeGeometria, ExhibidorDePiezas | Los dos textos se arman una vez por ficha: el efecto se repite solo y cada vez pedia memoria. |
| `ChecksCoherencia.Galerias.cs` | 248 | ChecksCoherencia | 20 elementos de 5 familias repartidas, probando todas las acciones. Costo: p95 de un Paso <= 16 ms. |
| `RecorridoDeGalerias.cs` | 238 | RecorridoDeGalerias | TOT-GAL en Play: menu -> MODOS -> GALERIAS -> cada galeria con teclado (20 elementos de 5 familias) -> ESC -> GALERIAS -… |
| `ExhibidoresVida.cs` | 202 | ExhibidorDePlaga, ExhibidorDeAnimales | La Plaga: el cuerpo real de cada ficha, con sus animaciones; se lo puede hacer reaccionar. |
| `PantallaDeGalerias.cs` | 182 | PantallaDeGalerias, RegresoAGalerias | Pantalla GALERIAS sobre el menu principal: una tarjeta por catalogo con su conteo leido del catalogo. |
| `Exhibidor.cs` | 127 | Entrada, Exhibidor, ListaDeGalerias | Una entrada de catalogo tal como la ve la galeria. |
| `ExhibidorDeCiviles.cs` | 101 | ExhibidorDeCiviles | Civiles: el cuerpo y la conducta reales (CivilVida): rutina, paso, carrera y como reacciona cada uno a un tiro. |
| `ConstructorDeGalerias.cs` | 29 | ConstructorDeGalerias | Genera SC_Galeria (un solo objeto) y la anota en Build Settings. Tools/Linux/unity_cola.sh galescena -nographics -quit -… |

## Historia — 16 scripts, 3,099 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `GuionDeCampana.cs` | 489 | Quien, Fondo, Momento | Campana militar "La Linea de Aldana": guion original. Datos puros (sin Unity) para poder comprobarlos. |
| `ChecksCoherencia.Historia.cs` | 483 | ChecksCoherencia | Comprobaciones de la historia de la campana militar (COH-HIST-*). Las preferencias que tocan se restauran. |
| `RecorridoDeHistoria.cs` | 446 | RecorridoDeHistoria | Solo con "-historiaauto <carpeta>": juega la campana entera en Play, capitulo por capitulo, y anota lo que pasa. Las mis… |
| `EscenaDeHistoria.cs` | 262 | EscenaDeHistoria | Escena de dialogo a pantalla completa: fondo animado, barras de cine, retrato que habla y parpadea, texto a maquina y sa… |
| `DirectorDeHistoria.cs` | 219 | DirectorDeHistoria | Une la historia con el juego sin tocar los niveles: escena "antes" al cargar una mision, "despues" al ganarla (sobre la … |
| `Retratos.cs` | 190 | Gesto, Retratos | Retratos dibujados por codigo (320x384 pintados, 160x192 finales). Cada personaje tiene silueta, pelo y accesorio propio… |
| `DiarioDeHistoria.cs` | 189 | DiarioDeHistoria | Diario de historia del menu: capitulos (con las escenas para volver a verlas y la pagina del diario) y personajes. |
| `Fondos.cs` | 185 | Fondos | Escenarios de las cinematicas, pintados por codigo en capas de siluetas (640x360). |
| `CapturasDeHistoria.cs` | 127 | CapturasDeHistoria | Fotos de las pantallas de historia sin build: dibuja cada lienzo con una camara sobre una textura de 1280x720. XVFB=1 To… |
| `Lienzo.cs` | 104 | Lienzo | Pintor minimo por codigo para retratos y fondos: formas planas sobre un arreglo de pixeles (coordenadas con y hacia arri… |
| `RadioDeCampo.cs` | 97 | RadioDeCampo | Radio en plena mision: tarjeta chica con retrato, nombre y subtitulo. No frena ni tapa el juego. |
| `RegistroDeCampana.cs` | 87 | FinalDeCampana, RegistroDeCampana | Guardado de la historia: capitulo en curso, avisos de radio ya dichos (para no repetirlos al retomar), y las dos cosas q… |
| `UiDeHistoria.cs` | 82 | UiDeHistoria | Piezas de interfaz comunes a las escenas, la radio y el diario. |
| `ProgresoDeHistoria.cs` | 69 | ProgresoDeHistoria | Que escenas ya se vieron (PlayerPrefs) y cuando la historia NO debe meterse (pruebas, grabaciones y pilotos automaticos)… |
| `SonidoDeRadio.cs` | 45 | SonidoDeRadio | Chasquido de radio y "voz" de teletipo sintetizados. Si existe Resources/Audio/Historia/<id>, se usa esa voz grabada. |
| `JugarCampana.cs` | 25 | JugarCampana | Recorre la campana entera en Play, jugada por pilotos (deja Docs/FASE_TOTAL/historia_campana.tsv): Tools/Linux/unity_col… |

## Horda — 7 scripts, 1,189 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `HordaDirector.cs` | 355 | HordaDirector | SUPERVIVENCIA POR OLAS con tu escuadra. Hereda de Dominio, como Captura la bandera: mismos soldados, camara, armas, orde… |
| `ChecksCoherencia.Horda.cs` | 274 | ChecksCoherencia | HOR-*: supervivencia por olas con los soldados y las clases de la campana. |
| `EnemigoInfectado.cs` | 189 | EnemigoInfectado | Un infectado es un soldado enemigo con otro cuerpo y otra cabeza, como el Fogonero o el Dron: las balas, las granadas, e… |
| `PartidaDeHorda.cs` | 138 | FaseDeHorda, PartidaDeHorda | Reglas de la supervivencia por olas, sin escena ni reloj de Unity: preparacion -> ola -> preparacion, hasta que no quede… |
| `EnemigoInfectado.Agarre.cs` | 128 | EnemigoInfectado | Los que agarran: el Anzuelo tira un cable de lejos y arrastra; el Zancudo salta encima. La presa no camina ni tira hasta… |
| `HordaActiva.cs` | 55 | HordaActiva | La supervivencia elegida en el menu: los mapas de la campana arrancan como olas en vez de como partida o mision. |
| `CatalogoDeInfectados.cs` | 50 | EspecieDeInfectado, FichaDeInfectado, CatalogoDeInfectados | Una fila por infectado. Sumar uno es sumar una fila (y su conducta en EnemigoInfectado solo si hace algo nuevo). |

## Interaction — 3 scripts, 163 lineas

> Contrato de lo interactuable.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `RolRequerido.cs` | 102 | RolRequerido | Bugs #083/#084: apretar [E] frente a algo que exige OTRO rol no hacia nada ("aprieto E y no pasa nada"). Este es el unic… |
| `IInteractable.cs` | 32 | IInteractable | Interfaz comun para "objetos con los que el jugador interactua" (cajas de suministro, puntos de cobertura manuales, rehe… |
| `IOrdenableAAliados.cs` | 29 | IOrdenableAAliados | Un interactuable que el jugador puede MANDAR a hacer a un aliado: apuntarle, tocar [Q] (o elegir INTERACTUAR en el radia… |

## Mil — 477 scripts, 78,244 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `Familia_TransportesOruga.cs` | 491 | Familia_TransportesOruga | Transporte blindado sobre orugas. E: casco(cuna|recto|pico|bote), cabina(baja|alta|abierta|joroba|plataforma|delantera|s… |
| `Familia_TanquesSuperpesados.cs` | 434 | Familia_TanquesSuperpesados | Superpesado multitorreta. E: esquema(frontales|proa_popa|escalonado|gemela|barbetas|linea|fortaleza|flancos|casamata), c… |
| `ConstructorGeo.cs` | 432 | IFamiliaGeo, TipoDeColision, ColisionGeo | Lo que usa una familia para armar un elemento. El mismo código corre para LOD 0, 1 y 2. |
| `VestidoDeNivel.cs` | 417 | VestidoDeNivel, Receta, VestidorDiferido | Viste los niveles reales con geometria y piezas de los catalogos Mil al cargarlos. Todo lo puesto es SOLO VISTA: sin col… |
| `Familia_TanquesPrincipales.cs` | 406 | Familia_TanquesPrincipales | Tanque de batalla. E: casco(cuna|recto|pico|escalonado), torreta, canon(liso|evacuador|freno|grueso|doble), ruedas(5|6|7… |
| `Familia_TanquesLigeros.cs` | 384 | Familia_TanquesLigeros | Tanque ligero. E: casco(cuna|recto|pico|bote), torreta(redonda|fundida|angular|hex|abierta|casamata|oscilante|baja), can… |
| `ConstructorDePieza.cs` | 339 | IFamiliaDePieza, ConstructorDePieza | Herramienta de modelado de las familias. Metros; +Z = frente, +Y = arriba, +X = derecha. La base se apoya sola en y=0 al… |
| `Familia_Botes.cs` | 336 | Familia_Botes | Botes, canoas y barcazas. E: tipo(inflable|canoa|balancines|desembarco|ponton|carguera|semirrigido|balsa), motor(fuera|d… |
| `FamiliaFx.cs` | 335 | AzarFx, MarcoFx, FamiliaFx | Azar propio y determinista (sin estado global ni basura). |
| `Familia_SubmarinosYMotosDeAgua.cs` | 332 | Familia_SubmarinosYMotosDeAgua | Motos de agua y minisubmarinos. E: tipo(moto|de_pie|burbuja|cigarro|torpedo|manta|gemelo), asientos, extra(ninguno|respa… |
| `MallasMil.cs` | 331 | MallasMil | Generadores de formas (datos puros). Todas centradas en el origen salvo que se diga otra cosa. |
| `NucleoMil.cs` | 330 | NucleoMil, Cinta_, Malla_ | Primitivas nuevas en pools propios: capas de particulas (con gravedad y arrastre), cintas, mallas que crecen y sellos. C… |
| `Familia_DronesAlaFija.cs` | 329 | Familia_DronesAlaFija | Dron de ala fija. E: planta(recta|flecha|delta|volante|tandem|caja|canard), cola(convencional|te|uve|doble_viga|deriva|p… |
| `Familia_Aerodeslizadores.cs` | 321 | Familia_Aerodeslizadores | Aerodeslizadores y aerodinos. E: casco(ovalado|rect|redondo|pantano|cuadri|disco|birrotor), ventiladores(1..4), disposic… |
| `Familia_CamionesCisternaYGrua.cs` | 317 | Familia_CamionesCisternaYGrua | Camiones de trabajo. E: equipo(cisterna|esferas|grua|auxilio|volcador|hormigonera|escalera|tolva|cesta), cabina(chata|mo… |
| `Familia_HelicopterosAtaque.cs` | 316 | Familia_HelicopterosAtaque | Helicoptero de ataque. E: cabina(tandem|facetada|lado), morro(sensor|aguja|radomo), alas(cortas|largas|dobles|ninguna), … |
| `Familia_CeldasYRehenes.cs` | 309 | Familia_CeldasYRehenes | Jaulas, celdas y sillas de rehen. E: tipo(jaula|redonda|muro|colgante|silla|contenedor|cepo|poste|pozo), techo(plano|pun… |
| `ChecksCoherencia.MilVfx.cs` | 307 | ChecksCoherencia | MIL-VFX-*: -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh MIL-VFX |
| `Familia_Transformadores.cs` | 304 | Familia_Transformadores | Transformadores y alta tension. E: tipo(tanque|poste|gabinete|seco|redondo|portico|caja|condensadores|gemelos), aislador… |
| `Familia_VehiculosAbandonados.cs` | 299 | Familia_VehiculosAbandonados | Restos de vehiculos rompibles. E: carroceria(sedan|hatch|pickup|furgon|camion|bus|tractor|rural), postura(normal|volcado… |
| `Familia_HelicopterosLigeros.cs` | 298 | Familia_HelicopterosLigeros | Helicoptero ligero. E: cabina(burbuja|gota|utilitaria|abierta), cola(viga|celosia|carenada), antipar(rotor|entubado|sopl… |
| `ChecksCoherencia.MilJuego.cs` | 296 | ChecksCoherencia | TOT-MILJ: los catalogos Mil dentro del juego (-coh TOT-MILJ). |
| `Familia_Semiorugas.cs` | 295 | Familia_Semiorugas | Semiorugas: ruedas delante, orugas atras. E: capot(largo|corto|cuna|chato), cabina(abierta|cerrada|lona|blindada), trase… |
| `Familia_TractoresYMaquinas.cs` | 293 | Familia_TractoresYMaquinas | Maquinas de trabajo. E: maquina(tractor|cargadora|autoelevador|retro|cosechadora|aplanadora|niveladora|minicargadora|pul… |
| `Familia_Lanchas.cs` | 290 | Familia_Lanchas | Lanchas y patrulleras. E: casco(v|catamaran|trimaran|hidroala|carreras), cabina(consola|puente|doble|sigilo|burbuja|baja… |
| `Familia_EdificioDerrumbado.cs` | 289 | Familia_EdificioDerrumbado | Esqueletos de edificios. E: tipo (esqueleto|torre|fachada|esquina|panqueque|cizalla|galpon|nucleo|casa|puente), pisos, v… |
| `Familia_PuenteVigas.cs` | 289 | Familia_PuenteVigas | Puentes de vigas y reticulados (a lo largo de X). E: tipo (viga|cajon|pratt|joroba|bajo|bailey|caballete|cubierto|atiran… |
| `Familia_PuentesYRampas.cs` | 288 | Familia_PuentesYRampas | Puentes y rampas moviles (estructura). E: tipo(levadizo|basculante|rampa|muelle|pontones|elevador|giratorio|pasarela|col… |
| `Familia_DronesMultirrotor.cs` | 287 | Familia_DronesMultirrotor | Dron multirrotor. E: rotores(3|4|6|8), disposicion(equis|cruz|hache|coaxial), cuerpo(placas|capsula|caja|disco|carguero)… |
| `Familia_CamionesCarga.cs` | 285 | Familia_CamionesCarga | Camiones de carga. E: cabina(chata|morro|redonda|blindada|doble), caja(lona|abierta|contenedor|plataforma|estacas|furgon… |
| `Familia_TroncoCaido.cs` | 280 | Familia_TroncoCaido | Troncos caídos y tocones. E: tipo (tocon|astillado|tronco|hueco|pila|arrancado|hacha|hongos|lenera|apoyado|partido) |
| `Familia_Cactus.cs` | 276 | Familia_Cactus | Cactus y suculentas. E: tipo (saguaro|columna|candelabro|barril|barriles|nopal|organo|agave|quiote|cholla|yuca) |
| `Familia_BlindadosRuedas.cs` | 276 | Familia_BlindadosRuedas | Blindados de casco cerrado. E: casco(cuna|mrap|anfibio|furgon|explorador), ejes(2|3|4), torre(ninguna|baja|grande|remota… |
| `Familia_NidosInfectados.cs` | 276 | Familia_NidosInfectados | Nidos del modo zombis. E: tipo(racimo|capullo|colmena|vaina|tentaculos|membrana|costillar|fauces|patas), huevos, brazos,… |
| `Familia_Barricadas.cs` | 275 | Familia_Barricadas | Barricadas rompibles. E: forma(tablones|muebles|sacos|alambre|erizos|neumaticos|chapa|caballetes|estacas), modulos, rema… |
| `Familia_VitrinasYMamparas.cs` | 275 | Familia_VitrinasYMamparas | Vidrios rompibles. E: tipo(pedestal|mostrador|oficina|biombo|ventanal|tubo|rodante|armario|taquilla), paneles, contenido… |
| `Familia_GruaPortuaria.cs` | 274 | Familia_GruaPortuaria | Grúas de puerto. E: tipo (portico|pluma|torre|derrick|pescante|titan|rtg|movil|flotante|doble), contrapeso, carga (nada|… |
| `Familia_CarrosYRemolques.cs` | 274 | Familia_CarrosYRemolques | Remolques, carros, curenas y trineos. E: modelo(carreta|militar|cisterna|casa|portabote|cocina|curena|tachanka|trineo|re… |
| `Familia_MaquinariaOruga.cs` | 272 | Familia_MaquinariaOruga | Maquinaria de obra sobre orugas. E: tipo(topadora|excavadora|cargadora|grua|perforadora|barreminas|tiendetubos), cabina(… |
| `Familia_Generadores.cs` | 270 | Familia_Generadores | Generadores. E: motor(jaula|carenado|contenedor|volante|turbina), base(patin|ruedas|remolque|patas), tanque(arriba|later… |
| `Familia_CompresorBomba.cs` | 268 | Familia_CompresorBomba | Bombas, compresores y calderas. E: tipo (centrifuga|pistones|cald_vert|cald_horiz|multietapa|gabinete|vertical|doble|int… |
| `Familia_BombasYCompresores.cs` | 268 | Familia_BombasYCompresores | Bombas y compresores. E: tipo(centrifuga|tanque_h|tanque_v|manual|balancin|motobomba|pozo|remolque|bateria), base(patin|… |
| `Familia_Buggies.cs` | 264 | Familia_Buggies | Arenero tubular. E: jaula(arco|cerrada|fastback|baja|torre), morro(punta|recto|cuna|defensa), motor(expuesto|tapado|turb… |
| `Familia_HelicopterosTransporte.cs` | 262 | Familia_HelicopterosTransporte | Helicoptero de transporte. E: rotores(tandem|unico|coaxial|convertiplano), fuselaje(vagon|lancha|grua|panzudo), rampa(0|… |
| `Familia_TanquetasYDronesTierra.cs` | 262 | Familia_TanquetasYDronesTierra | Tanquetas y robots sobre orugas. E: cuerpo(cuna|caja|capsula|rombo), rodaje(alta|plana|triangular|cuadruple), modulo(tor… |
| `Familia_PeajeControl.cs` | 261 | Familia_PeajeControl | Peajes y controles viales. E: tipo (cabina|plaza|boveda|portico|reten|mariposa|torre|oficina|pasarela|carpa), cabinas |
| `Familia_AvionesLigeros.cs` | 260 | Familia_AvionesLigeros | Avion de helice o autogiro. E: ala(alta|baja|biplano|parasol|canard|flex|rotor), motor(nariz|empuje|bimotor), cola(conve… |
| `Familia_Motos.cs` | 260 | Familia_Motos | Motos. E: tipo(cross|chopper|carenada|scooter|militar|turismo), sidecar(ninguno|torpedo|caja), equipaje(ninguno|alforjas… |
| `Familia_Ballestas.cs` | 258 | Familia_Ballestas | Ballestas. E: arco(recurvo|compuesto|doble|recto|invertido|vertical), culata(madera|esqueleto|pistola|chasis), tension(e… |
| `Familia_CarpasYRefugios.cs` | 258 | Familia_CarpasYRefugios | Carpas y refugios. E: forma(canadiense|hospital|tunel|chapa|tipi|yurta|domo|toldo|pabellon|troncos), vientos, cruz, chim… |
| `Familia_GruaTorre.cs` | 257 | Familia_GruaTorre | Grúas de obra. E: tipo (martillo|plana|abatible|automontante|camion|oruga|derrick|portuaria|columna|trepadora) |
| `Familia_TorreAltaTension.cs` | 257 | Familia_TorreAltaTension | Torres reticuladas y antenas. E: tipo (celosia|delta|portico|mono|riostra|antena|celular|anclaje|ye|subestacion), brazos… |
| `Familia_TorniquetesYEscotillas.cs` | 256 | Familia_TorniquetesYEscotillas | Torniquetes, escotillas y tapas. E: tipo(tripode|molinete|aletas|redonda|sotano|alcantarilla|estanca|rejilla|torreon). |
| `Familia_PasarelaPeatonal.cs` | 255 | Familia_PasarelaPeatonal | Pasarela peatonal. E: tablero (losa|celosia|arco|cajon), acceso (extremos|lado|opuestos|rampa|uno|torres|dobles|centro),… |
| `Familia_PuenteGrua.cs` | 255 | Familia_PuenteGrua | Pórticos grúa y monorrieles. E: tipo (portico|semiportico|nave|monorriel|taller|contenedores|muelle|reticulado|voladizos… |
| `Familia_PuenteArco.cs` | 254 | Familia_PuenteArco | Puentes de arco (a lo largo de X). E: tipo (macizo|doble|tablero|cuerda|roto), n (vanos), arco (medio|rebajado|apuntado)… |
| `Familia_Molino.cs` | 253 | Familia_Molino | Molinos y bombas de agua. E: tipo (aerobomba|tanque|holandes|poste|torre|noria|manual|aerogenerador|balancin|ruina|gemel… |
| `Familia_PostesYCarteles.cs` | 253 | Familia_PostesYCarteles | Postes, carteles y faroles que caen. E: tipo(farol|doble|flechas|alto|valla|tendido|semaforo|peligro|altavoces), brazos,… |
| `Familia_Alambradas.cs` | 248 | Familia_Alambradas | Obstaculos. E: tipo(concertina|piramide|erizo|caballete|friso|postes|electrica|pinchos|estacas|cruceta), modulos(1..3), … |
| `Familia_Ascensores.cs` | 247 | Familia_Ascensores | Plataformas elevadoras. E: tipo(tijera|columnas|mastil|hidraulico|jaula|cremallera), planta(rect|redonda|larga|octogonal… |
| `Familia_TanquesDeGas.cs` | 246 | Familia_TanquesDeGas | Garrafas y tanques a presion. E: forma(garrafa|cilindros|bala|esfera|rack|carro|criogenico|remolque|torre), cantidad, pr… |
| `Program.cs` | 244 | Program | previsualizar [--familias a,b] [--png salida.png] [--detalle] [--contra-todo] [--activado | --roto] |
| `Familia_AntenasYRadios.cs` | 244 | Familia_AntenasYRadios | Radios, antenas y radares activables. E: tipo(mochila|mesa|mastil|parabolica|radar_barra|yagi|torre|maletin|radomo), y a… |
| `Familia_Senuelos.cs` | 244 | Familia_Senuelos | Senuelos. E: tipo(maniqui|sentado|silueta|tanque|camion|canon|cabeza|holograma|fantoche|espantajo), casco, fusil, mochil… |
| `Familia_CalzadaTramo.cs` | 243 | Familia_CalzadaTramo | Tramo de calzada (a lo largo de Z). E: tipo (recta|lomo|baches|curva|te|mediana|zanja|crater|parada|corte) |
| `Familia_CintaTransportadora.cs` | 243 | Familia_CintaTransportadora | Cintas y transporte de material. E: tipo (plana|inclinada|rodillos|curva|apiladora|galeria|cangilones|sinfin|tolva|escal… |
| `Familia_CabriaRedes.cs` | 242 | Familia_CabriaRedes | Pescadería. E: tipo (secadero|nasas|cajas_nasa|pescado|mesa|cabria|carretel|monton|ahumadero|cajones) |
| `Familia_MuroRoto.cs` | 241 | Familia_MuroRoto | Paredes en ruinas. E: tipo (recto|puerta|ventanas|esquina|arco|pilares|plantas|hastial|curvo|tocones) |
| `Familia_RiflesAntimaterial.cs` | 240 | Familia_RiflesAntimaterial | Fusiles antimaterial. E: config(convencional|bullpup|tubular), cargador(caja|lateral|monotiro|tambor|superior), freno(fl… |
| `Familia_FuselajeDerribado.cs` | 239 | Familia_FuselajeDerribado | Restos de aeronaves. E: tipo (nariz|central|cola|heli|heli_cola|ala|turbina|caza|dron|rotor) |
| `Familia_TorreDestilacion.cs` | 239 | Familia_TorreDestilacion | Columnas de proceso. E: tipo (simple|escalonada|gemela|encajonada|vacio|rehervidor|bateria|aeroenfriada|antorcha|helicoi… |
| `Familia_EstacionesDeReparacion.cs` | 239 | Familia_EstacionesDeReparacion | Estaciones de reparacion. E: mueble(banco|carro|cajonera|caballetes|fosa|yunque), fondo(nada|tablero|estanteria|monitor|… |
| `Familia_Marquesina.cs` | 238 | Familia_Marquesina | Aleros, pérgolas y marquesinas. Frente +Z. E: tipo (pergola|cine|toldo|parada|mariposa|tunel|glorieta|tensores|capota|ve… |
| `Familia_BarrerasVehiculares.cs` | 237 | Familia_BarrerasVehiculares | Barreras y controles de paso. E: tipo(brazo|doble|pilonas|cuna|corredizo|batiente|cadena|portico), caseta(0|1), luz(sema… |
| `Familia_EscaleraExterior.cs` | 235 | Familia_EscaleraExterior | Escaleras de incendio y exteriores. Frente +Z; el muro de apoyo (si hay) queda atrás. E: tipo (incendio|caracol|recta|el… |
| `Familia_Camionetas.cs` | 235 | Familia_Camionetas | Pickups y tecnicas. E: frente(capot|chato|antiguo), cabina(simple|extendida|doble|abierta), caja(abierta|lona|capota|pla… |
| `Familia_PuertasCorredizas.cs` | 235 | Familia_PuertasCorredizas | Puertas corredizas. E: hojas(simple|doble|telescopica|plegable), marco(portico|columnas|riel|tubo), panel(liso|vidrio|re… |
| `Familia_EscudosFijos.cs` | 234 | Familia_EscudosFijos | Escudos y mantas balisticas desplegables. E: cuerpo(plano|curvo|alas|manta|torre|proa|energia|pave|persiana|escalonado),… |
| `Familia_CanonesDeMano.cs` | 233 | Familia_CanonesDeMano | Morteros de mano y canones portatiles. E: canos(1|2|3|7), boca(campana|anillos|recta|fauces|freno), montura(culata|cureñ… |
| `Familia_RiflesTirador.cs` | 233 | Familia_RiflesTirador | Fusiles semiautomaticos de tirador. E: culata(fija|regulable|esqueleto|clasica|tubo), frente(riel|madera|perforado|octog… |
| `Familia_CupulaTorreon.cs` | 232 | Familia_CupulaTorreon | Remates urbanos: cúpulas, torres reloj, campanarios. E: tipo (cupula|reloj|campanario|torreon|cebolla|templete|espadana|… |
| `Familia_EscopetasTambor.cs` | 232 | Familia_EscopetasTambor | Escopetas de tambor o cargador. E: cargador(tambor|disco|doble|caja|curvo|gemelo|superior), culata(fija|esqueleto|bullpu… |
| `Familia_ArcoRuinoso.cs` | 231 | Familia_ArcoRuinoso | Arcos y portadas derruidas. E: tipo (muro|medio|portada|arcada|acueducto|ojival|puerta|puente|oculo|dovelas) |
| `Familia_RampaElevada.cs` | 231 | Familia_RampaElevada | Rampas y viaductos con pilas. E: tipo (recto|portico|rampa|doble|arco|curva|lomo|roto|te|espiral), pilas, borde (muro|ba… |
| `Familia_CarpaMilitar.cs` | 230 | Familia_CarpaMilitar | Carpas de campaña. E: tipo (canadiense|muros|tunel|piramidal|domo|toldo|hospital|mando|red|vivac), largo (módulos), extr… |
| `Familia_AlambrePuas.cs` | 229 | Familia_AlambrePuas | Alambradas y concertinas. E: tipo, largo y cantidad de cada montaje. |
| `Familia_TorreVigilancia.cs` | 229 | Familia_TorreVigilancia | Torre de vigilancia. E: soporte (patas|celosia|columna|poste|contenedor|tripode|torre|andamio|sacos|abierta), garita, te… |
| `Familia_FurgonesYBuses.cs` | 229 | Familia_FurgonesYBuses | Furgones, ambulancias y buses. E: carroceria(furgon|caja|microbus|bus|doble|articulado|caudales), morro(chato|capot|semi… |
| `Familia_PuertasBlindadas.cs` | 229 | Familia_PuertasBlindadas | Puertas blindadas. E: hoja(batiente|doble|guillotina|rodante|boveda), marco(hormigon|acero|bunker|arco), cierre(volante|… |
| `Familia_BoteAmarrado.cs` | 228 | Familia_BoteAmarrado | Botes, lanchas y barcazas amarrados. E: tipo (remos|pesquero|remolcador|barcaza|patrullera|velero|neumatico|sampan|trans… |
| `Familia_NaveIndustrial.cs` | 227 | Familia_NaveIndustrial | Galpones. E: tipo (dosaguas|shed|boveda|monitor|abierta|anexo|muelle|quonset), n (dientes o bóvedas), chimeneas |
| `Familia_CajonesFragiles.cs` | 227 | Familia_CajonesFragiles | Cajones y pallets rompibles. E: forma(cajon|pila|pallet_sacos|pallets|largo|abierto|jaula|carton|ropero), refuerzo(cruz|… |
| `Familia_Granero.cs` | 226 | Familia_Granero | Graneros y establos. E: tipo (gambrel|alero|quonset|establo|silo|redondo|troje|henil|monitor|horreo|ele) |
| `Familia_PanelesElectricos.cs` | 225 | Familia_PanelesElectricos | Tableros electricos. E: montaje(pared|postes|piso|doble|carro), tapa(simple|doble|abajo|reja|sin), contenido(fusibles|ll… |
| `Familia_LetrinaCobertizo.cs` | 224 | Familia_LetrinaCobertizo | Casillas rurales. E: tipo (letrina|herramientas|gallinero|garita|lenera|establo|doble|perrera|ducha|palomar) |
| `Familia_NidoAmetralladora.cs` | 224 | Familia_NidoAmetralladora | Puesto de ametralladora. E: muro (sacos|hormigon|gavion|troncos|neumaticos|piedra|tierra|tabla), arco, techo, arma |
| `Familia_FloresCantero.cs` | 223 | Familia_FloresCantero | Canteros con flores. E: cantero (piedra|redondo|escalonado|jardinera|neumaticos|macetas|torre|carretilla|ele|barril|espa… |
| `Familia_TrincheraTramo.cs` | 223 | Familia_TrincheraTramo | Tramo de trinchera (terraplenes sobre el piso). E: planta, rev (tablones|chapa|troncos|sacos), extra. |
| `Familia_ReliquiasYMaletines.cs` | 222 | Familia_ReliquiasYMaletines | Objetos a recuperar. E: objeto(maletin|capsula|idolo|caliz|tomo|orbe|craneo|corona|cofre|tubo), soporte(nada|atril|colum… |
| `Familia_SacosYParapetos.cs` | 222 | Familia_SacosYParapetos, Tramo | Parapetos desplegables. E: material(sacos|bloques|gaviones|placas|neumaticos|troncos|jersey), planta(recto|curvo|ele|u|a… |
| `GaleriaMilFx.cs` | 221 | GaleriaMilFx, EscenaGaleriaMilFx | Atlas y video de los efectos distintos, por bloques de 100 en orden de catalogo. XVFB=1 ... -executeMethod SP.EditorTool… |
| `Familia_FusilesModulares.cs` | 220 | Familia_FusilesModulares | Carabinas modulares. E: guardamano(corto|largo|esqueleto|redondo|libre), culata(colapsable|fija|precision|alambre), mira… |
| `Familia_LosaCaida.cs` | 219 | Familia_LosaCaida | Losas y techos colapsados. E: tipo (apoyada|en_v|carpa|pilotes|escalera|techo_tejas|apiladas|colgante|partida|chapas|hue… |
| `Familia_DepositosDeMunicion.cs` | 219 | Familia_DepositosDeMunicion | Pilas de municion que estallan. E: tipo(piramide|cajones|cohetes|tambores|parapeto|estiba|lona|refugio|carretilla), fila… |
| `FxModelo.cs` | 218 | TipoDePaso, PasoFx, FichaFx | Modelo de los efectos "mil": datos puros, sin UnityEngine, sin escena y sin azar global. |
| `Familia_PortalEntrada.cs` | 217 | Familia_PortalEntrada | Portal de entrada con escalones. El frente es +Z, el paño de fachada queda en z=0. E: remate (fronton|losa|arco|portico|… |
| `Familia_Lanzamisiles.cs` | 217 | Familia_Lanzamisiles | Lanzamisiles guiados. E: tubo(redondo|cajon|doble|cuadruple|riel), guia(lateral|superior|pantalla|plato|visor), frente(c… |
| `Familia_Terminales.cs` | 217 | Familia_Terminales | Terminales de pie. E: base(columna|pedestal|gabinete|tripode|atril), pantalla(plana|doble|crt|triple|holograma|columna_a… |
| `Familia_PastoAlto.cs` | 216 | Familia_PastoAlto | Matas de pasto y juncos. E: tipo (mata|cortadera|espadana|hilera|pradera|viento|canas|rocas|corona|trigo|loma) |
| `Familia_VallaPublicitaria.cs` | 216 | Familia_VallaPublicitaria | Publicidad urbana. E: tipo (doble_poste|monoposte|morris|prisma|mupi|caballete|uve|rasante|totem|portico), focos, extra |
| `Familia_Barriles.cs` | 216 | Familia_Barriles | Barriles. E: cuerpo(metal|madera|plastico|industrial), arreglo(solo|duo|piramide|cuna|trio|pallet|patin|volcado|fogata),… |
| `Familia_Reflectores.cs` | 216 | Familia_Reflectores | Reflectores y torres de luz. E: soporte(base|tripode|pared|remolque|atalaya|bloque|globo|portico|cureña), cabezal(tambor… |
| `Familia_GeneradorTransformador.cs` | 215 | Familia_GeneradorTransformador | Equipos eléctricos. E: tipo (potencia|poste|cabina|grupo|insonorizado|remolque|barras|seccionador|capacitores|reactor) |
| `Familia_Sensores.cs` | 215 | Familia_Sensores | Sensores. E: soporte(tripode|mastil|estaca|base|pilar), cabeza(camara|domo|radar|sismico|oido|baliza|laser|periscopio|me… |
| `Familia_Botiquines.cs` | 214 | Familia_Botiquines | Botiquines. E: forma(maletin|pared|poste|vitrina|carro|camilla|arcon|heladera|puesto|suero). |
| `Familia_RadaresObjetivo.cs` | 214 | Familia_RadaresObjetivo | Radares y platos grandes como objetivo. E: plato(parabolica|pantalla|domo|yagi|doble|matriz|barra), soporte(pedestal|tri… |
| `Familia_ServidoresYDatos.cs` | 214 | Familia_ServidoresYDatos | Servidores, maletines de datos y archivos. E: cuerpo(rack|torre|maletin|cintas|discos|mainframe|cubo), modulos(1..3), pu… |
| `Familia_Banderas.cs` | 213 | Familia_Banderas | Banderas y estandartes de captura. E: base(disco|tripode|roca|cruz|sacos|pedestal), asta(recta|travesano|curva|doble), p… |
| `Familia_Cuatriciclos.cs` | 213 | Familia_Cuatriciclos | Cuatriciclos y trimotos. E: rodado(cuatro|trike_cola|trike_frente), cuerpo(deportivo|utilitario|anfibio), trasera(nada|r… |
| `Familia_Arcos.cs` | 212 | Familia_Arcos | Arcos. E: tipo(largo|recurvo|compuesto|corto|asimetrico|reflejo|doble), punta(caza|explosiva|triple|gancho|fuego|roma|ni… |
| `Familia_FogatasYEstufas.cs` | 212 | Familia_FogatasYEstufas | Fogatas, estufas y parrillas. E: tipo(fogata|pira|tambor|salamandra|parrilla|asador|tripode|hornillo|kettle|horno), enci… |
| `Familia_LanzaredesYArpones.cs` | 212 | Familia_LanzaredesYArpones | Arpones, lanzaredes y lanzaganchos. E: lanzador(neumatico|gomas|arco|campana|cuadro|tubo|pivote|pistola), proyectil(arpo… |
| `Familia_CuevaBoca.cs` | 211 | Familia_CuevaBoca | Bocas de cueva y arcos naturales. E: forma (arco|boca|doble|tunel|alero|grieta|puente|ojo|mina|gruta|medio) |
| `Familia_SenalFerroviaria.cs` | 211 | Familia_SenalFerroviaria | Señalización y agua ferroviaria. E: tipo (semaforo|portico|brazo|enano|barrera|barrera_doble|tanque_madera|tanque_torre|… |
| `Familia_MesasYMapas.cs` | 211 | Familia_MesasYMapas | Mesas de mando, pizarras y mapas. E: tipo(mando|pizarra|cartelera|holo|caballete|plegable|cajones|maqueta|escritorio|pan… |
| `Familia_AsientosYCamas.cs` | 210 | Familia_AsientosYCamas | Camas, camillas, bancos y sillas. E: tipo(catre|litera|camilla|rodante|banco|director|hamaca|saco|sillon|articulada), su… |
| `Familia_TorresDefensivas.cs` | 210 | Familia_TorresDefensivas | Torres altas armadas. E: torre(madera|celosia|hormigon|piedra|contenedores|mastil), cima(baranda|cabina|almenas|plato), … |
| `Familia_AutosCiviles.cs` | 209 | Familia_AutosCiviles | Autos civiles. E: carroceria(sedan|compacto|familiar|cupe|deportivo|convertible|limusina|todocamino|clasico|burbuja), al… |
| `Familia_MonumentosDeBase.cs` | 209 | Familia_MonumentosDeBase | Monumentos centrales de base (MOBA/RTS). E: base(escalonada|redonda|octogonal|fortin), centro(cristal|obelisco|guardian|… |
| `Familia_PuntosDeControl.cs` | 209 | Familia_PuntosDeControl | Pedestales y balizas de punto de control. E: base(redonda|hexagonal|cuadrada|escalonada|cruz), mastil(columna|obelisco|t… |
| `Familia_ColumnaRota.cs` | 208 | Familia_ColumnaRota | Columnas partidas y capiteles. E: tipo (fuste|tambores|capitel|trio|dintel|pilar|tumbada|jonico|hilera|apilada) |
| `Familia_PortonBase.cs` | 208 | Familia_PortonBase | Accesos de base. E: tipo (levadizo|garita|corredizo|batiente|portico|peaje|bolardos|chapa|torniquete|troncos|frisia) |
| `Familia_EdificioBajo.cs` | 207 | Familia_EdificioBajo | Casa o local de 1-2 pisos. E: tipo (casa|balcon|local|ele|cuatro|porche|retiro|angosta|recova|boveda) |
| `Familia_Enredadera.cs` | 207 | Familia_Enredadera | Enredaderas sobre soportes. E: soporte (pergola|arco|enrejado|muro|poste|obelisco|tunel|valla|alero|columnas), flor (0/1… |
| `Familia_ViaFerrea.cs` | 207 | Familia_ViaFerrea | Tramo de vía (a lo largo de Z). E: tipo (recta|curva|doble|cambio|paragolpes|cruce|puente|paso|rota|zorra), largo, grado… |
| `Familia_TorreEnfriamiento.cs` | 206 | Familia_TorreEnfriamiento | Torres de refrigeración y ventiladores. E: tipo (hiper|doble|cono|celdas|redonda|madera|aero|mural), n (celdas/ventilado… |
| `Familia_ArtilleriaAutopropulsada.cs` | 206 | Familia_ArtilleriaAutopropulsada | Obus autopropulsado. E: casco(bajo|alto|cuna), montaje(torreta|casamata|abierto|cohetes|mortero), torreta(caja|redonda|f… |
| `Familia_BoyaFaro.cs` | 205 | Familia_BoyaFaro | Faros, boyas y balizas. E: tipo (torre|cuadrado|casa|esqueleto|conica|esferica|campana|espeque|cardinal|espigon), franja… |
| `Familia_Columnata.cs` | 205 | Familia_Columnata | Recovas y galerías. El frente es +Z. E: tipo (recova|peristilo|curva|doble|templo|pareada|ele|tejas|ruina|boveda), vanos |
| `Familia_BambuCanaveral.cs` | 204 | Familia_BambuCanaveral | Cañas y bambú. E: forma (mata|hilera|gigante|brotes|cortado|vencido|carrizo|cerco|abanico|tripode|caido) |
| `Familia_AparicionRefuerzo.cs` | 203 | Familia_AparicionRefuerzo | Llegada de refuerzos. E: llegada (paracaidas|bengala|capsula|cortina|soga|pliegue|esquinas) y formacion. El paracaidas e… |
| `Familia_TecladosYLectores.cs` | 202 | Familia_TecladosYLectores | Lectores, teclados y escaneres. E: montaje(pedestal|muro|atril|poste|arco|mostrador|columna|consola|cuello), lector(tarj… |
| `Familia_TorretasEnergia.cs` | 202 | Familia_TorretasEnergia | Torretas de energia (ficcion). E: base(disco|tripode|pilar|garras|reactor), emisor(bobina|orbe|rieles|prisma|aros|horqui… |
| `Familia_PuertaBlindada.cs` | 200 | Familia_PuertaBlindada | Puertas de búnker y esclusas. E: tipo (volante|boveda|corrediza|esclusa|escotilla|arco|persiana|talud|trampilla|guilloti… |
| `Familia_TorreCaida.cs` | 200 | Familia_TorreCaida | Torres y chimeneas derribadas. E: tipo (munon|tumbada|reticulada|tanque|campanario|antena|silo|vigia|poste|cuadrada) |
| `Familia_MaquinasExpendedoras.cs` | 199 | Familia_MaquinasExpendedoras | Expendedoras. E: cuerpo(alta|ancha|doble|redonda|inclinada|mostrador), frente(vitrina|latas|botones|pantalla|espiral), c… |
| `Familia_CampamentoNeutral.cs` | 198 | Familia_CampamentoNeutral | Campamento de criaturas neutrales. E: tipo (totem|alado|nido|nidoramas|tienda|fogata|jaula|costillar|portico|monolitos) |
| `Familia_EscaleraRota.cs` | 197 | Familia_EscaleraRota | Escaleras truncadas y entrepisos. E: tipo (recta|ele|caracol|entrepiso|losas|emergencia|doble|muro|pasarela|zanca) |
| `ChecksCoherencia.MilPreUso.cs` | 197 | ChecksCoherencia | Usabilidad por clase, sobre TODAS las piezas. |
| `Familia_MesaLaboratorio.cs` | 196 | Familia_MesaLaboratorio | Mesadas con instrumental. E: tipo (microscopio|isla|campana|pileta|centrifuga|redonda|ele|carrito|brazo|guantera) |
| `EvidenciaMil.cs` | 196 | EvidenciaMil | Evidencia visual renderizada por Unity (XVFB=1): atlas 10x10 cada 100 distintos y cuadros de video de piezas en uso. |
| `Familia_EdificioRts.cs` | 193 | Familia_EdificioRts | Edificios de base RTS. E: tipo (cuartel|fabrica|deposito|torre|hangar|generador|radar|refineria|helipuerto|taller) |
| `Familia_MuerteSombra.cs` | 193 | Familia_MuerteSombra | Muerte en sombra: humo oscuro que converge y luego se dispersa. E: forma, n. D: radio, alto. C: color. |
| `ChecksCoherencia.MilGeo.cs` | 192 | ChecksCoherencia | Una sola pasada por Unity para todo lo que necesita objetos reales. |
| `Familia_Alcantarilla.cs` | 192 | Familia_Alcantarilla | Obras de desagüe (boca mirando a +Z). E: tipo (cabecera|cajon|apilados|tubo|boca_tormenta|camara|canaleta|vertedero), bo… |
| `Familia_EscritorioOficina.cs` | 192 | Familia_EscritorioOficina | Mobiliario de oficina. E: tipo (escritorio|ele|cubiculo|silla|sillon|archivador|fichero|reuniones|mostrador|armario) |
| `Geometria.cs` | 191 | G, Forma, Submalla | Matemática y datos de malla puros (sin llamadas nativas del motor): corren igual en el banco sin Editor. |
| `Familia_TanqueEspecimen.cs` | 190 | Familia_TanqueEspecimen | Capsulas y tubos de laboratorio. E: tipo (cilindro|criocama|bateria|frasco|hexagonal|roto|esfera|maquina|gradilla|inclin… |
| `Familia_MesaMapa.cs` | 189 | Familia_MesaMapa | Mesas de planificación, pizarras y pantallas. E: tipo (relieve|holo|pizarra|muro|consola|caballete|hexagonal|reuniones|c… |
| `Familia_VehiculoQuemado.cs` | 189 | Familia_VehiculoQuemado | Carcasa quemada, largo sobre X (frente en +X). E: tipo, pose (normal|caido|volcado|lado), capot (cerrado|abierto|sin), r… |
| `Familia_FogataCampamento.cs` | 188 | Familia_FogataCampamento | Fogones de campamento. E: tipo (fogata|tripode|parrilla|asador|troncos|tambor|horno|mesa|lenera|cocina) |
| `ChecksCoherencia.MilPre.cs` | 188 | ChecksCoherencia | Pruebas MIL-PRE-*: recorren TODO el catalogo. |
| `Familia_Cuchillos.cs` | 188 | Familia_Cuchillos | Cuchillos y bayonetas. E: hoja(combate|tanto|bowie|daga|garra|cuchilla|bayoneta|pincho|sierra), guarda(corta|disco|ese|c… |
| `Familia_Improvisadas.cs` | 188 | Familia_Improvisadas | Armas de fuego improvisadas con canos, maderas y cinta. E: cano(simple|doble_h|doble_v|racimo|embudo|grueso), culata(tab… |
| `Familia_LiteraCama.cs` | 187 | Familia_LiteraCama | Literas y camillas. El largo va en X. E: tipo (litera|triple|hospital|camilla|campana|catre|dosel|biombo|hamaca|capsula) |
| `Familia_Crater.cs` | 186 | Familia_Crater | Cráteres de impacto. E: forma (simple|doble|pico|oblicuo|roto|inundado|meteorito|racimo|terrazas|rayos|hondo) |
| `Familia_Arbusto.cs` | 185 | Familia_Arbusto | Arbustos y setos. E: tipo (redondo|seto|cono|bolas|seco|florido|varas|rastrero|seto_l|arco|almenado) |
| `Familia_RiflesCerrojo.cs` | 185 | Familia_RiflesCerrojo | Rifles de cerrojo. E: culata(clasica|pulgar|chasis|esqueleto|completa|corta), mira(hierro|larga|corta|anilla|lunette), c… |
| `Familia_SubfusilesTubulares.cs` | 185 | Familia_SubfusilesTubulares | Subfusiles de tubo. E: carga(lateral|lateral_curvo|curvo|recto|tambor), camisa(lisa|perforada|aletas|silenciador|corta),… |
| `Familia_BunkerHormigon.cs` | 184 | Familia_BunkerHormigon | Casamata de hormigón. E: planta (rect|hex|oct|redonda|trapecio|cuna), techo, extra |
| `Familia_Lanzagranadas.cs` | 184 | Familia_Lanzagranadas | Lanzagranadas. E: mecanismo(tambor|quiebre|bomba), culata(fija|tubular|ninguna|bullpup), cano(corto|largo|doble), mira(h… |
| `Familia_NucleosYReactores.cs` | 184 | Familia_NucleosYReactores | Nucleos, cristales y reactores. E: nucleo(cristal|racimo|esfera|columna|toro|cubo|huevo), soporte(pedestal|garras|jaula|… |
| `Medicion.cs` | 183 | Descriptor, Medida, MedicionGeo | Distinción (PLAN_FASE_MIL §3) y calidad (§4) medidas en CPU. Puro: lo usan las pruebas de Unity y el banco. |
| `Familia_Palmera.cs` | 183 | Familia_Palmera | Palmeras. E: forma (recta|curva|doble|grupo|abanico|mata|datilera|tronchada|botella|tendida) |
| `Familia_EnergiaRayo.cs` | 183 | Familia_EnergiaRayo | Armas de rayo o riel (ficcion), largas y finas. E: emisor(rieles|bobinas|triple|solenoide|lente|aguja), bobinas(n), fuen… |
| `CatalogoDeVista.cs` | 183 | CapaFx, CapasFx, FormulasDeTextura | Tablas puras (sin llamadas al motor): capas de particulas, texturas por formula y mallas por codigo. Las usan la vista e… |
| `Familia_EsquinaEdificio.cs` | 182 | Familia_EsquinaEdificio | Esquina de edificio (la esquina mira a +X +Z). E: planta (recta|ochava|redonda|torreta|ele|proa|diente|entrante), pisos,… |
| `Familia_ParadaColectivo.cs` | 181 | Familia_ParadaColectivo | Refugios de transporte. E: tipo |
| `Familia_PilaEscombros.cs` | 181 | Familia_PilaEscombros | Pilas de escombro con varillas. E: tipo (cono|cordon|manto|contra_muro|losas|ladrillos|canos|vigas|doble|crater) |
| `Familia_CajasMunicion.cs` | 181 | Familia_CajasMunicion | Cajas de municion. E: forma(lata|pila|cajon|tambor|carrito|caballete|escalonada|cofre), contenido(balas|cartuchos|cohete… |
| `Familia_SubfusilesCompactos.cs` | 181 | Familia_SubfusilesCompactos | Subfusiles cortos con el cargador dentro de la empunadura. E: cuerpo(cajon|tubo|cuna|alto), canon(corto|silenciador|cami… |
| `Familia_TorretasCentinela.cs` | 181 | Familia_TorretasCentinela | Torretas automaticas livianas. E: patas(tripode|cuadripode|mastil|cajon|carrito), cabeza(caja|domo|tambor|cuna|esqueleto… |
| `Familia_BitaAmarre.cs` | 180 | Familia_BitaAmarre | Herrajes de muelle. E: tipo (noray|doble|cornamusa|cabrestante|chigre|almirantazgo|ancla|adujas|cadena|roldana), cabo (0… |
| `Familia_ConsolaControl.cs` | 180 | Familia_ConsolaControl | Consolas y racks. E: tipo (pupitre|curva|rack|fila|mural|holomesa|radar|torre|armario|radio) |
| `Familia_AmetralladorasMedias.cs` | 180 | Familia_AmetralladorasMedias | Ametralladoras medias sobre tripode corto. E: tripode(clasico|bajo|alto|trineo|pivote), canon(agua|perforado|aletas|pesa… |
| `Familia_BarricadaZombi.cs` | 179 | Familia_BarricadaZombi | Defensas reparables. E: tipo (ventana|puerta|chatarra|palets|concertina|estacas|bidones|neumaticos|reja|muebles) |
| `Familia_RecursoRts.cs` | 179 | Familia_RecursoRts | Yacimientos y extractores. E: tipo (cristal|veta|balancin|torre|mina|geiser|troncos|cinta|vagoneta|tolva) |
| `Familia_TechoPlanoEquipos.cs` | 179 | Familia_TechoPlanoEquipos | Azotea (losa baja) con borde y equipos. E: borde (parapeto|baranda|almenas|sin|alto), aires, tanque (nada|patas|cubico|h… |
| `Familia_Rotativas.cs` | 179 | Familia_Rotativas | Armas rotativas. E: canos(3..8), envoltura(anillos|carcasa|media|cono), cuerpo(motor|caja|turbina), municion(tambor|caja… |
| `Familia_DuctoVentilacion.cs` | 178 | Familia_DuctoVentilacion | Ductos y ventiladores. E: tipo (recto|codo|mural|seta|pie|te|cuello|caracol|barril|manguera) |
| `Familia_Estanteria.cs` | 178 | Familia_Estanteria | Estanteria de deposito. E: tipo (rack|cerrada|cantilever|paletas|escalonada|esquina|rodante|bidones|casillero|doble), ni… |
| `Familia_RocaMusgosaTronco.cs` | 178 | Familia_RocaMusgosaTronco | Rocas con raíces, musgo y vegetación. E: tipo (arbol|tocon|caido|helechos|grieta|arco|enredadera|arbusto|pino|seco) |
| `Familia_ArbolSeco.cs` | 177 | Familia_ArbolSeco | Árboles muertos. E: forma (erguido|horquilla|caido|tocon|quebrado|retorcido|ancho|quemado|raices|arbusto) |
| `Familia_MuroMedianera.cs` | 177 | Familia_MuroMedianera | Muros y cercos urbanos. Corre sobre X. E: tipo (albardilla|reja|escalonado|concertina|porton|ondulado|ele|calado|derruid… |
| `Familia_CajasArmas.cs` | 177 | Familia_CajasArmas | Cajones y armeros. E: forma(cajon|cajon_abierto|armero|pared|gabinete|pabellon|mesa|tubos|carro), arma(fusil|escopeta|pi… |
| `Familia_EnergiaPulso.cs` | 177 | Familia_EnergiaPulso | Armas de pulso (ficcion), rechonchas y con emisor ancho. E: cuerpo(pistola|carabina|bullpup|pesado), boca(campana|doble|… |
| `Familia_Herramientas.cs` | 177 | Familia_Herramientas | Herramientas usadas como arma (a lo largo de Z). E: tipo(pala|pala_plegable|llave|stilson|cruz|serrucho|motosierra|hoz|c… |
| `Familia_MochilasYBolsos.cs` | 177 | Familia_MochilasYBolsos | Mochilas y bolsos. E: tipo(mochila|asalto|petate|marinero|morral|maletin), cierre(solapa|enrollado|cremallera), bolsillo… |
| `Familia_Acantilado.cs` | 176 | Familia_Acantilado | Pared rocosa por estratos. E: forma (recto|escalonado|voladizo|concavo|esquina|espolon|pinaculo|canon|mesa|inclinado|der… |
| `Familia_CajasSuministro.cs` | 176 | Familia_CajasSuministro | Apilados de suministros. E: tipo (piramide|barriles|rack|pallets|municion|bidones|escalon|lonado|bolsas|carrete) |
| `Familia_ColumnasBasalto.cs` | 176 | Familia_ColumnasBasalto | Prismas hexagonales de basalto. E: forma (organo|escalera|cumulo|calzada|torres|anillo|abanico|acostadas|curva|portal|pi… |
| `Familia_DerriboVehiculo.cs` | 176 | Familia_DerriboVehiculo | Vehiculo destruido. E: modo (torreta|ruedas|vuelco|doble|incendio|rotor|municion|aplastado|soplete|caida) y sus conteos.… |
| `Familia_ChatarraYPiezas.cs` | 175 | Familia_ChatarraYPiezas | Chatarra y piezas saqueables. E: forma(monton|neumaticos|motor|estante|auto|volquete|banco|vigas|engranajes). |
| `Familia_FachadaVentanas.cs` | 174 | Familia_FachadaVentanas | Paño de fachada (frente hacia +Z). E: pisos, cols, ventana (vertical|apaisada|arco|persianas|doble|francesa), remate (co… |
| `Familia_Pirotecnia.cs` | 174 | Familia_Pirotecnia | Fuegos artificiales: ascenso y estallido en figura. E: forma (figura), estrellas, cohetes. En el paso "pi_*": Alto = alt… |
| `LienzoCpu.cs` | 174 | LienzoCpu, Part, Elemento | Anota lo pedido y lo muestrea en cualquier instante. Las figuras, rayos, cintas, mallas y sellos se miden siempre asi; l… |
| `Familia_Barricada.cs` | 173 | Familia_Barricada | Barricada improvisada a lo largo de X. E: tipo (neumaticos|muebles|bloques|erizos|chapas|barriles|palets|troncos|escombr… |
| `Familia_PozoAgua.cs` | 173 | Familia_PozoAgua | Pozos y abrevaderos. E: tipo (techo|arco|abrevadero|tronco|australiano|ciguenal|tapa|fuente|torno|bebedero|aljibe) |
| `Familia_TorretaMoba.cs` | 173 | Familia_TorretaMoba | Torres defensivas de carril. E: tipo (almenas|obelisco|canon|tripode|bunker|tesla|garras|ballesta|mortero|misiles) |
| `Familia_FusilesBatalla.cs` | 173 | Familia_FusilesBatalla | Fusiles pesados de calibre grande. E: culata(fija|hueca|alambre|regulable), guarda(madera|ventilada|riel|tubo), cargador… |
| `Familia_BancoPlaza.cs` | 172 | Familia_BancoPlaza | Bancos y asientos. E: tipo (listones|liso|macizo|redondo|curvo|sillon|picnic|doble|techo|macetas) |
| `Familia_CasilleroArmero.cs` | 172 | Familia_CasilleroArmero | Casilleros y armeros. E: tipo (taquilla|fila|banco|armero|vitrina|arcones|panel|cubos|redondo|estante) |
| `Familia_MesaTerraza.cs` | 172 | Familia_MesaTerraza | Mobiliario de terraza. E: mesa (redonda|cuadrada|alta|larga|picnic|volcada|no), sillas, sombrilla (no|redonda|cuadrada|c… |
| `Familia_PortalAparicion.cs` | 172 | Familia_PortalAparicion | Portales y puntos de aparicion. E: tipo (arco|anillo|plataforma|marco|pilones|grieta|tumba|boca|capsula|tubo) |
| `Familia_Lanzallamas.cs` | 172 | Familia_Lanzallamas | Lanzallamas con sus tanques. E: tanques(doble|triple|unico|esfera|bajo|tambor|lateral), lanza(recta|doble|curva|ancha|ab… |
| `Familia_SubfusilesBullpup.cs` | 172 | Familia_SubfusilesBullpup | PDW bullpup con cargador superior. E: cuerpo(anillo|bloque|cuna|esqueleto), cargador(largo|corto|caracol|doble|inclinado… |
| `Familia_ExplosionImplosion.cs` | 172 | Familia_ExplosionImplosion | Primero converge, despues revienta. E: modo (geometria de la succion y del estallido), succion, estallido. |
| `Familia_Carreta.cs` | 171 | Familia_Carreta | Carros estáticos, a lo largo de X (varas hacia +X). E: tipo (carga|toldo|heno|carretilla|aguatero|diligencia|rota|plataf… |
| `Familia_RacionesYAgua.cs` | 170 | Familia_RacionesYAgua | Raciones y agua. E: forma(cajas|bidones|cisterna|mesa|olla|barril|botellones|sacos|bomba). |
| `Familia_CercaMadera.cs` | 169 | Familia_CercaMadera | Cerco de campo, a lo largo de X. E: tipo (rieles|estacas|tablas|cruz|zigzag|tranquera|alambrado|corral|caballete|rota|es… |
| `Familia_FuenteMonumento.cs` | 169 | Familia_FuenteMonumento | Fuentes, esculturas y obeliscos. E: tipo |
| `Familia_Kiosco.cs` | 169 | Familia_Kiosco | Kioscos y puestos callejeros. E: tipo |
| `Familia_CajasDeParacaidas.cs` | 169 | Familia_CajasDeParacaidas | Suministro lanzado. E: contenedor(caja|tambor|capsula|pallet|larga), vela(cupula|triple|ala|cruz|caida|empacada), amorti… |
| `Familia_ExplosionTermobarica.cs` | 169 | Familia_ExplosionTermobarica | Termobarica: doble onda y domo de fuego que crece. E: modo, fuego, polvo. |
| `Familia_NucleoMoba.cs` | 168 | Familia_NucleoMoba | Núcleos e inhibidores. E: tipo (cristal|giroscopio|templo|santuario|portal|zigurat|capsula|racimo|generador|obeliscos) |
| `Familia_FusilesAsalto.cs` | 168 | Familia_FusilesAsalto | Fusiles de asalto clasicos. E: culata(maciza|esqueleto|plegada|muleta|pulgar), cargador(curvo|largo|tambor|corto|doble),… |
| `Familia_AparicionSuelo.cs` | 168 | Familia_AparicionSuelo | Algo emerge del suelo. E: modo (brote|surco|corona|taladro|garras|grieta|losa|geiser|triple|ondas) y sus conteos. En los… |
| `Familia_DiqueEspigon.cs` | 166 | Familia_DiqueEspigon | Espigones y defensas (largo en X, mar hacia +Z). E: tipo (escollera|bloques|tetrapodos|muro|rompeolas|tablestaca|pilotes… |
| `Familia_RayoMeteorologico.cs` | 166 | Familia_RayoMeteorologico | Descarga de cielo a suelo con quemadura. E: modo (trazado), pulsos, chispas, humo, marcas. |
| `Familia_Muelle.cs` | 165 | Familia_Muelle | Tramo de muelle sobre pilotes. E: planta (recta|te|ele|escalonada|flotante), mat de obra, equipo. |
| `Familia_AmetralladorasLigeras.cs` | 165 | Familia_AmetralladorasLigeras | Ametralladoras ligeras. E: culata(fija|esqueleto|tubular|corta), caja(cubo|tambor|saco|doble_tambor|disco|curvo), canon(… |
| `Familia_EscudosDeAsalto.cs` | 165 | Familia_EscudosDeAsalto | Escudos balisticos para golpear. E: forma(plano|curvo|redondo|torre|cometa|hexagono|tronera|brazal|ariete), visor(ventan… |
| `Familia_AvisoLinea.cs` | 165 | Familia_AvisoLinea | Telegrafico de carriles. En el paso: Radio = largo, Alto = desvio lateral, Subida = inicio a lo largo, Giro = rumbo. |
| `Familia_ExplosionCombustible.cs` | 165 | Familia_ExplosionCombustible | Deflagracion de combustible: bola de fuego que rueda y sube, gotas ardiendo. E: modo, gotas, humo. |
| `Familia_GarageCochera.cs` | 164 | Familia_GarageCochera | Cocheras y persianas. E: tipo (simple|doble|bateria|hastial|carport|arco|alta|agua|industrial|escalonada) |
| `Familia_RespawnColumna.cs` | 164 | Familia_RespawnColumna | Reaparicion: pilar de luz y anillos. E: forma (coreografia), n (piezas). D: radio, alto. C: color. |
| `Familia_MuroAntiexplosion.cs` | 163 | Familia_MuroAntiexplosion | Protección antiexplosión. E: tipo (t|tfila|tele|concertina|gavion|gavion2|inclinado|escudo|alero|jaula|arco) |
| `Familia_CharcoAcido.cs` | 163 | Familia_CharcoAcido | Charco de acido que burbujea y salpica. E: forma, n. D: radio, alto. C: color. |
| `Familia_ArbolFrondoso.cs` | 162 | Familia_ArbolFrondoso | Árboles de copa redondeada. E: forma (redondo|ancho|alto|doble|racimos|lloron|sombrilla|multi|podado|joven) |
| `Familia_BolardoReja.cs` | 161 | Familia_BolardoReja | Bolardos, rejas y vallas peatonales. E: tipo |
| `Familia_MenhirRuinaNatural.cs` | 161 | Familia_MenhirRuinaNatural | Piedras erguidas y dólmenes. E: tipo (menhir|gemelos|dolmen|trilito|cromlech|alineamiento|corredor|cairn|caido|horadada) |
| `ArmaMil.cs` | 161 | ArmaMil, Vuelo | Arma del catalogo: semi/auto/rafaga/cerrojo/bomba/carga disparan con ProjectilePool; melee golpea en cono; arrojar lanza… |
| `Familia_EscopetasCorredera.cs` | 160 | Familia_EscopetasCorredera | Escopetas de corredera. E: culata(fija|pistola|plegable|sin|tactica), tubo(corto|largo|doble), bomba(estriada|vertical|a… |
| `Familia_CabinaBuzon.cs` | 159 | Familia_CabinaBuzon | Cabinas, buzones, hidrantes y armarios de calle. E: tipo |
| `Familia_MazasYMartillos.cs` | 159 | Familia_MazasYMartillos | Mazas, martillos y bates (mango sobre Z). E: cabeza(bate|bate_clavos|bridas|mangual|estrella|guerra|almadena|tonfa|garro… |
| `Familia_TuberiaRack.cs` | 158 | Familia_TuberiaRack | Parral de tuberias (corre en X). E: forma (recta|ele|puente|lira|sube|baja|te), porticos, niveles, tubos, portico (marco… |
| `Familia_LanzacohetesTubo.cs` | 158 | Familia_LanzacohetesTubo | Lanzacohetes de un tubo. E: tubo(liso|zunchado|telescopico|cuadrado|madera), trasera(recta|campana|venturi|tapa), ojiva(… |
| `Familia_MorterosFijos.cs` | 158 | Familia_MorterosFijos | Morteros emplazados. E: base(placa|sacos|pozo|tarima|carril), tubo(corto|largo|grueso|campana), apoyo(bipode|horquilla|c… |
| `Familia_BarreraJersey.cs` | 157 | Familia_BarreraJersey | Barreras viales. E: tipo (simple|fila|chicana|plastico|malla|curva|bloques|concertina|agua|cartel|ele) |
| `ArmadoDePieza.cs` | 157 | ArmadoDePieza, Hecho | Convierte un plano en GameObjects. Mallas y planos en cache por (id, lod): 200 ciclos no crean mallas nuevas. |
| `Familia_Combustible.cs` | 157 | Familia_Combustible | Combustible. E: forma(surtidor|estacion|bidones|tambor|piramide|pallet|tanque|vejiga|carro), bomba(0|1). |
| `Familia_NidosAmetralladora.cs` | 157 | Familia_NidosAmetralladora | Nidos de ametralladora. E: defensa(sacos|placas|troncos|hormigon|chatarra), planta(arco|u|cuadro|anillo), techo(ninguno|… |
| `Familia_BocaEnergia.cs` | 157 | Familia_BocaEnergia | La normal es el eje del emisor. Primero la carga converge, despues sale la descarga. E: carga (aro|poligono|esfera|helic… |
| `Familia_BroteInfeccion.cs` | 157 | Familia_BroteInfeccion | Brote de infeccion: esporas que estallan. E: forma, n (vainas, tallos...). D: radio, alto. C: color. |
| `Familia_CestoContenedor.cs` | 154 | Familia_CestoContenedor | Cestos, contenedores y volquetes. E: tipo |
| `Familia_FardoHeno.cs` | 154 | Familia_FardoHeno | Fardos y parvas. E: tipo (fardo|piramide|muro|rollo|rollos|parva|domo|gavillas|cobertizo|fila|parado) |
| `Familia_FarolesYBengalas.cs` | 154 | Familia_FarolesYBengalas | Faroles, bengalas y lamparas. E: tipo(queroseno|camping|bengala|antorcha|poste|tripode|reflector|quimicas|velas|caja), f… |
| `Familia_LanzacohetesMultiples.cs` | 153 | Familia_LanzacohetesMultiples | Lanzadores de varios tubos. E: tubos(dos_h|dos_v|triangulo|cuatro|seis|seis_aro|siete|nueve), envoltura(zunchos|caja|tam… |
| `Familia_Pino.cs` | 152 | Familia_Pino | Coníferas por pisos. E: forma (conico|cipres|ancho|parasol|abierto|grupo|viento|bifido|enano|pelado) |
| `Familia_MarcadorCaptura.cs` | 152 | Familia_MarcadorCaptura | Punto de control: progreso de captura y banderines. E: modo, n. |
| `Familia_FachadaBalcones.cs` | 151 | Familia_FachadaBalcones | Fachada con balcones (frente hacia +Z). E: pisos, cols, tipo (individual|corrido|alternado|curvo|mirador|piramide|column… |
| `Familia_LajaEscalonada.cs` | 151 | Familia_LajaEscalonada | Lajas y escalones naturales. E: tipo (escalera|espiral|terraza|voladizo|torre|puente|rampa|cumbre|medialuna|sendero) |
| `Familia_EspadasYMachetes.cs` | 151 | Familia_EspadasYMachetes | Machetes, sables y espadas. E: hoja(machete|sable|gladio|katana|cimitarra|mandoble|estoque|kukri|flamigera), guarda(ning… |
| `Familia_ExplosionAerea.cs` | 151 | Familia_ExplosionAerea | Estallido en altura con fragmentos que llueven. E: modo, fragmentos, extra. |
| `Familia_FusilesMadera.cs` | 150 | Familia_FusilesMadera | Fusiles de madera y metal. E: accion(cerrojo|palanca|semi), culata(recta|pistola|ojal|corta), guarda(entera|media|corta)… |
| `Familia_FachadaLocal.cs` | 149 | Familia_FachadaLocal | Planta baja comercial (frente hacia +Z). E: vidrieras, toldo (recto|curvo|festoneado|marquesina|nada), persiana (abierta… |
| `Familia_Antiaereos.cs` | 149 | Familia_Antiaereos | Canones antiaereos multiples. E: montaje(cruz|pedestal|remolque|plataforma|tripode), canos(2|4|6|8), disposicion(fila|cu… |
| `Familia_Cofres.cs` | 149 | Familia_Cofres | Cofres de botin. E: largo(corto|medio|largo), cuerpo(recto|trapecio|panza|octogono), tapa(plana|boveda|aguas|escalonada)… |
| `Familia_ExplosionDireccional.cs` | 149 | Familia_ExplosionDireccional | Carga hueca: todo sale hacia un lado. E: modo (disposicion de los haces), chorro, metralla. En los haces: Giro = rumbo (… |
| `Familia_Chimenea.cs` | 148 | Familia_Chimenea | Chimeneas. E: perfil (cano|conica|cuadrada|escalonada|octogonal), n, vientos (0,3,4), plataformas, base (zocalo|caldera|… |
| `Familia_PedestalBandera.cs` | 148 | Familia_PedestalBandera | Base de captura de bandera. E: tipo (escalonado|hexagonal|sacos|arco|columna|rampa|obelisco|tripode|braseros|fortin) |
| `Familia_ErizoCheco.cs` | 146 | Familia_ErizoCheco | Obstáculos antitanque de vigas. E: modelo, viga (i|l|riel|tronco), cantidad. |
| `Familia_Farola.cs` | 146 | Familia_Farola | Alumbrado público. E: tipo (brazo|doble|farol|cisne|globos|reflectores|baliza|madera|led|solar) |
| `Familia_Monticulo.cs` | 145 | Familia_Monticulo | Montículos de tierra, arena o escombro. E: tipo (cono|domo|camellon|gemelos|crater|duna|escombro|meseta|racimo|termitero… |
| `Familia_CargasExplosivas.cs` | 144 | Familia_CargasExplosivas | Cargas explosivas colocables. E: carga(tubos|ladrillos|mochila|conica|barril|lineal|maletin|bombona|lapa), tubos, dispar… |
| `Familia_LanzasYPicos.cs` | 144 | Familia_LanzasYPicos | Lanzas, picos, tridentes y barretas (asta sobre Z). E: cabeza(hoja|tridente|pico|barreta|alabarda|arpon|jabalina|horca|g… |
| `Familia_AvisoImpacto.cs` | 144 | Familia_AvisoImpacto | Reticula que se cierra sobre el punto de caida. E: modo, n. |
| `Familia_ContenedorMaritimo.cs` | 143 | Familia_ContenedorMaritimo | Contenedores ISO. E: pila (uno|largo|doble|voladizo|piramide|ele|puente|abierto|refugio|cruz) |
| `Familia_FusilesBullpup.cs` | 143 | Familia_FusilesBullpup | Fusiles bullpup (cargador detras de la empunadura). E: cuerpo(recto|curvo|esqueleto|anguloso), mira(asa|optica|holo|hier… |
| `VistaPiezaMil.cs` | 143 | IVistaDePieza, VistaDePiezas, VistaPiezaMil | Componente del prefab: arma malla y colision desde la ficha (el prefab no guarda mallas). |
| `DescriptorFx.cs` | 143 | MuestraFx, InstanteFx, DescriptorFx | Descriptor de un efecto medido en CPU y regla de confusion. Umbrales congelados en F1: no se aflojan. |
| `Familia_Propulsor.cs` | 142 | Familia_Propulsor | Toberas. E: disposicion (una|linea|apilada|anillo|cruz|uve), toberas, sentido (atras|abajo|arriba|diagonal), diamantes d… |
| `Familia_Estalagmita.cs` | 141 | Familia_Estalagmita | Estalagmitas y cristales. E: tipo (cono|trio|bosque|columna|corona|muro|cristales|monolito|geoda|gotera) |
| `Familia_TunelBoca.cs` | 141 | Familia_TunelBoca | Boca de túnel mirando a +Z, transitable. E: arco (medio|rebajado|recto|herradura|trapecio), bocas (1|2), remate (plano|h… |
| `Familia_ArcoVoltaico.cs` | 141 | Familia_ArcoVoltaico | Arcos entre postes. E: modo (disposicion de postes y recorrido del arco), pulsos, chispas, color de luz. |
| `Familia_MarcadorOrden.cs` | 141 | Familia_MarcadorOrden | Ordenes RTS. E: orden, n. |
| `Familia_Silo.cs` | 140 | Familia_Silo | Silos. E: n, disp (linea|cuadro|triangulo|escalon), tope (cono|domo|plano), base (piso|patas|porton), extra (nada|escale… |
| `Familia_LanzadoresFijos.cs` | 140 | Familia_LanzadoresFijos | Baterias fijas de misiles o cohetes. E: base(cruz|hexagono|bunker|riel|sacos), lanzador(celdas|misiles|tubos|racimo|vert… |
| `InteractuableMil.cs` | 139 | InteractuableMil | Interactuables, destructibles, objetivos y desplegables: estados, usos y efecto segun la ficha. |
| `Familia_HazOrbital.cs` | 139 | Familia_HazOrbital | Reticula en el suelo y columnas que bajan del cielo. E: modo (donde y cuando cae cada columna), mira, impacto. Cada colu… |
| `Familia_Antorcha.cs` | 137 | Familia_Antorcha | Antorcha: llama alta y fina sobre un mango. E: montaje (mango|candelabro|hilera|pared|brasero), lengua, extra, rafagas. … |
| `Familia_TanqueHorizontal.cs` | 136 | Familia_TanqueHorizontal | Cisterna acostada (eje X). E: apoyo (silletas|patines|patas|cuna|berma), fondo_t (domo|plano|cono|esferico), n, disp (la… |
| `Familia_TorretasPesadas.cs` | 136 | Familia_TorretasPesadas | Torretas grandes sobre pedestal. E: pedestal(tambor|hexagono|cruz|piramide|gemelo), casco(cuna|cupula|bloque|abierta|fac… |
| `Familia_Semaforo.cs` | 135 | Familia_Semaforo | Semáforos y pórticos. E: tipo (poste|brazo|largo|portico|peatonal|horizontal|cuatro|colgante|reticulado|movil) |
| `Familia_Granadas.cs` | 135 | Familia_Granadas | Granadas de mano. E: cuerpo(pina|lata|hexagonal|palo|esfera|huevo|disco|impacto|racimo), espoleta(palanca|cordon|boton|n… |
| `FxMil.cs` | 135 | FxMil, Instancia, FxMilReloj | API de juego de los efectos "mil": agenda los retardos, respeta -vfxoff y el presupuesto, y recicla sus instancias. FxMi… |
| `Familia_VaporTuberia.cs` | 135 | Familia_VaporTuberia | Fugas de vapor de una tuberia. Cada fuga es un chorro con su boca (x, y) y su direccion. E: forma, n. D: largo, alto. C:… |
| `Familia_MolotovYQuimicas.cs` | 134 | Familia_MolotovYQuimicas | Botellas incendiarias y botes quimicos. E: envase(vino|cuadrada|matraz|anfora|lata|aerosol|damajuana|viales|garrafa), me… |
| `Familia_BocaCanon.cs` | 134 | Familia_BocaCanon | Canon: fogonazo enorme, anillos de humo y onda a ras del piso. Y es el eje del canon; los pasos "piso" van en ejes del m… |
| `Familia_EstadoMarcado.cs` | 134 | Familia_EstadoMarcado | Marcas sobre la cabeza y reticulas. E: modo (dibujo y animacion), pulsos, sello, haz, anillo. |
| `Familia_DienteDragon.cs` | 133 | Familia_DienteDragon | Dientes de dragón y bloques antitanque. E: modelo, filas, columnas, losa. |
| `Familia_TechoDosAguas.cs` | 133 | Familia_TechoDosAguas | Cubierta inclinada sobre un zócalo de muro. Cumbrera a lo largo de X. E: forma (dosaguas|cuatroaguas|mansarda|asimetrico… |
| `Familia_Hachas.cs` | 133 | Familia_Hachas | Hachas y hachuelas (mango sobre Z, filo principal hacia +Y). E: cabeza(hachuela|lenador|doble|barbuda|tomahawk|bombero|m… |
| `Familia_Cristalizacion.cs` | 133 | Familia_Cristalizacion | Cristales que brotan en formas, por oleadas. E: modo (disposicion), oleadas, gema, cuantos, quiebre. En los pasos propio… |
| `Familia_EstelaGranada.cs` | 133 | Familia_EstelaGranada | Trayectoria punteada de granada: cada punto es un grumo quieto que aparece cuando la granada pasa. E: tipo de vuelo, pun… |
| `Familia_CartelVial.cs` | 131 | Familia_CartelVial | Señales de tránsito. E: tipo (pare|ceda|velocidad|peligro|flechas|informativo|voladizo|chevron|cruz|mojon) |
| `Familia_EscopetasBasculantes.cs` | 131 | Familia_EscopetasBasculantes | Escopetas de dos canos que se quiebran (grupo "Canos" con bisagra). E: disposicion(paralelos|superpuestos), canon(recort… |
| `Familia_Casilleros.cs` | 130 | Familia_Casilleros | Casilleros y cajas fuertes. E: columnas(1..4), filas(1..4), puerta(rejilla|lisa|malla|volante|teclado), base(ninguna|pat… |
| `Familia_MinasAntitanqueYTrampas.cs` | 130 | Familia_MinasAntitanqueYTrampas | Minas grandes y trampas. E: modelo(plato|barras|cepo|hilo|estacas|varilla|lanzador|abrojos|concertina). |
| `Familia_Fogata.cs` | 130 | Familia_Fogata | Fogata: llamas sobre un lecho y brasas que suben. E: lecho, brasas (suben|viento|chasquido|remolino|posadas), armazon, h… |
| `Familia_MuerteColapso.cs` | 130 | Familia_MuerteColapso | El cuerpo se desmorona en polvo donde estaba. E: modo (plomo|talado|rodillas|ceniza|bestia|armadura|remolino|coloso|part… |
| `Familia_GritoDeGuerra.cs` | 129 | Familia_GritoDeGuerra | "abanico": arco de Abanico vueltas centrado en Giro (0.25 = al frente), a la altura Alto. |
| `Familia_Cascada.cs` | 128 | Familia_Cascada | Cortina que cae desde un borde y niebla abajo. E: forma del borde, hilos, escalones, niebla, vetas, arcoiris, rocas. |
| `Familia_EstelaVadeo.cs` | 127 | Familia_EstelaVadeo | Estela en V de quien avanza por el agua (avanza hacia +X). E: recorrido, vadeadores, formacion, brazos, salpicones, paso… |
| `Familia_Gaviones.cs` | 126 | Familia_Gaviones, Tramo | Gaviones de malla rellenos. E: planta, niveles, celdas, celda (chica|media|grande), remate (nada|sacos|concertina|techo) |
| `Familia_Cortocircuito.cs` | 125 | Familia_Cortocircuito | Chispazos cortos en puntos de un panel (plano XZ; Y = normal). E: modo (donde estan los bornes y en que orden saltan), c… |
| `Familia_MuerteDisolucion.cs` | 125 | Familia_MuerteDisolucion | El cuerpo se deshace. E: silueta (humano|bestia|tendido|alado|manto|coloso), orden (pies|cabeza|junto|lado), fuga (sube|… |
| `Familia_RafagaNieve.cs` | 125 | Familia_RafagaNieve | Copos en espiral o racha. E: modo (coreografia), copos, bruma, estela (cintas). |
| `Familia_Gotera.cs` | 124 | Familia_Gotera | Gotas ritmicas desde el techo. E: disposicion, fuentes, gotas, salpica (corona|surtidor|anillo|burbujas|niebla), charco,… |
| `Familia_EscudoEnergia.cs` | 123 | Familia_EscudoEnergia | Escudo de paneles hexagonales: se arma, aguanta y se rompe. E: forma, rotura, paneles, trozos. |
| `Familia_EsferaDePlasma.cs` | 122 | Familia_EsferaDePlasma | Esfera flotante con filamentos. E: modo (a donde van los filamentos), filamentos, pulsos, motas. |
| `Familia_ExplosionCadena.cs` | 122 | FamiliaExplosiva, Familia_ExplosionCadena | Base de las explosiones: permite que un paso nazca en un foco desplazado del punto de impacto. El foco viaja en el propi… |
| `Familia_ImpactoVidrio.cs` | 121 | Familia_ImpactoVidrio | Disparo contra un vidrio (el plano del vidrio es XZ): esquirlas en estrella radial y telarana de grietas en cintas. E: f… |
| `Stub.cs` | 120 | Vector2, Vector3, Quaternion | Stub minimo de UnityEngine para previsualizar familias SIN Unity. Solo lo que las familias pueden usar. |
| `Familia_MinasAntipersona.cs` | 119 | Familia_MinasAntipersona | Minas antipersona. E: modelo(disco|saltadora|direccional|mariposa|estaca|cajon|erizo|sensor|piedra), y variantes de deta… |
| `Familia_EstelaCohete.cs` | 119 | Familia_EstelaCohete | La normal es la direccion de lanzamiento. El cohete recorre su camino dejando fuego, y el humo queda. E: ruta (recta|arc… |
| `Familia_MarcadorObjetivo.cs` | 118 | Familia_MarcadorObjetivo | Balizas y columnas de luz que senalan un objetivo desde lejos. E: modo, n. |
| `Familia_CraterUrbano.cs` | 117 | Familia_CraterUrbano | Cráter en calle: borde levantado, losas de asfalto volcadas y caños. E: planta (redondo|oval|doble|zanja), canos (0..3),… |
| `Familia_Palancas.cs` | 117 | Familia_Palancas | Palancas e interruptores. E: montaje(poste|pared|piso|consola), mando(palanca|volante|boton|doble), indicadores(0..3), j… |
| `Familia_Bengala.cs` | 117 | Familia_Bengala | Bengala: sube, se abre y cuelga. E: apertura, ascenso, cargas, humo de bajada, goteo. |
| `Familia_Granizo.cs` | 117 | Familia_Granizo | Piedras que caen y rebotan. Las particulas no chocan: el rebote es un segundo paso que sale del suelo cuando llega la ca… |
| `Familia_HazLaser.cs` | 117 | Familia_HazLaser | Haz laser: cintas continuas y pulsos que las recorren. E: figura, haces, forma del camino, pulsos, impacto. En cintas y … |
| `Familia_SauceLloron.cs` | 116 | Familia_SauceLloron | Sauce llorón. E: tronco (recto|inclinado|doble|cabeza), copa (domo|ancha|columna|lateral|doble_piso), largo (suelo|medio… |
| `Familia_Todoterrenos.cs` | 116 | Familia_Todoterrenos | Todoterreno liviano. E: techo(abierto|lona|duro|jaula), ejes(2|3), arma(ninguna|metralleta|canon), carga(ninguna|cajon|c… |
| `Familia_ImpactoEnergia.cs` | 115 | Familia_ImpactoEnergia | Disipacion hexagonal de un escudo. E: modo, celdas, anillos. D: radio, vel. |
| `Familia_Trazadora.cs` | 115 | Familia_Trazadora | La normal es la linea de tiro (+Y avanza). E: forma (recta|paralelas|cruzadas|abanico|converge|trenza|rebote|zigzag|caid… |
| `Familia_DanoVehiculo.cs` | 114 | Familia_DanoVehiculo | Averia persistente segun gravedad. E: focos, humo, llamas, chispas, arcos, fuga, vapor, restos, aro. |
| `Familia_GolpeDeSuelo.cs` | 114 | Familia_GolpeDeSuelo | Golpe que parte el suelo: grietas y rocas. E: modo (trazado de las grietas), grietas, ramas, rocas, vuelo, losas. Grieta… |
| `Familia_Meteorito.cs` | 114 | Familia_Meteorito | Roca ardiente que baja en diagonal (cabeza + estela en el tiempo) y estalla. E: trayectoria (modo), rocas, estallido, cr… |
| `Familia_SoldaduraTaller.cs` | 114 | Familia_SoldaduraTaller | Soldadura: el electrodo recorre un cordon soltando rafagas de chispas; queda metal al rojo y vapor. E: cordon (punto|rec… |
| `MedidorUnity.cs` | 113 | MedidorUnity, LienzoDoble | La medicion oficial: particulas leidas de los ParticleSystem reales tras Simulate; figuras, rayos, cintas, mallas y sell… |
| `Familia_ExplosionGranada.cs` | 113 | Familia_ExplosionGranada | Granada: metralla radial plana y polvo bajo. E: modo, metralla, trazas. D: radio, vel. |
| `Familia_BocaLanzacohetes.cs` | 111 | Familia_BocaLanzacohetes | La normal es el eje del tubo: +Y sale el cohete, -Y el rebufo. E: tubos, frente (lengua|corona|aguja), rebufo (cono|plac… |
| `Familia_NubeToxica.cs` | 111 | Familia_NubeToxica | Nube toxica con silueta propia: la forma la da donde nace cada voluta. E: forma, n. D: radio, alto. C: color. |
| `Familia_TormentaArena.cs` | 109 | Familia_TormentaArena | Pared rasante que avanza. E: modo (forma del frente), nubes, granos, lenguas (cintas rasantes). |
| `Familia_BocaFusil.cs` | 108 | Familia_BocaFusil | Lengua de fuego y venteos segun el freno de boca. Y es el eje del canon. E: freno, lengua, venteos, ranuras, diamantes, … |
| `Familia_ImpactoPesado.cs` | 108 | Familia_ImpactoPesado | Calibre grande: onda, corona de polvo y esquirlas. E: modo, polvo, esquirlas, lados. D: radio, vel, alto. |
| `Familia_ProyectilMagico.cs` | 108 | Familia_ProyectilMagico | Orbes que orbitan un eje que avanza. E: eje, orbes, vueltas, perfil del radio, plano, halos, final, sello. |
| `Familia_AvisoCircular.cs` | 107 | Familia_AvisoCircular | Telegrafico de area circular: contorno, relleno que avisa cuanto falta y destello final. E: modo, n. |
| `Familia_EstelaMisilGuiado.cs` | 107 | Familia_EstelaMisilGuiado | Misil que corrige el rumbo: la particula i nace donde esta el misil cuando le toca salir. E: camino, vueltas, misiles, f… |
| `Familia_ExplosionFragmentacion.cs` | 107 | Familia_ExplosionFragmentacion | Metralla en estrella de N puntas. E: puntas, modo, puas (cintas), humo, rebote, onda, sello. |
| `Familia_MorterazoSalida.cs` | 107 | Familia_MorterazoSalida | Salida de mortero. E: tiros, bocas (disposicion), humo (boca|rosca|columna), estela, polvo, cadencia. En los pasos propi… |
| `Familia_ProyectilPlasma.cs` | 107 | Familia_ProyectilPlasma | Bolas de plasma sucesivas. E: ruta, bolas, forma de la bola (esfera|aro|lanza|cruz|doble), tamanos, final, arcos. |
| `Familia_AvisoCono.cs` | 105 | Familia_AvisoCono | Telegrafico de abanicos. El frente es +Z (un cuarto de vuelta). E: modo, abanicos; D: angulo en grados. |
| `Familia_BocaAmetralladora.cs` | 105 | Familia_BocaAmetralladora | Rafaga pulsada con casquillos. Y es el eje del canon. E: pulsos, montaje, expulsion, fogonazo, trazadora, humo, eslabone… |
| `Familia_MarcadorPeligro.cs` | 105 | Familia_MarcadorPeligro | Aviso en el suelo que parpadea. E: figura, pulsos, lados, copias, poste, sello, malla, extra. |
| `Familia_Portal.cs` | 105 | Familia_Portal | Portal: contorno (vertical, horizontal o inclinado) con torbellino dentro. E: forma, brazos, flujo, motas. |
| `Familia_SalpicaduraBarro.cs` | 105 | Familia_SalpicaduraBarro | Pegotes balisticos y manchas. E: modo (coreografia), pegotes, gotas, manchas. La mancha copia la figura del salpicon. |
| `Familia_VacioArcano.cs` | 105 | Familia_VacioArcano | Succion hacia un punto y colapso. E: modo (de donde viene la materia), cintas, vueltas, nucleo, final, rayos. En los pas… |
| `Familia_Derrape.cs` | 104 | Familia_Derrape | Derrape: la polvareda sigue la trazada y deja marcas. E: trazo, ruedas, polvo, marcas, piedras, humo, chispas. |
| `Familia_ImpactoVegetacion.cs` | 104 | Familia_ImpactoVegetacion | Impacto en follaje. E: modo (coreografia de las hojas), hojas, ramitas. D: radio, vel, alto. |
| `Familia_EstelaFlecha.cs` | 103 | Familia_EstelaFlecha | Estela fina de flecha con plumas. E: vuelo, flechas, plumas (cola|helice|nube|no), remate (clavada|astillas|brasas|nada)… |
| `Familia_JaulaElectrica.cs` | 103 | Familia_JaulaElectrica | Jaula de rayos en cadena. E: forma (poliedro o poligono), pulsos, nodos (particulas por vertice). |
| `Familia_TanqueVertical.cs` | 102 | Familia_TanqueVertical | Tanque de almacenamiento. E: tapa (domo|cono|plana|esfera), patas (0,3,4,6), aros, acceso (nada|escalera|pasarela|cano|t… |
| `Familia_ActivarMecanismo.cs` | 102 | Familia_ActivarMecanismo | Engranaje de anillos, chispas y luz. E: tren (solo|par|tren|pared|torre|planetario|cardan|reloj|compuerta), ruedas, chis… |
| `Familia_CuracionArea.cs` | 102 | Familia_CuracionArea | Cruces y hojas que suben dibujando una figura. E: forma, hojas, pulsos, cintas, malla. Particulas: Forma = figura; Radio… |
| `Familia_OndaDeChoqueArea.cs` | 101 | Familia_OndaDeChoqueArea | Onda expansiva de habilidad: aros dentados, pinchos y polvo. E: modo (perfil del aro), anillos, dientes, pinchos, polvo. |
| `Familia_PozoToxico.cs` | 101 | Familia_PozoToxico | Charco venenoso que hierve: burbujas, vapores y accidentes segun la forma del pozo. E: forma, hervor, vapor, sellos, ext… |
| `Familia_TornadoDeFuego.cs` | 101 | Familia_TornadoDeFuego | Tornado de fuego. E: perfil del embudo, hebras, torbellinos, sentido de llenado, cintas, anillo, lluvia de brasas. En pa… |
| `Familia_Enjambre.cs` | 100 | Familia_Enjambre | Enjambre de insectos: cada bicho se siembra sobre su orbita con velocidad tangente. E: forma, n. D: radio, alto. C: colo… |
| `VistaGeo.cs` | 99 | VistaGeo, Hecho | Convierte la ficha en objetos de Unity: una malla por LOD (submalla por material), LODGroup y colisión simple. |
| `Familia_ImpactoPerforante.cs` | 99 | Familia_ImpactoPerforante | Perforacion: salpicadura de entrada y chorro de salida por la normal. E: modo, chorro, entrada. D: largo, vel, radio. |
| `Familia_RecogerBotin.cs` | 99 | Familia_RecogerBotin | Destello y orbitas al recoger. E: orbita (plana|atomo|helice|embudo|lazo|al_portador|pisos|meridianos), orbitas, chispas… |
| `Familia_Teletransporte.cs` | 99 | Familia_Teletransporte, Anillo | Columna de anillos que sube o baja. E: modo (recorrido), anillos, lados del anillo, motas. |
| `Plano.cs` | 98 | Mat, Eje, Mov | Paleta compartida (maximo 4 distintas por pieza). Acento sale de C:paleta de la ficha. |
| `Descriptor.cs` | 97 | Descriptor | Mascara + profundidad 64x64 de frente, perfil y planta, normalizadas a la dimension mayor (la escala no cuenta). Todo en… |
| `Familia_BocaPistola.cs` | 97 | Familia_BocaPistola | Fogonazo chico en estrella. Y es el eje del canon. E: puntas, estrella, lengua, humo, casquillo, golpes, aro, malla. |
| `Familia_CharcoOndas.cs` | 97 | Familia_CharcoOndas | Anillos concentricos que nacen en distintos puntos de un charco. E: disposicion, puntos, ondas por punto, gotas, burbuja… |
| `Familia_LluviaLocal.cs` | 97 | Familia_LluviaLocal | Nube propia que descarga lluvia (o granizo) y salpica abajo. E: forma de la nube, gota, rayos, granizo, deriva, cortinas… |
| `Familia_OndaPsionica.cs` | 97 | Familia_OndaPsionica | Ondas ovaladas y cintas onduladas. E: modo (como viajan las ondas), ondas, crestas, motas, extras. En las cintas propias… |
| `Familia_SalpicaduraAgua.cs` | 97 | Familia_SalpicaduraAgua | Algo cae al agua: corona de gotas, anillos y, segun la ficha, chorro central, rebotes o doble corona. E: patron de la co… |
| `Familia_EstadoDebilitado.cs` | 96 | Familia_EstadoDebilitado | Gotas y sombras que caen: lentitud, sangrado, silencio. E: modo, focos, capa, malla que se hunde, sello, anillo. |
| `Familia_EstadoElectrificado.cs` | 96 | Familia_EstadoElectrificado | Arcos pegados al cuerpo (capsula de 1.8 m). E: modo, arcos, chispas, sello, luz. |
| `Familia_Geiser.cs` | 96 | Familia_Geiser | Columna de agua pulsada. E: modo del chorro, pulsos, bocas, vapor, nucleo, boca (aro/sello). |
| `Familia_LluviaDeFlechas.cs` | 96 | Familia_LluviaDeFlechas | Flechas que caen sobre un dibujo en el suelo, dejan astas clavadas y polvo. E: dibujo (modo), descargas, marca, clavadas… |
| `Familia_EstadoEscudo.cs` | 95 | Familia_EstadoEscudo | Placas y anillos que rodean a la unidad. E: modo, placas, malla envolvente, sello. |
| `Familia_ParedDeFuego.cs` | 95 | Familia_ParedDeFuego | Muro vertical de llamas en grilla. E: planta (traza del muro), perfil (altura), orden de encendido, columnas, filas. En … |
| `Familia_RunaFlotante.cs` | 95 | Familia_RunaFlotante | Runas que orbitan: la orbita se dibuja en rafagas, cada una con las runas un poco mas avanzadas. E: orbita (trayectoria)… |
| `Familia_BrasasViento.cs` | 94 | Familia_BrasasViento | Brasas arrastradas de lado en capas. E: forma (perfil del viento), capas, chispas. En el paso "bv_*": Lados = indice de … |
| `Familia_EscapeMotor.cs` | 94 | Familia_EscapeMotor | Bocanadas de escape. La cola del vehiculo es -Z local. E: tubos, salida, pulsos, alterno, llama, aros, chispas, goteo. |
| `CatalogoDePiezas.cs` | 93 | CatalogoDePiezas | Lee las fichas de texto (un archivo por familia). El texto lo entrega quien pueda leerlo (Vista/FuenteDeFichas): el mode… |
| `Familia_BocaEscopeta.cs` | 93 | Familia_BocaEscopeta | Cono ancho de postas y humo. Y es el eje del canon. E: dispersion, canones, postas, humoforma, golpes, malla, cartucho, … |
| `Familia_ExplosionMortero.cs` | 93 | Familia_ExplosionMortero | Mortero: surtidor de tierra en V invertida. E: modo, tierra, brazos. D: radio, alto, vel. |
| `Familia_ImpactoBlindaje.cs` | 93 | Familia_ImpactoBlindaje | Rebote contra blindaje: el trazador entra, se desvia y raspa chispas. E: modo, chispas, trazas. D: largo, elev, vel. |
| `Familia_Pistolas.cs` | 92 | Familia_Pistolas | Pistolas semiautomaticas y revolveres. E: accion(corredera|revolver), cargador_ext, compensador, mira(hierro|punto|tubo)… |
| `Familia_DomoProtector.cs` | 92 | Familia_DomoProtector | Cupula defensiva: nervaduras que se dibujan, paneles sobre la superficie, aro de base. E: nervio, nervios, paneles, capa… |
| `Familia_ExplosionEmp.cs` | 92 | Familia_ExplosionEmp | Pulso electromagnetico: solo electricidad. E: anillos, rayos, rpat, cintas, camino, malla, nmalla, chispas, chpat, pulso… |
| `Familia_RomperObjeto.cs` | 92 | Familia_RomperObjeto | Rotura de cajas, barriles y vasijas. E: material, forma del estallido, trozos (capa), aros, duelas, polvo, contenido. |
| `Familia_EstadoCurando.cs` | 91 | Familia_EstadoCurando | Cruces y anillos que suben. E: modo, brazos, anillos (tubos que ascienden), sello de suelo, destello. |
| `CatalogoGeo.cs` | 89 | CatalogoGeo | Catálogo leído de texto. El Modelo no sabe de dónde salen los archivos: el Controlador le pone la Fuente. Un archivo por… |
| `Familia_Casquillos.cs` | 89 | Familia_Casquillos | Y es arriba y la ventana expulsa hacia +X. E: modo (arco|doble|fuente|rueda|abanico|rasante|globo|caida|atras|cruz), vai… |
| `EscenasMilGeo.cs` | 87 | EscenasMilGeo, ChecksCoherencia | Galería y copias de dos niveles vestidas (las escenas originales no se tocan). |
| `Familia_Lanzallamas.cs` | 87 | Familia_Lanzallamas | Chorro de fuego sostenido cuya direccion cambia con el tiempo. E: modo, boquillas, pulsos, charco, humo. |
| `Familia_RotorDownwash.cs` | 87 | Familia_RotorDownwash | Polvo en el suelo bajo un helicoptero. E: rotores, flujo, lobulos, pulsos, columna, hojas, aros, sellos. |
| `Familia_EstadoAturdido.cs` | 86 | Familia_EstadoAturdido | Estrellas sobre la cabeza. E: orbita (modo), estrellas, estela (cinta), suelo (mareo en el piso). |
| `Familia_ImpactoMadera.cs` | 86 | Familia_ImpactoMadera | Disparo contra madera: astillas largas que giran (cintas con trayectoria que voltea y mallas-astilla) y aserrin. E: form… |
| `Familia_IncendioLinea.cs` | 86 | Familia_IncendioLinea | Frente de incendio sobre el suelo. E: frente (linea|arco|cruz|cuna|doble|aro|zigzag), avance, humo, chispas, sello. En p… |
| `Familia_CampoGravitatorio.cs` | 85 | Familia_CampoGravitatorio | Punto de la orbita: t en 0..1 la recorre mientras se cierra hacia el centro (Alto). |
| `Familia_Silenciador.cs` | 85 | Familia_Silenciador | La normal es el eje del arma (+Y sale el disparo). Todo lento y frenado: humo contenido. E: perfil (tren|cono|embudo|bul… |
| `CaminableMil.cs` | 84 | CaminableMil | Distancia exacta, vista desde arriba, entre la huella de un objeto y lo caminable (los triangulos del NavMesh), sin depe… |
| `Familia_HojasCayendo.cs` | 84 | Familia_HojasCayendo | Hojas desde una copa. E: copa (disco|aro|rama|cono|gemelas|domo|hilera), viento (calma|rafaga|remolino|sacudon|torbellin… |
| `Materiales.cs` | 83 | Materiales | UN material para todas las piezas: una paleta generada por codigo (color, metal/suavidad y emision), elegida por UV. |
| `Familia_HumoColumna.cs` | 83 | Familia_HumoColumna | Columnas de humo: simples, gemelas, en corona o trenzadas. E: forma (disposicion), columnas, pulsos. En el paso "hc_*": … |
| `Medicion.cs` | 83 | Medicion | Corre una ficha con semilla fija y saca las muestras en t = 10 %, 40 % y 80 % de su duracion. |
| `Familia_EstadoCongelado.cs` | 81 | Familia_EstadoCongelado | Cristal i: x, y, z, alto, ancho, giro (grados), inclinacion (grados), retardo. |
| `Familia_HumoTactico.cs` | 81 | Familia_HumoTactico | Nube de cobertura con forma. E: forma, capas (pisos). Las posiciones salen del patron "ht_<forma>". En el paso: Radio = … |
| `Familia_MuroDePiedra.cs` | 81 | Familia_MuroDePiedra | Bloque i de la disposicion: x, z, alto, ancho, retardo, giro (grados), inclinacion (grados). |
| `Familia_PolvoDeRuedas.cs` | 81 | Familia_PolvoDeRuedas | Estelas de las ruedas traseras; avanza hacia +Z. E: ejes, estela, piedras, huellas, pulsos, extra. |
| `FabricaDePiezas.cs` | 78 | FabricaDePiezas | Crea, recicla y conecta con el juego. |
| `Familia_AbrirCofre.cs` | 78 | Familia_AbrirCofre | Apertura de cofre: haz y confeti segun rareza. E: confeti (nada|fuente|canones|lluvia|espiral|corona|abanico|cascada), h… |
| `Familia_EstadoPotenciado.cs` | 78 | Familia_EstadoPotenciado | Flechas y cintas que ascienden. E: modo de cinta, cintas, flechas (cheurones), disposicion de flechas, sello, anillo. |
| `GaleriaGeo.cs` | 77 | GaleriaGeo | Galería navegable: una fila por familia. WASD mueve, Q/E baja y sube, botón derecho mira, RePág/AvPág salta de familia. |
| `Familia_Chimenea.cs` | 77 | Familia_Chimenea | Chimeneas con bocanadas pulsadas. E: forma (tipo de bocanada), bocas, pulsos. En el paso "ch_*": Lados = boca, Alto = al… |
| `Familia_RemolinoDeHojas.cs` | 77 | Familia_RemolinoDeHojas | Vortice vegetal: hojas que nacen sobre una superficie de giro, cintas de viento y polen. E: forma, vueltas, cintas, mall… |
| `Familia_Invocacion.cs` | 75 | Familia_Invocacion | Silueta: segmentos (x0,y0,z0, x1,y1,z1, grosor) de cada criatura. |
| `EnganchesMil.cs` | 74 | EnganchesMil | Cablea eventos de SP.Vfx a efectos "mil". Encendido de fabrica al jugar (SP.Mil.Juego.ContenidoMil: opcion de CONTENIDO … |
| `CapturasMilJuego.cs` | 73 | CapturasMilJuego | Fotos antes/despues de cada nivel vestido (con Xvfb): XVFB=1 Tools/Linux/unity_cola.sh fotos -executeMethod SP.EditorToo… |
| `ChecksCoherencia.MilPico.cs` | 73 | ChecksCoherencia | El primer efecto del catalogo no puede trabar el juego: con la precarga hecha, el peor cuadro de la primera vez de cada … |
| `VehiculoMil.cs` | 73 | VehiculoMil | Configura Vehicle + VehicleMotor (+ TurretWeapon) del juego con los datos de la ficha: se aborda y se maneja como los ex… |
| `Familia_ImpactoConcreto.cs` | 73 | Familia_ImpactoConcreto | Disparo contra hormigon: cascotes en abanico, polvo aplastado contra la pared (plano XZ) y marca de grieta. E: forma (co… |
| `Familia_ImpactoTierra.cs` | 73 | Familia_ImpactoTierra | Proyectil que se clava en tierra: surtidor vertical de terrones y embudo de polvo que se abre. E: forma (disposicion del… |
| `Familia_NieblaRastrera.cs` | 73 | Familia_NieblaRastrera | Bancos bajos en formas. E: modo (planta del banco y como se mueve), bancos, jirones. |
| `PoligonoDePiezas.cs` | 72 | PoligonoDePiezas | Poligono jugable de piezas (Configuraciones > CONTENIDO > POLIGONO DE PIEZAS, o -poligonomil): en la escena de pruebas, … |
| `Familia_ImpactoArena.cs` | 71 | Familia_ImpactoArena | Disparo en arena: penacho de granos en cono que sube y vuelve a caer, con anillos bajos pegados al suelo. E: forma (dibu… |
| `Familia_Luciernagas.cs` | 71 | Familia_Luciernagas | Luces vagando. E: volumen (nube|alfombra|columna|esfera|corro|gemelos|sendero|helice), vuelo (deriva|sube|gira|reune|huy… |
| `Familia_RocaSuelta.cs` | 70 | Familia_RocaSuelta | Afloramiento de rocas. E: disposicion (bloque|pila|cresta|circulo|aguja), satelites (0..5), suelo (nada|musgo|cascajo) |
| `FabricaGeo.cs` | 69 | PiezaGeo, FabricaGeo | Crea y recicla geometrías por id. |
| `GaleriaMilPiezas.cs` | 69 | GaleriaMilPiezas | Galeria (poligono de tiro, pista y sala de mecanismos) y 20 piezas en una COPIA de un nivel existente. No edita escenas … |
| `DecoradorMil.cs` | 67 | DecoradorMil | Viste una zona con geometría del catálogo sin pisar el NavMesh ni lo que ya está (las rutas quedan intactas). |
| `Familia_ImpactoCarne.cs` | 67 | Familia_ImpactoCarne | Impacto en un cuerpo: salpicadura corta, direccional y discreta (pocas gotas, sin luz ni brillo, menos de 1 s). E: forma… |
| `Familia_NovaDeHielo.cs` | 67 | Familia_NovaDeHielo | Onda de frio: pinchos dispuestos en corona (u otra figura), copos y escarcha. E: patron, puntas, oleadas, malla, copos, … |
| `GaleriaMilFxDemo.cs` | 66 | GaleriaMilFxDemo | Escena SC_GaleriaMilFx: navegar por grupo, familia y efecto; repetir o pasar en automatico. |
| `Familia_ExplosionRacimo.cs` | 66 | Familia_ExplosionRacimo | Submuniciones: salen en parabola desde la carga madre y revientan al caer. E: modo, cargas, estelas. |
| `AtlasMilGeo.cs` | 65 | AtlasMilGeo | Renderiza cada id contado en una celda (vista 3/4, misma luz). Requiere XVFB=1. Deja PNG por id en Logs/mil_geo_celdas/;… |
| `Familia_SacosTerreros.cs` | 64 | Familia_SacosTerreros | Parapeto de bolsas trabadas. E: planta (recta|curva|ele), hileras, por (bolsas por hilera), remate (nada|estacas|chapa|t… |
| `Familia_EstadoQuemado.cs` | 64 | Familia_EstadoQuemado | — |
| `HornoDePiezas.cs` | 61 | HornoDePiezas | Genera Resources/Mil/Prefabs/p/<id>.prefab: raiz con la vista (arma la malla al habilitarse) y el controlador de su clas… |
| `Familia_CombustionResidual.cs` | 61 | Familia_CombustionResidual | Charco que sigue ardiendo con lenguas pequenas. E: forma (disposicion de las lenguas), lenguas, pulsos. En el paso "cr_*… |
| `Familia_GranadaHumo.cs` | 61 | Familia_GranadaHumo | Bote que rocia humo por sus venteos. E: forma (coreografia), venteos, pulsos. En el paso "gh_*": Lados = venteos, Veloci… |
| `LienzoNucleo.cs` | 61 | LienzoNucleo | El lienzo en juego: lo base va a VfxNucleo; lo nuevo, a NucleoMil. |
| `PrecargaMil.cs` | 59 | PrecargaMil | Lo caro de los catalogos se hace al arrancar y al cargar cada nivel, no en medio de la pelea: leer el catalogo de efecto… |
| `Conteo.cs` | 58 | Conteo | Cuenta lo que vale (plan, seccion 3): firma unica, forma o comportamiento distinto de TODOS los anteriores y calidad en … |
| `Familia_EstadoEnvenenado.cs` | 56 | Familia_EstadoEnvenenado | — |
| `Familia_Hongo.cs` | 53 | Familia_Hongo | PILOTO: detonacion con columna y sombrero. E: columna (pisos), corona (particulas del sombrero), lados, anillos, brasas. |
| `MecanismoDeVista.cs` | 52 | MecanismoDeVista | Mecanismo del decorado (porton, generador, grua, radar...): se mueve solo cuando hay alguien cerca. Es solo vista: sin c… |
| `Comportamiento.cs` | 52 | Comportamiento | Vector de comportamiento de una pieza (plan, seccion 3): dos piezas se confunden solo si la forma se confunde Y menos de… |
| `VarianteDeEfecto.cs` | 51 | VarianteDeEfecto | Que efecto de la familia usa cada clave del juego: siempre el mismo para la misma escena y clave, y distinto entre escen… |
| `Calidad.cs` | 50 | Calidad | Comprobaciones de calidad sobre el plano (las comparten el previsualizador y las pruebas MIL-PRE-*). |
| `FichaGeo.cs` | 49 | ClaseGeo, FichaGeo | Una geometría de entorno descrita solo con datos. Inmutable. |
| `FichaDePieza.cs` | 49 | ClaseDePieza, FichaDePieza | Ficha inmutable de una pieza. Fila: id|semilla|E:clave=valor;...|D:clave=valor;...|C:clave=valor;...|etiquetas |
| `Datos.cs` | 47 | DatosDeArma, DatosDeVehiculo, DatosDeInteraccion | Magnitudes de juego sacadas de la ficha (mismas unidades que WeaponCatalog.Spec). |
| `ContenidoMil.cs` | 46 | ContenidoMil | Los dos interruptores de los catalogos Mil dentro del juego (Configuraciones > CONTENIDO). Encendidos de fabrica. Argume… |
| `TorretaMil.cs` | 41 | TorretaMil | Emplazamiento automatico: gira TurretPivot hacia el rival mas cercano dentro del alcance y dispara su ArmaMil. |
| `Familia_RunaDeArea.cs` | 41 | Familia_RunaDeArea | PILOTO: habilidad de area con sello, columnas y cintas. E: puntas, columnas, giro (vueltas), malla, anillos. |
| `RegistroDeFamilias.cs` | 38 | RegistroDeFamilias | Familias descubiertas por reflexion: no hay registro central que editar. |
| `PaletaGeo.cs` | 37 | PaletaGeo, Tono | Las 32 claves de material compartidas de la sesión (guerra nocturna: tonos apagados, pocos acentos). |
| `Familia_ImpactoMetal.cs` | 33 | Familia_ImpactoMetal | PILOTO y plantilla: chispazo contra chapa. E: brazos (abanicos de chispas), patron, onda (0/1), esquirlas. |
| `LienzoFx.cs` | 33 | PedidoFx, ILienzoFx | Vista de los efectos "mil". Nada aqui conoce al controlador ni al juego. La matematica de reparto usa solo codigo admini… |
| `PaletaFx.cs` | 33 | PaletaFx | Clave de paleta -> color. Las fichas nunca guardan colores, solo claves. |
| `MedicionEstable.cs` | 32 | MedicionEstable | Tiempos de las pruebas MIL-*-COSTO sin depender de como quedo la maquina: la misma muestra y el mismo tope, con calentam… |
| `FuenteDeFichas.cs` | 31 | FuenteDeFichas | Entrega al modelo el texto de Resources/Mil/Prefabs (el modelo no puede tocar el motor). |
| `ModeloMil.cs` | 28 | IFichaMil, ICatalogo, FamiliaMilAttribute | — |
| `VestidorDeZona.cs` | 25 | VestidorDeZona | Se coloca en una copia de nivel: al cargar viste las zonas libres sin tocar el NavMesh. |
| `FuenteDeFichas.cs` | 24 | FuenteDeFichas | Le dice al catálogo (Modelo) de dónde sale el texto. |
| `FuenteDeRecursos.cs` | 17 | FuenteDeRecursos | Los textos salen de Resources/Mil/Vfx. |
| `ContratosMil.cs` | 15 | IVistaMil, IFabricaMil | — |
| `FamiliaFx.Juego.cs` | 15 | IReproductorFx, FamiliaFx | fase: 0..1 dentro de la Duracion del paso; se llama una vez por tajada (ver FamiliaFx.Tajadas). |

## Mision — 15 scripts, 3,780 lineas

> La partida: objetivos, oleadas, rehen, helicoptero, cinematica final.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `MisionDirector.cs` | 1065 | FaseDeMision, MisionDirector, Carril | MISION DE RESCATE (partida principal). 1. INFILTRAR   avanzar entre las lineas enemigas hasta el CENTRO (la plaza de la … |
| `Helicoptero.cs` | 660 | Helicoptero, EstadoDePivote | El helicoptero de extraccion (geometria P_Veh_Heli del arte): helices que giran, disco de desenfoque a tope de vueltas, … |
| `CinematicaDeIntro.cs` | 397 | CinematicaDeIntro | Cinematica de APERTURA: pedido explicito ("una simple cinematica donde muestra primero donde apareces, luego a donde deb… |
| `CinematicaDeVictoria.cs` | 344 | CinematicaDeVictoria | Cinematica de victoria: la escuadra y el civil suben al helicoptero, este despega en una nube de polvo y huye hacia el o… |
| `EstadisticasDeMision.cs` | 254 | EstadisticasDeMision, Fila | Bug #064: "quiero que diga con cuantos termine vivos y metricas de cuantos eliminaron mis aliados y cuantas muertes tuve… |
| `MisionHud.cs` | 240 | MisionHud | Cartel de la mision (arriba al centro, debajo de "ENEMIGOS · ESCUADRA"): capitulo, objetivo con su distancia o su tempor… |
| `PivoteMetralleta.cs` | 178 | PivoteMetralleta, CasquillosDeMetralleta | Bug #076: la ametralladora del helicoptero ya no es decorativa ni fija. Hay una por lado (puerta izquierda y derecha), c… |
| `TripulacionDelHeli.cs` | 178 | TripulacionDelHeli, PoseSentada | Bug #076: los que viajan en el helicoptero se ven por las puertas abiertas. Dos artilleros (uno por ametralladora, giran… |
| `EstadoDePartida.cs` | 131 | CausaDeDerrota, EstadoDePartida | Ronda 11 (puntos 1 y 20). Antes la derrota se decidia UNA sola vez, en la corrutina de muerte del soldado poseido, asi q… |
| `CinematicaIntroPath.cs` | 104 | CinematicaIntroPath | Camino de la camara de la cinematica de apertura: una lista ORDENADA de CinematicaWaypoint, hijos directos de este mismo… |
| `ChecksCoherencia.CivilTrabado.cs` | 66 | ChecksCoherencia | n1 de la campana se perdia a veces en la fase Escapar: el civil rescatado quedaba parado contra un objeto y nadie lo mov… |
| `AntenaDeRadio.cs` | 54 | AntenaDeRadio | La antena de radio del fortin: objetivo OPCIONAL que cambia el final de la partida. Mientras siga en pie, el enemigo pid… |
| `VigiaDeRezago.cs` | 53 | VigiaDeRezago | El que tiene que seguir al jugador y no avanza. Defecto real visto jugando la campana (n1, fase Escapar): el civil resca… |
| `MarcadorDeAparicion.cs` | 29 | MarcadorDeAparicion | Marcador puramente visual (Gizmos, sin Renderer/Collider: cero costo e invisible en Game view/build) que queda en el pun… |
| `CinematicaWaypoint.cs` | 27 | CinematicaWaypoint | Un punto de camara de la cinematica de apertura (ver CinematicaIntroPath/CinematicaDeIntro). Pedido explicito: "cada emp… |

## Moba — 20 scripts, 5,188 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `SimMoba.cs` | 771 | SimMoba, Anotacion | La partida entera sin escena, fisica ni reloj de Unity: se le da un paso de tiempo y emite eventos que la vista dibuja. … |
| `VistaMoba.cs` | 637 | VistaMoba, Cuerpo, Fx | El dibujo del mundo, todo por codigo: terreno pintado, muros de roca y arboles, y un cuerpo por unidad. No decide nada. |
| `HudMoba.cs` | 526 | HudMoba, Barra | uGUI por codigo: seleccion de heroe, marcador, barras sobre las unidades, habilidades, tienda, minimapa, pausa y final. |
| `ChecksCoherencia.Moba.cs` | 466 | ChecksCoherencia | Varias partidas a la vez (la simulacion no usa nada del Editor). El resultado de cada una no depende del orden. |
| `BotMoba.cs` | 394 | BotMoba | Cerebro de un heroe: lee hechos de la partida, elige la meta mas urgente, arma el plan con el planificador GOAP del jueg… |
| `JuegoMoba.cs` | 355 | JuegoMoba | Conduce el modo MOBA: seleccion de heroe, entrada, camara, sonido y la simulacion. Sin red y sin los sistemas de la camp… |
| `JuegoMoba.Red.cs` | 295 | JuegoMoba, Op, M | MOBA en red sobre la capa comun. La simulacion es la misma en todas las maquinas (misma semilla, pasos fijos): por la re… |
| `SimMoba.Habilidades.cs` | 289 | SimMoba | punto: donde apunta. objetivo: opcional (si la forma necesita uno y no llega, se busca el mas cercano al punto). |
| `EntradaSimuladaMoba.cs` | 286 | EntradaSimuladaMoba | Solo con "-mobamanual <carpeta>": juega con raton y teclado virtuales, por el mismo Update y la misma interfaz que una p… |
| `MapaMoba.cs` | 214 | MapaMoba, Circulo, Trabajo | Playa de cargas de 150 m, simetrica: base Aurora abajo a la izquierda, base Ceniza arriba a la derecha, dos carriles (no… |
| `AutoPartidaMoba.cs` | 190 | AutoPartidaMoba | Solo con "-mobaauto <carpeta>": seis bots juegan una partida entera en Play, saca las capturas, escribe auto.txt y cierr… |
| `SimMoba.Cruce.cs` | 174 | FaseDeTren, SimMoba | Lo propio de este modo: el tren que parte el mapa con horario, el convoy que se disputa en las vias, los bultos que cort… |
| `DatosMoba.cs` | 144 | Bando, TipoDeUnidad, Dificultad | Una habilidad es datos sobre unas pocas formas; los numeros crecen con el rango (1..4, la definitiva 1..3). |
| `UnidadMoba.cs` | 131 | Orden, Unidad, Mejoras | Al reusar una unidad caida: todo como recien creada (TOT-MOBA-TOPE lo compara campo por campo). |
| `SimMoba.Reserva.cs` | 100 | SimMoba | Objetos de combate reservados al empezar la partida y reusados (R5): durante el juego no se crea nada. |
| `RotulosMoba.cs` | 50 | RotulosMoba | Todo texto que el HUD cambia durante la partida, ya armado: mostrarlo no pide memoria (presupuesto: 0 B por cuadro). Las… |
| `BuilderMoba.cs` | 45 | BuilderMoba | La escena del MOBA solo tiene sol, camara y el conductor: mapa, unidades e interfaz se arman por codigo al jugar. |
| `MuestraMoba.cs` | 42 | MuestraMoba | La muestra grande del MOBA, fuera del porton de coherencia: unity_cola.sh muestra -nographics -executeMethod SP.EditorTo… |
| `MenuMoba.cs` | 40 | MenuMoba | Boton "MOBA" del menu principal, en la columna derecha, dos filas debajo de JUGAR (la primera fila de la izquierda es de… |
| `NeutralesMoba.cs` | 39 | NeutralMoba, NeutralesMoba | Lo que la simulacion necesita saber de un neutral de campamento. Sin escena: el cuerpo se arma aparte (VistaMoba.CuerpoD… |

## Model — 5 scripts, 392 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaOutpostRules.cs` | 108 | CursadaSpot, CursadaPlacement, CursadaPatrolBlink | VFXFinal · cursada dentro del juego (G-D) · reglas puras (modelo) |
| `CursadaPassModel.cs` | 108 | CursadaPassModel | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaPassSettings.cs` | 66 | CursadaPassSettings | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaOutpostSettings.cs` | 61 | CursadaOutpostSettings | VFXFinal · cursada dentro del juego (G-D) · ajustes (modelo) |
| `CursadaPassMapping.cs` | 49 | CursadaPassMapping | VFXFinal · WP-28 · efectos de cursada (U-03) |

## Niveles — 18 scripts, 3,509 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `Nivel4_RefineriaEnLlamas.cs` | 722 | Nivel4_RefineriaEnLlamas, Reflector | N4 REFINERIA EN LLAMAS (plan 7.G): infiltrar en silencio, colocar cargas en 3 tanques (una fase por tanque; antes del te… |
| `PilotoDeNiveles.cs` | 587 | PilotoDeNiveles | Partida automatica sin graficos de los niveles 1 y 3-5 para medir duracion y tiempos muertos (A01, puntos 8 y 9). El sol… |
| `Nivel3_PuenteCortado.cs` | 536 | Nivel3_PuenteCortado | N3 PUENTE CORTADO (plan de coherencia 7.G). Fases: avanzar por el camino embarrado, romper la barricada, tomar el puesto… |
| `Nivel5_LaAntena.cs` | 426 | Nivel5_LaAntena | Director de N5 LA ANTENA (7.G). Fases: (1) valle bajo francotiradores, (2) silenciar 2 morteros, (3) subir y conectar la… |
| `DirectorDeNivelBase.cs` | 333 | DirectorDeNivelBase, Fase | Maquina de fases de un nivel nuevo. El director concreto solo declara sus fases en DefinirFases(). La derrota por escuad… |
| `ComposicionDeEnemigos.cs` | 180 | Especial, ZonaDeComposicion, ComposicionDeEnemigos | Fase Coherencia P3.10 (7.F-2): que enemigo especial entra, donde y cada cuantos refuerzos. Dos tablas: 1, 2, 3... y el n… |
| `Asalto.cs` | 114 | Asalto | Tramo de combate en un punto del mapa (A01, punto 9): oleadas que salen de a una, cada una cuando casi no queda nadie de… |
| `SondaDelCuchillo.cs` | 93 | SondaDelCuchillo | Sonda sin graficos del paso del cuchillo del tutorial (A01, punto 8): salta los pasos anteriores, NO mueve al jugador y … |
| `NivelHud.cs` | 86 | NivelHud | Guia permanente de N3-N5: cartel "OBJETIVO n/N · texto" (arriba a la izquierda), rombo con los metros (GuiaDeObjetivo) y… |
| `Oleadas.cs` | 84 | Oleada, Oleadas | Lanzador de oleadas, sin reloj propio (Tick(dt)). crear(oleada, numero) devuelve el soldado creado; numero es correlativ… |
| `FotoDeResultadoN2.cs` | 67 | FotoDeResultadoN2 | Pone la pantalla de victoria de la Operacion (NIVEL 2 COMPLETADO) a los pocos segundos de cargar y le saca una foto. XVF… |
| `PruebaDeSigiloN4.cs` | 59 | PruebaDeSigiloN4 | Prueba en modo juego (la IA no dispara en modo Editor, por eso no es una Coherencia): carga N4, no toca ningun control y… |
| `ZonaDeObjetivo.cs` | 50 | ZonaDeObjetivo | Zona circular de objetivo: quien esta dentro y cuanto hace que la escuadra la sostiene sin enemigos. |
| `ChecksCoherencia.N4Sigilo.cs` | 49 | ChecksCoherencia | Sigilo de N4 (A01: la alarma saltaba sola a los 3,4 s porque la escuadra abria fuego). |
| `CapturasDeSub10.cs` | 44 | Foto | Foto de la pantalla (mundo + interfaz) para revisar a ojo, con dispositivo grafico (XVFB=1). Los lienzos de pantalla se … |
| `PuntoDeControlDeNivel.cs` | 37 | PuntoDeControlDeNivel, Punto | Punto de control en memoria de N3-N5: la ultima fase empezada. Solo REINTENTAR (pantalla de derrota) lo usa. |
| `GuiaDeNivel.cs` | 30 | IGuiaDeNivel, GuiaDeNivel | Contrato generico de "objetivo actual" de los niveles nuevos: lo leen el piloto automatico (grabador) y el puente VFX si… |
| `DirectorDeZonaSimple.cs` | 12 | DirectorDeZonaSimple | Director de una sola fase (llegar a la zona final). Lo usa el plano provisorio de Dominio hasta que exista DominioDirect… |

## Operacion — 85 scripts, 21,421 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `OperacionDirector.Mando.cs` | 1492 | OperacionDirector, OleadaDelMando, Vacio | Fase 5 (RESISTIR), WP10 (#101): "DIRIGIR LA DEFENSA DESDE LA RADIO". El objetivo solo se gana coordinando desde la vista… |
| `OperacionDirector.cs` | 868 | FaseOperacion, PuestoDeVoladura, OleadaDeReserva | WP9a (#082/#097): un puesto de la muralla de contencion = un bunker con su punto de carga. El "Asalto" coloca la carga, … |
| `OperacionDirector.Mansion.cs` | 749 | OperacionDirector, EtapaDeLaMansion, SpawnMansion | Objetivo 5 rediseñado: LA MANSION. Reemplaza la defensa de los cuatro flancos (mando tactico + helicoptero que aterriza)… |
| `OperacionDirector.Huida.cs` | 718 | OperacionDirector | Fase 4 (HUIR): subir al tanque, trayecto de 60 s con camionetas perseguidoras, llegada en calma y destruccion del tanque… |
| `HelicopteroEnemigo.cs` | 690 | HelicopteroEnemigo, Fase, Estado | WP9b (#097/#073): el helicoptero enemigo HALCON de la carrera. NO es el Helicoptero de la extraccion (ese tiene un singl… |
| `CinematicaDeRapel.cs` | 642 | CinematicaDeRapel, Rapelista, PoseDeRapel | P9 (#123): cinematica de APERTURA de la Operacion Cuartel (~12,5 s): el helicoptero entra de frente a la camara, frena y… |
| `PerroEnemigo.cs` | 530 | PerroEnemigo, Fase, NavMeshPathCache | Pedido 2026-11-13: "un perro que venga saltando a gran velocidad y ataque; su ladrido real y su caminata". Es un soldado… |
| `OperacionDirector.Jefe.cs` | 525 | SubfaseHuida, OperacionDirector | Subfases del objetivo 4 (HUIR). WP9b (#097 parte 2): el tanque ya no espera con las puertas abiertas; es un JEFE que hay… |
| `EnemigoPesado.cs` | 489 | EnemigoPesado, Fase | Pedido 2026-11-07: "nuevo enemigo pesado y gordo con una minigun, 4 veces mas vida; ve al enemigo, se estaciona 2 segund… |
| `CargaExplosiva.cs` | 483 | CargaExplosiva, Estado | WP9a (#082, #084): punto de carga de un puesto de la muralla. SOLO el ASALTO la coloca (mantener [E] 3,5 s a menos de 2,… |
| `OperacionDirector.Centro.cs` | 466 | OperacionDirector | Fase 3 (CENTRO DE DATOS): hackeo de 30 s con oleadas y camionetas de asalto. Activar()/InstanciarCamioneta() tambien los… |
| `CinematicaDeOperacion.cs` | 465 | CinematicaDeOperacion, Clave | Cinematica INICIAL de la Operacion Cuartel (rediseno): UNA SOLA CAMARA que recorre todo el nivel sin cortes, de principi… |
| `OperacionHud.cs` | 459 | OperacionHud | Cartel de la Operacion Cuartel: capitulo + objetivo (arriba a la izquierda), temporizador grande al centro, barra de pro… |
| `OperacionDirector.TomaFinal.cs` | 458 | OperacionDirector | Bug #077: toma final de la extraccion. En vez de planos aereos y un fundido a negro, la camara salta al piso (1,2 m), de… |
| `OperacionDirector.Resistir.cs` | 430 | OperacionDirector | Fase 5 (RESISTIR): coberturas de la plaza, refuerzos y oleadas de la ciudad, llegada del helicoptero. |
| `TanqueJefe.cs` | 424 | TanqueJefe, Estado | WP9b (#097): el BLINDADO GOLIAT, jefe del objetivo 4. Es el tanque de la fuga en manos enemigas (bando Enemy, Driver + P… |
| `OperacionDirector.Extraer.cs` | 420 | OperacionDirector | Fase 6 (EXTRAER): subida al helicoptero, cinematica de salida, fundido y victoria. |
| `OperacionTerminal.cs` | 404 | OperacionTerminal | Punto de interaccion de la Operacion Cuartel: el panel de cada puesto de control (se mantiene [E] y SOLO lo puede hacer … |
| `ReflectorVigia.cs` | 400 | ReflectorVigia | WP8 (#078): reflector de vigilancia del cuartel. Torre de 6 m con un operador (soldado enemigo en la plataforma) y una l… |
| `OperacionDirector.Final.cs` | 389 | OperacionDirector | WP9b-2 (#097 / #073): la carrera (emboscadas del canadon, helicoptero Halcon) y la cinematica final en camara lenta. |
| `PartidaDeResistir.cs` | 367 | PartidaDeResistir | Juega el objetivo 5 (RESISTIR: la mansion) y la extraccion en modo Play, sin jugador, para medir si la fase se completa … |
| `OperacionDirector.Puestos.cs` | 350 | OperacionDirector | Fase 2 (PUESTOS, WP9a #082/#097): MURALLA DE CONTENCION. Una sola capa transversal (z -170) con dos bunkers en los flanc… |
| `AnilloDeSubida.cs` | 330 | AnilloDeSubida | Bug #111 + Ronda 17 (plan 2.11): el anillo del piso que marca "aca se sube". Hoy son TRES aros bajo el objetivo (el tanq… |
| `OperacionDirector.Extraer.Cobertura.cs` | 303 | OperacionDirector | Fase 6 (EXTRAER), #127: el helicoptero llega y se queda en ESTACIONARIO sobre la zona de aterrizaje, cubriendo con fuego… |
| `FrancotiradorEnTorre.cs` | 288 | TiradorDeTorre, FrancotiradorEnTorre, Fase | WP8 (#078): tiradores fijos de las torres del cuartel. Son soldados enemigos comunes (con vida, cuerpo y baja) subidos a… |
| `OperacionDirector.Compuertas.cs` | 279 | OperacionDirector, CompuertaDeTorre | Bug #013 (build, "no deberian poder bajar una vez que suben de piso y no deberian poder subir si faltan enemigos"): las … |
| `TorreDestruible.cs` | 269 | TorreDestruible, Tipo, VuelcoDeTorre | WP8 (#078): torre del cuartel con alguien arriba (francotirador de 12 m o torreta vigia de 5 m). Va en la RAIZ de la tor… |
| `OperacionAuto.cs` | 268 | OperacionAuto, Tactica | CAMIONETA enemiga con metralleta que persigue al tanque por la ruta de escape (los enemigos manejan camionetas, el jugad… |
| `CineDeHuida.cs` | 258 | CineDeHuida | WP9b (#097): lienzo y bloqueo compartidos por las dos cinematicas de la huida (la toma del jefe y la cinematica final). … |
| `ReparacionDeTanque.cs` | 237 | ReparacionDeTanque | WP9b (#097): H2 de la huida. Kes (el Flanqueador) dice "¡Puedo repararlo, cubrime!", recibe una orden forzada de ir al t… |
| `OperacionDirector.Plaza.cs` | 234 | OperacionDirector | Bug #295 ("rediseno de la defensa de la plaza"): UN solo puesto, la plaza. Un civil al centro al que hay que proteger, l… |
| `SectorDeDefensa.cs` | 228 | SectorDeDefensa, Estado, PuntoDeCobertura | WP10 (#101): un SECTOR de la defensa de la ciudad. Anillo amarillo de 9 m de radio en el piso (se lee desde la vista tac… |
| `AnilloDeAviso.cs` | 226 | AnilloDeAviso | WP9b (#097): telegrafia de impacto en el piso, reutilizable (cañonazo del jefe, cohetes del helicoptero). Un circulo roj… |
| `HeliDeDescarga.cs` | 223 | HeliDeDescarga, Fase | Pedido 2026-11-07 ("los portones de la zona del tanque aparecen de la nada: quiero que sean helicopteros que sueltan ene… |
| `GuiaDeObjetivo.cs` | 222 | GuiaDeObjetivo | Bug #105: guia de "que hago ahora" en las fases 1 a 4 (cuartel, muralla, centro de datos, patio/tanque). Une tres ayudas… |
| `EnemigoEscudero.cs` | 216 | LiberarMaterialesAlDestruirse, EnemigoEscudero | Pedido 2026-11-13: "un enemigo que tiene un escudo y dispara detras del escudo con una pistola; que demore en girar; si … |
| `ReaccionAlDano.cs` | 215 | ReaccionAlDano, Pendiente | R17 (pedidos 2 y 15: "IA de enemigos que vengan a atacar despues de atacar" / "ataque de enemigos cuando reciben dano").… |
| `UmbralDelBlindado.cs` | 214 | UmbralDelBlindado | Ronda 19 (plan R19 v2, punto 8-A, tarea E3): la MARCA VISIBLE del umbral que dispara la pelea contra el BLINDADO. Antes … |
| `DefensaDelCentro.cs` | 210 | DefensaDelCentro, TorretaDeDefensa | Bug #272: "quiero que haya equipo de torretas para defender este puesto y que los enemigos vengan en helicopteros; los h… |
| `OperacionDirector.Azotea.cs` | 210 | OperacionDirector | Fin del objetivo 5: RESISTIR EN LA AZOTEA hasta que llegue el helicoptero de rescate. Al liberar a los milicianos y subi… |
| `OperacionDirector.TerminalDeCeldas.cs` | 204 | OperacionDirector | Pedido 2026-11-07: "en la parte de celdas falta una computadora para interactuar, con su rombo bien notorio y claro, con… |
| `OperacionAuto.Efectos.cs` | 198 | OperacionAuto | Bug #056 / #058: la camioneta enemiga se tiene que SENTIR. #058 "que los giros de las curvas no sean tan bruscos, que te… |
| `EmboscadaDeCohetes.cs` | 192 | CoheteDeAviso, EmboscadaDeCohetes | WP9b (#097/#073): cohete LENTO con aviso en el piso, comun a las emboscadas del canadon y al helicoptero Halcon. Al lanz… |
| `ArbustoRodante.cs` | 186 | SectorDeRuta, ArbustoRodante, CoordinadorDeRodantes | Ronda 13 T14: ambientacion de desierto. El "sector Ruta" es la franja de la autopista del tanque (a SectorDeRuta.Margen … |
| `Atrincherar.cs` | 180 | Atrincherar | Bug #042: "estaria bueno que los enemigos esten cubiertos, asi daria mas la ilusion de guerra". Los guardias del cuartel… |
| `OperacionDirector.Guardado.cs` | 175 | OperacionDirector | P10 (#120): guardar partida. El autoguardado se programa al empezar cada objetivo y al terminar cada cinematica (apertur… |
| `RampaCaminable.cs` | 171 | RampaCaminable | WP10 (#101): la rampa del campanario. El motor de los soldados camina en plano (la altura solo cambia con saltos, trepas… |
| `CivilesDeAmbiente.cs` | 167 | CivilesDeAmbiente, Ruta, Figura | Gente y autos DECORATIVOS de la ciudad de cubos (OperacionBuilder.CiudadDeCubos): civiles-cubo que caminan por las vered… |
| `GuiaDeMando.cs` | 147 | GuiaDeMando | P7 (#114): guia del tutorial del mando tactico (objetivo 5, "Aca me perdi: falta mas instrucciones o punteado del piso")… |
| `MandoTactico.cs` | 147 | MandoTactico | WP10 (#101): estado y reglas del objetivo 5, "DIRIGIR LA DEFENSA DESDE LA RADIO". El director (OperacionDirector.Mando.c… |
| `SondaDeCarga.cs` | 145 | SondaDeCarga | Sonda del objetivo 2: manda al ASALTO a la carga del porton blindado (como [Q]) y comprueba que la coloca. Tools/Linux/u… |
| `OperacionDirector.Infiltrar.cs` | 144 | OperacionDirector | Fase 1 (INFILTRAR): cuartel militar. Hundir() lo comparten el porton y las barreras de los puestos. |
| `VozDeCinematica.cs` | 144 | VozDeCinematica, Linea, DialogoView | Voz del COMANDANTE en las cinematicas de apertura (sobrevuelo + rapel). Cada linea es un clip aparte en Resources/Audio/… |
| `LucesPorNivel.cs` | 133 | LucesPorNivel | A01, punto 10: abre cada nivel en Play CON GRAFICOS y cuenta el aviso de URP "visible additional lights ... exceeds". XV… |
| `OperacionDirector.Composicion.cs` | 132 | OperacionDirector | Fase Coherencia P3.10: enemigos especiales de la Operacion. Los fijos salen una vez por fase sobre el camino de la escua… |
| `PlantasDeLaMansion.cs` | 132 | PlantasDeLaMansion | Bug #336 ("aqui deberia recortarse y ver la planta en la q estan mis soldados principales"): con la camara por encima de… |
| `PolvoDelDesierto.cs` | 132 | PolvoDelDesierto | Ronda 13 T14: polvo del desierto. Un ParticleSystem en espacio mundo que sigue a la camara (maximo 150 particulas, alfa … |
| `AmbientacionDeRuta.cs` | 131 | AmbientacionDeRuta | Bug #006 (Sheets, Huir): "acomodar ruta (darle sentido al nivel a traves de ambientacion)". La ruta de escape del tanque… |
| `MenuDeTrampas.cs` | 130 | MenuDeTrampas | Bug #147 ("quiero modo cheat para cambiar entre momentos, saltearme escenas o ir a una parte ya avanzada"): [F10] abre u… |
| `MansionGeometria.cs` | 121 | MansionGeometria, Torre | La mansion de la ciudad (rediseno de Resistir): una sola cascara de 52 x 40 m con tres pisos de 6,5 m de alto y azotea. … |
| `VentanaDeAntitanque.cs` | 119 | VentanaDeAntitanque | Bug #24 (14/12): "quiero que al iniciar esta escena se cambie al soldado de antitanque y aparezca una ventana que diga q… |
| `EmplazamientoDeTorreta.cs` | 116 | EmplazamientoDeTorreta | Bug #171 ("quiero efecto de circulos vibrantes sobre estas torretas y que tengan sacos de arena"): se agrega en tiempo d… |
| `CazaDeEnemigos.cs` | 113 | CazaDeEnemigos | Bugs #17, #20 y #21: "los enemigos no se mueven / no vienen a atacarme, estan inmoviles. Falta trigger y destino fijado"… |
| `EnemigoFrancotirador.cs` | 113 | EnemigoFrancotirador | Bug #381 (2026-11-08: "quiero q haya flancotiradores"). Soldado enemigo que ve a su objetivo a mas de 20 m se planta, lo… |
| `OperacionTextoMundo.cs` | 105 | OperacionTextoMundo | Los carteles del nivel son TextMesh. Con la fuente integrada el shader de texto (GUI/Text Shader) ignora la profundidad … |
| `BlockoutObjetivo.cs` | 97 | BlockoutObjetivo, Modo | Objetivo cumplible de las escenas de blockout (SC_Blockout_01..05). Sin el, la unica forma de ganar era matar a TODOS lo… |
| `PortonBlindadoAnimado.cs` | 97 | PortonBlindadoAnimado | Bug #309 ("cambia la puerta, mejor geometria, animacion de que se abre o rompe y cinematica de 4 segundos"): el arte del… |
| `GeneradorDelCuartel.cs` | 96 | GeneradorDelCuartel | Etapa C del rediseño del cuartel (referencia: Bruneval): el objetivo 1 ya no es "derribar torretas" sino CORTAR LA ENERG… |
| `OperacionDirector.Despliegue.cs` | 82 | OperacionDirector | Bug #321: durante la fuga en el tanque llegan helicopteros enemigos que se paran sobre la ruta, bajan soldados por cuerd… |
| `PresupuestoDeLuces.cs` | 74 | PresupuestoDeLuces | A01, punto 10: con OpenGL (Linux) o movil URP admite 32 luces por camara y avisa si hay mas a la vista; con Direct3D (Wi… |
| `PortonDeMansion.cs` | 69 | PortonDeMansion, AjustarObstaculo | Hoja del porton: se desliza hacia un costado cuando el director abre la entrada (con collider mientras esta cerrada). |
| `OperacionAuto.Tanque.cs` | 66 | OperacionAuto | Bug #378 (2026-11-08: "quiero ver los disparos de los vehiculos enemigos y quiero q haya tanques enemigos tambien con ot… |
| `ArtilleroDeTorreta.cs` | 64 | ArtilleroDeTorreta | Una MonoBehaviour que se agrega a la escena desde el builder debe vivir en un archivo con su mismo nombre: si no, el pla… |
| `EntradaDeReserva.cs` | 64 | EntradaDeReserva | Las reservas aparecian en suelo abierto, sin ningun acceso (bug 12). Al activarse una reserva se levanta, una sola vez p… |
| `JuegoDeLuces.cs` | 57 | JuegoDeLuces, Modo | Animacion de luces y de piezas luminosas de la ciudad (reflectores que barren el cielo, fuente con colores, antorchas, b… |
| `SondaDeFauna.cs` | 54 | SondaDeFauna | A12-04: cuantos animales puebla de verdad la Operacion (SC_Operacion y sus escenas aditivas), a los 30 s de Play. Tools/… |
| `OperacionDirector.Mitad.cs` | 48 | OperacionDirector | Pedido (2026-12-18): "baja a la mitad de enemigos al comienzo, antes de subirte al tanque: esta demasiado dificil". Todo… |
| `FrancotiradorDeAzotea.cs` | 43 | FrancotiradorDeAzotea | Bug #295: francotiradores que aparecen de a uno en las azoteas de las casas que rodean la plaza. Son el mismo tirador de… |
| `EscaleraTrepable.cs` | 39 | EscaleraTrepable | Bug #141 ("bug de escalera"): la escalera de la torreta de artilleria era solo decorado (aparecia el icono de trepar y n… |
| `ChecksCoherencia.OperacionLuces.cs` | 35 | ChecksCoherencia | COH-NIV-OP-02 (A01, punto 10): el presupuesto deja las luces mas cercanas y apaga solo las que sobran. |
| `ChecksCoherencia.OperacionNavegacion.cs` | 31 | ChecksCoherencia | COH-NIV-OP-01 (A01, punto 3): despues de teletransportar un soldado (rescates de la mansion) la altura del agent sigue s… |
| `UiDeInteraccion.cs` | 22 | UiDeInteraccion | R15 ("apagar UI segun corresponda para interacciones: revivir, explotar cosas"): mientras el jugador mantiene [E] para r… |
| `PuntoDebilDelHalcon.cs` | 20 | PuntoDebilDelHalcon | Bug #033 (2026-12-14): el HALCON de la azotea tiene 3 estados. En "Recargando" queda quieto y se le iluminan los LATERAL… |
| `RotuloQueMira.cs` | 20 | RotuloQueMira | Rotulo de texto en el mundo (TextMesh) que gira solo sobre Y para leerse siempre del lado de la camara: el del generador… |
| `OperacionDirector.Volver.cs` | 18 | OperacionDirector | Ronda 13 T10: la Operacion le da al unico cartel «DEBES VOLVER A LA GUERRA» (CartelVolverView) lo que necesita. El estad… |

## Otros — 1174 scripts, 163,106 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `ArchitectureTests.cs` | 2389 | ArchitectureTests, TextRule, AsmdefFile | VFXFinal · WP-11 · contrato v1 · Fase 2 SP (assemblies del juego, Integration/SP, catálogo v2): WP-10 · contrato v2-SP |
| `ArchitectureTests.Integracion.cs` | 1375 | ArchitectureTests | VFXFinal · WP-10 · contrato v2-SP |
| `ShEl01_OutlineAcceptanceTests.cs` | 1372 | ShEl01_OutlineAcceptanceTests, Shots, Ring | VFXFinal · WP-P2 · contrato v2-SP · origen INT-4 (contrato v1) |
| `ForjasPurasTests.cs` | 1280 | ForjasGeometria2DTests, ForjasMallasPurasTests, ForjasAudioTests | VFXFinal · WP-16c · contrato v1 Tests de la matemática pura de las forjas (geometría 2D y 3D, mallas crudas, escritor WA… |
| `SeedTests.cs` | 1039 | SeedTests, PlanRow, ChecksDto | VFXFinal · WP-12 · contrato v1 |
| `ShowcaseCaptureTests.cs` | 864 | ShowcaseCaptureTests, MainCameraAutoRender, LoopWait | / <summary> / Capturas del showcase (plan 14.4, anexo D C5): por estación, neutro (0,2 s), héroe (<c>captureAtSeconds</c… |
| `Ps01_ExplosionBombardeoView.cs` | 852 | Ps01_ExplosionBombardeoView, Ps01_BurstPlan, Ps01_Timeline | / <summary> / Vista de la explosión de bombardeo (PS-01). La misma clase cumple dos papeles (la rebanada sólo tiene como… |
| `Ec02_GranadaIncendiariaTests.cs` | 777 | Ec02_GranadaIncendiariaTests, Recorder, Anchors | VFXFinal · A9 · contrato v1 |
| `ShowcaseSmokeProbe.cs` | 767 | ShowcaseSmokeProbe, PerfEntry, PerfReport | VFXFinal · INT-4 · contrato v1 · WP-27: 39 estaciones (filas 7 y 8 de logro) |
| `Ex03_ImpactosBalaView.cs` | 748 | Ex03_ImpactosBalaView, Ex03_BurstPlan, Ex03_Timeline | / <summary> / Vista de impactos de bala (EX-03). La misma clase cumple dos papeles (como PS-01 y PS-04): / <list type="b… |
| `StationRoot.cs` | 736 | StationRoot | VFXFinal · WP-18 · contrato v1 |
| `Lg10_VictoriaView.cs` | 729 | Lg10_VictoriaView | VFXFinal · WP-24 · contrato v2-SP |
| `Ex03_ImpactosBalaTests.cs` | 720 | Ex03_ImpactosBalaTests, UnityChecks, SphereWorld | VFXFinal · A6 · contrato v1 |
| `SettingsService.cs` | 719 | SettingsService | VFXFinal · WP-14 · contrato v2-SP |
| `Lg10_VictoriaTests.cs` | 718 | Lg10_VictoriaTests, Rig | VFXFinal · WP-24 · contrato v2-SP |
| `CombustionModel.cs` | 716 | CombustionSettings, CombustionModel, NodeState | VFXFinal · WP-13B · contrato v1 |
| `Ps01_ExplosionBombardeoTests.cs` | 707 | Ps01_ExplosionBombardeoTests, UnityChecks, ZoneProbe | VFXFinal · A6 · contrato v1 |
| `CombustionModelTests.cs` | 707 | CombustionModelTests | VFXFinal · WP-13B · contrato v1 |
| `DestructibleModelTests.cs` | 700 | DestructibleModelTests, Spy | VFXFinal · WP-13A · contrato v1 |
| `Lg06_ObjetivoCumplidoTests.cs` | 680 | Lg06_ObjetivoCumplidoTests, Spy, Lg22Ports | VFXFinal · WP-22 · contrato v2-SP |
| `Ps04_SalpicaduraSangreView.cs` | 669 | Ps04_SalpicaduraSangreView, Ps04_SplatterPlan, Ps04_SalpicaduraSangrePlan | / <summary> / Vista de la salpicadura de sangre (PS-04). La misma clase cumple dos papeles (la rebanada no tiene archivo… |
| `OptionsPanelControllerTests.cs` | 667 | OptionsPanelControllerTests | VFXFinal · WP-26 · contrato v2-SP |
| `BusTests.cs` | 656 | BusTests, Ping, Pong | VFXFinal · WP-10 · contrato v1 |
| `Lg04_RachaBajasTests.cs` | 655 | Lg04_RachaBajasTests, Spy, Lg22Ports | VFXFinal · WP-22 · contrato v2-SP |
| `PipelineTests.cs` | 637 | PipelineTestGraphBuilderB, PipelineTestGraphBuilderA, PipelineTestAbstractGraphBuilder | VFXFinal · WP-19 · contrato v1 |
| `Lg06_ObjetivoCumplidoView.cs` | 627 | Lg06_ObjetivoCumplidoView | VFXFinal · WP-22 · contrato v2-SP |
| `OptionsPanelViewTests.cs` | 619 | OptionsPanelViewTests, CountingDresser | VFXFinal · WP-26 · contrato v2-SP |
| `Lg08_MisionCumplidaTests.cs` | 614 | Lg08_MisionCumplidaTests, Rig | VFXFinal · WP-24 · contrato v2-SP |
| `FireEmitterView.cs` | 611 | FireEmitterView, FireEmitterSelection | VFXFinal · A7 · contrato v1 |
| `Grabador.cs` | 610 | Grabador | Solo para la copia de compilacion: -bot menu|tutorial|n1|n2|n3|n4|n5|dominio|tipos|z1..z7|zolas[_Arena] -video salida.mp… |
| `RendererDataTests.cs` | 604 | RendererDataTests | VFXFinal · WP-17 · contrato v1 · WP-P4: parche por perfil y renderer resuelto por nombre |
| `ViewPoolService.cs` | 596 | ViewPoolService, Pool, Entry | VFXFinal · WP-14 · contrato v1 |
| `SoldierLifecycleModelTests.cs` | 582 | SoldierLifecycleModelTests, Spy, StateSpy | VFXFinal · WP-13A · contrato v1 |
| `Lg08_MisionCumplidaView.cs` | 563 | Lg08_MisionCumplidaView | VFXFinal · WP-24 · contrato v2-SP |
| `MockWorld.cs` | 550 | MockWorld, Entity, SurfaceZone | VFXFinal · WP-18 · contrato v1 |
| `OptionsPanelView.cs` | 544 | OptionsPanelView | VFXFinal · WP-26 · contrato v2-SP |
| `ShOp04_SangreEscurridaTests.cs` | 536 | ShOp04_SangreEscurridaTests, A2FakeAnchors, A2FakeWorld | VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): segundo disparo a 2,5 s, el maniquí no muere |
| `Ps04_SalpicaduraSangreTests.cs` | 523 | Ps04_SalpicaduraSangreTests, UnityChecks, FakeAnchors | VFXFinal · A6 · contrato v1 |
| `CraterModelTests.cs` | 523 | CraterModelTests, Spy | VFXFinal · WP-13A · contrato v1 |
| `Ec01_BombardeoAereoTests.cs` | 522 | Ec01_BombardeoAereoTests, FixedViewer, Ec01World | VFXFinal · A8 · contrato v1 |
| `Ec03_DestruccionEtapasView.cs` | 514 | Ec03_DestruccionEtapasView, Wall, Ec03_ReleaseTuning | VFXFinal · A4 · contrato v1 |
| `ContractV2Tests.cs` | 512 | ContractV2Tests | VFXFinal · WP-10 · contrato v2-SP |
| `Ex06_ClimaView.cs` | 499 | Ex06_ClimaView | VFXFinal · A7 · contrato v1 |
| `LogroGuionTests.cs` | 498 | LogroGuionTests, Rig, RecordingBus | VFXFinal · WP-27 · contrato v2-SP |
| `Ex01_HumoBengalaTests.cs` | 491 | Ex01_HumoBengalaTests, UnityChecks, FakeAnchors | VFXFinal · A6 · contrato v1 |
| `SettingsServiceTests.cs` | 488 | SettingsServiceTests | VFXFinal · WP-14 · contrato v2-SP |
| `ScopeBuilderTests.cs` | 486 | ScopeBuilderTests, FakeInstaller, FakePorts | VFXFinal · WP-15 · contrato v1 |
| `VitalsModelTests.cs` | 486 | VitalsModelTests, Spy, Order | VFXFinal · WP-13A · contrato v1 |
| `Lg05MultibajaView.cs` | 481 | Lg05MultibajaView | VFXFinal · WP-21 · contrato v2-SP |
| `Ps03_FuegoChispasTests.cs` | 475 | Ps03_FuegoChispasTests, ControllerRig, StationRig | VFXFinal · A7 · contrato v1 |
| `ReemplazosPropiosTests.cs` | 471 | ReemplazosPropiosTests | VFXFinal · WP-28b · pruebas de los reemplazos propios de los 9 assets de cursada de origen no confirmado. Las pruebas "D… |
| `AudioServiceTests.cs` | 465 | AudioServiceTests | VFXFinal · WP-15 · contrato v2-SP |
| `Ps02_EscombrosTests.cs` | 464 | Ps02_EscombrosTests, FakeWorld, FakeAnchors | VFXFinal · A4 · contrato v1 |
| `Ec03_DestruccionEtapasTests.cs` | 460 | Ec03_DestruccionEtapasTests, FakeWorld, FakeAnchors | VFXFinal · A4 · contrato v1 |
| `ShOp01_DegradacionTests.cs` | 455 | ShOp01_DegradacionTests, FakeAnchors, FakeWorld | VFXFinal · A1 · contrato v1 |
| `SpVariantPlayTests.cs` | 452 | SpVariantPlayTests, Rig | VFXFinal · WP-25b · contrato v2-SP |
| `SpCursadaEnContexto.cs` | 449 | SpCursadaEnContexto | VFXFinal · cursada dentro del juego (G-D) · efectos de cursada sobre el escenario de la Operación · contrato v2-SP |
| `UrpLegacyTouchTests.cs` | 447 | UrpLegacyTouchTests | VFXFinal · WP-P4 · contrato v2-SP |
| `ShOp02_TerrenoBosquePlayTests.cs` | 445 | ShOp02_TerrenoBosquePlayTests | VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): charcos que reflejan el cielo y ceniza gris media (no nieve) |
| `ShEl01_OutlineView.cs` | 438 | ShEl01_OutlineView, TargetState, OutlineBudget | VFXFinal · A8 · contrato v1 |
| `OutlineModelTests.cs` | 437 | OutlineModelTests, Spy | VFXFinal · WP-13A · contrato v1 |
| `SignalSmokeModelTests.cs` | 436 | SignalSmokeModelTests, Spy | VFXFinal · WP-13A · contrato v1 |
| `Ps02_EscombrosView.cs` | 435 | Ps02_EscombrosView, Burst, Ps02_EscombrosMath | / <summary> / Vista de escombros por material (PS-02). Tiene una instancia hija del mismo <c>PS-02_Escombros.vfx</c> por… |
| `GrabadorVidaZombis.cs` | 434 | GrabadorVidaZombis | falla una columna y el tipo no cuenta. Funciona en el editor en modo Play (VidaZombisPlay.Correr) o en una build. |
| `Ex06_ClimaTests.cs` | 433 | Ex06_ClimaTests, ControllerRig, StationRig | VFXFinal · A7 · contrato v1 |
| `Pp02_AtmosferaGuerraPlayTests.cs` | 430 | Pp02_AtmosferaGuerraPlayTests | VFXFinal · A5 · contrato v1 |
| `OptionsCatalogTests.cs` | 427 | OptionsCatalogTests | VFXFinal · WP-26 · contrato v2-SP |
| `AudioService.cs` | 425 | AudioService | VFXFinal · WP-15 · contrato v2-SP |
| `OptionsPanelController.cs` | 419 | OptionsPanelController | VFXFinal · WP-26 · contrato v2-SP |
| `Lg07_RecogerItemTests.cs` | 419 | Lg07_RecogerItemTests, FakeScenarioContext, FakeAnchors | VFXFinal · WP-23 · contrato v2-SP |
| `Ex02_PropagacionFuegoTests.cs` | 412 | Ex02_PropagacionFuegoTests, StationRun | VFXFinal · A3 · contrato v1 |
| `Lg09_MedallaLogroTests.cs` | 412 | Lg09_MedallaLogroTests, UpperText | VFXFinal · WP-23 · contrato v2-SP |
| `SpLevelDressing.cs` | 410 | SpLevelDressing | VFXFinal · auditoría 25/12 |
| `Ex05_CrateresTests.cs` | 410 | Ex05_CrateresTests, ControllerRig, StationRig | VFXFinal · A7 · contrato v1 |
| `ObjectiveMirrorModelTests.cs` | 409 | ObjectiveMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Enums.cs` | 404 | EntityKind, SurfaceKind, DamageKind | VFXFinal · WP-10 · contrato v2-SP (v1 sin cambios de valor; sólo se agregan valores y enumeraciones) |
| `MiniJson.cs` | 401 | MiniJson, Parser | VFXFinal · WP-14 · contrato v2-SP |
| `ShowcaseDirector.cs` | 401 | ShowcaseDirector | VFXFinal · WP-18 · contrato v1 |
| `AchievementModelTests.cs` | 395 | AchievementModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeModel.cs` | 394 | GrenadeSettings, GrenadeModel, Grenade | VFXFinal · WP-13B · contrato v1 |
| `DestructibleModel.cs` | 393 | DestructibleSettings, DestructibleModel, Entry | VFXFinal · WP-13A · contrato v1 |
| `FichaLayout.cs` | 393 | FichaLayout, FichaPlacement | VFXFinal · WP-18 · contrato v1 · WP-27: color de la categoría Logro |
| `AudioLicenseTests.cs` | 391 | AudioLicenseTests, Row | VFXFinal · WP-15 · contrato v2-SP |
| `ShTr01_VegetacionVientoView.cs` | 389 | ShTr01_VegetacionVientoView, Plant, Frame | VFXFinal · A3 · contrato v1 |
| `ShEl01_OutlineTests.cs` | 387 | ShEl01_OutlineTests, FakeWorld, FakeAnchors | VFXFinal · A8 · contrato v1 |
| `Lg01_MarcadorImpactoTests.cs` | 387 | Lg01_MarcadorImpactoTests, Lg01Ports | VFXFinal · WP-20 · contrato v2-SP |
| `Ec02_GranadaIncendiariaController.cs` | 384 | Ec02_GranadaIncendiariaControllerSettings, Ec02_GranadaIncendiariaController, Flight | VFXFinal · A9 · contrato v1 |
| `AchievementModel.cs` | 384 | AchievementModel, Blast, ExplosiveKill | VFXFinal · WP-11 · contrato v2-SP |
| `Ex04_TrazadorasTests.cs` | 384 | Ex04_TrazadorasTests, Anchors, World | VFXFinal · A9 · contrato v1 |
| `Lg03BajaView.cs` | 382 | Lg03BajaView | VFXFinal · WP-21 · contrato v2-SP |
| `ShowcaseInputMapperTests.cs` | 380 | ShowcaseInputMapperTests, Sent, FakeSink | VFXFinal · WP-P5 · contrato v2-SP · WP-27: filas 8 y 9 (logros) |
| `ShOp01_DegradacionView.cs` | 380 | ShOp01_DegradacionView, TargetState, ShOp01_DegradacionRamp | VFXFinal · A1 · contrato v1 |
| `SettingsJson.cs` | 378 | SettingsJson | VFXFinal · WP-14 · contrato v2-SP |
| `ShTr01_VegetacionVientoTests.cs` | 378 | ShTr01_VegetacionVientoTests, FakeWorld, FakeAnchors | VFXFinal · A3 · contrato v1 |
| `ShEl02_BrasasPlayTests.cs` | 378 | ShEl02_BrasasPlayTests | VFXFinal · A1 · contrato v1 |
| `MessageBusCore.cs` | 375 | MessageBusCore, TypeKey, ChannelBase | VFXFinal · WP-10 · contrato v1 |
| `F2ForjaTests.cs` | 374 | F2ForjaTests, CountingLog | VFXFinal · WP-17 · contrato v2-SP Pruebas de la forja F2. Las de mallas y tablas son puras (no usan el AssetDatabase). L… |
| `ObjectiveMirrorModel.cs` | 372 | ObjectiveMirrorModel | VFXFinal · WP-11 · contrato v2-SP |
| `Ec02_GranadaIncendiariaPlayTests.cs` | 372 | Ec02_GranadaIncendiariaPlayTests | VFXFinal · A9 · contrato v1 |
| `Lg06_ObjetivoCumplidoPlayTests.cs` | 369 | Lg06_ObjetivoCumplidoPlayTests | VFXFinal · WP-22 · contrato v2-SP |
| `CraterDecalView.cs` | 362 | CraterDecalView | VFXFinal · A7 · contrato v1 |
| `Pp03_VinetaDanoTests.cs` | 359 | Pp03_VinetaDanoTests, Collector, FakeAnchors | VFXFinal · A5 · contrato v1 |
| `Lg08Lg10_ContractTests.cs` | 359 | Lg08Lg10_ContractTests | VFXFinal · WP-24 · contrato v2-SP |
| `ArchitectureTests.CatalogoV2.cs` | 357 | ArchitectureTests | VFXFinal · WP-10 · contrato v2-SP |
| `ShTr02_VidrioRotoTests.cs` | 357 | ShTr02_VidrioRotoTests, FakeWorld, FakeAnchors | VFXFinal · A4 · contrato v1 |
| `Lg02_DestelloCabezaView.cs` | 357 | Lg02_DestelloCabezaView | VFXFinal · WP-20 · contrato v2-SP |
| `ShEl02_BrasasTests.cs` | 355 | ShEl02_BrasasTests, FakeAnchors, FakeWorld | VFXFinal · A1 · contrato v1 |
| `ShOp03_CarbonizacionTests.cs` | 354 | ShOp03_CarbonizacionTests, FakeAnchors, FakeWorld | VFXFinal · A1 · contrato v1 |
| `Ex03_ImpactosBalaPlayTests.cs` | 354 | Ex03_ImpactosBalaPlayTests | VFXFinal · A6 · contrato v1 |
| `Lg04_RachaBajasView.cs` | 353 | Lg04_RachaBajasView | VFXFinal · WP-22 · contrato v2-SP |
| `ShTr04_CharcoSangreTests.cs` | 349 | ShTr04_CharcoSangreTests, ShTr04_CharcoSangreGraphTests | VFXFinal · A2 · contrato v1 |
| `ShTr03_LlamasController.cs` | 348 | ShTr03_LlamasControllerSettings, ShTr03_LlamasController, Node | VFXFinal · A3 · contrato v1 |
| `Ps02_EscombrosPlayTests.cs` | 348 | Ps02_EscombrosPlayTests | VFXFinal · A4 · contrato v1 |
| `ShowcaseAllStationsLoopTests.cs` | 348 | ShowcaseAllStationsLoopTests, SeedLoop, LoopEntry | VFXFinal · INT-4 · contrato v1 · WP-27: 39 estaciones |
| `Ec04_MuerteSoldadoView.cs` | 348 | Ec04_MuerteSoldadoView, Target | VFXFinal · A2 · contrato v1 |
| `SettingsServiceOptionsTests.cs` | 346 | SettingsServiceOptionsTests | VFXFinal · WP-26 · contrato v2-SP |
| `Lg05_MultibajaTests.cs` | 345 | Lg05_MultibajaTests | VFXFinal · WP-21 · contrato v2-SP |
| `ShowcaseInputSelfTest.cs` | 342 | ShowcaseInputSelfTest, Result | VFXFinal · WP-P5 · contrato v2-SP |
| `GrenadeModelTests.cs` | 342 | GrenadeModelTests | VFXFinal · WP-13B · contrato v1 |
| `FallingPiece.cs` | 339 | FallingPieceSettings, FallingPiece, FallingPieceMath | VFXFinal · A4 · contrato v1 |
| `S01MaterialRows.cs` | 338 | S01MaterialRows | VFXFinal · WP-12 · contrato v2-SP |
| `Pp02_AtmosferaGuerraTests.cs` | 337 | Pp02_AtmosferaGuerraTests, FakeGround, Collector | VFXFinal · A5 · contrato v1 |
| `ShOp02_TerrenoBosqueTests.cs` | 336 | ShOp02_TerrenoBosqueTests, FakeAnchors, FakeWorld | VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): héroe a 5,5 s (suelo empapado) y checks del reflejo en el grafo |
| `GatedCueBusTests.cs` | 333 | GatedCueBusTests, FakeTuning, RecordingObserver | VFXFinal · WP-10 · contrato v2-SP |
| `ShTr01_VegetacionVientoPlayTests.cs` | 331 | ShTr01_VegetacionVientoPlayTests | VFXFinal · A3 · contrato v1 |
| `SchedulerTests.cs` | 330 | SchedulerTests | VFXFinal · WP-10 · contrato v1 |
| `OptionsPanelView.Rows.cs` | 327 | OptionsPanelView | VFXFinal · WP-26 · contrato v2-SP |
| `Lg02_DestelloCabezaTests.cs` | 326 | Lg02_DestelloCabezaTests, Lg02Ports | VFXFinal · WP-20 · contrato v2-SP |
| `SilhouetteOutlineFeature.cs` | 324 | SilhouetteOutlineFeature, OutlinePassUtil | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `Lg03_BajaConfirmadaTests.cs` | 321 | Lg03_BajaConfirmadaTests | VFXFinal · WP-21 · contrato v2-SP |
| `LogroGuionScenario.cs` | 317 | LogroGuionScenario | VFXFinal · WP-27 · contrato v2-SP |
| `ShEl03_DisolucionTests.cs` | 315 | ShEl03_DisolucionTests, ShEl03_DisolucionGraphTests | VFXFinal · A2 · contrato v1 |
| `SharedControllersTests.cs` | 312 | SharedControllersTests, CueSpy, ProbeController | VFXFinal · WP-15 · contrato v1 |
| `Ex01_HumoBengalaView.cs` | 311 | Ex01_HumoBengalaView, Ex01_SmokeSettings, Ex01_HumoBengalaMath | VFXFinal · A6 · contrato v1 |
| `Lg10_VictoriaViewConfig.cs` | 309 | Lg10_VictoriaViewConfig | VFXFinal · WP-24 · contrato v2-SP |
| `SpTargetedViewBinder.cs` | 309 | SpTargetedViewBinder, SceneBinding | VFXFinal · WP-25 · contrato v2-SP |
| `Pp03_VinetaDanoView.cs` | 309 | Pp03_VinetaDanoView | VFXFinal · A5 · contrato v1 |
| `VitalsMirrorModel.cs` | 308 | VitalsMirrorModel, Entry | VFXFinal · WP-11 · contrato v2-SP |
| `ShTr03_LlamasTests.cs` | 308 | ShTr03_LlamasTests, ShTr03_LlamasGraphTests | VFXFinal · A3 · contrato v1 |
| `Lg0102_PlayKit.cs` | 308 | Lg0102Scope, Lg0102Capture, Lg0102Image | VFXFinal · WP-20 · contrato v2-SP |
| `TimelineScenarioTests.cs` | 306 | TimelineScenarioTests, RecordingScenario | VFXFinal · WP-18 · contrato v1 |
| `ImageProbe.cs` | 304 | ImageProbe | VFXFinal · WP-14 · contrato v1 |
| `Ec01_BombardeoAereoPlayTests.cs` | 303 | Ec01_BombardeoAereoPlayTests | VFXFinal · A8 · contrato v1 |
| `SoldierLifecycleModel.cs` | 302 | SoldierLifecycleSettings, SoldierLifecycleModel, Entry | VFXFinal · WP-13A · contrato v1 |
| `Lg08_MisionCumplidaTimeline.cs` | 301 | Lg08_MisionCumplidaTimeline | VFXFinal · WP-24 · contrato v2-SP |
| `CompositionRootTests.cs` | 301 | CompositionRootTests, TestPorts, FlatGround | VFXFinal · WP-15 · contrato v1 |
| `GrenadeProjectileView.cs` | 301 | GrenadeProjectileView | VFXFinal · A9 · contrato v1 |
| `SceneCompositionRoot.cs` | 300 | SceneCompositionRoot | VFXFinal · WP-15 · contrato v1 |
| `HitAttributionModel.cs` | 296 | HitAttributionModel, PendingZone, Stamp | VFXFinal · WP-11 · contrato v2-SP |
| `FichaView.cs` | 295 | FichaParts, FichaView | VFXFinal · WP-18 · contrato v1 |
| `Lg04_RachaBajasPlayTests.cs` | 295 | Lg04_RachaBajasPlayTests | VFXFinal · WP-22 · contrato v2-SP |
| `PhaseTrackerTests.cs` | 293 | PhaseTrackerTests | VFXFinal · WP-12 · contrato v2-SP |
| `Pp03_VinetaDanoPlayTests.cs` | 293 | Pp03_VinetaDanoPlayTests | VFXFinal · A5 · contrato v1 |
| `PerfReportFormat.cs` | 291 | PerfReportFormat | VFXFinal · WP-29 · contrato v2-SP |
| `ViewScopeTests.cs` | 291 | ViewScopeTests, ProbeView, ThrowingView | VFXFinal · WP-14 · contrato v1 |
| `Lg09_MedallaLogroView.cs` | 291 | Lg09_MedallaLogroView | VFXFinal · WP-23 · contrato v2-SP |
| `SoundBankPlan.cs` | 290 | SoundBankPlan | VFXFinal · WP-15 · contrato v2-SP |
| `EnvironmentHitCorrelatorTests.cs` | 289 | EnvironmentHitCorrelatorTests | VFXFinal · WP-12 · contrato v2-SP |
| `ShEl03_DisolucionView.cs` | 288 | ShEl03_DisolucionView, Target | VFXFinal · A2 · contrato v1 |
| `Ec01_BombardeoAereoView.cs` | 287 | Ec01_BombardeoAereoView, PendingStreak | VFXFinal · A8 · contrato v1 |
| `SpMetricsRoute.cs` | 286 | SpMetricsRoute, Phase | VFXFinal · WP-29 · contrato v2-SP |
| `PerfTests.cs` | 286 | PerfTests, PerfEntry, PerfReport | VFXFinal · WP-19 · contrato v1 |
| `ShEl04_DistorsionCalorTests.cs` | 285 | ShEl04_DistorsionCalorTests, ShEl04_DistorsionCalorGraphTests | VFXFinal · A3 · contrato v1 |
| `Ec03_DestruccionEtapasPlayTests.cs` | 284 | Ec03_DestruccionEtapasPlayTests | VFXFinal · A4 · contrato v1 |
| `Pp01_ShockExplosionTests.cs` | 283 | Pp01_ShockExplosionTests, FakeViewer, FakeGround | VFXFinal · A5 · contrato v1 |
| `Pp02_AtmosferaGuerraView.cs` | 283 | Pp02_AtmosferaGuerraView | VFXFinal · A5 · contrato v1 |
| `SignalSmokeEmitterView.cs` | 282 | SignalSmokeEmitterView | / <summary> / Un emisor de humo de bengala de EX-01 (instancia del pool, <c>Prefabs/Views/Ex01_HumoBengala_Emisor.prefab… |
| `Desfile.cs` | 282 | Grabador | Video de exhibicion (-bot desfile): enemigos nuevos, efectos por grupos y huellas del blindado, con carteles. |
| `CraterModel.cs` | 281 | CraterSettings, CraterModel, Slot | VFXFinal · WP-13A · contrato v1 |
| `ShTr04_CharcoSangrePlayTests.cs` | 281 | ShTr04_CharcoSangrePlayTests | VFXFinal · A2 · contrato v1 |
| `SparkArcView.cs` | 281 | SparkArcView | VFXFinal · A3 · contrato v1 |
| `ModelTestRig.cs` | 280 | ModelTestRig, FactRecorder, SphereWorldFake | VFXFinal · WP-13B · contrato v1 |
| `SpLevelEffects.cs` | 278 | SpLevelEffects | VFXFinal · WP-25 · contrato v2-SP |
| `RendererIndexResolverTests.cs` | 276 | RendererIndexResolverTests | VFXFinal · WP-P4 · contrato v2-SP |
| `VitalsMirrorModelTests.cs` | 276 | VitalsMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Ec02_GranadaIncendiariaView.cs` | 276 | Ec02_GranadaIncendiariaView | VFXFinal · A9 · contrato v1 |
| `SpPrefabMaterialSwapper.cs` | 274 | SpPrefabMaterialSwapper, Entry | VFXFinal · WP-25 · contrato v2-SP |
| `CameraShaderGlobals.cs` | 274 | CameraShaderGlobals, Kind, Entry | VFXFinal · WP-14 · contrato v1 |
| `BombardmentModelTests.cs` | 273 | BombardmentModelTests | VFXFinal · WP-13B · contrato v1 |
| `Ex04_TrazadorasPlayTests.cs` | 272 | Ex04_TrazadorasPlayTests | VFXFinal · A9 · contrato v1 |
| `ShTr02_VidrioRotoView.cs` | 272 | ShTr02_VidrioRotoView, Pane, ShTr02_VidrioRotoMath | VFXFinal · A4 · contrato v1 |
| `LevelEffectTable.cs` | 269 | LevelEffectTable | VFXFinal · WP-25 · contrato v2-SP |
| `ViewPoolTests.cs` | 269 | ViewPoolTests, PooledProbe | VFXFinal · WP-14 · contrato v1 |
| `SpOutlineLinker.cs` | 268 | SpOutlineLinker, Entry | VFXFinal · WP-25 · contrato v2-SP |
| `LogroShowcaseTests.cs` | 267 | LogroShowcaseTests, Seed | VFXFinal · WP-27 · contrato v2-SP |
| `ShOp01_DegradacionPlayTests.cs` | 267 | ShOp01_DegradacionPlayTests | VFXFinal · A1 · contrato v1 |
| `ShEl04_DistorsionCalorPlayTests.cs` | 266 | ShEl04_DistorsionCalorPlayTests | VFXFinal · A3 · contrato v1 · ola 5 (W5_H2): tablero de 24 franjas como la estación |
| `Ec04_MuerteSoldadoTests.cs` | 264 | Ec04_MuerteSoldadoTests | VFXFinal · A2 · contrato v1 |
| `BallisticsModelTests.cs` | 263 | BallisticsModelTests | VFXFinal · WP-13B · contrato v1 |
| `Ps03_FuegoChispasPlayTests.cs` | 263 | Ps03_FuegoChispasPlayTests | VFXFinal · A7 · contrato v1 |
| `TracerStreakView.cs` | 263 | TracerStreakView | VFXFinal · A9 · contrato v1 |
| `ShOp04_SangreEscurridaView.cs` | 262 | ShOp04_SangreEscurridaView, Target | VFXFinal · A2 · contrato v1 |
| `Scheduler.cs` | 261 | Scheduler, Call | VFXFinal · WP-10 · contrato v1 |
| `ShEl02_BrasasView.cs` | 261 | ShEl02_BrasasView, TargetState, ShEl02_BrasasCooling | VFXFinal · A1 · contrato v1 |
| `Ps03_FuegoChispasController.cs` | 260 | Ps03_FuegoChispasControllerSettings, Ps03_FuegoChispasController, FireState | VFXFinal · A7 · contrato v1 |
| `HitAttributionModelTests.cs` | 260 | HitAttributionModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Pp01_ShockExplosionView.cs` | 260 | Pp01_ShockExplosionView | VFXFinal · A5 · contrato v1 |
| `TourPath.cs` | 259 | TourStop, TourPath, Waypoint | VFXFinal · WP-18 · contrato v1 |
| `ShowcaseSmokeTests.cs` | 258 | ShowcaseSmokeTests | VFXFinal · WP-18 · contrato v1 · WP-27: 39 estaciones (filas 7 y 8 de logro) |
| `Wp22PlayRig.cs` | 256 | Wp22PlayRig | VFXFinal · WP-22 · contrato v2-SP |
| `Pp01_ShockExplosionPlayTests.cs` | 256 | Pp01_ShockExplosionPlayTests | VFXFinal · A5 · contrato v1 |
| `ShOp03_CarbonizacionPlayTests.cs` | 255 | ShOp03_CarbonizacionPlayTests | / <summary> / SH-OP-03 · vista aislada (plan 6.3): prefab de vista generado + panel M_Muro_Panel con el material del pan… |
| `BombardmentModel.cs` | 253 | BombardmentSettings, BombardmentModel, Shell | VFXFinal · WP-13B · contrato v1 |
| `Ec04_MuerteSoldadoPlayTests.cs` | 253 | Ec04_MuerteSoldadoPlayTests | VFXFinal · A2 · contrato v1 |
| `MaterialDriver.cs` | 253 | MaterialDriver, Kind, Property | VFXFinal · WP-14 · contrato v1 |
| `BloodPoolDecalView.cs` | 253 | BloodPoolDecalView | VFXFinal · A2 · contrato v1 |
| `Lg10_VictoriaPlayTests.cs` | 251 | Lg10_VictoriaPlayTests | VFXFinal · WP-24 · contrato v2-SP |
| `LogroStationsPlayTests.cs` | 251 | LogroStationsPlayTests, CueCounter | VFXFinal · WP-27 · contrato v2-SP |
| `CameraShakeReceiver.cs` | 251 | CameraShakeReceiver, Shake | VFXFinal · WP-14 · contrato v1 |
| `Ex06_ClimaPlayTests.cs` | 250 | Ex06_ClimaPlayTests | VFXFinal · A7 · contrato v1 |
| `DegradationGovernorTests.cs` | 249 | DegradationGovernorTests | VFXFinal · WP-29 · contrato v2-SP |
| `SettingsCueScalersTests.cs` | 247 | SettingsCueScalersTests | VFXFinal · WP-14 · contrato v2-SP |
| `CombustionMirrorModel.cs` | 246 | CombustionMirrorModel, FireState, Fire | VFXFinal · WP-11 · contrato v2-SP |
| `WeatherModel.cs` | 245 | WeatherSettings, WeatherModel | VFXFinal · WP-13B · contrato v1 |
| `FirePoolQuadView.cs` | 245 | FirePoolQuadView | VFXFinal · A9 · contrato v1 |
| `ShEl01_OutlinePlayTests.cs` | 244 | ShEl01_OutlinePlayTests | VFXFinal · WP-P2 · contrato v2-SP · origen A8 (contrato v1) |
| `FlameCardView.cs` | 244 | FlameCardView | VFXFinal · A3 · contrato v1 |
| `SettingsDataTests.cs` | 243 | SettingsDataTests | VFXFinal · WP-14 · contrato v2-SP |
| `Ex01_HumoBengalaPlayTests.cs` | 243 | Ex01_HumoBengalaPlayTests | / <summary> / EX-01 aislado: el prefab de vista generado (<c>Prefabs/Views/Ex01_HumoBengalaView.prefab</c>) en el origen… |
| `Ex05_CrateresPlayTests.cs` | 243 | Ex05_CrateresPlayTests | / <summary> / EX-05 · Cráteres del bombardeo, vista aislada (plan 6.3 + ficha 28): prefab del cráter, neutro sin cues, c… |
| `ShOp03_CarbonizacionView.cs` | 242 | ShOp03_CarbonizacionView, TargetState, Ramp | VFXFinal · A1 · contrato v1 |
| `SpVariantGraphTests.cs` | 240 | SpVariantGraphTests | VFXFinal · WP-25b · contrato v2-SP |
| `ShTr03_LlamasPlayTests.cs` | 239 | ShTr03_LlamasPlayTests | / <summary> / SH-TR-03 aislado: el prefab de vista generado (<c>Prefabs/Views/ShTr03_LlamasView.prefab</c>) con su pool … |
| `ShEl03_DisolucionPlayTests.cs` | 238 | ShEl03_DisolucionPlayTests | / <summary> / SH-EL-03 aislado (plan 6.3): el prefab de vista generado, dirigido a un "cuerpo" de dos piezas (cápsula y … |
| `Lg06_ObjetivoCumplidoController.cs` | 236 | Lg06_ObjetivoCumplidoController | VFXFinal · WP-22 · contrato v2-SP |
| `SettingsRepositoryTests.cs` | 236 | SettingsRepositoryTests | VFXFinal · WP-14 · contrato v2-SP |
| `Lg08_MisionCumplidaViewConfig.cs` | 235 | Lg08_MisionCumplidaViewConfig | VFXFinal · WP-24 · contrato v2-SP |
| `SpMaterialSwapper.cs` | 235 | SpMaterialSwapper, Swap | VFXFinal · WP-13 · contrato v2-SP |
| `VitalsModel.cs` | 235 | VitalsSettings, VitalsModel, Entry | VFXFinal · WP-13A · contrato v1 |
| `VariantesMundo.cs` | 234 | VariantesMundo | VFXFinal · Fase Coherencia · P2.13: destrucción, muerte, vegetación, terreno, outline, pantalla y logros · contrato v2-S… |
| `WeatherModelTests.cs` | 234 | WeatherModelTests | VFXFinal · WP-13B · contrato v1 |
| `Lg01_MarcadorImpactoView.cs` | 234 | Lg01_MarcadorImpactoView | VFXFinal · WP-20 · contrato v2-SP |
| `SettingsServiceOptions.cs` | 231 | SettingsServiceOptions | VFXFinal · WP-26 · contrato v2-SP |
| `ShTr04_CharcoSangreController.cs` | 228 | ShTr04_CharcoSangreControllerSettings, ShTr04_CharcoSangreController, Pool | VFXFinal · A2 · contrato v1 |
| `WindModelTests.cs` | 228 | WindModelTests | VFXFinal · WP-13B · contrato v1 |
| `SpFrameSampler.cs` | 225 | SpFrameSampler | VFXFinal · WP-29 · contrato v2-SP |
| `Ps01_ExplosionBombardeoPlayTests.cs` | 224 | Ps01_ExplosionBombardeoPlayTests | / <summary> / PS-01 aislado: el prefab de vista generado (<c>Prefabs/Views/Ps01_ExplosionBombardeoView.prefab</c>, direc… |
| `ScopeBuilder.cs` | 223 | ScopeBuilder | VFXFinal · WP-15 · contrato v1 · compuerta por efecto: WP-10 · contrato v2-SP |
| `ShEl04_DistorsionCalorController.cs` | 223 | ShEl04_DistorsionCalorControllerSettings, ShEl04_DistorsionCalorController, Source | VFXFinal · A3 · contrato v1 |
| `GameInstallersTests.cs` | 223 | GameInstallersTests | VFXFinal · WP-11 · contrato v2-SP |
| `ShTr02_VidrioRotoPlayTests.cs` | 222 | ShTr02_VidrioRotoPlayTests | VFXFinal · A4 · contrato v1 |
| `Lg08Lg10_PlaySupport.cs` | 221 | Lg08Lg10_PlayScope | VFXFinal · WP-24 · contrato v2-SP |
| `SettingsValidator.cs` | 220 | SettingsValidator | VFXFinal · WP-14 · contrato v2-SP |
| `SpDressingCorpses.cs` | 217 | SpDressingCorpses, Body, Falling | VFXFinal · auditoría 25/12 (SH-EL-03) |
| `Ex02_PropagacionFuegoPlayTests.cs` | 217 | Ex02_PropagacionFuegoPlayTests | VFXFinal · A3 · contrato v1 |
| `SpBridgeBootstrap.cs` | 216 | SpBridgeBootstrap | VFXFinal · WP-13 · contrato v2-SP |
| `Lg08_MisionCumplidaPlayTests.cs` | 213 | Lg08_MisionCumplidaPlayTests | VFXFinal · WP-24 · contrato v2-SP |
| `CaptureRig.cs` | 213 | CaptureRig | VFXFinal · WP-14 · contrato v1 · WP-P4: renderer de efectos resuelto por nombre |
| `Ps01_ExplosionBombardeoViewConfig.cs` | 212 | Ps01_KindProfile, Ps01_ExplosionBombardeoViewConfig | VFXFinal · A6 · contrato v1 |
| `ScopeBuilderGateTests.cs` | 212 | ScopeBuilderGateTests, RecordingInstaller, MapTuning | VFXFinal · WP-10 · contrato v2-SP |
| `Ps03_FuegoChispasView.cs` | 212 | Ps03_FuegoChispasView | VFXFinal · A7 · contrato v1 |
| `Lg08_MisionCumplidaController.cs` | 211 | Lg08_MisionCumplidaController | VFXFinal · WP-24 · contrato v2-SP |
| `Lg07_RecogerItemView.cs` | 211 | Lg07_RecogerItemView, Active | VFXFinal · WP-23 · contrato v2-SP |
| `SpBridgeHost.cs` | 210 | SpBridgeHost | VFXFinal · WP-13 · contrato v2-SP |
| `OutlineModel.cs` | 210 | OutlineSettings, OutlineModel, Entry | VFXFinal · WP-13A · contrato v1 |
| `WindModel.cs` | 210 | WindSettings, WindModel | VFXFinal · WP-13B · contrato v1 |
| `GrenadeMirrorModel.cs` | 209 | GrenadeMirrorModel, Track | VFXFinal · WP-11 · contrato v2-SP |
| `EnvironmentHitCorrelator.cs` | 207 | EnvironmentHitCorrelator | VFXFinal · WP-12 · contrato v2-SP |
| `SpBridgeParts.cs` | 206 | SpBridgeParts | VFXFinal · WP-13 · contrato v2-SP |
| `ShowcaseCameraRig.cs` | 206 | ShowcaseCameraRig | VFXFinal · WP-18 · contrato v1 |
| `ShOp02_TerrenoBosqueView.cs` | 206 | ShOp02_TerrenoBosqueView, Ramp | VFXFinal · A1 · contrato v1 |
| `Lg07_HologramaView.cs` | 206 | Lg07_HologramaView | VFXFinal · WP-23 · contrato v2-SP |
| `GrenadeMirrorModelTests.cs` | 205 | GrenadeMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineTargetView.cs` | 205 | OutlineTargetView, Entry | VFXFinal · A8 · contrato v1 |
| `OptionRowIds.cs` | 204 | OptionRowIds | VFXFinal · WP-26 · contrato v2-SP |
| `Ec01_BombardeoAereoController.cs` | 203 | Ec01_BombardeoAereoControllerSettings, Ec01_BombardeoAereoController, PendingMarker | VFXFinal · A8 · contrato v1 |
| `Lg01_MarcadorImpactoPlayTests.cs` | 203 | Lg01_MarcadorImpactoPlayTests, Lg01OffTuning | VFXFinal · WP-20 · contrato v2-SP |
| `ExplosionModelTests.cs` | 202 | ExplosionModelTests | VFXFinal · WP-13B · contrato v1 |
| `OutlineMaskPass.cs` | 201 | OutlineMaskPass, FrameMask, PassData | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `ShOp04_SangreEscurridaPlayTests.cs` | 201 | ShOp04_SangreEscurridaPlayTests | VFXFinal · A2 · contrato v1 |
| `OptionsCatalog.cs` | 198 | OptionsCatalog | VFXFinal · WP-26 · contrato v2-SP |
| `SpRootFactory.cs` | 198 | SpRootFactory | VFXFinal · WP-13 · contrato v2-SP |
| `PerfConsolidation.cs` | 198 | PerfConsolidation | VFXFinal · WP-29 · contrato v2-SP |
| `Ps04_SalpicaduraSangrePlayTests.cs` | 198 | Ps04_SalpicaduraSangrePlayTests | / <summary> / PS-04 aislado: el prefab de vista generado (<c>Prefabs/Views/Ps04_SalpicaduraSangreView.prefab</c>, direct… |
| `Lg05MultibajaPlan.cs` | 198 | Lg05TrailState, Lg05TrailTuning, Lg05MultibajaPlan | VFXFinal · WP-21 · contrato v2-SP |
| `Ec04_SoldierPoseSet.cs` | 196 | Ec04_JointPose, Ec04_SoldierPoseSet, Ec04_PoseMath | VFXFinal · A2 · contrato v1 |
| `FichaLayoutTests.cs` | 196 | FichaLayoutTests | VFXFinal · INT-5 · ola 5 · WP-27: banda de la categoría Logro |
| `CombustionMirrorModelTests.cs` | 196 | CombustionMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Pp02_AtmosferaGuerraController.cs` | 195 | Pp02_AtmosferaGuerraControllerSettings, Pp02_AtmosferaGuerraController | VFXFinal · A5 · contrato v1 |
| `MeshForgeTests.cs` | 195 | MeshForgeTests | VFXFinal · WP-16c · contrato v1 Tests de la forja con Unity: las mallas de verdad (UnityEngine.Mesh) salen válidas y con… |
| `SettingsJsonTests.cs` | 195 | SettingsJsonTests | VFXFinal · WP-14 · contrato v2-SP |
| `Ex06_ClimaController.cs` | 194 | Ex06_ClimaControllerSettings, Ex06_ClimaController | VFXFinal · A7 · contrato v1 |
| `Lg08Lg10_TestSupport.cs` | 194 | Lg08Lg10_FakeTuning, Lg08Lg10_Ports, Lg08Lg10_CueLog | VFXFinal · WP-24 · contrato v2-SP |
| `Lg09_MedallaLogroPlayTests.cs` | 193 | Lg09_MedallaLogroPlayTests | VFXFinal · WP-23 · contrato v2-SP |
| `HeatHazeQuadView.cs` | 193 | HeatHazeQuadView | / <summary> / Un cuadro de distorsión del pool de SH-EL-04 (<c>M_Quad</c> con el material de refracción; un / <see cref=… |
| `ShTr03_LlamasView.cs` | 193 | ShTr03_LlamasView, Slot | / <summary> / SH-TR-03 · Llamas. Escucha <see cref="FlameCue"/> (una llama = un id) y <see cref="WindCue"/>: alquila una… |
| `SpWorldPorts.cs` | 192 | SpWorldPorts | VFXFinal · WP-13 · contrato v2-SP |
| `SoundBankPlanTests.cs` | 191 | SoundBankPlanTests | VFXFinal · WP-15 · contrato v2-SP |
| `Ec02_GranadaIncendiariaScenario.cs` | 190 | Ec02_GranadaIncendiariaScenario, FlammableSpec | VFXFinal · A9 · contrato v1 |
| `Ex05_CrateresView.cs` | 190 | Ex05_CrateresView | VFXFinal · A7 · contrato v1 |
| `VariantesFuego.cs` | 189 | VariantesFuego | VFXFinal · Fase Coherencia · P2.12: fuego, explosión, humo, clima y calor · contrato v2-SP |
| `DegradationGovernor.cs` | 189 | DegradationGovernor | VFXFinal · WP-29 · contrato v2-SP |
| `WiperPendulum.cs` | 188 | WiperPendulum | VFXFinal · WP-28 · portado de la cursada (Assets/E_VFX/Shaders/Transparentes/Cristal/WiperPendulum.cs, DV_C4_Juego origi… |
| `CursadaAssetsTests.cs` | 188 | CursadaAssetsTests | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `Scope.cs` | 188 | Scope | VFXFinal · WP-15 · contrato v1 |
| `SpAudioSink.cs` | 188 | SpAudioSink, LoopVoice | VFXFinal · WP-15 · contrato v2-SP |
| `TimelineScenario.cs` | 187 | TimelineScenario, TimedAction | VFXFinal · WP-18 · contrato v1 |
| `Lg03_Lg05_PlayRig.cs` | 187 | Lg0305PlayRig | VFXFinal · WP-21 · contrato v2-SP |
| `Ec03_DestruccionEtapasController.cs` | 186 | Ec03_DestruccionEtapasControllerSettings, Ec03_DestruccionEtapasController, Tracked | VFXFinal · A4 · contrato v1 |
| `OptionsPanelSandbox.cs` | 186 | OptionsPanelSandbox | VFXFinal · WP-26 · contrato v2-SP |
| `SpDestructibleAdapter.cs` | 186 | SpDestructibleAdapter, Pending | VFXFinal · WP-13 · contrato v2-SP |
| `BulletHoleView.cs` | 186 | BulletHoleView | VFXFinal · A6 · contrato v1 |
| `SpPauseButtonPlacer.cs` | 185 | SpPauseButtonPlacer | VFXFinal · WP-26 · contrato v2-SP |
| `PerformanceBudgetEvaluatorTests.cs` | 185 | PerformanceBudgetEvaluatorTests | VFXFinal · WP-29 · contrato v2-SP |
| `Lg09_MedallaLogroController.cs` | 184 | Lg09_MedallaLogroControllerSettings, Lg09_MedallaLogroController | VFXFinal · WP-23 · contrato v2-SP |
| `SpEffectsPanelHost.cs` | 182 | SpEffectsPanelHost | VFXFinal · WP-26 · contrato v2-SP |
| `FichaTests.cs` | 182 | FichaTests | VFXFinal · WP-18 · contrato v1 |
| `OutlineTargetTracker.cs` | 180 | OutlineTargetTracker, Scored, ScoreComparer | VFXFinal · WP-13 · contrato v2-SP |
| `MetricsArguments.cs` | 179 | MetricsArguments | VFXFinal · WP-29 · contrato v2-SP |
| `RandomTests.cs` | 179 | RandomTests | VFXFinal · WP-10 · contrato v1 |
| `Lg03BajaPlan.cs` | 179 | Lg03BajaFrame, Lg03BajaTuning, Lg03BajaPlan | VFXFinal · WP-21 · contrato v2-SP |
| `Lg04_RachaBajasController.cs` | 178 | Lg04_RachaBajasController | VFXFinal · WP-22 · contrato v2-SP |
| `StreakMirrorModelTests.cs` | 178 | StreakMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `Lg02_DestelloCabezaPlayTests.cs` | 178 | Lg02_DestelloCabezaPlayTests | VFXFinal · WP-20 · contrato v2-SP |
| `SpAreaFireProbe.cs` | 177 | SpAreaFireProbe, Area, Catching | VFXFinal · WP-13 · contrato v2-SP |
| `ShOp04_SangreEscurridaController.cs` | 176 | ShOp04_SangreEscurridaControllerSettings, ShOp04_SangreEscurridaController | VFXFinal · A2 · contrato v1 |
| `ExplosionDeduper.cs` | 175 | ExplosionDeduper | VFXFinal · WP-12 · contrato v2-SP |
| `SurfaceClassifierTests.cs` | 174 | SurfaceClassifierTests | VFXFinal · WP-12 · contrato v2-SP |
| `ExplosionModel.cs` | 173 | ExplosionSettings, ExplosionModel | VFXFinal · WP-13B · contrato v1 |
| `ShOp01_DegradacionController.cs` | 171 | ShOp01_DegradacionControllerSettings, ShOp01_DegradacionController, Shown | VFXFinal · A1 · contrato v1 |
| `VariantesInstallers.cs` | 171 | VariantesInstallers, VariantesInstaller, VarianteEfectos | VFXFinal · Fase Coherencia · variantes de los efectos existentes (7.D) · contrato v2-SP |
| `GameSoundController.cs` | 170 | SegmentAmbience, GameSoundSettings, GameSoundController | VFXFinal · WP-15 · contrato v2-SP |
| `Ex02_PropagacionFuegoScenario.cs` | 170 | Ex02_PropagacionFuegoScenario, NodeKind | VFXFinal · A3 · contrato v1 |
| `SoundView.cs` | 170 | SoundView, Voice | VFXFinal · WP-14 · contrato v1 |
| `GroundMarkerView.cs` | 170 | GroundMarkerView | VFXFinal · A8 · contrato v1 |
| `ExplosionDeduperTests.cs` | 169 | ExplosionDeduperTests | VFXFinal · WP-12 · contrato v2-SP |
| `Pp03_VinetaDanoController.cs` | 167 | Pp03_VinetaDanoControllerSettings, Pp03_VinetaDanoController | VFXFinal · A5 · contrato v1 |
| `Ps02_EscombrosViewConfig.cs` | 166 | Ps02_EscombrosViewConfig | VFXFinal · A4 · contrato v1 |
| `MaterialDriverTests.cs` | 166 | MaterialDriverTests | VFXFinal · WP-14 · contrato v1 |
| `Lg07_RecogerItemPlayTests.cs` | 165 | Lg07_RecogerItemPlayTests | VFXFinal · WP-23 · contrato v2-SP |
| `OutlineStyleConfig.cs` | 164 | OutlineStyleConfig | VFXFinal · A8 · contrato v1 |
| `SpSurfaceLookup.cs` | 164 | SpSurfaceLookup, Names | VFXFinal · WP-13 · contrato v2-SP |
| `Ex04_TrazadorasView.cs` | 164 | Ex04_TrazadorasView | VFXFinal · A9 · contrato v1 |
| `EffectInstallerAssetGateTests.cs` | 163 | EffectInstallerAssetGateTests, FakeEffectAsset, FakeModelAsset | VFXFinal · WP-10 · contrato v2-SP |
| `SpEffectPreview.cs` | 162 | SpEffectPreview, Recipe | VFXFinal · WP-26 · contrato v2-SP |
| `SpGrenadeAdapter.cs` | 161 | SpGrenadeAdapter, Track | VFXFinal · WP-13 · contrato v2-SP |
| `Lg02_BurstPlan.cs` | 161 | Lg02_BurstPlan, Lg02_BurstTuning, Lg02_BurstMath | VFXFinal · WP-20 · contrato v2-SP |
| `ScenePlan.cs` | 160 | ScenePlan | VFXFinal · WP-25 · contrato v2-SP |
| `Lg07_RecogerItemMath.cs` | 160 | Lg07_RecogerItemMath | VFXFinal · WP-23 · contrato v2-SP |
| `SpBallisticsAdapter.cs` | 160 | SpBallisticsAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SpCombatAdapter.cs` | 160 | SpCombatAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SignalSmokeModel.cs` | 160 | SignalSmokeSettings, SignalSmokeModel, Flare | VFXFinal · WP-13A · contrato v1 |
| `DegradedEffectTuningTests.cs` | 160 | DegradedEffectTuningTests, FixedTuning | VFXFinal · WP-29 · contrato v2-SP |
| `SpBridgeTests.cs` | 160 | SpBridgeTests | VFXFinal · WP-13 · regresiones de la integración SP |
| `SpVariantContractTests.cs` | 160 | SpVariantContractTests | VFXFinal · WP-25b · contrato v2-SP |
| `Lg07Lg09_PlaySupport.cs` | 158 | Lg07Lg09_PlayScope | VFXFinal · WP-23 · contrato v2-SP |
| `ModelRig.cs` | 157 | ModelRig | VFXFinal · WP-11 · contrato v2-SP |
| `Lg10_VictoriaMath.cs` | 156 | Lg10_VictoriaMath | VFXFinal · WP-24 · contrato v2-SP |
| `BallisticsModel.cs` | 156 | BallisticsMode, BallisticsSettings, BallisticsModel | VFXFinal · WP-13B · contrato v1 |
| `Lg03_BajaConfirmadaPlayTests.cs` | 155 | Lg03_BajaConfirmadaPlayTests | VFXFinal · WP-21 · contrato v2-SP |
| `Lg05MultibajaController.cs` | 154 | Lg05MultibajaController | VFXFinal · WP-21 · contrato v2-SP |
| `PerfReportTests.cs` | 153 | PerfReportTests | VFXFinal · WP-29 · contrato v2-SP |
| `ViewScope.cs` | 153 | ViewScope | VFXFinal · WP-14 · contrato v1 |
| `MannequinRig.cs` | 153 | MannequinRig | VFXFinal · A2 · contrato v1 |
| `Lg01_MarkerStyle.cs` | 151 | Lg01_MarkerTuning, Lg01_MarkerStyle | VFXFinal · WP-20 · contrato v2-SP |
| `StreakMirrorModel.cs` | 150 | StreakMirrorModel | VFXFinal · WP-11 · contrato v2-SP |
| `DestructibleMirrorModelTests.cs` | 150 | DestructibleMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `CursadaControllerTests.cs` | 149 | CursadaControllerTests, RecordingOutput | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `Lg10_VictoriaController.cs` | 148 | Lg10_VictoriaController | VFXFinal · WP-24 · contrato v2-SP |
| `QualityQuotaTableTests.cs` | 148 | QualityQuotaTableTests | VFXFinal · WP-29 · contrato v2-SP |
| `Ex02_PropagacionFuegoView.cs` | 147 | Ex02_PropagacionFuegoView, Slot | VFXFinal · A3 · contrato v1 |
| `SurfaceClassifier.cs` | 146 | SurfaceClassifier | VFXFinal · WP-12 · contrato v2-SP |
| `LevelSegmentModelTests.cs` | 146 | LevelSegmentModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineBudgetTopKTests.cs` | 146 | OutlineBudgetTopKTests | VFXFinal · WP-29 · contrato v2-SP |
| `FakeOptionsView.cs` | 146 | FakeOptionsView, FakeEffectPreview | VFXFinal · WP-26 · contrato v2-SP |
| `TestScope.cs` | 146 | TestScope | VFXFinal · WP-14 · contrato v1 |
| `SpCameraBinder.cs` | 145 | SpCameraBinder | VFXFinal · WP-13 · contrato v2-SP |
| `SpOutlineProbe.cs` | 144 | SpOutlineProbe | VFXFinal · WP-13 · contrato v2-SP |
| `DestructibleMirrorModel.cs` | 144 | DestructibleMirrorModel, Entry | VFXFinal · WP-11 · contrato v2-SP |
| `Ex03_ImpactProfile.cs` | 143 | Ex03_ImpactProfile | VFXFinal · A6 · contrato v1 |
| `SpPortsProvider.cs` | 143 | SpPortsProvider | VFXFinal · WP-13 · contrato v2-SP |
| `Ps04_SalpicaduraSangreController.cs` | 142 | Ps04_SalpicaduraSangreControllerSettings, Ps04_SalpicaduraSangreController | VFXFinal · A6 · contrato v1 |
| `OutlineFrameData.cs` | 142 | OutlineFrameData | VFXFinal · WP-17 · contrato v1 |
| `GrabadorHistoria.cs` | 142 | Grabador | maniobras), cada uno con su entrada y su radio; el de clima completo, con victoria y cierre. Al final, el diario. Los ti… |
| `OutlineHiddenFillPass.cs` | 141 | OutlineHiddenFillPass, PassData | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `CameraShaderGlobalsTests.cs` | 140 | CameraShaderGlobalsTests | VFXFinal · WP-14 · contrato v1 |
| `Ps02_EscombrosController.cs` | 139 | Ps02_EscombrosControllerSettings, Ps02_EscombrosController | VFXFinal · A4 · contrato v1 |
| `InputSystemInputSource.cs` | 139 | InputSystemInputSource | VFXFinal · WP-P5 · contrato v2-SP |
| `Lg05_MultibajaPlayTests.cs` | 139 | Lg05_MultibajaPlayTests | VFXFinal · WP-21 · contrato v2-SP |
| `ExplosionMirrorModelTests.cs` | 138 | ExplosionMirrorModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `ShTr04_CharcoSangreView.cs` | 138 | ShTr04_CharcoSangreView | / <summary> / SH-TR-04: charcos de sangre. Vista de conjunto: precalienta el pool de <see cref="BloodPoolDecalView"/> (t… |
| `GrabadorModos.cs` | 138 | GrabadorModos | Solo para la copia de compilacion: -audiomodo moba|rts|bandera|moto|lancha|artillero|vias|temporal|historia |
| `ShOp03_CarbonizacionController.cs` | 137 | ShOp03_CarbonizacionControllerSettings, ShOp03_CarbonizacionController, Shown | VFXFinal · A1 · contrato v1 |
| `SpInstanceHooks.cs` | 136 | SpInstanceHooks | VFXFinal · WP-13 · contrato v2-SP |
| `ExplosionMirrorModel.cs` | 136 | ExplosionMirrorModel, Recent | VFXFinal · WP-11 · contrato v2-SP |
| `ShEl04_DistorsionCalorView.cs` | 136 | ShEl04_DistorsionCalorView, Slot | / <summary> / SH-EL-04 · Distorsión de calor. Escucha <see cref="HeatHazeCue"/> (una fuente = un SourceId): alquila un /… |
| `Lg07_RecogerItemViewConfig.cs` | 135 | Lg07_RecogerItemViewConfig | VFXFinal · WP-23 · contrato v2-SP |
| `ShTr02_VidrioRotoController.cs` | 135 | ShTr02_VidrioRotoControllerSettings, ShTr02_VidrioRotoController | VFXFinal · A4 · contrato v1 |
| `PerformanceBudgetEvaluator.cs` | 135 | PerformanceBudgetEvaluator | VFXFinal · WP-29 · contrato v2-SP |
| `OutlineBudgetTopK.cs` | 135 | OutlineBudgetTopK | VFXFinal · WP-29 · contrato v2-SP |
| `Lg07_RecogerItemController.cs` | 134 | Lg07_RecogerItemControllerSettings, Lg07_RecogerItemController | VFXFinal · WP-23 · contrato v2-SP |
| `PhaseTracker.cs` | 133 | PhaseTracker | VFXFinal · WP-12 · contrato v2-SP |
| `SpPickupOutlineProbe.cs` | 133 | SpPickupOutlineProbe | VFXFinal · WP-25 · contrato v2-SP |
| `FileSettingsStorage.cs` | 133 | FileSettingsStorage | VFXFinal · WP-14 · contrato v2-SP |
| `CueViewBehaviour.cs` | 133 | CueViewBehaviour | VFXFinal · WP-14 · contrato v1 |
| `PickupModel.cs` | 132 | PickupModel, Recent | VFXFinal · WP-11 · contrato v2-SP |
| `PhaseMap.cs` | 131 | PhaseMap | VFXFinal · WP-12 · contrato v2-SP |
| `SpDressingMeshes.cs` | 131 | SpDressingMeshes | VFXFinal · auditoría 25/12 |
| `Lg06_ObjetivoCumplidoViewConfig.cs` | 130 | Lg06_ObjetivoCumplidoViewConfig | VFXFinal · WP-22 · contrato v2-SP |
| `Ps01_ExplosionBombardeoController.cs` | 130 | Ps01_ExplosionBombardeoControllerSettings, Ps01_ExplosionBombardeoController | VFXFinal · A6 · contrato v1 |
| `OutlineMarkPass.cs` | 130 | OutlineMarkPass, PassData | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `Lg09_AchievementRecipes.cs` | 130 | Lg09_AchievementRecipes | VFXFinal · WP-23 · contrato v2-SP |
| `AudioTestKit.cs` | 130 | FakeAudioSink, Shot, Loop | VFXFinal · WP-15 · contrato v2-SP |
| `ImageProbeTests.cs` | 130 | ImageProbeTests | VFXFinal · WP-14 · contrato v1 |
| `Ex06_ClimaViewConfig.cs` | 129 | Ex06_ClimaViewConfig | VFXFinal · A7 · contrato v1 |
| `OptionsUi.cs` | 129 | OptionsUi | VFXFinal · WP-26 · contrato v2-SP |
| `SpRegistrationAdapter.cs` | 129 | SpRegistrationAdapter | VFXFinal · WP-25 · contrato v2-SP |
| `ShTr01_VegetacionVientoController.cs` | 128 | ShTr01_VegetacionVientoControllerSettings, ShTr01_VegetacionVientoController | VFXFinal · A3 · contrato v1 |
| `ShowcaseHelpPanel.cs` | 128 | ShowcaseHelpPanel | VFXFinal · WP-18 · contrato v1 · WP-27: ayuda de las filas 1 a 9 |
| `PickupModelTests.cs` | 128 | PickupModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `SurfaceRuleTable.cs` | 127 | SurfaceRuleTable | VFXFinal · WP-12 · contrato v2-SP |
| `FichaText.cs` | 127 | FichaText | VFXFinal · WP-12 · contrato v1 · CategoryLabel y ControlLabel: WP-10 · contrato v2-SP |
| `EffectCostTable.cs` | 127 | EffectCostTable | VFXFinal · WP-29 · contrato v2-SP |
| `MetricsRouteLogicTests.cs` | 127 | MetricsRouteLogicTests | VFXFinal · WP-29 · contrato v2-SP |
| `Lg03_Lg05_TestKit.cs` | 126 | Lg0305Tuning, Lg0305Ports, Lg0305CodeInstaller | VFXFinal · WP-21 · contrato v2-SP |
| `LevelEffectTableTests.cs` | 126 | LevelEffectTableTests | VFXFinal · WP-25 · contrato v2-SP |
| `Pp01_ShockExplosionController.cs` | 125 | Pp01_ShockExplosionControllerSettings, Pp01_ShockExplosionController | VFXFinal · A5 · contrato v1 |
| `FactLog.cs` | 125 | FactLog | VFXFinal · WP-11 · contrato v2-SP |
| `SpExplosionAdapter.cs` | 124 | SpExplosionAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SpFireWatch.cs` | 124 | SpFireWatch | VFXFinal · WP-13 · contrato v2-SP |
| `SpIntegrationSwitch.cs` | 124 | SpIntegrationSwitch | VFXFinal · WP-13 · contrato v2-SP |
| `Ex03_ImpactosBalaScenario.cs` | 124 | Ex03_ImpactosBalaScenario | VFXFinal · A6 · contrato v1 |
| `Lg10_VictoriaControllerSettings.cs` | 123 | Lg10_VictoriaControllerSettings | VFXFinal · WP-24 · contrato v2-SP |
| `SettingsRepository.cs` | 123 | LoadStatus, SettingsRepository | VFXFinal · WP-14 · contrato v2-SP |
| `SpEntityIds.cs` | 122 | SpEntityIds | VFXFinal · WP-13 · contrato v2-SP |
| `Ex05_CrateresViewConfig.cs` | 121 | CraterSurfaceTint, Ex05_CrateresViewConfig | VFXFinal · A7 · contrato v1 |
| `SpBridgeExtensions.cs` | 121 | SpBridgeExtensions | VFXFinal · WP-25 · contrato v2-SP |
| `OutlineCameraSettings.cs` | 121 | OutlineCameraSettings | VFXFinal · WP-17 · contrato v1 |
| `QualityQuotas.cs` | 121 | QualityQuotas | VFXFinal · WP-29 · contrato v2-SP |
| `Lg05_MultibajaViewConfig.cs` | 120 | Lg05_MultibajaViewConfig | VFXFinal · WP-21 · contrato v2-SP |
| `SpPauseMenuHook.cs` | 120 | SpPauseMenuHook | VFXFinal · WP-26 · contrato v2-SP |
| `Lg08Lg10_GraphTests.cs` | 120 | Lg08Lg10_GraphTests | VFXFinal · WP-24 · contrato v2-SP |
| `SoundTable.cs` | 119 | SoundEntry, SoundTable | VFXFinal · WP-14 · contrato v1 |
| `OptionRow.cs` | 119 | OptionRow | VFXFinal · WP-26 · contrato v2-SP |
| `ExplosionLightView.cs` | 119 | ExplosionLightView | VFXFinal · A6 · contrato v1 |
| `SoundCueController.cs` | 118 | SoundCueControllerSettings, SoundCueController | VFXFinal · WP-15 · contrato v1 |
| `RendererIndexResolver.cs` | 118 | RendererIndexResolver | VFXFinal · WP-P4 · contrato v2-SP |
| `Ec01_BombardeoAereoScenario.cs` | 118 | Ec01_BombardeoAereoScenario | VFXFinal · A8 · contrato v1 |
| `GameSoundControllerTests.cs` | 118 | GameSoundControllerTests | VFXFinal · WP-15 · contrato v2-SP |
| `SpGlassPanes.cs` | 117 | SpGlassPanes, Pane | VFXFinal · auditoría 25/12 (SH-TR-02) |
| `VariantesImpacto.cs` | 117 | VariantesImpacto | VFXFinal · Fase Coherencia · P2.11: impactos, escombros, sangre, trazadoras y vidrio · contrato v2-SP |
| `Lg10_VictoriaTimeline.cs` | 116 | Lg10_VictoriaTimeline | VFXFinal · WP-24 · contrato v2-SP |
| `SpChargeHooks.cs` | 116 | SpChargeHooks | VFXFinal · WP-13 · contrato v2-SP |
| `SpVfxCounters.cs` | 116 | SpVfxCounters | VFXFinal · WP-29 · contrato v2-SP |
| `ProjectRenderingProfile.cs` | 116 | ProjectRenderingProfile | VFXFinal · WP-P4 · contrato v2-SP |
| `SpMissionState.cs` | 114 | SpMissionState | VFXFinal · WP-13 · contrato v2-SP |
| `NameTokenizer.cs` | 113 | NameTokenizer | VFXFinal · WP-12 · contrato v2-SP |
| `ShTr04_CharcoSangreViewConfig.cs` | 113 | ShTr04_CharcoSangreViewConfig, ShTr04_CharcoSangreCurves | VFXFinal · A2 · contrato v1 |
| `ShEl02_BrasasController.cs` | 113 | ShEl02_BrasasControllerSettings, ShEl02_BrasasController | VFXFinal · A1 · contrato v1 |
| `Ec04_MuerteSoldadoScenario.cs` | 113 | Ec04_MuerteSoldadoScenario | VFXFinal · A2 · contrato v1 |
| `SgDslTests.cs` | 113 | SgDslTests | VFXFinal · WP-16 · contrato v1 |
| `StationAnchors.cs` | 112 | StationAnchors | VFXFinal · WP-18 · contrato v1 |
| `Ps03_FuegoChispasViewConfig.cs` | 111 | Ps03_FuegoChispasViewConfig | VFXFinal · A7 · contrato v1 |
| `SpPanelInput.cs` | 111 | SpPanelInput | VFXFinal · WP-26 · contrato v2-SP |
| `VfxDslPlayModeTests.cs` | 111 | VfxDslPlayModeTests | VFXFinal · WP-16 · contrato v1 |
| `GatedCueBus.cs` | 110 | GatedCueBus | VFXFinal · WP-10 · contrato v2-SP |
| `EffectRoster.cs` | 110 | EffectRoster | VFXFinal · WP-10 · contrato v2-SP |
| `LegacyInputSource.cs` | 110 | LegacyInputSource | VFXFinal · WP-P5 · contrato v2-SP |
| `LevelCheckCriteriaTests.cs` | 110 | LevelCheckCriteriaTests | VFXFinal · WP-25 · contrato v2-SP |
| `Ex05_CrateresController.cs` | 109 | Ex05_CrateresControllerSettings, Ex05_CrateresController | VFXFinal · A7 · contrato v1 |
| `SpSettingsHub.cs` | 108 | SpSettingsHub | VFXFinal · WP-13 · contrato v2-SP |
| `AchievementSettings.cs` | 108 | AchievementSettings | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineHaloPass.cs` | 108 | OutlineHaloPass, PassData | VFXFinal · WP-P2 · contrato v2-SP · origen WP-17 (contrato v1) |
| `SettingsDefaults.cs` | 108 | SettingsDefaults | VFXFinal · WP-14 · contrato v2-SP |
| `Ec03_DestruccionEtapasScenario.cs` | 108 | Ec03_DestruccionEtapasScenario | VFXFinal · A4 · contrato v1 |
| `ShowcaseCompositionRoot.cs` | 108 | ShowcaseCompositionRoot, ShowcaseLog | VFXFinal · WP-18 · contrato v1 |
| `StationDiagnosticTests.cs` | 108 | StationDiagnosticTests | / <summary> / INT-3 (herramienta de integración, categoría "Diag"): corre una vuelta de cada estación de <c>-vfxStations… |
| `Ps04_SalpicaduraSangreViewConfig.cs` | 107 | Ps04_GroundHeightMode, Ps04_SalpicaduraSangreViewConfig | VFXFinal · A6 · contrato v1 |
| `Lg01_MarcadorImpactoController.cs` | 106 | Lg01_MarcadorImpactoController | VFXFinal · WP-20 · contrato v2-SP |
| `XorShiftRandom.cs` | 106 | XorShiftRandom | VFXFinal · WP-10 · contrato v1 |
| `PrefabSwapRuleSet.cs` | 106 | PrefabSwapRuleSet, Key | VFXFinal · WP-25 · contrato v2-SP |
| `HitAttributionSettings.cs` | 106 | HitAttributionSettings | VFXFinal · WP-11 · contrato v2-SP |
| `SegmentMapper.cs` | 105 | SegmentMapper | VFXFinal · WP-12 · contrato v2-SP |
| `ShEl01_OutlineScenario.cs` | 104 | ShEl01_OutlineScenario | VFXFinal · A8 · contrato v1 |
| `SurfaceClassifierCoverageTests.cs` | 104 | SurfaceClassifierCoverageTests | VFXFinal · WP-12 · contrato v2-SP |
| `Lg07Lg09_TestSupport.cs` | 104 | Lg07Lg09_FakeTuning, Lg07Lg09_Ports, Lg07Lg09_CueLog | VFXFinal · WP-23 · contrato v2-SP |
| `Lg03_BajaConfirmadaViewConfig.cs` | 103 | Lg03_BajaConfirmadaViewConfig | VFXFinal · WP-21 · contrato v2-SP |
| `LevelCheckCriteria.cs` | 102 | LevelCheckCriteria | VFXFinal · WP-25 · contrato v2-SP |
| `Ex01_HumoBengalaViewConfig.cs` | 102 | Ex01_HumoBengalaViewConfig | VFXFinal · A6 · contrato v1 |
| `ViewRegistryTests.cs` | 102 | ViewRegistryTests, IItem, Item | VFXFinal · WP-14 · contrato v1 |
| `SettingsMigrator.cs` | 101 | MigrationOutcome, SettingsMigrator | VFXFinal · WP-14 · contrato v2-SP |
| `EffectRosterTests.cs` | 100 | EffectRosterTests | VFXFinal · WP-10 · contrato v2-SP |
| `SoundRule.cs` | 98 | SoundRule | VFXFinal · WP-15 · contrato v2-SP |
| `PrefabSwapRules.cs` | 98 | PrefabSwapRules | VFXFinal · WP-25 · contrato v2-SP |
| `Lg09_MedallaLogroMath.cs` | 98 | Lg09_MedallaLogroMath | VFXFinal · WP-23 · contrato v2-SP |
| `SpBridgeSettings.cs` | 98 | SpBridgeSettings | VFXFinal · WP-13 · contrato v2-SP |
| `CameraShakeView.cs` | 98 | CameraShakeView | VFXFinal · WP-14 · contrato v1 |
| `WindCueController.cs` | 97 | WindCueControllerSettings, WindCueController | VFXFinal · WP-15 · contrato v1 |
| `SpBridgeContext.cs` | 97 | SpBridgeContext | VFXFinal · WP-13 · contrato v2-SP |
| `LevelSegmentModel.cs` | 97 | LevelSegmentModel | VFXFinal · WP-11 · contrato v2-SP |
| `LogroShowcase.cs` | 96 | LogroShowcase | VFXFinal · WP-27 · contrato v2-SP |
| `PunteriaDelPiloto.cs` | 96 | PunteriaDelPiloto, Candidato | Punteria firme del piloto de grabacion. El defecto que corrige (pedido del usuario al ver el video v8: "se mueve erratic… |
| `Lg09_MedallaLogroCatalog.cs` | 95 | Lg09_Emblem, Lg09_MedallaLogroCatalog | VFXFinal · WP-23 · contrato v2-SP |
| `Lg08_MisionCumplidaControllerSettings.cs` | 95 | Lg08_MisionCumplidaControllerSettings | VFXFinal · WP-24 · contrato v2-SP |
| `OptionsPanelModel.cs` | 95 | OptionsPanelModel | VFXFinal · WP-26 · contrato v2-SP |
| `CursadaGameInstallers.cs` | 95 | CursadaGameInstallers, SwitchedOutput | VFXFinal · WP-28 · efectos de cursada (U-03) · adaptador al juego (sin asmdef; Assembly-CSharp) |
| `Ex04_TrazadorasController.cs` | 94 | Ex04_TrazadorasControllerSettings, Ex04_TrazadorasController | VFXFinal · A9 · contrato v1 |
| `VfxDslTests.cs` | 93 | VfxDslTests | VFXFinal · WP-16 · contrato v1 |
| `ScoreModelTests.cs` | 93 | ScoreModelTests | VFXFinal · WP-11 · contrato v2-SP |
| `FrameStatsCalculatorTests.cs` | 93 | FrameStatsCalculatorTests | VFXFinal · WP-29 · contrato v2-SP |
| `PusherMover.cs` | 93 | PusherMover | VFXFinal · A3 · contrato v1 |
| `Lg08_BannerText.cs` | 92 | Lg08_BannerText | VFXFinal · WP-24 · contrato v2-SP |
| `Lg04_RachaBajasControllerSettings.cs` | 92 | Lg04_RachaBajasControllerSettings | VFXFinal · WP-22 · contrato v2-SP |
| `ScoreModel.cs` | 92 | ScoreModel | VFXFinal · WP-11 · contrato v2-SP |
| `Lg05_MultibajaScenario.cs` | 92 | Lg05_MultibajaScenario | VFXFinal · WP-21 · contrato v2-SP |
| `CameraShakeConfig.cs` | 91 | CameraShakeSettings, CameraShakeConfig | VFXFinal · WP-14 · contrato v1 |
| `ShEl03_DisolucionController.cs` | 91 | ShEl03_DisolucionControllerSettings, ShEl03_DisolucionController | VFXFinal · A2 · contrato v1 |
| `SpMetricsHarness.cs` | 91 | SpMetricsHarness | VFXFinal · WP-29 · contrato v2-SP |
| `SettingsCueScalers.cs` | 91 | SettingsCueScalers | VFXFinal · WP-14 · contrato v2-SP |
| `ShOp01_DegradacionScenario.cs` | 91 | ShOp01_DegradacionScenario | VFXFinal · A1 · contrato v1 |
| `ShOp04_SangreEscurridaViewConfig.cs` | 90 | ShOp04_SangreEscurridaViewConfig, ShOp04_SangreEscurridaCurves | VFXFinal · A2 · contrato v1 |
| `SpObjectiveAdapter.cs` | 90 | SpObjectiveAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SpLevelEffectTuning.cs` | 90 | SpLevelEffectTuning | VFXFinal · WP-25 · contrato v2-SP |
| `LogroSeedScenesTests.cs` | 90 | LogroSeedScenesTests | VFXFinal · WP-25 · contrato v2-SP |
| `SettingsMigratorTests.cs` | 90 | SettingsMigratorTests | VFXFinal · WP-14 · contrato v2-SP |
| `PerfMarkdown.cs` | 89 | PerfMarkdown | VFXFinal · WP-29 · contrato v2-SP |
| `LevelsTestFiles.cs` | 89 | LevelsTestFiles | VFXFinal · WP-25 · contrato v2-SP |
| `SpPhaseProbe.cs` | 88 | SpPhaseProbe | VFXFinal · WP-13 · contrato v2-SP |
| `QualityQuotaTable.cs` | 88 | QualityQuotaTable | VFXFinal · WP-29 · contrato v2-SP |
| `ShEl03_DisolucionScenario.cs` | 88 | ShEl03_DisolucionScenario | VFXFinal · A2 · contrato v1 |
| `EntityIdMap.cs` | 87 | EntityIdMap | VFXFinal · WP-12 · contrato v2-SP |
| `ShEl01_OutlineController.cs` | 87 | ShEl01_OutlineControllerSettings, ShEl01_OutlineController | VFXFinal · A8 · contrato v1 |
| `Lg09_MedalQueue.cs` | 87 | Lg09_MedalQueue | VFXFinal · WP-23 · contrato v2-SP |
| `SpPerformanceGovernor.cs` | 87 | SpPerformanceGovernor | VFXFinal · WP-29 · contrato v2-SP |
| `SpDressingArtillery.cs` | 87 | SpDressingArtillery | VFXFinal · auditoría 25/12 (EC-01) |
| `FakeInstallContext.cs` | 87 | FakeInstallContext | VFXFinal · WP-11 · contrato v2-SP |
| `Lg04_AuraMath.cs` | 87 | Lg04_AuraMath | VFXFinal · WP-22 · contrato v2-SP |
| `CursadaOutpostTests.cs` | 86 | CursadaOutpostTests | VFXFinal · cursada dentro del juego (G-D) |
| `TramoProfiles.cs` | 86 | TramoProfiles | VFXFinal · WP-25 · contrato v2-SP |
| `SpGlassAdapter.cs` | 86 | SpGlassAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `LevelEffectProfile.cs` | 86 | LevelEffectProfile | VFXFinal · WP-25 · contrato v2-SP |
| `ShellStreakView.cs` | 86 | ShellStreakView | VFXFinal · A8 · contrato v1 |
| `GrabadorGalerias.cs` | 86 | Grabador | La carga del menu pasa por SC_Loading y no tarda siempre lo mismo: se espera a que GALERIAS este de nuevo abierta. |
| `ShTr01_VegetacionVientoViewConfig.cs` | 85 | ShTr01_VegetacionVientoViewConfig, WindMode | VFXFinal · A3 · contrato v1 |
| `Lg02_DestelloCabezaController.cs` | 85 | Lg02_DestelloCabezaController | VFXFinal · WP-20 · contrato v2-SP |
| `Ex04_TrazadorasScenario.cs` | 85 | Ex04_TrazadorasScenario | VFXFinal · A9 · contrato v1 |
| `ScenePlanTests.cs` | 85 | ScenePlanTests | VFXFinal · WP-25 · contrato v2-SP |
| `Lg08_BannerStyle.cs` | 84 | Lg08_BannerStyle | VFXFinal · WP-24 · contrato v2-SP |
| `Ex02_PropagacionFuegoController.cs` | 84 | Ex02_PropagacionFuegoControllerSettings, Ex02_PropagacionFuegoController | VFXFinal · A3 · contrato v1 |
| `Ps01_ExplosionBombardeoScenario.cs` | 84 | Ps01_ExplosionBombardeoScenario | VFXFinal · A6 · contrato v1 |
| `Ec01_BombardeoAereoViewConfig.cs` | 83 | Ec01_BombardeoAereoViewConfig, Ec01_BombardeoAereoMath | VFXFinal · A8 · contrato v1 |
| `Lg02_DestelloCabezaViewConfig.cs` | 83 | Lg02_DestelloCabezaViewConfig | VFXFinal · WP-20 · contrato v2-SP |
| `CueScalerTable.cs` | 83 | CueScalerTable | VFXFinal · WP-10 · contrato v2-SP |
| `SpFireProbe.cs` | 83 | SpFireProbe | VFXFinal · WP-13 · contrato v2-SP |
| `PerfRun.cs` | 83 | PerfRun | VFXFinal · WP-29 · contrato v2-SP |
| `LevelGateTests.cs` | 83 | LevelGateTests | VFXFinal · WP-25 · contrato v2-SP |
| `ViewRegistry.cs` | 83 | ViewRegistry | VFXFinal · WP-14 · contrato v1 |
| `GrabadorMenu.cs` | 83 | Grabador | Muestra el boton elegido un momento y lo aprieta, como con teclado. |
| `Ex02_PropagacionFuegoViewConfig.cs` | 82 | Ex02_PropagacionFuegoViewConfig | VFXFinal · A3 · contrato v1 |
| `LevelEffectRow.cs` | 81 | LevelEffectRow | VFXFinal · WP-25 · contrato v2-SP |
| `TickRegistry.cs` | 81 | TickRegistry | VFXFinal · WP-15 · contrato v1 |
| `Ps02_DebrisProfile.cs` | 81 | Ps02_DebrisProfile | VFXFinal · A4 · contrato v1 |
| `ShEl03_DisolucionViewConfig.cs` | 81 | ShEl03_DisolucionViewConfig, ShEl03_DisolucionCurves | VFXFinal · A2 · contrato v1 |
| `ObjectivePhaseObserved.cs` | 81 | ObjectivePhaseObserved | VFXFinal · WP-10 · contrato v2-SP |
| `SpCommandPublisher.cs` | 81 | SpCommandPublisher | VFXFinal · WP-13 · contrato v2-SP |
| `PrefabSwapRulesTests.cs` | 81 | PrefabSwapRulesTests | VFXFinal · WP-25 · contrato v2-SP |
| `DamageStageMapper.cs` | 80 | DamageStageMapper | VFXFinal · WP-12 · contrato v2-SP |
| `SegmentMasks.cs` | 80 | SegmentMasks | VFXFinal · WP-25 · contrato v2-SP |
| `Ex03_ImpactosBalaViewConfig.cs` | 80 | Ex03_ImpactosBalaViewConfig | VFXFinal · A6 · contrato v1 |
| `Lg04_RachaBajasViewConfig.cs` | 80 | Lg04_RachaBajasViewConfig | VFXFinal · WP-22 · contrato v2-SP |
| `ShowcaseInputMapper.cs` | 80 | ShowcaseInputMapper | VFXFinal · WP-P5 · contrato v2-SP · WP-27: filas 8 y 9 (logros) |
| `CursadaPassModelTests.cs` | 79 | CursadaPassModelTests | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `PlannedSound.cs` | 79 | PlannedSound | VFXFinal · WP-15 · contrato v2-SP |
| `TramoProfile.cs` | 78 | TramoProfile | VFXFinal · WP-25 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoControllerSettings.cs` | 78 | Lg06_ObjetivoCumplidoControllerSettings | VFXFinal · WP-22 · contrato v2-SP |
| `ShowcaseInput.cs` | 78 | ShowcaseInput | VFXFinal · WP-18 · contrato v1 · WP-P5 contrato v2-SP (Input System) |
| `ShOp04_SangreEscurridaScenario.cs` | 78 | ShOp04_SangreEscurridaScenario | VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): segundo disparo a 2,5 s y de 40 |
| `GrabadorTipos.cs` | 78 | Grabador | escuadra comprada y pelea contra la linea comun del rival; el registro dice que hizo cada uno. |
| `Lg08_MisionCumplidaMath.cs` | 77 | Lg08_MisionCumplidaMath | VFXFinal · WP-24 · contrato v2-SP |
| `SpSceneTable.cs` | 77 | SpSceneTable | VFXFinal · WP-13 · contrato v2-SP |
| `SpStreakProbe.cs` | 77 | SpStreakProbe | VFXFinal · WP-13 · contrato v2-SP |
| `Lg03_BajaConfirmadaScenario.cs` | 77 | Lg03_BajaConfirmadaScenario | VFXFinal · WP-21 · contrato v2-SP |
| `Lg04_RachaBajasScenario.cs` | 77 | Lg04_RachaBajasScenario | VFXFinal · WP-22 · contrato v2-SP |
| `EffectCatalog.cs` | 76 | EffectCatalog | VFXFinal · WP-12 · contrato v1 · FindByNumber: WP-10 · contrato v2-SP |
| `Lg03BajaController.cs` | 76 | Lg03BajaController | VFXFinal · WP-21 · contrato v2-SP |
| `SegmentMapperTests.cs` | 76 | SegmentMapperTests | VFXFinal · WP-12 · contrato v2-SP |
| `FrameStatsCalculator.cs` | 75 | FrameStatsCalculator | VFXFinal · WP-29 · contrato v2-SP |
| `Ps02_EscombrosScenario.cs` | 75 | Ps02_EscombrosScenario | VFXFinal · A4 · contrato v1 |
| `TramoProfilesTests.cs` | 75 | TramoProfilesTests | VFXFinal · WP-25 · contrato v2-SP |
| `Lg01_MarcadorImpactoViewConfig.cs` | 74 | Lg01_MarcadorImpactoViewConfig | VFXFinal · WP-20 · contrato v2-SP |
| `LoadSchedule.cs` | 74 | LoadSchedule | VFXFinal · WP-29 · contrato v2-SP |
| `EntityIdMapTests.cs` | 74 | EntityIdMapTests, EqualToEverything | VFXFinal · WP-12 · contrato v2-SP |
| `OcclusionSwapPolicyTests.cs` | 74 | OcclusionSwapPolicyTests | VFXFinal · WP-25 · contrato v2-SP |
| `ViewCameras.cs` | 74 | ViewCameras | VFXFinal · WP-14 · contrato v1 |
| `ControllerBase.cs` | 73 | ControllerBase | VFXFinal · WP-15 · contrato v1 |
| `LevelSegmentSettings.cs` | 73 | LevelSegmentSettings | VFXFinal · WP-11 · contrato v2-SP |
| `Lg01_MarcadorImpactoScenario.cs` | 73 | Lg01_MarcadorImpactoScenario | VFXFinal · WP-20 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoScenario.cs` | 73 | Lg06_ObjetivoCumplidoScenario | VFXFinal · WP-22 · contrato v2-SP |
| `Lg09_MedallaLogroScenario.cs` | 73 | Lg09_MedallaLogroScenario | VFXFinal · WP-23 · contrato v2-SP |
| `Ps04_SalpicaduraSangreScenario.cs` | 73 | Ps04_SalpicaduraSangreScenario | VFXFinal · A6 · contrato v1 |
| `Lg06_BeaconMath.cs` | 73 | Lg06_BeaconMath | VFXFinal · WP-22 · contrato v2-SP |
| `ConsignaChecks.cs` | 72 | ConsignaChecks | VFXFinal · WP-12 · contrato v1 |
| `Ex03_ImpactosBalaController.cs` | 72 | Ex03_ImpactosBalaController | VFXFinal · A6 · contrato v1 |
| `SpVisualFuel.cs` | 72 | SpVisualFuel | VFXFinal · Integrador G4 · PED-G3-14: fuentes de combustión VISUAL de la Operación |
| `Lg02_DestelloCabezaScenario.cs` | 72 | Lg02_DestelloCabezaScenario | VFXFinal · WP-20 · contrato v2-SP |
| `PerfTestFiles.cs` | 72 | PerfTestFiles | VFXFinal · WP-29 · contrato v2-SP |
| `Ex01_HumoBengalaController.cs` | 71 | Ex01_HumoBengalaController | VFXFinal · A6 · contrato v1 |
| `SpVehicleAdapter.cs` | 71 | SpVehicleAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `VitalsMirrorSettings.cs` | 71 | VitalsMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `ShowcaseEnums.cs` | 71 | ShowcaseMode, ShowcaseCommand, StationActivity | VFXFinal · WP-18 · contrato v1 |
| `CueScalerTableTests.cs` | 71 | CueScalerTableTests | VFXFinal · WP-10 · contrato v2-SP |
| `Ec02_GranadaIncendiariaViewConfig.cs` | 70 | Ec02_GranadaIncendiariaViewConfig | VFXFinal · A9 · contrato v1 |
| `SpPassMaterialOverride.cs` | 70 | SpPassMaterialOverride | VFXFinal · visibilidad en el juego · contrato v2-SP |
| `SpLevelSegmentListener.cs` | 70 | SpLevelSegmentListener | VFXFinal · WP-25 · contrato v2-SP |
| `SpOutlineObjectives.cs` | 70 | SpOutlineObjectives | VFXFinal · WP-13 · contrato v2-SP |
| `Lg07_RecogerItemScenario.cs` | 70 | Lg07_RecogerItemScenario | VFXFinal · WP-23 · contrato v2-SP |
| `Pp03_VinetaDanoScenario.cs` | 70 | Pp03_VinetaDanoScenario | VFXFinal · A5 · contrato v1 |
| `SpGameInstallers.cs` | 69 | SpGameInstallers | VFXFinal · WP-13 · contrato v2-SP |
| `Ps03_FuegoChispasScenario.cs` | 69 | Ps03_FuegoChispasScenario | VFXFinal · A7 · contrato v1 |
| `Lg09_MedallaLogroViewConfig.cs` | 68 | Lg09_MedallaLogroViewConfig | VFXFinal · WP-23 · contrato v2-SP |
| `Lg10_FlarePlan.cs` | 68 | Lg10_FlarePlan | VFXFinal · WP-24 · contrato v2-SP |
| `SpPlayerAdapter.cs` | 68 | SpPlayerAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `Lg07Lg09_GraphTests.cs` | 68 | Lg07Lg09_GraphTests | VFXFinal · WP-23 · contrato v2-SP |
| `GrabadorRts.cs` | 68 | Grabador | — |
| `SpAudioWiring.cs` | 67 | SpAudioWiring | VFXFinal · WP-13 · contrato v2-SP |
| `SpRootProfile.cs` | 67 | SpRootProfile | VFXFinal · WP-13 · contrato v2-SP |
| `GrenadeMirrorSettings.cs` | 67 | GrenadeMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineShaderIds.cs` | 67 | OutlineShaderIds | VFXFinal · WP-17 · contrato v1 |
| `BudgetVerdict.cs` | 67 | BudgetVerdict | VFXFinal · WP-29 · contrato v2-SP |
| `PerformanceBudget.cs` | 67 | PerformanceBudget | VFXFinal · WP-29 · contrato v2-SP |
| `ShOp03_CarbonizacionScenario.cs` | 67 | ShOp03_CarbonizacionScenario | VFXFinal · A1 · contrato v1 |
| `GrabadorMoba.cs` | 67 | Grabador | hacia donde hay accion (la camara sigue al heroe que se maneja) y el log anota lo que pasa en la partida. |
| `SurfaceRuleSet.cs` | 66 | SurfaceRuleSet | VFXFinal · WP-25 · contrato v2-SP |
| `ShTr01_VegetacionVientoScenario.cs` | 66 | ShTr01_VegetacionVientoScenario | VFXFinal · A3 · contrato v1 |
| `SoundBankAsset.cs` | 65 | SoundBankAsset | VFXFinal · WP-15 · contrato v2-SP |
| `PhaseTransition.cs` | 65 | PhaseTransition | VFXFinal · WP-12 · contrato v2-SP |
| `CompositeSubscription.cs` | 65 | CompositeSubscription | VFXFinal · WP-10 · contrato v1 |
| `InterferenciaDelOficial.cs` | 65 | InterferenciaDelOficial | VFXFinal · cursada dentro del juego · CU-07 INTERFERENCIA DE SENAL en la zona de un Oficial Inhibidor |
| `SpRingObjectiveProbe.cs` | 65 | SpRingObjectiveProbe | VFXFinal · WP-13 · contrato v2-SP |
| `LevelCheckMeasures.cs` | 64 | LevelCheckMeasures | VFXFinal · WP-25 · contrato v2-SP |
| `OcclusionSwapPolicy.cs` | 64 | OcclusionSwapPolicy | VFXFinal · WP-25 · contrato v2-SP |
| `PortRegistry.cs` | 64 | PortRegistry | VFXFinal · WP-15 · contrato v1 |
| `DestructibleObserved.cs` | 64 | DestructibleObserved | VFXFinal · WP-10 · contrato v2-SP |
| `CueSpy.cs` | 64 | CueSpy | VFXFinal · WP-14 · contrato v1 |
| `BillboardY.cs` | 64 | BillboardY | VFXFinal · WP-14 · contrato v1 |
| `WindGlobalsView.cs` | 64 | WindGlobalsView | VFXFinal · WP-14 · contrato v1 |
| `LevelGate.cs` | 63 | LevelGate | VFXFinal · WP-25 · contrato v2-SP |
| `Lg03BajaSettings.cs` | 63 | Lg03BajaSettings | VFXFinal · WP-21 · contrato v2-SP |
| `OutlineColorPresets.cs` | 63 | OutlineColorPresets | VFXFinal · WP-26 · contrato v2-SP |
| `SpHighlightAdapter.cs` | 63 | SpHighlightAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `QuotaUsage.cs` | 63 | QuotaUsage | VFXFinal · WP-29 · contrato v2-SP |
| `EffectDefinition.cs` | 62 | StationLayout, CaptureThresholds, EffectDefinition | VFXFinal · WP-12 · contrato v1 · campos del catálogo v2: WP-10 · contrato v2-SP |
| `ShEl01_OutlineViewConfig.cs` | 62 | ShEl01_OutlineViewConfig | VFXFinal · A8 · contrato v1 |
| `ShOp02_TerrenoBosqueController.cs` | 62 | ShOp02_TerrenoBosqueController | VFXFinal · A1 · contrato v1 |
| `SpLoadedScenes.cs` | 62 | SpLoadedScenes | VFXFinal · WP-25 · contrato v2-SP |
| `FreeCameraController.cs` | 62 | FreeCameraController | VFXFinal · WP-18 · contrato v1 |
| `ShTr02_VidrioRotoScenario.cs` | 62 | ShTr02_VidrioRotoScenario | VFXFinal · A4 · contrato v1 |
| `ShTr03_LlamasViewConfig.cs` | 61 | ShTr03_LlamasViewConfig | VFXFinal · A3 · contrato v1 |
| `SpCheckSession.cs` | 61 | SpCheckSession | VFXFinal · WP-13 · contrato v2-SP |
| `UsoEnJuegoTableTests.cs` | 61 | UsoEnJuegoTableTests | VFXFinal · WP-25 · contrato v2-SP |
| `AchievementInstaller.cs` | 60 | AchievementInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `DegradationGovernorSettings.cs` | 60 | DegradationGovernorSettings | VFXFinal · WP-29 · contrato v2-SP |
| `Ex06_ClimaScenario.cs` | 60 | Ex06_ClimaScenario | VFXFinal · A7 · contrato v1 |
| `DamageStageMapperTests.cs` | 60 | DamageStageMapperTests | VFXFinal · WP-12 · contrato v2-SP |
| `GrabadorSecuencias.cs` | 60 | Grabador | Sin el cartel de primeros pasos: el piloto no aprieta teclas y quedaria fijo en pantalla todo el clip. |
| `Ec03_DestruccionEtapasViewConfig.cs` | 59 | Ec03_DestruccionEtapasViewConfig | VFXFinal · A4 · contrato v1 |
| `ListLog.cs` | 59 | ListLog | VFXFinal · WP-10 · contrato v1 |
| `ExplosionObserved.cs` | 59 | ExplosionObserved | VFXFinal · WP-10 · contrato v2-SP |
| `ToggleSkin.cs` | 59 | ToggleSkin | VFXFinal · WP-26 · contrato v2-SP |
| `MemorySettingsStorage.cs` | 59 | MemorySettingsStorage | VFXFinal · WP-14 · contrato v2-SP |
| `PrefabNames.cs` | 58 | PrefabNames | VFXFinal · WP-25 · contrato v2-SP |
| `IControlDresser.cs` | 58 | SliderParts, ToggleParts, IControlDresser | VFXFinal · WP-26 · contrato v2-SP |
| `SpActors.cs` | 58 | SpActors | VFXFinal · WP-13 · contrato v2-SP |
| `ObjectiveMirrorSettings.cs` | 58 | ObjectiveMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `Ex01_HumoBengalaScenario.cs` | 58 | Ex01_HumoBengalaScenario | VFXFinal · A6 · contrato v1 |
| `ExplosionReport.cs` | 57 | ExplosionReport | VFXFinal · WP-12 · contrato v2-SP |
| `CatalogEnums.cs` | 57 | EffectCategory, EffectMethod, TriState | VFXFinal · WP-12 · contrato v1 · categoría Logro: WP-10 · contrato v2-SP |
| `GatedInstallContext.cs` | 57 | GatedInstallContext | VFXFinal · WP-10 · contrato v2-SP |
| `DamageObserved.cs` | 57 | DamageObserved | VFXFinal · WP-10 · contrato v2-SP |
| `HitConfirmed.cs` | 57 | HitConfirmed | VFXFinal · WP-10 · contrato v2-SP |
| `Lg09_MedallaLogroEffectInstaller.cs` | 56 | Lg09_MedallaLogroEffectInstaller | VFXFinal · WP-23 · contrato v2-SP |
| `ShEl04_DistorsionCalorViewConfig.cs` | 56 | ShEl04_DistorsionCalorViewConfig | / <summary>Parámetros de la vista de SH-EL-04 (distorsión de calor) y de cada cuadro del pool.</summary> |
| `EntityId.cs` | 56 | EntityId | VFXFinal · WP-10 · contrato v1 |
| `DamageApplied.cs` | 56 | DamageApplied | VFXFinal · WP-11 · contrato v1 |
| `DestructibleStageChanged.cs` | 56 | DestructibleStageChanged | VFXFinal · WP-11 · contrato v1 |
| `IOptionsPanelView.cs` | 56 | IOptionsPanelView | VFXFinal · WP-26 · contrato v2-SP |
| `SpAmmoPickupProbe.cs` | 56 | SpAmmoPickupProbe | VFXFinal · WP-13 · contrato v2-SP |
| `ScoreSettings.cs` | 56 | ScoreSettings | VFXFinal · WP-11 · contrato v2-SP |
| `SegmentProfile.cs` | 56 | SegmentProfile | VFXFinal · WP-11 · contrato v2-SP |
| `Ex05_CrateresScenario.cs` | 56 | Ex05_CrateresScenario | VFXFinal · A7 · contrato v1 |
| `Lg05MultibajaSettings.cs` | 55 | Lg05MultibajaSettings | VFXFinal · WP-21 · contrato v2-SP |
| `MirrorMath.cs` | 55 | MirrorMath | VFXFinal · WP-11 · contrato v2-SP |
| `DegradedEffectTuning.cs` | 55 | DegradedEffectTuning | VFXFinal · WP-29 · contrato v2-SP |
| `SettingsData.cs` | 55 | SettingsData | VFXFinal · WP-14 · contrato v2-SP |
| `StationActivityPolicy.cs` | 55 | StationActivityPolicy | VFXFinal · WP-18 · contrato v1 |
| `Lg01_MarcadorImpactoEffectInstaller.cs` | 54 | Lg01_MarcadorImpactoEffectInstaller | VFXFinal · WP-20 · contrato v2-SP |
| `Lg02_DestelloCabezaEffectInstaller.cs` | 54 | Lg02_DestelloCabezaEffectInstaller | VFXFinal · WP-20 · contrato v2-SP |
| `CombustionMirrorInstaller.cs` | 54 | CombustionMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `DestructibleMirrorInstaller.cs` | 54 | DestructibleMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ExplosionMirrorInstaller.cs` | 54 | ExplosionMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeMirrorInstaller.cs` | 54 | GrenadeMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `VitalsMirrorInstaller.cs` | 54 | VitalsMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeObserved.cs` | 54 | GrenadeObserved | VFXFinal · WP-10 · contrato v2-SP |
| `SpSaveAdapter.cs` | 54 | SpSaveAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `DamageKindRule.cs` | 54 | DamageKindRule | VFXFinal · WP-13 · contrato v2-SP |
| `ShTr04_CharcoSangreScenario.cs` | 54 | ShTr04_CharcoSangreScenario | VFXFinal · A2 · contrato v1 |
| `EntityLink.cs` | 54 | EntityLink | VFXFinal · WP-14 · contrato v1 |
| `InstallContext.cs` | 53 | InstallContext | VFXFinal · WP-15 · contrato v1 |
| `Lg07_RecogerItemEffectInstaller.cs` | 53 | Lg07_RecogerItemEffectInstaller | VFXFinal · WP-23 · contrato v2-SP |
| `GameInstallSupport.cs` | 53 | GameInstallSupport | VFXFinal · WP-11 · contrato v2-SP |
| `HitAttributionInstaller.cs` | 53 | HitAttributionInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `KillConfirmed.cs` | 53 | KillConfirmed | VFXFinal · WP-10 · contrato v2-SP |
| `CampoInstallers.cs` | 53 | CampoInstallers | VFXFinal · Fase Coherencia P1.2 · puente del panel de ajustes con SP.Efectos · contrato v2-SP |
| `Pp02_AtmosferaGuerraScenario.cs` | 53 | Pp02_AtmosferaGuerraScenario | VFXFinal · A5 · contrato v1 |
| `ShTr03_LlamasScenario.cs` | 53 | ShTr03_LlamasScenario | VFXFinal · A3 · contrato v1 |
| `DitheMod.cs` | 52 | DitheMod | VFXFinal · WP-28 · portado de la cursada (Assets/E_VFX/Postprocesos/dither/DitheMod.cs, DV_C4_Juego origin/Joaco): sólo … |
| `SurfaceQuery.cs` | 52 | SurfaceQuery | VFXFinal · WP-12 · contrato v2-SP |
| `DeathObserved.cs` | 52 | DeathObserved | VFXFinal · WP-10 · contrato v2-SP |
| `ExplosionMirrorSettings.cs` | 52 | ExplosionMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `CursadaSwitches.cs` | 52 | CursadaSwitches | VFXFinal · efectos de cursada en el panel EFECTOS VFX (CU-01 a CU-10) |
| `Pp01_ShockExplosionScenario.cs` | 52 | Pp01_ShockExplosionScenario | VFXFinal · A5 · contrato v1 |
| `GrabadorBestiario.cs` | 52 | Grabador | — |
| `ExplosionDedupSettings.cs` | 51 | ExplosionDedupSettings | VFXFinal · WP-12 · contrato v2-SP |
| `LevelSegmentInstaller.cs` | 51 | LevelSegmentInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ObjectiveMirrorInstaller.cs` | 51 | ObjectiveMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `PickupInstaller.cs` | 51 | PickupInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ScoreInstaller.cs` | 51 | ScoreInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `StreakMirrorInstaller.cs` | 51 | StreakMirrorInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `DamageRequested.cs` | 51 | DamageRequested | VFXFinal · WP-11 · contrato v1 |
| `OptionsStyle.cs` | 51 | OptionsStyle | VFXFinal · WP-26 · contrato v2-SP |
| `PrefabSwapRule.cs` | 50 | PrefabSwapRule | VFXFinal · WP-25 · contrato v2-SP |
| `Lg08_MisionCumplidaEffectInstaller.cs` | 50 | Lg08_MisionCumplidaEffectInstaller | VFXFinal · WP-24 · contrato v2-SP |
| `GameInstallers.cs` | 50 | GameInstallers | VFXFinal · WP-11 · contrato v2-SP |
| `Lg01_MarcadorImpactoControllerSettings.cs` | 50 | Lg01_MarcadorImpactoControllerSettings | VFXFinal · WP-20 · contrato v2-SP |
| `IgnitionObserved.cs` | 50 | IgnitionObserved | VFXFinal · WP-10 · contrato v2-SP |
| `PickupSettings.cs` | 50 | PickupSettings | VFXFinal · WP-11 · contrato v2-SP |
| `UrpRendererTarget.cs` | 50 | UrpRendererTarget | VFXFinal · WP-P4 · contrato v2-SP |
| `ShowcaseKey.cs` | 50 | ShowcaseKey | VFXFinal · WP-P5 · contrato v2-SP · WP-27: filas 8 y 9 |
| `ShEl02_BrasasScenario.cs` | 50 | ShEl02_BrasasScenario | VFXFinal · A1 · contrato v1 |
| `Lg06_ObjetivoCumplidoEffectInstaller.cs` | 49 | Lg06_ObjetivoCumplidoEffectInstaller | VFXFinal · WP-22 · contrato v2-SP |
| `Lg10_VictoriaEffectInstaller.cs` | 49 | Lg10_VictoriaEffectInstaller | VFXFinal · WP-24 · contrato v2-SP |
| `Pp02_AtmosferaGuerraViewConfig.cs` | 49 | Pp02_AtmosferaGuerraViewConfig | VFXFinal · A5 · contrato v1 |
| `Pp03_VinetaDanoViewConfig.cs` | 49 | Pp03_VinetaDanoViewConfig | VFXFinal · A5 · contrato v1 |
| `PoolSettings.cs` | 49 | PoolState, OverflowPolicy, PoolSettings | VFXFinal · WP-10 · contrato v1 |
| `SpAircraftHook.cs` | 49 | SpAircraftHook | VFXFinal · WP-13 · contrato v2-SP |
| `SpSettingsAdapter.cs` | 49 | SpSettingsAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `SpCodeInstallerAsset.cs` | 49 | SpCodeInstallerAsset | VFXFinal · WP-13 · contrato v2-SP |
| `SpSceneProfile.cs` | 49 | SpSceneProfile | VFXFinal · WP-13 · contrato v2-SP |
| `MaterialSwapTable.cs` | 49 | MaterialSwapTable | VFXFinal · WP-13 · contrato v2-SP |
| `SettingsPaths.cs` | 49 | SettingsPaths | VFXFinal · WP-14 · contrato v2-SP |
| `ViewContext.cs` | 49 | ViewContext | VFXFinal · WP-14 · contrato v1 |
| `Lg04_RachaBajasEffectInstaller.cs` | 48 | Lg04_RachaBajasEffectInstaller | VFXFinal · WP-22 · contrato v2-SP |
| `ShTr04_CharcoSangreInstaller.cs` | 48 | ShTr04_CharcoSangreInstaller | VFXFinal · A2 · contrato v1 |
| `SpBossTankHook.cs` | 48 | SpBossTankHook | VFXFinal · WP-13 · contrato v2-SP |
| `DestructibleChangeRule.cs` | 48 | DestructibleChangeRule | VFXFinal · WP-13 · contrato v2-SP |
| `SurfaceClassifierSettings.cs` | 47 | SurfaceClassifierSettings | VFXFinal · WP-12 · contrato v2-SP |
| `ShOp04_SangreEscurridaInstaller.cs` | 47 | ShOp04_SangreEscurridaInstaller | VFXFinal · A2 · contrato v1 |
| `SubObjectiveObserved.cs` | 47 | SubObjectiveObserved | VFXFinal · WP-10 · contrato v2-SP |
| `SpSubscriptionBag.cs` | 47 | SpSubscriptionBag | VFXFinal · WP-13 · contrato v2-SP |
| `SpPortRegistryGuard.cs` | 47 | SpPortRegistryGuard | VFXFinal · WP-13 · contrato v2-SP |
| `ManualClock.cs` | 46 | ManualClock | VFXFinal · WP-10 · contrato v1 |
| `DestructionStageCue.cs` | 46 | DestructionStageCue | VFXFinal · WP-11 · contrato v1 |
| `SurfaceDamageCue.cs` | 46 | SurfaceDamageCue | VFXFinal · WP-11 · contrato v1 |
| `BulletHit.cs` | 46 | BulletHit | VFXFinal · WP-11 · contrato v1 |
| `SoldierStateChanged.cs` | 46 | SoldierStateChanged | VFXFinal · WP-11 · contrato v1 |
| `SpPickupAdapter.cs` | 46 | SpPickupAdapter | VFXFinal · WP-13 · contrato v2-SP |
| `VfxClockStep.cs` | 46 | VfxClockStep | VFXFinal · INT-3 · contrato v1 |
| `Ec01_BombardeoAereoInstaller.cs` | 45 | Ec01_BombardeoAereoInstaller | VFXFinal · A8 · contrato v1 |
| `GrenadeFlightCue.cs` | 45 | GrenadeFlightCue | VFXFinal · WP-11 · contrato v1 |
| `HitZoneResolved.cs` | 45 | HitZoneResolved | VFXFinal · WP-10 · contrato v2-SP |
| `ExplosionOccurred.cs` | 45 | ExplosionOccurred | VFXFinal · WP-11 · contrato v1 |
| `OptionsLayoutMath.cs` | 45 | OptionsLayoutMath | VFXFinal · WP-26 · contrato v2-SP |
| `CombustionMirrorSettings.cs` | 45 | CombustionMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `RendererLookup.cs` | 45 | RendererLookup | VFXFinal · WP-P4 · contrato v2-SP |
| `GrabadorBandera.cs` | 45 | Grabador | El cartel de primeros pasos es para quien juega: con la IA al mando se quedaba clavado en el paso 1. |
| `CombustionModelInstaller.cs` | 44 | CombustionModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `GrenadeModelInstaller.cs` | 44 | GrenadeModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `UnityLog.cs` | 44 | UnityLog | VFXFinal · WP-15 · contrato v1 |
| `DegradationStep.cs` | 44 | DegradationStep | VFXFinal · WP-29 · contrato v2-SP |
| `BallisticsModelInstaller.cs` | 43 | BallisticsModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `BombardmentModelInstaller.cs` | 43 | BombardmentModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `CraterModelInstaller.cs` | 43 | CraterModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `DestructibleModelInstaller.cs` | 43 | DestructibleModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `ExplosionModelInstaller.cs` | 43 | ExplosionModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `OutlineModelInstaller.cs` | 43 | OutlineModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `SignalSmokeModelInstaller.cs` | 43 | SignalSmokeModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `SoldierLifecycleModelInstaller.cs` | 43 | SoldierLifecycleModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `VitalsModelInstaller.cs` | 43 | VitalsModelInstaller | VFXFinal · WP-13A · contrato v1 |
| `WeatherModelInstaller.cs` | 43 | WeatherModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `WindModelInstaller.cs` | 43 | WindModelInstaller | VFXFinal · WP-13B · contrato v1 |
| `DomainBus.cs` | 43 | DomainBus | VFXFinal · WP-10 · contrato v1 |
| `BridgeSettingsAsset.cs` | 43 | BridgeSettingsAsset | VFXFinal · WP-13 · contrato v2-SP |
| `SpProbeSlot.cs` | 43 | SpProbeSlot | VFXFinal · WP-13 · contrato v2-SP |
| `SpTextProvider.cs` | 43 | SpTextProvider | VFXFinal · WP-26 · contrato v2-SP |
| `Lg03_BajaConfirmadaInstaller.cs` | 42 | Lg03_BajaConfirmadaInstaller | VFXFinal · WP-21 · contrato v2-SP |
| `Ex04_TrazadorasViewConfig.cs` | 42 | Ex04_TrazadorasViewConfig | VFXFinal · A9 · contrato v1 |
| `SpCueGateObserverRelay.cs` | 42 | SpCueGateObserverRelay | VFXFinal · WP-13 · contrato v2-SP |
| `StreakMirrorSettings.cs` | 42 | StreakMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `DegradationLadder.cs` | 42 | DegradationLadder | VFXFinal · WP-29 · contrato v2-SP |
| `ScenarioContext.cs` | 42 | ScenarioContext | VFXFinal · WP-18 · contrato v1 |
| `ShEl04_DistorsionCalorScenario.cs` | 42 | ShEl04_DistorsionCalorScenario | VFXFinal · A3 · contrato v1 |
| `Lg05_MultibajaInstaller.cs` | 41 | Lg05_MultibajaInstaller | VFXFinal · WP-21 · contrato v2-SP |
| `SoldierPoseCue.cs` | 41 | SoldierPoseCue | VFXFinal · WP-11 · contrato v1 |
| `DestructibleRegistered.cs` | 41 | DestructibleRegistered | VFXFinal · WP-11 · contrato v1 |
| `BulletImpactResolved.cs` | 41 | BulletImpactResolved | VFXFinal · WP-11 · contrato v1 |
| `MissionCompleted.cs` | 41 | MissionCompleted | VFXFinal · WP-10 · contrato v2-SP |
| `SpPlayerLookup.cs` | 41 | SpPlayerLookup | VFXFinal · WP-13 · contrato v2-SP |
| `SpControlDresser.cs` | 41 | SpControlDresser | VFXFinal · WP-26 · contrato v2-SP |
| `QualityPresets.cs` | 41 | QualityPresets | VFXFinal · WP-14 · contrato v2-SP |
| `FakeAchievementStore.cs` | 41 | FakeAchievementStore | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineCategoryMask.cs` | 40 | OutlineCategoryMask | VFXFinal · WP-25 · contrato v2-SP |
| `PhaseInfo.cs` | 40 | PhaseInfo | VFXFinal · WP-12 · contrato v2-SP |
| `InstallerAsset.cs` | 40 | InstallerAsset, ModelInstallerAsset, EffectInstallerAsset | VFXFinal · WP-15 · contrato v1 |
| `WindCueInstaller.cs` | 40 | WindCueInstaller | VFXFinal · WP-15 · contrato v1 |
| `Lg02_DestelloCabezaControllerSettings.cs` | 40 | Lg02_DestelloCabezaControllerSettings | VFXFinal · WP-20 · contrato v2-SP |
| `EffectRosterEntry.cs` | 40 | EffectRosterEntry | VFXFinal · WP-10 · contrato v2-SP |
| `OutlineStyleCue.cs` | 40 | OutlineStyleCue | VFXFinal · WP-10 · contrato v2-SP |
| `GrenadeFlightStarted.cs` | 40 | GrenadeFlightStarted | VFXFinal · WP-11 · contrato v1 |
| `SubObjectiveCompleted.cs` | 40 | SubObjectiveCompleted | VFXFinal · WP-10 · contrato v2-SP |
| `RayHit.cs` | 40 | RayHit | VFXFinal · WP-11 · contrato v1 |
| `IEffectPreview.cs` | 40 | PreviewResult, IEffectPreview, NullEffectPreview | VFXFinal · WP-26 · contrato v2-SP |
| `SettingsLimits.cs` | 40 | SettingsLimits | VFXFinal · WP-14 · contrato v2-SP |
| `GrabadorClima.cs` | 40 | Grabador | A 12 cuadros por segundo se dan los mismos pasos de 1/30 que en las pruebas. |
| `WorldImpactSnapshot.cs` | 39 | WorldImpactSnapshot | VFXFinal · WP-12 · contrato v2-SP |
| `AchievementModelInstaller.cs` | 39 | AchievementModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `CombustionMirrorModelInstaller.cs` | 39 | CombustionMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `DestructibleMirrorModelInstaller.cs` | 39 | DestructibleMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ExplosionMirrorModelInstaller.cs` | 39 | ExplosionMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeMirrorModelInstaller.cs` | 39 | GrenadeMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `HitAttributionModelInstaller.cs` | 39 | HitAttributionModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `LevelSegmentModelInstaller.cs` | 39 | LevelSegmentModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ObjectiveMirrorModelInstaller.cs` | 39 | ObjectiveMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `PickupModelInstaller.cs` | 39 | PickupModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `ScoreModelInstaller.cs` | 39 | ScoreModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `StreakMirrorModelInstaller.cs` | 39 | StreakMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `VitalsMirrorModelInstaller.cs` | 39 | VitalsMirrorModelInstaller | VFXFinal · WP-11 · contrato v2-SP |
| `SoundCueInstaller.cs` | 39 | SoundCueInstaller | VFXFinal · WP-15 · contrato v1 |
| `BloodPoolCue.cs` | 39 | BloodPoolCue | VFXFinal · WP-11 · contrato v1 |
| `CraterCue.cs` | 39 | CraterCue | VFXFinal · WP-11 · contrato v1 |
| `IOptionsSettings.cs` | 39 | IOptionsSettings | VFXFinal · WP-26 · contrato v2-SP |
| `FrameStats.cs` | 39 | FrameStats | VFXFinal · WP-29 · contrato v2-SP |
| `ResolvedImpact.cs` | 38 | ResolvedImpact | VFXFinal · WP-12 · contrato v2-SP |
| `IInstallContext.cs` | 38 | IInstallContext | VFXFinal · WP-15 · contrato v1 |
| `CueBus.cs` | 38 | CueBus | VFXFinal · WP-10 · contrato v1 |
| `MissionBannerCue.cs` | 38 | MissionBannerCue | VFXFinal · WP-10 · contrato v2-SP |
| `ObjectiveActivated.cs` | 38 | ObjectiveActivated | VFXFinal · WP-10 · contrato v2-SP |
| `ObjectiveCompleted.cs` | 38 | ObjectiveCompleted | VFXFinal · WP-10 · contrato v2-SP |
| `OptionRowState.cs` | 38 | OptionRowState | VFXFinal · WP-26 · contrato v2-SP |
| `IMockWorld.cs` | 38 | IMockWorld | VFXFinal · WP-18 · contrato v1 |
| `FakeEntityLocator.cs` | 38 | FakeEntityLocator | VFXFinal · WP-11 · contrato v2-SP |
| `Ec02_GranadaIncendiariaInstaller.cs` | 37 | Ec02_GranadaIncendiariaInstaller | VFXFinal · A9 · contrato v1 |
| `StreakChanged.cs` | 37 | StreakChanged | VFXFinal · WP-10 · contrato v2-SP |
| `NullInputSource.cs` | 37 | NullInputSource | VFXFinal · WP-P5 · contrato v2-SP |
| `StationPlaceholder.cs` | 37 | StationPlaceholder | VFXFinal · WP-18 · contrato v1 |
| `Pp01_ShockExplosionInstaller.cs` | 36 | Pp01_ShockExplosionInstaller | VFXFinal · A5 · contrato v1 |
| `Pp03_VinetaDanoInstaller.cs` | 36 | Pp03_VinetaDanoInstaller | VFXFinal · A5 · contrato v1 |
| `GlassCrackCue.cs` | 36 | GlassCrackCue | VFXFinal · WP-11 · contrato v1 |
| `FlammableRegistered.cs` | 36 | FlammableRegistered | VFXFinal · WP-11 · contrato v1 |
| `GrenadeThrown.cs` | 36 | GrenadeThrown | VFXFinal · WP-11 · contrato v1 |
| `PickupCollected.cs` | 36 | PickupCollected | VFXFinal · WP-10 · contrato v2-SP |
| `ShotFired.cs` | 36 | ShotFired | VFXFinal · WP-11 · contrato v1 |
| `EntityDied.cs` | 36 | EntityDied | VFXFinal · WP-11 · contrato v1 |
| `SpLevelEffectsParts.cs` | 36 | SpLevelEffectsParts | VFXFinal · WP-25 · contrato v2-SP |
| `Ps01_ExplosionBombardeoInstaller.cs` | 35 | Ps01_ExplosionBombardeoInstaller | VFXFinal · A6 · contrato v1 |
| `Ps03_FuegoChispasInstaller.cs` | 35 | Ps03_FuegoChispasInstaller | VFXFinal · A7 · contrato v1 |
| `ShTr01_VegetacionVientoInstaller.cs` | 35 | ShTr01_VegetacionVientoInstaller | VFXFinal · A3 · contrato v1 |
| `ShTr03_LlamasInstaller.cs` | 35 | ShTr03_LlamasInstaller | VFXFinal · A3 · contrato v1 |
| `DebrisBurstCue.cs` | 35 | DebrisBurstCue | VFXFinal · WP-11 · contrato v1 |
| `ExplosionBurstCue.cs` | 35 | ExplosionBurstCue | VFXFinal · WP-11 · contrato v1 |
| `FireFxCue.cs` | 35 | FireFxCue | VFXFinal · WP-11 · contrato v1 |
| `FirePoolCue.cs` | 35 | FirePoolCue | VFXFinal · WP-11 · contrato v1 |
| `FlameCue.cs` | 35 | FlameCue | VFXFinal · WP-11 · contrato v1 |
| `GroundMarkerCue.cs` | 35 | GroundMarkerCue | VFXFinal · WP-11 · contrato v1 |
| `HeatHazeCue.cs` | 35 | HeatHazeCue | VFXFinal · WP-11 · contrato v1 |
| `SoundLoopCue.cs` | 35 | SoundLoopCue | VFXFinal · WP-10 · contrato v2-SP |
| `BombardmentRequested.cs` | 35 | BombardmentRequested | VFXFinal · WP-11 · contrato v1 |
| `FireSpreadObserved.cs` | 35 | FireSpreadObserved | VFXFinal · WP-10 · contrato v2-SP |
| `CraterCreated.cs` | 35 | CraterCreated | VFXFinal · WP-11 · contrato v1 |
| `ItemPickedUp.cs` | 35 | ItemPickedUp | VFXFinal · WP-10 · contrato v2-SP |
| `MemoryOptionsStorage.cs` | 35 | MemoryOptionsStorage | VFXFinal · WP-26 · contrato v2-SP |
| `OptionsControlHook.cs` | 35 | OptionsControlHook | VFXFinal · WP-26 · contrato v2-SP |
| `SpExtensionBuild.cs` | 35 | SpExtensionBuild | VFXFinal · WP-25 · contrato v2-SP |
| `IShowcaseInputSource.cs` | 35 | IShowcaseInputSource | VFXFinal · WP-P5 · contrato v2-SP |
| `ShowcaseInputSources.cs` | 35 | ShowcaseInputSources | VFXFinal · WP-P5 · contrato v2-SP |
| `Ex02_PropagacionFuegoInstaller.cs` | 34 | Ex02_PropagacionFuegoInstaller | VFXFinal · A3 · contrato v1 |
| `Ex05_CrateresInstaller.cs` | 34 | Ex05_CrateresInstaller | VFXFinal · A7 · contrato v1 |
| `Ex06_ClimaInstaller.cs` | 34 | Ex06_ClimaInstaller | VFXFinal · A7 · contrato v1 |
| `Pp02_AtmosferaGuerraInstaller.cs` | 34 | Pp02_AtmosferaGuerraInstaller | VFXFinal · A5 · contrato v1 |
| `Ps04_SalpicaduraSangreInstaller.cs` | 34 | Ps04_SalpicaduraSangreInstaller | VFXFinal · A6 · contrato v1 |
| `ShEl03_DisolucionInstaller.cs` | 34 | ShEl03_DisolucionInstaller | VFXFinal · A2 · contrato v1 |
| `ShEl04_DistorsionCalorInstaller.cs` | 34 | ShEl04_DistorsionCalorInstaller | VFXFinal · A3 · contrato v1 |
| `ShOp01_DegradacionInstaller.cs` | 34 | ShOp01_DegradacionInstaller | VFXFinal · A1 · contrato v1 |
| `Pp01_ShockExplosionViewConfig.cs` | 34 | Pp01_ShockExplosionViewConfig | VFXFinal · A5 · contrato v1 |
| `GameWon.cs` | 34 | GameWon | VFXFinal · WP-10 · contrato v2-SP |
| `SpAudioMapping.cs` | 34 | SpAudioMapping | VFXFinal · WP-15 · contrato v2-SP |
| `PerfTestRuns.cs` | 34 | PerfTestRuns | VFXFinal · WP-29 · contrato v2-SP |
| `Ec04_MuerteSoldadoInstaller.cs` | 33 | Ec04_MuerteSoldadoInstaller | VFXFinal · A2 · contrato v1 |
| `Ec04_MuerteSoldadoController.cs` | 33 | Ec04_MuerteSoldadoController | VFXFinal · A2 · contrato v1 |
| `StreakObserved.cs` | 33 | StreakObserved | VFXFinal · WP-10 · contrato v2-SP |
| `LevelSegmentChanged.cs` | 33 | LevelSegmentChanged | VFXFinal · WP-10 · contrato v2-SP |
| `SurfaceRuleRow.cs` | 33 | SurfaceRuleRow | VFXFinal · WP-25 · contrato v2-SP |
| `IViewPools.cs` | 33 | IViewPools | VFXFinal · WP-14 · contrato v1 |
| `ExplosionSourceRank.cs` | 32 | ExplosionSourceRank | VFXFinal · WP-12 · contrato v2-SP |
| `ShOp01_DegradacionViewConfig.cs` | 32 | ShOp01_DegradacionViewConfig | VFXFinal · A1 · contrato v1 |
| `IScheduler.cs` | 32 | IScheduledCall, IScheduler | VFXFinal · WP-10 · contrato v1 |
| `BloodDripCue.cs` | 32 | BloodDripCue | VFXFinal · WP-11 · contrato v1 |
| `BurnVisualCue.cs` | 32 | BurnVisualCue | VFXFinal · WP-11 · contrato v1 |
| `DissolveCue.cs` | 32 | DissolveCue | VFXFinal · WP-11 · contrato v1 |
| `IAudioSink.cs` | 32 | IAudioSink | VFXFinal · WP-10 · contrato v2-SP |
| `EntitySpawned.cs` | 32 | EntitySpawned | VFXFinal · WP-11 · contrato v1 |
| `IgniteRequested.cs` | 32 | IgniteRequested | VFXFinal · WP-11 · contrato v1 |
| `DestructibleDestroyed.cs` | 32 | DestructibleDestroyed | VFXFinal · WP-11 · contrato v1 |
| `FireSpread.cs` | 32 | FireSpread | VFXFinal · WP-11 · contrato v1 |
| `SpatialHit.cs` | 32 | SpatialHit | VFXFinal · WP-11 · contrato v1 |
| `SliderFormatter.cs` | 32 | SliderFormatter | VFXFinal · WP-26 · contrato v2-SP |
| `ISettingsStorage.cs` | 32 | StorageRead, ISettingsStorage | VFXFinal · WP-14 · contrato v2-SP |
| `BudgetCheck.cs` | 32 | BudgetCheck | VFXFinal · WP-29 · contrato v2-SP |
| `Ec03_DestruccionEtapasInstaller.cs` | 31 | Ec03_DestruccionEtapasInstaller | VFXFinal · A4 · contrato v1 |
| `Ex01_HumoBengalaInstaller.cs` | 31 | Ex01_HumoBengalaInstaller | VFXFinal · A6 · contrato v1 |
| `Ex03_ImpactosBalaInstaller.cs` | 31 | Ex03_ImpactosBalaInstaller | VFXFinal · A6 · contrato v1 |
| `Ex04_TrazadorasInstaller.cs` | 31 | Ex04_TrazadorasInstaller | VFXFinal · A9 · contrato v1 |
| `ShEl01_OutlineInstaller.cs` | 31 | ShEl01_OutlineInstaller | VFXFinal · A8 · contrato v1 |
| `ShEl02_BrasasInstaller.cs` | 31 | ShEl02_BrasasInstaller | VFXFinal · A1 · contrato v1 |
| `ShOp03_CarbonizacionInstaller.cs` | 31 | ShOp03_CarbonizacionInstaller | VFXFinal · A1 · contrato v1 |
| `DamageVignetteCue.cs` | 31 | DamageVignetteCue | VFXFinal · WP-11 · contrato v1 |
| `KillConfirmCue.cs` | 31 | KillConfirmCue | VFXFinal · WP-10 · contrato v2-SP |
| `ObjectiveBeaconCue.cs` | 31 | ObjectiveBeaconCue | VFXFinal · WP-10 · contrato v2-SP |
| `SignalSmokeCue.cs` | 31 | SignalSmokeCue | VFXFinal · WP-11 · contrato v1 |
| `SoundCue.cs` | 31 | SoundCue | VFXFinal · WP-11 · contrato v1 |
| `MultiKillObserved.cs` | 31 | MultiKillObserved | VFXFinal · WP-10 · contrato v2-SP |
| `FireAreaStarted.cs` | 31 | FireAreaStarted | VFXFinal · WP-11 · contrato v1 |
| `ShellIncoming.cs` | 31 | ShellIncoming | VFXFinal · WP-11 · contrato v1 |
| `SignalFlareStarted.cs` | 31 | SignalFlareStarted | VFXFinal · WP-11 · contrato v1 |
| `ISpBridgeExtension.cs` | 31 | ISpBridgeExtension | VFXFinal · WP-25 · contrato v2-SP |
| `SpPanelStyle.cs` | 31 | SpPanelStyle | VFXFinal · WP-26 · contrato v2-SP |
| `SurfaceResult.cs` | 30 | SurfaceResult | VFXFinal · WP-12 · contrato v2-SP |
| `Lg01_MarcadorImpactoInstaller.cs` | 30 | Lg01_MarcadorImpactoInstaller | VFXFinal · WP-20 · contrato v2-SP |
| `Lg02_DestelloCabezaInstaller.cs` | 30 | Lg02_DestelloCabezaInstaller | VFXFinal · WP-20 · contrato v2-SP |
| `ShTr02_VidrioRotoViewConfig.cs` | 30 | ShTr02_VidrioRotoViewConfig | VFXFinal · A4 · contrato v1 |
| `AtmosphereCue.cs` | 30 | AtmosphereCue | VFXFinal · WP-11 · contrato v1 |
| `OutlineStateCue.cs` | 30 | OutlineStateCue | VFXFinal · WP-11 · contrato v1 |
| `StreakAuraCue.cs` | 30 | StreakAuraCue | VFXFinal · WP-10 · contrato v2-SP |
| `WeatherChangeRequested.cs` | 30 | WeatherChangeRequested | VFXFinal · WP-11 · contrato v1 |
| `MultiKill.cs` | 30 | MultiKill | VFXFinal · WP-10 · contrato v2-SP |
| `OutlineStateChanged.cs` | 30 | OutlineStateChanged | VFXFinal · WP-11 · contrato v1 |
| `WeatherChanged.cs` | 30 | WeatherChanged | VFXFinal · WP-11 · contrato v1 |
| `SpLevelSegmentSettingsFactory.cs` | 30 | SpLevelSegmentSettingsFactory | VFXFinal · WP-25 · contrato v2-SP |
| `SpExtensionAttach.cs` | 30 | SpExtensionAttach | VFXFinal · WP-25 · contrato v2-SP |
| `OutlineSettingsData.cs` | 30 | OutlineSettingsData | VFXFinal · WP-14 · contrato v2-SP |
| `Lg07_RecogerItemInstaller.cs` | 29 | Lg07_RecogerItemInstaller | VFXFinal · WP-23 · contrato v2-SP |
| `Lg09_MedallaLogroInstaller.cs` | 29 | Lg09_MedallaLogroInstaller | VFXFinal · WP-23 · contrato v2-SP |
| `ICueGateObserver.cs` | 29 | ICueGateObserver, ICueReleaseObserver | VFXFinal · WP-10 · contrato v2-SP |
| `EffectTuningCue.cs` | 29 | EffectTuningCue | VFXFinal · WP-10 · contrato v2-SP |
| `ScoreChanged.cs` | 29 | ScoreChanged | VFXFinal · WP-10 · contrato v2-SP |
| `OptionRowKind.cs` | 29 | OptionRowKind | VFXFinal · WP-26 · contrato v2-SP |
| `SpCombatRecord.cs` | 29 | SpCombatRecord | VFXFinal · WP-13 · contrato v2-SP |
| `SpLevelSceneEntry.cs` | 29 | SpLevelSceneEntry | VFXFinal · WP-25 · contrato v2-SP |
| `CampoSwitches.cs` | 29 | CampoSwitches | VFXFinal · Fase Coherencia · efectos de campo en el panel EFECTOS VFX (D7) |
| `CueScalerCoverage.cs` | 29 | CueScalerCoverage | VFXFinal · WP-14 · contrato v2-SP |
| `EffectCostClass.cs` | 29 | EffectCostClass | VFXFinal · WP-29 · contrato v2-SP |
| `IScenarioContext.cs` | 29 | IScenarioContext | VFXFinal · WP-18 · contrato v1 |
| `LogroGuionScenarioAsset.cs` | 29 | LogroGuionScenarioAsset | VFXFinal · WP-27 · contrato v2-SP |
| `IViewCameras.cs` | 29 | IViewCameras | VFXFinal · WP-14 · contrato v1 |
| `Lg04_RachaBajasInstaller.cs` | 28 | Lg04_RachaBajasInstaller | VFXFinal · WP-22 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoInstaller.cs` | 28 | Lg06_ObjetivoCumplidoInstaller | VFXFinal · WP-22 · contrato v2-SP |
| `Lg08_MisionCumplidaInstaller.cs` | 28 | Lg08_MisionCumplidaInstaller | VFXFinal · WP-24 · contrato v2-SP |
| `Lg10_VictoriaInstaller.cs` | 28 | Lg10_VictoriaInstaller | VFXFinal · WP-24 · contrato v2-SP |
| `Ps02_EscombrosInstaller.cs` | 28 | Ps02_EscombrosInstaller | VFXFinal · A4 · contrato v1 |
| `ShOp02_TerrenoBosqueInstaller.cs` | 28 | ShOp02_TerrenoBosqueInstaller | VFXFinal · A1 · contrato v1 |
| `ShTr02_VidrioRotoInstaller.cs` | 28 | ShTr02_VidrioRotoInstaller | VFXFinal · A4 · contrato v1 |
| `PickupAbsorbCue.cs` | 28 | PickupAbsorbCue | VFXFinal · WP-10 · contrato v2-SP |
| `SpFireBarrel.cs` | 28 | SpFireBarrel | VFXFinal · WP-13 · contrato v2-SP |
| `SpHostSetup.cs` | 28 | SpHostSetup | VFXFinal · WP-13 · contrato v2-SP |
| `SpFixedEffectTuning.cs` | 28 | SpFixedEffectTuning | VFXFinal · WP-13 · contrato v2-SP |
| `Lg08_BannerPolicy.cs` | 27 | Lg08_BannerPolicy | VFXFinal · WP-24 · contrato v2-SP |
| `Lg06_BeaconRelease.cs` | 27 | Lg06_BeaconRelease | VFXFinal · WP-22 · contrato v2-SP |
| `BloodSplatterCue.cs` | 27 | BloodSplatterCue | VFXFinal · WP-11 · contrato v1 |
| `CameraShakeCue.cs` | 27 | CameraShakeCue | VFXFinal · WP-11 · contrato v1 |
| `FoliageImpulseCue.cs` | 27 | FoliageImpulseCue | VFXFinal · WP-11 · contrato v1 |
| `ImpactCue.cs` | 27 | ImpactCue | VFXFinal · WP-11 · contrato v1 |
| `PrecipitationCue.cs` | 27 | PrecipitationCue | VFXFinal · WP-11 · contrato v1 |
| `ScreenShockCue.cs` | 27 | ScreenShockCue | VFXFinal · WP-11 · contrato v1 |
| `ShellWhistleCue.cs` | 27 | ShellWhistleCue | VFXFinal · WP-11 · contrato v1 |
| `TracerCue.cs` | 27 | TracerCue | VFXFinal · WP-11 · contrato v1 |
| `WindCue.cs` | 27 | WindCue | VFXFinal · WP-11 · contrato v1 |
| `SignalFlareRequested.cs` | 27 | SignalFlareRequested | VFXFinal · WP-11 · contrato v1 |
| `WindChangeRequested.cs` | 27 | WindChangeRequested | VFXFinal · WP-11 · contrato v1 |
| `GrenadeBounced.cs` | 27 | GrenadeBounced | VFXFinal · WP-11 · contrato v1 |
| `TracerSpawned.cs` | 27 | TracerSpawned | VFXFinal · WP-11 · contrato v1 |
| `WindChanged.cs` | 27 | WindChanged | VFXFinal · WP-11 · contrato v1 |
| `SpDressingMaterials.cs` | 27 | SpDressingMaterials | VFXFinal · auditoría 25/12 |
| `OutlineTargetChange.cs` | 27 | OutlineTargetChange | VFXFinal · WP-13 · contrato v2-SP |
| `MaterialSwapPair.cs` | 27 | MaterialSwapPair | VFXFinal · WP-13 · contrato v2-SP |
| `DestructibleMirrorSettings.cs` | 27 | DestructibleMirrorSettings | VFXFinal · WP-11 · contrato v2-SP |
| `ShOp02_TerrenoBosqueScenario.cs` | 27 | ShOp02_TerrenoBosqueScenario | VFXFinal · A1 · contrato v1 |
| `EnvironmentHit.cs` | 26 | EnvironmentHit | VFXFinal · WP-12 · contrato v2-SP |
| `PendingEnvironmentHit.cs` | 26 | PendingEnvironmentHit | VFXFinal · WP-12 · contrato v2-SP |
| `CursadaPostCue.cs` | 26 | CursadaPostCue | VFXFinal · WP-10 · contrato v2-SP |
| `HeatGlowCue.cs` | 26 | HeatGlowCue | VFXFinal · WP-11 · contrato v1 |
| `HitMarkerCue.cs` | 26 | HitMarkerCue | VFXFinal · WP-10 · contrato v2-SP |
| `SurfaceWetnessCue.cs` | 26 | SurfaceWetnessCue | VFXFinal · WP-11 · contrato v1 |
| `OutlineTargetRegistered.cs` | 26 | OutlineTargetRegistered | VFXFinal · WP-11 · contrato v1 |
| `BurnProgressChanged.cs` | 26 | BurnProgressChanged | VFXFinal · WP-11 · contrato v1 |
| `SpRenderPipelineProbe.cs` | 26 | SpRenderPipelineProbe | VFXFinal · WP-25 · contrato v2-SP |
| `IPooledView.cs` | 26 | IPooledView | VFXFinal · WP-14 · contrato v1 |
| `DamageStage.cs` | 25 | DamageStage | VFXFinal · WP-12 · contrato v2-SP |
| `PrefabFacts.cs` | 25 | PrefabFacts | VFXFinal · WP-25 · contrato v2-SP |
| `ShEl02_BrasasViewConfig.cs` | 25 | ShEl02_BrasasViewConfig | VFXFinal · A1 · contrato v1 |
| `Messages.cs` | 25 | IMessage, IDomainMessage, IDomainCommand | VFXFinal · WP-10 · contrato v1 |
| `PlayerEntityChanged.cs` | 25 | PlayerEntityChanged | VFXFinal · WP-10 · contrato v2-SP |
| `AchievementUnlocked.cs` | 25 | AchievementUnlocked | VFXFinal · WP-10 · contrato v2-SP |
| `MissionFailed.cs` | 25 | MissionFailed | VFXFinal · WP-10 · contrato v2-SP |
| `MissionStarted.cs` | 25 | MissionStarted | VFXFinal · WP-10 · contrato v2-SP |
| `StreakEnded.cs` | 25 | StreakEnded | VFXFinal · WP-10 · contrato v2-SP |
| `OptionsPage.cs` | 25 | OptionsPage | VFXFinal · WP-26 · contrato v2-SP |
| `RowWidgets.cs` | 25 | RowWidgets | VFXFinal · WP-26 · contrato v2-SP |
| `OutlineCategorySettingData.cs` | 25 | OutlineCategorySettingData | VFXFinal · WP-14 · contrato v2-SP |
| `IShowcaseScenario.cs` | 25 | IShowcaseScenario | VFXFinal · WP-18 · contrato v1 |
| `ReferenceKeyComparer.cs` | 24 | ReferenceKeyComparer | VFXFinal · WP-12 · contrato v2-SP |
| `LevelCheckResult.cs` | 24 | LevelCheckResult | VFXFinal · WP-25 · contrato v2-SP |
| `SurfaceRuleTier.cs` | 24 | SurfaceRuleTier | VFXFinal · WP-12 · contrato v2-SP |
| `EffectTuningDefaults.cs` | 24 | EffectTuningDefaults | VFXFinal · WP-10 · contrato v2-SP |
| `ICueScalers.cs` | 24 | ICueScalers | VFXFinal · WP-10 · contrato v2-SP |
| `IgnitionStarted.cs` | 24 | IgnitionStarted | VFXFinal · WP-11 · contrato v1 |
| `PassThroughTextProvider.cs` | 24 | PassThroughTextProvider | VFXFinal · WP-26 · contrato v2-SP |
| `PrefabSwapPair.cs` | 24 | PrefabSwapPair | VFXFinal · WP-25 · contrato v2-SP |
| `IStationAnchors.cs` | 24 | IStationAnchors | VFXFinal · WP-18 · contrato v1 |
| `IViewRegistry.cs` | 24 | IViewRegistry | VFXFinal · WP-14 · contrato v1 |
| `SurfaceSource.cs` | 23 | SurfaceSource | VFXFinal · WP-12 · contrato v2-SP |
| `IRandom.cs` | 23 | IRandom | VFXFinal · WP-10 · contrato v1 |
| `FireSpreadCue.cs` | 23 | FireSpreadCue | VFXFinal · WP-11 · contrato v1 |
| `HeadshotBurstCue.cs` | 23 | HeadshotBurstCue | VFXFinal · WP-10 · contrato v2-SP |
| `VictoryFinaleCue.cs` | 23 | VictoryFinaleCue | VFXFinal · WP-10 · contrato v2-SP |
| `FireAreaEnded.cs` | 23 | FireAreaEnded | VFXFinal · WP-11 · contrato v1 |
| `OutlineCandidate.cs` | 23 | OutlineCandidate | VFXFinal · WP-13 · contrato v2-SP |
| `PerformanceSettingsData.cs` | 23 | PerformanceSettingsData | VFXFinal · WP-14 · contrato v2-SP |
| `FakePortSource.cs` | 23 | FakePortSource | VFXFinal · WP-11 · contrato v2-SP |
| `ISoundBank.cs` | 22 | ISoundBank | VFXFinal · WP-15 · contrato v2-SP |
| `RendererMaterialState.cs` | 22 | RendererMaterialState | VFXFinal · WP-25 · contrato v2-SP |
| `EnvironmentHitClass.cs` | 22 | EnvironmentHitClass | VFXFinal · WP-12 · contrato v2-SP |
| `IEffectTuning.cs` | 22 | IEffectTuning | VFXFinal · WP-10 · contrato v2-SP |
| `FoliageBurnCue.cs` | 22 | FoliageBurnCue | VFXFinal · WP-11 · contrato v1 |
| `MedalToastCue.cs` | 22 | MedalToastCue | VFXFinal · WP-10 · contrato v2-SP |
| `StationProgressCue.cs` | 22 | StationProgressCue | VFXFinal · WP-11 · contrato v1 |
| `OutlineHighlightRequested.cs` | 22 | OutlineHighlightRequested | VFXFinal · WP-11 · contrato v1 |
| `WorldResyncRequested.cs` | 22 | WorldResyncRequested | VFXFinal · WP-10 · contrato v2-SP |
| `ISpatialQuery.cs` | 22 | ISpatialQuery | VFXFinal · WP-11 · contrato v1 |
| `SpVehicleHit.cs` | 22 | SpVehicleHit | VFXFinal · WP-13 · contrato v2-SP |
| `ITargetedView.cs` | 22 | ITargetedView | VFXFinal · INT · contrato v1.2 |
| `SegmentMask.cs` | 21 | SegmentMask | VFXFinal · WP-25 · contrato v2-SP |
| `SurfaceRule.cs` | 21 | SurfaceRule | VFXFinal · WP-12 · contrato v2-SP |
| `ICueVariator.cs` | 21 | ICueVariator, ICueVariatorSource | VFXFinal · Fase Coherencia · variantes de los efectos (7.D) · contrato v2-SP (aditivo) |
| `Ec04_MuerteSoldadoViewConfig.cs` | 21 | Ec04_MuerteSoldadoViewConfig | VFXFinal · A2 · contrato v1 |
| `IAchievementStore.cs` | 21 | IAchievementStore | VFXFinal · WP-10 · contrato v2-SP |
| `AchievementProfileLoaded.cs` | 21 | AchievementProfileLoaded | VFXFinal · WP-10 · contrato v2-SP |
| `IEntityLocator.cs` | 21 | IEntityLocator | VFXFinal · WP-10 · contrato v2-SP |
| `ResyncPolicy.cs` | 21 | ResyncPolicy | VFXFinal · WP-11 · contrato v2-SP |
| `ShowcaseFreeCameraSample.cs` | 21 | ShowcaseFreeCameraSample | VFXFinal · WP-P5 · contrato v2-SP |
| `MaterialRow.cs` | 21 | MaterialRow | VFXFinal · WP-12 · contrato v2-SP |
| `ImpactOrigin.cs` | 20 | ImpactOrigin | VFXFinal · WP-12 · contrato v2-SP |
| `OcclusionSwapAction.cs` | 20 | OcclusionSwapAction | VFXFinal · WP-25 · contrato v2-SP |
| `IInstaller.cs` | 20 | IInstaller | VFXFinal · WP-15 · contrato v1 |
| `IBusDiagnostics.cs` | 20 | IBusDiagnostics | VFXFinal · WP-10 · contrato v1 |
| `NullLog.cs` | 20 | NullLog | VFXFinal · WP-10 · contrato v1 |
| `ITextProvider.cs` | 20 | ITextProvider | VFXFinal · WP-10 · contrato v2-SP |
| `IClock.cs` | 20 | IClock | VFXFinal · WP-10 · contrato v1 |
| `SliderFormat.cs` | 20 | SliderFormat | VFXFinal · WP-26 · contrato v2-SP |
| `EffectSettingData.cs` | 20 | EffectSettingData | VFXFinal · WP-14 · contrato v2-SP |
| `PrefabSwapRole.cs` | 19 | PrefabSwapRole | VFXFinal · WP-25 · contrato v2-SP |
| `KillTrailCue.cs` | 19 | KillTrailCue | VFXFinal · WP-10 · contrato v2-SP |
| `SpDayTuning.cs` | 19 | SpDayTuning | Perfil de dia (SC_DominioBruma): sin la gradacion nocturna PP-02 y con contornos mas finos. |
| `ScenarioAsset.cs` | 19 | ScenarioAsset | VFXFinal · WP-18 · contrato v1 |
| `Ex04_TrazadorasScenarioAsset.cs` | 19 | Ex04_TrazadorasScenarioAsset | VFXFinal · A9 · contrato v1 |
| `Ex05_CrateresScenarioAsset.cs` | 19 | Ex05_CrateresScenarioAsset | VFXFinal · A7 · contrato v1 |
| `Ex06_ClimaScenarioAsset.cs` | 19 | Ex06_ClimaScenarioAsset | VFXFinal · A7 · contrato v1 |
| `Ps03_FuegoChispasScenarioAsset.cs` | 19 | Ps03_FuegoChispasScenarioAsset | VFXFinal · A7 · contrato v1 |
| `Ps04_SalpicaduraSangreScenarioAsset.cs` | 19 | Ps04_SalpicaduraSangreScenarioAsset | VFXFinal · A6 · contrato v1 |
| `ShOp01_DegradacionScenarioAsset.cs` | 19 | ShOp01_DegradacionScenarioAsset | VFXFinal · A1 · contrato v1 |
| `MissionIds.cs` | 18 | MissionIds | VFXFinal · WP-12 · contrato v2-SP |
| `ShOp02_TerrenoBosqueViewConfig.cs` | 18 | ShOp02_TerrenoBosqueViewConfig | VFXFinal · A1 · contrato v1 |
| `ShOp03_CarbonizacionViewConfig.cs` | 18 | ShOp03_CarbonizacionViewConfig | VFXFinal · A1 · contrato v1 |
| `MultiKillCue.cs` | 18 | MultiKillCue | VFXFinal · WP-10 · contrato v2-SP |
| `EntityDespawned.cs` | 18 | EntityDespawned | VFXFinal · WP-11 · contrato v1 |
| `OutlineTargetUnregistered.cs` | 18 | OutlineTargetUnregistered | VFXFinal · WP-11 · contrato v1 |
| `BurnedOut.cs` | 18 | BurnedOut | VFXFinal · WP-11 · contrato v1 |
| `CraterRecycled.cs` | 18 | CraterRecycled | VFXFinal · WP-11 · contrato v1 |
| `SignalFlareEnded.cs` | 18 | SignalFlareEnded | VFXFinal · WP-11 · contrato v1 |
| `Ec02_GranadaIncendiariaScenarioAsset.cs` | 18 | Ec02_GranadaIncendiariaScenarioAsset | VFXFinal · A9 · contrato v1 |
| `ExplosionReportOutcome.cs` | 17 | ExplosionReportOutcome | VFXFinal · WP-12 · contrato v2-SP |
| `GameUsage.cs` | 17 | GameUsage | VFXFinal · WP-10 · contrato v2-SP |
| `CraterSettingsAsset.cs` | 17 | CraterSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `DestructibleSettingsAsset.cs` | 17 | DestructibleSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `AchievementSettingsAsset.cs` | 17 | AchievementSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `CombustionMirrorSettingsAsset.cs` | 17 | CombustionMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `DestructibleMirrorSettingsAsset.cs` | 17 | DestructibleMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `ExplosionMirrorSettingsAsset.cs` | 17 | ExplosionMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `GrenadeMirrorSettingsAsset.cs` | 17 | GrenadeMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `HitAttributionSettingsAsset.cs` | 17 | HitAttributionSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `LevelSegmentSettingsAsset.cs` | 17 | LevelSegmentSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `ObjectiveMirrorSettingsAsset.cs` | 17 | ObjectiveMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `PickupSettingsAsset.cs` | 17 | PickupSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `ScoreSettingsAsset.cs` | 17 | ScoreSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `StreakMirrorSettingsAsset.cs` | 17 | StreakMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `VitalsMirrorSettingsAsset.cs` | 17 | VitalsMirrorSettingsAsset | VFXFinal · WP-11 · contrato v2-SP |
| `OutlineSettingsAsset.cs` | 17 | OutlineSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `SignalSmokeSettingsAsset.cs` | 17 | SignalSmokeSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `SoldierLifecycleSettingsAsset.cs` | 17 | SoldierLifecycleSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `VitalsSettingsAsset.cs` | 17 | VitalsSettingsAsset | VFXFinal · WP-13A · contrato v1 |
| `ILog.cs` | 17 | ILog | VFXFinal · WP-10 · contrato v1 |
| `ISurfaceProbe.cs` | 17 | ISurfaceProbe | VFXFinal · WP-11 · contrato v1 |
| `SpCheckEffectsMode.cs` | 17 | SpCheckEffectsMode | VFXFinal · WP-13 · contrato v2-SP |
| `AccessibilitySettingsData.cs` | 17 | AccessibilitySettingsData | VFXFinal · WP-14 · contrato v2-SP |
| `ICueView.cs` | 17 | ICueView | VFXFinal · WP-14 · contrato v1 |
| `Readme.cs` | 17 | Readme, Section | — |
| `CoexistenceMode.cs` | 16 | CoexistenceMode | VFXFinal · WP-25 · contrato v2-SP |
| `MobileRule.cs` | 16 | MobileRule | VFXFinal · WP-25 · contrato v2-SP |
| `SceneKind.cs` | 16 | SceneKind | VFXFinal · WP-25 · contrato v2-SP |
| `IViewerProbe.cs` | 16 | IViewerProbe | VFXFinal · WP-11 · contrato v1 |
| `ISpFrameFlush.cs` | 16 | ISpFrameFlush | VFXFinal · WP-13 · contrato v2-SP |
| `SpTargetedViewEntry.cs` | 16 | SpTargetedViewEntry | VFXFinal · WP-25 · contrato v2-SP |
| `GameHook.cs` | 15 | GameHook | VFXFinal · WP-25 · contrato v2-SP |
| `IEffectInstaller.cs` | 15 | IEffectInstaller | VFXFinal · WP-10 · contrato v2-SP |
| `PortsProviderBehaviour.cs` | 15 | PortsProviderBehaviour | VFXFinal · WP-15 · contrato v1 |
| `BallisticsSettingsAsset.cs` | 15 | BallisticsSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `BombardmentSettingsAsset.cs` | 15 | BombardmentSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `CombustionSettingsAsset.cs` | 15 | CombustionSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `ExplosionSettingsAsset.cs` | 15 | ExplosionSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `GrenadeSettingsAsset.cs` | 15 | GrenadeSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `WeatherSettingsAsset.cs` | 15 | WeatherSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `WindSettingsAsset.cs` | 15 | WindSettingsAsset | VFXFinal · WP-13B · contrato v1 |
| `ICueBus.cs` | 15 | ICueBus | VFXFinal · WP-10 · contrato v1 |
| `IDomainBus.cs` | 15 | IDomainBus | VFXFinal · WP-10 · contrato v1 |
| `IAudioVolume.cs` | 15 | IAudioVolume | VFXFinal · G2a (Integrador) · contrato v2-SP: puerto aditivo aprobado por el coordinador (pedido 1 de WP-14) |
| `OptionsPageId.cs` | 15 | OptionsPageId | VFXFinal · WP-26 · contrato v2-SP |
| `ISpProbe.cs` | 15 | ISpProbe | VFXFinal · WP-13 · contrato v2-SP |
| `ISpWorldListener.cs` | 15 | ISpWorldListener | VFXFinal · WP-13 · contrato v2-SP |
| `IShowcaseCommandSink.cs` | 15 | IShowcaseCommandSink | VFXFinal · WP-18 · contrato v1 |
| `Ec04_MuerteSoldadoScenarioAsset.cs` | 15 | Ec04_MuerteSoldadoScenarioAsset | VFXFinal · A2 · contrato v1 |
| `Ex01_HumoBengalaScenarioAsset.cs` | 15 | Ex01_HumoBengalaScenarioAsset | VFXFinal · A6 · contrato v1 |
| `Ex03_ImpactosBalaScenarioAsset.cs` | 15 | Ex03_ImpactosBalaScenarioAsset | VFXFinal · A6 · contrato v1 |
| `Lg01_MarcadorImpactoScenarioAsset.cs` | 15 | Lg01_MarcadorImpactoScenarioAsset | VFXFinal · WP-20 · contrato v2-SP |
| `Lg02_DestelloCabezaScenarioAsset.cs` | 15 | Lg02_DestelloCabezaScenarioAsset | VFXFinal · WP-20 · contrato v2-SP |
| `Lg03_BajaConfirmadaScenarioAsset.cs` | 15 | Lg03_BajaConfirmadaScenarioAsset | VFXFinal · WP-21 · contrato v2-SP |
| `Lg05_MultibajaScenarioAsset.cs` | 15 | Lg05_MultibajaScenarioAsset | VFXFinal · WP-21 · contrato v2-SP |
| `Lg07_RecogerItemScenarioAsset.cs` | 15 | Lg07_RecogerItemScenarioAsset | VFXFinal · WP-23 · contrato v2-SP |
| `Lg09_MedallaLogroScenarioAsset.cs` | 15 | Lg09_MedallaLogroScenarioAsset | VFXFinal · WP-23 · contrato v2-SP |
| `Pp01_ShockExplosionScenarioAsset.cs` | 15 | Pp01_ShockExplosionScenarioAsset | VFXFinal · A5 · contrato v1 |
| `Pp02_AtmosferaGuerraScenarioAsset.cs` | 15 | Pp02_AtmosferaGuerraScenarioAsset | VFXFinal · A5 · contrato v1 |
| `Pp03_VinetaDanoScenarioAsset.cs` | 15 | Pp03_VinetaDanoScenarioAsset | VFXFinal · A5 · contrato v1 |
| `Ps01_ExplosionBombardeoScenarioAsset.cs` | 15 | Ps01_ExplosionBombardeoScenarioAsset | VFXFinal · A6 · contrato v1 |
| `ShEl01_OutlineScenarioAsset.cs` | 15 | ShEl01_OutlineScenarioAsset | VFXFinal · A8 · contrato v1 |
| `ShEl02_BrasasScenarioAsset.cs` | 15 | ShEl02_BrasasScenarioAsset | VFXFinal · A1 · contrato v1 |
| `ShEl03_DisolucionScenarioAsset.cs` | 15 | ShEl03_DisolucionScenarioAsset | VFXFinal · A2 · contrato v1 |
| `ShOp02_TerrenoBosqueScenarioAsset.cs` | 15 | ShOp02_TerrenoBosqueScenarioAsset | VFXFinal · A1 · contrato v1 |
| `ShOp03_CarbonizacionScenarioAsset.cs` | 15 | ShOp03_CarbonizacionScenarioAsset | VFXFinal · A1 · contrato v1 |
| `ShOp04_SangreEscurridaScenarioAsset.cs` | 15 | ShOp04_SangreEscurridaScenarioAsset | VFXFinal · A2 · contrato v1 |
| `ShTr02_VidrioRotoScenarioAsset.cs` | 15 | ShTr02_VidrioRotoScenarioAsset | VFXFinal · A4 · contrato v1 |
| `ShTr04_CharcoSangreScenarioAsset.cs` | 15 | ShTr04_CharcoSangreScenarioAsset | VFXFinal · A2 · contrato v1 |
| `GrabadorVidaAni.cs` | 15 | Grabador | — |
| `SoundBankProfile.cs` | 14 | SoundBankProfile | VFXFinal · WP-15 · contrato v2-SP |
| `IPortRegistry.cs` | 14 | IPortRegistry | VFXFinal · WP-15 · contrato v1 |
| `ISubscription.cs` | 14 | ISubscription | VFXFinal · WP-10 · contrato v1 |
| `IScreenShakeScale.cs` | 14 | IScreenShakeScale | VFXFinal · G2a (Integrador) · contrato v2-SP: puerto aditivo aprobado por el coordinador (pedido 2 de WP-14) |
| `ISpInstanceHook.cs` | 13 | ISpInstanceHook | VFXFinal · WP-13 · contrato v2-SP |
| `EffectFlash.cs` | 13 | EffectFlash | VFXFinal · WP-14 · contrato v2-SP |
| `QualityProfile.cs` | 13 | QualityProfile | VFXFinal · WP-14 · contrato v2-SP |
| `EffectPriority.cs` | 12 | EffectPriority | VFXFinal · WP-25 · contrato v2-SP |
| `ISpSegmentAware.cs` | 12 | ISpSegmentAware | VFXFinal · WP-25 · contrato v2-SP |
| `OutlinePalette.cs` | 12 | OutlinePalette | VFXFinal · WP-14 · contrato v2-SP |
| `Ec01_BombardeoAereoScenarioAsset.cs` | 12 | Ec01_BombardeoAereoScenarioAsset | VFXFinal · A8 · contrato v1 |
| `Ec03_DestruccionEtapasScenarioAsset.cs` | 12 | Ec03_DestruccionEtapasScenarioAsset | VFXFinal · A4 · contrato v1 |
| `Ex02_PropagacionFuegoScenarioAsset.cs` | 12 | Ex02_PropagacionFuegoScenarioAsset | VFXFinal · A3 · contrato v1 |
| `Ps02_EscombrosScenarioAsset.cs` | 12 | Ps02_EscombrosScenarioAsset | VFXFinal · A4 · contrato v1 |
| `ShEl04_DistorsionCalorScenarioAsset.cs` | 12 | ShEl04_DistorsionCalorScenarioAsset | VFXFinal · A3 · contrato v1 |
| `ShTr03_LlamasScenarioAsset.cs` | 12 | ShTr03_LlamasScenarioAsset | VFXFinal · A3 · contrato v1 |
| `ResetCue.cs` | 11 | ResetCue | VFXFinal · WP-11 · contrato v1 |
| `Lg04_RachaBajasScenarioAsset.cs` | 11 | Lg04_RachaBajasScenarioAsset | VFXFinal · WP-22 · contrato v2-SP |
| `Lg06_ObjetivoCumplidoScenarioAsset.cs` | 11 | Lg06_ObjetivoCumplidoScenarioAsset | VFXFinal · WP-22 · contrato v2-SP |
| `ShTr01_VegetacionVientoScenarioAsset.cs` | 11 | ShTr01_VegetacionVientoScenarioAsset | VFXFinal · A3 · contrato v1 |
| `IPortSource.cs` | 10 | IPortSource | VFXFinal · WP-15 · contrato v1 |
| `CueReleaseTest.cs` | 10 | — | VFXFinal · WP-10 · contrato v2-SP |
| `CueScaler.cs` | 10 | — | VFXFinal · WP-10 · contrato v2-SP |
| `ITickable.cs` | 10 | ITickable | VFXFinal · WP-10 · contrato v1 |
| `GrabadorMil.cs` | 7 | Grabador | [sub23] Clips de los catalogos Mil en juego: -bot mil_n3 | mil_olas | mil_dominio juegan como n3 / zolas / dominio, con … |

## Player — 28 scripts, 10,912 lineas

> Traduccion de intencion a ordenes: input, posesion, seleccion, ordenes.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `PlayerInputDriver.cs` | 3314 | PlayerInputDriver | Traduce teclado/ratón reales a los mismos métodos que usa el test automático. No decide nada nuevo: es el "pegamento" de… |
| `PlayerInputDriver.Rts.cs` | 963 | PlayerInputDriver | PlayerInputDriver (parte): vista RTS -- UpdateRts, vista previa de formacion, grupos de control y seleccion por arrastre… |
| `OrderService.cs` | 816 | FormationKind, OrderService | Disposiciones posibles de un lote de destinos. Vive AFUERA de OrderService (que es una clase estatica) para que el drive… |
| `PlayerInputDriver.Radial.cs` | 779 | PlayerInputDriver | PlayerInputDriver (parte): menu radial de [Q] y ejecucion de las ordenes de escuadra. |
| `PlayerInputDriver.Vehiculo.cs` | 776 | PlayerInputDriver | PlayerInputDriver (parte): manejo de vehiculos (entrar, asientos, camara, ordenes con [T]). |
| `PedidoDeCuracion.cs` | 583 | PedidoDeCuracion | "Necesito curarme" del menu de ordenes ([Q] sostenido). De las cinco ordenes del menu, cuatro ya existian en OrderServic… |
| `Demolicion.cs` | 485 | Demolicion, DemoledorAsalto | DEMOLER (habilidad del soldado de ASALTO): plantar una carga en un muro o cobertura. Hay que estar AGACHADO y QUIETO fre… |
| `KeyBindings.cs` | 386 | KeyBindings | Item 208: remapeo de teclas. Las ~35 lecturas de teclado de PlayerInputDriver estaban hardcodeadas (kb.rKey, kb.eKey, ..… |
| `AimTargeting.cs` | 328 | AimTargetType, AimResult, AimTargeting | B4: raiz del objeto golpeado, para el anillo generico de apuntado (SelectionRingFx necesita un Transform a quien seguir,… |
| `CambioDeAliado.cs` | 266 | CambioDeAliado | P7 (#120c): cambio de aliado con [C], en FPS. pantalla, no objetos del mundo); el candidato es el mas centrado en pantal… |
| `SelectionController.cs` | 243 | SelectionController | Selección múltiple en vista RTS. |
| `PlayerInputDriver.Contextual.cs` | 232 | PlayerInputDriver | PlayerInputDriver (parte): la orden CONTEXTUAL de un toque de [Q] y el envio de aliados a interactuar. Pedido explicito:… |
| `CajaDeSuministros.cs` | 210 | CajaDeSuministros | Caja de suministros: antes las granadas (3) y la vida no se reponian NUNCA durante la partida. Caminar hasta la caja con… |
| `MunicionPickup.cs` | 170 | MunicionPickup | Municion suelta al morir un enemigo (item nuevo). 100% por codigo, sin prefab ni asset externo -- mismo espiritu que Caj… |
| `PlayerInputDriver.Interaccion.cs` | 165 | PlayerInputDriver | PlayerInputDriver (parte): detector central de IInteractable. Archivo NUEVO y aditivo: no reemplaza nada de PlayerInputD… |
| `PlayerBrain.cs` | 162 | PlayerBrain | La consciencia que salta de cuerpo en cuerpo. Traduce intención en llamadas al soldado que ocupa. Es único en la escena. |
| `Rehen.cs` | 154 | Rehen, GiroDeMarcador | Hace que el civil de la mision de rescate (RoleType.Civilian, creado por MisionDirector.AparecerCivil) se distinga a sim… |
| `PlayerInputDriver.Escuadra.cs` | 128 | PlayerInputDriver | PlayerInputDriver (parte): orden de la escuadra. El lugar en la lista fija a que numero de roster y a que [F1..F9] respo… |
| `RescateAutomatico.cs` | 127 | RescateAutomatico | A5: "un aliado libre va a revivirte y frena el timer". Mismo patron que PedidoDeCuracion (curarse por pedido del jugador… |
| `TrazadoDeCamino.cs` | 113 | TrazadoDeCamino | Trazar un recorrido con [Ctrl] y arrancarlo con [Espacio]. La diferencia con Shift+click (que ya encolaba ordenes) es cu… |
| `OrdenesDeEscuadra.cs` | 109 | OrdenesDeEscuadra, PuntoDeCobertura | Ordenes nuevas del radial que no vivian en OrderService: cubrirse segun hacia donde se mira y "todos quietos". Estaticas… |
| `OrderHistory.cs` | 96 | OrderHistory, Entry | Item 221: historial de ordenes. El jugador daba una orden a un lote y a los pocos segundos ya no tenia forma de saber qu… |
| `AccionesEnCurso.cs` | 95 | AccionesEnCurso, Accion | Ronda 13 (puntos 2 y 3): registro de "que esta haciendo ahora cada soldado" cuando la accion tarda (reanimar, curar, det… |
| `Reanimacion.cs` | 74 | Reanimacion | Ronda 13 (puntos 1 y 8): UNICO camino para revivir a un soldado caido. Lo usan la tecla [E], la habilidad del medico ([C… |
| `PlayerInputDriver.GestoMoverAliado.cs` | 52 | PlayerInputDriver | PlayerInputDriver (parte): bug #205 ("si mantengo sobre un aliado y mantengo apretada la barra espaciadora y muevo el cu… |
| `MandoFps.cs` | 39 | MandoFps | Lectura del gamepad para la vista en primera persona. El juego lee el teclado directo (no usa InputActions), asi que el … |
| `PossessionService.cs` | 28 | PossessionService | Ejecuta la transferencia de control y la anuncia. El cuerpo abandonado no se destruye ni se congela: su AiBrain se react… |
| `PlayerInputDriver.Registro.cs` | 19 | PlayerInputDriver | Servicio unico de la escena: se registra al activarse en vez de que cada consumidor lo busque con un barrido. El suite (… |

## Presentation — 153 scripts, 31,674 lineas

> Todo lo que se ve y se oye en el mundo: VFX, audio, marcadores, pools visuales.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `MinimapIcon.cs` | 1062 | MinimapIcon | Circulo chato que representa a un soldado/vehiculo en el minimapa. Vive en su propia capa (Minimap), que la cámara princ… |
| `SfxSinteticoDeCampo.cs` | 917 | SfxSinteticoDeCampo | Generadores sinteticos y deterministas de los SfxKind de la Fase Coherencia (7.I). ESQUELETO: cada lote devuelve un tono… |
| `AudioDirector.cs` | 884 | SfxChannel, PerfilEspacial, VoiceState | Canales de mezcla (item 186). Van a nivel de namespace y no anidados en AudioDirector por la misma razon que SfxKind viv… |
| `MainMenuController.cs` | 800 | MainMenuController, Tarjeta | Menú de inicio: [Jugar] carga la escena de gameplay, [Salir] cierra el juego (o sale de Play mode si esto corre en el Ed… |
| `ImpactFx.cs` | 792 | ImpactFx, FxMode, ImpactFxPool | Mini-explosion al impactar: una esfera que se agranda rapido y despues se achica hasta desaparecer, en el punto exacto d… |
| `OrderMarkerFx.cs` | 780 | OrderMarkerFx | Pedido explicito: "en el caso de la orden no quiero un cilindro en destino, quiero un sistema de particulas". Estallido … |
| `GenericSfx.cs` | 744 | SfxKind, GenericSfx | Los miembros nuevos van SIEMPRE al final: el valor entero de cada uno es lo que quedaria guardado si alguna vez se seria… |
| `PauseController.cs` | 655 | PauseController | Pausa con [ESC]: congela el tiempo (Time.timeScale=0) y muestra el panel de pausa, con un sub-panel de "Configuraciones"… |
| `AjustesDeNivelR19.cs` | 646 | AjustesDeNivelR19, Cara, Zona | Ronda 19, punto 4 "Vestir exterior servidores" (Docs/PLAN_R19_v2.md, 3.4, tareas F1-F2). Parche de RUNTIME (las escenas … |
| `AjustesDeNivelR20.cs` | 563 | AjustesDeNivelR20 | Ronda 20, punto 4 de Docs/COLA_PENDIENTES.md: "emprolijar totalmente la zona final" (objetivo 6: la azotea de la mansion… |
| `AjustesDeNivelR17.cs` | 555 | AjustesDeNivelR17, ParpadeoDeLeds, ServidoresVivosR17 | Ronda 17, pedidos 3 y 10 (plan 2.7): vida en la sala de servidores (interior) y en su fachada (exterior). Mismo patron q… |
| `AnimacionDeAccion.cs` | 495 | TipoAccion, AnimacionDeAccion, AnimacionDeAccionSoldado | Bug #067: animacion para TODA accion de un soldado (curar, revivir, plantar carga, operar un panel, hackear, reparar, re… |
| `Fragmentador.cs` | 479 | Fragmento, Fragmentador, Lote | Ronda 12: "quiero fisicas... que las cosas se destruyan de a piezas reales, que se fragmente". Antes un obstaculo que co… |
| `UnitLocatorCylinder.cs` | 479 | UnitLocatorCylinder | Pedido explicito: reemplazar los cilindros localizadores por un gizmo de ROMBO (dos capas: un rombo blanco de fondo, mas… |
| `SfxSintetico.cs` | 459 | SfxSintetico | Sintesis por codigo de los sonidos de combate que no tienen grabacion real (ronda 7): explosion, cohete, granada, cuchil… |
| `ObstacleMarker.cs` | 439 | ObstacleMarker | Marca un cubo como "obstáculo" para que un proyectil lo detecte y el jugador tenga feedback distinto al pegarle a un obs… |
| `WorldUiDirector.cs` | 439 | WorldUiDirector | Un unico recorrido para TODA la UI de mundo (barras de vida, marcador de poseido, iconos de minimapa) mas nivel de detal… |
| `SoldierAnimatorDriver.cs` | 423 | SoldierAnimatorDriver | Traduce lo que el soldado YA hace a parametros del Animator. No decide nada: no mueve, no dispara, no cambia de estado. … |
| `GameOutcomeController.cs` | 385 | GameOutcomeController | Pantallas de victoria y derrota: UI distinta para cada una (colores, texto) pero los mismos dos botones -- Reintentar (r… |
| `SfxSintetico.Victoria2.cs` | 368 | SfxSintetico | #129: himno de victoria v2, sintetizado por codigo (nada descargado). ESTEREO, 44,1 kHz, ~38 s en Re mayor a 100 bpm, 15… |
| `CubeFxReactor.cs` | 357 | CubeFxReactor | Único puente entre el bus de eventos y lo que se ve/oye de un soldado. No decide nada de gameplay: solo reacciona. Se au… |
| `RetiroDeEnemigosCaidos.cs` | 354 | RetiroDeEnemigosCaidos, Fase, Cadaver | Pulido del nivel 2 (Sheets, Centro de datos: "estan durmiendo siesta"): los enemigos abatidos se quedaban tirados en el … |
| `MusicDirector.cs` | 348 | MusicDirector, MusicaVictoriaRunner | G4: dos temas que se cruzan solos segun si hay combate cerca de la camara. Este prototipo no tiene pistas de musica impo… |
| `AccionesEnCursoView.cs` | 322 | AccionesEnCursoView, BarraMundo | Ronda 13 (puntos 2 y 3). Dibuja lo que reporta AccionesEnCurso: * una BARRA DE CARGA en el mundo, en el punto medio entr… |
| `LoadingScreenController.cs` | 318 | DatosDelMapa, MapaDeCarga, LoadingScreenController | P11 (#130): lo que MapasDeCarga (Editor) deja en Mapa_<escena>.json: el recorrido de la escena normalizado (0..1, arriba… |
| `DecalPool.cs` | 312 | DecalKind, DecalDesvanecido, DecalAnclado | La quemadura del crater dura 25 s entera y se desvanece en los 35 s siguientes; despues se apaga y su lugar se reusa. |
| `DestruccionDeVehiculo.cs` | 308 | DestruccionDeVehiculo, ChapaVolante, CraterPool | Bug #072 (parte visual): explosiones con CRATER en el piso (que antes quedaba escondido bajo el asfalto), chapas que sal… |
| `AjustesDeNivelCoherencia.cs` | 304 | AjustesDeNivelCoherencia, Informe, Prop | Fase Coherencia P3.9 (7.F-1): limpieza en juego de Tutorial, Nivel 1 y Nivel 2 (las escenas no se regeneran). Es conserv… |
| `DiamondGizmo.cs` | 303 | DiamondGizmo | Utilidad compartida para armar el gizmo de rombo que reemplaza a los cilindros localizadores. Pedido explicito: "esos ro… |
| `PantallaDeResultado.cs` | 303 | PantallaDeResultado | Bug #064: "agrega una animacion, que no sea una pantalla de golpe, que tenga su fade o efecto". La pantalla de victoria/… |
| `RoleIconFactory.cs` | 296 | IconoDeEnemigo, RoleIconFactory | Iconos chicos para el roster (abajo a la izquierda). Pedido explicito: "mas simplificado con iconos simples que descargu… |
| `DebrisPool.cs` | 277 | DebrisPool, Debris | Escombros con presupuesto FIJO. Instanciar por evento haria que un combate masivo generase basura sin control y el recol… |
| `WeaponBackRack.cs` | 276 | WeaponBackRack | Pedido explicito: "quiero poder ver el soldado q manejo y sus armas en su espalda". Cuelga un cubo chico por cada arma d… |
| `EngranajesDeAccion.cs` | 270 | EngranajesDeAccion, Engranaje, Muestra | Bug #066: "engranaje girando sobre el operador y sobre el interactuable". Por cada accion que reporta AccionesEnCurso (c… |
| `EntityStateDebugView.cs` | 270 | EntityStateDebugView | Pedido explicito: una esfera chica flotando arriba de cada soldado (aliado/enemigo), del vehiculo y de cada obstaculo, q… |
| `EnemyAlertIndicatorView.cs` | 258 | EnemyAlertIndicatorView | Marca sobre la cabeza del enemigo que dice si ya te detecto o no. Sin esto no habia forma de saber, antes de que empiece… |
| `KillCylinderFx.cs` | 248 | KillCylinderFx | Marca el lugar donde cae un enemigo con un cilindro delgado que sube muy por encima del mapa y se desvanece solo. Mismo … |
| `VehicleFxReactor.cs` | 246 | VehicleFxReactor, VehicleSmokePuff | Reaccion visual/sonora propia del vehiculo al recibir daño. Antes un impacto solo bajaba una barra de vida en el HUD -- … |
| `GameplaySceneBootstrap.cs` | 244 | GameplaySceneBootstrap | Marca en el log de flujo que la escena de gameplay terminó de cargar (Start corre después de que todo el resto ya se con… |
| `UnitLabelView.cs` | 244 | UnitLabelView | C1: etiqueta al pie de cada unidad con su vida, su tipo (aliado / enemigo / vehiculo / interactuable) y, si es montable,… |
| `DestructibilidadDelNivel.cs` | 238 | DestructibilidadDelNivel, VigilanteDeDestruccion | #402 ("todos los objetos se tienen que poder destruir"): el nivel se arma por codigo y cada builder decidia por su cuent… |
| `AjustesDeNivelNov08.cs` | 237 | AjustesDeNivelNov08, Vigilante, MarcaLuzAtenuada | Ajustes del nivel pedidos en los bugs #369, #375, #382, #387 y #392 (2026-11-08). Se aplican al cargar SC_Operacion* sob… |
| `TransparenciaDeOclusores.cs` | 234 | TransparenciaDeOclusores, Estado | Bug #219 ("me obstaculiza algo: aplica transparencia a lo que esta entre la camara y el seleccionado"): paredes, techos … |
| `SfxSintetico.Victoria.cs` | 231 | SfxSintetico | WP2 (#093): himno de victoria y salvataje, sintetizado por codigo (nada descargado). 26,5 s en Re mayor a 92 bpm, progre… |
| `CurandoAnimacion.cs` | 228 | CurandoAnimacion, Estado, AvisoCentral | Animacion de CURAR / REANIMAR (pedido del bug #8: "quiero que tenga una animacion de curarme"). Los soldados son de bloq… |
| `EstiloDeFuego.cs` | 221 | FormaDeTrazadora, FormaDeFogonazo, FormaDeImpacto | Variantes de los efectos de combate: cambian forma, color y duracion (no solo el tamano) segun el arma, el bando, la sup… |
| `IndicadorDeCaidos.cs` | 221 | IndicadorDeCaidos, Marca | Bug #10: "falta un indicador para saber que necesita reanimacion y ubicacion; en el minimapa debe parpadear". Por cada a… |
| `PostFxDirector.cs` | 215 | PostFxDirector | Items 176 (aberracion cromatica por daño) y 178 (desenfoque de movimiento en el vehiculo). Los dos necesitan post-proces… |
| `CoverHologram.cs` | 214 | CoverHologram | Holograma de cobertura. Mientras el jugador mantiene [Shift] apuntando a una cobertura se muestra, ESTATICO y 90 % trans… |
| `FuentesDeAgua.cs` | 212 | FuentesDeAgua | Bug #008 (Sheets): "sumar shader (ambientacion de fuente de agua)". El agua de las fuentes era un cilindro con un color … |
| `HealthBarView.cs` | 208 | HealthBarView | Barra de vida flotante sobre un soldado. Sube y baja con la vida y siempre mira a la cámara activa (billboard) — sirve i… |
| `SpriteFx.cs` | 208 | SpritesReales, SpriteFx | Ronda 12: los impactos de granada/canon eran una esfera de color y las marcas en el piso, quads grises lisos (placeholde… |
| `SfxSintetico.Operacion.cs` | 206 | SfxSintetico | Sintesis por codigo de los sonidos de la Operacion Cuartel (todo CC0 por construccion: se genera con matematica, no se d… |
| `SoldierMeleeAnim.cs` | 197 | SoldierMeleeAnim | Animacion del golpe de cuchillo ([F]), procedural y por CODIGO sobre el esqueleto humanoide. Pedido explicito: "la anima… |
| `KillFeedbackDirector.cs` | 196 | KillFeedbackDirector | Un solo lugar que decide como se comunica una baja. Estaba repartido (el kill feed apilaba lineas por su cuenta, la miri… |
| `SafeMaterial.cs` | 196 | SafeMaterial | Fuente unica y a prueba de fallos para materiales solidos de FX (anillos, marcadores, impactos, debris, indicadores...).… |
| `DianaDeObjetivo.cs` | 191 | DianaDeObjetivo | Bug #096: "una diana sobre el enemigo al que mandas atacar". Marca de blanco sobre la cabeza del enemigo elegido: dos an… |
| `SonidosDeOperacion.cs` | 190 | SonidosDeOperacion | Sonidos "vivos" del nivel, todos generados por codigo (ver SfxSintetico.Operacion): como cada uno es un AudioSource 3D c… |
| `VehicleMountIndicator.cs` | 186 | VehicleMountIndicator | Cuando le apuntás a un vehículo, muestra una flecha (cilindro + cono, apuntando de arriba hacia abajo) sobre el vehículo… |
| `RachaDeBajas.cs` | 183 | RachaDeBajas | Bug #079: "carteles DOBLE/TRIPLE/PENTA KILL; con 5 seguidas, mas velocidad y doble dano". 3 = TRIPLE KILL, 4 = CUADRUPLE… |
| `AttackLineManager.cs` | 181 | AttackLineManager | Línea roja entre un soldado y el enemigo al que le está disparando mientras está en estado Attack. Revisa a todo el mund… |
| `FloatingDamageTextManager.cs` | 181 | FloatingDamageTextManager, Entry | Numero de daño que sube y se desvanece sobre el objetivo golpeado. Antes no habia ninguna confirmacion visual de cuanto … |
| `FlechaDeOleada.cs` | 179 | FlechaDeOleada | WP10 (#101): la flecha roja que anuncia por donde entra una oleada. Una flecha grande (12 m) en el piso, apoyada sobre l… |
| `ArmaEnLaMano.cs` | 178 | ArmaEnLaMano | Del plan del usuario: "Los soldados no tienen armas. Deberian tener armas". Armas tenian: WeaponVisual existe en todos d… |
| `HudIconFactory.cs` | 175 | HudIconFactory | Iconos chicos para el HUD de abajo a la derecha (cuchillo/granada/ recarga). Pedido explicito: "q use iconos... intenta … |
| `SparkleBurstFx.cs` | 175 | SparkleBurstFx | Estallido generico de particulas de un solo uso, pooleado con tope duro (mismo criterio que OrderMarkerFx/DebrisPool/Imp… |
| `SombrasDeLuces.cs` | 173 | SombrasDeLuces | Bug #138 ("la luz no es real, no deberia pasar obstaculos"): las luces puntuales (farolas, luces de los edificios) proye… |
| `MiraOptica.cs` | 172 | MiraOptica | La optica del arma en primera persona. El zoom que ya existia angosta el FOV de la camara principal (60 -> 25): eso acer… |
| `ParticleMaterialFactory.cs` | 172 | ParticleMaterialFactory | Fuente unica de materiales para ParticleSystem con blend alfa real y colorOverLifetime funcionando de verdad. BUG REAL e… |
| `Feedback.cs` | 171 | Feedback, WorldTag | Punto unico de feedback de las ACCIONES del juego. Pedido de pulido: un solo canal por accion. Feedback.Accion = sonido … |
| `MinimapAttackerRings.cs` | 164 | MinimapAttackerRings, RingState | Usa un material simple para que se vea el color |
| `OrderLineManager.cs` | 160 | OrderLineManager, Linea | Linea del soldado a su destino mientras dure una orden de movimiento simple en RTS. El marcador (OrderMarkerFx) ya dice … |
| `SiluetasDeMinimapa.cs` | 160 | SiluetaMinimapa, SiluetasDeMinimapa | Marcador opcional: un builder puede agregarlo a cualquier objeto con BoxCollider para que su silueta aparezca en el mini… |
| `BarraDeVidaVehiculo.cs` | 159 | BarraDeVidaVehiculo | Ronda 13 (punto 9): los tanques tambien tienen barra de vida. HealthBarView es solo de soldados (se ata con GetComponent… |
| `InteractGearMarker.cs` | 154 | InteractGearMarker | Pedido explicito: "que no aparezca texto sino arriba un rombo pero con imagen de un engranaje para saber que es interact… |
| `TrayectoriaGranadaView.cs` | 152 | TrayectoriaGranadaView | Vista previa de la granada mientras se MANTIENE [G]: la curva exacta (la misma simulacion que usa la granada de verdad, … |
| `SoldierGrenadeAnim.cs` | 150 | SoldierGrenadeAnim | Animacion del lanzamiento de granada ([G]), procedural y por CODIGO sobre el esqueleto humanoide, en el mismo estilo que… |
| `CuchilloFx.cs` | 148 | CuchilloFx, TajoVisual | Presentacion del golpe de cuchillo ([F], ronda 7): el cuchillo aparece en la mano, barre un arco con estela, suena el ta… |
| `RagdollDeExplosion.cs` | 146 | RagdollDeExplosion, Hueso | Ragdoll fisico (item 55) para los soldados que MUEREN por una explosion: en vez de la animacion de muerte, el esqueleto … |
| `AmbienteDeBioma.cs` | 144 | AmbienteDeBioma | P4.11 (7.I): cama de ambiente segun el bioma, en 2D y por el canal Ambiente. Dos voces propias para fundir al cambiar de… |
| `OndasDeRotor.cs` | 144 | OndasDeRotor, Onda | Bug #075: ondas de viento circulares que se expanden por el piso bajo el helicoptero. Pool propio de 10 quads planos con… |
| `RevivePromptView.cs` | 143 | RevivePromptView | Cartel mundial "[Q] REVIVIR" sobre un aliado caido. Mismo patron que UnitLabelView (Canvas WorldSpace propio, billboard … |
| `SelectionRingFx.cs` | 142 | SelectionRingFx | Anillo (cilindro chato) que sigue a un soldado seleccionado y pulsa a simple vista quién está elegido en la vista RTS. |
| `MenuAmbiente.cs` | 139 | MenuAmbiente | Ambiente del menu principal (item 21): musica de fondo y un fondo tactico animado (mapa con cuadricula que se desplaza y… |
| `SfxSintetico.Perro.cs` | 136 | SfxSintetico, Resonador | Sonidos del perro enemigo y de los enemigos pesados/escudero (2026-11-13), sintetizados con un modelo fuente-filtro como… |
| `SquadStateIndicatorView.cs` | 134 | SquadStateIndicatorView | AiStateChangedEvent se publicaba en cada cambio pero nadie lo consumia visualmente del lado propio: el jugador no sabia … |
| `SubtitulosView.cs` | 134 | SubtitulosView, Renglon | PM2: los subtitulos de sonido ya no pasan por la cola de avisos del HUD: tienen su propia banda abajo, con hasta tres re… |
| `AjustesDeNivelOpus.cs` | 132 | AjustesDeNivelOpus | Revision Opus 5.5 del diseno del nivel (2026-11-11). Dos ajustes que se aplican en juego (el nivel se arma por codigo y … |
| `Luminaria.cs` | 132 | Luminaria | #104: duracion del parpadeo de la lampara agonizando (luz cosmetica, la funcional se apaga en el acto). |
| `SenaleticaDeNivel.cs` | 127 | SenaleticaDeNivel | Fase Coherencia P3.11 (7.F-3): lenguaje de luz (ambar = objetivo) y nombres de zona. Una baliza ambar sigue al objetivo … |
| `LimpiezaDeEscena.cs` | 126 | LimpiezaDeEscena | Del plan del usuario: "Al re cargar la escena no se limpian los decals". Es cierto y no era solo de los decals. Los tres… |
| `PossessedMarkerView.cs` | 126 | PossessedMarkerView | En vista RTS el roster marcaba al poseido pero el mundo no: con la tropa dispersa habia que cruzar el nombre del roster … |
| `MuzzleLightPool.cs` | 121 | MuzzleLightPool, MuzzleFlashLight | Un destello plano pegado a la boca no ilumina nada. Una Light real encendida uno o dos frames cambia por completo la per… |
| `PatrolRouteLine.cs` | 119 | PatrolRouteLine | Marca el circuito de patrulla de un enemigo con una esfera por punto, en vez de un LineRenderer. Pedido explicito: la lí… |
| `PrevisualizacionDeCoberturas.cs` | 117 | PrevisualizacionDeCoberturas | Bug #189 ("al apuntar X soldados a coberturas, que se iluminen esas coberturas segun la cantidad de soldados y cercania,… |
| `CaidaDeCuerpos.cs` | 116 | CaidaDeCuerpos, Cuerpo, CuerpoEnRampa | Bug #421 ("hay cuerpos flotando, no deberia pasar"): un soldado muerto que queda en el aire (lo mataron colgado de la cu… |
| `SangreFx.cs` | 115 | SangreFx | Ronda 13 (T1): sangre de la cuchillada. Pedido del dueno: "particulas de sangre MUY visibles". Una rafaga de 48 particul… |
| `ObjectiveArrowIndicator.cs` | 112 | ObjectiveArrowIndicator | Pedido explicito: "en la base del soldado una flecha que indique hacia donde ir" -- un decal plano en el suelo, pegado a… |
| `ShapeMarkerFx.cs` | 112 | ShapeMarkerFx, LiberarMaterialClonado | Bug #068: anillo de DESTINO. Anillo con barrido angular (estela que se apaga alrededor del circulo, una punta brillante … |
| `FuentesBelicas.cs` | 111 | FuentesBelicas | Ronda 12: dos fuentes belicas (OFL, Resources/UI/Fuentes) para TODOS los textos: menu inicial, tutorial y partida. Los ~… |
| `SalaDespejadaEnRts.cs` | 109 | SalaDespejadaEnRts | Pedido 2026-11-07: "eliminar luces y vigas para vista desde arriba, en la zona de servidores y computadoras, SOLO en la … |
| `Subtitulos.cs` | 104 | Subtitulos, Tam | Subtitulos de sonido (accesibilidad, item 28): con la opcion activa, los sonidos que importan en combate (disparos, expl… |
| `AnuncioDeZonas.cs` | 103 | AnuncioDeZonas, Zona | Avisa en que bloque del nivel esta el jugador (el nivel mide 320 m de largo: sin esto no hay sensacion de avance). Al en… |
| `InteractHintView.cs` | 103 | InteractHintView | Pedido explicito: "cuando me acerco a un interactuable quiero abajo un texto que diga: Apreté [E] para entrar". El rombo… |
| `ObjectiveDiamondMarker.cs` | 103 | ObjectiveDiamondMarker | Pedido explicito: el mismo gizmo de rombo (fondo blanco + interior de color) que usan enemigos/aliados, pero AMARILLO y … |
| `SelectionRingManager.cs` | 103 | SelectionRingManager | Escucha SelectionChangedEvent y mantiene un anillo pulsante por cada soldado seleccionado, creándolos y destruyéndolos s… |
| `LimpiezaDeDuplicados.cs` | 102 | LimpiezaDeDuplicados, Clave | Bugs #002 y #003 (Sheets, Infiltrar): "corregir modelos duplicados o encimados" y "corregir colisiones de objetos (chequ… |
| `LuzLegible.cs` | 101 | LuzLegible | Pedido del usuario ("que se vea menos oscuro"): los niveles son de noche, pero personajes, muros y suelo tienen que dist… |
| `AyudaDeCaido.cs` | 100 | AyudaDeCaido | Bug #253 ("quiero ver sus cadaveres y con animacion de pidiendo ayuda"): un aliado caido (todavia reviviable) se queda e… |
| `CaidaConExplosion.cs` | 100 | CaidaConExplosion | G1 (#66, 2026-12-15): "quedo flotando lo de arriba: deberia caerse y explotar en la caida". Cuando cae el soporte de alg… |
| `CascadaDeApoyos.cs` | 99 | CascadaDeApoyos | G1 (#77, 2026-12-15): "tire los muros y hay unas barritas arriba de las entradas: quitalas". Un dintel (la viga sobre el… |
| `AudioDucking.cs` | 98 | AudioDucking | Sordera momentanea tras una explosion muy cercana (item 181). Este proyecto no tiene AudioMixer (todos los clips se gene… |
| `IndiceDeAdornos.cs` | 87 | IndiceDeAdornos, Entrada | Pedido "picos de ms con muchos cohetes": cada derrumbe (ObstacleMarker.OcultarAdornosHuerfanos) buscaba los adornos suel… |
| `SfxSintetico.Graves.cs` | 85 | SfxSintetico | WP2 (#072): graves de explosion/cañon y chapa de la destruccion de un vehiculo. Todo sintetizado por codigo (determinist… |
| `ArbolDeTerreno.cs` | 80 | ArbolDeTerreno | Bug #037/#038 (2026-12-14): "todo es destructible, los arboles tambien". Un arbol del Terrain no es un GameObject: solo … |
| `LazoDeSonido.cs` | 80 | LazoDeSonido | A2 (auditoria): los sonidos que son lazos (lanzallamas, dron, mula) se relanzaban enteros cada medio segundo y un solo e… |
| `LuminariasEnRts.cs` | 80 | LuminariasEnRts | Bug #43 (2026-12-14): "En RTS quita las luminarias". Vistas desde arriba, los apliques, faroles, farolas y guirnaldas so… |
| `CursorContextual.cs` | 79 | CursorTipo, CursorContextual | Ronda 11 (punto 16): en RTS, con soldados seleccionados, el cursor cambia al apuntar algo con lo que se puede interactua… |
| `TomaDeVictoria.cs` | 79 | TomaDeVictoria | Bug #220 ("mejora la toma de camara"): al ganar, la camara quedaba pegada al hombro del soldado que manejabas. Ahora hac… |
| `PisoInteractableHighlight.cs` | 77 | PisoInteractableHighlight | Pedido explicito: "los interactuables en el piso resalten con un cilindro para saber que es interactuable, solamente al … |
| `LimitadorDeMezcla.cs` | 76 | LimitadorDeMezcla, Nucleo | A1 (auditoria): la suma de voces recortaba (13.982 cuadros al tope en el nivel 1) y nadie la cuidaba. Limitador sobre la… |
| `SfxSintetico.Francotirador.cs` | 76 | SfxSintetico, SniperFx | Bug #241 ("el disparo del francotirador deberia tener un efecto visual y sonoro especial y la recarga un efecto sonoro f… |
| `RutaAlObjetivo.cs` | 73 | RutaAlObjetivo | Pedido explicito: "quiero q al mantener C se muestre un destino, una linea del camino hacia el objetivo". A diferencia d… |
| `CuchilladaLenta.cs` | 72 | CuchilladaLenta | Bug #274: "al dar una cuchillada el tiempo se relentiza y se escucha un desgarro, un buen efecto sonoro; mata de una cuc… |
| `ChispasDeMetal.cs` | 70 | ChispasDeMetal | Chispas de una bala contra metal (el escudo del escudero): una rafaga de cubitos incandescentes que sale disparada por l… |
| `ImpactCubes.cs` | 61 | ImpactSurface, ImpactCubes | Impacto de un proyectil, en cubitos (pedido: "si es soldado cubitos de distintos tamaños rojos, si es piso verde y si es… |
| `PrecalentadoDeCombate.cs` | 60 | PrecalentadoDeCombate, Anfitrion | Bug #052/#053/#062 ("se me trabo todo", "se laguea muchisimo"): el profiler mostro que los tirones de 80-150 ms salian d… |
| `FeedbackDeRevivir.cs` | 58 | FeedbackDeRevivir | Bug #089: "quiero un sonido gratificante y anillos en el piso al revivir". Reanimacion.Revivido es el camino UNICO de fi… |
| `LuzTitilante.cs` | 58 | LuzTitilante | Luz de fuego / farol viejo: la intensidad oscila con ruido suave (nunca se apaga del todo) y, si tiene `Llama`, esa mall… |
| `InteractableDiamond.cs` | 51 | InteractableDiamond | — |
| `LightProp.cs` | 50 | LightProp | Objeto liviano (un bidon, una caja) que se vuelca al ser atropellado por el vehiculo. El tanque atravesaba el escenario … |
| `BalizaPulsante.cs` | 49 | BalizaPulsante | Baliza que late: la luz (y la malla emisiva, si tiene) suben y bajan de forma pareja. Sirve para el refugio del rehen (c… |
| `BattleManager.cs` | 49 | BattleManager | Condición de victoria: cuando todos los enemigos de la lista mueren y todavía queda algún soldado propio vivo, muestra l… |
| `MatorralDeTerreno.cs` | 49 | MatorralDeTerreno | Bug #046 (2026-12-14): "los arboles y arbustos tambien deben ser destruibles". Los arbustos grandes y medios de SC_Gamep… |
| `MinigunFx.cs` | 49 | MinigunFx | Particulas y "feeling" de los disparos de la minigun del enemigo pesado (pedido 2026-11-07: "que tenga particulas sus di… |
| `BrazoIk.cs` | 48 | BrazoIk | IK analitico de dos huesos para el brazo derecho, en el espacio del soldado (derecha, arriba, adelante). No depende de l… |
| `ColisionesDeLaCiudad.cs` | 48 | ColisionesDeLaCiudad | Coherencia de la ciudad (2026-11-06): el barrido de piezas grandes sin collider encontro props macizos que se atravesaba… |
| `PolvorinSinCartelFlotante.cs` | 47 | PolvorinSinCartelFlotante | #61: "ese cartel quedo flotando". El Polvorin (4 barriles explosivos) lleva un mastil y un cartel amarillo "PELIGRO / EX… |
| `TitulosDeObjetosOcultos.cs` | 47 | TitulosDeObjetosOcultos | Pulido del nivel 2 (2026-11-07): "titulos de zonas innecesarias / titulos de nombres de objeto". Los letreros de texto f… |
| `LucesDelHelipuerto.cs` | 42 | LucesDelHelipuerto | Bug #063: "quiero puntitos de luminarias chiquitas donde aterriza el helicoptero". Balizas chiquitas alrededor del helip… |
| `OcultadorDeArma.cs` | 41 | OcultadorDeArma | Apaga los renderers del arma que el soldado lleva en la mano durante una animacion procedural (golpe de cuchillo, lanzam… |
| `FocoBarredor.cs` | 38 | FocoBarredor | Reflector de una torre: el haz barre de un lado a otro (yaw oscilante alrededor de `yawCentro`, con el cabeceo fijo haci… |
| `SafeMaterialTint.cs` | 38 | SafeMaterialTint | Reaplica un SafeMaterial.Create(color) a los Renderer hijos cada vez que el objeto se habilita. Existe para contenido de… |
| `SfxSintetico.Faro.cs` | 37 | SfxSintetico | #104: sonido del faro (Luminaria) al romperse: estallido de vidrio (crack seco + cascada de tintineos agudos) y el chisp… |
| `AjustesDeNivelNov11.cs` | 36 | AjustesDeNivelNov11 | Ajustes del nivel de los bugs #415 y #422 (2026-11-11). Lo recorre AjustesDeNivelNov08.ProcesarTransform, con el mismo r… |
| `TechoOcultable.cs` | 36 | TechoOcultable | Bug #289: la sala del centro de datos ahora tiene techo. Para que no tape la vista tactica (RTS, camara cenital) ni una … |
| `SfxSintetico.RafagaHeli.cs` | 34 | SfxSintetico | Bug #297 ("el sonido de disparos del helicoptero es molesto, reemplazalo por uno mejor"): antes cada bala de las dos ame… |
| `SfxSintetico.Fuentes.cs` | 32 | SfxSintetico | R17 (pendiente 2.8): murmullo de agua de las fuentes. Ruido filtrado en dos pasadas (un "shhh" grave y otro mas suave) c… |
| `FondoDeMinimapa.cs` | 28 | FondoDeMinimapa | Fondo del minimapa: la camara del minimapa solo ve su capa, asi que terreno, rio, caminos y casas van en una vista cenit… |
| `MarcadorDeMision.cs` | 27 | MarcadorDeMision | Marcador de referencia para puntos clave de la mision (plaza, helipuerto, refugio del civil): sin Renderer ni Collider, … |
| `MuerteDefinitivaFx.cs` | 26 | MuerteDefinitivaFx | Vista de CaidasDeTropa: cuando nadie llego a levantarlo, el cuerpo se deshace en cubos y se avisa si era de los tuyos. |
| `RomboVisibilidad.cs` | 22 | RomboVisibilidad | Pedido explicito: "en la cinematica se desactivan todos los rombos, todos". Un interruptor global unico en vez de que ca… |
| `EstructuraEnCaida.cs` | 8 | EstructuraEnCaida | Marca al pivote (y al corredor de la corrutina) de lo que esta cayendo (CaidaConExplosion): el derrumbe de otros obstacu… |

## Red — 20 scripts, 4,024 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CoopDeCampana.Anfitrion.cs` | 580 | CoopDeCampana, Invitado | Lado del anfitrion: numera los cuerpos, manda la foto y los avisos, y aplica lo que piden los invitados. |
| `CoopDeCampana.Invitado.cs` | 494 | CoopDeCampana | Lado del invitado: copia el mundo del anfitrion y maneja a su soldado. |
| `PruebaDeCampanaEnRed.cs` | 441 | PruebaDeCampanaEnRed | Solo en un player con "-redcampana anfitrion|cliente1..3 -redsalida <carpeta> -redpartida <201..> [-redphoton [-redwss]]… |
| `SesionEnRed.cs` | 381 | EstadoDeSala, SesionEnRed, M | Sesion en red con anfitrion (PLAN_FASE_ZOMBIS 4: modo Host). El anfitrion simula; los clientes mandan comandos a 30 Hz (… |
| `CoopDeCampana.cs` | 313 | CoopDeCampana, E, P | Cooperativo de la campana sobre SesionEnRed. El anfitrion juega la mision de siempre (directores, IA, dano) y manda lo q… |
| `CoopDeCampana.Vehiculos.cs` | 255 | CoopDeCampana | Vehiculos: quien va en cada asiento lo decide el anfitrion y se replica. Quien maneja lo mueve en su maquina (igual que … |
| `TransporteFusion.cs` | 254 | SalasFusion, TransporteFusion, Canal | Adaptador de Photon Fusion 2 (Docs/ACTIVAR_PHOTON.md): solo compila con el SDK instalado (Tools/Online/instalar_photon.s… |
| `PruebaDeCampanaEnRed.Modos.cs` | 221 | PruebaDeCampanaEnRed | Tercera parte: los modos sin soldado propio. RTS: el azul del anfitrion lo juega la IA y el invitado manda obreros, entr… |
| `TransporteLocal.cs` | 185 | SalasLocales, TransporteLocal, T | Red entre procesos de la misma maquina (TCP en 127.0.0.1, solo sockets de .NET). Sirve para probar dos procesos de verda… |
| `PruebaDeCampanaEnRed.Mandos.cs` | 177 | PruebaDeCampanaEnRed | Segunda parte de la prueba: el invitado 1 da una orden, compra (si el modo tiene tienda), sube a un vehiculo, lo maneja … |
| `CatalogoDeEscena.cs` | 162 | CatalogoDeEscena, Objeto | Los objetos que ya vienen en la escena, con un nombre que da igual en todas las maquinas (hash del camino con indices de… |
| `CoopDeCampana.Ordenes.cs` | 149 | CoopDeCampana, Orden | Ordenes de los invitados a la tropa y estado propio de cada modo. El invitado usa los mismos menus y teclas de siempre: … |
| `RedSimulada.cs` | 145 | RedSimulada, Sala, EnViaje | Red en memoria con latencia, variacion y perdida, en tiempo virtual (avanza con Avanzar(dt)) y con semilla: las pruebas … |
| `CampanaEnRed.cs` | 69 | CampanaEnRed | Misiones que se pueden jugar en cooperativo sobre la misma SesionEnRed que usan los modos de zombis. En Empezar: 1-7 cap… |
| `ITransporte.cs` | 67 | TipoDePaquete, Paquete, ITransporte | Lo unico que la sesion necesita de una red. Hoy lo implementa RedSimulada (en memoria); TransporteFusion, tras SP_FUSION… |
| `ModoEnRed.cs` | 34 | IModoEnRed, ModoEnRed | Lo que un modo de juego le agrega a la replica comun (CoopDeCampana), que ya lleva soldados, vehiculos, tiros, objetivo … |
| `Sesion.cs` | 31 | Sesion | La sesion en curso. Por defecto local: la campana no necesita abrir nada. |
| `SesionLocal.cs` | 28 | SesionLocal | Sin red: guarda el ultimo comando de cada jugador y esta maquina tiene la autoridad. |
| `ISesion.cs` | 22 | IdsDeJugador, ISesion | Capa entre la entrada local y la simulacion. SesionLocal (solo/bots) o SesionEnRed (anfitrion o cliente sobre un ITransp… |
| `ComandoDeJugador.cs` | 16 | ComandoDeJugador | Lo que un jugador QUIERE hacer en un instante (PLAN_FASE_ZOMBIS 5.2). La entrada local lo llena y la simulacion lo lee: … |

## Rts — 16 scripts, 4,132 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `RtsDirector.cs` | 577 | RtsAjustes, RtsDirector | Lo que se elige en el menu antes de cargar la escena. |
| `RtsControles.cs` | 491 | ModoDeClic, Comando, RtsControles | Camara, seleccion (clic, recuadro, grupos), ordenes y construccion del jugador. El raton y el teclado llaman a los mismo… |
| `RtsOrdenes.cs` | 446 | RtsDirector | Ordenes, obreros, produccion y torretas. |
| `RtsAuto.cs` | 423 | RtsAuto | Solo con "-rtsauto <carpeta>": IA contra IA en Play hasta que haya ganador, con prueba de los controles al final de la a… |
| `RtsHud.cs` | 420 | RtsHud | HUD del RTS: recursos, panel de seleccion, botones de comando, minimapa, barras de vida, niebla, arbol, pausa y final. |
| `RtsDirector.Red.cs` | 268 | RtsDirector, C, Golpe | RTS en red sobre la capa comun: el anfitrion simula; soldados y vehiculos se replican solos (CoopDeCampana) y aca va lo … |
| `ChecksCoherencia.Rts.cs` | 252 | ChecksCoherencia | La campana favorece al bando del jugador (dano enemigo x0,5 de fabrica, entre otras); en el RTS los dos pegan igual. |
| `RtsIA.cs` | 249 | PerfilDeIA, RtsIA | Lo que cambia entre dificultades. |
| `RtsAutoEntrada.cs` | 230 | RtsAuto | "-rtsentrada": teclado y raton virtuales del Input System. No llama a la API de RtsControles para actuar: manda eventos … |
| `RtsCatalogo.cs` | 189 | TipoDeUnidad, TipoDeEdificio, Mejora | Tipos especializados, en el orden de ClaseDeTropa (RtsCatalogo.De). |
| `RtsMundo.cs` | 187 | RtsMundo | Construye con codigo el escenario y los modelos del RTS (formas propias, nada importado). |
| `RtsMapas.cs` | 109 | Roca, Yacimiento, RtsMapa | Simetria por giro de 180 grados: lo que hay de un lado esta del otro. |
| `MenuRts.cs` | 105 | MenuRts | Entrada del RTS en el menu principal: boton propio (a la izquierda de la columna, debajo de TEMPORAL), mapa y dificultad… |
| `RtsEntidades.cs` | 99 | RtsEntidad, Orden, RtsUnidad | El rombo grande de los vehiculos tapa la vista desde arriba: aqui el bando lo marca el anillo. sub06: leer Transform.nam… |
| `BuilderRts.cs` | 45 | BuilderRts | Genera SC_RTS (el director con sus prefabs; el mapa se arma al jugar) y la agrega al build. XVFB=1 ... -executeMethod SP… |
| `RtsNiebla.cs` | 42 | RtsNiebla | Niebla de guerra de un bando: grilla de 2 m. 0 = sin explorar, 1 = explorado, 2 = a la vista. |

## Secuencias — 14 scripts, 4,258 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `Secuencia.cs` | 873 | FaseDeSecuencia, Control, Plano | Lo que se le pide al vehiculo y al arma en un cuadro (jugador o piloto automatico). Rumbo y elevacion son relativos al f… |
| `ChecksCoherencia.Secuencias.cs` | 696 | ChecksCoherencia, Corrida | En el helicoptero W/S es la altura, no el acelerador: ahi el jugador no puede apurar el recorrido. |
| `MisionArtillero.cs` | 508 | MisionArtillero | Artillero de puerta: el helicoptero escolta un convoy por el valle. Camionetas, cohetes (se pueden derribar), drones y p… |
| `MisionLancha.cs` | 470 | MisionLancha, Mina | Persecucion por el rio con el arma de proa: escoltas, nidos en la orilla, minas, y al final la barcaza que se lleva los … |
| `MisionMoto.cs` | 401 | MisionMoto, Obstaculo, Rampa | Moto por el bosque: esquivar troncos y piedras (o saltarlos), y bajar a los tiradores y motoqueros del camino. |
| `RecorridoSecuencia.cs` | 366 | RecorridoSecuencia | Solo con "-secuenciarecorrido <carpeta>": recorre menu -> carga -> mision -> pausa -> resultado como una persona, con un… |
| `PiezasDeSecuencia.cs` | 243 | Piezas, Sembrador | Modelos, terreno, efectos y sonidos de las misiones en vehiculo. Todo armado por codigo (original), sin assets propios. |
| `SecuenciaHud.cs` | 198 | SecuenciaHud | HUD propio de las misiones en vehiculo (uGUI por codigo). |
| `AutoSecuencia.cs` | 148 | AutoSecuencia | Solo con "-secuenciaauto <carpeta>": el piloto automatico juega la mision en Play, saca las capturas, anota el resultado… |
| `MenuDeSecuencias.cs` | 126 | MenuDeSecuencias | Boton "MISIONES EN VEHICULO" del menu principal y su ventana. Se agrega solo al cargar el menu (no toca MainMenuControll… |
| `ChecksCoherencia.SecuenciasRacha.cs` | 111 | ChecksCoherencia | Dos defectos que aparecieron juntos con la semilla 876495681 del artillero (el tutorial jugado sortea la semilla en cada… |
| `BuilderSecuencias.cs` | 52 | BuilderSecuencias | Las escenas de las misiones en vehiculo son un solo objeto: todo lo demas se arma al entrar. |
| `MisionDeCampana.cs` | 50 | MisionDeCampana | Entrada unica para la historia: lanza una mision en vehiculo sin pasar por su menu y avisa como termino. MisionDeCampana… |
| `Catalogo.cs` | 16 | Catalogo | Las tres misiones en vehiculo, en orden. Sus escenas no empiezan con "SC_" a proposito: el clima, la luz legible y los e… |

## Simulacion — 2 scripts, 136 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `SimulacionBatallaBootstrap.cs` | 121 | SimulacionBatallaBootstrap | SC_Simulacion: escena aparte (no SC_Gameplay) para probar rendimiento y estabilidad con muchos soldados en pantalla a la… |
| `SimulacionTotal.cs` | 15 | SimulacionTotal | Punto unico de simulacion de los sistemas de la fase total (plan 14.1): WorldSimulationDriver.Step lo llama una vez por … |

## Sonido — 7 scripts, 1,014 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `ChecksCoherencia.AudioTotal.cs` | 248 | ChecksCoherencia | Audio de los modos nuevos (TOT-AUD-*). |
| `SintesisTotal.cs` | 207 | SintesisTotal, Ruido | Todo el audio de SP.Sonido se sintetiza aca (original, determinista): nada descargado. |
| `AudioTotal.cs` | 186 | RepartoDeVoces, Voz, AudioTotal | Reparto de voces, aparte para poder probarlo sin dispositivo de audio. |
| `Enganches.cs` | 134 | SonidosDeMoba, SonidosDeRts, SonidosDeBandera | Un metodo por modulo: desde cada modo se llama una linea y la traduccion evento -> sonido queda aca. |
| `CatalogoTotal.cs` | 106 | SonidoTotal, FichaDeSonido, CatalogoTotal | Eventos de los modos nuevos que tienen sonido propio. Los nuevos van al final. |
| `PuenteDeSonido.cs` | 82 | PuenteDeSonido | Escucha a los modos sin meter lineas en sus archivos: mira su estado publico una vez por cuadro. No cambia nada de la pa… |
| `GrabadorDeAudio.cs` | 51 | GrabadorDeAudio | Graba la mezcla final (despues del limitador) cuadro a cuadro a 1x. Solo lo agrega GrabadorModos (Assets/ZzGrabador) |

## Tropa — 50 scripts, 12,821 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `Conducta_Ingenieros.cs` | 843 | Obraje, Conducta_Minador, Conducta_Desminador | Lo comun a los ingenieros: piso, objetos en el mundo y geometria plana. Nada asigna memoria por cuadro. |
| `Conducta_Mando.cs` | 727 | MandoUtil, Conducta_Teniente, Conducta_Sargento | Lo comun de la familia mando: ordenes a cerebros reales, buscar muros y rodearlos. |
| `Conducta_Especiales.cs` | 659 | AyudaEspeciales, Ancla, Conducta_EscuderoDePaves | Plantarse: la IA separa a 3,2 m a los del mismo bando y estos tipos trabajan pegados a un companiero. Mientras esta plan… |
| `JugarTipos.cs` | 621 | JugarTipos, Seguimiento | Juega los 50 tipos en Play y deja el registro que juzga UNI-TIPO-JUGADO (Docs/FASE_TOTAL/tipos_jugados.tsv): arena    ca… |
| `Conducta_Recon.cs` | 599 | Terreno_Recon, Conducta_Rastreador, Conducta_TiradorDeNido | Geometria que comparten los de reconocimiento: lineas libres y como rodear un muro (la malla del banco no los recorta). |
| `ChecksCoherencia.Tipos.cs` | 577 | ChecksCoherencia | UNI-TIPO-*: los 50 tipos especializados sobre el soldado original (Docs/FASE_TOTAL/sub/sub31.md). |
| `Conducta_Sanidad.cs` | 568 | SoldadoDeSanidad, MontajeDeSanidad, Conducta_Paramedico | Lo comun de sanidad y logistica: nadie lleva arma a la vista, cada uno camina a su propia velocidad y mira los muros. |
| `Conducta_Asalto.cs` | 564 | SoldadoDeAsalto, Conducta_FusileroDeSalto, Conducta_GranaderoDeMano | Lo comun a los de asalto: moverse a una velocidad dada y mirar si algo solido corta una linea. |
| `Conducta_Irregulares.cs` | 512 | SoldadoIrregular, Conducta_VecinoArmado, Conducta_Guerrillero | Lo comun de los irregulares: armas propias, paso a la velocidad que haga falta, quedarse clavado y buscar por Id. |
| `Conducta_Tripulaciones.cs` | 419 | Conducta_Tanquista, Conducta_PilotoDerribado, Conducta_ArtilleroDeAfuste | Lleva la cuenta del castigo de cada companero y le cuelga un tramo de oruga (-40% de dano) al mas golpeado. |
| `PiezasDeEquipo.cs` | 384 | PiezasDeEquipo | Lo que cada tipo lleva encima del soldado original, sin cambiarle el cuerpo. Medidas en fracciones del alto, desde el hu… |
| `ReservaDeSoldados.cs` | 364 | ReservaDeSoldados, SeConservaAttribute, FotoDeSoldado | Reserva de soldados: en los modos que la activan (Dominio, Bandera, RTS) el cuerpo retirado no se destruye, se guarda y … |
| `ChecksCoherencia.Unificacion.cs` | 354 | ChecksCoherencia | UNI-*: una sola base de soldado para todos los modos (Docs/UNIFICACION/AUDITORIA.md). |
| `ConductaDeTipo.cs` | 311 | ConductaDeAttribute, HechosTropa, ConductaDeTipo | Une la clase de conducta con la fila del catalogo. |
| `Conducta_Apoyo.cs` | 270 | Conducta_AmetralladorPesado, Conducta_Morterista, Conducta_Antitanque | La rafaga larga desordena la punteria de todo lo que tiene delante. |
| `ChecksCoherencia.CaidaEnPlay.cs` | 268 | ChecksCoherencia | UNI-CAIDA-PLAY-*: "caido 10 s y muerte definitiva", jugado en Play en cada modo. Se cargan los modos uno atras de otro c… |
| `ChecksCoherencia.CaidaComun.cs` | 261 | ChecksCoherencia | UNI-CAIDA-05 en adelante: la regla de caidos de los modos donde no se recluta (CaidasDeCampana) y que ninguno se salga d… |
| `Hechos_Mando.cs` | 244 | HechoSable, HechoMegafono, HechoEstandarte | — |
| `CatalogoDeTropa.Tipos.cs` | 225 | CatalogoDeTropa | Los 50 tipos especializados. Cada uno es una fila (numeros, armas, familia) mas su conducta en Tropa/Tipos/Conductas y s… |
| `ObrasDeTropa.cs` | 220 | Obra, ObrasDeTropa | Lo que la tropa deja en el mundo (bolsas de arena, humo, minas, torretas, botiquines, marcas...) y los efectos que pone … |
| `Hechos_Ingenieros.cs` | 216 | HechoSiembra, HechoEscoba, HechoMecha | — |
| `EquipoDeTropa.cs` | 216 | Hueso, Tinta, ConstructorDeEquipo | Huesos del soldado original de los que cuelga equipo. |
| `Arena.cs` | 200 | HechoDeAttribute, HechoDeArena, Arena | El hecho de arena de un tipo: un escenario chico y algo que solo la conducta de ese tipo logra en el. Se corre igual en … |
| `Hechos_Irregulares.cs` | 200 | HechoHorca, HechoPoncho, HechoBotin | Los suyos quedan atras y el enemigo adelante: uno comun lo enfrenta solo. |
| `Hechos_Especiales.cs` | 194 | HechoPaves, HechoSabueso, HechoFiltro | Libre: se mueve de costado y le pega al aliado. |
| `Hechos_Asalto.cs` | 173 | HechoBayoneta, HechoCascote, HechoAriete | — |
| `Conducta_Terreno.cs` | 159 | SoldadoDeTerreno, Conducta_Machetero | Lo comun de la familia terreno: nadie lleva el arma del juego a la vista y cada uno se mueve a su velocidad. |
| `Hechos_Recon.cs` | 154 | HechoRastro, HechoSigilo, HechoParalaje | Si sobrevive al primer tiro, se ensania con quien se lo hizo. |
| `ChecksCoherencia.Reserva.cs` | 153 | ChecksCoherencia | UNI-RESERVA-*: el soldado que vuelve de la reserva no se acuerda de nada del anterior. |
| `Hechos_Tripulaciones.cs` | 153 | HechoOruga, HechoBengala, HechoAfuste | Avance en su rumbo (+x). El juego puede correr de costado de golpe a un maniqui baleado: eso no es avanzar. |
| `PielDeSoldado.cs` | 152 | NodosDePose, PielDeSoldado, Miembro | Los nodos que mueve quien anima por codigo (CuerpoBipedo, Fogonero, Mortero). Cadera null = cuelga del torso. |
| `Hechos_Sanidad.cs` | 151 | HechoPlasma, HechoTrineo, HechoCartucho | Siguen bajo fuego: un rasguno cada tanto corta la regeneracion sola del juego. |
| `FabricaDeSoldados.cs` | 148 | PedidoDeSoldado, FabricaDeSoldados | Lo que un modo pide al reclutar. Solo cambian los datos; el alta es siempre la misma. |
| `ReservaDeVehiculos.cs` | 146 | ReservaDeVehiculos | Reserva de vehiculos, con el mismo criterio que la de soldados (y la activa el mismo modo): armados en la carga, los res… |
| `ChecksCoherencia.TiposObservables.cs` | 136 | ChecksCoherencia | Que hace distinto cada tipo en la MISMA situacion, visto desde afuera: distancias, dano, tiros, vida y balas de los suyo… |
| `CatalogoDeTropa.cs` | 134 | EspecialistasDelRival, ClaseDeTropa, FamiliaDeTropa | Los 50 tipos en manos del rival (Dominio y RTS). De fabrica no: la dificultad de esos modos esta calibrada con las clase… |
| `ChecksCoherencia.Cuerpo.cs` | 132 | ChecksCoherencia | UNI-CUERPO-*: todos los que son soldados se dibujan con los modelos originales. |
| `CaidasDeTropa.cs` | 128 | ReglasDeCaida, CaidasDeTropa, Caido | Caidos de una partida: 10 s auxiliables y despues muerte definitiva. La misma regla para los dos bandos y en todos los m… |
| `SoldadoDeTipo.cs` | 109 | SoldadoDeTipo | Pone sobre un soldado comun lo que lo hace de un tipo: conducta, arma y equipo colgado de sus huesos. El cuerpo y las an… |
| `ArmaDeTropa.cs` | 108 | EspecDeArma, ArmaDeTropa | Numeros del arma de un tipo (van en su ficha). velocidad = multiplicador de Projectile.VelocidadBase (260 m/s). |
| `BancoDeTipos.cs` | 100 | BancoDeTipos, Sesion | Arma en edicion una arena donde un tipo se mide por lo que hace. |
| `HuellaDeClases.cs` | 96 | HuellaDeClases, ChecksCoherencia | Los numeros de las diez clases de siempre: los de la ficha ya puestos en un soldado, los de cada modo y lo que hace su a… |
| `Hechos_Apoyo.cs` | 93 | HechoYunque, HechoParabola, HechoPuas | — |
| `HornoDeSoldados.cs` | 82 | PoseHorneada, HornoDeSoldados | El soldado original congelado en unas pocas poses, como malla comun y compartida: sirve donde hay muchos y chicos (tropa… |
| `RepartoDeTipos.cs` | 75 | RepartoDeTipos, IReusable | Que clase de conducta le toca a cada tipo, y la reserva de conductas: se reusan como los cuerpos, sin crear una por recl… |
| `Hechos_Terreno.cs` | 55 | HechoLiana | El aliado espera su hueco: primero se pone enfrente y despues cruza derecho. |
| `CaidasDeCampana.cs` | 49 | CaidasDeCampana | La regla de caidos de los modos donde no se recluta: La Libreta, los niveles 1 a 5, Operacion, Sal Negra y lo que se sum… |
| `PoseDeReferenciaHorno.cs` | 49 | PoseDeReferenciaHorno | Escribe Resources/Tropa/pose_de_referencia.txt desde el prefab parado (estado DePie de AC_Soldado): unity_cola.sh pose -… |
| `ChecksCoherencia.SinSaltos.cs` | 41 | ChecksCoherencia | Un soldado que arranca dentro de un dibujo enorme no sale despedido del mapa, y ningun dibujo deja su colisionador vivo … |
| `ConstruirCuerpoDeTropa.cs` | 29 | ConstruirCuerpoDeTropa | Saca del prefab de siempre el esqueleto con su Animator y lo guarda en Resources, para vestir cuerpos animados por codig… |

## Tutorial — 29 scripts, 7,099 lineas

> Modulo de ensenanza y su reproductor automatico.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `TutorialManager.cs` | 1995 | TutorialManager, Sub, Paso | Modulo de tutorial. Recorre 35 pasos en orden; cada paso tiene sub-pasos y cada sub-paso una BANDERA booleana (ver Tutor… |
| `AutoplayRegistro.cs` | 460 | LineaLog, MuestraAutoplay, CapturaAutoplay | Registro mecanico del reproductor automatico: todo lo que pasa en una corrida queda en disco, en formato pensado para qu… |
| `ChecksCoherencia.Tutoriales.cs` | 449 | ChecksCoherencia | TOT-TUT-*: primeros pasos de los modos nuevos. Cada modo se arma como en el juego (sin graficos) y un bot hace, con las … |
| `TutorialAutoPlayer.cs` | 424 | TutorialAutoPlayer | Reproductor automatico y cronometrado del tutorial (pedido: "quiero un script con timers para el tutorial que de manera … |
| `JugarTutoriales.cs` | 395 | JugarTutoriales | Juega cada modo en Play con su cartel, usando solo acciones que tiene la persona (ordenes, movimiento, disparo, compra, … |
| `TutorialUI.cs` | 370 | TutorialUI | Cuadro de dialogo del tutorial (columna derecha, debajo del minimapa): TUTORIAL · PASO 3 / 17 DISPARAR                  … |
| `TutorialAutoPlayer.Radial.cs` | 348 | TutorialAutoPlayer | Gestos de las ordenes radiales, la seleccion en FPS, el tanque y la torreta fija. La mira es real (se gira al soldado y … |
| `TutorialManager.Simple.cs` | 292 | TutorialManager | Ronda 19 (Docs/PLAN_R19_v2.md, punto 3, tareas A2-A4): tutorial SIMPLE v2. Ocho pasos de UN gesto cada uno: camara · was… |
| `KeyCapView.cs` | 250 | TutorialTextures, Estado, KeyCapView | Texturas de teclas dibujadas por codigo (no hay assets: el tutorial se arma solo). Cada tecla es un RawImage con una de … |
| `CartelDeModo.cs` | 243 | Esquina, CartelDeModo, Enganche | El cartel de los primeros pasos: una tarjeta chica contra un borde (nunca el centro), con la tecla (KeyCapView) y como s… |
| `VictoriaTutorial.cs` | 236 | VictoriaTutorial, Cubito, Confeti | Efecto de victoria y cierre del tutorial (paso 17): REPETIR TUTORIAL y VOLVER AL MENU |
| `TutorialAutoPlayer.Entrada.cs` | 206 | TutorialAutoPlayer | Gestos con teclado y mouse virtuales (ver EntradaVirtual): el juego los lee como si los hiciera una persona. |
| `TutorialBeacon.cs` | 183 | TutorialBeacon | Baliza del mundo para "mira aca": un anillo en el piso que pulsa y una etiqueta que siempre mira a la camara. Puede segu… |
| `ModoSecuencias.cs` | 154 | PasosDeSecuencia, ModoMoto, ModoLancha | Lo comun de las tres misiones en vehiculo (Secuencia): arma que recalienta, avisos en rojo antes del disparo y puntos de… |
| `EntradaVirtual.cs` | 133 | EntradaVirtual | Teclado y mouse VIRTUALES para el reproductor automatico del tutorial (item 95): el reproductor no llama a las APIs del … |
| `MarcaDeObjetivosEnMinimapa.cs` | 125 | MarcaDeObjetivosEnMinimapa, Marca | Pedido: "en el minimapa se vean los objetivos bien marcados". Cada baliza activa (TutorialBeacon) se dibuja en el minima… |
| `CapturarTutoriales.cs` | 124 | CapturarTutoriales | Entra en cada modo como lo haria la persona y guarda una foto de 960x540 con el cartel. Corre en Play desde el Editor: X… |
| `ModoAmbiente.cs` | 85 | PasosDeAmbiente, ModoVias, ModoTemporal | Lo comun de los niveles con clima (NivelAmbiente): moverse y tirar. |
| `ModoMoba.cs` | 85 | ModoMoba | CRUCE DE VIAS (MOBA). Reglas: SimMoba y SimMoba.Cruce (tren con horario, convoy en el cruce, relevo entre heroes del equ… |
| `TutorialFlags.cs` | 85 | TutorialFlags | Todos los booleanos del tutorial, a la vista en el Inspector (componente TutorialManager > Banderas). El cuadro de dialo… |
| `PrimerosPasos.cs` | 84 | Paso, PrimerosPasos, GuardadoDeModos | Un paso: que hacer y como se sabe que se hizo. Preparar() se llama al entrar al paso (toma la linea de base) y devuelve … |
| `ChecksCoherencia.TutorialesJugados.cs` | 72 | ChecksCoherencia | TOT-TUT-02 enciende las condiciones con el estado puesto a mano. Esta exige que un jugador automatico las haya CUMPLIDO … |
| `TutorialLog.cs` | 57 | TutorialLog | Log claro del tutorial: una linea por INICIO de paso, por SUB-PASO cumplido, por PISTA mostrada y por PASO completado. S… |
| `ModoBandera.cs` | 54 | ModoBandera | CAPTURA LA BANDERA. Reglas: PartidaDeBandera (se anota al llegar a la base propia con la ajena y con la propia en casa).… |
| `ModoBestiario.cs` | 43 | ModoBestiario | BESTIARIO: la pantalla (familia, tipo, como ganarle) y la supervivencia con sus criaturas. Sigue de una escena a la otra… |
| `ModoPoligono.cs` | 42 | ModoPoligono | POLIGONO del bestiario (BestiarioPoligono): un solo tipo, siempre vuelve, la escuadra no muere y no corren las olas. |
| `CatalogoDelTutorial.cs` | 40 | CatalogoDelTutorial | Los objetos del tutorial que viven bakeados en SC_Tutorial, con referencias serializadas. Antes el tutorial y su corrida… |
| `ModoRts.cs` | 40 | ModoRts | RTS. Reglas: RtsCatalogo (obreros juntan chatarra y combustible, el cuartel entrena, el arsenal mejora) y RtsDirector.Re… |
| `AjustesDeModos.cs` | 25 | PanelAjustesExtra | "TUTORIALES DE MODOS" en Configuraciones: borra lo visto y vuelven a salir. |

## UI — 82 scripts, 15,884 lineas

> HUD y pantallas: mira, roster, minimapa, radial, menus, ajustes.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `MenuDeOrdenes.cs` | 1007 | ContextoRadial, MenuDeOrdenes | Contexto del radial: que categorias y opciones tienen sentido AHORA segun lo que se apunta. Las contextuales (curar al h… |
| `AimUI.cs` | 776 | AimUI | Retículo + prompt contextual: "F: Poseer a X" o "T: Ir aquí". También resalta el retículo cuando el disparo del jugador … |
| `MinimapFollow.cs` | 542 | MinimapFollow | Cámara cenital del minimapa: sigue al objetivo actual (soldado o vehículo poseído) desde arriba, mirando siempre hacia a… |
| `RecorridoDeModos.cs` | 523 | RecorridoDeModos | Recorre de verdad (Play Mode) cada tarjeta de MODOS: la elige con "Enter", entra al modo, abre la pausa con ESC y vuelve… |
| `WeaponStatusView.cs` | 446 | WeaponStatusView | HUD fijo (no depende de apuntar a nada) con qué arma tenés, cuánta munición te queda y una barra de recarga/enfriamiento… |
| `RadialIconFactory.cs` | 430 | RadialIconFactory | Pedido explicito: "para el radial, para todas las opciones, quiero texto chico e iconos grandes, descriptivos y claros".… |
| `RosterRowView.cs` | 425 | RosterRowView | Una fila del roster = un prefab por soldado. Pedido explicito: "un prefab para cada caso... con puntero al soldado... si… |
| `EstiloDeAjustes.cs` | 396 | EstiloDeAjustes, SliderDeAjuste, InterruptorDeAjuste | Aspecto y respuesta de la pantalla de Configuraciones. Pedido explicito: "la UI de scrolls corrigela, que sea mejor; tod… |
| `LayoutDeAjustes.cs` | 382 | LayoutDeAjustes, Resultado, Fila | Acomoda toda la pantalla de Configuraciones en una sola tarjeta de dos columnas, en tiempo de ejecucion (las posiciones … |
| `TurretAimView.cs` | 375 | TurretAimView, TipoDeImpacto, Impacto | HUD propio del artillero. Como artillero se usaba la misma mirilla de infanteria, que no comunica lo unico que importa e… |
| `AyudasContextuales.cs` | 370 | AyudasContextuales, Def | Ayudas contextuales (2026-12-14): imagenes animadas simples que muestran QUE HACER en el momento justo. El unico texto e… |
| `MirillaView.cs` | 353 | MirillaView | La mirilla que se ve al mantener el clic derecho (apuntar con zoom). Antes el "zoom" agrandaba x4 el anillo de la mira (… |
| `VehicleStatusView.cs` | 339 | VehicleStatusView | HUD que reemplaza al de arma en cuanto se sube al vehículo: velocímetro, barra de vida del vehículo y quién está de arti… |
| `HudDeTanqueSimple.cs` | 296 | HudDeTanqueSimple, Marca | Bug #374 (2026-11-08): "la barra de vida que aparezca en el centro abajo y oculta lo de los aliados temporalmente mientr… |
| `ControlsTable.cs` | 294 | ControlContext, ControlEntry, ControlsTable | Los seis contextos de entrada reales. Son flags porque un mismo atajo puede leerse en varios (por ejemplo [TAB], que se … |
| `PantallaDeModos.cs` | 283 | PantallaDeModos, BordeDeElegido | Boton MODOS del menu principal y la pantalla unica de seleccion: una tarjeta por modo, mouse, teclado, mando y VOLVER. |
| `SelectedSoldierUI.cs` | 270 | SelectedSoldierUI, Row | Roster de la escuadra: resalta al soldado poseído y a los seleccionados en vista RTS. Solo escucha el bus, nunca decide … |
| `MarcaDeImpacto.cs` | 265 | MarcaDeImpacto | Bug #059: "quiero que cuando impacte el proyectil, alrededor tenga rayitas, como indicando que el impacto llego al enemi… |
| `MiraDeTorreta.cs` | 258 | MiraDeTorreta | La mira del ARTILLERO del tanque / metralleta (pedido: "se vea la mira, la torreta no se ve bien donde apunta; el radial… |
| `PanelAjustesExtra.cs` | 258 | PanelAjustesExtra, SelectorSfx | Arma y viste la pantalla de Configuraciones. Los sliders y toggles ya estan en la escena (PauseController les conecta el… |
| `AlertQueue.cs` | 257 | AlertPriority, PendingAlert, AlertQueue | Prioridad de un aviso. El orden de los valores ES la regla de desempate, asi que no se reordena ni se le meten valores n… |
| `AvisoUnico.cs` | 251 | AvisoUnico, Aviso, Fijado | EL UNICO lugar de la pantalla donde aparecen los textos sorpresivos (abajo al centro). Antes cada vista ponia su cartel … |
| `PanelDeMando.cs` | 246 | PanelDeMando, Paso | WP10 (#101): el panel de INSTRUCCIONES del mando tactico (arriba a la derecha, bajo el minimapa). Una lista corta de pas… |
| `TablaDeControles.cs` | 246 | TablaDeControles | Tabla de CONTROLES de la pausa (bug #100): reemplaza el bloque de texto unico de ~110 lineas (que se cortaba y se pisaba… |
| `CartelVolverView.cs` | 232 | IObjetivoParaVolver, CartelVolverView, FuenteMision | Ronda 13 T10: lo que necesita el cartel «DEBES VOLVER A LA GUERRA» de cualquier director (Mision = nivel 1, Operacion = … |
| `DamageVignetteView.cs` | 224 | DamageVignetteView | Viñeta negra granulada que se degrada hacia el centro (oscura en los bordes, transparente en el medio) y destella cada v… |
| `ChecksCoherencia.Modos.cs` | 221 | ChecksCoherencia | Pantalla de MODOS. El recorrido real en Play (entrar y volver de cada modo) es RecorridoDeModos. |
| `LowHealthPulseView.cs` | 206 | LowHealthPulseView | Pulso rojo en los bordes de la pantalla + latido sonoro cuando al soldado poseido le queda poca vida. Hasta ahora la uni… |
| `ScreenFlashView.cs` | 202 | ScreenFlashView | Destello a pantalla completa, reutilizable para dos cosas distintas que necesitaban lo mismo (items 181 y 184 del backlo… |
| `FondoOpaco.cs` | 188 | FondoOpaco | Del plan del usuario, tres renglones que piden lo mismo: "El cartel de F poseer a soldados fondo opaco para saber q es i… |
| `OffscreenAllyMarkerView.cs` | 188 | OffscreenAllyMarkerView | Item 63: marcas en el borde apuntando a los aliados que quedaron fuera de encuadre. En primera persona el jugador perdia… |
| `VehicleKeysPanel.cs` | 185 | VehicleKeysPanel | Panel de TECLAS dentro del vehiculo (pedido: "cuando estes en el tanque aparezcan las teclas para decir que salgan todos… |
| `KeyRebindView.cs` | 183 | KeyRebindView | La mitad visible del item 208. KeyBindings guarda y resuelve los mapeos, pero sin esto el jugador no tiene forma de camb… |
| `DamageDirectionView.cs` | 175 | DamageDirectionView | Marca en el borde de pantalla que apunta hacia de donde vino el ultimo golpe. Antes, recibir un disparo desde fuera de c… |
| `AjustesDeContenido.cs` | 174 | PanelAjustesExtra, VistaDeContenido | Configuraciones > CONTENIDO: lo que se puede prender o apagar del juego, en un solo lugar. Cada boton lee y escribe el a… |
| `Diagramador.cs` | 171 | Diagramador | Del plan del usuario, dos renglones distintos que resultaron ser el mismo defecto: "EN la pantalla de ganar y perder. Lo… |
| `CapasDeHud.cs` | 152 | CapasDeHud | MODO TANQUE: dentro del tanque solo se ven los 3 soldados con su vida (Roster), la vida del tanque y la municion del can… |
| `PanelAjustesExtra.PM2.cs` | 142 | PanelAjustesExtra | PM2 (consigna): Configuraciones con a) IDIOMA Es/En (aplica al instante: Loc.Poner reescribe todos los Text vivos), b) T… |
| `ButtonSfx.cs` | 138 | ButtonSfx | Pedido explicito: "todos los botones deben tener un sonido al apuntar al boton y otro sonido al hacerle click". Un solo … |
| `AjustesDeJuego.cs` | 134 | AjustesDeJuego | Opciones que no tenian donde vivir: pantalla completa, resolucion, calidad, paleta para daltonismo y HUD minimo. Se guar… |
| `CartelDeRacha.cs` | 133 | CartelDeRacha | Bug #079: carteles de bajas seguidas tipo LoL (DOBLE / TRIPLE / CUADRUPLE / PENTA KILL) y el aviso fijo de la FURIA. Pan… |
| `TeclasEnPantalla.cs` | 128 | TeclasEnPantalla, Reg | PM2 (actualizacion dinamica de inputs): todo texto del juego nombra las teclas con su letra POR DEFECTO entre corchetes … |
| `AjustesDeJuego.Graficos.cs` | 127 | AjustesDeJuego, NivelDeIluminacion | Requisito de la entrega: el menu de opciones debe permitir cambiar EN PARTIDA resolucion, calidad grafica, iluminacion y… |
| `FlechaDeObjetivo.cs` | 126 | FlechaDeObjetivo | Bug #048: "quiero una flechita igual que las de los aliados pero para el helicoptero, que me diga donde esta y me vaya d… |
| `PerfHudView.cs` | 123 | PerfHudView | Item 235: panel de diagnostico en vivo. El backlog lo ponia ULTIMO, con dependencias en 229 y 234. La dependencia esta a… |
| `CirculoDeProgreso.cs` | 117 | CirculoDeProgreso | Anillo de progreso 0-1 reutilizable: un circulo de fondo (siempre entero) mas un circulo de relleno encima (Image.type=F… |
| `KillFeedView.cs` | 117 | KillFeedView | "SOLDADO ABATIDO": texto grande, rojo/naranja, que explota (overshoot de escala + sacudida) y se desvanece en 2 segundos… |
| `GroupCardsView.cs` | 116 | GroupCardsView | Item 215: tarjetas de grupo de control. Los grupos (Ctrl+1..9) existian pero eran INVISIBLES: el jugador tenia que acord… |
| `TextoSoloMision.cs` | 116 | TextoSoloMision | Pedido de pulido de UI: "eliminar textos: todos los textos exceptuando el de mision, y el de mision con las minimas pala… |
| `BriefingDeNivel.cs` | 114 | BriefingDeNivel | Fase Coherencia P3.11 (7.F-3): briefing de a lo sumo 3 lineas al empezar cada nivel, que hila la campana. Espera a que t… |
| `OffscreenKillMarkerView.cs` | 108 | OffscreenKillMarkerView | Las bajas fuera de encuadre solo llegaban por el feed de texto, que se pierde entre el resto de la informacion. Una flec… |
| `IndicadorDeExposicion.cs` | 106 | IndicadorDeExposicion | Icono chico abajo al centro (antes un cartel de texto): dice si el soldado que manejas esta a la LUZ (los enemigos te ve… |
| `UiKit.cs` | 104 | UiKit | Piezas comunes de la UI (colores, placas redondeadas, escalado y foco) para que todas las pantallas se vean igual. |
| `MilitaryButtonSkin.cs` | 103 | MilitaryButtonSkin | Pedido explicito: "imagen low-poly futurista belico" para el fondo de los botones, y "mejorar el arte de la UI" en gener… |
| `EngranajeDeRevivir.cs` | 101 | EngranajeDeRevivir | Ronda 13 (T5, decision D7): el UNICO feedback visual del revivir del jugador (y del medico). Un engranaje de 64 px centr… |
| `PanelDeDano.cs` | 100 | PanelDeDano | Logica de la seccion "DAÑO" de Configuraciones (pedido 2026-11-13; Ronda 13 T3: ya NO es una tarjeta suelta pegada al co… |
| `ModoDiosView.cs` | 97 | ModoDiosView | Cartel fijo "MODO DIOS [F4]" mientras nadie de tu bando recibe dano: se ve siempre para que nadie juegue una partida ent… |
| `RosterView.cs` | 96 | RosterView | Arma el roster instanciando UN prefab de fila (RosterRowView) por soldado del equipo del jugador -- pedido explicito: "u… |
| `PhaseBannerView.cs` | 94 | PhaseBannerView | Cartel grande centrado al completar una fase ("Felicidades, terminaste la Fase 1..."), con una animación de tamaño (lerp… |
| `HeadshotPopup.cs` | 91 | HeadshotPopup | Bug #044: el "HEADSHOT" salia como etiqueta en el mundo, pegada a la cabeza del enemigo: a 30 m eran 4 pixeles rojos al … |
| `ModeToastView.cs` | 91 | ModeToastView | Aviso breve del modo al que se acaba de pasar ("VISTA RTS" / "VISTA FPS"). Antes, el cambio de modo era un corte de proy… |
| `DeadNoticeView.cs` | 90 | DeadNoticeView | Cartel "Está muerto" que aparece al intentar poseer a un aliado caído (F1/F2/F3 o apuntando), y se desvanece solo en 3 s… |
| `PlayerHealthView.cs` | 90 | PlayerHealthView | Vida del soldado que estás manejando ahora mismo. Antes no existía: la única forma de saber cuánta vida te quedaba era b… |
| `PanelDeReasignacion.cs` | 89 | PanelDeReasignacion | PM2: acomoda la pantalla de REASIGNAR CONTROLES. El panel que arma el Editor pone 27 filas en dos columnas (la tercera q… |
| `RespawnPromptView.cs` | 87 | RespawnPromptView | Pedido explicito: "cuando muera quiero que aparezca que diga apreta barra espaciadora para reaparecer y ese cuadro vibre… |
| `ImpactoEnVehiculoView.cs` | 84 | ImpactoEnVehiculoView | Bug #398 ("me falta feedback sonoro y visual de cuando me impactan los proyectiles enemigos"): el daño al soldado tiene … |
| `EstadoIconFactory.cs` | 83 | EstadoDeFila, EstadoIconFactory | Iconos de estado del soldado para el roster (arriba de cada tarjeta): calmado / atacando / interactuando. Formas blancas… |
| `AliadosSinEstorbo.cs` | 80 | AliadosSinEstorbo | Con la camara sobre el hombro, un aliado (vivo o caido) que se para pegado a la camara llenaba media pantalla con un blo… |
| `HudPulido.cs` | 72 | HudPulido | Ajustes de HUD que valen para TODAS las escenas de juego (gameplay, tutorial, pruebas) sin tocar cada constructor de esc… |
| `CatalogoDeModos.cs` | 72 | Modo, CatalogoDeModos | Lista unica de modos de la pantalla de seleccion: que boton o metodo abre cada uno y si ya se probo o se completo. |
| `SpriteBlanco.cs` | 70 | SpriteBlanco | BUG REAL, y afectaba a TODAS las barras del juego a la vez. Una Image de uGUI con type = Filled solo respeta fillAmount … |
| `TextoMinimo.cs` | 69 | TextoMinimo | Pedido: "el texto de mision con las minimas palabras posibles". Los directores de nivel arman frases largas ("Avanza ent… |
| `MissionStatusView.cs` | 66 | MissionStatusView | Cuántos enemigos quedan y cuántos de los tuyos siguen vivos. Antes no había forma de saberlo: se peleaba a ciegas, sin s… |
| `SelectionCountView.cs` | 63 | SelectionCountView | Cuantos hay seleccionados, en un numero grande y propio -- antes solo aparecia al final del texto de ayuda de RTS, mezcl… |
| `TextoSinBasura.cs` | 61 | TextoSinBasura | HUDs que se refrescan cada cuadro sin pedir memoria: se arma en un StringBuilder que se reusa, con los numeros escritos … |
| `SpriteDeTriangulo.cs` | 57 | SpriteTriangulo | Ronda 12: las flechas del HUD (aliados fuera de encuadre, bajas) eran rectangulos lisos de 16x22. Deben ser triangulos. … |
| `EstiloDeModo.cs` | 50 | EstiloDeModo | Aspecto comun de las pantallas de fin y de pausa de los modos: cada modulo arma la suya y la pasa por aca. |
| `FondoOpacoLink.cs` | 44 | FondoOpacoLink | BUG REAL ("la UI que solapa feo" -- cajas negras vacias que se quedaban pegadas en pantalla): FondoOpaco.Poner cuelga el… |
| `InstructionBannerView.cs` | 43 | InstructionBannerView | Texto persistente abajo-centro: qué tecla apretar ahora, o que no hay nada que hacer. Lo actualiza quien conduce el fluj… |
| `RecogedorDeBotones.cs` | 41 | RecogedorDeBotones | Guarda la referencia a cada boton de modo (sin buscar por nombre) y lo recoge. Algunos modulos agregan el suyo despues d… |
| `HudGuardado.cs` | 31 | HudGuardado | Apaga lo que haya en pantalla mientras corre una cinematica y despues lo devuelve tal cual. El reporte de bug, la pausa … |
| `BotonRecogido.cs` | 31 | BotonRecogido | Esconde un boton suelto del menu principal sin desactivarlo: los modulos y los pilotos automaticos lo siguen encontrando… |

## Vehicles — 11 scripts, 3,228 lineas

> Tanque, asientos, torretas y ametralladoras fijas.

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `Vehicle.cs` | 1125 | Vehicle | Vehículo con 4 asientos: conductor, artillero y dos pasajeros. Los soldados que suben quedan ocultos (su cuerpo se desac… |
| `TurretWeapon.cs` | 618 | TurretWeapon, AmmoType | Arma montada en el vehículo: gira sola (no con el chasis) y dispara proyectiles del mismo pool que las armas de mano. |
| `VehicleBrain.cs` | 338 | VehicleBrain | Conduce el vehículo solo cuando nadie lo está manejando a mano. Recibe una orden de ir a un punto (clic derecho) y gira … |
| `TurretAI.cs` | 331 | TurretAI | Apuntado automático de la torreta cuando no hay un artillero humano adentro: busca al enemigo vivo más cercano en rango,… |
| `TorretaFija.cs` | 264 | TorretaFija | AMETRALLADORA FIJA: los emplazamientos del mapa (P_Env_Emplazamiento_MG, en las torres y los bunkers) dejan de ser decor… |
| `VehicleMotor.cs` | 203 | VehicleMotor | Motor del vehículo: acelera y frena de forma progresiva (no es instantáneo como el motor de un soldado), y gira más rápi… |
| `Atropello.cs` | 160 | Atropello | Atropellar con el vehiculo en movimiento. KnockNearbyProps ya hacia este barrido para los objetos livianos (bidones, caj… |
| `VehicleAudioFeedback.cs` | 108 | VehicleAudioFeedback | El vehiculo era completamente mudo: ninguna realimentacion sonora de que estabas conduciendo ni de a que velocidad ibas.… |
| `DetachedTurretFlight.cs` | 53 | DetachedTurretFlight | El cañon desprendido en la explosion final: sale hacia arriba con algo de giro y cae. Gravedad a mano, no Rigidbody -- e… |
| `HitboxDeImpacto.cs` | 23 | HitboxDeImpacto | Marca un collider que existe SOLO para que le puedan pegar -- no es un obstaculo real. NavService.BlocksMovement lo excl… |
| `VehicleSeatRole.cs` | 5 | VehicleSeatRole | — |

## Vfx — 16 scripts, 3,241 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `ChecksCoherencia.Vfx.cs` | 548 | ChecksCoherencia | COH-VFX: presupuesto, limpieza, datos invalidos y que nada ciegue (sin modo Play). |
| `VfxNucleo.cs` | 422 | Capa, Forma, VfxNucleo | Un solo objeto por escena con TODO lo que dibuja SP.Vfx: un ParticleSystem por capa (agrupado: un draw por capa), figura… |
| `VfxRecetas.cs` | 414 | VfxRecetas | La composicion de cada efecto sobre las capas del nucleo. Sin estado propio: todo dato entra por parametro. |
| `Vfx.cs` | 264 | Vfx | API unica de efectos visuales para cualquier modo (MOBA, RTS, zombis, clima, vehiculos, enemigos): Vfx.Impacto(Superfici… |
| `MedirVfxPares.cs` | 236 | MedirVfxPares, Fin | Cuanto suma SP.Vfx a un cuadro, con ruido menor que 0,5 ms: UNA sola partida (escenarios y bots de MedirEscenas) en la q… |
| `VfxModos.cs` | 217 | VfxModos, Firma | Puente entre los modos y la API: cada modulo llama UNA vez por evento y la traduccion a efectos vive aca. Solo lee: no t… |
| `VfxGaleria.cs` | 210 | VfxGaleria | Arma la escena galeria y le saca fotos. XVFB=1 ... -executeMethod SP.EditorTools.VfxGaleria.ArmarYCapturar -salida <carp… |
| `VfxUi.cs` | 195 | VfxUi | Capa de interfaz: marca de golpe, flecha de dano, borde de pantalla y cartel. El centro queda libre: el borde solo oscur… |
| `VfxSeguidos.cs` | 154 | VfxSeguidos, Clase, Seguido | Lo que dura: estados sobre unidades, estelas detras de algo que se mueve y ambientes. Un dato por cosa; comparten las ca… |
| `VfxHistoria.cs` | 133 | VfxHistoria | Capa sobre las escenas de historia: transicion de capitulo, barrido entre tomas y clima segun el fondo. Solo MIRA Escena… |
| `VfxAuto.cs` | 108 | VfxAuto | Engancha lo que el juego ya avisa (balas, granadas, vehiculos) para que se note contra que se pega. Sin tocar esos siste… |
| `VfxMallas.cs` | 105 | VfxMallas | Mallas de radio 1 compartidas. Van con un material sin luz: no hay normales que se puedan anular. |
| `VfxVigia.cs` | 99 | VfxVigia | Efectos que salen de MIRAR listas publicas de otros modulos, sin tocar sus archivos: peligros de ambiente (lavado de rot… |
| `VfxGaleriaDemo.cs` | 72 | VfxGaleriaDemo, Puesto | Escena galeria: una fila de puestos, cada uno repite un efecto con su nombre. Las capturas usan los mismos puestos. |
| `VfxTexturas.cs` | 47 | VfxTexturas | Siluetas de particula dibujadas por codigo (originales, blancas con alfa; el color lo pone la particula). |
| `VfxTipos.cs` | 17 | SuperficieVfx, ExplosionVfx, EstadoVfx | Contra que pega algo: elige color, esquirlas y polvo. |

## Vida — 163 scripts, 33,084 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CuerpoCivil.cs` | 431 | Hueso, CuerpoCivil, Trozo | Esqueleto bipedo del civil (piernas: PataDeDosHuesos; brazos: IK 3D propia) + mallas fusionadas por hueso + clips. Orige… |
| `Ataques_Invocacion.cs` | 424 | FamiliaInvocacion, AtaqueDeInvocacion, EnjambreSuelto | Lo comun de lo que se invoca: piezas con los materiales de la plaga y muñequitos armados sobre un ObjetoPlaga. |
| `Ataques_Emboscada.cs` | 417 | FamiliaEmboscada, Excavacion, Surtidor | 51: se hunde, corre bajo tierra, marca donde estas y revienta desde abajo. El que sigue moviendose ya no esta ahi. |
| `Ataques_Sabotaje.cs` | 413 | SupervivienteZombi, FamiliaSabotaje, TironLadron | [vida-zombis] lo que el Ladron le saca y le devuelve al superviviente. |
| `BancoCiviles.cs` | 401 | BancoCiviles, Carril | Banco de prueba en Play (SC_Vida_Civiles_Banco se arma por codigo): 8 carriles; cada tipo hace aparece → quieto → camina… |
| `Familia_Aracnidos.cs` | 360 | FamiliaAracnidos, Medidas | Aracnidos. El esqueleto pone prosoma, cabeza con queliceros, abdomen, patas y pinzas; aqui van palpos, colas, abanicos y… |
| `Familia_Agarre.cs` | 356 | VistaAgarre, PoseViva | Agarre y control: carnes amoratadas. Cada tipo lleva en grande con que sujeta. |
| `Ataques_Agarre.cs` | 355 | FamiliaAgarre, Molinete, AbrazoConstrictor | 31: clava las patas y hace girar el cuello como el aspa de un molino. Cerca del eje no llega: hay que meterse. |
| `Familia_Cefalopodos.cs` | 352 | FamiliaCefalopodos | Cefalopodos sobre el esqueleto Radial. Huesos propios: tentI/tentD (calamar), aleta0_x/aleta1_x (sepia), sifon (nautilo)… |
| `Familia_Sabotaje.cs` | 345 | VistaSabotaje | Sabotaje: piel palida y trapos violeta. Cada uno carga a la vista lo que te arruina: tu municion, tu arma, el metal, el … |
| `EvaluadorAnimales.cs` | 339 | EvaluadorAnimales, Medida | Mide en edicion todo lo que distingue y califica a cada animal. -executeMethod SP.EditorTools.EvaluadorAnimales.Informe … |
| `Familia_Invocacion.cs` | 334 | VistaInvocacion | Invocacion: cada uno carga a la vista, en grande, de donde sale lo que manda: avispero, huevera, cruceta, cuchara y esta… |
| `Familia_Serpientes.cs` | 332 | FamiliaSerpientes | Serpientes (esqueleto Cadena): cada especie tiene piezas propias (capucha, cuernos, cabeza en hoja, hocico en punta...),… |
| `Familia_Emboscada.cs` | 330 | VistaEmboscada | Emboscada: tierra, sarro, trampas, espinas y sombra. Colores compartidos con las otras familias (tope de materiales). |
| `Familia_Voladores.cs` | 326 | FamiliaVoladores, Medidas | Insectos voladores. El esqueleto pone torax, cabeza, patas, antenas y el hueso de cada ala; aqui van el abdomen propio d… |
| `Familia_Campo.cs` | 322 | Familia_Campo | Campo y granja. Casi todos los puestos van girados hacia la izquierda del civil para que la camara (35 grados) vea el of… |
| `Familia_Tiburones.cs` | 321 | FamiliaTiburones, M | Tiburones (esqueleto Pez, marcha "nado": la cola bate de costado). Color 0 lomo, 1 panza / dientes / lunares, 2 ojos y a… |
| `BancoAnimales.cs` | 319 | BancoAnimales, Carril | Banco de prueba en Play (VIDA-ANI-PLAY): cada tipo recorre en su carril el guion quieto -> caminar 5 m -> correr -> disp… |
| `Familia_Gusanos.cs` | 317 | FamiliaGusanos | Miriapodos, gusanos y moluscos (esqueleto Cadena): cada especie tiene sus piezas (concha, quetas, ventosas, filamentos..… |
| `Familia_Transporte.cs` | 317 | Familia_Transporte | Transporte y taller. |
| `ChecksCoherencia.VidaZombis.cs` | 315 | ChecksCoherencia | VIDA-ZOM-*: calidad en edicion de la plaga (PLAN_FASE_VIDA §4 y §5). Lo que no se ve en Play no cuenta: esto solo filtra… |
| `Familia_Cetaceos.cs` | 312 | FamiliaCetaceos, M | Cetaceos (esqueleto Pez, marcha "ondula": la cola es horizontal y bate de arriba a abajo). Color 0 lomo, 1 panza / garga… |
| `CivilVida.cs` | 309 | RefugiosCiviles, RegistroCivil, CivilVida | Puntos donde refugiarse o esconderse, marcados por el nivel (o el banco). |
| `Cuadrupedo.cs` | 303 | Cuadrupedo, AdornoExtensiones | Proporciones (/alto): pata delantera, pata trasera, lomo, cuello, cabeza, cola, ancho, separacion (0 erguido .. 1 reptan… |
| `AnimalVida.cs` | 302 | AnimalVida | CONTROLADOR: conducta segun la firma de la ficha. Estados: quieto, actividad, caminando, huyendo, congelado, embistiendo… |
| `Familia_Ancianos.cs` | 302 | Familia_Ancianos | Gente grande: bastón, tejido, ajedrez, palomas, andador, radio, macetas y mate. |
| `Familia_Humo.cs` | 302 | VistaHumo | Fumigeno: tres chimeneas que le salen de la espalda. |
| `Familia_Sentidos.cs` | 300 | VistaSentidos | Sentidos: cada tipo lleva enorme el organo con el que te quita un sentido. Todos los colores ya existen en el catalogo. |
| `CuerpoAnimal.cs` | 294 | Nombres, Postura, EsqueletoAnimal | Parametros de una pose. El esqueleto los llena segun el clip, la familia los modifica (Gesto) y el esqueleto los aplica.… |
| `Familia_Calle.cs` | 292 | Familia_Calle | Oficios de calle. |
| `Familia_Escuela.cs` | 289 | Familia_Escuela | Escuela y culto. |
| `Familia_Ninos.cs` | 289 | Familia_Ninos | Ninos y adolescentes: cada uno con su juego. |
| `Familia_Obreros.cs` | 286 | Familia_Obreros | Obreros de construccion. |
| `Familia_Veneno.cs` | 284 | VistaVeneno | Veneno e infeccion: carnes violaceas y amoratadas. Cada tipo lleva a la vista, en grande, con que envenena. |
| `AnalisisCivil.cs` | 283 | AnalisisCivil, Huella | Medidas en edicion de cada civil: silueta, movimiento, triangulos, animacion. Los umbrales son los del plan (§3 y §4). |
| `Familia_Deporte.cs` | 283 | Familia_Deporte | Deporte y ocio de adultos. |
| `Familia_Escarabajos.cs` | 281 | FamiliaEscarabajos, Medidas | Escarabajos. El esqueleto pone torax, cabeza, abdomen, seis patas, antenas y alas; aqui van elitros moviles, cuernos, te… |
| `Familia_Oficina.cs` | 281 | Familia_Oficina | Oficina y funcionarios. |
| `Familia_Corral.cs` | 280 | FamiliaCorral | Aves de corral: crestas, barbillas, abanicos con huesos propios y colas largas; cada especie tiene un gesto de su conduc… |
| `Familia_Medusas.cs` | 280 | FamiliaMedusas | Medusas y equinodermos sobre el esqueleto Radial. Huesos propios: puas0..7 (erizo), seg0..4 y boca0..5 (pepino). En los … |
| `Familia_Refugiados.cs` | 279 | Familia_Refugiados | Refugiados y heridos. |
| `Ataques_Fuego.cs` | 277 | FamiliaFuego, Fuego, ChorroDeLanzallamas | Lo comun del fuego: colores, llamas sobre las zonas y brasas que solo se ven. |
| `Ave.cs` | 276 | Ave | Proporciones (/alto): envergadura, cuerda del ala, pata, cuello, pico, cola, cuerpo, grosor. Huesos: tronco, cuello1..3,… |
| `Familia_Saltadores.cs` | 274 | FamiliaSaltadores | Insectos saltadores y caminadores. El esqueleto pone torax, cabeza, abdomen, antenas, alas y patas; aqui van ovipositor,… |
| `Familia_Comerciantes.cs` | 270 | Familia_Comerciantes | Comerciantes y feria. |
| `Artropodo.cs` | 269 | Artropodo | Proporciones (/alto): largo de pata, abdomen, torax, antena, pinza, ala, pares de patas (3..5). Huesos: torax, cabeza, m… |
| `ChecksCoherencia.VidaJuego.cs` | 269 | ChecksCoherencia, ResultadoVida | Los catalogos Vida dentro del juego: encendidos de fabrica, con su opcion, repartidos por lugar y sin estorbar. |
| `Familia_Rapaces.cs` | 268 | FamiliaRapaces | Aves rapaces: cada especie suma las piezas que la hacen reconocible y un gesto propio de su conducta real. |
| `Familia_Pescadores.cs` | 268 | Familia_Pescadores | Pescadores y puerto. |
| `Familia_Vecinos.cs` | 266 | Familia_Vecinos | Gente del barrio en la puerta de su casa. |
| `Ataques_Veneno.cs` | 266 | FamiliaVeneno, MordidaVenenosa, Esporada | 26: se agazapa y salta al punto donde estabas; la mordida deja veneno acumulable 20 s. Un paso al costado la esquiva. |
| `Familia_Explosivo.cs` | 266 | VistaExplosivo | Kamikaze: panza hinchada llena de gas, cargas atadas al pecho y la cabeza chica. |
| `Familia_Voltio.cs` | 266 | VistaVoltio | Frio y electricidad: piel azulada y trapos azul noche. Lo helado se ve en cristales, lo electrico en cobre y bobinas. |
| `Familia_Mineros.cs` | 265 | Familia_Mineros | Mineros y salineros. |
| `ChecksCoherencia.VidaZombisHuella.cs` | 264 | ChecksCoherencia, VzHuellaDe | VIDA-ZOM-HUELLA: cada ataque en una arena de grilla de 1 m. VIDA-ZOM-CONTRA: el contra declarado baja >= 25 % lo recibid… |
| `Familia_Acido.cs` | 263 | VistaAcido | Acido: verdes enfermos. Cada tipo lleva a la vista de donde sale el acido. |
| `Ataques_Explosivo.cs` | 257 | FamiliaExplosivo, Kamikaze, AtaqueDeCargas | 11: corre, se hincha y estalla en 4 m; empuja y tambien lastima a la horda. Muerto antes, no estalla. |
| `Familia_Acuaticas.cs` | 252 | FamiliaAcuaticas | Aves de agua dulce y costa: piezas que hacen reconocible a cada especie y un gesto propio de su conducta real. |
| `Familia_Pajaros.cs` | 251 | FamiliaPajaros | Pajaros chicos: piezas que hacen reconocible a cada especie y un gesto de su conducta real. |
| `ZombiVida.cs` | 251 | ZombiVida | Un zombi de la plaga en la partida: un Infectado cuyo cuerpo y ataque salen de su ficha. La logica (Paso) la corre la au… |
| `Familia_Marinas.cs` | 249 | FamiliaMarinas | Pinguinos y aves marinas: piezas que las hacen reconocibles (aletas, penachos, buche) y un gesto propio de su conducta r… |
| `Familia_Fisico.cs` | 248 | VistaFisico | Fuerza bruta: cada tipo lleva a la vista el hueso, la piedra o el musculo con el que golpea. |
| `Familia_Corvidos.cs` | 246 | FamiliaCorvidos | Corvidos y carroñeras: piezas que hacen reconocible a cada especie y un gesto propio de su conducta real. |
| `Ataques_Voltio.cs` | 246 | FamiliaVoltio, AlientoGelido, PistaDeEscarcha | 21: sopla 2,4 s en cono. Cada rafaga frena mas; a la sexta congela 2 s. Una pared entre ambos corta el soplo. |
| `Ataques_Humo.cs` | 244 | FamiliaHumo, NubeFumigena, AlientoAsfixiante | 6: nube de 6 m por 12 s entre el y el blanco: no se puede apuntar a traves; adentro se ve mal. |
| `Familia_Arrecife.cs` | 243 | FamiliaArrecife, M | Peces de arrecife (esqueleto Pez). Color 0 cuerpo, 1 panza / bandas / aletas, 2 ojos y detalles. |
| `Familia_Rio.cs` | 236 | FamiliaRio, M | Peces de rio (esqueleto Pez, marcha "nado"). Color 0 lomo, 1 panza y aletas, 2 ojos y detalles. |
| `CampoDeEfectos.cs` | 235 | Forma, Aspecto, Zona | Un area que la plaga deja en el mundo. Empieza a actuar tras 'Demora' (aviso) y dura 'Vida' segundos (0 = un instante). |
| `Familia_Loros.cs` | 234 | FamiliaLoros | Loros y aves tropicales: piezas que hacen reconocible a cada especie y un gesto propio de su conducta real. |
| `Familia_Crustaceos.cs` | 233 | FamiliaCrustaceos | Crustaceos. El esqueleto pone cefalotorax, cabeza, abdomen, patas, antenas y pinzas; aqui van mazas, abanicos de cola (l… |
| `ModeloAnimal.cs` | 230 | DatosDeFamilia, FamiliasAnimales, FichaAnimal | MODELO: fichas, familias y catalogo. Sin UnityEngine. |
| `Familia_Osos.cs` | 229 | FamiliaOsos | Osos. Cada especie suma sus rasgos (joroba, manazas, bambu, lengua, pelambre, anteojos) y un gesto propio de la especie. |
| `Pez.cs` | 226 | Pez | Proporciones (/alto): largo, alto del cuerpo, ancho, aleta caudal, pectorales, dorsal. Huesos: tronco, cabeza, mandibula… |
| `CuerpoCivil.Clips.cs` | 223 | CuerpoCivil | Cuanto sobresale la ropa bajo el cuerpo acostado. |
| `Familia_Zancudas.cs` | 220 | FamiliaZancudas | Aves zancudas: cada especie suma su silueta propia y un gesto de su conducta real. |
| `Familia_Fuego.cs` | 220 | VistaFuego | Fuego: piel chamuscada y brasa. Cada tipo lleva a la vista de donde sale el fuego. |
| `Prendas.cs` | 214 | Prendas | Prendas comunes, por nombre en la columna 'prendas'. Las que cambian la silueta cambian de verdad el volumen; el color n… |
| `Familia_Anfibios.cs` | 213 | FamiliaAnfibios | Ranas, sapos, salamandras, tritones y ajolote. |
| `Ataques_Fisico.cs` | 213 | FamiliaFisico, SaltoAplastante, SurcoDeAstillas | 46: marca el lugar, salta por el aire y cae encima. La caida aplasta y derriba; de costado se escapa. |
| `Familia_Corredoras.cs` | 211 | FamiliaCorredoras | Aves corredoras: plumajes, cascos y dedos propios, y un gesto de la conducta real de cada una. |
| `Ataques_Acido.cs` | 209 | FamiliaAcido, FrascoFermentado, Salpicadura | 1: arroja un frasco que queda fermentando en el piso y a los 2,5 s revienta (rompe la proteccion). A tiros se vacia sin … |
| `Familia_Nocturnas.cs` | 207 | FamiliaNocturnas | Aves nocturnas (búhos y lechuzas): cara de disco, ojos al frente y un gesto propio de su conducta real. |
| `ChecksCoherencia.VidaCivilesBala.cs` | 205 | ChecksCoherencia, BusDevuelto, SondaDeBus | Balas del juego (arma de un soldado -> ProjectilePool -> Projectile.Tick) contra civiles. Nada de TakeDamage a mano. |
| `Familia_Cervidos.cs` | 203 | FamiliaCervidos | Ciervos: cada especie con su cornamenta, marcas y gesto propio. |
| `Familia_Gigantes.cs` | 195 | FamiliaGigantes | Elefantes, jirafa, rinocerontes, hipopótamo y okapi: piezas propias y un gesto de cada animal. |
| `ChecksCoherencia.VidaCiviles.cs` | 193 | ChecksCoherencia | — |
| `Ataques_Sentidos.cs` | 193 | FamiliaSentidos, AullidoEnCono, OndaSorda | 36: aullido en cono hacia donde miraba al empezar: sacude la mira 1,5 s. De costado no llega. |
| `Familia_Rayas.cs` | 192 | FamiliaRayas | Rayas y peces planos (esqueleto Pez). Las rayas baten las pectorales; el lenguado ondula de arriba a abajo. Color 0 lomo… |
| `Cadena.cs` | 190 | Cadena | Proporciones (/alto): largo, grosor, afinado de la cola (0..1 radio final/radio), cabeza. Huesos: cabeza, s1..s12 (hacia… |
| `Radial.cs` | 190 | Radial | Proporciones (/alto): largo de brazo, grosor, nucleo, cantidad de brazos (5..10). Huesos: nucleo, manto, br<j>_<k> (5 es… |
| `Bipedo.cs` | 189 | Bipedo | Proporciones (/alto): pierna, torso, brazo, cuello, cabeza, ancho de hombros, ancho de cadera, encorvado (grados/100). H… |
| `Familia_Caprinos.cs` | 188 | FamiliaCaprinos | Caprinos y ovinos. Cornamentas, lana, barbas y colas propias; cada especie con su gesto. |
| `Familia_Roedores.cs` | 187 | FamiliaRoedores | Roedores: cada especie suma la pieza que la delata (hocico cuadrado, remo, abanico de púas, pinceles, incisivos) y su ge… |
| `HerramientasCiviles.cs` | 186 | HerramientasCiviles, Estudio | Todo con XVFB=1. Argumentos: Previa  -familia a,b   -> Logs/civiles/previa_<f>.png + .txt (variantes contra TODO el cata… |
| `Familia_Salud.cs` | 186 | Familia_Salud | Salud y rescate. |
| `Familia_Mustelidos.cs` | 184 | FamiliaMustelidos | Mustelidos: cada especie agrega su rasgo de silueta y color, y un gesto propio de su conducta real. |
| `Familia_Simios.cs` | 184 | FamiliaSimios | Simios (bipedos sin cola): cada especie con piezas propias de cabeza y cuerpo, y su conducta real como clip. Brazos libr… |
| `CuerpoPlagaBipedo.cs` | 181 | CuerpoPlagaBipedo | Proporciones (entre el alto): pierna, torso, brazo, cuello, cabeza, ancho de hombros, ancho de cadera, encorvado (0..1). |
| `Familia_Equidos.cs` | 177 | FamiliaEquidos | Equidos: cabeza inclinada, quijada, crines y colas de pelo; cada especie suma su pieza propia y un gesto real. |
| `Familia_Abisales.cs` | 176 | FamiliaAbisales | Peces abisales (esqueleto Pez, marcha "nado"). Color 0 cuerpo, 1 panza / membranas, 2 ojos, dientes y luces. |
| `Familia_Felinos.cs` | 175 | FamiliaFelinos | Felinos grandes. Construir agrega pelaje y rasgos de cada especie; Gesto define su clip propio sobre la pose 'quieto'. |
| `Familia_Focas.cs` | 174 | FamiliaFocas | Focas y sirenios. Las focas (marcha paso) se arrastran; manati y dugongo (marcha ondula) nadan con la cola horizontal. |
| `Familia_Liebres.cs` | 174 | FamiliaLiebres | Liebres, conejos y erizos. |
| `Familia_Desdentados.cs` | 170 | FamiliaDesdentados | Desdentados (y pangolin): caparazones con bandas, escamas, hocicos en tubo, colas y garras propias. |
| `Familia_Monos.cs` | 170 | FamiliaMonos | Monos (cuadrupedos): cada especie con sus rasgos de cabeza, cuerpo y cola, y una conducta real como clip. |
| `Familia_Bovidos.cs` | 167 | FamiliaBovidos | Bovidos: cada especie se reconoce por su cornamenta y una pieza propia (ubre, morrillo, casco, joroba, barba, falda). |
| `FaunaDeNivel.cs` | 166 | FaunaDeNivel | Puebla un nivel con fauna de su bioma. Encendida de fabrica (Configuraciones > CONTENIDO > FAUNA; -fauna la fuerza). Es … |
| `Familia_Gatos.cs` | 166 | FamiliaGatos | Gatos y felinos chicos: bigotes, rayas y manchas, pinceles, patillas y un gesto felino distinto por especie. |
| `Familia_Lagartos.cs` | 165 | FamiliaLagartos | Lagartos: piezas propias (lengua, gorguera, casco, ojos, crestas) y el gesto de cada especie. |
| `IntegracionAnimales.cs` | 160 | IntegracionAnimales | Prueba en Play de la integracion (-vidaint carpeta): 1) rendimiento con 100 animales a la vez; 2) los niveles poblados p… |
| `Familia_Cocodrilos.cs` | 154 | FamiliaCocodrilos | Cocodrilos, caimanes y gavial: hocico plano propio, dientes, ojos sobresalientes y cresta de la cola. |
| `GenteDeNivel.cs` | 153 | GenteDeNivel | Puebla niveles existentes con civiles. No reemplaza CivilesDeAmbiente: convive y comparte el tope de activos. |
| `Formas.cs` | 152 | Formas, Armado | VISTA: mallas de caras planas (cacheadas) y la paleta de 32 materiales compartidos de la sesion. |
| `Familia_Camelidos.cs` | 151 | FamiliaCamelidos | Camelidos: jorobas, cuello en S, lana, orejas de banana y pechera; cada especie con su gesto. |
| `Familia_Cerdos.cs` | 150 | FamiliaCerdos | Cerdos, pecaries y tapires. |
| `Familia_Tortugas.cs` | 150 | FamiliaTortugas | Tortugas: el caparazon base (adorno) mas la pieza que distingue a cada especie (aletas, quillas, lengua, trompa, visera)… |
| `Familia_Antilopes.cs` | 147 | FamiliaAntilopes | Antilopes: piezas propias (rayas, barbas, narizota, trompita) y un gesto real por especie. |
| `PantallaDePlaga.cs` | 147 | PantallaDePlaga | Fichas de la plaga dentro del bestiario: lista, modelo animado, que hace y como ganarle; prende la plaga en la partida. |
| `Familia_Murcielagos.cs` | 146 | FamiliaMurcielagos | Murcielagos sobre el esqueleto Ave (alas de membrana): hocico, hoja nasal, pulgares, cola y garras propias de cada espec… |
| `CuerpoPlagaCuadrupedo.cs` | 146 | CuerpoPlagaCuadrupedo | Proporciones (entre el alto): pata delantera, pata trasera, largo de lomo, cuello, cabeza, cola, ancho, separacion de pa… |
| `Familia_Canidos.cs` | 145 | FamiliaCanidos | Canidos salvajes: piezas propias para la silueta y un gesto real por especie. |
| `PlagaEnJuego.cs` | 144 | PlagaEnJuego | La plaga en la partida real: olas de supervivencia y capitulos de Sal Negra. Encendida de fabrica; se apaga en Configura… |
| `EstadosDeVictima.cs` | 142 | EstadoV, EstadosDeVictima, Ficha | Cada estado cambia una magnitud que se puede medir en el superviviente (velocidad, punteria, cadencia, vida, curacion...… |
| `CuerpoPlaga.cs` | 142 | EstiloDeGolpe, CuerpoPlaga | Como se ve el golpe en el clip 'atacar': anticipacion (dura el aviso), golpe y recuperacion. |
| `Familia_Marsupiales.cs` | 136 | FamiliaMarsupiales | Marsupiales. Las especies erguidas (canguro, koala) tienen un porte propio que se aplica en todas las poses. |
| `ChecksCoherencia.VidaAnimales.cs` | 116 | ChecksCoherencia | Recolor, escala x1,2 y clon con un numero cambiado de una especie por familia deben salir como variante. |
| `ChecksCoherencia.VidaZombisPlan.cs` | 115 | ChecksCoherencia | Las pruebas del PLAN_FASE_VIDA §5 que faltaban (A11-15): instancia, reserva, costo y el resultado de la prueba en Play. |
| `RecorridoCiviles.cs` | 107 | RecorridoCiviles | Integracion en un nivel real: carga la escena, espera a GenteDeNivel, filma al grupo mas denso, dispara y cuenta reaccio… |
| `Adornos.cs` | 106 | Adornos | Adornos de cabeza comunes (columna 'adornos' de la ficha): orejas, cuernos, colmillos, trompa, cresta. |
| `FichaCivil.cs` | 97 | FichaCivil | Una fila de Resources/Vida/Civiles/fichas/<familia>.txt. Inmutable y sin UnityEngine. id|codigo|nombre|alto|complexion|e… |
| `CuerpoPlagaCadena.cs` | 93 | CuerpoPlagaCadena | Proporciones (entre el alto): largo total, grosor, afinado de la cola (0..1), cabeza. Para lo que repta: eslabones que s… |
| `ObjetoPlaga.cs` | 92 | ObjetoPlaga | Algo de la plaga que se puede romper a tiros (huevo, quiste, vejiga, lengua...): es un Infectado quieto, asi balas y bot… |
| `Marchas.cs` | 91 | Marchas | Zancada sin patinaje e IK de dos huesos, comunes a todos los esqueletos. |
| `FichaZombi.cs` | 89 | Contra, FichaZombi, CatalogoZombi | Contra declarado de cada tipo: la politica que sigue el bot en VIDA-ZOM-CONTRA. |
| `ChecksCoherencia.VidaCivilesRendimiento.cs` | 87 | ChecksCoherencia | Cada nivel con civiles de fabrica: en pares alternados con/sin, medidos en un mismo arranque, la mediana sube 15 % como … |
| `FabricaZombi.cs` | 85 | FabricaZombi | — |
| `HerramientasAnimales.cs` | 82 | HerramientasAnimales | VIDA-ANI-PLAY: entra en Play con el banco; el banco sale del Editor al terminar. Sin -quit en la linea de comandos. |
| `AtaqueZombi.cs` | 81 | Disparador, IAtaqueVida, AtaqueZombi | Un ataque de PLAN_FASE_VIDA §7. El zombi avisa (Aviso segundos, clip 'atacar') y recien entonces llama a Iniciar. |
| `DibujoDeZona.cs` | 80 | DibujoDeZona | Como se ve cada zona: borde del alcance (se ve durante el aviso) y relleno animado cuando actua. |
| `Familia_Perros.cs` | 78 | FamiliaPerros | Razas de perro. EJEMPLO de familia: Construir agrega piezas propias; Gesto define el clip propio de cada especie sobre l… |
| `Pose.cs` | 71 | Pose | Descripcion de una postura. Los clips escriben aca y CuerpoCivil.Aplicar resuelve huesos e IK. Espacio del cuerpo: orige… |
| `Paleta.cs` | 68 | Paleta, Comparador | UN material para todos los civiles: cada color es una celda de una textura de 32x32. Mas un material emisivo (pantallas,… |
| `SentidosCiviles.cs` | 65 | SentidosCiviles | Conecta a los civiles con el juego sin editar nada existente: disparos (EventBus), balas contra su capsula y granadas. |
| `PlagaEnRed.cs` | 64 | PlagaEnRed | Las areas de La Plaga en el cliente: solo se dibujan (el dano y los estados los decide el anfitrion). |
| `FamiliaAnimal.cs` | 62 | FamiliaAnimal, VistaAnimales | Base de cada familia (un archivo Familia_<X>.cs con [FamiliaVida("x", grupo)]): piezas propias de cada especie y el gest… |
| `ChecksCoherencia.VidaCivilesTope.cs` | 59 | ChecksCoherencia | Los civiles quedan junto a la camara (origen) para que solo el tope decida. |
| `PantallaDeEfectos.cs` | 58 | PantallaDeEfectos | Lo que ve la persona local cuando tiene ceguera, tinta o el HUD apagado. |
| `FabricaAnimales.cs` | 55 | FabricaAnimales | — |
| `CatalogoCiviles.cs` | 55 | CatalogoCiviles | Catalogo desde texto. 'variantes' y 'verificados' los dan las pruebas (conteo.txt / play.tsv); aca no se decide nada. |
| `ZoologicoAnimales.cs` | 53 | ZoologicoAnimales | Escena SC_Vida_Zoologico: todo el catalogo en corrales por grupo, cada uno haciendo su clip propio. Flechas o WASD mueve… |
| `ChecksCoherencia.VidaAnimalesTope.cs` | 53 | ChecksCoherencia | La Operacion carga cuatro escenas juntas (A12-04: llegaban a 50 animales): se cuenta el total de las cuatro. |
| `FabricaCiviles.cs` | 46 | FabricaCiviles | — |
| `DesfileDePlaga.cs` | 44 | DesfileDePlaga | Escena SC_Vida_Plaga: todos los tipos en filas, cada uno rotando entre su animacion propia, caminar y atacar. |
| `ModeloVida.cs` | 41 | Esqueleto, Estimulo, Clips | — |
| `VidaZombisPlay.cs` | 40 | VidaZombisPlay, EscenaDePlaga | XVFB=1 Tools/Linux/unity_cola.sh vz -executeMethod SP.EditorTools.VidaZombisPlay.Correr -botvida zombis [-tipos ...] [-v… |
| `CargaCiviles.cs` | 38 | CargaCiviles | Orden de familias = orden de su primer codigo (CIV-nnn). |
| `ContratosVida.cs` | 35 | ICuerpoVida, IVistaVida, IFabricaVida | — |
| `PlazaCiviles.cs` | 33 | PlazaCiviles | Escena SC_Vida_Plaza: todos los civiles del catalogo en ruedas alrededor de la plaza, con su rutina. |
| `VistaCiviles.cs` | 33 | VistaCiviles | — |
| `FamiliaZombi.cs` | 33 | FamiliaZombi, Familias | Cada familia: un archivo Vista/Familias (cuerpos) + Controlador (ataques) + su fichas/<familia>.txt. Lleva [FamiliaVida(… |
| `RepartoDePlaga.cs` | 27 | RepartoDePlaga | Que familias de La Plaga salen en cada capitulo de Sal Negra y en cada arena de olas: cada lugar tiene las suyas. |
| `ArranqueDeBanco.cs` | 25 | ArranqueDeBanco | Lo unico que guarda la escena banco: al entrar en Play crea el banco y, al terminar, cierra el Editor o el juego. |
| `FamiliaCivil.cs` | 12 | FamiliaCivil | Una por familia, en Vista/Familias/Familia_<X>.cs, marcada con [FamiliaVida("<familia>", "civiles")]. Vestir arma el obj… |

## View — 12 scripts, 1,897 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `CursadaWorld.cs` | 870 | CursadaAmbiente, CursadaWorld, Item | VFXFinal · efectos de cursada (U-03) · cada técnica aplicada sobre el escenario real |
| `CursadaWindshieldRig.cs` | 203 | CursadaWindshieldRig | VFXFinal · WP-28 · efectos de cursada (U-03) · transparente: parabrisas con lluvia y polvo, y limpiaparabrisas (Cristal) |
| `CursadaOutlineRig.cs` | 177 | CursadaOutlineRig | VFXFinal · WP-28 · efectos de cursada (U-03) · interactivo 1: Outline al apuntar (SI_Outline) |
| `CursadaTracksRig.cs` | 142 | CursadaTracksRig | VFXFinal · efectos de cursada · CU-06: huellas en el barro (máscara acumulada) |
| `UrpFullScreenPassOutput.cs` | 124 | UrpFullScreenPassOutput | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `WiperTrail.cs` | 98 | WiperTrail | VFXFinal · efectos de cursada (U-03) · CU-03: zona que el limpiaparabrisas deja limpia |
| `CursadaProximityHighlight.cs` | 60 | CursadaProximityHighlight | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaBindingAsset.cs` | 56 | CursadaBindingAsset | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaLayers.cs` | 51 | CursadaLayers | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaPatrolLights.cs` | 48 | CursadaPatrolLights | VFXFinal · cursada dentro del juego (G-D) · CU-04: destello de las balizas de alarma (vista) |
| `CursadaCameraFollow.cs` | 37 | CursadaCameraFollow | VFXFinal · WP-28 · efectos de cursada (U-03) |
| `CursadaFacing.cs` | 31 | CursadaFacing | VFXFinal · WP-28 · efectos de cursada (U-03) |

## Zombis — 117 scripts, 21,013 lineas

| Archivo | Lineas | Tipos | Que hace |
|---|---|---|---|
| `NivelZombi.cs` | 800 | FaseDelNivel, Usable, NivelZombi | Cosa que un superviviente puede usar con [Usar]: instantanea (Sostener 0) o manteniendo. |
| `BuilderZombiNivel1.cs` | 661 | BuilderZombiNivel1 | Genera SC_Zombi_N1 ("Turno de noche"): refugio de inicio, calle del pueblo, estacion de servicio y comisaria, con blocko… |
| `BuilderZombiFinal.cs` | 612 | BuilderZombiFinal | Genera los capitulos 6 ("La cuenca") y 7 ("Compuertas"). Todo original y armado por codigo. |
| `Atrezzo.cs` | 594 | Atrezzo | Piezas de decorado armadas por codigo (originales) sobre un Lienzo. Ninguna choca ni tapa caminos: las grandes van contr… |
| `ArenaDeOlas.cs` | 559 | EstadoDeOlas, ArenaDeOlas | Supervivencia en una arena: preparacion (comprar con chapas) -> ola -> preparacion, hasta que caiga todo el equipo. Cada… |
| `BuilderZombiCampana.cs` | 558 | BuilderZombiCampana | Genera los capitulos 2 ("Cordon") y 3 ("El archivo") con las mismas piezas del capitulo 1. Todo original. |
| `PuzlesDeViaYMina.cs` | 453 | PuzleCargarDeADos, PuzleCambioDeVia, PuzleMontacargas | Piezas de puzle de los capitulos 4 y 5: cargar entre dos, cambios de via, montacargas por turnos y carrera contra el der… |
| `ChecksCoherencia.RedTotal.cs` | 443 | ChecksCoherencia, Condicion, CorridaEnRed | Red simulada de la fase total (TOT-RED-SIMULADA-*): anfitrion + un cliente (dos personas simuladas; los otros dos puesto… |
| `VestuarioZombi.Lugares.cs` | 434 | VestuarioZombi | Lo propio de cada lugar. Las piezas grandes van contra las paredes, en altura o fuera de la zona que se camina. |
| `VestuarioZombi.cs` | 413 | ParedVestida, VestuarioZombi | Segunda pasada sobre un nivel ya armado: arquitectura sobre cada pared y techo (marcos, pilares, cornisas, tejados, cano… |
| `BuilderZombiLinea.cs` | 413 | BuilderZombiLinea | Genera los capitulos 4 ("Via muerta") y 5 ("Galeria 9"). Las colisiones son cajas; lo que se ve son siluetas (vagones, r… |
| `KitDePuzles.cs` | 397 | PasoDeBot, Puzle, PuzlePalanca | Lo que tiene que hacer un bot con un puzle: ir a 'Destino' y, ya a menos de 'Radio', usar (pulsando o manteniendo) miran… |
| `ChecksCoherencia.Red.cs` | 389 | ChecksCoherencia, Cooperativo | Multijugador (COH-RED-*): transporte simulado, salas, comandos, cooperativo de 4 sin desincronizacion y preparacion para… |
| `ChecksCoherencia.RedVuelta3.cs` | 385 | ChecksCoherencia, Golpe | Avisos del bestiario, peligros en capitulos, y las novedades de zombis (limpiarse, marcadores, tormenta) vistas desde un… |
| `SalNegraDirector.cs` | 372 | SalNegraDirector | SAL NEGRA con tu escuadra: el capitulo (puzles, refugios, director de hordas, cinematicas) sigue en NivelZombi; esto le … |
| `JuegoZombi.cs` | 368 | JuegoZombi | Driver del modo zombi en red (solo primera persona): pasa teclado, mouse o mando a ComandoDeJugador, avanza el nivel, mu… |
| `BuilderZombiOlas.cs` | 343 | BuilderZombiOlas | Genera las tres arenas de la supervivencia (SC_ZombiOlas_*): un patio de 40 x 40 con cuatro entradas, los puestos de com… |
| `ChecksCoherencia.SalNegra.cs` | 335 | ChecksCoherencia | SAL-*: Sal Negra con la escuadra y el motor de la campana. La partida entera de cada capitulo se juega en Play con Parti… |
| `OlasDirector.cs` | 329 | OlasDirector | LAS ARENAS DE OLAS con tu escuadra: la arena (tienda de chapas, barricadas, torreta, mareas, jefe, bestiario, plaga y po… |
| `JuegoDeOlas.cs` | 295 | JuegoDeOlas | Driver de la supervivencia (primera persona): entrada -> ComandoDeJugador, avance de la arena, camara, arma, sonido, pau… |
| `ArquitecturaZombi.cs` | 283 | ArquitecturaZombi, Armado | Arquitectura de los capitulos 6 y 7: bovedas, torres redondas, naves con arcos, rocas, silos, mastiles y canerias. Lo vi… |
| `PuzlesFinales.cs` | 273 | PuzleAntenas, PuzleJefe, PuzleRelevo | Cadena de antenas: cada plato gira de a 45 grados y tiene que apuntar a la siguiente; la ultima, a la luz de la represa. |
| `Infectado.cs` | 272 | Infectado | Infectado comun ("Salado"), liviano: sin Soldier, sin cobertura ni tactica. Persigue al superviviente vivo mas cercano p… |
| `ChecksCoherencia.OlasEscuadra.cs` | 266 | ChecksCoherencia | OLA-ESC-*: las arenas de olas con la escuadra y el motor de la campana (OlasDirector). La caida de 10 s jugada en Play e… |
| `ChecksCoherencia.RedCampana.cs` | 256 | ChecksCoherencia, MesaDeCampana | CoopDeCampana de verdad, sin Photon ni Play. Como hay una sola sesion por proceso, primero corre el anfitrion con una pa… |
| `DecoradoDeLaLinea.cs` | 255 | DecoradoDeLaLinea | Piezas de los capitulos 4 y 5 con siluetas curvas o irregulares: vagones, locomotora, techos, roca de mina, arcos de mad… |
| `BotZombi.cs` | 240 | BotZombi | Bot superviviente: llena el mismo ComandoDeJugador que una persona. Sigue al lider, dispara, empuja, reanima, se cura y … |
| `SupervivienteZombi.cs` | 239 | EstadoDeSuperviviente, SupervivienteZombi | Superviviente: obedece el ComandoDeJugador de la sesion (nunca lee teclas), venga de una persona o de un bot. Disparo in… |
| `ChecksCoherencia.ZombisE2.cs` | 232 | ChecksCoherencia | Arma un capitulo sin tocar la partida guardada ni el progreso reales. |
| `EspecialesDeLaMina.cs` | 231 | InfectadoCostra, InfectadoFarolero | Costra: blindado de frente. Baja la cabeza (aviso), embiste en linea recta, se lleva puesto al primero y lo manda lejos … |
| `HudDeOlas.cs` | 216 | HudDeOlas | HUD de la supervivencia (uGUI por codigo): ola y reloj, chapas, record, equipo, municion, aviso de [E], mira, pausa y fi… |
| `PartidaDeSalNegra.cs` | 215 | PartidaDeSalNegra | Juega capitulos de Sal Negra en Play con la escuadra de campana: el bot maneja el cuerpo de la persona y los otros tres … |
| `HudZombi.cs` | 214 | HudZombi | HUD propio del modo (uGUI por codigo): equipo, municion, objetivo, aviso de [Usar], mira, subtitulos, barras de cine, pa… |
| `EspecialesDeCampana.cs` | 213 | InfectadoZancudo, InfectadoOdre | Zancudo: patas largas y brazos de garra. Se agazapa (aviso), salta por arriba de todo y deja clavado a uno en el piso; s… |
| `NivelDePuzles.cs` | 213 | NivelDePuzles, Etapa | Capitulo armado como una cadena de puzles del kit: refugio inicial, etapas (cada una con su puzle y punto de control) y … |
| `NivelCompuertas.cs` | 212 | NivelCompuertas | Capitulo 7, "Compuertas": la represa de Vera. Recuperar los volantes, relevarse entre bomba, traba y mando, aguantar el … |
| `BotDeOlas.cs` | 211 | BotDeOlas | Bot de la supervivencia: defiende su puesto, reanima, se cura, empuja y dispara. Como 'comprador' (partida automatica) a… |
| `ChecksCoherencia.ZombisN1.cs` | 210 | ChecksCoherencia | Antes media "a la tercera caida muere en el acto" (45 s de desangre, la mitad la segunda vez). Hoy rige la regla de todo… |
| `AutoPartidaOlas.cs` | 210 | AutoPartidaOlas | Solo con "-olasauto <carpeta>": cuatro bots juegan 10 olas en la arena en Play, sacan capturas, escriben auto_<arena>.tx… |
| `MenuSalaZombi.cs` | 210 | MenuSalaZombi | Pantalla de sala del cooperativo (capitulo 1): crear una sala y ver su codigo, o entrar con un codigo. Sin Photon la red… |
| `InfectadoMojon.cs` | 208 | InfectadoMojon, Gesto | El Mojon: el sereno de la estacion de bombeo, cubierto de costra hasta el doble de su tamano, con un mojon de hormigon s… |
| `ChecksCoherencia.ZombisPulido.cs` | 196 | ChecksCoherencia | — |
| `Especiales.cs` | 188 | InfectadoCampanero, InfectadoAnzuelo | Campanero: alto y flaco, cabeza de campana. Delata su zumbido. Al ver a alguien toma aire (aviso) y su grito llama una h… |
| `MandoDeCompaneros.cs` | 182 | MandoDeCompaneros | Tus companeros en Sal Negra: pelean con la IA de la campana y ademas hacen lo que pide el capitulo (auxiliar, ocupar el … |
| `ChecksCoherencia.ZombisE4.cs` | 180 | ChecksCoherencia | uno solo |
| `HudPulido.cs` | 180 | Salmuera, TextoDeHud, MarcadoresZombi | Salmuera del Odre en los ojos: tapa el centro de la vista pero deja claras las franjas del HUD, dice que pasa y cuanto f… |
| `NivelCuenca.cs` | 176 | NivelCuenca | Capitulo 6, "La cuenca": el salar en plena tormenta. Alinear la cadena de antenas para recuperar a Vera, llevar una bate… |
| `ChecksCoherencia.ZombisOlas.cs` | 171 | ChecksCoherencia | Diez olas seguidas con los cuatro bots (el primero ademas compra), sin trampas. |
| `PruebaEnDosProcesos.cs` | 170 | PruebaEnDosProcesos | Solo en un player con "-redlocal anfitrion|cliente -redsalida <carpeta> -redpartida <1-7|101-103>": dos procesos juegan … |
| `SupervivienteZombi.Soldado.cs` | 168 | SupervivienteZombi | El superviviente que es un soldado de la escuadra: camina, tira, recarga, se cura y se levanta con el codigo de la campa… |
| `ReplicaDeMundo.cs` | 161 | ReplicaDeMundo, Tipo | Lo que comparten capitulos y arenas al viajar: las cuatro personas y los infectados (con sus replicas en el cliente). |
| `DecoradoZombi.cs` | 153 | DecoradoZombi | Piezas de decoracion compartidas por los capitulos (todas sin collider salvo que se diga): arboles secos, matorrales, po… |
| `Puzles.Red.cs` | 150 | Puzle, PuzleRecoger, PuzleCodigo | Estado de cada puzle para la red. LeerRed copia sin disparar avisos, sonidos ni premios (eso lo manda la autoridad como … |
| `AutoPartidaZombi.cs` | 144 | AutoPartidaZombi | Solo con "-zombiauto <carpeta>": juega el capitulo entero en Play (cuatro bots), saca las capturas, escribe auto.txt y c… |
| `Defensas.cs` | 143 | Barricada, Torreta, JefeDeOlas | Barricada que tapa una entrada: los infectados no la pasan y la van rompiendo. No tiene collider (los supervivientes la … |
| `Infectados.Red.cs` | 143 | InfectadoZancudo, InfectadoOdre, InfectadoCostra | El byte DatoDeRed de cada especial: lo que un cliente necesita para verlo igual. Codificar(Leer(x)) tiene que dar x. |
| `DirectorZombi.cs` | 137 | RitmoDelDirector, DirectorZombi | Director basico (solo quien tiene la autoridad): estima la intensidad de cada superviviente y alterna subida, pico, desc… |
| `PrototipoZombi.cs` | 128 | PrototipoZombi | Arma el modo aparte de la escena SC_ZombiPrototipo: hornea el NavMesh de la arena, pasa la entrada local a ComandoDeJuga… |
| `JuegoEnRed.cs` | 124 | JuegoEnRed, E | Une un capitulo o una arena de olas con una SesionEnRed. Anfitrion: manda instantaneas (20 Hz) y los avisos, sonidos y t… |
| `MandoDeOlas.cs` | 123 | MandoDeOlas | Tus companeros en las arenas de olas: pelean con la IA de la campana y ademas hacen lo de la arena: auxiliar al caido qu… |
| `EstadoDeRed.cs` | 119 | EstadoDeRed, Punto, Persona | Foto del capitulo que viaja del anfitrion a los clientes. Todo va cuantizado (lo que se compara es exactamente lo que ll… |
| `NivelGaleria.cs` | 118 | NivelGaleria | Capitulo 5, "Galeria 9": la mina a oscuras. Ventilar (compuertas segun el tablero del capataz), juntar las grabaciones d… |
| `MedidorZombi.cs` | 113 | MedidorZombi | Solo con "-zombimedir <archivo>": mide el tiempo de cuadro de la escena sin infectados y con 40, lo escribe y cierra. Co… |
| `Lienzo.cs` | 110 | Lienzo, Superficie, Tanda | Junta piezas sueltas en unas pocas mallas: todos los colores salen de una sola textura-paleta, asi cada celda del mapa c… |
| `ChecksCoherencia.Zombis.cs` | 110 | ChecksCoherencia, SesionDeCliente | Sesion en red de mentira, sin autoridad: la maquina de un cliente. |
| `ChecksCoherencia.RedRobustez.cs` | 110 | ChecksCoherencia | A08-12 y A08-13: paquetes malos o de otra version no rompen la partida, y la sala muestra lo que eligio el anfitrion. |
| `NivelViaMuerta.cs` | 108 | NivelViaMuerta | Capitulo 4, "Via muerta": playa ferroviaria de cargas. Llevar la bateria a la locomotora entre dos, armar los cambios de… |
| `SalNegraDirector.Red.cs` | 107 | SalNegraDirector, DeOtro | Sal Negra en cooperativo sobre la replica de la campana. Los cuatro soldados y los puzles nacen iguales en cada maquina … |
| `ChecksCoherencia.ZombisE5.cs` | 107 | ChecksCoherencia | — |
| `NivelArchivo.cs` | 105 | NivelArchivo | Capitulo 3, "El archivo": oficinas inundadas de Meridiana. Orientar tres valvulas segun los planos (uno los lee, otro op… |
| `ChecksCoherencia.Prediccion.cs` | 101 | ChecksCoherencia, MundoFantasma, Errores | Prediccion del movimiento propio. El "cliente" es un superviviente aparte sobre el mismo escenario (no hay dos niveles e… |
| `BuilderZombiPrototipo.cs` | 99 | BuilderZombiPrototipo | Genera Assets/_Project/Scenes/Zombis/SC_ZombiPrototipo.unity (arena gris de 60x60 con obstaculos). No toca escenas de la… |
| `CorridasPorSemilla.cs` | 99 | ChecksCoherencia | El capitulo 6 con y sin la tormenta (la zona entera o la pared que acompaña al grupo): caidas, derrotas y golpes. |
| `HistoriaDelFinal.cs` | 98 | HistoriaDelFinal | Guion original de los capitulos 6 y 7 de "Sal Negra" y del epilogo (Docs/PLAN_FASE_ZOMBIS.md 6). |
| `MenuDeOlas.cs` | 94 | MenuDeOlas | Eleccion de arena de la supervivencia con su record; se abre desde la ventana del modo zombi (MenuZombi). |
| `ChecksCoherencia.RedModos.cs` | 94 | ChecksCoherencia | Modos en linea (401 en adelante): lo que cada uno agrega a la capa comun, sin red. La partida entre maquinas se prueba c… |
| `CineZombi.cs` | 93 | CineZombi | Pasa las tomas de una cinematica de Sal Negra: camara, subtitulos, voz y fundidos. La usan el juego viejo (en red) y el … |
| `NivelCordon.cs` | 92 | NivelCordon | Capitulo 2, "Cordon": control militar abandonado en la ruta. Clave repartida en los partes del puesto, armero con dos ll… |
| `CuerpoDeSuperviviente.cs` | 92 | CuerpoDeSuperviviente | Cuerpo visible de cada superviviente (silueta, color, gorro y mochila propios) y sus poses: caminar, apuntar, caido y mu… |
| `NivelZombi.Red.cs` | 90 | NivelZombi | Replicacion del capitulo: Capturar la hace el anfitrion; Replicar la aplica un cliente, que no simula (no llama a Paso). |
| `Capitulos.Red.cs` | 87 | NivelDePuzles, NivelCordon, NivelArchivo | Lo que cada capitulo 2-7 suma a la foto: la etapa, sus puzles, sus puertas y lo que se ve en el escenario (sin sonidos: … |
| `ArenaDeOlas.Red.cs` | 85 | Barricada, Torreta, ArenaDeOlas | Las arenas de olas en red: la misma foto que un capitulo (personas e infectados) mas olas, chapas, barricadas y torreta. |
| `ChecksCoherencia.RedLider.cs` | 85 | ChecksCoherencia | En las pruebas de red la persona remota la maneja un bot. Si el lider cae o muere, NivelZombi.Lider() pasa a ser esa per… |
| `GuardadoZombi.cs` | 79 | GuardadoZombi, Partida | Guardado de la campana zombi (partida_zombi.json), aparte del de la campana militar. Se guarda por refugio: al entrar a … |
| `NivelDeCierre.cs` | 77 | NivelDeCierre | Base de los capitulos 6 y 7: personajes de cinematica, poses de trabajo de los supervivientes y sus especiales. |
| `HordaZombi.cs` | 75 | HordaZombi | Reserva reciclada de infectados con tope fijo. Sin Director todavia: mantiene 'Objetivo' vivos apareciendo por puntos fi… |
| `NivelDeLaLinea.cs` | 71 | NivelDeLaLinea | Lo comun de los capitulos 4 y 5: Costra y Farolero, linternas de los bots y capturas de sus piezas. |
| `HistoriaDeLaLinea.cs` | 69 | HistoriaDeLaLinea | Guion original de los capitulos 4 y 5 de "Sal Negra" (Docs/PLAN_FASE_ZOMBIS.md 6). |
| `MenuZombi.cs` | 68 | MenuZombi | Ventana del modo zombi en el menu principal: continuar por refugio y seleccion de capitulo (se desbloquean en orden). |
| `FotosDeHud.cs` | 68 | FotosDeHud | Capitulo 1 en el editor, con la situacion armada: marcadores (caido y Odre por detras) y salmuera en los ojos. -salida <… |
| `NivelZombi.Escuadra.cs` | 68 | IManejoDeGrupo, NivelZombi | Quien le da ordenes a cada superviviente cuando el grupo es una escuadra de campana. |
| `FotosDeCarteles.cs` | 66 | FotosDeCarteles | Foto de cada cartel de una escena zombi, de frente y de espaldas, a la altura de los ojos (-cerca D, -achicar): -cap N (… |
| `ChecksCoherencia.RedFusion.cs` | 62 | ChecksCoherencia | TransporteFusion.cs esta detras de SP_FUSION y el SDK no se versiona: sin esto, un cambio en ITransporte lo rompe y nadi… |
| `HistoriaDeCampana.cs` | 61 | HistoriaDeCampana | Guion original de los capitulos 2 y 3 de "Sal Negra" (Docs/PLAN_FASE_ZOMBIS.md 6). |
| `SonidosZombi.cs` | 61 | SonidosZombi | Sonidos propios del modo, sintetizados (originales). Si hay una grabacion en Resources/Audio/Zombis/<id>, se usa esa. |
| `ConstruirRedLocal.cs` | 56 | ConstruirRedLocal, SinShaders | Player Linux minimo para la prueba en dos procesos (Tools/Linux/probar_red_local.sh). |
| `Tormenta.Red.cs` | 56 | Huracan, TormentaDeCuenca, NivelCuenca | La tormenta opcional de la cuenca en red: la enciende la autoridad y el cliente la ve igual (sin que lo empuje: eso ya v… |
| `Infectado.Soldado.cs` | 55 | Infectado | Con la escuadra de campana, cada infectado lleva adentro un soldado rival que solo presta el blanco: vida, bando y volum… |
| `HistoriaSalNegra.cs` | 54 | Toma, HistoriaSalNegra | Una toma de cinematica: la camara va de 'Desde' a 'Hasta' mirando de 'MiraA' a 'MiraB' mientras se lee el subtitulo. |
| `RecordDeOlas.cs` | 50 | RecordDeOlas | Record local por arena: olas superadas y, a igual cantidad, el mayor tiempo aguantado. Las pruebas usan otra clave. |
| `ChecksCoherencia.PunteriaDeBot.cs` | 49 | ChecksCoherencia | ZOM-PUNTERIA-01: los bots de Sal Negra y de las olas no van y vienen entre dos infectados parejos (pedido del usuario al… |
| `ChecksCoherencia.VisionLlena.cs` | 49 | ChecksCoherencia | Vision.Libre y el disparo usaban un arreglo fijo de 24 golpes. Con mas cuerpos en la linea (una horda en fila) el motor … |
| `PersonajeDeHistoria.cs` | 49 | PersonajeDeHistoria | Personaje que solo actua en las cinematicas (Vera, Lanz): camina, saluda y habla con el brazo. |
| `ChecksCoherencia.RedLocal.cs` | 44 | ChecksCoherencia | El transporte solo, en un proceso. La prueba con dos procesos es Tools/Linux/probar_red_local.sh. |
| `FormulaDeOlas.cs` | 43 | Marea, FormulaDeOlas | Numeros de la supervivencia (PLAN_FASE_ZOMBIS §10): sin estado. Cantidad, salud, ritmo y mezcla crecen con la ola y con … |
| `Vision.cs` | 39 | Vision | Linea de vista entre dos puntos: solo tapa el escenario (no los cuerpos de supervivientes ni infectados). |
| `SiluetaZombi.cs` | 35 | SiluetaZombi | Siluetas redondeadas para supervivientes e infectados: cambia las cajas del esqueleto comun (que la campana sigue usando… |
| `ModoZombi.cs` | 32 | ModoZombi | Datos comunes del modo zombi. Sus escenas empiezan con SC_Zombi: los sistemas automaticos de la campana (clima, luz legi… |
| `HudZombi.Historia.cs` | 31 | HudZombi | Con el HUD de la campana en pantalla, de este queda solo lo que es de Sal Negra: pista, aviso de [E], progreso, salmuera… |
| `TormentaDeSal.cs` | 30 | TormentaDeSal | Rafagas de sal que cruzan alrededor de la camara. Los granos son los hijos de este objeto. |
| `PuertaZombi.cs` | 30 | PuertaZombi | Puerta o persiana que sube. El collider es del panel: al abrirse se apaga y el nivel vuelve a hornear el NavMesh. |
| `PunteriaDeBot.cs` | 25 | PunteriaDeBot | Punteria de los bots de Sal Negra y de las olas (los companeros que maneja el juego y el piloto de las partidas automati… |
| `Vaiven.cs` | 22 | Vaiven | Ambiente: giro continuo (molinos, rotores) o vaiven (banderas y carteles al viento). Solo presentacion. |
| `SupervivienteZombi.Red.cs` | 21 | SupervivienteZombi | Prediccion del cliente: solo el paso (lo mismo que hace Paso al moverse). Disparar, usar y todo lo demas lo decide la au… |
| `CapturasZombi.cs` | 19 | CapturasZombi | Batch (sin -quit): abre el capitulo "-cap N" y entra en Play; con "-zombiauto <carpeta>" AutoPartidaZombi lo juega, saca… |
| `VestuarioDeEscena.cs` | 17 | VestuarioDeEscena | Arma el decorado del nivel (mallas combinadas, sin choques) al entrar en la escena. |
| `MundoEnRed.cs` | 17 | IMundoEnRed | Lo que JuegoEnRed necesita de un capitulo o una arena. Capturar la hace la autoridad; Replicar la aplica un cliente, que… |
