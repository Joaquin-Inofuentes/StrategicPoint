using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    // Auditoria de rendimiento (R1, R3, R4): corrige las escenas ya generadas sin rehacerlas. Los generadores hacen lo mismo,
    // asi que volver a generar un nivel da el mismo resultado. Idempotente.
    //   XVFB=1 ... -quit -executeMethod SP.EditorTools.AjusteDeRendimiento.Aplicar
    public static class AjusteDeRendimiento
    {
        public const float PlanoLejano = 300f;   // la niebla tapa todo desde 280 m (LuzLegible.FinDeNiebla)
        static readonly string[] Vestidos = { "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio" };

        public static void Aplicar()
        {
            foreach (var nombre in Vestidos)
            {
                var s = EditorSceneManager.OpenScene(KitDePlano.Dir + nombre + ".unity");
                int apagadas = 0, faroles = 0;
                foreach (var raiz in s.GetRootGameObjects())
                {
                    foreach (var l in raiz.GetComponentsInChildren<Light>(true))
                    {
                        if (l.type != LightType.Point) continue;
                        if (EsDelPrefabDeFarol(l.transform)) { l.shadows = LightShadows.None; l.enabled = false; apagadas++; }
                        else if (l.name == "Luz" && l.transform.parent != null && l.transform.parent.name.StartsWith("Luz_"))
                        { l.range = VestidorDeNivel.AlcanceDeFarol; l.intensity = VestidorDeNivel.IntensidadDeFarol; faroles++; }
                        else continue;
                        PrefabUtility.RecordPrefabInstancePropertyModifications(l);
                        EditorUtility.SetDirty(l);
                    }
                    foreach (var cam in raiz.GetComponentsInChildren<Camera>(true))
                        if (cam.targetTexture == null) { cam.farClipPlane = PlanoLejano; PrefabUtility.RecordPrefabInstancePropertyModifications(cam); EditorUtility.SetDirty(cam); }
                }
                EditorSceneManager.MarkSceneDirty(s);
                EditorSceneManager.SaveScene(s);
                Debug.Log($"[AjusteDeRendimiento] {nombre}: {apagadas} luces de prefab apagadas, {faroles} faroles recalibrados");
            }

            var bruma = EditorSceneManager.OpenScene(KitDePlano.Dir + "SC_DominioBruma.unity");
            var mallas = new List<MeshFilter>();
            foreach (var raiz in bruma.GetRootGameObjects())
                foreach (var mf in raiz.GetComponentsInChildren<MeshFilter>(true))
                    if (mf.transform.parent != null && mf.transform.parent.name == "Paisaje") mallas.Add(mf);
            int chicos = 0;
            foreach (var mf in mallas) chicos += KitDeTerreno.SepararDetalle(mf);
            EditorSceneManager.MarkSceneDirty(bruma);
            EditorSceneManager.SaveScene(bruma);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AjusteDeRendimiento] SC_DominioBruma: {mallas.Count} cuadros, {chicos} triangulos de detalle sin sombra y con LOD");
        }

        static bool EsDelPrefabDeFarol(Transform t)
        {
            for (var p = t; p != null; p = p.parent)
                if (p.name.StartsWith("P_Env_Farol")) return true;
            return false;
        }
    }
}
