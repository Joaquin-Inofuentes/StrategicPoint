using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Las areas de La Plaga en el cliente: solo se dibujan (el dano y los estados los decide el anfitrion).
    public static class PlagaEnRed
    {
        static readonly List<Zona> anteriores = new List<Zona>();

        static ushort Cm(float m) => (ushort)Mathf.Clamp(Mathf.RoundToInt(m * 100f), 0, ushort.MaxValue);
        static short Pos(float m) => (short)Mathf.Clamp(Mathf.RoundToInt(m * 50f), short.MinValue, short.MaxValue);

        public static void Escribir(BinaryWriter w)
        {
            var zonas = CampoDeEfectos.Zonas;
            int n = 0;
            foreach (var z in zonas) if (z.Aspecto != Aspecto.Nada) n++;
            w.Write((byte)Mathf.Min(n, 255));
            foreach (var z in zonas)
            {
                if (z.Aspecto == Aspecto.Nada) continue;
                if (n-- <= 0) break;
                Color32 c = z.Color;
                w.Write(z.Id); w.Write((byte)z.Forma); w.Write((byte)z.Aspecto);
                w.Write(Pos(z.Pos.x)); w.Write(Pos(z.Pos.y)); w.Write(Pos(z.Pos.z));
                w.Write((byte)Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(z.Dir.x, z.Dir.z) * Mathf.Rad2Deg, 360f) * 256f / 360f));
                w.Write(Cm(z.Radio)); w.Write(Cm(z.Ancho)); w.Write(Cm(z.Angulo / 10f));
                w.Write(c.r); w.Write(c.g); w.Write(c.b);
                w.Write(Cm(z.Demora)); w.Write(Cm(z.Vida)); w.Write(Cm(z.Reloj));
            }
        }

        // Como CampoDePeligros.Replicar: la lista del campo pasa a ser la del anfitrion (en el cliente nadie la hace avanzar).
        public static void Leer(BinaryReader r)
        {
            var zonas = CampoDeEfectos.Zonas;
            anteriores.Clear(); anteriores.AddRange(zonas); zonas.Clear();
            for (int n = r.ReadByte(); n > 0; n--)
            {
                int id = r.ReadInt32();
                byte forma = r.ReadByte(), aspecto = r.ReadByte();
                var pos = new Vector3(r.ReadInt16(), r.ReadInt16(), r.ReadInt16()) / 50f;
                float rumbo = r.ReadByte() * 360f / 256f;
                float radio = r.ReadUInt16() / 100f, ancho = r.ReadUInt16() / 100f, angulo = r.ReadUInt16() / 10f;
                var color = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), 255);
                float demora = r.ReadUInt16() / 100f, vida = r.ReadUInt16() / 100f, reloj = r.ReadUInt16() / 100f;
                if (forma > (byte)Forma.Anillo || aspecto > (byte)Aspecto.Hilos) continue;   // paquete de otra version: se ignora (A08-12)
                int i = anteriores.FindIndex(x => x.Id == id);
                Zona z;
                if (i >= 0) { z = anteriores[i]; anteriores.RemoveAt(i); }
                else z = new Zona { Id = id, Forma = (Forma)forma, Aspecto = (Aspecto)aspecto, Radio = radio, Ancho = ancho, Angulo = angulo, Color = color };
                z.Pos = pos; z.Dir = Quaternion.Euler(0f, rumbo, 0f) * Vector3.forward; z.Demora = demora; z.Vida = vida; z.Reloj = reloj;
                if (z.Dibujo == null) z.Dibujo = DibujoDeZona.Armar(z);
                zonas.Add(z);
                DibujoDeZona.Animar(z);
            }
            foreach (var z in anteriores) CampoDeEfectos.Destruir(z.Dibujo);
            anteriores.Clear();
        }
    }
}
