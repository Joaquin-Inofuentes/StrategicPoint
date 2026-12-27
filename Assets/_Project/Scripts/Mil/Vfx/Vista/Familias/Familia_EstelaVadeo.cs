using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Estela en V de quien avanza por el agua (avanza hacia +X). E: recorrido, vadeadores, formacion, brazos, salpicones, pasos, ondas.
    [FamiliaMil("estela_vadeo", "Agua, barro, nieve y clima")]
    public sealed class Familia_EstelaVadeo : FamiliaFx
    {
        public override string Uso => "Estela de infanteria o vehiculo vadeando un curso de agua";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 4f), ang = p.F("angulo", 0.5f), dur = p.F("dur", 1.8f);
            string color = p.S("color", "agua"), camino = p.S("camino", "recta"), formacion = p.S("formacion", "lado");
            int k = p.N("vadeadores", 1);
            var espuma = Paso(TipoDePaso.Chorro, "Niebla", "blanco", p.N("espuma", 150));
            espuma.Forma = camino; espuma.Patron = formacion; espuma.Lados = k; espuma.Radio = largo; espuma.Abanico = ang;
            espuma.Velocidad = p.F("abre", 0.9f); espuma.Tamano = p.F("grosor", 0.22f); espuma.Vida = p.F("vida", 1.5f); espuma.Duracion = dur;
            pasos.Add(espuma);
            if (p.N("brazos", 2) > 0)
            {
                var c = Cinta(camino, color, largo, 1.4f, k * p.N("brazos", 2));
                c.Patron = formacion; c.Lados = k; c.Abanico = ang; c.Duracion = dur * 0.8f; c.Retardo = 0.1f; c.Tamano = 0.09f; c.Pulsos = p.N("brazos", 2);
                pasos.Add(c);
            }
            if (p.N("salpicones") > 0)
            {
                var g = Paso(TipoDePaso.Chorro, "Gota", color, p.N("salpicones"));
                g.Forma = camino; g.Patron = formacion; g.Lados = k; g.Radio = largo; g.Alto = p.F("salto", 2f); g.Velocidad = 0.6f;
                g.Tamano = 0.09f; g.Vida = 0.5f; g.Duracion = dur; g.Pulsos = p.N("zancadas");
                pasos.Add(g);
            }
            int ondas = p.N("ondas");
            for (int i = 0; i < ondas; i++)
            {
                // Ondas que quedan donde pisa, a lo largo del recorrido.
                float u = (i + 0.5f) / ondas;
                var q = Punto(camino, formacion, i % k, k, u, largo);
                var a = Fig("Anillo", color, p.F("onda", 0.7f), 0.9f);
                a.Retardo = dur * u; a.Subida = q.x; a.Gravedad = q.z;
                pasos.Add(a);
            }
            pasos.Add(Sonido("chapoteo"));
        }

        // Posicion del vadeador w (de k) con avance u en 0..1.
        static Vector3 Punto(string camino, string formacion, int w, int k, float u, float largo)
        {
            float x = (u - 0.5f) * largo, z = 0f;
            switch (camino)
            {
                case "curva": z = (u * u - 0.33f) * largo * 0.6f; break;
                case "zigzag": z = (Mathf.PingPong(u * 3f, 1f) - 0.5f) * largo * 0.35f; break;
                case "nado": z = Mathf.Sin(u * Tau * 2.5f) * largo * 0.09f; break;
                case "giro": x = Mathf.Cos(u * Tau * 0.8f) * largo * 0.35f; z = Mathf.Sin(u * Tau * 0.8f) * largo * 0.35f; break;
            }
            float c = w - (k - 1) * 0.5f;
            switch (formacion)
            {
                case "lado": z += c * 1.3f; break;
                case "fila": x -= w * 1.4f; break;
                case "cunia": x -= Mathf.Abs(c) * 1.2f; z += c * 1.2f; break;
                case "cruce": if (w % 2 == 1) { x = -x; z += 1.2f; } break;
            }
            return new Vector3(x, 0.03f, z);
        }

        // Normal del recorrido (hacia un costado).
        static Vector3 Costado(string camino, string formacion, int w, int k, float u, float largo)
        {
            var d = Punto(camino, formacion, w, k, u + 0.02f, largo) - Punto(camino, formacion, w, k, u - 0.02f, largo);
            return new Vector3(-d.z, 0f, d.x).normalized;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int k = Mathf.Max(1, p.Lados);
            float u = i / (float)Mathf.Max(1, n);
            int w = (i / 2) % k;
            float lado = i % 2 == 0 ? 1f : -1f;
            var q = Punto(p.Forma, p.Patron, w, k, u, p.Radio);
            var c = Costado(p.Forma, p.Patron, w, k, u, p.Radio);
            var ruido = azar.EnEsfera();
            pos = q + c * (lado * 0.12f) + ruido * 0.05f;
            if (p.Capa == "Gota") vel = c * (lado * p.Velocidad) + new Vector3(ruido.x * 0.3f, p.Alto * azar.Entre(0.6f, 1.1f), ruido.z * 0.3f);
            else vel = c * (lado * p.Velocidad * Mathf.Tan(p.Abanico)) + new Vector3(ruido.x * 0.05f, 0f, ruido.z * 0.05f);
        }

        // Brazos de la V: salen de la posicion final y se abren hacia atras. Con un solo brazo por vadeador, va por el eje.
        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            int k = Mathf.Max(1, p.Lados), brazos = Mathf.Max(1, p.Pulsos), w = copia % k, b = copia / k;
            float u = 1f - t * 0.85f;
            float lado = brazos == 1 ? 0f : (b % 2 == 0 ? 1f : -1f) * (1f + b / 2 * 1.1f);
            var q = Punto(p.Forma, p.Patron, w, k, u, p.Radio);
            return q + Costado(p.Forma, p.Patron, w, k, u, p.Radio) * (lado * t * p.Radio * 0.6f * Mathf.Tan(p.Abanico));
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo == TipoDePaso.Cinta)
            {
                if (fase > 0f) return;    // los brazos se dibujan una sola vez
                var mc = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
                var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
                for (int i = 0; i < Mathf.Clamp(p.Cuenta, 1, 12); i++)
                {
                    var puntos = new Vector3[24];
                    for (int j = 0; j < puntos.Length; j++) puntos[j] = mc.Punto(Camino(p, i, j / 23f));
                    l.Cinta(puntos, color, p.Tamano * mc.Escala, p.Vida, p.Duracion);
                }
                return;
            }
            if (p.Tipo == TipoDePaso.Figura)
            {
                var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
                var corrido = new PedidoFx(m.Punto(new Vector3(p.Subida, 0f, p.Gravedad)), pedido.Normal, pedido.Escala, pedido.Tinte, pedido.Sigue, pedido.Variacion);
                base.Pintar(l, f, p, corrido, fase);
                return;
            }
            base.Pintar(l, f, p, pedido, fase);
        }
    }
}
