using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Enemigos;
using SP.Player;
using SP.Presentation;
using SP.Tropa;
using SP.Vehicles;

namespace SP.Dominio
{
    // Algo comprado que ya esta en el campo.
    public sealed class UnidadDeDominio
    {
        public TipoDeCompra Tipo;
        public TeamId Bando;
        public Soldier Soldado;              // infanteria y especiales
        public Vehicle Vehiculo;             // vehiculos
        public TorretaFija Torreta;
        public Bandera Puesto;               // torretas: la bandera en la que se montaron
        public float SegundosComoResto;      // vehiculos destruidos
        public readonly List<Soldier> Tripulacion = new List<Soldier>(2);

        public ItemDeCompra Item => CatalogoDeUnidades.Item(Tipo);
        public bool Viva => Torreta != null
            || (Vehiculo != null && !Vehiculo.IsDestroyed)
            || (Soldado != null && Soldado.Health != null && Soldado.Health.IsAlive);
    }

    // Compra pagada que todavia no llego.
    public sealed class PedidoEnCamino
    {
        public TipoDeCompra Tipo;
        public TeamId Bando;
        public Vector3? Destino;
        public float Resta;
        public bool Gratis;
        public Vector3? Aparecer;   // donde nace en vez del cuartel (defensores iniciales)
    }

    // DOMINIO (7.H): cobra, demora y entrega soldados, torretas, vehiculos tripulados, apoyos y especiales.
    public class TiendaDeUnidades : MonoBehaviour, ITiendaDeDominio
    {
        public const float SegundosDeParacaidas = 4f;
        public const float SegundosDeAvisoDeMortero = 1.8f, RadioDeMortero = 4.5f;
        public const int DanoDeMortero = 55;
        public const float RadioDeHumo = 6f, SegundosDeHumo = 25f;
        public const int VidaDeSoldado = 150, VidaDeBlindado = 260, VidaDeLigero = 160, VidaDeLigeroReforzado = 240, VidaDeBlindadoPesado = 420;
        public const float VelocidadDeLigero = 1.5f;   // sobre la del blindado
        public const float SegundosDeRestos = 45f;     // despues se retira el vehiculo destruido

        readonly List<PedidoEnCamino> enCamino = new List<PedidoEnCamino>();
        readonly List<UnidadDeDominio> unidades = new List<UnidadDeDominio>();
        readonly List<(Vector3 punto, float resta)> morteros = new List<(Vector3, float)>();
        DominioDirector director;
        int numero;
        float proximaRevisionDeTorretas;

        public IReadOnlyList<PedidoEnCamino> EnCamino => enCamino;
        public IReadOnlyList<UnidadDeDominio> Unidades => unidades;

        public event Action<UnidadDeDominio> Entregada;
        public event Action<TeamId, TipoDeCompra, ResultadoDeCompra> Intento;   // toda compra pedida, aceptada o no

        public void Enlazar(DominioDirector d)
        {
            director = d;
            enCamino.Clear(); unidades.Clear(); morteros.Clear();
        }

        // El cuerpo se retiro: con la reserva no queda destruido, y al volver contaria dos veces contra el cupo.
        public void Olvidar(Soldier s)
        {
            for (int i = unidades.Count - 1; i >= 0; i--)
            {
                var u = unidades[i];
                u.Tripulacion.Remove(s);
                if (ReferenceEquals(u.Soldado, s)) unidades.RemoveAt(i);
            }
        }

