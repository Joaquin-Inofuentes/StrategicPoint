// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>Algo que avanza en el tiempo. Lo llama el ámbito una vez por cuadro: reloj, planificador, tickables.</summary>
    public interface ITickable
    {
        void Tick(float deltaTime);
    }
}
