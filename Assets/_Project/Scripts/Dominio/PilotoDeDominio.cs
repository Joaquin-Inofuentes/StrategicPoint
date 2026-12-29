using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Player;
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
        readonly Dictionary<int, int> puesto = new Dictionary<int, int>();   // id de soldado -> bandera asignada
        readonly List<Soldier> libres = new List<Soldier>();
        readonly List<Soldier> mios = new List<Soldier>();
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
            if (Application.isPlaying && Application.isBatchMode) SoltarElManejado();
            relojDeCompra -= dt;
            relojDeOrdenes -= dt;
            if (relojDeCompra <= 0f) { relojDeCompra = SegundosEntreCompras; Comprar(); }
            if (relojDeOrdenes <= 0f) { relojDeOrdenes = SegundosEntreOrdenes; Ordenar(); }
        }

        void Comprar()
        {
            var tienda = director.Tienda;
            if (!EstrategiaDeDominio.SiguienteCompra(ref indice, t => tienda.Validar(TeamId.Player, t), out var tipo, EstrategiaDeDominio.ListaDelPiloto)) return;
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
            Concentrar(estados);
            destinosDeEstaTanda.Clear();
            int n = 0;
            var vehiculos = Vehicle.Todos;
            for (int i = 0; i < vehiculos.Count; i++)
            {
                var v = vehiculos[i];
                if (v == null || v.Bando != TeamId.Player || v.IsDestroyed || v.Driver == null) continue;
                int b = objetivos[n++ % Mathf.Min(2, objetivos.Count)];
                var punto = director.PosicionDe(b);
                if (Cambia(director.DestinoDe(v), punto, v.transform.position) && director.Enviar(v, punto)) destinosDeEstaTanda.Add(b);
            }
            Repartir(estados);
            foreach (var s in mios)
            {
                int b = puesto[s.Id];
                // Separados dentro del radio de captura, siempre en el mismo lugar para el mismo soldado.
                float a = s.Id * 2.4f;
                var punto = director.PosicionDe(b) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 3.5f;
                if (Cambia(director.DestinoDe(s), punto, s.transform.position) && director.Enviar(s, punto)) destinosDeEstaTanda.Add(b);
            }
            Ordenes += destinosDeEstaTanda.Count;
        }

        // El rival a un paso de tenerlo todo: nadie se reparte, todos contra la mas floja de las suyas (la misma regla que usa ComandanteIA).
        void Concentrar(IReadOnlyList<EstadoDeBandera> estados)
        {
            if (director.Tablero.BanderasDe(TeamId.Enemy) < ReglasDeDominio.CantidadDeBanderas - 1) return;
            int blanco = -1;
            float menor = float.MaxValue;
            foreach (var b in estados)
            {
                if (b.Dueno != TeamId.Enemy) continue;
                float p = 100f * b.Presencia(TeamId.Enemy) + Vector3.Distance(director.PosicionDe(b.Id), MapaDeDominio.Cuartel(TeamId.Player));
                if (p < menor) { menor = p; blanco = b.Id; }
            }
            if (blanco < 0) return;
            objetivos.Clear(); objetivos.Add(blanco);
        }

        // Cada soldado conserva su bandera mientras siga teniendo sentido: un guardia por bandera propia (tres si la atacan)
        // y el resto contra los dos mejores objetivos. Solo se reasigna a quien quedo vacante.
        void Repartir(IReadOnlyList<EstadoDeBandera> estados)
        {
            mios.Clear(); libres.Clear();
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != TeamId.Player || s.Role == RoleType.Civilian || s.Health == null || !s.Health.IsAlive) continue;
                if (TorretaFija.De(s) != null || (s.Brain != null && s.Brain.MontadoEnVehiculo)) continue;
                mios.Add(s);
            }
            mios.Sort((x, y) => x.Id.CompareTo(y.Id));
            var cupo = new int[estados.Count];
            int guardias = 0;
            foreach (var b in estados)
                if (b.Dueno == TeamId.Player) { cupo[b.Id] = DominioDirector.BajoAtaque(b, TeamId.Player) ? 3 : 1; guardias += cupo[b.Id]; }
            // Si la guardia se come mas de la mitad de la tropa, se achica: hay que atacar.
            for (int i = 0; i < cupo.Length && guardias > mios.Count / 2; i++) while (cupo[i] > 0 && guardias > mios.Count / 2) { cupo[i]--; guardias--; }
            int frentes = Mathf.Min(2, objetivos.Count);
            int atacantes = mios.Count - guardias;
            for (int k = 0; k < frentes; k++) cupo[objetivos[k]] += atacantes / frentes + (k < atacantes % frentes ? 1 : 0);
            foreach (var s in mios)
            {
                if (puesto.TryGetValue(s.Id, out int b) && cupo[b] > 0) cupo[b]--;
                else libres.Add(s);
            }
            foreach (var s in libres)
            {
                int mejor = objetivos[0];
                float menor = float.MaxValue;
                for (int i = 0; i < cupo.Length; i++)
                {
                    if (cupo[i] <= 0) continue;
                    float d = (director.PosicionDe(i) - s.transform.position).sqrMagnitude;
                    if (d < menor) { menor = d; mejor = i; }
                }
                puesto[s.Id] = mejor;
                if (cupo[mejor] > 0) cupo[mejor]--;
            }
        }

        // Medicion sin jugador: el soldado "manejado" quedaba parado sin ordenes y sin disparar. Lo maneja la IA.
        static void SoltarElManejado()
        {
            var drv = PlayerInputDriver.Activo;
            if (drv == null) return;
            var actual = drv.Brain != null ? drv.Brain.Current : null;
            drv.enabled = false;
            AjustesDeEscuadra.Lider = null;
            if (actual != null && actual.Brain != null) actual.Brain.IsPossessedByPlayer = false;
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
