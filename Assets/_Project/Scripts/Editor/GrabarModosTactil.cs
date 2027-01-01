using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Player;
using static SP.EditorTools.DedosDePrueba;

namespace SP.EditorTools
{
    // Video de los primeros segundos de juego de cada modo, solo con el dedo. Las cinematicas de entrada se saltan con su boton, sin grabar.
    //   SP_VIDEO=<carpeta> XVFB=1 Tools/Linux/unity_cola.sh grabarmodos -executeMethod SP.EditorTools.GrabarModosTactil.Correr   (SIN -quit)
    //   SP_MODOS=SC_RTS,SC_Moba graba solo esos.
    public static class GrabarModosTactil
    {
        const string Clave = "sp_grabar_modos";
        const int CuadrosPorModo = 5 * GrabadorDeJuego.PorSegundo;
        static readonly string[] Escenas =
        {
            "SC_Gameplay", "SC_Operacion", "SC_Dominio", "Estandarte/SC_Bandera_Rio", "Zombis/SC_Zombi_N1", "Zombis/SC_ZombiOlas_Playa",
            "Rts/SC_RTS", "Moba/SC_Moba", "Secuencias/Secuencia_Moto", "Secuencias/Secuencia_Lancha", "Secuencias/Secuencia_Artillero",
        };
        static IEnumerator rutina;
        static float limite;

        static string Nombre(string e) => e.Substring(e.LastIndexOf('/') + 1);

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            GrabadorDeJuego.PrepararPantalla();
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Loading.unity");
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
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                limite = Time.realtimeSinceStartup + 4000f;
                rutina = Aplanar(Recorrer());
            }
            GrabadorDeJuego.Cuadro();
            EditorApplication.QueuePlayerLoopUpdate();
            bool sigue, mal = false;
            try { sigue = rutina.MoveNext() && Time.realtimeSinceStartup < limite; }
            catch (Exception e) { Debug.LogException(e); sigue = false; mal = true; }
            if (sigue) return;
            GrabadorDeJuego.Terminar();
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(mal || Time.realtimeSinceStartup >= limite ? 1 : 0);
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

        static IEnumerator Recorrer()
        {
            Time.captureDeltaTime = 1f / GrabadorDeJuego.PorSegundo;
            foreach (var d in InputSystem.devices.ToArray()) if (d is Keyboard || d is Mouse) InputSystem.RemoveDevice(d);
            Conectar();
            var solo = Environment.GetEnvironmentVariable("SP_MODOS");
            var lista = Escenas.Where(e => string.IsNullOrEmpty(solo) || solo.Split(',').Contains(Nombre(e))).ToArray();
            for (int i = 0; i < lista.Length; i++)
            {
                string nombre = Nombre(lista[i]);
                EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/" + lista[i] + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
                yield return Cuadros(5);
                MandoTactilVista.Asegurar();
                MandoTactilVista.Forzar = true;
                SP.Core.EscalaDeUi.TactilDePrueba = true;
                Time.timeScale = 1f;
                yield return Cuadros(60);
                yield return PasarIntroduccion();
                if (nombre == "SC_Moba") { yield return TocarBotonConTexto("JUGAR"); yield return Cuadros(60); }
                Apoyados.Clear();
                GrabadorDeJuego.EmpezarSiSePidio($"{i + 1:00}_{nombre}");
                int hasta = Time.frameCount + CuadrosPorModo;
                Debug.Log($"[GrabarModos] {nombre}: perfil {(PerfilTactil.DelModo != null ? PerfilTactil.DelModo.Id : "campaña")}");
                while (Time.frameCount < hasta) yield return Jugar();
                GrabadorDeJuego.Terminar();
            }
        }

