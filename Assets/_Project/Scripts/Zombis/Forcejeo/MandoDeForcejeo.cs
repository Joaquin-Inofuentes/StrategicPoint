using UnityEngine;
using UnityEngine.InputSystem;
using SP.Player;

namespace SP.Zombis
{
    // Las pulsaciones de forcejeo de la persona de esta maquina: un contador que solo sube. Viaja en ComandoDeJugador.Pulsos (y por la red
    // en dos bits), y quien tiene la autoridad cuenta cuanto subio. Lo llenan la tecla del cuchillo ([F] si no se reasigno: agarrado el
    // arma esta trabada y no acuchilla, asi que esa tecla queda libre), el gatillo izquierdo del mando (el que empuja) y, en pantallas
    // tactiles, el boton de VistaDeForcejeo o cualquier mando tactil que llame a Pulso().
    public static class MandoDeForcejeo
    {
        static int cuenta, cuadro = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { cuenta = 0; cuadro = -1; UltimoPulso = -100f; }

        /// <summary>Momento (sin escala) de la ultima pulsacion: la vista hace saltar la tecla.</summary>
        public static float UltimoPulso { get; private set; } = -100f;

        /// <summary>Una pulsacion de forcejeo. Publica: el mando tactil la llama en cada toque.</summary>
        public static void Pulso() { cuenta++; UltimoPulso = Time.unscaledTime; }

        /// <summary>Contador de pulsaciones (da la vuelta en 256). Lee el teclado y el mando una vez por cuadro.</summary>
        public static byte Cuenta
        {
            get
            {
                if (cuadro != Time.frameCount) { cuadro = Time.frameCount; Leer(); }
                return unchecked((byte)cuenta);
            }
        }

        public static Key Tecla => KeyBindings.Get(KeyBindings.AtaqueCuchillo);
        public static string NombreDeLaTecla => KeyBindings.Etiqueta(KeyBindings.AtaqueCuchillo);

        static void Leer()
        {
            var t = Keyboard.current;
            var k = Tecla;
            if (t != null && k != Key.None && t[k].wasPressedThisFrame) Pulso();
            var pad = Gamepad.current;
            if (pad != null && pad.leftTrigger.wasPressedThisFrame) Pulso();
        }
    }
}
