using UnityEngine;

namespace SP.Efectos
{
    public enum TipoDeVapor { Fuga, Tuberia, Antorcha, Cable, Lampara }

    // Sitio de CB-31 en la escena (lo pone el vestidor o un director). Se anota solo; CB-31 decide que dibujar.
    // Direccion del chorro = forward. En Lampara, la luz es la del mismo objeto.
    public sealed class PuntoDeVapor : MonoBehaviour
    {
        public TipoDeVapor tipo;
        public bool gas;   // la fuga deja gas inflamable

        void OnEnable() => CB31_Vapor.Registrar(this);
        void OnDisable() => CB31_Vapor.Olvidar(this);
    }
}
