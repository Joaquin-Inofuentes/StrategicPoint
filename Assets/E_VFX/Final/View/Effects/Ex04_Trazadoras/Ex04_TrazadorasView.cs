// VFXFinal · A9 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// EX-04 · Estela de trazadoras. Por cada <see cref="TracerCue"/> alquila un <see cref="TracerStreakView"/> del
    /// pool del ámbito (precalentar 16, máximo 32, descartar la nueva) en el origen, mirando al fin, y lo lanza. Cues:
    /// <see cref="TracerCue"/>, <see cref="ResetCue"/>. Al reiniciar devuelve todos los trazos alquilados.
    /// Es una vista de cue posicional: no tiene objetivos y se reutiliza por prefab
    /// (<c>Prefabs/Views/Ex04_TrazadorasView.prefab</c>).
    /// </summary>
    public sealed class Ex04_TrazadorasView : CueViewBehaviour
    {
        [Tooltip("Parámetros de la vista (pool, largo máximo, recogida de la cola, ancho).")]
        [SerializeField]
        private Ex04_TrazadorasViewConfig config;

        [Tooltip("Prefab del trazo (Prefabs/Views/Ex04_Trazadoras_Trazo.prefab).")]
        [SerializeField]
        private TracerStreakView streakPrefab;

        private readonly List<TracerStreakView> _active = new List<TracerStreakView>();
        private bool _missingReported;

        /// <summary>Config y prefab del trazo (para builders y tests; rige desde el próximo Bind).</summary>
        public void Configure(Ex04_TrazadorasViewConfig viewConfig, TracerStreakView prefab)
        {
            config = viewConfig;
            streakPrefab = prefab;
        }

        public Ex04_TrazadorasViewConfig Config => config;

        public TracerStreakView StreakPrefab => streakPrefab;

        /// <summary>Trazos lanzados desde el último enlace.</summary>
        public int LaunchedCount { get; private set; }

        /// <summary>Trazos descartados por el tope del pool desde el último enlace.</summary>
        public int DroppedCount { get; private set; }

        /// <summary>Trazos vivos ahora (vuelan o recogen la cola).</summary>
        public int ActiveCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _active.Count; i++)
                {
                    if (_active[i] != null && _active[i].IsRunning)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Color del trazo según su origen (lo pone la integración con el juego); null = el del material.</summary>
        public static System.Func<Vector3, Color?> ColorPorOrigen;

        protected override void OnBind()
        {
            LaunchedCount = 0;
            DroppedCount = 0;
            _missingReported = false;
            _active.Clear();
            if (config != null && streakPrefab != null && Context.Pools != null)
            {
                Context.Pools.Prewarm(streakPrefab, config.Pool);
            }

            Listen<TracerCue>(OnTracer);
        }

        protected override void OnReset()
        {
            ReturnAll();
        }

        protected override void OnUnbind()
        {
            ReturnAll();
        }

        private void OnTracer(in TracerCue cue)
        {
            if (config == null || streakPrefab == null || Context.Pools == null)
            {
                if (!_missingReported)
                {
                    _missingReported = true;
                    Context.Log.Warn("Ex04_TrazadorasView '" + name + "': falta config, prefab del trazo o pools; no se dibuja.");
                }

                return;
            }

            Vector3 delta = cue.End - cue.Origin;
            float distance = delta.magnitude;
            if (!(distance >= config.MinVisibleLength) || !(cue.Speed > 0f))
            {
                return;
            }

            PruneFinished();
            Quaternion rotation = Quaternion.LookRotation(delta / distance, Vector3.up);
            TracerStreakView streak = Context.Pools.Rent(streakPrefab, cue.Origin, rotation, config.Pool);
            if (streak == null)
            {
                DroppedCount++;   // tope lleno con DropNew: la nueva no se dibuja
                return;
            }

            float seed = Context.Random != null ? Context.Random.Value01() * config.SeedRange : 0f;
            streak.Tint(ColorPorOrigen?.Invoke(cue.Origin));
            streak.Launch(cue.Origin, cue.End, cue.Speed, seed, config);
            _active.Add(streak);
            LaunchedCount++;
        }

        private void PruneFinished()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i] == null || _active[i].IsFinished)
                {
                    _active.RemoveAt(i);
                }
            }
        }

        private void ReturnAll()
        {
            // En OnUnbind el contexto sigue disponible (IsBound ya es false): se devuelve por el pool igual.
            IViewPools pools = Context.Pools;
            for (int i = 0; i < _active.Count; i++)
            {
                TracerStreakView streak = _active[i];
                if (streak == null)
                {
                    continue;
                }

                if (pools != null)
                {
                    pools.Return(streak);
                }
                else
                {
                    streak.OnReturn();
                }
            }

            _active.Clear();
        }
    }
}
