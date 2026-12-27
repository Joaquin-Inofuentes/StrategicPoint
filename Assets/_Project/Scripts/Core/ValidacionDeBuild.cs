using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Operacion;
using SP.Presentation;
using SP.Tutorial;

namespace SP.Core
{
    // 2026-11-27: "StrategicPoint.exe -validar <carpeta>" hace UNA corrida directo contra la build: desde el menu elige cada tarjeta como lo hace el boton
    // (TUTORIAL, NIVEL 1 = Operacion, NIVEL 2 bloqueado), espera a que cargue la escena correcta, la fotografia y escribe validacion_info.txt con OK/FALLO.
    // Un jugador nunca lo dispara (necesita el argumento). Sin Find* globales: las referencias salen de las raices de la escena activa.
    public sealed class ValidacionDeBuild : MonoBehaviour
    {
        static bool corriendo;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reiniciar() { corriendo = false; }
        string dir; readonly StringBuilder info = new StringBuilder(); bool ok = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-validar");
            int o = Array.IndexOf(a, "-operacion");   // #53/#54: "StrategicPoint.exe -operacion <carpeta>" entra directo a la Operacion Cuartel por el menu y fotografia 0..6 s con la lista de camaras
            if ((i < 0 || i + 1 >= a.Length) && (o < 0 || o + 1 >= a.Length)) return;
            if (corriendo) return; corriendo = true;
            var go = new GameObject("ValidacionDeBuild"); DontDestroyOnLoad(go);
            var v = go.AddComponent<ValidacionDeBuild>();
            if (i >= 0 && i + 1 < a.Length) { v.dir = a[i + 1]; v.StartCoroutine(v.Todo()); }
            else { v.dir = a[o + 1]; v.StartCoroutine(v.SoloOperacion()); }
        }

        void Dato(string s) { info.AppendLine(s); Debug.Log("[VALIDAR] " + s); }
        void Prueba(bool cond, string texto) { if (!cond) ok = false; Dato((cond ? "OK    " : "FALLO ") + texto); }

        static T Buscar<T>() where T : Component
        {
            foreach (var r in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                var c = r.GetComponentInChildren<T>(true); if (c != null) return c;
            }
            return null;
        }

