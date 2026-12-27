using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Zombis
{
    // Replicacion del capitulo: Capturar la hace el anfitrion; Replicar la aplica un cliente, que no simula (no llama a Paso).
    public partial class NivelZombi
    {
        readonly Dictionary<int, Infectado> replicas = new Dictionary<int, Infectado>();
        readonly float[] progresoReplicado = new float[4];
        Transform padreDeReplicas;

        static byte Byte(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v), 0, 255);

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
            for (int i = 0; i < CantidadDeFusibles; i++) { if (FusibleTomado[i]) e.Fusibles |= (byte)(1 << i); e.Zocalos[i] = (sbyte)EnZocalo[i]; }
            for (int i = 0; i < Botiquines.Length && i < 16; i++) if (botiquinUsado[i]) e.BotiquinesUsados |= (ushort)(1 << i);
            for (int i = 0; i < 4; i++)
            {
                var s = Supervivientes[i];
                e.Personas[i] = new EstadoDeRed.Persona
                {
                    Pos = new EstadoDeRed.Punto(s.transform.position), Rumbo = EstadoDeRed.Vuelta(s.transform.eulerAngles.y),
                    Reserva = (ushort)s.Reserva, Presa = s.AgarradoPor != null ? (ushort)(s.AgarradoPor.Id - Infectado.PrimerId + 1) : (ushort)0,
                    Estado = (byte)s.Estado, Vida = Byte(s.Salud.Current), Balas = Byte(s.Balas), Botiquines = Byte(s.Botiquines),
                    Desangre = Byte(s.Desangre * 4f), Recargando = Byte(s.Recargando * 100f), Curando = Byte(s.Curando * 50f), Reanimacion = Byte(s.Reanimacion * 50f),
                    Progreso = Byte(Progreso(i) * 255f), Cegado = Byte(cegado[i] * 40f), Cargando = s.Cargando, Linterna = s.Linterna
                };
            }
            if (Horda != null) foreach (var inf in Horda.EnUso) e.Infectados.Add(Foto(inf));
            foreach (var inf in Especiales) e.Infectados.Add(Foto(inf));
            foreach (var par in replicas) if (par.Value.gameObject.activeSelf && !Especiales.Contains(par.Value)) e.Infectados.Add(Foto(par.Value));
            e.Infectados.Sort((a, b) => a.Indice.CompareTo(b.Indice));
            return e;
        }

        static EstadoDeRed.Bicho Foto(Infectado i) => new EstadoDeRed.Bicho
        {
            Indice = (ushort)(i.Id - Infectado.PrimerId),
            Tipo = (byte)(i is InfectadoCampanero ? 1 : i is InfectadoAnzuelo ? 2 : i is InfectadoZancudo ? 3 : i is InfectadoOdre ? 4 : 0),
            Vida = (ushort)Mathf.Max(0, i.Salud.Current), Rumbo = (byte)(EstadoDeRed.Vuelta(i.transform.eulerAngles.y) >> 8),
            Muerto = Byte(i.Muerto * 100f), Dato = i.DatoDeRed, Alerta = i.Alerta, Pos = new EstadoDeRed.Punto(i.transform.position)
        };

        public void Replicar(EstadoDeRed e)
        {
            PuertaInicio.Poner((e.Puertas & 1) != 0);
            PuertaRefugio.Poner((e.Puertas & 2) != 0);
            Tiempo = e.Tiempo; TiempoEnElTablero = e.TiempoEnElTablero; Alarma = e.Alarma;
            Bajas = e.Bajas; Reanimados = e.Reanimados; Derrotas = e.Derrotas;
            for (int i = 0; i < CantidadDeFusibles; i++)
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
            ReplicarInfectados(e);
            for (int i = 0; i < 4; i++)
            {
                var p = e.Personas[i];
                var s = Supervivientes[i];
                s.Teletransportar(p.Pos.Valor);
                s.transform.rotation = Quaternion.Euler(0f, EstadoDeRed.Grados(p.Rumbo), 0f);
                Infectado presa = null;
                if (p.Presa > 0) replicas.TryGetValue(p.Presa - 1, out presa);
                s.Replicar((EstadoDeSuperviviente)p.Estado, p.Vida, p.Balas, p.Reserva, p.Botiquines, p.Desangre / 4f, p.Recargando / 100f, p.Curando / 50f, p.Reanimacion / 50f, presa);
                s.Cargando = p.Cargando; s.Linterna = p.Linterna;
                progresoReplicado[i] = p.Progreso / 255f;
                cegado[i] = p.Cegado / 40f;
            }
            if ((byte)Fase != e.Fase) Cambiar((FaseDelNivel)e.Fase);
            TiempoEnElTablero = e.TiempoEnElTablero;
        }

        void ReplicarInfectados(EstadoDeRed e)
        {
            if (padreDeReplicas == null) { padreDeReplicas = new GameObject("Replicas").transform; padreDeReplicas.SetParent(transform, false); }
            var presentes = new HashSet<int>();
            foreach (var b in e.Infectados)
            {
                presentes.Add(b.Indice);
                if (!replicas.TryGetValue(b.Indice, out var inf))
                {
                    int k = b.Indice;
                    inf = b.Tipo == 1 ? Infectado.Crear<InfectadoCampanero>(padreDeReplicas, k, "Campanero")
                        : b.Tipo == 2 ? Infectado.Crear<InfectadoAnzuelo>(padreDeReplicas, k, "Anzuelo")
                        : b.Tipo == 3 ? Infectado.Crear<InfectadoZancudo>(padreDeReplicas, k, "Zancudo")
                        : b.Tipo == 4 ? Infectado.Crear<InfectadoOdre>(padreDeReplicas, k, "Odre")
                        : (Infectado)Infectado.Crear(padreDeReplicas, k);
                    replicas[k] = inf;
                }
                if (!inf.gameObject.activeSelf) inf.Aparecer(b.Pos.Valor);
                if (b.Tipo != 0 && !Especiales.Contains(inf)) Especiales.Add(inf);
                inf.transform.SetPositionAndRotation(b.Pos.Valor, Quaternion.Euler(0f, b.Rumbo * (360f / 256f), 0f));
                inf.Replicar(b.Vida, b.Alerta, b.Muerto / 100f, b.Dato, Supervivientes);
            }
            foreach (var par in replicas)
                if (!presentes.Contains(par.Key) && par.Value.gameObject.activeSelf) { par.Value.Retirar(); Especiales.Remove(par.Value); }
        }
    }
}
