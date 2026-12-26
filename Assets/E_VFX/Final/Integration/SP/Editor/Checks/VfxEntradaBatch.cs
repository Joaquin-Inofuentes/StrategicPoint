// VFXFinal · Integrador G5 · contrato v2-SP
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// En batchmode no hay teclado ni mouse y <c>PlayerInputDriver.Update</c> sale enseguida: la cámara no sigue al
    /// jugador (queda dentro de una copa de árbol) y el juego no atiende nada. Durante una pasada de checks se agregan
    /// dispositivos virtuales sin ninguna tecla apretada, que es lo que tiene un jugador con las manos quietas.
    /// Fuera de batchmode o sin pasada en curso no hace nada.
    /// </summary>
    public static class VfxEntradaBatch
    {
        [InitializeOnLoadMethod]
        private static void Enganchar()
        {
            EditorApplication.playModeStateChanged -= AlCambiarDeModo;
            EditorApplication.playModeStateChanged += AlCambiarDeModo;
        }

        private static void AlCambiarDeModo(PlayModeStateChange cambio)
        {
            if (cambio != PlayModeStateChange.EnteredPlayMode || !Application.isBatchMode) return;
            if (string.IsNullOrEmpty(VfxPreparadorDeModo.ProximoCheck())) return;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>("VfxBatchKb").MakeCurrent();
            if (Mouse.current == null) InputSystem.AddDevice<Mouse>("VfxBatchMouse").MakeCurrent();
        }
    }
}
