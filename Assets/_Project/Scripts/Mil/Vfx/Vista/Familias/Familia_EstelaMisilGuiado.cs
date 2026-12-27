using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Misil que corrige el rumbo: la particula i nace donde esta el misil cuando le toca salir.
    // E: camino, vueltas, misiles, final (0/1), salida (0/1).
    [FamiliaMil("estela_misil_guiado", "Proyectiles y estelas")]
    public sealed class Familia_EstelaMisilGuiado : FamiliaFx
    {
        public override string Uso => "Estela de misil guiado que maniobra hacia su blanco";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 8f), alto = p.F("alto", 2f), vuelo = p.F("vuelo", 1.3f);
            int misiles = p.N("misiles", 1);
            PasoFx Tramo(string capa, string color, int cuenta, string rol, float tam, float vida)
            {
                var s = Paso(TipoDePaso.Chorro, capa, color, cuenta);
                s.Patron = rol; s.Forma = p.S("camino", "recto"); s.Radio = largo; s.Alto = alto; s.Lados = p.N("vueltas", 2);
                s.Giro = misiles; s.Abanico = p.F("ancho", 1f); s.Tamano = tam; s.Vida = vida; s.Duracion = vuelo;
                pasos.Add(s);
                return s;
            }
            Tramo("Humo", p.S("humo", "humoclaro"), 150, "humo", 0.3f, p.F("cola", 1.3f));
            var fuego = Tramo("Fuego", p.S("color", "fuego"), 100, "propulsor", 0.28f, 0.18f);
            fuego.Gravedad = 0.12f;
            Tramo("Brillo", "fuegoclaro", 40, "punta", 0.45f, 0.08f);
            if (p.B("salida"))
            {
                var h = Paso(TipoDePaso.Corona, "Humo", "humo", 30);
                h.Radio = 0.4f; h.Velocidad = 2.5f; h.Abanico = 0.1f; h.Tamano = 0.5f; h.Vida = 1f; h.Arrastre = 0.5f;
                pasos.Add(h);
            }
            if (p.B("final"))
            {
                var b = Tramo("Fuego", "fuegoclaro", 50, "estallido", 0.7f, 0.5f);
                b.Retardo = vuelo; b.Duracion = 0f;
            }
            pasos.Add(Luz("fuego", 5f, 0.3f));
        }

        static Vector3 Ruta(PasoFx p, int misil, int m, float t)
        {
            float L = p.Radio, H = p.Alto, w = p.Abanico, x = L * t, y = 0.8f, z = 0f;
            float a = t * Tau * Mathf.Max(1, p.Lados), s = Mathf.Sin(t * Mathf.PI);
            switch (p.Forma)
            {
                case "helice": y += H * 0.5f * w * Mathf.Sin(a) * t; z = H * 0.5f * w * Mathf.Cos(a) * t; break;
                case "rizo":
                {
                    float c = Mathf.Clamp01((t - 0.25f) / 0.5f) * Tau;
                    x += H * w * Mathf.Sin(c); y += H * (1f - Mathf.Cos(c));
                    break;
                }
                case "eses": z = H * w * Mathf.Sin(a * 0.5f); break;
                case "picado": y += t < 0.6f ? H * 1.8f * Mathf.Sin(t / 0.6f * Mathf.PI * 0.5f) : H * 1.8f * (1f - (t - 0.6f) * (t - 0.6f) / 0.16f); break;
                case "retorno": x = L * 0.7f * Mathf.Sin(t * Mathf.PI * 0.85f); z = L * 0.35f * w * (1f - Mathf.Cos(t * Mathf.PI)); y += H * t * 0.4f; break;
                case "orbita":
                {
                    if (t < 0.45f) x = L * t / 0.45f * 0.65f;
                    else
                    {
                        float c = (t - 0.45f) / 0.55f, r = L * 0.35f * w * (1f - c * 0.8f), g = Mathf.PI + c * Tau * Mathf.Max(1, p.Lados) * 0.75f;
                        x = L + r * Mathf.Cos(g); z = r * Mathf.Sin(g);
                    }
                    break;
                }
                case "quiebres":
                {
                    float q = Mathf.PingPong(t * Mathf.Max(1, p.Lados) * 2f, 1f);
                    y += H * 1.6f * q; z = H * w * (t > 0.5f ? (t - 0.5f) * 2f : 0f);
                    break;
                }
                case "ascenso": x = L * 0.45f * t * t; y += L * 0.8f * Mathf.Sin(t * Mathf.PI * 0.5f); z = H * 0.3f * w * Mathf.Sin(a); break;
                case "rasante": y = 0.3f + H * 2f * Mathf.Max(0f, t - 0.7f) * 2f; z = H * 0.15f * Mathf.Sin(a * 2f) * (1f - t); break;
            }
            if (m > 1)
            {
                float k = misil - (m - 1) * 0.5f;
                z += k * H * 1.3f * (p.Forma == "recto" ? t * 2f : s);
                y += Mathf.Abs(k) * H * 0.5f * s;
            }
            return new Vector3(x, y, z);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "humo" && p.Patron != "propulsor" && p.Patron != "punta" && p.Patron != "estallido") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int m = Mathf.Max(1, Mathf.RoundToInt(p.Giro)), misil = i % m;
            float t = (i / m) / (float)Mathf.Max(1, n / m - 1);
            if (p.Patron == "estallido")
            {
                var d = azar.EnEsfera();
                pos = Ruta(p, misil, m, 1f) + d * 0.2f; vel = d * 4f;
                return;
            }
            var q = Ruta(p, misil, m, t);
            var atras = (Ruta(p, misil, m, Mathf.Max(0f, t - 0.02f)) - q).normalized;
            pos = q; vel = Vector3.zero;
            if (p.Patron == "humo") { pos += azar.EnEsfera() * 0.08f; vel = atras * 0.3f + azar.EnEsfera() * 0.2f; }
            else if (p.Patron == "propulsor") { pos += atras * 0.2f; vel = atras * 2.5f + azar.EnEsfera() * 0.3f; }
        }
    }
}
