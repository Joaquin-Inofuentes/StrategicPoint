// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="ObjectiveMirrorModel"/> como asset (objetivos y misiones del guion del juego). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "ObjectiveMirrorSettings", menuName = "VFXFinal/Gameplay/Juego/Espejo de objetivos")]
    public sealed class ObjectiveMirrorSettingsAsset : ScriptableObject
    {
        public ObjectiveMirrorSettings Settings = ObjectiveMirrorSettings.CreateDefault();
    }
}
