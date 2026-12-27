using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Columna de anillos que sube o baja. E: modo (recorrido), anillos, lados del anillo, motas.
    [FamiliaMil("teletransporte", "Electricidad, energia y arcano")]
    public sealed class Familia_Teletransporte : FamiliaFx
    {
        public override string Uso => "Llegada o salida por teletransporte";

        struct Anillo { public float Y, R, T; public Vector3 C; }

        // Anillo i de n en el modo dado: altura, radio y centro (unidades de radio) y momento de aparicion (0..1).
        static Anillo De(string modo, int i, int n, float alto)
        {
            float u = n <= 1 ? 0f : i / (n - 1f);
            var a = new Anillo { Y = u * alto, R = 1f, T = u };
            switch (modo)
            {
                case "sube": break;
                case "baja": a.T = 1f - u; a.R = 1.25f - 0.5f * u; break;
                case "cierra": a.T = Mathf.Min(u, 1f - u) * 2f; a.R = 0.6f + Mathf.Abs(u - 0.5f) * 1.4f; break;
                case "abre": a.T = Mathf.Abs(u - 0.5f) * 2f; a.R = 1.7f - Mathf.Abs(u - 0.5f) * 2f; break;
                case "cono": a.R = 1.8f * (1f - u) + 0.15f; break;
                case "helice": a.C = Plano(u * Tau * 1.5f) * 0.6f; a.R = 0.55f; break;
                case "trio": { int k = i % 3; a.C = Plano(k * Tau / 3f) * 1.7f; a.Y = (i / 3) / (float)Mathf.Max(1, n / 3 - 1) * alto; a.R = 0.6f; a.T = i / (float)n; break; }
                case "suelo": a.Y = 0.05f; a.R = 0.35f + 1.9f * u; break;
                case "relevo": a.C = new Vector3((u - 0.5f) * 4.5f, 0f, 0f); a.Y = Mathf.Sin(u * Mathf.PI) * alto; a.R = 0.6f; break;
                default: a.R = i % 2 == 0 ? 1.3f : 0.5f; a.T = i % 2 == 0 ? u : 1f - u; break;    // cruce
            }
            return a;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "sube"), color = p.S("color", "celeste");
            float r = p.F("radio", 0.9f), alto = p.F("alto", 2.6f), dur = p.F("dur", 1.2f);
            int n = p.N("anillos", 6), lados = p.N("lados", 0);
            for (int i = 0; i < n; i++)
            {
                var a = De(modo, i, n, alto);
                var c = Cinta("aro", color, r * a.R, 0.55f);
                c.Lados = lados; c.Alto = r * a.Y; c.Patron = a.C.x.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
                c.Giro = a.C.z; c.Retardo = a.T * dur; c.Duracion = 0.12f; c.Tamano = 0.09f * r;
                pasos.Add(c);
            }
            var motas = Paso(TipoDePaso.Chorro, p.S("capa", "Brillo"), color, p.N("motas", 140));
            motas.Patron = "anillo:" + modo; motas.Lados = n; motas.Radio = r; motas.Alto = alto; motas.Velocidad = 0.2f * r; motas.Tamano = 0.14f * r;
            motas.Vida = 0.45f; motas.Duracion = dur + 0.1f; motas.Pulsos = 2 * n;
            pasos.Add(motas);
            if (p.B("haz"))
            {
                var h = Malla("columna", color, r * 1.2f, 0.6f);
                h.Alto = r * alto * 1.2f; h.Retardo = dur * 0.6f;
                pasos.Add(h);
            }
            pasos.Add(Sello("aro_suelo", color, r * 2.6f, dur + 0.5f));
            pasos.Add(Luz(color, r * 4f, dur));
            pasos.Add(Sonido("portal"));
        }

        // Cinta "aro": Patron = x del centro, Giro = z del centro, Lados = lados del poligono (0: circulo).
        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma != "aro") return base.Camino(p, copia, t);
            float x = float.Parse(p.Patron, System.Globalization.CultureInfo.InvariantCulture);
            var q = Plano(t * Tau);
            if (p.Lados >= 3)
            {
                float s = t * p.Lados; int c = (int)s; s -= c;
                q = Vector3.Lerp(Plano(c * Tau / p.Lados), Plano((c + 1) * Tau / p.Lados), s);
            }
            float unidad = p.Tamano / 0.09f;
            return q * p.Radio + new Vector3(x * unidad, p.Alto, p.Giro * unidad);
        }

        // Las motas acompanan al anillo que se esta encendiendo.
        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (!p.Patron.StartsWith("anillo:")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            string modo = p.Patron.Substring(7);
            float momento = i / (float)n;
            int elegido = 0; float mejor = 9f;
            for (int k = 0; k < p.Lados; k++)
            {
                float d = Mathf.Abs(De(modo, k, p.Lados, p.Alto).T - momento) + 0.02f * azar.U();
                if (d < mejor) { mejor = d; elegido = k; }
            }
            var a = De(modo, elegido, p.Lados, p.Alto);
            var q = Plano(i * Aureo);
            pos = (a.C + q * a.R + new Vector3(0f, a.Y, 0f)) * p.Radio;
            float sentido = modo == "baja" ? -1f : modo == "cruce" ? (elegido % 2 == 0 ? 1f : -1f) : modo == "suelo" ? 0f : 1f;
            vel = new Vector3(0f, sentido * p.Velocidad * 3f, 0f) + q * (modo == "suelo" ? p.Velocidad * 4f : p.Velocidad);
        }
    }
}
