using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Combat;
using SP.Core;

namespace SP.Presentation
{
    // Pantallas de victoria y derrota: UI distinta para cada una (colores,
    // texto) pero los mismos dos botones -- Reintentar (recarga esta
    // misma escena) y Salir (vuelve al menú principal).
    [DefaultExecutionOrder(-50)]
    public class GameOutcomeController : MonoBehaviour
    {
        // Servicio unico de la escena: se registra al activarse en vez de que cada consumidor lo busque con un barrido.
        // El suite (Edit mode, donde no corren Awake/OnEnable) llama Registrar() a mano.
        public static GameOutcomeController Activo { get; private set; }
        public static void ReiniciarActivo() => Activo = null;
        public void Registrar()
        {
            if (Activo != null && Activo != this) SP.Core.GameLog.Line($"[AVISO] Segundo GameOutcomeController en la escena: {name}");
            Activo = this;
        }
        void QuitarRegistro() { if (Activo == this) Activo = null; }
        GameObject victoryPanel;
        GameObject defeatPanel;
        Text victoryStats;
        Text defeatStats;
        Text defeatReason;
        bool shown;

        // Cuanto duro la partida. Las bajas (propias y del enemigo) se
        // muestran en BuildStatsText via ActorRegistry.CountDead, que lee
        // el estado actual en vez de ir contando EntityDiedEvent por su
        // cuenta -- asi no depende de que este componente ya estuviera
        // suscripto ANTES de que ocurriera cada muerte de la partida.
        float startTime;

        void Awake() { Registrar(); startTime = Time.time; DaVinci.VFXFinal.View.Game.Lg09_MedallaLogroView.Arrinconada = false; }

        // La pantalla de resultado se diagrama en un lienzo de 960x540. Con match 0,5 un monitor ultra ancho (21:9) deja el lienzo
        // de ~466 de alto y los botones de abajo se salen; uno 5:4 deja la tabla de 820 mas ancha que el lienzo. Mientras el
        // resultado esta en pantalla el escalado se ata al lado que quede mas justo (ancho si es mas cuadrado que 16:9, alto si es
        // mas ancho), asi el lienzo siempre mide al menos 960x540 y todo entra con cualquier resolucion o relacion de aspecto.
        void LateUpdate()
        {
            if (!shown) return;
            var cv = GetComponentInParent<Canvas>();
            var sc = cv != null ? cv.rootCanvas.GetComponent<CanvasScaler>() : null;
            if (sc == null || sc.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize) return;
            SP.UI.UiKit.EscaladoSeguro(sc);
        }
        void OnDestroy() => QuitarRegistro();

        // Para que PauseController sepa que no debe abrirse encima --
        // antes [ESC] con la pantalla de Victoria/Derrota puesta abría
        // TAMBIÉN el menú de pausa arriba, dos paneles con botones
        // distintos (Reintentar/Salir Y Continuar/Configuraciones) a la
        // vez, una confusión total.
        public bool IsShowing => shown;
        public bool VictoriaEnPantalla => shown && victoryPanel != null && victoryPanel.activeSelf;

        public void Bind(GameObject victory, GameObject defeat)
        {
            victoryPanel = victory;
            defeatPanel = defeat;
            victoryPanel.SetActive(false);
            defeatPanel.SetActive(false);
        }

        bool buttonsWired;

