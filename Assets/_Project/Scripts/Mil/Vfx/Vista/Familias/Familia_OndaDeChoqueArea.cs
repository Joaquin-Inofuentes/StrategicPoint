using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Onda expansiva de habilidad: aros dentados, pinchos y polvo. E: modo (perfil del aro), anillos, dientes, pinchos, polvo.
    [FamiliaMil("onda_de_choque_area", "Habilidades de area")]
    public sealed class Familia_OndaDeChoqueArea : FamiliaFx
    {
        public override string Uso => "Habilidad de area: onda de choque que barre el suelo";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 3f), ritmo = p.F("ritmo", 0.14f), diente = p.F("diente", 0.25f);
            string color = p.S("color", "naranja"), modo = p.S("modo", "sierra");
            int n = p.N("anillos", 3), d = p.N("dientes", 12);
            for (int i = 0; i < n; i++)
            {
                float u = (i + 1f) / n;
                var c = Cinta(modo, color, r * u, 0.55f, p.N("tramos", 1));
                c.Lados = d; c.Abanico = diente; c.Retardo = i * ritmo; c.Duracion = 0.12f; c.Tamano = 0.12f; c.Giro = i * p.F("desfase"); c.Alto = p.F("subir") * u;
                pasos.Add(c);
                if (p.N("pinchos") > 0)
                {
                    var k = Malla(p.S("malla", "cono"), "piedra", r * u, 0.6f, p.N("pinchos"));
                    k.Patron = p.S("fila", "aro"); k.Lados = d; k.Tamano = p.F("grueso", 0.16f); k.Alto = p.F("altop", 0.7f) * (p.B("crecen") ? u * 1.6f : 1f);
                    k.Abanico = p.F("incl", 0.4f); k.Retardo = i * ritmo; k.Giro = 0f;
                    pasos.Add(k);
                }
                if (p.N("polvo") > 0)
                {
                    var q = Paso(TipoDePaso.Bola, "Polvo", "polvo", p.N("polvo"));
                    q.Forma = p.S("nube", "borde"); q.Radio = r * u; q.Lados = d; q.Tamano = 0.3f; q.Vida = 0.7f; q.Retardo = i * ritmo;
                    pasos.Add(q);
                }
            }
            if (p.N("chispas") > 0)
            {
                var s = Paso(TipoDePaso.Bola, "Raya", color, p.N("chispas"));
                s.Forma = "rayas"; s.Radio = r; s.Lados = d; s.Tamano = 0.08f; s.Vida = 0.45f;
                pasos.Add(s);
            }
            if (p.N("sectores") > 0)
            {
                var sec = Fig("Sector", color, r, 0.5f, p.N("sectores"));
                sec.Abanico = p.F("apertura", 0.25f);
                pasos.Add(sec);
            }
            if (p.B("domo")) { var m = Malla("domo", color, r * 1.6f, 0.45f); m.Alto = r * 0.5f; pasos.Add(m); }
            if (p.S("sello").Length > 0) pasos.Add(Sello(p.S("sello"), "hollin", r * 1.2f, 1.1f));
            pasos.Add(Luz(color, r * 2f, 0.25f));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            int tramos = Mathf.Max(1, p.Cuenta), d = Mathf.Max(3, p.Lados);
            float r = p.Radio, giro = p.Giro * Tau + copia * Tau / tramos;
            var y = new Vector3(0f, p.Alto + 0.05f, 0f);
            // cada tramo cubre su porcion del circulo (si hay varios, con hueco)
            float a = giro + t * Tau / tramos * (tramos > 1 ? 0.65f : 1f);
            float q = t * d / tramos, fr = q - Mathf.Floor(q);
            switch (p.Forma)
            {
                case "sierra": return Plano(a) * (r * (1f + p.Abanico * Mathf.PingPong(q * 2f, 1f))) + y;
                case "engranaje": return Plano(a) * (r * (1f + (fr < 0.5f ? p.Abanico : 0f))) + y;
                case "gancho": return Plano(a + p.Abanico * fr * 0.8f) * (r * (1f + p.Abanico * fr * 2f)) + y;
                case "corona": return Plano(a) * r + y + new Vector3(0f, Mathf.PingPong(q * 2f, 1f) * p.Abanico * r, 0f);
                case "festones": return Plano(a) * (r * (1f + p.Abanico * Mathf.Abs(Mathf.Sin(q * Mathf.PI)))) + y;
                case "espinas": { float k = Mathf.PingPong(q * 2f, 1f); return Plano(a) * (r * (1f + p.Abanico * 3f * k * k * k * k)) + y; }
                case "espiral": return Plano(giro + t * Tau * 0.75f) * (r * (0.15f + 0.85f * t) * (1f + p.Abanico * Mathf.PingPong(q * 2f, 1f))) + y;
                case "poligono":
                {
                    float s = t * d; int c = (int)s; s -= c;
                    return Vector3.Lerp(Plano(giro + c * Tau / d), Plano(giro + (c + 1) * Tau / d), s) * r + y;
                }
                case "frente":
                    // medias lunas que avanzan en una direccion
                    a = (t - 0.5f) * Mathf.PI * 0.7f;
                    return Plano(a) * (r * (1f + p.Abanico * Mathf.PingPong(t * d * 2f, 1f))) + y;
                default: return Plano(a) * r + y;
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, a = u * Tau, r = p.Radio;
            int d = Mathf.Max(3, p.Lados);
            switch (p.Forma)
            {
                case "borde": pos = Plano(a) * r; vel = Plano(a) * (r * 0.5f) + new Vector3(0f, azar.Entre(0.2f, 0.7f), 0f); return;
                case "surtidor": a = (i % d) * Tau / d; pos = Plano(a) * r; vel = new Vector3(0f, azar.Entre(0.5f, 3.5f), 0f); return;
                case "estela": a = (i % d) * Tau / d; pos = Plano(a) * (r * azar.Entre(0.2f, 1f)); vel = Plano(a) * 0.8f; return;
                case "abanico": a = azar.Entre(-0.35f, 0.35f) * Mathf.PI; pos = Plano(a) * r; vel = Plano(a) * (r * 0.8f) + new Vector3(0f, 0.6f, 0f); return;
                case "rayas": a = (i % d) * Tau / d; pos = Plano(a) * (r * 0.15f); vel = Plano(a) * (r * azar.Entre(1.5f, 2.8f)) + new Vector3(0f, 1f, 0f); return;
                default: pos = Plano(a) * r; vel = Vector3.zero; return;
            }
        }
    }
}
