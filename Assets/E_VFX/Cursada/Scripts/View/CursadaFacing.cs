// VFXFinal · WP-28 · efectos de cursada (U-03)
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>Gira el objeto para mirar a una cámara (halos de las luces del patrullero).</summary>
    public sealed class CursadaFacing : MonoBehaviour
    {
        private Camera _camera;

        public void Bind(Camera camera)
        {
            _camera = camera;
        }

        private void LateUpdate()
        {
            if (_camera == null)
            {
                return;
            }

            Vector3 away = transform.position - _camera.transform.position;
            if (away.sqrMagnitude > 1e-6f)
            {
                transform.rotation = Quaternion.LookRotation(away, Vector3.up);
            }
        }
    }
}
