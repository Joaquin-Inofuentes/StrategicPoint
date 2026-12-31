using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Core;
using SP.UI;
using SP.Metricas;
using System.Collections.Generic;

namespace SP.Presentation
{
    // Pausa con [ESC]: congela el tiempo (Time.timeScale=0) y muestra el
    // panel de pausa, con un sub-panel de "Configuraciones" (sensibilidad
    // de mouse y volumen) navegable desde ahí mismo.
    //
    // Fase 3: es LA pausa de todo el juego (un solo sistema). Modelo: IsPaused + Pausa.UltimoMotivo; vista: los paneles de este
    // arbol (los mismos en las escenas de campana, en el menu y, por el prefab Pausa/PausaComun, en los modos que antes tenian
    // su propia ventana); control: este componente (tecla, mando, boton tactil, puntero perdido, foco perdido). Cada modo solo
    // se registra como IAnfitrionDePausa (ver Pausa.cs). Publica el evento de metricas "pausa" al abrir y al cerrar.
    public class PauseController : MonoBehaviour
    {
        GameObject pausePanel;
        GameObject settingsPanel;
        GameObject controlsPanel;
        GameObject confirmExitPanel;
        GameObject rebindPanel;
        GameOutcomeController outcome;
        SP.Player.PlayerInputDriver input;
        Text controlsListTxt;

        // Wireados desde HeadlessTestRunner para las opciones de
        // accesibilidad: tamaño de HUD y de mirilla.
        public CanvasScaler HudScaler;
        public AimUI AimUiRef;
        // Pedido explicito: "duplica los tamaños de letras de todo" -- esta
        // es la resolucion que representa el 1.00 de la barra de "Tamaño de
        // HUD" (ver mas abajo, HudScaler.referenceResolution = Base / v).
        // Bajarla a la mitad de la resolucion real de referencia (1920x1080)
        // duplica el HUD entero para CUALQUIER valor guardado de la barra,
        // sin correrle el rango ni el 1.00 de default que el jugador ya
        // conoce -- ver el mismo numero y la misma explicacion en
        // HeadlessTestRunner.BuildUI.
        static readonly Vector2 BaseReferenceResolution = new Vector2(960f, 540f);

        const string PrefVolume = "sp_volume";
        const string PrefSensitivity = "sp_sensitivity";
        const string PrefTurretSensitivity = "sp_turret_sensitivity";
        const string PrefHudScale = "sp_hud_scale";
        const string PrefCrosshairScale = "sp_crosshair_scale";
        const string PrefInvertY = "sp_invert_y";

        public bool IsPaused { get; private set; }
        // false en el menu principal: ahi este controlador solo presta CONFIGURACIONES.
        public bool TienePanelDePausa => pausePanel != null || BuscarHijo.Ruta(transform, "PausePanel") != null;
        public GameObject PanelDePausa => pausePanel;
        public GameObject PanelDeAjustes => settingsPanel;
        public GameObject PanelDeControles => controlsPanel;
        public GameObject PanelDeConfirmacion => confirmExitPanel;

        // Escala de tiempo previa a la pausa (ver ShowPause).
        float escalaPrevia = 1f;

        public void Bind(GameObject pause, GameObject settings)
        {
            pausePanel = pause;
            settingsPanel = settings;
            pausePanel.SetActive(false);
            settingsPanel.SetActive(false);
        }

        bool buttonsWired;

        // Los carteles con canvas propio (pista de interaccion, acciones en curso, mision) van en ordenes 35-40 y quedaban
        // ENCIMA de la pausa y de Configuraciones. Ademas, mientras vivian en el canvas del HUD, el slider de "Tamano de HUD"
        // (que cambia la resolucion de referencia de ESE canvas) agrandaba y corria la propia pantalla de Configuraciones bajo el
        // mouse (bug #099). Todo el arbol de la pausa pasa a un Canvas RAIZ propio ("CanvasPausa", orden 900, 960x540 fijo) que
        // el HUD no toca. Es de runtime: no se serializa en la escena.
        public const string NombreCanvasPausa = "CanvasPausa";
        // Fase 4: la pausa va por encima de TODO lo del juego (subtitulos 920, historia 1000, ayudas 3500, registro 6000).
        // Queda debajo de la lista de un desplegable (30000) y del fundido de cambio de escena (32000). Con el dialogo de
        // reporte de bug abierto (6500) vuelve abajo para no taparlo.
        public const int OrdenDeLaPausa = 29000, OrdenBajoElDialogo = 900;

