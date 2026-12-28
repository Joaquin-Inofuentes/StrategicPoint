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

        public static TransporteFusion Abrir(GameMode modo, string codigo)
        {
            var go = new GameObject("TransporteFusion");
            DontDestroyOnLoad(go);
            var t = go.AddComponent<TransporteFusion>();
            t.EsAnfitrion = modo == GameMode.Host;
            t.Codigo = codigo;
            t.Conectar(modo);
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
                if (PorWebSocket)
                {
                    var a = PhotonAppSettings.Global.AppSettings.GetCopy();
                    a.Protocol = ExitGames.Client.Photon.ConnectionProtocol.WebSocketSecure;
                    string proxy = Environment.GetEnvironmentVariable("HTTPS_PROXY");
                    if (!string.IsNullOrEmpty(proxy)) a.ProxyServer = new Uri(proxy).Authority;
                    args.CustomPhotonAppSettings = a;
                    args.DisableNATPunchthrough = true;
                }
                var r = await runner.StartGame(args);
                if (!r.Ok) Fallar("No se pudo conectar: " + r.ShutdownReason);
            }
            catch (Exception e) { Fallar("No se pudo conectar: " + e.Message); }
        }

        void Fallar(string motivo) => entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Fallo, Motivo = motivo });

        public void Paso(float dt) { }   // Fusion entrega por sus propios callbacks

        // Todo va fiable: Fusion no expone mensajes de bytes sin garantia fuera de sus NetworkBehaviour.
        public void Enviar(int par, byte[] datos, bool fiable)
        {
            if (cerrado || runner == null || !runner.IsRunning) return;
            if (!EsAnfitrion) { if (runner.IsConnectedToServer) runner.SendReliableDataToServer(Clave, datos); }   // antes de conectar Fusion revienta
            else if (pares.TryGetValue(par, out var p)) runner.SendReliableDataToPlayer(p, Clave, datos);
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
            cerrado = true;
            if (runner != null) runner.Shutdown();
            else Destroy(gameObject);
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
            entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Salio, De = player.PlayerId });
        }

        public void OnReliableDataReceived(NetworkRunner r, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
        {
            var copia = new byte[data.Count];
            Array.Copy(data.Array, data.Offset, copia, 0, data.Count);
            entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Datos, De = EsAnfitrion ? player.PlayerId : 0, Datos = copia });
        }

        public void OnShutdown(NetworkRunner r, ShutdownReason reason)
        {
            if (!cerrado) entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Salio, De = 0, Motivo = "Se corto la sala: " + reason });
            Destroy(gameObject);
        }

        public void OnDisconnectedFromServer(NetworkRunner r, NetDisconnectReason reason) => Fallar("Desconectado: " + reason);
        public void OnConnectFailed(NetworkRunner r, NetAddress remoteAddress, NetConnectFailedReason reason) => Fallar("No se pudo conectar: " + reason);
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
