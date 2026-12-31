# sub41 · Pantallas de carga con boxeador y transiciones (fase 3)

Rama `claude/sub41-carga`, sobre `claude/coord-total` 380a7601. Secciones 2, 5 y 6 del pedido.

## Qué había

- `LoadingScreenController`: barra, mapa del destino y ficha de "cómo se juega". La barra subía en 0,9 s y, con ficha, la pantalla
  quedaba hasta 2,2 s **o hasta que se apretara una tecla, clic o toque** (`PidioSeguir`).
- `SP.UI.Transiciones`: contrato mínimo (fundido de paneles; `CambiarDeEscena` solo avisaba y cargaba, sin fundido ni sonido).
- `SceneLoader.CargarDirecto` llamaba a `SceneManager.LoadScene` en seco.
- El panel común de victoria y derrota (`GameOutcomeController` + `PantallaDeResultado`) ya entraba con fundido pero sin sonido;
  los carteles de fin de MOBA, RTS, bandera, dominio, secuencias, zombi clásico y olas clásicas aparecían de golpe.

## Qué cambié

### A. Carga

- **Boxeador 2D** en `Assets/_Project/Scripts/UI/Carga/`, separado en tres piezas:
  - `ModeloDeBoxeo` (sin Unity): bolsa como péndulo amortiguado, pose del boxeador, contador, destello y sacudida. `EntradaDeBoxeo`
    traduce entrada → golpe. `ReglaDeCarga` decide cuánto muestra la barra y cuándo se entra.
  - `VistaDeBoxeo` (un `MaskableGraphic`): dibuja boxeador, bolsa, soporte y destello con triángulos, usando el `Lapiz` de las fichas.
    Dibujo original hecho por código, sin texturas ni material de terceros.
  - `MinijuegoDeBoxeo` (controlador): lee mouse, teclado, mando y dedos, hace sonar cada impacto y mantiene el contador.
- **Entradas**: clic (cualquier botón) = puño; cualquier tecla = patada; táctil: mitad izquierda puño, mitad derecha patada (cada dedo
  cuenta). Mando: A/X/gatillo derecho puño, B/Y/gatillo izquierdo patada. El clic que el navegador repite después de un toque se
  descarta durante 0,4 s para no contar doble.
- **Respuesta**: la bolsa se hamaca (más con la patada), estrella de destello donde pega, la bolsa se aclara, todo el dibujo tiembla
  un instante, el contador "GOLPES N" da un pulso. Sonido propio sintetizado (`SfxSintetico.BolsaPunio` / `BolsaPatada`), con el
  volumen de interfaz del jugador e `ignoreListenerPause`.
- **Barra y duración**: la barra nunca se adelanta al avance real; mínimo 2,5 s medido con reloj real; al cumplirse **entra sola**.
  Se fue `PidioSeguir` y el cartel "APRETÁ UNA TECLA PARA SEGUIR". La carga ya no lee ninguna entrada para avanzar.
- **Fichas de "cómo se juega"**: siguen, más chicas. Apaisado: boxeador a la izquierda, mapa al medio (si hay), barra a la derecha y
  las viñetas en una fila abajo. Vertical: encabezado, mapa, boxeador, viñetas y barra apilados. Sin ficha (volver al menú):
  boxeador arriba y barra abajo.
- **Navegador**: sin hilos ni esperas bloqueantes. Durante la carga con jugador se pone `Application.backgroundLoadingPriority = Low`
  (tramos de integración cortos) y se restaura al terminar. La pantalla de carga deja el cursor libre y visible: no pide captura de
  puntero, así el primer clic es solo un puñetazo.
- **Métrica**: al terminar publica `carga_tiempo` con `escena`, `segundos` y `golpes`.
- **Recorridos automáticos**: `Transiciones.Automatico` (modo batch o los argumentos de piloto que ya reconocía
  `ProgresoDeHistoria.EsAutomatico`: `-bot`, `-capturas`, `-validar`, etc.) apaga el mínimo y los fundidos de escena. Ahí la carga dura
  ~1 s (antes de la fase 3: hasta 2,2 s con ficha, porque nadie apretaba la tecla). `-cargacompleta` o `Transiciones.ForzarCompletas`
  los vuelve a encender para grabar o probar el camino del jugador.

