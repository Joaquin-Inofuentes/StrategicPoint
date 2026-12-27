using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Fugas de vapor de una tuberia. Cada fuga es un chorro con su boca (x, y) y su direccion. E: forma, n. D: largo, alto. C: color.
    [FamiliaMil("vapor_tuberia", "Entorno vivo e interactuables")]
    public sealed class Familia_VaporTuberia : FamiliaFx
    {
        public override string Uso => "Fuga de vapor en tuberias, valvulas y calderas del entorno";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float l = p.F("largo", 2f), h = p.F("alto", 1.2f);
            int n = p.N("n", 3);
            string c = p.S("color", "humoclaro");
            switch (p.S("forma", "lateral"))
            {
                case "lateral":
                    pasos.Add(Fuga(c, 90, 0f, h, new Vector3(1f, 0f, 0f), l, 0f, 1.8f));
                    break;
                case "opuestas":
                    pasos.Add(Fuga(c, 70, 0f, h, new Vector3(1f, 0.15f, 0f), l, 0f, 1.6f));
                    pasos.Add(Fuga(c, 70, 0f, h, new Vector3(-1f, 0.15f, 0f), l, 0.25f, 1.6f));
                    break;
                case "codo":
                {
                    var a = Fuga(c, 100, 0f, h * 0.3f, new Vector3(1f, 0f, 0f), l * 1.3f, 0f, 1.6f); a.Gravedad = -1.2f; a.Vida = 1.2f;
                    pasos.Add(a);
                    break;
                }
                case "al_suelo":
                {
                    pasos.Add(Fuga(c, 70, 0f, h * 2f, new Vector3(0f, -1f, 0f), h * 1.6f, 0f, 1.6f));
                    var s = Paso(TipoDePaso.Corona, "Niebla", c, 80);
                    s.Patron = "aro"; s.Radio = 0.2f; s.Velocidad = l * 1.4f; s.Abanico = 0.05f; s.Tamano = 0.3f; s.Vida = 1f; s.Arrastre = 0.3f; s.Retardo = 0.3f; s.Duracion = 1.4f;
                    pasos.Add(s);
                    break;
                }
                case "brida":   // disco de vapor en plano vertical alrededor de la junta
                {
                    int cada = 120 / Mathf.Max(1, n);
                    for (int i = 0; i < n; i++)
                    {
                        float a = (i + 0.25f) * Tau / n;
                        pasos.Add(Fuga(c, cada, 0f, h, new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)) + new Vector3(0.001f, 0f, 0f), l * 0.7f, 0f, 1.5f));
                    }
                    var t = Paso(TipoDePaso.Bola, "Humo", "gris", 30);
                    t.Patron = "#brida"; t.Radio = 0.35f; t.Alto = h; t.Velocidad = 0.05f; t.Tamano = 0.2f; t.Vida = 1.8f;
                    pasos.Add(t);
                    break;
                }
                case "rosario":   // varias picaduras a lo largo del cano, alternando arriba y abajo
                    for (int i = 0; i < n; i++)
                    {
                        float x = n <= 1 ? 0f : (i / (float)(n - 1) * 2f - 1f) * l;
                        pasos.Add(Fuga(c, 150 / n, x, h, new Vector3(0f, i % 2 == 0 ? 1f : -1f, 0f), l * 0.6f, i * 0.2f, 1.4f));
                    }
                    break;
                case "valvulas":   // soplidos alternados de valvulas en columna, a lados opuestos
                    for (int i = 0; i < n; i++)
                    {
                        var a = Fuga(c, 150 / n, 0f, h * (0.3f + i * 0.9f), new Vector3(i % 2 == 0 ? 1f : -1f, 0f, 0f), l, i * 0.35f, 0.3f); a.Vida = 1f;
                        pasos.Add(a);
                    }
                    break;
                case "escape":   // valvula de seguridad: chorro alto y sombrero
                {
                    var a = Fuga(c, 110, 0f, h * 0.2f, new Vector3(0f, 1f, 0f), l * 2f, 0f, 1.5f); a.Abanico = 0.08f;
                    pasos.Add(a);
                    var s = Paso(TipoDePaso.Bola, "Humo", c, 40);
                    s.Patron = "#brida"; s.Radio = l * 0.6f; s.Alto = h * 0.2f + l * 1.6f; s.Velocidad = 0.6f; s.Tamano = 0.45f; s.Vida = 1.4f; s.Retardo = 0.4f; s.Duracion = 0.8f; s.Giro = 0.25f;
                    pasos.Add(s);
                    break;
                }
                case "aspersor":   // rociada en abanico amplio desde una rajadura
                {
                    int cada = 140 / Mathf.Max(1, n);
                    for (int i = 0; i < n; i++)
                    {
                        float a = Mathf.PI * (0.08f + 0.84f * i / Mathf.Max(1, n - 1));
                        var f = Fuga(c, cada, 0f, h * 0.3f, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f), l * (i % 2 == 0 ? 1.4f : 0.7f), 0f, 1.4f); f.Abanico = 0.05f;
                        pasos.Add(f);
                    }
                    break;
                }
                default:    // latigo: manguera rota que escupe en tres direcciones sucesivas
                    for (int i = 0; i < n; i++)
                    {
                        float a = i * Tau / n;
                        var f = Fuga(c, 160 / n, 0f, 0.2f, new Vector3(Mathf.Cos(a), 0.9f + 0.4f * (i % 2), Mathf.Sin(a)), l * 1.5f, i * 0.4f, 0.45f); f.Gravedad = 0.5f;
                        pasos.Add(f);
                    }
                    break;
            }
            pasos.Add(Sonido("vapor"));
        }

        // Radio = x de la boca; Alto = y de la boca; la direccion va codificada en Patron.
        static PasoFx Fuga(string c, int cuantas, float x, float y, Vector3 dir, float largo, float retardo, float duracion)
        {
            var f = Paso(TipoDePaso.Chorro, "Niebla", c, cuantas * 3 / 2);
            var d = dir.normalized;
            f.Patron = "#fuga" + Num(d.x) + Num(d.y) + Num(d.z);
            f.Radio = x; f.Alto = y; f.Velocidad = largo * 1.8f; f.Abanico = 0.14f; f.Tamano = 0.27f; f.Vida = 0.85f; f.Arrastre = 0.2f; f.Retardo = retardo; f.Duracion = duracion;
            return f;
        }

        // Tres cifras por componente (500 = 0).
        static string Num(float v) => (Mathf.RoundToInt(v * 400f) + 500).ToString("000");
        static float Leer(string s, int k) => (((s[k] - '0') * 100 + (s[k + 1] - '0') * 10 + (s[k + 2] - '0')) - 500) / 400f;

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron.StartsWith("#fuga", System.StringComparison.Ordinal))
            {
                var d = new Vector3(Leer(p.Patron, 5), Leer(p.Patron, 8), Leer(p.Patron, 11));
                pos = new Vector3(p.Radio, p.Alto, 0f) + azar.EnEsfera() * 0.04f;
                vel = (d + azar.EnEsfera() * p.Abanico).normalized * (p.Velocidad * azar.Entre(0.75f, 1.15f));
                return;
            }
            if (p.Patron == "#brida")   // aro: vertical junto a la junta; horizontal (Giro) para el sombrero
            {
                float a = i * Tau / n;
                var q = p.Giro > 0f ? Plano(a) : new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a));
                pos = q * p.Radio + new Vector3(0f, p.Alto, 0f);
                vel = q * p.Velocidad;
                return;
            }
            base.Repartir(p, i, n, ref azar, out pos, out vel);
        }
    }
}
