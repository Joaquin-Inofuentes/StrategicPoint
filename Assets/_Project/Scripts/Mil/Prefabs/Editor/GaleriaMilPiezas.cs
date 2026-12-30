using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;

namespace SP.Mil.Piezas.EditorMil
{
    // Galeria (poligono de tiro, pista y sala de mecanismos) y 20 piezas en una COPIA de un nivel existente. No edita escenas originales.
    public static class GaleriaMilPiezas
    {
        const string Carpeta = "Assets/_Project/Scripts/Mil/Prefabs/Escenas";
        const string Nivel = "Assets/_Project/Scenes/SC_TestLevel.unity";

        static GameObject Poner(FichaDePieza f, Vector3 pos, float yaw, Transform padre)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HornoDePiezas.Carpeta + "/" + f.Id + ".prefab");
            if (prefab == null) return null;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            return go;
        }

        public static void Armar()
        {
            FuenteDeFichas.Registrar();
            var cat = CatalogoDePiezas.Actual;
            Directory.CreateDirectory(Carpeta); AssetDatabase.Refresh();

            var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piso.name = "Piso"; piso.transform.position = new Vector3(0f, -0.5f, 0f); piso.transform.localScale = new Vector3(900f, 1f, 900f);
            float z = 0f;
            foreach (var grupo in cat.Todos.Where(f => !cat.EsVariante(f.Id)).GroupBy(f => f.Clase).OrderBy(g => g.Key))
            {
                var zona = new GameObject(grupo.Key == ClaseDePieza.Arma ? "PoligonoDeTiro" : grupo.Key == ClaseDePieza.Vehiculo ? "Pista" : "SalaDeMecanismos_" + grupo.Key).transform;
                float paso = grupo.Key == ClaseDePieza.Vehiculo ? 12f : grupo.Key == ClaseDePieza.Arma ? 2.5f : 6f;
                foreach (var fam in grupo.GroupBy(f => f.Familia))
                {
                    int i = 0;
                    foreach (var f in fam)
                    {
                        float alto = grupo.Key == ClaseDePieza.Arma ? 1.1f : 0f;
                        Poner(f, new Vector3((i - 7) * paso, alto, z), 180f, zona); i++;
                    }
                    z += paso;
                }
                z += 16f;
            }
            EditorSceneManager.SaveScene(escena, Carpeta + "/SC_GaleriaMilPiezas.unity");
            ArmadoDePieza.Vaciar();

            var copia = EditorSceneManager.OpenScene(Nivel, OpenSceneMode.Single);
            var raiz = new GameObject("PiezasMil").transform;
            var vivas = cat.Todos.Where(f => !cat.EsVariante(f.Id)).ToList();
            var elegidas = Enumerable.Range(0, 20).Select(k => vivas[k * vivas.Count / 20]).ToList();
            for (int i = 0; i < elegidas.Count; i++)
            {
                float a = i * Mathf.PI * 2f / elegidas.Count, r = elegidas[i].Clase == ClaseDePieza.Vehiculo ? 26f : 16f;
                Poner(elegidas[i], new Vector3(Mathf.Cos(a) * r, elegidas[i].Clase == ClaseDePieza.Arma ? 1f : 0f, Mathf.Sin(a) * r), -a * Mathf.Rad2Deg - 90f, raiz);
            }
            EditorSceneManager.SaveScene(copia, Carpeta + "/SC_TestLevel_MilPiezas.unity", true);
            Debug.Log("[MIL-PRE] galeria y copia de nivel guardadas; 20 piezas: " + string.Join(",", elegidas.Select(f => f.Id)));
        }
    }
}
