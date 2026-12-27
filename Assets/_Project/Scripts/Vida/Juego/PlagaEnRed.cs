using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Las areas de La Plaga en el cliente: solo se dibujan (el dano y los estados los decide el anfitrion).
    public static class PlagaEnRed
    {
        static readonly Dictionary<int, Zona> copias = new Dictionary<int, Zona>();
        static readonly List<int> sobran = new List<int>();
        static readonly HashSet<int> presentes = new HashSet<int>();

        public static int Copias => copias.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Limpiar()
        {
            foreach (var z in copias.Values) CampoDeEfectos.Destruir(z.Dibujo);
            copias.Clear();
        }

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

        public static void Leer(BinaryReader r)
        {
            presentes.Clear();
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
                presentes.Add(id);
                if (!copias.TryGetValue(id, out var z) || z.Dibujo == null)
                {
                    z = new Zona { Id = id, Forma = (Forma)forma, Aspecto = (Aspecto)aspecto, Radio = Mathf.Min(radio, 60f), Ancho = ancho, Angulo = angulo, Color = color,
                        Pos = pos, Dir = Quaternion.Euler(0f, rumbo, 0f) * Vector3.forward, Demora = demora, Vida = vida };
                    z.Dibujo = DibujoDeZona.Armar(z);
                    copias[id] = z;
                }
                z.Pos = pos; z.Dir = Quaternion.Euler(0f, rumbo, 0f) * Vector3.forward; z.Reloj = reloj;
                DibujoDeZona.Animar(z);
            }
            sobran.Clear();
            foreach (var id in copias.Keys) if (!presentes.Contains(id)) sobran.Add(id);
            foreach (var id in sobran) { CampoDeEfectos.Destruir(copias[id].Dibujo); copias.Remove(id); }
        }
    }
}
