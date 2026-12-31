using System;
using System.Collections.Generic;

namespace SP.Red.Lobby
{
    // El lobby de esta maquina armado con las piezas del juego: identidad, canal comun y salas en uso. Sin Photon suma companeros de practica.
    public sealed class NucleoDeLobby
    {
        public readonly BusDeLobby Bus = new BusDeLobby();
        public readonly ControladorDeLobby Lobby;
        public readonly SalaDeLobby Sala;
        readonly List<CompanieroDePractica> practica = new List<CompanieroDePractica>();

        public NucleoDeLobby(IReloj reloj = null, IdentidadDeCliente yo = null)
        {
            Lobby = new ControladorDeLobby(reloj ?? new RelojMonotono(), () => EsPractica ? Canales.Simulada.Conectar() : Canales.Abrir(), yo ?? IdentidadGuardada.Tomar(), Bus) { AllowInvites = IdentidadGuardada.AllowInvites };
            Sala = new SalaDeLobby(Lobby, () => Salas.Servicio, s => Sesion.Abrir(s), Sesion.Cerrar);
        }

        public static bool EsPractica => Salas.Servicio is RedSimulada;

        public void Paso(float dt)
        {
            if (Salas.Servicio is RedSimulada red) { red.Avanzar(dt); Canales.Simulada.Avanzar(dt); }
            Practica();
            Lobby.Paso(dt);
            Sala.Paso(dt);
            foreach (var c in practica) c.Paso(dt);
        }

        // Con la red simulada no hay nadie mas: tres companeros de mentira aparecen cuando abris una sala, para probar como se invita.
        // Al empezar se van y sus lugares los cubren bots.
        void Practica()
        {
            bool hacen = EsPractica && Sala.SoyDuenio && Sala.Fase == FaseDeSala.Adentro;
            if (hacen && practica.Count == 0)
                for (int i = 1; i < ReglasDeLobby.MAX_PLAYERS; i++) practica.Add(new CompanieroDePractica(i, Lobby));
            else if (!hacen && practica.Count > 0) DespedirPractica();
        }

        public void DespedirPractica()
        {
            foreach (var c in practica) c.Irse();
            practica.Clear();
        }

        // Entra por su cuenta con el codigo, sin invitacion.
        public void SumarUnoDePractica()
        {
            Practica();
            if (Lobby.SalaLlena) return;
            foreach (var c in practica) if (c.Libre) { c.Entrar(Sala.Red.Codigo); return; }
        }
    }

    public sealed class CompanieroDePractica
    {
        readonly ControladorDeLobby lobby;
        readonly SalaDeLobby sala;
        readonly int numero;
        double contesta = -1;
        int vistas;

        public CompanieroDePractica(int numero, ControladorDeLobby de)
        {
            this.numero = numero;
            lobby = new ControladorDeLobby(new RelojAjeno(de), () => Canales.Simulada.Conectar(), new IdentidadDeCliente { ClientId = "practica-" + numero, Nombre = "COMPAÑERO " + numero });
            sala = new SalaDeLobby(lobby, () => Salas.Servicio);
            lobby.IrAlMenu();
        }

        sealed class RelojAjeno : IReloj { readonly ControladorDeLobby de; public RelojAjeno(ControladorDeLobby de) => this.de = de; public double Ahora => de.Ahora; }

        public bool Libre => sala.Fase == FaseDeSala.Afuera;
        public void Entrar(string codigo) => sala.Unirse(codigo);
        public void Irse() { sala.Salir(); lobby.Cerrar(); }

        public void Paso(float dt)
        {
            lobby.Actividad();
            lobby.Paso(dt); sala.Paso(dt);
            if (lobby.Entrantes.Count == 0) { contesta = -1; return; }
            if (contesta < 0) { vistas++; contesta = lobby.Ahora + 1.5 + numero * 1.2; }
            if (lobby.Ahora < contesta || lobby.EsperandoEntrar) return;
            if (numero == 2 && vistas == 1) lobby.Rechazar(lobby.Entrantes[0]); else lobby.Aceptar(lobby.Entrantes[0]);   // el segundo dice que no la primera vez: asi se ve ese caso
        }
    }
}
