using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Player;

namespace SP.Campana
{
    // Todo lo que un nivel de campana trae en su escena para poder jugarse (camaras, HUD, mando, pausa, resultado, simulacion y balas), guardado en
    // un prefab para ponerlo en escenas que no nacieron del plano comun. Lo arma "SP/Campana/Hornear sistemas" desde el Nivel 1.
    public sealed class SistemasDeCampana : MonoBehaviour
    {
        public const string Ruta = "Campana/SistemasDeCampana";
        public GameObject prefabAliado, prefabEnemigo;

        public PlayerInputDriver Mando { get; private set; }
        public Camera Camara { get; private set; }

        // Van sueltos en la raiz de la escena, como en cualquier nivel. Null si el prefab no esta.
        public static SistemasDeCampana Poner(Scene escena)
        {
            var modelo = SP.Core.RecursosCache.Cargar<GameObject>(Ruta);
            if (modelo == null) { Debug.LogError("[Campana] falta Resources/" + Ruta); return null; }
            var raiz = Instantiate(modelo);
            raiz.name = "SistemasDeCampana";
            if (escena.IsValid() && raiz.scene != escena) SceneManager.MoveGameObjectToScene(raiz, escena);
            var s = raiz.GetComponent<SistemasDeCampana>();
            s.Mando = raiz.GetComponentInChildren<PlayerInputDriver>(true);
            var rig = raiz.GetComponentInChildren<SP.CameraSystem.CameraRig>(true);
            s.Camara = rig != null ? rig.GetComponent<Camera>() : null;
            s.PonerMinimapa();
            for (int i = raiz.transform.childCount - 1; i >= 0; i--) raiz.transform.GetChild(i).SetParent(null, true);
            return s;
        }

        // La textura del minimapa vive adentro de cada escena y un prefab no la puede guardar: sin esto el minimapa sale blanco.
        public const int LadoDelMinimapa = 384;
        public RenderTexture Minimapa { get; private set; }

        void PonerMinimapa()
        {
            var sigue = GetComponentInChildren<SP.UI.MinimapFollow>(true);
            var cam = sigue != null ? sigue.MinimapCamera : null;
            var marco = sigue != null ? sigue.MinimapRect : null;
            var imagen = marco != null ? marco.GetComponent<UnityEngine.UI.RawImage>() : null;
            if (cam == null || imagen == null) { Debug.LogError("[Campana] los sistemas no traen el minimapa entero"); return; }
            Minimapa = new RenderTexture(LadoDelMinimapa, LadoDelMinimapa, 16) { name = "RT_Minimap" };
            cam.targetTexture = Minimapa;
            imagen.texture = Minimapa;
        }

        void OnDestroy() { if (Minimapa != null) Minimapa.Release(); }

        public void Dar(List<Soldier> escuadra) => Mando.Squad = escuadra;
    }
}
