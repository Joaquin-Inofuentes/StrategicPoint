// VFXFinal · WP-P5 · contrato v2-SP · WP-27: filas 8 y 9 (logros)
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Traduce la entrada (<see cref="IShowcaseInputSource"/>) a comandos del director (plan, 8.3). Es la tabla de teclas
    /// de Fase 1 sin tocar ningún backend, y por eso se prueba con una entrada falsa y un sink falso, sin escena:
    /// Tab modo · Flechas (o A/D) estación siguiente/anterior · 1 a 9 (o teclado numérico) fila · Espacio pausa ·
    /// R reiniciar · E o clic izquierdo interacción · T recorrido · C cámara libre · F fichas · H ayuda.
    /// En cámara libre WASD mueve (Shift rápido, Q/Z baja/sube, botón derecho + mouse gira) y las flechas siguen navegando.
    /// El orden de los comandos dentro de un cuadro es el de Fase 1.
    /// </summary>
    public static class ShowcaseInputMapper
    {
        /// <summary>Cantidad de filas que se saltan con las teclas 1 a 9 (las filas 7 y 8 son las de logro).</summary>
        public const int RowCount = LogroShowcase.RowCount;

        /// <summary>Publica en <paramref name="sink"/> los comandos de las teclas apretadas en este cuadro.</summary>
        /// <param name="freeCamera">true si la cámara está en modo libre (A y D dejan de navegar: mueven la cámara).</param>
        public static void PollCommands(IShowcaseInputSource input, IShowcaseCommandSink sink, bool freeCamera)
        {
            if (input == null || sink == null)
            {
                return;
            }

            if (input.KeyDown(ShowcaseKey.Tab)) sink.Execute(ShowcaseCommand.ToggleMode, 0);
            if (input.KeyDown(ShowcaseKey.RightArrow) || (!freeCamera && input.KeyDown(ShowcaseKey.D))) sink.Execute(ShowcaseCommand.Next, 0);
            if (input.KeyDown(ShowcaseKey.LeftArrow) || (!freeCamera && input.KeyDown(ShowcaseKey.A))) sink.Execute(ShowcaseCommand.Previous, 0);
            for (int i = 0; i < RowCount; i++)
            {
                if (input.KeyDown(ShowcaseKey.Digit1 + i) || input.KeyDown(ShowcaseKey.Keypad1 + i))
                {
                    sink.Execute(ShowcaseCommand.GotoRow, i);
                }
            }

            if (input.KeyDown(ShowcaseKey.Space)) sink.Execute(ShowcaseCommand.PauseResume, 0);
            if (input.KeyDown(ShowcaseKey.R)) sink.Execute(ShowcaseCommand.RestartLoop, 0);
            if (input.KeyDown(ShowcaseKey.E) || input.MouseButtonDown(0)) sink.Execute(ShowcaseCommand.Interact, 0);
            if (input.KeyDown(ShowcaseKey.T)) sink.Execute(ShowcaseCommand.Tour, 0);
            if (input.KeyDown(ShowcaseKey.C)) sink.Execute(ShowcaseCommand.FreeCamera, 0);
            if (input.KeyDown(ShowcaseKey.F)) sink.Execute(ShowcaseCommand.ToggleFichas, 0);
            if (input.KeyDown(ShowcaseKey.H)) sink.Execute(ShowcaseCommand.Help, 0);
        }

        /// <summary>Lee el movimiento, la mirada y el modo rápido de la cámara libre.</summary>
        public static ShowcaseFreeCameraSample PollFreeCamera(IShowcaseInputSource input)
        {
            if (input == null)
            {
                return new ShowcaseFreeCameraSample(Vector3.zero, Vector2.zero, false);
            }

            var move = new Vector3(Axis(input, ShowcaseKey.D, ShowcaseKey.A), Axis(input, ShowcaseKey.Z, ShowcaseKey.Q),
                Axis(input, ShowcaseKey.W, ShowcaseKey.S));
            Vector2 look = input.MouseButtonHeld(1) ? input.LookDelta() : Vector2.zero;
            bool fast = input.KeyHeld(ShowcaseKey.LeftShift) || input.KeyHeld(ShowcaseKey.RightShift);
            return new ShowcaseFreeCameraSample(move, look, fast);
        }

        private static float Axis(IShowcaseInputSource input, ShowcaseKey positive, ShowcaseKey negative)
        {
            float value = 0f;
            if (input.KeyHeld(positive))
            {
                value += 1f;
            }

            if (input.KeyHeld(negative))
            {
                value -= 1f;
            }

            return value;
        }
    }
}
