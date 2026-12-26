// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="ExplosionMirrorModel"/> como asset (las explosiones del juego (reemplaza a ExplosionModel)). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "ExplosionMirrorSettings", menuName = "VFXFinal/Gameplay/Juego/Espejo de explosiones")]
    public sealed class ExplosionMirrorSettingsAsset : ScriptableObject
    {
        public ExplosionMirrorSettings Settings = ExplosionMirrorSettings.CreateDefault();
    }
}
