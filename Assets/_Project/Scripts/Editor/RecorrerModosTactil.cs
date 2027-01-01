using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Player;
using static SP.EditorTools.DedosDePrueba;

namespace SP.EditorTools
{
    // Fase 6: abre cada modo en Play sin teclado ni mouse, anota que perfil tactil le toca, prueba la Estrategia (cuadro y orden) y
    // fotografia a 1600x720. Informe en Logs/modos_tactil/informe.txt.
    //   XVFB=1 Tools/Linux/unity_cola.sh modostactil -executeMethod SP.EditorTools.RecorrerModosTactil.Correr   (SIN -quit)
    public static class RecorrerModosTactil
    {
        const string Clave = "sp_modos_tactil", Salida = "Logs/modos_tactil";
        static readonly string[] Escenas =
        {
            "Rts/SC_RTS", "Moba/SC_Moba", "Secuencias/Secuencia_Moto", "Secuencias/Secuencia_Lancha", "Secuencias/Secuencia_Artillero",
            "Zombis/SC_Zombi_N1", "Zombis/SC_ZombiOlas_Playa", "SC_Dominio", "Estandarte/SC_Bandera_Rio", "SC_Gameplay",
        };
        static IEnumerator rutina;
        static readonly List<string> informe = new List<string>();
        static int fallas;
        static float limite;

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + Escenas[0] + ".unity");
            EditorApplication.isPlaying = true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ComoCelular()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            MandoTactilVista.Forzar = true; SP.Core.EscalaDeUi.TactilDePrueba = true;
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
                limite = Time.realtimeSinceStartup + 520f;
                rutina = Aplanar(Recorrer());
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

        static void Anotar(bool bien, string t)
        {
            if (!bien) fallas++;
            informe.Add((bien ? "OK    " : "FALLA ") + t);
            Debug.Log("[ModosTactil] " + informe[informe.Count - 1]);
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
            Time.captureDeltaTime = 1f / 30f;
            foreach (var d in InputSystem.devices.ToArray()) if (d is Keyboard || d is Mouse) InputSystem.RemoveDevice(d);
            Conectar();
            foreach (var escena in Escenas)
            {
                string nombre = escena.Substring(escena.LastIndexOf('/') + 1);
                if (escena != Escenas[0]) EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/" + escena + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
                yield return Cuadros(5);
                MandoTactilVista.Asegurar();
                MandoTactilVista.Forzar = true;
                SP.Core.EscalaDeUi.TactilDePrueba = true;
                Time.timeScale = 1f;
                yield return Cuadros(150);
                var moba = UnityEngine.Object.FindAnyObjectByType<SP.Moba.JuegoMoba>();
                if (moba != null && moba.Sim == null) { yield return Foto(Salida, nombre + "_seleccion"); moba.Jugar(); yield return Cuadros(90); }
                var vista = MandoTactilVista.Instancia;
                var perfil = PerfilTactil.DelModo;
                var botones = new List<string>();
                foreach (var t in vista.GetComponentsInChildren<UnityEngine.UI.Text>())
                    if (t.isActiveAndEnabled) botones.Add(t.text);
                Anotar(vista.Visible, $"{nombre}: capa {(vista.Visible ? "visible" : "AUSENTE")}, perfil {(perfil != null ? perfil.Id : "campaña")}: {string.Join(" ", botones)}");
                yield return Foto(Salida, nombre);
                if (perfil != null && perfil.Id == "estrategia") yield return Estrategia();
            }
        }

        static int fotoBoton, fotoOtro;
        // Para la foto: SELECCIONAR apretado y el otro dedo a medio arrastrar.
        static IEnumerator CuadroAMedias()
        {
            var sel = PerfilesEnPantalla.CentroDe("SELECCIONAR");
            if (sel == null) yield break;
            fotoBoton = Apoyar(sel.Value); yield return Cuadros(3);
            var a = new Vector2(420f, 600f); var b = new Vector2(1150f, 200f);
            fotoOtro = Apoyar(a); yield return Cuadros(3);
            for (int i = 1; i <= 4; i++) { Mover(fotoOtro, Vector2.Lerp(a, b, i / 4f)); yield return Cuadros(2); }
        }

        static IEnumerator Estrategia()
        {
            var c = UnityEngine.Object.FindAnyObjectByType<SP.Rts.RtsControles>();
            var sel = PerfilesEnPantalla.CentroDe("SELECCIONAR");
            if (c == null || sel == null) { Anotar(false, "Estrategia: sin controles o sin SELECCIONAR"); yield break; }
            var foco = c.Foco;
            int boton = Apoyar(sel.Value); yield return Cuadros(3);
            var a = new Vector2(Screen.width * 0.2f, Screen.height * 0.85f); var b = new Vector2(Screen.width * 0.85f, Screen.height * 0.2f);
            int otro = Apoyar(a); yield return Cuadros(3);
            for (int i = 1; i <= 4; i++) { Mover(otro, Vector2.Lerp(a, b, i / 4f)); yield return Cuadros(2); }
            Levantar(otro, b); yield return Cuadros(4);
            Levantar(boton, sel.Value); yield return Cuadros(4);
            Anotar(c.Seleccion.Count > 0 || c.Edificio != null, $"Estrategia: el cuadro con dos dedos elige {c.Seleccion.Count} unidades{(c.Edificio != null ? " y un edificio" : "")}");
            yield return Foto(Salida, "SC_RTS_seleccion");
            yield return Foto(Salida, "SC_RTS_cuadro_dibujandose", CuadroAMedias);
            Levantar(fotoOtro, Vector2.zero); Levantar(fotoBoton, Vector2.zero);
            yield return Cuadros(10);
            var medio = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            yield return Tocar(medio);
            yield return Cuadros(10);
            Anotar(c.Seleccion.Count == 0 || c.Seleccion.Exists(u => u.Orden != SP.Rts.Orden.Quieto), "Estrategia: un toque da la orden");
            foco = c.Foco;
            int d = Apoyar(medio); yield return Cuadros(3);
            for (int i = 1; i <= 5; i++) { Mover(d, medio + new Vector2(-30f * i, 0f)); yield return Cuadros(2); }
            Levantar(d, medio + new Vector2(-150f, 0f)); yield return Cuadros(4);
            Anotar(c.Foco.x > foco.x + 0.5f, $"Estrategia: un dedo mueve la camara ({c.Foco.x - foco.x:0.0} m)");
            float dist = c.Distancia;
            int p = Apoyar(medio + Vector2.left * 40f), q = Apoyar(medio + Vector2.right * 40f); yield return Cuadros(3);
            for (int i = 1; i <= 5; i++) { Mover(p, medio + Vector2.left * (40f + 30f * i)); Mover(q, medio + Vector2.right * (40f + 30f * i)); yield return Cuadros(2); }
            Levantar(p, medio); Levantar(q, medio); yield return Cuadros(4);
            Anotar(c.Distancia < dist, $"Estrategia: dos dedos acercan ({dist:0} -> {c.Distancia:0})");
        }
    }
}
