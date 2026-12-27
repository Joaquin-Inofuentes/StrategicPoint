using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Vortice vegetal: hojas que nacen sobre una superficie de giro, cintas de viento y polen.
    // E: forma, vueltas, cintas, malla, polen, suelo.
    [FamiliaMil("remolino_de_hojas", "Habilidades de area")]
    public sealed class Familia_RemolinoDeHojas : FamiliaFx
    {
        public override string Uso => "Habilidad de area: torbellino de hojas que envuelve y empuja";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), alto = p.F("alto", 3f), dur = p.F("dura", 1.4f);
            string forma = p.S("forma", "cilindro");

            var h = Paso(TipoDePaso.Espiral, "Hoja", p.S("color", "hoja"), p.N("hojas", 140));
            h.Forma = forma; h.Radio = r; h.Alto = alto; h.Lados = p.N("vueltas", 3); h.Velocidad = p.F("giro", 2.5f); h.Tamano = 0.2f;
            h.Vida = 0.8f; h.Duracion = dur; h.Gravedad = -0.06f;
            pasos.Add(h);
            if (p.N("cintas") > 0)
            {
                var c = Cinta(forma, "verde", r, dur + 0.3f, p.N("cintas"));
                c.Alto = alto; c.Lados = p.N("vueltas", 3); c.Tamano = 0.09f;
                pasos.Add(c);
            }
            if (p.N("polen") > 0)
            {
                var k = Paso(TipoDePaso.Espiral, "Brillo", "polen", p.N("polen"));
                k.Forma = forma; k.Radio = r * 0.6f; k.Alto = alto * 1.15f; k.Lados = p.N("vueltas", 3); k.Velocidad = 1f; k.Tamano = 0.1f; k.Vida = 0.7f; k.Duracion = dur;
                pasos.Add(k);
            }
            string malla = p.S("malla", "no");
            if (malla != "no") { var m = Malla(malla, "vida", r * 1.6f, dur); m.Alto = alto * 0.8f; pasos.Add(m); }
            string suelo = p.S("suelo", "no");
            if (suelo != "no") pasos.Add(Sello(suelo, "hoja", r * 2f, dur + 0.5f));
            pasos.Add(Sonido("viento"));
        }

        // Punto del vortice en radio 1 y altura 1: u = avance, k = brazo.
        static Vector3 Vortice(string forma, int k, int brazos, float u, float vueltas)
        {
            float a = u * Tau * vueltas + k * Tau / Mathf.Max(1, brazos);
            switch (forma)
            {
                case "embudo": return Plano(a) * (0.12f + 0.95f * u * u) + new Vector3(0f, u, 0f);
                case "campana": return Plano(a) * (1.15f - 1.05f * u) + new Vector3(0f, u * u, 0f);
                case "reloj": return Plano(a) * (0.12f + Mathf.Abs(u - 0.5f) * 1.8f) + new Vector3(0f, u, 0f);
                case "esfera": return Plano(a) * Mathf.Sin(u * Mathf.PI) + new Vector3(0f, 0.5f - 0.5f * Mathf.Cos(u * Mathf.PI), 0f);
                case "galaxia": return Plano(u * Tau * 0.9f + k * Tau / 3f) * (0.1f + 1.3f * u) + new Vector3(0f, 0.12f, 0f);
                case "dona": return Plano(u * Tau + k * Tau / Mathf.Max(1, brazos)) * (1f + 0.3f * Mathf.Cos(a * 4f)) + new Vector3(0f, 0.25f + 0.18f * Mathf.Sin(a * 4f), 0f);
                case "gemelos": return new Vector3((k & 1) == 0 ? 1f : -1f, 0f, 0f) + Plano(a) * (0.15f + 0.35f * u) + new Vector3(0f, u, 0f);
                case "inclinado": return Plano(a) * 0.4f + new Vector3(u * 1.6f - 0.8f, u * 0.8f, 0f);
                case "avance": return new Vector3(u * 3f - 1.5f, 0.35f + 0.35f * Mathf.Sin(a), 0.35f * Mathf.Cos(a));
                case "anillos": return Plano(a) * (k % 3 == 1 ? 1.15f : 0.55f) + new Vector3(0f, (k % 3) * 0.5f, 0f);
                default: return Plano(a) * 0.7f + new Vector3(0f, u, 0f);
            }
        }

        static Vector3 Escalar(Vector3 v, float r, float alto) => new Vector3(v.x * r, v.y * alto, v.z * r);

        protected override Vector3 Camino(PasoFx p, int copia, float t) => Escalar(Vortice(p.Forma, copia, p.Cuenta, t, p.Lados), p.Radio, p.Alto);

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = azar.U();
            int brazos = p.Forma == "anillos" ? 3 : 2;
            pos = Escalar(Vortice(p.Forma, i % brazos, brazos, u, p.Lados), p.Radio, p.Alto) + azar.EnEsfera() * 0.15f;
            var sig = Escalar(Vortice(p.Forma, i % brazos, brazos, Mathf.Min(1f, u + 0.02f), p.Lados), p.Radio, p.Alto);
            var ant = Escalar(Vortice(p.Forma, i % brazos, brazos, Mathf.Max(0f, u - 0.02f), p.Lados), p.Radio, p.Alto);
            vel = (sig - ant).normalized * p.Velocidad * azar.Entre(0.6f, 1.1f);
        }
    }
}
