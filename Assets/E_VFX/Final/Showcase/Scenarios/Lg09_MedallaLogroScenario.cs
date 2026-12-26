// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Estación LG-09 (fila 8, columna 3, Tarima; loop 10 s): recorre los doce logros y los tres niveles con los modelos
    /// reales de WP-11. Cada vuelta vacía la máscara de logros (<c>AchievementProfileLoaded(0)</c>), anuncia el jugador y
    /// desbloquea cuatro logros, uno cada <see cref="Spacing"/> segundos (más que el turno de 2,4 s del controller: cada
    /// medalla se ve entera). Las vueltas rotan entre tres grupos, así en tres vueltas salen los doce emblemas, y cada
    /// grupo trae bronce, plata y oro. Tecla E: desbloquea el logro siguiente de la lista completa.
    /// </summary>
    public sealed class Lg09_MedallaLogroScenario : TimelineScenario
    {
        public const float ResetAt = 0.05f;
        public const float FirstAt = 0.4f;
        public const float Spacing = 2.4f;
        public const int PerLoop = 4;

        /// <summary>Los tres grupos (orden de las vueltas). Cada uno mezcla los tres niveles.</summary>
        public static readonly AchievementId[] Order =
        {
            AchievementId.PrimeraSangre, AchievementId.Apagon, AchievementId.Cazatanques, AchievementId.Furia,
            AchievementId.DobleBaja, AchievementId.Tirador, AchievementId.TripleBaja, AchievementId.Derribatorres,
            AchievementId.Demoledor, AchievementId.Granadero, AchievementId.Medico, AchievementId.Veterano,
        };

        private int _loop = -1;
        private int _serial;
        private int _interaction;

        /// <summary>Vuelta en curso (0, 1, 2, 3...).</summary>
        public int Loop => _loop;

        /// <summary>Logro que desbloquea el paso <paramref name="step"/> (0..3) de la vuelta <paramref name="loop"/>.</summary>
        public static AchievementId AchievementFor(int loop, int step)
        {
            int group = ((loop % 3) + 3) % 3;
            return Order[group * PerLoop + (step % PerLoop)];
        }

        protected override void Build()
        {
            _loop++;
            int loop = _loop;
            At(ResetAt, () =>
            {
                Lg09_AchievementRecipes.ResetUnlocked(Context.Domain);
                Lg09_AchievementRecipes.AnnouncePlayer(Context.Domain);
            });
            for (int step = 0; step < PerLoop; step++)
            {
                AchievementId id = AchievementFor(loop, step);
                At(FirstAt + step * Spacing, () => Unlock(id));
            }
        }

        protected override void OnInteraction()
        {
            AchievementId id = Order[_interaction % Order.Length];
            _interaction++;
            Lg09_AchievementRecipes.ResetUnlocked(Context.Domain);
            Lg09_AchievementRecipes.AnnouncePlayer(Context.Domain);
            Unlock(id);
        }

        private void Unlock(AchievementId id)
        {
            Lg09_AchievementRecipes.Publish(Context.Domain, id, _serial++, Context.Anchors.Center);
        }
    }
}
