using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Bestiario;

// Las arenas de olas en red: la misma foto que un capitulo (personas e infectados) mas olas, chapas, barricadas y torreta.
namespace SP.Zombis.Olas
{
    public sealed partial class Barricada
    {
        public void Poner(float vida) { if (vida == Vida) return; Vida = vida; Dibujar(); }
    }

    public sealed partial class Torreta
    {
        public void Poner(bool puesta, int municion) { Puesta = puesta; Municion = municion; modelo.gameObject.SetActive(puesta); }
    }

    public sealed partial class ArenaDeOlas : IMundoEnRed
    {
        readonly float[] progresoReplicado = new float[4];
        ReplicaDeMundo replica;
        ReplicaDeMundo Replica_
        {
            get
            {
                if (replica == null) replica = new ReplicaDeMundo(transform) { AlCrear = i => { if (i is JefeDeOlas j) Jefe = j; } };
                return replica;
            }
        }

        IReadOnlyList<SupervivienteZombi> IMundoEnRed.Equipo => Supervivientes;
        public void PasoDeCliente(float dt) { }

        // Lo que el bestiario deja suelto (proyectiles, marcas, charcos, minas, telas).
        readonly List<(int, TipoDePeligro, Vector3, float, Color)> peligros = new List<(int, TipoDePeligro, Vector3, float, Color)>();

        static void EscribirPeligros(BinaryWriter w)
        {
            var activos = CampoDePeligros.Activos;
            int n = Math.Min(activos.Count, 255);
            w.Write((byte)n);
            for (int i = 0; i < n; i++)
            {
                var p = activos[i];
                var pos = new EstadoDeRed.Punto(p.Pos);
                Color32 c = p.Color;
                w.Write(p.Id); w.Write((byte)p.Tipo); w.Write(pos.X); w.Write(pos.Y); w.Write(pos.Z); w.Write(p.Radio); w.Write(c.r); w.Write(c.g); w.Write(c.b);
            }
        }

        void LeerPeligros(BinaryReader r)
        {
            peligros.Clear();
            for (int n = r.ReadByte(); n > 0; n--)
                peligros.Add((r.ReadInt32(), (TipoDePeligro)r.ReadByte(), new EstadoDeRed.Punto { X = r.ReadInt16(), Y = r.ReadInt16(), Z = r.ReadInt16() }.Valor,
                    r.ReadSingle(), new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), 255)));
            CampoDePeligros.Replicar(peligros);
        }

        public EstadoDeRed Capturar()
        {
            var e = new EstadoDeRed
            {
                Fase = (byte)Estado, Bajas = (ushort)Bajas, Reanimados = (ushort)Reanimados, Tiempo = Tiempo
            };
            for (int i = 0; i < Jugadores; i++) e.Personas[i] = ReplicaDeMundo.Persona(Supervivientes[i], Progreso(i), cegado[i]);
            Replica_.Capturar(e, Horda, Especiales);
            var m = new MemoryStream();
            using (var w = new BinaryWriter(m))
            {
                w.Write((ushort)Ola); w.Write((ushort)Superadas); w.Write(Chapas); w.Write((ushort)Compras); w.Write((byte)Marea);
                w.Write((ushort)pendientes); w.Write(Reloj); w.Write(TiempoDeLaOla); w.Write(RecordNuevo);
                foreach (var b in Barricadas) w.Write(b.Vida);
                w.Write(Torreta.Puesta); w.Write((ushort)Torreta.Municion);
                w.Write(Jefe != null ? (ushort)(Jefe.Id - Infectado.PrimerId + 1) : (ushort)0);
                w.Write(Jefe != null ? Jefe.VidaDeJefe : 0);
                EscribirPeligros(w);
            }
            e.Extra = m.ToArray();
            return e;
        }

        public void Replicar(EstadoDeRed e)
        {
            Tiempo = e.Tiempo; Bajas = e.Bajas; Reanimados = e.Reanimados;
            Replica_.Replicar(e, Especiales, Supervivientes);
            for (int i = 0; i < Jugadores; i++)
            {
                var p = e.Personas[i];
                Replica_.Aplicar(p, Supervivientes[i]);
                progresoReplicado[i] = p.Progreso / 255f;
                cegado[i] = p.Cegado / 40f;
            }
            using var r = new BinaryReader(new MemoryStream(e.Extra));
            Ola = r.ReadUInt16(); Superadas = r.ReadUInt16(); Chapas = r.ReadInt32(); Compras = r.ReadUInt16(); Marea = (Marea)r.ReadByte();
            pendientes = r.ReadUInt16(); Reloj = r.ReadSingle(); TiempoDeLaOla = r.ReadSingle(); bool record = r.ReadBoolean();
            foreach (var b in Barricadas) b.Poner(r.ReadSingle());
            bool puesta = r.ReadBoolean(); Torreta.Poner(puesta, r.ReadUInt16());
            int jefe = r.ReadUInt16(), vida = r.ReadInt32();
            Jefe = jefe > 0 && Replica_.Replicas.TryGetValue(jefe - 1, out var inf) ? inf as JefeDeOlas : null;
            if (Jefe != null) Jefe.VidaDeJefe = vida;
            LeerPeligros(r);
            var estado = (EstadoDeOlas)e.Fase;
            // Cada jugador guarda su record en su maquina.
            if (estado == EstadoDeOlas.Terminada && Estado != estado) Anotar();
            RecordNuevo |= record;
            if (Estado != estado) Cambiar(estado);
        }
    }
}
