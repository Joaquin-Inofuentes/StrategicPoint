using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ambiente;
using SP.Combat;
using SP.Core;
using SP.Tropa;

namespace SP.EditorTools
{
    // Los personajes de catastrofes se ven con los mismos modelos que el resto del juego.
    public static class ChecksDeModelosDeAmbiente
    {
        [Coherencia("AMB-MODELOS los saqueadores usan la malla y el material de soldado del juego y el arma real")]
        static List<string> AmbienteModelos()
        {
            var f = new List<string>();
            var raiz = new GameObject("prueba_amb_modelos");
            try
            {
                var h = Hostil.Crear(raiz.transform, 0, Vector3.zero);
                var piel = h.GetComponentInChildren<PielDeSoldado>(true);
                if (piel == null) { f.Add("el saqueador no viste el modelo de soldado"); return f; }
                var malla = RecursosCache.Cargar<Mesh>("Soldados/Mesh_" + CatalogoDeTropa.De(ClaseDeTropa.Fusilero).Malla);
                if (malla == null || piel.Malla.sharedMesh != malla) f.Add("la malla no es la de soldado del juego");
                var material = SoldierLook.MaterialDe(PaletaDeTropa.Enemigo);
                if (material == null || piel.Malla.sharedMaterial != material) f.Add("el material no es el del enemigo del juego");
                foreach (var r in h.GetComponentsInChildren<MeshRenderer>(true))
                    if (r.enabled && (r.name == "Pecho" || r.name == "Cara" || r.name == "Panuelo")) f.Add($"se sigue viendo la caja {r.name}");
                if (h.transform.Find("Modelo/Cadera/Torso/Fusil") != null) f.Add("sigue el fusil de caja");
                if (h.transform.Find("Modelo/Cadera/Torso/ArmaReal") == null) f.Add("el saqueador no lleva el modelo real del fusil");
                if (h.GetComponentsInChildren<Collider>(true).Length != 1) f.Add("lo visual agrego colisiones");
                if (WeaponModels.Get(WeaponKind.Rifle) == null) f.Add("falta el prefab del fusil");
            }
            finally { Object.DestroyImmediate(raiz); }
            return f;
        }
    }
}
