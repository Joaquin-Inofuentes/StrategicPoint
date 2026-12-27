using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // La normal es la linea de tiro (+Y avanza).
    // E: forma (recta|paralelas|cruzadas|abanico|converge|trenza|rebote|zigzag|caida|escalera|cono), lineas, tandas, remate.
    [FamiliaMil("trazadora", "Bocas de fuego")]
    public sealed class Familia_Trazadora : FamiliaFx
    {
        public override string Uso => "Balas trazadoras que avanzan por la linea de tiro (normal = direccion)";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "recta"), color = p.S("color", "rojo");
            int lineas = Mathf.Clamp(p.N("lineas", 1), 1, 12), tandas = Mathf.Max(1, p.N("tandas", 1));
            float largo = p.F("largo", 6f), ancho = p.F("ancho", 1.2f), ritmo = p.F("ritmo", 0.15f);
            const float vida = 0.6f, vuelo = vida * 0.35f;

            for (int k = 0; k < tandas; k++)
            {
                var c = Cinta(forma, color, ancho, vida, lineas);
                c.Alto = largo; c.Giro = p.F("torcer") * k; c.Lados = k; c.Tamano = p.S("remate") == "humo" ? 0.22f : 0.13f; c.Retardo = k * ritmo;
                pasos.Add(c);
                var h = Paso(TipoDePaso.Chorro, "Raya", color, Mathf.Min(10 * lineas, 120 / tandas));
                h.Forma = forma; h.Patron = "cabeza"; h.Lados = k; h.Cuenta = Mathf.Max(8, h.Cuenta); h.Radio = ancho; h.Alto = largo; h.Giro = c.Giro;
                h.Arrastre = lineas; h.Velocidad = 3f; h.Tamano = 0.22f; h.Vida = 0.18f; h.Retardo = c.Retardo; h.Duracion = vuelo;
                pasos.Add(h);
            }
            var fin = p.S("remate", "");
            if (fin == "chispas")
            {
                var s = Paso(TipoDePaso.Bola, "Chispa", "chispa", 40);
                s.Patron = "punta"; s.Alto = largo; s.Velocidad = 4f; s.Tamano = 0.08f; s.Vida = 0.5f; s.Retardo = vuelo;
                pasos.Add(s);
            }
            else if (fin == "aro")
            {
                var a = Malla("toro", color, ancho * 2.5f, 0.5f);
                a.Alto = 0.5f; a.Subida = largo / 0.5f * 0.5f; a.Retardo = 0.05f;
                pasos.Add(a);
            }
            else if (fin == "humo")
            {
                var s = Paso(TipoDePaso.Chorro, "Humo", "humoclaro", 40);
                s.Forma = forma; s.Patron = "cabeza"; s.Cuenta = 40; s.Radio = ancho; s.Alto = largo; s.Arrastre = lineas; s.Velocidad = 0.2f; s.Tamano = 0.24f; s.Vida = 0.7f; s.Duracion = vuelo; s.Retardo = 0.05f;
                pasos.Add(s);
            }
            var b = Paso(TipoDePaso.Chorro, "Destello", "fuegoclaro", 1);
            b.Velocidad = 0f; b.Tamano = 0.5f; b.Vida = 0.1f; b.Pulsos = tandas; b.Duracion = tandas > 1 ? ritmo * tandas : 0f; b.Cuenta = tandas;
            pasos.Add(b);
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Patron != "cabeza") { base.Pintar(l, f, p, pedido, fase); return; }
            int tajadas = Tajadas(p), k = tajadas <= 1 ? 0 : Mathf.Clamp(Mathf.RoundToInt(fase * (tajadas - 1)), 0, tajadas - 1);
            var azar = new AzarFx(f.Semilla, IndiceDe(f, p), k, pedido.Variacion);
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            for (int i = p.Cuenta * k / tajadas; i < p.Cuenta * (k + 1) / tajadas; i++)
            {
                Repartir(p, i, p.Cuenta, ref azar, out var pos, out var vel);
                l.Particula(p.Capa, m.Punto(pos), m.Dir(vel) * m.Escala, p.Tamano * m.Escala, p.Vida * azar.Entre(0.8f, 1.15f), color, 0f, 0f);
            }
        }

        // Copia i de n; tanda = p.Lados.
        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            int n = Mathf.Max(1, p.Tipo == TipoDePaso.Cinta ? p.Cuenta : lineasDe(p));
            float w = p.Radio, h = p.Alto, s = n == 1 ? 0f : copia / (float)(n - 1) * 2f - 1f, a = copia * Tau / n + p.Giro * Tau;
            switch (p.Forma)
            {
                case "paralelas": return Plano(p.Giro * Tau) * (s * w) + new Vector3(0f, h * t, 0f);
                case "cruzadas": return Plano(a) * (w * (1f - 2f * t)) + new Vector3(0f, h * t, 0f);
                case "abanico": return Plano(p.Giro * Tau) * (s * w * 2.5f * t) + new Vector3(0f, h * t, 0f);
                case "converge": return Plano(a) * (w * 2f * (1f - t)) + new Vector3(0f, h * t, 0f);
                case "trenza": return Plano(a + t * Tau * 2f) * (w * 0.7f) + new Vector3(0f, h * t, 0f);
                case "rebote":
                    return t < 0.55f ? new Vector3(0f, h * t, 0f) : new Vector3(0f, h * 0.55f, 0f) + (Plano(a) + new Vector3(0f, 0.15f, 0f)) * ((t - 0.55f) * h * 1.5f);
                case "zigzag": return Plano(a) * ((Mathf.PingPong(t * 5f, 1f) - 0.5f) * w) + new Vector3(0f, h * t, 0f);
                case "caida": return Plano(p.Giro * Tau) * (s * w * 0.4f + h * 0.55f * t * t) + new Vector3(0f, h * t * (1f - 0.35f * t), 0f);
                case "escalera": return Plano(p.Giro * Tau) * (s * w) + new Vector3(0f, h * t * (0.35f + 0.65f * (copia + 1f) / n), 0f);
                case "cono": return Plano(a) * (w * 2.2f * t) + new Vector3(0f, h * 0.6f * t, 0f);
                // recta: cada tanda se abre un poco (dispersion de la rafaga segun 'torcer')
                default: return Plano(a) * (n > 1 ? w * 0.15f : 0f) + new Vector3(h * t * Mathf.Sin(p.Giro * Tau), h * t, 0f);
            }
        }

        // En los pasos de particulas 'Arrastre' guarda la cantidad de lineas; no se usa como freno (ver Pintar).
        static int lineasDe(PasoFx p) => Mathf.Max(1, (int)p.Arrastre);

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == "cabeza")
            {
                int lineas = lineasDe(p), copia = i % lineas;
                float t = (i / lineas) / (float)Mathf.Max(1, (n - 1) / lineas);
                pos = Camino(p, copia, t);
                vel = (Camino(p, copia, Mathf.Min(1f, t + 0.02f)) - Camino(p, copia, Mathf.Max(0f, t - 0.02f))).normalized * p.Velocidad;
                return;
            }
            if (p.Patron == "punta")
            {
                pos = new Vector3(0f, p.Alto, 0f);
                vel = azar.EnEsfera().normalized * (p.Velocidad * azar.Entre(0.5f, 1.2f));
                return;
            }
            base.Repartir(p, i, n, ref azar, out pos, out vel);
        }
    }
}
