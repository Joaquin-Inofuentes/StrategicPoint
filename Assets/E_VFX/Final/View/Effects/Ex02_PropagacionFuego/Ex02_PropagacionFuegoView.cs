// VFXFinal · A3 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// EX-02 · Fuego que se propaga: vista propia del complejo. Escucha <see cref="FireSpreadCue"/> y alquila un
    /// <see cref="SparkArcView"/> del pool por contagio (prewarm 4, tope 8, recicla el más viejo) que viaja del origen al
    /// destino; el arco vuelve solo al pool al terminar su estela. <c>ResetCue</c> devuelve todos. Las demás partes del
    /// incendio (llamas, fuego y chispas, carbonizado, follaje, brasas, distorsión y atmósfera) son las vistas de los
    /// atómicos compuestos, instanciadas por prefab en la estación.
    /// </summary>
    public sealed class Ex02_PropagacionFuegoView : CueViewBehaviour
    {
        [SerializeField] private Ex02_PropagacionFuegoViewConfig config = null;
        [Tooltip("Prefab del arco (ParticleSystem de chispas + SparkArcView).")]
        [SerializeField] private SparkArcView arcPrefab = null;

        private readonly List<Slot> _arcs = new List<Slot>();

        /// <summary>Config asignada.</summary>
        public Ex02_PropagacionFuegoViewConfig Config => config;

        /// <summary>Arcos lanzados desde el último enlace o reinicio.</summary>
        public int LaunchedCount { get; private set; }

        /// <summary>Arcos de esta vista que siguen en vuelo (o con estela).</summary>
        public int ActiveArcCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _arcs.Count; i++)
                {
                    if (_arcs[i].IsValid)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Último arco lanzado (null si ya terminó o fue reciclado).</summary>
        public SparkArcView LastArc => _arcs.Count > 0 && _arcs[_arcs.Count - 1].IsValid ? _arcs[_arcs.Count - 1].Arc : null;

        /// <summary>Para builders.</summary>
        public void Configure(Ex02_PropagacionFuegoViewConfig viewConfig, SparkArcView prefab)
        {
            config = viewConfig;
            arcPrefab = prefab;
        }

        protected override void OnBind()
        {
            LaunchedCount = 0;
            if (config == null || arcPrefab == null)
            {
                Context.Log.Error(name + ": Ex02_PropagacionFuegoView sin config o sin prefab de arco.");
                return;
            }

            Context.Pools.Prewarm(arcPrefab, config.Pool);
            Listen<FireSpreadCue>(OnFireSpread);
        }

        protected override void OnReset()
        {
            ReturnAll();
            LaunchedCount = 0;
        }

        protected override void OnUnbind()
        {
            ReturnAll();   // en OnUnbind IsBound ya es false pero el contexto sigue: devolver al pool (INT-3 en SH-TR-03)
        }

        private void ReturnAll()
        {
            for (int i = 0; i < _arcs.Count; i++)
            {
                if (_arcs[i].IsValid && Context.Pools != null)
                {
                    Context.Pools.Return(_arcs[i].Arc);
                }
            }

            _arcs.Clear();
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            Prune();
        }

        private void OnFireSpread(in FireSpreadCue cue)
        {
            Prune();
            SparkArcView arc = Context.Pools.Rent(arcPrefab, cue.From, Quaternion.identity, config.Pool);
            if (arc == null)
            {
                return;
            }

            arc.Launch(cue.From, cue.To);
            _arcs.Add(new Slot(arc));
            LaunchedCount++;
        }

        /// <summary>Olvida los arcos que terminaron o que el pool recicló para otro contagio.</summary>
        private void Prune()
        {
            for (int i = _arcs.Count - 1; i >= 0; i--)
            {
                if (!_arcs[i].IsValid)
                {
                    _arcs.RemoveAt(i);
                }
            }
        }

        private readonly struct Slot
        {
            public readonly SparkArcView Arc;
            public readonly int Generation;

            public Slot(SparkArcView arc)
            {
                Arc = arc;
                Generation = arc.Generation;
            }

            /// <summary>El arco sigue siendo el que se alquiló para este contagio y no terminó.</summary>
            public bool IsValid => Arc != null && Arc.Generation == Generation && Arc.IsFlying;
        }
    }
}
