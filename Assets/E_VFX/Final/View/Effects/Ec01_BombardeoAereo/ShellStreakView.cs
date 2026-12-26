// VFXFinal · A8 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Un proyectil que cae en EC-01 (vive en el pool de <see cref="Ec01_BombardeoAereoView"/>): la malla
    /// <c>M_Proyectil</c> estirada a lo largo de su caída, que recorre el último tramo (0,4 s por defecto) hasta el
    /// punto de impacto acelerando, y termina justo cuando llega. Sin propiedades de material: sólo transforma su raíz.
    /// El tiempo sale de <c>Context.Clock</c>.
    /// </summary>
    public sealed class ShellStreakView : CueViewBehaviour, IPooledView
    {
        private Vector3 _from;
        private Vector3 _to;
        private float _start;
        private float _end;
        private bool _flying;
        private bool _finished = true;

        /// <summary>true mientras cae.</summary>
        public bool IsFlying => _flying;

        /// <summary>Momento de llegada previsto (reloj del ámbito).</summary>
        public float ArrivalTime => _end;

        /// <summary>Arranca la caída de <paramref name="from"/> a <paramref name="to"/> entre start y end.</summary>
        public void Launch(Vector3 from, Vector3 to, float start, float end, float stretch)
        {
            _from = from;
            _to = to;
            _start = start;
            _end = end > start ? end : start;
            _flying = true;
            _finished = false;
            Vector3 direction = to - from;
            transform.rotation = direction.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(direction.normalized, Vector3.up) : Quaternion.identity;
            transform.localScale = new Vector3(1f, 1f, Mathf.Max(1f, stretch));
            Step();
        }

        /// <summary>Avanza la caída con el reloj del ámbito (lo llama <see cref="Ec01_BombardeoAereoView"/> en su Update).</summary>
        public void Step()
        {
            if (!_flying || !IsBound)
            {
                return;
            }

            float now = Context.Clock.Time;
            transform.position = Ec01_BombardeoAereoMath.StreakPosition(_from, _to, _start, _end, now);
            if (now >= _end)
            {
                _flying = false;
                _finished = true;
            }
        }

        public void OnRent()
        {
            _flying = false;
            _finished = false;
        }

        public bool IsFinished => _finished;

        public void OnReturn()
        {
            _flying = false;
            _finished = true;
            transform.localScale = Vector3.one;
        }

        protected override void OnBind()
        {
        }

        protected override void OnReset()
        {
            _flying = false;
            _finished = true;
        }
    }
}
