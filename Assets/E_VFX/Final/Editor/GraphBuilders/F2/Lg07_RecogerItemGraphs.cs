// VFXFinal · WP-23 · contrato v2-SP
using System;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-07 (n° 36): <c>Shaders/LG-07_HologramaRecoger.shadergraph</c>. URP Unlit transparente aditivo, dos caras, sin
    /// escritura de profundidad, sobre una copia de la malla del ítem. Checks de la semilla: V sí (Vertex.Position con
    /// <c>SGS_AbsorberHaciaPunto</c> y el temblor), D sí (Destino, Absorcion, Opacidad, Radio Referencia por código),
    /// T sí (Sine del temblor), X sí (Transform, Distance y Lerp dentro del subgrafo, Dot Product del borde), subgrafos
    /// sí (<c>SGS_AbsorberHaciaPunto</c>, <c>SGS_LineasEscaneo</c> de WP-17).
    /// </summary>
    public sealed class Lg07_RecogerItemGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/LG-07_HologramaRecoger.shadergraph";

        /// <summary>Color por defecto del material (el arma); la vista lo cambia por tipo con <c>_ColorHolograma</c>.</summary>
        public static readonly Color DefaultColor = new Color(0.55f, 0.85f, 1f, 1f);

        public string EffectCode => "LG-07";

        public void Build(IGraphBuildContext context)
        {
            string absorber = F2Shared(context, F2SubGraphs.AbsorberHaciaPunto);
            string lineas = F2Shared(context, F2SubGraphs.LineasEscaneo);

            SgGraph g = context.ShaderGraph(GraphPath,
                SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).TwoSided(true).ZWrite(SgZWrite.Off).CastShadows(false)));
            var o = new F2GraphOps(g);

            SgProperty grosor, suavidad, brilloBorde, potenciaBorde, base0, frecuencia;
            using (g.Category("Holograma"))
            {
                grosor = g.Range("Grosor Lineas", "_GrosorLineas", 0.35f, 0f, 1f);
                suavidad = g.Float("Suavidad Lineas", "_SuavidadLineas", 0.12f);
                brilloBorde = g.Float("Brillo Borde", "_BrilloBorde", 1.2f);
                potenciaBorde = g.Range("Potencia Borde", "_PotenciaBorde", 2.5f, 0.5f, 8f);
                base0 = g.Range("Relleno Base", "_RellenoBase", 0.18f, 0f, 1f);
                frecuencia = g.Float("Frecuencia Temblor", "_FrecuenciaTemblor", 40f);
            }

            SgProperty destino, absorcion, color, opacidad, radio, retraso, densidad, velocidad, temblor;
            using (g.Category("Dinámico (código)"))
            {
                destino = g.Vector("Destino", "_Destino", new Vector4(0f, 1.5f, 0f, 1f));
                absorcion = g.Range("Absorcion", "_Absorcion", 0f, 0f, 1f);
                color = g.Color("Color Holograma", "_ColorHolograma", DefaultColor, true);
                opacidad = g.Range("Opacidad", "_Opacidad", 1f, 0f, 1f);
                radio = g.Float("Radio Referencia", "_RadioReferencia", 2f);
                retraso = g.Range("Retraso", "_Retraso", 0.6f, 0f, 0.9f);
                densidad = g.Float("Densidad Lineas", "_DensidadLineas", 14f);
                velocidad = g.Float("Velocidad Lineas", "_VelocidadLineas", 1.5f);
                temblor = g.Float("Temblor", "_Temblor", 0.012f);
            }

            SgPort destinoObjeto;
            using (g.Group("1 · Destino en espacio objeto"))
            {
                g.Sticky("La mano llega en el mundo",
                    "La vista escribe _Destino en coordenadas de mundo (la mano, un punto fijo delante de la cámara). Transform "
                    + "(mundo a objeto, posición) lo pasa al espacio de la malla: así la absorción se calcula con la posición de "
                    + "cada vértice tal como la recibe Vertex.Position, aunque la copia esté girada o escalada.");
                SgNode d = o.Split(destino.Port);
                SgPort d3 = o.Combine3(d.Out("R"), d.Out("G"), d.Out("B"));
                destinoObjeto = g.Node("TransformNode")
                    .Set("conversion.from", "World")
                    .Set("conversion.to", "Object")
                    .Set("conversionType", "Position")
                    .In("In", d3).Out();
            }

            SgNode absorbida;
            using (g.Group("2 · Absorción hacia la mano"))
            {
                g.Sticky("SGS_AbsorberHaciaPunto (vértices)",
                    "Desplazamiento de vértices: el subgrafo de WP-17 mezcla cada vértice con el Destino (Distance, resta y Lerp: "
                    + "operaciones con vectores). Cada uno espera Retraso x lejanía, así los más cercanos a la mano salen antes y "
                    + "la copia se estira; con Absorcion = 1 todos llegaron (la prueba EditMode lo mide con la misma cuenta en C#).");
                SgNode pos = g.Node("PositionNode").Set("Space", "Object");
                absorbida = g.SubGraphNode(absorber,
                    ("Posicion", pos.Out()),
                    ("Destino", destinoObjeto),
                    ("Absorcion", absorcion.Port),
                    ("Retraso", retraso.Port),
                    ("Radio Referencia", radio.Port));
            }

            SgPort desplazada;
            using (g.Group("3 · Temblor por franjas"))
            {
                g.Sticky("Ruido por franjas por un seno",
                    "Floor de la altura de mundo x Densidad Lineas numera franjas horizontales; Fraction(Sine(n x 12,99) x 43758) "
                    + "da un azar fijo por franja (hash, no visto en cursada). Ese azar por un Sine del tiempo corre cada franja "
                    + "unos milímetros en X: el holograma tiembla como una imagen mal sintonizada. Se apaga a medida que se absorbe.");
                SgNode pw = g.Node("PositionNode").Set("Space", "World");
                SgNode pws = o.Split(pw.Out());
                SgPort franja = o.Floor(o.Mul(pws.Out("G"), densidad.Port));
                SgPort hash = o.Fraction(o.Mul(o.Sin(o.Mul(franja, 12.9898f)), 43758.547f));
                SgPort onda = o.Sin(o.Add(o.Mul(o.Time(), frecuencia.Port), o.Mul(hash, 6.2831853f)));
                SgPort signo = o.Sub(o.Mul(hash, 2f), 1f);
                SgPort apagado = o.OneMinus(absorcion.Port);
                SgPort dx = o.Mul(o.Mul(o.Mul(signo, onda), temblor.Port), apagado);
                SgNode a = o.Split(absorbida.Out("PosicionAbsorbida"));
                desplazada = o.Combine3(o.Add(a.Out("R"), dx), a.Out("G"), a.Out("B"));
            }

            SgPort lineasPort;
            using (g.Group("4 · Líneas de escaneo"))
            {
                g.Sticky("SGS_LineasEscaneo de WP-17",
                    "Líneas horizontales que suben por la posición de mundo (Fraction de y x Densidad menos tiempo x Velocidad). "
                    + "Sobre un relleno base tenue dan el aspecto de holograma; la densidad y la velocidad las escribe la vista "
                    + "desde Lg07_RecogerItemViewConfig.");
                SgNode pw = g.Node("PositionNode").Set("Space", "World");
                lineasPort = g.SubGraph(lineas,
                    ("Posicion Mundo", pw.Out()),
                    ("Densidad", densidad.Port),
                    ("Velocidad", velocidad.Port),
                    ("Grosor", grosor.Port),
                    ("Suavidad", suavidad.Port));
            }

            SgPort borde;
            using (g.Group("5 · Borde por ángulo de vista"))
            {
                g.Sticky("Fresnel calculado a mano",
                    "1 - |Dot(normal, dirección de vista)| vale 0 de frente y 1 en el contorno (Dot Product y Absolute, operaciones "
                    + "con vectores). Elevado a Potencia Borde y por Brillo Borde marca la silueta del objeto: así la copia se lee "
                    + "como un volumen aunque sea aditiva y casi transparente.");
                SgNode n = g.Node("NormalVectorNode").Set("Space", "World");
                SgNode v = g.Node("ViewDirectionNode").Set("Space", "World");
                SgPort nd = o.Dot(o.Normalize(n.Out()), o.Normalize(v.Out()));
                borde = o.Mul(o.Pow(o.OneMinus(o.Abs(nd)), potenciaBorde.Port), brilloBorde.Port);
            }

            SgPort alfa, colorFinal;
            using (g.Group("6 · Opacidad final"))
            {
                g.Sticky("Relleno, líneas y borde",
                    "alfa = (Relleno Base + líneas x (1 - Relleno Base) + borde) x Opacidad, saturado. La Opacidad la escribe la "
                    + "vista: sube al aparecer y baja a 0 al final de la absorción (la copia se deshace al llegar a la mano). Mezcla "
                    + "aditiva: el color se suma a la escena, nunca la oscurece.");
                SgPort relleno = o.Add(base0.Port, o.Mul(lineasPort, o.OneMinus(base0.Port)));
                alfa = o.Saturate(o.Mul(o.Add(relleno, borde), opacidad.Port));
                // G2b C-21: el nodo de la propiedad Color se crea al pedir .Port; afuera de un grupo SgGraph.Save lo rechaza.
                colorFinal = color.Port;
            }

            g.Vertex.Position(desplazada);
            g.Fragment.BaseColor(colorFinal).Alpha(alfa);

            SgReport report = g.Save();
            context.Log.Info("LG-07: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }

        /// <summary>
        /// Ruta de un subgrafo F2 (WP-17). Si todavía no existe (la forja F2 no corrió), lo genera con
        /// <see cref="F2SubGraphs.BuildAll"/> y vuelve a buscar.
        /// </summary>
        private static string F2Shared(IGraphBuildContext context, string name)
        {
            try
            {
                return context.SharedSubGraph(name);
            }
            catch (InvalidOperationException)
            {
                context.Log.Warn("LG-07: falta " + name + "; se generan los subgrafos F2 (F2SubGraphs.BuildAll).");
                F2SubGraphs.BuildAll(context.Log);
                AssetDatabase.Refresh();
                return context.SharedSubGraph(name);
            }
        }
    }
}
