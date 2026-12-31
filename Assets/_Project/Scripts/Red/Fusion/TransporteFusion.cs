#if SP_FUSION
// Adaptador de Photon Fusion 2 (Docs/ACTIVAR_PHOTON.md): solo compila con el SDK instalado (Tools/Online/instalar_photon.sh).
// Fusion se usa solo como transporte (datos fiables): la sesion, los comandos y la replicacion son los de SesionEnRed.
using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Photon.Realtime;
using Fusion.Sockets;
using UnityEngine;

namespace SP.Red
{
    public sealed class SalasFusion : IServicioDeSalas
    {
        public bool EsSimulado => false;
        public ITransporte Crear() => TransporteFusion.Abrir(GameMode.Host, CodigoDeSala.Nuevo(new System.Random()));
        public ITransporte Unirse(string codigo) => TransporteFusion.Abrir(GameMode.Client, CodigoDeSala.Normalizar(codigo));
    }

    public sealed class TransporteFusion : MonoBehaviour, INetworkRunnerCallbacks, ITransporte
    {
        // Redes que bloquean UDP: "-redwss" manda todo por el relay de Photon con WebSocket seguro (y el proxy de HTTPS_PROXY, si hay).
        static bool PorWebSocket => Array.IndexOf(Environment.GetCommandLineArgs(), "-redwss") >= 0;
        static readonly ReliableKey Clave = ReliableKey.FromInts(0x53, 0x50, 0, 0);
        readonly Queue<Paquete> entrada = new Queue<Paquete>();
        readonly Dictionary<int, PlayerRef> pares = new Dictionary<int, PlayerRef>();
        NetworkRunner runner;
        bool cerrado;

        public bool EsAnfitrion { get; private set; }
        public string Codigo { get; private set; }
        public bool Listo { get; private set; }
        public static TransporteFusion Ultimo { get; private set; }   // medicion

        public static TransporteFusion Abrir(GameMode modo, string codigo)
        {
            var go = new GameObject("TransporteFusion");
            DontDestroyOnLoad(go);
            var t = go.AddComponent<TransporteFusion>();
            t.EsAnfitrion = modo == GameMode.Host;
            t.Codigo = codigo;
            t.Conectar(modo);
            Ultimo = t;
            return t;
        }

        async void Conectar(GameMode modo)
        {
            runner = gameObject.AddComponent<NetworkRunner>();
            runner.ProvideInput = false;
            runner.AddCallbacks(this);
            try
            {
                var args = new StartGameArgs { GameMode = modo, SessionName = Codigo, PlayerCount = IdsDeJugador.Maximo, EnableClientSessionCreation = false, IsVisible = false };
                // El paso de fabrica (16 por segundo) no alcanza para comandos y fotos.
                var config = NetworkProjectConfig.Deserialize(NetworkProjectConfig.Serialize(NetworkProjectConfig.Global));
                config.Simulation.TickRateSelection = new TickRate.Selection { Client = 64, ServerIndex = 0, ClientSendIndex = 0, ServerSendIndex = 0 };
                config.Network.ConnectionTimeout = SesionEnRed.SilencioAlCargar;   // una PC lenta se queda muda mientras carga la escena
                args.Config = config;
                PorDonde(ref args);
                var r = await runner.StartGame(args);
                if (!r.Ok) Fallar(Motivo(r.ShutdownReason, Codigo));
                else if (!cerrado)
                {
                    Listo = true;
                    if (Medir) Debug.Log("[RedMedida] mensajes fiables por segundo, de fabrica: " + runner.ReliableDataSendRate);
                    runner.ReliableDataSendRate = 60;   // con el valor de fabrica pasan unos 10 mensajes por segundo, del tamano que sean
                }
            }
            catch (Exception e) { Fallar(SinConexion(e.Message)); }
        }

        public static void PorDonde(ref StartGameArgs args)
        {
            if (!PorWebSocket) return;
            var a = PhotonAppSettings.Global.AppSettings.GetCopy();
            a.Protocol = ExitGames.Client.Photon.ConnectionProtocol.WebSocketSecure;
            string proxy = Environment.GetEnvironmentVariable("HTTPS_PROXY");
            if (!string.IsNullOrEmpty(proxy)) a.ProxyServer = new Uri(proxy).Authority;
            args.CustomPhotonAppSettings = a;
            args.DisableNATPunchthrough = true;
        }

        public static string Motivo(ShutdownReason r, string codigo) => r switch
        {
            ShutdownReason.GameIsFull => SesionEnRed.SalaLlena,
            ShutdownReason.GameNotFound => "No hay ninguna sala con el código " + codigo,
            ShutdownReason.GameClosed => "La sala se cerró",
            ShutdownReason.MaxCcuReached => "Hay demasiada gente conectada. Probá de nuevo en unos minutos.",
            _ => SinConexion(r.ToString()),
        };

