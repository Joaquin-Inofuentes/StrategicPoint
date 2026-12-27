using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Onda de frio: pinchos dispuestos en corona (u otra figura), copos y escarcha.
    // E: patron, puntas, oleadas, malla, copos, sello, onda.
    [FamiliaMil("nova_de_hielo", "Habilidades de area")]
    public sealed class Familia_NovaDeHielo : FamiliaFx
    {
        public override string Uso => "Habilidad de area: estallido de hielo que congela alrededor";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.5f), alto = p.F("alto", 1.4f);
            string patron = p.S("patron", "aro"), color = p.S("color", "hielo");
            int oleadas = p.N("oleadas", 1);
            for (int i = 0; i < oleadas; i++)
            {
                float f = oleadas == 1 ? 1f : (i + 1f) / oleadas;
                var m = Malla(p.S("malla", "cristal"), color, r * f, 0.9f, p.N("pinchos", 10));
                m.Patron = patron; m.Lados = p.N("puntas", 5); m.Tamano = p.F("ancho", 0.3f); m.Alto = alto * (p.F("crecen", 0f) * (f - 1f) + 1f);
                m.Abanico = p.F("inclina", 0.3f); m.Retardo = i * p.F("paso", 0.18f); m.Giro = 0f;
                pasos.Add(m);
            }
            if (p.N("centro") > 0)
            {
                var c = Malla("pinchos", color, r * 0.6f, 1.1f); c.Alto = alto * 2f; pasos.Add(c);
            }
            string copos = p.S("copos", "corona");
            var k = Paso(TipoDePaso.Corona, "Copo", "nieve", p.N("cuantos", 80));
            k.Forma = copos; k.Radio = r; k.Alto = alto; k.Velocidad = r * 1.1f; k.Tamano = 0.13f; k.Vida = 1.1f; k.Arrastre = 0.3f;
            if (copos == "nevada" || copos == "remolino") k.Duracion = 0.5f;
            pasos.Add(k);
            string sello = p.S("sello", "grieta");
            if (sello != "no") pasos.Add(Sello(sello, "celeste", r * 2f, 1.3f));
            for (int i = 0; i < p.N("onda", 1); i++) { var a = Fig("Anillo", "celeste", r * (1.15f + 0.3f * i), 0.45f); a.Retardo = 0.12f * i; pasos.Add(a); }
            pasos.Add(Luz("hielo", r * 2.5f, 0.35f));
            pasos.Add(Sonido("hielo"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float a = i * Aureo, u = i / (float)Mathf.Max(1, n);
            switch (p.Forma)
            {
                case "nevada":
                    pos = Plano(a) * (p.Radio * Mathf.Sqrt(azar.U())) + new Vector3(0f, p.Alto * 1.6f + azar.U(), 0f); vel = new Vector3(0f, -1.4f, 0f); break;
                case "remolino":
                    pos = Plano(u * Tau * 3f) * (p.Radio * (0.3f + 0.7f * u)) + new Vector3(0f, u * p.Alto * 1.5f, 0f); vel = Plano(u * Tau * 3f + 1.57f) * 1.5f; break;
                case "cupula":
                {
                    float y = azar.U(), rr = Mathf.Sqrt(1f - y * y);
                    var d = Plano(a) * rr + new Vector3(0f, y, 0f); pos = d * (p.Radio * 0.8f); vel = d * 0.6f; break;
                }
                case "surtidor":
                    pos = Plano(a) * 0.15f; vel = (Plano(a) * 0.3f + new Vector3(0f, 1f, 0f)) * (p.Velocidad * azar.Entre(0.7f, 1.3f)); break;
                case "brazos":
                    pos = new Vector3(0f, 0.2f, 0f); vel = Plano((i % 6) * Tau / 6f) * (p.Velocidad * (0.3f + 1.2f * u)); break;
                default:
                    pos = Plano(a) * 0.2f + new Vector3(0f, 0.25f, 0f); vel = Plano(a) * (p.Velocidad * azar.Entre(0.85f, 1.1f)); break;
            }
        }
    }
}
