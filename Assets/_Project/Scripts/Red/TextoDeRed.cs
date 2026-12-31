using System.IO;
using System.Text;

namespace SP.Red
{
    // Textos por la red, con el formato de BinaryWriter.Write(string) (largo en bloques de 7 bits y UTF-8). Lo que cambia es la lectura:
    // BinaryReader.ReadString reserva la memoria que dice el mensaje antes de mirar si los bytes estan (uno de 6 bytes podia pedir gigas y
    // tirar el juego). Aca el largo no puede pasar de lo que queda del mensaje.
    public static class TextoDeRed
    {
        public static void Escribir(BinaryWriter w, string s) => w.Write(s ?? "");

        public static string Leer(BinaryReader r)
        {
            long n = 0;
            for (int corrido = 0; ; corrido += 7)
            {
                if (corrido > 28) throw new EndOfStreamException();
                byte b = r.ReadByte();
                n |= (long)(b & 127) << corrido;
                if ((b & 128) == 0) break;
            }
            if (n > r.BaseStream.Length - r.BaseStream.Position) throw new EndOfStreamException();
            return Encoding.UTF8.GetString(r.ReadBytes((int)n));
        }
    }
}
