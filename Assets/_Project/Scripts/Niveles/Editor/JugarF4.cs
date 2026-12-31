using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Historia;
using SP.Presentation;
using SP.UI.Modos;

namespace SP.EditorTools
{
    // Fase 4, area A: juega en Play el camino real (menu, dialogos, carga completa, cinematica) con entradas simuladas y anota errores de consola,
    // pantallas negras y la duracion de cada cuadro (con el arbol del profiler de los mas largos). En modo batch la ventana del juego no se
    // dibuja: lo que se mide es el juego sin el render por software; las fotos se dibujan aparte y su cuadro no cuenta.
    //   XVFB=1 Tools/Linux/unity_cola.sh f4 -executeMethod SP.EditorTools.JugarF4.Correr -f4 campana -niveles nivel1,nivel2 -salida Logs/f4
    //   XVFB=1 Tools/Linux/unity_cola.sh f4t -executeMethod SP.EditorTools.JugarF4.Correr -f4 tarjetas -salida Logs/f4
    //   XVFB=1 Tools/Linux/unity_cola.sh f4m -executeMethod SP.EditorTools.JugarF4.Correr -f4 modos [-solo rts,moba] -salida Logs/f4
    public static partial class JugarF4
    {
        const string Clave = "sp_jugar_f4";
        const float Tiron = 200f, Analizar = 90f;

        static IEnumerator rutina;
        static string salida;
        static float limite;
        static int fallas, ultimoCuadro = -1;
        static readonly List<string> informe = new List<string>();
        static readonly List<string> errores = new List<string>();
        static string fase = "arranque";
        static int ajenos = 2;   // el cuadro lo alargo esta herramienta (foto, analisis): no cuenta
        static readonly List<(string fase, float ms, float t)> cuadros = new List<(string, float, float)>();
        static double previo;
        static readonly StringBuilder arboles = new StringBuilder();

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            ProfilerDriver.deepProfiling = Tiene("-profundo");   // funcion por funcion: para encontrar la causa, no para medir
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

