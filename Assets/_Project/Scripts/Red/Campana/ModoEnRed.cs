using System;
using System.IO;
using SP.Actors;

namespace SP.Red
{
    // Lo que un modo de juego le agrega a la replica comun (CoopDeCampana), que ya lleva soldados, vehiculos, tiros, objetivo y final.
    // El modo solo dice como se escribe SU estado (puntajes, banderas, creditos) y que hacer con un pedido de un invitado: nada de red.
    public interface IModoEnRed
    {
        bool ConSoldado { get; }                                 // cada persona maneja un soldado (false: RTS y MOBA)
        UnityEngine.GameObject Molde(SP.Combat.TeamId bando, bool vehiculo);   // con que se arma en el invitado algo que no estaba en la escena (null: lo busca la capa)
        float Cada { get; }                                      // segundos entre envios del estado
        void Escribir(BinaryWriter w);                           // anfitrion: estado completo (solo viaja si cambio)
        void Leer(BinaryReader r);                               // invitado
        void Pedido(int jugador, Soldier suyo, BinaryReader r);  // anfitrion: algo que pidio un invitado
        void Aviso(BinaryReader r);                              // invitado: algo que paso una vez (un apoyo, un cartel)
    }

    public static class ModoEnRed
    {
        public static IModoEnRed Actual { get; private set; }
        public static void Registrar(IModoEnRed m) => Actual = m;
        public static void Quitar(IModoEnRed m) { if (ReferenceEquals(Actual, m)) Actual = null; }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Actual = null;

        // Invitado -> anfitrion. Anfitrion -> todos los invitados. Sin red no hacen nada.
        public static void Pedir(Action<BinaryWriter> que) => CoopDeCampana.Activo?.PedirAlModo(que);
        public static void Avisar(Action<BinaryWriter> que) => CoopDeCampana.Activo?.AvisarDelModo(que);
    }
}
