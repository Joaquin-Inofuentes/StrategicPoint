using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Brasas arrastradas de lado en capas. E: forma (perfil del viento), capas, chispas.
    // En el paso "bv_*": Lados = indice de capa, Alto = altura de la capa, Radio = largo del frente, Velocidad = viento.
    [FamiliaMil("brasas_viento", "Fuego, humo y brasas")]
    public sealed class Familia_BrasasViento : FamiliaFx
    {
        public override string Uso => "Brasas llevadas por el viento sobre un incendio o ruinas";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "bandas"), color = p.S("color", "brasa");
            int capas = p.N("capas", 3), cuenta = p.N("brasas", 180);
            for (int i = 0; i < capas; i++)
            {
                var b = Paso(TipoDePaso.Chorro, i % 2 == 0 ? "Raya" : "Brillo", i % 2 == 0 ? color : "fuegoclaro", cuenta / capas);
                b.Patron = "bv_" + forma; b.Lados = i; b.Alto = 0.3f + i * p.F("paso", 0.8f); b.Radio = p.F("frente", 2f);
                b.Velocidad = p.F("viento", 2f) * (1f + i * p.F("cizalla", 0.15f)); b.Abanico = p.F("amp", 0.6f);
                b.Tamano = i % 2 == 0 ? 0.08f : 0.11f; b.Vida = p.F("vida", 1.6f); b.Duracion = p.F("dur", 2f); b.Retardo = i * p.F("desfase", 0.1f);
                pasos.Add(b);
            }
            if (p.B("rescoldo")) pasos.Add(Sello("quemadura", "brasa", p.F("frente", 2f), 3f));
            if (p.B("humo"))
            {
                var h = Paso(TipoDePaso.Chorro, "Humo", "humo", 30);
                h.Patron = "linea"; h.Radio = p.F("frente", 2f) * 0.6f; h.Velocidad = 0.8f; h.Abanico = 0.3f; h.Tamano = 0.4f; h.Vida = 1.8f; h.Duracion = 1.8f;
                pasos.Add(h);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("bv_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = i / (float)n, v = p.Velocidad * azar.Entre(0.85f, 1.15f), r = p.Radio;
            var ruido = azar.EnEsfera();
            pos = new Vector3(-r + ruido.x * 0.4f, p.Alto + ruido.y * 0.12f, ruido.z * r * 0.35f);
            vel = new Vector3(v, ruido.y * 0.15f, ruido.z * 0.2f);
            switch (p.Patron)
            {
                case "bv_diagonal": vel.y += v * p.Abanico; break;
                case "bv_descenso": pos.y += r; vel.y -= v * p.Abanico; break;
                case "bv_ondas":
                {
                    float fase = u * Tau * 3f + p.Lados * 1.6f;
                    pos = new Vector3(-r + u * 2f * r, p.Alto + Mathf.Sin(fase) * p.Abanico, ruido.z * 0.2f);
                    vel = new Vector3(v, Mathf.Cos(fase) * p.Abanico, 0f);
                    break;
                }
                case "bv_remolino":
                {
                    float a = i * Aureo;
                    var centro = new Vector3((p.Lados % 2 == 0 ? -0.6f : 0.6f) * r, p.Alto, 0f);
                    pos = centro + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * p.Abanico;
                    vel = new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0f) * v * 0.5f + new Vector3(v * 0.2f, 0f, 0f);
                    break;
                }
                case "bv_rafagas":
                {
                    int q = i % 3;
                    pos = new Vector3(-r + q * r * 0.9f, p.Alto + q * p.Abanico, 0f) + ruido * 0.15f;
                    vel = new Vector3(v, ruido.y * 0.3f, 0f);
                    break;
                }
                case "bv_contrarias":
                    if (p.Lados % 2 == 1) { pos.x = -pos.x; vel.x = -vel.x; }
                    pos.z = (p.Lados % 2 == 0 ? -1f : 1f) * p.Abanico + ruido.z * 0.15f;
                    break;
                case "bv_abanico":
                {
                    float a = (u - 0.5f) * p.Abanico * Mathf.PI;
                    pos = new Vector3(-r, p.Alto * 0.3f, 0f); vel = new Vector3(Mathf.Cos(a) * v, p.Lados * 0.25f, Mathf.Sin(a) * v);
                    break;
                }
                case "bv_fuente":
                    pos = new Vector3(-r + ruido.x * 0.1f, 0.1f, ruido.z * 0.1f); vel = new Vector3(v * (0.3f + p.Lados * 0.35f), p.Abanico * (4f - p.Lados) * azar.Entre(0.6f, 1f), ruido.z * 0.3f);
                    break;
                case "bv_frente":
                    pos = new Vector3(-r * 0.5f + ruido.x * 0.15f, p.Alto, (u * 2f - 1f) * r); vel = new Vector3(v, ruido.y * 0.1f, 0f);
                    break;
                case "bv_cuna":
                {
                    float z = u * 2f - 1f;
                    pos = new Vector3(-Mathf.Abs(z) * r * p.Abanico, p.Alto, z * r); vel = new Vector3(v, 0.05f, 0f);
                    break;
                }
            }
        }
    }
}
