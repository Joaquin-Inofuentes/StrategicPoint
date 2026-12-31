using System.IO;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Fase 3: la pausa es una sola para todo el juego. Las escenas de campana y el menu traen el arbol de paneles guardado en la
    // escena; los modos que antes tenian su propia ventana (zombis cooperativo, oleadas, MOBA, RTS, vehiculos, catastrofes) lo
    // instancian de este prefab, que se arma con EL MISMO codigo (BuildPauseUI). Si cambia BuildPauseUI hay que regenerarlo:
    //   Tools/Linux/unity_cola.sh prefabpausa -nographics -executeMethod SP.EditorTools.HeadlessTestRunner.GenerarPrefabDePausa -quit
    public static partial class HeadlessTestRunner
    {
        public const string RutaDelPrefabDePausa = "Assets/_Project/Resources/" + SP.Presentation.Pausa.RutaDelPrefab + ".prefab";

        public static void GenerarPrefabDePausa()
        {
            var raiz = new GameObject("RaizTemporal", typeof(RectTransform));
            try
            {
                hudScalerRef = null; aimUiRef = null;
                BuildPauseUI(raiz.transform);
                var pc = raiz.transform.Find("PauseController").gameObject;
                Directory.CreateDirectory(Path.GetDirectoryName(RutaDelPrefabDePausa));
                PrefabUtility.SaveAsPrefabAsset(pc, RutaDelPrefabDePausa, out bool bien);
                Debug.Log("[Pausa] prefab comun " + (bien ? "guardado en " : "NO se pudo guardar en ") + RutaDelPrefabDePausa);
                if (!bien && Application.isBatchMode) EditorApplication.Exit(1);
            }
            finally
            {
                Object.DestroyImmediate(raiz);
                pauseControllerRef = null;
            }
            AssetDatabase.SaveAssets();
        }

        // El arbol de la pausa recien armado, suelto (para las pruebas que comparan el prefab con lo que arma el codigo).
        public static GameObject ArmarPausaSuelta()
        {
            var raiz = new GameObject("RaizTemporal", typeof(RectTransform));
            hudScalerRef = null; aimUiRef = null;
            BuildPauseUI(raiz.transform);
            pauseControllerRef = null;
            return raiz;
        }
    }
}