### B. Transiciones (`SP.UI.Transiciones`)

Firmas intactas: `Aparecer`, `Desaparecer`, `CambiarDeEscena`, `Empezo`, `Inmediatas`. **Agregado, sin romper** (aviso a la sesión principal):

- `Tipo.Victoria` y `Tipo.Derrota` al final del enum (los cuatro primeros valores no cambian).
- `Resultado(panel, victoria, alTerminar = null)`: sonido de victoria o derrota + fundido del panel (panel nulo: solo sonido y aviso).
- `Entrar(panel)`: fundido de entrada sin sonido, para carteles que ya traen el suyo.
- `Automatico`, `ForzarCompletas`, `EnCambioDeEscena`, `AlfaDelVelo`, `VolumenDeInterfaz`, `Clip(tipo)`, `SonidosPedidos`, y para pruebas
  `PasoFijo` / `FundidoParaPrueba`.

Comportamiento:

- **Sonido en cada tipo**, sintetizado (`SfxSintetico.Carga.cs`): panel entra/sale, escena sale/entra, victoria, derrota. Suena con
  `ignoreListenerPause` y con el volumen de interfaz (`AudioDirector.GainFor(Ui)`). Varios paneles en el mismo instante suenan una vez.
- **`CambiarDeEscena`**: funde a negro (0,25 s, tiempo real), recién entonces carga, espera a la escena nueva y la descubre desde negro.
  El velo bloquea los clics durante el cambio. Un segundo pedido durante el fundido reemplaza al primero (un doble clic no carga dos veces).
- `SceneLoader.CargarDirecto` y la activación de la escena destino en la pantalla de carga pasan por `CambiarDeEscena`: cada cambio de
  escena del juego tiene dos fundidos (hacia la carga y hacia el destino).
- Todo con tiempo no escalado: anda con `Time.timeScale = 0`.

### Inventario de transiciones

| Transición | Dónde | Queda |
|---|---|---|
| Menú → cualquier modo, nivel o mapa (todo lo que llama a `SceneLoader.Cargar`) | menús de cada modo, `MainMenuController` | **cubierta**: fundido a negro + sonido, carga con boxeador, fundido de entrada |
| Pausa → menú; reiniciar; pasar de nivel; fin de partida → menú / reintentar / siguiente | `PauseController`, `GameOutcomeController`, HUD de zombis, olas, MOBA, RTS, secuencias, tutorial | **cubierta** (misma vía: `SceneLoader`) |
| Reintentar con [R] en catástrofes | `NivelAmbiente` | **cubierta**: antes `SceneManager.LoadScene` directo, ahora por `SceneLoader` |
| Polígono de piezas (Configuraciones > CONTENIDO) | `PoligonoDePiezas.Abrir` | **cubierta**: antes directo, ahora por `SceneLoader` |
| Victoria / derrota del panel común (campaña, niveles, libreta, horda, zombis con escuadra, olas con escuadra, bandera y dominio al cerrar) | `GameOutcomeController.ShowVictory/ShowDefeat` | **cubierta**: ya tenía fundido (`PantallaDeResultado`), se agregó el sonido |
| Fin de zombi clásico / olas clásicas | `HudZombi.Final`, `HudDeOlas.Final` | **cubierta**: fundido + sonido (`Resultado`) |
| Fin de MOBA, RTS, secuencias; carteles de bandera y dominio | `HudMoba.Final`, `RtsHud`, `SecuenciaHud.Final`, `HudDeBandera`, `DominioHud.AlTerminar` | **cubierta**: se agregó el fundido (`Entrar`); el sonido ya lo ponía cada modo |
| Fin de catástrofes (velo y cartel) | `HudAmbiente` | **cubierta**: el velo ahora entra con fundido; el sonido ya estaba |
| Victoria del tutorial | `VictoriaTutorial` | ya tenía animación y sonido: sin cambios |
| Paneles del menú principal | `MainMenuController`, `PantallaDeModos`, etc. | **de sub40**: llaman a `Aparecer`/`Desaparecer` (garantizado con timeScale 0) |
| Pausa común y pausas propias (MOBA, zombis, olas, secuencias, RTS) | `PauseController`, HUD de cada modo | **de sub42**: ídem |
| Carga aditiva de sectores | `CargadorDeEntorno` | no es un cambio de escena: sin transición a propósito |
| Herramientas automáticas que cargan con `SceneManager` directo (12 archivos) | pilotos `-secuenciaauto`, `-olasauto`, `-rtsauto`, grabadores, pruebas | sin transición a propósito; lista cerrada en `TOT-CARGA-POR-LA-CARGA` |

