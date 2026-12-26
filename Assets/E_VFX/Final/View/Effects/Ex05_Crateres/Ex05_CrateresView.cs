// VFXFinal · A7 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// EX-05 · Cráteres del bombardeo: vista de conjunto, autónoma y posicional (la reutiliza EC-01 por prefab,
    /// <c>Prefabs/Views/Ex05_CrateresView.prefab</c>). Por cada <see cref="CraterCue"/> activo alquila un
    /// <see cref="CraterDecalView"/> del pool en la posición del cue (o agranda el que ya muestra ese id: fusión); con el
    /// cue inactivo (reciclado) lo funde y el pool lo devuelve. <see cref="ResetCue"/> y Unbind devuelven todo.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Ex05_CrateresView : CueViewBehaviour
    {
        [SerializeField] private Ex05_CrateresViewConfig config;
        [SerializeField] private CraterDecalView decalPrefab;

        private readonly Dictionary<int, CraterDecalView> _byId = new Dictionary<int, CraterDecalView>();
        private readonly List<CraterDecalView> _rented = new List<CraterDecalView>();
        private bool _missingReported;

        public Ex05_CrateresViewConfig Config => config;
        public CraterDecalView DecalPrefab => decalPrefab;

        /// <summary>Cráteres mostrados (sin contar los que se están fundiendo).</summary>
        public int ShownCount
        {
            get
            {
                Purge();
                return _byId.Count;
            }
        }

        /// <summary>Instancias alquiladas por esta vista (mostradas o fundiéndose).</summary>
        public int DecalCount
        {
            get
            {
                Purge();
                return _rented.Count;
            }
        }

        /// <summary>Para builders: config y prefab del cráter.</summary>
        public void Configure(Ex05_CrateresViewConfig viewConfig, CraterDecalView decal)
        {
            config = viewConfig;
            decalPrefab = decal;
        }

        /// <summary>Instancia que muestra el cráter <paramref name="craterId"/>, si sigue mostrado.</summary>
        public bool TryGetDecal(int craterId, out CraterDecalView decal)
        {
            if (_byId.TryGetValue(craterId, out decal) && Valid(decal, craterId))
            {
                return true;
            }

            decal = null;
            return false;
        }

        protected override void OnBind()
        {
            _missingReported = false;
            if (config != null && decalPrefab != null && Context.Pools != null)
            {
                Context.Pools.Prewarm(decalPrefab, config.Pool);
            }

            Listen<CraterCue>(OnCrater);
        }

        protected override void OnReset()
        {
            ReturnAll();
        }

        protected override void OnUnbind()
        {
            ReturnAll();
        }

        private void OnCrater(in CraterCue cue)
        {
            if (!cue.Active)
            {
                if (TryGetDecal(cue.CraterId, out CraterDecalView leaving))
                {
                    leaving.Retire();
                }

                _byId.Remove(cue.CraterId);
                return;
            }

            if (TryGetDecal(cue.CraterId, out CraterDecalView existing))
            {
                existing.Grow(cue.Radius);
                return;
            }

            if (config == null || decalPrefab == null || Context.Pools == null)
            {
                if (!_missingReported)
                {
                    _missingReported = true;
                    Context.Log.Warn("Ex05_CrateresView '" + name + "': falta la config o el prefab del cráter; no se muestra.");
                }

                return;
            }

            CraterDecalView decal = Context.Pools.Rent(decalPrefab, cue.Position, Quaternion.identity, config.Pool);
            if (decal == null)
            {
                return;
            }

            decal.Show(cue.CraterId, cue.Position, cue.Normal, cue.Radius, cue.Surface);
            if (!_rented.Contains(decal))
            {
                _rented.Add(decal);
            }

            _byId[cue.CraterId] = decal;
        }

        private static bool Valid(CraterDecalView decal, int craterId)
        {
            return decal != null && decal.IsRented && decal.IsShown && !decal.IsRetiring && decal.CraterId == craterId;
        }

        /// <summary>Saca las instancias que el pool ya devolvió o reusó para otro cráter.</summary>
        private void Purge()
        {
            for (int i = _rented.Count - 1; i >= 0; i--)
            {
                if (_rented[i] == null || !_rented[i].IsRented)
                {
                    _rented.RemoveAt(i);
                }
            }

            if (_byId.Count == 0)
            {
                return;
            }

            List<int> stale = null;
            foreach (KeyValuePair<int, CraterDecalView> pair in _byId)
            {
                if (!Valid(pair.Value, pair.Key))
                {
                    (stale ??= new List<int>()).Add(pair.Key);
                }
            }

            if (stale != null)
            {
                for (int i = 0; i < stale.Count; i++)
                {
                    _byId.Remove(stale[i]);
                }
            }
        }

        private void ReturnAll()
        {
            if (Context.Pools != null)   // en OnUnbind IsBound ya es false, pero el contexto sigue disponible
            {
                for (int i = 0; i < _rented.Count; i++)
                {
                    if (_rented[i] != null && _rented[i].IsRented)
                    {
                        Context.Pools.Return(_rented[i]);
                    }
                }
            }

            _rented.Clear();
            _byId.Clear();
        }
    }
}
