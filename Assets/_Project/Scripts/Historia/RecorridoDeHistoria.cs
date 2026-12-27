using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Ambiente;
using SP.Secuencias;

namespace SP.Historia
{
    // Solo con "-historiaauto <carpeta>": juega la campana entera en Play, capitulo por capitulo, y anota lo que pasa. Las misiones en
    // vehiculo y las de clima las juegan sus propios pilotos; en las de escuadra no hay piloto aca y la victoria se fuerza.
    public sealed class RecorridoDeHistoria : MonoBehaviour
    {
        public const string Argumento = "-historiaauto";
        const float Dt = 1f / 30f;

        static readonly StringBuilder informe = new StringBuilder();
        string carpeta;
        Keyboard teclado;
        int fallas;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, Argumento);
            if (i < 0) return;
            var go = new GameObject("RecorridoDeHistoria");
            DontDestroyOnLoad(go);
            go.AddComponent<RecorridoDeHistoria>().carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/historiaauto";
        }

        void Anotar(string s) { informe.AppendLine(s); Debug.Log("[RecorridoDeHistoria] " + s); }
        void Exigir(bool bien, string que) { if (!bien) { fallas++; Anotar("FALLA " + que); } }

        static IEnumerator Segundos(float s) { float fin = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < fin) yield return null; }
        static IEnumerator Hasta(Func<bool> listo, float tope) { float fin = Time.realtimeSinceStartup + tope; while (!listo() && Time.realtimeSinceStartup < fin) yield return null; }

        IEnumerator Tecla(Key k)
        {
            InputSystem.QueueStateEvent(teclado, new KeyboardState(k)); yield return null; yield return null;
            InputSystem.QueueStateEvent(teclado, new KeyboardState()); yield return null;
        }

        static T EnLaEscena<T>() where T : Component
        {
            foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects()) { var c = raiz.GetComponentInChildren<T>(true); if (c != null) return c; }
            return null;
        }

        // Los lienzos se dibujan con una camara aparte, lejos del mapa, sobre una textura: sirve con y sin pantalla. No se usa la camara
        // de la mision: hacerlo cerraba el Editor. Que la radio no tape el HUD se mide aparte (LoQueTapa).
        void Foto(string nombre)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var cam = new GameObject("CamaraDeFoto").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
            cam.transform.position = new Vector3(0f, 5000f, 0f);
            var rt = new RenderTexture(960, 540, 24); cam.targetTexture = rt;
            var lienzos = DeTodas<Canvas>().Where(c => c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay).ToArray();
            foreach (var c in lienzos) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 1f; }
            Canvas.ForceUpdateCanvases(); cam.Render(); Canvas.ForceUpdateCanvases(); cam.Render();
            var antes = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(960, 540, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); tex.Apply();
            RenderTexture.active = antes;
            File.WriteAllBytes(Path.Combine(carpeta, nombre + ".png"), tex.EncodeToPNG());
            foreach (var c in lienzos) { c.renderMode = RenderMode.ScreenSpaceOverlay; c.worldCamera = null; }
            cam.targetTexture = null; Destroy(cam.gameObject); Destroy(rt); Destroy(tex);
        }

        static Rect EnPantalla(Graphic g)
        {
            var e = new Vector3[4]; g.rectTransform.GetWorldCorners(e);
            var lienzo = g.canvas.rootCanvas;
            var cam = lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : lienzo.worldCamera;
            Vector2 a = RectTransformUtility.WorldToScreenPoint(cam, e[0]), b = RectTransformUtility.WorldToScreenPoint(cam, e[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        // Textos e imagenes visibles de otros lienzos que quedan debajo de la tarjeta de radio (sin contar velos de pantalla entera).
        string LoQueTapa()
        {
            var radio = GrupoDeRadio();
            if (radio == null) return "sin radio";
            var tarjeta = EnPantalla(radio.GetComponent<Image>());
            var tapados = DeTodas<Graphic>()
                .Where(g => g.enabled && g.canvas != null && g.canvas.enabled && g.canvas.renderMode != RenderMode.WorldSpace && !g.transform.IsChildOf(radio.transform.parent)
                    && g.color.a * g.canvasRenderer.GetInheritedAlpha() > 0.05f && (!(g is Text t) || t.text.Length > 0))
                .Where(g => { var r = EnPantalla(g); return r.width * r.height < Screen.width * Screen.height * 0.5f && r.Overlaps(tarjeta); })
                .Select(g => { var r = EnPantalla(g); return $"{g.canvas.rootCanvas.name}/{g.name}(x {r.xMin / Screen.width:0.00}-{r.xMax / Screen.width:0.00}, y {r.yMin / Screen.height:0.00}-{r.yMax / Screen.height:0.00})"; }).Distinct().ToArray();
            string donde = $"tarjeta x {tarjeta.xMin / Screen.width:0.00}-{tarjeta.xMax / Screen.width:0.00}, y {tarjeta.yMin / Screen.height:0.00}-{tarjeta.yMax / Screen.height:0.00}, pantalla {Screen.width}x{Screen.height}";
            return (tapados.Length == 0 ? "nada" : string.Join(", ", tapados)) + " [" + donde + "]";
        }

        // La escena abierta: foto, [Esc] y afuera.
        IEnumerator Escena(string foto, string id, Momento m)
        {
            yield return Hasta(() => EscenaDeHistoria.Activa != null, 30f);
            var e = EscenaDeHistoria.Activa;
            Exigir(e != null && e.Capitulo.Id == id && e.Momento == m, $"{foto}: se esperaba {id}/{m}, hay {(e == null ? "nada" : e.Capitulo.Id + "/" + e.Momento)}");
            if (e == null) yield break;
            yield return Segundos(1.5f); Foto(foto);
            yield return Tecla(Key.Escape);
            yield return Segundos(0.3f);
        }

        bool RadioVisible()
        {
            var r = GrupoDeRadio();
            return r != null && r.alpha > 0.99f;
        }

        static CanvasGroup GrupoDeRadio()
        {
            var r = DirectorDeHistoria.Instancia != null ? DirectorDeHistoria.Instancia.Radio : null;
            return r != null ? r.GetComponentInChildren<CanvasGroup>() : null;
        }

        // Todo lo que cuelga de las escenas cargadas y de lo que sobrevive a los cambios de escena (sin barrer el juego entero).
        System.Collections.Generic.IEnumerable<T> DeTodas<T>() where T : Component
        {
            var raices = SceneManager.GetActiveScene().GetRootGameObjects().Concat(gameObject.scene.GetRootGameObjects());
            return raices.SelectMany(r => r.GetComponentsInChildren<T>(false));
        }

        IEnumerator Start()
        {
            Directory.CreateDirectory(carpeta);
            informe.Clear();
            Application.logMessageReceived += (m, s, tipo) => { if (tipo == LogType.Exception) Anotar("EXCEPCION " + m + " | " + s.Split('\n')[0]); };
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            teclado = InputSystem.AddDevice<Keyboard>();
            ProgresoDeHistoria.OlvidarVistas();
            DirectorDeHistoria.Encender();
            yield return Segundos(3f);

            foreach (var c in GuionDeCampana.Capitulos)
            {
                string n = c.Numero.ToString("00") + "_" + c.Id, destino = c.Escenas[0];
                SP.Core.SceneLoader.Cargar(destino);
                yield return Escena(n + "_1_entrada", c.Id, Momento.Antes);
                yield return Hasta(() => SceneManager.GetActiveScene().name == destino, 90f);
                Exigir(SceneManager.GetActiveScene().name == destino, c.Id + ": no cargo " + destino);
                yield return Segundos(2f);
                var secuencia = EnLaEscena<Secuencia>();
                var nivel = EnLaEscena<NivelAmbiente>();
                string como;
                if (secuencia != null)
                {
                    secuencia.Automatico = true;
                    if (secuencia.Fase == FaseDeSecuencia.Intro) secuencia.TerminarCinematica();
                    yield return Volar(secuencia, n);
                    como = $"piloto de vehiculo: {secuencia.Fase}, caidas={secuencia.Caidas}, t={secuencia.Tiempo:0}s";
                }
                else if (nivel != null)
                {
                    nivel.Automatico = true;
                    yield return Caminar(nivel, n);
                    como = $"bot de clima: {nivel.Estado}, t={nivel.Tiempo:0}s";
                }
                else
                {
                    SP.Core.ModoDios.Poner(true);
                    float fin = Time.realtimeSinceStartup + 60f;
                    while (Time.realtimeSinceStartup < fin && (SP.Player.PlayerInputDriver.Activo == null || !SP.Player.PlayerInputDriver.Activo.enabled || SP.Operacion.CinematicaDeOperacion.IntroActiva))
                    { yield return Tecla(Key.K); yield return Segundos(1f); }
                    yield return Hasta(RadioVisible, 40f);
                    Exigir(RadioVisible(), c.Id + ": no se vio la radio");
                    yield return Segundos(0.5f); Anotar($"{n}: la radio tapa: {LoQueTapa()}");
                    Foto(n + "_2_radio");
                    if (c.Numero == 0) { var t = SP.Tutorial.TutorialManager.Instance; Exigir(t != null, "sin tutorial"); if (t != null) typeof(SP.Tutorial.TutorialManager).GetProperty("Terminado").SetValue(t, true); }
                    else { var r = SP.Presentation.GameOutcomeController.Activo; Exigir(r != null, c.Id + ": sin pantalla de resultado"); if (r != null) r.ShowVictory(); }
                    como = "victoria forzada";
                }
                yield return Escena(n + "_3_cierre", c.Id, Momento.Despues);
                Anotar($"{n}: {como}; bajas={RegistroDeCampana.Bajas} derrotas={RegistroDeCampana.Derrotas}");
                SP.Core.ModoDios.Poner(false);
            }
            var final = GuionDeCampana.EscenaFinal(RegistroDeCampana.Final);
            yield return Escena("99_" + final.Id, final.Id, Momento.Despues);
            SP.Core.SceneLoader.Cargar("SC_MainMenu");
            yield return Hasta(() => SceneManager.GetActiveScene().name == "SC_MainMenu", 60f);
            yield return Segundos(2f);
            var diario = DiarioDeHistoria.Abrir(); diario.Ver(GuionDeCampana.Capitulos.Length - 1); yield return Segundos(0.5f); Foto("99_diario");
            diario.Cerrar();
            ProgresoDeHistoria.OlvidarVistas();
            Anotar($"FIN capitulos={GuionDeCampana.Capitulos.Length} final={final.Id} fallas={fallas}");
            File.WriteAllText(Path.Combine(carpeta, "historia.txt"), informe.ToString());
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(fallas == 0 ? 0 : 1);
#else
            Application.Quit(fallas == 0 ? 0 : 1);
#endif
        }

        float deuda;
        int PasosReales()
        {
            deuda += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            int n = (int)(deuda / Dt); deuda -= n * Dt;
            return n;
        }

        // A tiempo real hasta que se vea la radio; despues, varios pasos por cuadro hasta el final.
        IEnumerator Volar(Secuencia s, string n)
        {
            bool vista = false;
            float tope = Time.realtimeSinceStartup + 900f;
            while (s != null && s.Fase != FaseDeSecuencia.Final && s.Fase != FaseDeSecuencia.Completada && Time.realtimeSinceStartup < tope)
            {
                for (int i = 0, pasos = vista ? 12 : PasosReales(); i < pasos; i++)
                {
                    var control = new Control();
                    s.Pilotar(ref control);
                    s.Paso(control, Dt);
                    if (s.Fase == FaseDeSecuencia.Final) break;
                }
                if (!vista && (RadioVisible() || s.Tiempo > 120f))
                {
                    vista = true;
                    Exigir(RadioVisible(), n + ": no se vio la radio");
                    Anotar($"{n}: la radio tapa: {LoQueTapa()}");
                    Foto(n + "_2_radio");
                }
                yield return null;
            }
            Exigir(vista, n + ": la mision termino sin que sonara la radio");
            Exigir(s != null && (s.Fase == FaseDeSecuencia.Final || s.Fase == FaseDeSecuencia.Completada), n + ": el piloto no termino");
            if (s != null && s.Fase == FaseDeSecuencia.Final) s.TerminarCinematica();
        }

        IEnumerator Caminar(NivelAmbiente nivel, string n)
        {
            var bot = new BotAmbiente(nivel);
            bool vista = false;
            float tope = Time.realtimeSinceStartup + 600f;
            while (nivel != null && nivel.Estado == EstadoAmbiente.Jugando && Time.realtimeSinceStartup < tope)
            {
                for (int i = 0, pasos = vista ? 6 : PasosReales(); i < pasos && nivel.Estado == EstadoAmbiente.Jugando; i++) nivel.Paso(bot.Mandar(Dt), Dt);
                if (!vista && (RadioVisible() || nivel.Tiempo > 120f))
                {
                    vista = true;
                    Exigir(RadioVisible(), n + ": no se vio la radio");
                    Anotar($"{n}: la radio tapa: {LoQueTapa()}");
                    Foto(n + "_2_radio");
                }
                yield return null;
            }
            Exigir(vista, n + ": la mision termino sin que sonara la radio");
            Exigir(nivel != null && nivel.Estado == EstadoAmbiente.Ganado, n + ": el bot no gano");
        }
    }
}
