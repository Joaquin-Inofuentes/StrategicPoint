using UnityEngine;
using SP.Combat;

namespace SP.Rts
{
    // A que granadas ya reacciono un soldado y adonde corre: una carrera corta por granada.
    public sealed class EsquivaDeGranada
    {
        const float SegundosDeCarrera = 2.2f, Llegada = 0.5f;
        Granada ultima, anterior;
        Vector3 meta;
        float resta;

        // Una granada a su radio real a la que todavia no reacciono.
        public bool Nueva(Vector3 yo, out Vector3 donde)
        {
            donde = default;
            for (int i = 0; i < Granada.Activas.Count; i++)
            {
                var g = Granada.Activas[i];
                if (g == null || g == ultima || g == anterior) continue;
                var p = g.transform.position;
                float x = p.x - yo.x, z = p.z - yo.z;
                if (x * x + z * z > Granada.RadioDeExplosion * Granada.RadioDeExplosion) continue;
                anterior = ultima; ultima = g; donde = p;
                return true;
            }
            return false;
        }

        public void Ir(Vector3 p) { meta = p; resta = SegundosDeCarrera; }

        public bool Yendo(Vector3 yo, float dt, out Vector3 adonde)
        {
            adonde = meta;
            if (resta <= 0f) return false;
            resta -= dt;
            float x = meta.x - yo.x, z = meta.z - yo.z;
            if (x * x + z * z <= Llegada * Llegada) resta = 0f;
            return resta > 0f;
        }
    }
}
