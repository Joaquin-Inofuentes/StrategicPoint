// VFXFinal · WP-18 · contrato v1
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Cámara libre: mueve en el espacio de la mirada (W adelante, S atrás, A/D a los costados) y gira con el mouse.
    /// No lee el teclado: recibe la entrada de <see cref="ShowcaseInput"/> a través del director y del rig.
    /// </summary>
    [Serializable]
    public sealed class FreeCameraController
    {
        /// <summary>Velocidad (m/s).</summary>
        public float Speed = 6f;

        /// <summary>Multiplicador con Shift.</summary>
        public float FastMultiplier = 3f;

        /// <summary>Grados por unidad de mouse.</summary>
        public float LookSensitivity = 2.5f;

        public float MinPitch = -80f;
        public float MaxPitch = 80f;

        [NonSerialized] private float _yaw;
        [NonSerialized] private float _pitch;
        [NonSerialized] private Vector3 _position;

        public Vector3 Position => _position;

        public Quaternion Rotation => Quaternion.Euler(_pitch, _yaw, 0f);

        /// <summary>Arranca desde la pose actual de la cámara.</summary>
        public void Begin(Vector3 position, Quaternion rotation)
        {
            _position = position;
            Vector3 euler = rotation.eulerAngles;
            _yaw = euler.y;
            _pitch = euler.x > 180f ? euler.x - 360f : euler.x;
            _pitch = Mathf.Clamp(_pitch, MinPitch, MaxPitch);
        }

        /// <param name="move">x = derecha, y = arriba, z = adelante (cada uno en -1..1).</param>
        /// <param name="lookDelta">Movimiento del mouse en este paso (x = horizontal, y = vertical).</param>
        public void Step(float deltaTime, Vector3 move, Vector2 lookDelta, bool fast)
        {
            _yaw += lookDelta.x * LookSensitivity;
            _pitch = Mathf.Clamp(_pitch - lookDelta.y * LookSensitivity, MinPitch, MaxPitch);
            if (move.sqrMagnitude > 1f)
            {
                move.Normalize();
            }

            float speed = Speed * (fast ? FastMultiplier : 1f);
            Quaternion rotation = Rotation;
            Vector3 world = rotation * new Vector3(move.x, 0f, move.z) + Vector3.up * move.y;
            _position += world * (speed * deltaTime);
        }
    }
}
