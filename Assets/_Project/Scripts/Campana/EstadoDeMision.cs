using System.IO;

namespace SP.Campana
{
    // Foto de la mision para la red o para retomar: la toma la autoridad y la aplica quien no simula. Los soldados viajan aparte.
    public struct EstadoDeMision
    {
        public byte Mision, Fase, Cuenta;        // Cuenta: evacuados, auxiliados o puntos vistos del objetivo en curso
        public ushort Vistos;                    // puntos ya reconocidos (un bit cada uno)
        public float Reloj, Avance, Restante;    // Avance: segundos sostenidos
        public bool Terminada, Victoria;

        public void Escribir(BinaryWriter w)
        {
            w.Write(Mision); w.Write(Fase); w.Write(Cuenta); w.Write(Vistos); w.Write(Reloj); w.Write(Avance); w.Write(Restante);
            w.Write((byte)((Terminada ? 1 : 0) | (Victoria ? 2 : 0)));
        }

        public static EstadoDeMision Leer(BinaryReader r)
        {
            var e = new EstadoDeMision { Mision = r.ReadByte(), Fase = r.ReadByte(), Cuenta = r.ReadByte(), Vistos = r.ReadUInt16(),
                Reloj = r.ReadSingle(), Avance = r.ReadSingle(), Restante = r.ReadSingle() };
            byte b = r.ReadByte();
            e.Terminada = (b & 1) != 0; e.Victoria = (b & 2) != 0;
            return e;
        }
    }
}
