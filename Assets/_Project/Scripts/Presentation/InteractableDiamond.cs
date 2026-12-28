using UnityEngine;

namespace SP.Presentation
{
    public class InteractableDiamond : MonoBehaviour
    {
        public System.Func<bool> Condicion;
        GameObject marcador;
        static GameObject raizDeIconos;   // buscarla lee el nombre de cada raiz de la escena, y eso pide memoria
        bool enSuelo;   // bug #192: el rombo de la municion caida va acostado en el piso, sin girar hacia la camara

        public static InteractableDiamond Agregar(Transform padre, Vector3 localOffset, Color color, bool enSuelo = false, float escala = 1f)
        {
            var go = new GameObject("InteractableDiamond");
            go.transform.SetParent(padre, false);
            go.transform.localPosition = localOffset;
            var rombo = go.AddComponent<InteractableDiamond>();
            rombo.enSuelo = enSuelo;

            rombo.marcador = new GameObject("Rombo");
            rombo.marcador.transform.SetParent(go.transform, false);
            rombo.marcador.transform.localScale = Vector3.one * escala;
            if (enSuelo) rombo.marcador.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            DiamondGizmo.CrearCara("Borde", rombo.marcador.transform, 0.4f, DiamondGizmo.NuevoMaterialCompartido(Color.white));
            var interior = DiamondGizmo.CrearCara("Interior", rombo.marcador.transform, 0.28f, DiamondGizmo.NuevoMaterialCompartido(color));
            interior.transform.localPosition = new Vector3(0f, 0f, -0.02f);

            var layer = LayerMask.NameToLayer("Minimap");
            if (layer < 0) layer = 8;
            var icon = MinimapIcon.Spawn(padre, color, layer, 1.2f);
            icon.ConvertirEnRombo();
            if (raizDeIconos == null) raizDeIconos = SP.Core.RaicesDeEscena.Buscar("InteractuablesIconosRoot");
            if (raizDeIconos == null) raizDeIconos = new GameObject("InteractuablesIconosRoot");
            icon.transform.SetParent(raizDeIconos.transform, true);

            return rombo;
        }

        void LateUpdate()
        {
            bool visible = Condicion == null || Condicion();
            if (marcador.activeSelf != visible) marcador.SetActive(visible);
            if (!visible) return;

            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null && !enSuelo) marcador.transform.rotation = cam.transform.rotation;
        }
    }
}
