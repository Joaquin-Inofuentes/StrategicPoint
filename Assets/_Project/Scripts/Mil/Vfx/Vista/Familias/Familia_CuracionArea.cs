using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Cruces y hojas que suben dibujando una figura. E: forma, hojas, pulsos, cintas, malla.
    // Particulas: Forma = figura; Radio/Alto = medidas; Lados = brazos.
    [FamiliaMil("curacion_area", "Habilidades de area")]
    public sealed class Familia_CuracionArea : FamiliaFx
    {
        public override string Uso => "Curacion en area: cruces y hojas que ascienden";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.5f), h = p.F("alto", 2f), sube = p.F("sube", 0.7f);
            string color = p.S("color", "vida"), forma = p.S("forma", "aro");

            var c = Paso(TipoDePaso.Bola, "Cruz", color, p.N("cruces", 48));
            c.Forma = forma; c.Radio = r; c.Alto = h; c.Lados = p.N("brazos", 4); c.Tamano = p.F("grano", 0.2f); c.Vida = 1.1f; c.Subida = sube;
            c.Duracion = p.F("dur", 0.5f); c.Pulsos = p.N("pulsos", 1);
            pasos.Add(c);
            if (p.N("hojas") > 0)
            {
                var q = Paso(TipoDePaso.Bola, "Hoja", "hoja", p.N("hojas"));
                q.Forma = p.S("vuelo", forma); q.Radio = r * p.F("rhojas", 1f); q.Alto = h; q.Lados = p.N("brazos", 4); q.Tamano = 0.18f; q.Vida = 1.4f;
                q.Subida = sube * 1.5f; q.Retardo = 0.15f; q.Duracion = p.F("dur", 0.5f);
                pasos.Add(q);
            }
            if (p.N("cintas") > 0)
            {
                var k = Cinta(p.S("camino", "helice"), "sagrado", r * p.F("rcinta", 0.8f), 1.2f, p.N("cintas"));
                k.Alto = h; k.Lados = p.N("vueltas", 1); k.Duracion = 0.7f; k.Tamano = 0.09f;
                pasos.Add(k);
            }
            if (p.S("malla").Length > 0)
            {
                var m = Malla(p.S("malla"), color, r * 2f, 1f);
                m.Alto = p.F("altom", h); m.Retardo = 0.1f;
                pasos.Add(m);
            }
            if (p.S("sello").Length > 0) pasos.Add(Sello(p.S("sello"), color, r * 2f, 1.3f));
            for (int i = 0; i < p.N("aros"); i++)
            {
                var a = Fig("Anillo", color, r * (1f + 0.25f * i), 0.6f);
                a.Retardo = i * 0.3f;
                pasos.Add(a);
            }
            pasos.Add(Luz(color, r * 2f, 0.8f));
        }

        static readonly Vector2[] Cruz =
        {
            new Vector2(-1, 3), new Vector2(1, 3), new Vector2(1, 1), new Vector2(3, 1), new Vector2(3, -1), new Vector2(1, -1),
            new Vector2(1, -3), new Vector2(-1, -3), new Vector2(-1, -1), new Vector2(-3, -1), new Vector2(-3, 1), new Vector2(-1, 1),
        };

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, a = u * Tau, r = p.Radio, h = p.Alto;
            int k = Mathf.Max(2, p.Lados);
            vel = new Vector3(0f, azar.Entre(0f, 0.25f), 0f);
            switch (p.Forma)
            {
                case "aro": pos = Plano(a) * r; return;
                case "cruzgrande":
                {
                    // contorno de una cruz griega vertical, de frente
                    var v = Cruz;
                    float t = u * 12f; int s = (int)t; t -= s;
                    var q = Vector2.Lerp(v[s % 12], v[(s + 1) % 12], t) / 3f;
                    pos = new Vector3(q.x * r, h * 0.6f + q.y * r, 0f);
                    return;
                }
                case "helice": { float t = u * Tau * 2f + (i % 2) * Mathf.PI; pos = Plano(t) * (r * 0.6f) + new Vector3(0f, u * h * 1.6f, 0f); return; }
                case "arbol":
                    if (i % 3 == 0) { pos = Plano(i * Aureo) * 0.15f + new Vector3(0f, u * h, 0f); return; }
                    pos = new Vector3(0f, h * 1.35f, 0f) + azar.EnEsfera() * r * 0.75f; return;
                case "corazon":
                {
                    float s = Mathf.Sin(a);
                    pos = new Vector3(s * s * s * r, h * 0.7f + (13f * Mathf.Cos(a) - 5f * Mathf.Cos(2f * a) - 2f * Mathf.Cos(3f * a) - Mathf.Cos(4f * a)) / 16f * r, 0f);
                    return;
                }
                case "brazos": pos = Plano((i % k) * Tau / k) * (r * ((i / k + 1f) / Mathf.Max(1, n / k))); return;
                case "pilares": pos = Plano((i % k) * Tau / k) * r + new Vector3(0f, (i / k) / (float)Mathf.Max(1, n / k) * h * 1.3f, 0f); return;
                case "piramide":
                {
                    int piso = i % 4; float q = 1f - piso * 0.27f;
                    pos = Plano(azar.U() * Tau) * (r * q) + new Vector3(0f, piso * h * 0.45f, 0f); return;
                }
                case "infinito": pos = new Vector3(Mathf.Sin(a) * r, 0.2f, Mathf.Sin(a * 2f) * r * 0.5f); return;
                case "disco": a = i * Aureo; pos = Plano(a) * (r * Mathf.Sqrt(u)); vel = new Vector3(0f, (1f - u) * 2.5f, 0f); return;
                case "brote": pos = Plano(i * Aureo) * 0.15f; vel = Plano(i * Aureo) * (r * azar.Entre(0.3f, 1f)) + new Vector3(0f, azar.Entre(0.5f, 1.8f), 0f); return;
                case "lluvia": pos = Plano(i * Aureo) * (r * Mathf.Sqrt(azar.U())) + new Vector3(0f, h * 1.7f, 0f); vel = new Vector3(0f, -h * 1.8f, 0f); return;
                case "orbita": pos = Plano(a) * r + new Vector3(0f, h * 0.5f, 0f); vel = Plano(a + Mathf.PI * 0.5f) * (r * 1.5f); return;
                default: pos = Plano(a) * r; return;
            }
        }
    }
}
