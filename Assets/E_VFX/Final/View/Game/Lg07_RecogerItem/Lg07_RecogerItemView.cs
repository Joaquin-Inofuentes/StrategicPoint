// VFXFinal · WP-23 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>
    /// LG-07 (n° 36), vista de conjunto. Con cada <see cref="PickupAbsorbCue"/> alquila una
    /// <see cref="Lg07_HologramaView"/> en la posición del objeto (malla, escala y color del tipo) y, cuadro a cuadro, le
    /// pasa el destino: la mano, un punto fijo respecto de la cámara principal del ámbito (<see cref="IViewCameras"/>),
    /// así la copia llega aunque la cámara gire. Sin cámara, el destino queda <c>FallbackLift</c> metros por encima del
    /// objeto. Las copias terminadas vuelven al pool; <c>ResetCue</c> y la baja devuelven todas.
    /// </summary>
    public sealed class Lg07_RecogerItemView : CueViewBehaviour
    {
        [SerializeField] private Lg07_RecogerItemViewConfig config;

        [Tooltip("Prefab de la copia holográfica (Lg07_HologramaView con MeshFilter y MeshRenderer).")]
        [SerializeField] private Lg07_HologramaView hologramPrefab;

        private readonly List<Active> _active = new List<Active>();

        /// <summary>Configuración asignada.</summary>
        public Lg07_RecogerItemViewConfig Config => config;

        /// <summary>Copias alquiladas y en curso.</summary>
        public int ActiveCount => _active.Count;

        /// <summary>Copias alquiladas desde el enlace (diagnóstico y pruebas).</summary>
        public int StartedCount { get; private set; }

        /// <summary>Para builders y pruebas.</summary>
        public void Configure(Lg07_RecogerItemViewConfig viewConfig, Lg07_HologramaView prefab)
        {
            config = viewConfig;
            hologramPrefab = prefab;
        }

        /// <summary>Copia en curso con ese índice (pruebas); null si no hay.</summary>
        public Lg07_HologramaView ActiveAt(int index)
        {
            return index >= 0 && index < _active.Count ? _active[index].View : null;
        }

        /// <summary>Destino (la mano) para un objeto en <paramref name="itemPosition"/>, con la cámara actual.</summary>
        public Vector3 DestinationFor(Vector3 itemPosition)
        {
            Camera camera = IsBound && Context.Cameras != null ? Context.Cameras.Primary : null;
            if (camera != null)
            {
                Vector3 offset = config != null ? config.HandOffset : Lg07_RecogerItemMath.DefaultHandOffset;
                Transform t = camera.transform;
                return Lg07_RecogerItemMath.HandPoint(t.position, t.rotation, offset);
            }

            float lift = config != null ? config.FallbackLift : Lg07_RecogerItemMath.DefaultFallbackLift;
            return itemPosition + Vector3.up * lift;
        }

        protected override void OnBind()
        {
            if (hologramPrefab == null)
            {
                Context.Log.Error(name + ": Lg07_RecogerItemView necesita el prefab de la copia holográfica.");
                return;
            }

            if (config == null)
            {
                Context.Log.Warn(name + ": Lg07_RecogerItemView sin config; usa los valores por defecto.");
            }

            if (Context.Pools != null)
            {
                Context.Pools.Prewarm(hologramPrefab, PoolSettings);
            }

            Listen<PickupAbsorbCue>(OnPickup);
        }

        protected override void OnReset()
        {
            ReturnAll();
        }

        protected override void OnUnbind()
        {
            ReturnAll();
        }

        private PoolSettings PoolSettings => config != null ? config.Pool : new PoolSettings(2, 6, OverflowPolicy.RecycleOldest, 2f);

        private void OnPickup(in PickupAbsorbCue cue)
        {
            if (Context.Pools == null || hologramPrefab == null)
            {
                return;
            }

            float lift = config != null ? config.GroundLift : 0.05f;
            Vector3 position = cue.Position + Vector3.up * lift;
            bool intoSource = config != null && config.AbsorbIntoSource;
            Vector3 chest = cue.Position + Vector3.up * (config != null ? config.SourceChestHeight : 0f);
            if (intoSource)
            {
                chest -= CameraFlatForward() * config.SourceBackMeters;
            }

            Vector3 destination = intoSource ? chest : DestinationFor(position);
            Vector3 toHand = destination - position;
            toHand.y = 0f;
            Quaternion rotation = toHand.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(toHand.normalized, Vector3.up) : Quaternion.identity;
            Lg07_HologramaView view = Context.Pools.Rent(hologramPrefab, position, rotation, PoolSettings);
            if (view == null)
            {
                return;
            }

            Mesh mesh = config != null ? config.MeshFor(cue.Kind) : null;
            float scale = config != null ? config.ScaleFor(cue.Kind) : 1f;
            Color color = config != null ? config.ColorFor(cue.Kind) : Lg07_RecogerItemMath.DefaultWeaponColor;
            view.Begin(cue.Kind, mesh, scale, color, config);
            view.Step(destination);
            RemoveView(view);   // RecycleOldest puede devolver una copia que ya estaba en la lista
            _active.Add(new Active(view, position, intoSource, chest));
            StartedCount++;
        }

        private void Update()
        {
            if (!IsBound || _active.Count == 0)
            {
                return;
            }

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Active entry = _active[i];
                if (entry.View == null)
                {
                    _active.RemoveAt(i);
                    continue;
                }

                entry.View.Step(entry.IntoSource ? entry.Chest : DestinationFor(entry.Origin));
                if (entry.View.IsFinished)
                {
                    _active.RemoveAt(i);
                    Context.Pools?.Return(entry.View);
                }
            }
        }

        private Vector3 CameraFlatForward()
        {
            Camera camera = Context.Cameras != null ? Context.Cameras.Primary : null;
            if (camera == null)
            {
                return Vector3.zero;
            }

            Vector3 flat = camera.transform.forward;
            flat.y = 0f;
            return flat.sqrMagnitude > 1e-6f ? flat.normalized : Vector3.zero;
        }

        private void RemoveView(Lg07_HologramaView view)
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i].View == view)
                {
                    _active.RemoveAt(i);
                }
            }
        }

        private void ReturnAll()
        {
            for (int i = 0; i < _active.Count; i++)
            {
                if (_active[i].View != null)
                {
                    Context.Pools?.Return(_active[i].View);
                }
            }

            _active.Clear();
        }

        private readonly struct Active
        {
            public readonly Lg07_HologramaView View;
            public readonly Vector3 Origin;
            public readonly bool IntoSource;
            public readonly Vector3 Chest;

            public Active(Lg07_HologramaView view, Vector3 origin, bool intoSource, Vector3 chest)
            {
                View = view;
                Origin = origin;
                IntoSource = intoSource;
                Chest = chest;
            }
        }
    }
}
