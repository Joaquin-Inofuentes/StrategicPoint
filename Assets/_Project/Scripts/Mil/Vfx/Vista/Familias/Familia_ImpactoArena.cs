using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Disparo en arena: penacho de granos en cono que sube y vuelve a caer, con anillos bajos pegados al suelo.
    // E: forma (dibujo del penacho), granos, anillos, ritmo (pulsos), brazos, nube, ondas (toros bajos).
    [FamiliaMil("impacto_arena", "Impactos")]
    public sealed class Familia_ImpactoArena : FamiliaFx
    {
        public override string Uso => "Impacto de bala o metralla contra arena suelta";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.4f), v = p.F("vel", 4.5f);
            string color = p.S("color", "arena");
            var granos = Paso(TipoDePaso.Chorro, p.S("capa", "Polvo"), color, p.N("granos", 40));
            granos.Patron = "#" + p.S("forma", "cono"); granos.Lados = p.N("brazos", 3); granos.Radio = r; granos.Velocidad = v;
            granos.Abanico = p.F("abanico", 0.05f); granos.Tamano = p.F("grano", 0.09f); granos.Vida = p.F("vida", 1f);
            granos.Gravedad = p.F("peso", 0.9f);      // la arena cae enseguida
            granos.Pulsos = p.N("pulsos", 1); granos.Duracion = p.F("duracion", 0f);
            pasos.Add(granos);

            for (int i = 0; i < p.N("anillos", 2); i++)
            {
                var a = Fig("Anillo", color, r * (1.5f + i * p.F("paso", 0.9f)), 0.45f);
                a.Retardo = i * p.F("desfase", 0.08f); a.Alto = 0.03f;
                pasos.Add(a);
            }
            if (p.N("ondas") > 0)
            {
                var m = Malla("toro", color, r * 2.6f, 0.7f, p.N("ondas"));
                m.Alto = r * p.F("gruesa", 1f); m.Tamano = r * 0.7f; m.Patron = p.S("disposicion", "linea");
                pasos.Add(m);
            }
            if (p.N("nube") > 0)
            {
                var n = Paso(TipoDePaso.Corona, "Niebla", color, p.N("nube"));
                n.Radio = r * 0.5f; n.Velocidad = r * 3f; n.Abanico = 0.02f; n.Tamano = r * 0.6f; n.Vida = 0.9f; n.Arrastre = 0.6f; n.Retardo = p.F("tarde", 0.25f);
                pasos.Add(n);
            }
            pasos.Add(Sonido("impacto_arena"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("#")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad * azar.Entre(0.85f, 1.1f), a = i * Aureo;
            int s = Mathf.Max(2, p.Lados);
            pos = Vector3.zero;
            Vector3 d;
            switch (p.Patron)
            {
                case "#cono": d = Plano(a) * (0.45f * Mathf.Sqrt(u)) + new Vector3(0f, 1f - 0.3f * u, 0f); break;
                case "#hueco": d = Plano(u * Tau) * 0.6f + new Vector3(0f, 0.85f, 0f); break;
                case "#sesgado": d = Plano(a) * (0.25f * Mathf.Sqrt(u)) + new Vector3(0.65f, 0.8f, 0f); break;
                case "#cresta": { float x = u * 2f - 1f; d = new Vector3(x * 0.8f, 1f - 0.5f * x * x, 0f); break; }
                case "#petalos": d = Plano((i % s) * Tau / s) * (0.55f + 0.2f * ((i / s) % 3)) + new Vector3(0f, 0.75f, 0f); break;
                case "#aguja": d = new Vector3(azar.Entre(-0.04f, 0.04f), 0.35f + u, azar.Entre(-0.04f, 0.04f)); break;
                case "#doble": d = i % 3 == 0 ? Plano(a) * 0.12f + new Vector3(0f, 1.25f, 0f) : Plano(a) * 0.85f + new Vector3(0f, 0.4f, 0f); break;
                case "#media": d = Plano((u - 0.5f) * Mathf.PI + Mathf.PI * 0.5f) * 0.7f + new Vector3(0f, 0.45f + 0.5f * ((i % 4) / 3f), 0f); break;
                case "#remolino": { var f = Plano(u * Tau * s); pos = f * p.Radio * u; d = new Vector3(-f.z * 0.45f, 0.4f + u * 0.8f, f.x * 0.45f); break; }
                case "#hilera": { int k = i % s; float x = k / (float)(s - 1) * 2f - 1f; pos = new Vector3(x * p.Radio * 2.5f, 0f, 0f); d = Plano(a) * 0.15f + new Vector3(0f, 0.55f + 0.45f * ((k & 1) == 0 ? 1f : 0.2f), 0f); break; }
                default: d = Plano(a) * 0.3f + new Vector3(0f, 1f, 0f); break;
            }
            vel = (d + azar.EnEsfera() * p.Abanico) * v;
        }
    }
}