        void SubirALaCapaDePausa()
        {
            if (!(transform is RectTransform)) return;
            var actual = GetComponentInParent<Canvas>();
            if (actual != null && actual.rootCanvas.gameObject.name == NombreCanvasPausa) return;   // ya esta en su canvas
            var go = new GameObject(NombreCanvasPausa, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var cv = go.GetComponent<Canvas>();
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            cv.sortingOrder = OrdenDeLaPausa;
            var cs = go.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = BaseReferenceResolution;
            SP.UI.UiKit.EscaladoSeguro(cs);
            // En la misma escena que el controlador (no en la activa, por si hay escenas aditivas).
            if (gameObject.scene.IsValid() && gameObject.scene != go.scene) UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, gameObject.scene);
            transform.SetParent(go.transform, false);
            var rt = (RectTransform)transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        // El menu principal lo pide al tocar CONFIGURACIONES: ya no puede buscarlo como hijo porque se muda a su propio canvas.
        public static PauseController Activo { get; private set; }

        void OnEnable() => Preparar();

        // El controlador prestado a algo superpuesto en una escena sin pausa (el menu) se va y devuelve el lugar al de antes.
        public void Retirar(PauseController anterior)
        {
            if (Activo == this) Activo = anterior;
            var raiz = transform.root.gameObject;
            if (Application.isPlaying) Destroy(raiz); else DestroyImmediate(raiz);
        }

        // Lo que hace OnEnable, a mano (las pruebas en modo edicion arman el arbol y lo preparan sin entrar a Play).
        public void Preparar()
        {
            Activo = this;
            SubirALaCapaDePausa();
            SP.UI.UiKit.EscaladoSeguro(HudScaler);
            if (pausePanel == null)
            {
                var t = transform.Find("PausePanel");
                if (t != null) pausePanel = t.gameObject;
            }
            if (settingsPanel == null)
            {
                var t = transform.Find("SettingsPanel");
                if (t != null) settingsPanel = t.gameObject;
            }
            if (controlsPanel == null)
            {
                var t = transform.Find("ControlsPanel");
                if (t != null) controlsPanel = t.gameObject;
            }
            if (controlsListTxt == null && controlsPanel != null)
            {
                var t = controlsPanel.transform.Find("List");
                if (t != null) controlsListTxt = t.GetComponent<Text>();
            }
            if (confirmExitPanel == null)
            {
                var t = transform.Find("ConfirmExitPanel");
                if (t != null) confirmExitPanel = t.gameObject;
            }
            // CANCELAR y SALIR se solapaban 80 pixeles: en esa franja el
            // click se lo llevaba el boton equivocado. Ver SP.UI.Diagramador.
            SP.UI.Diagramador.AcomodarConfirmarSalida(confirmExitPanel);
            if (rebindPanel == null)
            {
                var t = transform.Find("RebindPanel");
                if (t != null) rebindPanel = t.gameObject;
            }
            if (outcome == null) outcome = GameOutcomeController.Activo;
            if (input == null) input = SP.Player.PlayerInputDriver.Activo;

            // Igual que en MainMenuController: los onClick.AddListener()
            // hechos al armar la escena en el Editor no sobreviven a Play
            // mode, hay que conectarlos acá en tiempo real. Una sola vez:
            // OnEnable puede volver a correr (p.ej. tras des/activar el
            // panel) y no hay que duplicar el listener.
            if (Application.isPlaying && pausePanel != null && botonTactil == null) botonTactil = BotonDePausaTactil.Crear(this);
            if (buttonsWired) return;
            buttonsWired = true;

            // Fase 4: CONTROLES vive dentro de CONFIGURACIONES; la columna es la misma en todas las pantallas.
            var controles = pausePanel != null ? pausePanel.transform.Find("ControlsButton") : null;
            if (controles != null) controles.gameObject.SetActive(false);
            WireButton(pausePanel, "ContinueButton", OnContinueClicked);
            WireButton(pausePanel, "SettingsButton", OnSettingsClicked);
            WireButton(pausePanel, "ControlsButton", OnControlsClicked);
            WireButton(pausePanel, "MenuButton", OnMenuClicked);
            WireButton(settingsPanel, "BackButton", OnSettingsBackClicked);
            WireButton(controlsPanel, "BackButton", OnControlsBackClicked);
            WireButton(controlsPanel, "RebindButton", OnRebindClicked);
            WireButton(rebindPanel, "BackButton", OnRebindBackClicked);
            WireButton(rebindPanel, "ResetButton", OnRebindResetClicked);
            WireButton(confirmExitPanel, "YesButton", OnConfirmExitYes);
            WireButton(confirmExitPanel, "NoButton", OnConfirmExitNo);

            if (settingsPanel != null)
            {
                var volumeValueTxt = settingsPanel.transform.Find("Volumen_Value")?.GetComponent<Text>();
                var volumeSlider = settingsPanel.transform.Find("Volumen_Slider")?.GetComponent<Slider>();
                // Persistencia: sin esto, cambiar volumen o sensibilidad
                // se perdia apenas se recargaba la escena (que es
                // exactamente lo que hace Reintentar) y habia que
                // reconfigurar en cada intento.
                float savedVolume = PlayerPrefs.GetFloat(PrefVolume, 1f);
                if (volumeSlider != null)
                {
                    volumeSlider.SetValueWithoutNotify(savedVolume);
                    if (volumeValueTxt != null) volumeValueTxt.text = savedVolume.ToString("0.00");
                    volumeSlider.onValueChanged.AddListener(v =>
                    {
                        AudioDirector.SetMasterGain(v);
                        if (volumeValueTxt != null) volumeValueTxt.text = v.ToString("0.00");
                    });
                }

                // Pedido explicito: sliders de volumen por canal ademas del
                // master de arriba -- General (Ambiente/musica), VFX
                // (efectos de disparo/impacto/pisadas) y Voces (acuses de
                // orden). Usan AudioDirector.GainFor/SetGain, que ya
                // persiste en PlayerPrefs con su propia clave por canal, asi
                // que aca no hace falta una constante Pref* nueva.
                WireChannelSlider(settingsPanel, "General", SfxChannel.Ambient);
                WireChannelSlider(settingsPanel, "VFX", SfxChannel.Sfx);
                WireChannelSlider(settingsPanel, "Voces", SfxChannel.Voice);

                var sensValueTxt = settingsPanel.transform.Find("Sensibilidad de mouse_Value")?.GetComponent<Text>();
                var sensSlider = settingsPanel.transform.Find("Sensibilidad de mouse_Slider")?.GetComponent<Slider>();
                float savedSensitivity = PlayerPrefs.GetFloat(PrefSensitivity, 0.15f);
                if (input != null) input.LookSensitivity = savedSensitivity;
                if (sensSlider != null)
                {
                    sensSlider.SetValueWithoutNotify(savedSensitivity);
                    if (sensValueTxt != null) sensValueTxt.text = savedSensitivity.ToString("0.00");
                    sensSlider.onValueChanged.AddListener(v =>
                    {
                        if (input != null) input.LookSensitivity = v;
                        PlayerPrefs.SetFloat(PrefSensitivity, v);
                        if (sensValueTxt != null) sensValueTxt.text = v.ToString("0.00");
                    });
                }

                var turretValueTxt = settingsPanel.transform.Find("Sensibilidad de torreta_Value")?.GetComponent<Text>();
                var turretSlider = settingsPanel.transform.Find("Sensibilidad de torreta_Slider")?.GetComponent<Slider>();
                float savedTurretSens = PlayerPrefs.GetFloat(PrefTurretSensitivity, 0.15f);
                if (input != null) input.TurretSensitivity = savedTurretSens;
                if (turretSlider != null)
                {
                    turretSlider.SetValueWithoutNotify(savedTurretSens);
                    if (turretValueTxt != null) turretValueTxt.text = savedTurretSens.ToString("0.00");
                    turretSlider.onValueChanged.AddListener(v =>
                    {
                        if (input != null) input.TurretSensitivity = v;
                        PlayerPrefs.SetFloat(PrefTurretSensitivity, v);
                        if (turretValueTxt != null) turretValueTxt.text = v.ToString("0.00");
                    });
                }

                // Tamaño de HUD: en modo ScaleWithScreenSize, CanvasScaler
                // no expone un multiplicador directo -- la forma real de
                // agrandar/achicar toda la UI es achicar/agrandar la
                // resolucion de referencia (menos referencia = mismos
                // pixeles de diseño ocupan mas pantalla real).
                var hudValueTxt = settingsPanel.transform.Find("Tamaño de HUD_Value")?.GetComponent<Text>();
                var hudSlider = settingsPanel.transform.Find("Tamaño de HUD_Slider")?.GetComponent<Slider>();
                float savedHudScale = PlayerPrefs.GetFloat(PrefHudScale, 1f);
                if (HudScaler != null) HudScaler.referenceResolution = BaseReferenceResolution / savedHudScale;
                if (hudSlider != null)
                {
                    hudSlider.SetValueWithoutNotify(savedHudScale);
                    if (hudValueTxt != null) hudValueTxt.text = savedHudScale.ToString("0.00");
                    // Mientras se arrastra solo cambia el numero: la resolucion de referencia (que re-escala TODO el HUD) se aplica
                    // al soltar. Con teclado o mando no hay puntero apretado y se aplica en el acto.
                    hudSliderRef = hudSlider;
                    hudSlider.onValueChanged.AddListener(v =>
                    {
                        if (hudValueTxt != null) hudValueTxt.text = v.ToString("0.00");
                        var arrastre = hudSlider.GetComponent<SP.UI.SliderDeAjuste>();
                        if (arrastre != null && arrastre.Apretado) { hudPendiente = true; return; }
                        AplicarEscalaDeHud(v);
                    });
                }

                var crossValueTxt = settingsPanel.transform.Find("Tamaño de mirilla_Value")?.GetComponent<Text>();
                var crossSlider = settingsPanel.transform.Find("Tamaño de mirilla_Slider")?.GetComponent<Slider>();
                float savedCrossScale = PlayerPrefs.GetFloat(PrefCrosshairScale, 1f);
                if (AimUiRef != null) AimUiRef.SetCrosshairScale(savedCrossScale);
                if (crossSlider != null)
                {
                    crossSlider.SetValueWithoutNotify(savedCrossScale);
                    if (crossValueTxt != null) crossValueTxt.text = savedCrossScale.ToString("0.00");
                    crossSlider.onValueChanged.AddListener(v =>
                    {
                        if (AimUiRef != null) AimUiRef.SetCrosshairScale(v);
                        PlayerPrefs.SetFloat(PrefCrosshairScale, v);
                        if (crossValueTxt != null) crossValueTxt.text = v.ToString("0.00");
                    });
                }

                var invertToggle = settingsPanel.transform.Find("InvertirEjeY_Toggle")?.GetComponent<Toggle>();
                bool savedInvertY = PlayerPrefs.GetInt(PrefInvertY, 0) == 1;
                if (input != null) input.InvertLookY = savedInvertY;
                if (invertToggle != null)
                {
                    invertToggle.SetIsOnWithoutNotify(savedInvertY);
                    invertToggle.onValueChanged.AddListener(v =>
                    {
                        if (input != null) input.InvertLookY = v;
                        PlayerPrefs.SetInt(PrefInvertY, v ? 1 : 0);
                    });
                }

                // Interruptor de efectos de camara: sacudida, balanceo al
                // caminar, destellos, viñeta de velocidad y latido. Es la
                // principal causa de mareo en un FPS y hasta ahora no habia
                // forma de apagarlo sin apagar el resto del juego. El
                // estado vive en CameraFxSettings (estatico + PlayerPrefs),
                // no en un campo de componente, para que sobreviva el
                // domain reload y lo puedan consultar sistemas repartidos.
                var camFxToggle = settingsPanel.transform.Find("EfectosDeCamara_Toggle")?.GetComponent<Toggle>();
                if (camFxToggle != null)
                {
                    camFxToggle.SetIsOnWithoutNotify(SP.CameraSystem.CameraFxSettings.Enabled);
                    camFxToggle.onValueChanged.AddListener(v => SP.CameraSystem.CameraFxSettings.Enabled = v);
                }
            }
        }

        Slider hudSliderRef;
        bool hudPendiente, hudSoltadoConectado;

        void AplicarEscalaDeHud(float v)
        {
            hudPendiente = false;
            if (HudScaler != null) HudScaler.referenceResolution = BaseReferenceResolution / v;
            PlayerPrefs.SetFloat(PrefHudScale, v);
            PlayerPrefs.Save();
        }

        // Aplica el tamano de HUD pendiente (el que se dejo en el slider al soltar o al cerrar la pantalla a mitad de un arrastre).
        void AplicarHudPendiente()
        {
            if (hudPendiente && hudSliderRef != null) AplicarEscalaDeHud(hudSliderRef.value);
        }

        void ConectarSoltadoDelHud()
        {
            if (hudSoltadoConectado || hudSliderRef == null) return;
            var arrastre = hudSliderRef.GetComponent<SP.UI.SliderDeAjuste>();
            if (arrastre == null) return;   // todavia sin vestir, se conecta en la proxima apertura
            arrastre.Soltado += _ => AplicarHudPendiente();
            hudSoltadoConectado = true;
        }

        // Mismo patron que el slider de Volumen de arriba (Find por nombre
        // + SetValueWithoutNotify + onValueChanged), pero generico por
        // canal de AudioDirector en vez de tocar AudioListener.volume.
        static void WireChannelSlider(GameObject panel, string label, SfxChannel channel)
        {
            if (panel == null) return;
            var valueTxt = panel.transform.Find(label + "_Value")?.GetComponent<Text>();
            var slider = panel.transform.Find(label + "_Slider")?.GetComponent<Slider>();
            if (slider == null) return;

            float saved = AudioDirector.ChannelSetting(channel);   // PM2: el valor del canal SIN el maestro
            slider.SetValueWithoutNotify(saved);
            if (valueTxt != null) valueTxt.text = saved.ToString("0.00");
            slider.onValueChanged.AddListener(v =>
            {
                AudioDirector.SetGain(channel, v);
                if (valueTxt != null) valueTxt.text = v.ToString("0.00");
            });
        }

        static void WireButton(GameObject panel, string childName, UnityEngine.Events.UnityAction action)
        {
            if (panel == null) return;
            var t = panel.transform.Find(childName);
            var btn = t != null ? t.GetComponent<Button>() : null;
            if (btn == null) return;
            btn.onClick.AddListener(action);
            // Pedido explicito: sonido al pasar el mouse y al hacer click
            // en todos los botones -- un solo punto de union para los once
            // botones de este controlador.
            SP.UI.ButtonSfx.Attach(btn);
        }

        // 0,72 dejaba leer los carteles del juego mezclados con el menu (el titulo "SAL NEGRA / CAPITULO 1" bajo "PAUSA").
        public const float OpacidadDelVelo = 0.93f;
        Image velo;
        BotonDePausaTactil botonTactil;
        public BotonDePausaTactil BotonTactil => botonTactil;
        // Velo detras de la pausa y sus dialogos: el HUD y el mundo quedan en segundo plano y no reciben clics.
        void LateUpdate()
        {
            bool ver = IsPaused || (settingsPanel != null && settingsPanel.activeSelf) || (controlsPanel != null && controlsPanel.activeSelf);
            if (ver && velo == null) { velo = SP.UI.UiKit.Velo(transform, "VeloDePausa", OpacidadDelVelo); velo.transform.SetAsFirstSibling(); }
            if (velo != null && velo.enabled != ver) { velo.enabled = ver; velo.raycastTarget = ver; }
            AjustarOrdenDelLienzo();
            SostenerElTiempo();
            if (botonDePantalla != null) botonDePantalla.Refrescar(IsPaused && pausePanel != null && pausePanel.activeSelf);
            AjustarHudAlAnchoDeLaPantalla();
            AjustarLienzoDePausa();
            if (Application.isPlaying && Activo == this) { Vigilar(); SostenerPunteroLibre(); }
        }

        // Con la pausa abierta nadie captura el puntero: se sostiene libre cada cuadro, al final (despues de cualquier Update
        // que lo haya repuesto). Solo CONTINUAR o Esc cierran, y recien ahi se vuelve a capturar.
        public void SostenerPunteroLibre()
        {
            if (!IsPaused) return;
            if (Cursor.lockState != CursorLockMode.None || !Cursor.visible || VigiaDePausa.Capturado) VigiaDePausa.PedirCaptura(false);
        }

        // ---------------------------------------------------------------- fase 3: todo entra (celular vertical)
        // El lienzo de la pausa mide 960x540 de referencia. En un telefono parado eso deja la pausa al 40 %: en vertical la
        // referencia pasa a 540x960 (los botones se ven al 72 %) y los paneles de tamano fijo que no entran en ese ancho
        // (CONTROLES 820, reasignar 720) se achican hasta entrar. En apaisado no cambia nada.
        public static readonly Vector2 ReferenciaVertical = new Vector2(540f, 960f);
        public static Vector2 ReferenciaPara(float anchoPx, float altoPx) => anchoPx < altoPx ? ReferenciaVertical : BaseReferenceResolution;
        // El area del lienzo (en sus unidades) para una pantalla dada: la misma cuenta que CanvasScaler en modo Expand.
        public static Vector2 AreaPara(float anchoPx, float altoPx)
        {
            var r = ReferenciaPara(anchoPx, altoPx);
            float k = Mathf.Min(anchoPx / r.x, altoPx / r.y);
            return new Vector2(anchoPx / k, altoPx / k);
        }

        CanvasScaler escalaDePausa;
        void AjustarLienzoDePausa()
        {
            if (escalaDePausa == null)
            {
                var c = GetComponentInParent<Canvas>();
                if (c == null || c.rootCanvas.gameObject.name != NombreCanvasPausa) return;
                escalaDePausa = c.rootCanvas.GetComponent<CanvasScaler>();
                if (escalaDePausa == null) return;
            }
            var lienzo = escalaDePausa.GetComponent<Canvas>();
            Vector2 px = lienzo.renderingDisplaySize;
            if (px.x < 1f || px.y < 1f) return;
            var r = ReferenciaPara(px.x, px.y);
            if ((escalaDePausa.referenceResolution - r).sqrMagnitude > 0.01f) escalaDePausa.referenceResolution = r;
            AcomodarParaElArea(((RectTransform)lienzo.transform).rect.size);
        }

        // Acomoda la pausa y sus dialogos para un area de lienzo dada (lo llama el cuadro; las pruebas lo llaman con cada tamano).
        public void AcomodarParaElArea(Vector2 area)
        {
            if (area.x < 1f || area.y < 1f) return;
            bool vertical = area.x < area.y;
            Encajar(controlsPanel, area, vertical);
            Encajar(rebindPanel, area, vertical);
            Encajar(confirmExitPanel, area, vertical);
            if (pausePanel != null && pausePanel.activeSelf) OrdenarColumna(area);
            if (notaDeGuardado != null) notaDeGuardado.rectTransform.sizeDelta = new Vector2(Mathf.Min(760f, area.x * 0.94f), 30f);
        }

        void AjustarOrdenDelLienzo()
        {
            var c = GetComponentInParent<Canvas>();
            if (c == null || c.rootCanvas.gameObject.name != NombreCanvasPausa) return;
            int orden = SP.Core.SesionLog.DialogoAbierto ? OrdenBajoElDialogo : OrdenDeLaPausa;
            if (c.rootCanvas.sortingOrder != orden) c.rootCanvas.sortingOrder = orden;
        }

        // Algo puede reponer el reloj con la pausa abierta (una camara lenta que termina, una cinematica que la maneja):
        // fuera de red, mientras este abierta el juego sigue quieto y lo pedido se aplica al continuar.
        public void SostenerElTiempo()
        {
            if (!IsPaused || !congeloElTiempo || Time.timeScale == 0f) return;
            escalaPrevia = Time.timeScale;
            SP.Core.RelojDeJuego.PedirEscala(0f);
        }

        static void Encajar(GameObject panel, Vector2 area, bool vertical)
        {
            if (panel == null || !panel.activeSelf) return;
            var rt = (RectTransform)panel.transform;
            // En apaisado la escala es de quien arma el panel: solo se deshace lo que este controlador achico en vertical.
            if (!vertical) { if (encajados.Remove(panel)) rt.localScale = Vector3.one; return; }
            if (rt.sizeDelta.x < 1f || rt.sizeDelta.y < 1f) return;
            float k = Mathf.Min(1f, area.x * 0.96f / rt.sizeDelta.x, area.y * 0.96f / rt.sizeDelta.y);
            rt.localScale = new Vector3(k, k, 1f);
            encajados.Add(panel);
        }
        static readonly HashSet<GameObject> encajados = new HashSet<GameObject>();

        // La columna de la pausa, igual en todas las pantallas: titulo, las cuatro opciones fijas y debajo, mas chico y de a
        // dos, lo propio del lugar (guardar / cargar de la Operacion).
        public const float PasoDeColumna = 62f, AltoDeTitulo = 70f, AnchoDeColumna = 320f, EscalaSecundaria = 0.8f;
        public const string NombreDeReiniciar = "REINICIAR", RotuloDeVolver = "VOLVER AL MENÚ";
        static readonly string[] Fijos = { "ContinueButton", NombreDeReiniciar, "SettingsButton", "MenuButton" };
        readonly List<RectTransform> columna = new List<RectTransform>();
        readonly List<RectTransform> secundarios = new List<RectTransform>();
        void OrdenarColumna(Vector2 area)
        {
            columna.Clear(); secundarios.Clear();
            foreach (var n in Fijos)
                if (pausePanel.transform.Find(n) is RectTransform b && b.gameObject.activeSelf) columna.Add(b);
            foreach (Transform h in pausePanel.transform)
                if (h.gameObject.activeSelf && h.GetComponent<Button>() != null && System.Array.IndexOf(Fijos, h.name) < 0) secundarios.Add((RectTransform)h);
            if (columna.Count == 0) return;
            int filas = (secundarios.Count + 1) / 2;
            bool nota = notaDeGuardado != null && notaDeGuardado.gameObject.activeSelf && !string.IsNullOrEmpty(notaDeGuardado.text);
            float libre = area.y * 0.94f - AltoDeTitulo - (nota ? 34f : 0f);
            float unidades = columna.Count + filas * EscalaSecundaria + (filas > 0 ? 0.25f : 0f);
            float paso = Mathf.Min(PasoDeColumna, libre / unidades);
            float alto = Mathf.Min(56f, paso - 6f), ancho = Mathf.Min(AnchoDeColumna, area.x * 0.9f);
            float total = AltoDeTitulo + paso * unidades + (nota ? 34f : 0f), arriba = total * 0.5f;
            var titulo = BuscarHijo.Ruta(pausePanel.transform, "Title") as RectTransform;
            if (titulo != null) { titulo.anchoredPosition = new Vector2(0f, arriba - AltoDeTitulo * 0.5f); titulo.sizeDelta = new Vector2(Mathf.Min(500f, area.x * 0.9f), AltoDeTitulo - 6f); }
            float y = arriba - AltoDeTitulo;
            foreach (var b in columna) { Ubicar(b, 0f, y - paso * 0.5f, ancho, alto); y -= paso; }
            if (filas > 0) y -= paso * 0.25f;
            float medio = (ancho - 8f) * 0.5f;
            for (int i = 0; i < secundarios.Count; i++)
            {
                bool solo = i == secundarios.Count - 1 && i % 2 == 0;
                Ubicar(secundarios[i], solo ? 0f : (i % 2 == 0 ? -1f : 1f) * (medio + 8f) * 0.5f, y - paso * EscalaSecundaria * 0.5f, solo ? ancho : medio, Mathf.Max(30f, paso * EscalaSecundaria - 4f));
                if (i % 2 == 1) y -= paso * EscalaSecundaria;
            }
            if (secundarios.Count % 2 == 1) y -= paso * EscalaSecundaria;
            if (nota) notaDeGuardado.rectTransform.anchoredPosition = new Vector2(0f, y - 17f);
        }

        static void Ubicar(RectTransform b, float x, float y, float ancho, float alto)
        {
            b.anchorMin = b.anchorMax = b.pivot = new Vector2(0.5f, 0.5f);
            b.sizeDelta = new Vector2(ancho, alto);
            b.anchoredPosition = new Vector2(x, y);
        }

        // ---------------------------------------------------------------- fase 3: pausar sin tecla (puntero o foco perdidos)
        bool capturadoAntes, tuvoFoco;
        // Las escenas con PlayerInputDriver no tienen anfitrion: el propio jugador dice si quiere el puntero capturado.
        public bool JuegoQuiereElPuntero => Pausa.Anfitrion != null ? Pausa.Anfitrion.QuiereElPuntero : input != null && input.QuiereElPuntero;

        // Hay una partida en curso que se puede pausar ahora (para el boton tactil y para las pausas automaticas).
        public bool PuedeAbrirse
        {
            get
            {
                if (pausePanel == null || IsPaused) return false;
                if (SP.Core.SesionLog.DialogoAbierto) return false;
                var anf = Pausa.Anfitrion;
                if (!(anf is IAnfitrionSuperpuesto) && PantallaDelJuegoEncima) return false;
                return anf != null ? anf.PuedePausar : input != null;
            }
        }

        // Se llama al final de cada cuadro: para entonces, si el juego solto el puntero a proposito (menu, muerte, fin de
        // partida, vista tactica), su estado ya dice que no lo quiere y no se pausa.
        void Vigilar()
        {
            bool real = VigiaDePausa.JugadorReal;
            bool capturado = real && VigiaDePausa.Capturado;
            if (VigiaDePausa.PerdioElPuntero(capturadoAntes, capturado, JuegoQuiereElPuntero, IsPaused, real) && PuedeAbrirse) Abrir(Pausa.PorPuntero);
            capturadoAntes = capturado && !IsPaused;
            if (real)
            {
                bool foco = Application.isFocused && VigiaDePausa.PaginaVisible;
                if (VigiaDePausa.PerdioElFoco(tuvoFoco, foco, IsPaused, real) && PuedeAbrirse) Abrir(Pausa.PorFoco);
                tuvoFoco = foco;
            }
        }

        // Las pruebas simulan un cuadro del vigia sin esperar a LateUpdate.
        public void VigilarAhora() => Vigilar();

        void OnApplicationFocus(bool conFoco)
        {
            if (conFoco || !Application.isPlaying || Activo != this) return;
            if (VigiaDePausa.PerdioElFoco(tuvoFoco, false, IsPaused, VigiaDePausa.JugadorReal) && PuedeAbrirse) Abrir(Pausa.PorFoco);
            tuvoFoco = false;
        }

        void OnApplicationPause(bool enPausa)
        {
            if (enPausa) OnApplicationFocus(false);
        }

        // sub38 (pantallas verticales): el HUD escala por el ancho contra un lienzo de 960. En un telefono parado eso deja las fichas
        // y el objetivo ilegibles (a 360 px de ancho, letras de 7 px), asi que en vertical el ancho de referencia baja a 640: todo el
        // HUD crece un 50 % y las cuatro esquinas (fichas 255 + arma 215, objetivo 245 + minimapa 195) siguen entrando lado a lado.
        // Respeta la barra de "Tamano de HUD": solo cambia el ancho de referencia, en la misma proporcion.
        void AjustarHudAlAnchoDeLaPantalla()
        {
            if (HudScaler == null) return;
            var lienzo = HudScaler.GetComponent<Canvas>();
            Vector2 px = lienzo != null ? lienzo.renderingDisplaySize : new Vector2(Screen.width, Screen.height);
            if (px.x < 1f || px.y < 1f) return;
            var r = HudScaler.referenceResolution;
            float escala = BaseReferenceResolution.y / Mathf.Max(1f, r.y);   // lo que eligio el jugador en la barra
            float ancho = SP.Player.DisposicionTactil.AnchoDeHud(px.x, px.y) / escala;
            if (Mathf.Abs(r.x - ancho) > 0.5f) HudScaler.referenceResolution = new Vector2(ancho, r.y);
        }

        void Update()
        {
            if (!Application.isPlaying) return;
            if (Activo != this) return;   // una sola pausa lee la tecla
            if (SP.Core.SesionLog.DialogoAbierto) return;   // [Esc] cancela el reporte de bug, no abre la pausa
            // Antes exigia un teclado conectado: en un celular no lo hay y el boton tactil de PAUSA no llegaba nunca.
            bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            bool mando = SP.Player.MandoFps.Pausa;   // Start del mando o PAUSA de la capa tactil
            // B del mando es "atras" solo con algo abierto (en partida es agacharse).
            bool algoAbierto = IsPaused || Abierto(settingsPanel) || Abierto(controlsPanel) || Abierto(rebindPanel) || Abierto(confirmExitPanel);
            bool atras = !esc && !mando && algoAbierto && Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
            if (!esc && !mando && !atras) return;
            // Con la partida terminada o en la camara de muerte no se abre (salvo que la tape una escena de historia).
            if (!IsPaused && !(Pausa.Anfitrion is IAnfitrionSuperpuesto) && PantallaDelJuegoEncima) return;

            // PM2: si ESC acaba de cancelar la escucha de una tecla en el panel de reasignacion, ese mismo ESC no cierra tambien el panel.
            if (SP.UI.KeyRebindView.UltimoEscapeFrame == Time.frameCount) return;
            if (rebindPanel != null && rebindPanel.activeSelf)
            {
                var vr = rebindPanel.GetComponent<SP.UI.KeyRebindView>();
                if (vr != null && vr.IsListening) return;
            }

            // [ESC] va "un paso atrás" a la vez, nunca salta dos pantallas
            // de golpe: confirmar salida -> controles/config -> pausa.
            if (Abierto(confirmExitPanel)) OnConfirmExitNo();
            else if (Abierto(rebindPanel)) OnRebindBackClicked();
            else if (Abierto(controlsPanel)) OnControlsBackClicked();
            else if (Abierto(settingsPanel)) OnSettingsBackClicked();
            else if (IsPaused) OnContinueClicked();
            else
            {
                // El modo va primero "un paso atras" con lo suyo (cerrar la tienda, el arbol, cancelar una orden).
                var anf = Pausa.Anfitrion;
                if (anf != null && (!anf.PuedePausar || anf.AtrasAntesDePausar())) return;
                Abrir(SP.Player.MandoTactil.Activo && SP.Player.MandoTactil.PulsoPausa ? Pausa.PorBoton : Pausa.PorTecla);
            }
        }

        // Un panel cuenta como abierto mientras no se este yendo (Transiciones lo apaga al terminar el fundido).
        readonly HashSet<GameObject> saliendo = new HashSet<GameObject>();
        bool Abierto(GameObject panel) => panel != null && panel.activeSelf && !saliendo.Contains(panel);

        void Mostrar(GameObject panel)
        {
            if (panel == null) return;
            saliendo.Remove(panel);
            Transiciones.Aparecer(panel);
        }

        void Ocultar(GameObject panel)
        {
            if (panel == null || !panel.activeSelf || saliendo.Contains(panel)) return;
            saliendo.Add(panel);
            Transiciones.Desaparecer(panel, () => saliendo.Remove(panel));
        }

        public void ShowPause() => Abrir(Pausa.PorTecla);

        // motivo: Pausa.PorTecla | PorPuntero | PorBoton | PorFoco (viaja en el evento de metricas).
        public void Abrir(string motivo)
        {
            if (pausePanel == null || IsPaused) return;
            var anf = Pausa.Anfitrion;
            if (!(anf is IAnfitrionSuperpuesto) && PantallaDelJuegoEncima) return;
            if (anf != null && !anf.PuedePausar) return;
            IsPaused = true;
            Pausa.UltimoMotivo = motivo;
            exitConfirmed = false;
            // Se guarda la escala que HABIA, no se asume que era 1. El
            // juego tiene otro sistema que la toca: al morir el ultimo
            // enemigo, KillFeedbackDirector pone camara lenta (0.25) por
            // 0,9 segundos reales. Pausar y despausar dentro de esa
            // ventana escribia un 1 fijo encima y cancelaba la camara
            // lenta de la victoria -- el momento mas cuidado del juego se
            // perdia por abrir el menu.
            escalaPrevia = Time.timeScale;
            // Fase 4: en linea la pausa de uno no frena la partida de los demas.
            bool enRed = anf != null ? anf.EnRed : SP.Red.Sesion.EnRed;
            congeloElTiempo = !enRed && SP.Core.RelojDeJuego.PedirEscala(0f);
            Mostrar(pausePanel);
            PrepararBotonesDeGuardado();
            PrepararAccionesDelAnfitrion(anf);
            if (Application.isPlaying && botonDePantalla == null) botonDePantalla = BotonDePantallaCompleta.Crear(transform);
            // El panel tiene que dibujarse ENCIMA de todo el HUD (la mision, el roster, el radial...), que
            // se crean despues y por eso quedaban tapando los menus. Y el audio se pausa de verdad: antes
            // timeScale=0 congelaba el juego pero la musica y los ambientes seguian sonando.
            transform.SetAsLastSibling();
            // En una sesion de red la pausa de uno no calla la partida de todos.
            AudioListener.pause = !enRed;
            // El puntero queda libre SIEMPRE, y se escribe aunque el motor ya diga "libre": en el navegador, cuando la captura la
            // solto el propio navegador (Esc), Unity seguia con su pedido de captura en pie y el primer clic sobre el lienzo
            // volvia a capturar el mouse con el menu de pausa abierto (visto en Chromium: sin cursor para apretar los botones).
            VigiaDePausa.PedirCaptura(false);
            if (anf != null) anf.AlCambiarLaPausa(true);
            capturadoAntes = false;
            if (Application.isPlaying) SP.UI.UiKit.Elegir(BuscarHijo.Ruta(pausePanel.transform, "ContinueButton"));   // teclado y mando: hay desde donde moverse
            GameLog.Line("Se puso en pausa el juego (" + motivo + ")");
            MetricasBus.Publicar(EventosDeMetricas.Pausa, ("motivo", motivo), ("abierta", true));
        }

        // ---------------------------------------------------------------- fase 3: botones del modo en la pausa comun
        readonly List<AccionDePausa> accionesDelAnfitrion = new List<AccionDePausa>();
        readonly List<Button> botonesDelAnfitrion = new List<Button>();
        Button botonReiniciar;
        System.Action alReiniciar;
        bool congeloElTiempo;
        BotonDePantallaCompleta botonDePantalla;
        public Button BotonReiniciar => botonReiniciar;
        public IReadOnlyList<Button> BotonesDelAnfitrion => botonesDelAnfitrion;

        void PrepararAccionesDelAnfitrion(IAnfitrionDePausa anf)
        {
            foreach (var b in botonesDelAnfitrion)
                if (b != null) { b.gameObject.SetActive(false); if (Application.isPlaying) Destroy(b.gameObject); else DestroyImmediate(b.gameObject); }
            botonesDelAnfitrion.Clear();
            if (pausePanel == null) return;
            var salida = BuscarHijo.Ruta(pausePanel.transform, "MenuButton");
            var textoDeSalida = salida != null ? salida.GetComponentInChildren<Text>(true) : null;
            if (textoDeSalida != null) textoDeSalida.text = RotuloDeVolver;
            var cont = BuscarHijo.Ruta(pausePanel.transform, "ContinueButton") as RectTransform;
            if (cont == null) return;
            accionesDelAnfitrion.Clear();
            anf?.AccionesDePausa(accionesDelAnfitrion);
            System.Action reiniciar = null;
            foreach (var a in accionesDelAnfitrion)
            {
                if (a.Accion == null || string.IsNullOrEmpty(a.Rotulo)) continue;
                var accion = a;
                if (reiniciar == null && a.Rotulo.StartsWith(NombreDeReiniciar)) { reiniciar = a.Accion; continue; }
                // El objeto se llama como su rotulo: los recorridos automaticos de cada modo buscan el boton por ese nombre.
                botonesDelAnfitrion.Add(ClonarBoton(cont, a.Rotulo, a.Rotulo, SP.UI.UiKit.Neutro, () =>
                {
                    if (accion.CierraLaPausa) Cerrar(true);
                    accion.Accion();
                    // Un interruptor cambia su propio rotulo: se rearman los botones sin salir de la pausa.
                    if (!accion.CierraLaPausa && IsPaused) PrepararAccionesDelAnfitrion(Pausa.Anfitrion);
                }));
            }
            alReiniciar = reiniciar ?? ReinicioPorDefecto(anf);
            if (botonReiniciar == null)
                botonReiniciar = ClonarBoton(cont, NombreDeReiniciar, NombreDeReiniciar, SP.UI.UiKit.Neutro, OnRestartClicked);
            botonReiniciar.interactable = alReiniciar != null;
            var lienzo = GetComponentInParent<Canvas>();
            if (lienzo != null) AcomodarParaElArea(((RectTransform)lienzo.rootCanvas.transform).rect.size);
        }

        // Sin accion propia, REINICIAR recarga la escena. En red solo puede el anfitrion de la campana: a los demas modos en
        // linea sin revancha propia, y a los invitados, les queda apagado (el boton no se va: la columna es siempre la misma).
        System.Action ReinicioPorDefecto(IAnfitrionDePausa anf)
        {
            string escena = gameObject.scene.name;
            if (escena == null || Application.isPlaying) escena = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (anf != null) return anf.EnRed ? (System.Action)null : () => SceneLoader.Cargar(escena);
            if (!SP.Red.Sesion.EnRed) return () => SceneLoader.Cargar(escena);
            return SP.Red.CampanaEnRed.SoyInvitado ? (System.Action)null : () => SceneLoader.CargarDirecto(escena);   // los invitados lo siguen
        }

        public void OnRestartClicked()
        {
            if (!IsPaused || alReiniciar == null) return;
            var accion = alReiniciar;
            GameLog.Line("Se selecciono reiniciar desde la pausa");
            Cerrar(true);
            accion();
        }

        // La partida ya la tapa otra pantalla (resultado) o esta en la camara de muerte.
        bool PantallaDelJuegoEncima => (outcome != null && outcome.IsShowing) || (input != null && input.IsHandlingDeath);

        // ---------------------------------------------------------------- P10 (#120): guardar partida desde la pausa
        // Los botones se crean en runtime (clonando CONTINUAR) solo en la Operacion; asi no hace falta rehacer las escenas.
        Button botonGuardar, botonCargar;
        Text notaDeGuardado;
        public Button BotonGuardar => botonGuardar;
        public Button BotonCargar => botonCargar;
        public string TextoDeLaNota => notaDeGuardado != null ? notaDeGuardado.text : "";

        void PrepararBotonesDeGuardado()
        {
            if (pausePanel == null || SP.Operacion.OperacionDirector.Instancia == null) return;
            if (botonGuardar == null)
            {
                var cont = pausePanel.transform.Find("ContinueButton") as RectTransform;
                if (cont == null) return;
                botonGuardar = ClonarBoton(cont, "SaveButton", "GUARDAR PARTIDA", new Color(0.25f, 0.5f, 0.7f), OnGuardarClicked);
                botonCargar = ClonarBoton(cont, "LoadButton", "CARGAR ÚLTIMO GUARDADO", new Color(0.4f, 0.4f, 0.6f), OnCargarClicked);
                var ngo = new GameObject("NotaDeGuardado", typeof(RectTransform), typeof(Text));
                ngo.transform.SetParent(pausePanel.transform, false);
                notaDeGuardado = ngo.GetComponent<Text>();
                notaDeGuardado.font = SP.Presentation.FuentesBelicas.Para(13); notaDeGuardado.fontSize = 13; notaDeGuardado.fontStyle = FontStyle.Bold;
                notaDeGuardado.alignment = TextAnchor.MiddleCenter; notaDeGuardado.raycastTarget = false;
                var nrt = notaDeGuardado.rectTransform; nrt.anchorMin = nrt.anchorMax = new Vector2(0.5f, 0.5f); nrt.anchoredPosition = new Vector2(0f, -240f); nrt.sizeDelta = new Vector2(760f, 30f);
            }
            RefrescarBotonesDeGuardado();
        }

        Button ClonarBoton(RectTransform modelo, string nombre, string texto, Color color, UnityEngine.Events.UnityAction accion)
        {
            var go = Instantiate(modelo.gameObject, modelo.parent);
            go.name = nombre;
            go.GetComponent<Image>().color = color;
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = texto; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = t.fontSize; }
            var b = go.GetComponent<Button>();
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(accion);
            SP.UI.ButtonSfx.Attach(b);
            return b;
        }

