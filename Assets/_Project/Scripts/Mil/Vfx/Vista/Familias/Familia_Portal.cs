using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Portal: contorno (vertical, horizontal o inclinado) con torbellino dentro. E: forma, brazos, flujo, motas.
    [FamiliaMil("portal", "Electricidad, energia y arcano")]
    public sealed class Familia_Portal : FamiliaFx
    {
        public override string Uso => "Portal de entrada o salida de unidades";

        // Cuantas bocas tiene la forma.
        static int Bocas(string forma) => forma == "gemelos" ? 2 : forma == "triple" || forma == "torre" ? 3 : 1;

        // Punto de la boca b: a = angulo sobre el contorno, k = 0 (centro) .. 1 (borde). Unidades de radio.
        static Vector3 Boca(string forma, int b, float a, float k)
        {
            float c = Mathf.Cos(a), s = Mathf.Sin(a);
            switch (forma)
            {
                case "suelo": return new Vector3(c * k, 0.05f, s * k);
                case "techo": return new Vector3(c * k, 2.8f, s * k);
                case "ovalo": return new Vector3(c * k * 0.65f, 1.6f + s * k * 1.5f, 0f);
                case "marco":
                {
                    float q = 1f / Mathf.Max(Mathf.Abs(c), Mathf.Abs(s));
                    return new Vector3(c * q * k * 0.85f, 1.3f + s * q * k * 1.2f, 0f);
                }
                case "rasgadura": return new Vector3(c * k * 2f, 1.3f + s * k * (0.35f + 0.1f * Mathf.Sin(a * 7f)), 0f);    // tajo horizontal
                case "gemelos": return new Vector3((b == 0 ? -1.9f : 1.9f) + c * k * 0.25f, 1.2f + s * k * 1.1f, c * k * 0.7f);
                case "triple":
                {
                    var centro = Plano(b * Tau / 3f) * 1.8f;
                    var lado = Plano(b * Tau / 3f + Mathf.PI * 0.5f);
                    return centro + lado * (c * k * 0.65f) + new Vector3(0f, 0.9f + s * k * 0.85f, 0f);
                }
                case "torre": return new Vector3(c * k * (1.2f - 0.2f * b), 0.1f + b * 1.5f, s * k * (1.2f - 0.2f * b));    // tres bocas horizontales apiladas
                case "inclinado": return new Vector3(c * k * 1.1f, 1f + s * k * 0.8f, s * k * 0.8f);
                case "naciente": return new Vector3(c * k * 1.9f, Mathf.Abs(s) * k * 1.2f, 0f);    // medio portal que sale del suelo
                default: return new Vector3(c * k, 1.2f + s * k, 0f);    // redondo
            }
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "redondo"), color = p.S("color", "arcano");
            float r = p.F("radio", 1.3f), dur = p.F("dur", 2f), vueltas = p.F("vueltas", 1.2f);
            int brazos = p.N("brazos", 3), bocas = Bocas(forma);
            var borde = Paso(TipoDePaso.Chorro, p.S("capa", "Brillo"), color, p.N("borde", 120));
            borde.Patron = "borde:" + forma; borde.Radio = r; borde.Velocidad = 0.15f * r; borde.Tamano = 0.17f * r; borde.Vida = 0.6f;
            borde.Duracion = dur; borde.Pulsos = 12;
            pasos.Add(borde);
            var giro = Paso(TipoDePaso.Espiral, "Estrella", p.S("color2", color), p.N("motas", 150));
            giro.Patron = (p.B("sale") ? "sale:" : "entra:") + forma; giro.Lados = brazos; giro.Giro = vueltas; giro.Radio = r; giro.Velocidad = 0.3f * r;
            giro.Tamano = 0.12f * r; giro.Vida = 0.4f; giro.Duracion = dur; giro.Pulsos = 16;
            pasos.Add(giro);
            var cintas = Cinta("boca:" + forma, color, r, dur * 0.7f, Mathf.Min(12, brazos * bocas));
            cintas.Lados = brazos; cintas.Giro = vueltas; cintas.Retardo = 0.15f; cintas.Duracion = 0.5f; cintas.Tamano = 0.07f * r;
            pasos.Add(cintas);
            if (forma == "suelo") pasos.Add(Sello("espiral_suelo", color, r * 2.2f, dur));
            else if (forma == "naciente" || forma == "marco")
            {
                var piedra = Malla("columna", "piedra", r, dur + 0.3f, 2);
                piedra.Patron = "linea"; piedra.Tamano = 0.12f * r; piedra.Alto = 1.4f * r;
                pasos.Add(piedra);
            }
            pasos.Add(Luz(color, r * 3f, dur));
            pasos.Add(Sonido("portal"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int dos = p.Patron.IndexOf(':');
            if (dos < 0) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            string que = p.Patron.Substring(0, dos), forma = p.Patron.Substring(dos + 1);
            int b = i % Bocas(forma);
            if (que == "borde")
            {
                float a = i * Aureo;
                pos = Boca(forma, b, a, 1f) * p.Radio;
                vel = (Boca(forma, b, a + 0.1f, 1f) - Boca(forma, b, a, 1f)).normalized * p.Velocidad * 3f;
                return;
            }
            // brazos espirales: del borde al centro (o al reves), avanzando en el tiempo
            int brazo = (i / Bocas(forma)) % Mathf.Max(1, p.Lados);
            float u = azar.U(), t = i / (float)Mathf.Max(1, n);
            float ang = brazo * Tau / Mathf.Max(1, p.Lados) + u * p.Giro * Tau + t * Tau * 1.5f;
            float k = 1f - 0.9f * u;
            pos = Boca(forma, b, ang, k) * p.Radio;
            var haciaCentro = (Boca(forma, b, ang + 0.2f, k * 0.8f) * p.Radio - pos).normalized;
            vel = haciaCentro * (que == "sale" ? -p.Velocidad * 2f : p.Velocidad);
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (!p.Forma.StartsWith("boca:")) return base.Camino(p, copia, t);
            string forma = p.Forma.Substring(5);
            int bocas = Bocas(forma), brazos = Mathf.Max(1, p.Lados);
            float ang = (copia / bocas) * Tau / brazos + t * p.Giro * Tau;
            return Boca(forma, copia % bocas, ang, 1f - 0.92f * t) * p.Radio;
        }
    }
}
