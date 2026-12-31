using System;
using System.Collections.Generic;
using System.IO;

namespace SP.Red
{
    public enum EstadoDeSala { Conectando, EnSala, Jugando, Terminada }

    // Sesion en red con anfitrion (PLAN_FASE_ZOMBIS 4: modo Host). El anfitrion simula; los clientes mandan comandos a 30 Hz (cada paquete
    // repite los ultimos, para aguantar perdidas) y reciben instantaneas (no fiables) y eventos (fiables). No sabe nada del juego: el
    // estado y los eventos son bytes. Se mueve con Paso(dt).
    public sealed class SesionEnRed : ISesion
    {
        public const float TicDeComandos = 1f / 30f, SilencioParaBot = 1.5f, SilencioParaCortar = 10f, SilencioAlCargar = 40f;
        const int Redundancia = 8, ColaMaxima = 4;
        public const byte Protocolo = 6;                        // subirlo cuando cambie un mensaje o la foto
        public static Func<int> HuellaDeContenido = () => 0;   // lo pone el juego: catalogos que tienen que coincidir
        public const string OtraVersion = "La sala usa otra version del juego";
        enum M : byte { Bienvenida, Sala, Empezar, Comandos, Estado, Evento, Latido, Pedido, Saludo }

        sealed class Puesto
        {
            public int Par = -1;
            public readonly Queue<(uint numero, ComandoDeJugador comando)> Cola = new Queue<(uint, ComandoDeJugador)>();
            public uint Aplicado;     // numero del comando que esta en Actual
            public ComandoDeJugador Actual;
            public uint Ultimo;       // numero del ultimo comando recibido
            public float Silencio = SilencioParaBot * 2f, SinNada;
        }

        // Quien es cada puesto (lobby). El invitado se presenta apenas le dan lugar; el anfitrion se lo cuenta a todos.
        public struct Ficha { public string Id, Nombre; }
        public static Func<Ficha> Presentacion = () => new Ficha { Id = "", Nombre = "" };
        public const string SalaLlena = "Sala llena";
        public readonly Ficha[] Fichas = new Ficha[IdsDeJugador.Maximo];
        Ficha yo;

        readonly ITransporte red;
        readonly Puesto[] puestos = new Puesto[IdsDeJugador.Maximo];
        readonly ComandoDeJugador[] locales = new ComandoDeJugador[IdsDeJugador.Maximo];
        readonly bool[] hayLocal = new bool[IdsDeJugador.Maximo];
        readonly List<ComandoDeJugador> historia = new List<ComandoDeJugador>();
        ComandoDeJugador pendiente;
        bool hayPendiente;
        uint numero, numeroDeEstado, ultimoEstado;
        float relojDeComandos, relojDeConsumo, relojDeLatido, silencioDelAnfitrion;

        public EstadoDeSala Estado { get; private set; } = EstadoDeSala.Conectando;
        public bool EsAnfitrion => red.EsAnfitrion;
        public string Codigo => red.Codigo;
        public bool Lista => red.Listo;
        public string Motivo { get; private set; } = "";
        public int JugadorLocal { get; private set; }
        public int Capitulo { get; private set; } = 1;
        public int Semilla { get; private set; }
        public bool EntroEnPartida { get; private set; }   // cliente que llego con el juego ya empezado
        public readonly bool[] Ocupado = new bool[IdsDeJugador.Maximo];
        public byte[] UltimoEstado { get; private set; }
        public uint NumeroDelUltimoEstado => ultimoEstado;
        public readonly Queue<byte[]> Eventos = new Queue<byte[]>();
        public Action<int> AlEntrar, AlSalir;
        public Action<byte[], uint> AlRecibirEstado;
        public Action<byte[]> AlRecibirEvento;          // cliente: si esta puesto, los eventos no pasan por la cola
        public Action<int, byte[]> AlRecibirPedido;     // anfitrion: (jugador, bytes) de EnviarPedido

        public float EsperaParaCortar = SilencioParaCortar;   // la campana la sube: sus escenas tardan mas en cargar
        public bool EnRed => true;
        public bool TengoAutoridad => EsAnfitrion;

