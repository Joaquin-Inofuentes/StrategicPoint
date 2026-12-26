// VFXFinal · A2 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de <see cref="ShEl03_DisolucionController"/>. Para valores iniciales usar <see cref="CreateDefault"/>.
    /// </summary>
    [Serializable]
    public struct ShEl03_DisolucionControllerSettings
    {
        public const float DefaultFallbackSeconds = 3f;

        [Tooltip("true: la disolución avanza en la dirección horizontal de la muerte; false: siempre desde arriba.")]
        public bool UseDeathDirection;

        [Tooltip("Duración a publicar si el estado llega sin segundos.")]
        [Min(0.01f)]
        public float FallbackSeconds;

        public static ShEl03_DisolucionControllerSettings CreateDefault()
        {
            return new ShEl03_DisolucionControllerSettings
            {
                UseDeathDirection = false,
                FallbackSeconds = DefaultFallbackSeconds,
            };
        }

        /// <summary>Copia con los valores no válidos reemplazados por los de defecto.</summary>
        public ShEl03_DisolucionControllerSettings Resolved()
        {
            ShEl03_DisolucionControllerSettings result = this;
            if (!(result.FallbackSeconds > 0f) || float.IsInfinity(result.FallbackSeconds))
            {
                result.FallbackSeconds = DefaultFallbackSeconds;
            }

            return result;
        }
    }

    /// <summary>
    /// SH-EL-03 (ficha 11): traduce el ciclo de vida del soldado a la disolución del cuerpo. Sólo el estado
    /// <see cref="SoldierState.Dissolving"/> produce un <see cref="DissolveCue"/>, con la duración del estado y una
    /// dirección: hacia arriba (por defecto; la cabeza se deshace primero) o la horizontal de la muerte. No guarda estado.
    /// </summary>
    public sealed class ShEl03_DisolucionController : ControllerBase
    {
        private readonly ShEl03_DisolucionControllerSettings _settings;

        public ShEl03_DisolucionController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            ShEl03_DisolucionControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<SoldierStateChanged>(OnStateChanged);
        }

        /// <summary>Ajustes efectivos.</summary>
        public ShEl03_DisolucionControllerSettings Settings => _settings;

        /// <summary>Dirección de disolución (mundo, unitaria) para una muerte en <paramref name="deathDirection"/>.</summary>
        public static Vector3 DirectionFor(Vector3 deathDirection, bool useDeathDirection)
        {
            if (!useDeathDirection)
            {
                return Vector3.up;
            }

            var horizontal = new Vector3(deathDirection.x, 0f, deathDirection.z);
            return horizontal.sqrMagnitude > 1e-6f ? horizontal.normalized : Vector3.up;
        }

        private void OnStateChanged(in SoldierStateChanged fact)
        {
            if (fact.State != SoldierState.Dissolving || fact.Id.IsNone)
            {
                return;
            }

            float seconds = fact.StateSeconds > 0f && !float.IsInfinity(fact.StateSeconds) ? fact.StateSeconds : _settings.FallbackSeconds;
            Cues.Publish(new DissolveCue(fact.Id, seconds, DirectionFor(fact.Direction, _settings.UseDeathDirection), false));
        }
    }
}
