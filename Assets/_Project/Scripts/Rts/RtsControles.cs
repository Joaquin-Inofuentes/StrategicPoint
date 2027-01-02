using System.Collections.Generic;
using UnityEngine;
using SP.Tropa;
using UnityEngine.InputSystem;
using SP.Combat;

namespace SP.Rts
{
    public enum ModoDeClic { Normal, AtacarMover, Patrullar, Reunion, Construir }

    // Camara, seleccion (clic, recuadro, grupos), ordenes y construccion del jugador. El raton y el teclado llaman a los mismos
    // metodos publicos que usa la prueba automatica.
    public class RtsControles : MonoBehaviour, SP.Presentation.IAnfitrionDePausa
    {
        public RtsDirector Director { get; private set; }
        public Camera Camara { get; private set; }
        public RtsHud Hud { get; private set; }
        public readonly List<RtsUnidad> Seleccion = new List<RtsUnidad>();
        public RtsEdificio Edificio { get; private set; }
        public readonly List<RtsUnidad>[] Grupos = new List<RtsUnidad>[10];
        public ModoDeClic Modo { get; private set; }
        public TipoDeEdificio Obra { get; private set; }
        public bool Pausado { get; private set; }
        public bool Arbol { get; private set; }
        public bool LeerEntrada = true;

        public Vector3 Foco;
        public float Distancia = 34f;
        const float Inclinacion = 56f;

        int ultimoGrupo = -1;
        float ultimoToqueDeGrupo;
        GameObject fantasma;

        public ColasDeRts Colas { get; private set; }
        public Guarniciones Guarnicion { get; private set; }
        PanelDeComandos panel;
        OrdenesDelJugador ordenes;
        EntradaRts entrada;
        // Secuencia de ordenes: Ctrl o Shift mantenidos, o el interruptor SECUENCIA (celular).
        public bool SecuenciaDeTeclado, SecuenciaFija;
        public bool Secuencia => SecuenciaDeTeclado || SecuenciaFija;

        TeamId Mio => Director.Vista;

        public void Iniciar(RtsDirector director)
        {
            Director = director;
            Colas = new ColasDeRts(director);
            Guarnicion = new Guarniciones(director, () => ((SP.Presentation.IAnfitrionDePausa)this).EnRed);
            panel = new PanelDeComandos(this);
            ordenes = new OrdenesDelJugador(this);
            entrada = new EntradaRts(this);
            for (int i = 0; i < Grupos.Length; i++) Grupos[i] = new List<RtsUnidad>();
            var go = new GameObject("CamaraRts") { tag = "MainCamera" };
            go.transform.SetParent(transform, false);
            Camara = go.AddComponent<Camera>();
            Camara.fieldOfView = 45f; Camara.nearClipPlane = 1f; Camara.farClipPlane = 400f;
            Camara.clearFlags = CameraClearFlags.SolidColor; Camara.backgroundColor = director.Mapa.Cielo;
            go.AddComponent<AudioListener>();
            // Los iconos del minimapa y las esferas de ruta no son parte de la escena; los rombos de los soldados (siempre encima)
            // tapaban el HUD: aqui el bando lo marcan los anillos.
            Camara.cullingMask &= ~LayerMask.GetMask("Minimap", "Waypoints");
            SP.Presentation.RomboVisibilidad.Suprimidos = true;
            // La cruz de REANIMAR es del jugador que maneja un soldado: en el RTS salia con nombres internos y pedia memoria cada cuadro.
            if (Application.isPlaying) SP.Presentation.IndicadorDeCaidos.Asegurar().gameObject.SetActive(false);
            // Sin correr la base hacia abajo: quedaba tapada por el panel de seleccion.
            var casa = director.Mapa.Bases[(int)Mio];
            Foco = new Vector3(casa.x * 0.85f, 0f, casa.z);
            Encuadrar();
            Hud = gameObject.AddComponent<RtsHud>();
            Hud.Iniciar(this);
            if (Application.isPlaying) gameObject.AddComponent<VistasDeRts>().Iniciar(this);
            if (LeerEntrada) SP.Tutorial.Modos.ModoRts.Iniciar(this);
            SP.Presentation.Pausa.Registrar(this);
        }

