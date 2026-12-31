using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SP.Secuencias
{
    // Solo con "-secuenciarecorrido <carpeta>": recorre menu -> carga -> mision -> pausa -> resultado como una persona, con un teclado y un
    // mouse virtuales del Input System (los clics pasan por el EventSystem de verdad). Lo unico que no hace a mano es jugar los minutos de
    // cada mision: ese tramo lo vuela el piloto automatico. Deja recorrido.txt y capturas, y cierra con codigo 1 si algo no respondio.
    public sealed class RecorridoSecuencia : MonoBehaviour
    {
        public const string Argumento = "-secuenciarecorrido";
        public static bool Activo => Array.IndexOf(Environment.GetCommandLineArgs(), Argumento) >= 0;

        static RecorridoSecuencia actual;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => actual = null;

        const float TopeEnSegundos = 900f;   // con dibujo por software son unos 8 minutos: con 420 cortaba antes de la parte de la historia
        const string TarjetaDeVehiculos = "Modo_vehiculos";
        Keyboard teclado;
        Mouse raton;
        readonly HashSet<Key> teclas = new HashSet<Key>();
        Vector2 puntero, delta;
        bool boton;
        string carpeta;
        int fallas, errores, cargas;
        readonly Dictionary<string, int> premios = new Dictionary<string, int>();

        public static void Empezar()
        {
            if (actual != null) return;
            var go = new GameObject("RecorridoSecuencia");
            DontDestroyOnLoad(go);
            actual = go.AddComponent<RecorridoSecuencia>();
        }

        void Start()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, Argumento);
            carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/recorrido";
            Directory.CreateDirectory(carpeta);
            File.WriteAllText(Path.Combine(carpeta, "recorrido.txt"), "");
            var ajustes = InputSystem.settings;
            ajustes.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            ajustes.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            Application.runInBackground = true;
            teclado = InputSystem.AddDevice<Keyboard>("RecorridoTeclado");
            raton = InputSystem.AddDevice<Mouse>("RecorridoMouse");
            Time.captureDeltaTime = 1f / 30f;
            foreach (var id in new[] { "moto", "lancha", "artillero" }) premios[id] = PlayerPrefs.GetInt("sp_secuencia_" + id, 0);
            Application.logMessageReceived += Registro;
            SceneManager.sceneLoaded += AlCargar;
            StartCoroutine(Correr());
        }

        void AlCargar(Scene e, LoadSceneMode m) { if (e.name == SP.Core.SceneLoader.EscenaDeCarga) cargas++; }

        void Registro(string texto, string pila, LogType tipo)
        {
            if (tipo == LogType.Log || tipo == LogType.Warning) return;
            if (pila.Contains("UnityEditor.Search") && !pila.Contains("SP.")) return;
            errores++;
            Anotar("ERROR: " + texto);
        }

        void Anotar(string linea)
        {
            File.AppendAllText(Path.Combine(carpeta, "recorrido.txt"), linea + "\n");
            Debug.Log("[Recorrido] " + linea);
        }

        bool Ver(bool ok, string que)
        {
            if (!ok) fallas++;
            Anotar((ok ? "OK    " : "FALLA ") + que);
            return ok;
        }

        // El estado se reenvia cada cuadro, como un dispositivo de verdad que sigue apretado.
        void Update()
        {
            // Si la corrutina se corta (algo que no aparecio), no dejar el proceso colgado.
            if (Time.realtimeSinceStartup > TopeEnSegundos) { Anotar("FALLA el recorrido no termino en " + TopeEnSegundos + " s"); fallas++; Salir(); return; }
            if (teclado == null) return;
            if (Keyboard.current != teclado) teclado.MakeCurrent();
            if (Mouse.current != raton) raton.MakeCurrent();
            var k = new KeyboardState();
            foreach (var t in teclas) k.Set(t, true);
            InputSystem.QueueStateEvent(teclado, k);
            var r = new MouseState { position = puntero, delta = delta };
            if (boton) r = r.WithButton(MouseButton.Left);
            InputSystem.QueueStateEvent(raton, r);
        }

        IEnumerator Cuadros(int n) { for (int i = 0; i < n; i++) yield return null; }

        IEnumerator Tecla(Key k, int cuadros = 3)
        {
            teclas.Add(k);
            yield return Cuadros(cuadros);
            teclas.Remove(k);
            yield return Cuadros(3);
        }

        IEnumerator Esperar(Func<bool> listo, string que, int tope = 1200)
        {
            for (int i = 0; i < tope && !listo(); i++) yield return null;
            Ver(listo(), que);
        }

        static Button Buscar(string nombre)
        {
            foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var b in raiz.GetComponentsInChildren<Button>(false))
                    if (b.name == nombre) return b;
            return null;
        }

        static Secuencia Mision()
        {
            foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects())
                if (raiz.TryGetComponent(out Secuencia s) && s.Hud != null) return s;
            return null;
        }

        IEnumerator Clic(string nombre)
        {
            yield return Cuadros(5);
            var b = Buscar(nombre);
            if (!Ver(b != null && b.interactable, "aparece el boton " + nombre)) yield break;
            var rt = (RectTransform)b.transform;
            var lienzo = b.GetComponentInParent<Canvas>().rootCanvas;
            var camara = lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : lienzo.worldCamera;
            puntero = RectTransformUtility.WorldToScreenPoint(camara, rt.TransformPoint(rt.rect.center));
            bool pulsado = false;
            UnityEngine.Events.UnityAction marca = () => pulsado = true;
            b.onClick.AddListener(marca);
            yield return Cuadros(3);
            boton = true;
            yield return Cuadros(3);
            boton = false;
            yield return Cuadros(5);
            Ver(pulsado, "el clic del mouse llega a " + nombre);
        }

        // [fase 3, sub40] El camino del jugador cambio: menu -> JUGAR -> tarjeta de vehiculos -> animacion de logro -> pantalla de mapas con
        // las tres misiones (antes: boton MODOS y la ventana propia del modulo). Las misiones son ahora las fichas "Mapa_moto", etc.
        IEnumerator AbrirVentana()
        {
            yield return Cuadros(5);
            if (!SP.UI.Inicio.PreguntaDeTutorial.Respondida) PlayerPrefs.SetString(SP.UI.Inicio.PreguntaDeTutorial.Clave, SP.UI.Inicio.PreguntaDeTutorial.RespuestaNo);
            if (Buscar(TarjetaDeVehiculos) == null) { yield return Clic("PlayButton"); yield return Cuadros(30); }
            yield return Clic(TarjetaDeVehiculos);
            yield return Esperar(() => Buscar(Ficha(Catalogo.Escenas[0])) != null, "despues de la animacion de logro aparecen las misiones");
            yield return Cuadros(30);
        }

        static string Ficha(string escena) => "Mapa_" + escena.Substring("Secuencia_".Length).ToLowerInvariant();

        IEnumerator EntrarA(string escena)
        {
            yield return Esperar(() => SceneManager.GetActiveScene().name == escena && Mision() != null, "carga la escena " + escena);
        }

        IEnumerator SaltarCinematica(Secuencia s, FaseDeSecuencia despues)
        {
            teclas.Add(Key.Space);
            for (int i = 0; i < 90 && s.Fase != despues; i++) yield return null;
            teclas.Remove(Key.Space);
            Ver(s.Fase == despues, "mantener ESPACIO salta la cinematica (" + s.Id + " -> " + despues + ")");
            yield return Cuadros(3);
        }

        IEnumerator Manejar(Secuencia s)
        {
            float lado = s.Lateral, avance = s.Avance, calor = s.Calor;
            var mira = s.Camara.transform.forward;
            teclas.Add(Key.D); teclas.Add(Key.W); boton = true; delta = new Vector2(12f, 0f);
            yield return Cuadros(8);
            delta = Vector2.zero;
            float calorEnFuego = s.Calor;
            yield return Cuadros(8);
            teclas.Clear(); boton = false;
            Ver(s.Avance > avance + 2f, $"{s.Id}: avanza ({avance:0} -> {s.Avance:0})");
            Ver(s.Lateral > lado + 0.5f, $"{s.Id}: la tecla D mueve el vehiculo ({lado:0.0} -> {s.Lateral:0.0})");
            Ver(calorEnFuego > calor, $"{s.Id}: el clic izquierdo dispara (calor {calorEnFuego:0.00})");
            Ver(Vector3.Angle(mira, s.Camara.transform.forward) > 3f, $"{s.Id}: el mouse gira la mira ({Vector3.Angle(mira, s.Camara.transform.forward):0} grados)");
        }

        // Fase 3: la ventana de pausa es la comun de todo el juego (PauseController). Antes este recorrido buscaba los botones de
        // la ventana propia del modo por su rotulo ("CONTINUAR", "MENU PRINCIPAL"); ahora los fijos se llaman como en la pausa
        // comun (ContinueButton, MenuButton y la confirmacion YesButton) y los propios del modo (REINICIAR, HORIZONTE ESTABLE)
        // conservan su rotulo como nombre. Se mide lo mismo: Esc abre y frena, Esc y CONTINUAR reanudan, el horizonte cambia sin
        // salir, REINICIAR recarga y la salida vuelve al menu sin dejar el juego frenado (ahora, ademas, confirmando).
        const string BotonContinuar = "ContinueButton", BotonSalir = "MenuButton", BotonConfirmarSalida = "YesButton";

        IEnumerator Pausar(Secuencia s)
        {
            yield return Tecla(Key.Escape);
            Ver(s.Pausado && Time.timeScale == 0f && Buscar(BotonContinuar) != null, s.Id + ": ESC abre la pausa y frena el juego");
        }

        // El tramo largo: lo vuela el piloto y despues se le devuelve el control a la persona.
        IEnumerator Terminar(Secuencia s, string boton = "MENU PRINCIPAL")
        {
            s.Automatico = true;
            int paso = 0;
            while (s.Fase != FaseDeSecuencia.Final && s.Caidas < 5 && s.Tiempo < 700f)
            {
                var c = new Control();
                s.Pilotar(ref c);
                s.Paso(c, 1f / 30f);
                if (++paso % 30 == 0) yield return null;
            }
            s.Automatico = false;
            Ver(s.Fase == FaseDeSecuencia.Final, $"{s.Id}: el piloto llega al final ({s.Tiempo:0}s de mision)");
            yield return Cuadros(3);
            yield return SaltarCinematica(s, FaseDeSecuencia.Completada);
            Ver(Buscar(boton) != null && Cursor.visible, s.Id + ": pantalla de resultado con el mouse libre");
        }

        IEnumerator Correr()
        {
            string[] escenas = Catalogo.Escenas;
            yield return Cuadros(30);
            yield return Foto("1_menu");
            yield return AbrirVentana();
            yield return Foto("2_ventana");
            yield return Clic(SP.UI.Inicio.PantallaDeMapas.NombreDeVolver);
            yield return Cuadros(40);
            Ver(Buscar(Ficha(escenas[0])) == null, "VOLVER cierra la ventana");
            yield return AbrirVentana();
            int antes = cargas;
            yield return Clic(Ficha(escenas[0]));
            yield return EntrarA(escenas[0]);
            Ver(cargas > antes, "paso por la pantalla de carga");
            var s = Mision();
            Ver(s.Fase == FaseDeSecuencia.Intro, "arranca con la cinematica");
            yield return Foto("3_cinematica");
            yield return SaltarCinematica(s, FaseDeSecuencia.Jugando);
            yield return Manejar(s);
            yield return Foto("4_juego");

            yield return Pausar(s);
            yield return Foto("5_pausa");
            float quieto = s.Avance;
            yield return Cuadros(20);
            Ver(s.Avance == quieto, "en pausa no avanza");
            yield return Tecla(Key.Escape);
            Ver(!s.Pausado && Time.timeScale == 1f, "ESC otra vez la cierra");
            yield return Pausar(s);
            yield return Clic(BotonContinuar);
            Ver(!s.Pausado && Time.timeScale == 1f, "CONTINUAR reanuda");
            yield return Pausar(s);
            bool comodidad = s.Comodidad;
            yield return Clic(comodidad ? "HORIZONTE ESTABLE: SI" : "HORIZONTE ESTABLE: NO");
            Ver(s.Comodidad != comodidad && s.Pausado, "la opcion de horizonte estable cambia sin salir de la pausa");
            yield return Foto("5b_pausa_horizonte");
            s.PonerComodidad(comodidad);
            yield return Clic("REINICIAR");
            var vieja = s;
            int semilla = s.Semilla;
            yield return Esperar(() => vieja == null && Mision() != null, "REINICIAR vuelve a cargar la mision");
            s = Mision();
            Ver(s.Fase == FaseDeSecuencia.Intro && s.Avance < 1f && Time.timeScale == 1f, "arranca de cero");
            Ver(s.Semilla != semilla, $"cada partida sortea su semilla ({semilla} -> {s.Semilla})");

            for (int i = 0; i < escenas.Length; i++)
            {
                if (i > 0)
                {
                    yield return EntrarA(escenas[i]);
                    s = Mision();
                }
                yield return SaltarCinematica(s, FaseDeSecuencia.Jugando);
                if (i > 0) { yield return Manejar(s); yield return Pausar(s); yield return Tecla(Key.Escape); }
                yield return Terminar(s);
                yield return Foto("6_resultado_" + s.Id);
                if (i == 0)
                {
                    yield return Clic("REPETIR");
                    var anterior = s;
                    yield return Esperar(() => anterior == null && Mision() != null, "REPETIR vuelve a cargar la mision");
                    s = Mision();
                    yield return SaltarCinematica(s, FaseDeSecuencia.Jugando);
                    yield return Terminar(s);
                }
                if (i + 1 < escenas.Length) yield return Clic("SIGUIENTE MISION");
            }

            yield return Clic("MENU PRINCIPAL");
            yield return Esperar(() => SceneManager.GetActiveScene().name == "SC_MainMenu" && Buscar("PlayButton") != null, "MENU PRINCIPAL vuelve al menu");
            yield return AbrirVentana();
            var primera = Buscar(Ficha(escenas[0]));
            // Antes la ventana decia "(completada)"; la ficha de la pantalla de mapas dice "(COMPLETADO)". Se mide lo mismo.
            Ver(primera != null && primera.GetComponentInChildren<Text>().text.Contains(SP.UI.Inicio.PantallaDeMapas.TextoHecho), "el menu marca la mision completada");
            yield return Foto("7_menu_completadas");
            yield return Clic(Ficha(escenas[1]));
            yield return EntrarA(escenas[1]);
            s = Mision();
            yield return SaltarCinematica(s, FaseDeSecuencia.Jugando);
            yield return Pausar(s);
            yield return Clic(BotonSalir);
            yield return Clic(BotonConfirmarSalida);
            yield return Esperar(() => SceneManager.GetActiveScene().name == "SC_MainMenu" && Time.timeScale == 1f && !AudioListener.pause, "desde la pausa vuelve al menu sin quedar frenado");

            // Desde la historia: sin menu, y con aviso de como termino.
            bool? gano = null;
            foreach (bool abandona in new[] { true, false })
            {
                gano = null;
                MisionDeCampana.Lanzar("moto", g => { gano = g; SP.Core.SceneLoader.Cargar("SC_MainMenu"); });
                yield return EntrarA(escenas[0]);
                s = Mision();
                yield return SaltarCinematica(s, FaseDeSecuencia.Jugando);
                // La salida de la pausa comun se llama igual en todos lados; aca su rotulo dice ABANDONAR MISIÓN y tambien se confirma.
                if (abandona) { yield return Pausar(s); yield return Clic(BotonSalir); yield return Clic(BotonConfirmarSalida); }
                else { yield return Terminar(s, "CONTINUAR"); yield return Clic("CONTINUAR"); }
                Ver(gano == !abandona, "la historia recibe " + (abandona ? "derrota al abandonar" : "victoria al continuar"));
                yield return Esperar(() => SceneManager.GetActiveScene().name == "SC_MainMenu" && Time.timeScale == 1f, "la historia decide adonde volver");
            }

            foreach (var p in premios) if (p.Value == 0) PlayerPrefs.DeleteKey("sp_secuencia_" + p.Key);
            PlayerPrefs.Save();
            Anotar($"FIN fallas={fallas} errores={errores}");
            Salir();
        }

        void Salir()
        {
            Application.logMessageReceived -= Registro;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(fallas + errores == 0 ? 0 : 1);
#else
            Application.Quit(fallas + errores == 0 ? 0 : 1);
#endif
        }

        // Foto de lo que se veria: los lienzos del menu pasan un momento a una camara propia para poder renderizarlos en modo batch.
        IEnumerator Foto(string nombre)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) yield break;
            var mision = Mision();
            Camera camara = mision != null ? mision.Camara : null, temporal = null;
            var cambiados = new List<(Canvas, RenderMode, Camera, float)>();
            var textura = new RenderTexture(1280, 720, 24);
            if (camara == null)
            {
                temporal = camara = new GameObject("CamaraDeFoto").AddComponent<Camera>();
                camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = new Color(0.07f, 0.09f, 0.13f);
                camara.targetTexture = textura;   // antes de pasarle los lienzos, para que se midan con este tamano
                foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects())
                    foreach (var l in raiz.GetComponentsInChildren<Canvas>(false))
                        if (l.isRootCanvas && l.renderMode != RenderMode.WorldSpace) { cambiados.Add((l, l.renderMode, l.worldCamera, l.planeDistance)); l.renderMode = RenderMode.ScreenSpaceCamera; l.worldCamera = camara; l.planeDistance = 1f; }
            }
            var antes = temporal != null ? null : camara.targetTexture;
            camara.targetTexture = textura;
            yield return Cuadros(6);
            // En el menu la camara de la foto ya dibujo sola en la textura: pedirle otro dibujo aparte cerraba el Editor (SIGSEGV).
            if (temporal == null) RenderPipeline.SubmitRenderRequest(camara, new RenderPipeline.StandardRequest { destination = textura });
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var activa = RenderTexture.active;
            RenderTexture.active = textura;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = activa;
            File.WriteAllBytes(Path.Combine(carpeta, nombre + ".png"), img.EncodeToPNG());
            camara.targetTexture = antes;
            foreach (var (l, modo, anterior, plano) in cambiados) { l.renderMode = modo; l.worldCamera = anterior; l.planeDistance = plano; }
            if (temporal != null) Destroy(temporal.gameObject);
            Destroy(textura); Destroy(img);
            yield return Cuadros(4);
        }
    }
}
