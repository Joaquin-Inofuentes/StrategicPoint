// VFXFinal · WP-17 · contrato v2-SP
// Subgrafos de formas: SGS_Polar, SGS_FormaPorDistancia y SGS_SieteSegmentos.
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    public static partial class F2SubGraphs
    {
        // ================================================================== SGS_Polar
        private static SgReport BuildPolar(SgGraph g)
        {
            var o = new F2GraphOps(g);
            SgProperty uv, center, spin;
            using (g.Category("Entradas"))
            {
                uv = g.Vector("Coordenadas UV", "_CoordenadasUV", Vector4.zero);
                center = g.Vector("Centro", "_Centro", new Vector4(0.5f, 0.5f, 0f, 0f));
                spin = g.Float("Giro", "_Giro", 0f);
            }

            SgPort cx, cy;
            using (g.Group("1 · Centrar y escalar"))
            {
                g.Sticky("Coordenadas centradas",
                    "Resta el Centro a las UV y multiplica por 2: el borde del cuadrado queda en -1 y 1 y el círculo inscripto tiene radio 1. Es la base de todas las formas por distancia.");
                SgNode a = o.Split(uv.Port);
                SgNode c = o.Split(center.Port);
                cx = o.Mul(o.Sub(a.Out("R"), c.Out("R")), 2f);
                cy = o.Mul(o.Sub(a.Out("G"), c.Out("G")), 2f);
            }

            SgPort rx, ry;
            using (g.Group("2 · Giro"))
            {
                g.Sticky("Rotación 2D",
                    "Seno y coseno no se vieron en cursada: con el ángulo Giro (radianes) rotan las coordenadas centradas, x' = x cos - y sen e y' = x sen + y cos. La figura gira al revés que el ángulo.");
                SgPort s = o.Sin(spin.Port);
                SgPort c = o.Cos(spin.Port);
                rx = o.Sub(o.Mul(cx, c), o.Mul(cy, s));
                ry = o.Add(o.Mul(cx, s), o.Mul(cy, c));
            }

            using (g.Group("3 · Radio y ángulo"))
            {
                g.Sticky("Polares a mano",
                    "Length da el radio (0 en el centro, 1 en el círculo inscripto) y Arctangent2 el ángulo en radianes entre -pi y pi; dividido por 2 pi y sumado 0,5 queda en 0 a 1 (0,5 mira hacia +X).");
                SgPort centered = o.Combine2(rx, ry);
                SgPort radius = o.Length(centered);
                SgPort angle = o.Atan2(ry, rx);
                SgPort turn = o.Add(o.Div(angle, Tau), 0.5f);
                g.Output("Angulo", turn, SgType.Float);
                g.Output("AnguloRadianes", angle, SgType.Float);
                g.Output("Radio", radius, SgType.Float);
                g.Output("Centrado", centered, SgType.Vector2);
            }

            return g.Save();
        }

        // ================================================================== SGS_FormaPorDistancia
        private static SgReport BuildFormaPorDistancia(SgGraph g)
        {
            var o = new F2GraphOps(g);
            SgProperty pos, box, round, ringRadius, ringWidth, starRadius, points, sink, sharp, soft;
            using (g.Category("Entradas"))
            {
                pos = g.Vector("Posicion", "_Posicion", Vector4.zero);
                box = g.Vector("Medidas Caja", "_MedidasCaja", new Vector4(0.6f, 0.25f, 0f, 0f));
                round = g.Float("Redondeo", "_Redondeo", 0.1f);
                ringRadius = g.Float("Radio Anillo", "_RadioAnillo", 0.6f);
                ringWidth = g.Float("Grosor Anillo", "_GrosorAnillo", 0.08f);
                starRadius = g.Float("Radio Estrella", "_RadioEstrella", 0.8f);
                points = g.Float("Puntas", "_Puntas", 4f);
                sink = g.Range("Hundimiento", "_Hundimiento", 0.35f, 0f, 1f);
                sharp = g.Float("Afilado", "_Afilado", 1.5f);
                soft = g.Float("Suavidad", "_Suavidad", 0.02f);
            }

            SgPort px, py, p2;
            using (g.Group("1 · Posición"))
            {
                g.Sticky("Coordenadas de la forma",
                    "Posicion son coordenadas centradas (las que da SGS_Polar en la salida Centrado, -1 a 1). Se separan en X e Y porque las tres formas se calculan con cuentas escalares sobre ellas.");
                SgNode s = o.Split(pos.Port);
                px = s.Out("R");
                py = s.Out("G");
                p2 = o.Combine2(px, py);
            }

            SgPort boxD;
            using (g.Group("2 · Caja redondeada"))
            {
                g.Sticky("Distancia a una caja",
                    "Absolute, Maximum, Minimum y Length no se vieron en cursada. q = |p| - (medidas - redondeo); d = Length(Max(q, 0)) + Min(Max(qx, qy), 0) - redondeo. Negativo adentro, 0 en el borde, positivo afuera.");
                SgNode b = o.Split(box.Port);
                SgPort r = round.Port;
                SgPort qx = o.Sub(o.Abs(px), o.Sub(b.Out("R"), r));
                SgPort qy = o.Sub(o.Abs(py), o.Sub(b.Out("G"), r));
                SgPort outer = o.Length(o.Combine2(o.Max(qx, 0f), o.Max(qy, 0f)));
                SgPort inner = o.Min(o.Max(qx, qy), 0f);
                boxD = o.Sub(o.Add(outer, inner), r);
            }

            SgPort ringD;
            using (g.Group("3 · Anillo"))
            {
                g.Sticky("Distancia a un anillo",
                    "Length da la distancia al centro; |Length - Radio| es la distancia a la circunferencia y restar la mitad del Grosor la convierte en la de una corona. Negativo sobre la corona, positivo fuera de ella.");
                SgPort len = o.Length(p2);
                ringD = o.Sub(o.Abs(o.Sub(len, ringRadius.Port)), o.Mul(ringWidth.Port, 0.5f));
            }

            SgPort starD;
            using (g.Group("4 · Estrella"))
            {
                g.Sticky("Radio que depende del ángulo",
                    "El radio del borde cambia con el ángulo: R x Lerp(Hundimiento, 1, |cos(Puntas x ángulo / 2)|^Afilado). Es una distancia aproximada (exacta sobre el eje de cada punta), válida para umbrales y brillos.");
                SgPort angle = o.Atan2(py, px);
                SgPort lobes = o.Abs(o.Cos(o.Mul(o.Mul(angle, points.Port), 0.5f)));
                SgPort shaped = o.Pow(lobes, sharp.Port);
                SgPort edgeRadius = o.Mul(starRadius.Port, o.Lerp(sink.Port, 1f, shaped));
                starD = o.Sub(o.Length(p2), edgeRadius);
            }

            using (g.Group("5 · Máscaras suaves"))
            {
                g.Sticky("De distancia a máscara",
                    "Cada máscara es Saturate(0,5 - distancia / Suavidad): 1 bien adentro, 0 bien afuera y una rampa de ancho Suavidad (centrada en el borde) que hace el antialias. Suavidad nunca baja de 0,0001.");
                SgPort width = o.Max(soft.Port, 0.0001f);
                g.Output("Caja", boxD, SgType.Float);
                g.Output("Anillo", ringD, SgType.Float);
                g.Output("Estrella", starD, SgType.Float);
                g.Output("MascaraCaja", o.Saturate(o.Sub(0.5f, o.Div(boxD, width))), SgType.Float);
                g.Output("MascaraAnillo", o.Saturate(o.Sub(0.5f, o.Div(ringD, width))), SgType.Float);
                g.Output("MascaraEstrella", o.Saturate(o.Sub(0.5f, o.Div(starD, width))), SgType.Float);
            }

            return g.Save();
        }

        // ================================================================== SGS_SieteSegmentos
        private static SgReport BuildSieteSegmentos(SgGraph g)
        {
            var o = new F2GraphOps(g);
            SgProperty number, place, uv, thick, zeros;
            using (g.Category("Entradas"))
            {
                number = g.Float("Numero", "_Numero", 0f);
                place = g.Float("Posicion Digito", "_PosicionDigito", 0f);
                uv = g.Vector("Coordenadas UV", "_CoordenadasUV", Vector4.zero);
                thick = g.Range("Grosor", "_Grosor", 0.12f, 0.05f, 0.25f);
                zeros = g.Range("Ceros Izquierda", "_CerosIzquierda", 0f, 0f, 1f);
            }

            SgPort digit, visible;
            using (g.Group("1 · Cifra a dibujar"))
            {
                g.Sticky("Una cifra de un número",
                    "Floor y Modulo no se vieron en cursada. cifra = Modulo(Floor(Numero / 10^Posicion), 10): Posicion 0 son las unidades, 1 las decenas. Los ceros a la izquierda se ocultan salvo que Ceros Izquierda valga 1.");
                SgPort whole = o.Floor(o.Add(number.Port, 0.5f));
                SgPort pow10 = o.Pow(10f, place.Port);
                digit = o.Mod(o.Floor(o.Add(o.Div(whole, pow10), 0.001f)), 10f);
                SgPort reached = o.Step(pow10, whole);
                SgPort isUnits = o.OneMinus(o.Step(0.5f, place.Port));
                visible = o.Max(o.Max(reached, isUnits), zeros.Port);
            }

            var on = new SgPort[7];
            using (g.Group("2 · Tabla de barras"))
            {
                g.Sticky("Qué barras prende cada cifra",
                    "Step compara la cifra con cada valor posible (1 si es igual) y cada barra suma las cifras que la prenden: a 0235789, b 01234789, c 013456789, d 0235689, e 0268, f 045689, g 2345689. Saturate la deja en 0 o 1.");
                var eq = new SgPort[10];
                for (int k = 0; k < 10; k++)
                {
                    eq[k] = o.Step(o.Abs(o.Sub(digit, (float)k)), 0.5f);
                }

                for (int s = 0; s < 7; s++)
                {
                    int[] set = F2SegmentTable.DigitsWithSegment(s);
                    SgPort sum = eq[set[0]];
                    for (int k = 1; k < set.Length; k++)
                    {
                        sum = o.Add(sum, eq[set[k]]);
                    }

                    on[s] = o.Saturate(sum);
                }
            }

            var bars = new SgPort[7];
            using (g.Group("3 · Geometría de las barras"))
            {
                g.Sticky("Siete rectángulos",
                    "Cada barra es una caja (Step de |UV - centro| contra su semieje). El grosor decide los centros y largos: las barras quedan separadas por 0,012 y todo cabe en la celda de 0,2 a 0,8 en U y de 0,08 a 0,92 en V.");
                SgNode c = o.Split(uv.Port);
                SgPort u = c.Out("R");
                SgPort v = c.Out("G");
                SgPort hh = o.Mul(thick.Port, 0.5f);
                SgPort xl = o.Add((float)F2SegmentTable.CellLeft, hh);
                SgPort xr = o.Sub((float)F2SegmentTable.CellRight, hh);
                SgPort yt = o.Sub((float)F2SegmentTable.CellTop, hh);
                SgPort yb = o.Add((float)F2SegmentTable.CellBottom, hh);
                SgPort yu = o.Mul(o.Add(yt, 0.5f), 0.5f);
                SgPort yl = o.Mul(o.Add(yb, 0.5f), 0.5f);
                SgPort hv = o.Sub(o.Sub(o.Mul(o.Sub(yt, 0.5f), 0.5f), hh), (float)F2SegmentTable.Gap);
                SgPort hz = o.Sub(o.Sub(o.Mul(o.Sub(xr, xl), 0.5f), hh), (float)F2SegmentTable.Gap);
                bars[0] = o.Rect(u, v, 0.5f, yt, hz, hh);   // a
                bars[1] = o.Rect(u, v, xr, yu, hh, hv);     // b
                bars[2] = o.Rect(u, v, xr, yl, hh, hv);     // c
                bars[3] = o.Rect(u, v, 0.5f, yb, hz, hh);   // d
                bars[4] = o.Rect(u, v, xl, yl, hh, hv);     // e
                bars[5] = o.Rect(u, v, xl, yu, hh, hv);     // f
                bars[6] = o.Rect(u, v, 0.5f, 0.5f, hz, hh); // g
            }

            using (g.Group("4 · Suma de barras"))
            {
                g.Sticky("Barras prendidas",
                    "Cada rectángulo se multiplica por su barra de la tabla (1 si la cifra la prende) y se suman las siete. Digito vale 1 dentro de una barra prendida; Visible es 0 en un cero a la izquierda oculto.");
                SgPort sum = o.Mul(bars[0], on[0]);
                for (int s = 1; s < 7; s++)
                {
                    sum = o.Add(sum, o.Mul(bars[s], on[s]));
                }

                g.Output("Digito", o.Mul(o.Saturate(sum), visible), SgType.Float);
                g.Output("Cifra", digit, SgType.Float);
                g.Output("Visible", visible, SgType.Float);
            }

            return g.Save();
        }
    }
}
