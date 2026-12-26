// VFXFinal · WP-18 · contrato v1 · WP-27: color de la categoría Logro
using System.Globalization;
using DaVinci.VFXFinal.Catalog;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Medidas, posiciones, colores y formatos de la ficha geométrica (plan, 7.3). Todo en metros. Espacio de la
    /// placa: origen en su centro, X a la derecha, Y arriba, la cara frontal en z = 0 mirando a -Z (hacia la cámara).
    /// Los rectángulos son (centro x, centro y, ancho, alto).
    /// <code>
    /// [ SH-OP-01 ]  N° 1                         [ TITULAR ]   banda (color de la categoría)
    /// Nombre
    /// Descripción (hasta 2 renglones)
    /// Loop: 8,0 s  [=========-------]           [PENDIENTE]
    /// ---------------------------------------------------------
    /// ✓ Desplazamiento de vértices   ✓ Dinámico por código      grilla 2 x 5
    /// ...
    /// ---------------------------------------------------------
    /// Método: ...   ·   Dinámico por: ...
    /// </code>
    /// </summary>
    public static class FichaLayout
    {
        // ------------------------------------------------------------------ placa y poste

        public const float PlateWidth = 1.6f;
        public const float PlateHeight = 1.0f;
        public const float PlateThickness = 0.04f;

        /// <summary>Altura del centro de la placa sobre el suelo.</summary>
        public const float PlateCenterHeight = 1.4f;

        /// <summary>Inclinación hacia atrás (la cara mira un poco hacia arriba, hacia la cámara a 1,7 m).</summary>
        public const float TiltDegrees = 12f;

        public const float PostWidth = 0.08f;
        public const float FootSize = 0.45f;
        public const float FootHeight = 0.05f;

        /// <summary>Separación de cada capa (banda, textos, íconos) por delante de la cara de la placa.</summary>
        public const float LayerOffset = 0.004f;

        // ------------------------------------------------------------------ ubicación respecto del ancla de cámara

        /// <summary>Distancia horizontal desde el ancla "Camara" de la estación.</summary>
        public const float DistanceFromCamera = 4.5f;

        /// <summary>Ángulo a la derecha de la mirada del ancla: al frente y a la derecha de la estación, dentro del cuadro.</summary>
        public const float BearingDegrees = 28f;

        /// <summary>
        /// INT-5: límites de un ajuste por estación (<see cref="FichaPlacement"/>): más cerca la placa tapa de más, más lejos
        /// no se lee; la placa nunca baja del suelo ni sube por encima de los 3,4 m.
        /// </summary>
        public const float MinDistanceFromCamera = 2.5f;

        public const float MaxDistanceFromCamera = 8f;

        public const float MaxBearingDegrees = 45f;

        public const float MinLift = -0.9f;

        public const float MaxLift = 1.5f;

        // ------------------------------------------------------------------ texto 3D

        /// <summary>
        /// TextMeshPro 3D en perspectiva escala el texto por 0,1: tamaño de fuente = alto del em en metros x 10.
        /// </summary>
        public const float FontSizePerMeter = 10f;

        public const float CodeEm = 0.085f;
        public const float NumberEm = 0.075f;
        public const float BadgeEm = 0.05f;
        public const float NameEm = 0.085f;
        public const float NameMinEm = 0.055f;
        public const float DescriptionEm = 0.055f;
        public const float DescriptionMinEm = 0.038f;
        public const float LoopEm = 0.055f;
        public const float CheckEm = 0.05f;
        public const float CheckMinEm = 0.034f;
        public const float FooterEm = 0.045f;
        public const float FooterMinEm = 0.032f;
        public const float PendingEm = 0.055f;

        // ------------------------------------------------------------------ rectángulos (centro x, centro y, ancho, alto)

        public static readonly Vector4 BandRect = new Vector4(0f, 0.42f, PlateWidth, 0.16f);
        public static readonly Vector4 CodeRect = new Vector4(-0.46f, 0.42f, 0.6f, 0.12f);
        public static readonly Vector4 NumberRect = new Vector4(0.03f, 0.42f, 0.3f, 0.12f);
        public static readonly Vector4 TitularRect = new Vector4(0.58f, 0.42f, 0.32f, 0.1f);
        public static readonly Vector4 NameRect = new Vector4(0f, 0.29f, 1.5f, 0.09f);
        public static readonly Vector4 DescriptionRect = new Vector4(0f, 0.175f, 1.5f, 0.13f);
        public static readonly Vector4 LoopRect = new Vector4(-0.57f, 0.07f, 0.38f, 0.07f);
        public static readonly Vector4 BarRect = new Vector4(-0.03f, 0.07f, 0.66f, 0.045f);
        public static readonly Vector4 PendingRect = new Vector4(0.55f, 0.07f, 0.42f, 0.08f);
        public static readonly Vector4 SeparatorTopRect = new Vector4(0f, 0.02f, 1.5f, 0.006f);
        public static readonly Vector4 SeparatorBottomRect = new Vector4(0f, -0.375f, 1.5f, 0.006f);
        public static readonly Vector4 FooterRect = new Vector4(0f, -0.435f, 1.5f, 0.08f);

        // ------------------------------------------------------------------ checklist 2 x 5

        public const int CheckCount = 10;
        public const int CheckColumns = 2;
        public const int CheckRows = 5;
        public const float CheckFirstRowY = -0.03f;
        public const float CheckRowPitch = 0.07f;
        public const float CheckFirstColumnX = -0.73f;
        public const float CheckColumnPitch = 0.78f;
        public const float CheckIconSize = 0.05f;
        public const float CheckLabelGap = 0.04f;
        public const float CheckLabelWidth = 0.68f;
        public const float CheckLabelHeight = 0.065f;

        /// <summary>Centro del ícono del ítem <paramref name="index"/> (0..9, por renglones: 0 y 1 en el primero).</summary>
        public static Vector2 CheckIconCenter(int index)
        {
            int row = index / CheckColumns;
            int column = index % CheckColumns;
            return new Vector2(CheckFirstColumnX + column * CheckColumnPitch, CheckFirstRowY - row * CheckRowPitch);
        }

        /// <summary>Rectángulo de la etiqueta del ítem <paramref name="index"/>.</summary>
        public static Vector4 CheckLabelRect(int index)
        {
            Vector2 icon = CheckIconCenter(index);
            float left = icon.x + CheckIconSize * 0.5f + CheckLabelGap * 0.5f;
            return new Vector4(left + CheckLabelWidth * 0.5f, icon.y, CheckLabelWidth, CheckLabelHeight);
        }

        // ------------------------------------------------------------------ colores

        public static readonly Color PlateColor = new Color(0.11f, 0.12f, 0.14f, 1f);
        public static readonly Color TextColor = new Color(0.93f, 0.94f, 0.95f, 1f);
        public static readonly Color MutedTextColor = new Color(0.68f, 0.71f, 0.74f, 1f);

        /// <summary>
        /// Texto oscuro sobre las bandas claras: negro puro. INT-5: el texto 3D de TextMeshPro no pasa su color de vértice a
        /// lineal (proyecto Linear), así que se ve más claro de lo que dice el valor: el gris 0,08 de antes salía (79, 79, 85)
        /// y daba 3,0:1 sobre el naranja de PS. El negro es negro en los dos espacios.
        /// </summary>
        public static readonly Color DarkTextColor = new Color(0f, 0f, 0f, 1f);

        /// <summary>Contraste mínimo del código y el N° sobre la banda (WCAG AA para texto normal).</summary>
        public const float MinBandContrast = 4.5f;
        public static readonly Color SeparatorColor = new Color(0.32f, 0.34f, 0.37f, 1f);
        public static readonly Color BarBackColor = new Color(0.22f, 0.23f, 0.26f, 1f);
        public static readonly Color TitularColor = new Color(0.07f, 0.07f, 0.08f, 1f);
        public static readonly Color PendingColor = new Color(0.86f, 0.18f, 0.16f, 1f);
        public static readonly Color PostColor = new Color(0.30f, 0.31f, 0.33f, 1f);

        /// <summary>Tilde verde.</summary>
        public static readonly Color YesColor = new Color(0.27f, 0.78f, 0.33f, 1f);

        /// <summary>Cruz roja.</summary>
        public static readonly Color NoColor = new Color(0.88f, 0.24f, 0.2f, 1f);

        /// <summary>Guion gris (no aplica).</summary>
        public static readonly Color NaColor = new Color(0.58f, 0.6f, 0.62f, 1f);

        /// <summary>
        /// SH-OP gris acero, SH-TR celeste, SH-EL violeta, PP ámbar, PS naranja, EC rojo, EX verde oliva, LG turquesa (sRGB). INT-5: el
        /// acero, el violeta, el rojo y el oliva se oscurecieron un poco para que el texto blanco llegue a 4,5:1 o más
        /// (REV-B, hallazgo 2: el oliva daba 3,35:1; el acero 3,6:1 y el violeta 4,1:1 tampoco llegaban).
        /// </summary>
        public static Color CategoryColor(EffectCategory category)
        {
            switch (category)
            {
                case EffectCategory.ShaderOpaco: return new Color(0.36f, 0.42f, 0.48f, 1f);
                case EffectCategory.ShaderTransparente: return new Color(0.42f, 0.76f, 0.93f, 1f);
                case EffectCategory.ShaderEleccion: return new Color(0.48f, 0.30f, 0.72f, 1f);
                case EffectCategory.PostProceso: return new Color(0.96f, 0.70f, 0.16f, 1f);
                case EffectCategory.Particulas: return new Color(0.95f, 0.49f, 0.15f, 1f);
                case EffectCategory.Complejo: return new Color(0.76f, 0.17f, 0.17f, 1f);
                case EffectCategory.Extra: return new Color(0.369f, 0.416f, 0.157f, 1f);   // #5E6A28
                case EffectCategory.Logro: return new Color(0.043f, 0.443f, 0.416f, 1f);   // #0B716A (turquesa: LG-01 a LG-10)
                default: return new Color(0.5f, 0.5f, 0.5f, 1f);
            }
        }

        /// <summary>
        /// El color de texto (<see cref="DarkTextColor"/> o <see cref="TextColor"/>) que más contrasta con la banda. INT-5:
        /// antes decidía con la luminancia de los valores sRGB y un corte fijo (0,55): el naranja de PS y el celeste quedaban
        /// con texto gris de 3-4:1.
        /// </summary>
        public static Color TextOn(Color background)
        {
            float onDark = BandContrast(TextColor, background);
            float onLight = BandContrast(DarkTextColor, background);
            return onLight > onDark ? DarkTextColor : TextColor;
        }

        /// <summary>
        /// Contraste WCAG entre un texto de la ficha y su fondo: el fondo es un material (su color sRGB se pasa a lineal) y el
        /// texto es TextMeshPro 3D (su color de vértice se ve tal cual, como si ya fuera lineal; ver <see cref="DarkTextColor"/>).
        /// </summary>
        public static float BandContrast(Color text, Color background)
        {
            float textLuminance = 0.2126f * text.r + 0.7152f * text.g + 0.0722f * text.b;
            float backgroundLuminance = 0.2126f * SrgbToLinear(background.r) + 0.7152f * SrgbToLinear(background.g)
                + 0.0722f * SrgbToLinear(background.b);
            float high = Mathf.Max(textLuminance, backgroundLuminance);
            float low = Mathf.Min(textLuminance, backgroundLuminance);
            return (high + 0.05f) / (low + 0.05f);
        }

        /// <summary>Componente sRGB (0..1) a lineal (fórmula de la norma; sin Mathf.GammaToLinearSpace: corre sin Unity).</summary>
        public static float SrgbToLinear(float value)
        {
            float c = Mathf.Clamp01(value);
            return c <= 0.04045f ? c / 12.92f : Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);
        }

        public static Color CheckColor(TriState state)
        {
            switch (state)
            {
                case TriState.Yes: return YesColor;
                case TriState.No: return NoColor;
                default: return NaColor;
            }
        }

        // ------------------------------------------------------------------ datos

        /// <summary>El ítem <paramref name="index"/> del checklist, en el orden de FichaText.CheckLabel (anexo B, 10).</summary>
        public static TriState CheckAt(in ConsignaChecks checks, int index)
        {
            switch (index)
            {
                case 0: return checks.VertexDisplacement;
                case 1: return checks.DynamicByCode;
                case 2: return checks.CursadaMethod;
                case 3: return checks.Trigonometry;
                case 4: return checks.VectorOps;
                case 5: return checks.Subgraphs;
                case 6: return checks.StickyNotes;
                case 7: return checks.CleanProperties;
                case 8: return checks.PlayerInteraction;
                case 9: return checks.OwnAssets;
                default: return TriState.NA;
            }
        }

        /// <summary>
        /// true si el validador escribió lo medido. Un ConsignaChecks sin tocar tiene los 10 en No (= 0); una medición
        /// real nunca da los 10 en No (por lo menos "Método de cursada" y "Assets propios" se miden en Sí o No aplica).
        /// </summary>
        public static bool HasMeasurement(in ConsignaChecks measured)
        {
            for (int i = 0; i < CheckCount; i++)
            {
                if (CheckAt(measured, i) != TriState.No)
                {
                    return true;
                }
            }

            return false;
        }

        // ------------------------------------------------------------------ textos

        /// <summary>"[ SH-OP-01 ]".</summary>
        public static string FormatCode(string code)
        {
            return "[ " + (string.IsNullOrEmpty(code) ? "?" : code) + " ]";
        }

        /// <summary>"N° 1".</summary>
        public static string FormatNumber(int number)
        {
            return "N° " + number.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>"8,0 s" (coma decimal).</summary>
        public static string FormatSeconds(float seconds)
        {
            return seconds.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',') + " s";
        }

        /// <summary>"Loop: 8,0 s".</summary>
        public static string FormatLoop(float seconds)
        {
            return "Loop: " + FormatSeconds(seconds);
        }

        /// <summary>"Método: Shader Graph Lit   ·   Dinámico por: código".</summary>
        public static string FormatFooter(string methodLabel, string driverLabel)
        {
            return "Método: " + methodLabel + "   ·   Dinámico por: " + driverLabel;
        }

        public const string TitularText = "TITULAR";

        // ------------------------------------------------------------------ ubicación

        /// <summary>
        /// Pose de la raíz de la ficha a partir del ancla de cámara de su estación: a <see cref="DistanceFromCamera"/>
        /// m, girada <see cref="BearingDegrees"/> a la derecha de la mirada, apoyada en <paramref name="groundY"/> y de
        /// frente a la cámara (la raíz mira en sentido contrario a la cámara; la cara de la placa, hacia ella).
        /// </summary>
        public static void PlaceFromCamera(Vector3 cameraPosition, Quaternion cameraRotation, float groundY,
            out Vector3 position, out Quaternion rotation)
        {
            PlaceFromCamera(cameraPosition, cameraRotation, groundY, FichaPlacement.Standard, out position, out rotation);
        }

        /// <summary>
        /// INT-5: igual, con el ajuste de la estación (<see cref="FichaPlacement"/>: distancia y ángulo propios; la altura
        /// de la placa la aplica el constructor de la escena sobre el poste).
        /// </summary>
        public static void PlaceFromCamera(Vector3 cameraPosition, Quaternion cameraRotation, float groundY, in FichaPlacement placement,
            out Vector3 position, out Quaternion rotation)
        {
            FichaPlacement p = placement.Clamped();
            Vector3 forward = cameraRotation * Vector3.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 1e-6f)
            {
                forward = Vector3.forward;
            }

            forward.Normalize();
            Vector3 direction = Quaternion.AngleAxis(p.BearingDegrees, Vector3.up) * forward;
            position = cameraPosition + direction * p.Distance;
            position.y = groundY;
            rotation = Quaternion.LookRotation(direction, Vector3.up);
        }

        /// <summary>Altura del centro de la placa sobre el suelo con el ajuste de la estación.</summary>
        public static float PlateCenterHeightFor(in FichaPlacement placement)
        {
            return PlateCenterHeight + placement.Clamped().Lift;
        }

        /// <summary>
        /// Centro de la placa en el plano (x, z) relativo al ancla de cámara, con la mirada horizontal <paramref name="forwardX"/>,
        /// <paramref name="forwardZ"/> (sin Quaternion: lo usan los tests puros para verificar qué queda detrás de la ficha).
        /// </summary>
        public static Vector2 PlateOffsetXZ(float forwardX, float forwardZ, in FichaPlacement placement)
        {
            FichaPlacement p = placement.Clamped();
            float length = Mathf.Sqrt(forwardX * forwardX + forwardZ * forwardZ);
            float fx = length > 1e-6f ? forwardX / length : 0f;
            float fz = length > 1e-6f ? forwardZ / length : 1f;
            float rad = p.BearingDegrees * Mathf.Deg2Rad;   // giro en Y a la derecha (Unity: x' = x cos + z sin)
            float dx = fx * Mathf.Cos(rad) + fz * Mathf.Sin(rad);
            float dz = -fx * Mathf.Sin(rad) + fz * Mathf.Cos(rad);
            return new Vector2(dx * p.Distance, dz * p.Distance);
        }
    }

    /// <summary>
    /// INT-5: ajuste de la ubicación de la ficha de UNA estación (la tabla vive en <c>Seeds/Shared/ubicacion_fichas.json</c>
    /// y la lee el constructor de la escena). Distancia y ángulo respecto del ancla de cámara, y cuánto sube (o baja) la
    /// placa sobre su altura de 1,4 m (el poste se alarga o se acorta: el pie queda en el suelo). Sin fila en la tabla vale
    /// <see cref="Standard"/>: 4,5 m, 28° y la altura del plan.
    /// </summary>
    [System.Serializable]
    public struct FichaPlacement
    {
        public float Distance;
        public float BearingDegrees;
        public float Lift;

        public FichaPlacement(float distance, float bearingDegrees, float lift)
        {
            Distance = distance;
            BearingDegrees = bearingDegrees;
            Lift = lift;
        }

        public static readonly FichaPlacement Standard = new FichaPlacement(FichaLayout.DistanceFromCamera, FichaLayout.BearingDegrees, 0f);

        public bool IsStandard => Mathf.Abs(Distance - FichaLayout.DistanceFromCamera) < 1e-4f
            && Mathf.Abs(BearingDegrees - FichaLayout.BearingDegrees) < 1e-4f && Mathf.Abs(Lift) < 1e-4f;

        /// <summary>El mismo ajuste dentro de los límites de <see cref="FichaLayout"/> (una distancia 0 o negativa vale la de siempre).</summary>
        public FichaPlacement Clamped()
        {
            float distance = Distance > 0f ? Mathf.Clamp(Distance, FichaLayout.MinDistanceFromCamera, FichaLayout.MaxDistanceFromCamera)
                : FichaLayout.DistanceFromCamera;
            float bearing = Mathf.Clamp(BearingDegrees, -FichaLayout.MaxBearingDegrees, FichaLayout.MaxBearingDegrees);
            float lift = Mathf.Clamp(Lift, FichaLayout.MinLift, FichaLayout.MaxLift);
            return new FichaPlacement(distance, bearing, lift);
        }
    }
}
