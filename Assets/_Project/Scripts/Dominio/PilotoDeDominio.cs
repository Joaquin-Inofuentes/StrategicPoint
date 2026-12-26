using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.Vehicles;

namespace SP.Dominio
{
    // Juega el bando del jugador en DOMINIO (-bot dominio): compra, reparte la tropa entre banderas y deja constancia.
    public class PilotoDeDominio : MonoBehaviour
    {
        public const float SegundosEntreCompras = 2f, SegundosEntreOrdenes = 6f;

        public int Compras { get; private set; }
        public int VehiculosComprados { get; private set; }
        public int Ordenes { get; private set; }              // ordenes de grupo: un destino nuevo a una o mas unidades
        public int BanderasTomadas { get; private set; }

        DominioDirector director;
        float relojDeCompra, relojDeOrdenes;
        int indice;
        readonly List<int> objetivos = new List<int>();
        readonly HashSet<int> destinosDeEstaTanda = new HashSet<int>();

        public void Enlazar(DominioDirector d)
        {
            if (director == d) return;
            if (director != null) director.BanderaCapturada -= AlCapturar;
            director = d;
            if (director != null) director.BanderaCapturada += AlCapturar;
        }

        void Start()
        {
            Enlazar(GetComponent<DominioDirector>());
            // El piloto da las ordenes: el sosten del mando las pisaria.
            var mando = GetComponent<MandoDeDominio>();
            if (mando != null) mando.enabled = false;
        }
        void OnDestroy() => Enlazar(null);
        void Update() => Tick(Time.deltaTime);

        public void Tick(float dt)
        {
            if (director == null || director.Tablero == null || director.Tablero.Fase == FaseDePartida.Terminada) return;
            relojDeCompra -= dt;
            relojDeOrdenes -= dt;
            if (relojDeCompra <= 0f) { relojDeCompra = SegundosEntreCompras; Comprar(); }
            if (relojDeOrdenes <= 0f) { relojDeOrdenes = SegundosEntreOrdenes; Ordenar(); }
        }

        void Comprar()
        {
            var tienda = director.Tienda;
            if (!EstrategiaDeDominio.SiguienteCompra(ref indice, t => tienda.Validar(TeamId.Player, t), out var tipo)) return;
            Vector3? destino = null;
            if (tipo == TipoDeCompra.ApoyoMortero) destino = director.PosicionDe(director.BanderaObjetivo(TeamId.Player));
            if (tienda.Comprar(TeamId.Player, tipo, destino) != ResultadoDeCompra.Ok) return;
            indice++;
            Compras++;
            if (CatalogoDeUnidades.Item(tipo).Categoria == CategoriaDeCompra.Vehiculo) VehiculosComprados++;
            if (Application.isPlaying) AudioDirector.PlayUi2D(SfxKind.CompraHecha, 0.6f);
            GameLog.Line($"[Piloto] compra {tipo}");
        }

        void Ordenar()
        {
            var estados = director.Tablero.Banderas;
            EstrategiaDeDominio.Objetivos(TeamId.Player, estados, MapaDeDominio.Cuartel(TeamId.Player), objetivos);
            destinosDeEstaTanda.Clear();
            int n = 0;
            var vehiculos = Vehicle.Todos;
            for (int i = 0; i < vehiculos.Count; i++)
            {
                var v = vehiculos[i];
                if (v == null || v.Bando != TeamId.Player || v.IsDestroyed || v.Driver == null) continue;
                int b = EstrategiaDeDominio.Destino(TeamId.Player, n++, objetivos, estados);
                var punto = director.PosicionDe(b);
                if (Cambia(director.DestinoDe(v), punto, v.transform.position) && director.Enviar(v, punto)) destinosDeEstaTanda.Add(b);
            }
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != TeamId.Player || s.Role == RoleType.Civilian || s.Health == null || !s.Health.IsAlive) continue;
                if (TorretaFija.De(s) != null) continue;
                int b = EstrategiaDeDominio.Destino(TeamId.Player, n++, objetivos, estados);
                // Separados dentro del radio de captura.
                float a = i * 2.4f;
                var punto = director.PosicionDe(b) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 3.5f;
                if (Cambia(director.DestinoDe(s), punto, s.transform.position) && director.Enviar(s, punto)) destinosDeEstaTanda.Add(b);
            }
            Ordenes += destinosDeEstaTanda.Count;
        }

        // Orden nueva si el destino es otro, o si la unidad quedo lejos (se trabo o la sacaron del puesto).
        static bool Cambia(Vector3? actual, Vector3 nuevo, Vector3 posicion)
        {
            if (!actual.HasValue || (actual.Value - nuevo).sqrMagnitude > 25f) return true;
            var d = posicion - nuevo; d.y = 0f;
            return d.sqrMagnitude > 100f;
        }

        void AlCapturar(Bandera b, TeamId bando)
        {
            if (bando == TeamId.Player) BanderasTomadas++;
        }
    }
}
