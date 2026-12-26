// VFXFinal · WP-18 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// <c>FindObjectsByType</c> compatible con 2022.3 y Unity 6: en 2022.3 sólo existe la sobrecarga con
    /// <c>FindObjectsSortMode</c>; en Unity 6 reciente esa sobrecarga está obsoleta y se usa la que no ordena.
    /// Sólo para checks del Editor (no se usa en el juego).
    /// </summary>
    public static class VfxBuscar
    {
        public static T[] Todos<T>(bool inactivos) where T : Object
        {
#if UNITY_6000_5_OR_NEWER
            return Object.FindObjectsByType<T>(inactivos ? FindObjectsInactive.Include : FindObjectsInactive.Exclude);
#else
            return Object.FindObjectsByType<T>(inactivos ? FindObjectsInactive.Include : FindObjectsInactive.Exclude, FindObjectsSortMode.None);
#endif
        }
    }
}