        void Fallar(string motivo) => entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Fallo, Motivo = motivo });

        // ------------------------------------------------------------ canal
        // Fusion entrega los datos fiables en orden, a ReliableDataSendRate por segundo y sin limite de cola: si se manda mas de lo que la red
        // saca, el retardo crece para siempre.
        // Por eso los mensajes se juntan en un paquete por paso, el otro lado confirma, y mientras lo viejo no llega lo no fiable (fotos) se tira.
        const float CadaPaquete = 1f / 40f, MargenDeEspera = 1.7f;
        const int SinConfirmarSiempre = 3, NoFiablesEnCola = 3;

        sealed class Canal
        {
            public readonly List<(byte[] datos, bool fiable)> Salida = new List<(byte[], bool)>();
            public readonly Queue<(ushort numero, float cuando)> EnViaje = new Queue<(ushort, float)>();
            public ushort Enviado, Recibido;
            public bool DeboConfirmar;
            // Ida y vuelta sin cola: la menor de los ultimos dos periodos de 10 s.
            public float Menor = 0.4f, MenorPrevia = 0.4f, CambioDePeriodo;
            public float SinCola => Mathf.Min(Menor, MenorPrevia);
        }

        readonly Dictionary<int, Canal> canales = new Dictionary<int, Canal>();
        float reloj, relojDeMedida;
        long bytesMedidos; int confMedidos;
        static readonly bool Medir = Array.IndexOf(Environment.GetCommandLineArgs(), "-redmedir") >= 0;
        public int Tirados { get; private set; }
        public int Confirmados { get; private set; }
        public long Bytes { get; private set; }
        public float Demora { get; private set; }      // ida y vuelta del ultimo paquete confirmado

        Canal De(int par)
        {
            if (!canales.TryGetValue(par, out var c)) canales[par] = c = new Canal();
            return c;
        }

        public void Enviar(int par, byte[] datos, bool fiable)
        {
            if (cerrado || runner == null || !runner.IsRunning) return;
            if (EsAnfitrion ? !pares.ContainsKey(par) : !runner.IsConnectedToServer) return;   // antes de conectar Fusion revienta
            var c = De(EsAnfitrion ? par : 0);
            c.Salida.Add((datos, fiable));
            if (fiable) return;
            int sueltos = 0;
            for (int i = c.Salida.Count - 1; i >= 0; i--)
                if (!c.Salida[i].fiable && ++sueltos > NoFiablesEnCola) { c.Salida.RemoveAt(i); Tirados++; }
        }

        public void Paso(float dt)
        {
            reloj += dt;
            if (Medir && (relojDeMedida += dt) >= 2f)
            {
                relojDeMedida = 0f;
                int cola = 0; foreach (var c in canales.Values) cola = Mathf.Max(cola, c.EnViaje.Count);
                Debug.Log($"[RedMedida] {(EsAnfitrion ? "anfitrion" : "invitado")} t={Time.realtimeSinceStartup:0} bytes/s={(Bytes - bytesMedidos) / 2} confirmados/s={(Confirmados - confMedidos) / 2} demora={Demora * 1000f:0} enviaje={cola} tirados={Tirados}");
                bytesMedidos = Bytes; confMedidos = Confirmados;
            }
            if (reloj < CadaPaquete) return;
            reloj = 0f;
            Vaciar(false);
        }

        void Vaciar(bool todo)
        {
            if (runner == null || !runner.IsRunning || (!EsAnfitrion && !runner.IsConnectedToServer)) return;
            foreach (var par in canales)
            {
                var c = par.Value;
                float ahora = Time.realtimeSinceStartup;
                bool atascado = c.EnViaje.Count > SinConfirmarSiempre && ahora - c.EnViaje.Peek().cuando > Mathf.Max(0.12f, c.SinCola) * MargenDeEspera;
                bool datos = c.Salida.Count > 0 && (todo || !atascado);
                if (!datos && !c.DeboConfirmar) continue;
                var m = new System.IO.MemoryStream();
                using var w = new System.IO.BinaryWriter(m);
                // numero 0 = solo confirma
                if (datos) { if (++c.Enviado == 0) c.Enviado = 1; c.EnViaje.Enqueue((c.Enviado, ahora)); }
                w.Write(datos ? c.Enviado : (ushort)0); w.Write(c.Recibido);
                if (datos) { foreach (var s in c.Salida) { w.Write(s.datos.Length); w.Write(s.datos); } c.Salida.Clear(); }
                c.DeboConfirmar = false;
                w.Flush();
                Bytes += m.Length;
                if (!EsAnfitrion) runner.SendReliableDataToServer(Clave, m.ToArray());
                else if (pares.TryGetValue(par.Key, out var p)) runner.SendReliableDataToPlayer(p, Clave, m.ToArray());
            }
        }

        void Llego(int de, byte[] paquete)
        {
            var c = De(de);
            using var r = new System.IO.BinaryReader(new System.IO.MemoryStream(paquete));
            try
            {
                ushort numero = r.ReadUInt16(), confirmado = r.ReadUInt16();
                while (c.EnViaje.Count > 0 && (short)(confirmado - c.EnViaje.Peek().numero) >= 0)
                {
                    Demora = Time.realtimeSinceStartup - c.EnViaje.Dequeue().cuando;
                    float t = Time.realtimeSinceStartup;
                    if (t > c.CambioDePeriodo) { c.CambioDePeriodo = t + 10f; c.MenorPrevia = c.Menor; c.Menor = Demora; }
                    c.Menor = Mathf.Min(c.Menor, Demora); Confirmados++;
                }
                if (numero == 0) return;
                c.Recibido = numero; c.DeboConfirmar = true;
                while (r.BaseStream.Position < paquete.Length)
                {
                    int n = r.ReadInt32();
                    if (n < 0 || n > paquete.Length) return;
                    entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Datos, De = de, Datos = r.ReadBytes(n) });
                }
            }
            catch (System.IO.EndOfStreamException) { }   // paquete cortado: se descarta
        }

        public bool TryRecibir(out Paquete p)
        {
            if (entrada.Count > 0) { p = entrada.Dequeue(); return true; }
            p = default;
            return false;
        }

        public void Expulsar(int par) { if (pares.TryGetValue(par, out var p)) runner.Disconnect(p); }

        public void Cerrar()
        {
            if (cerrado) return;
            Vaciar(true);
            cerrado = true;
            if (runner != null) runner.Shutdown();
            else if (this != null) Destroy(gameObject);   // Fusion ya se pudo llevar el objeto
        }

        public void OnPlayerJoined(NetworkRunner r, PlayerRef player)
        {
            if (!EsAnfitrion || player == r.LocalPlayer) return;
            pares[player.PlayerId] = player;
            entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Entro, De = player.PlayerId });
        }

        public void OnPlayerLeft(NetworkRunner r, PlayerRef player)
        {
            if (!EsAnfitrion || !pares.Remove(player.PlayerId)) return;
            canales.Remove(player.PlayerId);
            entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Salio, De = player.PlayerId });
        }

        public void OnReliableDataReceived(NetworkRunner r, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
        {
            var copia = new byte[data.Count];
            Array.Copy(data.Array, data.Offset, copia, 0, data.Count);
            Llego(EsAnfitrion ? player.PlayerId : 0, copia);
        }

        public void OnShutdown(NetworkRunner r, ShutdownReason reason)
        {
            if (!cerrado) entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Salio, De = 0, Motivo = !EsAnfitrion && reason == ShutdownReason.DisconnectedByPluginLogic ? "El anfitrión cerró la partida" : "Se cortó la sala: " + reason });
            Destroy(gameObject);
        }

        public void OnDisconnectedFromServer(NetworkRunner r, NetDisconnectReason reason) => Fallar("Desconectado: " + reason);
        // Al jugador, que hacer; el motivo tecnico queda en el registro.
        static string SinConexion(string motivo) { Debug.LogWarning("[Fusion] sin conexion: " + motivo); return "No se pudo conectar. Revisá tu internet y probá de nuevo."; }

        public void OnConnectFailed(NetworkRunner r, NetAddress remoteAddress, NetConnectFailedReason reason) => Fallar(SinConexion(reason.ToString()));
        public void OnConnectedToServer(NetworkRunner r) { }
        public void OnConnectRequest(NetworkRunner r, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
        public void OnCustomAuthenticationResponse(NetworkRunner r, Dictionary<string, object> data) { }
        public void OnHostMigration(NetworkRunner r, HostMigrationToken token) { }
        public void OnInput(NetworkRunner r, NetworkInput input) { }
        public void OnInputMissing(NetworkRunner r, PlayerRef player, NetworkInput input) { }
        public void OnObjectEnterAOI(NetworkRunner r, NetworkObject obj, PlayerRef player) { }
        public void OnObjectExitAOI(NetworkRunner r, NetworkObject obj, PlayerRef player) { }
        public void OnReliableDataProgress(NetworkRunner r, PlayerRef player, ReliableKey key, float progress) { }
        public void OnSceneLoadDone(NetworkRunner r) { }
        public void OnSceneLoadStart(NetworkRunner r) { }
        public void OnSessionListUpdated(NetworkRunner r, List<SessionInfo> sessionList) { }
        public void OnUserSimulationMessage(NetworkRunner r, SimulationMessagePtr message) { }
    }
}
#endif
