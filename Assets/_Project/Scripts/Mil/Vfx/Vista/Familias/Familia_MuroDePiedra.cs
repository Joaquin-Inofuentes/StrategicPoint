using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    [FamiliaMil("muro_de_piedra", "Habilidades de area")]
    public sealed class Familia_MuroDePiedra : FamiliaFx
    {
        public override string Uso => "Muro de piedra: bloques que brotan del suelo y cierran el paso";


        // Bloque i de la disposicion: x, z, alto, ancho, retardo, giro (grados), inclinacion (grados).
        static int Cantidad(int f) => f == 0 ? 7 : f == 1 ? 9 : f == 2 ? 12 : f == 3 ? 9 : f == 4 ? 12 : f == 5 ? 9 : f == 6 ? 7 : f == 7 ? 8 : f == 8 ? 11 : 6;
        static readonly Dictionary<(int, int), float[]> hechos = new Dictionary<(int, int), float[]>();
        static float[] Bloque(int f, int i)
        {
            if (!hechos.TryGetValue((f, i), out var h)) hechos[(f, i)] = h = Medidas(f, i);
            return h;
        }

        static float[] Medidas(int f, int i)
        {
            int n = Cantidad(f);
            float u = i / (n - 1f), s = u * 2f - 1f;
            switch (f)
            {
                case 0: return new[] { s * 2.4f, 0f, 1.3f, .75f, Mathf.Abs(s) * .3f, 0f, 0f };    // linea del centro a las puntas
                case 1: { float a = (u * .8f + .1f) * Mathf.PI; return new[] { Mathf.Cos(a) * 2.2f, Mathf.Sin(a) * 2.2f - 1f, 1.2f, .7f, u * .45f, -a * Mathf.Rad2Deg, 0f }; }    // arco en barrido
                case 2: { float x = (i % 6) / 5f * 4f - 2f; bool atras = i >= 6; return new[] { x, atras ? 1.1f : -.4f, atras ? 2f : .8f, .65f, atras ? .35f : 0f, 0f, 0f }; }    // doble fila
                case 3: return new[] { s * 2.2f, 1.6f - Mathf.Abs(s) * 2.8f, 2f - Mathf.Abs(s) * 1.2f, .65f, Mathf.Abs(s) * .4f, s > 0f ? 35f : -35f, 0f };    // cuna en V
                case 4: { float a = i * Mathf.PI / 6f; return new[] { Mathf.Cos(a) * 1.9f, Mathf.Sin(a) * 1.9f, 1.4f, .6f, i * .06f, -a * Mathf.Rad2Deg, 0f }; }    // corral
                case 5: { int b = i == 0 ? 0 : (i - 1) % 4, k = i == 0 ? 0 : (i - 1) / 4 + 1; var d = Plano(b * Mathf.PI * .5f); return new[] { d.x * k * .9f, d.z * k * .9f, 2f - k * .6f, .7f, k * .25f, 45f, 0f }; }    // cruz
                case 6: return new[] { s * 2.2f, 0f, .35f + u * 2.4f, .7f, u * .6f, 0f, 0f };    // escalera
                case 7: return new[] { s * 2.6f, (i & 1) == 0 ? -.8f : .8f, 1.3f, .7f, u * .5f, (i & 1) == 0 ? 40f : -40f, 0f };    // zigzag
                case 8: { bool alto = i >= 7; float x = alto ? (i - 7) / 3f * 4f - 2f : i / 6f * 4.2f - 2.1f; return new[] { x, 0f, alto ? 2.2f : 1.1f, alto ? .4f : .72f, alto ? .55f : i * .03f, 0f, 0f }; }    // almenas
                default: return new[] { s * 2f, 0f, 2.3f, .5f, u * .2f, 0f, 38f };    // empalizada inclinada
            }
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.MallaQueCrece || p.Patron != "bloque") { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var b = Bloque(p.Lados, p.Cuenta - 1);
            var fin = new Vector3(p.Tamano * b[3], p.Alto * b[2], p.Tamano * b[3]) * m.Escala;
            l.Malla(p.Forma, m.Punto(new Vector3(b[0], 0f, b[1]) * p.Radio), b[5] + 45f, b[6], new Vector3(fin.x, fin.y * 0.05f, fin.z), fin, p.Vida,
                pedido.Tinte ?? PaletaFx.De(p.Paleta), 0f);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "pie") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var b = Bloque(p.Lados, i % Cantidad(p.Lados));
            pos = (new Vector3(b[0], 0.05f, b[1]) + azar.EnEsfera() * 0.3f) * p.Radio;
            vel = new Vector3(azar.Entre(-.6f, .6f), azar.Entre(.3f, 1f), azar.Entre(-.6f, .6f)) * p.Velocidad;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            int forma = p.N("forma"), n = Cantidad(forma);
            float r = p.F("radio", 1f), alto = p.F("alto", 1f);
            string c = p.S("color", "piedra"), malla = p.S("malla", "cubo");
            for (int i = 0; i < n; i++)
            {
                // Cuenta guarda el indice del bloque (1..n).
                var m = Malla(malla, c, r, 2.2f, i + 1);
                m.Patron = "bloque"; m.Lados = forma; m.Alto = alto; m.Tamano = r; m.Retardo = Bloque(forma, i)[4];
                pasos.Add(m);
            }
            var polvo = Paso(TipoDePaso.Chorro, "Polvo", "polvo", n * 3);
            polvo.Patron = "pie"; polvo.Lados = forma; polvo.Radio = r; polvo.Velocidad = 1.2f; polvo.Tamano = 0.22f * r; polvo.Vida = 0.9f; polvo.Duracion = 0.5f;
            pasos.Add(polvo);
            var piedras = Paso(TipoDePaso.Chorro, "Esquirla", c, n * 3);
            piedras.Patron = "pie"; piedras.Lados = forma; piedras.Radio = r; piedras.Velocidad = 3f; piedras.Tamano = 0.12f; piedras.Vida = 0.7f; piedras.Retardo = 0.15f;
            pasos.Add(piedras);
            pasos.Add(Sonido("piedra"));
        }
    }
}
