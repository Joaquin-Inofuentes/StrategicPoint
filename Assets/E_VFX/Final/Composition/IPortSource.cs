// VFXFinal · WP-15 · contrato v1
namespace DaVinci.VFXFinal.Composition
{
    /// <summary>Algo que registra puertos en un ámbito. <see cref="PortsProviderBehaviour"/> también lo implementa.</summary>
    public interface IPortSource
    {
        void Register(IPortRegistry registry);
    }
}
