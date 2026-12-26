// VFXFinal · A7 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// PS-03 · Fuego y chispas: vista de conjunto, autónoma y posicional (la reutilizan EX-02 y EC-02 por prefab,
    /// <c>Prefabs/Views/Ps03_FuegoChispasView.prefab</c>). Por cada <see cref="FireFxCue"/> activo alquila un
    /// <see cref="FireEmitterView"/> del pool en la posición del cue y lo sigue por <c>FireId</c>; con el cue inactivo
    /// lo apaga (deja de emitir y el pool lo devuelve cuando no quedan partículas).
    /// <list type="bullet">
    /// <item>Tope de emisores (<c>Pool.Max</c>, 12): si está lleno y llega un fuego más intenso que el más débil, toma
    /// su emisor (los apagados primero, <see cref="FireEmitterSelection"/>); si no, el cue se descarta.</item>
    /// <item><see cref="WindCue"/>: dirección por fuerza, a todos los emisores (Velocity over Lifetime).</item>
    /// <item><see cref="ResetCue"/> y Unbind: devuelve todos los emisores al pool.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Ps03_FuegoChispasView : CueViewBehaviour
    {
        [SerializeField] private Ps03_FuegoChispasViewConfig config;
        [SerializeField] private FireEmitterView emitterPrefab;

        private readonly Dictionary<int, FireEmitterView> _byFire = new Dictionary<int, FireEmitterView>();
        private readonly List<FireEmitterView> _rented = new List<FireEmitterView>();
        private readonly List<float> _scores = new List<float>();
        private Vector3 _wind;
        private bool _missingReported;

        public Ps03_FuegoChispasViewConfig Config => config;

        public FireEmitterView EmitterPrefab => emitterPrefab;

        /// <summary>Fuegos encendidos (con emisor que todavía emite).</summary>
        public int ActiveFireCount => _byFire.Count;

        /// <summary>Emisores alquilados por esta vista (encendidos o apagándose).</summary>
        public int EmitterCount
        {
            get
            {
                Purge();
                return _rented.Count;
            }
        }

        /// <summary>Último viento recibido (dirección por fuerza).</summary>
        public Vector3 Wind => _wind;

        /// <summary>Para builders: config y prefab del emisor.</summary>
        public void Configure(Ps03_FuegoChispasViewConfig viewConfig, FireEmitterView emitter)
        {
            config = viewConfig;
            emitterPrefab = emitter;
        }

        /// <summary>Emisor que muestra el fuego <paramref name="fireId"/>, si sigue encendido.</summary>
        public bool TryGetEmitter(int fireId, out FireEmitterView emitter)
        {
            if (_byFire.TryGetValue(fireId, out emitter) && emitter != null && emitter.IsRented && emitter.FireId == fireId)
            {
                return true;
            }

            emitter = null;
            return false;
        }

        protected override void OnBind()
        {
            _wind = Vector3.zero;
            _missingReported = false;
            if (config != null && emitterPrefab != null && Context.Pools != null)
            {
                Context.Pools.Prewarm(emitterPrefab, config.Pool);
            }

            Listen<FireFxCue>(OnFire);
            Listen<WindCue>(OnWind);
        }

        protected override void OnReset()
        {
            ReturnAll();
            _wind = Vector3.zero;
        }

        protected override void OnUnbind()
        {
            ReturnAll();
        }

        private void OnFire(in FireFxCue cue)
        {
            if (!cue.Active)
            {
                if (TryGetEmitter(cue.FireId, out FireEmitterView burning))
                {
                    burning.Extinguish();
                }

                _byFire.Remove(cue.FireId);
                return;
            }

            if (TryGetEmitter(cue.FireId, out FireEmitterView existing) && existing.IsBurning)
            {
                existing.SetFire(cue.Radius, cue.Intensity01);
                return;
            }

            if (config == null || emitterPrefab == null || Context.Pools == null)
            {
                if (!_missingReported)
                {
                    _missingReported = true;
                    Context.Log.Warn("Ps03_FuegoChispasView '" + name + "': falta la config o el prefab del emisor; no se muestra el fuego.");
                }

                return;
            }

            Purge();
            int max = config.Pool.Max > 0 ? config.Pool.Max : 1;
            if (_rented.Count >= max && !MakeRoom(cue.Intensity01))
            {
                return;   // tope lleno y el fuego nuevo no le gana al más débil
            }

            FireEmitterView emitter = Context.Pools.Rent(emitterPrefab, cue.Position, Quaternion.identity, config.Pool);
            if (emitter == null)
            {
                return;
            }

            emitter.Ignite(cue.FireId, cue.Radius, cue.Intensity01, _wind);
            _rented.Add(emitter);
            _byFire[cue.FireId] = emitter;
        }

        private void OnWind(in WindCue cue)
        {
            _wind = cue.Direction * Mathf.Clamp01(cue.Strength01);
            Purge();
            for (int i = 0; i < _rented.Count; i++)
            {
                _rented[i].SetWind(_wind);
            }
        }

        /// <summary>Libera el emisor más débil si el fuego nuevo le gana. true si quedó lugar.</summary>
        private bool MakeRoom(float incoming01)
        {
            _scores.Clear();
            for (int i = 0; i < _rented.Count; i++)
            {
                _scores.Add(FireEmitterSelection.Score(_rented[i].IsBurning, _rented[i].TargetIntensity));
            }

            int weakest = FireEmitterSelection.Weakest(_scores);
            if (weakest < 0 || !FireEmitterSelection.ShouldSteal(_scores[weakest], incoming01))
            {
                return false;
            }

            FireEmitterView victim = _rented[weakest];
            _rented.RemoveAt(weakest);
            if (_byFire.TryGetValue(victim.FireId, out FireEmitterView mapped) && mapped == victim)
            {
                _byFire.Remove(victim.FireId);
            }

            Context.Pools.Return(victim);
            return true;
        }

        /// <summary>Saca de la lista los emisores que el pool ya devolvió (terminaron).</summary>
        private void Purge()
        {
            for (int i = _rented.Count - 1; i >= 0; i--)
            {
                FireEmitterView emitter = _rented[i];
                if (emitter == null || !emitter.IsRented)
                {
                    _rented.RemoveAt(i);
                }
            }
        }

        private void ReturnAll()
        {
            if (Context.Pools != null)   // en OnUnbind IsBound ya es false, pero el contexto sigue disponible
            {
                for (int i = 0; i < _rented.Count; i++)
                {
                    FireEmitterView emitter = _rented[i];
                    if (emitter != null && emitter.IsRented)
                    {
                        Context.Pools.Return(emitter);
                    }
                }
            }

            _rented.Clear();
            _byFire.Clear();
        }
    }
}