        static string Arg(string nombre)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }
        static bool Tiene(string nombre) => Array.IndexOf(Environment.GetCommandLineArgs(), nombre) >= 0;

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.frameCount == ultimoCuadro) return;
            ultimoCuadro = Time.frameCount;
            if (rutina == null) Empezar();
            Medir();
            bool sigue;
            try { sigue = rutina.MoveNext() && Time.realtimeSinceStartup < limite; }
            catch (Exception e) { Anotar(false, "excepcion: " + e); sigue = false; }
            if (sigue) return;
            if (Time.realtimeSinceStartup >= limite) Anotar(false, "se acabo el tiempo en " + fase);
            Cerrar();
        }

        static void Empezar()
        {
            salida = Arg("-salida") ?? "Logs/f4";
            Directory.CreateDirectory(salida);
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            Application.logMessageReceived += AlLog;
            if (Directory.Exists(Partidas)) foreach (var p in Directory.GetFiles(Partidas)) partidas[p] = File.ReadAllBytes(p);
            if (!Tiene("-sinperfil"))
            {
                ProfilerDriver.ClearAllFrames(); ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true;
                UnityEngine.Profiling.Profiler.enabled = true;
            }
            limite = Time.realtimeSinceStartup + float.Parse(Arg("-tope") ?? "1500", CultureInfo.InvariantCulture);
            string que = Arg("-f4") ?? "campana";
            rutina = Aplanar(que == "tarjetas" ? Tarjetas() : que == "modos" ? Modos() : que == "pausas" ? Pausas() : que == "pelea" ? Pelea() : que == "terreno" ? Terreno() : que == "finales" ? Finales() : que == "voces" ? Voces() : que == "reparacion" ? Reparacion() : Campana());
            previo = EditorApplication.timeSinceStartup;
        }

        // Jugar la Operacion pisa la partida guardada, que esta en el repositorio: al terminar queda como estaba.
        const string Partidas = "Registros/Partidas";
        static readonly Dictionary<string, byte[]> partidas = new Dictionary<string, byte[]>();
        static void DevolverPartidas()
        {
            if (!Directory.Exists(Partidas)) return;
            foreach (var p in Directory.GetFiles(Partidas)) if (!partidas.ContainsKey(p)) File.Delete(p);
            foreach (var kv in partidas) File.WriteAllBytes(kv.Key, kv.Value);
        }

        static void AlLog(string m, string pila, LogType t)
        {
            if (t != LogType.Error && t != LogType.Exception && t != LogType.Assert) return;
            if ((m + pila).Contains("UnityEditor.Search")) return;   // el buscador del Editor falla solo al arrancar en batch: no es del juego
            File.AppendAllText(Path.Combine(salida, "errores.txt"), fase + ": " + m + "\n" + pila + "\n");
            errores.Add(fase + ": " + m.Split('\n')[0] + " | " + string.Join(" < ", pila.Split('\n').Where(l => l.Contains("SP.") || l.Contains("Assets/")).Take(3)));
        }

        static void Cerrar()
        {
            foreach (var g in cuadros.GroupBy(c => c.fase))
            {
                var ms = g.Select(c => c.ms).OrderBy(x => x).ToArray();
                informe.Add($"CUADROS {g.Key}: n={ms.Length} mediana={ms[ms.Length / 2]:0} p99={ms[(int)(ms.Length * 0.99f)]:0} max={ms[ms.Length - 1]:0} ms, de mas de {Tiron:0}: {ms.Count(x => x > Tiron)}");
            }
            foreach (var e in errores.Distinct()) { fallas++; informe.Add("ERROR " + e); }
            informe.Insert(0, (fallas == 0 ? "OK" : "FALLO") + $" {fallas} fallas");
            File.WriteAllLines(Path.Combine(salida, "informe.txt"), informe);
            File.WriteAllText(Path.Combine(salida, "arboles.txt"), arboles.ToString());
            File.WriteAllLines(Path.Combine(salida, "cuadros.tsv"), cuadros.Select(c => c.fase + "\t" + c.t.ToString("0.00", CultureInfo.InvariantCulture) + "\t" + c.ms.ToString("0", CultureInfo.InvariantCulture)));
            foreach (var l in informe) Debug.Log("[F4] " + l);
            DevolverPartidas(); ProfilerDriver.deepProfiling = false;
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(fallas == 0 ? 0 : 1);
        }

        static void Anotar(bool bien, string texto)
        {
            if (!bien) fallas++;
            informe.Add((bien ? "OK    " : "FALLA ") + texto);
            Debug.Log("[F4] " + informe[informe.Count - 1]);
        }

        static IEnumerator Aplanar(IEnumerator raiz)
        {
            var pila = new Stack<IEnumerator>();
            pila.Push(raiz);
            while (pila.Count > 0)
            {
                if (!pila.Peek().MoveNext()) { pila.Pop(); continue; }
                if (pila.Peek().Current is IEnumerator otro) pila.Push(otro); else yield return null;
            }
        }

        static IEnumerator Cuadros(int n) { for (int i = 0; i < n; i++) yield return null; }
        static IEnumerator Segundos(float s) { float fin = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < fin) yield return null; }
        static IEnumerator Hasta(Func<bool> listo, float tope) { float fin = Time.realtimeSinceStartup + tope; while (!listo() && Time.realtimeSinceStartup < fin) yield return null; }

        // ------------------------------------------------------------ cuadros
        static float lentoMs; static int esperar;
        static void Medir()
        {
            if (Tiene("-profundo"))
            {
                // Cada cuadro profundo pesa muchos MB: se perfila solo la pelea y se tira lo viejo.
                bool toca = fase.EndsWith("/pelea");
                if (UnityEngine.Profiling.Profiler.enabled != toca) { UnityEngine.Profiling.Profiler.enabled = ProfilerDriver.enabled = toca; }
                if (toca && esperar == 0 && Time.frameCount % 40 == 0) ProfilerDriver.ClearAllFrames();
            }
            double ahora = EditorApplication.timeSinceStartup;
            float ms = (float)((ahora - previo) * 1000.0);
            previo = ahora;
            if (ajenos > 0) { ajenos--; return; }
            cuadros.Add((fase, ms, Time.realtimeSinceStartup));
            if (ms >= Analizar && ProfilerDriver.enabled && ms > lentoMs) { lentoMs = ms; esperar = 3; }   // el perfil de un cuadro llega un par despues
            if (esperar == 0 || --esperar > 0) return;
            Arbol(lentoMs); lentoMs = 0f;
            File.WriteAllText(Path.Combine(salida, "arboles.txt"), arboles.ToString());   // por si la corrida se corta
            ajenos = 2; previo = EditorApplication.timeSinceStartup;
        }

        static void Arbol(float ms)
        {
            int b = ProfilerDriver.lastFrameIndex, cual = -1; float mayor = 0f;
            for (int f = Mathf.Max(ProfilerDriver.firstFrameIndex, b - 6); f <= b; f++)
                using (var v = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnTotalTime, false))
                    if (v != null && v.valid && v.frameTimeMs > mayor) { mayor = v.frameTimeMs; cual = f; }
            arboles.AppendLine($"=== {fase} t={Time.realtimeSinceStartup:0.00} medido={ms:0} ms, profiler={mayor:0} ms");
            if (cual < 0) return;
            using (var v = ProfilerDriver.GetHierarchyFrameDataView(cual, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnTotalTime, false))
                Bajar(v, v.GetRootItemID(), 0, Mathf.Max(8f, mayor * 0.08f));
        }

        static void Bajar(HierarchyFrameDataView v, int id, int prof, float minimo)
        {
            if (prof > (Tiene("-profundo") ? 60 : 16)) return;
            var hijos = new List<int>();
            v.GetItemChildren(id, hijos);
            foreach (var h in hijos)
            {
                float ms = v.GetItemColumnDataAsFloat(h, HierarchyFrameDataView.columnTotalTime);
                if (ms < minimo) continue;
                arboles.Append(' ', prof * 2).Append(ms.ToString("0")).Append(" ms ").Append(v.GetItemName(h))
                    .Append("  propio ").Append(v.GetItemColumnDataAsFloat(h, HierarchyFrameDataView.columnSelfTime).ToString("0")).Append(" basura ").AppendLine(v.GetItemColumnData(h, HierarchyFrameDataView.columnGcMemory));
                Bajar(v, h, prof + 1, minimo);
            }
        }

        // ------------------------------------------------------------ entradas: se encolan en la actualizacion dinamica, como las del sistema
        static Keyboard teclado; static Mouse raton; static Touchscreen tactil;
        static readonly Queue<Action> cola = new Queue<Action>();

        static void AlActualizar()
        {
            if (InputState.currentUpdateType != InputUpdateType.Dynamic || cola.Count == 0) return;
            cola.Dequeue()();
        }

        static IEnumerator Vaciar()
        {
            InputSystem.onBeforeUpdate -= AlActualizar; InputSystem.onBeforeUpdate += AlActualizar;
            while (cola.Count > 0) yield return null;
            yield return Cuadros(2);
            InputSystem.onBeforeUpdate -= AlActualizar;
        }

        static IEnumerator Tecla(Key k)
        {
            if (teclado == null || !teclado.added) teclado = InputSystem.AddDevice<Keyboard>("TecladoF4");
            teclado.MakeCurrent();
            cola.Enqueue(() => InputSystem.QueueStateEvent(teclado, new KeyboardState(k)));
            cola.Enqueue(() => InputSystem.QueueStateEvent(teclado, new KeyboardState()));
            yield return Vaciar();
        }

        static IEnumerator Clic(Vector2 p)
        {
            if (raton == null || !raton.added) raton = InputSystem.AddDevice<Mouse>("RatonF4");
            raton.MakeCurrent();
            cola.Enqueue(() => InputSystem.QueueStateEvent(raton, new MouseState { position = p }));
            cola.Enqueue(() => InputSystem.QueueStateEvent(raton, new MouseState { position = p }.WithButton(MouseButton.Left)));
            cola.Enqueue(() => InputSystem.QueueStateEvent(raton, new MouseState { position = p }));
            yield return Vaciar();
        }

        static IEnumerator Toque(Vector2 p)
        {
            if (tactil == null || !tactil.added) tactil = InputSystem.AddDevice<Touchscreen>("TactilF4");
            tactil.MakeCurrent();
            cola.Enqueue(() => InputSystem.QueueStateEvent(tactil, new TouchState { touchId = 1, phase = UnityEngine.InputSystem.TouchPhase.Began, position = p }));
            cola.Enqueue(() => InputSystem.QueueStateEvent(tactil, new TouchState { touchId = 1, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = p }));
            yield return Vaciar();
        }

        // ------------------------------------------------------------ fotos: mundo + lienzos, y cuanto se ve (para detectar el negro)
        static float Foto(string nombre, bool guardar = true)
        {
            ajenos = 2;
            if (Tiene("-sinfotos")) { ajenos = 0; return 1f; }   // para medir cuadros sin que las fotos ensucien
            const int W = 960, H = 540;
            var mundo = RenderTexture.GetTemporary(W, H, 24); var todo = RenderTexture.GetTemporary(W, H, 24);
            var principal = SP.Core.CamaraPrincipal.Actual != null ? SP.Core.CamaraPrincipal.Actual : Camera.main;
            if (principal == null) principal = Camera.allCameras.OrderBy(c => c.depth).FirstOrDefault();
            if (principal != null) { var antes = principal.targetTexture; principal.targetTexture = mundo; principal.Render(); principal.targetTexture = antes; }
            var go = new GameObject("CamaraDeFotoF4", typeof(Camera)); go.transform.position = new Vector3(0f, 5000f, 0f);
            var cam = go.GetComponent<Camera>(); cam.enabled = false; cam.orthographic = true; cam.orthographicSize = H / 2f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 10f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.targetTexture = todo;
            var fondo = new GameObject("FondoF4", typeof(Canvas), typeof(RawImage)); var cf = fondo.GetComponent<Canvas>();
            cf.renderMode = RenderMode.ScreenSpaceCamera; cf.worldCamera = cam; cf.planeDistance = 1f; cf.sortingOrder = -32000;
            fondo.GetComponent<RawImage>().texture = mundo; fondo.GetComponent<RawImage>().enabled = principal != null;
            var lienzos = Resources.FindObjectsOfTypeAll<Canvas>().Where(c => c.gameObject.scene.IsValid() && c.isActiveAndEnabled && c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay).ToArray();
            foreach (var c in lienzos) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 1f; }
            Canvas.ForceUpdateCanvases(); cam.Render(); Canvas.ForceUpdateCanvases(); cam.Render();
            var previa = RenderTexture.active; RenderTexture.active = todo;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = previa;
            if (guardar) File.WriteAllBytes(Path.Combine(salida, nombre + ".jpg"), tex.EncodeToJPG(80));
            var px = tex.GetPixels32(); int vistos = 0;
            for (int i = 0; i < px.Length; i += 7) if (px[i].r + px[i].g + px[i].b > 45) vistos++;
            foreach (var c in lienzos) if (c != null) { c.renderMode = RenderMode.ScreenSpaceOverlay; c.worldCamera = null; }
            Canvas.ForceUpdateCanvases();
            cam.targetTexture = null; UnityEngine.Object.DestroyImmediate(go); UnityEngine.Object.DestroyImmediate(fondo); UnityEngine.Object.DestroyImmediate(tex);
            RenderTexture.ReleaseTemporary(mundo); RenderTexture.ReleaseTemporary(todo);
            return vistos / (px.Length / 7f);
        }

        // ------------------------------------------------------------ A1: la campaña desde el menu
        static IEnumerator Campana()
        {
            SP.UI.Transiciones.ForzarCompletas = true;
            ProgresoDeHistoria.OlvidarVistas();
            DirectorDeHistoria.Encender();
            fase = "menu"; yield return Segundos(2f);
            var modo = CatalogoDeModos.Todos.First(m => m.Id == "campana");
            foreach (var id in (Arg("-niveles") ?? "nivel1,nivel2").Split(','))
            {
                var mapa = modo.MapaPorId(id);
                Desbloquear();
                fase = id + "/entrar";
                CatalogoDeModos.Entrar(modo, mapa);
                yield return Hasta(() => EscenaDeHistoria.Activa != null, 10f);
                var e = EscenaDeHistoria.Activa;
                Anotar(e != null, id + ": aparece la escena de dialogos");
                if (e != null) { fase = id + "/dialogos"; yield return Dialogos(e, id); }
                fase = id + "/carga";
                yield return Hasta(() => SceneManager.GetActiveScene().name == mapa.Escena, 90f);
                Anotar(SceneManager.GetActiveScene().name == mapa.Escena, id + ": carga " + mapa.Escena);
                fase = id + "/carga encima";
                yield return Cuadros(3); Foto(id + "_carga_encima");
                yield return Hasta(() => !LoadingScreenController.Encima, 20f);
                Anotar(!LoadingScreenController.Encima, $"{id}: la carga se quedo {LoadingScreenController.UltimosSegundosEncima:0.0} s despues de activar la escena");
                fase = id + "/cinematica";
                float tope = Time.realtimeSinceStartup + 240f, desde = Time.time, proxima = desde + 0.3f; int n = 0;
                float dura = float.Parse(Arg("-cine") ?? "16", CultureInfo.InvariantCulture);
                while (Time.time - desde < dura && Time.realtimeSinceStartup < tope)
                {
                    yield return null;
                    if (Time.time < proxima) continue;
                    proxima = Time.time + 1.5f;
                    float visto = Foto($"{id}_cine_{n++:00}");
                    if (visto < 0.02f) Anotar(false, $"{id}: pantalla negra en la cinematica, foto {n - 1}");
                }
                yield return Tecla(Key.Enter); yield return Segundos(1.5f);
                Foto(id + "_juego");
                fase = id + "/juego"; yield return Segundos(5f);
                fase = id + "/volver"; SP.Core.SceneLoader.Cargar("SC_MainMenu");
                yield return Hasta(() => SceneManager.GetActiveScene().name == "SC_MainMenu" && !LoadingScreenController.Encima, 60f);
                yield return Segundos(1f);
                Anotar(Foto(id + "_menu") > 0.05f, id + ": vuelve al menu");
            }
        }

        // A1: la primera pelea de cada nivel, a velocidad real y por el camino del jugador (carga completa): el piloto camina, tira y explota cosas.
        static IEnumerator Pelea()
        {
            SP.UI.Transiciones.ForzarCompletas = true;
            fase = "menu"; yield return Segundos(1.5f);
            float dura = float.Parse(Arg("-pelea") ?? "40", CultureInfo.InvariantCulture);
            var modo = CatalogoDeModos.Todos.First(m => m.Id == "campana");
            foreach (var id in (Arg("-niveles") ?? "nivel1,nivel2,nivel3,nivel4,nivel5").Split(','))
            {
                var mapa = modo.MapaPorId(id);
                SP.Core.PartidaGuardada.ModoPrueba = true; SP.Operacion.CinematicaDeRapel.YaVista = true;
                fase = id + "/carga"; SP.Core.SceneLoader.Cargar(mapa.Escena);
                yield return Hasta(() => SceneManager.GetActiveScene().name == mapa.Escena && LoadingScreenController.Encima, 60f);
                yield return Hasta(() => !LoadingScreenController.Encima, 40f);
                fase = id + "/pelea";
                var piloto = Piloto(modo, mapa);
                int tiros = 0, explosiones = 0;
                var oyente1 = SP.Core.EventBus.Instance.Subscribe<SP.Core.ShotFiredEvent>(_ => tiros++);
                var oyente2 = SP.Core.EventBus.Instance.Subscribe<SP.Core.GrenadeExplodedEvent>(_ => explosiones++);
                float fin = Time.realtimeSinceStartup + dura, granada = Time.realtimeSinceStartup + 6f;
                while (Time.realtimeSinceStartup < fin)
                {
                    if (piloto() != null) break;
                    var d = SP.Player.PlayerInputDriver.Activo;
                    if (Time.realtimeSinceStartup > granada && d != null && d.Brain != null && d.Brain.Current != null)
                    {
                        granada = Time.realtimeSinceStartup + 9f;
                        InputSystem.onBeforeUpdate -= AlActualizar; InputSystem.onBeforeUpdate += AlActualizar;
                        if (teclado == null || !teclado.added) teclado = InputSystem.AddDevice<Keyboard>("TecladoF4");
                        cola.Enqueue(() => InputSystem.QueueStateEvent(teclado, new KeyboardState(Key.G)));
                        for (int i = 0; i < 12; i++) cola.Enqueue(() => { });
                        cola.Enqueue(() => InputSystem.QueueStateEvent(teclado, new KeyboardState()));
                    }
                    yield return null;
                }
                InputSystem.onBeforeUpdate -= AlActualizar;
                oyente1.Dispose(); oyente2.Dispose();
                Anotar(tiros > 0, $"{id}: hubo pelea (tiros {tiros}, granadas {explosiones})");
                fase = id + "/volver"; SP.Core.RelojDeJuego.PedirEscala(1f); SP.Core.SceneLoader.Cargar("SC_MainMenu");
                yield return Hasta(() => SceneManager.GetActiveScene().name == "SC_MainMenu" && !LoadingScreenController.Encima, 60f);
                yield return Segundos(0.5f);
            }
        }

        // Las dos cinematicas de apertura: se pausan con Esc, siguen donde estaban y se saltean (Enter en la intro; ESPACIO o el dedo mantenidos en el helicoptero).
        static IEnumerator Pausas()
        {
            fase = "menu"; yield return Segundos(1.5f);
            foreach (var escena in new[] { "SC_Gameplay", "SC_Operacion", "SC_Operacion" })
            {
                bool dedo = escena == "SC_Operacion" && SP.Operacion.CinematicaDeRapel.YaVista;
                SP.Operacion.CinematicaDeRapel.YaVista = false;
                string id = escena + (dedo ? " (dedo)" : ""); fase = id;
                SP.Core.PartidaGuardada.ModoPrueba = true;
                if (SceneManager.GetActiveScene().name != "SC_MainMenu") { SP.Core.SceneLoader.Cargar("SC_MainMenu"); yield return Hasta(() => SceneManager.GetActiveScene().name == "SC_MainMenu", 60f); }
                SP.Core.SceneLoader.Cargar(escena);
                yield return Hasta(() => SceneManager.GetActiveScene().name == escena, 60f);
                yield return Cuadros(5);
                bool EnCurso() => escena == "SC_Gameplay" ? UnityEngine.Object.FindAnyObjectByType<SP.Mision.CinematicaDeIntro>() is var c && c != null && c.EnCurso : SP.Operacion.CinematicaDeRapel.Activa;
                Anotar(EnCurso(), id + ": arranca la cinematica");
                yield return Segundos(1.6f);
                yield return Tecla(Key.Escape); yield return Cuadros(5);
                Anotar(Pausa.Abierta && Time.timeScale == 0f && EnCurso(), $"{id}: Esc pausa la cinematica (abierta={Pausa.Abierta}, reloj={Time.timeScale})");
                var cam = SP.Core.CamaraPrincipal.Actual.transform; var donde = cam.position;
                yield return Segundos(0.6f);
                Anotar((cam.position - donde).magnitude < 0.001f, id + ": en pausa la camara queda quieta");
                Foto("pausa_" + escena);
                yield return Clic(new Vector2(4f, 4f)); yield return Tecla(Key.Space); yield return Cuadros(4);
                if (Pausa.Abierta) yield return Tecla(Key.Escape);
                yield return Cuadros(6);
                Anotar(!Pausa.Abierta && Mathf.Approximately(Time.timeScale, 1f) && EnCurso(), $"{id}: continua (abierta={Pausa.Abierta}, reloj={Time.timeScale}, en curso={EnCurso()})");
                if (escena == "SC_Operacion")
                {
                    float antes = SP.Operacion.CinematicaDeRapel.Instancia.Tiempo;   // en la toma 1 la camara solo gira: se mira el reloj de la cinematica
                    yield return Segundos(0.5f);
                    Anotar(SP.Operacion.CinematicaDeRapel.Activa && SP.Operacion.CinematicaDeRapel.Instancia.Tiempo > antes, id + ": el vuelo sigue desde donde estaba");
                }
                if (escena == "SC_Gameplay") yield return Tecla(Key.Enter);
                else if (!dedo)
                {
                    cola.Enqueue(() => InputSystem.QueueStateEvent(teclado, new KeyboardState(Key.Space))); yield return Vaciar();
                    yield return Segundos(1.3f);
                    cola.Enqueue(() => InputSystem.QueueStateEvent(teclado, new KeyboardState())); yield return Vaciar();
                }
                else
                {
                    if (tactil == null || !tactil.added) tactil = InputSystem.AddDevice<Touchscreen>("TactilF4");
                    var p = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
                    cola.Enqueue(() => InputSystem.QueueStateEvent(tactil, new TouchState { touchId = 1, phase = UnityEngine.InputSystem.TouchPhase.Began, position = p })); yield return Vaciar();
                    yield return Segundos(1.3f);
                    cola.Enqueue(() => InputSystem.QueueStateEvent(tactil, new TouchState { touchId = 1, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = p })); yield return Vaciar();
                }
                yield return Cuadros(4);
                Anotar(!EnCurso(), id + ": se saltea");
                yield return Segundos(1f);
                Anotar(SP.Player.PlayerInputDriver.Activo != null && SP.Player.PlayerInputDriver.Activo.enabled, id + ": el jugador recupera el control");
                yield return SalirPorLaPausa(id);
            }
            SP.Tutorial.TutorialManager.ModoSimple = false;
            fase = "SC_Tutorial"; SP.Core.SceneLoader.Cargar("SC_Tutorial");
            yield return Hasta(() => SceneManager.GetActiveScene().name == "SC_Tutorial", 60f);
            yield return Segundos(3f);
            yield return SalirPorLaPausa("tutorial completo");
        }

        // Como una persona, sin piloto: Esc, VOLVER AL MENU y confirmar.
        static IEnumerator SalirPorLaPausa(string id)
        {
            yield return Tecla(Key.Escape); yield return Segundos(0.7f);
            Anotar(Pausa.Abierta && Time.timeScale == 0f, $"{id}: jugando, Esc abre la pausa (abierta={Pausa.Abierta}, reloj={Time.timeScale})");
            Foto("salida_" + id.Replace(' ', '_'));
            bool toco = Tocar("VOLVER AL MEN");
            yield return Segundos(0.7f);
            if (SceneManager.GetActiveScene().name != "SC_MainMenu") Tocar("SALIR", "VOLVER AL MEN");
            yield return Hasta(() => SceneManager.GetActiveScene().name == "SC_MainMenu", 40f);
            Anotar(toco && SceneManager.GetActiveScene().name == "SC_MainMenu", id + ": VOLVER AL MENÚ lleva al menú");
        }

        static void Desbloquear()
        {
            foreach (var n in new[] { SP.Core.ProgresoDeNiveles.IdOperacion, SP.Core.ProgresoDeNiveles.IdNivel3, SP.Core.ProgresoDeNiveles.IdNivel4 })
                if (!SP.Core.ProgresoDeNiveles.EstaCompleto(n)) SP.Core.ProgresoDeNiveles.Completar(n, 100f);
        }

        // Pasa la escena linea por linea: espacio, clic y dedo por turno; el ultimo cierra.
        static IEnumerator Dialogos(EscenaDeHistoria e, string id)
        {
            yield return Segundos(0.9f);
            string[] como = { "espacio", "clic", "toque" };
            int total = e.Total;
            for (int i = 0; i < total && !e.Cerrada; i++)
            {
                Anotar(e.Indice == i, $"{id}: linea {i + 1}/{total} a la vista (esta en {e.Indice + 1})");
                yield return Segundos(0.6f);
                if (i < 3) Foto($"{id}_dialogo_{i + 1}");
                string c = como[i % 3];
                for (int k = 0; k < 2; k++)   // la primera completa el texto, la segunda pasa
                {
                    if (c == "espacio") yield return Tecla(Key.Space);
                    else if (c == "clic") yield return Clic(new Vector2(Screen.width * 0.5f, Screen.height * 0.4f));
                    else yield return Toque(new Vector2(Screen.width * 0.5f, Screen.height * 0.4f));
                }
                Anotar(e.Cerrada || e.Indice == i + 1, $"{id}: con {c} avanza de la linea {i + 1}");
                if (!e.Cerrada && e.Indice == i) yield return Hasta(() => e.Cerrada || e.Indice > i, 15f);
            }
            Anotar(e.Cerrada && EscenaDeHistoria.Activa == null, id + ": la escena se cierra al terminar");
        }

        // ------------------------------------------------------------ A2: todas las tarjetas de historia
        static IEnumerator Tarjetas()
        {
            fase = "menu"; yield return Segundos(2f);
            int n = 0;
            var escenas = GuionDeCampana.Capitulos.SelectMany(c => new[] { (c, Momento.Antes), (c, Momento.Despues) }).ToList();
            foreach (FinalDeCampana f in Enum.GetValues(typeof(FinalDeCampana))) escenas.Add((GuionDeCampana.EscenaFinal(f), Momento.Despues));
            foreach (var (c, m) in escenas)
            {
                string id = c.Id + "/" + m;
                fase = id;
                bool fin = false;
                var e = EscenaDeHistoria.Abrir(c, m, () => fin = true);
                yield return Segundos(0.5f);
                int desde = fallas;
                for (int i = 0; i < e.Total && !e.Cerrada; i++)
                {
                    if (e.Indice != i) Anotar(false, $"{id}: se esperaba la linea {i + 1} y esta la {e.Indice + 1}");
                    e.IrA(i); Canvas.ForceUpdateCanvases();
                    foreach (var t in e.GetComponentsInChildren<Text>())
                        if (t.text.Length > 0 && t.cachedTextGenerator.characterCountVisible < t.text.Length) Anotar(false, $"{id} linea {i + 1}: el texto «{t.name}» sale cortado ({t.cachedTextGenerator.characterCountVisible}/{t.text.Length})");
                    if (i == 0) { float v = Foto("tarjeta_" + c.Id + "_" + m); if (v < 0.3f) Anotar(false, $"{id}: casi no se ve ({v:0.00})"); }
                    int medio = (n + i) % 3;
                    if (medio == 0) yield return Tecla(Key.Space);
                    else if (medio == 1)
                    {
                        if (i > 0) yield return Segundos(0.6f);   // un clic pegado al toque anterior se descarta a proposito (eco del navegador)
                        yield return Clic(new Vector2(Screen.width * 0.5f, Screen.height * 0.4f));
                    }
                    else yield return Toque(new Vector2(Screen.width * 0.5f, Screen.height * 0.4f));
                    if (!e.Cerrada && e.Indice == i) Anotar(false, $"{id}: no avanza de la linea {i + 1} con {new[] { "espacio", "clic", "toque" }[medio]}");
                    if (!e.Cerrada && e.Indice == i) { e.Cerrar(true); break; }
                }
                yield return Cuadros(2);
                Anotar(fin && EscenaDeHistoria.Activa == null && fallas == desde && Mathf.Approximately(Time.timeScale, 1f), $"{id}: {e.Total} lineas se ven, avanzan y cierran");
                // Saltar: con clic en el boton y con el dedo. Esc abre la pausa.
                var s = EscenaDeHistoria.Abrir(c, m);
                yield return Segundos(0.6f);
                var boton = s.GetComponentsInChildren<Button>().First(b => b.name == "Saltar");
                var centro = RectTransformUtility.WorldToScreenPoint(null, ((RectTransform)boton.transform).TransformPoint(((RectTransform)boton.transform).rect.center));
                if (n % 3 == 0)
                {
                    int linea = s.Indice;
                    yield return Tecla(Key.Escape); yield return Cuadros(3);
                    bool pauso = Pausa.Abierta && Time.timeScale == 0f;
                    yield return Tecla(Key.Escape); yield return Cuadros(4);
                    Anotar(pauso && !Pausa.Abierta && !s.Cerrada && s.Indice == linea, $"{id}: Esc pausa y continua en la misma linea (pauso={pauso}, abierta={Pausa.Abierta}, cerrada={s.Cerrada})");
                    yield return Segundos(0.6f);   // la pausa se va con un fundido y mientras tanto tapa los clics
                    Anotar(Cursor.lockState != CursorLockMode.Locked, $"{id}: al continuar el puntero queda libre ({Cursor.lockState})");
                    yield return Clic(centro);
                }
                else if (n % 3 == 1) yield return Clic(centro); else yield return Toque(centro);
                Anotar(s.Cerrada && s.Saltada, $"{id}: se saltea con {new[] { "clic en el boton", "clic en el boton", "toque en el boton" }[n % 3]}");
                if (!s.Cerrada) s.Saltar();
                yield return Cuadros(2);
                n++;
            }
        }
    }
}
