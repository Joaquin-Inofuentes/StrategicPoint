// VFXFinal · Integrador G4 · las corridas en batchmode no suenan
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Pedido del usuario (25/12): trabajar en silencio. En <c>-batchmode</c> (todas las corridas de Unity del Integrador)
    /// silencia el Editor y deja el volumen del oyente en 0 en cada vuelta, también en Play. No toca escenas, ajustes del
    /// jugador ni el Editor abierto a mano.
    /// </summary>
    internal static class VfxSilencio
    {
        [InitializeOnLoadMethod]
        private static void Instalar()
        {
            if (!Application.isBatchMode || !string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("SP_VIDEO")))   // el grabador de video necesita el sonido
            {
                return;
            }

            Silenciar();
            EditorApplication.update -= Silenciar;
            EditorApplication.update += Silenciar;
        }

        private static void Silenciar()
        {
            EditorUtility.audioMasterMute = true;
            AudioListener.volume = 0f;
        }
    }
}
