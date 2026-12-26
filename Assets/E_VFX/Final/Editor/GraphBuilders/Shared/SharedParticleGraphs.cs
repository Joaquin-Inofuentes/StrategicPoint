// VFXFinal · WP-16 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>
    /// Shader Graphs de partículas compartidos (Unlit transparentes con Support VFX Graph, sprite procedural sin texturas):
    /// Shaders/VFX_Fuego (aditivo), VFX_Humo (alfa) y VFX_Chispa (aditivo). Propiedades que el VFX alimenta desde la salida:
    /// "Edad Normalizada" (_EdadNormalizada, 0..1 = age / lifetime) y "Color Particula" (_ColorParticula, HDR; su alfa multiplica).
    /// Requiere los SGS_* (SharedSubGraphs.BuildAll antes).
    /// </summary>
    public static class SharedParticleGraphs
    {
        public const string Fuego = "Assets/E_VFX/Final/Shaders/VFX_Fuego.shadergraph";
        public const string Humo = "Assets/E_VFX/Final/Shaders/VFX_Humo.shadergraph";
        public const string Chispa = "Assets/E_VFX/Final/Shaders/VFX_Chispa.shadergraph";

        public static readonly string[] Paths = { Fuego, Humo, Chispa };

        public static void BuildAll(ILog log)
        {
            if (log == null) throw new ArgumentNullException(nameof(log));
            var failures = new List<string>();
            foreach (var (path, build) in new (string, Func<SgReport>)[] { (Fuego, BuildFuego), (Humo, BuildHumo), (Chispa, BuildChispa) })
            {
                try
                {
                    var r = build();
                    if (r.Errors > 0) { failures.Add(path + ": " + string.Join(" | ", r.ErrorMessages)); log.Error("[SharedParticleGraphs] " + path + ": " + string.Join(" | ", r.ErrorMessages)); }
                    else log.Info("[SharedParticleGraphs] " + r + (r.SupportsVfx ? ", VFX" : ", SIN VFX"));
                }
                catch (Exception e)
                {
                    failures.Add(path + ": " + e.Message);
                    log.Error("[SharedParticleGraphs] " + path + ": " + e);
                }
            }
            if (failures.Count > 0) throw new InvalidOperationException("SharedParticleGraphs.BuildAll:\n" + string.Join("\n", failures));
        }

        static string Sub(string name) { return SharedSubGraphs.PathOf(name); }

        static void Properties(SgGraph g, Color color, out SgProperty age, out SgProperty tint)
        {
            using (g.Category("Dinámico (código)"))
            {
                age = g.Range("Edad Normalizada", "_EdadNormalizada", 0f, 0f, 1f);
                tint = g.Color("Color Particula", "_ColorParticula", color, true);
            }
        }

        static SgPort Shape(SgGraph g, float radius, float softness, float irregular, out SgPort uv)
        {
            using (g.Group("1 · Sprite procedural"))
            {
                g.Sticky("Forma sin textura",
                    "SGS_MascaraRadial sobre las UV del quad da un disco de borde irregular; SGS_Panner hace subir el ruido para que el borde se mueva. Nada de texturas: todo es procedural.");
                var uvNode = g.Node("UVNode");
                uv = g.SubGraph(Sub(SharedSubGraphs.Panner), ("Coordenadas UV", uvNode.Out()), ("Velocidad", g.Constant(new Vector4(0f, -0.35f, 0f, 0f))));
                return g.SubGraph(Sub(SharedSubGraphs.MascaraRadial),
                    ("Coordenadas UV", g.Node("UVNode").Out()), ("Radio", g.Constant(radius)), ("Suavidad", g.Constant(softness)),
                    ("Irregularidad", g.Constant(irregular)), ("Frecuencia", g.Constant(6f)));
            }
        }

        static SgPort Erosion(SgGraph g, SgPort shape, SgPort uv, SgProperty age, float noiseScale)
        {
            using (g.Group("2 · Erosión por edad"))
            {
                g.Sticky("Se deshace al envejecer",
                    "SGS_RuidoFBM x forma da un valor por píxel; Smoothstep entre la Edad Normalizada y Edad + 0,2 lo corta: al crecer la edad la partícula se come desde los huecos del ruido.");
                var noise = g.SubGraph(Sub(SharedSubGraphs.RuidoFBM), ("Coordenadas UV", uv), ("Escala", g.Constant(noiseScale)));
                var v = g.Node("MultiplyNode").In("A", noise).In("B", shape);
                var e2 = g.Node("AddNode").In("A", age.Port).In("B", 0.2f);
                return g.Node("SmoothstepNode").In("Edge1", age.Port).In("Edge2", e2.Out()).In("In", v.Out()).Out();
            }
        }

        static SgReport BuildFuego()
        {
            var g = Sg.NewGraph(Fuego, SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).SupportVfxGraph(true).CastShadows(false)));
            Properties(g, new Color(1f, 1f, 1f, 1f), out var age, out var tint);
            var shape = Shape(g, 0.75f, 0.35f, 0.3f, out var uv);
            var erosion = Erosion(g, shape, uv, age, 5f);
            using (g.Group("3 · Color de fuego"))
            {
                g.Sticky("Rampa de calor",
                    "El calor es la forma por (1 - edad): el centro joven es blanco amarillento y se enfría a rojo; SGS_RampaCalor da el color HDR y el tinte de la partícula lo multiplica.");
                var oneMinus = g.Node("OneMinusNode").In("In", age.Port);
                var heat = g.Node("MultiplyNode").In("A", shape).In("B", oneMinus.Out());
                var color = g.SubGraph(Sub(SharedSubGraphs.RampaCalor), ("Calor", heat.Out()), ("Intensidad", g.Constant(5f)));
                var tinted = g.Node("MultiplyNode").In("A", color).In("B", tint.Port);
                var split = g.Node("SplitNode").In("In", tint.Port);
                var alpha = g.Node("MultiplyNode").In("A", erosion).In("B", split.Out("A"));
                g.Fragment.BaseColor(tinted.Out());
                g.Fragment.Alpha(alpha.Out());
            }
            return g.Save();
        }

        /// <summary>Fundido por cercanía del humo (m desde la cámara): un quad pegado a la lente no tapa la toma.</summary>
        public const float HumoCercaInicio = 1f;
        public const float HumoCercaFin = 4f;

        static SgReport BuildHumo()
        {
            var g = Sg.NewGraph(Humo, SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).SupportVfxGraph(true).CastShadows(false)));
            Properties(g, new Color(0.35f, 0.34f, 0.33f, 0.8f), out var age, out var tint);
            var shape = Shape(g, 0.8f, 0.5f, 0.35f, out var uv);
            var erosion = Erosion(g, shape, uv, age, 3f);
            using (g.Group("3 · Color de humo"))
            {
                g.Sticky("Humo que se aclara",
                    "El humo se aclara y se vuelve más transparente con la edad: Lerp del tinte hacia un gris claro según la edad, alfa = erosión x alfa del tinte x (1 - edad x 0,5).");
                var light = g.Node("LerpNode").In("A", tint.Port).In("B", new Vector4(0.7f, 0.7f, 0.7f, 1f)).In("T", age.Port);
                var fade = g.Node("MultiplyNode").In("A", age.Port).In("B", 0.5f);
                var keep = g.Node("OneMinusNode").In("In", fade.Out());
                var split = g.Node("SplitNode").In("In", tint.Port);
                var a1 = g.Node("MultiplyNode").In("A", erosion).In("B", split.Out("A"));
                var alpha = g.Node("MultiplyNode").In("A", a1.Out()).In("B", keep.Out());
                var view = g.Node("PositionNode").Set("Space", "View");
                var distance = g.Node("LengthNode").In("In", view.Out());
                var near = g.Node("SmoothstepNode").In("Edge1", HumoCercaInicio).In("Edge2", HumoCercaFin).In("In", distance.Out());
                var faded = g.Node("MultiplyNode").In("A", alpha.Out()).In("B", near.Out());
                g.Fragment.BaseColor(light.Out());
                g.Fragment.Alpha(faded.Out());
            }
            return g.Save();
        }

        static SgReport BuildChispa()
        {
            var g = Sg.NewGraph(Chispa, SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).SupportVfxGraph(true).CastShadows(false)));
            Properties(g, new Color(4f, 2.2f, 0.8f, 1f), out var age, out var tint);
            SgPort core;
            using (g.Group("1 · Punto caliente"))
            {
                g.Sticky("Chispa",
                    "Un disco chico y duro (SGS_MascaraRadial con poca irregularidad) elevado al cuadrado para concentrar el brillo en el centro; sin ruido, la chispa es un punto nítido.");
                var mask = g.SubGraph(Sub(SharedSubGraphs.MascaraRadial),
                    ("Coordenadas UV", g.Node("UVNode").Out()), ("Radio", g.Constant(0.55f)), ("Suavidad", g.Constant(0.5f)), ("Irregularidad", g.Constant(0.05f)));
                core = g.Node("MultiplyNode").In("A", mask).In("B", mask).Out();
            }
            using (g.Group("2 · Enfriado"))
            {
                g.Sticky("Se apaga al final",
                    "La chispa conserva el brillo casi toda la vida y se apaga en el último tramo: (1 - edad) elevado a la 0,5 por el tinte HDR; el alfa usa la misma curva por el núcleo.");
                var life = g.Node("OneMinusNode").In("In", age.Port);
                var curve = g.Node("PowerNode").In("A", life.Out()).In("B", 0.5f);
                var k = g.Node("MultiplyNode").In("A", core).In("B", curve.Out());
                var col = g.Node("MultiplyNode").In("A", tint.Port).In("B", k.Out());
                var split = g.Node("SplitNode").In("In", tint.Port);
                var alpha = g.Node("MultiplyNode").In("A", k.Out()).In("B", split.Out("A"));
                g.Fragment.BaseColor(col.Out());
                g.Fragment.Alpha(alpha.Out());
            }
            return g.Save();
        }
    }
}
