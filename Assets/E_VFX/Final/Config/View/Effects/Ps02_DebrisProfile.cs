// VFXFinal · A4 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Perfil de escombros de una familia de material (PS-02). La vista tiene una instancia del mismo .vfx por familia
    /// (Concrete, Wood, Dirt, Metal, Glass) y le fija estas propiedades expuestas al enlazarse; las cantidades se escalan
    /// con <c>DebrisBurstCue.Amount01</c> en cada ráfaga. Ola 5 (REV-B §17): el polvo tiene vida propia por material
    /// (<see cref="DustLife"/>, 2 a 4 s) y su color es el que se ve.
    /// </summary>
    [Serializable]
    public sealed class Ps02_DebrisProfile
    {
        [Tooltip("Familia que representa este perfil (Grass y Snow usan Dirt; Flesh y Water no emiten).")]
        public SurfaceKind Family = SurfaceKind.Concrete;

        [Tooltip("Malla de los trozos (salida de malla del VFX, propiedad MallaEscombro).")]
        public Mesh DebrisMesh;

        [Tooltip("Color de los trozos (Color Base del Shader Graph SH-EL-02_Brasas).")]
        public Color DebrisColor = new Color(0.5f, 0.5f, 0.5f, 1f);

        [Tooltip("Color de los fragmentos chicos (quads).")]
        public Color FragmentColor = new Color(0.6f, 0.6f, 0.6f, 1f);

        [Tooltip("Color del polvo tal como se ve (sRGB; la vista lo pasa a lineal para el VFX). Alfa = densidad.")]
        public Color DustColor = new Color(0.55f, 0.53f, 0.5f, 0.7f);

        [Tooltip("Vida del polvo (s): mínimo y máximo al azar por partícula (2 a 4 s).")]
        public Vector2 DustLife = new Vector2(2.6f, 3.2f);

        [Tooltip("Color HDR de las chispas (sólo se ven si hay chispas).")]
        public Color SparkColor = new Color(4f, 2.2f, 0.8f, 1f);

        [Tooltip("Trozos con Amount01 = 1 (con Amount01 = 0 sale MinAmountFactor de esto).")]
        [Min(0)] public int Chunks = 20;

        [Tooltip("Fragmentos chicos con Amount01 = 1.")]
        [Min(0)] public int Fragments = 30;

        [Tooltip("Partículas de polvo con Amount01 = 1.")]
        [Min(0)] public int Dust = 12;

        [Tooltip("Chispas con Amount01 = 1 (metal).")]
        [Min(0)] public int Sparks;

        [Tooltip("Velocidad mínima de salida (m/s).")]
        [Min(0f)] public float MinSpeed = 3f;

        [Tooltip("Velocidad máxima de salida (m/s).")]
        [Min(0f)] public float MaxSpeed = 9f;

        [Tooltip("Cuánto se alinean con la dirección del evento: 1 = todos en la dirección, 0 = en todas direcciones.")]
        [Range(0f, 1f)] public float DirectionFocus = 0.55f;

        [Tooltip("Gravedad (m/s², hacia abajo).")]
        [Min(0f)] public float Gravity = 9.81f;

        [Tooltip("Rebote contra el piso (0 a 1).")]
        [Range(0f, 1f)] public float Bounce = 0.35f;

        [Tooltip("Escala de la malla de los trozos (el tamaño de la partícula multiplica la malla).")]
        [Min(0.01f)] public float ChunkScale = 1f;

        [Tooltip("Tamaño inicial del polvo (m); crece con la edad.")]
        [Min(0.01f)] public float DustScale = 0.6f;

        [Tooltip("Altura del centro de un trozo apoyado sobre el piso (el plano de colisión sube esto).")]
        [Min(0f)] public float RestOffset = 0.08f;

        /// <summary>Vida mínima del polvo (s), ordenada y nunca menor que 0,1.</summary>
        public float DustLifeMin => Mathf.Max(0.1f, Mathf.Min(DustLife.x, DustLife.y));

        /// <summary>Vida máxima del polvo (s): la edad de la ráfaga se mide contra ésta.</summary>
        public float DustLifeMax => Mathf.Max(0.1f, Mathf.Max(DustLife.x, DustLife.y));
    }
}
