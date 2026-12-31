using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace SP.Red.Lobby
{
    // Canal comun entre procesos de la misma maquina, para probar el lobby de verdad sin internet: cada uno escucha en un puerto de una
    // fila corta y se conecta con los de los numeros menores. Solo pruebas (-redlobby). El par es el numero de puerto.
    public sealed class CanalLocal : ICanalComun
    {
        public const int PrimerPuerto = 47630, Puertos = 16;
        sealed class Enlace { public Socket S; public int Par; public byte[] Entrada = new byte[4096]; public int Cuantos; }

        readonly List<Enlace> enlaces = new List<Enlace>();
        readonly Queue<PaqueteDeCanal> entrada = new Queue<PaqueteDeCanal>();
        TcpListener escucha;
        public int Yo { get; private set; }

        public static CanalLocal Abrir()
        {
            var c = new CanalLocal();
            for (int i = 0; i < Puertos && c.escucha == null; i++)
                try { var t = new TcpListener(IPAddress.Loopback, PrimerPuerto + i); t.Start(); c.escucha = t; c.Yo = PrimerPuerto + i; }
                catch (SocketException) { }
            if (c.escucha == null) { c.entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Fallo, Motivo = "sin puerto libre" }); return c; }
            c.entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Conecto });
            for (int p = PrimerPuerto; p < PrimerPuerto + Puertos; p++)
            {
                if (p == c.Yo) continue;
                var s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                try { s.Connect(IPAddress.Loopback, p); s.Send(BitConverter.GetBytes(c.Yo)); c.Sumar(new Enlace { S = s, Par = p }); }
                catch (SocketException) { s.Close(); }
            }
            return c;
        }

        void Sumar(Enlace e) { enlaces.Add(e); if (e.Par > 0) entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Entro, De = e.Par }); }

        public void Paso(float dt)
        {
            while (escucha != null && escucha.Pending()) { var s = escucha.AcceptSocket(); s.NoDelay = true; Sumar(new Enlace { S = s }); }
            foreach (var e in enlaces.ToArray())
            {
                bool vivo = true;
                try
                {
                    while (vivo && e.S.Poll(0, SelectMode.SelectRead))
                    {
                        if (e.Cuantos == e.Entrada.Length) Array.Resize(ref e.Entrada, e.Entrada.Length * 2);
                        int n = e.S.Receive(e.Entrada, e.Cuantos, e.Entrada.Length - e.Cuantos, SocketFlags.None);
                        vivo = n > 0; e.Cuantos += n;
                    }
                }
                catch (SocketException) { vivo = false; }
                Separar(e);
                if (vivo) continue;
                e.S.Close(); enlaces.Remove(e);
                if (e.Par > 0 && !enlaces.Exists(x => x.Par == e.Par)) entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Salio, De = e.Par });   // dos que arrancan juntos quedan unidos dos veces
            }
        }

        void Separar(Enlace e)
        {
            int leido = 0;
            while (e.Cuantos - leido >= 4)
            {
                int n = BitConverter.ToInt32(e.Entrada, leido);
                if (e.Par == 0) { e.Par = n; leido += 4; entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Entro, De = n }); continue; }
                if (n < 0 || n > ProtocoloDeLobby.LargoMaximo) { leido = e.Cuantos; break; }
                if (e.Cuantos - leido - 4 < n) break;
                var d = new byte[n];
                Array.Copy(e.Entrada, leido + 4, d, 0, n); leido += 4 + n;
                entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Datos, De = e.Par, Datos = d });
            }
            if (leido > 0) { Array.Copy(e.Entrada, leido, e.Entrada, 0, e.Cuantos - leido); e.Cuantos -= leido; }
        }

        public void Enviar(int par, byte[] datos)
        {
            var e = enlaces.FirstOrDefault(x => x.Par == par);
            if (e == null) return;
            var m = new byte[4 + datos.Length];
            BitConverter.GetBytes(datos.Length).CopyTo(m, 0); datos.CopyTo(m, 4);
            try { e.S.Send(m); } catch (SocketException) { }   // el corte se nota al leer
        }

        public bool TryRecibir(out PaqueteDeCanal p) { if (entrada.Count > 0) { p = entrada.Dequeue(); return true; } p = default; return false; }

        public void Cerrar() { escucha?.Stop(); escucha = null; foreach (var e in enlaces) e.S.Close(); enlaces.Clear(); }
    }
}