## Pruebas nuevas

Coherencia (`-coh TOT-CARGA`), 8 nuevas:

| ID | Qué mide |
|---|---|
| TOT-CARGA-MODELO | clic → puño, tecla → patada; el impacto llega, la bolsa se mueve y vuelve al reposo; la patada pega más; machacar 40 golpes cuenta 40 y no pasa del tope; un cuadro trabado no rompe nada |
| TOT-CARGA-ENTRADAS | clic/tecla/dedo izquierdo/dedo derecho; el toque con clic repetido no cuenta doble; la pantalla de carga ya no lee entradas para seguir |
| TOT-CARGA-REGLA | no entra antes de 2,5 s; entra sola al cumplirse; con carga lenta entra al terminar; trabada no entra; la barra no retrocede ni se adelanta y llega al final; en batch no hay mínimo |
| TOT-CARGA-DIBUJO | el dibujo no está vacío, guardia/puño/patada difieren, no se sale de su caja, el guante y el pie llegan a la bolsa |
| TOT-CARGA-RECTANGULOS | 1280x720, 960x540, 1920x1080, 844x390 y 390x844 × 7 destinos: nada fuera de pantalla, textos que entran, boxeador, viñetas, mapa, encabezado y barra sin pisarse, tamaño mínimo del boxeador y de las viñetas |
| TOT-CARGA-POR-LA-CARGA | ningún código de juego carga escenas con `SceneManager` directo fuera de una lista cerrada con motivo; el cargador y la carga usan `CambiarDeEscena`; se publica `carga_tiempo`; las escenas de los modos están en el build |
| TOT-CARGA-TRANSICIONES | firmas del contrato; con `timeScale = 0` avisa y termina; el fundido real paso a paso termina; sin tiempo escalado; sonido que ignora la pausa; cada pantalla de fin conectada |
| TOT-CARGA-SONIDOS | los 8 sonidos existen, duran entre 0,1 y 1,5 s, no son mudos y son distintos; cada tipo de transición tiene el suyo |

En Play (camino del jugador, con fundidos y mínimo forzados): `Bug841a`
(`XVFB=1 Tools/Linux/unity_cola.sh c841 -executeMethod SP.EditorTools.ChecksDeBugsPorCli.Correr -bugs Bug841a`).

## Qué medí

Todo en el contenedor (Unity 6000.6.2f1, sin GPU, Editor en modo batch; hora por `date -u` del 31/12).

- **Compila**; suite `HeadlessTestRunner.RunAll`: exit 0 (87 s).
- **Coherencia** `-coh TOT-CARGA`: 8 de 8 OK. `-coh TOT-INICIO` (las de la fase 2 que miran la pantalla de carga y sus fichas): 5 de 5 OK,
  sin tocarlas: las viñetas siguen midiendo al menos el 15 % del ancho del lienzo.
