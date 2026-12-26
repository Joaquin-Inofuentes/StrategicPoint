// VFXFinal · WP-15 · contrato v1
namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Donde un proveedor de puertos (MockWorld en Fase 1, adaptadores legacy en Fase 2) registra sus
    /// implementaciones. La clave es el tipo <typeparamref name="T"/> EXACTO: registrar siempre por la interfaz,
    /// <c>registry.Register&lt;ISurfaceProbe&gt;(this)</c>; <c>Register(this)</c> lo registraría por la clase concreta.
    /// </summary>
    public interface IPortRegistry
    {
        void Register<T>(T implementation) where T : class;
    }
}
