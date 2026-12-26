// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// PP-01 · Shock de explosión: <c>Shaders/PP-01_ShockExplosion.shadergraph</c>, Fullscreen SIN mezcla: reescribe el
    /// color leyendo tres veces URP Sample Buffer (Blit Source; la feature "PP-01 Shock" pide copia de color). Todos los
    /// desplazamientos y el destello van multiplicados por <c>_VFX_ShockStrength</c>: con fuerza 0 se lee el mismo píxel
    /// y la imagen sale idéntica. Sin subgraphs (el seed declara subgraphs = No).
    /// </summary>
    public sealed class Pp01_ShockExplosionGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/PP-01_ShockExplosion.shadergraph";

        public string EffectCode => "PP-01";

        public void Build(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpFullscreen(SgFullscreenBlend.None));

            SgProperty radioMaximo, anchoAnillo, amplitud, aberracion, destello, frecuencia, sacudida;
            using (g.Category("Superficie"))
            {
                radioMaximo = g.Range("Radio Maximo", "_RadioMaximo", 1.2f, 0f, 2f);
                anchoAnillo = g.Range("Ancho Anillo", "_AnchoAnillo", 0.08f, 0.01f, 0.5f);
                amplitud = g.Range("Amplitud Distorsion", "_AmplitudDistorsion", 0.03f, 0f, 0.1f);
                aberracion = g.Range("Aberracion Cromatica", "_AberracionCromatica", 0.008f, 0f, 0.03f);
                destello = g.Range("Destello", "_Destello", 0.6f, 0f, 2f);
            }

            using (g.Category("Animación"))
            {
                frecuencia = g.Range("Frecuencia Ondas", "_FrecuenciaOndas", 30f, 0f, 80f);
                sacudida = g.Range("Sacudida", "_Sacudida", 0.006f, 0f, 0.02f);
            }

            SgProperty centro, progreso, fuerza;
            using (g.Category("Dinámico (código)"))
            {
                centro = g.Global("Shock Centro", "_VFX_ShockCenter", SgType.Vector4);
                progreso = g.Global("Shock Progreso", "_VFX_ShockProgress", SgType.Float);
                fuerza = g.Global("Shock Fuerza", "_VFX_ShockStrength", SgType.Float);
            }

            SgPort uv, aspecto, vector, radioPixel, radio, banda, fuerzaAtenuada;
            using (g.Group("1 · Anillo"))
            {
                g.Sticky("Anillo que se expande",
                    "Length y Screen no se vieron en cursada. v = (uv - centro) x (ancho/alto de la pantalla, 1) y r = Length(v): "
                    + "distancia al punto de la explosión sin óvalo. El centro viene por cámara (xy de viewport); si la "
                    + "explosión queda detrás de la cámara (z = 0) se usa el centro de la pantalla. radio = Progreso x Radio "
                    + "Maximo; banda = Smoothstep de subida x (1 - Smoothstep de bajada) de ancho Ancho Anillo; atenuación "
                    + "(1 - Progreso)^2 por la Fuerza.");
                SgNode pantalla = g.Node("ScreenPositionNode");
                SgNode partes = g.Node("SplitNode").In("In", pantalla.Out());
                uv = g.Node("CombineNode").In("R", partes.Out("R")).In("G", partes.Out("G")).Out("RG");
                SgNode c = g.Node("SplitNode").In("In", centro.Port);
                SgNode cxy = g.Node("CombineNode").In("R", c.Out("R")).In("G", c.Out("G"));
                SgNode centroSeguro = g.Node("LerpNode")
                    .In("A", new Vector4(0.5f, 0.5f, 0f, 0f))
                    .In("B", cxy.Out("RG"))
                    .In("T", c.Out("B"));
                SgNode d = g.Node("SubtractNode").In("A", uv).In("B", centroSeguro.Out());
                SgNode dPartes = g.Node("SplitNode").In("In", d.Out());
                SgNode screen = g.Node("ScreenNode");
                aspecto = g.Node("DivideNode").In("A", screen.Out("Width")).In("B", screen.Out("Height")).Out();
                vector = g.Node("CombineNode")
                    .In("R", g.Node("MultiplyNode").In("A", dPartes.Out("R")).In("B", aspecto).Out())
                    .In("G", dPartes.Out("G"))
                    .Out("RG");
                radioPixel = g.Node("LengthNode").In("In", vector).Out();
                radio = g.Node("MultiplyNode").In("A", progreso.Port).In("B", radioMaximo.Port).Out();
                SgNode subida = g.Node("SmoothstepNode")
                    .In("Edge1", g.Node("SubtractNode").In("A", radio).In("B", anchoAnillo.Port).Out())
                    .In("Edge2", radio)
                    .In("In", radioPixel);
                SgNode bajada = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode")
                    .In("Edge1", radio)
                    .In("Edge2", g.Node("AddNode").In("A", radio).In("B", anchoAnillo.Port).Out())
                    .In("In", radioPixel).Out());
                banda = g.Node("MultiplyNode").In("A", subida.Out()).In("B", bajada.Out()).Out();
                SgNode atenuacion = g.Node("PowerNode")
                    .In("A", g.Node("OneMinusNode").In("In", progreso.Port).Out())
                    .In("B", 2f);
                fuerzaAtenuada = g.Node("MultiplyNode").In("A", fuerza.Port).In("B", atenuacion.Out()).Out();
            }

            SgPort direccion, desplazamiento;
            using (g.Group("2 · Distorsión"))
            {
                g.Sticky("Empuje radial con ondas",
                    "Sine no se vio en cursada. El uv se empuja hacia afuera a lo largo de Normalize(v) por la banda x Amplitud "
                    + "Distorsion x Fuerza atenuada. Adentro del anillo se suman ondas Sine(r x Frecuencia Ondas - Progreso x 20) "
                    + "(x 0,3). Se suma 0,0001 a v para no normalizar un cero y el empuje en X se divide por el aspecto.");
                direccion = g.Node("NormalizeNode")
                    .In("In", g.Node("AddNode").In("A", vector).In("B", new Vector4(0.0001f, 0.0001f, 0f, 0f)).Out())
                    .Out();
                SgNode fase = g.Node("SubtractNode")
                    .In("A", g.Node("MultiplyNode").In("A", radioPixel).In("B", frecuencia.Port).Out())
                    .In("B", g.Node("MultiplyNode").In("A", progreso.Port).In("B", 20f).Out());
                SgNode onda = g.Node("SineNode").In("In", fase.Out());
                SgNode interior = g.Node("OneMinusNode").In("In", g.Node("SmoothstepNode")
                    .In("Edge1", g.Node("SubtractNode").In("A", radio)
                        .In("B", g.Node("MultiplyNode").In("A", anchoAnillo.Port).In("B", 3f).Out()).Out())
                    .In("Edge2", radio)
                    .In("In", radioPixel).Out());
                SgNode ondas = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", onda.Out()).In("B", interior.Out()).Out())
                    .In("B", 0.3f);
                SgNode magnitud = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode")
                        .In("A", g.Node("AddNode").In("A", banda).In("B", ondas.Out()).Out())
                        .In("B", amplitud.Port).Out())
                    .In("B", fuerzaAtenuada);
                SgNode empuje = g.Node("MultiplyNode").In("A", direccion).In("B", magnitud.Out());
                SgNode ePartes = g.Node("SplitNode").In("In", empuje.Out());
                desplazamiento = g.Node("CombineNode")
                    .In("R", g.Node("DivideNode").In("A", ePartes.Out("R")).In("B", aspecto).Out())
                    .In("G", ePartes.Out("G"))
                    .Out("RG");
            }

            SgPort uvFinal;
            using (g.Group("3 · Sacudida"))
            {
                g.Sticky("Temblor de cámara en pantalla",
                    "Sine y Cosine no se vieron en cursada. (Sine(Tiempo x 61), Cosine(Tiempo x 47)): dos frecuencias que no se "
                    + "repiten juntas, así el temblor no parece un círculo. Por Sacudida x Fuerza x (1 - Progreso): fuerte al "
                    + "principio y nulo al final. Se suma al uv junto con la distorsión del grupo 2.");
                SgNode tiempo = g.Node("TimeNode");
                SgNode sx = g.Node("SineNode").In("In", g.Node("MultiplyNode").In("A", tiempo.Out("Time")).In("B", 61f).Out());
                SgNode cy = g.Node("CosineNode").In("In", g.Node("MultiplyNode").In("A", tiempo.Out("Time")).In("B", 47f).Out());
                SgNode escala = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", sacudida.Port).In("B", fuerza.Port).Out())
                    .In("B", g.Node("OneMinusNode").In("In", progreso.Port).Out());
                SgNode temblor = g.Node("MultiplyNode")
                    .In("A", g.Node("CombineNode").In("R", sx.Out()).In("G", cy.Out()).Out("RG"))
                    .In("B", escala.Out());
                uvFinal = g.Node("AddNode")
                    .In("A", g.Node("AddNode").In("A", uv).In("B", desplazamiento).Out())
                    .In("B", temblor.Out())
                    .Out();
            }

            SgPort colorSeparado;
            using (g.Group("4 · Aberración cromática"))
            {
                g.Sticky("Tres lecturas del buffer",
                    "URP Sample Buffer (Blit Source) se lee tres veces: R adelantado y B atrasado a lo largo de Normalize(v), G en "
                    + "el uv desplazado. El corrimiento es Aberracion Cromatica x Fuerza atenuada x (banda + 0,25): máximo en el "
                    + "anillo. Con fuerza 0 las tres lecturas caen en el mismo píxel y el color no cambia.");
                SgNode corrimiento = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", aberracion.Port).In("B", fuerzaAtenuada).Out())
                    .In("B", g.Node("AddNode").In("A", banda).In("B", 0.25f).Out());
                SgNode delta = g.Node("MultiplyNode").In("A", direccion).In("B", corrimiento.Out());
                SgNode dPartes = g.Node("SplitNode").In("In", delta.Out());
                SgNode deltaUv = g.Node("CombineNode")
                    .In("R", g.Node("DivideNode").In("A", dPartes.Out("R")).In("B", aspecto).Out())
                    .In("G", dPartes.Out("G"));
                SgNode uvRojo = g.Node("AddNode").In("A", uvFinal).In("B", deltaUv.Out("RG"));
                SgNode uvAzul = g.Node("SubtractNode").In("A", uvFinal).In("B", deltaUv.Out("RG"));
                SgNode lecturaR = g.Node("UniversalSampleBufferNode").Set("bufferType", "BlitSource").In("UV", uvRojo.Out());
                SgNode lecturaG = g.Node("UniversalSampleBufferNode").Set("bufferType", "BlitSource").In("UV", uvFinal);
                SgNode lecturaB = g.Node("UniversalSampleBufferNode").Set("bufferType", "BlitSource").In("UV", uvAzul.Out());
                colorSeparado = g.Node("CombineNode")
                    .In("R", g.Node("SplitNode").In("In", lecturaR.Out("Output")).Out("R"))
                    .In("G", g.Node("SplitNode").In("In", lecturaG.Out("Output")).Out("G"))
                    .In("B", g.Node("SplitNode").In("In", lecturaB.Out("Output")).Out("B"))
                    .Out("RGB");
            }

            using (g.Group("5 · Destello y aturdimiento"))
            {
                g.Sticky("Fogonazo y color lavado",
                    "Saturation baja de 1 a 0,6 con Fuerza x (1 - Progreso): el aturdimiento lava los colores un instante. Encima se "
                    + "suma blanco (1 - Progreso)^4 x Destello x Fuerza: el fogonazo dura poco. Con fuerza 0 la saturación es 1 y "
                    + "el destello 0: salida = color leído.");
                SgNode aturdimiento = g.Node("MultiplyNode")
                    .In("A", fuerza.Port)
                    .In("B", g.Node("OneMinusNode").In("In", progreso.Port).Out());
                SgNode saturacion = g.Node("LerpNode").In("A", 1f).In("B", 0.6f).In("T", aturdimiento.Out());
                SgNode lavado = g.Node("SaturationNode").In("In", colorSeparado).In("Saturation", saturacion.Out());
                SgNode fogonazo = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode")
                        .In("A", g.Node("PowerNode").In("A", g.Node("OneMinusNode").In("In", progreso.Port).Out()).In("B", 4f).Out())
                        .In("B", destello.Port).Out())
                    .In("B", fuerza.Port);
                SgNode final = g.Node("AddNode").In("A", lavado.Out()).In("B", fogonazo.Out());
                g.Fragment.BaseColor(final.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("PP-01: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
