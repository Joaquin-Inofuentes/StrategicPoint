using System;
using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Efectos;
using SP.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SP.Dominio
{
    // DOMINIO (7.H): mando del jugador sobre lo que ya existe (posesion, vista tactica, seleccion). Ordenes rapidas a las
    // banderas, grupos 1-4 (el 4 es la reserva: ahi entran los reclutas, que siguen al jugador hasta recibir orden) y
    // "comprar y enviar". Las ordenes dadas se sostienen: una unidad que queda ociosa lejos de su punto vuelve a ir.
    public partial class MandoDeDominio : MonoBehaviour
    {
        public const int Grupos = 4, GrupoReserva = 4;
        const float Intervalo = 0.5f, DistanciaDeReenvio = 2.5f, DistanciaDeSeguimiento = 10f;

        // Teclas (remapeables). Las flechas y Enter las usa la tienda del HUD.
        public Key[] TeclasDeBandera = { Key.F5, Key.F6, Key.F7, Key.F8, Key.F11 };
        public Key TeclaConmigo = Key.Insert, TeclaDefender = Key.Home;
        public Key[] TeclasDeGrupo = { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4 };   // con G: guardar seleccion

        struct Orden { public bool Seguir; public Vector3 Punto; public Soldier Jefe; }   // Jefe null: el jugador de esta maquina
        struct Pedido { public bool Vehiculo; public int Bandera; public Soldier Jefe; }

        public TeamId Bando { get; private set; }
        public string UltimaOrden { get; private set; } = "";
        public event Action<string> Aviso;
        public RotulosDePuntos Rotulos = RotulosDePuntos.DeDominio;
        public event Action<TipoDeCompra, ResultadoDeCompra> Comprado;

        Vector3[] banderas;
        ITiendaDeDominio tienda;
        Func<IReadOnlyList<ITropaDeDominio>> tropa;
        Func<Soldier> lider;
        float reloj;

        readonly List<int>[] grupos = { new List<int>(), new List<int>(), new List<int>(), new List<int>() };
        readonly Dictionary<int, Orden> ordenes = new Dictionary<int, Orden>();
        readonly Dictionary<int, ITropaDeDominio> porId = new Dictionary<int, ITropaDeDominio>();
        readonly HashSet<int> conocidas = new HashSet<int>();
        readonly List<Pedido> pedidos = new List<Pedido>();
        readonly List<ITropaDeDominio> lote = new List<ITropaDeDominio>();
        readonly List<int> ids = new List<int>();

        // tropa null: las unidades vivas del bando en la escena. lider null: el soldado que maneja el jugador.
        public void Configurar(TeamId bando, Vector3[] posicionesDeBanderas, ITiendaDeDominio tienda,
            Func<IReadOnlyList<ITropaDeDominio>> tropa = null, Func<Soldier> lider = null)
        {
            Bando = bando;
            banderas = posicionesDeBanderas;
            this.tienda = tienda;
            if (tropa == null)
            {
                var escena = new TropaDeEscena();
                tropa = () => escena.Listar(bando);
            }
            this.tropa = tropa;
            this.lider = lider ?? (() => OrderService.ManejadoAMano);
            ordenes.Clear();
            conocidas.Clear();
            pedidos.Clear();
            foreach (var g in grupos) g.Clear();
            Leer();
            foreach (var id in porId.Keys) conocidas.Add(id);   // la escuadra inicial no es reserva
        }

        // En red el anfitrion sostiene las ordenes de todos: la ultima que recibe una unidad es la que vale.
        void OnEnable() { SP.Red.CoopDeCampana.OrdenDeInvitado += Adoptar; SP.Red.CoopDeCampana.OrdenDeInvitadoAVehiculo += Adoptar; EscucharOrdenes(); }
        void OnDisable() { SP.Red.CoopDeCampana.OrdenDeInvitado -= Adoptar; SP.Red.CoopDeCampana.OrdenDeInvitadoAVehiculo -= Adoptar; DejarDeEscuchar(); }

        void Adoptar(Soldier s, Vector3? punto, Soldier jefe)
        {
            if (banderas == null || s.Team != Bando) return;
            conocidas.Add(s.Id);
            ordenes[s.Id] = punto.HasValue ? new Orden { Punto = punto.Value } : new Orden { Seguir = true, Punto = s.transform.position, Jefe = jefe };
            Leer();   // si no esta entre las vivas, se borra
        }

        void Adoptar(SP.Vehicles.Vehicle v, Vector3? punto)
        {
            if (banderas == null || !punto.HasValue) return;
            Leer();
            foreach (var u in porId.Values)
                if (u is TropaVehiculo t && t.Vehiculo == v) { conocidas.Add(u.Id); ordenes[u.Id] = new Orden { Punto = punto.Value }; return; }
        }

        public IReadOnlyList<int> Grupo(int grupo) => grupos[grupo - 1];
        public bool TieneOrden(int id) => ordenes.ContainsKey(id);

        void Update()
        {
            if (banderas == null) return;
            LeerTeclas(Keyboard.current);
            Tick(Time.deltaTime);
            TickDeRonda(Time.deltaTime);
        }

        void LeerTeclas(Keyboard kb)
        {
            if (kb == null || Time.timeScale < 0.05f) return;
            for (int i = 0; i < TeclasDeBandera.Length && i < banderas.Length; i++)
                if (kb[TeclasDeBandera[i]].wasPressedThisFrame) TodosABandera(i);
            if (kb[TeclaConmigo].wasPressedThisFrame) TodosConmigo();
            if (kb[TeclaDefender].wasPressedThisFrame) DefenderAqui();
            bool guardar = SP.Player.KeyBindings.ModificadorTactico;
            for (int i = 0; i < TeclasDeGrupo.Length && i < Grupos; i++)
                if (kb[TeclasDeGrupo[i]].wasPressedThisFrame)
                {
                    if (guardar) GuardarSeleccion(i + 1);
                    else SeleccionarGrupo(i + 1);
                }
        }

        public void Tick(float dt)
        {
            if (banderas == null) return;
            reloj -= dt;
            if (reloj > 0f) return;
            reloj = Intervalo;
            Leer();
            SumarNuevas();
            Sostener();
            if (!SP.Red.CampanaEnRed.SoyInvitado) ActuarSolas();
        }

        void Leer()
        {
            porId.Clear();
            var unidades = tropa();
            for (int i = 0; i < unidades.Count; i++)
                if (unidades[i].Viva) porId[unidades[i].Id] = unidades[i];
            foreach (var g in grupos) g.RemoveAll(id => !porId.ContainsKey(id));
            ids.Clear();
            foreach (var id in ordenes.Keys)
                if (!porId.ContainsKey(id)) ids.Add(id);
            foreach (var id in ids) ordenes.Remove(id);
        }

        void SumarNuevas()
        {
            foreach (var par in porId)
            {
                if (!conocidas.Add(par.Key)) continue;
                var u = par.Value;
                AsignarGrupo(GrupoReserva, u.Id);
                if (SP.Red.CampanaEnRed.SoyInvitado) continue;   // el recluta ya viene con orden
                int pedido = u.Libre ? pedidos.FindIndex(p => p.Vehiculo == u.EsVehiculo) : -1;
                int bandera = -1;
                Soldier jefe = null;
                if (pedido >= 0) { bandera = pedidos[pedido].Bandera; jefe = pedidos[pedido].Jefe; pedidos.RemoveAt(pedido); }
                if (bandera >= 0) Enviar(u, banderas[bandera]);
                else if (!Autonomas) Acompanar(u, jefe);
            }
        }

        void Sostener()
        {
            if (SP.Red.CampanaEnRed.SoyInvitado) return;
            foreach (var par in ordenes)
            {
                var u = porId[par.Key];
                var o = par.Value;
                if (!u.Libre || !u.Ociosa) continue;
                if (o.Seguir)
                {
                    var jefe = o.Jefe != null && o.Jefe.Health.IsAlive ? o.Jefe : lider();
                    var punto = jefe != null ? jefe.transform.position : o.Punto;
                    if ((u.Posicion - punto).sqrMagnitude > DistanciaDeSeguimiento * DistanciaDeSeguimiento) u.Seguir(jefe, punto);
                }
                else if ((u.Posicion - o.Punto).sqrMagnitude > DistanciaDeReenvio * DistanciaDeReenvio) u.MoverA(o.Punto);
            }
        }

        void Acompanar(ITropaDeDominio u, Soldier aQuien = null)
        {
            var jefe = aQuien != null ? aQuien : lider();
            var punto = jefe != null ? jefe.transform.position : u.Posicion;
            ordenes[u.Id] = new Orden { Seguir = true, Punto = punto, Jefe = aQuien };
            if (u.Libre) u.Seguir(jefe, punto);
        }

        void Enviar(ITropaDeDominio u, Vector3 punto)
        {
            ordenes[u.Id] = new Orden { Punto = punto };
            if (u.Libre) u.MoverA(punto);
        }

        // ------------------------------------------------------------ ordenes
        // Llena 'lote' con las unidades libres (todas, o solo las de la lista).
        void JuntarLibres(List<int> soloEstas)
        {
            Leer();
            SumarNuevas();
            lote.Clear();
            foreach (var par in porId)
                if (par.Value.Libre && (soloEstas == null || soloEstas.Contains(par.Key))) lote.Add(par.Value);
            lote.Sort((a, b) => a.Id.CompareTo(b.Id));
        }

        // Reparte el lote alrededor del punto: infanteria en formacion y vehiculos por fuera, dentro del radio de captura.
        int Repartir(Vector3 centro)
        {
            int soldados = 0, vehiculos = 0;
            foreach (var u in lote) if (!u.EsVehiculo) soldados++;
            var puntos = OrderService.FormationPoints(centro, Vector3.forward, soldados, FormationKind.Cuadricula, 1.8f);
            int s = 0;
            foreach (var u in lote)
                Enviar(u, u.EsVehiculo ? centro + Quaternion.Euler(0f, 45f + 120f * vehiculos++, 0f) * Vector3.forward * 4.5f : puntos[s++]);
            return lote.Count;
        }

        public int TodosABandera(int bandera)
        {
            if (banderas == null || bandera < 0 || bandera >= banderas.Length) return 0;
            JuntarLibres(null);
            return ABandera(bandera, "TODOS A " + Rotulos.Frase[bandera]);
        }

        public int GrupoABandera(int grupo, int bandera)
        {
            if (banderas == null || bandera < 0 || bandera >= banderas.Length) return 0;
            JuntarLibres(grupos[grupo - 1]);
            return ABandera(bandera, "GRUPO " + grupo + " A " + Rotulos.Frase[bandera]);
        }

        int ABandera(int bandera, string texto)
        {
            var origen = Vector3.zero;
            foreach (var u in lote) origen += u.Posicion;
            int n = Repartir(banderas[bandera]);
            if (n > 0) CB33_Marcadores.Ruta(origen / n, banderas[bandera], TipoDeOrden.Capturar);
            Avisar(n > 0 ? texto : "NADIE PARA ORDENAR");
            return n;
        }

        public int DefenderAqui()
        {
            var jefe = lider != null ? lider() : null;
            if (jefe != null) return DefenderAqui(jefe.transform.position);
            var rig = SP.CameraSystem.CameraRig.Instance;
            return rig != null ? DefenderAqui(rig.RtsFoco) : 0;
        }

        public int DefenderAqui(Vector3 punto)
        {
            if (banderas == null) return 0;
            JuntarLibres(null);
            int n = Repartir(punto);
            if (n > 0) CB33_Marcadores.Orden(TipoDeOrden.Defender, punto);
            Avisar(n > 0 ? "DEFENDER AQUI" : "NADIE PARA ORDENAR");
            return n;
        }

        public int TodosConmigo()
        {
            if (banderas == null) return 0;
            JuntarLibres(null);
            foreach (var u in lote) Acompanar(u);
            var jefe = lider();
            if (jefe != null) CB33_Marcadores.Orden(TipoDeOrden.Mover, jefe.transform.position);
            Avisar(lote.Count > 0 ? "TODOS CONMIGO" : "NADIE PARA ORDENAR");
            return lote.Count;
        }

        // ------------------------------------------------------------ grupos
        public void AsignarGrupo(int grupo, int id)
        {
            foreach (var g in grupos) g.Remove(id);
            grupos[grupo - 1].Add(id);
        }

        public void GuardarSeleccion(int grupo)
        {
            var sel = SelectionController.Instance;
            if (sel == null || sel.Selected.Count == 0) { Avisar("NADIE SELECCIONADO"); return; }
            grupos[grupo - 1].Clear();
            foreach (var s in sel.Selected) AsignarGrupo(grupo, s.Id);
            Avisar("GRUPO " + grupo + " GUARDADO (" + grupos[grupo - 1].Count + ")");
        }

        public void SeleccionarGrupo(int grupo)
        {
            if (banderas == null) return;
            var sel = SelectionController.Instance;
            Leer();
            var soldados = new List<Soldier>();
            foreach (var id in grupos[grupo - 1])
                if (porId[id] is TropaSoldado t && t.Libre) soldados.Add(t.Soldado);
            if (sel == null || soldados.Count == 0) { Avisar("GRUPO " + grupo + " SIN TROPA"); return; }
            sel.SelectAll(soldados);
            Avisar("GRUPO " + grupo + " SELECCIONADO");
        }

        // ------------------------------------------------------------ compras
        // bandera -1: el recluta sigue al jugador (los apoyos sin destino van a la central).
        // deQuien: el soldado de la persona que compra desde otra maquina (null = el jugador de esta).
        public ResultadoDeCompra ComprarYEnviar(TipoDeCompra tipo, int bandera, Soldier deQuien = null)
        {
            if (tienda == null || banderas == null) return ResultadoDeCompra.NoDisponibleParaElBando;
            var item = CatalogoDeUnidades.Item(tipo);
            if (SP.Red.CampanaEnRed.SoyInvitado)
            {
                var respuesta = tienda is TiendaDeUnidades t ? t.Validar(Bando, tipo) : ResultadoDeCompra.Ok;
                if (respuesta == ResultadoDeCompra.Ok) DominioDirector.PedirCompra(tipo, bandera);
                Comprado?.Invoke(tipo, respuesta);
                return respuesta;
            }
            var punto = bandera >= 0 ? banderas[bandera] : banderas[ReglasDeDominio.BanderaC];
            if (bandera < 0 && item.Categoria != CategoriaDeCompra.Apoyo)
            {
                var jefe = deQuien != null ? deQuien : lider();
                if (jefe != null) punto = jefe.transform.position;
            }
            Leer();
            SumarNuevas();   // lo que ya estaba no consume el pedido
            int llegan = item.Categoria == CategoriaDeCompra.Escuadra ? item.Integrantes.Count
                : item.Categoria == CategoriaDeCompra.Soldado || item.Categoria == CategoriaDeCompra.Vehiculo ? 1 : 0;
            for (int i = 0; i < llegan; i++)   // antes de comprar: la entrega puede ser inmediata
                pedidos.Add(new Pedido { Vehiculo = item.Categoria == CategoriaDeCompra.Vehiculo, Bandera = bandera, Jefe = deQuien });
            var r = tienda.Comprar(Bando, tipo, punto);
            if (r != ResultadoDeCompra.Ok) pedidos.RemoveRange(Math.Max(0, pedidos.Count - llegan), Math.Min(llegan, pedidos.Count));
            if (deQuien == null) Comprado?.Invoke(tipo, r);
            return r;
        }

        void Avisar(string texto)
        {
            UltimaOrden = texto;
            SP.Sonido.Voz.Dialogo.Decir(texto);
            Aviso?.Invoke(texto);
        }
    }
}
