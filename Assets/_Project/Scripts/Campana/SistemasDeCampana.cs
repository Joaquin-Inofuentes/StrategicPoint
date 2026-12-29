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
            for (int i = raiz.transform.childCount - 1; i >= 0; i--) raiz.transform.GetChild(i).SetParent(null, true);
            return s;
        }

        public void Dar(List<Soldier> escuadra) => Mando.Squad = escuadra;
    }
}
