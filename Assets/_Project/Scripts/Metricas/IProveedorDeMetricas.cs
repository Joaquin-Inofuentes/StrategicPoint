namespace SP.Metricas
{
    // Adonde van los eventos. El juego no conoce esta interfaz: publica en MetricasBus, el ControladorDeMetricas arma el
    // evento y se lo da a un ProxyDeMetricas, que es quien habla con el proveedor de verdad (Unity Analytics, registro
    // local, uno falso para pruebas; mañana Cloudflare u otra nube). Para sumar una nube: una clase que implemente esto
    // y una linea en FabricaDeProveedores; se elige en Resources/Metricas/metricas_config.json.
    public interface IProveedorDeMetricas
    {
        string Nombre { get; }
        bool Listo { get; }          // puede recibir eventos ahora (p. ej. el SDK ya termino de iniciar)
        bool NecesitaRed { get; }    // si es true, el proxy guarda los eventos mientras no haya conexion
        void Iniciar(ConfiguracionDeMetricas configuracion);
        void Consentimiento(bool activo);   // false: cortar la recoleccion del todo
        void Enviar(EventoDeMetricas evento);
        void Vaciar();               // empujar lo pendiente (al cerrar)
    }
}
