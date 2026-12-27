using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Combat;
using SP.Vida.Tropa;

namespace SP.EditorTools
{
    // Crea la escena banco y construye un player Linux que solo la incluye (rapido de rehacer).
    //   -executeMethod SP.EditorTools.ConstruirBancoDeTropa.Construir -salida /ruta/Banco.x86_64
    public static class ConstruirBancoDeTropa
    {
        public const string Ruta = "Assets/_Project/Scenes/Vida/" + BancoDeTropa.Escena + ".unity";

        public static void CrearEscena()
        {
            System.IO.Directory.CreateDirectory("Assets/_Project/Scenes/Vida");
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var banco = new GameObject("BancoDeTropa").AddComponent<BancoDeTropa>();
            banco.prefabAliado = BancoDeTropaEdicion.Prefab(BancoDeTropaEdicion.Aliado);
            banco.prefabEnemigo = BancoDeTropaEdicion.Prefab(BancoDeTropaEdicion.Enemigo);
            banco.prefabProyectil = BancoDeTropaEdicion.Prefab(BancoDeTropaEdicion.Bala).GetComponent<Projectile>();
            EditorSceneManager.SaveScene(escena, Ruta);
        }

        public static void Construir()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-salida");
            var salida = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Builds/Vida/Banco.x86_64";
            CrearEscena();
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Ruta }, locationPathName = salida, target = BuildTarget.StandaloneLinux64, options = BuildOptions.None });
            Debug.Log($"[VidaSol] build {r.summary.result} errores={r.summary.totalErrors} salida={salida}");
            EditorApplication.Exit(r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }
    }
}
