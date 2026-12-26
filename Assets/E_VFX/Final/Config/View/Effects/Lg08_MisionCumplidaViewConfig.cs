// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista de LG-08 · Misión cumplida (n° 37). Una banda cruza la pantalla en diagonal (dorada al cumplir,
    /// roja al fallar, oliva fina al empezar), baja una cinta que ondea con el nombre de la misión y el resumen, y al
    /// cumplir hay una cámara lenta LOCAL del efecto con franjas de cine y viñeta (ver <see cref="Lg08_MisionCumplidaTimeline"/>:
    /// no se toca <c>Time.timeScale</c>). La bengala verde la pide el controller a EX-01 (<c>SignalSmokeCue</c>).
    /// Los nombres de propiedad de los Shader Graph viven acá: el constructor de grafos y la vista usan las mismas.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-08 Mision cumplida", fileName = "Lg08_MisionCumplidaViewConfig")]
    public sealed class Lg08_MisionCumplidaViewConfig : ScriptableObject
    {
        /// <summary>Código del efecto (la vista busca su número en <see cref="EffectRoster"/>).</summary>
        public const string EffectCode = "LG-08";

        // ---- Propiedades de LG-08_BarridoMision.shadergraph -------------------------------------------------------
        public const string AvanceProperty = "_Avance";
        public const string DireccionProperty = "_Direccion";
        public const string AnchoProperty = "_Ancho";
        public const string SuavidadProperty = "_Suavidad";
        public const string ColorBandaProperty = "_ColorBanda";
        public const string ColorNucleoProperty = "_ColorNucleo";
        public const string LentitudProperty = "_Lentitud";
        public const string FranjasProperty = "_Franjas";
        public const string AltoFranjasProperty = "_AltoFranjas";
        public const string FuerzaVinetaProperty = "_FuerzaVineta";
        public const string ColorFranjasProperty = "_ColorFranjas";
        public const string IntensidadProperty = "_Intensidad";

        // ---- Propiedades de LG-08_Cinta.shadergraph -------------------------------------------------------------
        public const string ColorCintaProperty = "_ColorCinta";
        public const string ColorRibeteProperty = "_ColorRibete";
        public const string DespliegueProperty = "_Despliegue";
        public const string OpacidadProperty = "_Opacidad";
        public const string BrilloProperty = "_Brillo";
        public const string AmplitudOndaProperty = "_AmplitudOnda";
        public const string FrecuenciaOndaProperty = "_FrecuenciaOnda";
        public const string VelocidadOndaProperty = "_VelocidadOnda";
        public const string OndaVerticalProperty = "_OndaVertical";
        public const string SombreadoProperty = "_Sombreado";

        [Header("Barrido")]
        [Tooltip("Segundos (del reloj del ámbito, como el juego) que tarda la banda en cruzar la pantalla. Ficha: 0,6.")]
        [Min(0.05f)]
        public float SweepSeconds = 0.6f;

        [Tooltip("Dirección de la banda en pantalla (x, y). No puede ser (0, 0).")]
        public Vector2 BandDirection = new Vector2(1f, 0.42f);

        [Tooltip("Borde suave de la banda (unidades de pantalla).")]
        [Range(0.005f, 0.2f)]
        public float BandSoftness = 0.05f;

        [Header("Cámara lenta local (sólo el efecto; nunca Time.timeScale)")]
        [Tooltip("Velocidad del efecto en el tramo lento (ficha: 0,35). 1 = sin cámara lenta.")]
        [Range(0.05f, 1f)]
        public float SlowScale = 0.35f;

        [Tooltip("Segundos desde el cue hasta que empieza a frenar (la banda ya entró).")]
        [Min(0f)]
        public float SlowStartSeconds = 0.12f;

        [Tooltip("Segundos que tarda en frenar.")]
        [Min(0f)]
        public float SlowEaseInSeconds = 0.08f;

        [Tooltip("Segundos en cámara lenta (ficha: 1,2).")]
        [Min(0f)]
        public float SlowSeconds = 1.2f;

        [Tooltip("Segundos que tarda en volver a velocidad normal.")]
        [Min(0f)]
        public float SlowEaseOutSeconds = 0.3f;

        [Tooltip("Alto de cada franja de cine (fracción del alto de pantalla) en el fondo del tramo lento.")]
        [Range(0f, 0.25f)]
        public float BarsHeight = 0.085f;

        [Tooltip("Viñeta oscura en el tramo lento (0..1).")]
        [Range(0f, 1f)]
        public float VignetteStrength = 0.55f;

        [Tooltip("Color de las franjas de cine.")]
        public Color BarsColor = new Color(0f, 0f, 0f, 1f);

        [Header("Cinta (tiempos del efecto, en segundos)")]
        [Min(0f)] public float RibbonDelaySeconds = 0.25f;
        [Min(0f)] public float RibbonDropSeconds = 0.55f;
        [Min(0f)] public float RibbonUnrollSeconds = 0.7f;
        [Min(0f)] public float RibbonRiseSeconds = 0.45f;
        [Min(0f)] public float GlintDelaySeconds = 0.5f;
        [Min(0f)] public float GlintSeconds = 0.8f;

        [Header("Cinta: ubicación delante de la cámara")]
        [Tooltip("Distancia de la superposición a la cámara (m). Se corre si el plano cercano está más lejos.")]
        [Min(0.02f)]
        public float OverlayDistance = 0.6f;

        [Tooltip("Margen del cuadro de pantalla (1 = justo; más grande tapa los bordes aunque la cámara se mueva en el cuadro).")]
        [Range(1f, 2f)]
        public float OverlayMargin = 1.15f;

        [Tooltip("Ancho de la cinta como fracción del ancho de pantalla.")]
        [Range(0.2f, 1f)]
        public float RibbonWidthFraction = 0.62f;

        [Tooltip("Alto de la cinta respecto de su ancho de malla (la malla mide 4 x 1).")]
        [Range(0.2f, 1f)]
        public float RibbonThickness = 0.55f;

        [Tooltip("Altura de reposo del centro de la cinta (fracción del alto de pantalla desde el centro, + arriba).")]
        [Range(-0.45f, 0.45f)]
        public float RibbonRestHeight = 0.27f;

        [Tooltip("Rebote al llegar (0 = sin rebote).")]
        [Range(0f, 3f)]
        public float RibbonOvershoot = 1.3f;

        [Header("Cinta: onda (SGS_OndaBandera)")]
        [Min(0f)] public float WaveAmplitudeDrop = 0.12f;
        [Min(0f)] public float WaveAmplitudeRest = 0.035f;
        [Min(0f)] public float WaveFrequency = 3f;
        [Min(0f)] public float WaveSpeed = 2.2f;

        [Tooltip("Parte de la onda que mueve la cinta en vertical (lo que se ve de frente).")]
        [Range(0f, 1f)]
        public float WaveVertical = 0.35f;

        [Tooltip("Cuánto oscurecen y aclaran los pliegues.")]
        [Range(0f, 2f)]
        public float FoldShading = 0.8f;

        [Header("Estilos por clase de cartel")]
        public Lg08_BannerStyle StartStyle = Lg08_BannerStyle.ForStart();
        public Lg08_BannerStyle CompleteStyle = Lg08_BannerStyle.ForComplete();
        public Lg08_BannerStyle FailedStyle = Lg08_BannerStyle.ForFailed();

        [Header("Textos (español; la vista no ve ITextProvider)")]
        public int[] MissionIds = { 1, 2, 3, 11, 21 };
        public string[] MissionNames = { "BOSQUE", "RUTA", "CIUDAD", "ALDEA", "TUTORIAL" };
        public string MissionFallback = "MISIÓN {0}";
        public string KillsLabel = "BAJAS";
        public string HeadshotsLabel = "A LA CABEZA";
        public string ScoreLabel = "PTS";
        public string Separator = Lg08_BannerText.DefaultSeparator;

        /// <summary>Vuelve a los valores de la ficha (lo llama el constructor de assets).</summary>
        public void ResetToDefaults()
        {
            SweepSeconds = 0.6f;
            BandDirection = new Vector2(1f, 0.42f);
            BandSoftness = 0.05f;
            SlowScale = 0.35f;
            SlowStartSeconds = 0.12f;
            SlowEaseInSeconds = 0.08f;
            SlowSeconds = 1.2f;
            SlowEaseOutSeconds = 0.3f;
            BarsHeight = 0.085f;
            VignetteStrength = 0.55f;
            BarsColor = new Color(0f, 0f, 0f, 1f);
            RibbonDelaySeconds = 0.25f;
            RibbonDropSeconds = 0.55f;
            RibbonUnrollSeconds = 0.7f;
            RibbonRiseSeconds = 0.45f;
            GlintDelaySeconds = 0.5f;
            GlintSeconds = 0.8f;
            OverlayDistance = 0.6f;
            OverlayMargin = 1.15f;
            RibbonWidthFraction = 0.62f;
            RibbonThickness = 0.55f;
            RibbonRestHeight = 0.27f;
            RibbonOvershoot = 1.3f;
            WaveAmplitudeDrop = 0.12f;
            WaveAmplitudeRest = 0.035f;
            WaveFrequency = 3f;
            WaveSpeed = 2.2f;
            WaveVertical = 0.35f;
            FoldShading = 0.8f;
            StartStyle = Lg08_BannerStyle.ForStart();
            CompleteStyle = Lg08_BannerStyle.ForComplete();
            FailedStyle = Lg08_BannerStyle.ForFailed();
            MissionIds = new[] { 1, 2, 3, 11, 21 };
            MissionNames = new[] { "BOSQUE", "RUTA", "CIUDAD", "ALDEA", "TUTORIAL" };
            MissionFallback = "MISIÓN {0}";
            KillsLabel = "BAJAS";
            HeadshotsLabel = "A LA CABEZA";
            ScoreLabel = "PTS";
            Separator = Lg08_BannerText.DefaultSeparator;
        }

        /// <summary>Estilo de una clase de cartel.</summary>
        public Lg08_BannerStyle StyleFor(BannerKind kind)
        {
            switch (kind)
            {
                case BannerKind.MissionComplete: return CompleteStyle;
                case BannerKind.MissionFailed: return FailedStyle;
                default: return StartStyle;
            }
        }

        /// <summary>
        /// Línea de tiempo de un cartel: tiempo de lectura de su estilo y cámara lenta sólo si el estilo la pide; la
        /// intensidad del efecto (0..1,5) achica la profundidad del tramo lento.
        /// </summary>
        public Lg08_MisionCumplidaTimeline TimelineFor(BannerKind kind, float intensity)
        {
            Lg08_BannerStyle style = StyleFor(kind);
            float slow = style.SlowMotion ? Lg08_MisionCumplidaMath.SlowScaleFor(SlowScale, intensity) : 1f;
            return new Lg08_MisionCumplidaTimeline(SweepSeconds, slow, SlowStartSeconds, SlowEaseInSeconds, SlowSeconds,
                SlowEaseOutSeconds, RibbonDelaySeconds, RibbonDropSeconds, RibbonUnrollSeconds, style.HoldSeconds, RibbonRiseSeconds,
                GlintDelaySeconds, GlintSeconds);
        }

        /// <summary>Nombre de la misión para la cinta.</summary>
        public string MissionName(int missionId)
        {
            return Lg08_BannerText.MissionName(missionId, MissionIds, MissionNames, MissionFallback);
        }

        /// <summary>Segunda línea de la cinta: resumen (cumplida) o sólo el nombre de la misión.</summary>
        public string SecondLine(BannerKind kind, int missionId, float seconds, int kills, int headshots, int score)
        {
            string name = MissionName(missionId);
            return StyleFor(kind).ShowSummary
                ? Lg08_BannerText.Summary(name, seconds, kills, headshots, score, KillsLabel, HeadshotsLabel, ScoreLabel, Separator)
                : name;
        }
    }
}
