using UnityEngine;
using UnityEngine.UI;
using SP.Core;

namespace SP.Presentation
{
    // Menú de inicio: [Jugar] carga la escena de gameplay, [Salir] cierra
    // el juego (o sale de Play mode si esto corre en el Editor).
    public class MainMenuController : MonoBehaviour
    {
        // button.onClick.AddListener(...) hecho en un script de Editor
        // (al armar la escena, fuera de Play mode) NO sobrevive a Play
        // mode: UnityEvent solo conserva los listeners "persistentes"
        // (los cargados a mano en el Inspector), no los agregados por
        // código estando en Edit mode. Por eso la conexión real pasa acá,
        // en Awake, que sí corre durante Play mode.
        public static MainMenuController Activo { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarActivo() => Activo = null;

        void Awake()
        {
            Activo = this;
            // El cartel contextual ("MANTEN [E]...") sobrevive al cambio de escena: en el menu quedaba pegado el de la partida anterior.
            if (Application.isPlaying) InteractHintView.Mostrar(null);   // fuera de Play (capturas del Editor) no hay cartel que limpiar
            var canvasRoot = transform.parent;
            if (canvasRoot == null) return;
            SP.UI.UiKit.EscaladoSeguro(canvasRoot.GetComponent<UnityEngine.UI.CanvasScaler>());
            var playBtn = canvasRoot.Find("PlayButton")?.GetComponent<Button>();
            var tutorialBtn = canvasRoot.Find("TutorialButton")?.GetComponent<Button>();
            var exitBtn = canvasRoot.Find("ExitButton")?.GetComponent<Button>();
            if (tutorialBtn != null) { tutorialBtn.onClick.AddListener(OnTutorialClicked); SP.UI.ButtonSfx.Attach(tutorialBtn); }
            if (playBtn != null) { playBtn.onClick.AddListener(OnPlayClicked); SP.UI.ButtonSfx.Attach(playBtn); }
            if (exitBtn != null) { exitBtn.onClick.AddListener(OnExitClicked); SP.UI.ButtonSfx.Attach(exitBtn); }
            botonJugar = playBtn;
            PrepararContinuar(canvasRoot, playBtn, tutorialBtn, exitBtn);
            PrepararConfiguraciones(canvasRoot, exitBtn);
            OrdenarColumna(canvasRoot, botonContinuar, playBtn, tutorialBtn, botonConfiguraciones, exitBtn);
            PrepararTutorialCompleto(canvasRoot, tutorialBtn);
            PrepararModoZombi(canvasRoot, playBtn);
            var mobaBtn = SP.Moba.MenuMoba.Agregar(canvasRoot, playBtn);
            var ambienteBtn = SP.Ambiente.MenuDeTemporal.Colocar(canvasRoot, playBtn);
            var rtsBtn = SP.Rts.MenuRts.Agregar(canvasRoot, playBtn);
            botonModos = SP.UI.Modos.PantallaDeModos.Instalar(this, canvasRoot, playBtn, mobaBtn, ambienteBtn, rtsBtn);   // MODOS junta las entradas de cada modo
            SP.UI.CreditosDeMenu.Agregar(canvasRoot, playBtn);
            foreach (Transform hijo in canvasRoot)
                if (hijo.name == "Consejo") Legible(hijo, 17, new Color(0.82f, 0.86f, 0.93f));
                else if (hijo.name == "Subtitulo") Legible(hijo, 19, new Color(0.80f, 0.87f, 0.98f));
                else if (hijo.name == "Version") Legible(hijo, 14, new Color(0.65f, 0.70f, 0.80f));
            // [sub39] Pantalla inicial con todo: reparte los botones y agrega un acceso con miniatura a cada modo (apaisado y vertical).
            Inicio = SP.UI.Inicio.PantallaInicial.Instalar(this, canvasRoot, botonContinuar, playBtn, tutorialBtn, botonTutorialCompleto, botonConfiguraciones, exitBtn, botonModos);

            confirmExitPanel = canvasRoot.Find("ConfirmExitPanel")?.gameObject;
            if (confirmExitPanel != null)
            {
                var noBtn = confirmExitPanel.transform.Find("NoButton")?.GetComponent<Button>();
                var yesBtn = confirmExitPanel.transform.Find("YesButton")?.GetComponent<Button>();
                if (noBtn != null) { noBtn.onClick.AddListener(OnConfirmExitNo); SP.UI.ButtonSfx.Attach(noBtn); }
                if (yesBtn != null) { yesBtn.onClick.AddListener(OnConfirmExitYes); SP.UI.ButtonSfx.Attach(yesBtn); }
            }
        }

        GameObject confirmExitPanel;
        Button botonModos;
        public Button BotonModos => botonModos;
        public SP.UI.Inicio.PantallaInicial Inicio { get; private set; }
        public SP.UI.Inicio.PreguntaDeTutorial Pregunta { get; private set; }
        Button botonJugar, primeraDificultad, primerAjusteDeDominio, botonAceptar;
        readonly Button[] botonDeNivel = new Button[Tarjetas.Length];

        static void Legible(Transform nodo, int tam, Color color)
        {
            var t = nodo.GetComponent<Text>();
            if (t == null) return;
            t.fontSize = tam; t.color = color;
            var sombra = t.GetComponent<Shadow>();
            if (sombra == null) sombra = t.gameObject.AddComponent<Shadow>();
            sombra.effectColor = new Color(0f, 0f, 0f, 0.85f);
        }

        // ------------------------------------------------------------------
        // P10 (#120): CONTINUAR. Aparece solo si hay una partida guardada valida de la Operacion (si el archivo esta roto o es de otra version
        // no aparece y el aviso queda en el log). Se crea en runtime clonando JUGAR y se reacomoda la columna de botones.
        // ------------------------------------------------------------------
        Button botonContinuar;
        public Button BotonContinuar => botonContinuar;

        void PrepararContinuar(Transform raiz, Button jugar, Button tutorial, Button salir)
        {
            if (jugar == null || !PartidaGuardada.HayPartida()) return;
            var info = PartidaGuardada.UltimaInfo();
            var go = Instantiate(jugar.gameObject, raiz);
            go.name = "ContinueButton";
            go.GetComponent<Image>().color = new Color(0.9f, 0.62f, 0.2f);
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null)
            {
                // Dos textos: el titulo del boton (un poco hacia arriba) y, debajo, "OBJETIVO n/6 · fecha" en chico (con una sola Text de dos
                // lineas el renglon chico quedaba recortado).
                t.text = "CONTINUAR";
                t.rectTransform.offsetMin = new Vector2(t.rectTransform.offsetMin.x, t.rectTransform.offsetMin.y + 14f);
                var subGO = new GameObject("Detalle", typeof(RectTransform), typeof(Text));
                subGO.transform.SetParent(t.transform.parent, false);
                var sub = subGO.GetComponent<Text>();
                sub.font = t.font; sub.fontSize = 13; sub.fontStyle = FontStyle.Bold; sub.alignment = TextAnchor.LowerCenter; sub.raycastTarget = false;
                sub.color = new Color(1f, 0.96f, 0.85f, 0.95f); sub.text = info.Texto;
                sub.horizontalOverflow = HorizontalWrapMode.Overflow; sub.verticalOverflow = VerticalWrapMode.Overflow;
                var srt = sub.rectTransform; srt.anchorMin = Vector2.zero; srt.anchorMax = Vector2.one; srt.offsetMin = new Vector2(0f, 5f); srt.offsetMax = Vector2.zero;
            }
            botonContinuar = go.GetComponent<Button>();
            botonContinuar.onClick.RemoveAllListeners();
            botonContinuar.onClick.AddListener(OnContinuarClicked);
            SP.UI.ButtonSfx.Attach(botonContinuar);
            // La columna se ordena en OrdenarColumna (CONTINUAR, JUGAR, TUTORIAL, CONFIGURACIONES, SALIR).
        }

