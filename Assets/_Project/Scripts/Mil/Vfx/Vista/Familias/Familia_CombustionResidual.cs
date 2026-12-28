using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Charco que sigue ardiendo con lenguas pequenas. E: forma (disposicion de las lenguas), lenguas, pulsos.
    // En el paso "cr_*": Lados = lenguas, Radio = tamano del charco, Alto = altura relativa, Velocidad = tiro.
    [FamiliaMil("combustion_residual", "Fuego, humo y brasas")]
    public sealed class Familia_CombustionResidual : FamiliaFx
    {
        public override string Uso => "Resto de combustible ardiendo en el suelo tras una explosion o un molotov";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "charco");
            float r = p.F("radio", 1.2f), dur = p.F("dur", 3f);
            var f = Paso(TipoDePaso.Chorro, "Fuego", p.S("color", "fuego"), p.N("fuego", 150));
            f.Patron = "cr_" + forma; f.Lados = p.N("lenguas", 7); f.Radio = r; f.Alto = p.F("desnivel", 0f); f.Velocidad = p.F("tiro", 0.8f);
            f.Tamano = p.F("tam", 0.16f); f.Vida = p.F("vida", 0.55f); f.Duracion = dur; f.Pulsos = p.N("pulsos", 1);
            pasos.Add(f);
            if (p.N("humo") > 0)
            {
                var h = Paso(TipoDePaso.Chorro, "Humo", "humo", p.N("humo"));
                h.Patron = "cr_" + forma; h.Lados = p.N("lenguas", 7); h.Radio = r; h.Velocidad = 1.2f; h.Tamano = 0.3f; h.Vida = 1.6f; h.Duracion = dur; h.Retardo = 0.2f;
                pasos.Add(h);
            }
            var s = Sello("charco", "brasa", r * p.F("mancha", 1.6f), dur + 0.5f, p.N("manchas", 1));
            s.Patron = "linea"; s.Radio = r * 0.7f;
            pasos.Add(s);
            if (p.B("aro")) pasos.Add(Fig("Anillo", "brasa", r * 1.2f, 0.6f));
            pasos.Add(Luz("fuego", r * 3f, dur));
            pasos.Add(Sonido("crepitar"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("cr_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int s = Mathf.Max(1, p.Lados), k = i % s;
            float w = s <= 1 ? 0f : k / (float)(s - 1), uk = k / (float)s, r = p.Radio, alza = 1f;
            var c = Vector3.zero;
            switch (p.Patron)
            {
                case "cr_charco": c = Plano(k * Aureo) * (r * Mathf.Sqrt((k + 0.5f) / s)); break;
                case "cr_borde": c = Plano(uk * Tau) * r; break;
                case "cr_reguero": c = new Vector3((w * 2f - 1f) * r, 0f, Mathf.Sin(w * 7f) * r * 0.15f); alza = 1f + (1f - w) * p.Alto; break;
                case "cr_gemelos": c = new Vector3((k % 2 == 0 ? -0.8f : 0.8f) * r, 0f, 0f) + Plano(k * Aureo) * r * 0.25f; alza = k % 2 == 0 ? 1f + p.Alto : 1f; break;
                case "cr_medialuna": c = Plano(w * Mathf.PI) * r; alza = 1f + Mathf.Sin(w * Mathf.PI) * p.Alto; break;
                case "cr_brazos": c = Plano((k % 3) * Tau / 3f) * (r * (k / 3 + 1f) / ((s + 2) / 3)); break;
                case "cr_central": c = k == 0 ? Vector3.zero : Plano(uk * Tau) * r; alza = k == 0 ? 1f + p.Alto : 0.6f; if (i % 3 == 0) { c = Vector3.zero; alza = 1f + p.Alto; } break;
                case "cr_hileras": c = new Vector3(((k / 2) / (float)Mathf.Max(1, s / 2 - 1) * 2f - 1f) * r, 0f, (k % 2 == 0 ? -0.6f : 0.6f) * r); break;
                case "cr_caracol": c = Plano(w * Tau * 1.6f) * (r * (0.15f + 0.85f * w)); alza = 1f + w * p.Alto; break;
                case "cr_recorre": { float u = i / (float)n; c = new Vector3((u * 2f - 1f) * r, 0f, 0f) + Plano(k * Aureo) * r * 0.15f; alza = 1f + p.Alto * u; break; }
            }
            var ruido = azar.EnEsfera();
            pos = c + new Vector3(ruido.x, 0f, ruido.z) * (r * 0.06f);
            vel = new Vector3(-ruido.x * 0.12f, p.Velocidad * alza * azar.Entre(0.6f, 1.15f), -ruido.z * 0.12f);
        }
    }
}
