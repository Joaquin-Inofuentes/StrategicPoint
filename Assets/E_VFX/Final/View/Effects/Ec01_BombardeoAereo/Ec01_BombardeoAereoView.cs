// VFXFinal · A8 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Vista de conjunto de EC-01: lo único que el bombardeo dibuja con piezas propias. El resto (bengala, explosión,
    /// shock, atmósfera, escombros, cráteres, calor, vegetación, muros, sacudida) lo dibujan las vistas de los atómicos
    /// y la <c>CameraShakeView</c> compartida, cada una con sus cues.
    /// <list type="bullet">
    /// <item><see cref="GroundMarkerCue"/> activo: alquila una <see cref="GroundMarkerView"/> en el punto de impacto
    /// (radio y segundos del cue); inactivo: la retira (se apaga sola y el pool la devuelve).</item>
    /// <item><see cref="ShellWhistleCue"/>: anota el impacto; <c>StreakSeconds</c> antes alquila una
    /// <see cref="ShellStreakView"/> que cae desde lo alto y llega en el momento previsto.</item>
    /// <item><c>OnReset</c>: devuelve todo lo alquilado y olvida lo pendiente (al final del loop no queda ninguna marca).</item>
    /// </list>
    /// El tiempo sale de <c>Context.Clock</c>; los pools, de <c>Context.Pools</c>.
    /// </summary>
    public sealed class Ec01_BombardeoAereoView : CueViewBehaviour
    {
        [SerializeField] private Ec01_BombardeoAereoViewConfig config;
        [SerializeField] private GroundMarkerView markerPrefab;
        [SerializeField] private ShellStreakView streakPrefab;

        private readonly Dictionary<int, GroundMarkerView> _activeMarkers = new Dictionary<int, GroundMarkerView>();
        private readonly List<GroundMarkerView> _rentedMarkers = new List<GroundMarkerView>();
        private readonly List<ShellStreakView> _rentedStreaks = new List<ShellStreakView>();
        private readonly List<PendingStreak> _pendingStreaks = new List<PendingStreak>();

        /// <summary>Config asignada (para tests y builders).</summary>
        public Ec01_BombardeoAereoViewConfig Config => config;

        /// <summary>Marcas encendidas ahora (sin contar las que se están apagando).</summary>
        public int ActiveMarkers => _activeMarkers.Count;

        /// <summary>Proyectiles anotados que todavía no empezaron a caer.</summary>
        public int PendingStreaks => _pendingStreaks.Count;

        /// <summary>Proyectiles cayendo ahora.</summary>
        public int FlyingStreaks
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _rentedStreaks.Count; i++)
                {
                    if (_rentedStreaks[i] != null && _rentedStreaks[i].IsFlying)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>La marca encendida con ese id (null si no hay).</summary>
        public GroundMarkerView MarkerFor(int markerId)
        {
            return _activeMarkers.TryGetValue(markerId, out GroundMarkerView marker) ? marker : null;
        }

        /// <summary>Para builders y tests: config y prefabs de las piezas en pool.</summary>
        public void Configure(Ec01_BombardeoAereoViewConfig viewConfig, GroundMarkerView marker, ShellStreakView streak)
        {
            config = viewConfig;
            markerPrefab = marker;
            streakPrefab = streak;
        }

        protected override void OnBind()
        {
            _activeMarkers.Clear();
            _rentedMarkers.Clear();
            _rentedStreaks.Clear();
            _pendingStreaks.Clear();
            if (config == null || markerPrefab == null || streakPrefab == null)
            {
                Context.Log.Error(name + ": Ec01_BombardeoAereoView necesita config, prefab de marca y prefab de estela.");
                return;
            }

            if (Context.Pools != null)
            {
                Context.Pools.Prewarm(markerPrefab, config.MarkerPool);
                Context.Pools.Prewarm(streakPrefab, config.StreakPool);
            }

            Listen<GroundMarkerCue>(OnGroundMarker);
            Listen<ShellWhistleCue>(OnShellWhistle);
        }

        protected override void OnReset()
        {
            ReturnAll();
        }

        protected override void OnUnbind()
        {
            ReturnAll();
        }

        private void OnGroundMarker(in GroundMarkerCue cue)
        {
            if (cue.Active)
            {
                Show(in cue);
                return;
            }

            if (_activeMarkers.TryGetValue(cue.MarkerId, out GroundMarkerView marker))
            {
                _activeMarkers.Remove(cue.MarkerId);
                if (marker != null && marker.MarkerId == cue.MarkerId)
                {
                    marker.Retire();
                }
            }
        }

        private void Show(in GroundMarkerCue cue)
        {
            if (Context.Pools == null)
            {
                return;
            }

            if (!_activeMarkers.TryGetValue(cue.MarkerId, out GroundMarkerView marker) || marker == null || marker.MarkerId != cue.MarkerId)
            {
                marker = Context.Pools.Rent(markerPrefab, cue.Position + Vector3.up * config.MarkerLift, Quaternion.identity, config.MarkerPool);
                if (marker == null)
                {
                    return;
                }

                if (!_rentedMarkers.Contains(marker))
                {
                    _rentedMarkers.Add(marker);
                }

                _activeMarkers[cue.MarkerId] = marker;
            }

            marker.Show(cue.MarkerId, cue.Radius, cue.SecondsToImpact, config.MarkerColor, config.MarkerFadeOutSeconds);
        }

        private void OnShellWhistle(in ShellWhistleCue cue)
        {
            float seconds = cue.SecondsToImpact > 0f ? cue.SecondsToImpact : 0f;
            _pendingStreaks.Add(new PendingStreak(cue.ImpactPoint, Context.Clock.Time + seconds));
        }

        /// <summary>
        /// Lanza los proyectiles que ya entran en su último tramo y avanza las piezas alquiladas (marcas y proyectiles)
        /// con el reloj del ámbito. Lo llama Update; público para tests. Es idempotente dentro de un mismo instante.
        /// </summary>
        public void Step()
        {
            if (!IsBound || config == null || streakPrefab == null || Context.Pools == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            for (int i = _pendingStreaks.Count - 1; i >= 0; i--)
            {
                PendingStreak pending = _pendingStreaks[i];
                float start = pending.ImpactTime - config.StreakSeconds;
                if (now < start)
                {
                    continue;
                }

                _pendingStreaks.RemoveAt(i);
                if (now >= pending.ImpactTime)
                {
                    continue;   // ya cayó (un salto grande del reloj): no tiene sentido dibujarlo
                }

                Vector3 from = pending.ImpactPoint + config.StreakOrigin;
                ShellStreakView streak = Context.Pools.Rent(streakPrefab, from, Quaternion.identity, config.StreakPool);
                if (streak == null)
                {
                    continue;
                }

                if (!_rentedStreaks.Contains(streak))
                {
                    _rentedStreaks.Add(streak);
                }

                streak.Launch(from, pending.ImpactPoint, start, pending.ImpactTime, config.StreakStretch);
            }

            for (int i = 0; i < _rentedMarkers.Count; i++)
            {
                if (_rentedMarkers[i] != null)
                {
                    _rentedMarkers[i].Step();
                }
            }

            for (int i = 0; i < _rentedStreaks.Count; i++)
            {
                if (_rentedStreaks[i] != null)
                {
                    _rentedStreaks[i].Step();
                }
            }

            Prune();
        }

        private void Update()
        {
            Step();
        }

        /// <summary>Olvida las piezas que el pool ya devolvió (terminadas).</summary>
        private void Prune()
        {
            for (int i = _rentedMarkers.Count - 1; i >= 0; i--)
            {
                GroundMarkerView marker = _rentedMarkers[i];
                if (marker == null || (marker.IsFinished && marker.MarkerId < 0))
                {
                    _rentedMarkers.RemoveAt(i);
                }
            }

            for (int i = _rentedStreaks.Count - 1; i >= 0; i--)
            {
                ShellStreakView streak = _rentedStreaks[i];
                if (streak == null || (streak.IsFinished && !streak.gameObject.activeSelf))
                {
                    _rentedStreaks.RemoveAt(i);
                }
            }
        }

        private void ReturnAll()
        {
            IViewPools pools = Context.Pools;   // en OnUnbind el contexto sigue vigente hasta que termina
            if (pools != null)
            {
                for (int i = 0; i < _rentedMarkers.Count; i++)
                {
                    GroundMarkerView marker = _rentedMarkers[i];
                    if (marker != null && marker.gameObject.activeSelf)
                    {
                        pools.Return(marker);
                    }
                }

                for (int i = 0; i < _rentedStreaks.Count; i++)
                {
                    ShellStreakView streak = _rentedStreaks[i];
                    if (streak != null && streak.gameObject.activeSelf)
                    {
                        pools.Return(streak);
                    }
                }
            }

            _activeMarkers.Clear();
            _rentedMarkers.Clear();
            _rentedStreaks.Clear();
            _pendingStreaks.Clear();
        }

        private readonly struct PendingStreak
        {
            public readonly Vector3 ImpactPoint;
            public readonly float ImpactTime;

            public PendingStreak(Vector3 impactPoint, float impactTime)
            {
                ImpactPoint = impactPoint;
                ImpactTime = impactTime;
            }
        }
    }
}
