// VFXFinal · WP-29 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Settings.Performance;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Cuenta lo nuestro vivo debajo de la raíz del puente (<c>VFXF_SpRoot</c>, la misma que mira <c>VfxEscena</c> de
    /// WP-18): partículas (<c>ParticleSystem.particleCount</c> + <c>VisualEffect.aliveParticleCount</c>), grafos de VFX
    /// despiertos, calcomanías URP encendidas y objetivos con outline (<c>ShEl01_OutlineView.ActiveCount</c>). Sólo lee.
    /// Las listas de componentes se rehacen cada <see cref="RefreshSeconds"/> (sin asignar: <c>GetComponentsInChildren</c>
    /// con lista propia); contar no asigna. Lo que viva fuera de esa raíz (si alguna vista se instancia suelta) no se
    /// cuenta: queda dicho en el informe de WP-29.
    /// </summary>
    public sealed class SpVfxCounters
    {
        /// <summary>Cada cuánto se vuelven a juntar los componentes (segundos).</summary>
        public const float RefreshSeconds = 2f;

        private readonly List<ParticleSystem> _particles = new List<ParticleSystem>(128);
        private readonly List<VisualEffect> _graphs = new List<VisualEffect>(64);
        private readonly List<DecalProjector> _decals = new List<DecalProjector>(64);
        private readonly List<ShEl01_OutlineView> _outlines = new List<ShEl01_OutlineView>(2);
        private Transform _root;
        private float _nextRefresh = float.NegativeInfinity;

        /// <summary>Raíz a contar (null = nada nuestro: todo da 0).</summary>
        public void SetRoot(Transform root)
        {
            if (root != _root)
            {
                _root = root;
                _nextRefresh = float.NegativeInfinity;
            }
        }

        /// <summary>Uso de ahora. <paramref name="now"/> en segundos reales (sólo para decidir cuándo rehacer listas).</summary>
        public QuotaUsage Count(float now)
        {
            if (_root == null)
            {
                Clear();
                return default;
            }

            if (now >= _nextRefresh)
            {
                _nextRefresh = now + RefreshSeconds;
                _root.GetComponentsInChildren(true, _particles);
                _root.GetComponentsInChildren(true, _graphs);
                _root.GetComponentsInChildren(true, _decals);
                _root.GetComponentsInChildren(true, _outlines);
            }

            int particles = 0;
            for (int i = 0; i < _particles.Count; i++)
            {
                ParticleSystem ps = _particles[i];
                if (ps != null && ps.gameObject.activeInHierarchy)
                {
                    particles += ps.particleCount;
                }
            }

            int awake = 0;
            for (int i = 0; i < _graphs.Count; i++)
            {
                VisualEffect vfx = _graphs[i];
                if (vfx == null || !vfx.enabled || !vfx.gameObject.activeInHierarchy)
                {
                    continue;
                }

                particles += vfx.aliveParticleCount;
                if (vfx.HasAnySystemAwake())
                {
                    awake++;
                }
            }

            int decals = 0;
            for (int i = 0; i < _decals.Count; i++)
            {
                DecalProjector d = _decals[i];
                if (d != null && d.enabled && d.gameObject.activeInHierarchy)
                {
                    decals++;
                }
            }

            int outline = 0;
            for (int i = 0; i < _outlines.Count; i++)
            {
                if (_outlines[i] != null)
                {
                    outline += _outlines[i].ActiveCount;
                }
            }

            return new QuotaUsage(particles, decals, outline, awake);
        }

        private void Clear()
        {
            _particles.Clear();
            _graphs.Clear();
            _decals.Clear();
            _outlines.Clear();
        }
    }
}
