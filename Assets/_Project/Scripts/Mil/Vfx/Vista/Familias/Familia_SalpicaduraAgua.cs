using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Algo cae al agua: corona de gotas, anillos y, segun la ficha, chorro central, rebotes o doble corona.
    // E: patron de la corona, puntas, anillos, coronas, rebotes, chorro, labio (malla), domo, niebla, sesgo.
    [FamiliaMil("salpicadura_agua", "Agua, barro, nieve y clima")]
    public sealed class Familia_SalpicaduraAgua : FamiliaFx
    {
        public override string Uso => "Salpicadura al caer un cuerpo, proyectil o gota en agua";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.6f), v = p.F("vel", 4f), elev = p.F("elev", 1f);
            string color = p.S("color", "agua"), patron = p.S("patron", "aro");
            int rebotes = p.N("rebotes", 1), coronas = p.N("coronas", 1);
            for (int b = 0; b < rebotes; b++)
            {
                // Cada rebote cae mas adelante, mas chico y mas tarde.
                float x = b * p.F("paso", 1.4f), k = 1f - b * 0.22f, t = b * p.F("ritmo", 0.22f);
                for (int c = 0; c < coronas; c++)
                {
                    var g = Paso(TipoDePaso.Corona, "Gota", color, Mathf.Min(300, p.N("gotas", 60) * 2) / (rebotes * coronas));
                    g.Forma = p.B("sesgo") ? "sesgada" : "corona"; g.Patron = patron; g.Lados = p.N("puntas", 6);
                    g.Radio = r * k * (1f - 0.55f * c); g.Velocidad = v * k * (1f + 0.45f * c); g.Abanico = elev + 0.25f * c; g.Alto = x;
                    g.Tamano = 0.15f; g.Vida = 0.85f; g.Retardo = t + c * 0.2f;
                    pasos.Add(g);
                }
                for (int a = 0; a < p.N("anillos", 2); a++)
                {
                    var f = Fig("Anillo", color, r * k * (1.6f + 0.8f * a), 0.7f);
                    f.Retardo = t + a * p.F("entre", 0.16f); f.Subida = x;
                    pasos.Add(f);
                }
            }
            if (p.N("chorro") > 0)
            {
                var j = Paso(TipoDePaso.Chorro, "Gota", color, p.N("chorro"));
                j.Forma = "chorro"; j.Radio = r * 0.12f; j.Velocidad = v * p.F("fuerza", 1.3f); j.Tamano = 0.18f; j.Vida = 0.9f;
                j.Retardo = p.F("demora", 0.25f); j.Duracion = 0.15f;
                pasos.Add(j);
            }
            if (p.N("labio") > 0)
            {
                var m = Malla(p.S("malla", "tubo"), color, r * 2f, 0.5f);
                m.Alto = p.F("altolabio", 1.2f);
                pasos.Add(m);
            }
            if (p.B("domo")) { var d = Fig("Cupula", color, r * 0.8f, 0.4f); pasos.Add(d); }
            if (p.N("niebla") > 0)
            {
                var n = Paso(TipoDePaso.Corona, "Niebla", color, p.N("niebla"));
                n.Forma = "corona"; n.Patron = patron; n.Lados = p.N("puntas", 6); n.Radio = r * 0.5f; n.Velocidad = v * 0.35f; n.Abanico = 0.2f;
                n.Tamano = r * 0.16f; n.Vida = 0.9f;
                pasos.Add(n);
            }
            if (p.B("sello")) pasos.Add(Sello("aro_suelo", "aguaoscura", r * 2.4f, 1.1f));
            pasos.Add(Sonido("salpicadura"));
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo == TipoDePaso.Figura && p.Subida != 0f)
            {
                var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
                var corrido = new PedidoFx(m.Punto(new Vector3(p.Subida, 0f, 0f)), pedido.Normal, pedido.Escala, pedido.Tinte, pedido.Sigue, pedido.Variacion);
                base.Pintar(l, f, p, corrido, fase);
                return;
            }
            base.Pintar(l, f, p, pedido, fase);
        }

        // En las gotas: Abanico = elevacion (rad) y Alto = corrimiento del punto de caida.
        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float v = p.Velocidad * azar.Entre(0.85f, 1.1f);
            var ruido = azar.EnEsfera();
            if (p.Forma == "chorro")
            {
                float u = i / (float)Mathf.Max(1, n);
                pos = Plano(azar.U() * Tau) * (p.Radio * azar.U());
                vel = new Vector3(ruido.x * 0.06f, 1f - 0.6f * u, ruido.z * 0.06f) * v;
                return;
            }
            var q = EnPatron(p, p.Patron, i, n, ref azar, out var fuera);
            var planta = new Vector3(fuera.x, 0f, fuera.z);
            pos = new Vector3(q.x * p.Radio + p.Alto, 0.02f, q.z * p.Radio);
            // En estrella y cruz las puntas lanzan mas lejos que los valles.
            float empuje = p.Patron == "estrella" || p.Patron == "cruz" || p.Patron == "grilla" ? Mathf.Clamp(new Vector3(q.x, 0f, q.z).magnitude, 0.2f, 1.2f) : 1f;
            vel = (planta * Mathf.Cos(p.Abanico) + new Vector3(0f, Mathf.Sin(p.Abanico), 0f) + ruido * 0.12f) * (v * empuje);
            if (p.Forma == "sesgada") vel.x += v * 0.9f;
        }
    }
}
