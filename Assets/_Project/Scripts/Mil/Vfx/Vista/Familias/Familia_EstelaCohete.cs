using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // La normal es la direccion de lanzamiento. El cohete recorre su camino dejando fuego, y el humo queda.
    // E: ruta (recta|arco|helice|trenza|serpentea|zigzag|bucle|racimo|etapas|tirabuzon), motores, extra, remate.
    [FamiliaMil("estela_cohete", "Proyectiles y estelas")]
    public sealed class Familia_EstelaCohete : FamiliaFx
    {
        public override string Uso => "Estela de cohete a lo largo de su camino, con humo que queda (normal = lanzamiento)";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string ruta = p.S("ruta", "recta"), humo = p.S("color", "humoclaro"), extra = p.S("extra", "");
            int motores = Mathf.Clamp(p.N("motores", 1), 1, 6);
            float largo = p.F("largo", 8f), ancho = p.F("ancho", 1.5f), vuelo = p.F("vuelo", 1f);

            var h = Estela(ruta, "Humo", humo, p.N("humo", 150), motores, largo, ancho, vuelo);
            h.Tamano = p.F("grosor", 0.35f); h.Vida = p.F("queda", 2f); h.Velocidad = 0.35f;
            pasos.Add(h);
            var f = Estela(ruta, "Fuego", "fuego", 70, motores, largo, ancho, vuelo);
            f.Tamano = 0.28f; f.Vida = 0.16f; f.Velocidad = 2f;
            pasos.Add(f);
            var b = Estela(ruta, "Brillo", "fuegoclaro", 24, motores, largo, ancho, vuelo);
            b.Tamano = 0.45f; b.Vida = 0.08f; b.Velocidad = 0f;
            pasos.Add(b);
            if (extra == "chispas")
            {
                var c = Estela(ruta, "Chispa", "chispa", 70, motores, largo, ancho, vuelo);
                c.Tamano = 0.07f; c.Vida = 0.7f; c.Velocidad = 2.2f; c.Gravedad = 0.2f;
                pasos.Add(c);
            }
            else if (extra == "aros")
            {
                for (int k = 1; k <= 3; k++)
                {
                    var q = Paso(TipoDePaso.Corona, "Humo", humo, 24);
                    q.Patron = "anillo"; q.Alto = largo * k / 4f; q.Radio = 0.4f; q.Velocidad = 2.2f; q.Tamano = 0.22f; q.Vida = 1.1f; q.Arrastre = 0.4f; q.Retardo = vuelo * k / 4f;
                    pasos.Add(q);
                }
            }
            else if (extra == "gotas")
            {
                var g = Estela(ruta, "Gota", "brasa", 45, motores, largo, ancho, vuelo);
                g.Tamano = 0.1f; g.Vida = 1.2f; g.Velocidad = 0.3f;
                pasos.Add(g);
            }
            if (p.S("remate", "") == "estallido")
            {
                var e = Paso(TipoDePaso.Bola, "Fuego", "fuego", 50);
                e.Patron = "punta"; e.Forma = ruta; e.Lados = motores; e.Radio = ancho; e.Alto = largo; e.Velocidad = 4f; e.Tamano = 0.5f; e.Vida = 0.6f; e.Retardo = vuelo; e.Arrastre = 0.4f;
                pasos.Add(e);
            }
            pasos.Add(Luz("fuego", 5f, 0.4f));
            pasos.Add(Sonido("cohete"));
        }

        static PasoFx Estela(string ruta, string capa, string color, int cuenta, int motores, float largo, float ancho, float vuelo)
        {
            var s = Paso(TipoDePaso.Chorro, capa, color, cuenta);
            s.Patron = "estela"; s.Forma = ruta; s.Lados = motores; s.Alto = largo; s.Radio = ancho; s.Duracion = vuelo;
            return s;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float h = p.Alto, w = p.Radio, a = copia * Tau / Mathf.Max(1, p.Lados);
            var lado = p.Lados > 1 ? Plano(a) * (w * 0.6f) : Vector3.zero;
            var y = new Vector3(0f, h * t, 0f);
            switch (p.Forma)
            {
                case "arco": return lado + new Vector3(h * 0.7f * t, h * 2.2f * t * (1f - 0.55f * t), 0f);
                case "helice": return Plano(a + t * Tau * 3f) * w + y;
                case "trenza": return Plano(a) * (w * Mathf.Cos(t * Tau * 2f)) + y;
                case "serpentea": return lado + new Vector3(Mathf.Sin(t * Tau * 2f) * w, h * t, 0f);
                case "zigzag": return lado + new Vector3((Mathf.PingPong(t * 4f + 0.5f, 1f) - 0.5f) * w * 2.4f, h * t, 0f);
                case "bucle":
                {
                    if (t < 0.3f) return lado + new Vector3(0f, h * t * 1.6f, 0f);
                    if (t > 0.75f) return lado + new Vector3(0f, h * (0.48f + (t - 0.75f) * 2f), 0f);
                    float g = (t - 0.3f) / 0.45f * Tau;
                    return lado + new Vector3(w * 1.6f * (1f - Mathf.Cos(g)), h * 0.48f + w * 1.6f * Mathf.Sin(g), 0f);
                }
                case "racimo": return Plano(a) * (w * 2.5f * t * t) + new Vector3(0f, h * t, 0f);
                case "etapas": return lado + new Vector3(t < 0.34f ? 0f : t < 0.67f ? w * 1.3f : -w * 0.6f, h * t, 0f);
                case "tirabuzon": return Plano(a + t * Tau * 4f) * (w * 2f * t) + y;
                default: return lado + y;
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int m = Mathf.Max(1, p.Lados), copia = i % m;
            if (p.Patron == "anillo")
            {
                var d = Plano(i * Tau / n);
                pos = d * p.Radio + new Vector3(0f, p.Alto, 0f);
                vel = d * p.Velocidad;
                return;
            }
            if (p.Patron == "punta")
            {
                pos = Camino(p, copia, 1f);
                vel = azar.EnEsfera().normalized * (p.Velocidad * azar.Entre(0.4f, 1.2f));
                return;
            }
            float t = (i / m + 0.5f) / Mathf.Max(1, n / m);
            t = Mathf.Min(1f, t);
            // etapas: el motor se apaga entre fases y deja huecos
            if (p.Forma == "etapas") t = (int)(t * 3f) / 3f + (t * 3f - (int)(t * 3f)) * 0.2f;
            pos = Camino(p, copia, t);
            var cola = (Camino(p, copia, Mathf.Max(0f, t - 0.02f)) - Camino(p, copia, Mathf.Min(1f, t + 0.02f))).normalized;
            vel = (cola + azar.EnEsfera() * (p.Capa == "Chispa" ? 1f : 0.45f)) * (p.Velocidad * azar.Entre(0.5f, 1.2f));
        }
    }
}
