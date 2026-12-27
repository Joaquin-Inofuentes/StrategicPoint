using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Antorcha: llama alta y fina sobre un mango. E: montaje (mango|candelabro|hilera|pared|brasero), lengua, extra, rafagas.
    // En pasos de llama: Forma = lengua, Abanico = x de la mecha, Radio = y de la mecha, Lados = z en cm.
    [FamiliaMil("antorcha", "Fuego, humo y brasas")]
    public sealed class Familia_Antorcha : FamiliaFx
    {
        public override string Uso => "Antorcha o mechero: llama alta y fina";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float alto = p.F("alto", 1.4f), base_ = p.F("mango", 1.2f);
            string montaje = p.S("montaje", "mango"), lengua = p.S("lengua", "recta"), extra = p.S("extra", "nada");
            int mechas = p.N("mechas", 1);
            for (int k = 0; k < mechas; k++)
            {
                float u = mechas <= 1 ? 0f : k / (float)(mechas - 1) - 0.5f;
                float x = 0f, y = base_, z = 0f;
                if (montaje == "candelabro") { x = u * 1.4f; y = base_ + (Mathf.Abs(u) < 0.1f ? 0.35f : 0f); }
                if (montaje == "hilera") { x = u * p.F("largo", 3.5f); }
                if (montaje == "pared") x = 0.6f;
                var f = Paso(TipoDePaso.Chorro, "Fuego", "fuego", p.N("llamas", 150) / mechas);
                f.Patron = "mecha"; f.Forma = lengua; f.Abanico = x; f.Radio = y; f.Lados = Mathf.RoundToInt(z * 100f); f.Alto = alto;
                f.Tamano = p.F("grano", 0.16f); f.Vida = 0.55f; f.Duracion = 1.8f; f.Pulsos = p.N("rafagas", 1);
                if (montaje == "hilera") f.Retardo = k * p.F("demora", 0f);
                pasos.Add(f);
                var c = Cinta(montaje, "madera", u, 2.6f);
                c.Abanico = x; c.Alto = y; c.Tamano = 0.1f; c.Retardo = f.Retardo;
                pasos.Add(c);
            }
            switch (extra)
            {
                case "humo":
                {
                    var h = Paso(TipoDePaso.Chorro, "Humo", "hollin", 35);
                    h.Patron = "hilo"; h.Radio = base_ + alto; h.Velocidad = 1.3f; h.Tamano = 0.22f; h.Vida = 1.4f; h.Duracion = 1.8f; h.Retardo = 0.2f;
                    pasos.Add(h);
                    break;
                }
                case "chispas":
                {
                    var c = Paso(TipoDePaso.Chorro, "Chispa", "chispa", 90);
                    c.Patron = "rizo"; c.Radio = base_; c.Alto = alto * 1.3f; c.Tamano = 0.07f; c.Vida = 0.5f; c.Duracion = 1.8f;
                    pasos.Add(c);
                    break;
                }
                case "gotas":
                {
                    var g = Paso(TipoDePaso.Chorro, "Gota", "brasa", 40);
                    g.Patron = "gotea"; g.Radio = base_; g.Tamano = 0.1f; g.Vida = 0.55f; g.Duracion = 1.8f; g.Pulsos = 8;
                    pasos.Add(g);
                    pasos.Add(Sello("charco", "brasa", 1.2f, 2.6f));
                    break;
                }
                case "aros":
                {
                    for (int k = 0; k < 3; k++)
                    {
                        var a = Fig("Anillo", "fuegoclaro", 0.7f - k * 0.15f, 1.6f);
                        a.Alto = base_ + 0.15f + k * alto * 0.4f; a.Retardo = k * 0.2f; a.Cuenta = 1;
                        var cr = Cinta("circulo", "fuegoclaro", 0.55f - k * 0.1f, 1.8f);
                        cr.Alto = a.Alto; cr.Retardo = a.Retardo; cr.Tamano = 0.05f;
                        pasos.Add(cr);
                    }
                    break;
                }
            }
            if (montaje == "brasero")
            {
                var borde = Cinta("circulo", "metal", 0.55f, 2.6f);
                borde.Alto = base_; borde.Tamano = 0.14f;
                pasos.Add(borde);
                pasos.Add(Sello("aro_suelo", "hollin", 1.8f, 2.6f));
            }
            pasos.Add(Luz("fuego", 5f, 2.2f));
            pasos.Add(Sonido("fuego"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float x = p.Abanico, y = p.Alto;
            switch (p.Forma)
            {
                case "mango": return new Vector3(x, y * t, 0f);
                case "hilera": return new Vector3(x, y * t, 0f);
                case "candelabro": return new Vector3(x * Mathf.Min(1f, t * 2f), t < 0.5f ? y * 1.2f * t : y * (0.6f + 0.8f * (t - 0.5f)), 0f);
                case "pared": return new Vector3(-0.4f + (x + 0.4f) * t, y * (0.45f + 0.55f * t), 0f);
                case "brasero": return new Vector3((t < 0.5f ? -1f : 1f) * 0.7f * Mathf.Abs(t * 2f - 1f), y * (1f - Mathf.Abs(t * 2f - 1f)), 0f);
                default: return base.Camino(p, copia, t);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var e = azar.EnEsfera();
            switch (p.Patron)
            {
                case "mecha":
                {
                    var boca = new Vector3(p.Abanico, p.Radio + 0.1f, p.Lados * 0.01f);
                    float sube = p.Alto * azar.Entre(0.5f, 2f);
                    pos = boca + new Vector3(e.x * 0.08f, 0f, e.z * 0.08f);
                    vel = new Vector3(-e.x * 0.1f, sube, -e.z * 0.1f);
                    switch (p.Forma)
                    {
                        case "viento": vel = new Vector3(sube * 1.3f, sube * 0.45f, e.z * 0.15f); break;
                        case "horquilla": vel = new Vector3((i % 2 == 0 ? -0.6f : 0.6f) * sube, sube * 0.85f, 0f) + e * 0.1f; break;
                        case "bocanada": pos.y += azar.U() * 0.15f; vel = new Vector3(e.x * 0.7f, p.Alto * 1.8f + e.y * 0.3f, e.z * 0.7f); break;
                        case "ancha": pos += new Vector3(e.x * 0.45f, 0f, e.z * 0.45f); vel = new Vector3(-e.x * 0.5f, sube, -e.z * 0.5f); break;
                    }
                    break;
                }
                case "hilo":
                    pos = new Vector3(0f, p.Radio, 0f) + e * 0.1f;
                    vel = new Vector3(Mathf.Sin(i * 0.35f) * 0.5f, p.Velocidad, 0f) + e * 0.15f;
                    break;
                case "rizo":
                {
                    float u = (i % 30) / 30f, a = u * Tau * 2f + (i / 30) * Tau / 3f;
                    pos = Plano(a) * 0.5f + new Vector3(0f, p.Radio + u * p.Alto, 0f);
                    vel = Plano(a + Mathf.PI * 0.5f) * 0.8f + new Vector3(0f, 0.5f, 0f);
                    break;
                }
                case "gotea":
                    pos = new Vector3(e.x * 0.25f, p.Radio, e.z * 0.25f);
                    vel = new Vector3(e.x * 0.3f, 0f, e.z * 0.3f);
                    break;
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); break;
            }
        }
    }
}
