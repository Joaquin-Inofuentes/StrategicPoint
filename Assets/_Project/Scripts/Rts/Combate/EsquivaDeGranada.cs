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

        // Una granada a su radio real (ya caida y sin nada solido en medio: la onda no dobla esquinas) a la que todavia no reacciono.
        public bool Nueva(Transform cuerpo, out Vector3 donde)
        {
            var yo = cuerpo.position;
            donde = default;
            for (int i = 0; i < Granada.Activas.Count; i++)
            {
                var g = Granada.Activas[i];
                if (g == null || g == ultima || g == anterior) continue;
                var p = g.transform.position;
                float x = p.x - yo.x, z = p.z - yo.z;
                if (p.y > 1.2f || x * x + z * z > Granada.RadioDeExplosion * Granada.RadioDeExplosion) continue;
                if (!SP.Core.NavService.HayLineaDeTiro(p + Vector3.up * 0.15f, yo, g.transform, cuerpo)) continue;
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
