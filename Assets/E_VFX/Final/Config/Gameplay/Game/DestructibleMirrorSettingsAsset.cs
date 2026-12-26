// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="DestructibleMirrorModel"/> como asset (los destruibles del juego (reemplaza a DestructibleModel)). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "DestructibleMirrorSettings", menuName = "VFXFinal/Gameplay/Juego/Espejo de destruibles")]
    public sealed class DestructibleMirrorSettingsAsset : ScriptableObject
    {
        public DestructibleMirrorSettings Settings = DestructibleMirrorSettings.CreateDefault();
    }
}
