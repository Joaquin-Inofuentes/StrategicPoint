using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Enemigos;
using SP.Estandarte;
using SP.Mision;
using SP.Operacion;
using SP.Rts;

namespace SP.Ai.Goap
{
    // Da GOAP a los soldados "con cabeza" de los modos con soldados (campaña, Dominio, bandera, RTS). Cada modo llama a
    // Revisar desde su propio tick. En campaña y Dominio planifican solo los enemigos (la escuadra sigue con AiBrain, plan
    // 6.2); en los modos de bandos iguales (RTS, bandera) planifican los dos, con el mismo tope cada uno, y solo mientras no
    // cumplen una orden del modo. Con cabeza = los escuderos (elite) y un oficial de peloton por cada UnOficialCada
    // soldados comunes; el resto no planifica. Nunca mas de Tope agentes a la vez. El AiBrain del elegido queda anulado
    // (no decide por su cuenta): el agente GOAP es el unico cerebro y lo usa como cuerpo (moverse y tirar).
    public static class ActivadorGoap
    {
        public const int Tope = 12;
        public const float Intervalo = 1f;
        public static int UnOficialCada = 6;

        public struct Elegido
        {
            public Soldier Soldado;
            public AgenteGoap Agente;
        }

        static readonly List<Elegido> elegidos = new List<Elegido>(Tope);
        static readonly List<Soldier> candidatos = new List<Soldier>(128);
        static MonoBehaviour director;
        static float reloj;

        // Un modo con ordenes propias (RTS) dice que soldado esta cumpliendo una: a ese GOAP no le pisa el mando.
        public static System.Func<Soldier, bool> Ocupado;
        static bool BandosIguales => director is RtsDirector || director is BanderaDirector;
        static bool DeUnBando(Soldier s) => s.Team == TeamId.Enemy || BandosIguales && s.Team == TeamId.Player;

        // Solo en bandos iguales: con una orden en curso (la del modo o la del cerebro, que sigue pendiente mientras pelea
        // de camino) el agente no decide nada. El portador del estandarte tampoco.
        public static bool EstaOcupado(Soldier s)
        {
            if (!BandosIguales || s == null) return false;
            if (s.Brain != null && s.Brain.CurrentOrderDestination.HasValue) return true;
            if (director is BanderaDirector b && b.Partida != null && (b.Portador(TeamId.Player) == s || b.Portador(TeamId.Enemy) == s)) return true;
            return Ocupado != null && Ocupado(s);
        }
        public static IReadOnlyList<Elegido> Elegidos => elegidos;
        public static int PlanesRegistrados { get; private set; }
        public static string Modo { get; private set; } = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar()
        {
            Ocupado = null; elegidos.Clear(); candidatos.Clear(); director = null; reloj = 0f; PlanesRegistrados = 0; Modo = ""; UnOficialCada = 6;
        }

        static string NombreDeModo(MonoBehaviour d) =>
            d is BanderaDirector ? "bandera" : d is DominioDirector ? "dominio" : d is RtsDirector ? "rts"
            : d is OperacionDirector ? "operacion" : d is MisionDirector ? "nivel1" : "nivel";

        public static void Revisar(MonoBehaviour quien, float dt)
        {
            if (quien != director)
            {
                // Otro modo (u otra escena): lo anterior se suelta.
                SoltarTodos();
                ServicioGoap.ReiniciarTurnos();
                director = quien;
                Modo = NombreDeModo(quien);
                reloj = Intervalo;
            }
            RegistrarPlanes();
            reloj += dt;
            if (reloj < Intervalo) return;
            reloj = 0f;
            if (!InterruptorGoap.Activo) { SoltarTodos(); return; }

            for (int i = elegidos.Count - 1; i >= 0; i--)
                if (!SigueValiendo(elegidos[i])) { Soltar(elegidos[i].Soldado); elegidos.RemoveAt(i); }
            Elegir();
        }

        public static void SoltarTodos()
        {
            for (int i = 0; i < elegidos.Count; i++) Soltar(elegidos[i].Soldado);
            elegidos.Clear();
        }

        static bool SigueValiendo(Elegido e)
        {
            var s = e.Soldado;
            return s != null && e.Agente != null && s.gameObject.activeInHierarchy && s.Health != null && s.Health.IsAlive
                && DeUnBando(s) && !OtroCerebro(s) && (s.Brain == null || !s.Brain.MontadoEnVehiculo);
        }

