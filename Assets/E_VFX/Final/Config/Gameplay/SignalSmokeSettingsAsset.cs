// VFXFinal · WP-13A · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>
    /// Ajustes de <see cref="SignalSmokeModel"/> como asset. Bengalas de humo de señal (SignalSmokeModel). El instalador lo referencia; si no hay asset, el
    /// instalador usa los ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "SignalSmokeSettings", menuName = "VFXFinal/Gameplay/SignalSmoke")]
    public sealed class SignalSmokeSettingsAsset : ScriptableObject
    {
        public SignalSmokeSettings Settings = SignalSmokeSettings.CreateDefault();
    }
}