        IEnumerator Espera(float s) { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < s) yield return null; }

        IEnumerator EsperaEscena(string nombre, float max)
        {
            float t0 = Time.realtimeSinceStartup;
            while (SceneManager.GetActiveScene().name != nombre && Time.realtimeSinceStartup - t0 < max) yield return null;
        }

        IEnumerator Foto(string nombre)
        {
            yield return new WaitForEndOfFrame();
            try { ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir, nombre + ".png")); } catch (Exception e) { Dato("captura " + nombre + ": " + e.Message); }
            yield return null; yield return null;
        }

        // #53/#54: en la Operacion a pantalla dibuja UNA sola camara base (la del jugador). Cada segundo: foto de la pantalla real + lista de camaras + prueba.
        IEnumerator FotosDeLaOperacion(string prefijo, int hasta)
        {
            float t0 = Time.realtimeSinceStartup; int ult = -1;
            while (ult < hasta)
            {
                int seg = Mathf.FloorToInt(Time.realtimeSinceStartup - t0);
                if (seg > ult)
                {
                    ult = Mathf.Min(seg, hasta);
                    Dato($"t={ult} s en la Operacion: " + AuditoriaDeCamaras.Informe().TrimEnd());
                    Prueba(AuditoriaDeCamaras.UnicaYCorrecta(), $"t={ult} s: a pantalla dibuja UNA sola camara base y es la del jugador (MainCamera); sobrantes: {AuditoriaDeCamaras.Sobrantes().Count}");
                    yield return Foto($"{prefijo}_t{ult}");
                }
                else yield return null;
            }
        }

        IEnumerator SoloOperacion()
        {
            System.IO.Directory.CreateDirectory(dir);
            yield return Espera(4f);
            var mm = Buscar<MainMenuController>();
            Prueba(mm != null, "el menu principal existe (MainMenuController)");
            if (mm == null) { Fin(); yield break; }
            mm.ElegirNivel(3);
            yield return EsperaEscena("SC_Operacion", 60f);
            Prueba(SceneManager.GetActiveScene().name == "SC_Operacion", "NIVEL 2 (Operacion) carga SC_Operacion (escena actual: " + SceneManager.GetActiveScene().name + ")");
            yield return FotosDeLaOperacion("op", 6);
            Fin();
        }

        IEnumerator Todo()
        {
            System.IO.Directory.CreateDirectory(dir);
            yield return Espera(4f);
            Dato("escena inicial: " + SceneManager.GetActiveScene().name + "  resolucion " + Screen.width + "x" + Screen.height);
            var mm = Buscar<MainMenuController>();
            Prueba(mm != null, "el menu principal existe (MainMenuController)");
            if (mm == null) { Fin(); yield break; }
            for (int n = 1; n <= 4; n++) Dato($"tarjeta {n}: '{MainMenuController.TextoDeTarjeta(n)}' jugable={MainMenuController.TarjetaJugable(n)}");
            Prueba(MainMenuController.TarjetaJugable(1) && MainMenuController.TarjetaJugable(2) && MainMenuController.TarjetaJugable(3), "TUTORIAL, NIVEL 1 (Strategic Point) y NIVEL 2 (Operacion) se pueden elegir");
            Prueba(!MainMenuController.TarjetaJugable(4), "NIVEL 3 esta bloqueado (en desarrollo)");
            Prueba(MainMenuController.TextoDeTarjeta(1).StartsWith("TUTORIAL") && MainMenuController.TextoDeTarjeta(2).StartsWith("NIVEL 1 · STRATEGIC POINT") && MainMenuController.TextoDeTarjeta(3).StartsWith("NIVEL 2 · OPERACION CUARTEL"), "los nombres de las tarjetas son TUTORIAL / NIVEL 1 (Strategic Point) / NIVEL 2 (Operacion Cuartel)");
            yield return Foto("1_menu");

            // Tarjeta bloqueada: no debe cargar nada.
            mm.ElegirNivel(4); yield return Espera(1.5f);
            Prueba(SceneManager.GetActiveScene().name == "SC_MainMenu", "elegir NIVEL 3 (bloqueado) no carga ninguna escena");
            yield return Foto("2_menu_bloqueado");

            // TUTORIAL
            mm = Buscar<MainMenuController>();
            if (mm != null) mm.ElegirNivel(1);
            yield return EsperaEscena("SC_Tutorial", 40f);
            Prueba(SceneManager.GetActiveScene().name == "SC_Tutorial", "TUTORIAL carga SC_Tutorial (escena actual: " + SceneManager.GetActiveScene().name + ")");
            yield return Espera(8f);
            var tm = TutorialManager.Instance;
            Prueba(tm != null, "el TutorialManager esta vivo" + (tm != null ? $" (modo simple={TutorialManager.ModoSimple}, pasos={tm.Total})" : ""));
            yield return Foto("3_tutorial");

            // NIVEL 2 = Operacion (tarjeta 3)
            SP.Core.RelojDeJuego.PedirEscala(1f);
            SceneLoader.Cargar("SC_MainMenu");
            yield return EsperaEscena("SC_MainMenu", 40f);
            yield return Espera(3f);
            mm = Buscar<MainMenuController>();
            Prueba(mm != null, "se vuelve al menu desde el tutorial");
            if (mm != null) mm.ElegirNivel(3);
            yield return EsperaEscena("SC_Operacion", 60f);
            Prueba(SceneManager.GetActiveScene().name == "SC_Operacion", "NIVEL 2 (Operacion) carga SC_Operacion (escena actual: " + SceneManager.GetActiveScene().name + ")");
            yield return FotosDeLaOperacion("op", 5);   // #53/#54: pantalla real y camaras a 0..5 s
            yield return Espera(5f);
            var d = OperacionDirector.Instancia;
            Prueba(d != null, "el director de la Operacion esta vivo" + (d != null ? $" (fase {d.Fase})" : ""));
            yield return Foto("4_nivel1_operacion");

            // NIVEL 1 = Strategic Point (mision clasica, SC_Gameplay) elegido desde el menu (tarjeta 2): ElegirNivel(2) abre la dificultad, IniciarPartida carga la escena.
            SP.Core.RelojDeJuego.PedirEscala(1f);
            SceneLoader.Cargar("SC_MainMenu");
            yield return EsperaEscena("SC_MainMenu", 40f);
            yield return Espera(3f);
            mm = Buscar<MainMenuController>();
            Prueba(mm != null, "se vuelve al menu desde el Nivel 2 (Operacion)");
            if (mm != null) { mm.ElegirNivel(2); yield return Espera(1f); Prueba(mm.UltimoNivelPedido == "Nivel 1", "elegir NIVEL 1 (Strategic Point) abre la eleccion de dificultad (ultimo nivel pedido: " + mm.UltimoNivelPedido + ")"); yield return Foto("5_nivel2_dificultad"); mm.IniciarPartida(SP.Core.NivelDificultad.Medio); }
            yield return EsperaEscena("SC_Gameplay", 60f);
            Prueba(SceneManager.GetActiveScene().name == "SC_Gameplay", "NIVEL 1 (Strategic Point) carga SC_Gameplay (escena actual: " + SceneManager.GetActiveScene().name + ")");
            yield return Espera(10f);
            Prueba(SP.Mision.MisionDirector.Activo, "el director de la mision clasica esta vivo" + (SP.Mision.MisionDirector.Activo ? $" (fase {SP.Mision.MisionDirector.Instancia.Fase})" : ""));
            yield return Foto("6_nivel2_mision");
            Fin();
        }

        void Fin()
        {
            Dato(ok ? "RESULTADO: TODO OK" : "RESULTADO: HAY FALLOS");
            try { System.IO.File.WriteAllText(System.IO.Path.Combine(dir, "validacion_info.txt"), info.ToString()); } catch (Exception) { }
            Application.Quit();
        }
    }
}
