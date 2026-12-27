using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Player;
using SP.Tutorial;

namespace SP.EditorTools
{
    // Sonda sin graficos del paso del cuchillo del tutorial (A01, punto 8): salta los pasos anteriores, NO mueve al jugador y
    // mide cuanto tarda el enemigo de practica en quedar a tiro; despues tira tajos hasta derribarlo.
    //   unity_cola.sh cuchillo -nographics -executeMethod SP.EditorTools.SondaDelCuchillo.Correr -salida x.txt
    [InitializeOnLoad]
    public static class SondaDelCuchillo
    {
        const string Clave = "SP.SondaDelCuchillo.activa";

        static SondaDelCuchillo()
        {
            if (SessionState.GetBool(Clave, false)) EditorApplication.update += Cuadro;
        }

        public static void Correr()
        {
            EditorSceneManager.OpenScene(AssetDatabase.FindAssets("SC_Tutorial t:Scene").Select(AssetDatabase.GUIDToAssetPath)
                .First(p => Path.GetFileNameWithoutExtension(p) == "SC_Tutorial"));
            SessionState.SetBool(Clave, true);
            EditorApplication.update += Cuadro;
            EditorApplication.isPlaying = true;
        }

        static int cuadros, ultimo = -1;
        static float proximo, desde = -1f, aTiro = -1f, distanciaInicial;

        static void Cuadro()
        {
            if (!Application.isPlaying) return;
            if (cuadros++ == 0) { Time.captureDeltaTime = 1f / 30f; Application.runInBackground = true; PartidaGuardada.ModoPrueba = true; }
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                foreach (var c in Camera.allCameras) c.cullingMask = 0;
            if (Time.frameCount == ultimo) return;
            ultimo = Time.frameCount;
            if (cuadros > 60000) { Cerrar("SIN LLEGAR AL PASO O SIN TERMINARLO"); return; }

            var tm = TutorialManager.Instance;
            var driver = PlayerInputDriver.Activo;
            var yo = driver != null && driver.Brain != null ? driver.Brain.Current : null;
            if (tm == null || yo == null || tm.PasoActual == null) return;
            if (desde < 0f)
            {
                if (tm.PasoActual.Id != "cuchillo")
                {
                    if (Time.time >= proximo) { proximo = Time.time + 0.5f; tm.SaltarPaso(); }
                    return;
                }
                if (tm.EnemigoCuchillo == null) return;
                desde = Time.time;
                distanciaInicial = Vector3.Distance(yo.transform.position, tm.EnemigoCuchillo.transform.position);
                return;
            }
            var enemigo = tm.EnemigoCuchillo;
            bool sigue = tm.PasoActual.Id == "cuchillo" && enemigo != null && enemigo.GetComponent<Soldier>().Health.IsAlive;
            if (!sigue) { Cerrar($"DERRIBADO a los {Time.time - desde:0.0} s"); return; }
            float d = Vector3.Distance(yo.transform.position, enemigo.transform.position);
            if (aTiro < 0f && d <= 2f) aTiro = Time.time - desde;
            if (aTiro >= 0f && Time.time >= proximo)
            {
                proximo = Time.time + 0.8f;
                var hacia = enemigo.transform.position - yo.transform.position; hacia.y = 0f;
                yo.transform.rotation = Quaternion.LookRotation(hacia);
                yo.Weapon.TryMelee();
            }
            if (Time.time - desde > 30f) Cerrar($"SIN TERMINAR a los 30 s, distancia {d:0.0} m");
        }

        static void Cerrar(string resultado)
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-salida");
            string texto = $"cuchillo: {resultado}; distancia inicial {distanciaInicial:0.0} m; a tiro (2 m) sin mover al jugador a los {aTiro:0.0} s";
            File.WriteAllText(i >= 0 ? args[i + 1] : "cuchillo.txt", texto);
            Debug.Log("[Sonda] " + texto);
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Cuadro;
            EditorApplication.Exit(0);
        }
    }
}
