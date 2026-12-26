// VFXFinal · WP-P5 · contrato v2-SP · WP-27: filas 8 y 9 (logros)
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// La tabla de teclas del showcase (<see cref="ShowcaseInputMapper"/>) con una entrada falsa y un sink falso: sin
    /// escena, sin dispositivos y sin Unity (corre también en VfxTestRunner). Es lo que garantiza que el cambio de Input
    /// Manager a Input System no cambió ninguna tecla de Fase 1; que el backend real lea bien se prueba en el ejecutable
    /// (<see cref="ShowcaseInputSelfTest"/>).
    /// </summary>
    [TestFixture]
    [Category("Showcase")]
    public sealed class ShowcaseInputMapperTests
    {
        private FakeInput _input;
        private FakeSink _sink;

        [SetUp]
        public void SetUp()
        {
            _input = new FakeInput();
            _sink = new FakeSink();
        }

        [TestCase(ShowcaseKey.Tab, ShowcaseCommand.ToggleMode)]
        [TestCase(ShowcaseKey.RightArrow, ShowcaseCommand.Next)]
        [TestCase(ShowcaseKey.LeftArrow, ShowcaseCommand.Previous)]
        [TestCase(ShowcaseKey.D, ShowcaseCommand.Next)]
        [TestCase(ShowcaseKey.A, ShowcaseCommand.Previous)]
        [TestCase(ShowcaseKey.Space, ShowcaseCommand.PauseResume)]
        [TestCase(ShowcaseKey.R, ShowcaseCommand.RestartLoop)]
        [TestCase(ShowcaseKey.E, ShowcaseCommand.Interact)]
        [TestCase(ShowcaseKey.T, ShowcaseCommand.Tour)]
        [TestCase(ShowcaseKey.C, ShowcaseCommand.FreeCamera)]
        [TestCase(ShowcaseKey.F, ShowcaseCommand.ToggleFichas)]
        [TestCase(ShowcaseKey.H, ShowcaseCommand.Help)]
        public void Key_PublishesItsCommand(ShowcaseKey key, ShowcaseCommand expected)
        {
            _input.Down(key);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands(new Sent(expected, 0));
        }

        [Test]
        public void LeftClick_Interacts()
        {
            _input.ClickDown(0);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands(new Sent(ShowcaseCommand.Interact, 0));
        }

        [Test]
        public void RightAndMiddleClick_DoNothing()
        {
            _input.ClickDown(1);
            _input.ClickDown(2);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands();
        }

        [Test]
        public void ETogetherWithClick_InteractsOnce()
        {
            _input.Down(ShowcaseKey.E);
            _input.ClickDown(0);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands(new Sent(ShowcaseCommand.Interact, 0));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(7)]
        [TestCase(8)]
        public void Rows_DigitAndKeypadJumpToTheSameRow(int row)
        {
            _input.Down(ShowcaseKey.Digit1 + row);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands(new Sent(ShowcaseCommand.GotoRow, row));

            _sink.Sent.Clear();
            _input.Clear();
            _input.Down(ShowcaseKey.Keypad1 + row);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands(new Sent(ShowcaseCommand.GotoRow, row));
        }

        [Test]
        public void RowKeys_AreNineAndConsecutive()
        {
            Assert.AreEqual(9, ShowcaseInputMapper.RowCount);
            Assert.AreEqual((int)ShowcaseKey.Digit9, (int)ShowcaseKey.Digit1 + 8);
            Assert.AreEqual((int)ShowcaseKey.Keypad9, (int)ShowcaseKey.Keypad1 + 8);
        }

        [Test]
        public void RowKeys8And9_JumpToTheLogroRows()
        {
            _input.Down(ShowcaseKey.Digit8);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands(new Sent(ShowcaseCommand.GotoRow, LogroShowcase.FirstRow));

            _sink.Sent.Clear();
            _input.Clear();
            _input.Down(ShowcaseKey.Keypad9);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands(new Sent(ShowcaseCommand.GotoRow, LogroShowcase.LastRow));
        }

        [Test]
        public void FreeCamera_AAndDStopNavigating_ArrowsStillNavigate()
        {
            _input.Down(ShowcaseKey.A);
            _input.Down(ShowcaseKey.D);
            ShowcaseInputMapper.PollCommands(_input, _sink, true);
            AssertCommands();

            _input.Down(ShowcaseKey.RightArrow);
            _input.Down(ShowcaseKey.LeftArrow);
            ShowcaseInputMapper.PollCommands(_input, _sink, true);
            AssertCommands(new Sent(ShowcaseCommand.Next, 0), new Sent(ShowcaseCommand.Previous, 0));
        }

        [Test]
        public void SeveralKeysInOneFrame_KeepTheFaseUnoOrder()
        {
            _input.Down(ShowcaseKey.H);
            _input.Down(ShowcaseKey.Digit3);
            _input.Down(ShowcaseKey.RightArrow);
            _input.Down(ShowcaseKey.Tab);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands(new Sent(ShowcaseCommand.ToggleMode, 0), new Sent(ShowcaseCommand.Next, 0),
                new Sent(ShowcaseCommand.GotoRow, 2), new Sent(ShowcaseCommand.Help, 0));
        }

        [Test]
        public void HeldKeys_DoNotRepeatCommands()
        {
            _input.Hold(ShowcaseKey.Tab);
            _input.Hold(ShowcaseKey.Space);
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands();
        }

        [Test]
        public void NothingPressed_NothingSent()
        {
            ShowcaseInputMapper.PollCommands(_input, _sink, false);
            AssertCommands();
        }

        [Test]
        public void NullInputOrSink_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => ShowcaseInputMapper.PollCommands(null, _sink, false));
            Assert.DoesNotThrow(() => ShowcaseInputMapper.PollCommands(_input, null, false));
            ShowcaseFreeCameraSample sample = ShowcaseInputMapper.PollFreeCamera(null);
            Assert.AreEqual(Vector3.zero, sample.Move);
        }

        [Test]
        public void FreeCamera_MovesWithWasdAndQz()
        {
            _input.Hold(ShowcaseKey.D);
            _input.Hold(ShowcaseKey.Z);
            _input.Hold(ShowcaseKey.W);
            ShowcaseFreeCameraSample sample = ShowcaseInputMapper.PollFreeCamera(_input);
            Assert.AreEqual(new Vector3(1f, 1f, 1f), sample.Move, "D derecha, Z sube, W adelante");

            _input.Clear();
            _input.Hold(ShowcaseKey.A);
            _input.Hold(ShowcaseKey.Q);
            _input.Hold(ShowcaseKey.S);
            sample = ShowcaseInputMapper.PollFreeCamera(_input);
            Assert.AreEqual(new Vector3(-1f, -1f, -1f), sample.Move, "A izquierda, Q baja, S atrás");
        }

        [Test]
        public void FreeCamera_OppositeKeysCancel()
        {
            _input.Hold(ShowcaseKey.W);
            _input.Hold(ShowcaseKey.S);
            Assert.AreEqual(0f, ShowcaseInputMapper.PollFreeCamera(_input).Move.z);
        }

        [Test]
        public void FreeCamera_ShiftIsFast_EitherSide()
        {
            Assert.IsFalse(ShowcaseInputMapper.PollFreeCamera(_input).Fast);
            _input.Hold(ShowcaseKey.LeftShift);
            Assert.IsTrue(ShowcaseInputMapper.PollFreeCamera(_input).Fast);
            _input.Clear();
            _input.Hold(ShowcaseKey.RightShift);
            Assert.IsTrue(ShowcaseInputMapper.PollFreeCamera(_input).Fast);
        }

        [Test]
        public void FreeCamera_MouseLooksOnlyWithTheRightButton()
        {
            _input.Look = new Vector2(3f, -2f);
            Assert.AreEqual(Vector2.zero, ShowcaseInputMapper.PollFreeCamera(_input).Look, "sin el botón derecho no gira");

            _input.HoldClick(1);
            Assert.AreEqual(new Vector2(3f, -2f), ShowcaseInputMapper.PollFreeCamera(_input).Look);
        }

        [Test]
        public void EveryKey_HasAnEquivalentInTheCompiledBackend_AndTheyAreDistinct()
        {
            var seen = new Dictionary<string, ShowcaseKey>();
            foreach (ShowcaseKey key in (ShowcaseKey[])Enum.GetValues(typeof(ShowcaseKey)))
            {
                if (key == ShowcaseKey.None)
                {
                    continue;
                }

                string name = MappedNameInCompiledBackend(key);
                if (name == null)
                {
                    Assert.Pass("el proyecto no compila ningún backend de entrada: nada que mapear");
                }

                Assert.IsNotEmpty(name, key + " no tiene tecla equivalente");
                if (seen.TryGetValue(name, out ShowcaseKey other))
                {
                    Assert.Fail(key + " y " + other + " mapean a la misma tecla " + name);
                }

                seen.Add(name, key);
            }
        }

        [Test]
        public void AutoBackend_NameMatchesWhatIsCreated()
        {
            IShowcaseInputSource source = ShowcaseInputSources.Create();
            Assert.IsNotNull(source);
            Assert.AreEqual(ShowcaseInputSources.AutoBackendName, source.BackendName);
            Assert.GreaterOrEqual(Array.IndexOf(new[] { "InputSystem", "Legacy", "None" }, source.BackendName), 0, source.BackendName);
        }

        [Test]
        public void NullSource_ReportsNothing()
        {
            var source = new NullInputSource();
            Assert.IsFalse(source.KeyDown(ShowcaseKey.Tab));
            Assert.IsFalse(source.KeyHeld(ShowcaseKey.W));
            Assert.IsFalse(source.MouseButtonDown(0));
            Assert.IsFalse(source.MouseButtonHeld(1));
            Assert.AreEqual(Vector2.zero, source.LookDelta());
        }

        /// <summary>Nombre de la tecla equivalente en el backend compilado, o null si no hay ninguno.</summary>
        private static string MappedNameInCompiledBackend(ShowcaseKey key)
        {
#if ENABLE_INPUT_SYSTEM
            return InputSystemInputSource.MappedName(key);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return LegacyInputSource.MappedName(key);
#else
            return null;
#endif
        }

        private void AssertCommands(params Sent[] expected)
        {
            Assert.AreEqual(expected.Length, _sink.Sent.Count, "comandos publicados: " + string.Join(", ", _sink.Sent));
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i].Command, _sink.Sent[i].Command, "comando " + i);
                Assert.AreEqual(expected[i].Argument, _sink.Sent[i].Argument, "argumento del comando " + i);
            }
        }

        private readonly struct Sent
        {
            public readonly ShowcaseCommand Command;
            public readonly int Argument;

            public Sent(ShowcaseCommand command, int argument)
            {
                Command = command;
                Argument = argument;
            }

            public override string ToString()
            {
                return Command + "(" + Argument + ")";
            }
        }

        private sealed class FakeSink : IShowcaseCommandSink
        {
            public readonly List<Sent> Sent = new List<Sent>();

            public void Execute(ShowcaseCommand command, int argument)
            {
                Sent.Add(new Sent(command, argument));
            }
        }

        private sealed class FakeInput : IShowcaseInputSource
        {
            private readonly HashSet<ShowcaseKey> _down = new HashSet<ShowcaseKey>();
            private readonly HashSet<ShowcaseKey> _held = new HashSet<ShowcaseKey>();
            private readonly HashSet<int> _clickDown = new HashSet<int>();
            private readonly HashSet<int> _clickHeld = new HashSet<int>();

            public Vector2 Look;

            public string BackendName => "Fake";

            public void Down(ShowcaseKey key)
            {
                _down.Add(key);
                _held.Add(key);
            }

            public void Hold(ShowcaseKey key)
            {
                _held.Add(key);
            }

            public void ClickDown(int button)
            {
                _clickDown.Add(button);
                _clickHeld.Add(button);
            }

            public void HoldClick(int button)
            {
                _clickHeld.Add(button);
            }

            public void Clear()
            {
                _down.Clear();
                _held.Clear();
                _clickDown.Clear();
                _clickHeld.Clear();
            }

            public bool KeyDown(ShowcaseKey key)
            {
                return _down.Contains(key);
            }

            public bool KeyHeld(ShowcaseKey key)
            {
                return _held.Contains(key);
            }

            public bool MouseButtonDown(int button)
            {
                return _clickDown.Contains(button);
            }

            public bool MouseButtonHeld(int button)
            {
                return _clickHeld.Contains(button);
            }

            public Vector2 LookDelta()
            {
                return Look;
            }
        }
    }
}
