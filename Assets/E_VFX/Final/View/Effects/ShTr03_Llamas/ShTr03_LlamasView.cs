// VFXFinal · A3 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-TR-03 · Llamas. Escucha <see cref="FlameCue"/> (una llama = un id) y <see cref="WindCue"/>: alquila una
    /// <see cref="FlameCardView"/> del pool por llama activa (prewarm 8, tope 32, recicla la más vieja), le pasa
    /// posición, alto e intensidad, una fase y un giro al azar del ámbito, y el viento suavizado. Un cue inactivo la apaga
    /// con fundido (el pool la recoge al terminar). <c>ResetCue</c> devuelve todas.
    /// </summary>
    public sealed class ShTr03_LlamasView : CueViewBehaviour
    {
        [SerializeField] private ShTr03_LlamasViewConfig config = null;
        [Tooltip("Prefab de la tarjeta (M_Llama_Cruz + material de llamas + FlameCardView).")]
        [SerializeField] private FlameCardView cardPrefab = null;

        private readonly Dictionary<int, Slot> _flames = new Dictionary<int, Slot>();
        private readonly List<int> _scratch = new List<int>();
        private Vector3 _windDirection;
        private float _windStrength;
        private float _windGust;
        private Vector3 _windDirectionGoal;
        private float _windStrengthGoal;
        private float _windGustGoal;

        /// <summary>Llamas que esta vista tiene encendidas ahora (sin contar las que se están apagando).</summary>
        public int ActiveFlameCount => _flames.Count;

        /// <summary>Config asignada.</summary>
        public ShTr03_LlamasViewConfig Config => config;

        /// <summary>Tarjeta de la llama <paramref name="flameId"/> (null si no está encendida).</summary>
        public FlameCardView CardOf(int flameId)
        {
            return _flames.TryGetValue(flameId, out Slot slot) && slot.IsValid ? slot.Card : null;
        }

        /// <summary>Para builders.</summary>
        public void Configure(ShTr03_LlamasViewConfig viewConfig, FlameCardView prefab)
        {
            config = viewConfig;
            cardPrefab = prefab;
        }

        protected override void OnBind()
        {
            if (config == null || cardPrefab == null)
            {
                Context.Log.Error(name + ": ShTr03_LlamasView sin config o sin prefab de tarjeta.");
                return;
            }

            Context.Pools.Prewarm(cardPrefab, config.Pool);
            Listen<FlameCue>(OnFlame);
            Listen<WindCue>(OnWind);
        }

        protected override void OnReset()
        {
            ReturnAll();
            _windDirection = Vector3.zero;
            _windStrength = 0f;
            _windGust = 0f;
            _windDirectionGoal = Vector3.zero;
            _windStrengthGoal = 0f;
            _windGustGoal = 0f;
        }

        protected override void OnUnbind()
        {
            ReturnAll();   // INT-3: el contexto sigue disponible en OnUnbind (IsBound ya es false): devolver al pool
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            Advance(Context.Clock.DeltaTime);
        }

        /// <summary>Suaviza el viento y se lo pasa a las tarjetas encendidas (Update; público para tests).</summary>
        public void Advance(float deltaTime)
        {
            if (!IsBound || config == null || !(deltaTime > 0f))
            {
                return;
            }

            float k = 1f - Mathf.Exp(-deltaTime / config.WindSmoothSeconds);
            _windStrength += (_windStrengthGoal - _windStrength) * k;
            _windGust += (_windGustGoal - _windGust) * k;
            Vector3 mixed = Vector3.Lerp(_windDirection, _windDirectionGoal, k);
            _windDirection = mixed.sqrMagnitude > 1e-8f ? mixed.normalized : _windDirectionGoal;

            _scratch.Clear();
            foreach (KeyValuePair<int, Slot> pair in _flames)
            {
                if (pair.Value.IsValid)
                {
                    pair.Value.Card.SetWind(_windDirection, _windStrength, _windGust);
                }
                else
                {
                    _scratch.Add(pair.Key);   // el pool la recicló para otra llama: ya no es nuestra
                }
            }

            for (int i = 0; i < _scratch.Count; i++)
            {
                _flames.Remove(_scratch[i]);
            }
        }

        private void OnFlame(in FlameCue cue)
        {
            bool has = _flames.TryGetValue(cue.FlameId, out Slot slot) && slot.IsValid;
            if (!cue.Active)
            {
                if (has)
                {
                    slot.Card.Extinguish();
                }

                _flames.Remove(cue.FlameId);
                return;
            }

            if (has)
            {
                slot.Card.SetTarget(cue.Position, cue.Size, cue.Intensity01);
                return;
            }

            FlameCardView card = Context.Pools.Rent(cardPrefab, cue.Position, Quaternion.identity, config.Pool);
            if (card == null)
            {
                return;
            }

            card.SetWind(_windDirection, _windStrength, _windGust);
            card.Ignite(cue.Position, cue.Size, cue.Intensity01, Context.Random.Value01(), Context.Random.Range(0f, 360f));
            _flames[cue.FlameId] = new Slot(card);
        }

        private void OnWind(in WindCue cue)
        {
            Vector3 direction = cue.Direction.sqrMagnitude > 1e-8f ? cue.Direction.normalized : Vector3.zero;
            _windDirectionGoal = direction;
            _windStrengthGoal = Mathf.Clamp01(cue.Strength01);
            _windGustGoal = Mathf.Clamp01(cue.Gust01);
            if (_windDirection.sqrMagnitude < 1e-8f)
            {
                _windDirection = direction;
            }
        }

        private void ReturnAll()
        {
            foreach (Slot slot in _flames.Values)
            {
                if (slot.IsValid && Context.Pools != null)
                {
                    Context.Pools.Return(slot.Card);
                }
            }

            _flames.Clear();
        }

        private readonly struct Slot
        {
            public readonly FlameCardView Card;
            public readonly int Generation;

            public Slot(FlameCardView card)
            {
                Card = card;
                Generation = card.Generation;
            }

            /// <summary>La tarjeta sigue siendo la que se alquiló para esta llama.</summary>
            public bool IsValid => Card != null && Card.Generation == Generation && Card.IsBurning;
        }
    }
}
