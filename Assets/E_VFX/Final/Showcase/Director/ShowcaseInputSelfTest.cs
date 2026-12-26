// VFXFinal · WP-P5 · contrato v2-SP
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Autoprueba de la entrada, para la sonda de humo del ejecutable (<see cref="ShowcaseSmokeProbe"/>): con el Input
    /// System aprieta teclas de verdad en un teclado y un mouse VIRTUALES (los dispositivos reales no se tocan) y comprueba
    /// que el showcase reacciona como en Fase 1: flechas, filas 1 a 9 en las dos hileras de teclas, Tab, H, Espacio, y en
    /// cámara libre W, Z, Shift y el mouse con el botón derecho (sin el botón, el mouse no gira). Es lo único que prueba
    /// de punta a punta que "las mismas teclas funcionan" sin una persona delante. Con otro backend no hace nada
    /// (<c>executed = false</c>). Deja al director como estaba. Sólo la usa la sonda; nada la llama en una corrida normal.
    /// </summary>
    public static class ShowcaseInputSelfTest
    {
        /// <summary>Resultado, serializable para el <c>smoke_player.json</c>.</summary>
        [Serializable]
        public sealed class Result
        {
            public bool executed;
            public bool passed;
            public string backend = string.Empty;
            public string detail = string.Empty;
            public List<string> steps = new List<string>();
            public List<string> failures = new List<string>();
        }

#if ENABLE_INPUT_SYSTEM
        private const float HoldSeconds = 0.3f;
        private const float MinMovedMeters = 0.2f;
        private const float MinTurnedDegrees = 1f;

        /// <summary>Corre la autoprueba como corrutina. Nunca lanza: un error queda en <paramref name="result"/>.</summary>
        public static IEnumerator Run(ShowcaseDirector director, ShowcaseInput input, Result result)
        {
            result.backend = input != null ? input.BackendName : string.Empty;
            if (director == null || input == null)
            {
                result.failures.Add("falta la referencia al ShowcaseDirector o al ShowcaseInput (regenerar la escena)");
                result.detail = "sin referencias";
                yield break;
            }

            if (input.BackendName != "InputSystem")
            {
                result.detail = "el backend es " + input.BackendName + ": la autoprueba usa dispositivos virtuales del Input System";
                yield break;
            }

            if (director.Stations.Count < 2)
            {
                result.failures.Add("el director tiene menos de dos estaciones");
                yield break;
            }

            result.executed = true;
            InputSettings settings = InputSystem.settings;
            InputSettings.BackgroundBehavior previousBackground = settings.backgroundBehavior;
            InputSettings.EditorInputBehaviorInPlayMode previousEditor = settings.editorInputBehaviorInPlayMode;
            Keyboard keyboard = null;
            Mouse mouse = null;
            bool paused = director.Paused;
            bool help = director.HelpVisible;
            ShowcaseMode mode = director.Mode;
            int focused = director.FocusedIndex;
            bool setup = false;
            try
            {
                settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                keyboard = InputSystem.AddDevice<Keyboard>("VfxSmokeKeyboard");
                mouse = InputSystem.AddDevice<Mouse>("VfxSmokeMouse");
                keyboard.MakeCurrent();
                mouse.MakeCurrent();
                setup = true;
            }
            catch (Exception exception)
            {
                result.failures.Add("no se pudieron crear los dispositivos virtuales: " + exception.Message);
            }

            if (setup)
            {
                IEnumerator steps = Steps(director, keyboard, mouse, result);
                while (true)
                {
                    object current;
                    try
                    {
                        if (!steps.MoveNext())
                        {
                            break;
                        }

                        current = steps.Current;
                    }
                    catch (Exception exception)
                    {
                        result.failures.Add("excepción en la autoprueba: " + exception.Message);
                        break;
                    }

                    yield return current;
                }
            }

            // Se deja todo como estaba: dispositivos, ajustes del Input System y estado del director.
            try
            {
                if (keyboard != null && keyboard.added)
                {
                    InputSystem.RemoveDevice(keyboard);
                }

                if (mouse != null && mouse.added)
                {
                    InputSystem.RemoveDevice(mouse);
                }

                settings.backgroundBehavior = previousBackground;
                settings.editorInputBehaviorInPlayMode = previousEditor;
                if (director.Rig != null && director.Rig.Mode == CameraRigMode.Free)
                {
                    director.Execute(ShowcaseCommand.FreeCamera, 0);
                }

                director.Paused = paused;
                director.HelpVisible = help;
                director.SetMode(mode);
                director.Focus(focused);
            }
            catch (Exception exception)
            {
                result.failures.Add("no se pudo restaurar el estado: " + exception.Message);
            }

            result.passed = result.executed && result.failures.Count == 0;
            result.detail = result.passed ? result.steps.Count + " pasos correctos" : result.failures.Count + " fallos de " + result.steps.Count + " pasos";
        }

        private static IEnumerator Steps(ShowcaseDirector director, Keyboard keyboard, Mouse mouse, Result result)
        {
            director.SetMode(ShowcaseMode.Single);
            director.Paused = false;
            director.HelpVisible = false;
            director.Focus(0);
            yield return null;

            int row2 = FirstIndexOfRow(director, 2);
            int row0 = FirstIndexOfRow(director, 0);

            // Navegación.
            yield return Tap(keyboard, Key.RightArrow);
            Expect(result, director.FocusedIndex == 1, "flecha derecha enfoca la estación 1 (quedó en " + director.FocusedIndex + ")");
            yield return Tap(keyboard, Key.LeftArrow);
            Expect(result, director.FocusedIndex == 0, "flecha izquierda vuelve a la estación 0 (quedó en " + director.FocusedIndex + ")");
            yield return Tap(keyboard, Key.D);
            Expect(result, director.FocusedIndex == 1, "D enfoca la siguiente fuera de la cámara libre (quedó en " + director.FocusedIndex + ")");
            yield return Tap(keyboard, Key.A);
            Expect(result, director.FocusedIndex == 0, "A vuelve a la anterior fuera de la cámara libre (quedó en " + director.FocusedIndex + ")");

            // Filas: hilera de números y teclado numérico.
            if (row2 >= 0)
            {
                yield return Tap(keyboard, Key.Digit3);
                Expect(result, director.FocusedIndex == row2, "la tecla 3 salta a la fila 3, estación " + row2 + " (quedó en " + director.FocusedIndex + ")");
            }

            yield return Tap(keyboard, Key.Numpad1);
            Expect(result, director.FocusedIndex == row0, "el 1 del teclado numérico salta a la fila 1, estación " + row0 + " (quedó en " + director.FocusedIndex + ")");
            if (row2 >= 0)
            {
                yield return Tap(keyboard, Key.Numpad3);
                Expect(result, director.FocusedIndex == row2, "el 3 del teclado numérico salta a la fila 3, estación " + row2 + " (quedó en " + director.FocusedIndex + ")");
            }

            yield return Tap(keyboard, Key.Digit1);
            Expect(result, director.FocusedIndex == row0, "la tecla 1 salta a la fila 1, estación " + row0 + " (quedó en " + director.FocusedIndex + ")");

            // WP-27: filas de logro (índices 7 y 8 del catálogo): teclas 8 y 9, hilera de números y teclado numérico.
            int row7 = FirstIndexOfRow(director, LogroShowcase.FirstRow);
            int row8 = FirstIndexOfRow(director, LogroShowcase.LastRow);
            Expect(result, row7 >= 0, "el showcase tiene estaciones en la fila 8 (LG-01 a LG-05)");
            Expect(result, row8 >= 0, "el showcase tiene estaciones en la fila 9 (LG-06 a LG-10)");
            if (row7 >= 0)
            {
                yield return Tap(keyboard, Key.Digit8);
                Expect(result, director.FocusedIndex == row7, "la tecla 8 salta a la fila 8, estación " + row7 + " (quedó en " + director.FocusedIndex + ")");
                yield return Tap(keyboard, Key.Digit1);
                yield return Tap(keyboard, Key.Numpad8);
                Expect(result, director.FocusedIndex == row7, "el 8 del teclado numérico salta a la fila 8, estación " + row7 + " (quedó en " + director.FocusedIndex + ")");
            }

            if (row8 >= 0)
            {
                yield return Tap(keyboard, Key.Digit9);
                Expect(result, director.FocusedIndex == row8, "la tecla 9 salta a la fila 9, estación " + row8 + " (quedó en " + director.FocusedIndex + ")");
                yield return Tap(keyboard, Key.Digit1);
                yield return Tap(keyboard, Key.Numpad9);
                Expect(result, director.FocusedIndex == row8, "el 9 del teclado numérico salta a la fila 9, estación " + row8 + " (quedó en " + director.FocusedIndex + ")");
                yield return Tap(keyboard, Key.Digit1);
            }

            // Interruptores.
            yield return Tap(keyboard, Key.Tab);
            Expect(result, director.Mode == ShowcaseMode.All, "Tab pasa a Ver todos");
            yield return Tap(keyboard, Key.Tab);
            Expect(result, director.Mode == ShowcaseMode.Single, "Tab vuelve a Uno por uno");
            yield return Tap(keyboard, Key.H);
            Expect(result, director.HelpVisible, "H muestra la ayuda");
            yield return Tap(keyboard, Key.H);
            Expect(result, !director.HelpVisible, "H oculta la ayuda");
            yield return Tap(keyboard, Key.Space);
            Expect(result, director.Paused, "Espacio pausa");
            yield return Tap(keyboard, Key.Space);
            Expect(result, !director.Paused, "Espacio reanuda");

            // Cámara libre: C entra; W y Z mueven; Shift acelera; el mouse sólo gira con el botón derecho.
            yield return Tap(keyboard, Key.C);
            Expect(result, director.Rig != null && director.Rig.Mode == CameraRigMode.Free, "C entra en la cámara libre");
            if (director.Rig != null && director.Rig.Mode == CameraRigMode.Free)
            {
                Vector3 before = director.Rig.Position;
                yield return Hold(keyboard, mouse, HoldSeconds, new[] { Key.W }, Vector2.zero, false);
                float walked = (director.Rig.Position - before).magnitude;
                Expect(result, walked > MinMovedMeters, "W avanza la cámara libre (" + walked.ToString("0.00") + " m)");

                before = director.Rig.Position;
                yield return Hold(keyboard, mouse, HoldSeconds, new[] { Key.W, Key.LeftShift }, Vector2.zero, false);
                float ran = (director.Rig.Position - before).magnitude;
                Expect(result, ran > MinMovedMeters, "W con Shift avanza la cámara libre (" + ran.ToString("0.00") + " m)");

                before = director.Rig.Position;
                yield return Hold(keyboard, mouse, HoldSeconds, new[] { Key.Z }, Vector2.zero, false);
                float rose = director.Rig.Position.y - before.y;
                Expect(result, rose > MinMovedMeters, "Z sube la cámara libre (" + rose.ToString("0.00") + " m)");

                Quaternion rotation = director.Rig.Rotation;
                yield return Hold(keyboard, mouse, HoldSeconds, new Key[0], new Vector2(20f, 0f), false);
                float idle = Quaternion.Angle(rotation, director.Rig.Rotation);
                Expect(result, idle < 0.01f, "el mouse sin el botón derecho no gira la cámara (" + idle.ToString("0.000") + " grados)");

                rotation = director.Rig.Rotation;
                yield return Hold(keyboard, mouse, HoldSeconds, new Key[0], new Vector2(20f, 0f), true);
                float turned = Quaternion.Angle(rotation, director.Rig.Rotation);
                Expect(result, turned > MinTurnedDegrees, "el botón derecho y el mouse giran la cámara (" + turned.ToString("0.0") + " grados)");
            }

            yield return Tap(keyboard, Key.C);
            Expect(result, director.Rig == null || director.Rig.Mode != CameraRigMode.Free, "C sale de la cámara libre");
        }

        /// <summary>Aprieta y suelta una tecla; al volver, el cuadro que la vio ya pasó.</summary>
        private static IEnumerator Tap(Keyboard keyboard, Key key)
        {
            if (Keyboard.current != keyboard)
            {
                keyboard.MakeCurrent();
            }

            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
            yield return null;
        }

        /// <summary>Mantiene teclas (y el mouse moviéndose, con o sin el botón derecho) durante unos segundos reales.</summary>
        private static IEnumerator Hold(Keyboard keyboard, Mouse mouse, float seconds, Key[] keys, Vector2 delta, bool rightButton)
        {
            float until = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < until)
            {
                if (Keyboard.current != keyboard)
                {
                    keyboard.MakeCurrent();
                }

                if (Mouse.current != mouse)
                {
                    mouse.MakeCurrent();
                }

                InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
                MouseState state = new MouseState { position = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f), delta = delta };
                if (rightButton)
                {
                    state = state.WithButton(MouseButton.Right);
                }

                InputSystem.QueueStateEvent(mouse, state);
                yield return null;
            }

            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            InputSystem.QueueStateEvent(mouse, new MouseState { position = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f) });
            yield return null;
            yield return null;
        }

        private static int FirstIndexOfRow(ShowcaseDirector director, int row)
        {
            IReadOnlyList<StationRoot> list = director.Stations;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && list[i].Row == row)
                {
                    return i;
                }
            }

            return -1;
        }

        private static void Expect(Result result, bool condition, string label)
        {
            result.steps.Add((condition ? "OK · " : "FALLA · ") + label);
            if (!condition)
            {
                result.failures.Add(label);
            }
        }
#else
        /// <summary>Sin Input System compilado no hay dispositivos virtuales: no se ejecuta.</summary>
        public static IEnumerator Run(ShowcaseDirector director, ShowcaseInput input, Result result)
        {
            result.backend = input != null ? input.BackendName : string.Empty;
            result.detail = "el proyecto no compila el Input System: la autoprueba no se ejecuta";
            yield break;
        }
#endif
    }
}
