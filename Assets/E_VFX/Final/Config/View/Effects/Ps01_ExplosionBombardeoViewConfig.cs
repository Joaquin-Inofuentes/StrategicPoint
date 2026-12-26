// VFXFinal · A6 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>Lo que cambia por tipo de explosión en la vista de PS-01 (además de la escala que trae el cue).</summary>
    [Serializable]
    public struct Ps01_KindProfile
    {
        [Tooltip("Segundos que la columna de humo sigue emitiendo (Duracion Humo).")]
        [Min(0f)] public float SmokeSeconds;

        [Tooltip("Vida mínima y máxima de cada partícula de humo (s).")]
        public Vector2 SmokeLifetime;

        [Tooltip("Multiplica la cantidad de humo (Cantidad Humo, 0..2).")]
        [Range(0f, 2f)] public float SmokeAmount;

        [Tooltip("Multiplica la cantidad de chispas.")]
        [Range(0f, 2f)] public float SparkAmount;

        public Ps01_KindProfile(float smokeSeconds, Vector2 smokeLifetime, float smokeAmount, float sparkAmount)
        {
            SmokeSeconds = smokeSeconds;
            SmokeLifetime = smokeLifetime;
            SmokeAmount = smokeAmount;
            SparkAmount = sparkAmount;
        }
    }

    /// <summary>
    /// Ajustes de la vista de la explosión de bombardeo (PS-01, efecto 16): colores, cantidades base (para escala 1),
    /// perfil por tipo de explosión, color del polvo por superficie, viento, luz de destello y pools (una instancia del
    /// VFX por explosión y una luz puntual por destello).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/PS-01 Explosión de bombardeo", fileName = "Ps01_ExplosionBombardeoViewConfig")]
    public sealed class Ps01_ExplosionBombardeoViewConfig : ScriptableObject
    {
        [Header("Colores")]
        [Tooltip("Color de la bola de fuego y del destello. Sin bloom: valores <= 1,2 (un HDR mayor se recorta a blanco).")]
        [ColorUsage(true, true)] public Color FireColor = new Color(1f, 0.78f, 0.5f, 1f);

        [Tooltip("Intensidad del fuego: multiplica el color HDR del fuego y del destello.")]
        [Min(0f)] public float FireIntensity = 1f;

        [Tooltip("Color de la columna de humo tal como se ve (la vista lo pasa a lineal, L27); el alfa la hace más o menos densa.")]
        public Color SmokeColor = new Color(0.16f, 0.15f, 0.14f, 0.85f);

        [Tooltip("Tinte de las chispas (<= 1,2: sin bloom un HDR mayor se recorta).")]
        [ColorUsage(true, true)] public Color SparkColor = new Color(1.2f, 0.7f, 0.25f, 1f);

        [Tooltip("Color del anillo de polvo por superficie (índice = SurfaceKind: Dirt, Grass, Wood, Concrete, Metal, Glass, Flesh, Water, Snow).")]
        public Color[] SurfaceDustColors = DefaultDustColors();

        [Header("Cantidades para escala 1 (la escala del cue las multiplica)")]
        [Tooltip("INT-4: 24 (la ficha decía 16): más partículas grandes superpuestas = bola de fuego compacta y brillante.")]
        [Min(0)] public int FireCount = 24;
        [Min(0)] public int DustCount = 24;
        [Min(0)] public int SparkCount = 40;

        [Tooltip("Partículas de humo por segundo con Cantidad Humo 1.")]
        [Min(0f)] public float SmokeRate = 40f;

        [Header("Forma (m y m/s para escala 1)")]
        [Min(0f)] public float FireballHeight = 0.5f;
        [Min(0f)] public float FireballRadius = 0.5f;

        [Tooltip("INT-4: velocidad radial MÁXIMA del fuego (cada partícula sale al azar entre 0 y esto). La ficha decía 4-9 m/s.")]
        [Min(0f)] public float FireSpeed = 2.8f;
        [Min(0f)] public float DustRadius = 0.35f;
        [Min(0f)] public float DustSpeed = 8f;
        [Min(0f)] public float SparkSpeedMin = 8f;
        [Min(0f)] public float SparkSpeedMax = 20f;
        [Min(0f)] public float Gravity = 9.81f;

        [Tooltip("Subida del humo (m/s): se suma al viento en la propiedad Viento.")]
        [Min(0f)] public float SmokeBuoyancy = 2f;

        [Header("Tiempos (s)")]
        [Min(0.02f)] public float FlashSeconds = 0.12f;
        [Tooltip("INT-4: 1 s (la ficha decía vida 0,5-0,9): lo que tarda la bola en enfriarse de blanco a rojo y desaparecer.")]
        [Min(0.1f)] public float FireSeconds = 1f;
        [Min(0.1f)] public float DustSeconds = 2.5f;
        [Min(0.1f)] public float SparkSeconds = 1.6f;

        [Header("Perfil por tipo de explosión")]
        public Ps01_KindProfile Shell = DefaultProfile(ExplosionKind.Shell);

        [Tooltip("Ola 5 (REV-B §16): la granada sigue largando humo 3,2 s (antes 0,6) con bocanadas de 2,2-3 s: en la estación "
            + "explota a 4,5 s y en el final (7,8 s) se ve su columna inclinada por el viento.")]
        public Ps01_KindProfile Grenade = DefaultProfile(ExplosionKind.Grenade);
        public Ps01_KindProfile Incendiary = DefaultProfile(ExplosionKind.Incendiary);
        public Ps01_KindProfile Barrel = DefaultProfile(ExplosionKind.Barrel);

        [Header("Viento")]
        [Tooltip("Velocidad del viento (m/s) con fuerza 1 en el WindCue; la ráfaga suma hasta un 50 %.")]
        [Min(0f)] public float WindSpeedMax = 4f;

        [Header("Suelo")]
        [Tooltip("true: el suelo de las chispas es la altura de la vista (si queda debajo del cue). false: la altura del cue.")]
        public bool GroundFromViewHeight = true;

        [Header("Luz de destello")]
        public PoolSettings LightPool = new PoolSettings(2, 6, OverflowPolicy.RecycleOldest, 1f);
        [Min(0f)] public float LightIntensity = 40f;
        [Min(0.01f)] public float LightSeconds = 0.15f;
        [Min(0.1f)] public float LightRange = 9f;
        public Color LightColor = new Color(1f, 0.72f, 0.4f, 1f);

        [Header("Pool de emisores (una instancia del VFX por explosión)")]
        public PoolSettings Pool = new PoolSettings(2, 6, OverflowPolicy.RecycleOldest, 12f);

        [Tooltip("Cuadros seguidos sin que avance el reloj del ámbito para pausar el VFX.")]
        [Min(1)] public int StillFramesToPause = 4;

        /// <summary>Color del polvo de una superficie (gris tierra si falta).</summary>
        public Color DustColorFor(SurfaceKind surface)
        {
            int index = (int)surface;
            return SurfaceDustColors != null && index >= 0 && index < SurfaceDustColors.Length
                ? SurfaceDustColors[index]
                : new Color(0.45f, 0.38f, 0.3f, 0.8f);
        }

        /// <summary>Perfil de un tipo de explosión.</summary>
        public Ps01_KindProfile ProfileFor(ExplosionKind kind)
        {
            switch (kind)
            {
                case ExplosionKind.Grenade: return Grenade;
                case ExplosionKind.Incendiary: return Incendiary;
                case ExplosionKind.Barrel: return Barrel;
                default: return Shell;
            }
        }

        /// <summary>
        /// Perfil por defecto de cada tipo (lo usan los inicializadores, <see cref="ResetToDefaults"/> y los tests sin Unity).
        /// Granada, ola 5: 3,2 s de humo con bocanadas de 2,2-3 s y cantidad 1 (antes 0,6 s, 1,2-2,2 s y 0,7); la última
        /// bocanada muere 6,2 s después de la explosión, antes de los 7,5 s del criterio (e) de la ficha.
        /// </summary>
        public static Ps01_KindProfile DefaultProfile(ExplosionKind kind)
        {
            switch (kind)
            {
                case ExplosionKind.Grenade: return new Ps01_KindProfile(3.2f, new Vector2(2.2f, 3f), 1f, 1.2f);
                case ExplosionKind.Incendiary: return new Ps01_KindProfile(0.8f, new Vector2(1.5f, 2.5f), 0.6f, 0.6f);
                case ExplosionKind.Barrel: return new Ps01_KindProfile(2.5f, new Vector2(3f, 4.5f), 1.4f, 0.8f);
                default: return new Ps01_KindProfile(2f, new Vector2(2.8f, 4.4f), 1f, 1f);
            }
        }

        public static Color[] DefaultDustColors()
        {
            return new[]
            {
                new Color(0.42f, 0.33f, 0.24f, 0.85f),   // Dirt
                new Color(0.36f, 0.36f, 0.24f, 0.75f),   // Grass
                new Color(0.48f, 0.38f, 0.26f, 0.75f),   // Wood
                new Color(0.62f, 0.61f, 0.58f, 0.85f),   // Concrete
                new Color(0.4f, 0.4f, 0.42f, 0.6f),      // Metal
                new Color(0.7f, 0.74f, 0.76f, 0.5f),     // Glass
                new Color(0.4f, 0.12f, 0.1f, 0.6f),      // Flesh
                new Color(0.82f, 0.86f, 0.9f, 0.55f),    // Water
                new Color(0.92f, 0.94f, 0.97f, 0.85f),   // Snow
            };
        }

        /// <summary>Valores por defecto (los mismos que los inicializadores de campo).</summary>
        public void ResetToDefaults()
        {
            FireColor = new Color(1f, 0.78f, 0.5f, 1f);
            FireIntensity = 1f;
            SmokeColor = new Color(0.16f, 0.15f, 0.14f, 0.85f);
            SparkColor = new Color(1.2f, 0.7f, 0.25f, 1f);
            SurfaceDustColors = DefaultDustColors();
            FireCount = 24;
            DustCount = 24;
            SparkCount = 40;
            SmokeRate = 40f;
            FireballHeight = 0.5f;
            FireballRadius = 0.5f;
            FireSpeed = 2.8f;
            DustRadius = 0.35f;
            DustSpeed = 8f;
            SparkSpeedMin = 8f;
            SparkSpeedMax = 20f;
            Gravity = 9.81f;
            SmokeBuoyancy = 2f;
            FlashSeconds = 0.12f;
            FireSeconds = 1f;
            DustSeconds = 2.5f;
            SparkSeconds = 1.6f;
            Shell = DefaultProfile(ExplosionKind.Shell);
            Grenade = DefaultProfile(ExplosionKind.Grenade);
            Incendiary = DefaultProfile(ExplosionKind.Incendiary);
            Barrel = DefaultProfile(ExplosionKind.Barrel);
            WindSpeedMax = 4f;
            GroundFromViewHeight = true;
            LightPool = new PoolSettings(2, 6, OverflowPolicy.RecycleOldest, 1f);
            LightIntensity = 40f;
            LightSeconds = 0.15f;
            LightRange = 9f;
            LightColor = new Color(1f, 0.72f, 0.4f, 1f);
            Pool = new PoolSettings(2, 6, OverflowPolicy.RecycleOldest, 12f);
            StillFramesToPause = 4;
        }
    }
}