        // Guardar: habilitado salvo cinematica / en el aire / caido / subiendo al heli. Cargar: solo si hay partida valida.
        public void RefrescarBotonesDeGuardado()
        {
            if (botonGuardar == null) return;
            string bloqueo = PartidaGuardada.MotivoDeBloqueo();
            botonGuardar.interactable = bloqueo == null;
            bool hay = PartidaGuardada.HayPartida();
            botonCargar.interactable = hay;
            botonCargar.gameObject.SetActive(hay);
            if (bloqueo != null) { notaDeGuardado.text = bloqueo; notaDeGuardado.color = new Color(1f, 0.55f, 0.4f); }
            else { notaDeGuardado.text = PartidaGuardada.TextoDeCheckpoint; notaDeGuardado.color = new Color(0.7f, 0.78f, 0.9f); }
        }

        public void OnGuardarClicked()
        {
            string r = PartidaGuardada.GuardarManual();
            GameLog.Line("Pausa: guardar partida -> " + r);
            RefrescarBotonesDeGuardado();
            if (notaDeGuardado != null && r == "PARTIDA GUARDADA") { notaDeGuardado.text = "PARTIDA GUARDADA · " + PartidaGuardada.UltimaInfo().Texto; notaDeGuardado.color = new Color(0.5f, 1f, 0.6f); }
        }