        void OnEnable()
        {
            if (victoryPanel == null)
            {
                var t = transform.Find("VictoryPanel");
                if (t != null) victoryPanel = t.gameObject;
            }
            if (defeatPanel == null)
            {
                var t = transform.Find("DefeatPanel");
                if (t != null) defeatPanel = t.gameObject;
                // Ver SP.UI.Diagramador: el titulo y REINTENTAR estaban los
                // dos en y=0 y el boton tapaba el texto.
                SP.UI.Diagramador.AcomodarResultado(victoryPanel);
                SP.UI.Diagramador.AcomodarResultado(defeatPanel);
            }
            if (victoryStats == null && victoryPanel != null)
            {
                var t = victoryPanel.transform.Find("Stats");
                if (t != null) victoryStats = t.GetComponent<Text>();
            }
            if (defeatStats == null && defeatPanel != null)
            {
                var t = defeatPanel.transform.Find("Stats");
                if (t != null) defeatStats = t.GetComponent<Text>();
            }
            if (defeatReason == null && defeatPanel != null)
            {
                var t = defeatPanel.transform.Find("Reason");
                if (t == null)
                {
                    var go = new GameObject("Reason");
                    t = go.transform;
                    t.SetParent(defeatPanel.transform, false);
                    defeatReason = go.AddComponent<Text>();
                    defeatReason.font = SP.Presentation.FuentesBelicas.Para(20);
                    defeatReason.fontSize = 20;
                    defeatReason.alignment = TextAnchor.MiddleCenter;
                    defeatReason.color = Color.white;
                    var rt = go.GetComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(600f, 40f);
                }
                else
                {
                    defeatReason = t.GetComponent<Text>();
                }
                if (defeatReason != null)
                {
                    // Pedido explicito: "toda la escuadra cayo, el texto deberia estar mejor ubicado". Nacia en el centro del panel
                    // (y=0) y su fondo tapaba la parte de arriba de REINTENTAR: ahora va entre el titulo y las estadisticas
                    // (mismo ancla que ellos, ver Diagramador.AcomodarResultado) y el fondo mide lo que el texto.
                    var rr = defeatReason.rectTransform;
                    rr.anchorMin = rr.anchorMax = new Vector2(0.5f, 0.6f);
                    rr.pivot = new Vector2(0.5f, 0.5f);
                    rr.sizeDelta = new Vector2(560f, 36f);
                    rr.anchoredPosition = new Vector2(0f, 100f);
                    var fondo = SP.UI.FondoOpaco.Poner(defeatReason);
                    if (fondo != null)
                    {
                        // El fondo puede venir ya guardado en la escena (en el centro): se lo lleva junto al texto.
                        var fr = fondo.rectTransform;
                        fr.anchorMin = rr.anchorMin; fr.anchorMax = rr.anchorMax; fr.pivot = rr.pivot;
                        fr.anchoredPosition = rr.anchoredPosition;
                        fr.sizeDelta = rr.sizeDelta + new Vector2(SP.UI.FondoOpaco.MargenX * 2f, SP.UI.FondoOpaco.MargenY * 2f);
                    }
                }
            }

            // Mismo motivo que en MainMenuController/PauseController: los
            // onClick.AddListener() de un script de Editor no sobreviven
            // a Play mode.
            if (buttonsWired) return;
            buttonsWired = true;

            WireButton(victoryPanel, "RetryButton", OnRetryClicked);
            WireButton(victoryPanel, "ExitButton", OnExitClicked);
            WireButton(defeatPanel, "RetryButton", OnRetryClicked);
            WireButton(defeatPanel, "ExitButton", OnExitClicked);
        }

        static void WireButton(GameObject panel, string childName, UnityEngine.Events.UnityAction action)
        {
            if (panel == null) return;
            var t = panel.transform.Find(childName);
            var btn = t != null ? t.GetComponent<Button>() : null;
            if (btn == null) return;
            btn.onClick.AddListener(action);
            // Pedido explicito: sonido al pasar el mouse y al hacer click
            // en todos los botones.
            SP.UI.ButtonSfx.Attach(btn);
        }

        // Renglon extra del resultado (lo pone el nivel; se borra al volver a definirlo).
        public static string NotaDeResultado;

        // Al cargar cualquier escena se borra: la nota de N4 no puede salir en el resultado de otro nivel.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void BorrarNotaEnCadaEscena()
        {
            NotaDeResultado = null;
            UnityEngine.SceneManagement.SceneManager.sceneUnloaded -= AlDescargar;
            UnityEngine.SceneManagement.SceneManager.sceneUnloaded += AlDescargar;
        }

        static void AlDescargar(UnityEngine.SceneManagement.Scene escena) => NotaDeResultado = null;

