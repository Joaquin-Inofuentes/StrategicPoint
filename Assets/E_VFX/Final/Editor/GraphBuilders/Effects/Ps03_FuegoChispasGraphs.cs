// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Grafos de PS-03 (Fuego y chispas), materiales de partículas Shuriken: <c>Shaders/PS_Fuego.shadergraph</c> (URP
    /// Unlit transparente aditivo: llamas, chispas, estelas y brasas) y <c>Shaders/PS_Humo.shadergraph</c> (URP Unlit
    /// transparente alfa). Sprite procedural sin texturas; la edad de la partícula llega por custom vertex streams en
    /// <c>UV0.z</c> y el color del Color over Lifetime por el color de vértice. Los reutiliza EX-05 (humo del cráter).
    /// </summary>
    public sealed class Ps03_FuegoChispasGraphs : IEffectGraphBuilder
    {
        public const string FirePath = "Shaders/PS_Fuego.shadergraph";
        public const string SmokePath = "Shaders/PS_Humo.shadergraph";

        public string EffectCode => "PS-03";

        public void Build(IGraphBuildContext context)
        {
            SgReport fire = BuildFire(context);
            context.Log.Info("PS-03: " + fire.AssetPath + " " + fire.Nodes + " nodos, " + fire.Groups + " grupos, " + fire.Errors + " errores.");
            SgReport smoke = BuildSmoke(context);
            context.Log.Info("PS-03: " + smoke.AssetPath + " " + smoke.Nodes + " nodos, " + smoke.Groups + " grupos, " + smoke.Errors + " errores.");
        }

        // ------------------------------------------------------------------ PS_Fuego

        private static SgReport BuildFire(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(FirePath,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).CastShadows(false).ReceiveShadows(false)));

            string panner = context.SharedSubGraph("SGS_Panner");
            string radial = context.SharedSubGraph("SGS_MascaraRadial");
            string fbm = context.SharedSubGraph("SGS_RuidoFBM");
            string heatRamp = context.SharedSubGraph("SGS_RampaCalor");
            string flicker = context.SharedSubGraph("SGS_Parpadeo");

            SgProperty tint, emission, softness, irregular, noiseScale, trail;
            SgProperty swaySpeed, swayAmount, flickerSpeed;
            SgProperty intensity, seed;
            using (g.Category("Superficie"))
            {
                tint = g.Color("Color Fuego", "_ColorFuego", new Color(1f, 1f, 1f, 1f), true);
                emission = g.Float("Intensidad Emision", "_IntensidadEmision", 4f);
                softness = g.Range("Suavidad Borde", "_SuavidadBorde", 0.35f, 0.01f, 1f);
                irregular = g.Range("Irregularidad", "_Irregularidad", 0.3f, 0f, 1f);
                noiseScale = g.Float("Escala Ruido", "_EscalaRuido", 5f);
                trail = g.Range("Modo Estela", "_ModoEstela", 0f, 0f, 1f);
            }

            using (g.Category("Animación"))
            {
                swaySpeed = g.Float("Velocidad Ondulacion", "_VelocidadOndulacion", 3f);
                swayAmount = g.Range("Amplitud Ondulacion", "_AmplitudOndulacion", 0.06f, 0f, 0.3f);
                flickerSpeed = g.Float("Velocidad Parpadeo", "_VelocidadParpadeo", 9f);
            }

            using (g.Category("Dinámico (código)"))
            {
                intensity = g.Range("Intensidad", "_Intensidad", 1f, 0f, 1f);
                seed = g.Float("Semilla", "_Semilla", 0f);
            }

            SgPort uv, age, vertexColor, vertexAlpha;
            using (g.Group("1 · Datos de la partícula"))
            {
                g.Sticky("Edad por custom vertex streams",
                    "El Renderer de cada ParticleSystem manda Position, Color, UV y AgePercent: UV0.xy es la UV del quad y UV0.z la edad normalizada (0 al nacer, 1 al morir). El color de vértice trae el Color over Lifetime (tinte y alfa).");
                SgNode uvNode = g.Node("UVNode");
                SgNode split = g.Node("SplitNode").In("In", uvNode.Out());
                uv = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).Out("RG");
                age = split.Out("B");
                SgNode color = g.Node("VertexColorNode");
                SgNode colorSplit = g.Node("SplitNode").In("In", color.Out());
                vertexColor = color.Out();
                vertexAlpha = colorSplit.Out("A");
            }

            SgPort swayedUv;
            using (g.Group("2 · Ondulación de la llama"))
            {
                g.Sticky("Seno que mece la llama",
                    "Un seno de (UV.y por 6 + tiempo por la velocidad + semilla del emisor) corre la UV en X; se multiplica por UV.y para que la base quede quieta y la punta se mezca, como una lengua de fuego.");
                SgNode uvSplit = g.Node("SplitNode").In("In", uv);
                SgNode height = g.Node("MultiplyNode").In("A", uvSplit.Out("G")).In("B", 6f);
                SgNode time = g.Node("TimeNode");
                SgNode speed = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", swaySpeed.Port);
                SgNode phase = g.Node("AddNode").In("A", height.Out()).In("B", speed.Out());
                SgNode phaseSeed = g.Node("AddNode").In("A", phase.Out()).In("B", seed.Port);
                SgNode sine = g.Node("SineNode").In("In", phaseSeed.Out());
                SgNode amount = g.Node("MultiplyNode").In("A", sine.Out()).In("B", swayAmount.Port);
                SgNode offsetX = g.Node("MultiplyNode").In("A", amount.Out()).In("B", uvSplit.Out("G"));
                SgNode offset = g.Node("CombineNode").In("R", offsetX.Out()).In("G", 0f);
                swayedUv = g.Node("TilingAndOffsetNode").In("UV", uv).In("Offset", offset.Out("RG")).Out();
            }

            SgPort mask;
            using (g.Group("3 · Sprite procedural"))
            {
                g.Sticky("Forma sin textura",
                    "SGS_MascaraRadial da un disco de borde irregular sobre la UV ondulada. Para las estelas (Modo Estela = 1) se mezcla con una banda a lo ancho: 1 - (2·UV.y - 1)², así la estela es un trazo parejo a lo largo.");
                SgPort disc = g.SubGraph(radial,
                    ("Coordenadas UV", swayedUv),
                    ("Radio", g.Constant(0.75f)),
                    ("Suavidad", softness.Port),
                    ("Irregularidad", irregular.Port),
                    ("Frecuencia", g.Constant(6f)),
                    ("Desfase", seed.Port));
                SgNode uvSplit = g.Node("SplitNode").In("In", uv);
                SgNode across = g.Node("RemapNode").In("In", uvSplit.Out("G"))
                    .In("In Min Max", new Vector4(0f, 1f, 0f, 0f)).In("Out Min Max", new Vector4(-1f, 1f, 0f, 0f));
                SgNode squared = g.Node("MultiplyNode").In("A", across.Out()).In("B", across.Out());
                SgNode band = g.Node("OneMinusNode").In("In", squared.Out());
                SgNode bandClamp = g.Node("SaturateNode").In("In", band.Out());
                mask = g.Node("LerpNode").In("A", disc).In("B", bandClamp.Out()).In("T", trail.Port).Out();
            }

            SgPort erosion;
            using (g.Group("4 · Erosión por edad"))
            {
                g.Sticky("Se deshace al envejecer",
                    "SGS_Panner hace subir la UV y SGS_RuidoFBM da un ruido que, por la forma, se corta con Smoothstep entre la edad y edad + 0,25: la partícula se come desde los huecos del ruido a medida que envejece.");
                SgPort rising = g.SubGraph(panner,
                    ("Coordenadas UV", uv),
                    ("Velocidad", g.Constant(new Vector4(0f, -0.6f, 0f, 0f))));
                SgPort noise = g.SubGraph(fbm, ("Coordenadas UV", rising), ("Escala", noiseScale.Port));
                SgNode shaped = g.Node("MultiplyNode").In("A", noise).In("B", mask);
                SgNode edge2 = g.Node("AddNode").In("A", age).In("B", 0.25f);
                erosion = g.Node("SmoothstepNode").In("Edge1", age).In("Edge2", edge2.Out()).In("In", shaped.Out()).Out();
            }

            using (g.Group("5 · Color de fuego"))
            {
                g.Sticky("Calor y parpadeo",
                    "Calor = forma x (1 - edad): SGS_RampaCalor lo pasa a color HDR (blanco amarillo en el centro joven, rojo al enfriarse). SGS_Parpadeo modula el brillo; la Intensidad que escribe la vista por código escala color y alfa.");
                SgNode youth = g.Node("OneMinusNode").In("In", age);
                SgNode heat = g.Node("MultiplyNode").In("A", mask).In("B", youth.Out());
                SgPort ramp = g.SubGraph(heatRamp, ("Calor", heat.Out()), ("Intensidad", emission.Port));
                SgPort flick = g.SubGraph(flicker,
                    ("Velocidad", flickerSpeed.Port), ("Semilla", seed.Port), ("Intensidad", g.Constant(0.3f)));
                SgNode tinted = g.Node("MultiplyNode").In("A", ramp).In("B", tint.Port);
                SgNode colored = g.Node("MultiplyNode").In("A", tinted.Out()).In("B", vertexColor);
                SgNode flickered = g.Node("MultiplyNode").In("A", colored.Out()).In("B", flick);
                SgNode lit = g.Node("MultiplyNode").In("A", flickered.Out()).In("B", intensity.Port);
                SgNode alphaA = g.Node("MultiplyNode").In("A", erosion).In("B", vertexAlpha);
                SgNode alpha = g.Node("MultiplyNode").In("A", alphaA.Out()).In("B", intensity.Port);
                g.Fragment.BaseColor(lit.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }

        // ------------------------------------------------------------------ PS_Humo

        private static SgReport BuildSmoke(IGraphBuildContext context)
        {
            SgGraph g = context.ShaderGraph(SmokePath,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).CastShadows(false).ReceiveShadows(false)));

            string panner = context.SharedSubGraph("SGS_Panner");
            string radial = context.SharedSubGraph("SGS_MascaraRadial");
            string fbm = context.SharedSubGraph("SGS_RuidoFBM");

            SgProperty dark, light, glowColor, softness, irregular, noiseScale;
            SgProperty swirlSpeed, swirlAmount;
            SgProperty density, glow, seed;
            using (g.Category("Superficie"))
            {
                dark = g.Color("Color Humo", "_ColorHumo", new Color(0.2f, 0.19f, 0.18f, 0.85f), false);
                light = g.Color("Color Humo Claro", "_ColorHumoClaro", new Color(0.55f, 0.54f, 0.52f, 1f), false);
                glowColor = g.Color("Color Brillo", "_ColorBrillo", new Color(1.6f, 0.7f, 0.25f, 1f), true);
                softness = g.Range("Suavidad Borde", "_SuavidadBorde", 0.5f, 0.01f, 1f);
                irregular = g.Range("Irregularidad", "_Irregularidad", 0.35f, 0f, 1f);
                noiseScale = g.Float("Escala Ruido", "_EscalaRuido", 3f);
            }

            using (g.Category("Animación"))
            {
                swirlSpeed = g.Float("Velocidad Remolino", "_VelocidadRemolino", 0.6f);
                swirlAmount = g.Range("Amplitud Remolino", "_AmplitudRemolino", 0.05f, 0f, 0.2f);
            }

            using (g.Category("Dinámico (código)"))
            {
                density = g.Range("Densidad", "_Densidad", 1f, 0f, 1f);
                glow = g.Range("Brillo Fuego", "_BrilloFuego", 0f, 0f, 1f);
                seed = g.Float("Semilla", "_Semilla", 0f);
            }

            SgPort uv, age, vertexColor, vertexAlpha;
            using (g.Group("1 · Datos de la partícula"))
            {
                g.Sticky("Edad por custom vertex streams",
                    "Igual que en PS_Fuego: UV0.xy es la UV del quad, UV0.z la edad normalizada (AgePercent) y el color de vértice trae el Color over Lifetime del ParticleSystem de humo (tono y alfa a lo largo de la vida).");
                SgNode uvNode = g.Node("UVNode");
                SgNode split = g.Node("SplitNode").In("In", uvNode.Out());
                uv = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G")).Out("RG");
                age = split.Out("B");
                SgNode color = g.Node("VertexColorNode");
                SgNode colorSplit = g.Node("SplitNode").In("In", color.Out());
                vertexColor = color.Out();
                vertexAlpha = colorSplit.Out("A");
            }

            SgPort swirled;
            using (g.Group("2 · Remolino"))
            {
                g.Sticky("Seno y coseno que arremolinan",
                    "Seno y coseno del tiempo (más la edad y la semilla como fase) corren la UV en X e Y en direcciones cruzadas: el borde del humo se retuerce despacio sin mover el quad.");
                SgNode time = g.Node("TimeNode");
                SgNode speed = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", swirlSpeed.Port);
                SgNode ageTurn = g.Node("MultiplyNode").In("A", age).In("B", 3f);
                SgNode phase = g.Node("AddNode").In("A", speed.Out()).In("B", ageTurn.Out());
                SgNode phaseSeed = g.Node("AddNode").In("A", phase.Out()).In("B", seed.Port);
                SgNode sine = g.Node("SineNode").In("In", phaseSeed.Out());
                SgNode cosine = g.Node("CosineNode").In("In", phaseSeed.Out());
                SgNode offset = g.Node("CombineNode").In("R", sine.Out()).In("G", cosine.Out());
                SgNode scaled = g.Node("MultiplyNode").In("A", offset.Out("RG")).In("B", swirlAmount.Port);
                swirled = g.Node("TilingAndOffsetNode").In("UV", uv).In("Offset", scaled.Out()).Out();
            }

            SgPort mask;
            using (g.Group("3 · Sprite procedural"))
            {
                g.Sticky("Bocanada sin textura",
                    "SGS_MascaraRadial con borde blando e irregular sobre la UV arremolinada da la forma de la bocanada; la semilla del emisor desfasa el contorno para que dos fuegos no echen el mismo humo.");
                mask = g.SubGraph(radial,
                    ("Coordenadas UV", swirled),
                    ("Radio", g.Constant(0.8f)),
                    ("Suavidad", softness.Port),
                    ("Irregularidad", irregular.Port),
                    ("Frecuencia", g.Constant(5f)),
                    ("Desfase", seed.Port));
            }

            SgPort erosion;
            using (g.Group("4 · Erosión por edad"))
            {
                g.Sticky("Se disuelve al subir",
                    "SGS_Panner y SGS_RuidoFBM dan un ruido que sube; Smoothstep entre 0,8·edad y 0,8·edad + 0,3 sobre ruido por forma hace que el humo viejo se deshilache en vez de achicarse.");
                SgPort rising = g.SubGraph(panner,
                    ("Coordenadas UV", uv),
                    ("Velocidad", g.Constant(new Vector4(0.05f, -0.25f, 0f, 0f))));
                SgPort noise = g.SubGraph(fbm, ("Coordenadas UV", rising), ("Escala", noiseScale.Port));
                SgNode shaped = g.Node("MultiplyNode").In("A", noise).In("B", mask);
                SgNode edge1 = g.Node("MultiplyNode").In("A", age).In("B", 0.8f);
                SgNode edge2 = g.Node("AddNode").In("A", edge1.Out()).In("B", 0.3f);
                erosion = g.Node("SmoothstepNode").In("Edge1", edge1.Out()).In("Edge2", edge2.Out()).In("In", shaped.Out()).Out();
            }

            using (g.Group("5 · Color y luz del fuego"))
            {
                g.Sticky("Humo iluminado desde abajo",
                    "El tono va del Color Humo al claro con la edad, por el color de vértice. Brillo Fuego (lo escribe la vista con el parpadeo de la luz) suma un resplandor naranja en la parte baja del humo joven.");
                SgNode toned = g.Node("LerpNode").In("A", dark.Port).In("B", light.Port).In("T", age);
                SgNode colored = g.Node("MultiplyNode").In("A", toned.Out()).In("B", vertexColor);
                SgNode uvSplit = g.Node("SplitNode").In("In", uv);
                SgNode low = g.Node("OneMinusNode").In("In", uvSplit.Out("G"));
                SgNode youth = g.Node("OneMinusNode").In("In", age);
                SgNode glowMask = g.Node("MultiplyNode").In("A", low.Out()).In("B", youth.Out());
                SgNode glowAmount = g.Node("MultiplyNode").In("A", glowMask.Out()).In("B", glow.Port);
                SgNode glowRgb = g.Node("MultiplyNode").In("A", glowColor.Port).In("B", glowAmount.Out());
                SgNode final = g.Node("AddNode").In("A", colored.Out()).In("B", glowRgb.Out());
                SgNode darkSplit = g.Node("SplitNode").In("In", dark.Port);
                SgNode alphaA = g.Node("MultiplyNode").In("A", erosion).In("B", vertexAlpha);
                SgNode alphaB = g.Node("MultiplyNode").In("A", alphaA.Out()).In("B", darkSplit.Out("A"));
                SgNode alpha = g.Node("MultiplyNode").In("A", alphaB.Out()).In("B", density.Port);
                g.Fragment.BaseColor(final.Out());
                g.Fragment.Alpha(alpha.Out());
            }

            return g.Save();
        }
    }
}