        bool cargaPedida;
        public void OnCargarClicked()
        {
            if (cargaPedida) return;
            if (!PartidaGuardada.HayPartida()) return;
            cargaPedida = true;
            GameLog.Line("Pausa: cargar ultimo guardado");
            // R14 (#11): si el archivo no se puede leer, el boton no puede quedar muerto para siempre (antes cargaPedida seguia en true y la pausa ya se habia cerrado).
            if (!PartidaGuardada.Continuar()) { cargaPedida = false; RefrescarBotonesDeGuardado(); return; }
            IsPaused = false;
        }

        public void OnContinueClicked() => Cerrar(true);

        // El modo que hospedaba la pausa se va (cambio de escena) con la pausa abierta: se suelta todo sin avisarle.
        public void CerrarSinAvisar() => Cerrar(false);

        void Cerrar(bool avisar)
        {
            if (!IsPaused) return;
            IsPaused = false;
            // Se devuelve la escala que habia antes de pausar. El 0 no se
            // restaura nunca: si se llego a pausar con el tiempo ya
            // congelado por otra cosa, despausar tiene que devolver el
            // control igual y no dejar el juego clavado.
            AudioListener.pause = false;
            // Una camara lenta (<1) que ya vencio mientras estaba pausado no se vuelve a aplicar; el modo dios (>1) sigue.
            bool lentoVigente = (KillFeedbackDirector.Instance != null && KillFeedbackDirector.Instance.SlowMotionActive) || CuchilladaLenta.Activa;
            // Una escena de historia mantiene el juego quieto por su cuenta: ahi se devuelve lo que habia, aunque sea 0.
            bool quietoPorOtro = SP.Historia.EscenaDeHistoria.Activa != null;
            if (congeloElTiempo)
                SP.Core.RelojDeJuego.PedirEscala(quietoPorOtro || escalaPrevia > 0.0001f && (escalaPrevia >= 1f || lentoVigente) ? escalaPrevia : 1f);
            congeloElTiempo = false;
            escalaPrevia = 1f;
            AplicarHudPendiente();
            Ocultar(settingsPanel); Ocultar(controlsPanel); Ocultar(rebindPanel); Ocultar(confirmExitPanel); Ocultar(pausePanel);
            var anf = avisar ? Pausa.Anfitrion : null;
            if (anf != null)
            {
                anf.AlCambiarLaPausa(false);
                // Vuelve la captura del puntero si el modo juega con ella (el clic en CONTINUAR sirve de gesto en el navegador;
                // MiraDelMouse descarta los primeros cuadros, asi la camara no salta).
                if (anf.QuiereElPuntero) VigiaDePausa.PedirCaptura(true);
            }
            capturadoAntes = false;   // recien cuenta cuando el navegador la concede de nuevo
            GameLog.Line("Se selecciono continuar");
            GameLog.Line("Se saco la pantalla de pausa");
            MetricasBus.Publicar(EventosDeMetricas.Pausa, ("motivo", Pausa.UltimoMotivo), ("abierta", false));
        }

