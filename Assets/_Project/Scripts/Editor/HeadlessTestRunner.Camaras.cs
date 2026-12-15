using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Core;

namespace SP.EditorTools
{
    // #53/#54 (2026-12-15): check permanente de camaras. Una camara de capturas ("__shotcam", depth 0 como la MainCamera) quedo guardada en SC_Operacion.unity y
    // tapaba la cinematica y el juego con una vista fija. Regla por escena jugable: a pantalla solo dibuja UNA camara base y es la MainCamera;
    // ninguna camara cuyo nombre empiece con "__" (temporales de captura) puede estar guardada; las escenas adicionales (Cuarteles/Ciudad/Ruta) no traen camaras.
    public static partial class HeadlessTestRunner
    {
        public static List<string> CamarasSospechosasEnEscenas(out int escenasRevisadas, IEnumerable<string> escenas = null)
        {
            var problemas = new List<string>(); escenasRevisadas = 0;
            string original = EditorSceneManager.GetActiveScene().path;
            foreach (var path in escenas ?? AuditoriaDeDestruccion.Escenas)
            {
                if (!System.IO.File.Exists(path)) continue;
                var sc = EditorSceneManager.OpenScene(path, OpenSceneMode.Single); escenasRevisadas++;
                bool adicional = path.Contains("/Operacion/");
                var aPantalla = new List<Camera>();
                foreach (var r in sc.GetRootGameObjects())
                    foreach (var c in r.GetComponentsInChildren<Camera>(true))
                    {
                        if (c.name.StartsWith("__")) problemas.Add($"{sc.name}: camara temporal guardada en la escena '{c.name}'");
                        var d = c.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                        bool superpuesta = d != null && d.renderType == UnityEngine.Rendering.Universal.CameraRenderType.Overlay;
                        if (c.enabled && c.gameObject.activeInHierarchy && c.targetTexture == null && !superpuesta) aPantalla.Add(c);
                    }
                if (adicional && aPantalla.Count > 0) problemas.Add($"{sc.name}: escena adicional con {aPantalla.Count} camara(s) a pantalla ({aPantalla[0].name})");
                if (aPantalla.Count > 1) problemas.Add($"{sc.name}: {aPantalla.Count} camaras base dibujan a pantalla ({string.Join(", ", aPantalla.ConvertAll(c => c.name))})");
                if (aPantalla.Count == 1 && !aPantalla[0].CompareTag("MainCamera")) problemas.Add($"{sc.name}: la unica camara a pantalla '{aPantalla[0].name}' no es MainCamera");
            }
            if (!string.IsNullOrEmpty(original) && System.IO.File.Exists(original)) EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
            return problemas;
        }

        static void ChecksDeCamarasEnEscenas()
        {
            TestLog.Phase("FASE C2 - camaras: una sola camara base a pantalla en cada escena jugable");
            var problemas = CamarasSospechosasEnEscenas(out int n);
            Check($"camaras (#53/#54): en las {n} escenas jugables solo dibuja la MainCamera a pantalla y no hay camaras temporales guardadas ({problemas.Count} problemas{(problemas.Count > 0 ? ": " + string.Join(" | ", problemas) : "")})", problemas.Count == 0);
        }

        [MenuItem("Strategic Point/Validacion/Auditar camaras de las escenas")]
        static void MenuCamaras() { var p = CamarasSospechosasEnEscenas(out int n); Debug.Log($"[CAMARAS] {n} escenas, {p.Count} problemas\n" + string.Join("\n", p)); }
    }
}
