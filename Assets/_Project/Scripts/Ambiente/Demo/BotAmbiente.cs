using UnityEngine;
using SP.Combat;

namespace SP.Ambiente
{
    // Juega un nivel solo con lo que puede hacer una persona: moverse, apuntar, disparar y mantener E.
    public sealed class BotAmbiente
    {
        readonly NivelAmbiente nivel;
        float rumbo, elevacion, quieto, desvio;
        int lado = 1;
        Vector3 previa;
        public Health Objetivo { get; private set; }

        public BotAmbiente(NivelAmbiente nivel) { this.nivel = nivel; }

        public MandoAmbiente Mandar(float dt)
        {
            var j = nivel.Jugador;
            var m = new MandoAmbiente();
            var destino = nivel.Destino(out bool esperar, out bool usar);
            var d = destino - j.transform.position; d.y = 0f;
            var dir = !esperar && !usar && d.magnitude > 0.5f ? d.normalized : Vector3.zero;
            // Trabado contra algo: rodear.
            var paso = j.transform.position - previa; paso.y = 0f; previa = j.transform.position;
            if (dir != Vector3.zero && paso.magnitude < 2f * dt) quieto += dt; else quieto = 0f;
            if (quieto > 0.5f) { quieto = 0f; desvio = 0.9f; lado = -lado; }
            if (desvio > 0f && dir != Vector3.zero) { desvio -= dt; dir = (Vector3.Cross(Vector3.up, dir) * lado + dir * 0.2f).normalized; }

            Objetivo = null;
            var punto = Vector3.zero;
            float md = 34f * 34f;
            foreach (var h in nivel.Hostiles)
            {
                if (!h.Salud.IsAlive) continue;
                var c = h.transform.position + Vector3.up * 1.1f;
                float dist = (c - j.Ojos).sqrMagnitude;
                if (dist < md && Afectables.Despejado(j.Ojos, c, j.transform)) { md = dist; Objetivo = h.Salud; punto = c; }
            }
            if (Objetivo == null && nivel is NivelVias v && !v.Heli.Blindado && !v.Heli.Derribado)
            {
                var c = v.Heli.transform.position;
                if (Afectables.Despejado(j.Ojos, c, j.transform)) { Objetivo = v.Heli.Salud; punto = c; }
            }
            var mira = Objetivo != null ? punto - j.Ojos : dir != Vector3.zero ? dir : j.Mirada;
            float meta = Mathf.Atan2(mira.x, mira.z) * Mathf.Rad2Deg;
            rumbo = Mathf.MoveTowardsAngle(rumbo, meta, 300f * dt);
            float alza = Mathf.Atan2(mira.y, new Vector2(mira.x, mira.z).magnitude) * Mathf.Rad2Deg;
            elevacion = Mathf.MoveTowards(elevacion, Objetivo != null ? alza : 0f, 160f * dt);
            m.rumbo = rumbo; m.elevacion = elevacion;
            m.disparar = Objetivo != null && Mathf.Abs(Mathf.DeltaAngle(rumbo, meta)) < 3f && Mathf.Abs(elevacion - alza) < 3f;
            var local = Quaternion.Euler(0f, -rumbo, 0f) * dir;
            m.mover = new Vector2(local.x, local.z);
            m.usar = usar;
            m.correr = true;
            return m;
        }
    }
}
