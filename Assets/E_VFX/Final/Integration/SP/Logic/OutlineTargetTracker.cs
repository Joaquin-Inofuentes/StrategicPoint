// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Logic
{
    /// <summary>
    /// Cupo y prioridad del contorno por distancia (anexo D SP, 4: <c>OutlineTargetTracker</c>; PED-W11-03, asignado a
    /// WP-13 por el coordinador). En cada muestra la sonda carga candidatos y <see cref="Resolve"/> devuelve sólo los
    /// cambios contra lo registrado:
    /// <list type="bullet">
    /// <item>Entran los que están dentro del radio (los objetivos, dentro de <see cref="ObjectiveRadiusFactor"/> veces el
    /// radio), ordenados por categoría (objetivo, enemigo de élite, enemigo, aliado, arma, ítem) y después por cercanía,
    /// hasta el cupo.</item>
    /// <item>Alta con prioridad = peso de la categoría × 1000 + cercanía (0..999). Un registrado que sigue adentro con la
    /// misma categoría no se vuelve a publicar (<c>OutlineModel</c> publica estado en cada alta: así no hay ruido a 2 Hz);
    /// si cambió de categoría, se actualiza.</item>
    /// <item>Baja para lo que salió (lejos, sin lugar en el cupo, muerto o desaparecido: la sonda no lo vuelve a cargar).</item>
    /// </list>
    /// Lógica pura (sin escena, sin reloj); no asigna memoria en régimen. Candidata a <c>Bridge/</c> (pedido a WP-12).
    /// </summary>
    public sealed class OutlineTargetTracker
    {
        /// <summary>Los objetivos se ven desde más lejos que los soldados.</summary>
        public const float ObjectiveRadiusFactor = 2f;

        private struct Scored
        {
            public OutlineCandidate Candidate;
            public float Score;
            public int Priority;
        }

        private sealed class ScoreComparer : IComparer<Scored>
        {
            public int Compare(Scored a, Scored b) => b.Score.CompareTo(a.Score);
        }

        private static readonly ScoreComparer ByScore = new ScoreComparer();

        private readonly List<OutlineCandidate> _candidates = new List<OutlineCandidate>(128);
        private readonly List<Scored> _scored = new List<Scored>(128);
        private readonly Dictionary<EntityId, OutlineCategory> _registered = new Dictionary<EntityId, OutlineCategory>(64);
        private readonly HashSet<EntityId> _keep = new HashSet<EntityId>();
        private readonly List<EntityId> _drop = new List<EntityId>(32);

        public OutlineTargetTracker(int quota, float radius)
        {
            Quota = quota;
            Radius = radius;
        }

        /// <summary>Máximo de contornos registrados a la vez (mínimo 0).</summary>
        public int Quota { get; set; }

        /// <summary>Distancia máxima (m) para soldados e ítems.</summary>
        public float Radius { get; set; }

        public int RegisteredCount => _registered.Count;

        public bool IsRegistered(EntityId id) => _registered.ContainsKey(id);

        /// <summary>Empieza una muestra.</summary>
        public void Begin()
        {
            _candidates.Clear();
        }

        public void Add(in OutlineCandidate candidate)
        {
            if (!candidate.Id.IsNone && candidate.Category != OutlineCategory.None)
            {
                _candidates.Add(candidate);
            }
        }

        /// <summary>Compara la muestra con lo registrado y agrega a <paramref name="output"/> los cambios a publicar.</summary>
        public void Resolve(Vector3 viewer, List<OutlineTargetChange> output)
        {
            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            Score(viewer);
            _scored.Sort(ByScore);
            _keep.Clear();
            int quota = Math.Max(0, Quota);
            for (int i = 0; i < _scored.Count && _keep.Count < quota; i++)
            {
                Scored entry = _scored[i];
                OutlineCandidate candidate = entry.Candidate;
                if (!_keep.Add(candidate.Id))
                {
                    continue;
                }

                if (!_registered.TryGetValue(candidate.Id, out OutlineCategory current) || current != candidate.Category)
                {
                    _registered[candidate.Id] = candidate.Category;
                    output.Add(new OutlineTargetChange(candidate.Id, candidate.Category, entry.Priority, true));
                }
            }

            DropMissing(output);
        }

        /// <summary>Da de baja todo lo registrado (se desarma la sonda).</summary>
        public void Clear(List<OutlineTargetChange> output)
        {
            _candidates.Clear();
            _keep.Clear();
            DropMissing(output);
        }

        /// <summary>Peso de cada categoría en el orden del cupo.</summary>
        public static int WeightOf(OutlineCategory category)
        {
            switch (category)
            {
                case OutlineCategory.Objective:
                    return 6;
                case OutlineCategory.EnemyElite:
                    return 5;
                case OutlineCategory.Enemy:
                    return 4;
                case OutlineCategory.Ally:
                    return 3;
                case OutlineCategory.Weapon:
                    return 2;
                case OutlineCategory.Item:
                    return 1;
                default:
                    return 0;
            }
        }

        private void Score(Vector3 viewer)
        {
            _scored.Clear();
            float radius = Math.Max(0f, Radius);
            for (int i = 0; i < _candidates.Count; i++)
            {
                OutlineCandidate candidate = _candidates[i];
                float limit = candidate.Category == OutlineCategory.Objective ? radius * ObjectiveRadiusFactor : radius;
                float distance = Vector3.Distance(viewer, candidate.Position);
                if (distance > limit)
                {
                    continue;
                }

                int nearness = Mathf.Clamp(999 - Mathf.RoundToInt(distance * 999f / Math.Max(limit, 1e-3f)), 0, 999);
                int priority = WeightOf(candidate.Category) * 1000 + nearness;
                _scored.Add(new Scored { Candidate = candidate, Score = priority, Priority = priority });
            }
        }

        private void DropMissing(List<OutlineTargetChange> output)
        {
            _drop.Clear();
            foreach (KeyValuePair<EntityId, OutlineCategory> pair in _registered)
            {
                if (!_keep.Contains(pair.Key))
                {
                    _drop.Add(pair.Key);
                }
            }

            for (int i = 0; i < _drop.Count; i++)
            {
                _registered.Remove(_drop[i]);
                output.Add(new OutlineTargetChange(_drop[i], OutlineCategory.None, 0, false));
            }
        }
    }
}
