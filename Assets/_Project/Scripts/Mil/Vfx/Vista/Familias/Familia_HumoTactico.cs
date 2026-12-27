using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Nube de cobertura con forma. E: forma, capas (pisos). Las posiciones salen del patron "ht_<forma>".
    // En el paso: Radio = medida principal, Alto = altura, Lados = pisos.
    [FamiliaMil("humo_tactico", "Fuego, humo y brasas")]
    public sealed class Familia_HumoTactico : FamiliaFx
    {
        public override string Uso => "Cortina de cobertura: tapa la linea de vision con una forma definida";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "domo"), color = p.S("color", "humoclaro");
            float r = p.F("radio", 2f), alto = p.F("alto", 1.5f), dur = p.F("despliegue", 0.8f);
            var nube = Paso(TipoDePaso.Chorro, "Humo", color, p.N("humo", 160));
            nube.Patron = "ht_" + forma; nube.Radio = r; nube.Alto = alto; nube.Lados = p.N("pisos", 3); nube.Tamano = p.F("tam", 0.45f);
            nube.Velocidad = 0.08f; nube.Vida = p.F("vida", 4f); nube.Duracion = dur; nube.Pulsos = p.N("pulsos", 8); nube.Arrastre = 0.3f;
            pasos.Add(nube);
            // Grumos en sombra (y cresta clara si la nube es oscura): la nube gana volumen y deja de ser una mancha lisa.
            bool oscura = color == "humo";
            for (int s = 0; s < 2; s++)
            {
                var g = Paso(TipoDePaso.Chorro, "Humo", oscura ? (s == 0 ? "hollin" : "humoclaro") : "gris", nube.Cuenta / (s == 0 ? 5 : 9));
                g.Patron = nube.Patron; g.Radio = r; g.Alto = s == 0 ? alto * 0.35f : alto * 1.1f; g.Lados = nube.Lados; g.Tamano = nube.Tamano * (s == 0 ? 0.75f : 0.6f);
                g.Velocidad = 0.15f; g.Vida = nube.Vida; g.Duracion = dur; g.Pulsos = nube.Pulsos; g.Arrastre = 0.3f;
                pasos.Add(g);
            }
            for (int i = 0; i < p.N("botes", 1); i++)
            {
                var b = Malla("tubo", "metal", 0.18f, 1.5f);
                b.Alto = 0.3f; b.Retardo = i * 0.1f;
                pasos.Add(b);
            }
            if (p.B("marca")) pasos.Add(Sello("aro_suelo", color, r * 2f, dur + 2f));
            pasos.Add(Sonido("siseo"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("ht_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int pisos = Mathf.Max(1, p.Lados), piso = i % pisos, j = i / pisos, m = Mathf.Max(1, n / pisos);
            float u = (j + 0.5f) / m, h = pisos <= 1 ? 0.15f : piso / (float)(pisos - 1) * p.Alto + 0.15f, r = p.Radio;
            var ruido = azar.EnEsfera();
            switch (p.Patron)
            {
                case "ht_domo":
                {
                    float y = (i + 0.5f) / n, rr = Mathf.Sqrt(1f - y * y);
                    pos = Plano(i * Aureo) * (rr * r) + new Vector3(0f, y * p.Alto, 0f);
                    break;
                }
                case "ht_muro": pos = new Vector3((u * 2f - 1f) * r, h, 0f); break;
                case "ht_anillo": pos = Plano(u * Tau + piso * 0.3f) * r + new Vector3(0f, h, 0f); break;
                case "ht_ele": pos = u < 0.5f ? new Vector3(-r + u * 4f * r, h, -r * 0.5f) : new Vector3(r, h, -r * 0.5f + (u - 0.5f) * 4f * r); break;
                case "ht_uve": pos = new Vector3((u * 2f - 1f) * r, h, Mathf.Abs(u * 2f - 1f) * r * 1.2f - r * 0.6f); break;
                case "ht_tunel": pos = new Vector3(((i / pisos) % 2 == 0 ? 0.55f : -0.55f) * r, h, (u * 2f - 1f) * r * 1.3f); break;
                case "ht_cruz": pos = j % 2 == 0 ? new Vector3((u * 2f - 1f) * r, h, 0f) : new Vector3(0f, h, (u * 2f - 1f) * r); break;
                case "ht_herradura": pos = Plano(u * Tau * 0.65f + Tau * 0.175f - Mathf.PI * 0.5f) * r + new Vector3(0f, h, 0f); break;
                case "ht_escalon":
                {
                    int t = Mathf.Min(2, (int)(u * 3f));
                    pos = new Vector3((u * 2f - 1f) * r, (piso + 0.3f) / pisos * p.Alto * (t + 1) / 3f, (t - 1) * r * 0.45f);
                    break;
                }
                case "ht_pilares":
                {
                    int q = j % 4;
                    pos = Plano(q * Tau / 4f + Tau / 8f) * r + new Vector3(0f, (j / 4 * pisos + piso + 0.5f) / Mathf.Max(1, n / 4) * p.Alto, 0f);
                    break;
                }
                default: pos = Plano(i * Aureo) * (r * Mathf.Sqrt((i + 0.5f) / n)) + new Vector3(0f, 0.2f + ruido.y * 0.15f, 0f); break;    // alfombra
            }
            pos += ruido * 0.12f;
            vel = ruido * p.Velocidad;
        }
    }
}