        // ---------------------------------------------------------------- conteo y validacion
        public ConteoDeTropa Conteo(TeamId bando, TipoDeCompra tipo)
        {
            var c = new ConteoDeTropa();
            if (bando == TeamId.Enemy && director != null && director.Desafio != null)
            {
                c.TopeExtraDeSoldados = director.Desafio.TropaExtraDelRival;
                c.TopeExtraDeVehiculos = director.Desafio.VehiculosExtraDelRival;
            }
            // Reagrupandose, el cupo es el de 3 banderas: la diferencia va como tope extra (lo validan todos igual).
            if (director != null && director.Tablero != null)
            {
                int tiene = director.Tablero.BanderasDe(bando), cupo = director.Tablero.BanderasDeCupo(bando);
                c.TopeExtraDeSoldados += CatalogoDeUnidades.TopeDeSoldadosCon(cupo) - CatalogoDeUnidades.TopeDeSoldadosCon(tiene);
                c.TopeExtraDeVehiculos += CatalogoDeUnidades.TopeDeVehiculosCon(cupo) - CatalogoDeUnidades.TopeDeVehiculosCon(tiene);
            }
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s != null && s.Team == bando && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive) c.Soldados++;
            }
            foreach (var u in unidades)
            {
                if (u.Bando != bando || !u.Viva) continue;
                if (u.Vehiculo != null) c.Vehiculos++;
                if (u.Tipo == tipo) c.DelTipo++;
            }
            if (SP.Red.CampanaEnRed.SoyInvitado)   // las unidades llegaron copiadas: se cuentan en la escena
                foreach (var v in Vehicle.Todos) if (v != null && v.Bando == bando && !v.IsDestroyed) c.Vehiculos++;
            foreach (var p in enCamino)
            {
                if (p.Bando != bando) continue;
                var it = CatalogoDeUnidades.Item(p.Tipo);
                c.Soldados += it.CupoDeSoldados;
                c.Vehiculos += it.CupoDeVehiculos;
                if (p.Tipo == tipo) c.DelTipo++;
            }
            return c;
        }

        ResultadoDeCompra ITiendaDeDominio.Comprar(TeamId bando, TipoDeCompra tipo, Vector3 punto) => Comprar(bando, tipo, (Vector3?)punto);
        ConteoDeTropa ITiendaDeDominio.Contar(TeamId bando, TipoDeCompra tipo) => Conteo(bando, tipo);

        public ResultadoDeCompra Validar(TeamId bando, TipoDeCompra tipo)
            => CatalogoDeUnidades.Validar(tipo, bando, director.Economia.Creditos(bando), Conteo(bando, tipo), director.Tablero.BanderasDe(bando));

        // destino: a donde ir al llegar; en torretas la bandera propia preferida y en apoyos el punto de impacto.
        public ResultadoDeCompra Comprar(TeamId bando, TipoDeCompra tipo, Vector3? destino = null)
        {
            // Un mortero que no alcanza a su objetivo no se compra (quedaba cobrado y mudo).
            var r = director.Tablero.Fase == FaseDePartida.Terminada
                    || (tipo == TipoDeCompra.Mortero && destino.HasValue && !SitioDeMortero(bando, destino).HasValue)
                ? ResultadoDeCompra.NoDisponibleParaElBando
                : director.Economia.Comprar(bando, tipo, Conteo(bando, tipo));
            Intento?.Invoke(bando, tipo, r);
            if (r != ResultadoDeCompra.Ok) return r;

            var item = CatalogoDeUnidades.Item(tipo);
            var pedido = new PedidoEnCamino { Tipo = tipo, Bando = bando, Destino = destino, Resta = item.SegundosDeEntrega };
            if (tipo == TipoDeCompra.Blindado || tipo == TipoDeCompra.BlindadoPesado)
            {
                pedido.Resta = SegundosDeParacaidas;
                if (Application.isPlaying) CB35_Refuerzos.Entregar(director.CuartelDe(bando).transform.position, TipoDeRefuerzo.Blindado, bando);
            }
            if (pedido.Resta <= 0f) Entregar(pedido);
            else enCamino.Add(pedido);
            return r;
        }

        // Fusilero sin costo (rescate del jugador y tropa inicial). Con demora 0 devuelve la unidad en el acto.
        public UnidadDeDominio Regalar(TeamId bando, TipoDeCompra tipo, Vector3? destino = null, Vector3? aparecer = null)
        {
            int antes = unidades.Count;
            Entregar(new PedidoEnCamino { Tipo = tipo, Bando = bando, Destino = destino, Gratis = true, Aparecer = aparecer });
            return unidades.Count > antes ? unidades[unidades.Count - 1] : null;
        }

        public void Tick(float dt)
        {
            for (int i = enCamino.Count - 1; i >= 0; i--)
            {
                var p = enCamino[i];
                p.Resta -= dt;
                if (p.Resta > 0f) continue;
                enCamino.RemoveAt(i);
                Entregar(p);
            }
            for (int i = morteros.Count - 1; i >= 0; i--)
            {
                var (punto, resta) = morteros[i];
                if (resta - dt > 0f) { morteros[i] = (punto, resta - dt); continue; }
                morteros.RemoveAt(i);
                if (Application.isPlaying) CB24_Mortero.Impactar(punto);   // CB-24 ya trae explosion, sonido y crater
                director.AvisarApoyo(null, punto);
                KitDeEnemigo.DanarEnRadio(punto, RadioDeMortero, DanoDeMortero, -1);
            }
            RetirarLoPerdido(dt);
            // Los vehiculos sin conductor vivo se quedan donde estan.
            foreach (var u in unidades)
            {
                if (u.Vehiculo == null || u.Vehiculo.IsDestroyed || (u.Vehiculo.Driver != null && u.Vehiculo.Driver.Health.IsAlive)) continue;
                var cerebro = u.Vehiculo.GetComponent<VehicleBrain>();
                if (cerebro != null && cerebro.HasOrder && !cerebro.IsPlayerDriving) cerebro.Stop();
            }
            proximaRevisionDeTorretas -= dt;
            if (proximaRevisionDeTorretas <= 0f) { proximaRevisionDeTorretas = 1f; OcuparTorretasEnemigas(); }
        }

        // Torretas de banderas que ya no son del bando (liberan el cupo) y restos de vehiculos.
        void RetirarLoPerdido(float dt)
        {
            for (int i = unidades.Count - 1; i >= 0; i--)
            {
                var u = unidades[i];
                if (u.Torreta != null && u.Puesto != null && u.Puesto.Dueno != u.Bando)
                {
                    var quien = u.Torreta.Ocupante;
                    u.Torreta.Liberar();
                    if (quien != null && quien.Brain != null) quien.Brain.Quieto = false;
                    Quitar(u.Torreta.gameObject);
                    unidades.RemoveAt(i);
                }
                else if (u.Vehiculo != null && u.Vehiculo.IsDestroyed && (u.SegundosComoResto += dt) >= SegundosDeRestos)
                {
                    u.Vehiculo.LiberarMateriales();
                    Vehicle.Todos.Remove(u.Vehiculo);
                    Quitar(u.Vehiculo.gameObject);
                    unidades.RemoveAt(i);
                }
            }
        }

        // ---------------------------------------------------------------- entrega
        void Entregar(PedidoEnCamino p)
        {
            var item = CatalogoDeUnidades.Item(p.Tipo);
            UnidadDeDominio u = null;
            switch (item.Categoria)
            {
                case CategoriaDeCompra.Soldado: u = EntregarSoldado(p); break;
                case CategoriaDeCompra.Especial: u = EntregarEspecial(p); break;
                case CategoriaDeCompra.Vehiculo: u = EntregarVehiculo(p); break;
                case CategoriaDeCompra.Torreta: u = EntregarTorreta(p); break;
                case CategoriaDeCompra.Apoyo: LanzarApoyo(p); return;
                case CategoriaDeCompra.Escuadra: EntregarEscuadra(p, item); return;
            }
            if (u == null)
            {
                if (!p.Gratis) director.Economia.Reembolsar(p.Bando, p.Tipo);
                return;
            }
            unidades.Add(u);
            if (p.Tipo != TipoDeCompra.Mortero) Despachar(u, p.Destino);   // es fijo: nace donde se va a quedar
            if (Application.isPlaying)
            {
                UnitLabelView.Registrar(u.Soldado); UnitLabelView.Registrar(u.Vehiculo); RevivePromptView.Registrar(u.Soldado);
                // CB-35 pone el humo y el sonido; torreta y blindado ya lo pidieron por su cuenta.
                if (u.Soldado != null) CB35_Refuerzos.Entregar(u.Soldado.transform.position, TipoDeRefuerzo.Soldados, p.Bando);
                else if (p.Tipo == TipoDeCompra.VehiculoLigero || p.Tipo == TipoDeCompra.LigeroReforzado) CB35_Refuerzos.Entregar(u.Vehiculo.transform.position, TipoDeRefuerzo.VehiculoLigero, p.Bando);
            }
            Entregada?.Invoke(u);
        }

        // Con destino va hacia alli; sin destino los reclutas propios siguen al jugador y los del rival esperan en su cuartel.
        void Despachar(UnidadDeDominio u, Vector3? destino)
        {
            if (u.Torreta != null) return;
            if (destino.HasValue)
            {
                if (u.Vehiculo != null) director.Enviar(u.Vehiculo, destino.Value);
                else director.Enviar(u.Soldado, destino.Value);
                return;
            }
            if (u.Bando != TeamId.Player || u.Soldado == null || !Application.isPlaying) return;
            var drv = PlayerInputDriver.Activo;
            var lider = drv != null && drv.Brain != null ? drv.Brain.Current : null;
            if (lider != null && lider != u.Soldado && lider.Health.IsAlive) OrderService.IssueFollowOrder(u.Soldado, lider, default, 0f, true);
        }

        // Cada integrante es una unidad mas: ocupa su cupo, cae y se cura por su cuenta. Si no llega ninguno se devuelve lo pagado.
        void EntregarEscuadra(PedidoEnCamino p, ItemDeCompra item)
        {
            int antes = unidades.Count;
            foreach (var t in item.Integrantes)
                Entregar(new PedidoEnCamino { Tipo = t, Bando = p.Bando, Destino = p.Destino, Gratis = true, Aparecer = p.Aparecer });
            if (unidades.Count == antes && !p.Gratis) director.Economia.Reembolsar(p.Bando, p.Tipo);
        }

        UnidadDeDominio EntregarSoldado(PedidoEnCamino p)
        {
            var s = CrearSoldado(p.Bando, p.Tipo, p.Aparecer ?? PuestoAvanzado(p.Bando, p.Destino) ?? director.CuartelDe(p.Bando).SiguienteEntrega());
            return s == null ? null : new UnidadDeDominio { Tipo = p.Tipo, Bando = p.Bando, Soldado = s };
        }

        // Mapas grandes: si el recluta iria muy lejos (a su destino o, sin orden, junto al jugador), llega a la bandera propia
        // y tranquila que mas lo acerque. En un mapa chico nunca se cumple la distancia minima.
        public const float RecorridoParaPuestoAvanzado = 130f, AhorroDePuestoAvanzado = 60f, AmenazaDePuestoAvanzado = 30f;

        Vector3? PuestoAvanzado(TeamId bando, Vector3? destino)
        {
            if (!destino.HasValue && bando == TeamId.Player && Application.isPlaying)
            {
                var drv = PlayerInputDriver.Activo;
                var lider = drv != null && drv.Brain != null ? drv.Brain.Current : null;
                if (lider != null && lider.Health.IsAlive) destino = lider.transform.position;
            }
            if (!destino.HasValue || director.Banderas == null) return null;
            // Solo para quien no va ganando en banderas: acorta la remontada sin alimentar la bola de nieve.
            if (director.Tablero.BanderasDe(bando) > director.Tablero.BanderasDe(ReglasDeDominio.Rival(bando))) return null;
            var casa = director.CuartelDe(bando).transform.position;
            float desdeCasa = Vector3.Distance(casa, destino.Value);
            if (desdeCasa < RecorridoParaPuestoAvanzado) return null;
            float mejor = desdeCasa - AhorroDePuestoAvanzado;
            Vector3? puesto = null;
            foreach (var b in director.Banderas)
            {
                if (b == null || b.Dueno != bando) continue;
                float d = Vector3.Distance(b.Posicion, destino.Value);
                if (d >= mejor || HayRivalCerca(bando, b.Posicion)) continue;
                mejor = d;
                puesto = b.Posicion + (casa - b.Posicion).normalized * 6f;
            }
            return puesto;
        }

        static bool HayRivalCerca(TeamId bando, Vector3 p, float radio = AmenazaDePuestoAvanzado)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s != null && s.Team != bando && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive
                    && (s.transform.position - p).sqrMagnitude < radio * radio) return true;
            }
            return false;
        }

        UnidadDeDominio EntregarEspecial(PedidoEnCamino p)
        {
            // Nadie aparece en la bandera disputada: el Dron sale del cuartel volando y el Mortero, que es fijo, se monta en
            // una bandera propia tranquila.
            var cuartel = director.CuartelDe(p.Bando);
            var pos = (p.Tipo == TipoDeCompra.Mortero ? SitioDeMortero(p.Bando, p.Destino) : null) ?? cuartel.SiguienteEntrega();
            var s = CrearSoldado(p.Bando, p.Tipo, pos);
            if (s == null) return null;
            EnemigoDeCampo e;
            switch (p.Tipo)
            {
                case TipoDeCompra.Dron: e = EnemigoDron.Aplicar(s); break;
                case TipoDeCompra.Zapador: e = EnemigoZapador.Aplicar(s); break;
                case TipoDeCompra.Mortero: e = EnemigoMortero.Aplicar(s); break;
                case TipoDeCompra.Fogonero: e = EnemigoFogonero.Aplicar(s); break;
                case TipoDeCompra.Oficial: e = EnemigoOficial.Aplicar(s); break;
                default: e = EnemigoMula.Aplicar(s); break;
            }
            if (e == null) { Quitar(s.gameObject); ActorRegistry.Unregister(s); return null; }
            return new UnidadDeDominio { Tipo = p.Tipo, Bando = p.Bando, Soldado = s };
        }

        // Bandera propia sin rivales cerca, la mas proxima a lo que se quiere batir; null si no hay ninguna.
        public const float DistanciaMinimaDeMortero = 20f;
        // Sin bandera propia dentro del alcance, se monta a esta distancia del objetivo, hacia el lado propio.
        static readonly float[] DistanciasDeCampoDeMortero = { 45f, 35f, 55f, 28f, 60f };
        static readonly float[] DesviosDeCampoDeMortero = { 0f, 35f, -35f, 70f, -70f };

        public Vector3? SitioDeMortero(TeamId bando, Vector3? objetivo)
        {
            if (!objetivo.HasValue || director.Banderas == null) return null;
            float mejor = float.MaxValue;
            Vector3? sitio = null;
            foreach (var b in director.Banderas)
            {
                if (b == null || b.Dueno != bando) continue;
                var p = b.Posicion + (director.CuartelDe(bando).transform.position - b.Posicion).normalized * 5f;
                float d = Vector3.Distance(p, objetivo.Value);
                if (d < DistanciaMinimaDeMortero || d > EnemigoMortero.AlcanceMaximo || d >= mejor || HayRivalCerca(bando, p, DistanciaMinimaDeMortero)) continue;
                mejor = d;
                sitio = p;
            }
            return sitio ?? SitioDeCampoDeMortero(bando, objetivo.Value);
        }

        Vector3? SitioDeCampoDeMortero(TeamId bando, Vector3 objetivo)
        {
            var casa = director.CuartelDe(bando).transform.position;
            var hacia = casa - objetivo;
            hacia.y = 0f;
            if (hacia.sqrMagnitude < 1f) return null;
            hacia.Normalize();
            bool hayMalla = NavMesh.SamplePosition(casa, out _, 6f, NavMesh.AllAreas);
            foreach (var desvio in DesviosDeCampoDeMortero)
                foreach (var distancia in DistanciasDeCampoDeMortero)
                {
                    var p = objetivo + Quaternion.Euler(0f, desvio, 0f) * hacia * distancia;
                    if (hayMalla)
                    {
                        if (!NavMesh.SamplePosition(p, out var hit, 4f, NavMesh.AllAreas)) continue;
                        p = hit.position;
                    }
                    float d = Vector3.Distance(p, objetivo);
                    if (d >= 25f && d <= 60f && !HayRivalCerca(bando, p, DistanciaMinimaDeMortero)) return p;
                }
            return null;
        }

        public Soldier CrearSoldado(TeamId bando, TipoDeCompra tipo, Vector3 pos)
        {
            var clase = CatalogoDeUnidades.Item(tipo).Clase;
            var s = FabricaDeSoldados.Crear(new PedidoDeSoldado
            {
                Prefab = bando == TeamId.Player ? director.prefabAliado : director.prefabEnemigo,
                Padre = director.RaizDeUnidades,
                Nombre = (bando == TeamId.Player ? "Recluta_" : "Rival_") + tipo + "_" + (++numero),
                Bando = bando,
                Clase = clase,
                Vida = VidaDe(clase, director.AguanteDe(bando)),
                Punto = pos,
                Rumbo = director.CuartelDe(bando).Frente,
                RadioDeMalla = 4f,
                Vision = bando == TeamId.Enemy ? 22f : 0f,
                Ataque = 13f,
            });
            if (s == null || !Application.isPlaying) return s;
            // Uno de la reserva ya los trae puestos.
            if (bando == TeamId.Player) { if (s.GetComponent<SquadStateIndicatorView>() == null) s.gameObject.AddComponent<SquadStateIndicatorView>(); }
            else if (s.GetComponent<EnemyAlertIndicatorView>() == null) s.gameObject.AddComponent<EnemyAlertIndicatorView>();
            if (s.GetComponent<UnitLocatorCylinder>() == null) s.gameObject.AddComponent<UnitLocatorCylinder>();
            return s;
        }

        // Vida de un recluta: la base del modo, el aguante de su bando y el de su clase.
        public static int VidaDe(ClaseDeTropa clase, float aguanteDelBando)
            => Mathf.RoundToInt(VidaDeSoldado * aguanteDelBando * (CatalogoDeTropa.Existe(clase) ? CatalogoDeTropa.De(clase).Aguante : 1f));

        public static WeaponKind[] ArsenalDe(TeamId bando, TipoDeCompra tipo)
        {
            var clase = CatalogoDeUnidades.Item(tipo).Clase;
            return CatalogoDeTropa.Existe(clase) ? CatalogoDeTropa.De(clase).ArsenalPara(bando) : null;   // especiales: sin armas de infanteria
        }

        // Los modelos de vehiculo comparten el prefab: cambian canon, vida y velocidad.
        struct ModeloDeVehiculo { public bool Ligero; public int Vida; public float Velocidad; }

        static ModeloDeVehiculo ModeloDe(TipoDeCompra tipo)
        {
            switch (tipo)
            {
                case TipoDeCompra.VehiculoLigero: return new ModeloDeVehiculo { Ligero = true, Vida = VidaDeLigero, Velocidad = VelocidadDeLigero };
                case TipoDeCompra.LigeroReforzado: return new ModeloDeVehiculo { Ligero = true, Vida = VidaDeLigeroReforzado, Velocidad = 1.25f };
                case TipoDeCompra.BlindadoPesado: return new ModeloDeVehiculo { Vida = VidaDeBlindadoPesado, Velocidad = 0.75f };
                default: return new ModeloDeVehiculo { Vida = VidaDeBlindado, Velocidad = 1f };
            }
        }

        UnidadDeDominio EntregarVehiculo(PedidoEnCamino p)
        {
            if (director.prefabVehiculo == null) return null;
            var modelo = ModeloDe(p.Tipo);
            bool ligero = modelo.Ligero;
            var cuartel = director.CuartelDe(p.Bando);
            var pos = LugarLibre(cuartel);
            var go = Instantiate(director.prefabVehiculo, pos + Vector3.up * 0.6f, cuartel.Frente, director.RaizDeUnidades);
            go.name = (ligero ? "Ligero_" : "Tanque_") + (p.Bando == TeamId.Player ? "P_" : "E_") + (++numero);
            var v = go.GetComponent<Vehicle>();
            if (v == null) { Quitar(go); return null; }
            var motor = go.GetComponent<VehicleMotor>();
            if (ligero)
            {
                // Sin canon: se quita el montaje entero.
                v.QuitarCanon();
                var metralleta = v.TorretaMetralleta;
                if (metralleta != null && metralleta.GetComponent<TurretAI>() == null)
                {
                    var ai = metralleta.gameObject.AddComponent<TurretAI>();
                    ai.ConfigurarAsiento(VehicleSeatRole.Passenger1, 30f);
                }
            }
            if (motor != null && !Mathf.Approximately(modelo.Velocidad, 1f)) motor.Configurar(motor.VelocidadBase * modelo.Velocidad, motor.Aceleracion * modelo.Velocidad);
            if (Application.isPlaying) Estorbar(go);
            v.Health.Initialize(-1, modelo.Vida);
            if (p.Bando == TeamId.Enemy) v.AsignarBando(TeamId.Enemy, new Color(0.55f, 0.13f, 0.11f));
            else v.MarcarBando(TeamId.Player);
            var cerebro = go.GetComponent<VehicleBrain>();
            cerebro?.Bootstrap();
            if (!Application.isPlaying)   // OnEnable no corre fuera de Play
            {
                if (!Vehicle.Todos.Contains(v)) Vehicle.Todos.Add(v);
                WorldSystemsRegistry.Register(v);
            }

            var u = new UnidadDeDominio { Tipo = p.Tipo, Bando = p.Bando, Vehiculo = v };
            var roles = new[] { VehicleSeatRole.Driver, ligero ? VehicleSeatRole.Passenger1 : VehicleSeatRole.Gunner };
            for (int i = 0; i < CatalogoDeUnidades.TripulantesPorVehiculo; i++)
            {
                var s = CrearSoldado(p.Bando, TipoDeCompra.Fusilero, pos + go.transform.right * (i == 0 ? -3f : 3f));
                if (s == null) continue;
                v.Mount(s, roles[i], instantaneo: true);
                u.Tripulacion.Add(s);
            }
            if (p.Bando == TeamId.Enemy && !ligero) v.ConfigurarTripulacion(u.Tripulacion.ToArray(), roles, true);
            if (Application.isPlaying) { MinimapIcon.AsegurarParaVehiculo(v); BarraDeVidaVehiculo.Asegurar(v); }
            return u;
        }

        // A01, punto 10: el NavMesh no sabia de vehiculos ni torretas y la infanteria empujaba contra ellos ("destino bloqueado").
        // Recortan la malla solo cuando estan quietos, para que el vehiculo no se estorbe a si mismo al andar.
        public static NavMeshObstacle Estorbar(GameObject go)
        {
            var caja = go != null ? go.GetComponent<BoxCollider>() : null;
            if (caja == null) return null;
            var o = go.GetComponent<NavMeshObstacle>();
            if (o == null) o = go.AddComponent<NavMeshObstacle>();
            o.shape = NavMeshObstacleShape.Box;
            o.center = caja.center;
            o.size = caja.size;
            o.carving = true;
            o.carveOnlyStationary = true;
            o.carvingTimeToStationary = 0.5f;
            return o;
        }

        Vector3 LugarLibre(Cuartel cuartel)
        {
            var pos = cuartel.SiguienteEntregaDeVehiculo();
            for (int intento = 0; intento < 6; intento++)
            {
                bool ocupado = false;
                foreach (var v in Vehicle.Todos)
                    if (v != null && !v.IsDestroyed && (v.transform.position - pos).sqrMagnitude < 36f) { ocupado = true; break; }
                if (!ocupado) return pos;
                pos = cuartel.SiguienteEntregaDeVehiculo() + cuartel.Frente * Vector3.forward * (3f * (intento / 3));
            }
            return pos;
        }

        UnidadDeDominio EntregarTorreta(PedidoEnCamino p)
        {
            Bandera sitio = null;
            float mejor = float.MaxValue;
            var cerca = p.Destino ?? MapaDeDominio.Cuartel(DominioDirector.Rival(p.Bando));   // por defecto, la mas adelantada
            foreach (var b in director.Banderas)
            {
                if (b == null || b.Dueno != p.Bando) continue;
                float d = (b.Posicion - cerca).sqrMagnitude;
                if (d < mejor) { mejor = d; sitio = b; }
            }
            if (sitio == null) return null;
            // Dos huecos por bandera, mirando al cuartel rival.
            float haciaRival = p.Bando == TeamId.Player ? 1f : -1f;
            float lado = TorretasCerca(sitio.Posicion) % 2 == 0 ? 1f : -1f;
            var t = ArmarTorreta(p.Bando, SueloDeTerreno.Apoyado(sitio.Posicion + new Vector3(3.5f * lado * haciaRival, 0f, 2.5f * haciaRival)));
            return new UnidadDeDominio { Tipo = p.Tipo, Bando = p.Bando, Torreta = t, Puesto = sitio };
        }

        TorretaFija ArmarTorreta(TeamId bando, Vector3 donde)
        {
            var g = new GameObject("Torreta_" + bando + "_" + (++numero));
            g.transform.SetParent(director.RaizDeUnidades, false);
            g.transform.SetPositionAndRotation(donde, Quaternion.Euler(0f, bando == TeamId.Player ? 0f : 180f, 0f));
            var caja = g.AddComponent<BoxCollider>();
            caja.center = new Vector3(0f, 0.55f, 0f); caja.size = new Vector3(2.2f, 1.1f, 1.6f);
            Pieza(g.transform, "Base", new Vector3(0f, 0.55f, 0f), new Vector3(2f, 1.1f, 1.4f), bando);
            Pieza(g.transform, "Canon", new Vector3(0f, 1.25f, 0.7f), new Vector3(0.25f, 0.25f, 1.6f), bando);
            if (Application.isPlaying) Estorbar(g);
            var t = TorretaFija.Instalar(g);
            if (Application.isPlaying) CB35_Refuerzos.Entregar(g.transform.position, TipoDeRefuerzo.Torreta, bando);
            return t;
        }

        // ---------------------------------------------------------------- en red
        // Lo que no es soldado ni vehiculo (eso lo copia la capa comun): compras en camino y torretas.
        public void Escribir(System.IO.BinaryWriter w)
        {
            w.Write((byte)Mathf.Min(255, enCamino.Count));
            for (int i = 0; i < enCamino.Count && i < 255; i++) { w.Write((byte)enCamino[i].Tipo); w.Write((byte)enCamino[i].Bando); w.Write((byte)Mathf.CeilToInt(Mathf.Clamp(enCamino[i].Resta, 0f, 255f))); }
            int torretas = 0;
            foreach (var u in unidades) if (u.Torreta != null) torretas++;
            w.Write((byte)torretas);
            foreach (var u in unidades)
            {
                if (u.Torreta == null) continue;
                var q = u.Torreta.transform.position;
                w.Write((byte)u.Bando); w.Write(q.x); w.Write(q.y); w.Write(q.z);
            }
        }

        public void Leer(System.IO.BinaryReader r)
        {
            enCamino.Clear();
            int n = r.ReadByte();
            for (int i = 0; i < n; i++) enCamino.Add(new PedidoEnCamino { Tipo = (TipoDeCompra)r.ReadByte(), Bando = (TeamId)r.ReadByte(), Resta = r.ReadByte() });
            int torretas = r.ReadByte();
            var siguen = new HashSet<UnidadDeDominio>();
            for (int i = 0; i < torretas; i++)
            {
                var bando = (TeamId)r.ReadByte();
                var donde = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                var u = unidades.Find(x => x.Torreta != null && x.Bando == bando && (x.Torreta.transform.position - donde).sqrMagnitude < 0.25f);
                if (u == null) unidades.Add(u = new UnidadDeDominio { Tipo = TipoDeCompra.Torreta, Bando = bando, Torreta = ArmarTorreta(bando, donde) });
                siguen.Add(u);
            }
            for (int i = unidades.Count - 1; i >= 0; i--)
                if (!siguen.Contains(unidades[i])) { if (unidades[i].Torreta != null) Quitar(unidades[i].Torreta.gameObject); unidades.RemoveAt(i); }
        }

        int TorretasCerca(Vector3 p)
        {
            int n = 0;
            foreach (var u in unidades) if (u.Torreta != null && (u.Torreta.transform.position - p).sqrMagnitude < 64f) n++;
            return n;
        }

        static Material matAliada, matRival;

        static void Pieza(Transform padre, string nombre, Vector3 pos, Vector3 escala, TeamId bando)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = nombre;
            Quitar(c.GetComponent<Collider>());
            c.transform.SetParent(padre, false);
            c.transform.localPosition = pos;
            c.transform.localScale = escala;
            var mat = bando == TeamId.Player ? matAliada : matRival;
            if (mat == null)
            {
                mat = SafeMaterial.Create(bando == TeamId.Player ? new Color(0.16f, 0.24f, 0.28f) : new Color(0.3f, 0.14f, 0.12f));
                if (bando == TeamId.Player) matAliada = mat; else matRival = mat;
            }
            c.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { matAliada = null; matRival = null; }

        // El rival no tiene [E]: un recluta libre que este al lado se planta en su torreta.
        void OcuparTorretasEnemigas()
        {
            foreach (var u in unidades)
            {
                if (u.Bando != TeamId.Enemy || u.Torreta == null || !u.Torreta.Libre) continue;
                foreach (var otro in unidades)
                {
                    var s = otro.Soldado;
                    if (otro.Bando != TeamId.Enemy || otro.Item.SoloEnemigo || s == null || !otro.Viva || !s.gameObject.activeInHierarchy) continue;
                    if (TorretaFija.De(s) != null || (s.transform.position - u.Torreta.transform.position).sqrMagnitude > 64f) continue;
                    if (s.Brain != null) { s.Brain.CancelOrder(); s.Brain.Quieto = true; }
                    u.Torreta.Ocupar(s, out _);
                    break;
                }
            }
        }

        void LanzarApoyo(PedidoEnCamino p)
        {
            var punto = p.Destino ?? director.PosicionDe(director.BanderaObjetivo(p.Bando));
            switch (p.Tipo)
            {
                case TipoDeCompra.ApoyoBengala: case TipoDeCompra.ApoyoHumo: break;
                default: morteros.Add((punto, SegundosDeAvisoDeMortero)); break;
            }
            MostrarApoyo(p.Tipo, punto);
            director.AvisarApoyo(p.Tipo, punto);
        }

        public static void MostrarApoyo(TipoDeCompra tipo, Vector3 punto)
        {
            if (!Application.isPlaying) return;
            if (tipo == TipoDeCompra.ApoyoBengala) CB25_Bengala.Lanzar(punto);
            else if (tipo == TipoDeCompra.ApoyoHumo) CB22_HumoTactico.Lanzar(punto, RadioDeHumo, SegundosDeHumo);
            else CB24_Mortero.Anunciar(punto, SegundosDeAvisoDeMortero);
        }

        static void Quitar(UnityEngine.Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
        }
    }
}
