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
            if (forma == "fuente" || forma == "candelas" || forma == "rueda") { EnTierra(p, pasos, forma, color); return; }
            int cohetes = p.N("cohetes", 1);
            float alto = p.F("alto", 4f), subida = p.F("ascenso", 0.6f);
            for (int i = 0; i < cohetes; i++)
            {
                float x = cohetes == 1 ? 0f : (i / (float)(cohetes - 1) * 2f - 1f) * p.F("sep", 2f);
                float h = alto * (1f + (i % 2) * p.F("desnivel"));
                float t0 = i * p.F("desfase", 0.25f);
                var estela = Cinta("vertical", "chispa", x, subida + 0.25f);
                estela.Patron = "pi_estela"; estela.Alto = h; estela.Duracion = subida; estela.Retardo = t0; estela.Tamano = 0.1f;
                pasos.Add(estela);
                var e = Paso(TipoDePaso.Bola, forma == "sauce" || forma == "palmera" ? "Raya" : "Estrella", color, p.N("estrellas", 90) / cohetes);
                e.Patron = "pi_" + forma; e.Radio = x; e.Alto = h; e.Velocidad = p.F("apertura", 3f) * 1.6f; e.Lados = p.N("puntas", 5);
                e.Tamano = p.F("tam", 0.24f); e.Vida = p.F("vida", 1.4f); e.Arrastre = p.F("freno", 0.25f); e.Gravedad = p.F("peso", 0.05f); e.Retardo = t0 + subida;
                pasos.Add(e);
            }
            var destello = Paso(TipoDePaso.Chorro, "Brillo", "blanco", 1);
            destello.Patron = "pi_destello"; destello.Radio = 0f; destello.Alto = alto; destello.Velocidad = 0f; destello.Tamano = 0.8f; destello.Vida = 0.15f; destello.Retardo = subida;
            pasos.Add(destello);
            pasos.Add(Luz(color, alto * 2f, 0.5f, subida));
            pasos.Add(Sonido("cohete"));
        }

        // Pirotecnia de suelo: no sube ningun cohete, se quema donde esta.
        static void EnTierra(ParamsFx p, List<PasoFx> pasos, string forma, string color)
        {
            float alto = p.F("alto", 2f), v = p.F("apertura", 5f), dur = p.F("dur", 1.4f);
            if (forma == "fuente")
            {
                var f = Paso(TipoDePaso.Chorro, "Raya", color, 260);
                f.Patron = "pi_fuente"; f.Alto = 0.3f; f.Velocidad = v; f.Tamano = 0.12f; f.Vida = 1f; f.Gravedad = 0.8f; f.Duracion = dur;
                pasos.Add(f);
                var tubo = Malla("cono", "hollin", 0.5f, dur + 0.5f); tubo.Alto = 0.45f;
                pasos.Add(tubo);
            }
            else if (forma == "candelas")
            {
                int n = p.N("bocas", 5);
                for (int i = 0; i < n; i++)
                {
                    float a = (i / (float)(n - 1) * 2f - 1f) * 0.9f, t0 = i * 0.14f;
                    var c = Paso(TipoDePaso.Chorro, "Estrella", i % 2 == 0 ? color : "blanco", 45);
                    c.Patron = "pi_candela"; c.Giro = a; c.Velocidad = v * 1.3f; c.Tamano = 0.3f; c.Vida = 0.55f; c.Duracion = 0.7f; c.Retardo = t0; c.Gravedad = 0.35f; c.Arrastre = 0.02f;
                    pasos.Add(c);
                    var estela = Cinta("vertical", "chispa", 0f, 1.6f);
                    estela.Patron = "pi_candela"; estela.Giro = a; estela.Alto = alto * 1.6f; estela.Duracion = 0.5f; estela.Retardo = t0; estela.Tamano = 0.07f;
                    pasos.Add(estela);
                }
            }
            else
            {
                int brazos = p.N("puntas", 4);
                var aro = Cinta("circulo", color, alto * 0.55f, dur + 0.4f);
                aro.Patron = "pi_rueda"; aro.Alto = alto; aro.Duracion = 0.3f; aro.Tamano = 0.09f;
                pasos.Add(aro);
                var ch = Paso(TipoDePaso.Chorro, "Raya", "chispa", 300);
                ch.Patron = "pi_rueda"; ch.Alto = alto; ch.Radio = alto * 0.55f; ch.Lados = brazos; ch.Velocidad = v * 0.7f; ch.Tamano = 0.13f; ch.Vida = 0.55f; ch.Gravedad = 0.25f; ch.Duracion = dur;
                pasos.Add(ch);
                var poste = Malla("columna", "madera", 0.18f, dur + 0.5f); poste.Alto = alto;
                pasos.Add(poste);
            }
            pasos.Add(Luz(color, alto * 2f, dur));
            pasos.Add(Sonido("cohete"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Patron == "pi_candela") return new Vector3(Mathf.Sin(p.Giro) * t, Mathf.Cos(p.Giro) * t - 0.25f * t * t, 0f) * p.Alto;
            if (p.Patron == "pi_rueda") return new Vector3(Mathf.Cos(t * Tau) * p.Radio, p.Alto + Mathf.Sin(t * Tau) * p.Radio, 0f);
            if (p.Patron == "pi_estela") return new Vector3(p.Radio * t, p.Alto * t, 0f);
            return base.Camino(p, copia, t);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("pi_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = i / (float)Mathf.Max(1, n), a = u * Tau, v = p.Velocidad;
            if (p.Patron == "pi_fuente")
            {
                pos = new Vector3(0f, p.Alto, 0f);
                var r = azar.EnEsfera();
                vel = new Vector3(r.x * 0.3f, 1f, r.z * 0.3f) * (v * azar.Entre(0.55f, 1.1f));
                return;
            }
            if (p.Patron == "pi_candela")
            {
                pos = new Vector3(0f, 0.1f, 0f);
                vel = new Vector3(Mathf.Sin(p.Giro), Mathf.Cos(p.Giro), 0f) * (v * azar.Entre(0.75f, 1f)) + azar.EnEsfera() * 0.25f;
                return;
            }
            if (p.Patron == "pi_rueda")
            {
                int brazos = Mathf.Max(2, p.Lados);
                float ang = (i % brazos) * Tau / brazos + u * Tau * 2f;
                var fuera = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
                pos = new Vector3(0f, p.Alto, 0f) + fuera * p.Radio;
                vel = (new Vector3(-fuera.y, fuera.x, 0f) + fuera * 0.35f) * (v * azar.Entre(0.8f, 1.1f));
                return;
            }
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
                    var c = k == 4 ? Vector3.zero : new Vector3(Mathf.Cos(k * Tau / 4f), Mathf.Sin(k * Tau / 4f), 0f) * (v * 0.55f);
                    pos += c; vel = esfera * (v * 0.45f);
                    break;
                }
                default: vel = Vector3.zero; break;    // destello
            }
        }
    }
}