        public SesionEnRed(ITransporte transporte, Ficha? presentacion = null)
        {
            red = transporte;
            yo = presentacion ?? Presentacion();
            yo.Id = Corto(yo.Id, 40); yo.Nombre = Corto(yo.Nombre, 18);
            for (int i = 0; i < Fichas.Length; i++) Fichas[i] = new Ficha { Id = "", Nombre = "" };
            for (int i = 0; i < puestos.Length; i++) puestos[i] = new Puesto();
            if (!EsAnfitrion) return;
            Estado = EstadoDeSala.EnSala;
            Ocupado[0] = true; Fichas[0] = yo;
        }

        static string Corto(string s, int largo) { s = s ?? ""; return s.Length > largo ? s.Substring(0, largo) : s; }

        // Anfitrion: el que tenia ese id ya no esta (recargo la pagina): su lugar queda libre sin esperar a que venza la conexion vieja.
        public bool LiberarPorId(string id, int menos = 0)
        {
            if (!EsAnfitrion || string.IsNullOrEmpty(id)) return false;
            for (int i = 1; i < puestos.Length; i++)
                if (i != menos && puestos[i].Par >= 0 && Fichas[i].Id == id) { red.Expulsar(puestos[i].Par); Liberar(i); return true; }
            return false;
        }

        public int Personas { get { int n = 0; foreach (var o in Ocupado) if (o) n++; return n; } }

        // Con la replica de campana los pedidos de los invitados llegan aparte y el modo arma todas las ordenes aca: ningun puesto es remoto.
        public bool OrdenesDelModo;
        public bool EsRemoto(int jugador) =>
            !OrdenesDelModo && EsAnfitrion && jugador > 0 && jugador < puestos.Length && puestos[jugador].Par >= 0 && puestos[jugador].Silencio < SilencioParaBot;

        public void EnviarComando(int jugador, in ComandoDeJugador comando)
        {
            if (jugador < 0 || jugador >= locales.Length) return;
            locales[jugador] = comando; hayLocal[jugador] = true;
            if (EsAnfitrion || jugador != JugadorLocal) return;
            // Los botones apretados entre dos tics no se pierden.
            var c = comando;
            if (hayPendiente) { c.Disparar |= pendiente.Disparar; c.Recargar |= pendiente.Recargar; c.Usar |= pendiente.Usar; c.Habilidad |= pendiente.Habilidad; c.Empujar |= pendiente.Empujar; }
            pendiente = c; hayPendiente = true;
        }

        public bool TryComando(int jugador, out ComandoDeJugador comando)
        {
            comando = default;
            if (jugador < 0 || jugador >= locales.Length) return false;
            if (EsRemoto(jugador)) { comando = puestos[jugador].Actual; return true; }
            if (!hayLocal[jugador]) return false;
            comando = locales[jugador];
            return true;
        }

        // ------------------------------------------------------------ para la prediccion del cliente
        const int Recordados = 64;   // unos 2 s de ordenes propias
        readonly ComandoDeJugador[] enviados = new ComandoDeJugador[Recordados];
        public uint UltimoEnviado => numero;
        public uint UltimaFotoEnviada => numeroDeEstado;   // anfitrion
        public uint Confirmado { get; private set; }   // cliente: ultima orden propia que la autoridad ya habia aplicado en la ultima foto
        public uint Aplicado(int jugador) => puestos[jugador].Aplicado;

        // Tal como le llega a la autoridad (cuantizada).
        public bool TryEnviado(uint n, out ComandoDeJugador comando)
        {
            comando = enviados[n % Recordados];
            return n > 0 && n <= numero && numero - n < Recordados;
        }

        // Anfitrion en la sala: que se va a jugar, para que los demas lo vean antes de empezar.
        public void Elegir(int capitulo)
        {
            if (!EsAnfitrion || Estado != EstadoDeSala.EnSala || Capitulo == capitulo) return;
            Capitulo = capitulo;
            AvisarSala();
        }

        public void Empezar(int capitulo, int semilla)
        {
            if (!EsAnfitrion || Estado != EstadoDeSala.EnSala) return;
            Capitulo = capitulo; Semilla = semilla; Estado = EstadoDeSala.Jugando;
            ATodos(Mensaje(M.Empezar, w => { w.Write((ushort)capitulo); w.Write(semilla); }), true);
        }

