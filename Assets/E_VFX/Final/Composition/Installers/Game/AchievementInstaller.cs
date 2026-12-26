// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Game;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="AchievementModel"/>: los doce logros (LG-09).
    /// Instalador por código (lo usan <see cref="AchievementModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// Con <c>IAchievementStore</c> en los puertos, se lo pasa al modelo y publica
    /// <c>AchievementProfileLoaded(store.UnlockedMask)</c> al instalar (contrato v2-SP, 8).
    /// </summary>
    public sealed class AchievementInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "Achievement";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 76;

        private readonly AchievementSettings _settings;

        public AchievementInstaller(AchievementSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public AchievementInstaller()
            : this(AchievementSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public AchievementSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            IAchievementStore store = GameInstallSupport.OptionalPort<IAchievementStore>(context);
            var model = new AchievementModel(context.Domain, context.Clock, store, _settings);
            context.Own(model);
            if (store != null)
            {
                context.Domain.Publish(new AchievementProfileLoaded(store.UnlockedMask));
            }
        }
    }
}
