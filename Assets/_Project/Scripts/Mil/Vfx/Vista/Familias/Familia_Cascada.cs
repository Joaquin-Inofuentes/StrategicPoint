using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Cortina que cae desde un borde y niebla abajo. E: forma del borde, hilos, escalones, niebla, vetas, arcoiris, rocas.
    [FamiliaMil("cascada", "Agua, barro, nieve y clima")]
    public sealed class Familia_Cascada : FamiliaFx
    {
        public override string Uso => "Caida de agua en represa, desague o barranco";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float ancho = p.F("ancho", 2f), alto = p.F("alto", 3f), v = p.F("vel", 0.8f), dur = p.F("dur", 2.5f);
            string color = p.S("color", "agua"), borde = p.S("borde", "linea");
            int escalones = Mathf.Max(1, p.N("escalones", 1));
            float hs = alto / escalones, caida = Mathf.Sqrt(2f * hs / 9.81f);
            for (int e = 0; e < escalones; e++)
            {
                var g = Paso(TipoDePaso.Lluvia, "Gota", color, p.N("gotas", 240) / escalones);
                g.Forma = borde; g.Lados = p.N("hilos"); g.Radio = ancho * 0.5f * (1f + e * p.F("ensancha", 0f));
                g.Alto = hs * (escalones - e); g.Velocidad = v; g.Giro = e * v * caida; g.Tamano = escalones > 1 || ancho < 1f ? 0.2f : 0.12f; g.Vida = caida * 0.95f; g.Duracion = dur;
                pasos.Add(g);
                if (p.N("niebla", 40) > 0)
                {
                    var n = Paso(TipoDePaso.Chorro, "Niebla", "blanco", p.N("niebla", 40) / escalones);
                    n.Forma = "niebla_" + borde; n.Lados = p.N("hilos"); n.Radio = g.Radio; n.Alto = hs * (escalones - 1 - e); n.Giro = (e + 1) * v * caida;
                    n.Velocidad = p.F("bruma", 0.6f); n.Tamano = escalones > 1 ? 0.28f : 0.45f; n.Vida = 0.9f; n.Retardo = caida * (e + 1) * 0.8f; n.Duracion = dur;
                    pasos.Add(n);
                }
            }
            for (int e = 0; escalones > 1 && e < escalones; e++)    // labio y lamina de cada escalon
            {
                var c = Cinta(borde, color, ancho * 0.5f * (1f + e * p.F("ensancha", 0f)), dur + 0.3f, 6);
                c.Alto = hs; c.Subida = hs * (escalones - 1 - e); c.Giro = e * v * caida; c.Velocidad = v * caida; c.Duracion = 0.5f; c.Tamano = 0.09f;
                pasos.Add(c);
            }
            if (p.N("vetas") > 0)
            {
                var c = Cinta(borde, color, ancho * 0.5f, dur + 0.3f, p.N("vetas"));
                c.Alto = alto; c.Velocidad = v * Mathf.Sqrt(2f * alto / 9.81f); c.Lados = p.N("hilos"); c.Duracion = 0.5f; c.Tamano = 0.07f;
                pasos.Add(c);
            }
            if (p.B("arcoiris"))
            {
                var colores = new[] { "rojo", "amarillo", "verde", "azul" };
                for (int i = 0; i < colores.Length; i++)
                {
                    var a = Cinta("domo_iris", colores[i], ancho * 0.7f - i * 0.08f, dur, 1);
                    a.Alto = alto * 0.25f; a.Retardo = 0.6f; a.Duracion = 0.6f;
                    pasos.Add(a);
                }
            }
            if (p.N("rocas") > 0)
            {
                var m = Malla("piramide", "piedra", Mathf.Min(1f, ancho * 0.6f), dur + 0.8f, p.N("rocas"));
                m.Patron = "linea"; m.Tamano = 0.3f; m.Alto = 0.7f;
                pasos.Add(m);
            }
            for (int i = 0; i < p.N("aros"); i++)
            {
                var f = Fig("Anillo", color, ancho * 0.5f + 0.4f * i, 1f);
                f.Retardo = caida * escalones + i * 0.4f;
                pasos.Add(f);
            }
            pasos.Add(Sonido("cascada"));
        }

        // Punto del borde para s en 0..1 (radio r) y hacia donde salta el agua.
        static Vector3 Borde(string forma, float s, float r, int hilos, out Vector3 salida)
        {
            salida = new Vector3(0f, 0f, 1f);
            float x = s * 2f - 1f;
            switch (forma)
            {
                case "herradura": { var d = Plano(Mathf.PI * (1f + s)); salida = -d; return d * r; }
                case "sumidero": { var d = Plano(s * Tau); salida = -d; return d * r; }
                case "torre": { var d = Plano(s * Tau); salida = d; return d * (r * 0.35f); }
                case "doble": return new Vector3((x < 0f ? -1f : 1f) * (0.65f + (Mathf.Repeat(s * 2f, 1f) - 0.5f) * 0.45f) * r, 0f, 0f);
                case "hilos":
                {
                    int k = Mathf.Max(2, hilos), j = Mathf.Min(k - 1, (int)(s * k));
                    return new Vector3((j / (float)(k - 1) * 2f - 1f) * r + (Mathf.Repeat(s * k, 1f) - 0.5f) * 0.1f, 0f, 0f);
                }
                case "uve":    // vertedero en V: los chorros se cruzan al frente
                    salida = new Vector3(x < 0f ? 0.6f : -0.6f, 0f, 0.8f);
                    return new Vector3(x * r, 0f, (Mathf.Abs(x) - 0.5f) * r);
                case "esquina":
                {
                    if (s < 0.5f) { salida = new Vector3(0f, 0f, 1f); return new Vector3((s * 4f - 1f) * r, 0f, 0f); }
                    salida = new Vector3(1f, 0f, 0f); return new Vector3(r, 0f, -(s - 0.5f) * 4f * r);
                }
                default: return new Vector3(x * r, 0f, 0f);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            bool bruma = p.Forma.StartsWith("niebla_");
            string forma = bruma ? p.Forma.Substring(7) : p.Forma;
            var q = Borde(forma, azar.U(), p.Radio, p.Lados, out var salida);
            var ruido = azar.EnEsfera();
            if (bruma)
            {
                pos = q + salida * p.Giro + new Vector3(ruido.x * 0.25f, p.Alto + 0.1f, ruido.z * 0.25f);
                vel = (salida + new Vector3(ruido.x, 0.5f, ruido.z)) * p.Velocidad;
                return;
            }
            pos = q + salida * p.Giro + new Vector3(0f, p.Alto, 0f) + ruido * 0.06f;
            vel = salida * (p.Velocidad * azar.Entre(0.8f, 1.15f));
        }

        // Las vetas se dibujan una sola vez (la primera tajada); la Duracion solo marca el revelado.
        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Cinta || fase <= 0f) base.Pintar(l, f, p, pedido, fase);
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma == "domo_iris") return new Vector3(Mathf.Cos(t * Mathf.PI) * p.Radio, p.Alto + Mathf.Sin(t * Mathf.PI) * p.Radio, p.Radio * 0.6f);
            var q = Borde(p.Forma, (copia + 0.5f) / Mathf.Max(1, p.Cuenta), p.Radio, p.Lados, out var salida);
            return q + salida * (p.Giro + p.Velocidad * t) + new Vector3(0f, p.Subida + p.Alto * (1f - t * t), 0f);
        }
    }
}
