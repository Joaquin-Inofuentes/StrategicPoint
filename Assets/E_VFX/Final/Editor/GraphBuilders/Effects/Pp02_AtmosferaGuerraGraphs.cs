// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// PP-02 · Humo, polvo y niebla de guerra: <c>Shaders/PP-02_AtmosferaGuerra.shadergraph</c>, Fullscreen con mezcla
    /// alfa. Lee la profundidad (la feature "PP-02 Atmosfera" pide Depth) y NO lee el color (no hay copia de color en esa
    /// feature): pinta niebla, polvo y viñeta encima con alfa. Con densidad y polvo en 0 el alfa es exactamente 0 (la
    /// viñeta también se apaga: la escala la actividad de la atmósfera), así que la imagen sale idéntica.
    /// Sin trigonometría (el seed declara trigonometry = No).
    /// <para>Ola 5 (W5_H1): el humo animado (grupo 4) se apaga con la distancia (<c>_AlcanceHumo</c>) y en el cielo (la
    /// profundidad del plano lejano): ahí el XZ reconstruido casi no cambia a lo largo de una columna y el FBM dibujaba
    /// rayas verticales. La viñeta (grupo 7) sigue la forma del cuadro (Aspecto 1) y es más fuerte, para que las esquinas
    /// queden con 70 % o menos de la luz del centro (ficha A2, criterio d); el tope de opacidad (grupo 8) ya no la recorta.</para>
    /// </summary>
    public sealed class Pp02_AtmosferaGuerraGraphs : IEffectGraphBuilder
    {
        public const string GraphPath = "Shaders/PP-02_AtmosferaGuerra.shadergraph";

        /// <summary>Metros hasta donde llega el humo animado: se desvanece entre un tercio de este valor y este valor.</summary>
        public const float DefaultSmokeReach = 36f;

        /// <summary>Intensidad de la viñeta con la atmósfera activa (antes 0,35: las esquinas quedaban en 89-97 % del centro).</summary>
        public const float DefaultVignetteIntensity = 0.75f;

        /// <summary>Radio de la viñeta en unidades de pantalla (con Aspecto 1, 0,5 toca el borde en el medio de cada lado).</summary>
        public const float DefaultVignetteRadius = 0.45f;

        /// <summary>Suavidad (ancho del degradé) de la viñeta.</summary>
        public const float VignetteSoftness = 0.2f;

        /// <summary>Aspecto que recibe SGS_Vineta: 1 = la viñeta sigue la forma del cuadro y carga las esquinas.</summary>
        public const float VignetteAspect = 1f;

        public string EffectCode => "PP-02";

        public void Build(IGraphBuildContext context)
        {
            string posicionMundo = context.SharedSubGraph("SGS_PosicionMundoDesdeProfundidad");
            string ruidoFbm = context.SharedSubGraph("SGS_RuidoFBM");
            string vineta = context.SharedSubGraph("SGS_Vineta");
            SgGraph g = context.ShaderGraph(GraphPath, SgTarget.UrpFullscreen(SgFullscreenBlend.Alpha));

            SgProperty colorBosque, colorCiudad, colorSol, colorPolvo, opacidadMaxima;
            using (g.Category("Superficie"))
            {
                colorBosque = g.Color("Color Bosque", "_ColorBosque", new Color(0.40f, 0.50f, 0.43f, 1f), false);
                colorCiudad = g.Color("Color Ciudad", "_ColorCiudad", new Color(0.52f, 0.46f, 0.38f, 1f), false);
                colorSol = g.Color("Color Sol", "_ColorSol", new Color(1f, 0.80f, 0.52f, 1f), false);
                colorPolvo = g.Color("Color Polvo", "_ColorPolvo", new Color(0.46f, 0.37f, 0.27f, 1f), false);
                opacidadMaxima = g.Range("Opacidad Maxima", "_OpacidadMaxima", 0.75f, 0f, 1f);
            }

            SgProperty inicioNiebla, escalaDensidad, alturaTope, caidaAltura;
            using (g.Category("Niebla"))
            {
                inicioNiebla = g.Float("Inicio Niebla", "_InicioNiebla", 3f);
                escalaDensidad = g.Range("Escala Densidad", "_EscalaDensidad", 0.25f, 0.01f, 1f);
                alturaTope = g.Float("Altura Tope", "_AlturaTope", 6f);
                caidaAltura = g.Float("Caida Altura", "_CaidaAltura", 5f);
            }

            SgProperty escalaHumo, alcanceHumo, intensidadVineta, radioVineta;
            using (g.Category("Animación"))
            {
                escalaHumo = g.Range("Escala Humo", "_EscalaHumo", 0.2f, 0.01f, 1f);
                alcanceHumo = g.Float("Alcance Humo", "_AlcanceHumo", DefaultSmokeReach);
            }

            using (g.Category("Viñeta"))
            {
                intensidadVineta = g.Range("Intensidad Vineta", "_IntensidadVineta", DefaultVignetteIntensity, 0f, 1f);
                radioVineta = g.Range("Radio Vineta", "_RadioVineta", DefaultVignetteRadius, 0f, 1f);
            }

            SgProperty tema, densidad, polvo, viento;
            using (g.Category("Dinámico (código)"))
            {
                tema = g.Global("Atmos Tema", "_VFX_AtmosTema", SgType.Float);
                densidad = g.Global("Atmos Densidad", "_VFX_AtmosDensidad", SgType.Float);
                polvo = g.Global("Atmos Polvo", "_VFX_AtmosPolvo", SgType.Float);
                viento = g.Global("Atmos Viento", "_VFX_AtmosViento", SgType.Vector4);
            }

            SgPort profundidad, posicion, direccionVista;
            using (g.Group("1 · Profundidad y posición"))
            {
                g.Sticky("Del píxel al mundo",
                    "Scene Depth en modo Eye da los metros desde la cámara (la feature pide Depth). SGS_PosicionMundoDesdeProfundidad "
                    + "(Camera no vista en cursada, adentro del subgraph) rearma la posición de mundo del píxel y la dirección de "
                    + "vista: la niebla por altura y el humo se anclan al mundo y no a la pantalla.");
                SgNode escena = g.Node("SceneDepthNode").Set("depthSamplingMode", "Eye");
                profundidad = escena.Out();
                SgNode mundo = g.SubGraphNode(posicionMundo, ("Profundidad Ojo", profundidad));
                posicion = mundo.Out("PosicionMundo");
                direccionVista = mundo.Out("DireccionVista");
            }

            SgPort nieblaDistancia;
            using (g.Group("2 · Niebla por distancia"))
            {
                g.Sticky("Niebla exponencial",
                    "Maximum y Exponential no se vieron en cursada. niebla = 1 - Exponential(-(Densidad x Escala Densidad) x "
                    + "max(0, profundidad - Inicio Niebla)): nada antes de Inicio Niebla y cada vez más espesa con la distancia. "
                    + "Con el global Densidad en 0 el exponente es 0 y la niebla vale exactamente 0.");
                SgNode distancia = g.Node("MaximumNode")
                    .In("A", g.Node("SubtractNode").In("A", profundidad).In("B", inicioNiebla.Port).Out())
                    .In("B", 0f);
                SgNode porMetro = g.Node("MultiplyNode").In("A", densidad.Port).In("B", escalaDensidad.Port);
                SgNode exponente = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", porMetro.Out()).In("B", distancia.Out()).Out())
                    .In("B", -1f);
                SgNode exponencial = g.Node("ExponentialNode").Set("exponentialBase", "BaseE").In("In", exponente.Out());
                nieblaDistancia = g.Node("OneMinusNode").In("In", exponencial.Out()).Out();
            }

            SgPort nieblaBase;
            using (g.Group("3 · Niebla por altura"))
            {
                g.Sticky("Más espesa abajo",
                    "saturate((Altura Tope - y) / Caida Altura) con la y de mundo del grupo 1: 1 a ras del piso y 0 por encima de "
                    + "Altura Tope. Lerp(0,45; 1; altura) multiplica la niebla por distancia: el humo se junta abajo. La caída se "
                    + "limita a 0,01 como mínimo para no dividir por cero.");
                SgNode y = g.Node("SplitNode").In("In", posicion);
                SgNode caida = g.Node("MaximumNode").In("A", caidaAltura.Port).In("B", 0.01f);
                SgNode altura = g.Node("SaturateNode").In("In", g.Node("DivideNode")
                    .In("A", g.Node("SubtractNode").In("A", alturaTope.Port).In("B", y.Out("G")).Out())
                    .In("B", caida.Out()).Out());
                SgNode factor = g.Node("LerpNode").In("A", 0.45f).In("B", 1f).In("T", altura.Out());
                nieblaBase = g.Node("MultiplyNode").In("A", nieblaDistancia).In("B", factor.Out()).Out();
            }

            SgPort niebla, bancos;
            using (g.Group("4 · Humo animado"))
            {
                g.Sticky("Humo que viaja con el viento, sólo cerca",
                    "SGS_RuidoFBM (3 octavas de Gradient Noise) sobre la posición de mundo XZ x Escala Humo, corrida por el global "
                    + "Viento (xy = dirección XZ x fuerza) x Tiempo x 0,25 más una deriva lenta fija. El ruido modula la niebla "
                    + "entre 0,6 y 1,4 (más o menos 40 %): bancos de humo que se mueven, sólo donde ya hay niebla. Peso del humo: "
                    + "1 - Smoothstep(Alcance Humo / 3, Alcance Humo, profundidad) lo apaga con la distancia, y 1 - Step(0,99 x Far "
                    + "Plane, profundidad) lo apaga en el cielo (Camera no vista en cursada: Far Plane es el plano lejano de la "
                    + "cámara que dibuja). En el cielo no hay superficie: el XZ del plano lejano casi no cambia a lo largo de una "
                    + "columna y el ruido dibujaba rayas verticales. Con peso 0 la modulación vale exactamente 1 y la niebla queda lisa.");
                SgNode partes = g.Node("SplitNode").In("In", posicion);
                SgNode xz = g.Node("CombineNode").In("R", partes.Out("R")).In("G", partes.Out("B"));
                SgNode v = g.Node("SplitNode").In("In", viento.Port);
                SgNode vientoXz = g.Node("CombineNode").In("R", v.Out("R")).In("G", v.Out("G"));
                SgNode tiempo = g.Node("TimeNode");
                SgNode arrastre = g.Node("MultiplyNode")
                    .In("A", vientoXz.Out("RG"))
                    .In("B", g.Node("MultiplyNode").In("A", tiempo.Out("Time")).In("B", 0.25f).Out());
                SgNode deriva = g.Node("CombineNode")
                    .In("R", g.Node("MultiplyNode").In("A", tiempo.Out("Time")).In("B", 0.03f).Out())
                    .In("G", g.Node("MultiplyNode").In("A", tiempo.Out("Time")).In("B", 0.02f).Out());
                SgNode coordenadas = g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", xz.Out("RG")).In("B", escalaHumo.Port).Out())
                    .In("B", g.Node("AddNode").In("A", arrastre.Out()).In("B", deriva.Out("RG")).Out());
                SgPort ruido = g.SubGraph(ruidoFbm,
                    ("Coordenadas UV", coordenadas.Out()),
                    ("Escala", g.Constant(1f)),
                    ("Persistencia", g.Constant(0.5f)));
                SgNode modulacion = g.Node("AddNode").In("A", 0.6f).In("B", g.Node("MultiplyNode").In("A", ruido).In("B", 0.8f).Out());

                // Peso del humo: 1 cerca, 0 desde Alcance Humo y 0 en el cielo (profundidad del plano lejano).
                SgPort alcance = alcanceHumo.Port;
                SgNode lejania = g.Node("SmoothstepNode")
                    .In("Edge1", g.Node("MultiplyNode").In("A", alcance).In("B", 1f / 3f).Out())
                    .In("Edge2", alcance)
                    .In("In", profundidad);
                SgNode camara = g.Node("CameraNode");
                SgNode cielo = g.Node("StepNode")
                    .In("Edge", g.Node("MultiplyNode").In("A", camara.Out("Far Plane")).In("B", 0.99f).Out())
                    .In("In", profundidad);
                SgNode peso = g.Node("MultiplyNode")
                    .In("A", g.Node("OneMinusNode").In("In", lejania.Out()).Out())
                    .In("B", g.Node("OneMinusNode").In("In", cielo.Out()).Out());
                bancos = g.Node("LerpNode").In("A", 1f).In("B", modulacion.Out()).In("T", peso.Out()).Out();
                niebla = g.Node("SaturateNode").In("In", g.Node("MultiplyNode").In("A", nieblaBase).In("B", bancos).Out()).Out();
            }

            SgPort colorNiebla;
            using (g.Group("5 · Color por tema"))
            {
                g.Sticky("Bosque o ciudad, y el sol",
                    "Lerp(Color Bosque, Color Ciudad, Tema): verdosa y húmeda en el bosque, parda en la ciudad. Main Light Direction "
                    + "(no vista en cursada) apunta hacia donde viaja la luz; por -1 queda hacia el sol. Power(saturate(Dot(vista, "
                    + "sol)), 8) da un halo cálido al mirar hacia el sol, que tiñe la niebla con Color Sol (x 0,6).");
                SgNode colorTema = g.Node("LerpNode").In("A", colorBosque.Port).In("B", colorCiudad.Port).In("T", tema.Port);
                SgNode luz = g.Node("MainLightDirectionNode");
                SgNode haciaSol = g.Node("MultiplyNode").In("A", luz.Out("Direction")).In("B", -1f);
                SgNode alineado = g.Node("SaturateNode")
                    .In("In", g.Node("DotProductNode").In("A", direccionVista).In("B", haciaSol.Out()).Out());
                SgNode halo = g.Node("PowerNode").In("A", alineado.Out()).In("B", 8f);
                colorNiebla = g.Node("LerpNode")
                    .In("A", colorTema.Out())
                    .In("B", colorSol.Port)
                    .In("T", g.Node("MultiplyNode").In("A", halo.Out()).In("B", 0.6f).Out())
                    .Out();
            }

            SgPort alfaAtmosfera, colorAtmosfera;
            using (g.Group("6 · Polvo de explosión"))
            {
                g.Sticky("Velo de polvo",
                    "El global Polvo (pico tras cada explosión, la vista lo hace decaer) es un velo pardo con los mismos bancos de humo "
                    + "del grupo 4 (no un velo plano): alfa = saturate(Polvo x 0,85 x bancos). Se combina con la niebla como dos capas: "
                    + "alfa = 1 - (1 - niebla)(1 - polvo) y el color pesa el polvo según su parte (+0,0001 en el divisor).");
                SgNode velo = g.Node("SaturateNode").In("In", g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", polvo.Port).In("B", 0.85f).Out())
                    .In("B", bancos).Out());
                alfaAtmosfera = g.Node("OneMinusNode").In("In", g.Node("MultiplyNode")
                    .In("A", g.Node("OneMinusNode").In("In", niebla).Out())
                    .In("B", g.Node("OneMinusNode").In("In", velo.Out()).Out()).Out()).Out();
                SgNode peso = g.Node("DivideNode")
                    .In("A", velo.Out())
                    .In("B", g.Node("AddNode").In("A", g.Node("AddNode").In("A", niebla).In("B", velo.Out()).Out()).In("B", 0.0001f).Out());
                colorAtmosfera = g.Node("LerpNode").In("A", colorNiebla).In("B", colorPolvo.Port).In("T", peso.Out()).Out();
            }

            SgPort oscurecer;
            using (g.Group("7 · Viñeta"))
            {
                g.Sticky("Viñeta en las esquinas, atada a la atmósfera",
                    "SGS_Vineta (Length de la distancia al centro, adentro del subgraph) con Aspecto 1: la distancia se mide en "
                    + "coordenadas de pantalla sin corregir el ancho, así la viñeta sigue la forma del cuadro y oscurece las "
                    + "esquinas (la ficha pide 70 % o menos de la luz del centro) sin comerse los costados, donde van las fichas. "
                    + "Radio Vineta, suavidad 0,2 e Intensidad Vineta x actividad, donde actividad = saturate(Densidad x 3 + Polvo "
                    + "x 0,5): la niebla la prende entera y el polvo solo apenas (una explosión sin niebla no tapa las esquinas). "
                    + "Con la atmósfera apagada la viñeta vale 0 y la cámara principal no cambia. Oscurece hacia negro.");
                SgNode actividad = g.Node("SaturateNode").In("In", g.Node("AddNode")
                    .In("A", g.Node("MultiplyNode").In("A", densidad.Port).In("B", 3f).Out())
                    .In("B", g.Node("MultiplyNode").In("A", polvo.Port).In("B", 0.5f).Out()).Out());
                oscurecer = g.SubGraph(vineta,
                    ("Radio", radioVineta.Port),
                    ("Suavidad", g.Constant(VignetteSoftness)),
                    ("Aspecto", g.Constant(VignetteAspect)),
                    ("Intensidad", g.Node("MultiplyNode").In("A", intensidadVineta.Port).In("B", actividad.Out()).Out()));
            }

            using (g.Group("8 · Salida"))
            {
                g.Sticky("Componer las capas",
                    "La atmósfera se topa en Opacidad Maxima (Minimum, no visto en cursada) para que siempre se vea algo de la "
                    + "escena; la viñeta va encima, sin tope. Alfa = 1 - (1 - atmósfera)(1 - viñeta) y color = color de la "
                    + "atmósfera x atmósfera x (1 - viñeta) / max(alfa, 0,0001): equivale a la niebla encima de la imagen y la "
                    + "viñeta negra encima de todo, en una sola mezcla alfa. Todo en 0 da alfa 0 e imagen idéntica.");
                SgNode atmosfera = g.Node("MinimumNode").In("A", alfaAtmosfera).In("B", opacidadMaxima.Port);
                SgNode restoVineta = g.Node("OneMinusNode").In("In", oscurecer);
                SgNode alfa = g.Node("OneMinusNode").In("In", g.Node("MultiplyNode")
                    .In("A", g.Node("OneMinusNode").In("In", atmosfera.Out()).Out())
                    .In("B", restoVineta.Out()).Out());
                SgNode premultiplicado = g.Node("MultiplyNode")
                    .In("A", g.Node("MultiplyNode").In("A", colorAtmosfera).In("B", atmosfera.Out()).Out())
                    .In("B", restoVineta.Out());
                SgNode color = g.Node("DivideNode")
                    .In("A", premultiplicado.Out())
                    .In("B", g.Node("MaximumNode").In("A", alfa.Out()).In("B", 0.0001f).Out());
                g.Fragment.BaseColor(color.Out());
                g.Fragment.Alpha(alfa.Out());
            }

            SgReport report = g.Save();
            context.Log.Info("PP-02: " + report.Nodes + " nodos, " + report.Groups + " grupos, " + report.Errors + " errores.");
        }
    }
}
