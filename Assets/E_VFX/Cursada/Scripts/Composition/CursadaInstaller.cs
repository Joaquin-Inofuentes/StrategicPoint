// VFXFinal · WP-28 · efectos de cursada (U-03)
using System;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Cursada.Controller;
using DaVinci.VFXFinal.Cursada.Model;

namespace DaVinci.VFXFinal.Cursada.Composition
{
    /// <summary>
    /// Instala las pasadas de cursada en un ámbito: el controller que atiende <c>CursadaPostCue</c> hacia la salida
    /// (vista URP) y, si se pide, el director que publica esos cues desde los hechos del juego. La salida se crea fuera
    /// (necesita el binding de assets) y el ámbito la libera al final, después de apagar las pasadas.
    /// </summary>
    public sealed class CursadaInstaller : IInstaller
    {
        public const string ModelKey = "Cursada";
        public const int InstallOrder = 190;

        private readonly ICursadaPassOutput _output;
        private readonly CursadaPassSettings _settings;
        private readonly bool _withDirector;

        public CursadaInstaller(ICursadaPassOutput output, CursadaPassSettings settings, bool withDirector)
        {
            _output = output ?? throw new ArgumentNullException(nameof(output));
            _settings = settings ?? CursadaPassSettings.CreateDefault();
            _withDirector = withDirector;
        }

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            if (_output is IDisposable ownedOutput)
            {
                context.Own(ownedOutput);
            }

            var controller = new CursadaPostController(context.Cues, _output, new CursadaPassModel(_settings));
            context.Own(controller);
            context.AddTickable(controller);

            if (_withDirector)
            {
                var director = new CursadaPostDirector(context.Domain, context.Cues, _settings);
                context.Own(director);
                context.AddTickable(director);
            }
        }
    }
}
