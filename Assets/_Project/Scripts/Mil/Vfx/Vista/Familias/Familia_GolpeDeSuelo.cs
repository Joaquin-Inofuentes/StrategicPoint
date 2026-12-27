using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Golpe que parte el suelo: grietas y rocas. E: modo (trazado de las grietas), grietas, ramas, rocas, vuelo, losas.
    // Grietas: Lados = quiebres, Abanico = sesgo; rocas y polvo siguen el mismo trazado (Forma = modo, Cuenta aparte).
    [FamiliaMil("golpe_de_suelo", "Habilidades de area")]
    public sealed class Familia_GolpeDeSuelo : FamiliaFx
    {
        public override string Uso => "Pisoton o mazazo: grietas radiales y rocas que saltan";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.5f), salto = p.F("salto", 3f);
            string modo = p.S("modo", "radial"), piedra = p.S("color", "piedra"), brillo = p.S("veta", "brasa");
            int n = p.N("grietas", 6);
            var g = Cinta(modo, brillo, r, 1.1f, n);
            g.Lados = p.N("quiebres", 4); g.Duracion = p.F("avance", 0.15f); g.Tamano = 0.1f; g.Alto = 0.05f;
            pasos.Add(g);
            if (p.N("ramas") > 0)
            {
                var h = Cinta("rama", brillo, r, 1f, Mathf.Min(12, p.N("ramas")));
                h.Lados = n; h.Duracion = 0.15f; h.Retardo = 0.1f; h.Tamano = 0.06f; h.Alto = 0.05f;
                pasos.Add(h);
            }
            var rocas = Paso(TipoDePaso.Bola, "Esquirla", piedra, p.N("rocas", 60));
            rocas.Forma = p.S("vuelo", "trazado"); rocas.Patron = modo; rocas.Lados = n; rocas.Radio = r; rocas.Velocidad = salto;
            rocas.Tamano = p.F("grano", 0.18f); rocas.Vida = 0.9f; rocas.Duracion = p.F("avance", 0.15f);
            if (p.S("vuelo") == "levitan") { rocas.Gravedad = -1.2f; rocas.Vida = 1.2f; }
            pasos.Add(rocas);
            if (p.N("losas") > 0)
            {
                for (int w = 0; w < p.N("filas", 1); w++)
                {
                    var m = Malla(p.S("malla", "piramide"), piedra, r * (0.45f + 0.35f * w), 1f, p.N("losas"));
                    m.Patron = p.S("fila", "aro"); m.Lados = n; m.Tamano = p.F("losa", 0.25f); m.Alto = p.F("altol", 0.6f) * (1f + 0.5f * w);
                    m.Abanico = p.F("incl", 0.5f); m.Retardo = w * 0.15f;
                    pasos.Add(m);
                }
            }
            if (p.N("polvo") > 0)
            {
                var q = Paso(TipoDePaso.Bola, "Polvo", "polvo", p.N("polvo"));
                q.Forma = "polvareda"; q.Patron = modo; q.Lados = n; q.Radio = r; q.Tamano = 0.35f; q.Vida = 0.9f; q.Retardo = 0.05f;
                pasos.Add(q);
            }
            if (p.B("aro")) pasos.Add(Fig("Anillo", "polvo", r * 1.2f, 0.4f));
            pasos.Add(Sello(p.S("sello", "grieta"), "hollin", r * p.F("sellot", 1f), 1.3f));
            pasos.Add(Luz(brillo, r * 1.5f, 0.2f));
        }

        // Punto del trazado: grieta c de n, avance t.
        static Vector3 Trazo(string modo, int c, int n, float t, float r)
        {
            float a = c * Tau / Mathf.Max(1, n), u = n <= 1 ? 0.5f : c / (float)(n - 1);
            switch (modo)
            {
                case "cono": return Plano((u - 0.5f) * 1.4f) * (r * 1.6f * t) + new Vector3(-r * 0.6f, 0f, 0f);
                case "fisura": return new Vector3((t * 2f - 1f) * r, 0f, (u - 0.5f) * r * 0.35f * Mathf.Sin(t * Mathf.PI));
                case "curvas": return Plano(a + t * 2.2f) * (r * t);
                case "aros": return Plano(a + t * Tau / Mathf.Max(1, n) * 0.85f) * (r * (c % 2 == 0 ? 1f : 0.55f));
                case "cruz": return Plano((c % 4) * Tau / 4f) * (r * 1.2f * t) + Plano((c % 4) * Tau / 4f + Mathf.PI * 0.5f) * ((c / 4) * 0.35f - 0.15f);
                case "telarana":
                {
                    if (c % 2 == 0) return Plano(a) * (r * t);
                    float rr = r * (0.3f + 0.7f * ((c / 2 + 1f) / (n / 2)));
                    float s = t * 6f; int k = (int)s; s -= k;
                    return Vector3.Lerp(Plano(k * Tau / 6f), Plano((k + 1) * Tau / 6f), s) * rr;
                }
                case "carril": return new Vector3((t * 2f - 1f) * r, 0f, (c % 2 == 0 ? -0.4f : 0.4f) * r * (0.3f + t));
                case "lejana": return Plano(a) * (r * (0.55f + 0.65f * t));
                default: return Plano(a) * (r * t);
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            var y = new Vector3(0f, p.Alto, 0f);
            float diente = (Mathf.PingPong(t * Mathf.Max(1, p.Lados) * 2f, 1f) - 0.5f) * p.Radio * 0.14f * Mathf.Min(1f, t * 4f);
            if (p.Forma == "rama")
            {
                int n = Mathf.Max(1, p.Lados);
                float a = (copia % n) * Tau / n, desde = 0.35f + 0.3f * ((copia / n) % 2), signo = (copia & 1) == 0 ? 1f : -1f;
                return Plano(a) * (p.Radio * desde) + Plano(a + signo * 0.9f) * (p.Radio * 0.45f * t) + y;
            }
            var q = Trazo(p.Forma, copia, p.Cuenta, t, p.Radio);
            var dir = Trazo(p.Forma, copia, p.Cuenta, Mathf.Min(1f, t + 0.05f), p.Radio) - Trazo(p.Forma, copia, p.Cuenta, Mathf.Max(0f, t - 0.05f), p.Radio);
            dir = dir.sqrMagnitude > 1e-6f ? dir.normalized : new Vector3(1f, 0f, 0f);
            return q + new Vector3(-dir.z, 0f, dir.x) * diente + y;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int lineas = Mathf.Max(1, p.Lados);
            float t = ((i / lineas) + 0.5f) / Mathf.Max(1, (n + lineas - 1) / lineas), r = p.Radio, v = p.Velocidad, a = i * Aureo;
            var q = Trazo(p.Patron, i % lineas, lineas, t, r);
            var fuera = q.sqrMagnitude > 1e-4f ? q.normalized : Plano(a);
            switch (p.Forma)
            {
                case "trazado": pos = q; vel = new Vector3(0f, v * azar.Entre(0.4f, 1f), 0f) + azar.EnEsfera() * 0.6f; return;
                case "ola": pos = q; vel = new Vector3(0f, v * (0.25f + t), 0f) + fuera * 0.5f; return;
                case "levitan": pos = q * azar.Entre(0.7f, 1f); vel = new Vector3(0f, v * azar.Entre(0.3f, 0.6f), 0f); return;
                case "eyecta": pos = fuera * 0.2f; vel = fuera * (r * azar.Entre(1f, 2f)) + new Vector3(0f, v * azar.Entre(0.3f, 0.8f), 0f); return;
                case "surtidor": pos = Plano(a) * (r * 0.15f); vel = Plano(a) * azar.Entre(0.2f, 1.2f) + new Vector3(0f, v * azar.Entre(1f, 2f), 0f); return;
                case "borde": pos = Plano(a) * r; vel = Plano(a) * (-r * 0.5f) + new Vector3(0f, v * azar.Entre(0.6f, 1f), 0f); return;
                case "polvareda": pos = q; vel = fuera * azar.Entre(0.3f, 1.2f) + new Vector3(0f, azar.Entre(0.2f, 0.8f), 0f); return;
                default: pos = q; vel = Vector3.zero; return;
            }
        }
    }
}
