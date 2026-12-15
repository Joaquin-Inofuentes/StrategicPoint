using UnityEngine;

namespace SP.Presentation
{
    // Bug #046 (2026-12-14): "los arboles y arbustos tambien deben ser destruibles". Los arbustos grandes y medios de SC_Gameplay son detalles del Terrain
    // (no son GameObjects). Cada bloque de celdas con arbustos lleva un BoxCollider + ObstacleMarker + este componente: cuando el marker colapsa,
    // AlCaer pone en cero esas celdas de la capa de detalle (el arbusto desaparece del terreno) y lo parte en trozos con la malla del prototipo.
    // El terreno se clona la primera vez en juego, igual que con los arboles (ArbolDeTerreno.DatosPropios), para no tocar el asset en disco.
    public class MatorralDeTerreno : MonoBehaviour
    {
        public Terrain Terreno;
        public int Capa;
        public int X, Y, Ancho, Alto;   // celdas del mapa de detalle: [X, X+Ancho) x [Y, Y+Alto)

        public static int Caidos { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Caidos = 0; }

        public void AlCaer(Vector3 origen, float fuerza)
        {
            if (!Application.isPlaying || Terreno == null) return;
            var td = ArbolDeTerreno.DatosPropios(Terreno);
            var protos = td.detailPrototypes;
            int w = Mathf.Min(Ancho, td.detailWidth - X), h = Mathf.Min(Alto, td.detailHeight - Y);
            if (w <= 0 || h <= 0) return;
            var mapa = td.GetDetailLayer(X, Y, w, h, Capa);
            int antes = 0;
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { antes += mapa[j, i]; mapa[j, i] = 0; }
            td.SetDetailLayer(X, Y, Capa, mapa);
            Caidos++;
            if (antes <= 0 || Capa < 0 || Capa >= protos.Length || protos[Capa].prototype == null) return;
            var mf0 = protos[Capa].prototype.GetComponentInChildren<MeshFilter>();
            var mr0 = protos[Capa].prototype.GetComponentInChildren<MeshRenderer>();
            if (mf0 == null || mr0 == null) return;
            var raiz = new GameObject("MatorralCaido_tmp").transform;
            raiz.SetPositionAndRotation(transform.position + Vector3.down * (transform.localScale.y * 0.5f - 0.05f), Quaternion.identity);
            var hijo = new GameObject("Malla");
            hijo.transform.SetParent(raiz, false);
            hijo.transform.localScale = mf0.transform.localScale * 1.15f;
            hijo.AddComponent<MeshFilter>().sharedMesh = mf0.sharedMesh;
            var mr = hijo.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mr0.sharedMaterial;
            Fragmentador.Romper(raiz, origen, fuerza, 14);
            mr.enabled = false;
            Destroy(raiz.gameObject);
        }
    }
}
