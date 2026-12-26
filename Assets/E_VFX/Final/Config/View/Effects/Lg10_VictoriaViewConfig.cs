// VFXFinal · WP-24 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista de LG-10 · Victoria (n° 39). En el mundo, donde dice el cue: un mástil que sale del piso, un
    /// estandarte que sube y flamea (<c>LG-10_Estandarte</c> sobre <c>M_Estandarte</c>, con <c>SGS_OndaBandera</c> y el
    /// viento de Fase 1) y bengalas que suben desde un anillo alrededor y estallan arriba
    /// (<c>LG-10_BengalasVictoria.vfx</c>, una instancia por bengala). En pantalla, cuando ya estallaron las primeras: un
    /// color cálido con barrido de entrada (<c>LG-10_ColorVictoria</c>) y el texto con el puntaje. Los nombres de propiedad
    /// y del evento viven acá: el constructor de grafos y la vista usan las mismas constantes.
    /// <para>Los tiempos de salida y vuelo de las bengalas están repetidos en los ajustes del controller (que agenda los
    /// sonidos de salida y estallido): los valores por defecto coinciden y una prueba lo controla.</para>
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-10 Victoria", fileName = "Lg10_VictoriaViewConfig")]
    public sealed class Lg10_VictoriaViewConfig : ScriptableObject
    {
        /// <summary>Código del efecto (la vista busca su número en el roster).</summary>
        public const string EffectCode = "LG-10";

        // ---- Propiedades de LG-10_Estandarte.shadergraph ----------------------------------------------------------
        public const string ColorTelaProperty = "_ColorTela";
        public const string ColorBordeProperty = "_ColorBorde";
        public const string ColorEmblemaProperty = "_ColorEmblema";
        public const string AnchoBordeProperty = "_AnchoBorde";
        public const string AmplitudBajaProperty = "_AmplitudBaja";
        public const string AmplitudAltaProperty = "_AmplitudAlta";
        public const string FrecuenciaProperty = "_Frecuencia";
        public const string VelocidadOndaProperty = "_VelocidadOnda";
        public const string InfluenciaVientoProperty = "_InfluenciaViento";
        public const string RadioEstrellaProperty = "_RadioEstrella";
        public const string PuntasProperty = "_Puntas";
        public const string HundimientoProperty = "_Hundimiento";
        public const string IzadoProperty = "_Izado";
        public const string BrilloEmblemaProperty = "_BrilloEmblema";

        // ---- Propiedades de LG-10_ColorVictoria.shadergraph -------------------------------------------------------
        public const string ColorCalidoProperty = "_ColorCalido";
        public const string ColorResplandorProperty = "_ColorResplandor";
        public const string AlfaBaseProperty = "_AlfaBase";
        public const string AlfaBordeProperty = "_AlfaBorde";
        public const string DireccionProperty = "_Direccion";
        public const string AnchoBarridoProperty = "_AnchoBarrido";
        public const string AlfaBarridoProperty = "_AlfaBarrido";
        public const string CambioProperty = "_Cambio";
        public const string BarridoProperty = "_Barrido";
        public const string IntensidadProperty = "_Intensidad";

        // ---- Propiedades expuestas y evento de LG-10_BengalasVictoria.vfx ----------------------------------------
        public const string HeadPositionProperty = "PosicionCabeza";
        public const string TrailRateProperty = "TasaEstela";
        public const string FlareColorProperty = "ColorBengala";
        public const string BurstPointProperty = "PuntoEstallido";
        public const string SparkCountProperty = "CantidadChispas";
        public const string SparkSpeedMinProperty = "VelocidadMinima";
        public const string SparkSpeedMaxProperty = "VelocidadMaxima";
        public const string GlitterCountProperty = "CantidadBrillos";
        public const string GlitterColorProperty = "ColorBrillo";
        public const string SmokeCountProperty = "CantidadHumo";
        public const string SmokeColorProperty = "ColorHumo";
        public const string GravityProperty = "Gravedad";
        public const string TrailAgeProperty = "EdadEstela";
        public const string BurstAgeProperty = "EdadEstallido";
        public const string GlitterAgeProperty = "EdadBrillos";
        public const string SmokeAgeProperty = "EdadHumo";
        public const string BurstEvent = "Estallar";

        [Header("Bengalas (tiempos repetidos en los ajustes del controller: sonidos)")]
        [Tooltip("Cuántas bengalas (la ficha pide 5; el prefab trae 8 instancias del VFX).")]
        [Range(1, Lg10_VictoriaMath.MaxFlares)]
        public int FlareCount = 5;

        [Tooltip("Segundos desde el cue hasta que sale la primera.")]
        [Min(0f)] public float FirstLaunchSeconds = 0.6f;

        [Tooltip("Segundos entre una salida y la siguiente.")]
        [Min(0f)] public float LaunchIntervalSeconds = 0.55f;

        [Tooltip("Segundos de vuelo (todas iguales: estallan en el punto más alto).")]
        [Min(0.05f)] public float FlightSeconds = 1.6f;

        [Tooltip("Radio del anillo de salida alrededor del mástil (m).")]
        [Min(0f)] public float RingRadius = 3f;

        [Tooltip("Altura mínima y máxima del estallido sobre el piso (m).")]
        [Min(1f)] public float ApexMin = 12f;
        [Min(1f)] public float ApexMax = 16f;

        [Tooltip("Cuánto se abren hacia afuera mientras suben (m).")]
        [Min(0f)] public float DriftMin = 1.2f;
        [Min(0f)] public float DriftMax = 2.6f;

        [Tooltip("Semilla del reparto de ángulos y alturas (los tiempos no dependen de ella).")]
        public int PlanSeed = 39;

        [Tooltip("Partículas por segundo de la estela mientras sube.")]
        [Min(0f)] public float TrailRate = 90f;

        [Tooltip("Chispas por estallido (con intensidad 1).")]
        [Min(0f)] public float SparkCount = 90f;

        [Tooltip("Brillos lentos que quedan titilando (con intensidad 1).")]
        [Min(0f)] public float GlitterCount = 50f;

        [Tooltip("Bocanadas de humo del estallido.")]
        [Min(0f)] public float SmokeCount = 6f;

        [Tooltip("Velocidad de salida de las chispas (m/s).")]
        [Min(0f)] public float SparkSpeedMin = 6.5f;
        [Min(0f)] public float SparkSpeedMax = 9f;

        [Tooltip("Gravedad de las chispas (m/s², hacia abajo).")]
        [Min(0f)] public float Gravity = 4f;

        [Tooltip("Vida de las chispas, los brillos y el humo del estallido (s): la edad que ven los shaders.")]
        [Min(0.1f)] public float BurstLifetime = 2.2f;
        [Min(0.1f)] public float GlitterLifetime = 3.4f;
        [Min(0.1f)] public float SmokeLifetime = 5f;

        [Tooltip("Colores HDR de las bengalas, en orden (se repiten): dorado de victoria, blanco y verde de objetivo.")]
        [ColorUsage(true, true)]
        public Color[] FlareColors = DefaultFlareColors();

        [ColorUsage(true, true)]
        public Color GlitterColor = new Color(2.6f, 2.1f, 1.2f, 1f);

        [Tooltip("Color del humo del estallido, en lineal (llega tal cual al VFX).")]
        public Color SmokeColor = new Color(0.22f, 0.2f, 0.18f, 0.4f);

        [Header("Monumento (mástil y estandarte)")]
        [Tooltip("Corrimiento del monumento respecto del punto del cue, en el marco de la cámara (x a la derecha, z hacia el "
            + "fondo). Sirve para no tapar la extracción del juego.")]
        public Vector3 MonumentOffset = Vector3.zero;

        [Min(0f)] public float MastRiseSeconds = 0.9f;
        [Min(0f)] public float HoistDelaySeconds = 0.9f;
        [Min(0f)] public float HoistSeconds = 3.2f;

        [Tooltip("Altura del borde de abajo del estandarte al empezar y al terminar el izado (m; el mástil mide 7,18).")]
        [Min(0f)] public float HoistBottom = 0.6f;
        [Min(0f)] public float HoistTop = 5.95f;

        [Tooltip("Separación del borde fijo del estandarte al eje del mástil (m).")]
        [Range(0f, 0.3f)] public float MastClearance = 0.07f;

        [Tooltip("Colores del estandarte.")]
        public Color ClothColor = new Color(0.07f, 0.15f, 0.42f, 1f);
        public Color BorderColor = new Color(1f, 0.74f, 0.2f, 1f);
        public Color EmblemColor = new Color(1f, 0.82f, 0.32f, 1f);

        [Tooltip("Onda del estandarte abajo (casi colgado) y arriba (flameando); el viento de Fase 1 la agranda.")]
        [Min(0f)] public float WaveAmplitudeLow = 0.03f;
        [Min(0f)] public float WaveAmplitudeHigh = 0.13f;
        [Min(0f)] public float WaveFrequency = 3f;
        [Min(0f)] public float WaveSpeed = 2.4f;
        [Range(0f, 2f)] public float WindInfluence = 0.6f;

        [Tooltip("Brillo del emblema cuando el estandarte llega arriba (emisión; con \"reducir destellos\" baja con la intensidad).")]
        [Range(0f, 1f)] public float EmblemGlow = 0.35f;

        [Header("Color final de pantalla")]
        [Tooltip("Segundos desde el cue hasta que entra el color (en el juego llega al final de la toma, ya sin la cámara propia).")]
        [Min(0f)] public float ColorDelaySeconds = 2.4f;
        [Min(0f)] public float ColorFadeInSeconds = 1.6f;
        [Min(0f)] public float ColorSweepSeconds = 1.2f;

        [Tooltip("Segundos desde el cue en que el color empieza a irse.")]
        [Min(0f)] public float ColorFadeOutStart = 9.5f;
        [Min(0f)] public float ColorFadeOutSeconds = 1.5f;

        public Color WarmColor = new Color(1f, 0.7f, 0.36f, 1f);
        public Color GlowColor = new Color(1f, 0.88f, 0.55f, 1f);

        [Tooltip("Alfa del tinte parejo, de los bordes y de la banda de entrada (con intensidad 1).")]
        [Range(0f, 0.5f)] public float BaseAlpha = 0.14f;
        [Range(0f, 0.8f)] public float EdgeAlpha = 0.36f;
        [Range(0f, 0.8f)] public float SweepAlpha = 0.3f;

        [Tooltip("Dirección de la banda de entrada (x, y). No puede ser (0, 0).")]
        public Vector2 SweepDirection = new Vector2(0.35f, 1f);
        [Range(0.02f, 1f)] public float SweepWidth = 0.3f;

        [Header("Final")]
        [Tooltip("Segundos desde el cue hasta que todo terminó.")]
        [Min(0.1f)] public float FinaleSeconds = 11.5f;

        [Tooltip("Segundos del final en que el mástil y el estandarte bajan.")]
        [Min(0f)] public float RetreatSeconds = 1.2f;

        [Header("Texto (español; la vista no ve ITextProvider)")]
        public bool ShowText = true;
        public string Title = "VICTORIA";
        public string ScoreFormat = "PUNTAJE {0}";
        [Min(0f)] public float TextDelaySeconds = 3f;
        public Color TextColor = new Color(1f, 0.9f, 0.62f, 1f);

        [Tooltip("Altura del texto (fracción del alto de pantalla desde el centro; negativo = abajo, lejos del cartel de LG-08).")]
        [Range(-0.45f, 0.45f)] public float TextHeight = -0.3f;

        [Header("Superposición delante de la cámara")]
        [Min(0.02f)] public float OverlayDistance = 0.62f;
        [Range(1f, 2f)] public float OverlayMargin = 1.15f;

        /// <summary>Paleta por defecto de las bengalas.</summary>
        public static Color[] DefaultFlareColors()
        {
            return new[]
            {
                new Color(4f, 2.6f, 0.9f, 1f),
                new Color(3.2f, 3.2f, 3f, 1f),
                new Color(0.9f, 3.2f, 1.2f, 1f),
            };
        }

        /// <summary>Vuelve a los valores de la ficha (lo llama el constructor de assets).</summary>
        public void ResetToDefaults()
        {
            FlareCount = 5;
            FirstLaunchSeconds = 0.6f;
            LaunchIntervalSeconds = 0.55f;
            FlightSeconds = 1.6f;
            RingRadius = 3f;
            ApexMin = 12f;
            ApexMax = 16f;
            DriftMin = 1.2f;
            DriftMax = 2.6f;
            PlanSeed = 39;
            TrailRate = 90f;
            SparkCount = 90f;
            GlitterCount = 50f;
            SmokeCount = 6f;
            SparkSpeedMin = 6.5f;
            SparkSpeedMax = 9f;
            Gravity = 4f;
            BurstLifetime = 2.2f;
            GlitterLifetime = 3.4f;
            SmokeLifetime = 5f;
            FlareColors = DefaultFlareColors();
            GlitterColor = new Color(2.6f, 2.1f, 1.2f, 1f);
            SmokeColor = new Color(0.22f, 0.2f, 0.18f, 0.4f);
            MonumentOffset = Vector3.zero;
            MastRiseSeconds = 0.9f;
            HoistDelaySeconds = 0.9f;
            HoistSeconds = 3.2f;
            HoistBottom = 0.6f;
            HoistTop = 5.95f;
            MastClearance = 0.07f;
            ClothColor = new Color(0.07f, 0.15f, 0.42f, 1f);
            BorderColor = new Color(1f, 0.74f, 0.2f, 1f);
            EmblemColor = new Color(1f, 0.82f, 0.32f, 1f);
            WaveAmplitudeLow = 0.03f;
            WaveAmplitudeHigh = 0.13f;
            WaveFrequency = 3f;
            WaveSpeed = 2.4f;
            WindInfluence = 0.6f;
            EmblemGlow = 0.35f;
            ColorDelaySeconds = 2.4f;
            ColorFadeInSeconds = 1.6f;
            ColorSweepSeconds = 1.2f;
            ColorFadeOutStart = 9.5f;
            ColorFadeOutSeconds = 1.5f;
            WarmColor = new Color(1f, 0.7f, 0.36f, 1f);
            GlowColor = new Color(1f, 0.88f, 0.55f, 1f);
            BaseAlpha = 0.14f;
            EdgeAlpha = 0.36f;
            SweepAlpha = 0.3f;
            SweepDirection = new Vector2(0.35f, 1f);
            SweepWidth = 0.3f;
            FinaleSeconds = 11.5f;
            RetreatSeconds = 1.2f;
            ShowText = true;
            Title = "VICTORIA";
            ScoreFormat = "PUNTAJE {0}";
            TextDelaySeconds = 3f;
            TextColor = new Color(1f, 0.9f, 0.62f, 1f);
            TextHeight = -0.3f;
            OverlayDistance = 0.62f;
            OverlayMargin = 1.15f;
        }

        /// <summary>Línea de tiempo del final con estos ajustes.</summary>
        public Lg10_VictoriaTimeline Timeline()
        {
            return new Lg10_VictoriaTimeline(MastRiseSeconds, HoistDelaySeconds, HoistSeconds, ColorDelaySeconds, ColorFadeInSeconds,
                ColorSweepSeconds, ColorFadeOutStart, ColorFadeOutSeconds, TextDelaySeconds, FinaleSeconds, RetreatSeconds);
        }

        /// <summary>Plan de las bengalas (coordenadas locales del monumento).</summary>
        public Lg10_FlarePlan[] Plans()
        {
            return Lg10_VictoriaMath.BuildPlans(FlareCount, FirstLaunchSeconds, LaunchIntervalSeconds, FlightSeconds, RingRadius, ApexMin,
                ApexMax, DriftMin, DriftMax, PlanSeed);
        }

        /// <summary>Color de la bengala <paramref name="index"/> (la paleta se repite; sin paleta, dorado).</summary>
        public Color FlareColor(int index)
        {
            if (FlareColors == null || FlareColors.Length == 0)
            {
                return new Color(4f, 2.6f, 0.9f, 1f);
            }

            int i = index % FlareColors.Length;
            return FlareColors[i < 0 ? i + FlareColors.Length : i];
        }
    }
}
