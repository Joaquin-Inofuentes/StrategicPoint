// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="CombustionMirrorModel"/> como asset (el fuego del juego (reemplaza a CombustionModel)). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "CombustionMirrorSettings", menuName = "VFXFinal/Gameplay/Juego/Espejo de fuego")]
    public sealed class CombustionMirrorSettingsAsset : ScriptableObject
    {
        public CombustionMirrorSettings Settings = CombustionMirrorSettings.CreateDefault();
    }
}
