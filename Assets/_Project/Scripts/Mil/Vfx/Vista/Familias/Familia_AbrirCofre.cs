using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Apertura de cofre: haz y confeti segun rareza. E: confeti (nada|fuente|canones|lluvia|espiral|corona|abanico|cascada), haces, haz (malla), rayos, rareza.
    [FamiliaMil("abrir_cofre", "Entorno vivo e interactuables")]
    public sealed class Familia_AbrirCofre : FamiliaFx
    {
        public override string Uso => "Abrir cofre o caja de suministros, segun rareza";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1f), h = p.F("alto", 2.5f), espera = p.F("espera", 0.25f);
            string color = p.S("color", "blanco");
            var caja = Malla("cubo", "madera", 0.8f, p.F("vida", 1.8f));
            caja.Alto = 0.55f;
            pasos.Add(caja);
            for (int i = 0; i < p.N("haces"); i++)
            {
                var m = Malla(p.S("haz", "columna"), color, p.F("ancho", 0.6f) * (1f + 0.6f * i * p.F("capas", 0f)), p.F("vida", 1.8f) - i * 0.25f);
                m.Alto = h * (1f - 0.2f * i); m.Retardo = espera + i * p.F("escalon", 0.15f);
                pasos.Add(m);
            }
            string forma = p.S("confeti", "nada");
            if (forma != "nada")
                for (int i = 0; i < p.N("colores", 1); i++)
                {
                    var s = Paso(TipoDePaso.Chorro, p.S("capa", "Cuadro"), i == 0 ? color : i == 1 ? "rosa" : "celeste", p.N("papeles", 40));
                    s.Patron = forma; s.Radio = r; s.Alto = h; s.Velocidad = p.F("vel", 4f); s.Tamano = 0.1f; s.Vida = p.F("vidapapel", 1.4f);
                    s.Arrastre = p.F("freno", 0.15f); s.Retardo = espera + i * 0.1f; s.Lados = i; s.Duracion = p.F("goteo"); s.Pulsos = p.N("pulsos");
                    pasos.Add(s);
                }
            if (p.N("rayos") > 0)
            {
                var y = Paso(TipoDePaso.Rayo, "", color, p.N("rayos"));
                y.Forma = p.S("rayoforma", ""); y.Patron = p.S("rayopatron", "aro"); y.Radio = r * 1.4f; y.Alto = p.S("rayoforma", "") == "cielo" ? h * 1.6f : 0.5f;
                y.Tamano = 0.25f; y.Vida = 0.6f; y.Retardo = espera; y.Duracion = p.F("rayodur", 0.6f); y.Abanico = 0.4f;
                pasos.Add(y);
            }
            for (int i = 0; i < p.N("anillos"); i++)
            {
                var a = Fig("Anillo", color, r * (1.2f + 0.6f * i), 0.5f);
                a.Retardo = espera + i * 0.2f;
                pasos.Add(a);
            }
            if (p.B("cupula")) { var c = Fig("Cupula", color, r * 1.3f, 0.7f); c.Retardo = espera; pasos.Add(c); }
            if (p.S("sello").Length > 0) { var s = Sello(p.S("sello"), color, r * 2.8f, 1.6f); s.Retardo = espera; pasos.Add(s); }
            pasos.Add(Luz(color, r * 4f, 0.8f, espera));
            pasos.Add(Sonido("cofre"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n), r = p.Radio, v = p.Velocidad * azar.Entre(0.7f, 1.15f), a = azar.U() * Tau;
            pos = new Vector3(0f, 0.55f, 0f);
            switch (p.Patron)
            {
                case "fuente": vel = Plano(a) * (v * 0.25f) + new Vector3(0f, v, 0f); break;
                case "canones":
                {
                    float lado = i % 2 == 0 ? -1f : 1f;
                    pos = new Vector3(lado * r * 1.6f, 0.1f, 0f);
                    vel = new Vector3(-lado * v * 0.45f, v, azar.Entre(-0.4f, 0.4f));
                    break;
                }
                case "lluvia": pos = Plano(a) * (r * 1.5f * Mathf.Sqrt(azar.U())); pos.y = p.Alto * azar.Entre(0.9f, 1.1f); vel = new Vector3(0f, -0.3f, 0f); break;
                case "espiral": { var d = Plano(u * Tau * 3f + p.Lados * 2f); pos = d * (r * (0.2f + u)); pos.y = 0.3f + u * p.Alto; vel = new Vector3(-d.z, 0.4f, d.x) * (v * 0.3f); break; }
                case "corona": { var d = Plano(u * Tau); vel = d * (v * 0.7f) + new Vector3(0f, v * 0.45f, 0f); break; }
                case "abanico": { float g = (u - 0.5f) * 2.4f; vel = new Vector3(Mathf.Sin(g), Mathf.Cos(g), 0f) * v; break; }
                case "cascada": { var d = Plano(u * Tau); pos = d * (r * 0.4f) + new Vector3(0f, p.Alto, 0f); vel = d * (v * 0.35f) + new Vector3(0f, 0.5f, 0f); break; }
                default: vel = azar.EnEsfera().normalized * (v * 0.4f); break;
            }
        }
    }
}
