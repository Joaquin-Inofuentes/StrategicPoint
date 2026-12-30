using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SP.Zombis
{
    // Replicacion del capitulo: Capturar la hace el anfitrion; Replicar la aplica un cliente, que no simula (no llama a Paso).
    public partial class NivelZombi : IMundoEnRed
    {
        readonly float[] progresoReplicado = new float[4];
        ReplicaDeMundo replica;
        ReplicaDeMundo Replica_
        {
            get
            {
                if (replica != null) return replica;
                replica = new ReplicaDeMundo(transform) { AlCrear = AlCrearReplica };
                return replica;
            }
        }

        IReadOnlyList<SupervivienteZombi> IMundoEnRed.Equipo => Supervivientes;
        int FusiblesDeLaEscena => Fusibles == null ? 0 : Mathf.Min(CantidadDeFusibles, Fusibles.Length);

        // Lo propio de cada capitulo (puzles, puertas, escenario). Se escribe y se lee en el mismo orden.
        protected virtual void EscribirCapitulo(BinaryWriter w) { }
        protected virtual void LeerCapitulo(BinaryReader r) { }
        protected virtual void AlCrearReplica(Infectado inf) { }
        // Un cliente no rehornea al abrirse una puerta (una persona no lo necesita); un bot que juegue como cliente, si.
        public void RehornearNavegacion() => Hornear();

        public virtual void PasoDeCliente(float dt) { PuertaInicio.Paso(dt); PuertaRefugio.Paso(dt); }

        public EstadoDeRed Capturar()
        {
            var e = new EstadoDeRed
            {
                Fase = (byte)Fase,
                Puertas = (byte)((PuertaInicio.Abierta ? 1 : 0) | (PuertaRefugio.Abierta ? 2 : 0)),
                Energia = PuntoDeControlDeEnergia,
                Bajas = (ushort)Bajas, Reanimados = (ushort)Reanimados, Derrotas = (ushort)Derrotas,
                Tiempo = Tiempo, TiempoEnElTablero = TiempoEnElTablero, Alarma = Alarma
            };
            // Solo el capitulo 1 tiene fusibles y zocalos.
            for (int i = 0; i < FusiblesDeLaEscena; i++) { if (FusibleTomado[i]) e.Fusibles |= (byte)(1 << i); e.Zocalos[i] = (sbyte)EnZocalo[i]; }
            for (int i = 0; i < Botiquines.Length && i < 16; i++) if (botiquinUsado[i]) e.BotiquinesUsados |= (ushort)(1 << i);
            for (int i = 0; i < 4; i++) e.Personas[i] = ReplicaDeMundo.Persona(Supervivientes[i], Progreso(i), cegado[i]);
            Replica_.Capturar(e, Horda, Especiales);
            var m = new MemoryStream();
            using (var w = new BinaryWriter(m)) { ReplicaDeMundo.EscribirPeligros(w); EscribirCapitulo(w); }
            e.Extra = m.ToArray();
            return e;
        }

        public void Replicar(EstadoDeRed e)
        {
            PuertaInicio.Poner((e.Puertas & 1) != 0);
            PuertaRefugio.Poner((e.Puertas & 2) != 0);
            Tiempo = e.Tiempo; TiempoEnElTablero = e.TiempoEnElTablero; Alarma = e.Alarma;
            Bajas = e.Bajas; Reanimados = e.Reanimados; Derrotas = e.Derrotas;
            for (int i = 0; i < FusiblesDeLaEscena; i++)
            {
                FusibleTomado[i] = (e.Fusibles & (1 << i)) != 0;
                Fusibles[i].gameObject.SetActive(!FusibleTomado[i]);
                if (EnZocalo[i] != e.Zocalos[i]) { EnZocalo[i] = e.Zocalos[i]; PintarZocalo(i); }
            }
            for (int i = 0; i < Botiquines.Length && i < 16; i++)
            {
                botiquinUsado[i] = (e.BotiquinesUsados & (1 << i)) != 0;
                Botiquines[i].gameObject.SetActive(!botiquinUsado[i]);
            }
            if (PuntoDeControlDeEnergia != e.Energia) { PuntoDeControlDeEnergia = e.Energia; Encender(e.Energia); }
            Replica_.Replicar(e, Especiales, Supervivientes);
            for (int i = 0; i < 4; i++)
            {
                var p = e.Personas[i];
                Replica_.Aplicar(p, Supervivientes[i]);
                progresoReplicado[i] = p.Progreso / 255f;
                cegado[i] = p.Cegado / 40f;
            }
            if ((byte)Fase != e.Fase) Cambiar((FaseDelNivel)e.Fase);
            TiempoEnElTablero = e.TiempoEnElTablero;
            using var r = new BinaryReader(new MemoryStream(e.Extra));
            ReplicaDeMundo.LeerPeligros(r);
            LeerCapitulo(r);
        }
    }
}
