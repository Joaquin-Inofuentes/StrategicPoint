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
using SP.Core;
using SP.Player;
using SP.Rts;
using static SP.EditorTools.DedosDePrueba;

namespace SP.EditorTools
{
    // Video del tutorial de estrategia jugado entero dos veces: 1_PC (raton y teclado) y 2_CELULAR (dedos), con rotulos y sonido.
    // Correr (SIN -quit), y despues montar el mp4:
    //   SP_VIDEO=<carpeta> XVFB=1 Tools/Linux/unity_cola.sh tutorialrts -buildTarget WebGL -executeMethod SP.EditorTools.GrabarTutorialRts.Correr
    //   Tools/Linux/montar_tutorial_rts.sh tutorial.mp4 <carpeta>
    public static class GrabarTutorialRts
    {
        const string Clave = "sp_grabar_tutorial_rts";
        const string Escena = "Assets/_Project/Scenes/Rts/SC_RTS.unity";
        static IEnumerator rutina;
        static float limite;
        static CursorDeVideo cursor;
        static SonidosDelVideo sonidos;
        static readonly List<string> rotulos = new List<string>();
        static int desdeRotulo;
        static string tipoRotulo, textoRotulo;

        public static void Correr()
        {
            if (!GrabadorDeJuego.Pedido) { Debug.LogError("[GrabarTutorialRts] falta SP_VIDEO=<carpeta>"); EditorApplication.Exit(1); return; }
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
                limite = Time.realtimeSinceStartup + 5000f;
                rutina = Aplanar(Recorrer());
            }
            bool sigue, mal = false;
            try
            {
                cursor?.Dibujar();
                GrabadorDeJuego.Cuadro();
                sonidos?.Cuadro();
                EditorApplication.QueuePlayerLoopUpdate();
                sigue = rutina.MoveNext();
                if (sigue && Time.realtimeSinceStartup >= limite) throw new TimeoutException("[GrabarTutorialRts] se paso el tope total");
            }
            catch (Exception e) { Debug.LogException(e); sigue = false; mal = true; }
            if (sigue) return;
            sonidos?.Dispose(); sonidos = null;
            GrabadorDeJuego.Terminar();
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(mal ? 1 : 0);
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
            yield return Parte("1_PC", false);
            yield return Parte("2_CELULAR", true);
        }

        static IEnumerator Parte(string nombre, bool dedo)
        {
            // Antes de cargar: el tutorial decide sus textos al armarse.
            EscalaDeUi.TactilDePrueba = dedo;
            MandoTactilVista.Forzar = dedo;
            if (dedo) { Conectar(); MandoTactilVista.Asegurar(); }
            TutorialDeRts.Pedido = true;
            RtsAjustes.Mapa = 0;
            EditorSceneManager.LoadSceneInPlayMode(Escena, new LoadSceneParameters(LoadSceneMode.Single));
            yield return Cuadros(5);
            ControladorDeTutorialRts tuto = null;
            yield return Esperar(() => (tuto = UnityEngine.Object.FindAnyObjectByType<ControladorDeTutorialRts>()) != null, 30f, nombre + ": no arranco el tutorial");
            var c = tuto.GetComponent<RtsControles>();
            Time.timeScale = 1f;
            if (!dedo) cursor = new CursorDeVideo();   // despues de cargar: su lienzo se iria con la escena anterior
            yield return Cuadros(60);
            Apoyados.Clear();
            rotulos.Clear(); textoRotulo = null;
            GrabadorDeJuego.EmpezarSiSePidio(nombre);
            sonidos = new SonidosDelVideo(GrabadorDeJuego.Raiz, nombre);

            Rotular("portada", "TUTORIAL DE ESTRATEGIA|" + (dedo ? "EN CELULAR" : "EN PC"));
            yield return Cuadros(100);
            if (dedo) yield return ConDedos(tuto, c);
            else yield return ConRaton(tuto, c);
            Rotular("paso", "¡LISTO! Ya sabés seleccionar,|mover y atacar. A jugar.");
            yield return Cuadros(150);

            Rotular(null, null);
            File.WriteAllLines(Path.Combine(GrabadorDeJuego.Raiz, nombre, "rotulos.tsv"), rotulos);
            sonidos.Dispose(); sonidos = null;
            GrabadorDeJuego.Terminar();
            cursor?.Quitar(); cursor = null;
        }

