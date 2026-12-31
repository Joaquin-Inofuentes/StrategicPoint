using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace SP.Red
{
    // Red entre procesos de la misma maquina (TCP en 127.0.0.1, solo sockets de .NET). Sirve para probar dos procesos de verdad; no es
    // para internet. TCP ya entrega todo y en orden, asi que 'fiable' no cambia nada. Todo se atiende en Paso, sin hilos.
    public sealed class SalasLocales : IServicioDeSalas
    {
        public const int PuertoPorDefecto = 47615;
        readonly int puerto;
        public bool EsSimulado => true;   // para la pantalla: sigue sin ser internet

        public SalasLocales(int puerto = PuertoPorDefecto) => this.puerto = puerto;

        public ITransporte Crear() => TransporteLocal.Anfitrion(puerto, CodigoDeSala.Nuevo(new System.Random()));
        public ITransporte Unirse(string codigo) => TransporteLocal.Cliente(puerto, CodigoDeSala.Normalizar(codigo));
    }

    public sealed class TransporteLocal : ITransporte
    {
        enum T : byte { Saludo, Datos, Rechazo }
        const int LargoMaximo = 1 << 20;

        sealed class Enlace
        {
            public Socket Socket;
            public int Par = -1;      // -1: todavia no saludo
            public byte[] Entrada = new byte[4096];
            public int Cuantos;
        }

        readonly List<Enlace> enlaces = new List<Enlace>();
        readonly Queue<Paquete> entrada = new Queue<Paquete>();
        TcpListener escucha;
        int proximo = 1;
        bool cerrado;

        public bool EsAnfitrion { get; private set; }
        public string Codigo { get; private set; }

        public static TransporteLocal Anfitrion(int puerto, string codigo)
        {
            var t = new TransporteLocal { EsAnfitrion = true, Codigo = codigo };
            try { t.escucha = new TcpListener(IPAddress.Loopback, puerto); t.escucha.Start(); }
            catch (SocketException e) { t.Fallar("No se pudo abrir la sala local: " + e.SocketErrorCode); }
            return t;
        }

        public static TransporteLocal Cliente(int puerto, string codigo)
        {
            var t = new TransporteLocal { Codigo = codigo };
            try
            {
                var s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                s.Connect(IPAddress.Loopback, puerto);
                var e = new Enlace { Socket = s, Par = 0 };
                t.enlaces.Add(e);
                t.Mandar(e, T.Saludo, System.Text.Encoding.ASCII.GetBytes(codigo));
            }
            catch (SocketException) { t.Fallar("No hay ninguna sala con el codigo " + codigo); }
            return t;
        }

        void Fallar(string motivo) => entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Fallo, Motivo = motivo });

        public void Paso(float dt)
        {
            if (cerrado) return;
            while (escucha != null && escucha.Pending())
            {
                var s = escucha.AcceptSocket();
                s.NoDelay = true;
                enlaces.Add(new Enlace { Socket = s });
            }
            for (int i = enlaces.Count - 1; i >= 0; i--)
            {
                var e = enlaces[i];
                bool vivo = true;
                try
                {
                    while (vivo && e.Socket.Poll(0, SelectMode.SelectRead))
                    {
                        if (e.Cuantos == e.Entrada.Length) Array.Resize(ref e.Entrada, e.Entrada.Length * 2);
                        int n = e.Socket.Receive(e.Entrada, e.Cuantos, e.Entrada.Length - e.Cuantos, SocketFlags.None);
                        if (n == 0) vivo = false;
                        e.Cuantos += n;
                        vivo &= Separar(e);
                    }
                }
                catch (SocketException) { vivo = false; }
                if (!vivo) Soltar(e);
            }
        }

        // Mensajes: [largo int][tipo byte][datos]. false = hay que cortar el enlace.
        bool Separar(Enlace e)
        {
            int leido = 0;
            while (e.Cuantos - leido >= 4)
            {
                int largo = BitConverter.ToInt32(e.Entrada, leido);
                if (largo < 1 || largo > LargoMaximo) return false;
                if (e.Cuantos - leido - 4 < largo) break;
                var tipo = (T)e.Entrada[leido + 4];
                var datos = new byte[largo - 1];
                Array.Copy(e.Entrada, leido + 5, datos, 0, datos.Length);
                leido += 4 + largo;
                switch (tipo)
                {
                    case T.Saludo:
                        if (!EsAnfitrion || e.Par >= 0) return false;
                        string motivo = System.Text.Encoding.ASCII.GetString(datos) != Codigo ? "No hay ninguna sala con ese codigo"
                            : Conectados >= IdsDeJugador.Maximo - 1 ? SesionEnRed.SalaLlena : null;
                        if (motivo != null) { Mandar(e, T.Rechazo, System.Text.Encoding.UTF8.GetBytes(motivo)); return false; }
                        e.Par = proximo++;
                        entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Entro, De = e.Par });
                        break;
                    case T.Datos:
                        if (e.Par >= 0) entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Datos, De = e.Par, Datos = datos });
                        break;
                    case T.Rechazo:
                        if (!EsAnfitrion) Fallar(System.Text.Encoding.UTF8.GetString(datos));
                        e.Par = -1;   // el corte que sigue no agrega un segundo aviso
                        return false;
                }
            }
            if (leido > 0) { Array.Copy(e.Entrada, leido, e.Entrada, 0, e.Cuantos - leido); e.Cuantos -= leido; }
            return true;
        }

        int Conectados { get { int n = 0; foreach (var e in enlaces) if (e.Par >= 0) n++; return n; } }

        void Soltar(Enlace e)
        {
            if (!enlaces.Remove(e)) return;
            e.Socket.Close();
            if (e.Par < 0) return;
            entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Salio, De = e.Par, Motivo = EsAnfitrion ? "" : "El anfitrion cerro la sala" });
        }

        void Mandar(Enlace e, T tipo, byte[] datos)
        {
            var m = new byte[5 + datos.Length];
            BitConverter.GetBytes(datos.Length + 1).CopyTo(m, 0);
            m[4] = (byte)tipo;
            datos.CopyTo(m, 5);
            try { for (int hecho = 0; hecho < m.Length;) hecho += e.Socket.Send(m, hecho, m.Length - hecho, SocketFlags.None); }
            catch (SocketException) { }   // el corte se nota al leer
        }

        public void Enviar(int par, byte[] datos, bool fiable)
        {
            if (cerrado) return;
            foreach (var e in enlaces)
                if (EsAnfitrion ? e.Par == par && par > 0 : e.Par == 0) { Mandar(e, T.Datos, datos); return; }
        }

        public bool TryRecibir(out Paquete paquete)
        {
            if (entrada.Count > 0) { paquete = entrada.Dequeue(); return true; }
            paquete = default;
            return false;
        }

        public void Expulsar(int par)
        {
            foreach (var e in enlaces)
                if (EsAnfitrion && e.Par == par) { enlaces.Remove(e); e.Socket.Close(); return; }
        }

        public void Cerrar()
        {
            if (cerrado) return;
            cerrado = true;
            foreach (var e in enlaces) e.Socket.Close();
            enlaces.Clear();
            escucha?.Stop();
            entrada.Clear();
        }
    }
}
