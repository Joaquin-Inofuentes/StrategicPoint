// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="ScoreModel"/> como asset (el puntaje para mostrar (P1)). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "ScoreSettings", menuName = "VFXFinal/Gameplay/Juego/Puntaje")]
    public sealed class ScoreSettingsAsset : ScriptableObject
    {
        public ScoreSettings Settings = ScoreSettings.CreateDefault();
    }
}