        public void Encuadrar()
        {
            Foco.x = Mathf.Clamp(Foco.x, -RtsMapa.Medio, RtsMapa.Medio); Foco.z = Mathf.Clamp(Foco.z, -RtsMapa.Medio, RtsMapa.Medio); Foco.y = 0f;
            var rot = Quaternion.Euler(Inclinacion, 0f, 0f);
            Camara.transform.SetPositionAndRotation(Foco - rot * Vector3.forward * Distancia, rot);
        }

        void OnDestroy()
        {
            SP.Presentation.RomboVisibilidad.Suprimidos = false;
            if (SP.Presentation.IndicadorDeCaidos.Instancia != null) SP.Presentation.IndicadorDeCaidos.Instancia.gameObject.SetActive(true);
            SP.Presentation.Pausa.Quitar(this);
            if (Pausado) SP.Core.RelojDeJuego.PedirEscala(1f);
        }

        void Update()
        {
            if (Director == null) return;
            Limpiar();
            if (LeerEntrada && Keyboard.current != null && Mouse.current != null)
            {
                entrada.Teclado(Keyboard.current);
                if (!Pausado && !Director.Terminada) entrada.Raton(Mouse.current, Keyboard.current);
            }
            Colas.Tick(Time.deltaTime);
            Guarnicion.Tick(Time.deltaTime);
            Encuadrar();
        }

        void Limpiar()
        {
            Podar(Seleccion);
            for (int i = 0; i < Grupos.Length; i++) Podar(Grupos[i]);
            if (Edificio != null && !Edificio.Viva) Edificio = null;
            if (Modo == ModoDeClic.Construir && !HayObreros()) Cancelar();
        }

        static void Podar(List<RtsUnidad> l) => l.RemoveAll(u => !u.Viva);

        public bool HayObreros()
        {
            for (int i = 0; i < Seleccion.Count; i++) if (Seleccion[i].Tipo == TipoDeUnidad.Obrero) return true;
            return false;
        }

        // ------------------------------------------------------------ seleccion
        void Marcar(bool si)
        {
            foreach (var u in Seleccion) if (u.Anillo != null) u.Anillo.SetActive(si && u.Viva);
            if (Edificio != null && Edificio.Anillo != null) Edificio.Anillo.SetActive(si);
            if (si) SP.Mensajeria.InformaRts.Seleccion(Seleccion.Count);
        }

        public void Seleccionar(IEnumerable<RtsUnidad> unidades, bool sumar = false)
        {
            Marcar(false);
            if (!sumar) { Seleccion.Clear(); SecuenciaFija = false; }
            Edificio = null;
            foreach (var u in unidades) if (u.Bando == Mio && u.Viva && !Seleccion.Contains(u)) Seleccion.Add(u);
            Marcar(true);
        }

        public void SeleccionarEdificio(RtsEdificio e)
        {
            Marcar(false);
            Seleccion.Clear();
            Edificio = e;
            Marcar(true);
        }

        public Vector2 EnPantalla(Vector3 mundo)
        {
            var p = Camara.WorldToScreenPoint(mundo);
            return p.z > 0f ? (Vector2)p : new Vector2(-9999f, -9999f);
        }

        // Recuadro en pixeles: primero las unidades propias (el ejercito gana a los obreros); si no hay, un edificio.
        public int SeleccionarRecuadro(Vector2 a, Vector2 b, bool sumar = false)
        {
            var r = Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
            var dentro = Director.Unidades.FindAll(u => u.Bando == Mio && u.Viva && r.Contains(EnPantalla(u.Posicion)));
            if (dentro.Exists(u => u.Tipo != TipoDeUnidad.Obrero)) dentro.RemoveAll(u => u.Tipo == TipoDeUnidad.Obrero);
            if (dentro.Count == 0)
            {
                var e = Director.Edificios.Find(x => x.Bando == Mio && x.Viva && r.Contains(EnPantalla(x.Posicion)));
                if (!sumar) SeleccionarEdificio(e);
                return e != null ? 1 : 0;
            }
            Seleccionar(dentro, sumar);
            return dentro.Count;
        }

