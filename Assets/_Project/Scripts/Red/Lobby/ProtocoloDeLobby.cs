using System;
using System.IO;

namespace SP.Red.Lobby
{
    // Mensajes del canal comun (Docs/FASE_4/ONLINE.md). Todos empiezan con version y tipo; lo de otra version o ilegible se ignora.
    // El codigo de la sala viaja recien en Entrar: rechazar una invitacion (o llegar tarde) no lo revela.
    public enum MensajeDeLobby : byte { Presencia = 1, Invitar, Recibida, Aceptar, Rechazar, Entrar, Negada, Cancelar }
    public enum MotivoDeLobby : byte { Ninguno, Rechazada, YaNoPuede, Llena, Cerrada, Empezo, Vencida, YaEntro }

    public static class ProtocoloDeLobby
    {
        public const byte Version = 1;
        public const int LargoMaximo = 512;

        static byte[] Armar(MensajeDeLobby tipo, Action<BinaryWriter> cuerpo)
        {
            var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            w.Write(Version); w.Write((byte)tipo); cuerpo(w); w.Flush();
            return m.ToArray();
        }

        // contestar: el que recibe manda la suya (al entrar al canal o al abrir una sala).
        public static byte[] Presencia(IdentidadDeCliente yo, EstadoDePresencia estado, bool allowInvites, string roomId, bool contestar) => Armar(MensajeDeLobby.Presencia, w =>
        {
            TextoDeRed.Escribir(w, yo.ClientId); w.Write(yo.Instancia); TextoDeRed.Escribir(w, yo.Nombre); w.Write((byte)estado); w.Write(allowInvites); TextoDeRed.Escribir(w, roomId ?? ""); w.Write(contestar);
        });

        public static byte[] Invitar(int id, RoomState sala, int ocupados, IdentidadDeCliente yo, float ttl) => Armar(MensajeDeLobby.Invitar, w =>
        {
            w.Write(id); TextoDeRed.Escribir(w, sala.RoomId); TextoDeRed.Escribir(w, yo.ClientId); TextoDeRed.Escribir(w, yo.Nombre); w.Write((byte)ocupados); w.Write((byte)sala.Maximo); w.Write((ushort)sala.Partida); w.Write(ttl);
        });

        public static byte[] Simple(MensajeDeLobby tipo, int id, MotivoDeLobby motivo = MotivoDeLobby.Ninguno) => Armar(tipo, w => { w.Write(id); w.Write((byte)motivo); });
        public static byte[] Entrar(int id, string codigo) => Armar(MensajeDeLobby.Entrar, w => { w.Write(id); TextoDeRed.Escribir(w, codigo); });

        // null si no se entiende.
        public static BinaryReader Abrir(byte[] datos, out MensajeDeLobby tipo)
        {
            tipo = 0;
            if (datos == null || datos.Length < 2 || datos.Length > LargoMaximo || datos[0] != Version || datos[1] < 1 || datos[1] > (byte)MensajeDeLobby.Cancelar) return null;
            tipo = (MensajeDeLobby)datos[1];
            var r = new BinaryReader(new MemoryStream(datos));
            r.ReadInt16();
            return r;
        }
    }
}
