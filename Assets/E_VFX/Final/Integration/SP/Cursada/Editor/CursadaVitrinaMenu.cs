// VFXFinal · cursada dentro del juego (G-D) · apagado de los efectos en el escenario para una sesión del Editor
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Cursada.Editor
{
    /// <summary>
    /// Los efectos de cursada van siempre en <c>SC_Operacion</c> (<see cref="SpCursadaEnContexto"/>); este menú los quita en
    /// esta sesión del Editor, desde el próximo Play (por ejemplo para medir rendimiento sin ellos). En el ejecutable, el
    /// argumento <c>-vfxsincursada</c>.
    /// </summary>
    public static class CursadaVitrinaMenu
    {
        private const string Item = "VFXFinal/Cursada/Sin efectos de escenario en la Operación";

        [MenuItem(Item, false, 120)]
        private static void Toggle()
        {
            bool off = !SessionState.GetBool(SpCursadaEnContexto.SessionKey, false);
            SessionState.SetBool(SpCursadaEnContexto.SessionKey, off);
            Debug.Log("[VFXFinal] Efectos de cursada en el escenario: " + (off ? "apagados (desde el próximo Play)" : "encendidos"));
        }

        [MenuItem(Item, true)]
        private static bool ToggleIsValid()
        {
            Menu.SetChecked(Item, SessionState.GetBool(SpCursadaEnContexto.SessionKey, false));
            return true;
        }
    }
}
