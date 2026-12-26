// VFXFinal · WP-12 · contrato v1 · campos del catálogo v2: WP-10 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Catalog
{
    /// <summary>
    /// Lugar de la estación en la grilla del showcase (plan, 8.1). <see cref="Span"/> es la cantidad de columnas que
    /// ocupa: 1 por defecto, 2 para la arena doble de EX-02.
    /// </summary>
    [Serializable]
    public struct StationLayout
    {
        public int Row, Column;
        public StationKind Kind;
        public bool Interactive;

        /// <summary>Columnas que ocupa la estación. Un valor 0 (dato anterior al agregado) se lee como 1.</summary>
        public int Span;

        /// <summary>Columnas que ocupa de verdad: <see cref="Span"/>, o 1 si no está fijado.</summary>
        public int EffectiveSpan => Span < 1 ? 1 : Span;
    }

    /// <summary>Umbrales de las capturas del efecto (fracción de píxeles que deben cambiar, de 0 a 1).</summary>
    [Serializable]
    public struct CaptureThresholds
    {
        public float MinChangedVsNeutral, MinChangedOverTime;
    }

    /// <summary>
    /// Un efecto del catálogo. Lo genera el editor desde su seed (<c>Seeds/&lt;Código&gt;_&lt;Slug&gt;.effect.json</c>,
    /// o <c>Seeds/Logros/</c> para los de logro); la ficha se arma sólo con estos datos. Los tres últimos campos son del
    /// catálogo v2 (contrato v2-SP): un asset viejo los trae en cero y se leen como esquema 1 sin datos de juego.
    /// </summary>
    public sealed class EffectDefinition : ScriptableObject
    {
        public string Code, Slug, DisplayName, Description;
        public int Number;
        public EffectCategory Category;
        public EffectMethod Method;
        public DynamicDriver Driver;
        public bool Titular;
        public float LoopSeconds, CaptureAtSeconds;
        public ConsignaChecks Declared;      // del seed
        public ConsignaChecks Measured;      // lo que midió el validador
        public string[] GraphPaths, Models, Composes, Listens;
        public StationLayout Station;
        public CaptureThresholds Capture;
        public bool Integrated;              // false = la estación muestra "PENDIENTE"

        // ---- catálogo v2 (WP-10 · contrato v2-SP)
        public int SchemaVersion;            // 1 o 2; 0 = asset anterior al v2 (se lee como 1)
        public EffectTuningDefaults Tuning;  // clase de control, aviso al apagar y estado inicial (seed de esquema 2)
        public GameUsage Game;               // señal del juego y escenas (seed de esquema 2)

        /// <summary>Versión del seed de origen: <see cref="SchemaVersion"/>, o 1 si el asset es anterior al v2.</summary>
        public int EffectiveSchemaVersion => SchemaVersion < 1 ? 1 : SchemaVersion;
    }
}
