using System;
using System.Collections.Generic;

namespace SP.Red.Lobby
{
    // Numeros del pedido de la fase 4, seccion I. Todos en segundos salvo que diga otra cosa.
    public static class ReglasDeLobby
    {
        public const int MAX_PLAYERS = IdsDeJugador.Maximo;
        public const float INVITE_TTL_SEC = 20f, BULK_INVITE_CD_SEC = 15f, PLAYER_REJECT_CD_SEC = 30f, SIN_RESPUESTA_CD_SEC = 10f;
        public const float LATIDO_SEC = 10f, PRESENCIA_VENCE_SEC = 25f;
        public const int INVITAR_A_TODOS_MAX = 20, AVISOS_A_LA_VEZ = 3;

        public const float ACUSE_SEC = 5f;        // la invitacion salio y el otro no confirmo que le llego
        public const float GRACIA_SEC = 3f;       // el invitado arranca su cuenta cuando le llega: su ultimo segundo cae despues del nuestro
        public const float RESERVA_SEC = 20f;     // acepto y esta conectando con la sala: ese lugar no se le da a otro
        public const float RESPUESTA_SEC = 8f;    // acepte y el creador no contesta
        public const float DESPEDIDA_SEC = 1f;    // antes de soltar el canal: que salga lo ultimo
        public const float INACTIVIDAD_SEC = 300f;   // menu abierto sin nadie: no se gasta un usuario simultaneo de Photon
        public const int LARGO_DE_NOMBRE = 18;

        // Sin letras de control ni etiquetas de texto enriquecido: lo que llega de otra maquina se muestra en pantalla.
        public static string NombreLimpio(string s)
        {
            var b = new System.Text.StringBuilder();
            foreach (char c in s ?? "") if (!char.IsControl(c) && !char.IsSurrogate(c) && c != '<' && c != '>' && b.Length < LARGO_DE_NOMBRE) b.Append(c);
            var limpio = b.ToString().Trim();
            return limpio.Length > 0 ? limpio : "JUGADOR";
        }
    }

    public enum EstadoDePresencia : byte { OFFLINE, AVAILABLE, IN_ROOM, IN_MATCH, IN_SOLO }
    public enum EstadoDeInvitacion : byte { IDLE, SENDING, PENDING, ACCEPTED, REJECTED, EXPIRED, CANCELLED }

    // Lo que se sabe de otro jugador conectado al canal comun. Los tiempos son del reloj de ESTA maquina.
    public sealed class PlayerPresence
    {
        public string ClientId = "", Nombre = "", RoomId = "";
        public int Instancia;            // sube con cada recarga de la pagina: la mas nueva manda
        public EstadoDePresencia Estado;
        public bool AllowInvites = true;
        public int Par;                  // a quien se le escribe en el canal
        public double Visto, DisponibleDesde;
        public bool Invitable => Estado == EstadoDePresencia.AVAILABLE && AllowInvites;
    }

    public struct Miembro
    {
        public string ClientId, Nombre;
        public bool Duenio;
    }

    public sealed class RoomState
    {
        public string RoomId = "", Codigo = "";
        public int Partida, Maximo = ReglasDeLobby.MAX_PLAYERS;
        public bool SoyDuenio;
        public bool Lista = true;        // creador: la sala ya existe en el servicio y se puede invitar
        public List<Miembro> Personas = new List<Miembro>();
        public bool Tiene(string clientId) { foreach (var m in Personas) if (m.ClientId == clientId) return true; return false; }
    }

    // Una invitacion que mande yo (creador), por (sala, jugador).
    public sealed class InviteRecord
    {
        public int InviteId;
        public string RoomId = "", ClientId = "", Nombre = "";
        public EstadoDeInvitacion Estado;
        public double Desde;             // cuando entro en este estado
        public double Enviada;
        public int Par;
    }

    // Una invitacion que me llego.
    public sealed class InvitacionEntrante
    {
        public int InviteId, Par, Partida, Ocupados, Maximo;
        public string RoomId = "", Creador = "", CreadorId = "";
        public double Llego, Vence;
        public bool Aceptada;            // ya dije que si y espero el codigo
    }

    // Reloj monotono de esta maquina. Nunca se manda una hora por la red: solo duraciones.
    public interface IReloj { double Ahora { get; } }

    public sealed class RelojMonotono : IReloj
    {
        readonly System.Diagnostics.Stopwatch s = System.Diagnostics.Stopwatch.StartNew();
        public double Ahora => s.Elapsed.TotalSeconds;
    }

    public sealed class RelojDePrueba : IReloj { public double Ahora { get; set; } }

    // Quien soy. ClientId dura lo que dura la pestaña (sessionStorage): sobrevive a F5 y no a cerrarla.
    public sealed class IdentidadDeCliente
    {
        public string ClientId, Nombre;
        public int Instancia;
    }
}
