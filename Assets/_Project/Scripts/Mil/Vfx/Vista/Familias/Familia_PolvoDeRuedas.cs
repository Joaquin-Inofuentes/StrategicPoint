using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Estelas de las ruedas traseras; avanza hacia +Z. E: ejes, estela, piedras, huellas, pulsos, extra.
    [FamiliaMil("polvo_de_ruedas", "Vehiculos y maquinaria")]
    public sealed class Familia_PolvoDeRuedas : FamiliaFx
    {
        public override string Uso => "Polvo levantado por dos, cuatro o seis ruedas al rodar (avance +Z)";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float v = p.F("vel", 4f), dur = p.F("dur", 1f), ancho = p.F("ancho", 0.8f), largo = p.F("largo", 1.6f);
            int ruedas = p.N("ruedas", 2);
            string estela = p.S("estela", "recta");

            var polvo = Ruedas(p.S("capa", "Polvo"), p.S("color", "polvo"), p.N("polvo", 90), estela, ruedas, ancho, largo);
            polvo.Velocidad = v; polvo.Tamano = p.F("grano", 0.22f); polvo.Vida = p.F("vida", 1f); polvo.Duracion = dur; polvo.Pulsos = p.N("pulsos", 1);
            polvo.Alto = p.F("alza", 0.8f); polvo.Gravedad = p.F("peso"); polvo.Arrastre = p.F("freno", 0.25f); polvo.Abanico = p.F("abanico", 0.15f);
            pasos.Add(polvo);
            if (p.N("piedras") > 0)
            {
                var g = Ruedas(p.S("trozo", "Esquirla"), p.S("colorTrozo", "piedra"), p.N("piedras"), estela, ruedas, ancho, largo);
                g.Velocidad = v * 0.9f; g.Tamano = 0.08f; g.Vida = 0.7f; g.Duracion = dur; g.Alto = p.F("salto", 2.5f); g.Abanico = 0.25f;
                pasos.Add(g);
            }
            if (p.N("huellas") > 0)
            {
                var c = Cinta("rodada", "tierra", ancho, dur + 0.5f, p.N("huellas"));
                c.Alto = largo * p.F("marca", 1.5f); c.Forma = "rodada"; c.Tamano = p.F("grosor", 0.18f); c.Duracion = dur * 0.5f; c.Lados = estela == "zigzag" ? 3 : 0;
                pasos.Add(c);
            }
            pasos.Add(Sonido("rodado"));
        }

        static PasoFx Ruedas(string capa, string color, int n, string estela, int ruedas, float ancho, float largo)
        {
            var s = Paso(TipoDePaso.Chorro, capa, color, n);
            s.Forma = estela; s.Lados = ruedas; s.Radio = ancho; s.Subida = 0f; s.Giro = largo;
            return s;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma != "rodada") return base.Camino(p, copia, t);
            float x = p.Cuenta <= 1 ? 0f : (copia / (float)(p.Cuenta - 1) * 2f - 1f) * p.Radio;
            if (p.Lados > 0) x += Mathf.Sin(t * Tau * 1.5f) * p.Radio * 0.7f;
            return new Vector3(x, 0.03f, -p.Alto * t);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int ruedas = Mathf.Max(1, p.Lados);
            int w = i % ruedas;
            float x = 0f, z = 0f;
            if (ruedas == 2) x = w == 0 ? -1f : 1f;
            else if (ruedas > 2) { x = w % 2 == 0 ? -1f : 1f; z = (w / 2) * p.Giro; }   // ejes uno detras de otro
            pos = new Vector3(x * p.Radio, 0.08f, z) + azar.EnEsfera() * 0.08f;
            var d = new Vector3(0f, 0f, -1f);
            float alza = p.Alto;
            float fase = i / (float)Mathf.Max(1, n);
            switch (p.Forma)
            {
                case "abanico": d.x = x * 0.75f; break;
                case "cruzada": d.x = -x * 0.6f; break;
                case "cola_gallo": alza *= 3f; break;
                case "zigzag": d.x = Mathf.Sin(fase * Tau * 3f) * 0.8f; break;
                case "deriva": d = new Vector3(1.3f, 0f, -0.3f); break;
                case "cortina": d = new Vector3(x * 1.4f, 0f, -0.35f); break;
                case "orugas": pos.z -= fase * p.Giro * 2f; pos.x += azar.Entre(-0.15f, 0.15f); d.z = -0.1f; alza *= 0.3f + 2f * Mathf.Abs(Mathf.Sin(fase * Tau * 4f)); break;
                case "nube": d = new Vector3(azar.Entre(-1f, 1f), 0f, azar.Entre(-1f, 0.2f)); break;
            }
            d.y = alza * azar.Entre(0.1f, 0.5f);
            vel = (d + azar.EnEsfera() * p.Abanico) * (p.Velocidad * azar.Entre(0.55f, 1.15f));
        }
    }
}
