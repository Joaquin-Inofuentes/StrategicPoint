using System.Collections.Generic;
using UnityEngine;
using SP.Tropa;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using SP.Combat;

namespace SP.Rts
{
    public enum ModoDeClic { Normal, AtacarMover, Patrullar, Reunion, Construir }

    public struct Comando { public Key Tecla; public string Texto; public bool Activo; public System.Action Accion; }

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

        Vector2 inicioDeArrastre;
        bool arrastrando;
        int ultimoGrupo = -1;
        float ultimoToqueDeGrupo, ultimoClic;
        GameObject fantasma;

        TeamId Mio => Director.Vista;

        public void Iniciar(RtsDirector director)
        {
            Director = director;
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
            if (LeerEntrada) SP.Tutorial.Modos.ModoRts.Iniciar(this);
            if (LeerEntrada)
            {
                SP.Player.PerfilTactil.Usar(this, "estrategia");
                SP.Player.MandoDePerfil.ToqueEsIzquierdo = () => this != null && (Modo != ModoDeClic.Normal || (Seleccion.Count == 0 && Edificio == null));
            }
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
            SP.Player.MandoDePerfil.ToqueEsIzquierdo = null;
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
                Teclado(Keyboard.current);
                if (!Pausado && !Director.Terminada) Raton(Mouse.current, Keyboard.current);
            }
            Encuadrar();
        }

        void Limpiar()
        {
            Podar(Seleccion);
            for (int i = 0; i < Grupos.Length; i++) Podar(Grupos[i]);
            if (Edificio != null && !Edificio.Viva) Edificio = null;
            if (Modo == ModoDeClic.Construir && !HayObreros()) Cancelar();
        }

        static void Podar(List<RtsUnidad> l)
        {
            for (int i = l.Count - 1; i >= 0; i--) if (!l[i].Viva) l.RemoveAt(i);
        }

        bool HayObreros()
        {
            for (int i = 0; i < Seleccion.Count; i++) if (Seleccion[i].Tipo == TipoDeUnidad.Obrero) return true;
            return false;
        }

        // ------------------------------------------------------------ seleccion
        void Marcar(bool si)
        {
            foreach (var u in Seleccion) if (u.Anillo != null) u.Anillo.SetActive(si && u.Viva);
            if (Edificio != null && Edificio.Anillo != null) Edificio.Anillo.SetActive(si);
        }

        public void Seleccionar(IEnumerable<RtsUnidad> unidades, bool sumar = false)
        {
            Marcar(false);
            if (!sumar) Seleccion.Clear();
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
        void SeleccionarIguales(TipoDeUnidad tipo, bool sumar) => Seleccionar(Director.Unidades.FindAll(x => x.Bando == Mio && x.Tipo == tipo && OnScreen(x)), sumar);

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

        // Clic izquierdo con un modo armado, o clic derecho (orden segun lo que haya debajo).
        public void OrdenEn(Vector3 punto, RtsEntidad debajo, RtsYacimiento veta)
        {
            if (Edificio != null && Edificio.Bando == Mio) { Director.FijarReunion(Edificio, punto); Director.Avisar(Mio, "Punto de reunion"); return; }
            if (Seleccion.Count == 0) return;
            SP.Vfx.VfxModos.OrdenRts(punto, Modo == ModoDeClic.AtacarMover || (debajo != null && debajo.Bando != Mio));
            if (Modo == ModoDeClic.AtacarMover) { Director.OrdenarGrupo(Seleccion, Orden.AtacarMover, punto); Cancelar(); return; }
            if (Modo == ModoDeClic.Patrullar) { Director.OrdenarGrupo(Seleccion, Orden.Patrullar, punto); Cancelar(); return; }
            if (debajo != null && debajo.Bando != Mio)
            {
                foreach (var u in Seleccion) Director.Atacar(u, debajo);
                return;
            }
            var resto = new List<RtsUnidad>();
            foreach (var u in Seleccion)
            {
                if (u.Tipo == TipoDeUnidad.Obrero && veta != null) Director.Recolectar(u, veta);
                else if (u.Tipo == TipoDeUnidad.Obrero && debajo is RtsEdificio e && (!e.Listo || e.Salud.Current < e.Salud.MaxHealth)) Director.Levantar(u, e);
                else resto.Add(u);
            }
            Director.OrdenarGrupo(resto, Orden.Mover, punto);
        }

        public RtsYacimiento VetaEn(Vector3 p) => Director.VetaCercana(p, null, 2.6f);

        // ------------------------------------------------------------ comandos del panel
        // La lista (con sus textos y acciones) se rehace solo cuando cambia algo que la afecta: la piden el teclado y el HUD en cada cuadro.
        readonly List<Comando> comandos = new List<Comando>(16);
        RtsEdificio edificioArmado;
        long firma = -1;
        static long Mezclar(long h, int v) => unchecked(h * 1000003L + v);

        public List<Comando> Comandos()
        {
            var b = Director.Bando(Mio);
            int obras = 0;
            foreach (var x in Director.Edificios) if (x.Bando == Mio && x.Listo && x.Viva) obras |= 1 << (int)x.Tipo;
            long ahora = Mezclar(Mezclar(Mezclar(Mezclar(17, Edificio != null && Edificio.Listo ? 1 : 0), Edificio != null ? Edificio.Cola.Count : 0), Seleccion.Count), HayObreros() ? 1 : 0);
            ahora = Mezclar(Mezclar(Mezclar(Mezclar(ahora, QueSePuedePagar(b)), b.Hechas.Count), b.EnCurso.Count), obras);
            if (ahora == firma && edificioArmado == Edificio) return comandos;
            firma = ahora; edificioArmado = Edificio;
            comandos.Clear();
            Rehacer(comandos, b);
            return comandos;
        }

        // Un edificio entrena varias familias: el panel muestra una por vez y Tab pasa a la siguiente.
        FamiliaDeTropa pagina;
        TipoDeEdificio paginaDe;

        public FamiliaDeTropa PaginaDe(TipoDeEdificio t) => paginaDe == t ? pagina : FamiliaDeTropa.Linea;
        public static bool Entrena(TipoDeEdificio t, FamiliaDeTropa f)
        {
            foreach (var u in RtsCatalogo.Unidades) if (u.Productor == t && RtsCatalogo.FamiliaDe(u) == f) return true;
            return false;
        }
        public static int Paginas(TipoDeEdificio t)
        {
            int n = 0;
            foreach (var f in SP.Dominio.OfertaDeReclutamiento.Familias) if (Entrena(t, f)) n++;
            return n;
        }
        FamiliaDeTropa SiguientePagina(TipoDeEdificio t)
        {
            var todas = SP.Dominio.OfertaDeReclutamiento.Familias;
            for (int i = 1; i <= todas.Length; i++)
            {
                var f = todas[((int)PaginaDe(t) + i) % todas.Length];
                if (Entrena(t, f)) return f;
            }
            return FamiliaDeTropa.Linea;
        }
        public void PasarPagina(TipoDeEdificio t) { pagina = SiguientePagina(t); paginaDe = t; firma = -1; }

        System.Func<TipoDeEdificio, bool> tieneEdificio;
        int QueSePuedePagar(RtsBando b)
        {
            int m = 0, k = 0;
            foreach (var f in RtsCatalogo.Unidades) m = unchecked(m * 31 + (b.Alcanza(f.Costo) ? 1 : 0));
            foreach (var f in RtsCatalogo.Edificios) { if (b.Alcanza(f.Costo)) m ^= 1 << (k & 31); k++; }
            if (tieneEdificio == null) tieneEdificio = x => Director.TieneEdificio(Mio, x);
            for (int i = 0; i < RtsCatalogo.Mejoras.Length; i++, k++) if (b.PuedeInvestigar(RtsCatalogo.Mejoras[i].Id, tieneEdificio)) m ^= 1 << (k & 31);
            return m;
        }

        // Aparte: asi el contenedor de las acciones anonimas solo se crea cuando de verdad se rehace.
        static void C(List<Comando> l, Key k, string texto, bool activo, System.Action a) => l.Add(new Comando { Tecla = k, Texto = texto, Activo = activo, Accion = a });

        List<Comando> Rehacer(List<Comando> l, RtsBando b)
        {
            if (Edificio != null)
            {
                var e = Edificio;
                if (!e.Listo) return l;
                var teclas = new[] { Key.Q, Key.W, Key.E, Key.D, Key.F, Key.Z, Key.V, Key.C };   // [G] es el modificador
                int n = 0;
                foreach (var f in RtsCatalogo.Unidades)
                {
                    if (f.Productor != e.Tipo || RtsCatalogo.FamiliaDe(f) != PaginaDe(e.Tipo)) continue;
                    var t = f.Tipo;
                    bool req = !f.Requiere.HasValue || Director.TieneEdificio(Mio, f.Requiere.Value);
                    C(l, teclas[n++], f.Nombre + "\n" + (req ? f.Costo.ToString() : "pide " + RtsCatalogo.De(f.Requiere.Value).Nombre), req && b.Alcanza(f.Costo), () => Director.Entrenar(e, t));
                }
                if (e.Tipo == TipoDeEdificio.Arsenal)
                {
                    var tm = new[] { Key.Q, Key.W, Key.E, Key.D, Key.F, Key.Z, Key.V, Key.C };
                    for (int i = 0; i < RtsCatalogo.Mejoras.Length; i++)
                    {
                        var m = RtsCatalogo.Mejoras[i];
                        string estado = b.Tiene(m.Id) ? "lista" : b.EnCurso.Contains(m.Id) ? "en curso" : m.Previa.HasValue && !b.Tiene(m.Previa.Value) ? "pide " + RtsCatalogo.De(m.Previa.Value).Nombre : m.Costo.ToString();
                        C(l, tm[i], m.Nombre + "\n" + estado, b.PuedeInvestigar(m.Id, tieneEdificio), () => Director.Investigar(e, m.Id));
                    }
                }
                if (n > 0 && Paginas(e.Tipo) > 1) C(l, Key.Tab, "Mas tropa\n" + SP.Dominio.OfertaDeReclutamiento.NombresDeFamilia[(int)SiguientePagina(e.Tipo)], true, () => PasarPagina(e.Tipo));
                if (n > 0) C(l, Key.R, "Reunion", true, () => CambiarModo(ModoDeClic.Reunion));
                if (e.Cola.Count > 0) C(l, Key.X, "Cancelar ultimo", true, () => Director.CancelarUltimo(e));
                return l;
            }
            if (Seleccion.Count == 0) return l;
            C(l, Key.A, "Mover atacando", true, () => CambiarModo(ModoDeClic.AtacarMover));
            C(l, Key.P, "Patrullar", true, () => CambiarModo(ModoDeClic.Patrullar));
            C(l, Key.S, "Detener", true, () => { foreach (var u in Seleccion) Director.Detener(u); });
            C(l, Key.H, "Mantener", true, () => { foreach (var u in Seleccion) Director.Mantener(u); });
            if (HayObreros())
            {
                var tc = new[] { Key.Q, Key.W, Key.E, Key.D, Key.F, Key.Z, Key.V };
                for (int i = 0; i < RtsCatalogo.Edificios.Length; i++)
                {
                    var f = RtsCatalogo.Edificios[i];
                    var t = f.Tipo;
                    bool req = Director.RequisitosDe(Mio, t);
                    C(l, tc[i], f.Nombre + "\n" + (req ? f.Costo.ToString() : "pide " + RtsCatalogo.De(f.Requiere.Value).Nombre), req && b.Alcanza(f.Costo), () => ElegirObra(t));
                }
            }
            return l;
        }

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
        void SP.Presentation.IAnfitrionDePausa.AlCambiarLaPausa(bool abierta) => Pausado = abierta;
        void SP.Presentation.IAnfitrionDePausa.AccionesDePausa(List<SP.Presentation.AccionDePausa> lista)
        {
            lista.Add(new SP.Presentation.AccionDePausa("REINICIAR", () => Hud.Recargar(RtsDirector.Escena)));
        }
        string SP.Presentation.IAnfitrionDePausa.RotuloDeSalida => "VOLVER AL MENÚ";
        void SP.Presentation.IAnfitrionDePausa.Salir() => Hud.Recargar("SC_MainMenu");

        public void AlternarArbol() => Arbol = !Arbol;

        // ------------------------------------------------------------ entrada
        void Teclado(Keyboard kb)
        {
            // Esc lo lee la pausa comun, que antes de pausar le pregunta a AtrasAntesDePausar (orden en curso, arbol).
            if (Pausado || Director.Terminada) return;
            float v = Distancia * 1.1f * Time.unscaledDeltaTime;
            if (kb.leftArrowKey.isPressed) Foco.x -= v;
            if (kb.rightArrowKey.isPressed) Foco.x += v;
            if (kb.upArrowKey.isPressed) Foco.z += v;
            if (kb.downArrowKey.isPressed) Foco.z -= v;
            // Fase 4 (A5): sin Ctrl (Ctrl+W cierra la pestana). El modificador tactico del juego es [G] mantenida.
            bool guardar = SP.Player.KeyBindings.ModificadorTactico, shift = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
            for (int i = 1; i <= 9; i++)
                if (kb[Key.Digit1 + i - 1].wasPressedThisFrame)
                {
                    // Con [G] y sin nada elegido no se pisa el grupo guardado.
                    if (guardar) { if (Seleccion.Count > 0) GuardarGrupo(i); }
                    else SeleccionarGrupo(i, shift);
                }
            if (kb.spaceKey.wasPressedThisFrame) Foco = Director.Mapa.Bases[(int)Mio];
            if (kb.f1Key.wasPressedThisFrame) SeleccionarObreroLibre();
            if (kb.f2Key.wasPressedThisFrame) SeleccionarEjercito();
            if (kb.tKey.wasPressedThisFrame) AlternarArbol();
            if (guardar) return;   // con [G] apretada una letra no da ordenes sin querer
            foreach (var c in Comandos())
                if (kb[c.Tecla].wasPressedThisFrame) { c.Accion(); break; }
        }

        void Raton(Mouse m, Keyboard kb)
        {
            var p = m.position.ReadValue();
            bool sobreHud = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            float rueda = m.scroll.ReadValue().y;
            if (Mathf.Abs(rueda) > 0.01f) Distancia = Mathf.Clamp(Distancia - Mathf.Sign(rueda) * 4f, 20f, 70f);
            if (m.middleButton.isPressed) { var d = m.delta.ReadValue() * (Distancia / 700f); Foco -= new Vector3(d.x, 0f, d.y); }
            else if (Application.isFocused && !Application.isEditor && !arrastrando && !SP.Player.MandoTactilVista.EsTactil)
            {
                float v = Distancia * 1.1f * Time.unscaledDeltaTime;
                if (p.x <= 2f) Foco.x -= v; else if (p.x >= Screen.width - 3f) Foco.x += v;
                if (p.y <= 2f) Foco.z -= v; else if (p.y >= Screen.height - 3f) Foco.z += v;
            }

            if (Hud.EnMinimapa(p, out var enMapa))
            {
                if (m.leftButton.isPressed && !arrastrando)
                {
                    if (Modo == ModoDeClic.AtacarMover || Modo == ModoDeClic.Patrullar) { if (m.leftButton.wasPressedThisFrame) OrdenEn(enMapa, null, null); }
                    else Foco = enMapa;
                }
                if (m.rightButton.wasPressedThisFrame) OrdenEn(enMapa, null, null);
                if (!arrastrando) return;
            }

            if (Modo == ModoDeClic.Construir && fantasma != null && Suelo(p, out var g))
            {
                g = new Vector3(Mathf.Round(g.x), 0.2f, Mathf.Round(g.z));
                fantasma.transform.position = g;
                var color = Director.PuedeUbicar(Obra, new Vector3(g.x, 0f, g.z)) ? new Color(0.2f, 0.9f, 0.3f) : new Color(0.95f, 0.2f, 0.15f);
                fantasma.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("rts_fantasma_" + ColorUtility.ToHtmlStringRGB(color), color, 0f, 0f, color * 0.4f);
            }

            if (m.rightButton.wasPressedThisFrame && !sobreHud)
            {
                if (Modo != ModoDeClic.Normal) { Cancelar(); return; }
                if (Suelo(p, out var punto)) OrdenEn(punto, EntidadEn(p), VetaEn(punto));
                return;
            }
            if (m.leftButton.wasPressedThisFrame && !sobreHud)
            {
                if (Modo != ModoDeClic.Normal)
                {
                    if (!Suelo(p, out var punto)) return;
                    if (Modo == ModoDeClic.Construir) Colocar(punto, kb.leftShiftKey.isPressed);
                    else if (Modo == ModoDeClic.Reunion) { OrdenEn(punto, null, null); Cancelar(); }
                    else OrdenEn(punto, EntidadEn(p), null);
                    return;
                }
                arrastrando = true;
                inicioDeArrastre = p;
            }
            if (arrastrando && m.leftButton.wasReleasedThisFrame)
            {
                arrastrando = false;
                Hud.Recuadro(null, null);
                bool sumar = kb.leftShiftKey.isPressed;
                if (Vector2.Distance(p, inicioDeArrastre) > 8f) { SeleccionarRecuadro(inicioDeArrastre, p, sumar); return; }
                var e = EntidadEn(p);
                bool doble = Time.unscaledTime - ultimoClic < 0.35f;
                ultimoClic = Time.unscaledTime;
                if (e is RtsUnidad u && u.Bando == Mio)
                {
                    if (doble) SeleccionarIguales(u.Tipo, sumar);
                    else Seleccionar(new[] { u }, sumar);
                }
                else if (e is RtsEdificio ed && ed.Bando == Mio) SeleccionarEdificio(ed);
                else if (!sumar) Seleccionar(new RtsUnidad[0]);
            }
            else if (arrastrando) Hud.Recuadro(inicioDeArrastre, p);
        }

        bool OnScreen(RtsUnidad u) { var s = EnPantalla(u.Posicion); return s.x >= 0f && s.y >= 0f && s.x <= Screen.width && s.y <= Screen.height; }
    }
}
