using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Enemigos;
using SP.Tropa;

namespace SP.Ambiente
{
    // Solo lo que se ve: el modo de catastrofes pide los mismos modelos que el resto del juego. Nada de esto lleva colision ni reglas.
    public static class AspectoDeAmbiente
    {
        // El enemigo de siempre (malla de fusilero, trimsheet rojo e insignias del bando) sobre el cuerpo animado por codigo.
        // Falso si falta el modelo: quedan las cajas.
        public static bool VestirSaqueador(CuerpoBipedo cuerpo)
        {
            var piel = PielDeSoldado.Vestir(NodosDePose.De(cuerpo), ClaseDeTropa.Fusilero, SoldierLook.MaterialDe(PaletaDeTropa.Enemigo), "Pecho", "Cara", "Panuelo");
            if (piel == null) return false;
            SoldierLook.PonerInsignias(piel.gameObject);
            return true;
        }

        // El modelo real del arma colgado de un nodo. Null si falta.
        public static GameObject Arma(Transform padre, WeaponKind tipo, Vector3 donde)
        {
            var molde = WeaponModels.Get(tipo);
            if (molde == null) return null;
            var arma = Object.Instantiate(molde, padre, false);
            arma.name = "ArmaReal";
            arma.transform.localPosition = donde;
            arma.transform.localRotation = Quaternion.identity;
            return arma;
        }
    }
}
