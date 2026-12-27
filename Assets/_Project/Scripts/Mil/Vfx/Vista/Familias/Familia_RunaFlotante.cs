using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Runas que orbitan: la orbita se dibuja en rafagas, cada una con las runas un poco mas avanzadas.
    // E: orbita (trayectoria), runas, estela, sello.
    [FamiliaMil("runa_flotante", "Electricidad, energia y arcano")]
    public sealed class Familia_RunaFlotante : FamiliaFx
    {
        public override string Uso => "Runas orbitando: aura de hechicero, carga de reliquia";

        // Posicion (unidades de radio) de la runa j de n en el instante t (0..1).
        static Vector3 Orbita(string orbita, int j, int n, float t)
        {
            float u = j / (float)n, a = u * Tau + t * Tau * 0.6f;
            switch (orbita)
            {
                case "aro": return Plano(a) + new Vector3(0f, 1.1f, 0f);
                case "rueda": return new Vector3(Mathf.Cos(a), 1.3f + Mathf.Sin(a), 0f);
                case "atomo":
                {
                    int k = j % 3;
                    float b = (j / 3) * Tau / Mathf.Max(1, n / 3) + t * Tau;
                    var v = new Vector3(Mathf.Cos(b), Mathf.Sin(b) * 0.87f, Mathf.Sin(b) * 0.5f);
                    float g = k * Tau / 3f;
                    return new Vector3(v.x * Mathf.Cos(g) - v.z * Mathf.Sin(g), 1.2f + v.y, v.x * Mathf.Sin(g) + v.z * Mathf.Cos(g));
                }
                case "contra":
                {
                    bool alto = j % 2 == 0;
                    return Plano((j / 2) * Tau / Mathf.Max(1, n / 2) + (alto ? 1f : -1f) * t * Tau * 0.7f) * (alto ? 0.6f : 1.4f) + new Vector3(0f, alto ? 2f : 0.5f, 0f);
                }
                case "helice": return Plano(u * Tau * 2f + t * Tau) * 0.8f + new Vector3(0f, Mathf.Repeat(u + t * 0.5f, 1f) * 2.8f, 0f);
                case "converge": return Plano(a + t * Tau) * (2f * (1f - t) + 0.15f) + new Vector3(0f, 0.4f + t * 1.4f, 0f);
                case "ocho": { float b = a * 1f; return new Vector3(Mathf.Sin(b) * 1.8f, 1.2f, Mathf.Sin(b) * Mathf.Cos(b) * 1.6f); }
                case "columnas": { int k = j % 4; return Plano(k * Tau / 4f + t * 1.5f) * 1.3f + new Vector3(0f, Mathf.Repeat((j / 4) / (float)Mathf.Max(1, n / 4) + t, 1f) * 2.4f, 0f); }
                case "expande": return Plano(a) * (0.25f + 1.9f * t) + new Vector3(0f, 0.3f, 0f);
                case "lluvia": return Plano(j * Aureo) * (0.4f + 0.9f * u) + new Vector3(0f, 2.8f * (1f - Mathf.Repeat(t * 1.3f + j * 0.37f, 1f)), 0f);
                default:    // corona: sube y baja alternada sobre la cabeza
                    return Plano(u * Tau + t * 1.2f) * 0.9f + new Vector3(0f, 2.2f + (j % 2 == 0 ? 1f : -1f) * 0.45f * Mathf.Sin(t * Tau * 2f), 0f);
            }
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string orbita = p.S("orbita", "aro"), color = p.S("color", "arcano");
            float r = p.F("radio", 1.2f), dur = p.F("dur", 2f);
            int runas = p.N("runas", 6);
            var glifos = Paso(TipoDePaso.Chorro, "Runa", color, runas * 16);
            glifos.Patron = "orbita:" + orbita; glifos.Lados = runas; glifos.Radio = r; glifos.Velocidad = 0.05f; glifos.Tamano = 0.3f * r; glifos.Vida = dur / 16f * 1.8f;
            glifos.Duracion = dur; glifos.Pulsos = 16;
            pasos.Add(glifos);
            if (p.B("estela"))
            {
                var c = Cinta("orbita:" + orbita, color, r, dur, Mathf.Min(runas, 8));
                c.Lados = runas; c.Duracion = dur * 0.6f; c.Tamano = 0.04f * r;
                pasos.Add(c);
            }
            string sello = p.S("sello", "");
            if (sello.Length > 0) pasos.Add(Sello(sello, color, r * 2.4f, dur));
            if (p.B("nucleo"))
            {
                var m = Malla("cristal", color, r * 0.6f, dur);
                m.Alto = r * 1.6f;
                pasos.Add(m);
            }
            pasos.Add(Luz(color, r * 3f, dur));
            pasos.Add(Sonido("arcano"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (!p.Forma.StartsWith("orbita:")) return base.Camino(p, copia, t);
            return Orbita(p.Forma.Substring(7), copia, p.Lados, t * 0.6f) * p.Radio;
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Chorro || !p.Patron.StartsWith("orbita:")) { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            string orbita = p.Patron.Substring(7);
            for (int j = 0; j < p.Lados; j++)
            {
                var a = Orbita(orbita, j, p.Lados, fase) * p.Radio;
                var b = Orbita(orbita, j, p.Lados, fase + 0.01f) * p.Radio;
                var vel = (b - a).sqrMagnitude < p.Radio * p.Radio * 0.04f ? (b - a).normalized * p.Velocidad : Vector3.zero;
                l.Particula(p.Capa, m.Punto(a), m.Dir(vel) * m.Escala, p.Tamano * m.Escala, p.Vida, color, p.Gravedad, 0f);
            }
        }
    }
}
