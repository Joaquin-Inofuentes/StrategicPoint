using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Saca del prefab de siempre el esqueleto con su Animator y lo guarda en Resources, para vestir cuerpos animados por codigo.
    //   Tools/Linux/unity_cola.sh cuerpo -nographics -quit -executeMethod SP.EditorTools.ConstruirCuerpoDeTropa.Construir
    public static class ConstruirCuerpoDeTropa
    {
        const string Origen = "Assets/_Project/Prefabs/P_Soldier_Ally.prefab", Destino = "Assets/_Project/Resources/" + SP.Tropa.PielDeSoldado.Ruta + ".prefab";

        [MenuItem("SP/Tropa/Cuerpo de soldado")]
        public static void Construir()
        {
            var s = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Origen));
            var anim = s.GetComponentInChildren<Animator>(true);
            var go = anim.gameObject;
            go.transform.SetParent(null, false);
            go.name = "P_CuerpoDeSoldado";
            go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity;
            foreach (var c in go.GetComponentsInChildren<Component>(true))
                if (!(c is Transform) && !(c is Animator) && !(c is SkinnedMeshRenderer)) { Debug.Log("[Cuerpo] sin " + c.GetType().Name); Object.DestroyImmediate(c); }
            PrefabUtility.SaveAsPrefabAsset(go, Destino);
            Object.DestroyImmediate(go); Object.DestroyImmediate(s);
            Debug.Log("[Cuerpo] listo " + Destino);
        }
    }
}
