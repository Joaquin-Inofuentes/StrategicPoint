using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Bote que rocia humo por sus venteos. E: forma (coreografia), venteos, pulsos.
    // En el paso "gh_*": Lados = venteos, Velocidad = fuerza del chorro, Alto = elevacion del chorro, Radio = recorrido del bote.
    [FamiliaMil("granada_humo", "Fuego, humo y brasas")]
    public sealed class Familia_GranadaHumo : FamiliaFx
    {
        public override string Uso => "Granada fumigena que descarga por varios venteos";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "radial"), color = p.S("color", "humoclaro");
            float dur = p.F("dur", 1.8f);
            var h = Paso(TipoDePaso.Chorro, "Humo", color, p.N("humo", 150));
            h.Patron = "gh_" + forma; h.Lados = p.N("venteos", 3); h.Velocidad = p.F("fuerza", 5f); h.Alto = p.F("elev", 0.1f);
            h.Radio = p.F("recorrido", 0f); h.Giro = p.F("giro"); h.Arrastre = p.F("freno", 0.35f); h.Tamano = p.F("tam", 0.22f);
            h.Vida = p.F("vida", 2f); h.Duracion = dur; h.Pulsos = p.N("pulsos", 1);
            pasos.Add(h);
            var bote = Malla("tubo", "metal", 0.16f, dur);
            bote.Alto = 0.35f;
            pasos.Add(bote);
            var chispa = Paso(TipoDePaso.Chorro, "Chispa", "chispa", 8);
            chispa.Velocidad = 2f; chispa.Abanico = 0.8f; chispa.Tamano = 0.04f; chispa.Vida = 0.3f;
            pasos.Add(chispa);
            pasos.Add(Sonido("siseo"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("gh_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int s = Mathf.Max(1, p.Lados), k = i % s;
            float u = i / (float)n, v = p.Velocidad * azar.Entre(0.45f, 1.1f), a = (k / (float)s + p.Giro) * Tau, elev = p.Alto;
            pos = new Vector3(0f, 0.15f, 0f);
            switch (p.Patron)
            {
                case "gh_giro": a += u * Tau * 1.25f; v = p.Velocidad; break;
                case "gh_alterno": { int q = Mathf.Min(p.Pulsos - 1, i * p.Pulsos / n); a = (q * 0.25f + (k / (float)s) + p.Giro) * Tau; break; }
                case "gh_saltos":
                {
                    int q = Mathf.Min(2, (int)(u * 3f));
                    pos.x = (q - 1) * p.Radio; pos.z = (q == 1 ? 0.5f : 0f) * p.Radio;
                    break;
                }
                case "gh_rodando": pos.x = (u * 2f - 1f) * p.Radio; a = (k % 2 == 0 ? 0.25f : 0.75f) * Tau; break;
                case "gh_lateral": a = p.Giro * Tau + (k - (s - 1) * 0.5f) * 0.25f; break;
                case "gh_geiser":
                    if (k == 0) { elev = 30f; v = p.Velocidad * 1.3f * azar.Entre(0.5f, 1f); }
                    break;
                case "gh_escalera": elev = k * p.Alto; break;
                case "gh_vertical": pos.y = 0.15f + k * p.Radio; a += k * 0.9f; break;
            }
            var ruido = azar.EnEsfera() * 0.12f;
            vel = (Plano(a) + new Vector3(0f, elev, 0f) + ruido).normalized * v;
        }
    }
}
