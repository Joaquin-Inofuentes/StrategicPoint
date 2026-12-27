using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Metralla en estrella de N puntas. E: puntas, modo, puas (cintas), humo, rebote, onda, sello.
    [FamiliaMil("explosion_fragmentacion", "Explosiones")]
    public sealed class Familia_ExplosionFragmentacion : FamiliaFx
    {
        public override string Uso => "Granada o proyectil de fragmentacion: metralla en estrella";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), v = p.F("vel", 9f);
            int puntas = p.N("puntas", 6);
            string modo = p.S("modo", "plana");

            var nucleo = Paso(TipoDePaso.Bola, "Fuego", "fuegoclaro", 10);
            nucleo.Radio = 0.15f; nucleo.Velocidad = 1.2f; nucleo.Tamano = r * 0.22f; nucleo.Vida = 0.2f;
            pasos.Add(nucleo);

            var rayas = Paso(TipoDePaso.Bola, "Raya", p.S("color", "chispa"), puntas * p.N("largo", 12));
            rayas.Forma = modo; rayas.Lados = puntas; rayas.Radio = r * 0.5f; rayas.Velocidad = v; rayas.Tamano = 0.09f; rayas.Vida = 0.55f; rayas.Arrastre = 0.45f;
            pasos.Add(rayas);

            var frag = Paso(TipoDePaso.Bola, "Esquirla", "metal", puntas * 3);
            frag.Forma = modo; frag.Lados = puntas; frag.Radio = r * 0.3f; frag.Velocidad = v * 0.7f; frag.Tamano = 0.12f; frag.Vida = 1.1f; frag.Arrastre = 0.15f;
            pasos.Add(frag);

            if (p.B("puas"))
            {
                var c = Cinta("pua_" + modo, "chispa", r * 1.3f, 0.35f, Mathf.Min(12, puntas));
                c.Lados = puntas; c.Tamano = 0.06f;
                pasos.Add(c);
            }
            if (p.N("rebote") > 0)
            {
                var b = Paso(TipoDePaso.Bola, "Chispa", "brasa", puntas * p.N("rebote"));
                b.Forma = "rebote"; b.Lados = puntas; b.Radio = r; b.Velocidad = v * 0.3f; b.Tamano = 0.07f; b.Vida = 0.5f; b.Retardo = 0.22f;
                pasos.Add(b);
            }
            var humo = Paso(TipoDePaso.Bola, "Humo", "humo", p.N("humo", 10));
            humo.Patron = p.S("patronhumo", "esfera"); humo.Lados = puntas; humo.Radio = r * p.F("humor", 0.2f); humo.Alto = 0.2f; humo.Velocidad = 0.6f;
            humo.Tamano = r * 0.22f; humo.Vida = 1.2f; humo.Retardo = 0.05f;
            pasos.Add(humo);
            if (p.B("onda")) pasos.Add(Fig("Anillo", "polvo", r * 1.5f, 0.35f));
            if (p.Tiene("sello")) pasos.Add(Sello(p.S("sello"), "hollin", r * 1.3f, 1.5f));
            pasos.Add(Luz("fuegoclaro", r * 2.5f, 0.2f));
            pasos.Add(Sonido("explosion"));
        }

        // Direccion del brazo k de s segun el modo, y su largo relativo.
        static Vector3 Brazo(string modo, int k, int s, out float largo)
        {
            float a = k * Tau / s;
            largo = 1f;
            switch (modo)
            {
                case "doble": largo = (k & 1) == 0 ? 1f : 0.45f; return (Plano(a) + new Vector3(0f, (k & 1) == 0 ? 0.1f : 0.9f, 0f)).normalized;
                case "cupula":
                {
                    float y = (k + 0.5f) / s;
                    return Plano(k * Aureo) * Mathf.Sqrt(1f - y * y) + new Vector3(0f, y, 0f);
                }
                case "esfera":
                {
                    float y = 1f - 2f * (k + 0.5f) / s;
                    return Plano(k * Aureo) * Mathf.Sqrt(1f - y * y) + new Vector3(0f, y, 0f);
                }
                case "vertical": return new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                case "cono": return (Plano(a) * 0.55f + new Vector3(0f, 1f, 0f)).normalized;
                case "lateral": return Plano((k / (float)Mathf.Max(1, s - 1) - 0.5f) * 1.9f) + new Vector3(0f, 0.25f, 0f);
                case "corona": return (Plano(a) + new Vector3(0f, 0.75f, 0f)).normalized;
                default: return (Plano(a) + new Vector3(0f, 0.08f, 0f)).normalized;
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Tipo != TipoDePaso.Bola || string.IsNullOrEmpty(p.Forma)) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int s = Mathf.Max(3, p.Lados), k = i % s;
            float frac = (i / s + 1f) / Mathf.Max(1, n / s);
            if (p.Forma == "rebote")
            {
                // segunda tanda que salta desde la punta de cada brazo
                pos = Plano(k * Tau / s) * p.Radio;
                vel = (azar.EnEsfera().normalized * 0.6f + new Vector3(0f, 1f, 0f)) * p.Velocidad;
                return;
            }
            var d = Brazo(p.Forma, k, s, out float largo);
            if (p.Forma == "torcida") d = Plano(k * Tau / s + frac * 1.8f) + new Vector3(0f, frac * 0.9f, 0f);
            pos = d * (p.Radio * frac * largo);
            vel = (d + azar.EnEsfera() * 0.025f) * (p.Velocidad * largo * (0.2f + 0.8f * frac));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (!p.Forma.StartsWith("pua_")) return base.Camino(p, copia, t);
            var modo = p.Forma.Substring(4);
            var d = Brazo(modo, copia, Mathf.Max(3, p.Lados), out float largo);
            if (modo == "torcida") d = Plano(copia * Tau / p.Cuenta + t * 1.8f) + new Vector3(0f, t * 0.9f, 0f);
            return d * (p.Radio * largo * (0.15f + 0.85f * t));
        }
    }
}
