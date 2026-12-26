// VFXFinal · WP-13 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Modos de los checks de misión (WP-18). Los escribe <c>VfxPreparadorDeModo</c> en <c>SessionState</c> al entrar a
    /// Play desde <c>ChecksBugs065.CorrerLista</c> y los borra al volver al editor, así que un Play a mano no los ve.
    /// Fuera del editor no existen: todo vale "sin pedido". Sin estado propio: se lee cada vez (pocas veces).
    /// </summary>
    public static class SpCheckSession
    {
        /// <summary>Clave de PED-W18-02: "apagada" = la integración se comporta como con <c>-vfxoff</c>.</summary>
        public const string IntegrationKey = "VFXF.Checks.Integracion";

        /// <summary>Clave de PED-W18-03: "todos" o "ninguno".</summary>
        public const string EffectsKey = "VFXF.Checks.Efectos";

        /// <summary>true si un check pidió la integración apagada (Bug850b).</summary>
        public static bool IntegrationOff
        {
            get
            {
#if UNITY_EDITOR
                return string.Equals(UnityEditor.SessionState.GetString(IntegrationKey, string.Empty), "apagada",
                    System.StringComparison.OrdinalIgnoreCase);
#else
                return false;
#endif
            }
        }

        /// <summary>Modo de efectos que pidió un check.</summary>
        public static SpCheckEffectsMode EffectsMode
        {
            get
            {
#if UNITY_EDITOR
                return ParseEffectsMode(UnityEditor.SessionState.GetString(EffectsKey, string.Empty));
#else
                return SpCheckEffectsMode.Player;
#endif
            }
        }

        /// <summary>"todos" → All, "ninguno" → None, cualquier otra cosa → Player. Puro (pruebas).</summary>
        public static SpCheckEffectsMode ParseEffectsMode(string value)
        {
            if (string.Equals(value, "todos", System.StringComparison.OrdinalIgnoreCase))
            {
                return SpCheckEffectsMode.All;
            }

            if (string.Equals(value, "ninguno", System.StringComparison.OrdinalIgnoreCase))
            {
                return SpCheckEffectsMode.None;
            }

            return SpCheckEffectsMode.Player;
        }
    }
}
