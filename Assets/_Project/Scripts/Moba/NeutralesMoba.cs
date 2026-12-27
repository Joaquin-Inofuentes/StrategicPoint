using UnityEngine;

namespace SP.Moba
{
    // Lo que la simulacion necesita saber de un neutral de campamento. Sin escena: el cuerpo se arma aparte (VistaMoba.CuerpoDeNeutral).
    // La vida y el dano son los del minuto 0: la simulacion los hace crecer un 5 % por minuto.
    public sealed class NeutralMoba
    {
        public string Id = "chatarrero";          // id del tipo (el del bestiario, si viene de ahi)
        public string Nombre = "Chatarrero";
        public float Vida = 900f, Dano = 38f, Alcance = 2f, Periodo = 1.4f, Velocidad = 4f, Armadura = 15f, Radio = 1.2f;
        public int Cantidad = 1;                  // cuantos aparecen juntos en el campamento (1 a 3: el tope es 12 entre los cuatro)
        public float Reaparicion = 70f;           // segundos desde que se vacia el campamento

        // Premio por cada uno: oro para quien lo remata y experiencia repartida entre los heroes cercanos.
        public float Oro = 90f;
        public int Experiencia = 150;

        // Ventaja temporal para todo el equipo al vaciar el campamento (VentajaSegundos = 0: sin ventaja).
        public float VentajaSegundos, VentajaFuerza, VentajaVelocidad, VentajaArmadura;
    }

    // puesto: 0 o 1. Cada puesto existe una vez de cada lado del mapa (campamentos espejados), asi que lo que devuelva vale
    // para los dos bandos. aparicion: cuantas veces ya aparecio ese campamento. Debe ser determinista (sin azar propio).
    public delegate NeutralMoba ProveedorDeNeutrales(int puesto, int aparicion);

    public static class NeutralesMoba
    {
        // Registrar en BeforeSceneLoad o despues. Con null salen los chatarreros.
        public static ProveedorDeNeutrales Proveedor;
        static readonly NeutralMoba chatarrero = new NeutralMoba();

        public static NeutralMoba Para(int puesto, int aparicion) => Proveedor?.Invoke(puesto, aparicion) ?? chatarrero;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Proveedor = null;
    }
}