        public void EnviarEstado(byte[] estado)
        {
            if (!EsAnfitrion) return;
            uint n = ++numeroDeEstado;
            // Cada cliente recibe, ademas de la foto, hasta donde se aplicaron sus ordenes.
            for (int i = 1; i < puestos.Length; i++)
            {
                var p = puestos[i];
                if (p.Par >= 0) red.Enviar(p.Par, Mensaje(M.Estado, w => { w.Write(n); w.Write(p.Aplicado); w.Write(estado); }), false);
            }
        }

        public void EnviarEvento(byte[] evento, bool fiable = true)
        {
            if (EsAnfitrion) ATodos(Mensaje(M.Evento, w => w.Write(evento)), fiable);
        }

        // Cliente: bytes del juego para el anfitrion (la campana en cooperativo no usa ComandoDeJugador).
        public void EnviarPedido(byte[] pedido, bool fiable)
        {
            if (!EsAnfitrion && Estado == EstadoDeSala.Jugando) red.Enviar(0, Mensaje(M.Pedido, w => w.Write(pedido)), fiable);
        }

        public void Cerrar(string motivo = "Saliste de la sala")
        {
            if (Estado == EstadoDeSala.Terminada) return;
            Terminar(motivo);
        }

        void Terminar(string motivo)
        {
            Estado = EstadoDeSala.Terminada; Motivo = motivo;
            red.Cerrar();
        }

        public void Paso(float dt)
        {
            if (Estado == EstadoDeSala.Terminada) return;
            dt = Math.Min(dt, 0.25f);   // una carga de escena no cuenta como corte
            red.Paso(dt);
            silencioDelAnfitrion += dt;
            foreach (var p in puestos) { p.Silencio += dt; p.SinNada += dt; }
            while (Estado != EstadoDeSala.Terminada && red.TryRecibir(out var paquete)) Recibir(paquete);
            if (Estado == EstadoDeSala.Terminada) return;

            relojDeLatido += dt;
            if (relojDeLatido >= 0.5f)
            {
                relojDeLatido = 0f;
                var latido = Mensaje(M.Latido, null);
                if (EsAnfitrion) ATodos(latido, false); else red.Enviar(0, latido, false);
            }
            if (EsAnfitrion) PasoDelAnfitrion(dt);
            else
            {
                if (silencioDelAnfitrion > EsperaParaCortar) { Terminar("Se perdio la conexion con el anfitrion"); return; }
                relojDeComandos += dt;
                if (relojDeComandos >= TicDeComandos) { relojDeComandos = Math.Min(relojDeComandos - TicDeComandos, TicDeComandos); MandarComandos(); }
            }
        }

        void PasoDelAnfitrion(float dt)
        {
            for (int i = 1; i < puestos.Length; i++)
                if (puestos[i].Par >= 0 && puestos[i].SinNada > EsperaParaCortar) { red.Expulsar(puestos[i].Par); Liberar(i); }
            relojDeConsumo += dt;
            while (relojDeConsumo >= TicDeComandos)
            {
                relojDeConsumo -= TicDeComandos;
                for (int i = 1; i < puestos.Length; i++)
                {
                    var p = puestos[i];
                    if (p.Cola.Count == 0) continue;   // falta uno: se repite el ultimo
                    var c = p.Cola.Dequeue();
                    // Atrasado (rafaga): se salta, sin perder lo que se apreto.
                    while (p.Cola.Count > ColaMaxima)
                    {
                        var v = c.comando; c = p.Cola.Dequeue();
                        c.comando.Disparar |= v.Disparar; c.comando.Recargar |= v.Recargar; c.comando.Usar |= v.Usar; c.comando.Habilidad |= v.Habilidad; c.comando.Empujar |= v.Empujar;
                    }
                    p.Actual = c.comando; p.Aplicado = c.numero;
                }
            }
        }

        void MandarComandos()
        {
            if (Estado == EstadoDeSala.Conectando) return;
            if (hayPendiente) { historia.Add(pendiente); hayPendiente = false; }
            else if (hayLocal[JugadorLocal]) historia.Add(locales[JugadorLocal]);
            else return;
            numero++;
            if (historia.Count > Redundancia) historia.RemoveAt(0);
            using (var ida = new MemoryStream())
            {
                using var w = new BinaryWriter(ida);
                Escribir(w, historia[historia.Count - 1]); w.Flush(); ida.Position = 0;
                using var r = new BinaryReader(ida);
                enviados[numero % Recordados] = LeerComando(r);
            }
            red.Enviar(0, Mensaje(M.Comandos, w =>
            {
                w.Write(numero); w.Write((byte)historia.Count);
                foreach (var c in historia) Escribir(w, c);
            }), false);
        }

