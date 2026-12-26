// VFXFinal · WP-17 · contrato v2-SP
// Subgrafos de movimiento y barrido: SGS_BandaBarrido, SGS_LineasEscaneo, SGS_AbsorberHaciaPunto y SGS_OndaBandera.
// Los dos últimos se usan en la etapa de vértices: no llevan nodos que sólo existan en fragmento.
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    public static partial class F2SubGraphs
    {
        // ================================================================== SGS_BandaBarrido
        private static SgReport BuildBandaBarrido(SgGraph g)
        {
            var o = new F2GraphOps(g);
            SgProperty uv, dir, progress, width, soft;
            using (g.Category("Entradas"))
            {
                uv = g.Vector("Coordenadas UV", "_CoordenadasUV", Vector4.zero);
                dir = g.Vector("Direccion", "_Direccion", new Vector4(1f, 1f, 0f, 0f));
                progress = g.Range("Avance", "_Avance", 0f, 0f, 1f);
                width = g.Float("Ancho", "_Ancho", 0.25f);
                soft = g.Float("Suavidad", "_Suavidad", 0.05f);
            }

            SgPort unit, reach;
            using (g.Group("1 · Dirección unitaria"))
            {
                g.Sticky("Hacia dónde viaja la banda",
                    "Normalize deja la Direccion (X, Y) con largo 1. El alcance es la mitad de |dx| + |dy|: lo que mide la pantalla cuadrada proyectada sobre esa dirección, medido desde el centro. Direccion no puede ser (0, 0).");
                SgNode d = o.Split(dir.Port);
                unit = o.Normalize(o.Combine2(d.Out("R"), d.Out("G")));
                SgNode n = o.Split(unit);
                reach = o.Mul(o.Add(o.Abs(n.Out("R")), o.Abs(n.Out("G"))), 0.5f);
            }

            SgPort along;
            using (g.Group("2 · Posición a lo largo"))
            {
                g.Sticky("Proyección de cada píxel",
                    "Dot Product no se vio en cursada: la UV centrada en (0,5; 0,5) proyectada sobre la dirección da en qué punto del recorrido está el píxel, de -alcance en el borde de partida a +alcance en el de llegada.");
                SgNode c = o.Split(uv.Port);
                SgPort centered = o.Combine2(o.Sub(c.Out("R"), 0.5f), o.Sub(c.Out("G"), 0.5f));
                along = o.Dot(centered, unit);
            }

            using (g.Group("3 · Banda"))
            {
                g.Sticky("Centro que avanza",
                    "El centro de la banda va de -(alcance + margen) a +(alcance + margen) con Avance, así que en 0 y en 1 queda fuera de pantalla. Smoothstep invertido da la banda: sólida hasta medio Ancho y un borde de Suavidad.");
                SgPort half = o.Mul(width.Port, 0.5f);
                SgPort edge = o.Max(soft.Port, 0.0001f);
                SgPort margin = o.Add(half, edge);
                SgPort travel = o.Add(reach, margin);
                SgPort center = o.Lerp(o.Negate(travel), travel, progress.Port);
                SgPort offset = o.Sub(along, center);
                SgPort band = o.OneMinus(o.Smoothstep(half, o.Add(half, edge), o.Abs(offset)));
                SgPort inBand = o.Saturate(o.Add(o.Div(offset, o.Max(width.Port, 0.0001f)), 0.5f));
                g.Output("Banda", band, SgType.Float);
                g.Output("PosicionEnBanda", inBand, SgType.Float);
            }

            return g.Save();
        }

        // ================================================================== SGS_LineasEscaneo
        private static SgReport BuildLineasEscaneo(SgGraph g)
        {
            var o = new F2GraphOps(g);
            SgProperty world, density, speed, width, soft;
            using (g.Category("Entradas"))
            {
                world = g.Vector("Posicion Mundo", "_PosicionMundo", Vector4.zero);
                density = g.Float("Densidad", "_Densidad", 4f);
                speed = g.Float("Velocidad", "_Velocidad", 1f);
                width = g.Range("Grosor", "_Grosor", 0.3f, 0f, 1f);
                soft = g.Float("Suavidad", "_Suavidad", 0.1f);
            }

            SgPort phase;
            using (g.Group("1 · Fase vertical"))
            {
                g.Sticky("Líneas que suben",
                    "Fraction no se vio en cursada. fase = Fraction(Y de mundo x Densidad - Tiempo x Velocidad): da 0 a 1 por cada línea, y como el tiempo resta, las líneas suben Velocidad líneas por segundo.");
                SgPort y = o.Split(world.Port).Out("G");
                phase = o.Fraction(o.Sub(o.Mul(y, density.Port), o.Mul(o.Time(), speed.Port)));
            }

            using (g.Group("2 · Perfil de la línea"))
            {
                g.Sticky("Ancho y borde",
                    "La distancia al medio del ciclo (|fase - 0,5|) es 0 en el centro de la línea. Smoothstep invertido deja 1 hasta medio Grosor y baja en un tramo de Suavidad. Grosor + Suavidad deben quedar bajo 1.");
                SgPort d = o.Abs(o.Sub(phase, 0.5f));
                SgPort half = o.Mul(width.Port, 0.5f);
                SgPort line = o.OneMinus(o.Smoothstep(half, o.Add(half, o.Max(soft.Port, 0.0001f)), d));
                g.Output("Lineas", line, SgType.Float);
                g.Output("Fase", phase, SgType.Float);
            }

            return g.Save();
        }

        // ================================================================== SGS_AbsorberHaciaPunto
        private static SgReport BuildAbsorberHaciaPunto(SgGraph g)
        {
            var o = new F2GraphOps(g);
            SgProperty pos, target, absorb, delay, reference;
            using (g.Category("Entradas"))
            {
                pos = g.Vector("Posicion", "_Posicion", Vector4.zero);
                target = g.Vector("Destino", "_Destino", Vector4.zero);
                absorb = g.Range("Absorcion", "_Absorcion", 0f, 0f, 1f);
                delay = g.Range("Retraso", "_Retraso", 0.5f, 0f, 0.9f);
                reference = g.Float("Radio Referencia", "_RadioReferencia", 1f);
            }

            SgPort p3, d3, farness;
            using (g.Group("1 · Distancia al destino"))
            {
                g.Sticky("Qué tan lejos está cada vértice",
                    "Distance no se vio en cursada. Posicion y Destino deben estar en el mismo espacio (objeto o mundo). La distancia dividida por Radio Referencia y saturada da 0 para el vértice pegado al destino y 1 para el más lejano.");
                SgNode a = o.Split(pos.Port);
                SgNode b = o.Split(target.Port);
                p3 = o.Combine3(a.Out("R"), a.Out("G"), a.Out("B"));
                d3 = o.Combine3(b.Out("R"), b.Out("G"), b.Out("B"));
                farness = o.Saturate(o.Div(o.Distance(p3, d3), o.Max(reference.Port, 0.0001f)));
            }

            SgPort eased;
            using (g.Group("2 · Avance de cada vértice"))
            {
                g.Sticky("Los cercanos salen antes",
                    "Cada vértice espera Retraso x lejanía y recorre su camino en el resto del tiempo: con Absorcion en 1 todos llegaron aunque tengan el máximo de espera. Smoothstep suaviza arranque y llegada.");
                SgPort wait = o.Mul(delay.Port, farness);
                SgPort span = o.Max(o.OneMinus(delay.Port), 0.05f);
                SgPort local = o.Saturate(o.Div(o.Sub(absorb.Port, wait), span));
                eased = o.Smoothstep(0f, 1f, local);
            }

            using (g.Group("3 · Posición absorbida"))
            {
                g.Sticky("Mezcla hacia el destino",
                    "Lerp lleva cada vértice de su posición al Destino según su avance. La salida va a Vertex.Position (en el espacio en que se pasaron las entradas); Progreso sirve para desvanecer lo que ya llegó.");
                g.Output("PosicionAbsorbida", o.Lerp(p3, d3, eased), SgType.Vector3);
                g.Output("Progreso", eased, SgType.Float);
                g.Output("Lejania", farness, SgType.Float);
            }

            return g.Save();
        }

        // ================================================================== SGS_OndaBandera
        private static SgReport BuildOndaBandera(SgGraph g)
        {
            var o = new F2GraphOps(g);
            SgProperty along, up, amplitude, frequency, speed;
            using (g.Category("Entradas"))
            {
                along = g.Float("Coordenada Mastil", "_CoordenadaMastil", 0f);
                up = g.Float("Coordenada Alto", "_CoordenadaAlto", 0f);
                amplitude = g.Float("Amplitud", "_Amplitud", 0.1f);
                frequency = g.Float("Frecuencia", "_Frecuencia", 3f);
                speed = g.Float("Velocidad", "_Velocidad", 2f);
            }

            SgPort u, envelope, envelopeSlope;
            using (g.Group("1 · Borde fijo"))
            {
                g.Sticky("Envolvente que clava el borde",
                    "Coordenada Mastil vale 0 en el borde sujeto y 1 en el libre. Smoothstep(0, 1, u) es 0 en el borde fijo (y con pendiente 0) y crece hasta 1; su derivada es 6 u (1 - u). Smoothstep no se vio en cursada.");
                u = o.Saturate(along.Port);
                envelope = o.Smoothstep(0f, 1f, u);
                envelopeSlope = o.Mul(o.Mul(6f, u), o.OneMinus(u));
            }

            SgPort wave, waveSlope;
            using (g.Group("2 · Dos senos"))
            {
                g.Sticky("Dos ondas sumadas",
                    "Sine y Cosine no se vieron en cursada. Dos senos con distinta frecuencia (x1 y x2,1), velocidad (x1 y x1,3) y desfase por altura se suman con pesos 0,65 y 0,35. La pendiente sale de sus cosenos.");
                SgPort freq = frequency.Port;
                SgPort time = o.Time();
                SgPort heightPhase = o.Mul(up.Port, 0.9f);
                SgPort a1 = o.Add(o.Sub(o.Mul(u, freq), o.Mul(time, speed.Port)), heightPhase);
                SgPort a2 = o.Add(
                    o.Sub(o.Mul(o.Mul(u, freq), 2.1f), o.Mul(o.Mul(time, speed.Port), 1.3f)),
                    o.Add(o.Mul(up.Port, 1.7f), 1.3f));
                wave = o.Add(o.Mul(o.Sin(a1), 0.65f), o.Mul(o.Sin(a2), 0.35f));
                SgPort slope1 = o.Mul(o.Mul(o.Cos(a1), freq), 0.65f);
                SgPort slope2 = o.Mul(o.Mul(o.Cos(a2), o.Mul(freq, 2.1f)), 0.35f);
                waveSlope = o.Add(slope1, slope2);
            }

            using (g.Group("3 · Desplazamiento"))
            {
                g.Sticky("Cuánto se mueve y cuánto se inclina",
                    "Desplazamiento = Amplitud x envolvente x onda: se suma al vértice a lo largo del eje de la tela (Z). Inclinacion es su derivada respecto de Coordenada Mastil: con la tela de ancho W y frente hacia -Z, normal = Normalize(Inclinacion / W, 0, -1).");
                SgPort amp = amplitude.Port;
                g.Output("Desplazamiento", o.Mul(o.Mul(amp, envelope), wave), SgType.Float);
                g.Output("Inclinacion", o.Mul(amp, o.Add(o.Mul(envelopeSlope, wave), o.Mul(envelope, waveSlope))), SgType.Float);
            }

            return g.Save();
        }
    }
}
