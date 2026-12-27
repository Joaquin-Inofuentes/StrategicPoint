using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Anillos concentricos que nacen en distintos puntos de un charco. E: disposicion, puntos, ondas por punto, gotas, burbujas, sentido.
    [FamiliaMil("charco_ondas", "Agua, barro, nieve y clima")]
    public sealed class Familia_CharcoOndas : FamiliaFx
    {
        public override string Uso => "Ondas en un charco: goteo, lluvia fina o pisadas lejanas";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string color = p.S("color", "agua"), disp = p.S("disposicion", "centro");
            int puntos = p.N("puntos", 1), ondas = p.N("ondas", 3), gotas = p.N("gotas", 6), burbujas = p.N("burbujas");
            float sep = p.F("sep", 1.5f), r = p.F("radio", 0.7f), ritmo = p.F("ritmo", 0.25f), entre = p.F("entre", 0.18f);
            const float caida = 0.25f;
            for (int j = 0; j < puntos; j++)
            {
                var q = Lugar(disp, j, puntos) * sep;
                float t = caida + j * ritmo;
                if (gotas > 0)
                {
                    var g = Paso(TipoDePaso.Lluvia, "Gota", color, gotas);
                    g.Forma = "gota"; g.Patron = disp; g.Lados = j; g.Cuenta = gotas; g.Radio = sep; g.Giro = puntos;
                    g.Alto = 1.2f; g.Velocidad = 3.5f; g.Tamano = 0.09f; g.Vida = caida; g.Retardo = t - caida;
                    pasos.Add(g);
                }
                for (int i = 0; i < ondas; i++)
                {
                    var a = Fig("Anillo", color, r * (disp == "satelites" && j == 0 ? 2.4f : 1f), p.F("vida", 0.9f));
                    a.Patron = disp; a.Retardo = t + i * entre; a.Subida = q.x; a.Gravedad = q.z;
                    if (p.B("cierra")) a.Velocidad = -1f;
                    pasos.Add(a);
                }
                if (burbujas > 0)
                {
                    var b = Paso(TipoDePaso.Chorro, "Burbuja", "blanco", burbujas);
                    b.Forma = "burbuja"; b.Patron = disp; b.Lados = j; b.Radio = sep; b.Giro = puntos; b.Velocidad = 0.5f;
                    b.Tamano = 0.14f; b.Vida = 0.9f; b.Retardo = t; b.Duracion = 0.5f;
                    pasos.Add(b);
                }
            }
            if (p.B("borde")) pasos.Add(Sello("aro_suelo", "aguaoscura", p.F("charco", 4f), caida + puntos * ritmo + ondas * entre + 0.9f));
        }

        // Lugar del punto j de n (radio 1, plano XZ).
        static Vector3 Lugar(string disp, int j, int n)
        {
            float u = n <= 1 ? 0f : j / (float)(n - 1);
            switch (disp)
            {
                case "dispersas": return Plano(j * 2.4f + 0.7f) * Mathf.Sqrt((j + 0.5f) / n) * 1.3f;
                case "fila": return new Vector3((u - 0.5f) * 3f, 0f, (j % 2 == 0 ? 0.25f : -0.25f));
                case "triangulo": return Plano(j * Tau / 3f + Mathf.PI / 6f);
                case "grilla": { int s = Mathf.CeilToInt(Mathf.Sqrt(n)); return new Vector3(j % s - (s - 1) * 0.5f, 0f, j / s - (s - 1) * 0.5f); }
                case "espiral": return Plano(u * Tau * 1.5f) * (0.25f + 1.2f * u);
                case "corro": return Plano(j * Tau / n);
                case "satelites": return j == 0 ? Vector3.zero : Plano((j - 1) * Tau / Mathf.Max(1, n - 1)) * 1.7f;
                case "diagonal": return new Vector3(u - 0.5f, 0f, u - 0.5f) * 2.4f;
                case "arco": return Plano(u * Mathf.PI) * 1.4f - new Vector3(0f, 0f, 0.7f);
                default: return Vector3.zero;
            }
        }

        // En gotas y burbujas: Lados = indice del punto, Giro = total de puntos, Radio = separacion.
        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var q = Lugar(p.Patron, p.Lados, Mathf.RoundToInt(p.Giro)) * p.Radio;
            var ruido = azar.EnEsfera();
            if (p.Forma == "gota")
            {
                pos = q + new Vector3(ruido.x * 0.03f, p.Alto * (1f + 0.15f * i / Mathf.Max(1, n)), ruido.z * 0.03f);
                vel = new Vector3(0f, -p.Velocidad, 0f);
            }
            else
            {
                pos = q + new Vector3(ruido.x * 0.3f, 0.04f, ruido.z * 0.3f);
                vel = new Vector3(0f, p.Velocidad * azar.U(), 0f);
            }
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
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
