using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Disparo contra hormigon: cascotes en abanico, polvo aplastado contra la pared (plano XZ) y marca de grieta.
    // E: forma (como sale el abanico), cascotes, capa (del cascote), polvo (dibujo de la mancha), grietas, borde.
    [FamiliaMil("impacto_concreto", "Impactos")]
    public sealed class Familia_ImpactoConcreto : FamiliaFx
    {
        public override string Uso => "Impacto de bala o metralla contra hormigon o ladrillo";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.5f), v = p.F("vel", 4f);
            var cascotes = Paso(TipoDePaso.Chorro, p.S("capa", "Cuadro"), p.S("color", "piedra"), p.N("cascotes", 24) * 2);
            cascotes.Patron = "#" + p.S("forma", "completo"); cascotes.Lados = p.N("brazos", 3); cascotes.Radio = r * 0.15f;
            cascotes.Velocidad = v; cascotes.Abanico = p.F("abanico", 0.15f); cascotes.Tamano = p.F("grano", 0.07f) * 2.8f; cascotes.Vida = p.F("vida", 0.7f);
            pasos.Add(cascotes);

            var polvo = Paso(TipoDePaso.Chorro, "Niebla", "polvo", p.N("nube", 18) * 2);
            polvo.Patron = "#pared_" + p.S("polvo", "mancha"); polvo.Lados = p.N("brazos", 3); polvo.Radio = r * p.F("mancha", 0.9f);
            polvo.Velocidad = p.F("expande", 0.5f); polvo.Abanico = 0.05f; polvo.Tamano = r * 0.5f; polvo.Vida = 1.1f; polvo.Arrastre = 0.5f;
            polvo.Gravedad = -0.05f; polvo.Retardo = 0.03f;
            pasos.Add(polvo);

            int grietas = p.N("grietas", 1);
            if (grietas > 0)
            {
                var g = Sello(p.S("marca", "grieta"), "hollin", r * p.F("tamgrieta", 1.2f), 0.9f, grietas);
                if (grietas > 1) { g.Patron = p.S("disposicion", "linea"); g.Radio = r * 0.9f; }
                pasos.Add(g);
            }
            if (p.B("borde")) pasos.Add(Fig("Anillo", "polvo", r * 1.5f, 0.3f));
            pasos.Add(Sonido("impacto_piedra"));
        }

        static Vector3 Dir(float azim, float elev) => new Vector3(Mathf.Cos(elev) * Mathf.Cos(azim), Mathf.Sin(elev), Mathf.Cos(elev) * Mathf.Sin(azim));

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("#")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad * azar.Entre(0.7f, 1.15f), a = i * Aureo;
            int s = Mathf.Max(2, p.Lados);
            var ruido = azar.EnEsfera() * p.Abanico;
            pos = azar.EnEsfera() * p.Radio;
            pos.y = Mathf.Abs(pos.y) * 0.2f;
            switch (p.Patron)
            {
                case "#completo": vel = Dir(a, azar.Entre(0.5f, 1.1f)) * v; break;
                case "#rasante": vel = Dir(azar.Entre(-0.5f, 0.5f), azar.Entre(0.08f, 0.45f)) * v * 1.2f; break;
                case "#doble": vel = Dir((i & 1) * Mathf.PI + azar.Entre(-0.25f, 0.25f), azar.Entre(0.2f, 0.9f)) * v; break;
                case "#brazos": vel = Dir((i % s) * Tau / s + 0.3f, 0.35f + 0.5f * (i / s) / Mathf.Max(1f, n / (float)s)) * v * (0.6f + 0.7f * u); break;
                case "#cortina": { float e = u * Mathf.PI; vel = new Vector3(Mathf.Cos(e), Mathf.Sin(e), azar.Entre(-0.06f, 0.06f)) * v; break; }
                case "#tapon": vel = new Vector3(azar.Entre(-0.12f, 0.12f), 1f, azar.Entre(-0.12f, 0.12f)) * v * (0.4f + u); break;
                case "#corona": vel = Dir(u * Tau, 0.12f) * p.Velocidad; break;
                case "#desconche": pos = new Vector3(azar.Entre(-4f, 4f) * p.Radio, 0.05f, azar.Entre(-1.5f, 1.5f) * p.Radio);
                    vel = new Vector3(pos.x, 0.5f, -v * azar.Entre(0.2f, 1f)); break;
                case "#embudo": vel = Dir(a, 1.0f) * v * azar.Entre(0.9f, 1.05f); break;
                case "#lateral": { float e = azar.Entre(0.55f, 0.95f); vel = Dir(Mathf.PI * 0.5f + azar.Entre(-0.2f, 0.2f), e) * v * (0.5f + u); break; }
                case "#pared_mancha": { var q = Plano(a) * Mathf.Sqrt(u); pos = q * p.Radio; vel = q * p.Velocidad; break; }
                case "#pared_aro": { var q = Plano(u * Tau); pos = q * p.Radio; vel = q * p.Velocidad; break; }
                case "#pared_estela": { var q = new Vector3(u, 0f, azar.Entre(-0.15f, 0.15f) * u); pos = q * p.Radio * 2f; vel = new Vector3(p.Velocidad * u * 2f, 0f, 0f); break; }
                case "#pared_banda": { float x = u * 2f - 1f; pos = new Vector3(x * p.Radio * 1.6f, 0f, azar.Entre(-0.1f, 0.1f) * p.Radio); vel = new Vector3(0f, 0f, azar.Entre(-0.3f, 0.3f) * p.Velocidad); break; }
                case "#pared_radios": { var q = Plano((i % s) * Tau / s + 0.3f); float t = (i / s + 1f) / Mathf.Max(1f, n / s); pos = q * p.Radio * t * 1.4f; vel = q * p.Velocidad * t; break; }
                default: vel = Dir(a, 0.8f) * v; break;
            }
            if (!p.Patron.StartsWith("#pared_")) vel += ruido * v * 0.4f;
        }
    }
}
