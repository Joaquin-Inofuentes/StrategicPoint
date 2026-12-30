using UnityEngine;
using SP.Efectos;

namespace SP.Ambiente
{
    // Una sola respuesta a "oye ese ruido desde donde esta?" para soldados, infectados, civiles y animales: el radio de cada uno, menos lo que
    // tapan la lluvia y el trueno (InfluenciaDeCampo) y el temporal que tenga encima quien escucha (Peligro).
    public static class Oido
    {
        public static float Factor(Vector3 oyente) => InfluenciaDeCampo.OidoEfectivo * (InfluenciaDeCampo.Activa ? Peligro.FactorDeOido(oyente) : 1f);

        public static bool Llega(Vector3 oyente, Vector3 origen, float radio)
        {
            float r = radio * Factor(oyente);
            return (oyente - origen).sqrMagnitude <= r * r;
        }
    }
}
