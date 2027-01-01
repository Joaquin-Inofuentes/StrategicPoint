using UnityEngine;

namespace SP.Core
{
    // Unico lugar que pide o suelta la pantalla completa. En el navegador lo hace la pagina (PantallaCompleta.jslib).
    public static class PantallaCompleta
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SP_PantallaPoner(int si);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int SP_PantallaActiva();
        public static bool Activa => SP_PantallaActiva() == 1;
        public static void Pedir() => SP_PantallaPoner(1);
        // En el navegador la resolucion la da el tamano de la pagina.
        public static void Poner(int ancho, int alto, bool completa) => SP_PantallaPoner(completa ? 1 : 0);
#else
        public static bool Activa => Screen.fullScreen;
        public static void Pedir() => Screen.fullScreen = true;
        public static void Poner(int ancho, int alto, bool completa) => Screen.SetResolution(ancho, alto, completa ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
#endif
    }
}
