using UnityEngine;
using UnityEngine.InputSystem;

namespace SP.CameraSystem
{
    // Zoom con clic derecho para los modos con camara propia (secuencias de vehiculo y zombis en cooperativo). El modo clasico usa
    // CameraRig.SetZoomed. Entra y sale suave, con la tangente (x2,5 es de verdad 2,5 veces mas cerca), y la mira se frena en la
    // misma proporcion.
    public struct ZoomDeMira
    {
        public const float Segundos = 0.2f;
        float k, fovBase;
        bool puesto;

        public float K => k;

        // El boton: clic derecho, gatillo izquierdo del mando o APUNTAR en la pantalla tactil.
        public static bool Pedido()
        {
            var r = Mouse.current;
            var pad = Gamepad.current;
            return (r != null && r.rightButton.isPressed) || (pad != null && pad.leftTrigger.ReadValue() > 0.5f) || SP.Player.MandoFps.Apuntar;
        }

        // Antes de que el modo ponga su camara: le devuelve el FOV sin zoom.
        public void Quitar(Camera c) { if (puesto) c.fieldOfView = fovBase; puesto = false; }

        // Despues de que el modo puso su camara (y su FOV).
        public void Aplicar(Camera c, bool pedido, float dt, float aumento)
        {
            Quitar(c);
            fovBase = c.fieldOfView;
            k = Mathf.MoveTowards(k, pedido ? 1f : 0f, dt / Segundos);
            if (k <= 0f) return;
            float a = Mathf.Lerp(1f, aumento, Mathf.SmoothStep(0f, 1f, k));
            c.fieldOfView = 2f * Mathf.Atan(Mathf.Tan(fovBase * 0.5f * Mathf.Deg2Rad) / a) * Mathf.Rad2Deg;
            puesto = true;
        }

        public void Soltar(Camera c) { Quitar(c); k = 0f; }

        public float Sensibilidad(Camera c) =>
            puesto ? Mathf.Tan(c.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Tan(fovBase * 0.5f * Mathf.Deg2Rad) : 1f;
    }
}
