// VFXFinal · WP-25 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Convivencia del intercambio de materiales con <c>TransparenciaDeOclusores</c> (S01, N-6). El juego, cuando un
    /// renderer empieza a tapar a un soldado, guarda sus <c>sharedMaterials</c> de ese momento como "originales", pone
    /// copias transparentes (<c>nombre + " (transparente)"</c>) y, al dejar de tapar, vuelve a poner lo que guardó. Reglas:
    /// <list type="number">
    /// <item>Nunca escribir mientras el renderer muestra copias del juego (<see cref="OcclusionSwapAction.Defer"/>): la
    /// escritura cortaría el fundido y el juego después pisaría con lo que guardó.</item>
    /// <item>Si se quiere el efecto y están los originales, aplicar; si ya están los nuestros (también cuando el juego los
    /// guardó y los devolvió), nada.</item>
    /// <item>Si no se quiere el efecto y están los nuestros, restaurar (esto cubre el caso en que el juego devolvió los
    /// nuestros después de que ya habíamos restaurado).</item>
    /// <item>Si hay otra cosa (otro sistema cambió el material), no se pelea.</item>
    /// </list>
    /// Además, un material nuestro sólo sirve si el juego puede fundirlo (<see cref="CanFadeUnderOcclusion"/>): si no,
    /// la pared con nuestro material dejaría de volverse transparente (regresión de juego).
    /// </summary>
    public static class OcclusionSwapPolicy
    {
        /// <summary>Sufijo que <c>TransparenciaDeOclusores.CopiaTransparente</c> pone a sus copias.</summary>
        public const string OcclusionCopySuffix = " (transparente)";

        /// <summary>true si el nombre es de una copia transparente del juego.</summary>
        public static bool IsOcclusionCopy(string materialName)
        {
            return materialName != null && materialName.EndsWith(OcclusionCopySuffix, StringComparison.Ordinal);
        }

        /// <summary>La acción para un renderer.</summary>
        public static OcclusionSwapAction Decide(in RendererMaterialState state, bool wantSwapped)
        {
            if (state.ShowsOcclusionCopies)
            {
                return OcclusionSwapAction.Defer;
            }

            if (wantSwapped)
            {
                return state.ShowsOriginals && !state.ShowsOurs ? OcclusionSwapAction.Apply : OcclusionSwapAction.None;
            }

            return state.ShowsOurs ? OcclusionSwapAction.Restore : OcclusionSwapAction.None;
        }

        /// <summary>
        /// true si el juego puede volver transparente un material: necesita <c>_Surface</c> (grafo con "Allow Material
        /// Override") y un color con alfa (<c>_BaseColor</c> o <c>_Color</c>). Los grafos de Fase 1 no lo cumplen.
        /// </summary>
        public static bool CanFadeUnderOcclusion(Func<string, bool> hasProperty)
        {
            if (hasProperty == null)
            {
                return false;
            }

            return hasProperty("_Surface") && (hasProperty("_BaseColor") || hasProperty("_Color"));
        }
    }
}