        public void OnSettingsClicked()
        {
            // Ya estaba abierto: un doble click no debería volver a
            // loguear "se entró a configuraciones" como si fuera la
            // primera vez.
            if (settingsPanel == null || Abierto(settingsPanel)) return;
            Mostrar(settingsPanel);
            // El menu de pausa se esconde mientras se ve Configuraciones: sus botones asomaban entre los dos paneles.
            if (IsPaused && pausePanel != null) Ocultar(pausePanel);
            SP.UI.PanelAjustesExtra.Preparar(settingsPanel);
            ConectarSoltadoDelHud();
            GameLog.Line("Se entro a configuraciones");
        }

        public void OnSettingsBackClicked()
        {
            if (!Abierto(settingsPanel)) return;
            AplicarHudPendiente();
            Ocultar(settingsPanel);
            if (IsPaused && pausePanel != null) Mostrar(pausePanel);
            GameLog.Line("Se salio de configuraciones");
        }

        // Pantalla de CONTROLES (bug #100): tabla con scroll (SP.UI.TablaDeControles) en vez de un bloque de texto que se pisaba.
        // El panel se agranda a 820x500 dentro del canvas de 540, se oculta REMAPEAR (a pedido) y VOLVER queda centrado.
        // Hay que llamarlo con el panel ACTIVO: el layout de la tabla se calcula en el momento.
        void RefreshControlsList()
        {
            if (controlsPanel == null) return;
            var panel = (RectTransform)controlsPanel.transform;
            panel.sizeDelta = new Vector2(820f, 500f);
            if (controlsListTxt != null && controlsListTxt.gameObject.activeSelf) controlsListTxt.gameObject.SetActive(false);
            var rebind = panel.Find("RebindButton");
            if (rebind != null && rebind.gameObject.activeSelf) rebind.gameObject.SetActive(false);
            var volver = panel.Find("BackButton") as RectTransform;
            if (volver != null) volver.anchoredPosition = new Vector2(0f, -216f);
            SP.UI.TablaDeControles.Asegurar(panel, 60f, 76f, 20f);
        }