        string BuildStatsText()
        {
            float elapsed = Time.time - startTime;
            int minutes = Mathf.FloorToInt(elapsed / 60f);
            int seconds = Mathf.FloorToInt(elapsed % 60f);
            int enemyDead = SP.Core.ActorRegistry.CountDead(TeamId.Enemy);
            int squadDead = SP.Core.ActorRegistry.CountDead(TeamId.Player);
            return $"Bajas enemigas: {enemyDead}   ·   Bajas propias: {squadDead}   ·   Tiempo: {minutes:00}:{seconds:00}" + (string.IsNullOrEmpty(NotaDeResultado) ? "" : "\n" + NotaDeResultado);
        }

        // Foco de teclado en Reintentar al abrir cada pantalla: es la
        // accion mas probable, y sin esto el teclado no servia hasta
        // clickear una vez con el mouse.
        static void FocusRetryButton(GameObject panel)
        {
            if (panel == null || EventSystem.current == null) return;
            var t = panel.transform.Find("NextButton") ?? panel.transform.Find("RetryButton");   // para seguir la campana alcanza con Enter
            if (t != null) EventSystem.current.SetSelectedGameObject(t.gameObject);
        }

        // BUG REAL: PlayerInputDriver libera el cursor cuando MUERE el
        // poseido (pasa a vista RTS antes de llamar ShowDefeat), pero
        // BattleManager llama ShowVictory() directo, sin tocar el cursor
        // para nada. Si ganabas jugando en primera persona (el caso mas
        // comun), el cursor seguia bloqueado e invisible en el centro de
        // la pantalla encima de la propia pantalla de victoria: los
        // botones RESPONDIAN bien a un click real (probado con un evento
        // de mouse inyectado), pero el jugador no tenia forma de mover ni
        // ver el cursor para hacer ese click. Se libera aca, en las dos
        // pantallas, en vez de confiar en que quien las dispara se
        // acuerde de hacerlo -- un solo lugar, valido para cualquier
        // camino que termine llamando a estas dos.
        static void ReleaseCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Bug #077: congelar=false deja la escena viva detras (camara lenta x0,35 en vez de timeScale 0) y alfaFondo < 1 hace
        // translucido el fondo de la pantalla. Los defaults conservan el comportamiento de siempre (SC_Gameplay, tutorial).
        public const float TimeScaleLento = 0.35f;
        public float AlfaFondoDeVictoria { get; private set; } = 1f;
        public bool VictoriaCongelada { get; private set; } = true;

        public void ShowVictory(bool congelar = true, float alfaFondo = 1f)
        {
            if (victoryPanel == null || shown) return;
            shown = true;
            GameLog.Line("Ganaste");
            Medir(true, null);
            VictoriaCongelada = congelar;
            AlfaFondoDeVictoria = Mathf.Clamp01(alfaFondo);
            SP.Core.RelojDeJuego.PedirEscala(congelar ? 0f : TimeScaleLento);
            ReleaseCursor();
            if (victoryStats == null) victoryStats = victoryPanel.transform.Find("Stats")?.GetComponent<Text>();
            if (victoryStats != null) victoryStats.text = BuildStatsText();
            PrepararBotonSiguiente();
            victoryPanel.SetActive(true);
            SP.UI.Transiciones.Avisar(SP.UI.Transiciones.Tipo.Victoria);   // fase 3: la pantalla ya entra con fundido (PantallaDeResultado); faltaba el sonido
            Animar(victoryPanel, victoryStats, true, AlfaFondoDeVictoria);
            GameLog.Line("Pantalla de ganar activa");
        }

        // Fase 3: fin de partida comun a todos los modos que usan esta pantalla (campaña, operacion, niveles, Sal Negra y olas
        // con escuadra...). Publica partida_fin con los contadores de EstadisticasDeMision y anota el record. Puntaje: lo que
        // fije el modo (Partida.FijarPuntaje) o, si no, bajas enemigas x10 + 500 por ganar - 25 por cada caido de la escuadra.
        void Medir(bool victoria, string motivo)
        {
            var e = SP.Mision.EstadisticasDeMision.Instancia;
            int bajas = SP.Metricas.Partida.BajasFijadas >= 0 ? SP.Metricas.Partida.BajasFijadas : e != null ? e.BajasEnemigas : SP.Core.ActorRegistry.CountDead(TeamId.Enemy);
            int caidos = e != null ? e.CaidosDeLaEscuadra : SP.Core.ActorRegistry.CountDead(TeamId.Player);
            int puntaje = SP.Metricas.Partida.PuntajeFijado >= 0 ? SP.Metricas.Partida.PuntajeFijado : PuntajeComun(victoria, bajas, caidos);
            SP.Metricas.Partida.Terminar(victoria, puntaje, motivo, bajas, e != null ? e.MisMuertes : -1, e != null ? e.Disparos : -1, e != null ? e.Impactos : -1, Mathf.Max(0f, Time.time - startTime));
        }