        // PM2: CONFIGURACIONES en el menu principal. Abre el MISMO panel que la pausa (PauseController en modo menu: sin PausePanel).
        Button botonConfiguraciones;
        PauseController controladorDeAjustes;
        public Button BotonConfiguraciones => botonConfiguraciones;

        void PrepararConfiguraciones(Transform raiz, Button salir)
        {
            if (salir == null) return;
            var go = Instantiate(salir.gameObject, raiz);
            go.name = "SettingsButton";
            go.GetComponent<Image>().color = new Color(0.3f, 0.45f, 0.7f);
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = "CONFIGURACIONES"; t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.resizeTextMaxSize = 21; }
            botonConfiguraciones = go.GetComponent<Button>();
            botonConfiguraciones.onClick.RemoveAllListeners();
            botonConfiguraciones.onClick.AddListener(OnConfiguracionesClicked);
            SP.UI.ButtonSfx.Attach(botonConfiguraciones);
        }

        public void OnConfiguracionesClicked()
        {
            if (controladorDeAjustes == null) controladorDeAjustes = PauseController.Activo;
            if (controladorDeAjustes == null && transform.parent != null) controladorDeAjustes = transform.parent.GetComponentInChildren<PauseController>(true);
            if (controladorDeAjustes != null) controladorDeAjustes.OnSettingsClicked();
        }

