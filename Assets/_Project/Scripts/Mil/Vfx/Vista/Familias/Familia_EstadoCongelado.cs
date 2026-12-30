using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    [FamiliaMil("estado_congelado", "Estados sobre unidades")]
    public sealed class Familia_EstadoCongelado : FamiliaFx
    {
        public override string Uso => "Unidad congelada: cristales que la atrapan por los pies y escarcha";
        public override bool Sigue => true;


        // Cristal i: x, y, z, alto, ancho, giro (grados), inclinacion (grados), retardo.
        static int Cantidad(int f) => f == 0 ? 8 : f == 1 ? 6 : f == 2 ? 6 : f == 3 ? 2 : f == 4 ? 3 : f == 5 ? 7 : f == 6 ? 10 : f == 7 ? 5 : f == 8 ? 4 : 9;
        static readonly Dictionary<(int, int), float[]> hechos = new Dictionary<(int, int), float[]>();
        static float[] Cristal(int f, int i)
        {
            if (!hechos.TryGetValue((f, i), out var h)) hechos[(f, i)] = h = Medidas(f, i);
            return h;
        }

        static float[] Medidas(int f, int i)
        {
            float a = i * Mathf.PI * 2f / Cantidad(f), c = Mathf.Cos(a), s = Mathf.Sin(a), rumbo = Mathf.Atan2(c, s) * Mathf.Rad2Deg;
            switch (f)
            {
                case 0: return new[] { c * .6f, 0f, s * .6f, .6f, .5f, rumbo, 0f, i * .03f };    // cerco bajo
                case 1: return new[] { .45f + (i % 3) * .3f, 0f, (i / 3) * .35f - .15f, 1.4f - i * .18f, .65f, 90f, 10f + i * 9f, i * .08f };    // racimo lateral
                case 2: return new[] { c * .2f, 0f, s * .2f, 1.2f, .45f, rumbo, 68f, 0f };    // estrella tumbada
                case 3: return new[] { 0f, 0f, i == 0 ? .6f : -.6f, 1.9f, .7f, i == 0 ? 180f : 0f, 22f, i * .25f };    // tenaza
                case 4: return new[] { i == 0 ? 0f : i == 1 ? -.3f : .3f, 0f, 0f, i == 0 ? 2.1f : 1.1f, i == 0 ? 1.8f : .9f, i * 40f, 0f, i * .1f };    // bloque entero
                case 5: return new[] { c * .5f, .8f, s * .5f, .55f, .3f, rumbo, 55f, i * .02f };    // corona a la cintura
                case 6: { float b = i * 1.2f, r = .25f + i * .11f; return new[] { Mathf.Cos(b) * r, 0f, Mathf.Sin(b) * r, .3f + i * .1f, .4f, b * 57f, 0f, i * .1f }; }    // espiral creciente
                case 7: return new[] { (i - 2) * .55f, 0f, .7f, 1.3f - Mathf.Abs(i - 2) * .35f, .55f, 0f, -12f, Mathf.Abs(i - 2) * .15f };    // barrera al frente
                case 8: return new[] { c * 1f, 0f, s * 1f, 1.8f, .4f, rumbo, -20f, i * .12f };    // cuatro agujas cerrandose
                default: return new[] { c * .65f, 2.3f, s * .65f, .6f, .28f, rumbo, 180f, i * .05f };    // carambanos colgando
            }
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.MallaQueCrece || p.Patron != "hielo") { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var b = Cristal(p.Lados, p.Cuenta - 1);
            var fin = new Vector3(b[4], b[3], b[4]) * m.Escala;
            l.Malla(p.Forma, m.Punto(new Vector3(b[0], b[1], b[2])), b[5], b[6], fin * 0.1f, fin, p.Vida, pedido.Tinte ?? PaletaFx.De(p.Paleta), 0f);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "escarcha") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var b = Cristal(p.Lados, i % Cantidad(p.Lados));
            float signo = b[6] > 90f ? -1f : 1f;
            pos = new Vector3(b[0], b[1] + signo * b[3] * azar.U(), b[2]) + azar.EnEsfera() * 0.25f;
            vel = azar.EnEsfera() * p.Velocidad + new Vector3(0f, signo > 0f ? 0.2f : -0.4f, 0f);
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            int forma = p.N("forma"), n = Cantidad(forma);
            string c = p.S("color", "hielo"), malla = p.S("malla", "cristal");
            float dur = p.F("dur", 2.2f);
            for (int i = 0; i < n; i++)
            {
                var m = Malla(malla, c, 1f, dur, i + 1);    // Cuenta guarda el indice (1..n)
                m.Patron = "hielo"; m.Lados = forma; m.Retardo = Cristal(forma, i)[7];
                pasos.Add(m);
            }
            var copos = Paso(TipoDePaso.Bola, "Copo", "nieve", p.N("copos", 60));
            copos.Patron = "escarcha"; copos.Lados = forma; copos.Velocidad = 0.15f; copos.Tamano = 0.1f; copos.Vida = 1f; copos.Duracion = dur * 0.7f;
            pasos.Add(copos);
            var vaho = Paso(TipoDePaso.Corona, "Niebla", "hielo", 18);
            vaho.Radio = 0.5f; vaho.Velocidad = 0.5f; vaho.Abanico = 0.05f; vaho.Tamano = 0.3f; vaho.Vida = 1.2f; vaho.Arrastre = 0.3f;
            pasos.Add(vaho);
            pasos.Add(Sello("grieta", c, 1.6f, dur));
            pasos.Add(Sonido("hielo"));
        }
    }
}
