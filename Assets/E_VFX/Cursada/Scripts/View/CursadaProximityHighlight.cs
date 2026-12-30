// VFXFinal · WP-28 · efectos de cursada (U-03)
using DaVinci.VFXFinal.Cursada.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>Resalta un renderer mientras se lo apunte con la cámara o el jugador esté cerca.</summary>
    public sealed class CursadaProximityHighlight : MonoBehaviour
    {
        private CursadaOutlineRig _rig;
        private Renderer _target;
        private Transform _focus;
        private float _radius;
        private Camera _eye;
        private float _angle;
        private float _distance;

        public void Bind(
            CursadaOutlineRig rig, Renderer target, Transform focus, float radius,
            Camera eye = null, float aimAngle = 0f, float aimDistance = 0f)
        {
            _rig = rig;
            _target = target;
            _focus = focus;
            _radius = radius;
            _eye = eye;
            _angle = aimAngle;
            _distance = aimDistance;
        }

        private void OnDisable()
        {
            if (_rig != null)
            {
                _rig.Clear(_target);   // interruptor apagado: que no quede pintado
            }
        }

        private void Update()
        {
            if (_rig == null || _target == null || _focus == null)
            {
                return;
            }

            bool near = (_focus.position - _target.transform.position).sqrMagnitude <= _radius * _radius;
            bool aimed = _eye != null && CursadaAim.IsAimed(
                _eye.transform.position, _eye.transform.forward, _target.bounds.center, _angle, _distance);
            if (near || aimed)
            {
                _rig.Highlight(_target);
            }
            else
            {
                _rig.Clear(_target);
            }
        }
    }
}
