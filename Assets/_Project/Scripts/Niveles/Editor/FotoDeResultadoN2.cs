using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.EditorTools
{
    // Pone la pantalla de victoria de la Operacion (NIVEL 2 COMPLETADO) a los pocos segundos de cargar y le saca una foto.
    //   XVFB=1 unity_cola.sh foto2 -executeMethod SP.EditorTools.FotoDeResultadoN2.Correr -fotos <carpeta>
    [InitializeOnLoad]
    public static class FotoDeResultadoN2
    {
        const string Clave = "SP.FotoDeResultadoN2.activa";
        static double desde = -1, mostrada = -1;
        static int mascara = ~0;

        static FotoDeResultadoN2()
        {
            if (SessionState.GetBool(Clave, false)) EditorApplication.update += Cuadro;
        }

        public static void Correr()
        {
            EditorSceneManager.OpenScene(AssetDatabase.FindAssets("SC_Operacion t:Scene").Select(AssetDatabase.GUIDToAssetPath)
                .First(p => Path.GetFileNameWithoutExtension(p) == "SC_Operacion"));
            SessionState.SetBool(Clave, true);
            EditorApplication.update += Cuadro;
            EditorApplication.isPlaying = true;
        }

        static void Cuadro()
        {
            if (!Application.isPlaying) return;
            if (desde < 0) { desde = EditorApplication.timeSinceStartup; Application.runInBackground = true; PartidaGuardada.ModoPrueba = true; }
            var salida = GameOutcomeController.Activo;
            var cam = CamaraPrincipal.Actual;
            double t = EditorApplication.timeSinceStartup - desde;
            if (t > 300) { Salir(1); return; }
            if (salida == null || cam == null || t < 25) return;
            if (mostrada < 0)
            {
                mostrada = t;
                salida.ShowVictory(false, SP.Operacion.OperacionDirector.AlfaDeFondoDeVictoria);
                return;
            }
            if (t - mostrada < 20) return;
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-fotos");
            string carpeta = i >= 0 ? args[i + 1] : "fotos";
            Directory.CreateDirectory(carpeta);
            Foto.Sacar(Path.Combine(carpeta, "SC_Operacion_final.jpg"), cam, mascara);
            Salir(0);
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Cuadro;
            EditorApplication.Exit(codigo);
        }
    }
}
