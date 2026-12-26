// VFXFinal · WP-28 · efectos de cursada (U-03)
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada.Model;
using DaVinci.VFXFinal.Events.Cues;

namespace DaVinci.VFXFinal.Cursada.Controller
{
    /// <summary>
    /// Atiende <see cref="CursadaPostCue"/>: pide la intensidad al modelo y, en cada Tick, vuelca los cambios a la salida.
    /// Es el adaptador al bus de cues de las pasadas de cursada (no conoce URP).
    /// </summary>
    public sealed class CursadaPostController : ITickable, IDisposable
    {
        private readonly CursadaPassModel _model;
        private readonly ICursadaPassOutput _output;
        private readonly ISubscription _subscription;
        private bool _disposed;
        private bool _dirty = true;

        public CursadaPostController(ICueBus cues, ICursadaPassOutput output, CursadaPassModel model)
        {
            if (cues == null)
            {
                throw new ArgumentNullException(nameof(cues));
            }

            _output = output ?? throw new ArgumentNullException(nameof(output));
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _subscription = cues.Subscribe<CursadaPostCue>(OnCue);
        }

        public CursadaPassModel Model => _model;

        public void Tick(float deltaTime)
        {
            if (_disposed)
            {
                return;
            }

            if (_model.Step(deltaTime) || _dirty)
            {
                Flush();
                _dirty = false;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscription.Dispose();
            for (int i = 0; i < CursadaPassModel.PassCount; i++)
            {
                _output.Apply((CursadaPass)i, false, 0f);
            }
        }

        private void OnCue(in CursadaPostCue cue)
        {
            _model.Request(cue.Pass, cue.On, cue.Amount01);
        }

        private void Flush()
        {
            for (int i = 0; i < CursadaPassModel.PassCount; i++)
            {
                var pass = (CursadaPass)i;
                _output.Apply(pass, _model.Visible(pass), _model.Shown(pass));
            }
        }
    }
}
