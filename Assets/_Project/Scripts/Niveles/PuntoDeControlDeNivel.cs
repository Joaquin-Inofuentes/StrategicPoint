using UnityEngine;

namespace SP.Niveles
{
    // Punto de control en memoria de N3-N5: la ultima fase empezada. Solo REINTENTAR (pantalla de derrota) lo usa.
    public static class PuntoDeControlDeNivel
    {
        public sealed class Punto
        {
            public int fase;
            public float reloj;
            public bool alarma;
            public Vector3 posicion, posicionDelVehiculo;
            public Quaternion rotacionDelVehiculo = Quaternion.identity;
        }

        static string escena;
        static Punto punto;
        static bool pedido;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Olvidar() { escena = null; punto = null; pedido = false; }

        public static void Guardar(string nombreDeEscena, Punto p) { escena = nombreDeEscena; punto = p; }
        public static bool Hay(string nombreDeEscena) => punto != null && escena == nombreDeEscena;
        public static void PedirReanudar(string nombreDeEscena) => pedido = Hay(nombreDeEscena);

        public static bool Consumir(string nombreDeEscena, out Punto p)
        {
            p = punto;
            bool ok = pedido && Hay(nombreDeEscena);
            pedido = false;
            return ok;
        }
    }
}
