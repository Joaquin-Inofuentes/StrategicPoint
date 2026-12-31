using System.IO;
using System.Text;

namespace SP.Red
{
    // Textos cortos por la red: [largo byte][UTF-8]. BinaryReader.ReadString no sirve con datos de otra maquina: el largo viene en el mensaje
    // y Mono reserva esa memoria antes de mirar si los bytes estan (un mensaje de 6 bytes podia pedir gigas y tirar el juego).
    public static class TextoDeRed
    {
        public static void Escribir(BinaryWriter w, string s)
        {
            var b = Encoding.UTF8.GetBytes(s ?? "");
            if (b.Length > 255) b = Encoding.UTF8.GetBytes(s.Substring(0, 60));
            w.Write((byte)b.Length); w.Write(b);
        }

        public static string Leer(BinaryReader r)
        {
            int n = r.ReadByte();
            var b = r.ReadBytes(n);
            if (b.Length < n) throw new EndOfStreamException();
            return Encoding.UTF8.GetString(b);
        }
    }
}
