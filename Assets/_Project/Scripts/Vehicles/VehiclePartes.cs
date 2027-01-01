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

        internal VehiclePartes(Vehicle m)
        {
            pintura = new VehiclePintura(m);
            torretas = new VehicleTorretas(m);
            abordaje = new VehicleAbordaje(m);
            subida = new VehicleSubida(m, abordaje);
            asientos = new VehicleAsientos(m, pintura, abordaje, subida);
            destruccion = new VehicleDestruccion(m, pintura, asientos);
            dano = new VehicleDano(m, pintura, destruccion);
        }
    }
}
