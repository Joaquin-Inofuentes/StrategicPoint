using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Derrape: la polvareda sigue la trazada y deja marcas. E: trazo, ruedas, polvo, marcas, piedras, humo, chispas.
    [FamiliaMil("derrape", "Vehiculos y maquinaria")]
    public sealed class Familia_Derrape : FamiliaFx
    {
        public override string Uso => "Derrape o frenada: arcos de polvo y marcas de neumaticos (avance +Z)";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.5f), dur = p.F("dur", 0.7f), sep = p.F("sep", 0.6f);
            int ruedas = p.N("ruedas", 2);
            string trazo = p.S("trazo", "arco");

            var polvo = Traza(p.S("capa", "Polvo"), p.S("color", "polvo"), p.N("polvo", 80), trazo, ruedas, r, sep);
            polvo.Velocidad = p.F("vel", 2f); polvo.Abanico = p.F("abanico", 0.3f); polvo.Tamano = p.F("grano", 0.3f); polvo.Vida = p.F("vida", 1f);
            polvo.Duracion = dur; polvo.Arrastre = 0.35f; polvo.Alto = p.F("alza", 0.4f);
            pasos.Add(polvo);
            if (p.N("marcas", 1) > 0)
            {
                var c = Cinta(trazo, "hollin", r, dur + 1.2f, ruedas);
                c.Patron = "traza"; c.Lados = ruedas; c.Alto = sep; c.Tamano = p.F("grosor", 0.2f); c.Duracion = dur;
                pasos.Add(c);
            }
            if (p.N("piedras") > 0)
            {
                var g = Traza("Esquirla", "tierra", p.N("piedras"), trazo, ruedas, r, sep);
                g.Velocidad = 4f; g.Abanico = 0.3f; g.Tamano = 0.09f; g.Vida = 0.6f; g.Duracion = dur; g.Alto = 1f;
                pasos.Add(g);
            }
            if (p.N("chispas") > 0)
            {
                var g = Traza("Chispa", "chispa", p.N("chispas"), trazo, ruedas, r, sep);
                g.Velocidad = 6f; g.Abanico = 0.15f; g.Tamano = 0.05f; g.Vida = 0.35f; g.Duracion = dur; g.Alto = 0.2f;
                pasos.Add(g);
            }
            if (p.N("frenazo") > 0)
            {
                var b = Paso(TipoDePaso.Bola, "Humo", "humoclaro", p.N("frenazo"));
                b.Patron = "final"; b.Forma = trazo; b.Radio = r; b.Velocidad = 1.5f; b.Tamano = 0.4f; b.Vida = 0.9f; b.Retardo = dur; b.Arrastre = 0.5f;
                pasos.Add(b);
            }
            pasos.Add(Sonido("derrape"));
        }

        static PasoFx Traza(string capa, string color, int n, string trazo, int ruedas, float r, float sep)
        {
            var s = Paso(TipoDePaso.Chorro, capa, color, n);
            s.Patron = "traza"; s.Forma = trazo; s.Lados = ruedas; s.Radio = r; s.Giro = sep;
            return s;
        }

        // Trazada de la rueda w en t (0..1): empieza cerca del origen.
        static Vector3 Trazo(string forma, float t, float r, float sep, int w, int ruedas)
        {
            float lado = ruedas <= 1 ? 0f : (w % 2 == 0 ? -0.5f : 0.5f) * sep;
            float atras = (w / 2) * sep * 1.3f;
            Vector3 q = Vector3.zero;
            switch (forma)
            {
                case "arco": { float a = t * Mathf.PI * 0.5f; q = new Vector3((1f - Mathf.Cos(a)) * (r + lado) - lado, 0f, Mathf.Sin(a) * (r + lado)); q.x += lado * 2f; break; }
                case "herradura": { float a = t * Mathf.PI; q = new Vector3(r - Mathf.Cos(a) * (r + lado), 0f, Mathf.Sin(a) * (r + lado)); break; }
                case "trompo": { float a = t * Tau; q = Plano(a) * (r * 0.7f + lado); break; }
                case "ese": q = new Vector3(Mathf.Sin(t * Tau) * r * 0.55f + lado, 0f, (t * 2f - 1f) * r); break;
                case "recta": q = new Vector3(lado, 0f, (t * 2f - 1f) * r); break;
                case "coleo": q = new Vector3(Mathf.Sin(t * Tau * 2.5f) * r * 0.3f * t + lado, 0f, t * r * 2f - r); break;
                case "espiral": { float a = t * Tau * 1.6f; q = Plano(a) * (r * (1f - 0.75f * t) + lado * 0.6f); break; }
                case "ocho": { float a = t * Tau; q = new Vector3(Mathf.Sin(a) * r + lado, 0f, Mathf.Sin(a * 2f) * r * 0.5f); break; }
                case "gancho": q = t < 0.6f ? new Vector3(lado, 0f, (t / 0.6f - 1f) * r) : new Vector3(lado + (1f - Mathf.Cos((t - 0.6f) * 5f)) * r * 0.6f, 0f, Mathf.Sin((t - 0.6f) * 5f) * r * 0.6f); break;
                case "cruzado": q = new Vector3((w % 2 == 0 ? -1f : 1f) * (0.5f - t) * r * 1.4f, 0f, (t * 2f - 1f) * r); break;
            }
            q.z -= atras;
            q.y = 0.04f;
            return q;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t) =>
            p.Patron == "traza" ? Trazo(p.Forma, t, p.Radio, p.Alto, copia, p.Lados) : base.Camino(p, copia, t);

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == "final")
            {
                pos = Trazo(p.Forma, 1f, p.Radio, 0f, 0, 1) + new Vector3(0f, 0.2f, 0f);
                var d = Plano(i * Aureo);
                vel = (d + new Vector3(0f, 0.4f, 0f)) * (p.Velocidad * azar.Entre(0.5f, 1.2f));
                return;
            }
            if (p.Patron != "traza") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int ruedas = Mathf.Max(1, p.Lados), w = i % ruedas;
            float t = (i + 0.5f) / n;
            pos = Trazo(p.Forma, t, p.Radio, p.Giro, w, ruedas);
            var tang = Trazo(p.Forma, Mathf.Min(1f, t + 0.02f), p.Radio, p.Giro, w, ruedas) - Trazo(p.Forma, Mathf.Max(0f, t - 0.02f), p.Radio, p.Giro, w, ruedas);
            tang = tang.sqrMagnitude > 1e-8f ? tang.normalized : new Vector3(0f, 0f, 1f);
            var fuera = new Vector3(tang.z, 0f, -tang.x);    // hacia el exterior de la curva
            vel = (fuera * -1f + tang * 0.4f + new Vector3(0f, p.Alto, 0f) + azar.EnEsfera() * p.Abanico) * (p.Velocidad * azar.Entre(0.6f, 1.15f));
        }
    }
}
