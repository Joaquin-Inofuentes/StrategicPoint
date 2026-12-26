// VFXFinal · WP-14 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Gira el objeto sólo sobre Y para que mire a <c>Context.Cameras.Primary</c> (carteles, fichas, sprites). Deja
    /// el <c>forward</c> apuntando en sentido contrario a la cámara, que es como se leen un Quad y un texto de TMP; con
    /// <c>flip</c> apunta hacia la cámara. Sin enlazar o sin cámara, no hace nada.
    /// </summary>
    public sealed class BillboardY : CueViewBehaviour
    {
        private const float MinPlanarDistanceSqr = 1e-6f;

        [Tooltip("Invierte el sentido (forward hacia la cámara).")]
        [SerializeField]
        private bool flip = false;

        /// <summary>Orienta ya (lo llama LateUpdate; público para tests y builders). false si no pudo.</summary>
        public bool Face()
        {
            if (!IsBound || Context.Cameras == null)
            {
                return false;
            }

            Camera camera = Context.Cameras.Primary;
            if (camera == null)
            {
                return false;
            }

            Transform self = transform;
            Vector3 toCamera = camera.transform.position - self.position;
            toCamera.y = 0f;
            if (toCamera.sqrMagnitude < MinPlanarDistanceSqr)
            {
                return false;
            }

            self.rotation = Quaternion.LookRotation(flip ? toCamera : -toCamera, Vector3.up);
            return true;
        }

        protected override void OnBind()
        {
        }

        protected override void OnReset()
        {
        }

        private void LateUpdate()
        {
            if (!IsBound)
            {
                return;
            }

            Face();
        }
    }
}
