// VFXFinal · WP-10 · contrato v2-SP
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Logros desbloqueados del jugador. Se guardan en el archivo de ajustes (<c>vfxfinal_ajustes.json</c>), nunca en
    /// la partida del juego ni en <c>PlayerPrefs</c> (regla I-14). Lo implementa el servicio de ajustes (WP-14); al
    /// armar el ámbito, el instalador de logros publica <c>AchievementProfileLoaded(UnlockedMask)</c>.
    /// </summary>
    public interface IAchievementStore
    {
        /// <summary>Bit i encendido = <see cref="AchievementId"/> i desbloqueado.</summary>
        int UnlockedMask { get; }

        /// <summary>Marca el logro y lo guarda. false si ya estaba desbloqueado.</summary>
        bool MarkUnlocked(AchievementId id);

        /// <summary>Borra todos los logros ("Reiniciar logros" del panel).</summary>
        void ResetAll();
    }
}