        // Cierra el rotulo anterior y abre el que sigue ('|' separa renglones).
        static void Rotular(string tipo, string texto)
        {
            int ahora = GrabadorDeJuego.Numero;
            if (textoRotulo != null) rotulos.Add($"{desdeRotulo}\t{ahora - 1}\t{tipoRotulo}\t{textoRotulo}");
            desdeRotulo = ahora; tipoRotulo = tipo; textoRotulo = texto;
        }

        // Espera por estado del juego, con tope en segundos de juego y tambien reales (por si el tiempo quedo parado).
        static IEnumerator Esperar(Func<bool> listo, float segundos, string error)
        {
            int tope = Time.frameCount + (int)(segundos * GrabadorDeJuego.PorSegundo);
            float real = Time.realtimeSinceStartup + Mathf.Max(120f, segundos * 20f);
            while (!listo())
            {
                if (Time.frameCount > tope || Time.realtimeSinceStartup > real) throw new Exception("[GrabarTutorialRts] " + error);
                yield return null;
            }
        }

        static bool Llegaron(RtsControles c) => c.Director.Unidades.Where(u => u.Viva && u.Bando == c.Director.Vista)
            .All(u => Vector3.Distance(u.Posicion, ControladorDeTutorialRts.Marca) < 6f);

        // Rectangulo de pantalla que encierra a la tropa propia.
        static (Vector2 a, Vector2 b) Tropa(RtsControles c)
        {
            var p = c.Director.Unidades.Where(u => u.Viva && u.Bando == c.Director.Vista).Select(u => c.EnPantalla(u.Posicion)).ToArray();
            if (p.Length == 0) throw new Exception("[GrabarTutorialRts] no hay soldados");
            float m = Screen.height * 0.07f;
            return (new Vector2(p.Min(v => v.x) - m, p.Max(v => v.y) + m), new Vector2(p.Max(v => v.x) + m, p.Min(v => v.y) - m));
        }

        // ------------------------------------------------------------ PC
        static IEnumerator Llevar(Vector2 destino, int cuadros = 30, int boton = -1)
        {
            var origen = cursor.Posicion;
            for (int i = 1; i <= cuadros; i++) { cursor.Poner(Vector2.Lerp(origen, destino, Mathf.SmoothStep(0f, 1f, i / (float)cuadros)), boton); yield return Cuadros(1); }
        }

        static IEnumerator Clic(Vector2 p, int boton)
        {
            yield return Llevar(p);
            yield return Cuadros(20);
            cursor.Poner(p, boton); yield return Cuadros(5);
            cursor.Poner(p); yield return Cuadros(5);
        }

