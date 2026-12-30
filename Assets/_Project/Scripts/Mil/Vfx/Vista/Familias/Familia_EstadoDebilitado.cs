using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Gotas y sombras que caen: lentitud, sangrado, silencio. E: modo, focos, capa, malla que se hunde, sello, anillo.
    [FamiliaMil("estado_debilitado", "Estados sobre unidades")]
    public sealed class Familia_EstadoDebilitado : FamiliaFx
    {
        public override string Uso => "Unidad debilitada: gotas y sombras que caen";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "goteo"), color = p.S("color", "sangre");
            float r = p.F("radio", 0.5f), alto = p.F("alto", 1.8f), dur = p.F("dur", 2.2f);
            var c = Paso(TipoDePaso.Chorro, p.S("capa", "Gota"), color, p.N("gotas", 80));
            c.Patron = modo; c.Radio = r; c.Alto = alto; c.Lados = p.N("focos", 5); c.Duracion = dur; c.Vida = p.F("vida", 0.6f);
            c.Tamano = p.F("tam", 0.11f); c.Velocidad = p.F("vel", 0.5f); c.Gravedad = p.F("peso", 0f);
            pasos.Add(c);
            if (p.S("sello") != "") pasos.Add(Sello(p.S("sello"), color, r * p.F("charco", 3f), dur));
            if (p.S("malla") != "")
            {
                var m = Malla(p.S("malla"), color, r * 2f, dur * 0.8f);
                m.Alto = alto * 0.5f; m.Velocidad = -1f; m.Subida = -0.2f;
                pasos.Add(m);
            }
            if (p.B("anillo"))
            {
                var a = Fig("Anillo", color, r * 2.5f, 0.8f);
                a.Velocidad = -1f;
                pasos.Add(a);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int lados = Mathf.Max(1, p.Lados), s = i % lados, j = i / lados;
            float u = i / (float)Mathf.Max(1, n), f = s / (float)lados, r = p.Radio, h = p.Alto, v = p.Velocidad;
            vel = Vector3.down * v;
            switch (p.Patron)
            {
                case "herida":      // chorro intermitente desde un costado
                {
                    float fuerza = 0.4f + Mathf.Abs(Mathf.Sin(u * Mathf.PI * 4f));
                    pos = new Vector3(r * 0.5f, h * 0.65f, 0f) + azar.EnEsfera() * 0.06f;
                    vel = new Vector3(1.8f * fuerza, 0.9f * fuerza, (s - lados * 0.5f) * 0.12f); break;
                }
                case "nube":        // nubecita que llueve encima
                    if (i % 3 == 0) { pos = new Vector3((azar.U() - 0.5f) * r * 3f, h * 1.35f, (azar.U() - 0.5f) * r); vel = Vector3.zero; }
                    else { pos = new Vector3((azar.U() - 0.5f) * r * 2.6f, h * 1.25f, (azar.U() - 0.5f) * r); vel = Vector3.down * (v * 3f); }
                    break;
                case "espiral":     // remolino que desciende hasta los pies
                {
                    float y = 1f - (u * 2f + f) % 1f, a = (1f - y) * Tau * 2f + f * Tau;
                    pos = Plano(a) * (r * (0.6f + 0.9f * (1f - y))) + Vector3.up * (y * h); vel = Vector3.down * v * 0.3f; break;
                }
                case "grillete":    // cadenas que amarran las piernas (lentitud)
                {
                    float a = j * Aureo;
                    pos = Plano(a) * r + Vector3.up * (h * (0.08f + 0.14f * s) + Mathf.Sin(a * 2f + s * 2f) * 0.09f); vel = Vector3.down * v * 0.15f; break;
                }
                case "mordaza":     // X delante de la boca (silencio)
                {
                    float t = (j * 0.618f) % 1f * 2f - 1f;
                    pos = new Vector3(t * r, h * 0.9f + (s % 2 == 0 ? t : -t) * r, 0.35f); vel = Vector3.down * v * 0.1f; break;
                }
                case "flechas":     // cheurones hacia abajo
                {
                    float t = (j * 0.618f) % 1f * 2f - 1f;
                    var c = Plano(f * Tau + 0.3f) * r * 1.4f;
                    var lado = new Vector3(-c.z, 0f, c.x).normalized;
                    pos = c + lado * (t * 0.3f) + Vector3.up * (h * (0.9f - 0.4f * ((u * 2f) % 1f)) + Mathf.Abs(t) * 0.3f); vel = Vector3.down * v; break;
                }
                case "brea":        // tentaculos que suben del charco y se doblan
                {
                    float t = (j * 0.618f) % 1f, crece = Mathf.Clamp01(u * 2.5f);
                    pos = Plano(f * Tau) * (r * (1.8f - 1.4f * t * t)) + Vector3.up * (h * 0.7f * t * crece); vel = Vector3.down * v * 0.2f; break;
                }
                case "velo":        // cortina de sombra que escurre alrededor
                    pos = Plano(i * Aureo) * r + Vector3.up * (h * 1.1f - u * h * 0.3f); vel = Vector3.down * v * 1.6f; break;
                case "desplome":    // masa que cae de golpe y salpica
                {
                    float a = i * Aureo;
                    if (u < 0.5f) { pos = new Vector3(0f, h * 1.4f, 0f) + azar.EnEsfera() * (r * 0.5f); vel = Vector3.down * (v * 5f); }
                    else { pos = Plano(a) * r * 0.3f + Vector3.up * 0.1f; vel = Plano(a) * (r * 3f) + Vector3.up * 1.2f; }
                    break;
                }
                default:            // goteo desde hombros y cabeza
                    pos = Plano(f * Tau) * r + Vector3.up * (h * (s % 2 == 0 ? 0.95f : 0.65f)); break;
            }
        }
    }
}
