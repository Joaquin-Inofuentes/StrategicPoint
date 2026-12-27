using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Bolas de plasma sucesivas. E: ruta, bolas, forma de la bola (esfera|aro|lanza|cruz|doble), tamanos, final, arcos.
    [FamiliaMil("proyectil_plasma", "Proyectiles y estelas")]
    public sealed class Familia_ProyectilPlasma : FamiliaFx
    {
        public override string Uso => "Disparo de arma de plasma en rafaga de bolas";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 4.5f), vuelo = p.F("vuelo", 1f);
            string color = p.S("color", "plasma");
            int bolas = p.N("bolas", 5);
            PasoFx Tramo(string capa, string paleta, int cuenta, string rol, float tam, float vida)
            {
                var s = Paso(TipoDePaso.Bola, capa, paleta, cuenta);
                s.Patron = rol; s.Forma = p.S("ruta", "recta"); s.Radio = largo; s.Alto = p.F("alto", 1.5f); s.Lados = bolas;
                s.Abanico = p.F("grosor", 0.4f) * 1.15f; s.Giro = p.F("crece", 0f); s.Tamano = tam; s.Vida = vida; s.Duracion = vuelo;
                pasos.Add(s);
                return s;
            }
            float dura = p.F("dura", 0.3f) * 1.8f;
            Tramo("Brillo", color, Mathf.Min(260, bolas * 30), p.S("bola", "esfera"), 0.34f, dura);
            Tramo("Brillo", "blanco", bolas * 3, "centro", 0.3f, dura * 0.8f);
            if (p.B("rastro")) Tramo("Chispa", color, 50, "rastro", 0.12f, 0.6f).Gravedad = -0.8f;
            if (p.B("final"))
            {
                var f = Tramo("Aro", color, 40, "salpicar", 0.3f, 0.45f);
                f.Retardo = vuelo; f.Duracion = 0f;
            }
            if (p.N("arcos") > 0)
            {
                var r = Paso(TipoDePaso.Rayo, "Brillo", "electrico", p.N("arcos"));
                r.Radio = largo * 0.25f; r.Alto = 1.2f; r.Tamano = 0.15f; r.Vida = 0.25f; r.Abanico = 0.8f; r.Duracion = 0.4f;
                pasos.Add(r);
            }
            pasos.Add(Luz(color, 4f, 0.3f));
        }

        static Vector3 Ruta(PasoFx p, int bola, float t)
        {
            float L = p.Radio, H = p.Alto, x = L * t, y = 1.2f, z = 0f, lado = bola % 2 == 0 ? 1f : -1f;
            switch (p.Forma)
            {
                case "lanzada": y = 0.4f + H * 4f * t * (1f - t) * 1.5f; break;
                case "onda": y += H * Mathf.Sin(t * Tau * 1.5f); break;
                case "alterna": z = lado * H * 0.6f; break;
                case "abanico": z = (bola % 3 - 1) * t * L * 0.45f; break;
                case "converge": z = lado * H * 1.5f * Mathf.Sin((1f - t) * Mathf.PI * 0.5f); break;
                case "quiebre": if (t > 0.5f) { z = (t - 0.5f) * L * 0.7f; x = L * 0.5f + (t - 0.5f) * L * 0.4f; } break;
                case "escalera": y = 0.3f + H * 2f * t; break;
                case "rosa": { float a = bola * Tau / 3f; x = L * t; y += Mathf.Sin(a) * H * t * 1.4f; z = Mathf.Cos(a) * H * t * 1.4f; break; }
                case "vertical": x = L * 0.15f * t; y = L * t; break;
            }
            return new Vector3(x, y, z);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int bolas = Mathf.Max(1, p.Lados);
            vel = Vector3.zero;
            if (p.Patron == "rastro")
            {
                float u = i / (float)Mathf.Max(1, n - 1);
                int b = Mathf.Min(bolas - 1, (int)(u * bolas));
                pos = Ruta(p, b, u);
                vel = azar.EnEsfera() * 1.5f;
                return;
            }
            if (p.Patron == "salpicar")
            {
                var d = azar.EnEsfera().normalized;
                pos = Ruta(p, i % bolas, 1f) + d * 0.2f; vel = d * p.Radio * 0.4f;
                return;
            }
            if (p.Patron == "centro")
            {
                int c = Mathf.Min(bolas - 1, i * bolas / Mathf.Max(1, n));
                pos = Ruta(p, c, 0.08f + 0.92f * (bolas <= 1 ? 1f : c / (float)(bolas - 1))) + azar.EnEsfera() * 0.04f;
                return;
            }
            int por = Mathf.Max(1, n / bolas), bola = Mathf.Min(bolas - 1, i / por), j = i % por;
            float t = bolas <= 1 ? 1f : bola / (float)(bolas - 1);
            float r = p.Abanico * Mathf.Max(0.2f, 1f + p.Giro * (t * 2f - 1f));
            var centro = Ruta(p, bola, 0.08f + 0.92f * t);
            float a = j * Tau / por, f = (j + 0.5f) / por;
            switch (p.Patron)
            {
                case "aro": pos = centro + new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)) * r * 2f; break;
                case "lanza": pos = centro + new Vector3((f - 0.5f) * r * 6f, 0f, 0f) + azar.EnEsfera() * r * 0.2f; break;
                case "cruz":
                {
                    float s = ((j / 2) / (float)Mathf.Max(1, por / 2) - 0.5f) * r * 5f;
                    pos = centro + (j % 2 == 0 ? new Vector3(0f, s, s) : new Vector3(0f, s, -s));
                    break;
                }
                case "doble": pos = centro + new Vector3(0f, 0f, (j % 2 == 0 ? 1f : -1f) * r * 2.2f) + azar.EnEsfera() * r * 0.6f; break;
                default: pos = centro + azar.EnEsfera() * r; vel = (pos - centro) * 0.8f; break;
            }
        }
    }
}