        // Abre/cierra el panel de controles SIN pausar el juego -- para
        // consultar los atajos en pleno movimiento (tecla dedicada, no la
        // pausa) sin perder el hilo de lo que esta pasando en pantalla.
        // Solo funciona si no hay ya otra pantalla de por medio (pausa,
        // fin de partida), para no abrir controles encima de esas.
        public bool IsControlsOverlayOpen => Abierto(controlsPanel) && !IsPaused;

        public void ToggleControlsOverlay()
        {
            if (controlsPanel == null || IsPaused) return;
            if (outcome != null && outcome.IsShowing) return;
            if (input != null && input.IsHandlingDeath) return;
            bool nextState = !Abierto(controlsPanel);
            if (nextState) Mostrar(controlsPanel); else Ocultar(controlsPanel);
            if (nextState) { transform.SetAsLastSibling(); RefreshControlsList(); }
        }

        public void OnControlsClicked()
        {
            if (controlsPanel == null || Abierto(controlsPanel)) return;
            controlesDesdeAjustes = Abierto(settingsPanel);
            if (controlesDesdeAjustes) Ocultar(settingsPanel);
            Mostrar(controlsPanel);
            // Igual que con Configuraciones: el menu de pausa se esconde mientras se ve CONTROLES (en vertical, y con los
            // botones propios de un modo, la columna asomaba por arriba y por abajo de la tarjeta).
            if (IsPaused && pausePanel != null) Ocultar(pausePanel);
            transform.SetAsLastSibling();
            RefreshControlsList();
            GameLog.Line("Se entro a controles");
        }

