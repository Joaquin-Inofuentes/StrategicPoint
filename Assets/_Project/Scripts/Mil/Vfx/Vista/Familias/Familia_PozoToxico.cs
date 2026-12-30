using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Charco venenoso que hierve: burbujas, vapores y accidentes segun la forma del pozo.
    // E: forma, hervor, vapor, sellos, extra, eructos.
    [FamiliaMil("pozo_toxico", "Habilidades de area")]
    public sealed class Familia_PozoToxico : FamiliaFx
    {
        public override string Uso => "Habilidad de area persistente: charco toxico que dania";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), dur = p.F("dura", 2f);
            string forma = p.S("forma", "redondo"), color = p.S("color", "toxico");

            int charcos = p.N("charcos", 1);
            var s = Sello("charco", color, charcos > 1 ? r * p.F("tam", 0.8f) : r * 2f, dur + 0.8f, charcos);
            s.Patron = p.S("reparto", "aro"); s.Radio = r * 0.75f; s.Lados = p.N("lados", 3);
            pasos.Add(s);

            var b = Paso(TipoDePaso.Chorro, "Burbuja", "acido", p.N("burbujas", 70));
            b.Forma = forma; b.Patron = "burbuja"; b.Radio = r; b.Velocidad = 0.5f; b.Tamano = p.F("grano", 0.18f); b.Vida = 0.7f; b.Duracion = dur;
            pasos.Add(b);

            var v = Paso(TipoDePaso.Chorro, "Niebla", color, p.N("vapor", 40));
            v.Forma = forma; v.Patron = "vapor"; v.Radio = r; v.Velocidad = p.F("subevapor", 0.6f); v.Tamano = r * 0.35f; v.Vida = 1.2f; v.Duracion = dur;
            pasos.Add(v);

            string extra = p.S("extra", "no");
            if (extra == "geiser")
            {
                var g = Paso(TipoDePaso.Chorro, "Gota", "acido", 90);
                g.Forma = forma; g.Patron = "geiser"; g.Radio = r; g.Velocidad = 5f; g.Tamano = 0.14f; g.Vida = 1f; g.Duracion = dur; g.Pulsos = p.N("eructos", 3);
                pasos.Add(g);
            }
            else if (extra == "domo")
            {
                for (int i = 0; i < p.N("eructos", 3); i++)
                {
                    var m = Malla("domo", "acido", r * 0.55f, 0.55f); m.Alto = r * 0.25f; m.Retardo = i * dur / p.N("eructos", 3); pasos.Add(m);
                }
            }
            else if (extra == "onda")
            {
                for (int i = 0; i < p.N("eructos", 3); i++)
                {
                    var a = Fig("Anillo", "acido", r * 1.3f, 0.6f); a.Retardo = i * dur / p.N("eructos", 3); pasos.Add(a);
                }
            }
            else if (extra == "pinchos")
            {
                var m = Malla("cristal", "infeccion", r * 0.75f, dur, 7); m.Tamano = 0.22f; m.Alto = r * 0.9f; m.Abanico = 0.5f; pasos.Add(m);
            }
            else if (extra == "hilos")
            {
                var c = Cinta("lazo", "acido", r * 1.2f, dur, p.N("eructos", 5)); c.Alto = 0.08f; c.Tamano = 0.14f; pasos.Add(c);
            }
            pasos.Add(Luz(color, r * 2.2f, dur));
        }

        // Puntos del pozo (radio 1); q es un numero 0..1 estable para el que nace.
        static Vector3 Sitio(string forma, int i, float u, ref AzarFx azar)
        {
            float a = azar.U() * Tau, q = azar.U();
            var disco = Plano(a) * Mathf.Sqrt(q);
            switch (forma)
            {
                case "foso": return Plano(a) * (0.85f + 0.15f * q);
                case "tres": return Plano((i % 3) * Tau / 3f) * 0.8f + disco * 0.25f;
                case "brazos": return Plano((i % 5) * Tau / 5f) * q * 1.3f + disco * 0.06f;
                case "canal": return new Vector3(q * 3f - 1.5f, 0f, Mathf.Sin(q * Tau) * 0.45f + azar.Entre(-0.1f, 0.1f));
                case "hervidero": return disco * 0.35f;
                case "avanza": return Plano(a) * (0.1f + 1.1f * u);
                case "sumidero": return Plano(u * Tau * 4f + (i % 2) * Mathf.PI) * (1.1f - u);
                case "cuadro": return (i % 2) == 0 ? new Vector3(q * 2f - 1f, 0f, (i % 4) < 2 ? 1f : -1f) : new Vector3((i % 4) < 2 ? 1f : -1f, 0f, q * 2f - 1f);
                case "media": return Plano(q * Mathf.PI) * (0.55f + 0.45f * azar.U());
                default: return disco;
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n);
            if (p.Patron == "geiser")
            {
                int boca = (int)(u * p.Pulsos);
                var c = p.Forma == "hervidero" ? Vector3.zero : Plano(boca * Aureo) * (p.Radio * 0.7f);
                pos = c; vel = (new Vector3(0f, 1f, 0f) + azar.EnEsfera() * 0.25f) * p.Velocidad * azar.Entre(0.6f, 1.1f);
                return;
            }
            var q = Sitio(p.Forma, i, u, ref azar);
            pos = q * p.Radio + new Vector3(0f, 0.05f, 0f);
            vel = new Vector3(azar.Entre(-0.1f, 0.1f), p.Velocidad * azar.Entre(0.5f, 1.4f), azar.Entre(-0.1f, 0.1f));
            if (p.Forma == "sumidero") vel = -q.normalized * 0.8f + new Vector3(-q.z, 0.15f, q.x);
        }
    }
}
