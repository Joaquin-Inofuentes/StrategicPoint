using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SP.Tutorial.Modos
{
    // Solo con "-tutcaptura <carpeta>": entra en cada modo como lo haria la persona y guarda una foto de 960x540 con el cartel.
    public sealed class CapturaDeModos : MonoBehaviour
    {
        public const string Argumento = "-tutcaptura";
        public static bool Activa => Array.IndexOf(Environment.GetCommandLineArgs(), Argumento) >= 0;
        string carpeta;
        int faltas;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, Argumento);
            if (i < 0 || i + 1 >= args.Length || FindAnyObjectByType<CapturaDeModos>() != null) return;
            var go = new GameObject("CapturaDeModos");
            DontDestroyOnLoad(go);
            var c = go.AddComponent<CapturaDeModos>();
            c.carpeta = args[i + 1];
        }

        IEnumerator Start()
        {
            Directory.CreateDirectory(carpeta);
            Application.runInBackground = true;
            var vistos = new System.Collections.Generic.Dictionary<string, bool>();
            foreach (var id in GuardadoDeModos.Ids) vistos[id] = GuardadoDeModos.Visto(id);
            GuardadoDeModos.Reactivar();

            // SC_Moba y Amb_* no estan generadas en el repositorio: se arman en una escena vacia igual que sus builders.
            yield return Modo(null, "01_moba", ArmarMoba, 1f, () => FindAnyObjectByType<SP.Moba.JuegoMoba>().Empezar(11), 3f);
            yield return Modo("SC_RTS", "02_rts", null, 3f);
            yield return Modo(SP.Estandarte.AjustesDeBandera.EscenaDeRio, "03_bandera", null, 6f);
            foreach (var par in new[] { ("Secuencia_Moto", "04_moto"), ("Secuencia_Lancha", "05_lancha"), ("Secuencia_Artillero", "06_artillero") })
                yield return Modo(par.Item1, par.Item2, () => FindAnyObjectByType<SP.Secuencias.Secuencia>().TerminarCinematica(), 5f);
            yield return Modo(null, "07_vias", () => Vacia<SP.Ambiente.NivelVias>("Amb_Vias"), 1f, null, 4f);
            yield return Modo(null, "08_temporal", () => Vacia<SP.Ambiente.NivelTemporal>("Amb_Temporal"), 1f, null, 4f);
            yield return Modo("SC_MainMenu", "09_bestiario", () =>
            {
                var lienzo = FindAnyObjectByType<Canvas>().rootCanvas;
                SP.Bestiario.PantallaDeBestiario.Abrir(lienzo.transform, null, null);
            }, 2f);

            foreach (var kv in vistos) if (kv.Value) GuardadoDeModos.Marcar(kv.Key);
            Debug.Log("[TutCaptura] fin, faltas " + faltas);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(faltas == 0 ? 0 : 1);
#else
            Application.Quit(faltas == 0 ? 0 : 1);
#endif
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

        IEnumerator Modo(string escena, string nombre, Action preparar, float segundos) => Modo(escena, nombre, null, 0.2f, preparar, segundos);

        IEnumerator Modo(string escena, string nombre, Action armar, float espera, Action preparar, float segundos)
        {
            if (escena != null) SceneManager.LoadScene(escena); else armar();
            yield return null; yield return null; yield return null;
            yield return new WaitForSecondsRealtime(espera);
            try { preparar?.Invoke(); }
            catch (Exception e) { Debug.LogError("[TutCaptura] " + nombre + ": " + e); faltas++; }
            yield return new WaitForSecondsRealtime(segundos);

            var cartel = FindAnyObjectByType<CartelDeModo>();
            Camera camara = null;
            foreach (var c in FindObjectsByType<Camera>(FindObjectsInactive.Exclude))
                if (c.enabled && c.targetTexture == null && (camara == null || c.depth >= camara.depth)) camara = c;
            if (cartel == null || camara == null) { Debug.LogError($"[TutCaptura] {nombre}: cartel={cartel != null} camara={camara != null}"); faltas++; }
            if (camara == null) yield break;

            var rt = new RenderTexture(960, 540, 24);
            camara.targetTexture = rt;
            foreach (var l in FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
                if (l.isRootCanvas && l.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    l.renderMode = RenderMode.ScreenSpaceCamera; l.worldCamera = camara; l.planeDistance = camara.nearClipPlane + 0.05f;
                }
            yield return null; yield return null;
            yield return new WaitForEndOfFrame();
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
