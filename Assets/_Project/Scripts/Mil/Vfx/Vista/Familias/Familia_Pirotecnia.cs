using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Fuegos artificiales: ascenso y estallido en figura. E: forma (figura), estrellas, cohetes.
    // En el paso "pi_*": Alto = altura del estallido, Radio = desplazamiento lateral, Velocidad = apertura.
    [FamiliaMil("pirotecnia", "Fuego, humo y brasas")]
    public sealed class Familia_Pirotecnia : FamiliaFx
    {
        public override string Uso => "Fuegos artificiales: celebracion de victoria o senal festiva";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "peonia"), color = p.S("color", "oro");
            int cohetes = p.N("cohetes", 1);
            float alto = p.F("alto", 4f), subida = p.F("ascenso", 0.6f);
            for (int i = 0; i < cohetes; i++)
            {
                float x = cohetes == 1 ? 0f : (i / (float)(cohetes - 1) * 2f - 1f) * p.F("sep", 2f);
                float h = alto * (1f + (i % 2) * p.F("desnivel"));
                float t0 = i * p.F("desfase", 0.25f);
                var estela = Cinta("vertical", "chispa", x, subida + 0.25f);
                estela.Patron = "pi_estela"; estela.Alto = h; estela.Duracion = subida; estela.Retardo = t0; estela.Tamano = 0.07f;
                pasos.Add(estela);
                var e = Paso(TipoDePaso.Bola, forma == "sauce" || forma == "palmera" ? "Raya" : "Estrella", color, p.N("estrellas", 80) / cohetes);
                e.Patron = "pi_" + forma; e.Radio = x; e.Alto = h; e.Velocidad = p.F("apertura", 3f); e.Lados = p.N("puntas", 5);
                e.Tamano = p.F("tam", 0.14f); e.Vida = p.F("vida", 1.4f); e.Arrastre = p.F("freno", 0.25f); e.Gravedad = p.F("peso", 0.05f); e.Retardo = t0 + subida;
                pasos.Add(e);
            }
            var destello = Paso(TipoDePaso.Chorro, "Brillo", "blanco", 1);
            destello.Patron = "pi_destello"; destello.Radio = 0f; destello.Alto = alto; destello.Velocidad = 0f; destello.Tamano = 0.8f; destello.Vida = 0.15f; destello.Retardo = subida;
            pasos.Add(destello);
            pasos.Add(Luz(color, alto * 2f, 0.5f, subida));
            pasos.Add(Sonido("cohete"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Patron == "pi_estela") return new Vector3(p.Radio * t, p.Alto * t, 0f);
            return base.Camino(p, copia, t);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("pi_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = i / (float)Mathf.Max(1, n), a = u * Tau, v = p.Velocidad;
            pos = new Vector3(p.Radio, p.Alto, 0f);
            float y = 1f - 2f * (i + 0.5f) / n, rr = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
            var esfera = Plano(i * Aureo) * rr + new Vector3(0f, y, 0f);
            var frente = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            switch (p.Patron)
            {
                case "pi_peonia": vel = esfera * v; break;
                case "pi_aro": vel = frente * v; break;
                case "pi_saturno": vel = i % 2 == 0 ? esfera * (v * 0.4f) : new Vector3(Mathf.Cos(a * 2f), Mathf.Cos(a * 2f) * 0.35f, Mathf.Sin(a * 2f)) * v; break;
                case "pi_corazon":
                {
                    float s = Mathf.Sin(a);
                    vel = new Vector3(16f * s * s * s, 13f * Mathf.Cos(a) - 5f * Mathf.Cos(2f * a) - 2f * Mathf.Cos(3f * a) - Mathf.Cos(4f * a), 0f) * (v / 15f);
                    break;
                }
                case "pi_estrella":
                {
                    int s = Mathf.Max(3, p.Lados) * 2;
                    float t = u * s; int c = (int)t; t -= c;
                    float a0 = c * Tau / s, a1 = (c + 1) * Tau / s, r0 = (c & 1) == 0 ? 1f : 0.4f, r1 = (c & 1) == 0 ? 0.4f : 1f;
                    vel = Vector3.Lerp(new Vector3(Mathf.Sin(a0), Mathf.Cos(a0), 0f) * r0, new Vector3(Mathf.Sin(a1), Mathf.Cos(a1), 0f) * r1, t) * v;
                    break;
                }
                case "pi_sauce": vel = esfera * (v * 0.55f) + new Vector3(0f, v * 0.45f, 0f); break;
                case "pi_palmera":
                {
                    int s = Mathf.Max(3, p.Lados), k = i % s;
                    float f = (i / s + 1f) / Mathf.Max(1, n / s);
                    vel = (Plano(k * Tau / s) + new Vector3(0f, 0.7f, 0f)) * (v * f);
                    break;
                }
                case "pi_espiral":
                {
                    int s = Mathf.Max(2, p.Lados), k = i % s;
                    float f = (i / s + 1f) / Mathf.Max(1, n / s), b = k * Tau / s + f * Mathf.PI * 1.3f;
                    vel = new Vector3(Mathf.Cos(b), Mathf.Sin(b) * 0.3f, Mathf.Sin(b)) * (v * f);
                    break;
                }
                case "pi_cruz":
                {
                    int s = Mathf.Max(2, p.Lados), k = i % s;
                    float f = (i / s + 1f) / Mathf.Max(1, n / s), b = k * Tau / s + Tau / (2f * s);
                    vel = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * (v * f);
                    break;
                }
                case "pi_cascada": pos.x += (u * 2f - 1f) * v; vel = new Vector3(0f, -v * 0.4f * azar.Entre(0.2f, 1f), 0f); break;
                case "pi_racimo":
                {
                    int k = i % 5;
                    var c = k == 4 ? Vector3.zero : new Vector3(Mathf.Cos(k * Tau / 4f), Mathf.Sin(k * Tau / 4f), 0f) * (v * 1.1f);
                    pos += c; vel = esfera * (v * 0.22f);
                    break;
                }
                default: vel = Vector3.zero; break;    // destello
            }
        }
    }
}
