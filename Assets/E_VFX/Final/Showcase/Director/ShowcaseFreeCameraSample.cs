// VFXFinal · WP-P5 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>Lectura de la entrada analógica de la cámara libre en un cuadro (lo que recibe <c>FreeCameraInput</c>).</summary>
    public readonly struct ShowcaseFreeCameraSample
    {
        public readonly Vector3 Move;
        public readonly Vector2 Look;
        public readonly bool Fast;

        public ShowcaseFreeCameraSample(Vector3 move, Vector2 look, bool fast)
        {
            Move = move;
            Look = look;
            Fast = fast;
        }
    }
}
