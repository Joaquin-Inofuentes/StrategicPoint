// VFXFinal · cursada dentro del juego (G-D) · apagado de los puestos para una sesión del Editor
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Cursada.Editor
{
    /// <summary>
    /// Los puestos de cursada van siempre en <c>SC_Operacion</c> (<see cref="SpCursadaShowcase"/>); este menú los quita en
    /// esta sesión del Editor, desde el próximo Play (por ejemplo para medir rendimiento sin ellos). En el ejecutable, el
    /// argumento <c>-vfxsincursada</c>.
    /// </summary>
    public static class CursadaVitrinaMenu
    {
        private const string Item = "VFXFinal/Cursada/Sin puestos en la Operación";

        [MenuItem(Item, false, 120)]
        private static void Toggle()
        {
            bool off = !SessionState.GetBool(SpCursadaShowcase.SessionKey, false);
            SessionState.SetBool(SpCursadaShowcase.SessionKey, off);
            Debug.Log("[VFXFinal] Puestos de cursada: " + (off ? "apagados (desde el próximo Play)" : "encendidos"));
        }

        [MenuItem(Item, true)]
        private static bool ToggleIsValid()
        {
            Menu.SetChecked(Item, SessionState.GetBool(SpCursadaShowcase.SessionKey, false));
            return true;
        }
    }
}
