using System.Collections.Generic;
using System.IO;
using System.Linq;
using SP.Mil.Geo.Controlador;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    // Galería y copias de dos niveles vestidas (las escenas originales no se tocan).
    //   -executeMethod SP.EditorTools.EscenasMilGeo.Construir
    public static class EscenasMilGeo
    {
        public const string Carpeta = "Assets/_Project/Scenes/Mil/Geo";
        public const string Galeria = Carpeta + "/SC_GaleriaMilGeo.unity";
        public static readonly string[] Niveles = { "SC_Nivel3", "SC_Nivel4" };
        public static string Copia(string nivel) => $"{Carpeta}/{nivel}_MilGeo.unity";

        public static void Construir()
        {
            Directory.CreateDirectory(Carpeta);
            AssetDatabase.Refresh();
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camara = new GameObject("Camara", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            camara.transform.position = new Vector3(8f, 7f, -10f); camara.transform.rotation = Quaternion.Euler(24f, 0f, 0f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional; sol.intensity = 1.4f; sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(42f, -25f, 0f);
            new GameObject("Galeria").AddComponent<GaleriaGeo>();
            EditorSceneManager.SaveScene(escena, Galeria);

            foreach (var nivel in Niveles)
            {
                AssetDatabase.DeleteAsset(Copia(nivel));
                if (!AssetDatabase.CopyAsset($"Assets/_Project/Scenes/{nivel}.unity", Copia(nivel))) { Debug.LogError("[MilGeo] no se pudo copiar " + nivel); continue; }
                var copia = EditorSceneManager.OpenScene(Copia(nivel), OpenSceneMode.Single);
                var malla = NavMesh.CalculateTriangulation();
                if (malla.vertices.Length == 0) { Debug.LogError($"[MilGeo] {nivel} sin NavMesh"); continue; }
                var zona = new Bounds(malla.vertices[0], Vector3.zero);
                foreach (var v in malla.vertices) zona.Encapsulate(v);
                var vestidor = new GameObject("VestidoMilGeo").AddComponent<VestidorDeZona>();
                vestidor.centro = new Vector3(zona.center.x, zona.center.y + 1.5f, zona.center.z);
                vestidor.tamano = new Vector3(zona.size.x + 24f, zona.size.y + 3f, zona.size.z + 24f);
                vestidor.semilla = nivel == Niveles[0] ? 31 : 47;
                EditorSceneManager.MarkSceneDirty(copia);
                EditorSceneManager.SaveScene(copia);
            }
            AssetDatabase.SaveAssets();
        }
    }

    public static partial class ChecksCoherencia
    {
        static float LargoNavMesh(NavMeshTriangulation t) => t.vertices.Length * 1000f + t.indices.Length + t.vertices.Sum(v => v.x + v.y + v.z) * 0.001f;

        [Coherencia("MIL-GEO-INTEGRACION dos niveles copiados y vestidos sin tocar NavMesh ni rutas")]
        static List<string> MilGeoIntegracion()
        {
            var fallas = new List<string>();
            if (!File.Exists(EscenasMilGeo.Galeria)) fallas.Add("falta la galería");
            foreach (var nivel in EscenasMilGeo.Niveles)
            {
                var ruta = EscenasMilGeo.Copia(nivel);
                if (!File.Exists(ruta)) { fallas.Add(nivel + ": falta la copia"); continue; }
                EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
                var antes = NavMesh.CalculateTriangulation();
                var vestidor = Object.FindFirstObjectByType<VestidorDeZona>();
                if (vestidor == null) { fallas.Add(nivel + ": sin vestidor"); continue; }
                Physics.SyncTransforms();
                int puestos = vestidor.Vestir();
                Debug.Log($"[MilGeo] {nivel}: {puestos} objetos puestos");
                if (puestos < 20) fallas.Add($"{nivel}: solo {puestos} objetos puestos");
                if (LargoNavMesh(antes) != LargoNavMesh(NavMesh.CalculateTriangulation())) fallas.Add(nivel + ": cambió el NavMesh");
                int encima = vestidor.GetComponentsInChildren<Collider>().Count(c =>
                    NavMesh.SamplePosition(c.bounds.center - Vector3.up * c.bounds.extents.y, out var h, 0.5f, NavMesh.AllAreas)
                    && c.bounds.Contains(new Vector3(h.position.x, c.bounds.center.y, h.position.z)));
                if (encima > 0) fallas.Add($"{nivel}: {encima} colisionadores sobre el NavMesh");
                FabricaGeo.Actual.Vaciar();
            }
            return fallas;
        }
    }
}
