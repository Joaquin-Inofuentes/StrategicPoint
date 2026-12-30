using System.Collections.Generic;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Player;
using SP.Vehicles;
using UnityEngine;

namespace SP.Dominio
{
    // DOMINIO (7.H): lo que el mando, el comandante enemigo y el HUD necesitan del resto del modo. La tienda la conecta el
    // integrador; las unidades salen por defecto de la escena (TropaDeEscena), sin busquedas globales.

    public interface ITropaDeDominio
    {
        int Id { get; }                 // soldados: positivo; vehiculos: negativo
        TeamId Bando { get; }
        Vector3 Posicion { get; }
        bool Viva { get; }
        bool Libre { get; }             // puede recibir ordenes (no va montado, no la maneja el jugador, tiene cerebro)
        bool Ociosa { get; }            // sin orden pendiente ni blanco
        bool EsVehiculo { get; }
        void MoverA(Vector3 punto);
        void Seguir(Soldier lider, Vector3 punto);   // lider null: ir al punto
    }

    public interface ITiendaDeDominio
    {
        // Valida, cobra (Economia.Comprar) y entrega. punto: bandera destino de la tropa, lugar de la torreta o blanco del apoyo.
        ResultadoDeCompra Comprar(TeamId bando, TipoDeCompra tipo, Vector3 punto);
        // Vivos + en camino.
        ConteoDeTropa Contar(TeamId bando, TipoDeCompra tipo);
    }

    public sealed class TropaSoldado : ITropaDeDominio
    {
        public readonly Soldier Soldado;
        readonly EnemigoDeCampo especial;   // obedece por DestinoDeMarcha (el dron y el mortero no marchan)
        public TropaSoldado(Soldier soldado)
        {
            Soldado = soldado;
            var e = soldado.GetComponent<EnemigoDeCampo>();
            if (e != null && !(e is EnemigoDron) && !(e is EnemigoMortero)) especial = e;
        }

        public int Id => Soldado.Id;
        public TeamId Bando => Soldado.Team;
        public Vector3 Posicion => Soldado.transform.position;
        public bool Viva => Soldado != null && Soldado.Health != null && Soldado.Health.IsAlive;
        public bool EsVehiculo => false;
        public bool Libre
        {
            get
            {
                if (!Viva || Soldado.Role == RoleType.Civilian || !Soldado.gameObject.activeInHierarchy) return false;
                if (especial != null) return true;
                if (TorretaFija.De(Soldado) != null) return false;
                var c = Soldado.Brain;
                return c != null && (c.CuerpoDeGoap || (c.enabled && !c.Anulado)) && !c.MontadoEnVehiculo && !OrderService.LoManejaElJugador(Soldado);
            }
        }
        public bool Ociosa => especial != null
            ? !especial.DestinoDeMarcha.HasValue || (especial.DestinoDeMarcha.Value - Posicion).sqrMagnitude < 16f
            : Soldado.Brain != null && !Soldado.Brain.TieneOrden && Soldado.Brain.CurrentTarget == null;

        // Directo al cerebro: OrderService dibuja su marca y avisa por cada soldado, y aqui las ordenes se repiten solas.
        public void MoverA(Vector3 punto)
        {
            if (especial != null) { if (!SP.Red.CoopDeCampana.OrdenEnRed(Soldado, SP.Red.CoopDeCampana.Orden.Mover, punto)) especial.DestinoDeMarcha = punto; return; }
            var c = Soldado.Brain;
            if (c == null) return;
            c.IsPossessedByPlayer = false;
            c.IssueMoveOrder(punto);
        }

        public void Seguir(Soldier lider, Vector3 punto)
        {
            if (especial != null) { MoverA(punto); return; }
            var c = Soldado.Brain;
            if (c == null) return;
            if (lider == null || lider == Soldado) { MoverA(punto); return; }
            c.IsPossessedByPlayer = false;
            var lado = Quaternion.Euler(0f, Soldado.Id * 47f, 0f) * Vector3.back * 3f;
            c.IssueFollowOrder(lider, lado);
        }
    }

    public sealed class TropaVehiculo : ITropaDeDominio
    {
        public readonly Vehicle Vehiculo;
        readonly VehicleBrain cerebro;

        public TropaVehiculo(Vehicle vehiculo, int id)
        {
            Vehiculo = vehiculo;
            Id = id;
            cerebro = vehiculo.GetComponent<VehicleBrain>();
        }

        public int Id { get; }
        public TeamId Bando => Vehiculo.Bando;
        public Vector3 Posicion => Vehiculo.transform.position;
        public bool Viva => Vehiculo != null && !Vehiculo.IsDestroyed;
        public bool EsVehiculo => true;
        public bool Libre => Viva && cerebro != null && Vehiculo.Driver != null && !Vehiculo.PlayerAboard;
        public bool Ociosa => cerebro != null && !cerebro.HasOrder;
        public void MoverA(Vector3 punto) { if (cerebro != null) cerebro.IssueMoveOrder(punto); }
        public void Seguir(Soldier lider, Vector3 punto) => MoverA(punto);
    }

    // Unidades vivas de un bando a partir de ActorRegistry y Vehicle.Todos. Los envoltorios se reutilizan.
    public sealed class TropaDeEscena
    {
        readonly Dictionary<Soldier, TropaSoldado> soldados = new Dictionary<Soldier, TropaSoldado>();
        readonly Dictionary<Vehicle, TropaVehiculo> vehiculos = new Dictionary<Vehicle, TropaVehiculo>();
        readonly List<ITropaDeDominio> lista = new List<ITropaDeDominio>(32);
        int proximoIdDeVehiculo = -1;

        // La lista se reutiliza: no guardarla entre llamadas.
        public IReadOnlyList<ITropaDeDominio> Listar(TeamId bando)
        {
            lista.Clear();
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != bando || s.Role == RoleType.Civilian || s.Health == null || !s.Health.IsAlive) continue;
                if (!soldados.TryGetValue(s, out var t)) soldados[s] = t = new TropaSoldado(s);
                lista.Add(t);
            }
            for (int i = 0; i < Vehicle.Todos.Count; i++)
            {
                var v = Vehicle.Todos[i];
                if (v == null || v.Bando != bando || v.IsDestroyed) continue;
                if (!vehiculos.TryGetValue(v, out var t)) vehiculos[v] = t = new TropaVehiculo(v, proximoIdDeVehiculo--);
                lista.Add(t);
            }
            return lista;
        }
    }
}