        bool controlesDesdeAjustes;
        public void OnControlsBackClicked()
        {
            if (!Abierto(controlsPanel)) return;
            Ocultar(controlsPanel);
            if (controlesDesdeAjustes && settingsPanel != null) { controlesDesdeAjustes = false; Mostrar(settingsPanel); }
            else if (IsPaused && pausePanel != null && !Abierto(settingsPanel) && !Abierto(confirmExitPanel)) Mostrar(pausePanel);
            GameLog.Line("Se salio de controles");
        }

        // Panel de remapeo (item 208). Es una capa mas adentro que
        // controles, asi que ESC lo cierra antes de cerrar controles.
        public void OnRebindClicked()
        {
            if (rebindPanel == null || Abierto(rebindPanel)) return;
            Mostrar(rebindPanel);
            transform.SetAsLastSibling();
            rebindPanel.transform.SetAsLastSibling();   // PM2: tambien se abre desde Configuraciones: va encima de todo
            SP.UI.PanelDeReasignacion.Acomodar((RectTransform)rebindPanel.transform);
            var view = rebindPanel.GetComponent<SP.UI.KeyRebindView>();
            if (view != null) view.RefreshAll();
            GameLog.Line("Se entro a remapear teclas");
        }

        public void OnRebindBackClicked()
        {
            if (!Abierto(rebindPanel)) return;
            Ocultar(rebindPanel);
            if (controlsPanel != null && controlsPanel.activeSelf) RefreshControlsList();
            GameLog.Line("Se salio de remapear teclas");
        }

