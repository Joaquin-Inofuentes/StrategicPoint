using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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
using SP.UI;

namespace SP.EditorTools
{
    // Dedos de una pantalla tactil virtual para las pruebas en Play: apoyar, mover, mirar, caminar y fotografiar a 1600x720.
    public static class DedosDePrueba
    {
        const int Ancho = 1600, Alto = 720;
        static readonly List<TouchState> pendientes = new List<TouchState>();
        static Touchscreen pantalla;
        static int siguiente = 100;
        // Para grabar video: donde esta cada dedo apoyado, y sin las fotos (cambian los lienzos unos cuadros y se veria).
        public static readonly Dictionary<int, Vector2> Apoyados = new Dictionary<int, Vector2>();
        public static bool SinFotos;

        public static void Conectar()
        {
            pantalla = InputSystem.AddDevice<Touchscreen>("PantallaDelTutorialTactil");
            InputSystem.onBeforeUpdate += () =>
            {
                if (InputState.currentUpdateType != InputUpdateType.Dynamic || pendientes.Count == 0) return;
                foreach (var t in pendientes) InputSystem.QueueStateEvent(pantalla, t);
                pendientes.Clear();
            };
        }

        public static IEnumerator Cuadros(int n) { int meta = Time.frameCount + n; while (Time.frameCount < meta) yield return null; }
        public static void Dedo(int id, Vector2 p, UnityEngine.InputSystem.TouchPhase f)
        {
            pendientes.Add(new TouchState { touchId = id, phase = f, position = p });
            if (f == UnityEngine.InputSystem.TouchPhase.Ended) Apoyados.Remove(id); else Apoyados[id] = p;
        }
        public static int Apoyar(Vector2 p) { int id = siguiente++; Dedo(id, p, UnityEngine.InputSystem.TouchPhase.Began); return id; }
        public static void Mover(int id, Vector2 p) => Dedo(id, p, UnityEngine.InputSystem.TouchPhase.Moved);
        public static void Levantar(int id, Vector2 p) => Dedo(id, p, UnityEngine.InputSystem.TouchPhase.Ended);
        public static IEnumerator Tocar(Vector2 p, int cuadros = 3) { int id = Apoyar(p); yield return Cuadros(cuadros); Levantar(id, p); yield return Cuadros(4); }

        public static PlayerInputDriver Mando => PlayerInputDriver.Activo;
        public static TutorialManager Tut => TutorialManager.Instance;
        public static MandoTactilVista Vista => MandoTactilVista.Instancia;
        public static DisposicionTactil D => Vista.Redisponer();
        public static Soldier Yo => Mando.Brain.Current;
        public static Vector2 Boton(BotonTactil b) => D.Centro[(int)b];
        public static Vector2 PuntoDeMirar => new Vector2(D.Ancho * 0.6f, D.Alto * 0.6f);

        // Arrastra un dedo libre lo que haga falta para que el soldado (y la camara) miren a ese punto.
        public static IEnumerator Mirar(Vector3 punto, int vueltas = 12)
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

        public static float Distancia(Vector3 p) { var d = p - Yo.transform.position; d.y = 0f; return d.magnitude; }

        public static IEnumerator Caminar(Func<Vector3> destino, float hasta, float tope = 30f)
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

        // ------------------------------------------------------------ foto 1600x720 (interfaz y mundo)
        public static IEnumerator Foto(string salida, string nombre, Func<IEnumerator> antesDeDisparar = null)
        {
            if (SinFotos) yield break;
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
            if (antesDeDisparar != null) yield return antesDeDisparar();   // con el lienzo ya a 1600x720 (los gestos se hacen ahora)
            Canvas.ForceUpdateCanvases();
            foreach (var falla in Encimados.Revisar()) System.IO.File.AppendAllText(salida + "/encimados.txt", nombre + ": " + falla + "\n");
            fondo.texture = mundo;
            if (principal != null) principal.Render();
            cam.Render();
            var previo = RenderTexture.active; RenderTexture.active = ui;
            var tex = new Texture2D(Ancho, Alto, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Ancho, Alto), 0, 0); tex.Apply();
            RenderTexture.active = previo;
            File.WriteAllBytes($"{salida}/{nombre}_{Ancho}x{Alto}.jpg", tex.EncodeToJPG(80));
            foreach (var (c, m, w) in previos) if (c != null) { c.renderMode = m; c.worldCamera = w; }
            if (principal != null) principal.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(tex);
            UnityEngine.Object.Destroy(go); UnityEngine.Object.Destroy(fondoGo);
            mundo.Release(); ui.Release();
            yield return Cuadros(3);
        }

        // Ayudas de las corridas completas.
        public static IEnumerator Real(float s) { float t = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < t) yield return null; }
        public static Vector2 Cursor_(MenuDeOrdenes m) => (Vector2)typeof(MenuDeOrdenes).GetField("virtualPos", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(m);
        public static Soldier[] Soldados(TeamId bando) => UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)
            .Where(s => s.Team == bando && s != PlayerInputDriver.Activo.Brain.Current).OrderBy(s => (s.transform.position - PlayerInputDriver.Activo.Brain.Current.transform.position).sqrMagnitude).ToArray();
        public static Soldier Herido() => Soldados(TeamId.Player).Where(s => s.Health.IsAlive && s.Health.Current < s.Health.MaxHealth).FirstOrDefault();
        public static Soldier Caido() => Soldados(TeamId.Player).FirstOrDefault(s => !s.Health.IsAlive);
        public static Soldier Aliado() => Soldados(TeamId.Player).FirstOrDefault(s => s.Health.IsAlive);
        public static Soldier Enemigo() => Soldados(TeamId.Enemy).FirstOrDefault(s => s.Health.IsAlive);
    }
}
