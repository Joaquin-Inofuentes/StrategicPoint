// VFXFinal · A3 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-EL-04 · Distorsión de calor. Escucha <see cref="HeatHazeCue"/> (una fuente = un SourceId): alquila un
    /// <see cref="HeatHazeQuadView"/> del pool por fuente activa (tope 8, recicla el más viejo), lo ubica y escala con la
    /// fuente y lo apaga con fundido cuando el cue llega inactivo. <c>ResetCue</c> devuelve todos.
    /// </summary>
    public sealed class ShEl04_DistorsionCalorView : CueViewBehaviour
    {
        [SerializeField] private ShEl04_DistorsionCalorViewConfig config = null;
        [Tooltip("Prefab del cuadro (M_Quad + material de refracción + BillboardY + HeatHazeQuadView).")]
        [SerializeField] private HeatHazeQuadView quadPrefab = null;

        private readonly Dictionary<int, Slot> _sources = new Dictionary<int, Slot>();

        /// <summary>Fuentes activas que dibuja esta vista.</summary>
        public int ActiveSourceCount
        {
            get
            {
                int count = 0;
                foreach (Slot slot in _sources.Values)
                {
                    if (slot.IsValid)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Config asignada.</summary>
        public ShEl04_DistorsionCalorViewConfig Config => config;

        /// <summary>Cuadro de la fuente <paramref name="sourceId"/> (null si no está activa).</summary>
        public HeatHazeQuadView QuadOf(int sourceId)
        {
            return _sources.TryGetValue(sourceId, out Slot slot) && slot.IsValid ? slot.Quad : null;
        }

        /// <summary>Para builders.</summary>
        public void Configure(ShEl04_DistorsionCalorViewConfig viewConfig, HeatHazeQuadView prefab)
        {
            config = viewConfig;
            quadPrefab = prefab;
        }

        protected override void OnBind()
        {
            if (config == null || quadPrefab == null)
            {
                Context.Log.Error(name + ": ShEl04_DistorsionCalorView sin config o sin prefab de cuadro.");
                return;
            }

            Context.Pools.Prewarm(quadPrefab, config.Pool);
            Listen<HeatHazeCue>(OnHaze);
        }

        protected override void OnReset()
        {
            ReturnAll();
        }

        protected override void OnUnbind()
        {
            ReturnAll();   // INT-3: en OnUnbind IsBound ya es false pero el contexto sigue: devolver al pool
        }

        private void ReturnAll()
        {
            foreach (Slot slot in _sources.Values)
            {
                if (slot.IsValid && Context.Pools != null)
                {
                    Context.Pools.Return(slot.Quad);
                }
            }

            _sources.Clear();
        }

        private void OnHaze(in HeatHazeCue cue)
        {
            bool has = _sources.TryGetValue(cue.SourceId, out Slot slot) && slot.IsValid;
            if (!cue.Active)
            {
                if (has)
                {
                    slot.Quad.FadeOut();
                }

                _sources.Remove(cue.SourceId);
                return;
            }

            if (has)
            {
                slot.Quad.SetSource(cue.Position, cue.Radius, cue.Strength01);
                return;
            }

            HeatHazeQuadView quad = Context.Pools.Rent(quadPrefab, cue.Position, Quaternion.identity, config.Pool);
            if (quad == null)
            {
                return;
            }

            quad.SetSource(cue.Position, cue.Radius, cue.Strength01);
            _sources[cue.SourceId] = new Slot(quad);
        }

        private readonly struct Slot
        {
            public readonly HeatHazeQuadView Quad;
            public readonly int Generation;

            public Slot(HeatHazeQuadView quad)
            {
                Quad = quad;
                Generation = quad.Generation;
            }

            public bool IsValid => Quad != null && Quad.Generation == Generation && Quad.IsActive;
        }
    }
}
