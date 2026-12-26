// VFXFinal · WP-P3 · contrato v2-SP
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Los cuatro Shader Graph del outline estilo L4D2 (contrato exacto en <c>Docs/OUTLINE.md</c>, sección 4). Los
    /// dibuja <c>SilhouetteOutlineFeature</c> como materiales de reemplazo (P1 a P3) y como pasada de pantalla
    /// completa (P4). Todas las propiedades dinámicas son globals <c>_VFX_Outline*</c> que fija la feature por cámara
    /// (no expuestas); las de estilo de la trama están expuestas en el material.
    /// </summary>
    public sealed class ShEl01_OutlineGraphs : IEffectGraphBuilder
    {
        public const string MarkPath = "Shaders/SH-EL-01_Outline_Marca.shadergraph";
        public const string FillPath = "Shaders/SH-EL-01_Outline_Relleno.shadergraph";
        public const string MaskPath = "Shaders/SH-EL-01_Outline_Mascara.shadergraph";
        public const string HaloPath = "Shaders/SH-EL-01_Outline_Halo.shadergraph";

        private const string Dynamic = "Dinámico (código)";

        public string EffectCode => "SH-EL-01";

        public void Build(IGraphBuildContext context)
        {
            Report(context, BuildMark(context));
            Report(context, BuildFill(context));
            Report(context, BuildMask(context));
            Report(context, BuildHalo(context));
        }

        private static void Report(IGraphBuildContext context, SgReport report)
        {
            string line = "SH-EL-01: " + report.AssetPath + " · " + report.Nodes + " nodos, " + report.Groups + " grupos, "
                + report.Errors + " errores.";
            if (report.Errors > 0)
            {
                context.Log.Error(line + " " + string.Join(" | ", report.ErrorMessages));
            }
            else
            {
                context.Log.Info(line);
            }
        }

        // ------------------------------------------------------------------ P1 · Marca (Unlit opaco, trivial)
        private static SgReport BuildMark(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(MarkPath, SgTarget.UrpUnlit(s => s.Opaque().CastShadows(false)));
            SgProperty color;
            using (g.Category("Superficie"))
            {
                color = g.Color("Color Marca", "_ColorMarca", new Color(1f, 1f, 1f, 1f), false);
            }

            using (g.Group("1 · Marca de lo visible"))
            {
                g.Sticky("Sólo escribe el stencil",
                    "La pasada P1 dibuja los objetivos con este material, ZTest LEqual y la escritura de color apagada: lo único que "
                    + "queda es el bit 0x08 del stencil donde el objetivo se ve. El color da igual; la feature fija el estado.");
                g.Fragment.BaseColor(color.Port);
            }

            return g.Save();
        }

        // ------------------------------------------------------------------ P2 · Relleno de lo oculto
        private static SgReport BuildFill(IGraphBuildContext context)
        {
            // PED-P2-01: sin calcomanías ni SSAO por defecto (opciones del Unlit de URP 17; en URP 14 no existen y no cambia nada).
            SgGraph g = context.ShaderGraph(FillPath, SgTarget.UrpUnlit(s => s
                .Transparent(SgBlend.Alpha).ZTest(SgZTest.Greater).ZWrite(SgZWrite.Off).CastShadows(false).ReceiveShadows(false)
                .DefaultDecalBlending(false).DefaultSsao(false)));

            SgProperty color, fade, fill, frequency, speed, intensity;
            using (g.Category(Dynamic))
            {
                color = g.Global("Color Categoria", "_VFX_OutlineColor", SgType.Color);
                fade = g.Global("Fundido Distancia", "_VFX_OutlineFade", SgType.Vector4);
                fill = g.Global("Alfa Relleno", "_VFX_OutlineFill", SgType.Vector4);
            }

            using (g.Category("Animación"))
            {
                frequency = g.Float("Frecuencia Trama", "_FrecuenciaTrama", 140f);
                speed = g.Float("Velocidad Trama", "_VelocidadTrama", 2f);
                intensity = g.Range("Intensidad Trama", "_IntensidadTrama", 0.3f, 0f, 1f);
            }

            SgPort tint;
            using (g.Group("1 · Color de categoría"))
            {
                g.Sticky("Color por categoría",
                    "La feature dibuja el relleno una vez por categoría (de la 6 a la 1) y antes de cada una fija el global "
                    + "_VFX_OutlineColor: un solo material sirve para las seis sin MaterialPropertyBlock.");
                tint = color.Port;
            }

            SgPort fadeFactor = FadeByDistance(g, fade, "2 · Fundido por distancia");

            SgPort pattern;
            using (g.Group("3 · Trama sutil"))
            {
                g.Sticky("Rayos X",
                    "Sine no se vio en cursada: el seno de la altura en pantalla por la frecuencia más el tiempo arma rayas finas que "
                    + "suben. Se lleva a 0..1 y se mezcla con 1 según la intensidad, así el relleno se lee como rayos X sin parpadear.");
                SgNode screen = g.Node("ScreenPositionNode").Set("screenSpaceType", "Default");
                SgNode split = g.Node("SplitNode").In("In", screen.Out());
                SgNode lines = g.Node("MultiplyNode").In("A", split.Out("G")).In("B", frequency.Port);
                SgNode drift = g.Node("MultiplyNode").In("A", g.Node("TimeNode").Out("Time")).In("B", speed.Port);
                SgNode phase = g.Node("AddNode").In("A", lines.Out()).In("B", drift.Out());
                SgNode sine = g.Node("SineNode").In("In", phase.Out());
                SgNode wave01 = g.Node("MultiplyNode").In("A", g.Node("AddNode").In("A", sine.Out()).In("B", 1f).Out()).In("B", 0.5f);
                pattern = g.Node("LerpNode").In("A", 1f).In("B", wave01.Out()).In("T", intensity.Port).Out();
            }

            using (g.Group("4 · Alfa"))
            {
                g.Sticky("Alfa del relleno",
                    "Alfa = _VFX_OutlineFill.x (0,28 por defecto) x fundido x trama. La feature exige además en el stencil que el "
                    + "píxel no sea visible (0x08 = 0) ni tenga ya relleno (0x04 = 0): cada píxel tapado recibe relleno una sola vez.");
                SgNode fillSplit = g.Node("SplitNode").In("In", fill.Port);
                SgNode alpha = g.Node("MultiplyNode").In("A", fillSplit.Out("R")).In("B", fadeFactor);
                SgNode alphaPattern = g.Node("MultiplyNode").In("A", alpha.Out()).In("B", pattern);
                g.Fragment.BaseColor(tint);
                g.Fragment.Alpha(alphaPattern.Out());
            }

            return g.Save();
        }

        // ------------------------------------------------------------------ P3 · Máscara de silueta
        private static SgReport BuildMask(IGraphBuildContext context)
        {
            // PED-P2-01: la máscara no es color (R = fundido, B = índice / 8). Con "Default SSAO" el Unlit de URP 17 multiplicaría
            // su RGB por la oclusión y con "Default Decal Blending" le mezclaría calcomanías DBuffer: las dos van apagadas.
            SgGraph g = context.ShaderGraph(MaskPath, SgTarget.UrpUnlit(s => s
                .Opaque().ZTest(SgZTest.Always).ZWrite(SgZWrite.Off).CastShadows(false).ReceiveShadows(false)
                .DefaultDecalBlending(false).DefaultSsao(false)));

            SgProperty fade, index;
            using (g.Category(Dynamic))
            {
                fade = g.Global("Fundido Distancia", "_VFX_OutlineFade", SgType.Vector4);
                index = g.Global("Indice Categoria", "_VFX_OutlineIndex", SgType.Float);
            }

            SgPort fadeFactor = FadeByDistance(g, fade, "1 · Fundido");

            using (g.Group("2 · Índice de categoría"))
            {
                g.Sticky("Prioridad en el canal azul",
                    "B = _VFX_OutlineIndex / 8 (1/8 a 6/8). La feature mezcla la máscara con Max: donde dos siluetas se pisan gana el "
                    + "índice mayor, que es la prioridad. R lleva el fundido, G queda en 0 (reservado) y A = 1 por ser opaco.");
                SgNode encoded = g.Node("DivideNode").In("A", index.Port).In("B", 8f);
                SgNode rgb = g.Node("CombineNode").In("R", fadeFactor).In("G", 0f).In("B", encoded.Out());
                g.Fragment.BaseColor(rgb.Out("RGB"));
            }

            return g.Save();
        }

        // ------------------------------------------------------------------ P4 · Halo (Fullscreen)
        private static SgReport BuildHalo(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(HaloPath, SgTarget.UrpFullscreen(SgFullscreenBlend.Alpha));
            string dilate = context.SharedSubGraph("SGS_Dilatar8");

            SgProperty mask, texel, pulse, fill;
            var palette = new SgProperty[6];
            using (g.Category(Dynamic))
            {
                mask = g.Global("Mascara Silueta", "_VFX_OutlineMask", SgType.Texture2D);
                texel = g.Global("Radio Halo", "_VFX_OutlineTexel", SgType.Vector4);
                pulse = g.Global("Pulso Halo", "_VFX_OutlinePulse", SgType.Float);
                fill = g.Global("Alfa Velo", "_VFX_OutlineFill", SgType.Vector4);
                palette[0] = g.Global("Color Aliado", "_VFX_OutlineColor1", SgType.Color);
                palette[1] = g.Global("Color Item", "_VFX_OutlineColor2", SgType.Color);
                palette[2] = g.Global("Color Arma", "_VFX_OutlineColor3", SgType.Color);
                palette[3] = g.Global("Color Objetivo", "_VFX_OutlineColor4", SgType.Color);
                palette[4] = g.Global("Color Enemigo", "_VFX_OutlineColor5", SgType.Color);
                palette[5] = g.Global("Color Enemigo Especial", "_VFX_OutlineColor6", SgType.Color);
            }

            SgPort center, dilated, radiusUv, softV;
            using (g.Group("1 · Dilatación"))
            {
                g.Sticky("Máscara agrandada en pantalla",
                    "Radio en UV = _VFX_OutlineTexel.y x pulso (la feature ya lo pasó de píxeles a 1080p a la cámara). SGS_Dilatar8 mide "
                    + "en texeles: Radio = UV / alto de texel (Texture Size). Dos llamadas, radio r y r/2: 16 lecturas + el centro. "
                    + "Maximum no se vio en cursada: junta las dos dilataciones canal a canal.");
                SgNode screen = g.Node("ScreenPositionNode").Set("screenSpaceType", "Default");
                SgNode texelSplit = g.Node("SplitNode").In("In", texel.Port);
                SgNode radius = g.Node("MultiplyNode").In("A", texelSplit.Out("G")).In("B", pulse.Port);
                SgNode size = g.Node("Texture2DPropertiesNode").In("Texture", mask.Port);
                SgNode safeTexel = g.Node("MaximumNode").In("A", size.Out("Texel Height")).In("B", 0.000001f);
                SgNode radiusPx = g.Node("DivideNode").In("A", radius.Out()).In("B", safeTexel.Out());
                SgNode halfPx = g.Node("MultiplyNode").In("A", radiusPx.Out()).In("B", 0.5f);
                SgNode outer = g.SubGraphNode(dilate, ("Textura", mask.Port), ("Coordenadas UV", screen.Out()), ("Radio", radiusPx.Out()));
                SgNode inner = g.SubGraphNode(dilate, ("Textura", mask.Port), ("Coordenadas UV", screen.Out()), ("Radio", halfPx.Out()));
                dilated = g.Node("MaximumNode").In("A", outer.Out("Dilatado")).In("B", inner.Out("Dilatado")).Out();
                center = outer.Out("Centro");
                radiusUv = radius.Out();
                softV = texelSplit.Out("A");
            }

            SgPort ring;
            SgNode dilatedSplit, centerSplit;
            using (g.Group("2 · Anillo"))
            {
                g.Sticky("Contorno de grosor constante",
                    "Anillo = saturate(dilatado - centro) sobre la cobertura (A): vale 1 sólo afuera de la silueta, hasta el radio. "
                    + "Smoothstep entre 0 y borde/radio (_VFX_OutlineTexel.w) le da el borde suave; se multiplica por el fundido "
                    + "por distancia dilatado (R), que llega en 0 a 60 m.");
                dilatedSplit = g.Node("SplitNode").In("In", dilated);
                centerSplit = g.Node("SplitNode").In("In", center);
                SgNode coverage = g.Node("SaturateNode").In("In", g.Node("SubtractNode").In("A", dilatedSplit.Out("A")).In("B", centerSplit.Out("A")).Out());
                SgNode edge = g.Node("DivideNode").In("A", softV).In("B", g.Node("MaximumNode").In("A", radiusUv).In("B", 0.00001f).Out());
                SgNode edgeClamped = g.Node("ClampNode").In("In", edge.Out()).In("Min", 0.05f).In("Max", 1f);
                SgNode soft = g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", edgeClamped.Out()).In("In", coverage.Out());
                ring = g.Node("MultiplyNode").In("A", soft.Out()).In("B", dilatedSplit.Out("R")).Out();
            }

            SgPort color;
            using (g.Group("3 · Color por índice"))
            {
                g.Sticky("Paleta de seis categorías",
                    "Índice = Floor(B / A x 8 + 0,5): dividir por la cobertura corrige el filtrado bilineal del borde. Absolute no se vio "
                    + "en cursada: cada color k pesa 1 - saturate(|índice - k|), o sea 1 sólo en su categoría; la suma da el color.");
                SgNode safeCoverage = g.Node("MaximumNode").In("A", dilatedSplit.Out("A")).In("B", 0.0001f);
                SgNode normalized = g.Node("DivideNode").In("A", dilatedSplit.Out("B")).In("B", safeCoverage.Out());
                SgNode scaled = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", normalized.Out()).In("B", 8f).Out()).In("B", 0.5f);
                SgNode category = g.Node("FloorNode").In("In", scaled.Out());
                SgPort sum = null;
                for (int k = 1; k <= 6; k++)
                {
                    SgNode distance = g.Node("AbsoluteNode").In("In", g.Node("SubtractNode").In("A", category.Out()).In("B", k).Out());
                    SgNode weight = g.Node("OneMinusNode").In("In", g.Node("SaturateNode").In("In", distance.Out()).Out());
                    SgNode term = g.Node("MultiplyNode").In("A", palette[k - 1].Port).In("B", weight.Out());
                    sum = sum == null ? term.Out() : g.Node("AddNode").In("A", sum).In("B", term.Out()).Out();
                }

                color = sum;
            }

            SgPort pulsedRing;
            using (g.Group("4 · Pulso"))
            {
                g.Sticky("Pulso sutil",
                    "_VFX_OutlinePulse ya llega evaluado por la vista con el reloj del ámbito (1 + 0,15 sen(2 pi 0,8 t)); el grafo sólo "
                    + "lo multiplica por el alfa del anillo (el radio ya lo usó en el grupo 1). Con el pulso apagado vale 1.");
                pulsedRing = g.Node("MultiplyNode").In("A", ring).In("B", pulse.Port).Out();
            }

            SgPort veil;
            using (g.Group("5 · Velo interior"))
            {
                g.Sticky("Velo de lo visible",
                    "Dentro de la silueta (centro) se pinta un velo muy leve del mismo color: _VFX_OutlineFill.y (0,06) por el fundido "
                    + "del centro. Así el objeto visible se reconoce sin taparlo, y lo tapado ya tiene su relleno de la pasada 2.");
                SgNode fillSplit = g.Node("SplitNode").In("In", fill.Port);
                veil = g.Node("MultiplyNode").In("A", centerSplit.Out("R")).In("B", fillSplit.Out("G")).Out();
            }

            using (g.Group("6 · Salida"))
            {
                g.Sticky("Mezcla alfa sobre la cámara",
                    "Color = paleta; alfa = saturate(max(anillo x pulso, velo)). El Fullscreen mezcla con SrcAlpha OneMinusSrcAlpha "
                    + "sobre el color de la cámara: donde no hay silueta el alfa es 0 y la imagen queda idéntica.");
                SgNode alpha = g.Node("SaturateNode").In("In", g.Node("MaximumNode").In("A", pulsedRing).In("B", veil).Out());
                g.Fragment.BaseColor(color);
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }

        /// <summary>1 - Smoothstep(inicio, fin, Distance(cámara, posición de mundo)): 1 hasta 35 m, 0 a 60 m.</summary>
        private static SgPort FadeByDistance(SgGraph g, SgProperty fade, string groupTitle)
        {
            using (g.Group(groupTitle))
            {
                g.Sticky("Fundido por distancia",
                    "Camera y Distance no se vieron en cursada: Distance entre la posición de la cámara y la del fragmento en mundo. "
                    + "Smoothstep entre _VFX_OutlineFade.x (35 m) y .y (60 m), invertido con One Minus: 1 cerca y 0 lejos.");
                SgNode camera = g.Node("CameraNode");
                SgNode position = g.Node("PositionNode").Set("Space", "World");
                SgNode distance = g.Node("DistanceNode").In("A", camera.Out("Position")).In("B", position.Out());
                SgNode fadeSplit = g.Node("SplitNode").In("In", fade.Port);
                SgNode ramp = g.Node("SmoothstepNode").In("Edge1", fadeSplit.Out("R")).In("Edge2", fadeSplit.Out("G")).In("In", distance.Out());
                return g.Node("OneMinusNode").In("In", ramp.Out()).Out();
            }
        }
    }
}
