namespace SP.Simulacion
{
    // Punto unico de simulacion de los sistemas de la fase total (plan 14.1): WorldSimulationDriver.Step lo llama una vez
    // por paso, despues de los soldados. Cada modulo agrega aca su linea.
    public static class SimulacionTotal
    {
        public static void Tick(float dt)
        {
            if (dt <= 0f) return;
            SP.Ai.Goap.ServicioGoap.Bombear(SP.Ai.Goap.ServicioGoap.PresupuestoPorCuadro);   // planes pedidos en este paso
            SP.Ai.Goap.ActivadorGoap.RegistrarPlanes();
        }
    }
}
