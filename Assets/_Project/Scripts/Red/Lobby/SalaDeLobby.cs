using System;
using System.Collections.Generic;

namespace SP.Red.Lobby
{
    public enum FaseDeSala { Afuera, Entrando, Adentro, Jugando }
    public struct CambioLaSala { }
    public struct EmpezoLaPartida { public int Partida; }

    // Une la sala de verdad (SesionEnRed) con la logica del lobby: crear, entrar, salir, empezar y avisar por que se cerro.
    public sealed class SalaDeLobby
    {
        public const float SilencioEnElLobby = ReglasDeLobby.PRESENCIA_VENCE_SEC;   // cambiar de pestaña un rato (para pasar el codigo) no te saca

        public readonly ControladorDeLobby Lobby;
        readonly Func<IServicioDeSalas> salas;
        readonly Action<SesionEnRed> alAbrir;
        readonly Action alCerrar;
        string huella = "";
        bool reintentada;

        public SesionEnRed Red { get; private set; }
        public FaseDeSala Fase { get; private set; }
        public int Partida { get; private set; } = 1;
        public string UltimoAviso { get; private set; } = "";
        public Func<int, bool> EsValida = _ => true;   // partidas que esta version del juego conoce
        public bool SoyDuenio => Red != null && Red.EsAnfitrion;

        // alAbrir/alCerrar: donde queda la sesion en curso (en el juego, Sesion.Abrir y Sesion.Cerrar).
        public SalaDeLobby(ControladorDeLobby lobby, Func<IServicioDeSalas> salas, Action<SesionEnRed> alAbrir = null, Action alCerrar = null)
        {
            Lobby = lobby; this.salas = salas; this.alAbrir = alAbrir; this.alCerrar = alCerrar;
            lobby.Bus.Suscribir<HayQueEntrar>(e => Unirse(e.Codigo));
            lobby.Reaparecio = id => { if (SoyDuenio) Red.LiberarPorId(id); };
        }

        SesionEnRed.Ficha Yo => new SesionEnRed.Ficha { Id = Lobby.Yo.ClientId, Nombre = Lobby.Yo.Nombre };

        public void Crear(int partida)
        {
            Soltar("");
            Partida = partida; reintentada = false;
            AbrirSala();
        }

        void AbrirSala()
        {
            Poner(new SesionEnRed(salas().Crear(), Yo));
            Red.Elegir(Partida);
            Lobby.EntrarASala(new RoomState { RoomId = Guid.NewGuid().ToString("N").Substring(0, 12), Codigo = Red.Codigo, SoyDuenio = true, Partida = Partida, Lista = Red.Lista });
            Fase = FaseDeSala.Adentro;
            Contar();
        }

        public bool Unirse(string codigo)
        {
            codigo = CodigoDeSala.Normalizar(codigo);
            if (codigo.Length != CodigoDeSala.Largo) { Avisar($"El código tiene {CodigoDeSala.Largo} letras"); return false; }
            Soltar("");
            Poner(new SesionEnRed(salas().Unirse(codigo), Yo));
            Fase = FaseDeSala.Entrando;
            Lobby.Bus.Publicar(new CambioLaSala());
            return true;
        }

        void Poner(SesionEnRed s) { Red = s; s.EsperaParaCortar = SilencioEnElLobby; huella = ""; UltimoAviso = ""; alAbrir?.Invoke(s); }

        public void Elegir(int partida)
        {
            Partida = partida;
            if (SoyDuenio && Fase == FaseDeSala.Adentro) { Red.Elegir(partida); Contar(); }
        }

        public void Empezar(int semilla)
        {
            if (!SoyDuenio || Fase != FaseDeSala.Adentro || Red.Estado != EstadoDeSala.EnSala || !Red.Lista) return;
            Red.Empezar(Partida, semilla);
            Arrancar();
        }

        public void Salir() => Soltar("");

        // Cierra la sala (o sale) y vuelve a estar disponible.
        void Soltar(string aviso)
        {
            bool habia = Red != null;
            if (habia && Red.Estado != EstadoDeSala.Terminada) { Red.Cerrar(); alCerrar?.Invoke(); }   // la que ya termino queda a la vista con su motivo
            Red = null; huella = "";
            Fase = FaseDeSala.Afuera;
            if (habia) Lobby.IrAlMenu();
            if (aviso.Length > 0) Avisar(aviso);
            if (habia) Lobby.Bus.Publicar(new CambioLaSala());
        }

        void Avisar(string t) { UltimoAviso = t; Lobby.Bus.Publicar(new AvisoDeLobby { Texto = t }); }

        // Termino la partida o se volvio al menu por otro camino: la sesion ya no es nuestra.
        public void Olvidar() { Red = null; Fase = FaseDeSala.Afuera; huella = ""; }

        public void Paso(float dt)
        {
            if (Red == null || Fase == FaseDeSala.Jugando) return;
            Red.Paso(dt);
            switch (Red.Estado)
            {
                case EstadoDeSala.Terminada: Termino(Red.Motivo); return;
                case EstadoDeSala.Jugando: Arrancar(); return;
                case EstadoDeSala.EnSala:
                    if (Fase == FaseDeSala.Entrando)
                    {
                        Fase = FaseDeSala.Adentro;
                        Lobby.EntrarASala(new RoomState { RoomId = Red.Codigo, Codigo = Red.Codigo, Partida = Red.Capitulo });
                    }
                    Contar();
                    return;
            }
        }

        void Termino(string motivo)
        {
            // Creador: si la sala no llega a abrirse con el canal comun tomado, se prueba una vez sin el (queda el codigo).
            if (SoyDuenio && !Red.Lista && !reintentada && Lobby.Conectado)
            {
                reintentada = true;
                Lobby.SinCanal = true;
                AbrirSala();
                return;
            }
            bool estaba = Fase == FaseDeSala.Adentro && !SoyDuenio;
            Soltar(!estaba || motivo == SesionEnRed.SalaLlena || motivo == SesionEnRed.OtraVersion ? motivo : "La sala se cerró: el creador se fue");
        }

        void Arrancar()
        {
            if (!EsValida(Red.Capitulo)) { Red.Cerrar(SesionEnRed.OtraVersion); Soltar(SesionEnRed.OtraVersion); return; }
            Partida = Red.Capitulo;
            Fase = FaseDeSala.Jugando;
            Lobby.EmpezarPartida();
            Lobby.Bus.Publicar(new EmpezoLaPartida { Partida = Partida });
        }

        // Quien esta adentro, solo cuando cambia.
        void Contar()
        {
            var personas = new List<Miembro>();
            var h = new System.Text.StringBuilder();
            for (int i = 0; i < Red.Ocupado.Length; i++)
            {
                if (!Red.Ocupado[i]) continue;
                var f = Red.Fichas[i];
                personas.Add(new Miembro { ClientId = f.Id.Length > 0 ? f.Id : "puesto" + i, Nombre = f.Nombre.Length > 0 ? ReglasDeLobby.NombreLimpio(f.Nombre) : "Entrando...", Duenio = i == 0 });
                h.Append(i).Append(f.Id).Append(f.Nombre).Append('|');
            }
            h.Append(Red.Capitulo).Append(Red.Lista);
            if (h.ToString() == huella) return;
            huella = h.ToString();
            Lobby.Sala.Lista = Red.Lista;
            Lobby.ActualizarSala(personas, Red.Capitulo);
            Lobby.Bus.Publicar(new CambioLaSala());
        }
    }
}