- **Jugado en Play** (`Bug841a`, exit 0), con fundidos y mínimo encendidos:
  - Menú → SC_Moba: primero funde (sigue en la escena de origen con el velo subiendo hasta 1,00), aparece la carga, 8 golpes dados =
    8 contados (cartel "GOLPES 8"), la bolsa llegó a 0,46 rad, **entró sola a los 2,50 s**, la barra llegó a 1,00 sin retroceder, quedó
    en SC_Moba con el velo en 0. Avisos: EscenaSale, EscenaEntra, EscenaSale, EscenaEntra. Métrica recibida:
    `carga_tiempo escena=SC_Moba segundos=2.5 golpes=8`.
  - SC_Moba → menú, con el pedido anidado (`CambiarDeEscena(() => SceneLoader.CargarDirecto(...))`): entró sola a los 2,51 s, sin ficha.
  - Pantalla de carga a la vista (de que aparece a que se destruye): 2,87 s y 2,86 s. Con los fundidos, un cambio de escena completo
    cuesta ~3,1 s para el jugador.
  - **Cuadro más largo durante la carga: 12 ms y 14 ms** (Editor en Linux, SC_Moba y menú). Es la única medida de "no se congela" que
    tengo; no es el navegador.
  - Con `Time.timeScale = 0`: `Aparecer` terminó en 0,22 s reales pasando por alfa intermedio; `Desaparecer` terminó y apagó el panel.
- **Recorrido de tutoriales** (`JugarTutoriales.Jugar -tutsolo moba,rts,bandera,moto,lancha,artillero,vias,temporal,bestiario,poligono`):
  64 pasos OK, 0 fallas, 257 s.
- **Campaña** (`JugarCampana.Correr -historiaauto`): 12 capítulos, `fallas=0`, final `final_nadie`, exit 0, 1787 s (30 min; el
  capítulo de dominio necesitó 4 intentos de 6; el encargo hablaba de 20 min y no sé si esos reintentos son habituales).
- `Bug130` (prueba vieja del mapa en la carga): OK en los tres destinos; informa 1 error de consola que no identifiqué (ver abajo).
- **Capturas** en `Docs/FASE_TOTAL/sub/sub41_capturas/`: 25 PNG (campaña, MOBA, zombis, RTS y vuelta al menú × 1280x720, 960x540,
  1920x1080, 844x390 táctil y 390x844 táctil), sacadas con `CapturasDeCarga` (dibuja el lienzo de SC_Loading en una textura de ese tamaño).
- **Piloto del ejecutable** (build de Linux en un clon aparte, 6812 s de build; `PILOTO_EXTRA=-cargacompleta Tools/Linux/piloto.sh zolas 45`):
  entró por el menú, cargó SC_ZombiOlas_Estacion y jugó hasta la ola 2, `LISTO zolas`, sin excepciones en el registro. En el video:
  menú → negro → carga con boxeador, ficha de zombis y barra subiendo (20 %, 42 %, 64 %, 85 %) → negro → partida. Del pedido de carga
  (3,17 s) a la escena lista (8,83 s) pasaron **5,7 s** con fundidos y mínimo encendidos. Hoja de cuadros en
  `sub41_capturas/piloto_zolas_carga.jpg` y un cuadro entero en `piloto_zolas_carga_960x540.png`. El piloto no pega (GOLPES 0).
  En el audio grabado el volumen medio sube en los dos fundidos (−27 y −28 dB contra −35 dB del menú y −39 dB durante la carga):
  coincide con los sonidos de transición, pero con la música de fondo no alcanza para afirmarlo.

## Lo que no está bien o no se sabe

- **No probado en navegador (WebGL) ni en un celular real.** El código no usa hilos ni esperas bloqueantes y el táctil lee
  `Touchscreen`, pero cuánto se traba la animación mientras el navegador integra la escena no lo medí: los 12–14 ms son del Editor.
  `backgroundLoadingPriority = Low` debería acortar los tirones a costa de una carga algo más larga; es una suposición razonable, no un dato.
- **No oí ningún sonido.** En modo batch los sonidos nuevos no se reproducen (se cuentan, no suenan) y del ejecutable solo tengo la
  medida de volumen de arriba. El puño y la patada no sonaron en ninguna corrida (el piloto no pega). Lo comprobado es que los 8 clips existen, no son mudos y son distintos. El volumen relativo contra la música y contra el
  himno de victoria de los niveles 1 y 2 (que ya sonaba antes del panel) hay que escucharlo: puede quedar encimado o fuerte.
