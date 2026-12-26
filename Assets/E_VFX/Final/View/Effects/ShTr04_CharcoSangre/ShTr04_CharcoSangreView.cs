// VFXFinal · A2 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-TR-04: charcos de sangre. Vista de conjunto: precalienta el pool de <see cref="BloodPoolDecalView"/> (tope 12,
    /// recicla el más viejo) y, por cada <see cref="BloodPoolCue"/> activo, alquila un decal y lo arranca; con el cue
    /// inactivo del mismo id, lo funde. Un id que ya tiene charco vivo lo reusa (no apila dos decals en el mismo cuerpo).
    /// <c>OnReset</c> olvida los ids; cada decal se corta solo con su propio <c>ResetCue</c> y el pool lo devuelve.
    /// </summary>
    public sealed class ShTr04_CharcoSangreView : CueViewBehaviour
    {
        [SerializeField] private ShTr04_CharcoSangreViewConfig config;

        [Tooltip("Prefab del decal (Prefabs/Views/ShTr04_CharcoSangre_Decal.prefab).")]
        [SerializeField] private BloodPoolDecalView decalPrefab;

        private readonly Dictionary<int, BloodPoolDecalView> _active = new Dictionary<int, BloodPoolDecalView>();

        /// <summary>Configuración asignada.</summary>
        public ShTr04_CharcoSangreViewConfig Config => config;

        /// <summary>Prefab del decal asignado.</summary>
        public BloodPoolDecalView DecalPrefab => decalPrefab;

        /// <summary>Charcos vivos por id (para tests).</summary>
        public int ActiveCount
        {
            get
            {
                int count = 0;
                foreach (KeyValuePair<int, BloodPoolDecalView> pair in _active)
                {
                    if (Owns(pair.Key, pair.Value))
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Decal que muestra el charco <paramref name="poolId"/>, o null.</summary>
        public BloodPoolDecalView DecalOf(int poolId)
        {
            return _active.TryGetValue(poolId, out BloodPoolDecalView decal) && Owns(poolId, decal) ? decal : null;
        }

        /// <summary>Para builders y tests.</summary>
        public void Configure(ShTr04_CharcoSangreViewConfig viewConfig, BloodPoolDecalView prefab)
        {
            config = viewConfig;
            decalPrefab = prefab;
        }

        protected override void OnBind()
        {
            _active.Clear();
            if (config == null || decalPrefab == null)
            {
                Context.Log.Warn(name + ": ShTr04_CharcoSangreView sin config o sin prefab de decal; no va a mostrar charcos.");
            }
            else
            {
                Context.Pools.Prewarm(decalPrefab, config.Pool);
            }

            Listen<BloodPoolCue>(OnPool);
        }

        protected override void OnReset()
        {
            _active.Clear();
        }

        protected override void OnUnbind()
        {
            // INT-3: devolver al pool lo que sigue alquilado (en OnUnbind el contexto sigue disponible; LECCIONES L14).
            if (Context.Pools != null)
            {
                // Sin Owns: la decal puede haberse desenlazado antes (y olvidado su id); se devuelve cada una una vez.
                var returned = new HashSet<BloodPoolDecalView>();
                foreach (KeyValuePair<int, BloodPoolDecalView> pair in _active)
                {
                    if (pair.Value != null && returned.Add(pair.Value))
                    {
                        Context.Pools.Return(pair.Value);
                    }
                }
            }

            _active.Clear();
        }

        private void OnPool(in BloodPoolCue cue)
        {
            if (config == null || decalPrefab == null)
            {
                return;
            }

            _active.TryGetValue(cue.PoolId, out BloodPoolDecalView current);
            bool alive = current != null && Owns(cue.PoolId, current);
            if (!cue.Active)
            {
                if (alive)
                {
                    current.FadeOut();
                }

                _active.Remove(cue.PoolId);
                return;
            }

            BloodPoolDecalView decal = alive ? current : Context.Pools.Rent(decalPrefab, cue.Position, Quaternion.identity, config.Pool);
            if (decal == null)
            {
                return;
            }

            float seed = (cue.PoolId * 0.6180339f) % 1f * 10f;
            decal.Begin(cue.PoolId, cue.Position, cue.Normal, cue.Radius, cue.GrowSeconds, seed, config);
            _active[cue.PoolId] = decal;
        }

        /// <summary>true si el decal sigue mostrando ese id (el pool pudo reciclarlo para otro charco).</summary>
        private static bool Owns(int poolId, BloodPoolDecalView decal)
        {
            return decal != null && decal.IsRunning && decal.PoolId == poolId;
        }
    }
}