        void Recibir(in Paquete p)
        {
            switch (p.Tipo)
            {
                case TipoDePaquete.Fallo: Terminar(p.Motivo); return;
                case TipoDePaquete.Entro: if (EsAnfitrion) Entrar(p.De); return;
                case TipoDePaquete.Salio:
                    if (!EsAnfitrion) { Terminar(string.IsNullOrEmpty(p.Motivo) ? "El anfitrion se fue" : p.Motivo); return; }
                    for (int i = 1; i < puestos.Length; i++) if (puestos[i].Par == p.De) Liberar(i);
                    return;
            }
            try { Leer(p); }
            catch (Exception e) when (e is IOException || e is ArgumentException) { UnityEngine.Debug.LogWarning("[Red] mensaje ilegible: " + e.Message); }
        }

        void Leer(in Paquete p)
        {
            using var r = new BinaryReader(new MemoryStream(p.Datos));
            var tipo = (M)r.ReadByte();
            if (EsAnfitrion)
            {
                int i = 1;
                while (i < puestos.Length && puestos[i].Par != p.De) i++;
                if (i == puestos.Length) return;
                var puesto = puestos[i];
                puesto.SinNada = 0f;
                if (tipo == M.Pedido) { puesto.Silencio = 0f; AlRecibirPedido?.Invoke(i, r.ReadBytes(p.Datos.Length - 1)); return; }
                if (tipo == M.Saludo)
                {
                    string id = Corto(TextoDeRed.Leer(r), 40), nombre = Corto(TextoDeRed.Leer(r), 18);
                    LiberarPorId(id, i);   // el mismo jugador con otra conexion: uno solo
                    Fichas[i] = new Ficha { Id = id, Nombre = nombre };
                    AvisarSala();
                    return;
                }
                if (tipo != M.Comandos) return;
                uint hasta = r.ReadUInt32();
                int cuantos = r.ReadByte();
                if (cuantos > Redundancia) return;
                for (int k = 0; k < cuantos; k++)
                {
                    var c = LeerComando(r);
                    uint atras = (uint)(cuantos - 1 - k);
                    if (atras >= hasta) continue;   // un numero menor que lo que dice traer: sin esto la resta daba la vuelta
                    uint n = hasta - atras;
                    if (n <= puesto.Ultimo) continue;
                    puesto.Ultimo = n; puesto.Cola.Enqueue((n, c)); puesto.Silencio = 0f;
                }
                return;
            }
            silencioDelAnfitrion = 0f;
            switch (tipo)
            {
                case M.Bienvenida:
                    byte version = r.ReadByte(); int contenido = r.ReadInt32();
                    if (version != Protocolo || contenido != HuellaDeContenido()) { Terminar(OtraVersion); return; }
                    int puestoDado = r.ReadByte();
                    if (puestoDado < 1 || puestoDado >= IdsDeJugador.Maximo) { Terminar(OtraVersion); return; }
                    JugadorLocal = puestoDado;
                    bool jugando = r.ReadBoolean();
                    EntroEnPartida = jugando;
                    Capitulo = r.ReadUInt16(); Semilla = r.ReadInt32();
                    Estado = jugando ? EstadoDeSala.Jugando : EstadoDeSala.EnSala;
                    red.Enviar(0, Mensaje(M.Saludo, w => { TextoDeRed.Escribir(w, yo.Id); TextoDeRed.Escribir(w, yo.Nombre); }), true);
                    break;
                case M.Sala:
                    int bits = r.ReadByte();
                    for (int i = 0; i < Ocupado.Length; i++) Ocupado[i] = (bits & (1 << i)) != 0;
                    Capitulo = r.ReadUInt16();
                    for (int i = 0; i < Fichas.Length; i++) Fichas[i] = new Ficha { Id = TextoDeRed.Leer(r), Nombre = TextoDeRed.Leer(r) };
                    break;
                case M.Empezar:
                    Capitulo = r.ReadUInt16(); Semilla = r.ReadInt32(); Estado = EstadoDeSala.Jugando;
                    break;
                case M.Estado:
                    uint n = r.ReadUInt32();
                    if (n <= ultimoEstado) return;   // viejo o repetido
                    ultimoEstado = n;
                    Confirmado = r.ReadUInt32();
                    UltimoEstado = r.ReadBytes(p.Datos.Length - 9);
                    AlRecibirEstado?.Invoke(UltimoEstado, n);
                    break;
                case M.Evento:
                    var evento = r.ReadBytes(p.Datos.Length - 1);
                    if (AlRecibirEvento != null) { AlRecibirEvento(evento); break; }
                    Eventos.Enqueue(evento);
                    while (Eventos.Count > 256) Eventos.Dequeue();
                    break;
            }
        }

