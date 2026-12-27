using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Telegrafico de carriles. En el paso: Radio = largo, Alto = desvio lateral, Subida = inicio a lo largo, Giro = rumbo.
    [FamiliaMil("aviso_linea", "Avisos y marcadores")]
    public sealed class Familia_AvisoLinea : FamiliaFx
    {
        public override string Uso => "Aviso de carril: carga, rayo perforante o bombardeo en linea";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("largo", 6f), a = p.F("ancho", 0.9f), t = p.F("carga", 1.1f);
            string c = p.S("color", "rojo");
            int n = p.N("n", 1);
            switch (p.S("modo", "simple"))
            {
                case "simple":      // un carril que se va llenando desde el origen
                    Carril(pasos, c, 0f, -r * 0.5f, 0.25f, r, a, t + 0.3f, 0f);
                    for (int i = 0; i < n; i++) Relleno(pasos, c, 0f, -r * 0.5f, 0.25f, r * (i + 1f) / n, a, t - t * i / n + 0.2f, t * i / n);
                    break;
                case "paralelos":
                    for (int i = 0; i < n; i++)
                    {
                        float d = (i - (n - 1) * 0.5f) * a * 1.6f;
                        Carril(pasos, c, d, -r * 0.5f, 0.25f, r, a, t + 0.3f, t * 0.2f * i);
                        Relleno(pasos, c, d, -r * 0.5f, 0.25f, r, a, t * 0.6f, t * 0.2f * i);
                    }
                    break;
                case "radial":      // cruz, aspa o estrella de carriles que salen del centro
                    for (int i = 0; i < n; i++)
                    {
                        float g = i / (float)n + p.F("rumbo") / 360f;
                        Carril(pasos, c, 0f, a * 0.5f, g, r * 0.5f, a, t + 0.3f, 0f);
                        Relleno(pasos, c, 0f, a * 0.5f, g, r * 0.5f, a, t * 0.6f, t * 0.4f);
                    }
                    break;
                case "te":          // tronco y travesano
                    Carril(pasos, c, 0f, -r * 0.5f, 0.25f, r, a, t + 0.3f, 0f);
                    Carril(pasos, c, -r * 0.5f, -r * 0.4f, 0f, r * 0.8f, a * n, t * 0.6f, t * 0.45f);
                    Relleno(pasos, c, -r * 0.5f, -r * 0.4f, 0f, r * 0.8f, a * n, t * 0.6f, t * 0.45f);
                    break;
                case "cadena":      // tramos que estallan uno tras otro a lo largo
                    for (int i = 0; i < n; i++)
                    {
                        float ini = -r * 0.5f + r * i / n;
                        Carril(pasos, c, 0f, ini, 0.25f, r / n * 0.75f, a, t + 0.3f, 0f);
                        Relleno(pasos, c, 0f, ini, 0.25f, r / n * 0.75f, a, t * 0.6f, t * i / n);
                        var m = Malla("domo", "naranja", a, 0.4f); m.Retardo = t * i / n + t * 0.4f; m.Patron = "en"; m.Subida = 0f; m.Lados = i; m.Radio = a;
                        m.Giro = ini + r / n * 0.4f;
                        pasos.Add(m);
                    }
                    break;
                case "pinza":       // dos carriles que entran desde los extremos y se encuentran
                    for (int i = 0; i < 2; i++)
                    {
                        float g = i == 0 ? 0.25f : 0.75f;
                        Carril(pasos, c, 0f, -r * 0.5f, g, r * 0.45f, a, t + 0.3f, 0f);
                        for (int k = 0; k < n; k++) Flecha(pasos, c, 0f, -r * 0.5f + r * 0.42f * (k + 0.5f) / n, g, a * 0.9f, t - t * k / n, t * k / n);
                    }
                    break;
                case "flechas":     // carril con flechas que corren hacia delante
                    Carril(pasos, c, 0f, -r * 0.5f, 0.25f, r, a, t + 0.3f, 0f);
                    for (int k = 0; k < n; k++) Flecha(pasos, c, 0f, -r * 0.5f + r * (k + 0.5f) / n, 0.25f, a, 0.4f, t * k / n);
                    break;
                case "durmientes":  // via: dos rieles y travesanos que caen en orden
                    Carril(pasos, c, 0f, -r * 0.5f, 0.25f, r, a, t + 0.3f, 0f);
                    for (int k = 0; k < n; k++)
                        Linea(pasos, c, -a, -r * 0.5f + r * (k + 0.5f) / n, 0f, a * 2f, t - t * k / n + 0.2f, t * k / n, 0.14f);
                    break;
                case "bombardeo":   // hilera de proyectiles cayendo sobre el carril
                    Carril(pasos, c, 0f, -r * 0.5f, 0.25f, r, a, t + 0.3f, 0f);
                    var g2 = Paso(TipoDePaso.Lluvia, "Raya", c, 80);
                    g2.Forma = "hilera"; g2.Radio = r; g2.Alto = 5f; g2.Velocidad = 9f; g2.Tamano = 0.14f; g2.Vida = 0.55f; g2.Duracion = t; g2.Pulsos = n;
                    pasos.Add(g2);
                    break;
                default:            // "zigzag": carril quebrado
                    for (int i = 0; i < n; i++)
                    {
                        float lado = i % 2 == 0 ? 1f : -1f, tramo = r / n;
                        var seg = Cinta("diagonal", c, tramo, t + 0.3f - t * 0.7f * i / n);
                        seg.Alto = lado * a; seg.Subida = -r * 0.5f + tramo * i; seg.Retardo = t * 0.7f * i / n; seg.Duracion = 0.15f; seg.Tamano = 0.3f;
                        pasos.Add(seg);
                    }
                    break;
            }
            var l = Luz(c, r, 0.3f, t); pasos.Add(l);
            var chispas = Paso(TipoDePaso.Chorro, "Chispa", "blanco", 24);
            chispas.Forma = "hilera"; chispas.Radio = r * 0.8f; chispas.Velocidad = 2.5f; chispas.Retardo = t; chispas.Vida = 0.3f; chispas.Tamano = 0.08f;
            pasos.Add(chispas);
        }

        static void Linea(List<PasoFx> pasos, string c, float desvio, float inicio, float giro, float largo, float vida, float retardo, float grosor)
        {
            var b = Cinta("tramo", c, largo, vida);
            b.Alto = desvio; b.Subida = inicio; b.Giro = giro; b.Retardo = retardo; b.Duracion = 0.2f; b.Tamano = grosor;
            pasos.Add(b);
        }

        static void Carril(List<PasoFx> pasos, string c, float desvio, float inicio, float giro, float largo, float ancho, float vida, float retardo)
        {
            Linea(pasos, c, desvio - ancho * 0.5f, inicio, giro, largo, vida, retardo, 0.08f);
            Linea(pasos, c, desvio + ancho * 0.5f, inicio, giro, largo, vida, retardo, 0.08f);
        }

        static void Relleno(List<PasoFx> pasos, string c, float desvio, float inicio, float giro, float largo, float ancho, float vida, float retardo)
        {
            var f = Fig("Linea", c, largo, vida);
            f.Alto = desvio; f.Subida = inicio; f.Giro = giro; f.Tamano = ancho; f.Retardo = retardo; f.Patron = "carril";
            pasos.Add(f);
        }

        static void Flecha(List<PasoFx> pasos, string c, float desvio, float inicio, float giro, float tam, float vida, float retardo)
        {
            var s = Sello("flecha", c, tam, vida);
            s.Alto = desvio; s.Subida = inicio; s.Giro = giro; s.Retardo = retardo; s.Patron = "carril";
            pasos.Add(s);
        }

        // Punto a 'avance' del centro en el rumbo g, corrido 'desvio' al costado.
        static Vector3 En(float g, float avance, float desvio) => Plano(g * Tau) * avance + Plano(g * Tau + Mathf.PI * 0.5f) * desvio;

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma == "tramo") return En(p.Giro, p.Subida + p.Radio * t, p.Alto);
            if (p.Forma == "diagonal") return En(0.25f, p.Subida + p.Radio * t, p.Alto * (t * 2f - 1f));
            return base.Camino(p, copia, t);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Forma != "hilera") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            // Las tandas avanzan por el carril en orden.
            float u = (i + azar.U()) / n;
            pos = new Vector3(azar.Entre(-0.2f, 0.2f), p.Tipo == TipoDePaso.Lluvia ? p.Alto : 0f, (u - 0.5f) * p.Radio);
            vel = new Vector3(0f, p.Tipo == TipoDePaso.Lluvia ? -p.Velocidad : p.Velocidad * azar.Entre(0.4f, 1.2f), 0f);
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            if (p.Patron == "carril")
            {
                var pos = m.Punto(En(p.Giro, p.Subida, p.Alto));
                var dir = Plano(p.Giro * Tau);
                if (p.Tipo == TipoDePaso.Figura)
                    l.Figura("Linea", pos, m.Dir(dir), p.Tamano * m.Escala, p.Tamano * m.Escala, p.Vida, color, 0f, p.Radio * m.Escala);
                else
                    l.Sello(p.Forma, pos, m.Y, p.Tamano * m.Escala, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, p.Vida, color);
                return;
            }
            if (p.Patron == "en")
            {
                var fin = new Vector3(p.Radio, p.Radio * 0.8f, p.Radio) * m.Escala;
                l.Malla(p.Forma, m.Punto(new Vector3(0f, 0f, p.Giro)), 0f, 0f, fin * 0.2f, fin, p.Vida, color, 0f);
                return;
            }
            base.Pintar(l, f, p, pedido, fase);
        }
    }
}
