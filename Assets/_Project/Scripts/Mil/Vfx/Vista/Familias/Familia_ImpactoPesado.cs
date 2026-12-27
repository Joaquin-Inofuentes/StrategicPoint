using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Calibre grande: onda, corona de polvo y esquirlas. E: modo, polvo, esquirlas, lados. D: radio, vel, alto.
    [FamiliaMil("impacto_pesado", "Impactos")]
    public sealed class Familia_ImpactoPesado : FamiliaFx
    {
        public override string Uso => "Impacto de calibre grande contra suelo o muro";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.2f), v = p.F("vel", 4f), alto = p.F("alto", 1.5f);
            string modo = p.S("modo", "corona"), color = p.S("color", "polvo");
            var polvo = Paso(TipoDePaso.Corona, "Polvo", color, p.N("polvo", 40) * 2);
            polvo.Patron = "p_" + modo; polvo.Lados = p.N("lados", 5); polvo.Radio = r; polvo.Alto = alto; polvo.Velocidad = v;
            polvo.Tamano = r * 0.38f; polvo.Vida = 1.1f; polvo.Arrastre = 0.45f;
            if (modo == "geiser") { polvo.Duracion = 0.2f; polvo.Arrastre = 0.3f; }
            pasos.Add(polvo);
            var esq = Paso(TipoDePaso.Bola, "Esquirla", "piedra", p.N("esquirlas", 24) * 2);
            esq.Patron = "e_" + modo; esq.Lados = polvo.Lados; esq.Radio = r; esq.Alto = alto; esq.Velocidad = v * 1.4f; esq.Tamano = 0.18f; esq.Vida = 0.9f;
            pasos.Add(esq);
            var onda = Fig(modo == "cupula" ? "Cupula" : "Anillo", "blanco", r * (modo == "implosion" ? 1.3f : modo == "cupula" ? 1.15f : 1.7f), 0.65f);
            if (modo == "implosion") onda.Velocidad = -1f;
            pasos.Add(onda);
            switch (modo)
            {
                case "doble":
                {
                    var b = Fig("Anillo", "polvo", r * 2.4f, 0.4f); b.Retardo = 0.25f; pasos.Add(b);
                    var seg = Paso(TipoDePaso.Corona, "Polvo", "tierra", p.N("polvo", 40) / 2);
                    seg.Patron = "aro"; seg.Radio = r * 0.3f; seg.Velocidad = v * 1.3f; seg.Abanico = 1.2f; seg.Tamano = r * 0.2f; seg.Vida = 0.8f;
                    seg.Retardo = 0.25f; seg.Arrastre = 0.4f;
                    pasos.Add(seg);
                    break;
                }
                case "estrella": pasos.Add(Malla("pinchos", "tierra", r * 0.9f, 0.6f)); pasos.Add(Sello("grieta", "hollin", r * 2f, 1.2f)); break;
                case "geiser": { var m = Malla("columna", color, r * 0.6f, 0.8f); m.Alto = alto * 1.6f; pasos.Add(m); break; }
                case "cruz": { var s = Sello("cruz_suelo", "hollin", r * 2.6f, 1.2f); s.Giro = 0.125f; pasos.Add(s); break; }
                case "terrones":
                {
                    var c = Cinta("parabola", "tierra", r * 1.6f, 0.7f, p.N("lados", 5)); c.Alto = alto; c.Tamano = 0.12f; c.Duracion = 0.4f; pasos.Add(c);
                    break;
                }
                case "espiral": pasos.Add(Sello("espiral_suelo", "tierra", r * 2.2f, 1.1f)); break;
                default: pasos.Add(Sello("crater", "hollin", r * 1.2f, 1.2f)); break;
            }
            pasos.Add(Luz("fuegoclaro", r * 3f, 0.18f));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            bool polvo = p.Patron.StartsWith("p_");
            if (!polvo && !p.Patron.StartsWith("e_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad * azar.Entre(0.75f, 1.15f), r = p.Radio, a = u * Tau, sube = polvo ? 0.15f : 0.8f;
            int lados = Mathf.Max(2, p.Lados);
            var ru = azar.EnEsfera();
            pos = Plano(a) * (r * 0.2f);
            vel = (Plano(a) + new Vector3(0f, sube + ru.y * 0.15f, 0f)) * v;
            switch (p.Patron.Substring(2))
            {
                case "estrella":
                {
                    int brazo = i % lados;
                    float b = brazo * Tau / lados, k = (i / lados + 1f) / Mathf.Max(1, n / lados);
                    pos = Plano(b) * (r * 0.15f); vel = (Plano(b + ru.x * 0.06f) + new Vector3(0f, sube * k, 0f)) * (v * (0.35f + 1.1f * k)); break;
                }
                case "geiser":
                    if (polvo) { pos = ru * r * 0.12f; vel = new Vector3(ru.x * 0.2f + 0.55f * u, 0.4f + 1.4f * u, ru.z * 0.2f) * v; }
                    else vel = (Plano(i * Aureo) * 1.2f + new Vector3(0f, 0.15f, 0f)) * v;
                    break;
                case "cupula":
                {
                    float y = u, rr = Mathf.Sqrt(1f - y * y);
                    var d = new Vector3(Mathf.Cos(i * Aureo) * rr, y, Mathf.Sin(i * Aureo) * rr);
                    pos = d * r * 0.3f; vel = d * p.Velocidad * (polvo ? 0.9f : 1f); break;
                }
                case "oblicuo":
                {
                    float b = (u - 0.5f) * 2.2f;
                    pos = Plano(b) * (r * 0.2f); vel = (Plano(b) * (1f + Mathf.Cos(b)) * 0.8f + new Vector3(0f, sube * (1f + Mathf.Cos(b * 1.4f)), 0f)) * v; break;
                }
                case "cruz":
                {
                    float b = (i % 4) * Tau / 4f + 0.785398f, k = (i / 4 + 1f) / Mathf.Max(1, n / 4);
                    vel = (Plano(b + ru.x * 0.05f) + new Vector3(0f, polvo ? 0.04f : k, 0f)) * (v * (0.3f + 1.4f * k)); pos = Vector3.zero; break;
                }
                case "implosion":
                    if (polvo) { pos = Plano(a) * (r * 1.6f) + new Vector3(0f, 0.1f, 0f); vel = -Plano(a) * (v * 0.9f) + new Vector3(0f, v * (0.1f + 0.5f * azar.U()), 0f); }
                    else { pos = ru * 0.1f; vel = new Vector3(ru.x * 0.35f, 1f, ru.z * 0.35f) * v; }
                    break;
                case "terrones":
                {
                    float b = (i % lados) * Tau / lados;
                    pos = Plano(b) * (r * (polvo ? 1.3f : 0.2f)) + ru * 0.15f;
                    vel = polvo ? new Vector3(ru.x * 0.3f, 0.5f + azar.U(), ru.z * 0.3f) : (Plano(b) * 0.7f + new Vector3(0f, 1.1f, 0f)) * v; break;
                }
                case "espiral":
                    pos = Plano(a * 3f) * (r * (0.2f + 0.9f * u)) + new Vector3(0f, p.Alto * u * (polvo ? 0.8f : 0.3f), 0f);
                    vel = (Plano(a * 3f + 1.57f) + new Vector3(0f, sube, 0f)) * (v * 0.6f); break;
                case "doble": vel = (Plano(a) + new Vector3(0f, polvo ? 0.02f : 0.35f, 0f)) * v * 1.2f; break;
            }
        }
    }
}
