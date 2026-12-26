// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>Datos de diagnóstico de un bus. Sólo para tests y para el visor de eventos del showcase.</summary>
    public interface IBusDiagnostics
    {
        /// <summary>Suscripciones activas (todas las de todos los tipos de mensaje).</summary>
        int SubscriptionCount { get; }

        /// <summary>Mensajes despachados desde que se creó el bus (los descartados por la regla B3 no cuentan).</summary>
        long PublishedCount { get; }

        /// <summary>
        /// Se dispara una vez por mensaje, justo antes de entregarlo a sus handlers, con el tipo del mensaje.
        /// Una excepción en un oyente de este evento se registra y no corta el despacho.
        /// </summary>
        event System.Action<System.Type> Published;
    }
}
