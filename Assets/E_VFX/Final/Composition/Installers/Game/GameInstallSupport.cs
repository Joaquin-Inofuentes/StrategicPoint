// VFXFinal · WP-11 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Ayudas sin estado de los instaladores del juego. No construye modelos (la regla I-10 sólo mira a los
    /// instaladores).
    /// </summary>
    public static class GameInstallSupport
    {
        /// <summary>
        /// Marca las claves de los simuladores de Fase 1 que reemplaza un espejo, para que un simulador que venga
        /// después en la lista no se instale (un hecho, un dueño). Si una clave ya estaba marcada, el simulador se
        /// instaló antes: lo avisa como error en el registro del ámbito.
        /// </summary>
        public static void ClaimSimulatorKeys(IInstallContext context, string owner, params string[] simulatorKeys)
        {
            if (context == null || simulatorKeys == null)
            {
                return;
            }

            foreach (string key in simulatorKeys)
            {
                if (!string.IsNullOrEmpty(key) && !context.TryMarkInstalled(key) && context.Log != null)
                {
                    context.Log.Error("[VFXFinal] " + owner + ": el simulador '" + key
                        + "' ya estaba instalado en este ámbito; sus hechos tendrían dos dueños (regla I-10).");
                }
            }
        }

        /// <summary>El puerto si está registrado; null si falta (<see cref="IInstallContext.Port{T}"/> lanza).</summary>
        public static T OptionalPort<T>(IInstallContext context) where T : class
        {
            if (context == null)
            {
                return null;
            }

            try
            {
                return context.Port<T>();
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }
    }
}