        public void OnRebindResetClicked()
        {
            SP.Player.KeyBindings.ResetToDefaults();
            var view = rebindPanel != null ? rebindPanel.GetComponent<SP.UI.KeyRebindView>() : null;
            if (view != null) view.RefreshAll();
            RefreshControlsList();
            GameLog.Line("Se restauraron los controles de fabrica");
        }

        // Abandonar la partida es irreversible (se pierde el progreso), y
        // hacerlo por un click accidental en un menu es de las peores
        // frustraciones posibles -- por eso pasa primero por confirmacion
        // en vez de cargar la escena directo.
        public void OnMenuClicked()
        {
            if (confirmExitPanel == null || Abierto(confirmExitPanel)) return;
            // Pedido 2026-10-21: "el menu de confirmacion de salir se ve raro solapado". El panel es translucido y por detras se
            // transparentaban GUARDAR / CARGAR y la leyenda de abajo: mientras se confirma, el menu de pausa se oculta.
            Ocultar(pausePanel);
            Mostrar(confirmExitPanel);
            var anf = Pausa.Anfitrion;
            string salida = anf != null && !string.IsNullOrEmpty(anf.RotuloDeSalida) ? anf.RotuloDeSalida : RotuloDeVolver;
            SP.UI.UiKit.Confirmar(confirmExitPanel, "¿Querés salir?\nSe pierde el progreso sin guardar.", "SEGUIR JUGANDO", salida);
        }

        public void OnConfirmExitNo()
        {
            if (!Abierto(confirmExitPanel)) return;
            Ocultar(confirmExitPanel);
            if (pausePanel != null && IsPaused) Mostrar(pausePanel);
        }

        bool exitConfirmed;
        public void OnConfirmExitYes()
        {
            if (exitConfirmed) return;
            exitConfirmed = true;
            GameLog.Line("Se selecciono volver al menu desde pausa");
            SP.Core.RelojDeJuego.PedirEscala(1f);
            AudioListener.pause = false;
            // Cada modo sabe como se sale de el (cerrar la sesion de red, volver a la historia); sin anfitrion, al menu.
            var anf = Pausa.Anfitrion;
            if (anf != null) { IsPaused = false; anf.AlCambiarLaPausa(false); anf.Salir(); return; }
            SceneLoader.Cargar("SC_MainMenu");
        }
    }
}
