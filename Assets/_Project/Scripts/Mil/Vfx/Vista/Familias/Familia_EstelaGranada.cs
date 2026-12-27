using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Trayectoria punteada de granada: cada punto es un grumo quieto que aparece cuando la granada pasa.
    // E: tipo de vuelo, puntos, trazo (punto|guion|giro), ramas, remate (nada|aro|esquirlas|nube|mecha).
    [FamiliaMil("estela_granada", "Proyectiles y estelas")]
    public sealed class Familia_EstelaGranada : FamiliaFx
    {
        public override string Uso => "Trayectoria de granada lanzada o disparada";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 7f), alto = p.F("alto", 2.5f), vuelo = p.F("vuelo", 1.2f);
            int puntos = p.N("puntos", 14), ramas = p.N("ramas", 1);
            const int PorPunto = 6;
            PasoFx Tramo(string capa, string color, int cuenta, string rol, float tam, float vida)
            {
                var s = Paso(TipoDePaso.Chorro, capa, color, cuenta);
                s.Patron = rol; s.Forma = p.S("tipo", "arco"); s.Radio = largo; s.Alto = alto; s.Lados = puntos; s.Giro = ramas;
                s.Tamano = tam; s.Vida = vida; s.Duracion = vuelo;
                pasos.Add(s);
                return s;
            }
            string trazo = p.S("trazo", "punto");
            Tramo("Brillo", p.S("color", "oro"), Mathf.Min(300, puntos * PorPunto * ramas), trazo, trazo == "punto" ? 0.34f : 0.22f, p.F("dura", 1f));
            Tramo("Esquirla", "metal", 24, "granada", 0.34f, 0.07f).Gravedad = -1.2f;
            string remate = p.S("remate", "nada");
            if (remate == "mecha")
            {
                var c = Tramo("Chispa", "chispa", 70, "mecha", 0.14f, 0.35f);
                c.Velocidad = 1.5f;
            }
            else if (remate != "nada")
            {
                string capa = remate == "nube" ? "Humo" : remate == "esquirlas" ? "Chispa" : "Brillo";
                var f = Tramo(capa, remate == "nube" ? "humoclaro" : "fuegoclaro", remate == "nube" ? 40 : 60, remate, remate == "nube" ? 0.8f : remate == "aro" ? 0.3f : 0.08f, remate == "nube" ? 1.6f : 0.5f);
                f.Retardo = vuelo; f.Duracion = 0f;
            }
        }

        static Vector3 Ruta(PasoFx p, int rama, int ramas, float t)
        {
            float L = p.Radio, H = p.Alto, x = L * t, y = 0f, z = 0f, k = rama - (ramas - 1) * 0.5f;
            float Arco(float u) => 4f * u * (1f - u);
            switch (p.Forma)
            {
                case "rebotes":
                    y = t < 0.55f ? H * Arco(t / 0.55f) : t < 0.82f ? H * 0.45f * Arco((t - 0.55f) / 0.27f) : H * 0.18f * Arco((t - 0.82f) / 0.18f);
                    break;
                case "racimo":
                    y = H * Arco(t);
                    if (t > 0.5f) { z = k * (t - 0.5f) * L * 0.7f; x += Mathf.Abs(k) * (t - 0.5f) * 1.5f; }
                    break;
                case "pared":
                    if (t < 0.6f) { x = L * t / 0.6f; y = H * Arco(t * 0.7f); }
                    else { float u = (t - 0.6f) / 0.4f; x = L - L * 0.45f * u; y = H * Arco(0.42f) * (1f - u * u); z = L * 0.25f * u; }
                    break;
                case "rodada":
                    if (t < 0.5f) y = H * Arco(t / 0.5f);
                    else z = Mathf.Sin((t - 0.5f) * Tau * 2f) * H * 0.45f;
                    break;
                case "boleada": x = L * 0.45f * t; y = H * 2.2f * Arco(t); break;
                case "tiro": y = 1.2f * (1f - t * t) + H * 0.15f * Arco(t); break;
                case "caida": x = L * 0.5f * t; y = H * 2f * (1f - t * t); break;
                default: y = H * Arco(t); break;
            }
            if (ramas > 1 && p.Forma != "racimo")
            {
                z += k * t * L * 0.4f;
                x *= 1f - 0.12f * Mathf.Abs(k);
            }
            return new Vector3(x, y, z);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int ramas = Mathf.Max(1, Mathf.RoundToInt(p.Giro)), puntos = Mathf.Max(2, p.Lados);
            int rama = i % ramas, j = i / ramas, m = Mathf.Max(1, n / ramas);
            vel = Vector3.zero;
            switch (p.Patron)
            {
                case "punto":
                case "guion":
                case "giro":
                {
                    int por = Mathf.Max(1, m / puntos), punto = j / por, d = j % por;
                    float t = punto / (float)(puntos - 1);
                    pos = Ruta(p, rama, ramas, t);
                    if (p.Patron == "punto") pos += azar.EnEsfera() * 0.05f;
                    else if (p.Patron == "guion") pos = Ruta(p, rama, ramas, t + (d / (float)por) * 0.6f / puntos);
                    else
                    {
                        // Barra que rota en el plano de vuelo: la granada va dando tumbos.
                        float a = punto * 0.9f, s = (d / (float)Mathf.Max(1, por - 1) - 0.5f) * p.Radio * 0.14f;
                        pos += new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * s;
                    }
                    break;
                }
                case "granada": pos = Ruta(p, rama, ramas, j / (float)Mathf.Max(1, m - 1)); break;
                case "mecha":
                {
                    pos = Ruta(p, rama, ramas, j / (float)Mathf.Max(1, m - 1));
                    var d = azar.EnEsfera();
                    vel = d * 1.5f + new Vector3(0f, 1.2f, 0f);
                    break;
                }
                case "aro":
                {
                    var f = Plano(j * Tau / m);
                    pos = Ruta(p, rama, ramas, 1f) + f * 0.3f; vel = f * p.Radio * 0.5f;
                    break;
                }
                case "esquirlas":
                {
                    var d = azar.EnEsfera().normalized; d.y = Mathf.Abs(d.y);
                    pos = Ruta(p, rama, ramas, 1f); vel = d * p.Radio * 0.9f;
                    break;
                }
                case "nube":
                {
                    var d = azar.EnEsfera();
                    pos = Ruta(p, rama, ramas, 1f) + new Vector3(d.x * 1.4f, Mathf.Abs(d.y) * 0.8f, d.z * 1.4f); vel = d * 0.6f + new Vector3(0f, 0.5f, 0f);
                    break;
                }
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); break;
            }
        }
    }
}