        void Entrar(int par)
        {
            int i = 1;
            while (i < puestos.Length && puestos[i].Par >= 0) i++;
            if (i == puestos.Length) { red.Expulsar(par); return; }
            puestos[i] = new Puesto { Par = par, SinNada = 0f };
            Ocupado[i] = true;
            red.Enviar(par, Mensaje(M.Bienvenida, w => { w.Write(Protocolo); w.Write(HuellaDeContenido()); w.Write((byte)i); w.Write(Estado == EstadoDeSala.Jugando); w.Write((ushort)Capitulo); w.Write(Semilla); }), true);
            AvisarSala();
            AlEntrar?.Invoke(i);
        }

        void Liberar(int i)
        {
            puestos[i] = new Puesto();
            Ocupado[i] = false; hayLocal[i] = false; Fichas[i] = new Ficha { Id = "", Nombre = "" };
            AvisarSala();
            AlSalir?.Invoke(i);
        }

        void AvisarSala()
        {
            int bits = 0;
            for (int i = 0; i < Ocupado.Length; i++) if (Ocupado[i]) bits |= 1 << i;
            ATodos(Mensaje(M.Sala, w =>
            {
                w.Write((byte)bits); w.Write((ushort)Capitulo);
                foreach (var f in Fichas) { TextoDeRed.Escribir(w, f.Id); TextoDeRed.Escribir(w, f.Nombre); }
            }), true);
        }

        void ATodos(byte[] datos, bool fiable)
        {
            for (int i = 1; i < puestos.Length; i++) if (puestos[i].Par >= 0) red.Enviar(puestos[i].Par, datos, fiable);
        }

        static byte[] Mensaje(M tipo, Action<BinaryWriter> cuerpo)
        {
            var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            w.Write((byte)tipo);
            cuerpo?.Invoke(w);
            w.Flush();
            return m.ToArray();
        }

        // 8 bytes por comando.
        public static void Escribir(BinaryWriter w, in ComandoDeJugador c)
        {
            w.Write((sbyte)Math.Round(Math.Max(-1f, Math.Min(1f, c.Mover.x)) * 127f));
            w.Write((sbyte)Math.Round(Math.Max(-1f, Math.Min(1f, c.Mover.y)) * 127f));
            w.Write(unchecked((ushort)(long)Math.Round(c.Rumbo / 360.0 * 65536.0)));
            w.Write((short)Math.Round(Math.Max(-90f, Math.Min(90f, c.Elevacion)) * 100f));
            w.Write((byte)((c.Disparar ? 1 : 0) | (c.Recargar ? 2 : 0) | (c.Usar ? 4 : 0) | (c.Habilidad ? 8 : 0) | (c.Empujar ? 16 : 0) | (c.SinLuz ? 32 : 0) | ((c.Pulsos & 3) << 6)));
        }

        public static ComandoDeJugador LeerComando(BinaryReader r)
        {
            var c = new ComandoDeJugador();
            c.Mover = new UnityEngine.Vector2(r.ReadSByte() / 127f, r.ReadSByte() / 127f);
            c.Rumbo = r.ReadUInt16() * (360f / 65536f);
            c.Elevacion = r.ReadInt16() / 100f;
            int b = r.ReadByte();
            c.Disparar = (b & 1) != 0; c.Recargar = (b & 2) != 0; c.Usar = (b & 4) != 0; c.Habilidad = (b & 8) != 0; c.Empujar = (b & 16) != 0; c.SinLuz = (b & 32) != 0; c.Pulsos = (byte)(b >> 6);
            return c;
        }
    }
}
