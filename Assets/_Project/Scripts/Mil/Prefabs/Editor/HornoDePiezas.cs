using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;
using SP.Mil.Piezas.Controlador;

namespace SP.Mil.Piezas.EditorMil
{
    // Genera Resources/Mil/Prefabs/p/<id>.prefab: raiz con la vista (arma la malla al habilitarse) y el controlador de su clase. Sin mallas.
    public static class HornoDePiezas
    {
        public const string Carpeta = "Assets/_Project/Resources/Mil/Prefabs/p";

        [MenuItem("StrategicPoint/Mil/Hornear prefabs")]
        public static void Hornear()
        {
            FuenteDeFichas.Registrar();
            var cat = CatalogoDePiezas.Actual;
            Directory.CreateDirectory(Carpeta);
            AssetDatabase.Refresh();
            var vigentes = cat.Todos.Where(f => !cat.EsVariante(f.Id)).ToList();
            var nombres = new System.Collections.Generic.HashSet<string>(vigentes.Select(f => f.Id));
            foreach (var viejo in Directory.GetFiles(Carpeta, "*.prefab"))
                if (!nombres.Contains(Path.GetFileNameWithoutExtension(viejo))) AssetDatabase.DeleteAsset(viejo.Replace('\\', '/'));
            int n = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var f in vigentes)
                {
                    var go = new GameObject(f.Id);
                    go.SetActive(false);   // la vista no se arma dentro del prefab
                    var vista = go.AddComponent<VistaPiezaMil>();
                    var so = new SerializedObject(vista); so.FindProperty("id").stringValue = f.Id; so.ApplyModifiedPropertiesWithoutUndo();
                    switch (f.Clase)
                    {
                        case ClaseDePieza.Arma: go.AddComponent<ArmaMil>(); break;
                        case ClaseDePieza.Vehiculo: go.AddComponent<VehiculoMil>(); break;
                        default:
                            go.AddComponent<InteractuableMil>();
                            if (f.Clase == ClaseDePieza.Desplegable && f.Tiene("dano")) { go.AddComponent<ArmaMil>(); go.AddComponent<TorretaMil>(); }
                            break;
                    }
                    go.SetActive(true);
                    foreach (var h in go.GetComponentsInChildren<Transform>(true).Where(t => t != go.transform && t.parent == go.transform).ToArray()) Object.DestroyImmediate(h.gameObject);
                    PrefabUtility.SaveAsPrefabAsset(go, Carpeta + "/" + f.Id + ".prefab");
                    Object.DestroyImmediate(go);
                    n++;
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            ArmadoDePieza.Vaciar();
            AssetDatabase.SaveAssets();
            long mayor = Directory.GetFiles(Carpeta, "*.prefab").Select(p => new FileInfo(p).Length).DefaultIfEmpty(0).Max();
            Debug.Log($"[MIL-PRE] horneados {n} prefabs, mayor {mayor} bytes");
        }
    }
}
