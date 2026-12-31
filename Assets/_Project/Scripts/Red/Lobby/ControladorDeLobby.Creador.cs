using System;
using System.Collections.Generic;

namespace SP.Red.Lobby
{
    // Lado del creador. El creador es el unico que decide quien entra por invitacion: al aceptar se le pide lugar y el lo reserva.
    public sealed partial class ControladorDeLobby
    {
        readonly Dictionary<string, InviteRecord> invitaciones = new Dictionary<string, InviteRecord>();   // por ClientId: la sala es una sola
        readonly Dictionary<string, double> reservas = new Dictionary<string, double>();
        int proximaInvitacion;
        double proximoATodos = double.NegativeInfinity;

        public InviteRecord Registro(string clientId) => invitaciones.TryGetValue(clientId, out var r) ? r : null;
        public EstadoDeInvitacion EstadoDe(string clientId) => invitaciones.TryGetValue(clientId, out var r) ? r.Estado : EstadoDeInvitacion.IDLE;
        public int Ocupados => (Sala?.Personas.Count ?? 0) + reservas.Count;
        public bool SalaLlena => Sala != null && Ocupados >= Sala.Maximo;
        public float FaltaParaInvitarATodos => (float)Math.Max(0.0, proximoATodos - reloj.Ahora);

        bool Abierta => Lugar == EstadoDePresencia.IN_ROOM && Sala != null && Sala.SoyDuenio;

        public bool PuedoInvitar(string clientId)
        {
            if (!Abierta || !Sala.Lista || SalaLlena || !gente.TryGetValue(clientId, out var g) || !g.Invitable || Sala.Tiene(clientId)) return false;
            var e = EstadoDe(clientId);
            return e == EstadoDeInvitacion.IDLE || e == EstadoDeInvitacion.CANCELLED;
        }

        public bool Invitar(string clientId)
        {
            if (!PuedoInvitar(clientId)) return false;
            var g = gente[clientId];
            var r = new InviteRecord { InviteId = ++proximaInvitacion, RoomId = Sala.RoomId, ClientId = clientId, Nombre = g.Nombre, Par = g.Par, Enviada = reloj.Ahora };
            invitaciones[clientId] = r;
            canal.Enviar(g.Par, ProtocoloDeLobby.Invitar(r.InviteId, Sala, Ocupados, Yo, ReglasDeLobby.INVITE_TTL_SEC));
            Pasar(r, EstadoDeInvitacion.SENDING);
            return true;
        }

        public bool PuedoInvitarATodos => Abierta && Sala.Lista && !SalaLlena && FaltaParaInvitarATodos <= 0f && Disponibles().Exists(g => EstadoDe(g.ClientId) == EstadoDeInvitacion.IDLE);

        // Solo a los que no tienen nada en curso, hasta 20, los mas recientes primero. Devuelve a cuantos.
        public int InvitarATodos()
        {
            if (!PuedoInvitarATodos) return 0;
            int n = 0;
            foreach (var g in Disponibles())
                if (n < ReglasDeLobby.INVITAR_A_TODOS_MAX && EstadoDe(g.ClientId) == EstadoDeInvitacion.IDLE && Invitar(g.ClientId)) n++;
            if (n > 0) proximoATodos = reloj.Ahora + ReglasDeLobby.BULK_INVITE_CD_SEC;
            return n;
        }

        // Quien esta en la sala, segun la sala de verdad.
        public void ActualizarSala(IEnumerable<Miembro> personas, int partida)
        {
            if (Sala == null) return;
            var antes = Sala.Personas;
            Sala.Personas = new List<Miembro>(personas); Sala.Partida = partida;
            if (!Abierta) return;
            foreach (var m in Sala.Personas)
            {
                if (m.ClientId == Yo.ClientId) continue;
                if (!antes.Exists(x => x.ClientId == m.ClientId)) instanciaAdentro[m.ClientId] = instanciaVista.TryGetValue(m.ClientId, out int vista) ? vista : int.MaxValue;   // sin haberlo visto no se puede comparar: decide la sala
                bool reservado = reservas.Remove(m.ClientId);
                if (!invitaciones.TryGetValue(m.ClientId, out var r)) continue;
                if (r.Estado == EstadoDeInvitacion.SENDING || r.Estado == EstadoDeInvitacion.PENDING)
                {
                    // Entro con el codigo mientras la invitacion estaba en el aire.
                    canal?.Enviar(r.Par, ProtocoloDeLobby.Simple(MensajeDeLobby.Cancelar, r.InviteId, MotivoDeLobby.YaEntro));
                    Pasar(r, EstadoDeInvitacion.CANCELLED);
                }
                else if (reservado && r.Estado != EstadoDeInvitacion.ACCEPTED) Pasar(r, EstadoDeInvitacion.ACCEPTED);
            }
            // El que se fue de la sala se puede volver a invitar.
            foreach (var m in antes) if (!Sala.Tiene(m.ClientId) && EstadoDe(m.ClientId) == EstadoDeInvitacion.ACCEPTED) { Pasar(invitaciones[m.ClientId], EstadoDeInvitacion.IDLE); invitaciones.Remove(m.ClientId); }
        }

