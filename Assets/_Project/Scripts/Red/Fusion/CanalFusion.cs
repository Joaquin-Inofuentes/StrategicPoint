#if SP_FUSION
// Canal comun del lobby sobre Photon Fusion: una sesion en modo Shared, invisible y con nombre fijo, donde estan los que miran el menu.
// Solo compila con el SDK instalado (Docs/ACTIVAR_PHOTON.md). No replica objetos: manda mensajes fiables de un jugador a otro.
using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;

namespace SP.Red.Lobby
{
    public sealed class CanalFusion : MonoBehaviour, INetworkRunnerCallbacks, ICanalComun
    {
        // Photon recomienda no pasar de unos 500 mensajes por segundo por sesion. Si una esta llena se prueba la siguiente: los de dos
        // sesiones distintas no se ven en la lista (siempre pueden entrar con el codigo).
        public const int PorSesion = 60, Sesiones = 5;
        static readonly ReliableKey Clave = ReliableKey.FromInts(0x53, 0x50, 1, 0);

        readonly Queue<PaqueteDeCanal> entrada = new Queue<PaqueteDeCanal>();
        readonly Dictionary<int, PlayerRef> pares = new Dictionary<int, PlayerRef>();
        static readonly bool Medir = Array.IndexOf(Environment.GetCommandLineArgs(), "-redmedir") >= 0;
        NetworkRunner runner;
        bool cerrado, dentro;

        // Las pruebas usan un canal propio: en el de todos se cruzarian entre ellas y les aparecerian a los jugadores.
        public static string Aparte = "";

        public static CanalFusion Abrir()
        {
            var go = new GameObject("CanalFusion");
            DontDestroyOnLoad(go);
            var c = go.AddComponent<CanalFusion>();
            c.Conectar();
            return c;
        }

        async void Conectar()
        {
            try
            {
                for (int n = 1; n <= Sesiones && !cerrado; n++)
                {
                    // Cada intento necesita un runner nuevo: Shutdown se lleva su objeto.
                    var hijo = new GameObject("Runner");
                    hijo.transform.SetParent(transform, false);
                    var este = runner = hijo.AddComponent<NetworkRunner>();
                    este.ProvideInput = false;
                    este.AddCallbacks(this);
                    var args = new StartGameArgs { GameMode = GameMode.Shared, SessionName = $"SP-MENU-{SesionEnRed.Protocolo}.{ProtocoloDeLobby.Version}{Aparte}-{n}", PlayerCount = PorSesion, IsVisible = false };
                    TransporteFusion.PorDonde(ref args);
                    var r = await este.StartGame(args);
                    if (cerrado) { if (r.Ok) _ = este.Shutdown(); return; }
                    if (r.Ok)
                    {
                        este.ReliableDataSendRate = 60;
                        dentro = true;
                        entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Conecto });
                        return;
                    }
                    if (r.ShutdownReason != ShutdownReason.GameIsFull) { Fallar(TransporteFusion.Motivo(r.ShutdownReason, "")); return; }
                }
                Fallar("Hay demasiada gente conectada");
            }
            catch (Exception e) { Fallar(e.Message); }
        }

        void Fallar(string motivo) { if (!cerrado) entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Fallo, Motivo = motivo }); }

        public void Paso(float dt) { }   // el runner se mueve solo

        public void Enviar(int par, byte[] datos)
        {
            if (cerrado || !dentro || runner == null || !runner.IsRunning || !pares.TryGetValue(par, out var p)) return;
            // Adelante va mi numero: ver OnReliableDataReceived.
            var m = new byte[4 + datos.Length];
            BitConverter.GetBytes(runner.LocalPlayer.PlayerId).CopyTo(m, 0); datos.CopyTo(m, 4);
            if (Medir) Debug.Log($"[Canal] {runner.LocalPlayer.PlayerId} -> {par} tipo {datos[1]}");
            runner.SendReliableDataToPlayer(p, Clave, m);
        }

        public bool TryRecibir(out PaqueteDeCanal p)
        {
            if (entrada.Count > 0) { p = entrada.Dequeue(); return true; }
            p = default;
            return false;
        }

        public void Cerrar()
        {
            if (cerrado) return;
            cerrado = true;
            if (dentro && runner != null) _ = runner.Shutdown();
            if (this != null) Destroy(gameObject, 2f);
        }

        public void OnPlayerJoined(NetworkRunner r, PlayerRef player)
        {
            if (r != runner || player == r.LocalPlayer) return;
            pares[player.PlayerId] = player;
            entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Entro, De = player.PlayerId });
        }

        public void OnPlayerLeft(NetworkRunner r, PlayerRef player)
        {
            if (r == runner && pares.Remove(player.PlayerId)) entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Salio, De = player.PlayerId });
        }

        public void OnReliableDataReceived(NetworkRunner r, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
        {
            if (r != runner || data.Count < 6 || data.Count > ProtocoloDeLobby.LargoMaximo + 4) return;
            int dice = BitConverter.ToInt32(data.Array, data.Offset);
            if (Medir) Debug.Log($"[Canal] yo {r.LocalPlayer.PlayerId}, segun Fusion de {player.PlayerId}, dice ser {dice}, tipo {data.Array[data.Offset + 5]}");
            // Medido con Fusion 2.0.12: en modo Shared "player" es el que recibe, no el que manda. Por eso el remitente viaja en el mensaje (y un
            // cliente modificado podria hacerse pasar por otro: el lobby es para jugar entre conocidos, igual que las partidas).
            int de = pares.ContainsKey(player.PlayerId) ? player.PlayerId : dice;
            var copia = new byte[data.Count - 4];
            Array.Copy(data.Array, data.Offset + 4, copia, 0, copia.Length);
            entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Datos, De = de, Datos = copia });
        }

        public void OnShutdown(NetworkRunner r, ShutdownReason reason) { if (r == runner && dentro) { dentro = false; Fallar("Se cortó la conexión"); } }
        public void OnDisconnectedFromServer(NetworkRunner r, NetDisconnectReason reason) { if (r == runner && dentro) { dentro = false; Fallar("Se cortó la conexión"); } }
        public void OnConnectFailed(NetworkRunner r, NetAddress remoteAddress, NetConnectFailedReason reason) { }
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
