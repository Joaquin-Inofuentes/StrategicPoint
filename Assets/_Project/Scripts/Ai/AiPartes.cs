namespace SP.Ai
{
    // Arma las partes de AiBrain, de las que no dependen de nadie a las demas. Una vez por soldado. Solo la usa la fachada.
    internal sealed class AiPartes
    {
        internal readonly AiCoberturaCiclo ciclo;
        internal readonly AiCoberturaPuesto puesto;
        internal readonly AiCoberturaBusqueda busqueda;
        internal readonly AiRepliegue repliegue;

        internal AiPartes(AiBrain m)
        {
            ciclo = new AiCoberturaCiclo(m);
            puesto = new AiCoberturaPuesto(m, ciclo);
            busqueda = new AiCoberturaBusqueda(m, puesto);
            repliegue = new AiRepliegue(m, puesto);
        }
    }
}
