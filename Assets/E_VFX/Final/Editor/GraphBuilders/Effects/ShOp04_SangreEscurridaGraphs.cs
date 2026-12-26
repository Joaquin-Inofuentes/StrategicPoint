// VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): chorros sólo desde el borde inferior de la mancha
using System;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-OP-04 (ficha 4): el subgraph propio <c>Shaders/SubGraphs/SGS_CapaSangre.shadersubgraph</c> (la capa de sangre,
    /// que reutiliza también el material del soldado de SH-EL-03) y el grafo de la pared
    /// <c>Shaders/SH-OP-04_SangreEscurrida.shadergraph</c> (URP Lit opaco).
    /// <para>
    /// Ola 5 (REV-A §4, REV-B §23): los chorros ya no son barras iguales que nacen en la línea del impacto y fuera de la
    /// mancha. Sólo chorrean columnas cuyo centro cae dentro de la mancha (0,8 radios, menos cerca del borde), cada una
    /// arranca escondida dentro de la mancha y sale por su borde inferior (sqrt(r² - dh²), corrido al azar), con largo,
    /// ancho y serpenteo propios, más fina (0,27 a 0,11 de la columna) y con una gota chica en la punta. Las caras que se
    /// apartan del plano de la herida (costados de un torso) no chorrean. La interfaz no cambia.
    /// </para>
    /// <para>
    /// Interfaz de SGS_CapaSangre (contrato para SH-EL-03 y para quien lo use; no renombrar). Entradas por nombre
    /// visible (referencia): Posicion (_Posicion, V4, espacio objeto), Normal Superficie (_NormalSuperficie, V4, mismo
    /// espacio), Punto Impacto (_PuntoImpacto, V4, mismo espacio), Escurrido (_Escurrido, 0..1), Secado (_Secado, 0..1),
    /// Cantidad (_Cantidad, 0..1; 0 = sin sangre), Densidad Chorros (_DensidadChorros, columnas por metro, 14), Largo
    /// Maximo (_LargoMaximo, m, 1,2), Radio Mancha (_RadioMancha, m, 0,18), Color Superficie (_ColorSuperficie),
    /// Suavidad Superficie (_SuavidadSuperficie, 0..1), Color Sangre Fresca (_ColorSangreFresca), Color Sangre Seca
    /// (_ColorSangreSeca). Salidas: ColorFinal (V3, primera), Suavidad (F), Mascara (F 0..1), Relieve (V3, normal en
    /// espacio tangente; sólo fragmento).
    /// </para>
    /// </summary>
    public sealed class ShOp04_SangreEscurridaGraphs : IEffectGraphBuilder
    {
        public const string CapaSangreName = "SGS_CapaSangre";
        public const string CapaSangrePath = "Shaders/SubGraphs/SGS_CapaSangre.shadersubgraph";
        public const string WallGraphPath = "Shaders/SH-OP-04_SangreEscurrida.shadergraph";

        /// <summary>Colores por defecto (lineales) de la capa: sangre fresca, seca y la superficie de concreto.</summary>
        public static readonly Color FreshBlood = new Color(0.40f, 0.012f, 0.014f, 1f);
        public static readonly Color DryBlood = new Color(0.15f, 0.055f, 0.03f, 1f);
        public static readonly Color Concrete = new Color(0.50f, 0.49f, 0.47f, 1f);

        public string EffectCode => "SH-OP-04";

        public void Build(IGraphBuildContext context)
        {
            string capa = BuildCapaSangre(context);
            BuildWall(context, capa);
        }

        /// <summary>
        /// Ruta completa de SGS_CapaSangre; si todavía no existe (SH-EL-03 corre antes que SH-OP-04 por orden de código),
        /// lo genera. Idempotente.
        /// </summary>
        public static string EnsureCapaSangre(IGraphBuildContext context)
        {
            try
            {
                return context.SharedSubGraph(CapaSangreName);
            }
            catch (InvalidOperationException)
            {
                context.Log.Info("SH-OP-04: " + CapaSangreName + " todavía no existe; se genera ahora.");
                return BuildCapaSangre(context);
            }
        }

        /// <summary>Genera (o sobrescribe conservando el GUID) SGS_CapaSangre y devuelve su ruta completa.</summary>
        public static string BuildCapaSangre(IGraphBuildContext context)
        {
            string fbm = context.SharedSubGraph("SGS_RuidoFBM");
            SgGraph g = context.SubGraph(CapaSangrePath);

            SgProperty pos, nrm, punto, escurrido, secado, cantidad, densidad, largo, radio, colorSup, suavSup, fresca, seca;
            using (g.Category("Entradas"))
            {
                pos = g.Vector("Posicion", "_Posicion", Vector4.zero);
                nrm = g.Vector("Normal Superficie", "_NormalSuperficie", new Vector4(0f, 0f, -1f, 0f));
                punto = g.Vector("Punto Impacto", "_PuntoImpacto", Vector4.zero);
                escurrido = g.Range("Escurrido", "_Escurrido", 0f, 0f, 1f);
                secado = g.Range("Secado", "_Secado", 0f, 0f, 1f);
                cantidad = g.Range("Cantidad", "_Cantidad", 0f, 0f, 1f);
                densidad = g.Float("Densidad Chorros", "_DensidadChorros", 14f);
                largo = g.Float("Largo Maximo", "_LargoMaximo", 1.2f);
                radio = g.Float("Radio Mancha", "_RadioMancha", 0.18f);
                colorSup = g.Color("Color Superficie", "_ColorSuperficie", Concrete, false);
                suavSup = g.Range("Suavidad Superficie", "_SuavidadSuperficie", 0.2f, 0f, 1f);
                fresca = g.Color("Color Sangre Fresca", "_ColorSangreFresca", FreshBlood, false);
                seca = g.Color("Color Sangre Seca", "_ColorSangreSeca", DryBlood, false);
            }

            SgNode h, hp, below, pos3, pt3, vertical, offPlane;
            using (g.Group("1 · Coordenadas"))
            {
                g.Sticky("Horizontal y vertical sobre la superficie",
                    "h = Pos.x * Normal.z - Pos.z * Normal.x es la horizontal sobre la pared y Debajo = Punto.y - Pos.y (positivo bajo "
                    + "la herida). Dot Product de (Posición - Punto) con la normal, y Absolute (no visto en cursada), miden cuánto se "
                    + "aparta la cara del plano de la herida: los costados de un torso no chorrean. Vertical apaga los chorros en "
                    + "caras horizontales.");
                SgNode ps = g.Node("SplitNode").In("In", pos.Port);
                SgNode ns = g.Node("SplitNode").In("In", nrm.Port);
                SgNode ks = g.Node("SplitNode").In("In", punto.Port);
                SgNode hA = g.Node("MultiplyNode").In("A", ps.Out("R")).In("B", ns.Out("B"));
                SgNode hB = g.Node("MultiplyNode").In("A", ps.Out("B")).In("B", ns.Out("R"));
                h = g.Node("SubtractNode").In("A", hA.Out()).In("B", hB.Out());
                SgNode kA = g.Node("MultiplyNode").In("A", ks.Out("R")).In("B", ns.Out("B"));
                SgNode kB = g.Node("MultiplyNode").In("A", ks.Out("B")).In("B", ns.Out("R"));
                hp = g.Node("SubtractNode").In("A", kA.Out()).In("B", kB.Out());
                below = g.Node("SubtractNode").In("A", ks.Out("G")).In("B", ps.Out("G"));
                pos3 = g.Node("CombineNode").In("R", ps.Out("R")).In("G", ps.Out("G")).In("B", ps.Out("B"));
                pt3 = g.Node("CombineNode").In("R", ks.Out("R")).In("G", ks.Out("G")).In("B", ks.Out("B"));
                SgNode n3 = g.Node("CombineNode").In("R", ns.Out("R")).In("G", ns.Out("G")).In("B", ns.Out("B"));
                SgNode rel = g.Node("SubtractNode").In("A", pos3.Out("RGB")).In("B", pt3.Out("RGB"));
                SgNode dn = g.Node("DotProductNode").In("A", rel.Out()).In("B", n3.Out("RGB"));
                offPlane = g.Node("AbsoluteNode").In("In", dn.Out());
                SgNode ny = g.Node("AbsoluteNode").In("In", ns.Out("G"));
                vertical = g.Node("OneMinusNode").In("In", ny.Out());
            }

            SgNode mancha, scaleByAmount, rr;
            using (g.Group("2 · Mancha"))
            {
                g.Sticky("Mancha del impacto",
                    "Distance (no visto en cursada) mide cuánto se aleja el punto de la herida. El radio crece con la Cantidad y el "
                    + "SGS_RuidoFBM sobre (h, debajo) le mueve el borde para que no sea un círculo perfecto. Smoothstep invertido da "
                    + "1 dentro de la mancha y 0 fuera.");
                SgNode d = g.Node("DistanceNode").In("A", pos3.Out("RGB")).In("B", pt3.Out("RGB"));
                SgNode nuv = g.Node("CombineNode").In("R", h.Out()).In("G", below.Out());
                SgPort noise = g.SubGraph(fbm, ("Coordenadas UV", nuv.Out("RG")), ("Escala", g.Constant(9f)));
                scaleByAmount = g.Node("LerpNode").In("A", 0.6f).In("B", 1f).In("T", cantidad.Port);
                rr = g.Node("MultiplyNode").In("A", radio.Port).In("B", scaleByAmount.Out());
                SgNode jag = g.Node("LerpNode").In("A", 0.7f).In("B", 1.25f).In("T", noise);
                SgNode r2 = g.Node("MultiplyNode").In("A", rr.Out()).In("B", jag.Out());
                SgNode inner = g.Node("MultiplyNode").In("A", r2.Out()).In("B", 0.8f);
                SgNode ss = g.Node("SmoothstepNode").In("Edge1", inner.Out()).In("Edge2", r2.Out()).In("In", d.Out());
                mancha = g.Node("OneMinusNode").In("In", ss.Out());
            }

            SgNode fr, col, offRand, lengthCol, startY, endY, topY, keep;
            using (g.Group("3 · Columnas al azar"))
            {
                g.Sticky("Qué columnas chorrean y desde dónde",
                    "Floor y Fraction parten h * Densidad en columnas; tres Simple Noise con el índice de columna dan a cada una "
                    + "largo, existencia y desfase. Sólo chorrean columnas con centro dentro de 0,8 radios de la herida, y el chorro "
                    + "sale del borde inferior de la mancha: sqrt(max(r² - dh², 0)) corrido entre 0,82 y 1. Fraction, Absolute, "
                    + "Maximum y Square Root no se vieron en cursada.");
                SgNode hd = g.Node("MultiplyNode").In("A", h.Out()).In("B", densidad.Port);
                col = g.Node("FloorNode").In("In", hd.Out());
                fr = g.Node("FractionNode").In("In", hd.Out());
                SgPort nLen = ColumnNoise(g, col, 0.37f, 0.11f, 0.53f);
                SgPort nOn = ColumnNoise(g, col, 0.71f, 3.1f, 0.2f);
                SgPort nOff = ColumnNoise(g, col, 0.53f, 7.3f, 0.81f);

                SgNode cc = g.Node("AddNode").In("A", col.Out()).In("B", 0.5f);
                SgNode colCenter = g.Node("DivideNode").In("A", cc.Out()).In("B", densidad.Port);
                SgNode dhc = g.Node("SubtractNode").In("A", colCenter.Out()).In("B", hp.Out());
                SgNode adhc = g.Node("AbsoluteNode").In("In", dhc.Out());
                SgNode rrSafe = g.Node("AddNode").In("A", rr.Out()).In("B", 0.0001f);
                SgNode q = g.Node("DivideNode").In("A", adhc.Out()).In("B", rrSafe.Out());
                SgNode outBand = g.Node("StepNode").In("Edge", 0.8f).In("In", q.Out());
                SgNode inBand = g.Node("OneMinusNode").In("In", outBand.Out());
                SgNode thrQ = g.Node("MultiplyNode").In("A", q.Out()).In("B", 0.25f);
                SgNode thr = g.Node("AddNode").In("A", thrQ.Out()).In("B", 0.36f);
                SgNode on = g.Node("StepNode").In("Edge", thr.Out()).In("In", nOn);

                SgNode rr2 = g.Node("MultiplyNode").In("A", rr.Out()).In("B", rr.Out());
                SgNode dhc2 = g.Node("MultiplyNode").In("A", dhc.Out()).In("B", dhc.Out());
                SgNode chord = g.Node("SubtractNode").In("A", rr2.Out()).In("B", dhc2.Out());
                SgNode chordPos = g.Node("MaximumNode").In("A", chord.Out()).In("B", 0f);
                SgNode edge = g.Node("SquareRootNode").In("In", chordPos.Out());

                SgNode lenRand = Spread(g, nLen);
                SgNode lenF = g.Node("LerpNode").In("A", 0.2f).In("B", 1f).In("T", lenRand.Out());
                SgNode el = g.Node("MultiplyNode").In("A", escurrido.Port).In("B", largo.Port);
                SgNode el2 = g.Node("MultiplyNode").In("A", el.Out()).In("B", lenF.Out());
                lengthCol = g.Node("MultiplyNode").In("A", el2.Out()).In("B", scaleByAmount.Out());
                offRand = Spread(g, nOff);
                SgNode shift = g.Node("LerpNode").In("A", 0.82f).In("B", 1f).In("T", offRand.Out());
                startY = g.Node("MultiplyNode").In("A", edge.Out()).In("B", shift.Out());
                endY = g.Node("AddNode").In("A", startY.Out()).In("B", lengthCol.Out());
                topY = g.Node("MultiplyNode").In("A", edge.Out()).In("B", 0.55f);

                SgNode nearIn = g.Node("MultiplyNode").In("A", rr.Out()).In("B", 0.25f);
                SgNode nearOut = g.Node("MultiplyNode").In("A", rr.Out()).In("B", 0.5f);
                SgNode farS = g.Node("SmoothstepNode").In("Edge1", nearIn.Out()).In("Edge2", nearOut.Out()).In("In", offPlane.Out());
                SgNode near = g.Node("OneMinusNode").In("In", farS.Out());
                SgNode k1 = g.Node("MultiplyNode").In("A", inBand.Out()).In("B", on.Out());
                SgNode k2 = g.Node("MultiplyNode").In("A", k1.Out()).In("B", near.Out());
                keep = g.Node("MultiplyNode").In("A", k2.Out()).In("B", vertical.Out());
            }

            SgNode chorro, gota;
            using (g.Group("4 · Chorro y gota"))
            {
                g.Sticky("Hilo fino que serpentea y gota en la punta",
                    "Cada chorro arranca escondido dentro de la mancha y baja hasta su largo: un hilo que se afina de 0,27 a 0,11 de "
                    + "la columna, con ancho propio, y serpentea con un Gradient Noise a lo largo de la caída. En la punta, una gota "
                    + "de 0,22 de columna medida con Distance. Absolute y Distance no se vieron en cursada.");
                SgNode tipStart = g.Node("SubtractNode").In("A", endY.Out()).In("B", 0.015f);
                SgNode tip = g.Node("SmoothstepNode").In("Edge1", tipStart.Out()).In("Edge2", endY.Out()).In("In", below.Out());
                SgNode inside = g.Node("OneMinusNode").In("In", tip.Out());
                SgNode afterTop = g.Node("StepNode").In("Edge", topY.Out()).In("In", below.Out());
                SgNode fromStart = g.Node("SubtractNode").In("A", below.Out()).In("B", startY.Out());
                SgNode lenSafe = g.Node("AddNode").In("A", lengthCol.Out()).In("B", 0.001f);
                SgNode along = g.Node("DivideNode").In("A", fromStart.Out()).In("B", lenSafe.Out());
                SgNode t = g.Node("SaturateNode").In("In", along.Out());
                SgNode taper = g.Node("LerpNode").In("A", 0.27f).In("B", 0.11f).In("T", t.Out());
                SgNode widthRand = g.Node("LerpNode").In("A", 0.65f).In("B", 1.15f).In("T", offRand.Out());
                SgNode halfW = g.Node("MultiplyNode").In("A", taper.Out()).In("B", widthRand.Out());

                SgNode wu = g.Node("MultiplyNode").In("A", col.Out()).In("B", 1.37f);
                SgNode wu2 = g.Node("AddNode").In("A", wu.Out()).In("B", 0.5f);
                SgNode wv = g.Node("MultiplyNode").In("A", below.Out()).In("B", 4f);
                SgNode wuv = g.Node("CombineNode").In("R", wu2.Out()).In("G", wv.Out());
                SgNode wn = g.Node("GradientNoiseNode").In("UV", wuv.Out("RG")).In("Scale", 1f);
                SgNode wc = g.Node("SubtractNode").In("A", wn.Out()).In("B", 0.5f);
                SgNode wob = g.Node("MultiplyNode").In("A", wc.Out()).In("B", 0.24f);
                SgNode off0 = g.Node("SubtractNode").In("A", fr.Out()).In("B", 0.5f);
                SgNode offX = g.Node("SubtractNode").In("A", off0.Out()).In("B", wob.Out());
                SgNode cen = g.Node("AbsoluteNode").In("In", offX.Out());
                SgNode hwIn = g.Node("SubtractNode").In("A", halfW.Out()).In("B", 0.05f);
                SgNode stripS = g.Node("SmoothstepNode").In("Edge1", hwIn.Out()).In("Edge2", halfW.Out()).In("In", cen.Out());
                SgNode strip = g.Node("OneMinusNode").In("In", stripS.Out());
                SgNode c1 = g.Node("MultiplyNode").In("A", strip.Out()).In("B", inside.Out());
                SgNode c2 = g.Node("MultiplyNode").In("A", c1.Out()).In("B", afterTop.Out());
                chorro = g.Node("MultiplyNode").In("A", c2.Out()).In("B", keep.Out());

                SgNode dx = g.Node("DivideNode").In("A", offX.Out()).In("B", densidad.Port);
                SgNode dy = g.Node("SubtractNode").In("A", below.Out()).In("B", endY.Out());
                SgNode dv = g.Node("CombineNode").In("R", dx.Out()).In("G", dy.Out());
                SgNode dd = g.Node("DistanceNode").In("A", dv.Out("RG")).In("B", Vector4.zero);
                SgNode rd = g.Node("DivideNode").In("A", 0.22f).In("B", densidad.Port);
                SgNode rdIn = g.Node("MultiplyNode").In("A", rd.Out()).In("B", 0.55f);
                SgNode dropS = g.Node("SmoothstepNode").In("Edge1", rdIn.Out()).In("Edge2", rd.Out()).In("In", dd.Out());
                SgNode drop = g.Node("OneMinusNode").In("In", dropS.Out());
                SgNode hasDrip = g.Node("StepNode").In("Edge", 0.03f).In("In", lengthCol.Out());
                SgNode g1 = g.Node("MultiplyNode").In("A", drop.Out()).In("B", hasDrip.Out());
                gota = g.Node("MultiplyNode").In("A", g1.Out()).In("B", keep.Out());
            }

            SgNode mask;
            using (g.Group("5 · Color y secado"))
            {
                g.Sticky("Fresca a seca",
                    "La máscara junta mancha, chorros y gotas, saturada, y se anula si la Cantidad es 0 (sin golpe no hay ni un píxel "
                    + "rojo). Lerp de fresca a seca con Secado: el rojo vira al marrón y la suavidad baja de 0,9 (mojada, brilla) a "
                    + "0,3 (seca, mate).");
                SgNode s1 = g.Node("AddNode").In("A", mancha.Out()).In("B", chorro.Out());
                SgNode s2 = g.Node("AddNode").In("A", s1.Out()).In("B", gota.Out());
                SgNode sat = g.Node("SaturateNode").In("In", s2.Out());
                SgNode any = g.Node("StepNode").In("Edge", 0.001f).In("In", cantidad.Port);
                mask = g.Node("MultiplyNode").In("A", sat.Out()).In("B", any.Out());
                SgNode sangre = g.Node("LerpNode").In("A", fresca.Port).In("B", seca.Port).In("T", secado.Port);
                SgNode color = g.Node("LerpNode").In("A", colorSup.Port).In("B", sangre.Out()).In("T", mask.Out());
                SgNode suavSangre = g.Node("LerpNode").In("A", 0.9f).In("B", 0.3f).In("T", secado.Port);
                SgNode suav = g.Node("LerpNode").In("A", suavSup.Port).In("B", suavSangre.Out()).In("T", mask.Out());
                g.Output("ColorFinal", color.Out(), SgType.Vector3);
                g.Output("Suavidad", suav.Out(), SgType.Float);
                g.Output("Mascara", mask.Out(), SgType.Float);
            }

            using (g.Group("6 · Relieve"))
            {
                g.Sticky("Menisco de la sangre",
                    "Normal From Height convierte la máscara en un relieve chico: el borde de cada chorro y de la mancha agarra luz "
                    + "como un líquido espeso. Seca, la altura baja al 40 % (se aplana). Salida en espacio tangente, sólo para el "
                    + "fragmento (usa derivadas de pantalla).");
                SgNode flat = g.Node("LerpNode").In("A", 1f).In("B", 0.4f).In("T", secado.Port);
                SgNode height = g.Node("MultiplyNode").In("A", mask.Out()).In("B", flat.Out());
                SgNode relief = g.Node("NormalFromHeightNode").Set("outputSpace", "Tangent").In("In", height.Out()).In("Strength", 0.02f);
                g.Output("Relieve", relief.Out(), SgType.Vector3);
            }

            SgReport report = g.Save();
            context.Log.Info("SH-OP-04: " + CapaSangreName + " " + report.Nodes + " nodos, " + report.Groups + " grupos, "
                + report.Errors + " errores.");
            return g.Path;
        }

        /// <summary>
        /// Azar fijo por columna: Simple Noise con UV (columna * a + b, v) y escala 40, el mismo truco del diseño original.
        /// Cada terna (a, b, v) da una sucesión distinta. Los nodos caen en el grupo abierto en ese momento.
        /// </summary>
        private static SgPort ColumnNoise(SgGraph g, SgNode col, float a, float b, float v)
        {
            SgNode ca = g.Node("MultiplyNode").In("A", col.Out()).In("B", a);
            SgNode cb = g.Node("AddNode").In("A", ca.Out()).In("B", b);
            SgNode uv = g.Node("CombineNode").In("R", cb.Out()).In("G", v);
            return g.Node("NoiseNode").In("UV", uv.Out("RG")).In("Scale", 40f).Out();
        }

        /// <summary>El Simple Noise vive en 0,11..0,76 (mediana 0,44): saturate(n * 1,6 - 0,2) lo estira a 0..1.</summary>
        private static SgNode Spread(SgGraph g, SgPort n)
        {
            SgNode m = g.Node("MultiplyNode").In("A", n).In("B", 1.6f);
            SgNode s = g.Node("SubtractNode").In("A", m.Out()).In("B", 0.2f);
            return g.Node("SaturateNode").In("In", s.Out());
        }

        private static void BuildWall(IGraphBuildContext context, string capa)
        {
            string fbm = context.SharedSubGraph("SGS_RuidoFBM");
            SgGraph g = context.ShaderGraph(WallGraphPath, SgTarget.UrpLit(s => s.Opaque().CastShadows(true)));

            SgProperty colorSup, suavSup, escalaTextura, fresca, seca, densidad, largo, radio, punto, escurrido, secado, cantidad;
            using (g.Category("Superficie"))
            {
                colorSup = g.Color("Color Superficie", "_ColorSuperficie", Concrete, false);
                suavSup = g.Range("Suavidad Superficie", "_SuavidadSuperficie", 0.15f, 0f, 1f);
                escalaTextura = g.Float("Escala Textura", "_EscalaTextura", 18f);
            }

            using (g.Category("Sangre"))
            {
                fresca = g.Color("Color Sangre Fresca", "_ColorSangreFresca", FreshBlood, false);
                seca = g.Color("Color Sangre Seca", "_ColorSangreSeca", DryBlood, false);
                densidad = g.Range("Densidad Chorros", "_DensidadChorros", 14f, 2f, 40f);
                largo = g.Float("Largo Maximo", "_LargoMaximo", 1.2f);
                radio = g.Float("Radio Mancha", "_RadioMancha", 0.18f);
            }

            using (g.Category("Dinámico (código)"))
            {
                punto = g.Vector("Punto Impacto", "_PuntoImpacto", Vector4.zero);
                escurrido = g.Range("Escurrido", "_Escurrido", 0f, 0f, 1f);
                secado = g.Range("Secado", "_Secado", 0f, 0f, 1f);
                cantidad = g.Range("Cantidad", "_Cantidad", 0f, 0f, 1f);
            }

            SgNode surface;
            using (g.Group("1 · Superficie"))
            {
                g.Sticky("Concreto procedural",
                    "El color de la superficie se modula con SGS_RuidoFBM sobre la UV (entre 80 y 110 %) para que la pared no sea "
                    + "un plano liso: la sangre se lee mejor sobre un material con textura. Sin texturas importadas, todo sale del "
                    + "ruido.");
                SgNode uv = g.Node("UVNode");
                SgPort noise = g.SubGraph(fbm, ("Coordenadas UV", uv.Out()), ("Escala", escalaTextura.Port));
                SgNode tone = g.Node("LerpNode").In("A", 0.8f).In("B", 1.1f).In("T", noise);
                surface = g.Node("MultiplyNode").In("A", colorSup.Port).In("B", tone.Out());
            }

            SgNode layer;
            using (g.Group("2 · Capa de sangre"))
            {
                g.Sticky("SGS_CapaSangre",
                    "El subgraph propio de la rebanada hace todo el trabajo en espacio objeto: mancha, chorros, gotas, secado y "
                    + "relieve. La vista escribe Punto Impacto (en el espacio objeto de este renderer), Escurrido, Secado y Cantidad "
                    + "por MaterialPropertyBlock.");
                SgNode position = g.Node("PositionNode").Set("Space", "Object");
                SgNode normal = g.Node("NormalVectorNode").Set("Space", "Object");
                layer = g.SubGraphNode(capa,
                    ("Posicion", position.Out()),
                    ("Normal Superficie", normal.Out()),
                    ("Punto Impacto", punto.Port),
                    ("Escurrido", escurrido.Port),
                    ("Secado", secado.Port),
                    ("Cantidad", cantidad.Port),
                    ("Densidad Chorros", densidad.Port),
                    ("Largo Maximo", largo.Port),
                    ("Radio Mancha", radio.Port),
                    ("Color Superficie", surface.Out()),
                    ("Suavidad Superficie", suavSup.Port),
                    ("Color Sangre Fresca", fresca.Port),
                    ("Color Sangre Seca", seca.Port));
                g.Sticky("Bloques del Lit",
                    "Color, suavidad y relieve salen de la capa; metálico en 0. Con Cantidad en 0 la capa devuelve la superficie "
                    + "tal cual (sin un píxel de sangre), así que el material sirve igual para paredes y cuerpos que todavía no "
                    + "sangraron.");
            }

            g.Fragment.BaseColor(layer.Out("ColorFinal"))
                .Smoothness(layer.Out("Suavidad"))
                .NormalTS(layer.Out("Relieve"))
                .Metallic(g.Constant(0f));

            SgReport report = g.Save();
            context.Log.Info("SH-OP-04: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
