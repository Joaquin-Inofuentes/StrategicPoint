using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SP.Red.Lobby
{
    // Logica del lobby sin Unity ni pantallas: donde estoy, quien mas esta, a quien invite y quien me invito. Habla por un ICanalComun y
    // avisa por el BusDeLobby. La sala de verdad (SesionEnRed) la maneja quien la abre y aca solo se cuenta quien esta adentro.
    // Se mueve con Paso(dt); todos los tiempos salen del reloj inyectado.
    //   ControladorDeLobby.cs           lugar, canal y presencia
    //   ControladorDeLobby.Creador.cs   invitaciones que mando
    //   ControladorDeLobby.Invitado.cs  invitaciones que recibo
    public sealed partial class ControladorDeLobby
    {
        readonly IReloj reloj;
        readonly Func<ICanalComun> abrirCanal;
        public readonly BusDeLobby Bus;
        public readonly IdentidadDeCliente Yo;

        public EstadoDePresencia Lugar { get; private set; } = EstadoDePresencia.OFFLINE;
        public RoomState Sala { get; private set; }
        public bool Conectado { get; private set; }
        public string FallaDelCanal { get; private set; } = "";
        public double Ahora => reloj.Ahora;

        bool allowInvites = true;
        public bool AllowInvites
        {
            get => allowInvites;
            set
            {
                if (allowInvites == value) return;
                allowInvites = value;
                if (!value) SoltarEntrantes(null, "", MotivoDeLobby.YaNoPuede);
                Anunciar(false);
            }
        }

        ICanalComun canal;
        readonly HashSet<int> pares = new HashSet<int>();
        readonly Dictionary<string, PlayerPresence> gente = new Dictionary<string, PlayerPresence>();
        double proximoLatido, reintentar, soltarEn = -1, ultimaActividad;
        int fallas;

        public ControladorDeLobby(IReloj reloj, Func<ICanalComun> abrirCanal, IdentidadDeCliente yo, BusDeLobby bus = null)
        {
            this.reloj = reloj; this.abrirCanal = abrirCanal; Yo = yo; Bus = bus ?? new BusDeLobby();
            Yo.Nombre = ReglasDeLobby.NombreLimpio(Yo.Nombre);
            ultimaActividad = reloj.Ahora;
        }

        // ------------------------------------------------------------ donde estoy
        public void IrAlMenu()
        {
            if (Lugar == EstadoDePresencia.AVAILABLE) return;
            Actividad();
            Mudar(EstadoDePresencia.AVAILABLE, null, MotivoDeLobby.Cerrada);
        }

        public void JugarSolo() { if (Lugar != EstadoDePresencia.IN_SOLO && Lugar != EstadoDePresencia.IN_MATCH) Mudar(EstadoDePresencia.IN_SOLO, null, MotivoDeLobby.Cerrada); }
        public void EmpezarPartida() { if (Lugar != EstadoDePresencia.IN_MATCH) Mudar(EstadoDePresencia.IN_MATCH, null, MotivoDeLobby.Empezo); }
        public void Desconectar() => Mudar(EstadoDePresencia.OFFLINE, null, MotivoDeLobby.Cerrada);

        // Entre a una sala: propia (SoyDuenio) o de otro. A mano o por invitacion, lo que tenia pendiente se cae.
        public void EntrarASala(RoomState sala) => Mudar(EstadoDePresencia.IN_ROOM, sala, MotivoDeLobby.Cerrada);

        void Mudar(EstadoDePresencia lugar, RoomState sala, MotivoDeLobby alCerrar)
        {
            CancelarTodas(alCerrar);
            if (lugar != EstadoDePresencia.AVAILABLE) SoltarEntrantes(null, "", MotivoDeLobby.YaNoPuede);
            Lugar = lugar; Sala = sala;
            if (sala == null) SinCanal = false;
            if (sala != null && sala.SoyDuenio) { reintentar = 0; fallas = 0; }   // abrir una sala no espera el reintento largo
            Anunciar(sala != null && sala.SoyDuenio);
            Bus.Publicar(new CambioLaPresencia());
        }

        // Alguien toco algo. Menu abierto y nadie enfrente: se suelta el canal hasta que vuelvan.
        public void Actividad() => ultimaActividad = reloj.Ahora;
        public bool Inactivo => reloj.Ahora - ultimaActividad > ReglasDeLobby.INACTIVIDAD_SEC;

        // El canal cuesta un usuario simultaneo de Photon: solo lo tienen los que pueden ser invitados y el creador de una sala.
        public bool SinCanal { get; private set; }   // esta sala se maneja solo con el codigo
        public void DejarElCanal() { SinCanal = true; Soltar(); }
        public bool QuiereCanal => !SinCanal && ((Lugar == EstadoDePresencia.AVAILABLE && allowInvites && !Inactivo) || (Lugar == EstadoDePresencia.IN_ROOM && Sala != null && Sala.SoyDuenio));

        // ------------------------------------------------------------ canal
        public void Paso(float dt)
        {
            double t = reloj.Ahora;
            if (QuiereCanal)
            {
                soltarEn = -1;
                if (canal == null && t >= reintentar) { canal = abrirCanal(); Conectado = false; }
            }
            else if (canal != null)
            {
                if (soltarEn < 0) { if (Lugar == EstadoDePresencia.AVAILABLE) Difundir(EstadoDePresencia.OFFLINE, false); soltarEn = Conectado ? t + ReglasDeLobby.DESPEDIDA_SEC : t; }
                if (t >= soltarEn) Soltar();
            }
            if (canal != null)
            {
                canal.Paso(dt);
                while (canal != null && canal.TryRecibir(out var p)) Recibir(p);
            }
            if (Conectado && t >= proximoLatido) Latir();
            Vencer(t);
            PasoDelCreador(t);
            PasoDelInvitado(t);
        }

        void Soltar()
        {
            canal?.Cerrar();
            canal = null; Conectado = false; soltarEn = -1;
            pares.Clear();
            if (gente.Count > 0) { gente.Clear(); Bus.Publicar(new CambioLaPresencia()); }
        }

        // Al salir del juego.
        public void Cerrar() { Soltar(); Lugar = EstadoDePresencia.OFFLINE; }

        void Recibir(PaqueteDeCanal p)
        {
            switch (p.Tipo)
            {
                case TipoDeCanal.Conecto:
                    Conectado = true; FallaDelCanal = ""; fallas = 0;
                    foreach (int par in pares) Decir(par, true);
                    proximoLatido = reloj.Ahora + ReglasDeLobby.LATIDO_SEC;
                    Bus.Publicar(new CambioLaPresencia());
                    break;
                case TipoDeCanal.Entro:
                    if (pares.Add(p.De) && Conectado) Decir(p.De, false);
                    break;
                case TipoDeCanal.Salio:
                    pares.Remove(p.De);
                    foreach (var g in gente.Values.Where(g => g.Par == p.De).ToList()) Olvidar(g);
                    SoltarEntrantes(e => e.Par == p.De, "La invitación se canceló", MotivoDeLobby.Ninguno);
                    break;
                case TipoDeCanal.Fallo:
                    FallaDelCanal = string.IsNullOrEmpty(p.Motivo) ? "sin conexión" : p.Motivo;
                    SoltarEntrantes(null, "La invitación se canceló", MotivoDeLobby.Ninguno);
                    Soltar();
                    reintentar = reloj.Ahora + Math.Min(120.0, 5.0 * Math.Pow(2, Math.Min(fallas++, 5)));
                    Bus.Publicar(new CambioLaPresencia());
                    break;
                case TipoDeCanal.Datos:
                    var r = ProtocoloDeLobby.Abrir(p.Datos, out var tipo);
                    if (r == null) return;
                    try { using (r) Leer(p.De, tipo, r); }
                    catch (Exception e) when (e is IOException || e is ArgumentException || e is FormatException) { }   // mensaje cortado: se descarta
                    break;
            }
        }

        void Leer(int de, MensajeDeLobby tipo, BinaryReader r)
        {
            switch (tipo)
            {
                case MensajeDeLobby.Presencia: LeerPresencia(de, r); break;
                case MensajeDeLobby.Invitar: LeerInvitacion(de, r); break;
                case MensajeDeLobby.Entrar: LeerEntrar(de, r.ReadInt32(), TextoDeRed.Leer(r)); break;
                default: int id = r.ReadInt32(); var motivo = (MotivoDeLobby)r.ReadByte();
                    if (tipo == MensajeDeLobby.Negada || tipo == MensajeDeLobby.Cancelar) LeerRetiro(de, id, motivo);
                    else LeerRespuesta(de, tipo, id, motivo);
                    break;
            }
        }

        // ------------------------------------------------------------ presencia
        void Decir(int par, bool contestar) => canal?.Enviar(par, ProtocoloDeLobby.Presencia(Yo, Lugar, allowInvites, Sala?.RoomId, contestar));

        void Difundir(EstadoDePresencia estado, bool contestar)
        {
            if (!Conectado) return;
            var m = ProtocoloDeLobby.Presencia(Yo, estado, allowInvites, Sala?.RoomId, contestar);
            foreach (int par in pares) canal.Enviar(par, m);
        }

        void Anunciar(bool contestar) { Difundir(Lugar, contestar); proximoLatido = reloj.Ahora + ReglasDeLobby.LATIDO_SEC; }

        // El latido va solo a quien esta armando una sala: entre dos que miran el menu no le sirve a nadie, y todos contra todos crece al
        // cuadrado. El que abre una sala lo anuncia y ahi todos le contestan.
        void Latir()
        {
            proximoLatido = reloj.Ahora + ReglasDeLobby.LATIDO_SEC;
            if (Lugar == EstadoDePresencia.IN_ROOM) { Difundir(Lugar, false); return; }
            foreach (var g in gente.Values) if (g.Estado == EstadoDePresencia.IN_ROOM) Decir(g.Par, false);
        }

        void LeerPresencia(int de, BinaryReader r)
        {
            string id = TextoDeRed.Leer(r); int instancia = r.ReadInt32(); string nombre = TextoDeRed.Leer(r);
            var estado = (EstadoDePresencia)r.ReadByte(); bool permite = r.ReadBoolean(); string sala = TextoDeRed.Leer(r); bool contestar = r.ReadBoolean();
            if (id.Length == 0 || id.Length > 40 || sala.Length > 40 || !Enum.IsDefined(typeof(EstadoDePresencia), estado) || id == Yo.ClientId) return;
            if (contestar && estado != EstadoDePresencia.OFFLINE) Decir(de, false);
            if (!gente.TryGetValue(id, out var g))
            {
                if (estado == EstadoDePresencia.OFFLINE) return;
                gente[id] = g = new PlayerPresence { ClientId = id };
            }
            else if (instancia < g.Instancia) return;   // la pestaña de antes de recargar todavia no se cayo: manda la nueva
            bool antes = g.Invitable, recargo = g.Par != 0 && g.Par != de;
            g.Instancia = instancia; g.Nombre = ReglasDeLobby.NombreLimpio(nombre); g.Estado = estado; g.AllowInvites = permite; g.RoomId = sala; g.Par = de; g.Visto = reloj.Ahora;
            if (estado == EstadoDePresencia.OFFLINE) { Olvidar(g); return; }
            if (g.Invitable && !antes) g.DisponibleDesde = reloj.Ahora;
            if (recargo) SeRecargo(g);
            else if (!g.Invitable) DejoDeEstar(id);
            instanciaVista[id] = instancia;
            if (g.Invitable && EstaEnMiSala(id) && instanciaAdentro.TryGetValue(id, out int adentro) && instancia > adentro) Reaparecio?.Invoke(id);
            if (g.Invitable != antes || recargo) Bus.Publicar(new CambioLaPresencia());
        }

        // Creador: alguien que figuraba en la sala volvio a aparecer en el menu (recargo la pagina). Quien maneja la sala libera su lugar.
        public Action<string> Reaparecio;
        // Solo cuenta una pagina mas nueva que la que entro: el "disponible" que mando justo antes de entrar puede llegar despues.
        readonly Dictionary<string, int> instanciaVista = new Dictionary<string, int>(), instanciaAdentro = new Dictionary<string, int>();
        bool EstaEnMiSala(string id) => Sala != null && Sala.SoyDuenio && Sala.Tiene(id);

        void Olvidar(PlayerPresence g)
        {
            gente.Remove(g.ClientId);
            DejoDeEstar(g.ClientId);
            Bus.Publicar(new CambioLaPresencia());
        }

        void Vencer(double t)
        {
            // Sin avisar (pestaña cerrada, celular bloqueado): deja de figurar a los 25 s del ultimo latido. Solo los cuenta quien los mira.
            if (Lugar != EstadoDePresencia.IN_ROOM) { VencerCreadores(t); return; }
            List<PlayerPresence> idos = null;
            foreach (var g in gente.Values) if (t - g.Visto > ReglasDeLobby.PRESENCIA_VENCE_SEC) (idos ??= new List<PlayerPresence>()).Add(g);
            if (idos != null) foreach (var g in idos) Olvidar(g);
        }

        // El creador que me invito late cada 10 s: si se calla, su sala no existe mas.
        void VencerCreadores(double t)
        {
            List<PlayerPresence> idos = null;
            foreach (var g in gente.Values) if (g.Estado == EstadoDePresencia.IN_ROOM && t - g.Visto > ReglasDeLobby.PRESENCIA_VENCE_SEC) (idos ??= new List<PlayerPresence>()).Add(g);
            if (idos == null) return;
            foreach (var g in idos)
            {
                SoltarEntrantes(e => e.Par == g.Par, "La invitación se canceló", MotivoDeLobby.Ninguno);
                Olvidar(g);
            }
        }

        // Quien se puede invitar, del que llego ultimo al que lleva mas tiempo.
        public List<PlayerPresence> Disponibles()
        {
            var l = new List<PlayerPresence>();
            foreach (var g in gente.Values) if (g.Invitable && !(Sala != null && Sala.Tiene(g.ClientId))) l.Add(g);
            l.Sort((a, b) => a.DisponibleDesde != b.DisponibleDesde ? b.DisponibleDesde.CompareTo(a.DisponibleDesde) : string.CompareOrdinal(a.ClientId, b.ClientId));
            return l;
        }
    }
}
