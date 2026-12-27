using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Lengua de fuego y venteos segun el freno de boca. Y es el eje del canon. E: freno, lengua, venteos, ranuras, diamantes, humo, golpes.
    [FamiliaMil("boca_fusil", "Bocas de fuego")]
    public sealed class Familia_BocaFusil : FamiliaFx
    {
        public override string Uso => "Disparo de fusil o carabina con freno de boca";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 1.4f), lado = p.F("lado", 0.6f);
            string color = p.S("color", "fuego");
            int golpes = Mathf.Max(1, p.N("golpes", 1));
            for (int g = 0; g < golpes; g++)
            {
                float t = g * p.F("cadencia", 0.1f);
                var l = Paso(TipoDePaso.Chorro, "Fuego", color, p.N("lengua", 14));
                l.Forma = p.S("punta", "aguja"); l.Radio = largo; l.Velocidad = 2f; l.Tamano = 0.2f; l.Vida = 0.4f; l.Retardo = t;
                pasos.Add(l);
                int venteos = p.N("venteos");
                if (venteos > 0)
                {
                    var v = Paso(TipoDePaso.Chorro, "Raya", "fuegoclaro", venteos * p.N("ranuras", 1) * 7);
                    v.Forma = p.S("freno", "radial"); v.Lados = venteos; v.Pulsos = 1; v.Alto = p.N("ranuras", 1); v.Radio = lado;
                    v.Velocidad = 3f; v.Tamano = 0.14f; v.Vida = 0.38f; v.Retardo = t;
                    pasos.Add(v);
                    var f = Paso(TipoDePaso.Chorro, "Humo", "humoclaro", venteos * p.N("ranuras", 1) * 3);
                    f.Forma = v.Forma; f.Lados = venteos; f.Alto = v.Alto; f.Radio = lado * 1.3f; f.Velocidad = 1.2f; f.Tamano = 0.12f; f.Vida = 0.36f;
                    f.Retardo = t + 0.04f; f.Arrastre = 0.5f;
                    pasos.Add(f);
                }
            }
            var nucleo = Paso(TipoDePaso.Bola, "Brillo", "fuegoclaro", 1);
            nucleo.Velocidad = 0f; nucleo.Radio = 0f; nucleo.Tamano = 0.65f; nucleo.Vida = 0.3f;
            pasos.Add(nucleo);
            for (int i = 0; i < p.N("diamantes"); i++)
            {
                var d = Paso(TipoDePaso.Bola, "Rombo", "blanco", 1);
                d.Forma = "diamante"; d.Alto = largo * (0.35f + 0.3f * i); d.Velocidad = 0.2f; d.Tamano = 0.28f - 0.04f * i; d.Vida = 0.42f;
                pasos.Add(d);
            }
            if (p.N("humo") > 0)
            {
                var h = Paso(TipoDePaso.Chorro, "Humo", "humoclaro", p.N("humo"));
                h.Forma = "frente"; h.Radio = largo * p.F("alcance", 1f); h.Velocidad = 1f; h.Tamano = 0.13f; h.Vida = 0.42f; h.Retardo = 0.06f; h.Arrastre = 0.4f;
                pasos.Add(h);
            }
            if (p.B("polvo")) pasos.Add(Fig("Disco", "polvo", p.F("disco", lado * 1.6f), 0.4f));
            pasos.Add(Luz("fuegoclaro", 3f, 0.25f));
            pasos.Add(Sonido("disparo"));
        }

        // Direccion de la ranura k segun el freno.
        static Vector3 Ranura(string freno, int k, int s)
        {
            float a = k * Tau / Mathf.Max(1, s);
            switch (freno)
            {
                case "lateral": return new Vector3(k % 2 == 0 ? 1f : -1f, 0f, k < 2 ? 0f : -0.7f);
                case "atras": return (Plano(a) + new Vector3(0f, -0.8f, 0f)).normalized;
                case "adelante": return (Plano(a) + new Vector3(0f, 1.1f, 0f)).normalized;
                case "arriba": return new Vector3((k - (s - 1) * 0.5f) * 0.6f, 0.15f, -1f).normalized;    // -Z es "arriba" con el canon horizontal
                case "uno": return new Vector3(1f, 0f, -0.35f).normalized;
                default: return Plano(a);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, L = p.Radio, a = azar.U() * Tau;
            switch (p.Forma)
            {
                case "aguja": pos = new Vector3(0f, L * u, 0f) + Plano(a) * (0.05f * L * (1f - u)); break;
                case "huso": pos = new Vector3(0f, L * u, 0f) + Plano(a) * (0.22f * L * Mathf.Sin(u * Mathf.PI) * azar.U()); break;
                case "bocha": pos = new Vector3(0f, L * u * 0.6f, 0f) + Plano(a) * (0.35f * L * u * azar.U()); break;
                case "tridente":
                {
                    float x = (i % 3 - 1) * 0.35f * u;
                    pos = new Vector3(x, u * (i % 3 == 1 ? 1f : 0.7f), 0f) * L;
                    break;
                }
                case "frente":
                    pos = new Vector3(0f, L * u, 0f) + azar.EnEsfera() * (0.2f * L * u);
                    vel = new Vector3(0f, p.Velocidad * (0.3f + u), 0f);
                    return;
                case "diamante":
                    pos = new Vector3(0f, p.Alto, 0f); vel = new Vector3(0f, p.Velocidad, 0f);
                    return;
                default:
                {
                    int s = Mathf.Max(1, p.Lados), ranuras = Mathf.Max(1, (int)p.Alto), bocas = s * ranuras, k = i % bocas;
                    float frac = (i / bocas + 1f) / Mathf.Max(1, n / bocas);
                    var d = Ranura(p.Forma, k % s, s);
                    float corto = 1f - 0.2f * (k / s);
                    pos = d * (L * frac * corto) + new Vector3(0f, -0.28f * (k / s), 0f);
                    vel = (d + azar.EnEsfera() * 0.08f) * (p.Velocidad * frac * corto);
                    return;
                }
            }
            vel = new Vector3(0f, p.Velocidad * u, 0f);
        }
    }
}
