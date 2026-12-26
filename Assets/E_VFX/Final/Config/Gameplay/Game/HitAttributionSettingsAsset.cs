// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="HitAttributionModel"/> como asset (golpes y bajas del jugador (LG-01 a LG-03)). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "HitAttributionSettings", menuName = "VFXFinal/Gameplay/Juego/Atribución de golpes")]
    public sealed class HitAttributionSettingsAsset : ScriptableObject
    {
        public HitAttributionSettings Settings = HitAttributionSettings.CreateDefault();
    }
}