- **Las 25 capturas por tamaño no son del juego corriendo**: son el lienzo real de SC_Loading dibujado fuera de Play. Del juego
  corriendo solo hay el video del piloto a 960x540 (sin golpes). `ScreenCapture` no escribe archivo en el Editor de este contenedor,
  así que no hay foto de la prueba jugada `Bug841a` ni del boxeador pegando en vivo.
- **Los recorridos automáticos no pasan por el camino del jugador**: en batch no hay mínimo ni fundido de escena, a propósito. El camino
  completo solo lo ejercita `Bug841a` (menú → MOBA → menú). No jugué con fundidos cada modo ni cada pantalla de fin: que los carteles de
  MOBA, RTS, bandera, dominio, secuencias, zombi clásico y olas entren con fundido está conectado y compilado, **no visto en pantalla**.
- **Reintentar con [R] en catástrofes** ahora pasa por la carga y por el interceptor de la historia. Por lectura debería retomar el
  capítulo igual que antes (misma escena = reintento), pero no lo jugué.
- `Bug130` informa "errores de consola: 1" y no encontré cuál es en el registro (no hay excepción ni `LogError` con pila). `Bug841a`,
  que carga por el mismo camino, no informa ninguno. No verifiqué si ese error ya estaba antes de mi cambio.
- La campaña y los tutoriales no ejercitan los fundidos ni el mínimo (corren en batch). Con `-cargacompleta` solo corrí un piloto (zolas).
- La carga completa le suma ~2,5 s a cada cambio de escena de un piloto que la encienda; sin ese argumento los pilotos no cambian.
- Durante el fundido a negro (0,25 s) el juego de atrás sigue corriendo y los clics quedan bloqueados por el velo; si la partida estaba
  en pausa sigue en pausa. No encontré un caso que se rompa, pero es un cuarto de segundo nuevo entre el clic y la carga.
- El contador de golpes no se guarda ni tiene récord: solo viaja en la métrica.
- El mapa del nivel queda chico en celular vertical (390x844): entra y no se pisa con nada, pero los rótulos del mapa casi no se leen.
- En el dibujo el boxeador es un muñeco plano de formas simples; cumple (original, por código) pero no es arte terminado.
- No hice el build de navegador ni toqué `Tools/Web/ajustar_web.py`.

## Avisos para la sesión principal

- ID nuevos de coherencia (8): TOT-CARGA-DIBUJO, TOT-CARGA-ENTRADAS, TOT-CARGA-MODELO, TOT-CARGA-POR-LA-CARGA, TOT-CARGA-RECTANGULOS,
  TOT-CARGA-REGLA, TOT-CARGA-SONIDOS, TOT-CARGA-TRANSICIONES. No edité `linea_base.tsv`.
- Agregados al contrato `Transiciones` (sin cambiar firmas): `Tipo.Victoria`, `Tipo.Derrota`, `Resultado`, `Entrar`, `Automatico`,
  `ForzarCompletas`, `-cargacompleta`.
- sub40 y sub42: si un menú o la pausa cargan una escena, que sigan llamando a `SceneLoader.Cargar` (ya funde). Si llaman a
  `Transiciones.CambiarDeEscena(() => SceneLoader.Cargar(x))` también anda (pedido anidado probado).
- `TOT-CARGA-POR-LA-CARGA` falla si alguien agrega un `SceneManager.LoadScene` directo en código de juego: tiene que ir por `SceneLoader`
  o sumarse a la lista con su motivo.
- Toqué una línea en archivos de otros modos para conectar el fin de partida: `HudZombi`, `HudDeOlas`, `HudMoba`, `RtsHud`,
  `SecuenciaHud`, `HudDeBandera`, `DominioHud`, `HudAmbiente`, `NivelAmbiente`, `PoligonoDePiezas`, `GameOutcomeController`. Si sub43
  toca los mismos métodos de fin puede haber conflicto de unión (son líneas sueltas).
