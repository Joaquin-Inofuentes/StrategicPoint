using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Copos en espiral o racha. E: modo (coreografia), copos, bruma, estela (cintas).
    [FamiliaMil("rafaga_nieve", "Agua, barro, nieve y clima")]
    public sealed class Familia_RafagaNieve : FamiliaFx
    {
        public override string Uso => "Rafaga de nieve: viento, ventisca local, habilidad de hielo";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "espiral");
            float r = p.F("radio", 1f), v = p.F("vel", 3f), vida = p.F("vida", 1f), dur = p.F("dur", 0.6f);
            string color = p.S("color", "nieve");

            var copos = Paso(TipoDePaso.Chorro, "Copo", color, p.N("copos", 120));
            copos.Forma = modo; copos.Radio = r; copos.Velocidad = v; copos.Tamano = 0.08f * r; copos.Vida = vida; copos.Duracion = dur;
            copos.Pulsos = p.N("pulsos", 1);
            pasos.Add(copos);

            if (p.N("bruma") > 0)
            {
                var b = Paso(TipoDePaso.Chorro, "Niebla", "humoclaro", p.N("bruma"));
                b.Forma = modo; b.Radio = r; b.Velocidad = v * 0.6f; b.Tamano = 0.35f * r; b.Vida = vida * 1.1f; b.Duracion = dur; b.Pulsos = copos.Pulsos;
                pasos.Add(b);
            }
            if (p.N("estelas") > 0)
            {
                var c = Cinta("n_" + modo, color, r, vida, p.N("estelas"));
                c.Duracion = dur; c.Tamano = 0.04f * r;
                pasos.Add(c);
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float r = p.Radio, fase = copia * Tau / Mathf.Max(1, p.Cuenta);
            switch (p.Forma)
            {
                case "n_espiral": return Plano(t * Tau * 2f + fase) * (r * (0.35f + 0.7f * t)) + new Vector3(0f, 2.2f * r * t, 0f);
                case "n_helices": return Plano(t * Tau * 1.5f + fase) * (0.7f * r) + new Vector3(0f, 3f * r * t, 0f);
                case "n_racha": return new Vector3((t * 5f - 2.5f) * r, (0.3f + 0.35f * copia + 0.1f * Mathf.Sin(t * Tau + copia)) * r, (copia - 1) * 0.3f * r);
                case "n_ola": return new Vector3((t * 5f - 2.5f) * r, (1f + 0.8f * Mathf.Sin(t * Tau * 1.5f + copia * 0.4f)) * r, (copia - 1) * 0.2f * r);
                default: return Plano(fase + t) * (r * t * 2f) + new Vector3(0f, 0.3f * r, 0f);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n), r = p.Radio, v = p.Velocidad * azar.Entre(0.85f, 1.15f);
            var ruido = azar.EnEsfera();
            switch (p.Forma)
            {
                case "espiral":
                {
                    float a = u * Tau * 3f, h = u * 2.2f * r;
                    var d = Plano(a);
                    pos = d * (r * (0.35f + 0.7f * u)) + new Vector3(0f, h, 0f);
                    vel = new Vector3(-d.z, 0.25f, d.x) * (v * 0.35f);
                    break;
                }
                case "helices":
                {
                    float a = u * Tau * 1.5f + (i % 2) * Mathf.PI;
                    pos = Plano(a) * (0.7f * r) + new Vector3(0f, u * 3f * r, 0f) + ruido * (0.05f * r);
                    vel = new Vector3(0f, v * 0.15f, 0f);
                    break;
                }
                case "racha":
                    pos = new Vector3(-2.5f * r, azar.Entre(0.2f, 1.1f) * r, ruido.z * 0.5f * r);
                    vel = new Vector3(1.6f, ruido.y * 0.06f, ruido.z * 0.06f) * v;
                    break;
                case "remolino":
                {
                    var d = Plano(i * Tau / 4f + u * 5f);
                    pos = d * (r * (0.2f + 1.8f * u)) + new Vector3(0f, 0.1f * r, 0f);
                    vel = new Vector3(-d.z, 0.05f, d.x) * (v * 0.3f);
                    break;
                }
                case "ola":
                    pos = new Vector3((u * 5f - 2.5f) * r, (1f + 0.8f * Mathf.Sin(u * Tau * 1.5f)) * r, ruido.z * 0.3f * r);
                    vel = new Vector3(v * 0.25f, ruido.y * 0.2f, 0f);
                    break;
                case "cortina":
                    pos = new Vector3(azar.Entre(-0.3f, 0.3f) * r - r, 2.6f * r, azar.Entre(-1.8f, 1.8f) * r);
                    vel = new Vector3(0.7f, -1f, 0f) * v;
                    break;
                case "abanico":
                {
                    var d = Plano(azar.Entre(-0.55f, 0.55f));
                    pos = new Vector3(0f, 0.5f * r, 0f);
                    vel = d * (v * azar.Entre(0.5f, 1.3f)) + new Vector3(0f, ruido.y * 0.3f, 0f);
                    break;
                }
                case "embudo":
                {
                    var d = Plano(i * Aureo);
                    float h = azar.U();
                    pos = d * (r * (0.1f + 1.5f * h * h)) + new Vector3(0f, h * 2.8f * r, 0f);
                    vel = new Vector3(-d.z, 0.35f, d.x) * (v * 0.4f);
                    break;
                }
                case "rodillo":
                {
                    float a = i * Aureo, q = i * Tau * 0.0737f;
                    var d = Plano(a);
                    pos = d * (r * (1.3f + 0.35f * Mathf.Cos(q))) + new Vector3(0f, r * (0.4f + 0.35f * Mathf.Sin(q)), 0f);
                    vel = d * (v * 0.45f) + new Vector3(0f, Mathf.Cos(q) * v * 0.15f, 0f);
                    break;
                }
                default:    // soplos: nubes sucesivas que avanzan y crecen
                {
                    int s = Mathf.Min(2, (int)(u * 3f));
                    pos = new Vector3((s * 1.7f - 1.7f) * r, (0.4f + 0.45f * s) * r, 0f) + ruido * (r * (0.15f + 0.2f * s));
                    vel = ruido * (v * 0.3f) + new Vector3(v * 0.2f, 0f, 0f);
                    break;
                }
            }
        }
    }
}
