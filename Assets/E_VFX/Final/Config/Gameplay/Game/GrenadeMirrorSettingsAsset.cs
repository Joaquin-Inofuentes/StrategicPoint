// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="GrenadeMirrorModel"/> como asset (las granadas de mano del juego (reemplaza a GrenadeModel)). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "GrenadeMirrorSettings", menuName = "VFXFinal/Gameplay/Juego/Espejo de granadas")]
    public sealed class GrenadeMirrorSettingsAsset : ScriptableObject
    {
        public GrenadeMirrorSettings Settings = GrenadeMirrorSettings.CreateDefault();
    }
}
