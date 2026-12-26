// VFXFinal · WP-P5 · contrato v2-SP
namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Elige el backend de entrada según lo que el proyecto compila (Active Input Handling de Player Settings):
    /// Input System si <c>ENABLE_INPUT_SYSTEM</c> (con "Both" también gana, porque es el moderno), Input Manager viejo si
    /// sólo <c>ENABLE_LEGACY_INPUT_MANAGER</c>, y una entrada vacía si no hay ninguno. StrategicPoint compila sólo el
    /// Input System (<c>activeInputHandler: 1</c>); Fase 1 en 2022.3.5f1 compilaba sólo el viejo (<c>0</c>).
    /// </summary>
    public static class ShowcaseInputSources
    {
        /// <summary>Nombre del backend que <see cref="Create"/> devuelve en esta compilación (sin crearlo).</summary>
        public const string AutoBackendName =
#if ENABLE_INPUT_SYSTEM
            "InputSystem";
#elif ENABLE_LEGACY_INPUT_MANAGER
            "Legacy";
#else
            "None";
#endif

        /// <summary>Crea la fuente de entrada del backend disponible.</summary>
        public static IShowcaseInputSource Create()
        {
#if ENABLE_INPUT_SYSTEM
            return new InputSystemInputSource();
#elif ENABLE_LEGACY_INPUT_MANAGER
            return new LegacyInputSource();
#else
            return new NullInputSource();
#endif
        }
    }
}
