using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Bengala: sube, se abre y cuelga. E: apertura, ascenso, cargas, humo de bajada, goteo.
    [FamiliaMil("bengala", "Proyectiles y estelas")]
    public sealed class Familia_Bengala : FamiliaFx
    {
        public override string Uso => "Bengala de senal o iluminacion";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float alto = p.F("alto", 7f), sube = p.F("sube", 0.8f), cuelga = p.F("cuelga", 2.5f);
            string color = p.S("color", "rojo");
            int cargas = p.N("cargas", 1);
            PasoFx Tramo(string capa, string paleta, int cuenta, string rol, float tam, float vida, float retardo, float dura)
            {
                var s = Paso(TipoDePaso.Chorro, capa, paleta, cuenta);
                s.Patron = rol; s.Forma = p.S("apertura", "farol") + "," + p.S("ascenso", "recto"); s.Alto = alto; s.Radio = p.F("abre", 2.5f);
                s.Lados = cargas; s.Giro = p.F("escalon", 0f); s.Tamano = tam; s.Vida = vida; s.Retardo = retardo; s.Duracion = dura;
                pasos.Add(s);
                return s;
            }
            Tramo("Chispa", "chispa", 50, "subida", 0.12f, 0.4f, 0f, sube).Gravedad = -0.6f;
            string apertura = p.S("apertura", "farol");
            bool cae = apertura == "sauce" || apertura == "palma";
            if (cae) Tramo("Brillo", color, 200, "brazos", 0.16f, 0.6f, sube, cuelga * 0.5f);
            else if (apertura == "farol") Tramo("Brillo", color, 120, "colgada", 0.6f, 0.25f, sube, cuelga);
            else Tramo("Estrella", color, 160, "colgada", 0.3f, 0.45f, sube, cuelga);
            if (p.B("humo")) Tramo("Humo", "humoclaro", 80, "humo", 0.35f, 1.4f, sube, cuelga);
            if (p.B("gotas")) Tramo("Chispa", color, 70, "gotas", 0.1f, 0.9f, sube, cuelga).Gravedad = -0.5f;
            if (p.B("apertura_aro"))
            {
                var a = Tramo("Destello", "blanco", 30, "destello", 0.25f, 0.35f, sube, 0f);
                a.Gravedad = 0f;
            }
            pasos.Add(Luz(color, 8f, cuelga, sube));
        }

        static Vector3 Subida(string modo, float H, float t)
        {
            float x = 0f, z = 0f, y = H * (1f - (1f - t) * (1f - t));
            if (modo == "inclinado") x = H * 0.6f * t;
            else if (modo == "rosca") { x = Mathf.Cos(t * Tau * 3f) * H * 0.08f; z = Mathf.Sin(t * Tau * 3f) * H * 0.08f; }
            return new Vector3(x, y, z);
        }

        // Posicion de la carga c, t segun avanza la fase colgada.
        static Vector3 Colgada(PasoFx p, string apertura, string ascenso, int c, int m, float t)
        {
            var top = Subida(ascenso, p.Alto, 1f);
            float R = p.Radio, k = c - (m - 1) * 0.5f;
            var q = top;
            switch (apertura)
            {
                case "pendulo": q += new Vector3(Mathf.Sin(t * Tau * 1.5f) * R * 0.8f, -p.Alto * 0.45f * t, 0f); break;
                case "racimo": { var f = Plano(c * Tau / Mathf.Max(1, m)); q += f * R * Mathf.Sqrt(t + 0.05f) + new Vector3(0f, -p.Alto * 0.25f * t * t, 0f); break; }
                case "gemelas": q += new Vector3(k * R * 1.6f * Mathf.Sqrt(t), -p.Alto * 0.2f * t * t, 0f); break;
                case "escalera": q += new Vector3(k * R * 0.9f, -Mathf.Abs(k) * R * 0.2f - c * p.Alto * 0.16f - p.Alto * 0.15f * t, 0f); break;
                case "paracaidas": q += new Vector3(R * 1.2f * t, -p.Alto * 0.7f * t, R * 0.4f * t); break;
                default: q += new Vector3(0f, -p.Alto * 0.18f * t, 0f); break;
            }
            return q;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var f = Partes(p.Forma, ',');
            vel = Vector3.zero;
            if (f.Length < 2) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            string apertura = f[0], ascenso = f[1];
            int m = Mathf.Max(1, p.Lados), c = i % m;
            float t = (i / m) / (float)Mathf.Max(1, n / m - 1);
            var top = Subida(ascenso, p.Alto, 1f);
            switch (p.Patron)
            {
                case "subida":
                    pos = Subida(ascenso, p.Alto, i / (float)Mathf.Max(1, n - 1));
                    vel = azar.EnEsfera() * 0.4f;
                    break;
                case "colgada":
                    pos = Colgada(p, apertura, ascenso, c, m, t) + azar.EnEsfera() * 0.15f;
                    break;
                case "brazos":
                {
                    int brazos = apertura == "palma" ? 6 : 14;
                    var dir = Plano((i % brazos) * Tau / brazos);
                    float v = p.Radio * (apertura == "palma" ? 1.6f : 1f);
                    float u = (i / brazos) / (float)Mathf.Max(1, n / brazos - 1);
                    if (apertura == "palma")
                        pos = top + dir * v * u + new Vector3(0f, v * (1.6f * u - 2f * u * u), 0f);
                    else
                        pos = top + dir * v * Mathf.Sqrt(u) + new Vector3(0f, -p.Alto * 0.6f * u * u, 0f);
                    break;
                }
                case "humo":
                    pos = Colgada(p, apertura == "sauce" || apertura == "palma" ? "farol" : apertura, ascenso, c, m, t) + new Vector3(0f, -0.4f, 0f);
                    vel = new Vector3(0.5f, -0.6f, 0f) + azar.EnEsfera() * 0.2f;
                    break;
                case "gotas":
                    pos = Colgada(p, apertura, ascenso, c, m, t);
                    vel = new Vector3(azar.Entre(-0.3f, 0.3f), -p.Alto * 0.35f, azar.Entre(-0.3f, 0.3f));
                    break;
                case "destello":
                {
                    var d = Plano(i * Tau / n);
                    pos = top + d * 0.2f; vel = d * p.Radio * 3f;
                    break;
                }
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); break;
            }
        }
    }
}
