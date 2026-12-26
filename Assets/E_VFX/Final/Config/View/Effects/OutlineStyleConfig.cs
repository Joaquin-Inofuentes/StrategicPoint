// VFXFinal · A8 · contrato v1
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Estilo del outline estilo Left 4 Dead 2 (plan, 9.4). Lo lleva <see cref="ShEl01_OutlineViewConfig"/> y lo
    /// convierte la vista de conjunto (<c>ShEl01_OutlineView</c>) en el <c>OutlineFrameData</c> de cada cuadro.
    /// Para valores iniciales usar <see cref="CreateDefault"/>. Las funciones de abajo son puras (se prueban sin Unity).
    /// </summary>
    [Serializable]
    public struct OutlineStyleConfig
    {
        [Tooltip("Grosor del halo en píxeles a 1080p (la feature lo convierte a UV de cada cámara).")]
        [Min(0.1f)]
        public float ThicknessPx;

        [Tooltip("Borde suave del halo en píxeles a 1080p.")]
        [Min(0f)]
        public float EdgeSoftnessPx;

        [Tooltip("Alfa del relleno de lo que está tapado (rayos X).")]
        [Range(0f, 1f)]
        public float HiddenFillAlpha;

        [Tooltip("Alfa del velo sobre lo que se ve.")]
        [Range(0f, 1f)]
        public float VisibleFillAlpha;

        [Tooltip("Frecuencia del pulso del halo (Hz).")]
        [Min(0f)]
        public float PulseHz;

        [Tooltip("Amplitud del pulso: 1 + amplitud * sin(2 pi Hz t). 0 = sin pulso (prueba OUT-9).")]
        [Range(0f, 1f)]
        public float PulseAmplitude;

        [Tooltip("Metros donde empieza el fundido por distancia.")]
        [Min(0f)]
        public float FadeStartMeters;

        [Tooltip("Metros donde el outline ya no se ve.")]
        [Min(0.01f)]
        public float FadeEndMeters;

        [Tooltip("Presupuesto: objetivos dibujados como máximo por cuadro (por prioridad y después por distancia).")]
        [Min(0)]
        public int MaxTargets;

        [Tooltip("Presupuesto: más lejos que esto no se dibuja.")]
        [Min(0f)]
        public float MaxDistanceMeters;

        [Tooltip("Alto máximo de la máscara de silueta (píxeles).")]
        [Min(64)]
        public int MaskMaxHeight;

        [Tooltip("Multiplicador del grosor con el realce encendido (hover).")]
        [Min(1f)]
        public float HighlightBoost;

        [Tooltip("1 · Aliado.")]
        public Color AllyColor;

        [Tooltip("2 · Ítem.")]
        public Color ItemColor;

        [Tooltip("3 · Arma.")]
        public Color WeaponColor;

        [Tooltip("4 · Objetivo.")]
        public Color ObjectiveColor;

        [Tooltip("5 · Enemigo.")]
        public Color EnemyColor;

        [Tooltip("6 · Enemigo especial.")]
        public Color EliteColor;

        public const int CategoryCount = 6;

        /// <summary>Valores iniciales del plan (9.4) y paleta de la tabla 9.2.</summary>
        public static OutlineStyleConfig CreateDefault()
        {
            return new OutlineStyleConfig
            {
                ThicknessPx = 3f,
                EdgeSoftnessPx = 1f,
                HiddenFillAlpha = 0.28f,
                VisibleFillAlpha = 0.06f,
                PulseHz = 0.8f,
                PulseAmplitude = 0.15f,
                FadeStartMeters = 35f,
                FadeEndMeters = 60f,
                MaxTargets = 24,
                MaxDistanceMeters = 60f,
                MaskMaxHeight = 1080,
                HighlightBoost = 1.5f,
                AllyColor = DefaultColor(1),
                ItemColor = DefaultColor(2),
                WeaponColor = DefaultColor(3),
                ObjectiveColor = DefaultColor(4),
                EnemyColor = DefaultColor(5),
                EliteColor = DefaultColor(6),
            };
        }

        /// <summary>Color de la tabla 9.2 (sRGB) para la categoría 1..6; transparente fuera de rango.</summary>
        public static Color DefaultColor(int categoryIndex)
        {
            switch (categoryIndex)
            {
                case 1: return new Color32(0x4C, 0xFF, 0x6A, 0xFF);
                case 2: return new Color32(0x3D, 0x7B, 0xFF, 0xFF);
                case 3: return new Color32(0x35, 0xC8, 0xFF, 0xFF);
                case 4: return new Color32(0xFF, 0xC8, 0x3D, 0xFF);
                case 5: return new Color32(0xFF, 0x3B, 0x30, 0xFF);
                case 6: return new Color32(0xFF, 0x8A, 0x1F, 0xFF);
                default: return new Color(0f, 0f, 0f, 0f);
            }
        }

        /// <summary>Color de esta paleta para la categoría 1..6; transparente fuera de rango.</summary>
        public Color ColorOf(int categoryIndex)
        {
            switch (categoryIndex)
            {
                case 1: return AllyColor;
                case 2: return ItemColor;
                case 3: return WeaponColor;
                case 4: return ObjectiveColor;
                case 5: return EnemyColor;
                case 6: return EliteColor;
                default: return new Color(0f, 0f, 0f, 0f);
            }
        }

        /// <summary>Pulso ya evaluado: <c>1 + amplitud * sin(2 pi Hz t)</c>. Con amplitud 0 (o Hz 0) vale 1.</summary>
        public float PulseAt(float seconds)
        {
            float amplitude = Mathf.Clamp01(PulseAmplitude);
            if (!(amplitude > 0f) || !(PulseHz > 0f))
            {
                return 1f;
            }

            return 1f + amplitude * Mathf.Sin(2f * Mathf.PI * PulseHz * seconds);
        }

        /// <summary>
        /// Grosor del cuadro: el base, multiplicado por <see cref="HighlightBoost"/> en la medida del realce (0..1)
        /// más alto entre los objetivos dibujados (la feature tiene un solo grosor por cámara y cuadro).
        /// </summary>
        public float ThicknessFor(float boost01)
        {
            float boost = Mathf.Clamp01(boost01);
            float factor = HighlightBoost > 1f ? HighlightBoost : 1f;
            float baseThickness = ThicknessPx > 0f ? ThicknessPx : 3f;
            return baseThickness * (1f + (factor - 1f) * boost);
        }
    }
}
