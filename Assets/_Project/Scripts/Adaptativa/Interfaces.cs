namespace SP.Adaptativa
{
    // Lo que el medidor lee de un modo que no tiene Soldier ni SupervivienteZombi (hoy MOBA). Contadores acumulados desde el arranque.
    public struct Lectura
    {
        public float Vida;            // 0..1 del que maneja el jugador
        public float Recursos;        // 0..1; negativo = no se mide
        public int Caidas, CaidasDeEscuadra, Tiros, Aciertos, Botiquines;
        public float DanoRecibido;    // en vidas completas
    }

    public interface IPartidaMedible
    {
        string Modo { get; }
        bool Leer(out Lectura lectura);   // false = no hay partida que medir
    }

    // Palancas sobre los rivales que un modo consulta sin conocer el controlador. Todas valen 1 con la adaptativa apagada.
    public interface IPalancasDeRival
    {
        float Dano { get; }           // multiplica el dano rival
        float Agresividad { get; }    // divide el tiempo de reaccion rival
        float Punteria { get; }       // divide el error de punteria rival
        float Ayuda { get; }          // divide las esperas del bando del jugador; nunca baja de 1
    }

    public sealed class PalancasAdaptativas : IPalancasDeRival
    {
        public float Dano => Adaptacion.Dano;
        public float Agresividad => Adaptacion.Agresividad;
        public float Punteria => Adaptacion.Punteria;
        public float Ayuda => Adaptacion.Ayuda;
    }
}
