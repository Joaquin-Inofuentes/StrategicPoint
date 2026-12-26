// VFXFinal · WP-13 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Algo que tiene que volver a mirar el mundo cuando cambia de golpe: terminó de cargar un sector aditivo, se
    /// restauró una partida o hubo un salto de fase. Lo usan los enganches a eventos de instancia (las instancias
    /// pueden ser otras) y la memoria de objetos de las sondas.
    /// </summary>
    public interface ISpWorldListener
    {
        /// <summary>El mundo cambió: volver a buscar instancias y olvidar referencias viejas.</summary>
        void OnWorldChanged();
    }
}
