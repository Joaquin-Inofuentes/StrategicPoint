using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Disparo contra un vidrio (el plano del vidrio es XZ): esquirlas en estrella radial y telarana de grietas en cintas.
    // E: forma (reparto de las esquirlas), esquirlas, puntas, rayos y vueltas de la telarana, red (su dibujo), focos.
    [FamiliaMil("impacto_vidrio", "Impactos")]
    public sealed class Familia_ImpactoVidrio : FamiliaFx
    {
        public override string Uso => "Impacto de bala contra vidrio o parabrisas";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.8f), v = p.F("vel", 4f);
            string red = p.S("red", "telarana");
            int puntas = p.N("puntas", 6);
            var esquirlas = Paso(TipoDePaso.Chorro, p.S("capa", "Triangulo"), "vidrio", p.N("esquirlas", 30));
            esquirlas.Patron = "#" + p.S("forma", "estrella"); esquirlas.Lados = puntas; esquirlas.Radio = r * 0.1f; esquirlas.Velocidad = v;
            esquirlas.Abanico = p.F("abanico", 0.04f); esquirlas.Tamano = p.F("grano", 0.08f); esquirlas.Vida = p.F("vida", 0.65f);
            esquirlas.Arrastre = p.F("freno", 0.25f); esquirlas.Gravedad = p.F("peso", -0.6f);
            esquirlas.Subida = p.F("salto");
            pasos.Add(esquirlas);

            int rayos = p.N("rayos", 8);
            if (rayos > 0)
            {
                var radios = Cinta("#radio_" + red, "vidrio", r * p.F("tela", 1f), 1f, rayos);
                radios.Lados = puntas; radios.Tamano = p.F("linea", 0.04f);
                pasos.Add(radios);
            }
            int vueltas = p.N("vueltas", 3);
            if (vueltas > 0)
            {
                var anillos = Cinta("#vuelta_" + red, "blanco", r * p.F("tela", 1f), 1f, vueltas);
                anillos.Lados = p.N("lados", Mathf.Max(3, rayos)); anillos.Tamano = p.F("linea", 0.04f) * 0.8f; anillos.Retardo = 0.04f;
                pasos.Add(anillos);
            }
            if (p.N("focos") > 0)
            {
                var g = Sello("grieta", "blanco", r * p.F("foco", 0.6f), 0.9f, p.N("focos"));
                if (p.N("focos") > 1) { g.Patron = p.S("disposicion", "linea"); g.Radio = r; }
                pasos.Add(g);
            }
            if (p.B("destello"))
            {
                var d = Paso(TipoDePaso.Chorro, "Destello", "blanco", 1);
                d.Velocidad = 0f; d.Tamano = r * 0.5f; d.Vida = 0.12f;
                pasos.Add(d);
            }
            pasos.Add(Sonido("impacto_vidrio"));
        }

        // Telarana en el plano XZ. "#radio_X": brazos que salen del centro. "#vuelta_X": cuerdas entre brazos.
        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            bool radio = p.Forma.StartsWith("#radio_");
            string red = p.Forma.Substring(p.Forma.IndexOf('_') + 1);
            float u = copia / (float)Mathf.Max(1, p.Cuenta);
            if (radio)
            {
                float a = u * Tau + 0.2f, largo = p.Radio, r = 0.12f + 0.88f * t;
                switch (red)
                {
                    case "sector": a = (copia / Mathf.Max(1f, p.Cuenta - 1f)) * Mathf.PI * 0.6f + Mathf.PI * 0.2f; largo *= 1.2f; break;
                    case "desigual": largo *= copia % 3 == 0 ? 1.3f : 0.45f; break;
                    case "quebrada": a += Mathf.PingPong(t * 4f, 1f) * 0.35f - 0.17f; break;
                    case "curva": a += t * t * 1.6f; break;
                    case "horizontal": a = (copia & 1) * Mathf.PI + ((copia / 2) - (p.Cuenta / 4f)) * 0.12f; largo *= 1.4f; break;
                    case "doble": { var c = new Vector3(((copia & 1) * 2 - 1) * p.Radio * 0.7f, 0f, 0f); return c + Plano((copia / 2) * Tau * 2f / p.Cuenta + 0.4f) * (p.Radio * 0.65f * t); }
                    case "corona": r = 0.55f + 0.55f * t; break;
                }
                return Plano(a) * (largo * r);
            }
            float f = (copia + 1f) / p.Cuenta;
            int lados = Mathf.Max(3, p.Lados);
            float desde = 0.2f, arco = Tau, rad = p.Radio * f * 0.85f;
            Vector3 centro = Vector3.zero;
            if (red == "sector") { desde = Mathf.PI * 0.2f; arco = Mathf.PI * 0.6f; rad *= 1.3f; }
            else if (red == "doble") { centro = new Vector3(((copia & 1) * 2 - 1) * p.Radio * 0.7f, 0f, 0f); rad = p.Radio * (copia / 2 + 1) / ((p.Cuenta + 1) / 2) * 0.55f; }
            else if (red == "horizontal") { var q = Plano(t * Tau) * rad; q.z *= 0.35f; q.x *= 1.4f; return q; }
            float s = t * lados; int k = (int)s; s -= k;
            var p0 = Plano(desde + k * arco / lados);
            var p1 = Plano(desde + (k + 1) * arco / lados);
            var pt = Vector3.Lerp(p0, p1, s) * rad;
            if (red == "curva") pt = Plano(desde + t * arco) * (rad * (0.45f + 0.75f * t));     // espiral
            return centro + pt;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("#")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad;
            int s = Mathf.Max(3, p.Lados);
            float rama = (i % s) * Tau / s + 0.2f, paso = (i / s + 1f) / Mathf.Max(1f, n / s);
            pos = Vector3.zero;
            Vector3 d;
            switch (p.Patron)
            {
                case "#estrella": d = Plano(rama) * paso + new Vector3(0f, 0.12f, 0f); break;
                case "#contorno":
                {
                    float t = u * s * 2f; int c = (int)t; t -= c;
                    d = Vector3.Lerp(Plano(c * Mathf.PI / s) * ((c & 1) == 0 ? 1f : 0.35f), Plano((c + 1) * Mathf.PI / s) * ((c & 1) == 0 ? 0.35f : 1f), t); break;
                }
                case "#aro": d = Plano(u * Tau) + new Vector3(0f, 0.05f, 0f); break;
                case "#sector": d = Plano(Mathf.PI * (0.2f + 0.6f * (i % s) / (s - 1f))) * paso * 1.2f + new Vector3(0f, 0.2f, 0f); break;
                case "#salida": d = Plano(rama) * paso * 0.45f + new Vector3(0f, 1.1f - paso * 0.3f, 0f); break;
                case "#franja": d = new Vector3(u * 2f - 1f, 0.15f, azar.Entre(-0.08f, 0.08f)) * 1.2f; break;
                case "#dos": { float x = (i & 1) * 2 - 1; pos = new Vector3(x * p.Radio * 7f, 0f, 0f); d = Plano((i / 2 % s) * Tau / s) * ((i / 2 / s + 1f) / Mathf.Max(1f, n / 2 / s)) * 0.6f; break; }
                case "#espiral": d = Plano(u * Tau * 2.5f) * (0.15f + u); break;
                case "#derrame": pos = Plano(rama) * p.Radio * 3f; d = new Vector3(azar.Entre(-0.15f, 0.15f), 0.1f, -azar.Entre(0.3f, 1f)); break;
                case "#desigual": d = Plano(rama) * paso * ((i % s) % 3 == 0 ? 1.5f : 0.4f) + new Vector3(0f, 0.1f, 0f); break;
                default: d = Plano(u * Tau); break;
            }
            vel = (d + azar.EnEsfera() * p.Abanico) * v;
        }
    }
}
