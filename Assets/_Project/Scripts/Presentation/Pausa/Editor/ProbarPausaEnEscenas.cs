using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.EditorTools
{
    // Fase 3 (sub42): con el juego en marcha, entra a cada escena de juego del build, aprieta Esc de verdad (un teclado del
    // sistema de entrada) y mide: se abre la pausa, el tiempo se detiene, Esc otra vez la cierra y el tiempo vuelve a como
    // estaba; despues simula que el navegador suelta el puntero (solo debe pausar donde el juego lo queria capturado) y toca el
    // boton tactil de PAUSA. Informe: Logs/pausa_escenas.tsv. Capturas (con XVFB=1): Logs/pausa_escenas/<escena>.png.
    //   XVFB=1 Tools/Linux/unity_cola.sh pausaesc -executeMethod SP.EditorTools.ProbarPausaEnEscenas.Correr -pausaescenas [-pausasolo SC_RTS,SC_Moba]
    public static class ProbarPausaEnEscenas
    {
        public const string Argumento = "-pausaescenas", Informe = "Logs/pausa_escenas.tsv", Capturas = "Logs/pausa_escenas";
        const float Dt = 0.05f;
        // No son partidas: el menu, la carga y los visores (bestiario, galerias), donde Esc vuelve un paso y no hay nada que pausar.
        static readonly string[] SinPartida = { "SC_MainMenu", "SC_Loading", "SC_Zombi_Desfile", "SC_GaleriaVfx", "SC_Galeria" };
        // Piezas del entorno que SC_Operacion carga de forma aditiva: sueltas no son una partida (la partida es SC_Operacion).
        static readonly string[] Aditivas = { "SC_Operacion_Cuarteles", "SC_Operacion_Ruta", "SC_Operacion_Ciudad" };
        // Las capturas en los cinco tamanos del pedido ("todo entra"): -pausafotos <carpeta>.
        static readonly (int w, int h)[] Tamanos = { (1280, 720), (960, 540), (1920, 1080), (844, 390), (390, 844) };

        static Stack<IEnumerator> pila;
        static int ultimoCuadro = -1, fallas;
        static readonly StringBuilder informe = new StringBuilder("escena\tmecanismo\tlista_en_cuadros\tesc_abre\ttiempo_detenido\tsonido_en_pausa\tesc_cierra\tescala_al_cerrar\tpuntero_perdido\tboton_tactil\tresultado\n");
        static Keyboard teclado;
        static InputSettings.BackgroundBehavior fondoAntes;
        static InputSettings.EditorInputBehaviorInPlayMode editorAntes;

        public static void Correr()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), Argumento) >= 0) EditorApplication.update += Avanzar;
        }

        static void Avanzar()
        {
            if (!EditorApplication.isPlaying || Time.frameCount < 3) return;
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.frameCount == ultimoCuadro) return;
            ultimoCuadro = Time.frameCount;
            if (pila == null) { pila = new Stack<IEnumerator>(); pila.Push(Recorrido()); }
            try
            {
                var actual = pila.Peek();
                if (!actual.MoveNext()) { pila.Pop(); return; }
                if (actual.Current is IEnumerator otro) pila.Push(otro);
            }
            catch (Exception e)
            {
                Debug.LogError("[PausaEscenas] " + e);
                fallas++; pila.Pop();
                if (pila.Count == 0) Terminar();
            }
        }

        static IEnumerator Cuadros(int n) { for (int i = 0; i < n; i++) yield return null; }

        static IEnumerator Esc()
        {
            InputSystem.QueueStateEvent(teclado, new KeyboardState(Key.Escape));
            yield return null;
            InputSystem.QueueStateEvent(teclado, new KeyboardState());
            yield return Cuadros(3);
        }

        static string[] Elegidas()
        {
            var todas = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => Path.GetFileNameWithoutExtension(s.path)).ToArray();
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, "-pausasolo");
            if (i < 0 || i + 1 >= a.Length) return todas;
            var solo = a[i + 1].Split(',');
            return todas.Where(solo.Contains).ToArray();
        }

        static IEnumerator Recorrido()
        {
            Time.captureDeltaTime = Dt;
            Application.runInBackground = true;
            // Sin foco de ventana (Xvfb, por lotes) el sistema de entrada descarta los eventos salvo que se le diga lo contrario.
            fondoAntes = InputSystem.settings.backgroundBehavior; editorAntes = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            teclado = InputSystem.AddDevice<Keyboard>("TecladoDePrueba");
            Directory.CreateDirectory(Capturas);
            string carpetaDeFotos = Arg("-pausafotos");
            if (carpetaDeFotos != null)
            {
                Directory.CreateDirectory(carpetaDeFotos);
                yield return Fotos(carpetaDeFotos);
                Terminar();
                yield break;
            }
            foreach (var extra in new[] { Historia(), CinematicaDeZombis() })
            {
                while (true)
                {
                    bool sigue;
                    try { sigue = extra.MoveNext(); }
                    catch (Exception e) { Debug.LogError("[PausaEscenas] " + e); fallas++; break; }
                    if (!sigue) break;
                    yield return extra.Current;
                }
                if (PauseController.Activo != null && PauseController.Activo.IsPaused) PauseController.Activo.CerrarSinAvisar();
                Time.timeScale = 1f; AudioListener.pause = false;
            }
            foreach (var escena in Elegidas())
            {
                IEnumerator una = Una(escena);
                // Una escena que rompe no corta el recorrido de las demas.
                while (true)
                {
                    bool sigue;
                    try { sigue = una.MoveNext(); }
                    catch (Exception e) { Debug.LogError("[PausaEscenas] " + escena + ": " + e); Fila(escena, "excepcion", -1, "", "", "", "", "", "", "", "FALLA " + e.GetType().Name); fallas++; break; }
                    if (!sigue) break;
                    yield return una.Current;
                }
                // Cada escena arranca limpia: nada frenado ni mudo aunque la anterior haya fallado a mitad.
                if (PauseController.Activo != null && PauseController.Activo.IsPaused) PauseController.Activo.CerrarSinAvisar();
                VigiaDePausa.JugadorRealDePrueba = null; VigiaDePausa.CapturadoDePrueba = null; BotonDePausaTactil.Forzar = false;
                Time.timeScale = 1f; AudioListener.pause = false;
            }
            Terminar();
        }

        static void Fila(string escena, string mecanismo, int cuadros, string abre, string detenido, string sonido, string cierra, string escala, string puntero, string tactil, string resultado)
        {
            informe.Append(escena).Append('\t').Append(mecanismo).Append('\t').Append(cuadros).Append('\t').Append(abre).Append('\t').Append(detenido).Append('\t').Append(sonido).Append('\t')
                .Append(cierra).Append('\t').Append(escala).Append('\t').Append(puntero).Append('\t').Append(tactil).Append('\t').Append(resultado).Append('\n');
            Debug.Log("[PausaEscenas] " + escena + ": " + resultado + " (" + mecanismo + ")");
            Directory.CreateDirectory("Logs");
            File.WriteAllText(Informe, informe.ToString());
        }

        static void Terminar()
        {
            informe.Append(fallas == 0 ? "OK" : "FALLO " + fallas).Append('\n');
            File.WriteAllText(Informe, informe.ToString());
            Time.captureDeltaTime = 0f;
            if (teclado != null) { InputSystem.settings.backgroundBehavior = fondoAntes; InputSystem.settings.editorInputBehaviorInPlayMode = editorAntes; InputSystem.RemoveDevice(teclado); teclado = null; }
            if (Application.isBatchMode) EditorApplication.Exit(fallas == 0 ? 0 : 1);
            else EditorApplication.isPlaying = false;
        }

        // Lo que una persona haria para llegar a la partida: elegir heroe y JUGAR en el MOBA, saltar las cinematicas.
        static void LlegarALaPartida()
        {
            var moba = UnityEngine.Object.FindAnyObjectByType<SP.Moba.JuegoMoba>();
            if (moba != null && moba.Sim == null && moba.Hud != null)
                foreach (var b in moba.Hud.GetComponentsInChildren<Button>(false))
                    if (b.GetComponentsInChildren<Text>(false).Any(t => t.text.StartsWith("JUGAR", StringComparison.OrdinalIgnoreCase))) { b.onClick.Invoke(); break; }
            var zombi = UnityEngine.Object.FindAnyObjectByType<SP.Zombis.JuegoZombi>();
            if (zombi != null && zombi.isActiveAndEnabled && zombi.EnCinematica) zombi.TerminarCinematica();
        }

        static string Arg(string nombre)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }

        // ---------------------------------------------------------------- capturas en los cinco tamanos
        // Todos los lienzos pasan a una camara de interfaz que dibuja en una textura del tamano pedido: el CanvasScaler reparte
        // igual que en una pantalla de esos pixeles. El mundo no se dibuja (fondo liso): lo que se mira es que todo entre.
        static Camera camaraDeFotos;
        static RenderTexture texturaDeFotos;

        static IEnumerator Foto(string carpeta, string nombre, int w, int h)
        {
            if (camaraDeFotos == null)
            {
                var go = new GameObject("CamaraDeFotosDePausa", typeof(Camera));
                UnityEngine.Object.DontDestroyOnLoad(go);
                camaraDeFotos = go.GetComponent<Camera>();
                camaraDeFotos.enabled = false; camaraDeFotos.orthographic = true; camaraDeFotos.clearFlags = CameraClearFlags.SolidColor;
                camaraDeFotos.backgroundColor = new Color(0.16f, 0.2f, 0.24f); camaraDeFotos.nearClipPlane = 0.1f; camaraDeFotos.farClipPlane = 10f;
                go.transform.position = new Vector3(0f, 5000f, 0f);
            }
            if (texturaDeFotos == null || texturaDeFotos.width != w || texturaDeFotos.height != h)
            {
                if (texturaDeFotos != null) { camaraDeFotos.targetTexture = null; texturaDeFotos.Release(); UnityEngine.Object.DestroyImmediate(texturaDeFotos); }
                texturaDeFotos = new RenderTexture(w, h, 24);
                camaraDeFotos.targetTexture = texturaDeFotos;
                camaraDeFotos.orthographicSize = h / 2f;
            }
            for (int vuelta = 0; vuelta < 2; vuelta++)
            {
                foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
                {
                    if (!c.isRootCanvas || c.renderMode == RenderMode.WorldSpace) continue;
                    c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camaraDeFotos; c.planeDistance = 1f;
                }
                yield return Cuadros(12);   // el lienzo toma la medida, la pausa se acomoda y termina el fundido
            }
            Canvas.ForceUpdateCanvases();
            camaraDeFotos.Render();
            var previo = RenderTexture.active;
            RenderTexture.active = texturaDeFotos;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = previo;
            File.WriteAllBytes($"{carpeta}/{nombre}_{w}x{h}.jpg", tex.EncodeToJPG(88));
            UnityEngine.Object.DestroyImmediate(tex);
            Debug.Log($"[PausaEscenas] foto {nombre}_{w}x{h}");
        }

        static IEnumerator Fotos(string carpeta)
        {
            // 1) La pantalla inicial: CONFIGURACIONES (el mismo panel que en la pausa).
            SceneManager.LoadScene("SC_MainMenu");
            yield return Cuadros(60);
            var menu = PauseController.Activo;
            if (menu == null) { fallas++; Debug.LogError("[PausaEscenas] el menu no tiene controlador de configuraciones"); }
            else
            {
                menu.OnSettingsClicked();
                foreach (var (w, h) in Tamanos) yield return Foto(carpeta, "inicial_configuraciones", w, h);
                menu.OnSettingsBackClicked();
            }

            // 2) Un modo con botones propios (vehiculos) y uno de campana: pausa, configuraciones, controles, confirmar y boton tactil.
            foreach (var escena in new[] { "Secuencia_Moto", "SC_TestLevel", "SC_Zombi_N1" })
            {
                SceneManager.LoadScene(escena);
                yield return Cuadros(5);
                PauseController pc = null;
                for (int i = 0; i < 1500; i++)
                {
                    if (SceneManager.GetActiveScene().name == escena) { LlegarALaPartida(); pc = PauseController.Activo; if (pc != null && pc.PuedeAbrirse) break; }
                    yield return null;
                }
                if (pc == null || !pc.PuedeAbrirse) { fallas++; Debug.LogError("[PausaEscenas] sin partida para fotografiar en " + escena); continue; }
                string id = escena == "SC_TestLevel" ? "campana" : escena == "SC_Zombi_N1" ? "salnegra" : "vehiculos";
                BotonDePausaTactil.Forzar = true;
                foreach (var (w, h) in Tamanos) yield return Foto(carpeta, id + "_partida_boton_tactil", w, h);
                BotonDePausaTactil.Forzar = false;
                pc.Abrir(Pausa.PorTecla);
                foreach (var (w, h) in Tamanos) yield return Foto(carpeta, id + "_pausa", w, h);
                pc.OnSettingsClicked();
                foreach (var (w, h) in Tamanos) yield return Foto(carpeta, id + "_pausa_configuraciones", w, h);
                pc.OnSettingsBackClicked();
                pc.OnControlsClicked();
                foreach (var (w, h) in Tamanos) yield return Foto(carpeta, id + "_pausa_controles", w, h);
                pc.OnControlsBackClicked();
                pc.OnMenuClicked();
                foreach (var (w, h) in Tamanos) yield return Foto(carpeta, id + "_pausa_confirmar_salida", w, h);
                pc.OnConfirmExitNo();
                pc.OnContinueClicked();
                yield return Cuadros(20);
            }
        }

        // Fase 4: la escena de historia sobre el menu (sin partida debajo) se pausa igual, no avanza, y al irse le devuelve el
        // controlador al menu.
        static IEnumerator Historia()
        {
            SceneManager.LoadScene("SC_MainMenu");
            yield return Cuadros(60);
            var delMenu = PauseController.Activo;
            var e = SP.Historia.EscenaDeHistoria.Abrir(SP.Historia.GuionDeCampana.Capitulos[0], SP.Historia.Momento.Antes);
            yield return Cuadros(20);
            yield return Esc();
            var pc = PauseController.Activo;
            bool abre = pc != null && pc.IsPaused;
            var mal = new List<string>();
            int linea = e.Indice;
            yield return Cuadros(200);
            if (abre) { mal = ChecksCoherencia.RevisarPausaF4(pc); ScreenCapture.CaptureScreenshot(Capturas + "/historia.png"); }
            if (e.Indice != linea || e.Cerrada) mal.Add("la escena sigue con la pausa abierta");
            yield return Cuadros(2);
            yield return Esc();
            yield return Cuadros(20);
            if (pc != null && pc.IsPaused) mal.Add("Esc no la cierra");
            if (Time.timeScale != 0f) mal.Add("al continuar la historia deja de congelar el juego");
            e.Cerrar(false);
            yield return Cuadros(20);
            if (PauseController.Activo != delMenu) mal.Add("al cerrar la historia el menu no recupera su controlador");
            if (Time.timeScale != 1f) mal.Add("al cerrar queda timeScale " + Time.timeScale);
            foreach (var x in mal) Debug.LogError("[PausaEscenas] historia: " + x);
            bool bien = abre && mal.Count == 0;
            if (!bien) fallas++;
            Fila("historia (sobre SC_MainMenu)", "superpuesto", 20, abre ? "si" : "NO", "", "", "", "", "", "", bien ? "bien" : "FALLA " + string.Join("; ", mal));
        }

        // Fase 4: en medio de una cinematica de zombis Esc pausa y la toma no avanza.
        static IEnumerator CinematicaDeZombis()
        {
            SceneManager.LoadScene("SC_Zombi_N1");
            // En solitario el capitulo lo corre SalNegraDirector (la escuadra); JuegoZombi queda para el cooperativo.
            SP.Zombis.SalNegraDirector director = null;
            for (int i = 0; i < 1500 && (director == null || director.Cine == null || !director.Cine.Activa); i++) { yield return null; director = UnityEngine.Object.FindAnyObjectByType<SP.Zombis.SalNegraDirector>(); }
            var mal = new List<string>();
            bool abre = false;
            if (director == null || director.Cine == null || !director.Cine.Activa) mal.Add("no hubo cinematica");
            else
            {
                yield return Cuadros(20);
                yield return Esc();
                var pc = PauseController.Activo;
                abre = pc != null && pc.IsPaused;
                if (abre) { mal = ChecksCoherencia.RevisarPausaF4(pc); ScreenCapture.CaptureScreenshot(Capturas + "/cinematica_zombis.png"); }
                yield return Cuadros(200);
                if (!director.Cine.Activa) mal.Add("la cinematica termino con la pausa abierta");
                yield return Esc();
                if (pc != null && pc.IsPaused) mal.Add("Esc no la cierra");
            }
            foreach (var x in mal) Debug.LogError("[PausaEscenas] cinematica: " + x);
            bool bien = abre && mal.Count == 0;
            if (!bien) fallas++;
            Fila("cinematica (SC_Zombi_N1)", "SalNegraDirector", 20, abre ? "si" : "NO", "", "", "", "", "", "", bien ? "bien" : "FALLA " + string.Join("; ", mal));
        }

        static IEnumerator Una(string escena)
        {
            if (Aditivas.Contains(escena)) { Fila(escena, "pieza aditiva", 0, "", "", "", "", "", "", "", "no corresponde (entorno que carga SC_Operacion; la partida es SC_Operacion)"); yield break; }
            if (SinPartida.Contains(escena))
            {
                // Aca Esc no debe pausar nada (y en el menu el controlador solo presta CONFIGURACIONES).
                if (escena == "SC_Loading") { Fila(escena, "sin partida", 0, "", "", "", "", "", "", "", "no corresponde (pantalla de carga)"); yield break; }
                SceneManager.LoadScene(escena);
                yield return Cuadros(40);
                yield return Esc();
                bool pausado = Time.timeScale == 0f || (PauseController.Activo != null && PauseController.Activo.IsPaused);
                if (pausado) fallas++;
                Fila(escena, "sin partida", 40, pausado ? "si" : "no", "", "", "", "", "", "", pausado ? "FALLA Esc pausa donde no hay partida" : "bien: Esc no pausa (vuelve un paso)");
                yield return Cuadros(20);
                yield break;
            }

            SceneManager.LoadScene(escena);
            yield return Cuadros(5);
            int cuadros = 5;
            PauseController pc = null;
            for (; cuadros < 1500; cuadros++)
            {
                if (SceneManager.GetActiveScene().name == escena)
                {
                    LlegarALaPartida();
                    pc = PauseController.Activo;
                    if (pc != null && pc.PuedeAbrirse) break;
                }
                yield return null;
            }
            if (pc == null || !pc.PuedeAbrirse)
            {
                fallas++;
                Fila(escena, pc == null ? "sin controlador" : "no se puede pausar", cuadros, "no", "", "", "", "", "", "", "FALLA en 1500 cuadros no hubo una partida que se pueda pausar");
                yield break;
            }
            string mecanismo = Pausa.Anfitrion != null ? "anfitrion " + Pausa.Anfitrion.GetType().Name : "jugador de campana";
            bool enRed = Pausa.Anfitrion != null && Pausa.Anfitrion.EnRed;

            yield return Cuadros(10);
            if (!pc.PuedeAbrirse) { for (int i = 0; i < 600 && !pc.PuedeAbrirse; i++) yield return null; }

            // 1) Esc abre y frena.
            float escalaAntes = Time.timeScale;
            yield return Esc();
            bool abre = pc.IsPaused && pc.PanelDePausa != null && pc.PanelDePausa.activeInHierarchy;
            float t0 = Time.time;
            yield return Cuadros(8);
            bool detenido = Time.timeScale == 0f && Time.time == t0;
            bool sonido = AudioListener.pause || enRed;
            yield return Cuadros(12);   // el fundido del panel
            // Fase 4: misma columna, mismos textos, nada dibujado encima.
            var mal = abre ? ChecksCoherencia.RevisarPausaF4(pc) : new List<string>();
            foreach (var x in mal) Debug.LogError("[PausaEscenas] " + escena + ": " + x);
            if (pc.BotonReiniciar == null || !pc.BotonReiniciar.interactable) mal.Add("REINICIAR apagado");
            if (abre) ScreenCapture.CaptureScreenshot(Capturas + "/" + escena + ".png");
            yield return Cuadros(2);

            // 2) Esc otra vez la cierra y el tiempo sigue igual que antes.
            yield return Esc();
            for (int i = 0; i < 300 && pc.PanelDePausa.activeInHierarchy; i++) yield return null;   // el fundido de salida
            bool cierra = !pc.IsPaused && !pc.PanelDePausa.activeInHierarchy && !AudioListener.pause;
            float escalaDespues = Time.timeScale;
            bool escalaBien = Mathf.Approximately(escalaDespues, escalaAntes) || (escalaAntes < 1f && Mathf.Approximately(escalaDespues, 1f));

            // 3) El navegador suelta el puntero: pausa solo donde el juego lo queria capturado.
            string puntero = "";
            bool punteroBien = true;
            if (pc.PuedeAbrirse)
            {
                bool capturado = true;
                VigiaDePausa.JugadorRealDePrueba = true; VigiaDePausa.CapturadoDePrueba = () => capturado;
                yield return Cuadros(3);
                bool loQuiere = pc.JuegoQuiereElPuntero;
                capturado = false;
                yield return Cuadros(3);
                bool pauso = pc.IsPaused;
                // Con la pausa abierta por puntero, varios cuadros despues el puntero sigue libre (nadie lo repone en su Update).
                bool libre = true;
                if (pauso) for (int i = 0; i < 12; i++) { yield return null; if (Cursor.lockState != CursorLockMode.None) libre = false; }
                punteroBien = pauso == loQuiere && libre && (!pauso || (Pausa.UltimoMotivo == Pausa.PorPuntero && Time.timeScale == 0f));
                if (!libre) Debug.LogError("[PausaEscenas] " + escena + ": con la pausa abierta por puntero algo volvio a capturar el mouse");
                puntero = !libre ? "PAUSA PERO EL PUNTERO VUELVE A CAPTURARSE" : loQuiere ? (pauso ? "pausa (el juego lo queria)" : "NO pausa y el juego lo queria") : (pauso ? "PAUSA con cursor libre" : "no pausa (cursor libre a proposito)");
                VigiaDePausa.JugadorRealDePrueba = null; VigiaDePausa.CapturadoDePrueba = null;
                if (pauso) { pc.OnContinueClicked(); yield return Cuadros(15); }
            }

            // 4) Boton tactil de PAUSA (el de la pausa comun, o el de la capa tactil del soldado donde existe).
            string tactil = "";
            bool tactilBien = true;
            if (pc.PuedeAbrirse)
            {
                BotonDePausaTactil.Forzar = true;
                yield return Cuadros(3);
                var capa = SP.Player.MandoTactilVista.Instancia;
                bool comun = pc.BotonTactil != null && pc.BotonTactil.Visible, delSoldado = capa != null && capa.Visible;
                if (comun) { pc.BotonTactil.Boton.onClick.Invoke(); yield return Cuadros(2); }
                tactilBien = (comun && pc.IsPaused && Pausa.UltimoMotivo == Pausa.PorBoton) || (!comun && delSoldado);
                tactil = comun ? (pc.IsPaused ? "boton comun: pausa" : "boton comun: NO pausa") : delSoldado ? "boton de la capa del soldado" : "NO se ve ningun boton";
                BotonDePausaTactil.Forzar = false;
                if (pc.IsPaused) { pc.OnContinueClicked(); yield return Cuadros(15); }
            }

            bool bien = abre && detenido && sonido && cierra && escalaBien && punteroBien && tactilBien && mal.Count == 0;
            if (!bien) fallas++;
            Fila(escena, mecanismo, cuadros, abre ? "si" : "NO", detenido ? "si" : "NO", sonido ? "si" : "NO", cierra ? "si" : "NO",
                escalaAntes.ToString("0.##") + " -> " + escalaDespues.ToString("0.##"), puntero, tactil, bien ? "bien" : "FALLA " + string.Join("; ", mal));
        }
    }
}
