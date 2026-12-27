using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Cono ancho de postas y humo. Y es el eje del canon. E: dispersion, canones, postas, humoforma, golpes, malla, cartucho, taco, aliento.
    [FamiliaMil("boca_escopeta", "Bocas de fuego")]
    public sealed class Familia_BocaEscopeta : FamiliaFx
    {
        public override string Uso => "Disparo de escopeta: postas en cono y humareda";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 2f), ancho = p.F("ancho", 0.8f);
            int golpes = Mathf.Max(1, p.N("golpes", 1)), canones = Mathf.Max(1, p.N("canones", 1));
            for (int g = 0; g < golpes; g++)
            {
                float t = g * p.F("cadencia", 0.22f);
                for (int c = 0; c < canones; c++)
                {
                    float x = (c - (canones - 1) * 0.5f) * p.F("separacion", 0.5f);
                    var f = Paso(TipoDePaso.Chorro, "Fuego", "fuego", p.N("fuego", 18) / canones);
                    f.Forma = "cono"; f.Radio = largo * 0.5f; f.Alto = ancho * 0.6f; f.Giro = x; f.Velocidad = 2f; f.Tamano = 0.3f; f.Vida = 0.46f; f.Retardo = t;
                    pasos.Add(f);
                    if (p.N("postas", 12) > 0)
                    {
                        var s = Paso(TipoDePaso.Chorro, "Raya", p.S("color", "chispa"), p.N("postas", 12));
                        s.Forma = p.S("dispersion", "disco"); s.Radio = largo; s.Alto = ancho; s.Giro = x; s.Velocidad = largo * 3f; s.Tamano = 0.09f; s.Vida = 0.48f; s.Arrastre = 0.4f; s.Retardo = t;
                        pasos.Add(s);
                    }
                    var h = Paso(TipoDePaso.Chorro, "Humo", "humoclaro", p.N("humo", 16) / canones);
                    h.Forma = p.S("humoforma", "cono"); h.Radio = largo * p.F("humolargo", 0.7f); h.Alto = ancho; h.Giro = x; h.Velocidad = 0.9f; h.Tamano = 0.16f;
                    h.Vida = 0.55f; h.Retardo = t + 0.05f; h.Arrastre = 0.5f;
                    pasos.Add(h);
                }
            }
            if (p.Tiene("malla"))
            {
                var m = Malla(p.S("malla"), "fuegoclaro", ancho * 1.4f, 0.38f);
                m.Alto = largo * 0.6f;
                pasos.Add(m);
            }
            if (p.N("aliento") > 0)
            {
                var b = Paso(TipoDePaso.Chorro, "Chispa", "brasa", p.N("aliento"));
                b.Forma = "disco"; b.Radio = largo * 0.6f; b.Alto = ancho * 1.3f; b.Velocidad = largo * 2f; b.Tamano = 0.07f; b.Vida = 0.6f; b.Duracion = 0.3f;
                pasos.Add(b);
            }
            if (p.N("cartucho") > 0)
            {
                var k = Paso(TipoDePaso.Chorro, "Esquirla", "rojo", p.N("cartucho"));
                k.Forma = "cartucho"; k.Velocidad = 2.2f; k.Tamano = 0.12f; k.Vida = 0.5f; k.Retardo = 0.1f;
                pasos.Add(k);
            }
            if (p.B("taco")) pasos.Add(Fig("Anillo", "humoclaro", ancho * 1.2f, 0.45f));
            pasos.Add(Luz("fuego", 4f, 0.3f));
            pasos.Add(Sonido("disparo"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, L = p.Radio, W = p.Alto, a = i * Aureo;
            Vector3 punta;    // adonde llega la particula (relativo a la boca)
            float desde = 0.45f;
            switch (p.Forma)
            {
                case "disco": punta = Plano(a) * (W * Mathf.Sqrt(u)) + new Vector3(0f, L, 0f); break;
                case "aro": punta = Plano(u * Tau) * W + new Vector3(0f, L, 0f); break;
                case "doblearo": punta = Plano(u * Tau * 2f) * (W * (i % 2 == 0 ? 1f : 0.45f)) + new Vector3(0f, L * (i % 2 == 0 ? 0.75f : 1f), 0f); break;
                case "choke": punta = Plano(a) * (W * 0.25f * u) + new Vector3(0f, L * 1.5f, 0f); break;
                case "pico": punta = new Vector3((u * 2f - 1f) * W * 1.4f, L, 0f); break;
                case "vertical": punta = new Vector3(0f, L, (u * 2f - 1f) * W * 1.4f); break;
                case "cruz": punta = Plano((i % 4) * Tau / 4f) * (W * ((i / 4 + 1f) * 4f / n)) + new Vector3(0f, L, 0f); break;
                case "bala": punta = new Vector3(0f, L * 1.8f * u, 0f); desde = 1f; break;
                case "cono": punta = Plano(a) * (W * u * azar.U()) + new Vector3(0f, L * u, 0f); desde = 1f; break;
                case "nube": punta = azar.EnEsfera() * (W * 0.9f) + new Vector3(0f, L * 0.8f, 0f); desde = 1f; break;
                case "rosquilla": punta = Plano(u * Tau) * W + new Vector3(0f, L * 0.45f, 0f); desde = 1f; break;
                case "caida": punta = new Vector3(0f, L * u * 0.4f, -L * u); desde = 1f; break;
                case "lados": punta = new Vector3((i % 2 == 0 ? 1f : -1f) * W * 2f * u, L * 0.3f * u, 0f); desde = 1f; break;
                case "cartucho":
                    pos = new Vector3(0.05f, -0.2f, 0f);
                    vel = new Vector3(1f, -0.3f + azar.U() * 0.3f, -0.6f - azar.U() * 0.5f) * p.Velocidad;
                    return;
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); return;
            }
            var origen = new Vector3(p.Giro, 0f, 0f);
            pos = origen + punta * (desde * (p.Forma == "bala" ? 1f : azar.Entre(0.7f, 1f)));
            vel = punta.normalized * p.Velocidad;
        }
    }
}
