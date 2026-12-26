// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Los seis perfiles de tramo (anexo E SP, 3.1): <c>Bosque</c>, <c>Ruta</c>, <c>Ciudad</c> (anexo B SP, 2),
    /// <c>Aldea</c> (Nivel 1, derivado de Ciudad), <c>Tutorial</c> y <c>Showcase</c>. Clima y viento de Bosque, Ruta y
    /// Ciudad son los mismos de <c>LevelSegmentSettings.CreateDefault</c> (WP-11); acá se suma lo que no es del modelo
    /// (follaje, niebla, propagación, outline, presupuesto).
    /// </summary>
    public static class TramoProfiles
    {
        private static readonly int CombatOutline = OutlineCategoryMask.Of(OutlineCategory.Enemy, OutlineCategory.EnemyElite,
            OutlineCategory.Objective, OutlineCategory.Ally, OutlineCategory.Weapon, OutlineCategory.Item);

        private static readonly int RoadOutline = OutlineCategoryMask.Of(OutlineCategory.Enemy, OutlineCategory.EnemyElite,
            OutlineCategory.Ally, OutlineCategory.Weapon, OutlineCategory.Item);

        public static readonly TramoProfile Bosque = new TramoProfile("Bosque", SegmentMask.Bosque, LevelTheme.Forest,
            PrecipitationKind.Rain, 0.35f, new Vector3(0.8f, 0f, 0.6f), 5f, 0.6f, true, true, true, CombatOutline, 60f, 1f, 4f);

        public static readonly TramoProfile Ruta = new TramoProfile("Ruta", SegmentMask.Ruta, LevelTheme.Road,
            PrecipitationKind.None, 0f, new Vector3(1f, 0f, 0f), 0f, 0f, false, false, false, RoadOutline, 120f, 0.6f, 4f);

        public static readonly TramoProfile Ciudad = new TramoProfile("Ciudad", SegmentMask.Ciudad, LevelTheme.City,
            PrecipitationKind.Ash, 0.45f, new Vector3(0.6f, 0f, -0.8f), 2f, 0.2f, false, true, false, CombatOutline, 80f, 1f, 4f);

        public static readonly TramoProfile Aldea = new TramoProfile("Aldea", SegmentMask.None, LevelTheme.City,
            PrecipitationKind.None, 0f, new Vector3(0.6f, 0f, -0.8f), 2f, 0.2f, false, false, false, CombatOutline, 80f, 0.8f, 4f);

        public static readonly TramoProfile Tutorial = new TramoProfile("Tutorial", SegmentMask.None, LevelTheme.City,
            PrecipitationKind.None, 0f, new Vector3(1f, 0f, 0f), 0f, 0f, false, false, false,
            OutlineCategoryMask.Of(OutlineCategory.Enemy, OutlineCategory.Ally, OutlineCategory.Objective), 60f, 0.6f, 4f);

        public static readonly TramoProfile Showcase = new TramoProfile("Showcase", SegmentMask.None, LevelTheme.Forest,
            PrecipitationKind.Rain, 0.35f, new Vector3(0.8f, 0f, 0.6f), 5f, 0.6f, true, true, true, OutlineCategoryMask.All, 100f, 1f, 4f);

        private static readonly TramoProfile[] AllProfiles = { Bosque, Ruta, Ciudad, Aldea, Tutorial, Showcase };

        /// <summary>Los seis, en el orden del anexo E.</summary>
        public static IReadOnlyList<TramoProfile> All => AllProfiles;

        /// <summary>Perfil de un tramo de la Operación (Bosque si el tramo no se conoce).</summary>
        public static TramoProfile ForSegment(SegmentMask segment)
        {
            switch (segment)
            {
                case SegmentMask.Ruta: return Ruta;
                case SegmentMask.Ciudad: return Ciudad;
                default: return Bosque;
            }
        }

        /// <summary>Perfil por nombre; false si no existe.</summary>
        public static bool TryFind(string name, out TramoProfile profile)
        {
            for (int i = 0; i < AllProfiles.Length; i++)
            {
                if (string.Equals(AllProfiles[i].Name, name, StringComparison.Ordinal))
                {
                    profile = AllProfiles[i];
                    return true;
                }
            }

            profile = default;
            return false;
        }

        /// <summary>Perfil base de una escena principal sin tramos (Aldea para Nivel 1, Tutorial); Bosque para la Operación.</summary>
        public static TramoProfile ForScene(SceneKind scene)
        {
            switch (scene)
            {
                case SceneKind.Gameplay: return Aldea;
                case SceneKind.Tutorial: return Tutorial;
                default: return Bosque;
            }
        }
    }
}