        public static int PuntajeComun(bool victoria, int bajas, int caidos) => Mathf.Max(0, bajas * 10 + (victoria ? 500 : 0) - caidos * 25);

        // Bug #064: entra con fundido, titulo animado y las estadisticas fila por fila (ver PantallaDeResultado). El foco del
        // teclado va a Reintentar recien cuando los botones terminan de aparecer.
        void Animar(GameObject panel, Text statsViejo, bool victoria, float alfaFondo = 1f)
        {
            if (!isActiveAndEnabled) { FocusRetryButton(panel); return; }
            StartCoroutine(AnimarYEnfocar(panel, statsViejo, victoria, alfaFondo));
        }

        System.Collections.IEnumerator AnimarYEnfocar(GameObject panel, Text statsViejo, bool victoria, float alfaFondo)
        {
            var filas = SP.Mision.EstadisticasDeMision.Filas(victoria);
            float y = victoria ? 92f : 64f;
            yield return PantallaDeResultado.Animar(panel, filas, statsViejo, y, alfaFondo);
            FocusRetryButton(panel);
        }

        // "motivo" es el mismo texto legible que ya se empujaba como toast de 3 s (AlertQueue) --
        // pedido explicito: "cuando muere el civil me dice que perdi pero no me dice por que". El
        // toast se perdia porque Time.timeScale pasa a 0 casi en el mismo instante; ahora el motivo
        // queda fijo en la propia pantalla de derrota, no solo en un aviso que dura 3 s.
        public string MotivoMostrado { get; private set; }
        public void ShowDefeat(string motivo = null)
        {
            if (defeatPanel == null || shown) return;
            shown = true;
            MotivoMostrado = motivo;
            Medir(false, motivo);
            SP.Core.RelojDeJuego.PedirEscala(0f);
            ReleaseCursor();
            if (defeatReason != null) defeatReason.text = string.IsNullOrEmpty(motivo) ? "" : SP.Core.Loc.T(motivo);
            if (defeatStats == null) defeatStats = defeatPanel.transform.Find("Stats")?.GetComponent<Text>();
            if (defeatStats != null) defeatStats.text = BuildStatsText();
            PrepararBotonDeCarga();
            if (SP.Niveles.PuntoDeControlDeNivel.Hay(SceneManager.GetActiveScene().name))
                foreach (var b in defeatPanel.GetComponentsInChildren<Button>(true))
                    if (b.name == "RetryButton")
                    {
                        var t = b.GetComponentInChildren<Text>(true);
                        if (t != null) t.text = "REINTENTAR DESDE AQUÍ";
                    }
            defeatPanel.SetActive(true);
            SP.UI.Transiciones.Avisar(SP.UI.Transiciones.Tipo.Derrota);
            Animar(defeatPanel, defeatStats, false);
            GameLog.Line("Pantalla de perder activa");
        }

        // Un doble/triple click en Reintentar o Salir (el dedo no siempre
        // levanta el mouse justo a tiempo) disparaba la acción -- y su
        // log -- una vez por click, aunque SceneManager.LoadScene ya
        // había arrancado el cambio de escena con el primero. Con esto
        // solo el primer click de cada uno hace algo.
        bool actionTaken;