        static IEnumerator ConRaton(ControladorDeTutorialRts tuto, RtsControles c)
        {
            var m = tuto.Modelo;
            Rotular("paso", "PASO 1 de 3: SELECCIONAR|Mantené el clic izquierdo y encerrá|a tus soldados. Solo ellos obedecen.");
            yield return Cuadros(60);
            var (a, b) = Tropa(c);
            yield return Llevar(a);
            yield return Cuadros(20);
            cursor.Poner(a, 0); yield return Cuadros(6);
            yield return Llevar(b, 40, 0);
            yield return Cuadros(10);
            cursor.Poner(b);
            yield return Esperar(() => m.Paso == PasoDeTutorialRts.Mover, 5f, "PC paso 1: el recuadro no selecciono");
            yield return Cuadros(45);

            Rotular("paso", "PASO 2 de 3: MOVER|Clic derecho en la marca verde:|la tropa va hasta ahí.");
            yield return Cuadros(60);
            yield return Clic(c.EnPantalla(ControladorDeTutorialRts.Marca), 1);
            yield return Esperar(() => m.Paso == PasoDeTutorialRts.Atacar, 5f, "PC paso 2: la orden de mover no conto");
            yield return Esperar(() => Llegaron(c), 20f, "PC paso 2: la tropa no llego a la marca");
            yield return Cuadros(45);

            Rotular("paso", "PASO 3 de 3: ATACAR|Clic derecho en el edificio enemigo|(marca roja) para destruirlo.");
            yield return Cuadros(60);
            yield return Clic(c.EnPantalla(ControladorDeTutorialRts.Objetivo), 1);
            yield return Llevar(new Vector2(Screen.width * 0.72f, Screen.height * 0.3f), 40);   // que no tape el combate
            yield return Esperar(() => m.Paso == PasoDeTutorialRts.Listo, 90f, "PC paso 3: el edificio no cayo");
        }

        // ------------------------------------------------------------ celular
        static IEnumerator Toque(Vector2 p)
        {
            int id = Apoyar(p); yield return Cuadros(8);
            Levantar(id, p); yield return Cuadros(8);
        }

        static IEnumerator ConDedos(ControladorDeTutorialRts tuto, RtsControles c)
        {
            var m = tuto.Modelo;
            Rotular("paso", "PASO 1 de 3: SELECCIONAR|Tocá un soldado para elegirlo.|Solo los elegidos obedecen.");
            yield return Cuadros(60);
            var uno = c.Director.Unidades.First(u => u.Viva && u.Bando == c.Director.Vista);
            yield return Toque(c.EnPantalla(uno.Posicion));
            yield return Esperar(() => m.Paso == PasoDeTutorialRts.Mover, 5f, "celular paso 1: el toque no selecciono");
            yield return Cuadros(45);

            Rotular("paso", "Para llevarlos a todos: mantené|SELECCIONAR y con otro dedo|dibujá un recuadro sobre la tropa.");
            yield return Cuadros(60);
            Vector2? sel = null;
            yield return Esperar(() => (sel = PerfilesEnPantalla.CentroDe("SELECCIONAR")) != null, 5f, "celular: no esta el boton SELECCIONAR");
            var (a, b) = Tropa(c);
            int boton = Apoyar(sel.Value); yield return Cuadros(25);
            int otro = Apoyar(a); yield return Cuadros(10);
            for (int i = 1; i <= 40; i++) { Mover(otro, Vector2.Lerp(a, b, i / 40f)); yield return Cuadros(1); }
            yield return Cuadros(10);
            Levantar(otro, b); yield return Cuadros(8);
            Levantar(boton, sel.Value);
            yield return Esperar(() => c.Seleccion.Count == ControladorDeTutorialRts.Soldados, 5f, "celular: el recuadro no selecciono a todos");
            yield return Cuadros(45);

            Rotular("paso", "PASO 2 de 3: MOVER|Tocá la marca verde:|la tropa va hasta ahí.");
            yield return Cuadros(60);
            yield return Toque(c.EnPantalla(ControladorDeTutorialRts.Marca));
            yield return Esperar(() => m.Paso == PasoDeTutorialRts.Atacar, 5f, "celular paso 2: la orden de mover no conto");
            yield return Esperar(() => Llegaron(c), 20f, "celular paso 2: la tropa no llego a la marca");
            yield return Cuadros(45);

            Rotular("paso", "PASO 3 de 3: ATACAR|Tocá el edificio enemigo|(marca roja) para destruirlo.");
            yield return Cuadros(60);
            yield return Toque(c.EnPantalla(ControladorDeTutorialRts.Objetivo));
            yield return Esperar(() => m.Paso == PasoDeTutorialRts.Listo, 90f, "celular paso 3: el edificio no cayo");
        }
    }
}