        public RtsEntidad EntidadEn(Vector2 pantalla)
        {
            RtsEntidad mejor = null;
            float dm = float.MaxValue;
            foreach (var u in Director.Unidades)
            {
                if (!u.Viva || u.Oculta) continue;
                float d = Vector2.Distance(EnPantalla(u.Posicion), pantalla);
                if (d < (u.Vehiculo != null ? 45f : 22f) && d < dm) { dm = d; mejor = u; }
            }
            if (mejor != null) return mejor;
            if (!Suelo(pantalla, out var p)) return null;
            foreach (var e in Director.Edificios)
                if (e.Viva && !e.Oculta && Mathf.Abs(p.x - e.Posicion.x) < e.Radio && Mathf.Abs(p.z - e.Posicion.z) < e.Radio + 0.8f) return e;
            return null;
        }

        public bool Suelo(Vector2 pantalla, out Vector3 punto)
        {
            var rayo = Camara.ScreenPointToRay(pantalla);
            punto = default;
            if (rayo.direction.y >= -0.01f) return false;
            punto = rayo.GetPoint(-rayo.origin.y / rayo.direction.y);
            return true;
        }

        public void GuardarGrupo(int n) { Grupos[n].Clear(); Grupos[n].AddRange(Seleccion); }

        public void SeleccionarGrupo(int n, bool sumar = false)
        {
            if (Grupos[n].Count == 0) return;
            Seleccionar(Grupos[n], sumar);
            if (ultimoGrupo == n && Time.unscaledTime - ultimoToqueDeGrupo < 0.4f) Foco = Grupos[n][0].Posicion;
            ultimoGrupo = n; ultimoToqueDeGrupo = Time.unscaledTime;
        }

        public void SeleccionarEjercito() => Seleccionar(Director.Unidades.FindAll(u => u.Bando == Mio && u.Tipo != TipoDeUnidad.Obrero));

        public void SeleccionarObreroLibre()
        {
            var o = Director.Unidades.Find(u => u.Bando == Mio && u.Tipo == TipoDeUnidad.Obrero && u.Viva && u.Orden == Orden.Quieto);
            if (o == null) { Director.Avisar(Mio, "No hay obreros ociosos"); return; }
            Seleccionar(new[] { o });
            Foco = o.Posicion;
        }

        // ------------------------------------------------------------ ordenes
        public void CambiarModo(ModoDeClic m)
        {
            Modo = m;
            if (m != ModoDeClic.Construir && fantasma != null) { RtsMundo.Quitar(fantasma); fantasma = null; }
        }

        public void Cancelar() => CambiarModo(ModoDeClic.Normal);

        // Doble clic. Aparte: su lambda no tiene que pedir memoria en cada cuadro del raton.
        public void SeleccionarIguales(TipoDeUnidad tipo, bool sumar) => Seleccionar(Director.Unidades.FindAll(x => x.Bando == Mio && x.Tipo == tipo && OnScreen(x)), sumar);

        public void ElegirObra(TipoDeEdificio t)
        {
            if (!HayObreros()) return;
            var f = RtsCatalogo.De(t);
            if (!Director.RequisitosDe(Mio, t)) { Director.Avisar(Mio, "Requiere " + RtsCatalogo.De(f.Requiere.Value).Nombre); return; }
            if (!Director.Bando(Mio).Alcanza(f.Costo)) { Director.Avisar(Mio, "No alcanzan los recursos (" + f.Costo + ")"); return; }
            Cancelar();
            Obra = t;
            Modo = ModoDeClic.Construir;
            fantasma = GameObject.CreatePrimitive(PrimitiveType.Cube);
            RtsMundo.Quitar(fantasma.GetComponent<Collider>());
            fantasma.name = "Fantasma";
            fantasma.transform.localScale = new Vector3(f.Lado, 0.3f, f.Lado);
        }

        public bool Colocar(Vector3 p, bool seguir = false)
        {
            p = new Vector3(Mathf.Round(p.x), 0f, Mathf.Round(p.z));
            var obreros = Seleccion.FindAll(u => u.Tipo == TipoDeUnidad.Obrero);
            var e = Director.Construir(Mio, Obra, p, obreros);
            if (e == null) { Director.Avisar(Mio, "No se puede construir ahi"); return false; }
            if (!seguir) Cancelar();
            return true;
        }

