using System;
using System.Collections.Generic;
using System.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using SP.Tutorial.Modos;
using UnityObject = UnityEngine.Object;

namespace SP.EditorTools
{
    // Entra en cada modo como lo haria la persona y guarda una foto de 960x540 con el cartel. Corre en Play desde el Editor:
    // XVFB=1 Tools/Linux/unity_cola.sh tutcap -executeMethod SP.EditorTools.CapturarTutoriales.Jugar -tutcaptura Docs/FASE_TOTAL/sub/sub07_capturas
    public static class CapturarTutoriales
    {
        static string carpeta;
        static int faltas;
        static Stack<IEnumerator> pila;
        static double hasta;

        public static void Jugar()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }

        // Entrar en Play recarga el dominio: el recorrido se vuelve a enganchar solo si esta el argumento.
        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, Enganche.ArgumentoDeCaptura);
            if (i < 0 || i + 1 >= args.Length) return;
            carpeta = args[i + 1];
            EditorApplication.update += Avanzar;
        }

        // Corrutina propia: un float es "esperar esos segundos", null es un cuadro, y un IEnumerator se corre entero.
        static void Avanzar()
        {
            if (!EditorApplication.isPlaying || Time.frameCount < 3) return;
            EditorApplication.QueuePlayerLoopUpdate();
            if (EditorApplication.timeSinceStartup < hasta) return;
            if (pila == null) { pila = new Stack<IEnumerator>(); pila.Push(Recorrido()); }
            var actual = pila.Peek();
            if (!actual.MoveNext()) { pila.Pop(); return; }
            if (actual.Current is IEnumerator otro) pila.Push(otro);
            else if (actual.Current is float espera) hasta = EditorApplication.timeSinceStartup + espera;
        }

        static IEnumerator Recorrido()
        {
            Directory.CreateDirectory(carpeta);
            Application.runInBackground = true;
            var vistos = new Dictionary<string, bool>();
            foreach (var id in GuardadoDeModos.Ids) vistos[id] = GuardadoDeModos.Visto(id);
            GuardadoDeModos.Reactivar();

            // SC_Moba y Amb_* no estan generadas en el repositorio: se arman en una escena vacia igual que sus builders.
            yield return Modo(null, "01_moba", ArmarMoba, 1f, () => UnityObject.FindAnyObjectByType<SP.Moba.JuegoMoba>().Empezar(11), 3f);
            yield return Modo("SC_RTS", "02_rts", null, 3f);
            yield return Modo(SP.Estandarte.AjustesDeBandera.EscenaDeRio, "03_bandera", null, 6f);
            foreach (var par in new[] { ("Secuencia_Moto", "04_moto"), ("Secuencia_Lancha", "05_lancha"), ("Secuencia_Artillero", "06_artillero") })
                yield return Modo(par.Item1, par.Item2, () => UnityObject.FindAnyObjectByType<SP.Secuencias.Secuencia>().TerminarCinematica(), 5f);
            yield return Modo(null, "07_vias", () => Vacia<SP.Ambiente.NivelVias>("Amb_Vias"), 1f, null, 4f);
            yield return Modo(null, "08_temporal", () => Vacia<SP.Ambiente.NivelTemporal>("Amb_Temporal"), 1f, null, 4f);
            yield return Modo("SC_MainMenu", "09_bestiario", () =>
            {
                var lienzo = UnityObject.FindAnyObjectByType<SP.Presentation.MainMenuController>().GetComponentInParent<Canvas>().rootCanvas;
                SP.Bestiario.PantallaDeBestiario.Abrir(lienzo.transform, null, null);
            }, 2f);

            foreach (var kv in vistos) if (kv.Value) GuardadoDeModos.Marcar(kv.Key);
            Debug.Log("[TutCaptura] fin, faltas " + faltas);
            EditorApplication.update -= Avanzar;
            EditorApplication.Exit(faltas == 0 ? 0 : 1);
        }

        static void Vacia<T>(string nombre) where T : Component
        {
            Nueva(nombre);
            new GameObject("Nivel").AddComponent<T>();
        }

        static void Nueva(string nombre)
        {
            var vieja = SceneManager.GetActiveScene();
            var escena = SceneManager.CreateScene(nombre);
            SceneManager.SetActiveScene(escena);
            SceneManager.UnloadSceneAsync(vieja);
        }

        static void ArmarMoba()
        {
            Nueva("SC_Moba");
            RenderSettings.skybox = null;
            RenderSettings.fog = false;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.52f, 0.55f, 0.64f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional; sol.intensity = 1.25f; sol.color = new Color(1f, 0.95f, 0.85f); sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            var go = new GameObject("Camara") { tag = "MainCamera" };
            var camara = go.AddComponent<Camera>();
            camara.fieldOfView = 40f; camara.nearClipPlane = 0.5f; camara.farClipPlane = 400f;
            camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = new Color(0.04f, 0.06f, 0.07f);
            go.AddComponent<AudioListener>();
            new GameObject("JuegoMoba").AddComponent<SP.Moba.JuegoMoba>().Camara = camara;
        }

        static IEnumerator Modo(string escena, string nombre, Action preparar, float segundos) => Modo(escena, nombre, null, 0.2f, preparar, segundos);

        static IEnumerator Modo(string escena, string nombre, Action armar, float espera, Action preparar, float segundos)
        {
            if (escena != null) SceneManager.LoadScene(escena); else armar();
            yield return null; yield return null; yield return null;
            yield return espera;
            try { preparar?.Invoke(); }
            catch (Exception e) { Debug.LogError("[TutCaptura] " + nombre + ": " + e); faltas++; }
            yield return segundos;

            var cartel = CartelDeModo.Actual;
            Camera camara = null;
            foreach (var c in UnityObject.FindObjectsByType<Camera>(FindObjectsInactive.Exclude))
                if (c.enabled && c.targetTexture == null && (camara == null || c.depth >= camara.depth)) camara = c;
            if (cartel == null || camara == null) { Debug.LogError($"[TutCaptura] {nombre}: cartel={cartel != null} camara={camara != null}"); faltas++; }
            if (camara == null) yield break;

            var rt = new RenderTexture(960, 540, 24);
            camara.targetTexture = rt;
            foreach (var l in UnityObject.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
                if (l.isRootCanvas && l.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    l.renderMode = RenderMode.ScreenSpaceCamera; l.worldCamera = camara; l.planeDistance = camara.nearClipPlane + 0.05f;
                }
            yield return null; yield return null;
            Canvas.ForceUpdateCanvases();
            camara.Render();
            var antes = RenderTexture.active;
            RenderTexture.active = rt;
            var foto = new Texture2D(960, 540, TextureFormat.RGB24, false);
            foto.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
            foto.Apply();
            RenderTexture.active = antes;
            camara.targetTexture = null;
            File.WriteAllBytes(Path.Combine(carpeta, nombre + ".jpg"), foto.EncodeToJPG(88));
            Debug.Log("[TutCaptura] " + nombre + (cartel != null ? $" paso {cartel.Tutorial.Indice + 1} tarjeta {cartel.Panel.sizeDelta}" : ""));
        }
    }
}
