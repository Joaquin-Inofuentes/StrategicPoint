using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Engranaje de anillos, chispas y luz. E: tren (solo|par|tren|pared|torre|planetario|cardan|reloj|compuerta), ruedas, chispas, chispazo, extras.
    [FamiliaMil("activar_mecanismo", "Entorno vivo e interactuables")]
    public sealed class Familia_ActivarMecanismo : FamiliaFx
    {
        public override string Uso => "Palanca, puerta, torreta o generador que se activa";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.8f), h = p.F("alto", 1f), dur = p.F("dur", 0.8f);
            string tren = p.S("tren", "solo"), color = p.S("color", "laton");
            var ruedas = Cinta(tren, color, r, dur + 0.7f, p.N("ruedas", 1));
            ruedas.Alto = h; ruedas.Duracion = dur; ruedas.Tamano = p.F("grosor", 0.09f); ruedas.Lados = p.N("dientes", 6);
            pasos.Add(ruedas);
            var s = Paso(TipoDePaso.Chorro, "Chispa", "chispa", p.N("chispas", 30));
            s.Patron = p.S("chispazo", "contacto"); s.Radio = r; s.Alto = h; s.Velocidad = p.F("vel", 3f); s.Tamano = 0.06f; s.Vida = 0.45f;
            s.Duracion = p.F("chispadur", dur); s.Pulsos = p.N("pulsos"); s.Retardo = p.F("chispaespera");
            pasos.Add(s);
            for (int i = 0; i < p.N("pilotos"); i++)
            {
                var luz = Sello("disco", p.S("piloto", "verde"), 0.3f, 0.8f);
                luz.Retardo = dur * (i + 1f) / p.N("pilotos");
                var punto = Paso(TipoDePaso.Chorro, "Brillo", p.S("piloto", "verde"), 3);
                punto.Patron = "piloto"; punto.Lados = i; punto.Radio = r; punto.Alto = h; punto.Tamano = 0.22f; punto.Vida = 1f; punto.Retardo = luz.Retardo;
                pasos.Add(punto);
            }
            for (int i = 0; i < p.N("ondas"); i++)
            {
                var a = Fig("Anillo", p.S("piloto", "verde"), r * (1.5f + 0.5f * i), 0.4f);
                a.Retardo = dur + i * 0.15f;
                pasos.Add(a);
            }
            if (p.N("rayos") > 0)
            {
                var y = Paso(TipoDePaso.Rayo, "", "electrico", p.N("rayos"));
                y.Patron = p.S("rayopatron", "cadena"); y.Radio = r * 1.3f; y.Tamano = 0.2f; y.Vida = 0.4f; y.Retardo = dur * 0.5f; y.Duracion = 0.4f; y.Alto = h;
                pasos.Add(y);
            }
            if (p.B("vapor"))
            {
                var v = Paso(TipoDePaso.Chorro, "Humo", "humoclaro", 30);
                v.Patron = "vapor"; v.Radio = r; v.Velocidad = 1.8f; v.Tamano = 0.3f; v.Vida = 0.9f; v.Retardo = dur * 0.7f; v.Duracion = 0.5f;
                pasos.Add(v);
            }
            if (p.S("sello").Length > 0) pasos.Add(Sello(p.S("sello"), color, r * 3f, dur + 0.5f));
            pasos.Add(Luz(p.S("piloto", "verde"), r * 3f, 0.4f, dur));
            pasos.Add(Sonido("mecanismo"));
        }

        // Centro, radio, plano (0 suelo, 1 pared XY, 2 pared ZY) y sentido de cada rueda.
        static void Rueda(string tren, int i, int n, float r, float h, out Vector3 c, out float rr, out int plano, out float sentido)
        {
            c = new Vector3(0f, h, 0f); rr = r; plano = 0; sentido = i % 2 == 0 ? 1f : -1f;
            switch (tren)
            {
                case "par": rr = i == 0 ? r : r * 0.6f; c.x = i == 0 ? -r * 0.6f : r * 1.05f; plano = 1; break;
                case "tren": rr = r * 0.6f; c.x = (i - (n - 1) * 0.5f) * r * 1.15f; c.y = h + (i % 2) * r * 0.5f; plano = 1; break;
                case "pared": plano = 1; rr = r * (1f - 0.25f * i); break;
                case "torre": c.y = 0.1f + i * h / Mathf.Max(1, n - 1) * 1.6f; rr = r * (i % 2 == 0 ? 1f : 0.55f); break;
                case "planetario": if (i > 0) { c += Plano((i - 1) * Tau / (n - 1)) * r * 1.4f; rr = r * 0.4f; sentido = -1f; } else sentido = 1f; c.y = 0.15f; break;
                case "cardan": plano = i % 3; rr = r * (1f - 0.1f * i); break;
                case "reloj": plano = 1; rr = r * (0.35f + 0.33f * i); break;
                case "compuerta": plano = 2; rr = r * 0.55f; c.z = (i % 2 == 0 ? -1f : 1f) * r * 1.3f; c.y = h * (0.4f + 1.2f * (i / 2)); break;
                case "cascada": plano = 1; rr = r * (1f - 0.17f * i); c.x = i * r * 0.9f - r; c.y = h * 2f - i * r * 0.75f; break;
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            Rueda(p.Forma, copia, p.Cuenta, p.Radio, p.Alto, out var c, out var rr, out var plano, out var sentido);
            int j = Mathf.RoundToInt(t * 23f);
            float diente = p.Lados <= 0 || j == 23 ? 1f : (j % (p.Lados >= 6 ? 4 : 6)) < (p.Lados >= 6 ? 2 : 3) ? 1.18f : 0.82f;
            float a = sentido * j / 23f * Tau;
            float x = Mathf.Cos(a) * rr * diente, y = Mathf.Sin(a) * rr * diente;
            return c + (plano == 1 ? new Vector3(x, y, 0f) : plano == 2 ? new Vector3(0f, y, x) : new Vector3(x, 0f, y));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float r = p.Radio, h = p.Alto, v = p.Velocidad * azar.Entre(0.6f, 1.2f), u = i / (float)Mathf.Max(1, n);
            pos = new Vector3(0f, h, 0f);
            switch (p.Patron)
            {
                case "contacto": pos.x = r * 0.5f; vel = new Vector3(azar.Entre(-0.4f, 0.4f), 1f, azar.Entre(-1f, 1f)).normalized * v; break;
                case "tangente": { var d = Plano(u * Tau * 3f); pos += d * r; vel = new Vector3(-d.z, 0.2f, d.x) * v; break; }
                case "eje": vel = new Vector3(azar.Entre(-0.2f, 0.2f), i % 2 == 0 ? 1f : -1f, azar.Entre(-0.2f, 0.2f)) * v; break;
                case "frontal": pos.x = azar.Entre(-r, r); vel = new Vector3(azar.Entre(-0.3f, 0.3f), 0.3f, 1f) * v; break;
                case "radial": { var d = Plano(u * Tau); vel = new Vector3(d.x, d.z, 0f) * v; break; }
                case "suelo": pos = Plano(u * Tau) * (r * 1.3f); vel = new Vector3(0f, v, 0f); break;
                case "piloto": pos = new Vector3((p.Lados - 1.5f) * r * 0.7f, h + r * 1.4f, 0f); vel = Vector3.zero; break;
                case "vapor": { float l = i % 2 == 0 ? -1f : 1f; pos = new Vector3(l * r, 0.2f, 0f); vel = new Vector3(l, azar.Entre(0f, 0.3f), azar.Entre(-0.2f, 0.2f)) * v; break; }
                default: vel = azar.EnEsfera().normalized * v; break;
            }
        }
    }
}
