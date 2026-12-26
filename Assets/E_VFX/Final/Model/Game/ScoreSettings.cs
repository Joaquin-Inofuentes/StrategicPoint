// VFXFinal · WP-11 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Game
{
    /// <summary>
    /// Ajustes de <see cref="ScoreModel"/> (puntaje sólo para mostrar). Un campo en 0 o negativo se reemplaza por su
    /// valor por defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct ScoreSettings
    {
        public const int DefaultKillPoints = 100;
        public const int DefaultHeadshotBonus = 50;
        public const int DefaultObjectivePoints = 250;

        [Tooltip("Puntos por baja cuando KillConfirmed llega sin puntos.")]
        [Min(1)]
        public int KillPoints;

        [Tooltip("Extra por tiro a la cabeza cuando KillConfirmed llega sin puntos.")]
        [Min(1)]
        public int HeadshotBonus;

        [Tooltip("Puntos por objetivo cumplido.")]
        [Min(1)]
        public int ObjectivePoints;

        [Tooltip("true = el reinicio fuerte (partida restaurada, salto de fase) vuelve el puntaje a 0.")]
        public bool ResetOnResync;

        /// <summary>100 por baja, +50 cabeza, 250 por objetivo; el puntaje sobrevive al reinicio.</summary>
        public static ScoreSettings CreateDefault()
        {
            return new ScoreSettings
            {
                KillPoints = DefaultKillPoints,
                HeadshotBonus = DefaultHeadshotBonus,
                ObjectivePoints = DefaultObjectivePoints,
                ResetOnResync = false,
            };
        }

        /// <summary>Copia con los campos en 0 o negativos reemplazados por el valor por defecto.</summary>
        public ScoreSettings Resolved()
        {
            ScoreSettings result = this;
            result.KillPoints = KillPoints > 0 ? KillPoints : DefaultKillPoints;
            result.HeadshotBonus = HeadshotBonus > 0 ? HeadshotBonus : DefaultHeadshotBonus;
            result.ObjectivePoints = ObjectivePoints > 0 ? ObjectivePoints : DefaultObjectivePoints;
            return result;
        }
    }
}
