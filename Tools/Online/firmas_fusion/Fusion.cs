// Solo las firmas de Photon Fusion 2.0.12 que usan TransporteFusion.cs y CanalFusion.cs, escritas a mano: sirven para comprobar que ese archivo compila en una
// maquina sin el SDK (prueba TOT-RED-FUSION-COMPILA). No hacen nada, no van en el juego y Unity no las ve (estan fuera de Assets).
// Con el SDK instalado la misma prueba compila tambien contra el SDK de verdad: si estas firmas quedan viejas, se nota ahi.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Fusion
{
    public enum GameMode { Single = 1, Shared, Server, Host, Client, AutoHostOrClient }
    public enum ShutdownReason { Ok, DisconnectedByPluginLogic, GameClosed, GameNotFound, MaxCcuReached, GameIsFull }
    public struct PlayerRef : IEquatable<PlayerRef>
    {
        public int PlayerId => 0;
        public bool Equals(PlayerRef o) => true;
        public override bool Equals(object o) => o is PlayerRef;
        public override int GetHashCode() => 0;
        public static bool operator ==(PlayerRef a, PlayerRef b) => true;
        public static bool operator !=(PlayerRef a, PlayerRef b) => false;
    }
    public class SessionInfo { }
    public class HostMigrationToken { }
    public class NetworkInput { }
    public class NetworkObject : UnityEngine.MonoBehaviour { }
    public class SimulationMessagePtr { }
    public static class NetworkRunnerCallbackArgs { public class ConnectRequest { } }
    public struct StartGameResult { public bool Ok => true; public ShutdownReason ShutdownReason => default; }
    public class TickRate { public struct Selection { public int Client, ServerIndex, ClientSendIndex, ServerSendIndex; } }
    public class SimulationConfig { public TickRate.Selection TickRateSelection; }
    public class NetworkConfiguration { public double ConnectionTimeout; }
    public class NetworkProjectConfig
    {
        public static NetworkProjectConfig Global => null;
        public SimulationConfig Simulation; public NetworkConfiguration Network;
        public static string Serialize(NetworkProjectConfig c) => null;
        public static NetworkProjectConfig Deserialize(string s) => null;
    }
    public struct StartGameArgs
    {
        public GameMode GameMode; public string SessionName; public int? PlayerCount; public bool? EnableClientSessionCreation, IsVisible;
        public NetworkProjectConfig Config; public Photon.Realtime.FusionAppSettings CustomPhotonAppSettings; public bool DisableNATPunchthrough;
    }
    public class NetworkRunner : UnityEngine.MonoBehaviour
    {
        public bool ProvideInput { get; set; }
        public bool IsRunning => false;
        public bool IsConnectedToServer => false;
        public PlayerRef LocalPlayer => default;
        public int ReliableDataSendRate { get; set; }
        public void AddCallbacks(params INetworkRunnerCallbacks[] c) { }
        public Task<StartGameResult> StartGame(StartGameArgs a) => null;
        public Task Shutdown(bool destroyGameObject = true, ShutdownReason reason = ShutdownReason.Ok, bool force = false) => null;
        public void Disconnect(PlayerRef p, byte[] token = null) { }
        public void SendReliableDataToServer(Sockets.ReliableKey k, byte[] d) { }
        public void SendReliableDataToPlayer(PlayerRef p, Sockets.ReliableKey k, byte[] d) { }
    }
    public interface INetworkRunnerCallbacks
    {
        void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player);
        void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player);
        void OnPlayerJoined(NetworkRunner runner, PlayerRef player);
        void OnPlayerLeft(NetworkRunner runner, PlayerRef player);
        void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason);
        void OnDisconnectedFromServer(NetworkRunner runner, Sockets.NetDisconnectReason reason);
        void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token);
        void OnConnectFailed(NetworkRunner runner, Sockets.NetAddress remoteAddress, Sockets.NetConnectFailedReason reason);
        void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message);
        void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, Sockets.ReliableKey key, ArraySegment<byte> data);
        void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, Sockets.ReliableKey key, float progress);
        void OnInput(NetworkRunner runner, NetworkInput input);
        void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input);
        void OnConnectedToServer(NetworkRunner runner);
        void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList);
        void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data);
        void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken);
        void OnSceneLoadDone(NetworkRunner runner);
        void OnSceneLoadStart(NetworkRunner runner);
    }
}

namespace Fusion.Sockets
{
    public struct ReliableKey { public static ReliableKey FromInts(int a, int b, int c, int d) => default; }
    public enum NetDisconnectReason { Unknown }
    public enum NetConnectFailedReason { Timeout }
    public struct NetAddress { }
}

namespace Fusion.Photon.Realtime
{
    public class FusionAppSettings { public ExitGames.Client.Photon.ConnectionProtocol Protocol; public string ProxyServer; public FusionAppSettings GetCopy() => null; }
    public class PhotonAppSettings { public static PhotonAppSettings Global => null; public FusionAppSettings AppSettings; }
}

namespace ExitGames.Client.Photon { public enum ConnectionProtocol : byte { Udp, Tcp, WebSocket = 4, WebSocketSecure = 5 } }