        // SALTAR se mantiene apretado hasta que la cinematica termina (con tope).
        static IEnumerator PasarIntroduccion()
        {
            for (int v = 0; v < 4; v++)
            {
                var s = PerfilesEnPantalla.CentroDe("SALTAR");
                bool cine = PerfilTactil.DelModo != null && (PerfilTactil.DelModo.Id == "cine" || v == 0);
                if (s == null || !cine) yield break;
                int id = Apoyar(s.Value); yield return Cuadros(75);
                Levantar(id, s.Value); yield return Cuadros(90);
            }
        }

        static IEnumerator TocarBotonConTexto(string rotulo)
        {
            foreach (var b in UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude))
            {
                var t = b.GetComponentInChildren<Text>();
                if (t == null || t.text != rotulo) continue;
                var c = b.GetComponentInParent<Canvas>().rootCanvas;
                var p = RectTransformUtility.WorldToScreenPoint(c.renderMode == RenderMode.ScreenSpaceOverlay ? null : c.worldCamera, b.transform.position);
                yield return Tocar(p);
                yield break;
            }
            Debug.LogWarning("[GrabarModos] no esta el boton " + rotulo);
        }

        // Una tanda corta de juego segun los controles que tiene el modo.
        static IEnumerator Jugar()
        {
            var p = PerfilTactil.DelModo;
            if (p != null && p.Gestos) yield return DesdeArriba(p);
            else yield return ConStick(p != null ? PerfilesEnPantalla.CentroDe("FUEGO") : (Vector2?)null);
        }

        static IEnumerator DesdeArriba(PerfilTactil p)
        {
            float w = Screen.width, h = Screen.height;
            var sel = PerfilesEnPantalla.CentroDe("SELECCIONAR");
            if (sel != null)
            {
                int boton = Apoyar(sel.Value); yield return Cuadros(6);
                Vector2 a = new Vector2(w * 0.3f, h * 0.8f), b = new Vector2(w * 0.68f, h * 0.3f);
                int otro = Apoyar(a); yield return Cuadros(4);
                for (int i = 1; i <= 24; i++) { Mover(otro, Vector2.Lerp(a, b, i / 24f)); yield return Cuadros(1); }
                Levantar(otro, b); yield return Cuadros(4);
                Levantar(boton, sel.Value); yield return Cuadros(8);
                yield return Tocar(new Vector2(w * 0.62f, h * 0.68f)); yield return Cuadros(30);
                yield return Arrastrar(new Vector2(w * 0.6f, h * 0.5f), new Vector2(w * 0.45f, h * 0.55f), 20);
                yield return Cuadros(10);
                yield break;
            }
            yield return Tocar(new Vector2(w * 0.62f, h * 0.6f)); yield return Cuadros(35);
            var uno = PerfilesEnPantalla.CentroDe("1");
            if (uno != null) { yield return Tocar(uno.Value); yield return Cuadros(20); }
        }

        static IEnumerator Arrastrar(Vector2 a, Vector2 b, int cuadros)
        {
            int id = Apoyar(a); yield return Cuadros(2);
            for (int i = 1; i <= cuadros; i++) { Mover(id, Vector2.Lerp(a, b, i / (float)cuadros)); yield return Cuadros(1); }
            Levantar(id, b); yield return Cuadros(2);
        }

        static IEnumerator ConStick(Vector2? fuego)
        {
            var d = D;
            var f = fuego ?? Boton(BotonTactil.Disparar);
            int stick = Apoyar(d.StickCentro); yield return Cuadros(2);
            Mover(stick, d.StickCentro + new Vector2(0.15f, 0.9f) * d.StickRadio); yield return Cuadros(25);
            yield return Arrastrar(PuntoDeMirar, PuntoDeMirar + new Vector2(6f * d.PixelesPorMm, 0f), 15);
            int dedo = Apoyar(f); yield return Cuadros(20);
            Levantar(dedo, f); yield return Cuadros(6);
            yield return Arrastrar(PuntoDeMirar, PuntoDeMirar - new Vector2(6f * d.PixelesPorMm, 0f), 15);
            Levantar(stick, d.StickCentro); yield return Cuadros(8);
        }
    }
}
