using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SP.Galerias;
using SP.Presentation;
using SP.UI.Modos;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    // TOT-GAL en Play: menu -> MODOS -> GALERIAS -> cada galeria con teclado (20 elementos de 5 familias) -> ESC -> GALERIAS -> ESC -> menu.
    //   XVFB=1 Tools/Linux/unity_cola.sh galrec -executeMethod SP.EditorTools.RecorridoDeGalerias.Correr [-salida carpeta]   (sin -quit)
    // Sin XVFB (-nographics) no saca fotos. Sale con 1 si algo falla.
    public static class RecorridoDeGalerias
    {
        const string Clave = "sp_recorrido_galerias";
        static IEnumerator rutina;
        static string salida;
        static float limite;
        static int fallas;
        static readonly List<string> informe = new List<string>(), errores = new List<string>();

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            if (rutina == null)
            {
                var a = Environment.GetCommandLineArgs();
                int i = Array.IndexOf(a, "-salida");
                salida = i >= 0 && i + 1 < a.Length ? a[i + 1] : "Logs/galerias";
                Directory.CreateDirectory(salida);
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                Application.logMessageReceived += Oir;
                limite = Time.realtimeSinceStartup + 1200f;
                rutina = Aplanar(Todo());
            }
            EditorApplication.QueuePlayerLoopUpdate();
            bool sigue;
            try { sigue = rutina.MoveNext() && Time.realtimeSinceStartup < limite; }
            catch (Exception e) { Anotar(false, "excepcion: " + e); sigue = false; }
            if (sigue) return;
            if (Time.realtimeSinceStartup >= limite) Anotar(false, "se acabo el tiempo");
            informe.Insert(0, (fallas == 0 ? "OK" : "FALLO") + $" {fallas} fallas");
            File.WriteAllLines(salida + "/recorrido.txt", informe);
            SessionState.SetBool(Clave, false);
            Application.logMessageReceived -= Oir;
            EditorApplication.update -= Paso;
            EditorApplication.Exit(fallas == 0 ? 0 : 1);
        }

        static void Oir(string mensaje, string pila, LogType tipo)
        {
            if (tipo != LogType.Exception && tipo != LogType.Error && tipo != LogType.Assert) return;
            if (pila.Contains("UnityEditor.Search") || mensaje.Contains("SearchDatabase") || mensaje.StartsWith("[Recorrido]")) return;
            errores.Add(mensaje.Split('\n')[0]);
        }

        static void Anotar(bool bien, string texto)
        {
            if (!bien) fallas++;
            var linea = (bien ? "OK    " : "FALLA ") + texto;
            informe.Add(linea);
            Debug.Log("[Recorrido] " + linea);
        }

        static IEnumerator Aplanar(IEnumerator raiz)
        {
            var pila = new Stack<IEnumerator>();
            pila.Push(raiz);
            while (pila.Count > 0)
            {
                if (!pila.Peek().MoveNext()) { pila.Pop(); continue; }
                if (pila.Peek().Current is IEnumerator hijo) { pila.Push(hijo); continue; }
                yield return null;
            }
        }

        static IEnumerator Cuadros(int n) { int meta = Time.frameCount + n; while (Time.frameCount < meta) yield return null; }
        static IEnumerator Segundos(float s) { float t = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < t) yield return null; }
        static IEnumerator Esperar(Func<bool> listo, float tope) { float t = Time.realtimeSinceStartup + tope; while (!listo() && Time.realtimeSinceStartup < t) yield return null; }
        static string Escena => SceneManager.GetActiveScene().name;
        static void Apretar(GameObject go) => ExecuteEvents.Execute(go, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);

        static PantallaDeGalerias Panel => PantallaDeGalerias.Actual;
        static bool PanelAbierto => Panel != null && Panel.gameObject.activeInHierarchy;

        static IEnumerator Todo()
        {
            yield return Cuadros(10);
            SceneManager.LoadScene("SC_MainMenu");
            yield return Cuadros(3);
            yield return Segundos(1.5f);
            var lienzo = MainMenuController.Activo.transform.parent;
            // [fase 3, sub40] Los modos se abren con JUGAR (el boton MODOS ya no esta a la vista); la pregunta del tutorial se da por contestada.
            if (!SP.UI.Inicio.PreguntaDeTutorial.Respondida) PlayerPrefs.SetString(SP.UI.Inicio.PreguntaDeTutorial.Clave, SP.UI.Inicio.PreguntaDeTutorial.RespuestaNo);
            Apretar(lienzo.Find("PlayButton").gameObject);
            yield return Cuadros(3);
            yield return Segundos(0.5f);
            var modos = lienzo.Find(PantallaDeModos.NombreDelPanel).GetComponent<PantallaDeModos>();
            int i = Array.FindIndex(CatalogoDeModos.Todos, m => m.Id == "galerias");
            yield return Foto("modos");
            Apretar(modos.Tarjetas[i].gameObject);
            yield return Cuadros(3);
            yield return Segundos(SP.UI.Inicio.AnimacionDeLogro.Duracion + 0.5f);   // animacion de logro antes de la ventana
            Anotar(PanelAbierto, "la tarjeta GALERIAS de MODOS abre la pantalla");
            yield return Foto("galerias");

            for (int g = 0; g < ListaDeGalerias.Todas.Count; g++)
            {
                var clave = ListaDeGalerias.Todas[g].Clave;
                errores.Clear();
                if (!PanelAbierto) { Anotar(false, clave + ": no esta la pantalla GALERIAS"); yield break; }
                Apretar(Panel.Tarjetas[g].gameObject);
                yield return Esperar(() => Escena == VisorDeGaleria.Escena && VisorDeGaleria.Actual != null, 60f);
                var v = VisorDeGaleria.Actual;
                if (v == null) { Anotar(false, clave + ": no abre"); yield break; }
                yield return Segundos(1f);
                Anotar(v.Exhibidor.Clave == clave, $"{clave}: abre ({v.TextoDeTitulo})");
                yield return Foto(clave + "_1");

                // Teclado de verdad: flechas para recorrer. 5 familias seguidas y repartidas, 4 elementos cada una.
                var vistos = new HashSet<string>();
                var familias = new HashSet<string>();
                var cuadros = new List<float>();
                EditorApplication.CallbackFunction medir = () => cuadros.Add(Time.unscaledDeltaTime * 1000f);
                EditorApplication.update += medir;
                int saltos = Mathf.Max(1, v.Exhibidor.Familias.Count / 6);
                for (int f = 0; f < 5; f++)
                {
                    for (int e = 0; e < 4; e++)
                    {
                        yield return Tecla(Key.RightArrow);
                        vistos.Add(v.EntradaActual.Id); familias.Add(v.FamiliaActual);
                        if (v.Exhibidor.Acciones.Count > 0) yield return Tecla((Key)((int)Key.Digit1 + e % v.Exhibidor.Acciones.Count));
                        yield return Segundos(0.3f);
                    }
                    if (f == 1) yield return Foto(clave + "_2");
                    if (f == 3) yield return Foto(clave + "_3");
                    for (int s = 0; s < (f == 0 ? 1 : saltos); s++) v.SiguienteFamilia(1);
                    yield return Tecla(Key.DownArrow);
                }
                EditorApplication.update -= medir;
                cuadros.Sort();
                if (cuadros.Count > 0) informe.Add($"INFO  {clave}: cuadro mediana {cuadros[cuadros.Count / 2]:0.0} ms, p95 {cuadros[(int)(cuadros.Count * 0.95f)]:0.0} ms (Editor, dibujo por software)");
                Anotar(vistos.Count >= 15 && familias.Count >= 5, $"{clave}: recorridos {vistos.Count} elementos de {familias.Count} familias con las flechas");

                float yaw = v.Camara.transform.eulerAngles.y;
                v.Orbitar(40f, 0f); v.Acercar(0.7f);
                yield return Segundos(0.3f);
                Anotar(Mathf.Abs(Mathf.DeltaAngle(yaw, v.Camara.transform.eulerAngles.y)) > 20f, clave + ": la camara orbita");

                yield return Tecla(Key.Escape);
                yield return Esperar(() => Escena == "SC_MainMenu" && PanelAbierto, 60f);
                yield return Segundos(0.5f);
                Anotar(Escena == "SC_MainMenu" && PanelAbierto, clave + ": ESC vuelve a GALERIAS");
                bool limpio = VisorDeGaleria.Actual == null && Time.timeScale == 1f && SP.Core.ActorRegistry.All.Count == 0
                    && !SP.Vehicles.Vehicle.Todos.Any(x => x != null) && SP.Mil.Fx.Controlador.FxMil.Activos == 0;
                Anotar(limpio, $"{clave}: estado limpio (actores {SP.Core.ActorRegistry.All.Count}, efectos {SP.Mil.Fx.Controlador.FxMil.Activos}, timeScale {Time.timeScale})");
                Anotar(errores.Count == 0, $"{clave}: {errores.Count} errores en consola" + (errores.Count > 0 ? ", el primero: " + errores[0] : ""));
            }
            yield return Tecla(Key.Escape);
            Anotar(!PanelAbierto, "ESC en GALERIAS vuelve al menu");
            yield return Foto("menu_al_volver");
        }

        static IEnumerator Foto(string nombre)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) yield break;
            yield return Cuadros(2);
            var camara = SP.Core.CamaraPrincipal.Actual;
            if (camara == null) yield break;
            var lienzos = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude)
                .Where(c => c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay).ToList();
            var rt = new RenderTexture(960, 540, 24);
            var antes = camara.targetTexture;
            camara.targetTexture = rt;
            foreach (var c in lienzos) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camara; c.planeDistance = camara.nearClipPlane + 0.02f; }
            yield return Cuadros(2);
            Canvas.ForceUpdateCanvases();
            camara.Render();
            var previo = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(960, 540, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); tex.Apply();
            RenderTexture.active = previo;
            File.WriteAllBytes($"{salida}/{nombre}.jpg", tex.EncodeToJPG(82));
            camara.targetTexture = antes;
            foreach (var c in lienzos) c.renderMode = RenderMode.ScreenSpaceOverlay;
            rt.Release(); UnityEngine.Object.DestroyImmediate(tex); UnityEngine.Object.DestroyImmediate(rt);
        }

        // Como en RecorridoDeModos: teclado propio y eventos encolados en la actualizacion dinamica.
        static int pasoDeTecla;
        static Key teclaPedida;
        static Keyboard teclado;

        static void EncolarTecla()
        {
            if (InputState.currentUpdateType != InputUpdateType.Dynamic || pasoDeTecla == 0) return;
            if (pasoDeTecla == 2) InputSystem.QueueStateEvent(teclado, new KeyboardState(teclaPedida));
            else InputSystem.QueueStateEvent(teclado, new KeyboardState());
            pasoDeTecla--;
        }

        static IEnumerator Tecla(Key tecla)
        {
            if (teclado == null || !teclado.added) teclado = InputSystem.AddDevice<Keyboard>("TecladoDePrueba");
            teclado.MakeCurrent();
            teclaPedida = tecla; pasoDeTecla = 2;
            InputSystem.onBeforeUpdate -= EncolarTecla;
            InputSystem.onBeforeUpdate += EncolarTecla;
            yield return Cuadros(5);
            InputSystem.onBeforeUpdate -= EncolarTecla;
        }
    }
}
