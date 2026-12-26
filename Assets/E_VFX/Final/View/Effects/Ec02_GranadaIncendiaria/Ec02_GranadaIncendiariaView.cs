// VFXFinal · A9 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// EC-02 · Granada incendiaria (vistas propias del complejo; el resto lo dibujan las vistas de los atómicos que
    /// compone, reutilizadas por prefab en la estación). Cues: <see cref="GrenadeFlightCue"/>, <see cref="FirePoolCue"/>,
    /// <see cref="ResetCue"/>.
    /// <list type="bullet">
    /// <item><see cref="GrenadeFlightCue"/> activo: alquila un <see cref="GrenadeProjectileView"/> y le da la parábola del
    /// cue (origen, velocidad, gravedad). Inactivo: retira la granada de ese id (se oculta y la estela se apaga).</item>
    /// <item><see cref="FirePoolCue"/> activo: alquila un <see cref="FirePoolQuadView"/> en el suelo del área (crece en
    /// 0,3 s). Inactivo: el charco de esa área se achica en 1 s y se devuelve.</item>
    /// <item><see cref="ResetCue"/>: devuelve todo lo alquilado.</item>
    /// </list>
    /// Es una vista de cues posicionales (sin objetivos): se reutiliza por prefab
    /// (<c>Prefabs/Views/Ec02_GranadaIncendiariaView.prefab</c>).
    /// </summary>
    public sealed class Ec02_GranadaIncendiariaView : CueViewBehaviour
    {
        [Tooltip("Parámetros de la vista (pools, giro, estela, crecimiento y achique del charco).")]
        [SerializeField]
        private Ec02_GranadaIncendiariaViewConfig config;

        [Tooltip("Prefab de la granada visual (Prefabs/Views/Ec02_GranadaIncendiaria_Granada.prefab).")]
        [SerializeField]
        private GrenadeProjectileView grenadePrefab;

        [Tooltip("Prefab del charco de fuego (Prefabs/Views/Ec02_GranadaIncendiaria_Charco.prefab).")]
        [SerializeField]
        private FirePoolQuadView poolPrefab;

        private readonly List<GrenadeProjectileView> _grenades = new List<GrenadeProjectileView>();
        private readonly List<FirePoolQuadView> _pools = new List<FirePoolQuadView>();
        private bool _missingReported;

        /// <summary>Config y prefabs (para builders y tests; rige desde el próximo Bind).</summary>
        public void Configure(Ec02_GranadaIncendiariaViewConfig viewConfig, GrenadeProjectileView grenade, FirePoolQuadView pool)
        {
            config = viewConfig;
            grenadePrefab = grenade;
            poolPrefab = pool;
        }

        public Ec02_GranadaIncendiariaViewConfig Config => config;

        /// <summary>Granadas lanzadas desde el último enlace.</summary>
        public int LaunchedCount { get; private set; }

        /// <summary>Charcos encendidos desde el último enlace.</summary>
        public int PoolsStartedCount { get; private set; }

        /// <summary>Pedidos descartados por el tope de un pool desde el último enlace.</summary>
        public int DroppedCount { get; private set; }

        /// <summary>Granada visual del id dado, o null.</summary>
        public GrenadeProjectileView GrenadeOf(int grenadeId)
        {
            for (int i = 0; i < _grenades.Count; i++)
            {
                GrenadeProjectileView grenade = _grenades[i];
                if (grenade != null && grenade.GrenadeId == grenadeId && !grenade.IsFinished)
                {
                    return grenade;
                }
            }

            return null;
        }

        /// <summary>Charco del área dada, o null.</summary>
        public FirePoolQuadView PoolOf(int areaId)
        {
            for (int i = 0; i < _pools.Count; i++)
            {
                FirePoolQuadView pool = _pools[i];
                if (pool != null && pool.AreaId == areaId && !pool.IsFinished)
                {
                    return pool;
                }
            }

            return null;
        }

        protected override void OnBind()
        {
            LaunchedCount = 0;
            PoolsStartedCount = 0;
            DroppedCount = 0;
            _missingReported = false;
            _grenades.Clear();
            _pools.Clear();
            if (config != null && Context.Pools != null)
            {
                if (grenadePrefab != null)
                {
                    Context.Pools.Prewarm(grenadePrefab, config.GrenadePool);
                }

                if (poolPrefab != null)
                {
                    Context.Pools.Prewarm(poolPrefab, config.FirePool);
                }
            }

            Listen<GrenadeFlightCue>(OnGrenadeFlight);
            Listen<FirePoolCue>(OnFirePool);
        }

        protected override void OnReset()
        {
            ReturnAll();
        }

        protected override void OnUnbind()
        {
            ReturnAll();
        }

        private void OnGrenadeFlight(in GrenadeFlightCue cue)
        {
            if (!cue.Active)
            {
                GrenadeProjectileView flying = GrenadeOf(cue.GrenadeId);
                if (flying != null)
                {
                    flying.Retire();
                }

                return;
            }

            if (!Ready(grenadePrefab != null))
            {
                return;
            }

            Prune();
            GrenadeProjectileView grenade = Context.Pools.Rent(grenadePrefab, cue.Origin, Quaternion.identity, config.GrenadePool);
            if (grenade == null)
            {
                DroppedCount++;   // tope lleno con DropNew: la nueva no se dibuja
                return;
            }

            Vector3 axis = Vector3.right;
            float seed = 0f;
            if (Context.Random != null)
            {
                axis = new Vector3(Context.Random.Range(-1f, 1f), Context.Random.Range(-0.3f, 0.3f), Context.Random.Range(-1f, 1f));
                seed = Context.Random.Value01() * config.SeedRange;
            }

            grenade.Launch(cue.GrenadeId, cue.Origin, cue.Velocity, cue.Gravity, axis, seed, config);
            _grenades.Add(grenade);
            LaunchedCount++;
        }

        private void OnFirePool(in FirePoolCue cue)
        {
            if (!cue.Active)
            {
                FirePoolQuadView burning = PoolOf(cue.AreaId);
                if (burning != null)
                {
                    burning.End();
                }

                return;
            }

            if (!Ready(poolPrefab != null) || !(cue.Radius > 0f))
            {
                return;
            }

            Prune();
            FirePoolQuadView pool = Context.Pools.Rent(poolPrefab, cue.Position, Quaternion.Euler(90f, 0f, 0f), config.FirePool);
            if (pool == null)
            {
                DroppedCount++;
                return;
            }

            float seed = Context.Random != null ? Context.Random.Value01() * config.SeedRange : 0f;
            pool.Begin(cue.AreaId, cue.Position, cue.Radius, cue.DurationSeconds, seed, config);
            _pools.Add(pool);
            PoolsStartedCount++;
        }

        private bool Ready(bool hasPrefab)
        {
            if (config != null && hasPrefab && Context.Pools != null)
            {
                return true;
            }

            if (!_missingReported)
            {
                _missingReported = true;
                Context.Log.Warn("Ec02_GranadaIncendiariaView '" + name + "': falta config, prefab o pools; no se dibuja.");
            }

            return false;
        }

        private void Prune()
        {
            for (int i = _grenades.Count - 1; i >= 0; i--)
            {
                if (_grenades[i] == null || _grenades[i].IsFinished)
                {
                    _grenades.RemoveAt(i);
                }
            }

            for (int i = _pools.Count - 1; i >= 0; i--)
            {
                if (_pools[i] == null || _pools[i].IsFinished)
                {
                    _pools.RemoveAt(i);
                }
            }
        }

        private void ReturnAll()
        {
            // En OnUnbind el contexto sigue disponible (IsBound ya es false): se devuelve por el pool igual.
            IViewPools pools = Context.Pools;
            for (int i = 0; i < _grenades.Count; i++)
            {
                GrenadeProjectileView grenade = _grenades[i];
                if (grenade == null)
                {
                    continue;
                }

                if (pools != null)
                {
                    pools.Return(grenade);
                }
                else
                {
                    grenade.OnReturn();
                }
            }

            for (int i = 0; i < _pools.Count; i++)
            {
                FirePoolQuadView pool = _pools[i];
                if (pool == null)
                {
                    continue;
                }

                if (pools != null)
                {
                    pools.Return(pool);
                }
                else
                {
                    pool.OnReturn();
                }
            }

            _grenades.Clear();
            _pools.Clear();
        }
    }
}
