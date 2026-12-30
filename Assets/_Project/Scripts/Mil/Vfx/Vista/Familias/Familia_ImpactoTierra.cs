using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Proyectil que se clava en tierra: surtidor vertical de terrones y embudo de polvo que se abre.
    // E: forma (disposicion del surtidor), terrones, embudos, polvo (helice del embudo), brazos, huella, pulsos.
    [FamiliaMil("impacto_tierra", "Impactos")]
    public sealed class Familia_ImpactoTierra : FamiliaFx
    {
        public override string Uso => "Impacto de bala o metralla contra suelo de tierra";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.5f), alto = p.F("alto", 1.6f), v = p.F("vel", 5f);
            var terrones = Paso(TipoDePaso.Chorro, "Barro", "tierra", p.N("terrones", 30));
            terrones.Patron = "#" + p.S("forma", "unico"); terrones.Lados = p.N("brazos", 3); terrones.Radio = r; terrones.Velocidad = v;
            terrones.Abanico = p.F("abanico", 0.1f); terrones.Tamano = p.F("grano", 0.11f); terrones.Vida = p.F("vida", 0.9f);
            terrones.Pulsos = p.N("pulsos", 1); terrones.Duracion = p.F("duracion", 0f);
            pasos.Add(terrones);

            int helice = p.N("polvo", 24);
            if (helice > 0)
            {
                var polvo = Paso(TipoDePaso.Chorro, "Polvo", p.S("color", "polvo"), helice);
                polvo.Patron = "#cono_" + p.S("cono", "lleno"); polvo.Lados = p.N("brazos", 3); polvo.Radio = r * p.F("boca", 1f); polvo.Alto = alto * p.F("altopolvo", 0.6f);
                polvo.Velocidad = p.F("abre", 0.6f); polvo.Tamano = r * 0.35f; polvo.Vida = 1.1f; polvo.Arrastre = 0.4f; polvo.Retardo = 0.05f; polvo.Gravedad = -0.05f;
                pasos.Add(polvo);
            }
            int embudos = p.N("embudos", 1);
            if (embudos > 0)
            {
                var m = Malla("embudo", "tierra", r * 1.6f, 0.55f, embudos);
                m.Alto = alto * p.F("altoembudo", 0.45f); m.Tamano = r * 0.45f; m.Patron = p.S("disposicion", "aro");
                pasos.Add(m);
            }
            if (p.B("huella")) pasos.Add(Sello("crater", "barro", r * 1.6f, 1.3f));
            if (p.B("aro")) pasos.Add(Fig("Anillo", "polvo", r * 2.2f, 0.4f));
            pasos.Add(Sonido("impacto_tierra"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("#")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad, a = i * Aureo, q = azar.Entre(0.45f, 1.1f);
            int s = Mathf.Max(2, p.Lados);
            pos = Vector3.zero;
            var ruido = azar.EnEsfera() * p.Abanico;
            switch (p.Patron)
            {
                case "#unico": vel = new Vector3(0f, q, 0f); break;
                case "#triple": { int k = i % 3; vel = new Vector3((k - 1) * 0.42f, (k == 1 ? 1.1f : 0.75f) * q, 0f); break; }
                case "#inclinado": vel = new Vector3(0.65f * q, 0.85f * q, 0f); break;
                case "#gemelo": { float x = (i & 1) * 2 - 1; pos = new Vector3(x * p.Radio * 1.6f, 0f, 0f); vel = new Vector3(x * 0.08f, q, 0f); break; }
                case "#anillo": { var d = Plano((i % s) * Tau / s); pos = d * p.Radio * 1.5f; vel = (d * 0.3f + new Vector3(0f, 1f, 0f)) * q * 0.75f; break; }
                case "#zanja": { int k = i % s; float x = k / (float)(s - 1) * 2f - 1f; pos = new Vector3(x * p.Radio * 3f, 0f, 0f); vel = new Vector3(0.15f, q * (0.35f + 0.75f * k / (s - 1f)), 0f); break; }
                case "#copa": vel = new Vector3(Mathf.Cos(a) * 0.5f, 0.85f * azar.Entre(0.85f, 1.05f), Mathf.Sin(a) * 0.5f); break;
                case "#penacho": { bool cima = i % 3 == 0; vel = cima ? new Vector3(Mathf.Cos(a) * 0.3f, 1.25f, Mathf.Sin(a) * 0.3f) : new Vector3(0f, 0.8f * u, 0f); break; }
                case "#estrella": { var d = Plano((i % s) * Tau / s); float t = (i / s + 1f) / Mathf.Max(1f, n / s); vel = d * (0.75f * t) + new Vector3(0f, 1f - 0.7f * t, 0f); break; }
                case "#bajo": vel = new Vector3(Mathf.Cos(a) * q * 0.8f, 0.28f, Mathf.Sin(a) * q * 0.8f); break;
                case "#cono_lleno": { var d = Plano(a) * u; pos = d * p.Radio; pos.y = p.Alto * u; vel = d * v; return; }
                case "#cono_borde": { float y = (i % 3 + 1) / 3f; var d = Plano(u * Tau * 3f); pos = d * p.Radio * y * 1.3f; pos.y = p.Alto * y; vel = d * v + new Vector3(0f, 0.2f, 0f); return; }
                case "#cono_helice": { var d = Plano(u * Tau * 2f); pos = d * p.Radio * (0.2f + u); pos.y = p.Alto * u; vel = new Vector3(-d.z, 0.2f, d.x) * v; return; }
                case "#cono_brazos": { var d = Plano((i % s) * Tau / s + 0.4f); float t = (i / s + 1f) / Mathf.Max(1f, n / s); pos = d * p.Radio * t * 1.8f; pos.y = p.Alto * t * t; vel = d * v; return; }
                case "#cono_cola": { float x = u * p.Radio * 3f; pos = new Vector3(-x, p.Alto * 0.4f * u, azar.Entre(-0.3f, 0.3f) * p.Radio); vel = new Vector3(-v, 0.1f, 0f); return; }
                default: vel = Plano(a) * 0.3f + new Vector3(0f, q, 0f); break;
            }
            vel = (vel + ruido) * v;
        }
    }
}
