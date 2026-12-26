// VFXFinal · WP-28 · efectos de cursada (U-03)
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>Hace que una cámara auxiliar copie pose y lente de otra (la del juego) al final de cada cuadro.</summary>
    [DefaultExecutionOrder(32000)]
    public sealed class CursadaCameraFollow : MonoBehaviour
    {
        private Camera _own;
        private Camera _source;

        public void Bind(Camera own, Camera source)
        {
            _own = own;
            _source = source;
        }

        private void LateUpdate()
        {
            if (_own == null || _source == null)
            {
                return;
            }

            Transform t = transform;
            Transform s = _source.transform;
            t.SetPositionAndRotation(s.position, s.rotation);
            _own.fieldOfView = _source.fieldOfView; _own.aspect = _source.aspect;
            _own.nearClipPlane = _source.nearClipPlane;
            _own.farClipPlane = _source.farClipPlane;
            _own.orthographic = _source.orthographic;
            _own.orthographicSize = _source.orthographicSize;
        }
    }
}