        void LeerRespuesta(int de, MensajeDeLobby tipo, int id, MotivoDeLobby motivo)
        {
            InviteRecord r = null;
            foreach (var x in invitaciones.Values) if (x.InviteId == id && x.Par == de) r = x;
            if (r == null || !Abierta)
            {
                if (tipo == MensajeDeLobby.Aceptar) Negar(de, id, MotivoDeLobby.Cerrada);
                return;
            }
            switch (tipo)
            {
                case MensajeDeLobby.Recibida:
                    if (r.Estado == EstadoDeInvitacion.SENDING) Pasar(r, EstadoDeInvitacion.PENDING);
                    break;
                case MensajeDeLobby.Rechazar:
                    if (r.Estado != EstadoDeInvitacion.SENDING && r.Estado != EstadoDeInvitacion.PENDING) break;
                    Pasar(r, motivo == MotivoDeLobby.Rechazada ? EstadoDeInvitacion.REJECTED : EstadoDeInvitacion.CANCELLED);
                    break;
                case MensajeDeLobby.Aceptar:
                    bool aTiempo = r.Estado == EstadoDeInvitacion.SENDING || r.Estado == EstadoDeInvitacion.PENDING
                        || (r.Estado == EstadoDeInvitacion.EXPIRED && reloj.Ahora - r.Enviada <= ReglasDeLobby.INVITE_TTL_SEC + ReglasDeLobby.GRACIA_SEC);
                    if (!aTiempo) { Negar(de, id, MotivoDeLobby.Vencida); break; }
                    if (SalaLlena) { Negar(de, id, MotivoDeLobby.Llena); Pasar(r, EstadoDeInvitacion.CANCELLED); break; }
                    reservas[r.ClientId] = reloj.Ahora + ReglasDeLobby.RESERVA_SEC;
                    canal.Enviar(de, ProtocoloDeLobby.Entrar(id, Sala.Codigo));
                    Pasar(r, EstadoDeInvitacion.ACCEPTED);
                    break;
            }
        }

        void Negar(int par, int id, MotivoDeLobby motivo) => canal?.Enviar(par, ProtocoloDeLobby.Simple(MensajeDeLobby.Negada, id, motivo));

        void PasoDelCreador(double t)
        {
            if (invitaciones.Count == 0) return;
            foreach (var r in new List<InviteRecord>(invitaciones.Values))
                switch (r.Estado)
                {
                    case EstadoDeInvitacion.SENDING: if (t - r.Desde >= ReglasDeLobby.ACUSE_SEC) Pasar(r, EstadoDeInvitacion.EXPIRED); break;
                    case EstadoDeInvitacion.PENDING: if (t - r.Enviada >= ReglasDeLobby.INVITE_TTL_SEC) Pasar(r, EstadoDeInvitacion.EXPIRED); break;
                    case EstadoDeInvitacion.REJECTED: if (t - r.Desde >= ReglasDeLobby.PLAYER_REJECT_CD_SEC) Libre(r); break;
                    case EstadoDeInvitacion.EXPIRED: if (t - r.Desde >= ReglasDeLobby.SIN_RESPUESTA_CD_SEC) Libre(r); break;
                    case EstadoDeInvitacion.CANCELLED: Libre(r); break;
                    case EstadoDeInvitacion.ACCEPTED:   // acepto y nunca llego a la sala: su lugar vuelve
                        if (reservas.TryGetValue(r.ClientId, out double hasta) && t >= hasta) { reservas.Remove(r.ClientId); Pasar(r, EstadoDeInvitacion.EXPIRED); }
                        break;
                }
        }

        void Libre(InviteRecord r) { invitaciones.Remove(r.ClientId); Pasar(r, EstadoDeInvitacion.IDLE); }

        void Pasar(InviteRecord r, EstadoDeInvitacion e)
        {
            r.Estado = e; r.Desde = reloj.Ahora;
            Bus.Publicar(new CambioLaInvitacion { Registro = r });
        }

        // Ese jugador dejo de poder responder (se fue, se puso a jugar, entro a otra sala). El rechazo se recuerda aunque vuelva a entrar.
        void DejoDeEstar(string clientId)
        {
            if (invitaciones.TryGetValue(clientId, out var r) && (r.Estado == EstadoDeInvitacion.SENDING || r.Estado == EstadoDeInvitacion.PENDING)) Pasar(r, EstadoDeInvitacion.CANCELLED);
        }

        // Recargo la pagina: es el mismo jugador con otra conexion. El cartel que tenia en pantalla ya no existe.
        void SeRecargo(PlayerPresence g)
        {
            DejoDeEstar(g.ClientId);
            if (reservas.Remove(g.ClientId) && invitaciones.TryGetValue(g.ClientId, out var r)) Pasar(r, EstadoDeInvitacion.CANCELLED);
        }

        // La sala se cierra o arranca: nadie se queda con un cartel que ya no sirve. Al que ya acepto no se le corta: puede entrar a la partida empezada.
        void CancelarTodas(MotivoDeLobby motivo)
        {
            foreach (var r in new List<InviteRecord>(invitaciones.Values))
            {
                bool enElAire = r.Estado == EstadoDeInvitacion.SENDING || r.Estado == EstadoDeInvitacion.PENDING || (r.Estado == EstadoDeInvitacion.EXPIRED && reloj.Ahora - r.Enviada <= ReglasDeLobby.INVITE_TTL_SEC + ReglasDeLobby.GRACIA_SEC);
                if (!enElAire) continue;
                canal?.Enviar(r.Par, ProtocoloDeLobby.Simple(MensajeDeLobby.Cancelar, r.InviteId, motivo));
                Pasar(r, EstadoDeInvitacion.CANCELLED);
            }
            invitaciones.Clear(); reservas.Clear(); instanciaAdentro.Clear(); proximoATodos = double.NegativeInfinity;
        }
    }
}
