using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Enjambre de insectos: cada bicho se siembra sobre su orbita con velocidad tangente. E: forma, n. D: radio, alto. C: color.
    [FamiliaMil("enjambre", "Muertes, apariciones e infeccion")]
    public sealed class Familia_Enjambre : FamiliaFx
    {
        public override string Uso => "Insectos en orbitas alrededor de un cadaver, nido o unidad infectada";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.4f), h = p.F("alto", 1.2f);
            string forma = p.S("forma", "nube"), c = p.S("color", "negro");
            int n = p.N("n", 3);
            var bichos = Paso(TipoDePaso.Espiral, "Triangulo", c, p.N("bichos", 160));
            bichos.Patron = "#" + forma; bichos.Lados = n; bichos.Radio = r; bichos.Alto = h; bichos.Velocidad = 1.2f;
            bichos.Tamano = 0.22f; bichos.Vida = 0.8f; bichos.Duracion = 2.2f; bichos.Gravedad = -0.4f;
            pasos.Add(bichos);
            var alas = Paso(TipoDePaso.Espiral, "Brillo", p.S("brillo", "polen"), p.N("bichos", 160) / 4);
            alas.Patron = "#" + forma; alas.Lados = n; alas.Radio = r; alas.Alto = h; alas.Velocidad = 0.6f;
            alas.Tamano = 0.11f; alas.Vida = 0.5f; alas.Duracion = 2.2f;
            pasos.Add(alas);
            int estelas = p.N("estelas");
            if (estelas > 0)
            {
                var k = Cinta("#" + forma, p.S("brillo", "polen"), r, 2.4f, estelas);
                k.Alto = h; k.Lados = n; k.Tamano = 0.025f;
                pasos.Add(k);
            }
            if (forma == "nido") { var m = Malla("domo", "barro", r * 0.9f, 2.6f); m.Alto = h * 0.6f; m.Abanico = 0f; pasos.Add(m); }
            if (forma == "marcha") pasos.Add(Sello("huella", "hollin", r * 1.2f, 2.6f, 2));
            pasos.Add(Sonido("enjambre"));
        }

        // Punto de la orbita 'k' (de 'lados') en la fase t (0..1).
        static Vector3 Orbita(string forma, int k, int lados, float t, float r, float h)
        {
            float a = t * Tau, g = k * Tau / Mathf.Max(1, lados), ko = k / (float)Mathf.Max(1, lados);
            var centro = new Vector3(0f, h, 0f);
            switch (forma)
            {
                case "#nube": return Plano(a + g) * (r * (0.35f + 0.65f * ko)) + new Vector3(0f, h + Mathf.Sin(a * 2f + g) * r * 0.25f, 0f);
                case "#atomo":
                {
                    var eje = Plano(g * 0.5f);
                    return centro + eje * (Mathf.Cos(a) * r * 1.4f) + new Vector3(-eje.z * 0.4f, 0.9f, eje.x * 0.4f) * (Mathf.Sin(a) * r * 0.9f);
                }
                case "#ocho": return centro + new Vector3(Mathf.Sin(a) * r * 2f, Mathf.Sin(a * 2f) * r * 0.6f, Mathf.Sin(a + g) * r * 0.3f);
                case "#tornado":
                {
                    float v = Mathf.Repeat(t + ko, 1f);
                    return Plano(v * Tau * 4f + g) * (r * (0.2f + 0.8f * v)) + new Vector3(0f, v * h * 3f, 0f);
                }
                case "#marcha":
                {
                    float x = (Mathf.Repeat(t + ko * 0.37f, 1f) * 2f - 1f) * r * 2.4f;
                    return new Vector3(x, 0.08f, (k - (lados - 1) * 0.5f) * r * 0.45f + Mathf.Sin(x * 3f + g) * r * 0.15f);
                }
                case "#focos":
                    return Plano(g) * (r * 1.8f) + new Vector3(0f, h * (0.4f + 1.2f * ko), 0f) + new Vector3(Mathf.Cos(a * 3f), Mathf.Sin(a * 2f), Mathf.Sin(a * 3f)) * (r * 0.35f);
                case "#galaxia":
                {
                    float v = Mathf.Repeat(t, 1f);
                    return Plano(v * 3.5f + g) * (r * (0.2f + 1.8f * v)) + new Vector3(0f, h * 0.3f, 0f);
                }
                case "#embestida":   // dardo que sale del nido hacia +X
                {
                    float v = Mathf.Repeat(t, 1f);
                    return new Vector3(v * r * 3.5f, h + Mathf.Sin(v * Mathf.PI) * r * 0.5f, 0f) + new Vector3(0f, Mathf.Sin(g + a * 5f), Mathf.Cos(g + a * 5f)) * (r * 0.5f * (1f - v));
                }
                case "#corona":
                    return Plano(a + g) * (r * 1.3f) + new Vector3(0f, h * 2f + Mathf.Sin(a * 6f) * r * 0.3f, 0f);
                default:   // nido: arcos que salen y vuelven a la boca
                {
                    float v = Mathf.Repeat(t * 2f + ko * 0.21f, 1f);
                    return Plano(g) * (Mathf.Sin(v * Mathf.PI) * r * 1.8f) + new Vector3(0f, h * 0.5f + Mathf.Sin(v * Tau) * h * 0.6f + v * h, 0f);
                }
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int lados = Mathf.Max(1, p.Lados), k = i % lados;
            float t = Mathf.Repeat(i * 0.6180340f, 1f);
            var j = azar.EnEsfera();
            pos = Orbita(p.Patron, k, lados, t, p.Radio, p.Alto);
            var tan = Orbita(p.Patron, k, lados, t + 0.02f, p.Radio, p.Alto) - pos;
            vel = tan.sqrMagnitude < p.Radio * p.Radio ? tan.normalized * p.Velocidad : Vector3.zero;
            vel += j * 0.3f;
            pos += j * (p.Radio * 0.08f);
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t) =>
            Orbita(p.Forma, copia % Mathf.Max(1, p.Lados), Mathf.Max(1, p.Lados), t, p.Radio, p.Alto);
    }
}
