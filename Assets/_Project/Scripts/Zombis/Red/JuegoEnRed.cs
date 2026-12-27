using System;
using System.IO;
using UnityEngine;
using SP.Red;

namespace SP.Zombis
{
    // Une un capitulo con una SesionEnRed. Anfitrion: manda instantaneas (20 Hz) y los avisos, sonidos y tiros. Cliente: aplica lo ultimo
    // que llego. 'nivel' puede ser null en un cliente de prueba (solo guarda la replica).
    public sealed class JuegoEnRed
    {
        public const float TicDeEstado = 1f / 20f;
        enum E : byte { Aviso, Sonido, Tiro }

        public readonly SesionEnRed Sesion;
        readonly NivelZombi nivel;
        float reloj;
        uint aplicado;

        public EstadoDeRed Replica { get; private set; }
        public Action<byte[]> AlMandar;                       // anfitrion: lo que acaba de mandar
        public Action<string> AlAvisar, AlSonar;              // cliente
        public Action<SupervivienteZombi, Vector3, Vector3> AlDisparar;

        public JuegoEnRed(SesionEnRed sesion, NivelZombi nivel)
        {
            Sesion = sesion; this.nivel = nivel;
            if (!sesion.EsAnfitrion || nivel == null) return;
            nivel.AlAvisar += s => Mandar(E.Aviso, w => w.Write(s), true);
            nivel.AlSonar += s => Mandar(E.Sonido, w => w.Write(s), true);
            foreach (var s in nivel.Supervivientes)
                s.AlDisparar += (quien, desde, hasta) => Mandar(E.Tiro, w =>
                {
                    w.Write((byte)quien.Jugador);
                    w.Write(desde.x); w.Write(desde.y); w.Write(desde.z); w.Write(hasta.x); w.Write(hasta.y); w.Write(hasta.z);
                }, false);
        }

        void Mandar(E tipo, Action<BinaryWriter> cuerpo, bool fiable)
        {
            var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            w.Write((byte)tipo); cuerpo(w); w.Flush();
            Sesion.EnviarEvento(m.ToArray(), fiable);
        }

        // Despues de simular (anfitrion) o en lugar de simular (cliente).
        public void Paso(float dt)
        {
            if (Sesion.EsAnfitrion)
            {
                reloj += dt;
                if (reloj < TicDeEstado || nivel == null) return;
                reloj = Mathf.Min(reloj - TicDeEstado, TicDeEstado);
                var datos = nivel.Capturar().Escribir();
                Sesion.EnviarEstado(datos);
                AlMandar?.Invoke(datos);
                return;
            }
            if (nivel != null) { nivel.PuertaInicio.Paso(dt); nivel.PuertaRefugio.Paso(dt); }
            if (Sesion.NumeroDelUltimoEstado != aplicado)
            {
                aplicado = Sesion.NumeroDelUltimoEstado;
                Replica = EstadoDeRed.Leer(Sesion.UltimoEstado);
                nivel?.Replicar(Replica);
            }
            while (Sesion.Eventos.Count > 0) Atender(Sesion.Eventos.Dequeue());
        }

        void Atender(byte[] datos)
        {
            using var r = new BinaryReader(new MemoryStream(datos));
            switch ((E)r.ReadByte())
            {
                case E.Aviso: AlAvisar?.Invoke(r.ReadString()); break;
                case E.Sonido: AlSonar?.Invoke(r.ReadString()); break;
                case E.Tiro:
                    int quien = r.ReadByte();
                    var desde = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                    var hasta = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                    if (nivel != null && quien < nivel.Supervivientes.Count) AlDisparar?.Invoke(nivel.Supervivientes[quien], desde, hasta);
                    break;
            }
        }
    }
}
