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

            yield return Modo("SC_Moba", "01_moba", () => UnityObject.FindAnyObjectByType<SP.Moba.JuegoMoba>().Empezar(11), 3f);
            yield return Modo("SC_RTS", "02_rts", null, 3f);
            yield return Modo(SP.Estandarte.AjustesDeBandera.EscenaDeRio, "03_bandera", null, 6f);
            foreach (var par in new[] { ("Secuencia_Moto", "04_moto"), ("Secuencia_Lancha", "05_lancha"), ("Secuencia_Artillero", "06_artillero") })
                yield return Modo(par.Item1, par.Item2, () => UnityObject.FindAnyObjectByType<SP.Secuencias.Secuencia>().TerminarCinematica(), 5f);
            yield return Modo("Amb_Vias", "07_vias", null, 4f);
            yield return Modo("Amb_Temporal", "08_temporal", null, 4f);
            yield return Modo("SC_MainMenu", "09_bestiario", () =>
            {
                var lienzo = UnityObject.FindAnyObjectByType<SP.Presentation.MainMenuController>().GetComponentInParent<Canvas>().rootCanvas;
                SP.Bestiario.PantallaDeBestiario.Abrir(lienzo.transform, null, null);
            }, 2f);

            SP.Bestiario.BestiarioPoligono.Ficha = SP.Bestiario.CatalogoDeEnemigos.Todos[0];
            yield return Modo(SP.Zombis.Olas.MenuDeOlas.Escena(SP.Zombis.Olas.MenuDeOlas.Arenas[0]), "10_poligono", null, 6f);
            SP.Bestiario.BestiarioPoligono.Ficha = null;

            foreach (var kv in vistos) if (kv.Value) GuardadoDeModos.Marcar(kv.Key);
            Debug.Log("[TutCaptura] fin, faltas " + faltas);
            EditorApplication.update -= Avanzar;
            EditorApplication.Exit(faltas == 0 ? 0 : 1);
        }

        static IEnumerator Modo(string escena, string nombre, Action preparar, float segundos)
        {
            SceneManager.LoadScene(escena);
            yield return null; yield return null; yield return null;
            yield return 0.2f;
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
