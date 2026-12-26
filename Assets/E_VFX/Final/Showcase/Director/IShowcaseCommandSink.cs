// VFXFinal · WP-18 · contrato v1
namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Destino de los comandos del showcase. Lo implementa <see cref="ShowcaseDirector"/>; lo llaman
    /// <see cref="ShowcaseInput"/> (teclado) y los tests (directo, sin teclado).
    /// </summary>
    public interface IShowcaseCommandSink
    {
        /// <param name="command">Comando.</param>
        /// <param name="argument">Sólo lo usa <see cref="ShowcaseCommand.GotoRow"/> (índice de fila); el resto lo ignora.</param>
        void Execute(ShowcaseCommand command, int argument);
    }
}
