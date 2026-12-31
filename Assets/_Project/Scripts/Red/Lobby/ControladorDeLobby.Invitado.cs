using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SP.Red.Lobby
{
    // Lado del invitado: los carteles que me llegaron, en orden de llegada (la pantalla muestra los tres primeros).
    public sealed partial class ControladorDeLobby
    {
        readonly List<InvitacionEntrante> entrantes = new List<InvitacionEntrante>();
        readonly Dictionary<string, double> rechazadas = new Dictionary<string, double>();   // sala -> hasta cuando no me puede insistir
        double esperandoHasta;

        public IReadOnlyList<InvitacionEntrante> Entrantes => entrantes;
        public bool EsperandoEntrar => entrantes.Exists(e => e.Aceptada);
        public float Resta(InvitacionEntrante e) => (float)Math.Max(0.0, e.Vence - reloj.Ahora);

        void LeerInvitacion(int de, BinaryReader r)
        {
            var e = new InvitacionEntrante
            {
                InviteId = r.ReadInt32(), RoomId = TextoDeRed.Leer(r), CreadorId = TextoDeRed.Leer(r), Creador = ReglasDeLobby.NombreLimpio(TextoDeRed.Leer(r)),
                Ocupados = r.ReadByte(), Maximo = r.ReadByte(), Partida = r.ReadUInt16(), Par = de, Llego = reloj.Ahora,
            };
            float ttl = r.ReadSingle();
            if (e.RoomId.Length == 0 || e.RoomId.Length > 40 || float.IsNaN(ttl)) return;
            e.Vence = reloj.Ahora + Math.Max(1f, Math.Min(ReglasDeLobby.INVITE_TTL_SEC, ttl));   // duracion, contada con mi reloj
            bool insiste = rechazadas.TryGetValue(e.RoomId, out double hasta) && reloj.Ahora < hasta;
            if (Lugar != EstadoDePresencia.AVAILABLE || !allowInvites || EsperandoEntrar || insiste || entrantes.Count >= 20)
            {
                canal?.Enviar(de, ProtocoloDeLobby.Simple(MensajeDeLobby.Rechazar, e.InviteId, insiste ? MotivoDeLobby.Rechazada : MotivoDeLobby.YaNoPuede));
                return;
            }
            entrantes.RemoveAll(x => x.RoomId == e.RoomId);   // la misma sala insiste: un solo cartel
            entrantes.Add(e);
            canal?.Enviar(de, ProtocoloDeLobby.Simple(MensajeDeLobby.Recibida, e.InviteId));
            Bus.Publicar(new LlegoUnaInvitacion { Invitacion = e });
        }

        public void Rechazar(InvitacionEntrante e)
        {
            if (!entrantes.Contains(e) || e.Aceptada) return;
            entrantes.Remove(e);
            rechazadas[e.RoomId] = reloj.Ahora + ReglasDeLobby.PLAYER_REJECT_CD_SEC - ReglasDeLobby.GRACIA_SEC;   // el creador cuenta desde que le llega el no
            canal?.Enviar(e.Par, ProtocoloDeLobby.Simple(MensajeDeLobby.Rechazar, e.InviteId, MotivoDeLobby.Rechazada));
            Bus.Publicar(new SeFueLaInvitacion { Invitacion = e, Motivo = "" });
        }

        // Pide el lugar. Las demas se cancelan ya: si despues me dicen "sala llena" sigo disponible para que me vuelvan a invitar.
        public bool Aceptar(InvitacionEntrante e)
        {
            if (!entrantes.Contains(e) || EsperandoEntrar || Lugar != EstadoDePresencia.AVAILABLE || Resta(e) <= 0f) return false;
            e.Aceptada = true; esperandoHasta = reloj.Ahora + ReglasDeLobby.RESPUESTA_SEC;
            canal?.Enviar(e.Par, ProtocoloDeLobby.Simple(MensajeDeLobby.Aceptar, e.InviteId));
            SoltarEntrantes(x => x != e, "", MotivoDeLobby.YaNoPuede);
            return true;
        }

        void LeerEntrar(int de, int id, string codigo)
        {
            var e = entrantes.FirstOrDefault(x => x.InviteId == id && x.Par == de && x.Aceptada);
            if (e == null || CodigoDeSala.Normalizar(codigo).Length != CodigoDeSala.Largo) return;
            entrantes.Remove(e);
            Bus.Publicar(new SeFueLaInvitacion { Invitacion = e, Motivo = "" });
            Bus.Publicar(new HayQueEntrar { Codigo = codigo, Invitacion = e });
        }

        void LeerRetiro(int de, int id, MotivoDeLobby motivo)
        {
            var e = entrantes.FirstOrDefault(x => x.InviteId == id && x.Par == de);
            if (e == null) return;
            Quitar(e, Texto(motivo));
        }

        public static string Texto(MotivoDeLobby m) => m switch
        {
            MotivoDeLobby.Llena => "Sala llena",
            MotivoDeLobby.Empezo => "La partida ya empezó",
            MotivoDeLobby.Vencida => "La invitación venció",
            MotivoDeLobby.YaEntro => "",
            MotivoDeLobby.Cerrada => "La sala se cerró",
            _ => "La invitación se canceló",
        };

        void Quitar(InvitacionEntrante e, string motivo)
        {
            entrantes.Remove(e);
            Bus.Publicar(new SeFueLaInvitacion { Invitacion = e, Motivo = motivo });
            if (motivo.Length > 0) Bus.Publicar(new AvisoDeLobby { Texto = motivo + " · " + e.Creador });
        }

        void PasoDelInvitado(double t)
        {
            for (int i = entrantes.Count - 1; i >= 0; i--)
            {
                var e = entrantes[i];
                if (e.Aceptada) { if (t >= esperandoHasta) Quitar(e, "El creador no contesta"); }
                else if (t >= e.Vence) { entrantes.RemoveAt(i); Bus.Publicar(new SeFueLaInvitacion { Invitacion = e, Motivo = "" }); }
            }
        }

        // aviso Ninguno: el creador ya no esta y no hay a quien contestarle.
        void SoltarEntrantes(Func<InvitacionEntrante, bool> cuales, string motivo, MotivoDeLobby aviso)
        {
            foreach (var e in entrantes.ToArray())
            {
                if (cuales != null && !cuales(e)) continue;
                if (aviso != MotivoDeLobby.Ninguno && !e.Aceptada) canal?.Enviar(e.Par, ProtocoloDeLobby.Simple(MensajeDeLobby.Rechazar, e.InviteId, aviso));
                Quitar(e, motivo);
            }
        }
    }
}
