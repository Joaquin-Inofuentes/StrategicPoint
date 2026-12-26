// VFXFinal · WP-11 · contrato v2-SP
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Los doce instaladores de modelos del juego con sus ajustes por defecto, en orden de instalación. Para componer
    /// por código y para las pruebas; en el juego se usan los assets (<c>…ModelInstaller</c>).
    /// </summary>
    public static class GameInstallers
    {
        /// <summary>Claves de los modelos del juego, en orden de instalación.</summary>
        public static IReadOnlyList<string> Keys => new[]
        {
            VitalsMirrorInstaller.ModelKey,
            CombustionMirrorInstaller.ModelKey,
            DestructibleMirrorInstaller.ModelKey,
            ExplosionMirrorInstaller.ModelKey,
            GrenadeMirrorInstaller.ModelKey,
            StreakMirrorInstaller.ModelKey,
            ObjectiveMirrorInstaller.ModelKey,
            LevelSegmentInstaller.ModelKey,
            HitAttributionInstaller.ModelKey,
            PickupInstaller.ModelKey,
            ScoreInstaller.ModelKey,
            AchievementInstaller.ModelKey
        };

        /// <summary>Una lista nueva con los doce instaladores por código, con ajustes por defecto.</summary>
        public static List<IInstaller> CreateDefaults()
        {
            return new List<IInstaller>
            {
                new VitalsMirrorInstaller(),
                new CombustionMirrorInstaller(),
                new DestructibleMirrorInstaller(),
                new ExplosionMirrorInstaller(),
                new GrenadeMirrorInstaller(),
                new StreakMirrorInstaller(),
                new ObjectiveMirrorInstaller(),
                new LevelSegmentInstaller(),
                new HitAttributionInstaller(),
                new PickupInstaller(),
                new ScoreInstaller(),
                new AchievementInstaller(),
            };
        }
    }
}
