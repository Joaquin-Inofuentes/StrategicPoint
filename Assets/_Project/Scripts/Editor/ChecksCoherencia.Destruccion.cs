using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Presentation;

namespace SP.EditorTools
{
    // El vigilante de destruccion de una escena con pasada propia (tutorial, N1, blockouts) no puede seguir vivo en la siguiente.
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-DES-VIGILANTE")]
        public static List<string> ElVigilanteDeDestruccionNoCambiaDeEscena()
        {
            var fallas = new List<string>();
            var primera = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            DestructibilidadDelNivel.CrearVigilante(primera);
            var n5 = EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Nivel5.unity", OpenSceneMode.Single);
            int vivos = DestructibilidadDelNivel.VigilantesVivos();
            if (vivos > 0)
            {
                fallas.Add($"quedan {vivos} VigilanteDeDestruccionTotal de la escena anterior");
                DestructibilidadDelNivel.AplicarEnEditor();   // lo que haria su proximo Update
                foreach (var t in n5.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Where(t => t.name.StartsWith("Terraza_")))
                    if (t.GetComponent<ObstacleMarker>() != null) fallas.Add($"en N5 {t.name} quedo rompible");
                foreach (var v in Resources.FindObjectsOfTypeAll<GameObject>().Where(g => g.name == "VigilanteDeDestruccionTotal").ToList()) Object.DestroyImmediate(v);
            }
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return fallas;
        }
    }
}
