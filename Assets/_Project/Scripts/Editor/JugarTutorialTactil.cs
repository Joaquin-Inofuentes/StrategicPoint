using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using SP.Actors;
using SP.Core;
using SP.Combat;
using SP.Player;
using SP.CameraSystem;
using SP.Tutorial;

namespace SP.EditorTools
{
    // Fase 6: juega el tutorial basico entero SOLO con toques de una pantalla tactil virtual, sin teclado ni mouse conectados.
    // Informe en Logs/tutorial_tactil/informe.txt y capturas 1600x720 de cada paso.
    //   XVFB=1 Tools/Linux/unity_cola.sh tutactil -executeMethod SP.EditorTools.JugarTutorialTactil.Correr   (SIN -quit)
    public static class JugarTutorialTactil
    {
        const string Clave = "sp_tutorial_tactil", Salida = "Logs/tutorial_tactil";
        const int Ancho = 1600, Alto = 720;
        static IEnumerator rutina;
        static readonly List<string> informe = new List<string>();
        static readonly List<TouchState> pendientes = new List<TouchState>();
        static Touchscreen pantalla;
        static int fallas, siguiente = 100;
        static float limite;
        static readonly List<string> prohibidos = new List<string>();

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Tutorial.unity");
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
                Directory.CreateDirectory(Salida);
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                limite = Time.realtimeSinceStartup + 1500f;
                MandoTactilVista.Forzar = true;
                rutina = Aplanar(Jugar());
            }
            EditorApplication.QueuePlayerLoopUpdate();
            bool sigue;
            try { sigue = rutina.MoveNext() && Time.realtimeSinceStartup < limite; }
            catch (Exception e) { Anotar(false, "excepcion: " + e); sigue = false; }
            if (sigue) return;
            if (Time.realtimeSinceStartup >= limite) Anotar(false, "se acabo el tiempo");
            informe.Insert(0, (fallas == 0 ? "OK" : "FALLO") + $" {fallas} fallas");
            File.WriteAllLines(Salida + "/informe.txt", informe);
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(fallas == 0 ? 0 : 1);
        }

        static void Informe(string t) { informe.Add("      " + t); Debug.Log("[TutTactil] " + t); }
        static void Anotar(bool bien, string t)
        {
            if (!bien) fallas++;
            informe.Add((bien ? "OK    " : "FALLA ") + t);
            Debug.Log("[TutTactil] " + informe[informe.Count - 1]);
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
        static void Dedo(int id, Vector2 p, UnityEngine.InputSystem.TouchPhase f) => pendientes.Add(new TouchState { touchId = id, phase = f, position = p });
        static int Apoyar(Vector2 p) { int id = siguiente++; Dedo(id, p, UnityEngine.InputSystem.TouchPhase.Began); return id; }
        static void Mover(int id, Vector2 p) => Dedo(id, p, UnityEngine.InputSystem.TouchPhase.Moved);
        static void Levantar(int id, Vector2 p) => Dedo(id, p, UnityEngine.InputSystem.TouchPhase.Ended);
        static IEnumerator Tocar(Vector2 p, int cuadros = 3) { int id = Apoyar(p); yield return Cuadros(cuadros); Levantar(id, p); yield return Cuadros(4); }

        static PlayerInputDriver Mando => PlayerInputDriver.Activo;
        static TutorialManager Tut => TutorialManager.Instance;
        static MandoTactilVista Vista => MandoTactilVista.Instancia;
        static DisposicionTactil D => Vista.Redisponer();
        static Soldier Yo => Mando.Brain.Current;
        static Vector2 Boton(BotonTactil b) => D.Centro[(int)b];
        static Vector2 PuntoDeMirar => new Vector2(D.Ancho * 0.6f, D.Alto * 0.6f);

        // Arrastra un dedo libre lo que haga falta para que el soldado (y la camara) miren a ese punto.
        static IEnumerator Mirar(Vector3 punto, int vueltas = 12)
        {
            for (int i = 0; i < vueltas; i++)
            {
                var cam = CamaraPrincipal.Actual;
                if (cam == null) yield break;
                var local = cam.transform.InverseTransformPoint(punto);
                float yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, pitch = Mathf.Atan2(local.y, Mathf.Abs(local.z)) * Mathf.Rad2Deg;
                if (Mathf.Abs(yaw) < 1.5f && Mathf.Abs(pitch) < 1.5f) yield break;
                var a = PuntoDeMirar;
                var b = a + new Vector2(Mathf.Clamp(yaw, -25f, 25f), Mathf.Clamp(pitch, -15f, 15f)) / MandoTactil.GradosPorMm * D.PixelesPorMm * 0.7f;
                int id = Apoyar(a); yield return Cuadros(2);
                Mover(id, b); yield return Cuadros(2);
                Levantar(id, b); yield return Cuadros(2);
            }
        }

        static float Distancia(Vector3 p) { var d = p - Yo.transform.position; d.y = 0f; return d.magnitude; }

        static IEnumerator Caminar(Func<Vector3> destino, float hasta, float tope = 30f)
        {
            float fin = Time.time + tope;
            int desvio = 0;
            while (Time.time < fin && Distancia(destino()) > hasta)
            {
                yield return Mirar(destino() + Vector3.up * 0.5f, 6);
                var c = D.StickCentro; var p0 = Yo.transform.position;
                int id = Apoyar(c); yield return Cuadros(2);
                Mover(id, c + Vector2.up * D.StickRadio * 0.7f);
                for (int i = 0; i < 12 && Distancia(destino()) > hasta; i++) yield return Cuadros(1);
                if ((Yo.transform.position - p0).magnitude < 0.3f)   // trabado: rodear de costado
                {
                    Mover(id, c + (desvio++ % 4 < 2 ? Vector2.right : Vector2.left) * D.StickRadio * 0.8f);
                    yield return Cuadros(20);
                }
                Levantar(id, c); yield return Cuadros(3);
            }
        }

        static bool Siguio(string id) => Tut.Terminado || Tut.PasoActual == null || Tut.PasoActual.Id != id || Tut.PasoActual.Subs.All(s => s.Hecha);   // hecho: no se sigue apretando en la pausa entre pasos

        static IEnumerator Jugar()
        {
            Time.captureDeltaTime = 1f / 30f;
            var t0 = Time.realtimeSinceStartup + 120f;
            while ((Tut == null || Tut.PasoActual == null || Mando == null || Mando.Brain.Current == null) && Time.realtimeSinceStartup < t0) yield return null;
            if (Tut == null || Tut.PasoActual == null) { Anotar(false, "el tutorial no arranco"); yield break; }
            foreach (var d in InputSystem.devices.ToArray()) if (d is Keyboard || d is Mouse) InputSystem.RemoveDevice(d);
            pantalla = InputSystem.AddDevice<Touchscreen>("PantallaDelTutorialTactil");
            InputSystem.onBeforeUpdate += () =>
            {
                if (InputState.currentUpdateType != InputUpdateType.Dynamic || pendientes.Count == 0) return;
                foreach (var t in pendientes) InputSystem.QueueStateEvent(pantalla, t);
                pendientes.Clear();
            };
            MandoTactilVista.Asegurar();
            MandoTactilVista.Forzar = true;
            yield return Cuadros(5);
            Anotar(InputSystem.devices.All(d => !(d is Keyboard || d is Mouse) || d.name.EndsWith("PantallaTactil")), "sin teclado ni mouse reales conectados");

            while (!Tut.Terminado)
            {
                var paso = Tut.PasoActual;
                if (paso == null) { yield return Cuadros(5); continue; }
                string id = paso.Id;
                int indice = Tut.Indice;
                yield return Cuadros(20);
                Revisar(id);
                yield return Foto($"paso{indice + 1:00}_{id}");
                float fin = Time.time + 120f;
                while (!Siguio(id) && Time.time < fin) yield return Hacer(id);
                bool bien = Siguio(id);
                Anotar(bien, $"paso {indice + 1}/{Tut.Total} '{id}'" + (bien ? "" : " NO se completo: " + string.Join(", ", paso.Subs.Where(s => !s.Hecha).Select(s => s.Texto))));
                if (!bien) yield break;
                if (id == "victoria") break;
                float espera = Time.time + 8f;
                while (Tut.Indice == indice && !Tut.Terminado && Time.time < espera) yield return null;
            }
            yield return Cuadros(30);
            Anotar(Tut.Terminado || Tut.PasoActual?.Id == "victoria", "tutorial completado con el dedo");
            yield return Foto("final");
        }

        // Ningun texto visible del tutorial nombra teclado ni mouse.
        static void Revisar(string paso)
        {
            var mal = new System.Text.RegularExpressions.Regex(@"W A S D|WASD|MOUSE|[Cc]lic|CLIC|\[[A-Z0-9]\]|\bTAB\b|\[TAB\]|SHIFT|[Tt]ecla|\[F\d\]");
            foreach (var tx in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude))
                if (tx.canvas != null && tx.canvas.enabled && tx.color.a > 0.05f && mal.IsMatch(tx.text ?? "") && !tx.text.Contains("reportar BUG"))   // herramienta de desarrollo, no sale en la publicacion
                    if (!prohibidos.Contains(tx.text)) { prohibidos.Add(tx.text); Anotar(false, $"en '{paso}' se lee teclado/mouse ({tx.name}): {tx.text.Replace('\n', ' ')}"); }
        }

        static IEnumerator Hacer(string id)
        {
            var d = D;
            switch (id)
            {
                case "camara":
                {
                    var a = PuntoDeMirar;
                    foreach (var delta in new[] { new Vector2(20f, 0f), new Vector2(-20f, 0f), new Vector2(0f, 10f), new Vector2(0f, -10f) })
                    {
                        int f = Apoyar(a); yield return Cuadros(2);
                        Mover(f, a + delta * d.PixelesPorMm); yield return Cuadros(2);
                        Levantar(f, a + delta * d.PixelesPorMm); yield return Cuadros(3);
                    }
                    break;
                }
                case "wasd":
                    foreach (var dir in new[] { Vector2.up, Vector2.left, Vector2.down, Vector2.right })
                    {
                        int f = Apoyar(d.StickCentro); yield return Cuadros(2);
                        Mover(f, d.StickCentro + dir * d.StickRadio * 0.9f); yield return Cuadros(20);
                        Levantar(f, d.StickCentro); yield return Cuadros(3);
                    }
                    break;
                case "disparar":
                {
                    var blanco = Tut.Dummy;
                    if (blanco != null) yield return Mirar(blanco.transform.position + Vector3.up * 0.4f);
                    var p = Boton(BotonTactil.Disparar);
                    int f = Apoyar(p); yield return Cuadros(30); Levantar(f, p); yield return Cuadros(5);
                    if (Yo.Weapon.CurrentAmmo <= 0) yield return Tocar(Boton(BotonTactil.Recargar));
                    break;
                }
                case "cambiar":
                    yield return Tocar(Boton(BotonTactil.CambiarSoldado));
                    yield return Cuadros(30);
                    break;
                case "cuchillo":
                {
                    var e = Tut.EnemigoCuchillo;
                    if (e == null) { yield return Cuadros(10); break; }
                    yield return Caminar(() => e.transform.position, 1.6f);
                    yield return Mirar(e.transform.position + Vector3.up * 0.4f, 6);
                    yield return Tocar(Boton(BotonTactil.Cuchillo));
                    yield return Cuadros(15);
                    break;
                }
                case "reanimar":
                {
                    var caido = UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)
                        .FirstOrDefault(s => s != Yo && s.Team == TeamId.Player && s.Health != null && !s.Health.IsAlive);
                    if (caido == null) { yield return Cuadros(10); break; }
                    yield return Caminar(() => caido.transform.position, 1.4f);
                    yield return Mirar(caido.transform.position, 6);
                    var p = Boton(BotonTactil.Interactuar);
                    int f = Apoyar(p);
                    float fin = Time.realtimeSinceStartup + 8f;   // el mantener se mide en tiempo real
                    while (!Siguio(id) && !Tut.Flags.aliadoReanimado && Time.realtimeSinceStartup < fin) yield return null;
                    Informe($"reanimar: caido {caido.DisplayName} a {Distancia(caido.transform.position):0.0} m, usar={KeyBindings.IsPressed(KeyBindings.Interactuar)} vivo={caido.Health.IsAlive}");
                    Levantar(f, p); yield return Cuadros(5);
                    break;
                }
                case "rts":
                {
                    var vista = Vista.CentroDe("VISTA");
                    if (vista == null) { yield return Cuadros(10); break; }
                    if (Mando.Rig.Mode == ControlMode.Fps || Tut.Flags.ordenDeMoverARts)
                    {
                        yield return Tocar(vista.Value);
                        yield return Cuadros(60);
                    }
                    else
                    {
                        yield return Foto("rts_vista_tactica");
                        var cam = CamaraPrincipal.Actual;
                        Vector2 p = cam.WorldToScreenPoint(Tut.ZonaA.transform.position);
                        Anotar(p.x > 0 && p.x < Screen.width && p.y > 0 && p.y < Screen.height, $"el circulo verde esta en pantalla ({p.x:0},{p.y:0})");
                        yield return Tocar(p);
                        yield return Cuadros(90);
                    }
                    break;
                }
                case "entrar_tanque":
                {
                    var v = Mando.Vehicle;
                    yield return Caminar(() => v.transform.position, Mando.RadioDeInteraccion * 0.8f);
                    yield return Tocar(Boton(BotonTactil.Interactuar));
                    yield return Cuadros(30);
                    break;
                }
                case "canon_simple":
                {
                    if (!Tut.Flags.enLaTorreta)
                    {
                        var c = Vista.CentroDe("CAÑÓN");
                        if (c != null) yield return Tocar(c.Value);
                        yield return Cuadros(30);
                        yield return Foto("canon_en_vehiculo");
                        break;
                    }
                    var e = UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)
                        .Where(s => s.Team == TeamId.Enemy && s.Health != null && s.Health.IsAlive)
                        .OrderBy(s => (s.transform.position - Mando.Vehicle.transform.position).sqrMagnitude).FirstOrDefault();
                    var fuego = Vista.CentroDe("FUEGO");
                    if (e == null || fuego == null) { yield return Cuadros(10); break; }
                    yield return Mirar(e.transform.position, 10);
                    yield return Cuadros(20);
                    yield return Tocar(fuego.Value);
                    yield return Cuadros(40);
                    break;
                }
                default:
                    yield return Cuadros(30);
                    break;
            }
        }

        // ------------------------------------------------------------ foto 1600x720 (interfaz y mundo)
        static IEnumerator Foto(string nombre)
        {
            var go = new GameObject("__camaraDeUi", typeof(Camera));
            go.transform.position = new Vector3(0f, 5000f, 0f);
            var cam = go.GetComponent<Camera>();
            cam.enabled = false; cam.orthographic = true; cam.clearFlags = CameraClearFlags.SolidColor; cam.nearClipPlane = 0.1f; cam.farClipPlane = 10f;
            var fondoGo = new GameObject("__fondo", typeof(Canvas), typeof(RawImage));
            var cv = fondoGo.GetComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceCamera; cv.sortingOrder = -32000;
            var fondo = fondoGo.GetComponent<RawImage>();
            var mundo = new RenderTexture(Ancho, Alto, 24); var ui = new RenderTexture(Ancho, Alto, 24);
            cam.targetTexture = ui; cam.orthographicSize = Alto / 2f;
            var principal = CamaraPrincipal.Actual;
            var previos = new List<(Canvas, RenderMode, Camera)>();
            if (principal != null) principal.targetTexture = mundo;
            foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!c.isRootCanvas || c.renderMode == RenderMode.WorldSpace) continue;
                if (c != cv) previos.Add((c, c.renderMode, c.worldCamera));
                c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 1f;
            }
            yield return Cuadros(3);
            Canvas.ForceUpdateCanvases();
            fondo.texture = mundo;
            if (principal != null) principal.Render();
            cam.Render();
            var previo = RenderTexture.active; RenderTexture.active = ui;
            var tex = new Texture2D(Ancho, Alto, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Ancho, Alto), 0, 0); tex.Apply();
            RenderTexture.active = previo;
            File.WriteAllBytes($"{Salida}/{nombre}_{Ancho}x{Alto}.jpg", tex.EncodeToJPG(80));
            foreach (var (c, m, w) in previos) if (c != null) { c.renderMode = m; c.worldCamera = w; }
            if (principal != null) principal.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(tex);
            UnityEngine.Object.Destroy(go); UnityEngine.Object.Destroy(fondoGo);
            mundo.Release(); ui.Release();
            yield return Cuadros(3);
        }
    }
}
