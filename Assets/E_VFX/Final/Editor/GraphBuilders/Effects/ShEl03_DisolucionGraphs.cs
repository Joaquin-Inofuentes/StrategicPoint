// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// SH-EL-03 (ficha 11): <c>Shaders/SH-EL-03_Disolucion.shadergraph</c>, el material del maniquí. URP Lit opaco con
    /// alpha clip, dos caras, proyecta sombras. Checks del seed: V sí (Vertex.Position conectado), D sí (Disolucion,
    /// Direccion/Centro Disolucion, Quemado y las dinámicas de la sangre), T no (sin Sine/Cosine/Tangent/Atan2/Polar en el
    /// grafo ni en sus subgraphs), X sí (Dot Product; Distance dentro de SGS_CapaSangre), subgraphs sí (SGS_CapaSangre,
    /// SGS_RuidoFBM, SGS_BordeIncandescente, SGS_RampaCalor).
    /// <para>
    /// SGS_CapaSangre lo genera SH-OP-04; como el paso de grafos ordena por código y SH-EL-03 va antes, se pide con
    /// <see cref="ShOp04_SangreEscurridaGraphs.EnsureCapaSangre"/>.
    /// </para>
    /// </summary>
    public sealed class ShEl03_DisolucionGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/SH-EL-03_Disolucion.shadergraph";

        /// <summary>Colores por defecto (lineales): uniforme verde oliva, secundario arena, borde naranja (en rango, L2) y ceniza.</summary>
        public static readonly Color UniformColor = new Color(0.22f, 0.25f, 0.14f, 1f);
        public static readonly Color SecondaryColor = new Color(0.34f, 0.31f, 0.20f, 1f);
        public static readonly Color EdgeColor = new Color(1f, 0.55f, 0.25f, 1f);
        public static readonly Vector4 AshColor = new Vector4(0.32f, 0.31f, 0.30f, 0f);

        public string EffectCode => "SH-EL-03";

        public void Build(IGraphBuildContext context)
        {
            string capa = ShOp04_SangreEscurridaGraphs.EnsureCapaSangre(context);
            string fbm = context.SharedSubGraph("SGS_RuidoFBM");
            string borde = context.SharedSubGraph("SGS_BordeIncandescente");
            string rampa = context.SharedSubGraph("SGS_RampaCalor");

            SgGraph g = context.ShaderGraph(GraphPath,
                SgTarget.UrpLit(s => s.Opaque().AlphaClip(true).TwoSided(true).CastShadows(true)));

            SgProperty colorUni, colorSec, escalaCamo, suavUni;
            using (g.Category("Uniforme"))
            {
                colorUni = g.Color("Color Uniforme", "_ColorUniforme", UniformColor, false);
                colorSec = g.Color("Color Secundario", "_ColorSecundario", SecondaryColor, false);
                escalaCamo = g.Float("Escala Camuflaje", "_EscalaCamuflaje", 3f);
                suavUni = g.Range("Suavidad Uniforme", "_SuavidadUniforme", 0.25f, 0f, 1f);
            }

            SgProperty escalaRuido, escalaGrad, ancho, colorBorde, intensidad, empuje, elevacion;
            using (g.Category("Disolución"))
            {
                escalaRuido = g.Range("Escala Ruido", "_EscalaRuido", 12f, 1f, 40f);
                escalaGrad = g.Float("Escala Gradiente", "_EscalaGradiente", 0.6f);
                ancho = g.Range("Ancho Borde", "_AnchoBorde", 0.06f, 0.005f, 0.3f);
                colorBorde = g.Color("Color Borde", "_ColorBorde", EdgeColor, true);
                intensidad = g.Float("Intensidad Borde", "_IntensidadBorde", 1.5f);
                empuje = g.Range("Empuje Borde", "_EmpujeBorde", 0.05f, 0f, 0.3f);
                elevacion = g.Range("Elevacion Ceniza", "_ElevacionCeniza", 0.25f, 0f, 1f);
            }

            SgProperty fresca, seca, densidad, largo, radio;
            using (g.Category("Sangre"))
            {
                fresca = g.Color("Color Sangre Fresca", "_ColorSangreFresca", ShOp04_SangreEscurridaGraphs.FreshBlood, false);
                seca = g.Color("Color Sangre Seca", "_ColorSangreSeca", ShOp04_SangreEscurridaGraphs.DryBlood, false);
                densidad = g.Range("Densidad Chorros", "_DensidadChorros", 28f, 2f, 40f);
                largo = g.Float("Largo Maximo", "_LargoMaximo", 0.55f);
                radio = g.Float("Radio Mancha", "_RadioMancha", 0.10f);
            }

            SgProperty disolucion, direccion, centro, quemado, punto, escurrido, secado, cantidad;
            using (g.Category("Dinámico (código)"))
            {
                disolucion = g.Range("Disolucion", "_Disolucion", 0f, 0f, 1f);
                direccion = g.Vector("Direccion Disolucion", "_DireccionDisolucion", new Vector4(0f, 1f, 0f, 0f));
                centro = g.Vector("Centro Disolucion", "_CentroDisolucion", new Vector4(0f, 1f, 0f, 1f));
                quemado = g.Range("Quemado", "_Quemado", 0f, 0f, 1f);
                punto = g.Vector("Punto Impacto", "_PuntoImpacto", Vector4.zero);
                escurrido = g.Range("Escurrido", "_Escurrido", 0f, 0f, 1f);
                secado = g.Range("Secado", "_Secado", 0f, 0f, 1f);
                cantidad = g.Range("Cantidad", "_Cantidad", 0f, 0f, 1f);
            }

            SgNode uniforme;
            using (g.Group("1 · Uniforme"))
            {
                g.Sticky("Tela y camuflaje procedurales",
                    "SGS_RuidoFBM sobre la posición en objeto da manchas de camuflaje por umbrales (Step 0,52 y 0,66): verde, arena "
                    + "y verde oscuro. La trama de tela sale de Fraction y Absolute (no vistos en cursada) sobre la posición; Maximum "
                    + "(no visto) junta las dos direcciones. Quemado oscurece todo hasta casi negro (lo usan EC-02 y EC-04).");
                SgNode pos = g.Node("PositionNode").Set("Space", "Object");
                SgNode ps = g.Node("SplitNode").In("In", pos.Out());
                SgNode u = g.Node("AddNode").In("A", ps.Out("R")).In("B", ps.Out("B"));
                SgNode uv = g.Node("CombineNode").In("R", u.Out()).In("G", ps.Out("G"));
                SgPort camo = g.SubGraph(fbm, ("Coordenadas UV", uv.Out("RG")), ("Escala", escalaCamo.Port));
                SgNode step1 = g.Node("StepNode").In("Edge", 0.52f).In("In", camo);
                SgNode step2 = g.Node("StepNode").In("Edge", 0.66f).In("In", camo);
                SgNode c1 = g.Node("LerpNode").In("A", colorUni.Port).In("B", colorSec.Port).In("T", step1.Out());
                SgNode dark = g.Node("MultiplyNode").In("A", colorUni.Port).In("B", 0.55f);
                SgNode c2 = g.Node("LerpNode").In("A", c1.Out()).In("B", dark.Out()).In("T", step2.Out());
                SgNode wx = g.Node("MultiplyNode").In("A", ps.Out("R")).In("B", 140f);
                SgNode wy = g.Node("MultiplyNode").In("A", ps.Out("G")).In("B", 140f);
                SgNode fx = g.Node("FractionNode").In("In", wx.Out());
                SgNode fy = g.Node("FractionNode").In("In", wy.Out());
                SgNode ox = g.Node("SubtractNode").In("A", fx.Out()).In("B", 0.5f);
                SgNode oy = g.Node("SubtractNode").In("A", fy.Out()).In("B", 0.5f);
                SgNode ax = g.Node("AbsoluteNode").In("In", ox.Out());
                SgNode ay = g.Node("AbsoluteNode").In("In", oy.Out());
                SgNode weave = g.Node("MaximumNode").In("A", ax.Out()).In("B", ay.Out());
                SgNode weaveTone = g.Node("LerpNode").In("A", 0.88f).In("B", 1f).In("T", weave.Out());
                SgNode cloth = g.Node("MultiplyNode").In("A", c2.Out()).In("B", weaveTone.Out());
                SgNode burnt = g.Node("MultiplyNode").In("A", cloth.Out()).In("B", 0.08f);
                uniforme = g.Node("LerpNode").In("A", cloth.Out()).In("B", burnt.Out()).In("T", quemado.Port);
            }

            SgNode capaNode;
            using (g.Group("2 · Sangre"))
            {
                g.Sticky("SGS_CapaSangre de SH-OP-04",
                    "La misma capa de sangre que la pared de SH-OP-04, en espacio objeto de cada pieza del maniquí: así la mancha "
                    + "sigue al cuerpo cuando cae. Punto Impacto, Escurrido, Secado y Cantidad los escribe ShOp04_SangreEscurridaView "
                    + "por MaterialPropertyBlock (en EC-04); en la estación de SH-EL-03 la herida es fija, del material.");
                SgNode pos = g.Node("PositionNode").Set("Space", "Object");
                SgNode nrm = g.Node("NormalVectorNode").Set("Space", "Object");
                capaNode = g.SubGraphNode(capa,
                    ("Posicion", pos.Out()),
                    ("Normal Superficie", nrm.Out()),
                    ("Punto Impacto", punto.Port),
                    ("Escurrido", escurrido.Port),
                    ("Secado", secado.Port),
                    ("Cantidad", cantidad.Port),
                    ("Densidad Chorros", densidad.Port),
                    ("Largo Maximo", largo.Port),
                    ("Radio Mancha", radio.Port),
                    ("Color Superficie", uniforme.Out()),
                    ("Suavidad Superficie", suavUni.Port),
                    ("Color Sangre Fresca", fresca.Port),
                    ("Color Sangre Seca", seca.Port));
            }

            SgNode resto, activo;
            using (g.Group("3 · Máscara de disolución"))
            {
                g.Sticky("Ruido más gradiente direccional",
                    "m = SGS_RuidoFBM(posición objeto x Escala Ruido) x 0,6 + saturate(0,5 - Dot(posición mundo - Centro, "
                    + "Dirección) x Escala Gradiente) x 0,4. Dot Product (no visto en cursada) mide el avance sobre la dirección: "
                    + "el lado hacia donde apunta se va primero y lo que queda se corre al lado contrario. Umbral = Disolucion x "
                    + "1,2 - 0,1; resto = m - umbral (positivo sobrevive).");
                SgNode po = g.Node("PositionNode").Set("Space", "Object");
                SgNode pso = g.Node("SplitNode").In("In", po.Out());
                SgNode nu = g.Node("AddNode").In("A", pso.Out("R")).In("B", pso.Out("B"));
                SgNode nuv = g.Node("CombineNode").In("R", nu.Out()).In("G", pso.Out("G"));
                SgPort noise = g.SubGraph(fbm, ("Coordenadas UV", nuv.Out("RG")), ("Escala", escalaRuido.Port));

                SgNode pw = g.Node("PositionNode").Set("Space", "World");
                SgNode cs = g.Node("SplitNode").In("In", centro.Port);
                SgNode c3 = g.Node("CombineNode").In("R", cs.Out("R")).In("G", cs.Out("G")).In("B", cs.Out("B"));
                SgNode ds = g.Node("SplitNode").In("In", direccion.Port);
                SgNode d3 = g.Node("CombineNode").In("R", ds.Out("R")).In("G", ds.Out("G")).In("B", ds.Out("B"));
                SgNode rel = g.Node("SubtractNode").In("A", pw.Out()).In("B", c3.Out("RGB"));
                SgNode along = g.Node("DotProductNode").In("A", rel.Out()).In("B", d3.Out("RGB"));
                SgNode scaled = g.Node("MultiplyNode").In("A", along.Out()).In("B", escalaGrad.Port);
                SgNode flip = g.Node("SubtractNode").In("A", 0.5f).In("B", scaled.Out());
                SgNode grad = g.Node("SaturateNode").In("In", flip.Out());

                SgNode mn = g.Node("MultiplyNode").In("A", noise).In("B", 0.6f);
                SgNode mg = g.Node("MultiplyNode").In("A", grad.Out()).In("B", 0.4f);
                SgNode m = g.Node("AddNode").In("A", mn.Out()).In("B", mg.Out());
                SgNode t1 = g.Node("MultiplyNode").In("A", disolucion.Port).In("B", 1.2f);
                SgNode umbral = g.Node("SubtractNode").In("A", t1.Out()).In("B", 0.1f);
                resto = g.Node("SubtractNode").In("A", m.Out()).In("B", umbral.Out());
                activo = g.Node("StepNode").In("Edge", 0.001f).In("In", disolucion.Port);
            }

            SgNode bordeNode, emision;
            using (g.Group("4 · Borde incandescente"))
            {
                g.Sticky("Banda que brilla sobre el corte",
                    "SGS_BordeIncandescente da el recorte (Step del resto, va a Alpha con umbral 0,5) y una banda de Ancho Borde del "
                    + "lado que sobrevive. La banda x 0,85 entra como Calor a SGS_RampaCalor y se tiñe con Color Borde. Valores en "
                    + "rango (L2: sin bloom en el showcase un HDR se recorta a blanco). Apagado si Disolucion es 0.");
                bordeNode = g.SubGraphNode(borde, ("Mascara", resto.Out()), ("Ancho", ancho.Port));
                SgNode calor = g.Node("MultiplyNode").In("A", bordeNode.Out("Borde")).In("B", 0.85f);
                SgPort rampaColor = g.SubGraph(rampa, ("Calor", calor.Out()), ("Intensidad", intensidad.Port));
                SgNode tinted = g.Node("MultiplyNode").In("A", rampaColor).In("B", colorBorde.Port);
                emision = g.Node("MultiplyNode").In("A", tinted.Out()).In("B", activo.Out());
            }

            SgNode desplazada;
            using (g.Group("5 · Vértices"))
            {
                g.Sticky("La banda se desprende y sube",
                    "En la banda del borde los vértices se empujan por la normal (Empuje Borde x banda) y suben (Elevacion Ceniza x "
                    + "banda al cuadrado). Arriba en espacio objeto sale de Transform (mundo a objeto, dirección) del vector (0,1,0): "
                    + "sirve igual con el cuerpo tendido.");
                SgNode po = g.Node("PositionNode").Set("Space", "Object");
                SgNode no = g.Node("NormalVectorNode").Set("Space", "Object");
                SgNode up = g.Node("TransformNode")
                    .Set("conversion.from", "World")
                    .Set("conversion.to", "Object")
                    .Set("conversionType", "Direction")
                    .In("In", new Vector4(0f, 1f, 0f, 0f));
                SgNode push = g.Node("MultiplyNode").In("A", empuje.Port).In("B", bordeNode.Out("Borde"));
                SgNode pushV = g.Node("MultiplyNode").In("A", no.Out()).In("B", push.Out());
                SgNode band2 = g.Node("MultiplyNode").In("A", bordeNode.Out("Borde")).In("B", bordeNode.Out("Borde"));
                SgNode lift = g.Node("MultiplyNode").In("A", elevacion.Port).In("B", band2.Out());
                SgNode liftV = g.Node("MultiplyNode").In("A", up.Out()).In("B", lift.Out());
                SgNode offset = g.Node("AddNode").In("A", pushV.Out()).In("B", liftV.Out());
                desplazada = g.Node("AddNode").In("A", po.Out()).In("B", offset.Out());
            }

            SgNode color, suavidad;
            using (g.Group("6 · Ceniza"))
            {
                g.Sticky("Gris antes de desaparecer",
                    "Una banda tres veces más ancha que el borde (Smoothstep invertido sobre el resto) vira el color a gris ceniza y "
                    + "baja la suavidad a casi mate: el cuerpo se ve calcinado justo antes de que el recorte lo borre. Sólo con "
                    + "Disolucion mayor que 0.");
                SgNode w3 = g.Node("MultiplyNode").In("A", ancho.Port).In("B", 3f);
                SgNode ss = g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", w3.Out()).In("In", resto.Out());
                SgNode near = g.Node("OneMinusNode").In("In", ss.Out());
                SgNode a1 = g.Node("MultiplyNode").In("A", near.Out()).In("B", activo.Out());
                SgNode ash = g.Node("MultiplyNode").In("A", a1.Out()).In("B", 0.85f);
                color = g.Node("LerpNode").In("A", capaNode.Out("ColorFinal")).In("B", AshColor).In("T", ash.Out());
                suavidad = g.Node("LerpNode").In("A", capaNode.Out("Suavidad")).In("B", 0.05f).In("T", ash.Out());
            }

            g.Vertex.Position(desplazada.Out());
            g.Fragment.BaseColor(color.Out())
                .Smoothness(suavidad.Out())
                .NormalTS(capaNode.Out("Relieve"))
                .Metallic(g.Constant(0f))
                .Emission(emision.Out())
                .Alpha(bordeNode.Out("Recorte"))
                .AlphaClipThreshold(g.Constant(0.5f));

            SgReport report = g.Save();
            context.Log.Info("SH-EL-03: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
