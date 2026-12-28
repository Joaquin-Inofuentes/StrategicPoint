using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Flechas y cintas que ascienden. E: modo de cinta, cintas, flechas (cheurones), disposicion de flechas, sello, anillo.
    [FamiliaMil("estado_potenciado", "Estados sobre unidades")]
    public sealed class Familia_EstadoPotenciado : FamiliaFx
    {
        public override string Uso => "Unidad potenciada: flechas y cintas ascendentes";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string color = p.S("color", "naranja");
            float r = p.F("radio", 0.7f), alto = p.F("alto", 2.2f), dur = p.F("dur", 1.8f);
            if (p.N("cintas") > 0)
            {
                var c = Cinta(p.S("camino", "trenza"), color, r, p.F("vidacinta", dur), p.N("cintas"));
                c.Alto = alto; c.Duracion = dur * p.F("trazo", 0.5f); c.Tamano = p.F("ancho", 0.1f); c.Lados = p.N("lazos", 2);
                pasos.Add(c);
            }
            if (p.N("flechas") > 0)
            {
                var f = Paso(TipoDePaso.Chorro, "Rombo", p.S("color2", color), p.N("flechas") * p.N("puntos", 18));
                f.Patron = p.S("reparto", "aro"); f.Lados = p.N("flechas"); f.Radio = r; f.Alto = alto; f.Duracion = dur * 0.6f;
                f.Pulsos = p.N("puntos", 18) > 0 ? p.N("flechas") : 1; f.Vida = p.F("vida", 0.7f); f.Velocidad = p.F("vel", 1.4f); f.Tamano = p.F("tam", 0.12f);
                pasos.Add(f);
            }
            if (p.S("sello") != "") pasos.Add(Sello(p.S("sello"), color, r * 3f, dur));
            if (p.B("anillo")) pasos.Add(Fig("Anillo", color, r * 2f, 0.6f));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float f = copia / (float)Mathf.Max(1, p.Cuenta), a = f * Tau, r = p.Radio, h = p.Alto;
            int l = Mathf.Max(1, p.Lados);
            switch (p.Forma)
            {
                case "columnas": return Plano(a) * r + Vector3.up * (t * h * (0.6f + 0.4f * ((copia * 3) % 4) / 3f));
                case "llamas": return Plano(a + Mathf.Sin(t * Tau * l) * 0.25f) * (r * (1f + 0.3f * Mathf.Sin(t * Mathf.PI * l)) * (1f - 0.7f * t)) + Vector3.up * (t * h);
                case "tornado": return Plano(a + t * Tau * l) * (r * (0.2f + 1.3f * t)) + Vector3.up * (t * h);
                case "cuspide": return Plano(a + t * 1.2f) * (r * 2f * (1f - t)) + Vector3.up * (t * t * h);
                case "alas":
                {
                    float lado = copia % 2 == 0 ? 1f : -1f, k = (copia / 2) * 0.22f;
                    return new Vector3(lado * (0.2f + t * r * 2.2f), h * (0.5f - k) + Mathf.Sin(t * Mathf.PI * 0.75f) * h * 0.5f, -0.3f * t);
                }
                case "petalos": return Plano(a) * (r * 1.8f * Mathf.Sin(t * Mathf.PI * 0.75f)) + Vector3.up * (t * h * 0.7f);
                case "relampago": return Plano(a) * (r + (Mathf.PingPong(t * l * 2f, 1f) - 0.5f) * 0.45f) + Vector3.up * (t * h);
                case "vueltas": return Plano(a + t * Tau) * r + Vector3.up * (h * (0.2f + 0.6f * f) + Mathf.Sin(t * Tau * l) * 0.15f);
                default: return Plano(a + t * Tau * l * 0.5f * (copia % 2 == 0 ? 1f : -1f)) * r + Vector3.up * (t * h);   // trenza
            }
        }

        // Cada flecha es un cheuron (con asta) que sube entero.
        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int lados = Mathf.Max(1, p.Lados), por = Mathf.Max(1, n / lados), s = Mathf.Min(lados - 1, i / por), j = i % por;
            float f = s / (float)lados, r = p.Radio, h = p.Alto, t = (j + 0.5f) / por;
            var q = j % 3 == 2 ? new Vector3(0f, -0.35f * t, 0f) : new Vector3((j % 3 == 0 ? -1f : 1f) * t * 0.28f, -t * 0.28f, 0f);
            Vector3 c; var lado = Vector3.right;
            vel = Vector3.up * p.Velocidad;
            switch (p.Patron)
            {
                case "columna": c = new Vector3(0f, 0.3f + h * f * 0.8f, r); q *= 2f; break;
                case "flancos": c = new Vector3((s % 2 == 0 ? r : -r) * 1.2f, h * (0.25f + 0.2f * (s / 2)), 0f); q *= 1.4f; break;
                case "gigante": c = new Vector3(0f, h * 0.55f + s * 0.25f, r * 0.6f); q *= 3.6f; break;
                case "escalera": c = Plano(f * Tau) * r + Vector3.up * (h * (0.2f + 0.8f * f)); break;
                case "abanico": c = new Vector3(Mathf.Cos((f + 0.5f / lados) * Mathf.PI) * r * 1.6f, h * 0.5f + Mathf.Sin((f + 0.5f / lados) * Mathf.PI) * r, 0f); vel = new Vector3(c.x, c.y - h * 0.3f, 0f) * p.Velocidad * 0.7f; break;
                default: c = Plano(f * Tau + 0.5f) * r + Vector3.up * (h * 0.3f); lado = Plano(f * Tau + 0.5f + Mathf.PI * 0.5f); break;
            }
            pos = c + lado * q.x + Vector3.up * q.y;
        }
    }
}
