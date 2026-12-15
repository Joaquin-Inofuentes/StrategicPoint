using System.Collections.Generic;
using UnityEngine;

namespace SP.Presentation
{
    // Bug #037/#038 (2026-12-14): "todo es destructible, los arboles tambien". Un arbol del Terrain no es un GameObject: solo existe como TreeInstance.
    // Cada capsula de colision de ArbolesColliders lleva este componente (mas un ObstacleMarker): cuando el marker colapsa, AlCaer saca el arbol del
    // terreno y lo parte en trozos con la malla de su prototipo (mismo Fragmentador que muros y props).
    // El terreno se CLONA la primera vez (en juego): TerrainData es un asset y sacar arboles sin clonar lo dejaria modificado en disco al salir de Play.
    public class ArbolDeTerreno : MonoBehaviour
    {
        public Terrain Terreno;
        public int Prototipo;
        public float Ancho = 1f, Alto = 1f;

        static readonly HashSet<TerrainData> clonados = new HashSet<TerrainData>();
        public static int Caidos { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { clonados.Clear(); Caidos = 0; }

        public static TerrainData DatosPropios(Terrain t)
        {
            var td = t.terrainData;
            if (clonados.Contains(td)) return td;
            var copia = Object.Instantiate(td);
            copia.name = td.name + "_enJuego";
            t.terrainData = copia;
            var tc = t.GetComponent<TerrainCollider>();
            if (tc != null) tc.terrainData = copia;
            clonados.Add(copia);
            return copia;
        }

        public void AlCaer(Vector3 origen, float fuerza)
        {
            if (!Application.isPlaying || Terreno == null) return;
            var td = DatosPropios(Terreno);
            var size = td.size; var org = Terreno.transform.position;
            var arboles = td.treeInstances;
            int mejor = -1; float mejorD = 1.2f * 1.2f;
            for (int i = 0; i < arboles.Length; i++)
            {
                if (arboles[i].prototypeIndex != Prototipo) continue;
                float dx = arboles[i].position.x * size.x + org.x - transform.position.x;
                float dz = arboles[i].position.z * size.z + org.z - transform.position.z;
                float d = dx * dx + dz * dz;
                if (d < mejorD) { mejorD = d; mejor = i; }
            }
            if (mejor < 0) return;
            var inst = arboles[mejor];
            var protos = td.treePrototypes;
            var lista = new List<TreeInstance>(arboles);
            lista.RemoveAt(mejor);
            td.SetTreeInstances(lista.ToArray(), false);
            Caidos++;

            // Trozos con la malla real del arbol: una raiz temporal con la malla del prototipo, escalada como la instancia.
            if (Prototipo < 0 || Prototipo >= protos.Length || protos[Prototipo].prefab == null) return;
            var mf0 = protos[Prototipo].prefab.GetComponentInChildren<MeshFilter>();
            var mr0 = protos[Prototipo].prefab.GetComponentInChildren<MeshRenderer>();
            if (mf0 == null || mr0 == null) return;
            var raiz = new GameObject("ArbolCaido_tmp").transform;
            raiz.SetPositionAndRotation(transform.position, Quaternion.Euler(0f, inst.rotation * Mathf.Rad2Deg, 0f));
            raiz.localScale = new Vector3(inst.widthScale, inst.heightScale, inst.widthScale);
            var hijo = new GameObject("Malla");
            hijo.transform.SetParent(raiz, false);
            hijo.transform.localPosition = mf0.transform.localPosition;
            hijo.transform.localRotation = mf0.transform.localRotation;
            hijo.transform.localScale = mf0.transform.localScale;
            hijo.AddComponent<MeshFilter>().sharedMesh = mf0.sharedMesh;
            var mr = hijo.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mr0.sharedMaterial;
            Fragmentador.Romper(raiz, origen, fuerza, 16);
            mr.enabled = false;
            Destroy(raiz.gameObject);
        }
    }
}
