using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SP.Zombis
{
    // Foto del capitulo que viaja del anfitrion a los clientes. Todo va cuantizado (lo que se compara es exactamente lo que llega):
    // posiciones en centimetros, rumbos en fracciones de vuelta. 'Extra' es lo propio de cada capitulo o arena (puzles, puertas, olas).
    public sealed class EstadoDeRed
    {
        public struct Punto : IEquatable<Punto>
        {
            public short X, Y, Z;
            public Punto(Vector3 v) { X = Cm(v.x); Y = Cm(v.y); Z = Cm(v.z); }
            static short Cm(float f) => (short)Mathf.Clamp(Mathf.RoundToInt(f * 100f), short.MinValue, short.MaxValue);
            public Vector3 Valor => new Vector3(X / 100f, Y / 100f, Z / 100f);
            public bool Equals(Punto o) => X == o.X && Y == o.Y && Z == o.Z;
        }

        public struct Persona
        {
            public Punto Pos;
            public ushort Rumbo, Reserva, Presa;   // Presa: indice+1 del infectado que lo agarra (0 = ninguno)
            public byte Estado, Vida, Balas, Botiquines, Desangre, Recargando, Curando, Reanimacion, Progreso, Cegado;
            public bool Cargando, Linterna;
        }

        public struct Bicho
        {
            public ushort Indice, Vida, Ficha;   // Ficha: cual del bestiario (tipo 9)
            public byte Tipo, Rumbo, Muerto, Dato;
            public bool Alerta;
            public Punto Pos;
            public byte Amague, Modo;   // solo las bestias (Tipo = EsBestia): aviso en curso, salto/embestida/habilidad y presa
        }

        public const byte EsBestia = 9;

        public byte Fase, Puertas, Fusibles;
        public readonly sbyte[] Zocalos = { -1, -1, -1 };
        public bool Energia;
        public ushort BotiquinesUsados, Bajas, Reanimados, Derrotas;
        public float Tiempo, TiempoEnElTablero, Alarma;
        public readonly Persona[] Personas = new Persona[4];
        public readonly List<Bicho> Infectados = new List<Bicho>();

        public byte[] Extra = System.Array.Empty<byte>();

        public static ushort Vuelta(float grados) => unchecked((ushort)Mathf.RoundToInt(Mathf.Repeat(grados, 360f) / 360f * 65536f));
        public static float Grados(ushort v) => v * (360f / 65536f);

        public byte[] Escribir()
        {
            var m = new MemoryStream(1024);
            using var w = new BinaryWriter(m);
            w.Write(Fase); w.Write(Puertas); w.Write(Fusibles);
            foreach (var z in Zocalos) w.Write(z);
            w.Write(Energia); w.Write(BotiquinesUsados); w.Write(Bajas); w.Write(Reanimados); w.Write(Derrotas);
            w.Write(Tiempo); w.Write(TiempoEnElTablero); w.Write(Alarma);
            foreach (var p in Personas)
            {
                Escribir(w, p.Pos); w.Write(p.Rumbo); w.Write(p.Reserva); w.Write(p.Presa);
                w.Write(p.Estado); w.Write(p.Vida); w.Write(p.Balas); w.Write(p.Botiquines); w.Write(p.Desangre); w.Write(p.Recargando); w.Write(p.Curando);
                w.Write(p.Reanimacion); w.Write(p.Progreso); w.Write(p.Cegado); w.Write(p.Cargando); w.Write(p.Linterna);
            }
            w.Write((byte)Infectados.Count);
            foreach (var b in Infectados)
            {
                w.Write(b.Indice); w.Write(b.Vida); w.Write(b.Ficha); w.Write(b.Tipo); w.Write(b.Rumbo); w.Write(b.Muerto); w.Write(b.Dato); w.Write(b.Alerta); Escribir(w, b.Pos);
                if (b.Tipo == EsBestia) { w.Write(b.Amague); w.Write(b.Modo); }
            }
            w.Write((ushort)Extra.Length); w.Write(Extra);
            w.Flush();
            return m.ToArray();
        }

        static void Escribir(BinaryWriter w, Punto p) { w.Write(p.X); w.Write(p.Y); w.Write(p.Z); }
        static Punto LeerPunto(BinaryReader r) => new Punto { X = r.ReadInt16(), Y = r.ReadInt16(), Z = r.ReadInt16() };

        public static EstadoDeRed Leer(byte[] datos)
        {
            using var r = new BinaryReader(new MemoryStream(datos));
            var e = new EstadoDeRed { Fase = r.ReadByte(), Puertas = r.ReadByte(), Fusibles = r.ReadByte() };
            for (int i = 0; i < 3; i++) e.Zocalos[i] = r.ReadSByte();
            e.Energia = r.ReadBoolean(); e.BotiquinesUsados = r.ReadUInt16(); e.Bajas = r.ReadUInt16(); e.Reanimados = r.ReadUInt16(); e.Derrotas = r.ReadUInt16();
            e.Tiempo = r.ReadSingle(); e.TiempoEnElTablero = r.ReadSingle(); e.Alarma = r.ReadSingle();
            for (int i = 0; i < 4; i++)
                e.Personas[i] = new Persona
                {
                    Pos = LeerPunto(r), Rumbo = r.ReadUInt16(), Reserva = r.ReadUInt16(), Presa = r.ReadUInt16(),
                    Estado = r.ReadByte(), Vida = r.ReadByte(), Balas = r.ReadByte(), Botiquines = r.ReadByte(), Desangre = r.ReadByte(), Recargando = r.ReadByte(), Curando = r.ReadByte(),
                    Reanimacion = r.ReadByte(), Progreso = r.ReadByte(), Cegado = r.ReadByte(), Cargando = r.ReadBoolean(), Linterna = r.ReadBoolean()
                };
            int n = r.ReadByte();
            for (int i = 0; i < n; i++)
            {
                var b = new Bicho
                {
                    Indice = r.ReadUInt16(), Vida = r.ReadUInt16(), Ficha = r.ReadUInt16(), Tipo = r.ReadByte(), Rumbo = r.ReadByte(), Muerto = r.ReadByte(), Dato = r.ReadByte(),
                    Alerta = r.ReadBoolean(), Pos = LeerPunto(r)
                };
                if (b.Tipo == EsBestia) { b.Amague = r.ReadByte(); b.Modo = r.ReadByte(); }
                e.Infectados.Add(b);
            }
            e.Extra = r.ReadBytes(r.ReadUInt16());
            return e;
        }

        // FNV-1a sobre los bytes: dos maquinas con la misma huella ven lo mismo.
        public static ulong Huella(byte[] datos)
        {
            ulong h = 14695981039346656037UL;
            foreach (var b in datos) h = (h ^ b) * 1099511628211UL;
            return h;
        }
    }
}
