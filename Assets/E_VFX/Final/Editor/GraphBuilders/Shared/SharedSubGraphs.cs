// VFXFinal · WP-16 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>
    /// Los 13 subgraphs compartidos SGS_* del plan (sección 11.5), en Shaders/SubGraphs/. Sólo usa la superficie pública del DSL.
    /// La interfaz exacta de cada uno (entradas con tipo y valor por defecto, salidas) está en Docs/DSL_GRAFOS.md y es contrato
    /// para las rebanadas: no renombrar entradas ni salidas.
    /// </summary>
    public static class SharedSubGraphs
    {
        public const string Folder = "Assets/E_VFX/Final/Shaders/SubGraphs/";

        public const string Panner = "SGS_Panner";
        public const string RuidoFBM = "SGS_RuidoFBM";
        public const string UVMundoXZ = "SGS_UVMundoXZ";
        public const string GrietasVoronoi = "SGS_GrietasVoronoi";
        public const string RampaCalor = "SGS_RampaCalor";
        public const string BordeIncandescente = "SGS_BordeIncandescente";
        public const string Parpadeo = "SGS_Parpadeo";
        public const string VientoDesplazamiento = "SGS_VientoDesplazamiento";
        public const string ProfundidadSuave = "SGS_ProfundidadSuave";
        public const string MascaraRadial = "SGS_MascaraRadial";
        public const string Dilatar8 = "SGS_Dilatar8";
        public const string PosicionMundoDesdeProfundidad = "SGS_PosicionMundoDesdeProfundidad";
        public const string Vineta = "SGS_Vineta";

        /// <summary>Ruta del asset de un SGS_* por nombre ("SGS_RampaCalor" -> "Assets/E_VFX/Final/Shaders/SubGraphs/SGS_RampaCalor.shadersubgraph").</summary>
        public static string PathOf(string name) { return Folder + name + ".shadersubgraph"; }

        /// <summary>Los 13 nombres, en el orden en que se generan.</summary>
        public static readonly string[] All =
        {
            Panner, RuidoFBM, UVMundoXZ, GrietasVoronoi, RampaCalor, BordeIncandescente, Parpadeo,
            VientoDesplazamiento, ProfundidadSuave, MascaraRadial, Dilatar8, PosicionMundoDesdeProfundidad, Vineta,
        };

        /// <summary>Genera (o sobrescribe conservando el GUID) los 13 SGS_*. Lanza si alguno falla o importa con errores.</summary>
        public static void BuildAll(ILog log)
        {
            if (log == null) throw new ArgumentNullException(nameof(log));
            var builders = new List<(string name, Func<SgGraph, SgReport> build)>
            {
                (Panner, BuildPanner),
                (RuidoFBM, BuildRuidoFbm),
                (UVMundoXZ, BuildUvMundoXz),
                (GrietasVoronoi, BuildGrietasVoronoi),
                (RampaCalor, BuildRampaCalor),
                (BordeIncandescente, BuildBordeIncandescente),
                (Parpadeo, BuildParpadeo),
                (VientoDesplazamiento, BuildViento),
                (ProfundidadSuave, BuildProfundidadSuave),
                (MascaraRadial, BuildMascaraRadial),
                (Dilatar8, BuildDilatar8),
                (PosicionMundoDesdeProfundidad, BuildPosicionMundo),
                (Vineta, BuildVineta),
            };
            var failures = new List<string>();
            foreach (var (name, build) in builders)
            {
                try
                {
                    var report = build(Sg.NewSubGraph(PathOf(name)));
                    if (report.Errors > 0)
                    {
                        failures.Add(name + ": " + string.Join(" | ", report.ErrorMessages));
                        log.Error("[SharedSubGraphs] " + name + " importó con errores: " + string.Join(" | ", report.ErrorMessages));
                    }
                    else
                    {
                        log.Info("[SharedSubGraphs] " + report);
                    }
                }
                catch (Exception e)
                {
                    failures.Add(name + ": " + e.Message);
                    log.Error("[SharedSubGraphs] " + name + ": " + e);
                }
            }
            if (failures.Count > 0)
                throw new InvalidOperationException("SharedSubGraphs.BuildAll: " + failures.Count + " subgraph(s) con fallas:\n" + string.Join("\n", failures));
        }

        // ================================================================== SGS_Panner
        static SgReport BuildPanner(SgGraph g)
        {
            SgProperty uv, speed, scale;
            using (g.Category("Entradas"))
            {
                uv = g.Vector("Coordenadas UV", "_CoordenadasUV", Vector4.zero);
                speed = g.Vector("Velocidad", "_Velocidad", new Vector4(0.1f, 0f, 0f, 0f));
                scale = g.Vector("Escala", "_Escala", new Vector4(1f, 1f, 0f, 0f));
            }
            using (g.Group("1 · Desplazamiento en el tiempo"))
            {
                g.Sticky("Panner",
                    "Versión prolija del panner de cursada: desplaza las UV con Tiempo x Velocidad (unidades UV por segundo) y las escala con Tiling And Offset. Conectá un nodo UV a la entrada Coordenadas UV.");
                var time = g.Node("TimeNode");
                var offset = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", speed.Port);
                var to = g.Node("TilingAndOffsetNode").In("UV", uv.Port).In("Tiling", scale.Port).In("Offset", offset.Out());
                g.Output("UvDesplazado", to.Out(), SgType.Vector2);
            }
            return g.Save();
        }

        // ================================================================== SGS_RuidoFBM
        static SgReport BuildRuidoFbm(SgGraph g)
        {
            SgProperty uv, scale, persist;
            using (g.Category("Entradas"))
            {
                uv = g.Vector("Coordenadas UV", "_CoordenadasUV", Vector4.zero);
                scale = g.Float("Escala", "_Escala", 8f);
                persist = g.Range("Persistencia", "_Persistencia", 0.5f, 0f, 1f);
            }
            SgNode o1, o2, o3, p2;
            using (g.Group("1 · Tres octavas"))
            {
                g.Sticky("Octavas de Gradient Noise",
                    "Tres Gradient Noise sobre las mismas UV con escala x1, x2 y x4 (lacunaridad 2). Cada octava aporta detalle más fino; la persistencia decide cuánto pesa cada una.");
                o1 = g.Node("GradientNoiseNode").In("UV", uv.Port).In("Scale", scale.Port);
                var s2 = g.Node("MultiplyNode").In("A", scale.Port).In("B", 2f);
                o2 = g.Node("GradientNoiseNode").In("UV", uv.Port).In("Scale", s2.Out());
                var s3 = g.Node("MultiplyNode").In("A", scale.Port).In("B", 4f);
                o3 = g.Node("GradientNoiseNode").In("UV", uv.Port).In("Scale", s3.Out());
                p2 = g.Node("MultiplyNode").In("A", persist.Port).In("B", persist.Port);
            }
            using (g.Group("2 · Suma normalizada"))
            {
                g.Sticky("Normalización",
                    "Suma ponderada (o1 + o2 x P + o3 x P²) dividida por (1 + P + P²): el resultado queda en 0..1 sin importar la persistencia elegida.");
                var w2 = g.Node("MultiplyNode").In("A", o2.Out()).In("B", persist.Port);
                var w3 = g.Node("MultiplyNode").In("A", o3.Out()).In("B", p2.Out());
                var sumA = g.Node("AddNode").In("A", o1.Out()).In("B", w2.Out());
                var sum = g.Node("AddNode").In("A", sumA.Out()).In("B", w3.Out());
                var d1 = g.Node("AddNode").In("A", persist.Port).In("B", 1f);
                var den = g.Node("AddNode").In("A", d1.Out()).In("B", p2.Out());
                var res = g.Node("DivideNode").In("A", sum.Out()).In("B", den.Out());
                g.Output("Ruido", res.Out(), SgType.Float);
            }
            return g.Save();
        }

        // ================================================================== SGS_UVMundoXZ
        static SgReport BuildUvMundoXz(SgGraph g)
        {
            SgProperty scale, offset;
            using (g.Category("Entradas"))
            {
                scale = g.Float("Escala", "_Escala", 1f);
                offset = g.Vector("Desplazamiento", "_Desplazamiento", Vector4.zero);
            }
            using (g.Group("1 · Proyección desde arriba"))
            {
                g.Sticky("UV de mundo",
                    "Toma la posición de mundo y usa X y Z como UV (proyección planar desde arriba): la textura procedural no se estira ni se repite igual entre objetos distintos.");
                var pos = g.Node("PositionNode").Set("space", "World");
                var split = g.Node("SplitNode").In("In", pos.Out());
                var xz = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("B"));
                var scaled = g.Node("MultiplyNode").In("A", xz.Out("RG")).In("B", scale.Port);
                var res = g.Node("AddNode").In("A", scaled.Out()).In("B", offset.Port);
                g.Output("UvMundo", res.Out(), SgType.Vector2);
            }
            return g.Save();
        }

        // ================================================================== SGS_GrietasVoronoi
        static SgReport BuildGrietasVoronoi(SgGraph g)
        {
            SgProperty uv, density, width, angle;
            using (g.Category("Entradas"))
            {
                uv = g.Vector("Coordenadas UV", "_CoordenadasUV", Vector4.zero);
                density = g.Float("Densidad", "_Densidad", 6f);
                width = g.Float("Ancho", "_Ancho", 0.02f);
                angle = g.Float("Desorden", "_Desorden", 2f);
            }
            SgNode v0, v1, v2;
            using (g.Group("1 · Tres lecturas de Voronoi"))
            {
                g.Sticky("Voronoi desplazado",
                    "Voronoi no se vio en cursada: divide el plano en celdas. Se evalúa en la UV y corrida un Ancho en X y en Y; si la celda cambia entre lecturas, estamos sobre una grieta.");
                v0 = g.Node("VoronoiNode").In("UV", uv.Port).In("AngleOffset", angle.Port).In("CellDensity", density.Port);
                var dx = g.Node("MultiplyNode").In("A", width.Port).In("B", new Vector4(1f, 0f, 0f, 0f));
                var uvx = g.Node("AddNode").In("A", uv.Port).In("B", dx.Out());
                v1 = g.Node("VoronoiNode").In("UV", uvx.Out()).In("AngleOffset", angle.Port).In("CellDensity", density.Port);
                var dy = g.Node("MultiplyNode").In("A", width.Port).In("B", new Vector4(0f, 1f, 0f, 0f));
                var uvy = g.Node("AddNode").In("A", uv.Port).In("B", dy.Out());
                v2 = g.Node("VoronoiNode").In("UV", uvy.Out()).In("AngleOffset", angle.Port).In("CellDensity", density.Port);
            }
            using (g.Group("2 · Líneas de grieta"))
            {
                g.Sticky("Bordes de celda",
                    "Absolute no se vio en cursada: |celda - vecina| es 0 dentro de una celda y salta en el borde. Se suman las dos diferencias, se amplifican y se saturan: 1 en la grieta, 0 fuera.");
                var a = g.Node("SubtractNode").In("A", v0.Out("Cells")).In("B", v1.Out("Cells"));
                var b = g.Node("SubtractNode").In("A", v0.Out("Cells")).In("B", v2.Out("Cells"));
                var aa = g.Node("AbsoluteNode").In("In", a.Out());
                var bb = g.Node("AbsoluteNode").In("In", b.Out());
                var sum = g.Node("AddNode").In("A", aa.Out()).In("B", bb.Out());
                var amp = g.Node("MultiplyNode").In("A", sum.Out()).In("B", 1000f);
                var lines = g.Node("SaturateNode").In("In", amp.Out());
                g.Output("Grietas", lines.Out(), SgType.Float);
                g.Output("Celdas", v0.Out("Cells"), SgType.Float);
                g.Output("Distancia", v0.Out("Out"), SgType.Float);
            }
            return g.Save();
        }

        // ================================================================== SGS_RampaCalor
        static SgReport BuildRampaCalor(SgGraph g)
        {
            SgProperty heat, intensity;
            using (g.Category("Entradas"))
            {
                heat = g.Range("Calor", "_Calor", 0.5f, 0f, 1f);
                intensity = g.Float("Intensidad", "_Intensidad", 4f);
            }
            SgNode h3;
            using (g.Group("1 · Tramos de la rampa"))
            {
                g.Sticky("Calor en tres tramos",
                    "El calor 0..1 se multiplica por 3 y se parte en tres tramos saturados: negro a rojo oscuro, rojo a naranja y naranja a blanco amarillento (cuerpo negro aproximado).");
                h3 = g.Node("MultiplyNode").In("A", heat.Port).In("B", 3f);
            }
            using (g.Group("2 · Mezcla de colores"))
            {
                g.Sticky("Lerp encadenados",
                    "Tres Lerp encadenados, cada uno con su tramo saturado como T. El último color se multiplica por Calor x Intensidad para que salga HDR y el Bloom lo haga brillar.");
                var t1 = g.Node("SaturateNode").In("In", h3.Out());
                var m1 = g.Node("SubtractNode").In("A", h3.Out()).In("B", 1f);
                var t2 = g.Node("SaturateNode").In("In", m1.Out());
                var m2 = g.Node("SubtractNode").In("A", h3.Out()).In("B", 2f);
                var t3 = g.Node("SaturateNode").In("In", m2.Out());
                var c1 = g.Node("LerpNode").In("A", new Vector4(0f, 0f, 0f, 0f)).In("B", new Vector4(0.55f, 0.03f, 0.01f, 0f)).In("T", t1.Out());
                var c2 = g.Node("LerpNode").In("A", c1.Out()).In("B", new Vector4(1f, 0.38f, 0.04f, 0f)).In("T", t2.Out());
                var c3 = g.Node("LerpNode").In("A", c2.Out()).In("B", new Vector4(1f, 0.9f, 0.62f, 0f)).In("T", t3.Out());
                var k = g.Node("MultiplyNode").In("A", heat.Port).In("B", intensity.Port);
                var col = g.Node("MultiplyNode").In("A", c3.Out()).In("B", k.Out());
                g.Output("ColorCalor", col.Out(), SgType.Vector3);
            }
            return g.Save();
        }

        // ================================================================== SGS_BordeIncandescente
        static SgReport BuildBordeIncandescente(SgGraph g)
        {
            SgProperty mask, width;
            using (g.Category("Entradas"))
            {
                mask = g.Float("Mascara", "_Mascara", 0f);
                width = g.Float("Ancho", "_Ancho", 0.08f);
            }
            using (g.Group("1 · Banda sobre el corte"))
            {
                g.Sticky("Borde incandescente",
                    "Mascara es un valor con signo (ej. ruido - umbral): positivo sobrevive, negativo se corta. Step da el recorte y Smoothstep invertido una banda de Ancho justo del lado que sobrevive.");
                var keep = g.Node("StepNode").In("Edge", 0f).In("In", mask.Port);
                var ss = g.Node("SmoothstepNode").In("Edge1", 0f).In("Edge2", width.Port).In("In", mask.Port);
                var inv = g.Node("OneMinusNode").In("In", ss.Out());
                var band = g.Node("MultiplyNode").In("A", inv.Out()).In("B", keep.Out());
                g.Output("Borde", band.Out(), SgType.Float);
                g.Output("Recorte", keep.Out(), SgType.Float);
            }
            return g.Save();
        }

        // ================================================================== SGS_Parpadeo
        static SgReport BuildParpadeo(SgGraph g)
        {
            SgProperty speed, seed, amount;
            using (g.Category("Entradas"))
            {
                speed = g.Float("Velocidad", "_Velocidad", 6f);
                seed = g.Float("Semilla", "_Semilla", 0f);
                amount = g.Range("Intensidad", "_Intensidad", 0.5f, 0f, 1f);
            }
            SgNode wave, noise;
            using (g.Group("1 · Seno y ruido"))
            {
                g.Sticky("Dos fuentes de variación",
                    "Sine no se vio en cursada: da la oscilación regular. Simple Noise recorrido con el tiempo agrega la irregularidad; la Semilla desfasa objetos distintos para que no parpadeen juntos.");
                var time = g.Node("TimeNode");
                var t = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", speed.Port);
                var phase = g.Node("AddNode").In("A", t.Out()).In("B", seed.Port);
                var sin = g.Node("SineNode").In("In", phase.Out());
                var half = g.Node("MultiplyNode").In("A", sin.Out()).In("B", 0.5f);
                wave = g.Node("AddNode").In("A", half.Out()).In("B", 0.5f);
                var slow = g.Node("MultiplyNode").In("A", phase.Out()).In("B", 0.5f);
                var uv = g.Node("CombineNode").In("R", slow.Out()).In("G", seed.Port);
                noise = g.Node("NoiseNode").In("UV", uv.Out("RG")).In("Scale", 10f);
            }
            using (g.Group("2 · Mezcla"))
            {
                g.Sticky("Rango del parpadeo",
                    "Promedio de seno y ruido usado como T de un Lerp entre (1 - Intensidad) y 1: con Intensidad 0 no parpadea, con 1 llega a apagarse. Se multiplica por la emisión.");
                var avg = g.Node("AddNode").In("A", wave.Out()).In("B", noise.Out());
                var t = g.Node("MultiplyNode").In("A", avg.Out()).In("B", 0.5f);
                var low = g.Node("OneMinusNode").In("In", amount.Port);
                var res = g.Node("LerpNode").In("A", low.Out()).In("B", 1f).In("T", t.Out());
                g.Output("Parpadeo", res.Out(), SgType.Float);
            }
            return g.Save();
        }

        // ================================================================== SGS_VientoDesplazamiento
        static SgReport BuildViento(SgGraph g)
        {
            SgProperty pos, dir, freq, speed, force, gust, flex;
            using (g.Category("Entradas"))
            {
                pos = g.Vector("Posicion", "_Posicion", Vector4.zero);
                dir = g.Vector("Direccion", "_Direccion", new Vector4(1f, 0f, 0f, 0f));
                freq = g.Float("Frecuencia", "_Frecuencia", 0.6f);
                speed = g.Float("Velocidad", "_Velocidad", 1.5f);
                force = g.Float("Fuerza", "_Fuerza", 0.2f);
                gust = g.Float("Rafaga", "_Rafaga", 0f);
                flex = g.Float("Flexibilidad", "_Flexibilidad", 1f);
            }
            SgNode phase;
            using (g.Group("1 · Fase de la onda"))
            {
                g.Sticky("Fase que viaja con el viento",
                    "fase = Dot(Posicion.xz, Direccion.xz) x Frecuencia + Tiempo x Velocidad: los puntos alineados con la dirección del viento se mueven en secuencia, como una ola en el pasto.");
                var sp = g.Node("SplitNode").In("In", pos.Port);
                var pxz = g.Node("CombineNode").In("R", sp.Out("R")).In("G", sp.Out("B"));
                var sd = g.Node("SplitNode").In("In", dir.Port);
                var dxz = g.Node("CombineNode").In("R", sd.Out("R")).In("G", sd.Out("B"));
                var dot = g.Node("DotProductNode").In("A", pxz.Out("RG")).In("B", dxz.Out("RG"));
                var a = g.Node("MultiplyNode").In("A", dot.Out()).In("B", freq.Port);
                var time = g.Node("TimeNode");
                var b = g.Node("MultiplyNode").In("A", time.Out("Time")).In("B", speed.Port);
                phase = g.Node("AddNode").In("A", a.Out()).In("B", b.Out());
            }
            using (g.Group("2 · Desplazamiento"))
            {
                g.Sticky("Dos senos más ráfaga",
                    "Sine no se vio en cursada. Sine(fase) x 0,5 + Sine(fase x 2,3 + 1,7) x 0,25 + Rafaga, por Direccion x Fuerza x Flexibilidad²: la base del objeto (flexibilidad 0) no se mueve.");
                var s1 = g.Node("SineNode").In("In", phase.Out());
                var w1 = g.Node("MultiplyNode").In("A", s1.Out()).In("B", 0.5f);
                var p2a = g.Node("MultiplyNode").In("A", phase.Out()).In("B", 2.3f);
                var p2 = g.Node("AddNode").In("A", p2a.Out()).In("B", 1.7f);
                var s2 = g.Node("SineNode").In("In", p2.Out());
                var w2 = g.Node("MultiplyNode").In("A", s2.Out()).In("B", 0.25f);
                var waves = g.Node("AddNode").In("A", w1.Out()).In("B", w2.Out());
                var total = g.Node("AddNode").In("A", waves.Out()).In("B", gust.Port);
                var flex2 = g.Node("MultiplyNode").In("A", flex.Port).In("B", flex.Port);
                var k1 = g.Node("MultiplyNode").In("A", total.Out()).In("B", force.Port);
                var k = g.Node("MultiplyNode").In("A", k1.Out()).In("B", flex2.Out());
                var dir3 = g.Node("SplitNode").In("In", dir.Port);
                var d3 = g.Node("CombineNode").In("R", dir3.Out("R")).In("G", dir3.Out("G")).In("B", dir3.Out("B"));
                var res = g.Node("MultiplyNode").In("A", d3.Out("RGB")).In("B", k.Out());
                g.Output("Desplazamiento", res.Out(), SgType.Vector3);
            }
            return g.Save();
        }

        // ================================================================== SGS_ProfundidadSuave
        static SgReport BuildProfundidadSuave(SgGraph g)
        {
            SgProperty dist;
            using (g.Category("Entradas")) dist = g.Float("Distancia", "_Distancia", 0.5f);
            using (g.Group("1 · Fundido contra la escena"))
            {
                g.Sticky("Depth fade prolijo",
                    "Versión prolija del DepthFade de cursada: (profundidad de la escena - profundidad del fragmento) / Distancia, saturado. 0 donde toca la geometría, 1 lejos. Requiere Depth Texture.");
                var scene = g.Node("SceneDepthNode").Set("depthSamplingMode", "Eye");
                var raw = g.Node("ScreenPositionNode").Set("screenSpaceType", "Raw");
                var split = g.Node("SplitNode").In("In", raw.Out());
                var diff = g.Node("SubtractNode").In("A", scene.Out()).In("B", split.Out("A"));
                var div = g.Node("DivideNode").In("A", diff.Out()).In("B", dist.Port);
                var sat = g.Node("SaturateNode").In("In", div.Out());
                g.Output("Fundido", sat.Out(), SgType.Float);
            }
            return g.Save();
        }

        // ================================================================== SGS_MascaraRadial
        static SgReport BuildMascaraRadial(SgGraph g)
        {
            SgProperty uv, radius, soft, irregular, freq, offset;
            using (g.Category("Entradas"))
            {
                uv = g.Vector("Coordenadas UV", "_CoordenadasUV", Vector4.zero);
                radius = g.Float("Radio", "_Radio", 0.7f);
                soft = g.Float("Suavidad", "_Suavidad", 0.15f);
                irregular = g.Float("Irregularidad", "_Irregularidad", 0.15f);
                freq = g.Float("Frecuencia", "_Frecuencia", 8f);
                offset = g.Float("Desfase", "_Desfase", 0f);
            }
            SgNode polarSplit, noise;
            using (g.Group("1 · Coordenadas polares"))
            {
                g.Sticky("Radio y ángulo",
                    "Polar Coordinates centrado en (0,5; 0,5): X es el radio (0 en el centro, 1 en el borde del cuadrado) e Y el ángulo normalizado. El ángulo alimenta un ruido para el borde irregular.");
                var polar = g.Node("PolarCoordinatesNode").In("UV", uv.Port);
                polarSplit = g.Node("SplitNode").In("In", polar.Out());
                var nuv = g.Node("CombineNode").In("R", polarSplit.Out("G")).In("G", offset.Port);
                noise = g.Node("GradientNoiseNode").In("UV", nuv.Out("RG")).In("Scale", freq.Port);
            }
            using (g.Group("2 · Borde irregular"))
            {
                g.Sticky("Máscara",
                    "El ruido centrado en cero corre el radio un poco hacia adentro o afuera según el ángulo (Irregularidad). Smoothstep invertido entre Radio - Suavidad y Radio da 1 adentro y 0 afuera.");
                var centered = g.Node("SubtractNode").In("A", noise.Out()).In("B", 0.5f);
                var push = g.Node("MultiplyNode").In("A", centered.Out()).In("B", irregular.Port);
                var r = g.Node("AddNode").In("A", polarSplit.Out("R")).In("B", push.Out());
                var e1 = g.Node("SubtractNode").In("A", radius.Port).In("B", soft.Port);
                var ss = g.Node("SmoothstepNode").In("Edge1", e1.Out()).In("Edge2", radius.Port).In("In", r.Out());
                var mask = g.Node("OneMinusNode").In("In", ss.Out());
                g.Output("Mascara", mask.Out(), SgType.Float);
                g.Output("Radial", polarSplit.Out("R"), SgType.Float);
                g.Output("Angulo", polarSplit.Out("G"), SgType.Float);
            }
            return g.Save();
        }

        // ================================================================== SGS_Dilatar8
        static SgReport BuildDilatar8(SgGraph g)
        {
            SgProperty tex, uv, radius;
            using (g.Category("Entradas"))
            {
                tex = g.Texture("Textura", "_Textura", null);
                uv = g.Vector("Coordenadas UV", "_CoordenadasUV", Vector4.zero);
                radius = g.Float("Radio", "_Radio", 1f);
            }
            SgNode step;
            using (g.Group("1 · Tamaño del paso"))
            {
                g.Sticky("Paso en píxeles",
                    "Texture Size da el tamaño de un texel de la textura (1 / ancho, 1 / alto). Multiplicado por Radio da el paso de las lecturas en UV: Radio 1 lee los píxeles vecinos inmediatos.");
                var size = g.Node("Texture2DPropertiesNode").In("Texture", tex.Port);
                var texel = g.Node("CombineNode").In("R", size.Out("Texel Width")).In("G", size.Out("Texel Height"));
                step = g.Node("MultiplyNode").In("A", texel.Out("RG")).In("B", radius.Port);
            }
            var samples = new List<SgNode>();
            using (g.Group("2 · Ocho lecturas alrededor"))
            {
                g.Sticky("Lecturas",
                    "Ocho Sample Texture 2D alrededor del píxel: cuatro en cruz a distancia 1 y cuatro en diagonal a 0,707 (todas sobre un círculo de radio Radio). Además se lee el centro.");
                var dirs = new[]
                {
                    new Vector4(1f, 0f, 0f, 0f), new Vector4(-1f, 0f, 0f, 0f), new Vector4(0f, 1f, 0f, 0f), new Vector4(0f, -1f, 0f, 0f),
                    new Vector4(0.7071f, 0.7071f, 0f, 0f), new Vector4(-0.7071f, 0.7071f, 0f, 0f),
                    new Vector4(0.7071f, -0.7071f, 0f, 0f), new Vector4(-0.7071f, -0.7071f, 0f, 0f),
                };
                foreach (var d in dirs)
                {
                    var off = g.Node("MultiplyNode").In("A", step.Out()).In("B", d);
                    var p = g.Node("AddNode").In("A", uv.Port).In("B", off.Out());
                    samples.Add(g.Node("SampleTexture2DNode").In("Texture", tex.Port).In("UV", p.Out()));
                }
                var center = g.Node("SampleTexture2DNode").In("Texture", tex.Port).In("UV", uv.Port);
                g.Output("Centro", center.Out("RGBA"), SgType.Vector4);
            }
            using (g.Group("3 · Máximo"))
            {
                g.Sticky("Dilatación",
                    "Maximum no se vio en cursada: el máximo canal a canal de las ocho lecturas agranda la máscara un Radio en todas direcciones. Dilatado - Centro da el anillo del contorno.");
                var acc = samples[0].Out("RGBA");
                for (int i = 1; i < samples.Count; i++)
                    acc = g.Node("MaximumNode").In("A", acc).In("B", samples[i].Out("RGBA")).Out();
                g.Output("Dilatado", acc, SgType.Vector4);
            }
            return g.Save();
        }

        // ================================================================== SGS_PosicionMundoDesdeProfundidad
        static SgReport BuildPosicionMundo(SgGraph g)
        {
            SgProperty eye;
            using (g.Category("Entradas")) eye = g.Float("Profundidad Ojo", "_ProfundidadOjo", 1f);
            SgNode dir, cam;
            using (g.Group("1 · Dirección de vista"))
            {
                g.Sticky("Rayo desde la cámara",
                    "Camera no se vio en cursada: da la posición y el frente de la cámara. Position (World) - posición de cámara, normalizado, es el rayo que pasa por este píxel (en Fullscreen, Position es el plano lejano).");
                cam = g.Node("CameraNode");
                var pos = g.Node("PositionNode").Set("space", "World");
                var ray = g.Node("SubtractNode").In("A", pos.Out()).In("B", cam.Out("Position"));
                dir = g.Node("NormalizeNode").In("In", ray.Out());
            }
            using (g.Group("2 · Reconstrucción"))
            {
                g.Sticky("Posición de mundo",
                    "La profundidad de ojo se mide sobre el frente de la cámara; se divide por Dot(rayo, frente) para pasarla a distancia sobre el rayo. Cámara + rayo x distancia = posición de la escena.");
                var cosA = g.Node("DotProductNode").In("A", dir.Out()).In("B", cam.Out("Direction"));
                var dist = g.Node("DivideNode").In("A", eye.Port).In("B", cosA.Out());
                var along = g.Node("MultiplyNode").In("A", dir.Out()).In("B", dist.Out());
                var world = g.Node("AddNode").In("A", cam.Out("Position")).In("B", along.Out());
                g.Output("PosicionMundo", world.Out(), SgType.Vector3);
                g.Output("DireccionVista", dir.Out(), SgType.Vector3);
            }
            return g.Save();
        }

        // ================================================================== SGS_Vineta
        static SgReport BuildVineta(SgGraph g)
        {
            SgProperty center, radius, soft, aspect, intensity;
            using (g.Category("Entradas"))
            {
                center = g.Vector("Centro", "_Centro", new Vector4(0.5f, 0.5f, 0f, 0f));
                radius = g.Float("Radio", "_Radio", 0.55f);
                soft = g.Float("Suavidad", "_Suavidad", 0.45f);
                aspect = g.Float("Aspecto", "_Aspecto", 1.7778f);
                intensity = g.Range("Intensidad", "_Intensidad", 1f, 0f, 1f);
            }
            SgNode dist;
            using (g.Group("1 · Distancia al centro"))
            {
                g.Sticky("Distancia corregida",
                    "Length no se vio en cursada. Screen Position (0..1) menos Centro, con X multiplicado por el Aspecto para que la viñeta sea redonda y no ovalada en pantallas anchas.");
                var sp = g.Node("ScreenPositionNode");
                var split = g.Node("SplitNode").In("In", sp.Out());
                var xy = g.Node("CombineNode").In("R", split.Out("R")).In("G", split.Out("G"));
                var d = g.Node("SubtractNode").In("A", xy.Out("RG")).In("B", center.Port);
                var ds = g.Node("SplitNode").In("In", d.Out());
                var ax = g.Node("MultiplyNode").In("A", ds.Out("R")).In("B", aspect.Port);
                var v = g.Node("CombineNode").In("R", ax.Out()).In("G", ds.Out("G"));
                dist = g.Node("LengthNode").In("In", v.Out("RG"));
            }
            using (g.Group("2 · Viñeta"))
            {
                g.Sticky("Borde suave",
                    "Smoothstep entre Radio y Radio + Suavidad: 0 en el centro, 1 en los bordes. Por Intensidad. Sirve como alfa o para oscurecer (color x (1 - viñeta)) en un Fullscreen.");
                var e2 = g.Node("AddNode").In("A", radius.Port).In("B", soft.Port);
                var ss = g.Node("SmoothstepNode").In("Edge1", radius.Port).In("Edge2", e2.Out()).In("In", dist.Out());
                var res = g.Node("MultiplyNode").In("A", ss.Out()).In("B", intensity.Port);
                g.Output("Vineta", res.Out(), SgType.Float);
            }
            return g.Save();
        }
    }
}
