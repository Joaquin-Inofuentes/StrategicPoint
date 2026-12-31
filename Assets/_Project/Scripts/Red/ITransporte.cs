namespace SP.Red
{
    public enum TipoDePaquete { Datos, Entro, Salio, Fallo }

    public struct Paquete
    {
        public TipoDePaquete Tipo;
        public int De;            // par: 0 = anfitrion, 1.. = clientes
        public byte[] Datos;
        public string Motivo;     // Fallo / Salio
    }

    // Lo unico que la sesion necesita de una red. Hoy lo implementa RedSimulada (en memoria); TransporteFusion, tras SP_FUSION.
    public interface ITransporte
    {
        bool EsAnfitrion { get; }
        string Codigo { get; }
        bool Listo => true;       // anfitrion: la sala ya existe y se puede entrar con el codigo (Photon tarda unos segundos)
        void Paso(float dt);
        // Desde un cliente 'par' se ignora: todo va al anfitrion. 'fiable' = llega, una sola vez y en orden.
        void Enviar(int par, byte[] datos, bool fiable);
        bool TryRecibir(out Paquete paquete);
        void Expulsar(int par);
        void Cerrar();
    }

    // Crear y entrar a salas por codigo. No bloquea: si algo sale mal llega un paquete Fallo por el transporte.
    public interface IServicioDeSalas
    {
        bool EsSimulado { get; }
        ITransporte Crear();
        ITransporte Unirse(string codigo);
    }

    public static class CodigoDeSala
    {
        public const int Largo = 5;
        const string Letras = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";   // sin 0/O ni 1/I/L

        public static string Nuevo(System.Random azar)
        {
            var c = new char[Largo];
            for (int i = 0; i < Largo; i++) c[i] = Letras[azar.Next(Letras.Length)];
            return new string(c);
        }

        public static string Normalizar(string s) => (s ?? "").Trim().ToUpperInvariant();
    }

    public static class Salas
    {
        static IServicioDeSalas servicio;
        public static IServicioDeSalas Servicio
        {
            get
            {
                if (servicio != null) return servicio;
#if SP_FUSION
                return servicio = new SalasFusion();
#else
                return servicio = new RedSimulada { Latencia = 0.08f, Variacion = 0.02f, Perdida = 0.02f };
#endif
            }
            set => servicio = value;
        }
    }
}