        // P10 (#120): en la derrota, si hay una partida guardada, CARGAR ULTIMO GUARDADO (debajo de SALIR). Se crea en runtime clonando SALIR.
        Button botonCargar;
        public Button BotonCargar => botonCargar;
        void PrepararBotonDeCarga()
        {
            if (defeatPanel == null) return;
            if (botonCargar == null)
            {
                var salir = defeatPanel.transform.Find("ExitButton") as RectTransform;
                if (salir == null) return;
                var go = Instantiate(salir.gameObject, salir.parent);
                go.name = "LoadSaveButton";
                go.GetComponent<Image>().color = new Color(0.3f, 0.4f, 0.6f);
                var t = go.GetComponentInChildren<Text>(true);
                if (t != null) { t.text = "CARGAR ÚLTIMO GUARDADO"; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = t.fontSize; }
                var rt = (RectTransform)go.transform;
                rt.anchoredPosition = salir.anchoredPosition + new Vector2(0f, -(salir.sizeDelta.y + 12f));
                botonCargar = go.GetComponent<Button>();
                botonCargar.onClick.RemoveAllListeners();
                botonCargar.onClick.AddListener(OnCargarGuardadoClicked);
                SP.UI.ButtonSfx.Attach(botonCargar);
            }
            botonCargar.gameObject.SetActive(SP.Core.PartidaGuardada.HayPartida());
        }

        // Quien encadena partidas (la campana de la libreta) ofrece aca la que sigue. Sin nadie, la victoria queda como siempre.
        public static System.Func<(string texto, System.Action ir)?> OfrecerSiguiente;
        public Button BotonSiguiente { get; private set; }

        void PrepararBotonSiguiente()
        {
            var oferta = OfrecerSiguiente?.Invoke();
            if (oferta == null || BotonSiguiente != null) return;
            var salir = victoryPanel.transform.Find("ExitButton") as RectTransform;
            if (salir == null) return;
            var go = Instantiate(salir.gameObject, salir.parent);
            go.name = "NextButton";
            go.GetComponent<Image>().color = new Color(0.86f, 0.62f, 0.12f);
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = oferta.Value.texto; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = t.fontSize; }
            BotonSiguiente = go.GetComponent<Button>();
            BotonSiguiente.onClick = new Button.ButtonClickedEvent();   // sin el SALIR grabado en la escena
            BotonSiguiente.onClick.AddListener(() =>
            {
                if (actionTaken) return;
                actionTaken = true;
                GameLog.Line("Se selecciono seguir: " + oferta.Value.texto);
                SP.Core.RelojDeJuego.PedirEscala(1f);
                oferta.Value.ir();
            });
            SP.UI.ButtonSfx.Attach(BotonSiguiente);
        }

        public void OnCargarGuardadoClicked()
        {
            if (actionTaken || SP.Red.CampanaEnRed.SoyInvitado) return;
            if (!SP.Core.PartidaGuardada.HayPartida()) return;
            actionTaken = true;
            GameLog.Line("Se selecciono cargar el ultimo guardado");
            SP.Core.RelojDeJuego.PedirEscala(1f);
            SP.Core.PartidaGuardada.Continuar();
        }

        public void OnRetryClicked()
        {
            if (actionTaken) return;
            if (SP.Red.CampanaEnRed.SoyInvitado) { SP.UI.AlertQueue.Push("REINTENTA EL ANFITRION: ESPERALO ACA O SALÍ", SP.UI.AlertPriority.Alta, 4f); return; }
            actionTaken = true;
            SP.Core.RelojDeJuego.PedirEscala(1f);
            // En la operacion, REINTENTAR vuelve al ultimo punto de control (el de subir al tanque, el de inicio de cada objetivo...):
            // antes reiniciaba la mision entera aunque hubiera guardado.
            if (SceneManager.GetActiveScene().name == SP.Core.PartidaGuardada.EscenaDeLaOperacion && SP.Core.PartidaGuardada.HayPartida())
            {
                GameLog.Line("Se selecciono reintentar: se carga el ultimo punto de control");
                SP.Core.PartidaGuardada.Continuar();
                return;
            }
            GameLog.Line("Se selecciono reintentar");
            SP.Niveles.PuntoDeControlDeNivel.PedirReanudar(SceneManager.GetActiveScene().name);
            SceneLoader.Cargar(SceneManager.GetActiveScene().name);
        }

        public void OnExitClicked()
        {
            if (actionTaken) return;
            actionTaken = true;
            GameLog.Line("Se selecciono salir");
            SP.Core.RelojDeJuego.PedirEscala(1f);
            GameLog.Line("Iniciando escena de menu inicial");
            SceneLoader.Cargar("SC_MainMenu");
        }
    }
}
