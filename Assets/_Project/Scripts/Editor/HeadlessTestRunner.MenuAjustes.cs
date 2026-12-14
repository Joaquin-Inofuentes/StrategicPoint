using UnityEngine;

namespace SP.EditorTools
{
    // PM2: el menu principal usa EXACTAMENTE el mismo panel de Configuraciones que la pausa (SettingsPanel + ControlsPanel + RebindPanel, con el
    // mismo PauseController). Se arma con el mismo codigo (BuildPauseUI) y se descarta solo el PausePanel: en el menu Esc nunca pausa nada.
    public static partial class HeadlessTestRunner
    {
        public static void BuildPauseUIParaMenu(Transform canvasParent)
        {
            // BuildPauseUI conecta estas referencias estaticas de la ultima escena de juego armada: en el menu no existen.
            hudScalerRef = null; aimUiRef = null;
            BuildPauseUI(canvasParent);
            var pc = canvasParent.Find("PauseController");
            if (pc == null) return;
            var pausa = pc.Find("PausePanel");
            if (pausa != null) Object.DestroyImmediate(pausa.gameObject);
            pauseControllerRef = null;
        }
    }
}
