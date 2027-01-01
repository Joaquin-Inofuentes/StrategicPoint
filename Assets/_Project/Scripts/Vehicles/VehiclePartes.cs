namespace SP.Vehicles
{
    // Arma las partes de Vehicle, de las que no dependen de nadie a las demas. Solo la usa la fachada.
    internal sealed class VehiclePartes
    {
        internal readonly VehiclePintura pintura;
        internal readonly VehicleTorretas torretas;
        internal readonly VehicleAbordaje abordaje;
        internal readonly VehicleSubida subida;
        internal readonly VehicleAsientos asientos;
        internal readonly VehicleDestruccion destruccion;
        internal readonly VehicleDano dano;

        internal VehiclePartes(Vehicle m, VehicleEstado e)
        {
            pintura = new VehiclePintura(m, e);
            torretas = new VehicleTorretas(m, e);
            abordaje = new VehicleAbordaje(m, e);
            subida = new VehicleSubida(m, e, abordaje);
            asientos = new VehicleAsientos(m, e, pintura, abordaje, subida);
            destruccion = new VehicleDestruccion(m, e, pintura, asientos);
            dano = new VehicleDano(m, e, pintura, destruccion);
        }
    }
}
