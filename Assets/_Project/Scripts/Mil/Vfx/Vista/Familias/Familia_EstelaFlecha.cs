using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Estela fina de flecha con plumas. E: vuelo, flechas, plumas (cola|helice|nube|no), remate (clavada|astillas|brasas|nada).
    [FamiliaMil("estela_flecha", "Proyectiles y estelas")]
    public sealed class Familia_EstelaFlecha : FamiliaFx
    {
        public override string Uso => "Flecha o virote en vuelo";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 8f), alto = p.F("alto", 1.5f), vuelo = p.F("vuelo", 0.6f);
            int flechas = p.N("flechas", 1);
            PasoFx Tramo(string capa, string color, int cuenta, string rol, float tam, float vida)
            {
                var s = Paso(TipoDePaso.Chorro, capa, color, cuenta);
                s.Patron = rol; s.Forma = p.S("vuelo_tipo", "recta"); s.Radio = largo; s.Alto = alto; s.Giro = flechas;
                s.Tamano = tam; s.Vida = vida; s.Duracion = vuelo;
                pasos.Add(s);
                return s;
            }
            Tramo("Brillo", p.S("color", "blanco"), 170, "linea", 0.09f, p.F("dura", 0.45f));
            Tramo("Raya", "madera", Mathf.Min(70, 14 * flechas), "punta", 0.16f, 0.07f);
            string plumas = p.S("plumas", "cola");
            if (plumas != "no") Tramo("Pluma", p.S("pluma", "blanco"), plumas == "nube" ? 30 : 45, plumas, 0.22f, plumas == "cola" ? 0.2f : 0.9f).Gravedad = -0.04f;
            string remate = p.S("remate", "nada");
            if (remate == "brasas") Tramo("Fuego", "fuego", 80, "brasas", 0.25f, 0.4f);
            else if (remate != "nada")
            {
                var f = Tramo(remate == "clavada" ? "Raya" : "Esquirla", remate == "clavada" ? "madera" : "polvo", remate == "clavada" ? Mathf.Min(110, 40 * flechas) : 40, remate, remate == "clavada" ? 0.13f : 0.12f, remate == "clavada" ? 1.1f : 0.6f);
                f.Retardo = vuelo; f.Duracion = 0f;
            }
        }

        static Vector3 Ruta(PasoFx p, int flecha, int n, float t)
        {
            float L = p.Radio, H = p.Alto, x = L * t, y = 1.2f, z = 0f, k = flecha - (n - 1) * 0.5f;
            switch (p.Forma)
            {
                case "arco": y = 0.3f + H * 4f * t * (1f - t); break;
                case "temblor": z = H * 0.6f * Mathf.Sin(t * Tau * 4f) * (1f - t); break;
                case "andanada": y = 1f + H * 4f * t * (1f - t) + (flecha % 2) * 0.6f; z = k * 0.9f; x -= (flecha % 2) * 0.8f; break;
                case "abanico": z = k * t * L * 0.22f; break;
                case "lluvia": x = L * 0.25f + flecha * L * 0.12f + L * 0.35f * t; y = H * 3f * (1f - t); z = ((flecha * 3) % n - (n - 1) * 0.5f) * 0.7f; break;
                case "rebote": y = t < 0.5f ? 1.8f * (1f - 2f * t) : H * 1.8f * (t - 0.5f); z = t < 0.5f ? 0f : (t - 0.5f) * L * 0.5f; break;
                case "partida":
                    if (t > 0.45f) { z = k * (t - 0.45f) * L * 0.35f; y += Mathf.Abs(k) * (t - 0.45f) * H; }
                    break;
                case "cielo": x = L * 0.55f * t; y = 0.3f + L * 0.8f * t - L * 0.25f * t * t; break;
            }
            return new Vector3(x, y, z);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int m = Mathf.Max(1, Mathf.RoundToInt(p.Giro)), flecha = i % m, j = i / m, c = Mathf.Max(1, n / m);
            float t = j / (float)Mathf.Max(1, c - 1);
            vel = Vector3.zero;
            switch (p.Patron)
            {
                case "linea": pos = Ruta(p, flecha, m, t); break;
                case "punta":
                    pos = Ruta(p, flecha, m, t);
                    vel = (Ruta(p, flecha, m, t + 0.02f) - pos).normalized * 3f;
                    break;
                case "cola": pos = Ruta(p, flecha, m, Mathf.Max(0f, t - 0.07f)) + azar.EnEsfera() * 0.12f; break;
                case "helice":
                {
                    float a = t * Tau * 4f + (i % 2) * Mathf.PI;
                    pos = Ruta(p, flecha, m, t) + new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)) * 0.55f;
                    break;
                }
                case "nube":
                    pos = Ruta(p, flecha, m, t * 0.15f) + azar.EnEsfera() * 0.7f;
                    vel = azar.EnEsfera() * 0.8f + new Vector3(0.4f, -0.3f, 0f);
                    break;
                case "brasas":
                    pos = Ruta(p, flecha, m, t);
                    vel = azar.EnEsfera() * 0.5f + new Vector3(0f, 0.9f, 0f);
                    break;
                case "clavada":
                {
                    // El astil queda clavado en la punta del recorrido, apuntando hacia donde venia.
                    var fin = Ruta(p, flecha, m, 1f);
                    var dir = (fin - Ruta(p, flecha, m, 0.95f)).normalized;
                    pos = fin - dir * (t * p.Radio * 0.2f);
                    break;
                }
                case "astillas":
                {
                    var d = azar.EnEsfera().normalized;
                    pos = Ruta(p, flecha, m, 1f); vel = new Vector3(-Mathf.Abs(d.x), Mathf.Abs(d.y), d.z) * p.Radio * 0.5f;
                    break;
                }
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); break;
            }
        }
    }
}