        public void MoverFantasma(Vector3 g)
        {
            if (fantasma == null) return;
            g = new Vector3(Mathf.Round(g.x), 0.2f, Mathf.Round(g.z));
            fantasma.transform.position = g;
            var color = Director.PuedeUbicar(Obra, new Vector3(g.x, 0f, g.z)) ? new Color(0.2f, 0.9f, 0.3f) : new Color(0.95f, 0.2f, 0.15f);
            fantasma.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("rts_fantasma_" + ColorUtility.ToHtmlStringRGB(color), color, 0f, 0f, color * 0.4f);
        }

        // Clic izquierdo con un modo armado, o clic derecho (orden segun lo que haya debajo).
        public void OrdenEn(Vector3 punto, RtsEntidad debajo, RtsYacimiento veta) => ordenes.En(punto, debajo, veta);

        public void Detener() { Olvidar(); foreach (var u in Seleccion) Director.Detener(u); }
        public void Mantener() { Olvidar(); foreach (var u in Seleccion) Director.Mantener(u); }
        void Olvidar() { Colas.Olvidar(Seleccion); foreach (var u in Seleccion) Guarnicion.Olvidar(u); }

        public RtsYacimiento VetaEn(Vector3 p) => Director.VetaCercana(p, null, 2.6f);

        // ------------------------------------------------------------ comandos del panel (PanelDeComandos)
        public List<Comando> Comandos() => panel.Comandos();
        public FamiliaDeTropa PaginaDe(TipoDeEdificio t) => panel.PaginaDe(t);
        public static bool Entrena(TipoDeEdificio t, FamiliaDeTropa f) => PanelDeComandos.Entrena(t, f);
        public static int Paginas(TipoDeEdificio t) => PanelDeComandos.Paginas(t);
        public void PasarPagina(TipoDeEdificio t) => panel.PasarPagina(t);

        // Fase 3: la pausa es la comun (PauseController). Antes este modo leia Esc y RtsHud mostraba su propia ventana
        // (CONTINUAR, REINICIAR, MENU PRINCIPAL); ahora solo le cuenta a la pausa lo suyo. Esc sigue yendo un paso atras
        // primero: cancela la orden en curso, despues cierra el arbol y recien entonces pausa.
        public void Pausar(bool si) => SP.Presentation.Pausa.Poner(si);
        bool SP.Presentation.IAnfitrionDePausa.PuedePausar => Director != null && !Director.Terminada && LeerEntrada;
        bool SP.Presentation.IAnfitrionDePausa.QuiereElPuntero => false;   // se juega con el cursor libre
        bool SP.Presentation.IAnfitrionDePausa.EnRed => SP.Red.Sesion.EnRed;
        bool SP.Presentation.IAnfitrionDePausa.AtrasAntesDePausar()
        {
            if (Modo != ModoDeClic.Normal) { Cancelar(); return true; }
            if (Arbol) { Arbol = false; return true; }
            return false;
        }
        void SP.Presentation.IAnfitrionDePausa.AlCambiarLaPausa(bool abierta) { Pausado = abierta; if (!abierta) AyudaRts.Cerrar(transform); }
        void SP.Presentation.IAnfitrionDePausa.AccionesDePausa(List<SP.Presentation.AccionDePausa> lista)
        {
            lista.Add(new SP.Presentation.AccionDePausa("REINICIAR", () => Hud.Recargar(RtsDirector.Escena)));
            lista.Add(new SP.Presentation.AccionDePausa("AYUDA", () => AyudaRts.Alternar(transform), false));
        }
        string SP.Presentation.IAnfitrionDePausa.RotuloDeSalida => "VOLVER AL MENÚ";
        void SP.Presentation.IAnfitrionDePausa.Salir() => Hud.Recargar("SC_MainMenu");

        public void AlternarArbol() => Arbol = !Arbol;

        bool OnScreen(RtsUnidad u) { var s = EnPantalla(u.Posicion); return s.x >= 0f && s.y >= 0f && s.x <= Screen.width && s.y <= Screen.height; }
    }
}