        // Jerarquia: la accion principal (CONTINUAR si hay partida, si no JUGAR) es la mas alta y la unica verde; el resto son
        // botones neutros mas bajos y SALIR queda apagado al final. La columna no pasa del consejo de abajo.
        void OrdenarColumna(Transform raiz, params Button[] botones)
        {
            const float Aire = 8f;
            Button principal = null;
            foreach (var b in botones) if (b != null) { principal = b; break; }
            if (principal == null) return;
            float y = 98f, abajo = y;
            for (int i = 0; i < botones.Length; i++)
            {
                var b = botones[i];
                if (b == null) continue;
                bool esSalir = i == botones.Length - 1, grande = b == principal || i == 1;
                float alto = grande ? 58f : esSalir ? 40f : 46f, ancho = b == principal ? 300f : 270f;
                var rt = (RectTransform)b.transform;
                rt.sizeDelta = new Vector2(ancho, alto);
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y - alto * 0.5f);
                y -= alto + Aire;
                abajo = y + Aire;
                var img = b.GetComponent<Image>();
                img.color = b == principal ? SP.UI.UiKit.Primario : esSalir ? new Color(0.34f, 0.17f, 0.17f, 0.9f) : SP.UI.UiKit.Neutro;
                var t = b.GetComponentInChildren<Text>(true);
                if (t != null)
                {
                    t.resizeTextForBestFit = true; t.resizeTextMinSize = 12;
                    t.resizeTextMaxSize = t.fontSize = b == principal ? 28 : grande ? 25 : 20;
                }
            }
            var panel = raiz.Find("PanelBotones") as RectTransform;
            if (panel != null)
            {
                panel.sizeDelta = new Vector2(324f, 98f - abajo + 24f);
                panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, (98f + abajo) * 0.5f);
                var img = panel.GetComponent<Image>();
                img.color = SP.UI.UiKit.PlacaSuave; SP.UI.UiKit.Redondear(img);
            }
            SP.UI.UiKit.Elegir(principal);
        }

        // R17 2.13: TUTORIAL abre el simple (11 pasos); este boton chico, pegado a la derecha de TUTORIAL, abre el completo.
        Button botonTutorialCompleto;
        public Button BotonTutorialCompleto => botonTutorialCompleto;

        void PrepararTutorialCompleto(Transform raiz, Button tutorial)
        {
            if (tutorial == null) return;
            var go = Instantiate(tutorial.gameObject, raiz);
            go.name = "TutorialCompletoButton";
            var rt = (RectTransform)go.transform;
            var rtT = (RectTransform)tutorial.transform;
            float ancho = 132f, alto = rtT.sizeDelta.y;
            rt.sizeDelta = new Vector2(ancho, alto);
            rt.anchoredPosition = rtT.anchoredPosition + new Vector2(rtT.sizeDelta.x * 0.5f + ancho * 0.5f + 12f, 0f);
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = "TUTORIAL COMPLETO"; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = 16; }
            var img = go.GetComponent<Image>();
            if (img != null) img.color = new Color(0.17f, 0.21f, 0.29f, 0.95f);
            botonTutorialCompleto = go.GetComponent<Button>();
            botonTutorialCompleto.onClick.RemoveAllListeners();
            botonTutorialCompleto.onClick.AddListener(OnTutorialCompletoClicked);
            SP.UI.ButtonSfx.Attach(botonTutorialCompleto);
        }

        // Fase zombis: boton aparte a la derecha de JUGAR. No toca el selector de niveles ni el progreso de la campana.
        Button botonZombi;
        public Button BotonZombi => botonZombi;
        public Button BotonJugar => botonJugar;

        void PrepararModoZombi(Transform raiz, Button jugar)
        {
            if (jugar == null) return;
            var go = Instantiate(jugar.gameObject, raiz);
            go.name = "ZombiButton";
            var rt = (RectTransform)go.transform;
            var rtJ = (RectTransform)jugar.transform;
            float ancho = 150f;
            rt.sizeDelta = new Vector2(ancho, rtJ.sizeDelta.y);
            rt.anchoredPosition = rtJ.anchoredPosition + new Vector2(rtJ.sizeDelta.x * 0.5f + ancho * 0.5f + 12f, 0f);
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = SP.Zombis.HistoriaSalNegra.Titulo + "\nZOMBIS"; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = 17; }
            var img = go.GetComponent<Image>();
            if (img != null) img.color = new Color(0.36f, 0.16f, 0.14f, 0.95f);
            botonZombi = go.GetComponent<Button>();
            botonZombi.onClick.RemoveAllListeners();
            botonZombi.onClick.AddListener(OnZombiClicked);
            SP.UI.ButtonSfx.Attach(botonZombi);
        }

        GameObject panelZombi;

        public void OnZombiClicked()
        {
            if (actionTaken || panelZombi != null) return;
            panelZombi = SP.Zombis.MenuZombi.Abrir(botonZombi.transform.parent, botonZombi, (capitulo, continuar) =>
            {
                if (actionTaken) return;
                actionTaken = true;
                GameLog.Line("Se selecciono el modo zombi: capitulo " + capitulo);
                SP.Zombis.GuardadoZombi.Continuando = continuar;
                SceneLoader.Cargar(SP.Zombis.ModoZombi.Escena(capitulo));
            }, () => panelZombi = null);
        }

        static void Colocar(Button b, float y)
        {
            if (b == null) return;
            var rt = (RectTransform)b.transform;
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y);
        }

        public void OnContinuarClicked()
        {
            if (actionTaken) return;
            actionTaken = true;
            GameLog.Line("Se selecciono continuar la partida guardada");
            if (!PartidaGuardada.Continuar()) actionTaken = false;
        }

        void Start() => GameLog.Line("Pantalla de menu cargada");


        // Un doble click en Jugar (pasa seguido: el segundo click del
        // mouse cae antes de que la escena termine de cambiar) disparaba
        // "Se selecciono iniciar partida" dos veces en el log por una
        // sola intención del jugador.
        bool actionTaken;

        public void OnPlayClicked()
        {
            if (actionTaken) return;
            // [sub39] JUGAR pregunta primero "¿Querés jugar el tutorial?": SÍ carga el tutorial y NO abre los modos con sus miniaturas
            // (la campaña y su "ELEGÍ EL NIVEL" quedan dentro de MODOS > CAMPAÑA). Sin lienzo (pruebas sueltas) va directo a los niveles.
            var raiz = transform.parent;
            if (raiz == null) { MostrarNiveles(); return; }
            if (Pregunta != null) return;
            Pregunta = SP.UI.Inicio.PreguntaDeTutorial.Abrir(raiz, OnTutorialClicked, () => AbrirModos(),
                () => SP.UI.UiKit.Elegir(botonContinuar != null ? botonContinuar : botonJugar), ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdTutorial));
        }

        public SP.UI.Modos.PantallaDeModos AbrirModos()
        {
            if (actionTaken || transform.parent == null) return null;
            return SP.UI.Modos.PantallaDeModos.Abrir(this, transform.parent, botonJugar);
        }

        // ------------------------------------------------------------------
        // Selector de niveles (grid de 2x2). Tutorial y Nivel 1 juegan; Nivel 2 y 3 estan "desactivados": se ven apagados y al hacerles click
        // sale un cartel de "en desarrollo" (por eso NO usan Button.interactable=false, que ignora el click).
        // ------------------------------------------------------------------
        GameObject panelNiveles, popupEnDesarrollo;
        public GameObject PanelNiveles => panelNiveles;
        public GameObject PopupEnDesarrollo => popupEnDesarrollo;
        public string UltimoNivelPedido { get; private set; }

        // 2026-12-15 (#51): tarjeta 1 = TUTORIAL (no es un nivel), tarjeta 2 = NIVEL 1 (Strategic Point, mision clasica), 3 = NIVEL 2 (Operacion Cuartel).
        // Fase Coherencia (P1.1, P4.9): 8 tarjetas en 2 paginas de 2x2. N3 se abre al ganar la Operacion, N4 al ganar N3 y N5 al ganar
        // N4; DOMINIO siempre esta abierto y -nivelesdev abre todo. El nivel viejo (MostrarDificultad) es la tarjeta 2.
        sealed class Tarjeta
        {
            public string Nombre, Pedido, Titulo, Descripcion, Escena;   // Escena: solo las nuevas (null = reservada o de la campana actual)
            public bool Disponible;
            public int IdDeProgreso = -1;   // ProgresoDeNiveles (-1 = sin progreso)
            public int Requiere = -1;       // id que hay que completar para abrirla (-1 = abierta)
            public string NombreRequerido;  // tarjeta que la abre, para el cartel
            public Color Color;
        }

        public const string EscenaDeBruma = "SC_DominioBruma";
        string escenaDeDominio = "SC_Dominio";

        // UNICA tabla del selector. Cada ola pone Disponible = true en las suyas.
        static readonly Tarjeta[] Tarjetas =
        {
            new Tarjeta { Nombre = "TUTORIAL", Pedido = "Tutorial", Titulo = "ENTRENAMIENTO", Disponible = true, IdDeProgreso = ProgresoDeNiveles.IdTutorial, Color = new Color(0.2f, 0.45f, 0.62f),
                Descripcion = "Aprendé a jugar: moverte, disparar, ordenes a tu escuadra, el tanque y la vista tactica." },
            new Tarjeta { Nombre = "NIVEL 1", Pedido = "Nivel 1", Titulo = "STRATEGIC POINT", Disponible = true, IdDeProgreso = ProgresoDeNiveles.IdNivel1, Color = new Color(0.25f, 0.45f, 0.28f),
                Descripcion = "Rescate: infiltrate hasta la plaza, resistí las oleadas, sacá al civil y escapá en el helicoptero. Elegís la dificultad." },
            new Tarjeta { Nombre = "NIVEL 2", Pedido = "Nivel 2", Titulo = "OPERACION CUARTEL", Disponible = true, IdDeProgreso = ProgresoDeNiveles.IdOperacion, Color = new Color(0.62f, 0.33f, 0.16f),
                Descripcion = "Infiltrate en un cuartel, abrí 3 puestos de control, hackeá el centro de datos, huí en el tanque y resistí hasta el helicoptero." },
            new Tarjeta { Nombre = "NIVEL 3", Pedido = "Nivel 3", Titulo = "PUENTE CORTADO", Escena = "SC_Nivel3", Disponible = true, IdDeProgreso = ProgresoDeNiveles.IdNivel3, Requiere = ProgresoDeNiveles.IdOperacion, NombreRequerido = "NIVEL 2", Color = new Color(0.22f, 0.36f, 0.3f),
                Descripcion = "Un valle bajo la lluvia y un puente que hay que cruzar." },
            new Tarjeta { Nombre = "NIVEL 4", Pedido = "Nivel 4", Titulo = "REFINERIA EN LLAMAS", Escena = "SC_Nivel4", Disponible = true, IdDeProgreso = ProgresoDeNiveles.IdNivel4, Requiere = ProgresoDeNiveles.IdNivel3, NombreRequerido = "NIVEL 3", Color = new Color(0.55f, 0.27f, 0.14f),
                Descripcion = "Fuego de gas, vapor y ceniza entre los tanques de la refineria." },
            new Tarjeta { Nombre = "NIVEL 5", Pedido = "Nivel 5", Titulo = "LA ANTENA", Escena = "SC_Nivel5", Disponible = true, IdDeProgreso = ProgresoDeNiveles.IdNivel5, Requiere = ProgresoDeNiveles.IdNivel4, NombreRequerido = "NIVEL 4", Color = new Color(0.2f, 0.3f, 0.45f),
                Descripcion = "Tomá la antena del enemigo." },
            new Tarjeta { Nombre = "DOMINIO", Pedido = "Dominio", Titulo = "CAPTURA DE PUESTOS", Escena = "SC_Dominio", Disponible = true, IdDeProgreso = ProgresoDeNiveles.IdDominio, Color = new Color(0.45f, 0.3f, 0.5f),
                Descripcion = "Tomá banderas, comprá unidades y lideralas." },
            new Tarjeta { Nombre = "DOMINIO II", Pedido = "Ciudadela Bruma", Titulo = "CIUDADELA BRUMA", Escena = EscenaDeBruma, Disponible = true, IdDeProgreso = ProgresoDeNiveles.IdBruma, Color = new Color(0.36f, 0.5f, 0.55f),
                Descripcion = "Capturá banderas entre colinas, un rio con puentes y un pueblo." },
            new Tarjeta { Nombre = "BANDERA", Pedido = "Bandera", Titulo = "CAPTURA LA BANDERA", Escena = SP.Estandarte.AjustesDeBandera.EscenaDeRio, Disponible = true, IdDeProgreso = SP.Estandarte.AjustesDeBandera.IdDeProgreso, Color = new Color(0.55f, 0.42f, 0.16f),
                Descripcion = "Robá su bandera y traela a tu base. Rondas, refuerzos y dos mapas." },
        };

        public const string ArgumentoNivelesDev = "-nivelesdev";
        public const int TarjetasPorPagina = 4;
        static bool NivelesDev => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), ArgumentoNivelesDev) >= 0;
        static bool Jugable(Tarjeta t) => (t.Escena != null && NivelesDev) || (t.Disponible && (t.Requiere < 0 || ProgresoDeNiveles.EstaCompleto(t.Requiere)));
        static Tarjeta TarjetaNumero(int n) => n >= 1 && n <= Tarjetas.Length ? Tarjetas[n - 1] : null;

        public static int CantidadDeTarjetas => Tarjetas.Length;
        // "NOMBRE · TITULO" de la tarjeta n (1..8) y si se puede jugar. Sin contenido: el titulo es PROXIMAMENTE. Para los checks (sin Find).
        public static string TextoDeTarjeta(int n)
        {
            var t = TarjetaNumero(n);
            return t == null ? "" : t.Nombre + " · " + (Jugable(t) || t.Disponible ? t.Titulo : "PROXIMAMENTE");
        }
        public static bool TarjetaJugable(int n) => TarjetaNumero(n) != null && Jugable(TarjetaNumero(n));

        readonly GameObject[] celdaDeNivel = new GameObject[Tarjetas.Length];
        GameObject botonPaginaAnterior, botonPaginaSiguiente;
        Text textoDePagina;
        public int PaginaDeNiveles { get; private set; }

        public void MostrarPaginaDeNiveles(int pagina)
        {
            int paginas = (Tarjetas.Length + TarjetasPorPagina - 1) / TarjetasPorPagina;
            PaginaDeNiveles = Mathf.Clamp(pagina, 0, paginas - 1);
            if (textoDePagina != null) textoDePagina.text = SP.Core.Loc.T("PAGINA") + " " + (PaginaDeNiveles + 1) + " " + SP.Core.Loc.T("DE") + " " + paginas;
            for (int i = 0; i < celdaDeNivel.Length; i++)
                if (celdaDeNivel[i] != null) celdaDeNivel[i].SetActive(i / TarjetasPorPagina == PaginaDeNiveles);
            if (botonPaginaAnterior != null) botonPaginaAnterior.SetActive(PaginaDeNiveles > 0);
            if (botonPaginaSiguiente != null) botonPaginaSiguiente.SetActive(PaginaDeNiveles < paginas - 1);
        }

        GameObject BotonDePagina(Font font, string nombre, string texto, float anclaX, int salto)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(panelNiveles.transform, false);
            go.GetComponent<Image>().color = new Color(0.2f, 0.45f, 0.62f);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(anclaX, 0.07f);
            rt.sizeDelta = new Vector2(210f, 46f);
            Texto(go.transform, font, texto, 20, new Vector2(0.5f, 0.5f), new Vector2(200f, 36f), Color.white);
            var b = go.GetComponent<Button>();
            b.onClick.AddListener(() => MostrarPaginaDeNiveles(PaginaDeNiveles + salto));
            SP.UI.ButtonSfx.Attach(b);
            return go;
        }

        public void MostrarNiveles()
        {
            var raiz = transform.parent;
            if (raiz == null) { MostrarDificultad(); return; }
            if (panelNiveles != null) { panelNiveles.SetActive(true); MostrarPaginaDeNiveles(0); RefrescarProgresoDeNiveles(); SP.UI.UiKit.Elegir(botonDeNivel[0]); return; }

            var font = SP.Presentation.FuentesBelicas.Para(0);
            panelNiveles = new GameObject("PanelNiveles", typeof(RectTransform), typeof(Image));
            panelNiveles.transform.SetParent(raiz, false);
            panelNiveles.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 1f);
            var frt = panelNiveles.GetComponent<RectTransform>();
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = frt.offsetMax = Vector2.zero;

            Texto(panelNiveles.transform, font, "ELEGÍ EL NIVEL", 34, new Vector2(0.5f, 0.935f), new Vector2(700f, 46f), Color.white);

            // El grid: GridLayoutGroup 2 columnas, celdas fijas, centrado.
            var gridGO = new GameObject("GridNiveles", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGO.transform.SetParent(panelNiveles.transform, false);
            var grt = gridGO.GetComponent<RectTransform>();
            grt.anchorMin = grt.anchorMax = new Vector2(0.5f, 0.5f);
            grt.sizeDelta = new Vector2(876f, 376f);
            grt.anchoredPosition = new Vector2(0f, -2f);
            var grid = gridGO.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(430f, 180f);
            grid.spacing = new Vector2(16f, 16f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.childAlignment = TextAnchor.MiddleCenter;

            var bloqueada = new Color(0.2f, 0.22f, 0.26f);
            for (int i = 0; i < Tarjetas.Length; i++)
            {
                int n = i + 1;
                var ficha = Tarjetas[i];
                var celda = new GameObject("Nivel" + n, typeof(RectTransform), typeof(Image), typeof(Button));
                celda.transform.SetParent(gridGO.transform, false);
                celdaDeNivel[i] = celda;
                bool ok = Jugable(ficha);
                celda.GetComponent<Image>().color = ok ? ficha.Color : bloqueada;
                var tc = new Color(1f, 1f, 1f, ok ? 1f : 0.42f);
                SP.UI.UiKit.Redondear(celda.GetComponent<Image>());
                Texto(celda.transform, font, ficha.Nombre, 32, new Vector2(0.5f, 0.83f), new Vector2(400f, 40f), tc);
                Texto(celda.transform, font, ok || ficha.Disponible ? ficha.Titulo : "PROXIMAMENTE", 20, new Vector2(0.5f, 0.64f), new Vector2(400f, 26f), ok ? new Color(1f, 0.93f, 0.6f) : new Color(1f, 1f, 1f, 0.35f));
                if (ok) Texto(celda.transform, font, ficha.Descripcion, 18, new Vector2(0.5f, 0.36f), new Vector2(392f, 66f), new Color(1f, 1f, 1f, 0.95f));
                else
                {
                    // Bloqueado = candado + la condicion para abrirlo, legible (no solo apagado).
                    var candado = new GameObject("Candado", typeof(RectTransform), typeof(Image));
                    candado.transform.SetParent(celda.transform, false);
                    var ci = candado.GetComponent<Image>(); ci.sprite = SP.UI.UiKit.Candado(); ci.color = SP.UI.UiKit.Dorado; ci.raycastTarget = false;
                    var crt2 = (RectTransform)candado.transform; crt2.anchorMin = crt2.anchorMax = new Vector2(0.5f, 0.45f); crt2.sizeDelta = new Vector2(30f, 36f);
                    Texto(celda.transform, font, ficha.Disponible ? "BLOQUEADO: GANÁ EL " + ficha.NombreRequerido : "BLOQUEADO", 18, new Vector2(0.5f, 0.23f), new Vector2(400f, 26f), SP.UI.UiKit.TextoSuave);
                }
                // R19 (punto 1, A7): estado de progreso (COMPLETADO · mm:ss / SIGUIENTE). Se guardan las referencias: al reabrir el panel
                // cacheado se repinta sin buscar por nombre (RefrescarProgresoDeNiveles).
                estadoDeNivel[i] = Texto(celda.transform, font, "", 17, new Vector2(0.5f, 0.09f), new Vector2(400f, 22f), ColorCompletado);
                var marca = new GameObject("MarcaCompletado", typeof(RectTransform), typeof(Image));
                marca.transform.SetParent(celda.transform, false);
                marcaDeNivel[i] = marca.GetComponent<Image>();
                marcaDeNivel[i].color = ColorCompletado; marcaDeNivel[i].raycastTarget = false;
                var mrt = marca.GetComponent<RectTransform>();
                mrt.anchorMin = mrt.anchorMax = new Vector2(0.5f, 0.09f); mrt.sizeDelta = new Vector2(10f, 10f);
                bordeDeNivel[i] = celda.AddComponent<Outline>();
                bordeDeNivel[i].effectColor = ColorSiguiente; bordeDeNivel[i].effectDistance = new Vector2(4f * E, 4f * E);
                var b = celda.GetComponent<Button>();
                botonDeNivel[i] = b;
                int nivelPedido = n;
                b.onClick.AddListener(() => ElegirNivel(nivelPedido));
                SP.UI.ButtonSfx.Attach(b);
            }

            var volver = new GameObject("Volver", typeof(RectTransform), typeof(Image), typeof(Button));
            volver.transform.SetParent(panelNiveles.transform, false);
            volver.GetComponent<Image>().color = new Color(0.3f, 0.3f, 0.34f);
            var vrt = volver.GetComponent<RectTransform>();
            vrt.anchorMin = vrt.anchorMax = new Vector2(0.5f, 0.07f);
            vrt.sizeDelta = new Vector2(190f, 46f);
            Texto(volver.transform, font, "VOLVER", 20, new Vector2(0.5f, 0.5f), new Vector2(180f, 36f), Color.white);
            var vb = volver.GetComponent<Button>();
            vb.onClick.AddListener(() => panelNiveles.SetActive(false));
            SP.UI.ButtonSfx.Attach(vb);
            textoDePagina = Texto(panelNiveles.transform, font, "", 16, new Vector2(0.5f, 0.872f), new Vector2(300f, 22f), SP.UI.UiKit.TextoSuave);
            botonPaginaAnterior = BotonDePagina(font, "PaginaAnterior", "< ANTERIORES", 0.24f, -1);
            botonPaginaSiguiente = BotonDePagina(font, "PaginaSiguiente", "MAS NIVELES >", 0.76f, 1);
            MostrarPaginaDeNiveles(0);
            RefrescarProgresoDeNiveles();
            SP.UI.UiKit.Elegir(botonDeNivel[0]);
        }

        // R19 (punto 1, A7): marcas de progreso en las tarjetas del selector (ProgresoDeNiveles, PlayerPrefs).
        public static readonly Color ColorCompletado = new Color(0.45f, 0.95f, 0.55f);
        public static readonly Color ColorSiguiente = new Color(1f, 0.80f, 0.20f);
        public const string TextoCompletado = "COMPLETADO", TextoSiguiente = "SIGUIENTE";
        readonly Text[] estadoDeNivel = new Text[Tarjetas.Length];
        readonly Image[] marcaDeNivel = new Image[Tarjetas.Length];
        readonly Outline[] bordeDeNivel = new Outline[Tarjetas.Length];

        // Texto de estado de la tarjeta n (1..8): "COMPLETADO · mm:ss", "SIGUIENTE" o "". Para los checks (sin Find).
        public string TextoDeEstadoDelNivel(int n) => TarjetaNumero(n) != null && estadoDeNivel[n - 1] != null ? estadoDeNivel[n - 1].text : "";
        public bool NivelResaltado(int n) => TarjetaNumero(n) != null && bordeDeNivel[n - 1] != null && bordeDeNivel[n - 1].enabled;

        public void RefrescarProgresoDeNiveles()
        {
            for (int i = 0; i < Tarjetas.Length; i++)
            {
                int id = Tarjetas[i].IdDeProgreso;
                var t = estadoDeNivel[i];
                if (t == null) continue;
                bool completo = Jugable(Tarjetas[i]) && id >= 0 && ProgresoDeNiveles.EstaCompleto(id);
                // SIGUIENTE = el que sigue en la campana: ya se gano el anterior y este todavia no.
                int previo = id == ProgresoDeNiveles.IdOperacion ? ProgresoDeNiveles.IdTutorial : Tarjetas[i].Requiere;
                bool siguiente = previo >= 0 && id >= 0 && Jugable(Tarjetas[i])
                    && ProgresoDeNiveles.EstaCompleto(previo) && !ProgresoDeNiveles.EstaCompleto(id);
                if (completo)
                {
                    float mejor = ProgresoDeNiveles.MejorTiempo(id);
                    t.text = TextoCompletado + (mejor > 0f ? " · " + ProgresoDeNiveles.Formato(mejor) : "");
                    t.color = ColorCompletado;
                }
                else if (siguiente) { t.text = TextoSiguiente; t.color = ColorSiguiente; }
                else t.text = "";
                // Dominio guarda ademas el mejor puntaje, se gane o se pierda.
                int record = id == ProgresoDeNiveles.IdDominio || id == ProgresoDeNiveles.IdBruma ? SP.Dominio.DominioDirector.MejorPuntajeDe(id) : 0;
                if (record > 0) t.text += (t.text.Length > 0 ? " · " : "") + "MEJOR " + record + " PTS";
                if (marcaDeNivel[i] != null)
                {
                    marcaDeNivel[i].enabled = completo;
                    // a la izquierda del texto (que va centrado)
                    float ancho = completo ? Mathf.Min(t.preferredWidth, t.rectTransform.sizeDelta.x) : 0f;
                    marcaDeNivel[i].rectTransform.anchoredPosition = new Vector2(-ancho * 0.5f - 12f * E, 0f);
                }
                if (bordeDeNivel[i] != null) bordeDeNivel[i].enabled = siguiente;
            }
        }

        public void ElegirNivel(int n)
        {
            if (actionTaken) return;
            // n = tarjeta (1..8): 1 = tutorial, 2 = Nivel 1 (mision clasica), 3 = Nivel 2 (Operacion Cuartel), 4..6 = Niveles 3..5, 7 = Dominio, 8 = reservada.
            var ficha = TarjetaNumero(n);
            UltimoNivelPedido = ficha != null ? ficha.Pedido : "Nivel " + (n - 1);
            if (ficha == null || !Jugable(ficha)) { MostrarEnDesarrollo(n); return; }
            if (ficha.Escena == "SC_Dominio" || ficha.Escena == EscenaDeBruma) { escenaDeDominio = ficha.Escena; MostrarAjustesDeDominio(); return; }
            if (ficha.Escena == SP.Estandarte.AjustesDeBandera.EscenaDeRio) { SP.Estandarte.PanelDeBandera.Mostrar(transform.parent); return; }
            if (n == 1) { OnTutorialClicked(); return; }   // tarjeta 1 = tutorial
            if (n == 2) { GameLog.Line("Se selecciono el nivel 1: Strategic Point (mision clasica)"); MostrarDificultad(); return; }   // 2026-12-15 (#51): SC_Gameplay, con eleccion de dificultad
            actionTaken = true;
            if (ficha.Escena != null) { GameLog.Line("Se selecciono " + ficha.Pedido + ": " + ficha.Titulo); SceneLoader.Cargar(ficha.Escena); return; }
            GameLog.Line("Se selecciono el nivel 2: Operacion Cuartel");
            SceneLoader.Cargar("SC_Operacion");
        }

        // Ventana de confirmacion: "NIVEL 3 · EN DESARROLLO" (n = tarjeta 1..8).
        public void MostrarEnDesarrollo(int n)
        {
            var raiz = transform.parent;
            if (raiz == null) return;
            var font = SP.Presentation.FuentesBelicas.Para(0);
            if (popupEnDesarrollo == null)
            {
                popupEnDesarrollo = new GameObject("PopupEnDesarrollo", typeof(RectTransform), typeof(Image));
                popupEnDesarrollo.transform.SetParent(raiz, false);
                popupEnDesarrollo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);   // vela el resto y bloquea los clicks de atras
                var prt = popupEnDesarrollo.GetComponent<RectTransform>();
                prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.offsetMin = prt.offsetMax = Vector2.zero;

                var caja = new GameObject("Caja", typeof(RectTransform), typeof(Image));
                caja.transform.SetParent(popupEnDesarrollo.transform, false);
                caja.GetComponent<Image>().color = new Color(0.12f, 0.14f, 0.18f, 1f);
                SP.UI.UiKit.Redondear(caja.GetComponent<Image>());
                var crt = caja.GetComponent<RectTransform>();
                crt.anchorMin = crt.anchorMax = new Vector2(0.5f, 0.5f);
                crt.sizeDelta = new Vector2(760f * E, 360f * E);
                var tituloGO = new GameObject("Titulo", typeof(RectTransform), typeof(Text));
                tituloGO.transform.SetParent(caja.transform, false);
                var t = tituloGO.GetComponent<Text>();
                t.font = SP.Presentation.FuentesBelicas.Para(F(40)); t.fontSize = F(40); t.fontStyle = FontStyle.Bold; t.color = new Color(1f, 0.82f, 0.3f); t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
                var trt = t.rectTransform; trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.72f); trt.anchoredPosition = Vector2.zero; trt.sizeDelta = new Vector2(700f * E, 70f * E);
                tituloGO.name = "TextoTitulo";
                tituloDelPopup = t;
                cuerpoDelPopup = Texto(caja.transform, font, "", 20, new Vector2(0.5f, 0.45f), new Vector2(680f * E, 110f * E), Color.white);
                var ok = new GameObject("Aceptar", typeof(RectTransform), typeof(Image), typeof(Button));
                ok.transform.SetParent(caja.transform, false);
                ok.GetComponent<Image>().color = new Color(0.2f, 0.45f, 0.62f);
                var ort = ok.GetComponent<RectTransform>();
                ort.anchorMin = ort.anchorMax = new Vector2(0.5f, 0.14f);
                ort.sizeDelta = new Vector2(180f, 44f);
                SP.UI.UiKit.Redondear(ok.GetComponent<Image>());
                Texto(ok.transform, font, "ENTENDIDO", 20, new Vector2(0.5f, 0.5f), new Vector2(170f, 36f), Color.white);
                var ob = ok.GetComponent<Button>();
                ob.onClick.AddListener(() => popupEnDesarrollo.SetActive(false));
                botonAceptar = ob;
                SP.UI.ButtonSfx.Attach(ob);
            }
            var ficha = TarjetaNumero(n);
            bool porProgreso = ficha != null && ficha.Disponible && ficha.NombreRequerido != null;
            if (tituloDelPopup != null) tituloDelPopup.text = (ficha != null ? ficha.Nombre : "NIVEL " + (n - 1)) + (porProgreso ? " · BLOQUEADO" : " · EN DESARROLLO");
            if (cuerpoDelPopup != null) cuerpoDelPopup.text = porProgreso ? "Ganá el " + ficha.NombreRequerido + " para desbloquearlo." : "Este nivel todavia esta en desarrollo.\nProximamente.";
            popupEnDesarrollo.transform.SetAsLastSibling();
            popupEnDesarrollo.SetActive(true);
            SP.UI.UiKit.Elegir(botonAceptar);
        }

        GameObject panelDificultad;
        Text tituloDelPopup, cuerpoDelPopup;

        // P5.9: ajustes de la partida de Dominio (cada boton recorre sus opciones).
        GameObject panelDominio;
        public GameObject PanelDeDominio => panelDominio;

        public void MostrarAjustesDeDominio()
        {
            var raiz = transform.parent;
            if (raiz == null) { IniciarDominio(); return; }
            if (panelDominio != null) { panelDominio.SetActive(true); panelDominio.transform.SetAsLastSibling(); SP.UI.UiKit.Elegir(primerAjusteDeDominio); return; }

            var font = SP.Presentation.FuentesBelicas.Para(0);
            panelDominio = new GameObject("PanelDominio", typeof(RectTransform), typeof(Image));
            panelDominio.transform.SetParent(raiz, false);
            panelDominio.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 1f);
            var frt = panelDominio.GetComponent<RectTransform>();
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = frt.offsetMax = Vector2.zero;

            Texto(panelDominio.transform, font, "DOMINIO · CAPTURA DE PUESTOS", 34, new Vector2(0.5f, 0.89f), new Vector2(860f, 46f), Color.white);
            Texto(panelDominio.transform, font, "Mas banderas, mas puntos. Gana quien llega a la meta o va arriba al final.", 19, new Vector2(0.5f, 0.81f), new Vector2(860f, 26f), SP.UI.UiKit.TextoSuave);
            Texto(panelDominio.transform, font, "Tocá una opcion para cambiarla. La dificultad cambia cuanto gana y aguanta el enemigo.", 16, new Vector2(0.5f, 0.755f), new Vector2(860f, 22f), SP.UI.UiKit.TextoSuave);

            Opcion(font, "Duracion", 0.68f, () => "DURACION: " + SP.Dominio.AjustesDePartida.Minutos + " MIN",
                () => SP.Dominio.AjustesDePartida.Minutos = SP.Dominio.AjustesDePartida.Siguiente(SP.Dominio.AjustesDePartida.Duraciones, SP.Dominio.AjustesDePartida.Minutos));
            Opcion(font, "Meta", 0.58f, () => "META: " + SP.Dominio.AjustesDePartida.Meta + " PUNTOS",
                () => SP.Dominio.AjustesDePartida.Meta = SP.Dominio.AjustesDePartida.Siguiente(SP.Dominio.AjustesDePartida.Metas, SP.Dominio.AjustesDePartida.Meta));
            Opcion(font, "Dificultad", 0.48f, () => "DIFICULTAD: " + Dificultad.Datos(SP.Dominio.AjustesDePartida.Dificultad).Nombre,
                () => SP.Dominio.AjustesDePartida.Dificultad = (NivelDificultad)(((int)SP.Dominio.AjustesDePartida.Dificultad + 1) % 3));

            Opcion(font, "Especialistas", 0.38f, () => SP.Tropa.EspecialistasDelRival.Texto, () => SP.Tropa.EspecialistasDelRival.Activos = !SP.Tropa.EspecialistasDelRival.Activos);

            BotonDeDominio(font, "Empezar", "EMPEZAR", 0.25f, SP.UI.UiKit.Primario, IniciarDominio);
            BotonDeDominio(font, "Volver", "VOLVER", 0.10f, new Color(0.3f, 0.3f, 0.34f), () => panelDominio.SetActive(false));
        }

        void Opcion(Font font, string nombre, float alto, System.Func<string> texto, System.Action cambiar)
        {
            Text etiqueta = null;
            etiqueta = BotonDeDominio(font, nombre, texto() + "   >", alto, SP.UI.UiKit.Neutro, () => { cambiar(); etiqueta.text = texto() + "   >"; });
        }

        Text BotonDeDominio(Font font, string nombre, string texto, float alto, Color color, System.Action alTocar)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(panelDominio.transform, false);
            go.GetComponent<Image>().color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, alto);
            bool empezar = nombre == "Empezar", volver = nombre == "Volver";
            rt.sizeDelta = new Vector2(volver ? 190f : 380f, empezar ? 56f : 46f);
            var t = Texto(go.transform, font, texto, empezar ? 28 : 22, new Vector2(0.5f, 0.5f), new Vector2(volver ? 180f : 370f, 40f), Color.white);
            var b = go.GetComponent<Button>();
            if (nombre == "Empezar") { primerAjusteDeDominio = b; SP.UI.UiKit.Elegir(b); }
            b.onClick.AddListener(() => alTocar());
            SP.UI.ButtonSfx.Attach(b);
            return t;
        }

        public void IniciarDominio()
        {
            if (actionTaken) return;
            actionTaken = true;
            GameLog.Line($"Se selecciono Dominio ({SP.Dominio.AjustesDePartida.Minutos} min, meta {SP.Dominio.AjustesDePartida.Meta}, {Dificultad.Datos(SP.Dominio.AjustesDePartida.Dificultad).Nombre})");
            SceneLoader.Cargar(escenaDeDominio);
        }

        // Ronda 11 (punto 4): el lienzo del menu es de 960x540 (ver MenuSceneBuilder) y este panel estaba dibujado con medidas de
        // 1920x1080: las tres tarjetas sumaban 1410 de ancho sobre 960 y se salian de la pantalla. Todo se dibuja a media escala.
        const float E = 0.5f;
        static int F(int px) => Mathf.Max(11, Mathf.RoundToInt(px * E));

        public void MostrarDificultad()
        {
            var raiz = transform.parent;
            if (raiz == null) { IniciarPartida(NivelDificultad.Facil); return; }
            if (panelDificultad != null) { panelDificultad.SetActive(true); SP.UI.UiKit.Elegir(primeraDificultad); return; }

            var font = SP.Presentation.FuentesBelicas.Para(0);
            panelDificultad = new GameObject("PanelDificultad", typeof(RectTransform), typeof(Image));
            panelDificultad.transform.SetParent(raiz, false);
            var fondo = panelDificultad.GetComponent<Image>();
            fondo.color = new Color(0.04f, 0.05f, 0.07f, 1f);   // opaco: con 0,96 se transparentaban el titulo y los botones del menu de atras
            var frt = panelDificultad.GetComponent<RectTransform>();
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = frt.offsetMax = Vector2.zero;

            Texto(panelDificultad.transform, font, "ELEGÍ LA DIFICULTAD", 34, new Vector2(0.5f, 0.89f), new Vector2(700f, 46f), Color.white);
            Texto(panelDificultad.transform, font, "Cambia la vida y el daño de los enemigos, de tu escuadra y el tuyo.", 19, new Vector2(0.5f, 0.80f), new Vector2(800f, 26f), SP.UI.UiKit.TextoSuave);

            var niveles = new[] { NivelDificultad.Facil, NivelDificultad.Medio, NivelDificultad.Dificil };
            var colores = new[] { new Color(0.2f, 0.55f, 0.35f), new Color(0.2f, 0.42f, 0.7f), new Color(0.65f, 0.22f, 0.2f) };
            for (int i = 0; i < 3; i++)
            {
                var nivel = niveles[i];
                var d = Dificultad.Datos(nivel);
                bool elegida = nivel == Dificultad.Actual;   // FACIL por defecto; despues, la ultima que elegiste
                if (elegida)
                {
                    var marco = new GameObject("Marco_" + d.Nombre, typeof(RectTransform), typeof(Image));
                    marco.transform.SetParent(panelDificultad.transform, false);
                    marco.GetComponent<Image>().color = SP.UI.UiKit.Dorado;
                    SP.UI.UiKit.Redondear(marco.GetComponent<Image>());
                    marco.GetComponent<Image>().raycastTarget = false;
                    var mrt = marco.GetComponent<RectTransform>();
                    mrt.anchorMin = mrt.anchorMax = new Vector2(0.5f, 0.45f);
                    mrt.anchoredPosition = new Vector2((i - 1) * 300f, 0f);
                    mrt.sizeDelta = new Vector2(292f, 278f);
                }
                var go = new GameObject("Dificultad_" + d.Nombre, typeof(RectTransform), typeof(Image), typeof(Button));
                go.transform.SetParent(panelDificultad.transform, false);
                go.GetComponent<Image>().color = colores[i];
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.45f);
                rt.anchoredPosition = new Vector2((i - 1) * 300f, 0f);
                rt.sizeDelta = new Vector2(284f, 270f);
                SP.UI.UiKit.Redondear(go.GetComponent<Image>());
                Texto(go.transform, font, d.Nombre, 32, new Vector2(0.5f, 0.83f), new Vector2(260f, 40f), Color.white);
                if (elegida) Texto(go.transform, font, nivel == NivelDificultad.Facil && !PlayerPrefs.HasKey("sp_dificultad_v2") ? "POR DEFECTO" : "ELEGIDA", 15, new Vector2(0.5f, 0.945f), new Vector2(240f, 20f), SP.UI.UiKit.Dorado);
                Texto(go.transform, font, Dificultad.Resumen(nivel), 17, new Vector2(0.5f, 0.54f), new Vector2(262f, 96f), Color.white, TextAnchor.MiddleLeft);
                Texto(go.transform, font, d.Frase, 17, new Vector2(0.5f, 0.17f), new Vector2(256f, 72f), new Color(1f, 1f, 1f, 0.95f));
                var b = go.GetComponent<Button>();
                if (elegida) { primeraDificultad = b; SP.UI.UiKit.Elegir(b); }
                b.onClick.AddListener(() => IniciarPartida(nivel));
                SP.UI.ButtonSfx.Attach(b);
            }

            var volver = new GameObject("Volver", typeof(RectTransform), typeof(Image), typeof(Button));
            volver.transform.SetParent(panelDificultad.transform, false);
            volver.GetComponent<Image>().color = new Color(0.3f, 0.3f, 0.34f);
            var vrt = volver.GetComponent<RectTransform>();
            vrt.anchorMin = vrt.anchorMax = new Vector2(0.5f, 0.10f);
            vrt.sizeDelta = new Vector2(190f, 46f);
            Texto(volver.transform, font, "VOLVER", 20, new Vector2(0.5f, 0.5f), new Vector2(180f, 36f), Color.white);
            var vb = volver.GetComponent<Button>();
            vb.onClick.AddListener(() => panelDificultad.SetActive(false));
            SP.UI.ButtonSfx.Attach(vb);
        }

        static Text Texto(Transform padre, Font font, string texto, int tam, Vector2 ancla, Vector2 caja, Color color, TextAnchor alinear = TextAnchor.MiddleCenter)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = SP.Presentation.FuentesBelicas.Para(tam); t.text = texto; t.fontSize = tam; t.fontStyle = FontStyle.Bold; t.color = color;
            t.alignment = alinear; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = ancla;
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = caja;
            return t;
        }

        public void IniciarPartida(NivelDificultad nivel)
        {
            if (actionTaken) return;
            actionTaken = true;
            Dificultad.Actual = nivel;
            GameLog.Line($"Se selecciono iniciar partida (dificultad {Dificultad.Datos(nivel).Nombre})");
            SceneLoader.Cargar("SC_Gameplay");
        }

        public void OnTutorialClicked()
        {
            if (actionTaken) return;
            actionTaken = true;
            GameLog.Line("Se selecciono el tutorial (simple)");
            SP.Tutorial.TutorialManager.ModoSimple = true;
            SceneLoader.Cargar("SC_Tutorial");
        }

        public void OnTutorialCompletoClicked()
        {
            if (actionTaken) return;
            actionTaken = true;
            GameLog.Line("Se selecciono el tutorial completo");
            SP.Tutorial.TutorialManager.ModoSimple = false;
            SceneLoader.Cargar("SC_Tutorial");
        }

        // Un click accidental en SALIR (pegado a JUGAR y TUTORIAL) no debe
        // cerrar la aplicacion sin aviso -- mismo motivo y mismo patron que
        // el ConfirmExitPanel de la pausa (PauseController.OnMenuClicked).
        public void OnExitClicked()
        {
            if (actionTaken) return;
            if (confirmExitPanel == null) { OnConfirmExitYes(); return; }
            if (confirmExitPanel.activeSelf) return;
            // Bug #50 (14/12): el cartel de confirmacion se dibujaba DEBAJO de los botones que se agregaron despues
            // (CONFIGURACIONES, SALIR, TUTORIAL COMPLETO) y la UI se veia solapada. Ahora el cartel pasa al frente y un velo
            // de pantalla completa (que ademas bloquea los clics a los botones de atras) lo acompana.
            var padre = confirmExitPanel.transform.parent;
            if (velo == null)
            {
                velo = new GameObject("VeloConfirmarSalida", typeof(RectTransform), typeof(Image));
                velo.transform.SetParent(padre, false);
                var vrt = (RectTransform)velo.transform;
                vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one; vrt.offsetMin = vrt.offsetMax = Vector2.zero;
                var vim = velo.GetComponent<Image>(); vim.color = new Color(0f, 0f, 0f, 0.62f); vim.raycastTarget = true;
            }
            velo.SetActive(true);
            velo.transform.SetAsLastSibling();
            confirmExitPanel.SetActive(true);
            confirmExitPanel.transform.SetAsLastSibling(); var imgPanel = confirmExitPanel.GetComponent<UnityEngine.UI.Image>(); if (imgPanel != null) { var cp = imgPanel.color; cp.a = 1f; imgPanel.color = cp; }   // bug #50: opaco, que no se vean los botones del menu a traves
            SP.UI.UiKit.Confirmar(confirmExitPanel, "¿Salir del juego?", "CANCELAR", "SALIR DEL JUEGO");
        }

        GameObject velo;

        public void OnConfirmExitNo()
        {
            if (confirmExitPanel == null || !confirmExitPanel.activeSelf) return;
            confirmExitPanel.SetActive(false);
            if (velo != null) velo.SetActive(false);
            SP.UI.UiKit.Elegir(botonContinuar != null ? botonContinuar : botonJugar);
        }

        public void OnConfirmExitYes()
        {
            if (actionTaken) return;
            actionTaken = true;
            GameLog.Line("Se selecciono salir del juego");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
