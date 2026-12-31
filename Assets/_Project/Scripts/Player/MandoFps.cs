using UnityEngine;
using UnityEngine.InputSystem;

namespace SP.Player
{
    // Lectura del gamepad para la vista en primera persona. El juego lee el teclado directo (no usa InputActions),
    // asi que el mando se suma como una segunda fuente en los mismos puntos: no reemplaza nada.
    //   Stick izq. = mover · Stick der. = mirar · RT = disparar · A = saltar · B (mantener) = agacharse
    //   Click stick izq. = correr · X = recargar · RB / LB = arma siguiente / anterior · Start = pausa · LT = apuntar
    // Fuera de alcance por ahora: vista tactica (RTS), radial de ordenes y vehiculos.
    public static class MandoFps
    {
        public const float ZonaMuerta = 0.18f;
        public const float GradosPorSegundo = 190f;

        public static Gamepad Pad => Gamepad.current;
        public static bool Conectado => Gamepad.current != null;

        // Aplica zona muerta radial y reescala para que el movimiento fino sea posible.
        public static Vector2 Zona(Vector2 v)
        {
            float m = v.magnitude;
            if (m < ZonaMuerta) return Vector2.zero;
            return v.normalized * Mathf.Clamp01((m - ZonaMuerta) / (1f - ZonaMuerta));
        }

        // Segunda fuente del mismo camino: la capa tactil (MandoTactil). Cada lectura junta el mando fisico con los controles en pantalla,
        // asi el jugador no tiene una rama aparte para el celular.
        public static Vector2 Mover
        {
            get
            {
                var v = Pad != null ? Zona(Pad.leftStick.ReadValue()) : Vector2.zero;
                if (MandoTactil.Activo) v = Vector2.ClampMagnitude(v + Zona(MandoTactil.Mover), 1f);
                return v;
            }
        }
        public static Vector2 Mirar => Pad != null ? Zona(Pad.rightStick.ReadValue()) : Vector2.zero;
        // Giro pedido en grados en este cuadro (arrastre del dedo): a diferencia de Mirar no es una velocidad, ya viene medido.
        public static Vector2 MirarGrados => MandoTactil.Activo ? MandoTactil.MirarGrados : Vector2.zero;
        public static bool Disparar => (Pad != null && Pad.rightTrigger.ReadValue() > 0.5f) || MandoTactil.Disparar;
        // Apuntar (zoom de mirilla): gatillo izquierdo del mando o el boton APUNTAR de la pantalla (alterna).
        public static bool Apuntar => (Pad != null && Pad.leftTrigger.ReadValue() > 0.5f) || (MandoTactil.Activo && MandoTactil.Apuntando);
        public static bool Saltar => Pad != null && Pad.buttonSouth.wasPressedThisFrame;
        // Solo el boton del mando (mantenido): tambien pide la habilidad especial. El AGACHARSE de la pantalla alterna y no la pide.
        public static bool AgacharDelMando => Pad != null && Pad.buttonEast.isPressed;
        public static bool Agachar => (Pad != null && Pad.buttonEast.isPressed) || (MandoTactil.Activo && MandoTactil.Agachado);
        public static bool Correr => (Pad != null && Pad.leftStickButton.isPressed) || (MandoTactil.Activo && MandoTactil.Correr);
        public static bool Recargar => Pad != null && Pad.buttonWest.wasPressedThisFrame;
        public static bool ArmaSiguiente => (Pad != null && Pad.rightShoulder.wasPressedThisFrame) || (MandoTactil.Activo && MandoTactil.PulsoArmaSiguiente);
        public static bool ArmaAnterior => Pad != null && Pad.leftShoulder.wasPressedThisFrame;
        public static bool Pausa => (Pad != null && Pad.startButton.wasPressedThisFrame) || (MandoTactil.Activo && MandoTactil.PulsoPausa);
    }
}