        // Enemigos que ya traen su propia maquina (un solo cerebro por cuerpo).
        static bool OtroCerebro(Soldier s) =>
            s.GetComponent<EnemigoDeCampo>() != null || s.GetComponent<PerroEnemigo>() != null
            || s.GetComponent<EnemigoPesado>() != null || s.GetComponent<EnemigoFrancotirador>() != null || SP.Tropa.Tipos.SoldadoDeTipo.De(s) != null;

        public static bool PuedeTenerCabeza(Soldier s)
        {
            if (s == null || !DeUnBando(s) || s.Role == RoleType.Civilian || !s.gameObject.activeInHierarchy) return false;
            if (s.Health == null || !s.Health.IsAlive || s.Encarcelado) return false;
            var b = s.Brain;
            if (b == null || b.Anulado || b.Pasivo || b.Quieto || b.MontadoEnVehiculo || b.IsPossessedByPlayer) return false;
            return !OtroCerebro(s);
        }

        static void Elegir()
        {
            if (!BandosIguales) { Elegir(TeamId.Enemy, Tope); return; }
            Elegir(TeamId.Enemy, Tope / 2);
            Elegir(TeamId.Player, Tope / 2);
        }

        static void Elegir(TeamId bando, int tope)
        {
            candidatos.Clear();
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (todos[i] != null && todos[i].Team == bando && PuedeTenerCabeza(todos[i])) candidatos.Add(todos[i]);
            if (candidatos.Count == 0) return;

            int elites = 0, delBando = 0;
            for (int i = 0; i < elegidos.Count; i++)
            {
                if (elegidos[i].Soldado.Team != bando) continue;
                delBando++;
                if (elegidos[i].Soldado.GetComponent<EnemigoEscudero>() != null) elites++;
            }
            for (int i = candidatos.Count - 1; i >= 0 && delBando < tope; i--)
            {
                if (candidatos[i].GetComponent<EnemigoEscudero>() == null) continue;
                Dar(candidatos[i], "elite");
                elites++;
                delBando++;
                candidatos.RemoveAt(i);
            }

            int cada = Mathf.Max(1, UnOficialCada);
            int tropa = candidatos.Count + delBando - elites;
            int quiero = Mathf.Min(tope, elites + (tropa + cada - 1) / cada);
            while (delBando < quiero && candidatos.Count > 0)
            {
                int menor = 0;   // el de Id mas bajo: misma partida, mismos oficiales
                for (int i = 1; i < candidatos.Count; i++) if (candidatos[i].Id < candidatos[menor].Id) menor = i;
                Dar(candidatos[menor], "oficial");
                delBando++;
                candidatos.RemoveAt(menor);
            }
        }

        static void Dar(Soldier s, string que)
        {
            var perfil = ServicioGoap.PerfilPorRol(s.Role);
            perfil.reanima = true;   // un oficial tambien levanta al caido (plan 6.3)
            var agente = ServicioGoap.Activar(s, perfil);
            if (agente == null) return;
            KitDeEnemigo.AnularCerebro(s);
            s.Brain.CuerpoDeGoap = true;
            elegidos.Add(new Elegido { Soldado = s, Agente = agente });
            GameLog.Line($"[GOAP] modo {Modo}: {s.name} es {que} ({elegidos.Count}/{Tope})");
        }

        static void Soltar(Soldier s)
        {
            if (s == null) return;
            ServicioGoap.Desactivar(s);
            var b = s.Brain;
            if (b == null || !b.CuerpoDeGoap) return;
            b.CuerpoDeGoap = false;
            if (OtroCerebro(s)) return;   // otro componente lo anulo despues: se queda anulado
            b.Anulado = false;
            b.enabled = !b.MontadoEnVehiculo;
        }

        // Meta, acciones y costo de cada plan distinto del anterior, con prefijo GOAP (plan 6.1). El agente solo lo anota:
        // la cadena se arma aca, fuera de la planificacion.
        public static void RegistrarPlanes()
        {
            while (ServicioGoap.SacarPlanAnotado(out var p))
            {
                if (p.Agente == null) continue;
                PlanesRegistrados++;
                var texto = "";
                for (int i = 0; i < p.Largo; i++)
                {
                    var acto = (Acto)((int)((p.Actos >> (4 * (p.Largo - 1 - i))) & 15UL) - 1);
                    texto += i == 0 ? acto.ToString() : ">" + acto;
                }
                GameLog.Line($"[GOAP] modo {(Modo.Length > 0 ? Modo : "-")}: {p.Agente.name} {p.Meta} = {texto} (costo {p.Costo.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)})");
            }
        }
    }
}
