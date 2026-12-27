using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Polvo en el suelo bajo un helicoptero. E: rotores, flujo, lobulos, pulsos, columna, hojas, aros, sellos.
    [FamiliaMil("rotor_downwash", "Vehiculos y maquinaria")]
    public sealed class Familia_RotorDownwash : FamiliaFx
    {
        public override string Uso => "Aire de rotor de helicoptero levantando polvo, agua o nieve";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), v = p.F("vel", 3f), dur = p.F("dur", 1.2f), sep = p.F("sep", 2.5f);
            int rotores = p.N("rotores", 1);
            string flujo = p.S("flujo", "radial"), color = p.S("color", "polvo");

            var anillo = Paso(TipoDePaso.Corona, p.S("capa", "Polvo"), color, p.N("polvo", 120));
            anillo.Forma = flujo; anillo.Lados = p.N("lobulos"); anillo.Cuenta = p.N("polvo", 120); anillo.Radio = r; anillo.Alto = sep; anillo.Patron = rotores > 1 ? "doble" : "uno";
            anillo.Velocidad = v; anillo.Tamano = p.F("grano", 0.3f); anillo.Vida = p.F("vida", 1f); anillo.Duracion = dur; anillo.Pulsos = p.N("pulsos", 6);
            anillo.Subida = p.F("subida", 0.3f); anillo.Arrastre = p.F("freno", 0.3f); anillo.Gravedad = p.F("peso");
            pasos.Add(anillo);
            if (p.N("columna") > 0)
            {
                var c = Paso(TipoDePaso.Lluvia, "Raya", "humoclaro", p.N("columna"));
                c.Patron = "disco"; c.Radio = r * p.F("boca", 0.5f); c.Alto = p.F("altura", 3f); c.Velocidad = v * 2f; c.Abanico = 0.05f;
                c.Tamano = 0.08f; c.Vida = 0.35f; c.Duracion = dur;
                pasos.Add(c);
            }
            if (p.N("hojas") > 0)
            {
                var h = Paso(TipoDePaso.Espiral, p.S("trozo", "Hoja"), p.S("colorTrozo", "hoja"), p.N("hojas"));
                h.Patron = "aro"; h.Radio = r * 0.8f; h.Velocidad = v * 1.4f; h.Abanico = 0.4f; h.Tamano = 0.14f; h.Vida = 1.2f; h.Duracion = dur; h.Subida = p.F("vuelo", 1.5f);
                pasos.Add(h);
            }
            for (int i = 0; i < p.N("aros"); i++)
            {
                var a = Fig("Anillo", color, r * 2f, 0.6f);
                a.Retardo = dur * i / p.N("aros");
                pasos.Add(a);
            }
            if (p.N("aspas") > 0)
            {
                var m = Malla("aspas", "gris", r * 1.3f, dur, rotores);
                m.Patron = "linea"; m.Giro = 0.12f; m.Alto = 0.1f; m.Subida = p.F("altura", 3f) / dur;
                if (rotores > 1) { m.Radio = sep * 0.5f; m.Tamano = r * 0.6f; }
                pasos.Add(m);
            }
            pasos.Add(Sonido("helicoptero"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Tipo != TipoDePaso.Corona || p.Forma.Length == 0) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float a = i * Aureo;
            var centro = Vector3.zero;
            if (p.Patron == "doble") centro.x = (i % 2 == 0 ? -0.5f : 0.5f) * p.Alto;
            var fuera = Plano(a);
            var tang = new Vector3(-fuera.z, 0f, fuera.x);
            float borde = 0.45f, rapidez = p.Velocidad * azar.Entre(0.8f, 1.15f), sube = 0.05f;
            Vector3 d = fuera;
            switch (p.Forma)
            {
                case "remolino": d = (fuera * 0.45f + tang).normalized; break;
                case "lobulos": rapidez *= 0.35f + Mathf.Abs(Mathf.Cos(a * Mathf.Max(1, p.Lados) * 0.5f)); break;
                case "brazos":
                {
                    int s = Mathf.Max(2, p.Lados);
                    a = (i % s) * Tau / s + azar.Entre(-0.12f, 0.12f);
                    fuera = Plano(a); tang = new Vector3(-fuera.z, 0f, fuera.x);
                    d = fuera + tang * 0.3f; rapidez = p.Velocidad * (0.3f + 0.9f * azar.U()); break;
                }
                case "domo": sube = azar.U() * 1.3f; borde = 0.8f; break;
                case "pared": borde = 1f; d = fuera * 0.2f; sube = azar.U() * 1.5f; break;
                case "corona": borde = 0.9f; sube = 0.9f; break;
                case "estela": d = fuera + new Vector3(0f, 0f, -1.3f); break;
                case "doblearo": borde = i % 3 == 0 ? 1.1f : 0.25f; rapidez *= i % 3 == 0 ? 1.4f : 0.6f; break;
                case "sector": a = azar.Entre(-0.7f, 0.7f) + (i % 2 == 0 ? 0f : Mathf.PI); fuera = Plano(a); d = fuera; break;
            }
            pos = centro + fuera * (p.Radio * borde) + new Vector3(0f, 0.1f, 0f);
            vel = new Vector3(d.x, d.y + sube, d.z) * rapidez;
        }
    }
}
