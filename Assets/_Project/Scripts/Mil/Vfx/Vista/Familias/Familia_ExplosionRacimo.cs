using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Submuniciones: salen en parabola desde la carga madre y revientan al caer. E: modo, cargas, estelas.
    [FamiliaMil("explosion_racimo", "Explosiones")]
    public sealed class Familia_ExplosionRacimo : FamiliaExplosiva
    {
        public override string Uso => "Municion de racimo: estallidos secundarios esparcidos";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "corola");
            int n = p.N("cargas", 6);
            float d = p.F("alcance", 3f), alto = p.F("alto", 1.5f), r = p.F("radio", 0.5f), vuelo = p.F("vuelo", 0.55f);
            float madre = modo == "lluvia" || modo == "racimo_alto" ? p.F("madre", 3.5f) : 0.2f;

            var centro = Nube(TipoDePaso.Bola, "Fuego", "fuegoclaro", 30, r * 0.3f, r * 2.5f, r * 0.6f, 0.4f);
            centro.Alto = 0f;
            pasos.Add(En(centro, V(0f, madre, 0f)));

            for (int i = 0; i < n; i++)
            {
                float u = n <= 1 ? 0f : i / (float)(n - 1), t = 0f, h = alto;
                Vector3 fin;
                switch (modo)
                {
                    case "abanico": fin = Plano((u - 0.5f) * 1.7f) * d * 1.3f; t = u * 0.1f; break;
                    case "hilera": fin = V(d * (0.35f + i * 0.45f), 0f, 0f); h = alto * (0.5f + i * 0.25f); t = i * 0.14f; break;
                    case "doblearo": fin = Plano(i * Tau / n) * d * (i % 2 == 0 ? 0.45f : 1.2f); h = i % 2 == 0 ? alto * 2f : alto * 0.6f; t = i % 2 * 0.3f; break;
                    case "espiral": fin = Plano(i * Tau / n * 2f) * d * (0.3f + u); t = i * 0.11f; break;
                    case "lluvia": fin = Plano(i * Aureo) * d * Mathf.Sqrt((i + 0.5f) / n); h = 0f; t = u * 0.5f; break;
                    case "rebote": fin = V(d * (0.5f + i * (0.9f - i * 0.08f)), 0f, 0f); h = alto * 1.8f / (1f + i * 0.8f); t = i * 0.25f; break;
                    case "dosalas": { int lado = i % 2 == 0 ? 1 : -1; fin = V((i / 2 - 1f) * d * 0.55f, 0f, lado * d); t = (i / 2) * 0.18f; break; }
                    case "racimo_alto": fin = Plano(i * Tau / n) * d + V(0f, madre * 0.45f, 0f); h = 0.3f; t = 0f; break;
                    case "surtidor": fin = Plano(i * Tau / n) * d * 0.35f; h = alto * 2.6f; t = u * 0.25f; break;
                    default: fin = Plano(i * Tau / n) * d; break;    // corola
                }
                float llega = t + vuelo;
                if (p.B("estelas"))
                {
                    var c = Cinta("tiro", "brasa", d, vuelo * 0.8f);
                    c.Alto = madre; c.Subida = modo == "rebote" && i > 0 ? h * 0.6f : h; c.Retardo = t; c.Duracion = vuelo; c.Tamano = 0.07f;
                    var s = En(c, fin);
                    pasos.Add(s);
                }
                pasos.Add(En(Nube(TipoDePaso.Bola, "Fuego", "fuego", 140 / n, r * 0.2f, r * 2.2f, r * 0.6f, 0.75f, llega), fin));
                var humo = Nube(TipoDePaso.Bola, "Humo", "humo", 60 / n, r * 0.3f, r * 0.6f, r * 0.6f, 0.9f, llega + 0.08f);
                humo.Subida = 0.5f;
                pasos.Add(En(humo, fin));
                var chispas = Nube(TipoDePaso.Bola, "Chispa", "chispa", 80 / n, 0.05f, r * 6f, 0.06f, 0.4f, llega);
                chispas.Subida = 1.5f;
                pasos.Add(En(chispas, fin));
                if (p.B("sellos") && fin.y <= 0.01f) pasos.Add(En(Tras(Sello("crater", "hollin", r * 1.8f, 2f), llega), fin));
                if (p.B("ondas")) pasos.Add(En(Tras(Fig("Anillo", "fuegoclaro", r * 1.8f, 0.3f), llega), fin));
                if (i % 3 == 0) pasos.Add(Sonido("explosion", llega));
            }
            pasos.Add(Luz("fuego", d * 2f, 0.4f));
        }
    }
}
