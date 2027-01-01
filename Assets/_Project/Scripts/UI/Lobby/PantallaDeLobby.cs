using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Red;
using SP.Red.Lobby;
using SP.UI.Carga;
using SP.UI.Inicio;
using SP.UI.Modos;
using SP.Zombis;

namespace SP.UI.Lobby
{
    // Pantalla unica de todo lo que se juega en linea. Cuatro vistas: Entrada (crear o unirse), Codigo, Creador (quien esta, a quien invitar,
    // que se juega) y Espera (boxeo y quien esta). Solo muestra y pasa los toques: decide NucleoDeLobby.
    // La medida y el lugar de cada pieza estan en PantallaDeLobby.Medidas.cs.
    public sealed partial class PantallaDeLobby : MonoBehaviour
    {
        public const string Nombre = "PanelSalaZombi";
        public enum Vista { Entrada, Codigo, Creador, Espera }

        public static PantallaDeLobby Abierta { get; private set; }
        public NucleoDeLobby Nucleo { get; private set; }
        public Vista Actual { get; private set; }
        public int Partida { get; private set; } = 1;
        public MinijuegoDeBoxeo Boxeo { get; private set; }

        Transform raiz;
        readonly CanvasGroup[] vistas = new CanvasGroup[4];
        readonly List<Action> bajas = new List<Action>();
        Text titulo, nota, aviso;
        Button salir;
        // Entrada
        Button crear, unirse, permitir; Text teVen, ayudaCrear, ayudaUnirse;
        // Codigo
        InputField codigo; Button entrar; Text pideCodigo;
        // Creador
        Text textoCodigo, modo, mapa, tituloSala, tituloDisponibles, vacio; Image lamina;
        Button modoAntes, modoDespues, mapaAntes, mapaDespues, todos, empezar;
        Image cajaSala, cajaDisponibles, cajaPartida;
        RectTransform zona, contenido; ScrollRect rollo;
        // Espera
        Text esperaTitulo, esperaPartida; Image cajaEspera;
        readonly Text[] enSala = new Text[ReglasDeLobby.MAX_PLAYERS], enEspera = new Text[ReglasDeLobby.MAX_PLAYERS];
        readonly List<Fila> filas = new List<Fila>();
        float relojDeTextos, avisoHasta, tiempo;
        int personasAntes;
        bool cargando, porInvitacion;

        public sealed class Fila { public GameObject Go; public string ClientId; public Text Nombre, Estado; public Button Invitar; }
        public IReadOnlyList<Fila> Filas => filas;
        public Button BotonCrear => crear;
        public Button BotonUnirse => unirse;
        public Button BotonTodos => todos;
        public Button BotonEmpezar => empezar;
        public string TextoDeAviso => aviso.text;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Abierta = null;

        // porInvitacion: se abre sola encima de cualquier menu, con la sala ya elegida.
        public static PantallaDeLobby Abrir(Transform raiz, int partida = 1, bool porInvitacion = false)
        {
            if (Abierta != null) PiezasDeMenu.Destruir(Abierta.gameObject);
            var go = PiezasDeMenu.Panel(raiz, Nombre, PiezasDeMenu.Fondo);
            var p = go.AddComponent<PantallaDeLobby>();
            p.raiz = raiz; p.Partida = MenuSalaZombi.Valida(partida) ? partida : 1;
            p.Nucleo = ServicioDeLobby.ObtenerNucleo();
            Abierta = p;
            p.Armar();
            p.porInvitacion = porInvitacion;
            if (porInvitacion) Atras.Primero = go;
            go.transform.SetAsLastSibling();
            Transiciones.Aparecer(go);
            PiezasDeMenu.Pantalla("lobby");
            UiKit.Elegir(p.crear);
            return p;
        }

        void OnDestroy()
        {
            foreach (var b in bajas) b();
            if (Abierta == this) Abierta = null;
            if (Atras.Primero == gameObject) Atras.Primero = null;
        }

        // ------------------------------------------------------------ armado
        RectTransform NuevaVista(Vista v)
        {
            var go = PiezasDeMenu.Panel(transform, v.ToString(), new Color(0f, 0f, 0f, 0f));
            go.GetComponent<Image>().enabled = false;
            vistas[(int)v] = go.GetComponent<CanvasGroup>();
            return (RectTransform)go.transform;
        }

        Text Letrero(Transform padre, string nombre, string texto, bool esTitulo, Color color, TextAnchor ancla = TextAnchor.MiddleCenter)
        {
            var t = PiezasDeMenu.Texto(padre, nombre, texto, 18, color);
            t.alignment = ancla; letras.Add((t, esTitulo));
            Estilo.Letra(t, esTitulo, color);
            return t;
        }
        readonly List<(Text texto, bool titulo)> letras = new List<(Text, bool)>();

        Button Boton(Transform padre, string nombre, string texto, string placa, Action accion)
        {
            var b = PiezasDeMenu.Boton(padre, nombre, UiKit.Neutro);
            Letrero(b.transform, "Texto", texto, true, Color.white);
            Estilo.Placa(b, placa);
            b.onClick.AddListener(() => accion());
            return b;
        }

        static Image Caja(Transform padre, string nombre)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            var i = go.GetComponent<Image>();
            i.sprite = Estilo.Arte("panel", 34f); i.type = Image.Type.Sliced; i.raycastTarget = false; i.color = new Color(1f, 1f, 1f, 0.94f);
            go.AddComponent<Desborde>().Sobra = Estilo.Halo;   // el dibujo trae aire alrededor: el marco queda en el borde de la caja
            return i;
        }

        void Armar()
        {
            Estilo.Fondo(transform, "fondo_suave", 0);
            titulo = Letrero(transform, "Titulo", "JUGAR EN LÍNEA", true, Color.white);
            nota = Letrero(transform, "Nota", PantallaDeModos.NotaDeCooperativo, false, Estilo.TextoSecundario);
            aviso = Letrero(transform, "Aviso", "", false, Estilo.Ambar);

            var e = NuevaVista(Vista.Entrada);
            crear = Boton(e, "CrearSala", "CREAR SALA", "btn_primario", Crear);
            unirse = Boton(e, "Unirse", "UNIRSE A SALA", "btn_secundario", () => Ir(Vista.Codigo));
            ayudaCrear = Letrero(e, "AyudaCrear", "Vos elegís qué se juega e invitás a quien esté conectado.", false, Estilo.TextoSecundario);
            ayudaUnirse = Letrero(e, "AyudaUnirse", "Con el código que te pasó quien la creó.", false, Estilo.TextoSecundario);
            permitir = Boton(e, "Permitir", "", "btn_secundario", CambiarPermiso);
            teVen = Letrero(e, "TeVen", "Te ven como " + Nucleo.Lobby.Yo.Nombre, false, Estilo.TextoSecundario);

            var c = NuevaVista(Vista.Codigo);
            pideCodigo = Letrero(c, "PideCodigo", "ESCRIBÍ EL CÓDIGO DE LA SALA", true, Color.white);
            codigo = Campo(c);
            entrar = Boton(c, "Entrar", "ENTRAR", "btn_primario", () => Unirse(codigo.text));

            var d = NuevaVista(Vista.Creador);
            cajaPartida = Caja(d, "CajaPartida");
            lamina = new GameObject("Lamina", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            lamina.transform.SetParent(d, false); lamina.raycastTarget = false; lamina.preserveAspect = true;
            textoCodigo = Letrero(d, "CodigoDeSala", "", true, Estilo.Ambar);
            modo = Letrero(d, "Modo", "", true, Color.white); mapa = Letrero(d, "Mapa", "", false, Color.white);
            modoAntes = Boton(d, "ModoAnterior", "<", "btn_secundario", () => ElegirPartida(MenuSalaZombi.OtroModo(Partida, -1)));
            modoDespues = Boton(d, "ModoSiguiente", ">", "btn_secundario", () => ElegirPartida(MenuSalaZombi.OtroModo(Partida, 1)));
            mapaAntes = Boton(d, "MapaAnterior", "<", "btn_secundario", () => ElegirPartida(MenuSalaZombi.OtroMapa(Partida, -1)));
            mapaDespues = Boton(d, "MapaSiguiente", ">", "btn_secundario", () => ElegirPartida(MenuSalaZombi.OtroMapa(Partida, 1)));
            cajaSala = Caja(d, "CajaSala"); cajaDisponibles = Caja(d, "CajaDisponibles");
            tituloSala = Letrero(d, "TituloSala", "EN LA SALA", true, Estilo.Ambar, TextAnchor.MiddleLeft);
            tituloDisponibles = Letrero(d, "TituloDisponibles", "DISPONIBLES", true, Estilo.Ambar, TextAnchor.MiddleLeft);
            for (int i = 0; i < enSala.Length; i++) enSala[i] = Letrero(d, "EnSala" + i, "", false, Color.white, TextAnchor.MiddleLeft);
            ArmarRollo(d);
            vacio = Letrero(d, "Vacio", "", false, Estilo.TextoSecundario);
            todos = Boton(d, "InvitarATodos", "INVITAR A TODOS", "btn_secundario", () => { if (Nucleo.Lobby.InvitarATodos() > 0) Refrescar(); });
            empezar = Boton(d, "Empezar", "EMPEZAR", "btn_primario", Empezar);

            var f = NuevaVista(Vista.Espera);
            Boxeo = MinijuegoDeBoxeo.Crear(f, FichasDeCarga.Tactil);
            cajaEspera = Caja(f, "CajaEspera");
            esperaTitulo = Letrero(f, "EsperaTitulo", "", true, Estilo.Ambar, TextAnchor.MiddleLeft);
            esperaPartida = Letrero(f, "EsperaPartida", "", false, Color.white, TextAnchor.MiddleLeft);
            for (int i = 0; i < enEspera.Length; i++) enEspera[i] = Letrero(f, "EnEspera" + i, "", false, Color.white, TextAnchor.MiddleLeft);

            salir = Boton(transform, "Salir", "VOLVER", "btn_secundario", UnPasoAtras);

            var bus = Nucleo.Bus;
            bajas.Add(bus.Suscribir<CambioLaSala>(_ => AlCambiarLaSala()));
            bajas.Add(bus.Suscribir<CambioLaPresencia>(_ => Listar()));
            bajas.Add(bus.Suscribir<CambioLaInvitacion>(x => { if (x.Registro.Estado == EstadoDeInvitacion.REJECTED) SP.Mensajeria.Suena.Lobby.Tocar(SonidosDeLobby.Rechazo); Refrescar(); }));
            bajas.Add(bus.Suscribir<AvisoDeLobby>(x => Avisar(x.Texto)));
            bajas.Add(bus.Suscribir<EmpezoLaPartida>(_ => Arrancar()));
            Nucleo.Sala.EsValida = MenuSalaZombi.Valida;
            for (int i = 0; i < vistas.Length; i++) { vistas[i].alpha = i == 0 ? 1f : 0f; vistas[i].gameObject.SetActive(i == 0); }
            Disponer(PiezasDeMenu.Lienzo(raiz));
            AlCambiarLaSala();
        }

        InputField Campo(Transform padre)
        {
            var go = new GameObject("Codigo", typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(padre, false);
            go.GetComponent<Image>().color = new Color(0.94f, 0.94f, 0.90f);
            var t = PiezasDeMenu.Texto(go.transform, "Texto", "", 40, new Color(0.05f, 0.07f, 0.10f));
            t.supportRichText = false; t.resizeTextForBestFit = false;
            var f = go.GetComponent<InputField>();
            f.textComponent = t; f.characterLimit = CodigoDeSala.Largo;
            f.onValueChanged.AddListener(s => { if (s != s.ToUpperInvariant()) f.text = s.ToUpperInvariant(); entrar.interactable = CodigoDeSala.Normalizar(f.text).Length == CodigoDeSala.Largo; });
            f.onSubmit.AddListener(s => { if (CodigoDeSala.Normalizar(s).Length == CodigoDeSala.Largo) Unirse(s); });
            return f;
        }

        void ArmarRollo(Transform padre)
        {
            zona = (RectTransform)new GameObject("Zona", typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect)).transform;
            zona.SetParent(padre, false);
            zona.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);   // recibe el arrastre
            contenido = (RectTransform)new GameObject("Contenido", typeof(RectTransform)).transform;
            contenido.SetParent(zona, false);
            contenido.anchorMin = new Vector2(0f, 1f); contenido.anchorMax = Vector2.one; contenido.pivot = new Vector2(0.5f, 1f);
            rollo = zona.GetComponent<ScrollRect>();
            rollo.content = contenido; rollo.viewport = zona; rollo.horizontal = false; rollo.movementType = ScrollRect.MovementType.Clamped; rollo.scrollSensitivity = 24f;
        }

        // ------------------------------------------------------------ acciones
        public void ElegirPartida(int p) { Partida = p; Nucleo.Sala.Elegir(p); Refrescar(); }
        // La siguiente de todo el catalogo y la primera del modo siguiente.
        public void Cambiar() => ElegirPartida(MenuSalaZombi.Siguiente(Partida));
        public void CambiarModo() => ElegirPartida(MenuSalaZombi.OtroModo(Partida, 1));

        public void Crear() { Nucleo.Sala.Crear(Partida); AlCambiarLaSala(); }
        public void Unirse(string c) { if (Nucleo.Sala.Unirse(c)) AlCambiarLaSala(); }
        public void SumarPrueba() => Nucleo.SumarUnoDePractica();

        public void Empezar()
        {
            if (!Nucleo.Sala.SoyDuenio) return;
            Nucleo.DespedirPractica();
            Nucleo.Sala.Empezar(Environment.TickCount & 0x7fffffff);
        }

        void CambiarPermiso()
        {
            IdentidadGuardada.AllowInvites = Nucleo.Lobby.AllowInvites = !Nucleo.Lobby.AllowInvites;
            Refrescar();
        }

        // VOLVER, ESC o B: de la sala o del codigo a la entrada; de la entrada, afuera.
        public void UnPasoAtras()
        {
            if (cargando) return;
            if (Nucleo.Sala.Fase != FaseDeSala.Afuera) { Nucleo.DespedirPractica(); Nucleo.Sala.Salir(); if (!porInvitacion) { Ir(Vista.Entrada); return; } }
            else if (Actual == Vista.Codigo) { Ir(Vista.Entrada); return; }
            if (Sesion.EnRed) Sesion.Cerrar();
            Atras.Primero = null; Abierta = null;
            Transiciones.Desaparecer(gameObject, () => { if (this != null) Destroy(gameObject); });
        }

        void Arrancar()
        {
            if (cargando) return;
            cargando = true;
            var s = Sesion.Red;
            if (s == null) return;
            SP.Mensajeria.Suena.Lobby.Tocar(SonidosDeLobby.Empieza);
            Application.runInBackground = true;
            GuardadoZombi.Continuando = false;
            GameLog.Line("[Red] empieza el cooperativo, puesto " + s.JugadorLocal);
            if (CampanaEnRed.Valida(s.Capitulo)) CoopDeCampana.Iniciar(); else SceneLoader.Cargar(MenuSalaZombi.Escena(s.Capitulo));
        }

        // ------------------------------------------------------------ lo que se ve
        void Avisar(string t) { SP.Sonido.Voz.Dialogo.Decir(t); aviso.text = t; avisoHasta = tiempo + 6f; if (t.Length > 0) SP.Mensajeria.Suena.Lobby.Tocar(SonidosDeLobby.Sale); }

        void Ir(Vista v)
        {
            if (Actual == v) return;
            Actual = v;
            vistas[(int)v].gameObject.SetActive(true);
            for (int i = 0; i < vistas.Length; i++) { bool es = i == (int)v; vistas[i].interactable = vistas[i].blocksRaycasts = es; if (!Application.isPlaying) { vistas[i].alpha = es ? 1f : 0f; vistas[i].gameObject.SetActive(es); } }
            Transiciones.Avisar(Transiciones.Tipo.PanelEntra);
            if (v == Vista.Codigo) { codigo.text = ""; entrar.interactable = false; }
            Component foco = v == Vista.Entrada ? crear : v == Vista.Codigo ? codigo : v == Vista.Creador ? empezar : null;   // en la espera las teclas pegan: ningun boton queda elegido
            UiKit.Elegir(foco);
            if (foco == null && UnityEngine.EventSystems.EventSystem.current != null) UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            Refrescar();
        }

        void AlCambiarLaSala()
        {
            var s = Nucleo.Sala;
            int n = s.Red != null && s.Fase == FaseDeSala.Adentro ? s.Red.Personas : 0;
            if (n > personasAntes && personasAntes > 0) SP.Mensajeria.Suena.Lobby.Tocar(SonidosDeLobby.Entra); else if (n < personasAntes && n > 0) SP.Mensajeria.Suena.Lobby.Tocar(SonidosDeLobby.Sale);
            personasAntes = n;
            Application.runInBackground = true;   // la sala tiene que seguir aunque se cambie de ventana
            if (s.Fase == FaseDeSala.Afuera) { if (Actual == Vista.Creador || Actual == Vista.Espera) Ir(Vista.Entrada); }
            else if (s.Fase != FaseDeSala.Jugando) Ir(s.SoyDuenio ? Vista.Creador : Vista.Espera);
            Listar();
            Refrescar();
        }

        // Una fila por disponible, en el orden del controlador. Se rearma solo si cambio quien esta.
        void Listar()
        {
            if (Actual != Vista.Creador) return;
            var l = Nucleo.Lobby.Disponibles();
            bool igual = l.Count == filas.Count;
            for (int i = 0; igual && i < l.Count; i++) igual = filas[i].ClientId == l[i].ClientId;
            if (igual) return;
            while (filas.Count > l.Count) { var f = filas[filas.Count - 1]; filas.RemoveAt(filas.Count - 1); letras.RemoveAll(x => x.texto.transform.IsChildOf(f.Go.transform)); PiezasDeMenu.Destruir(f.Go); }
            while (filas.Count < l.Count)
            {
                var f = new Fila { Go = new GameObject("Fila", typeof(RectTransform), typeof(Image)) };
                f.Go.transform.SetParent(contenido, false);
                var fondo = f.Go.GetComponent<Image>(); fondo.color = new Color(1f, 1f, 1f, 0.05f); fondo.raycastTarget = false;
                f.Nombre = Letrero(f.Go.transform, "Nombre", "", false, Color.white, TextAnchor.MiddleLeft);
                f.Estado = Letrero(f.Go.transform, "Estado", "", false, Estilo.TextoSecundario, TextAnchor.MiddleRight);
                f.Invitar = Boton(f.Go.transform, "Invitar", "INVITAR", "btn_secundario", () => { Nucleo.Lobby.Invitar(f.ClientId); Refrescar(); });
                filas.Add(f);
            }
            for (int i = 0; i < l.Count; i++) { filas[i].ClientId = l[i].ClientId; filas[i].Nombre.text = l[i].Nombre; }
            Disponer(dispuesto);
            Refrescar();
        }

        void Refrescar()
        {
            var s = Nucleo.Sala; var lobby = Nucleo.Lobby;
            nota.gameObject.SetActive(Actual == Vista.Entrada);
            permitir.GetComponentInChildren<Text>(true).text = "RECIBIR INVITACIONES: " + (lobby.AllowInvites ? "SÍ" : "NO");
            titulo.text = Actual == Vista.Creador ? "TU SALA" : Actual == Vista.Espera && lobby.Sala != null && lobby.Sala.Personas.Count > 0 ? "SALA DE " + lobby.Sala.Personas[0].Nombre : "JUGAR EN LÍNEA";
            salir.GetComponentInChildren<Text>(true).text = Actual == Vista.Creador ? "CERRAR LA SALA" : Actual == Vista.Espera ? "SALIR DE LA SALA" : "VOLVER";
            if (Actual == Vista.Creador && s.Red != null)
            {
                var (m, p) = TextosDeLobby.EnDos(Partida);
                modo.text = m; mapa.text = p;
                lamina.sprite = Estilo.Arte(TextosDeLobby.Arte(Partida));
                textoCodigo.text = s.Red.Lista ? "CÓDIGO: " + s.Red.Codigo : "ABRIENDO LA SALA...";
                Personas(enSala);
                tituloSala.text = $"EN LA SALA · {lobby.Sala?.Personas.Count ?? 0} DE {ReglasDeLobby.MAX_PLAYERS}";
                tituloDisponibles.text = filas.Count > 0 ? $"DISPONIBLES · {filas.Count}" : "DISPONIBLES";
                vacio.text = filas.Count > 0 ? "" : lobby.Conectado ? "No hay nadie conectado ahora.\nPasale el código a quien quieras." : lobby.FallaDelCanal.Length > 0 || lobby.SinCanal ? "No se pudo ver quién está conectado.\nPasale el código a quien quieras." : "Buscando gente...";
                foreach (var f in filas)
                {
                    string t = TextosDeLobby.De(lobby.Registro(f.ClientId), lobby.Ahora);
                    f.Estado.text = t; f.Invitar.gameObject.SetActive(t.Length == 0);
                    f.Invitar.interactable = lobby.PuedoInvitar(f.ClientId);
                    var r = lobby.EstadoDe(f.ClientId);
                    f.Estado.color = r == EstadoDeInvitacion.REJECTED || r == EstadoDeInvitacion.EXPIRED ? UiKit.Falta : r == EstadoDeInvitacion.ACCEPTED ? UiKit.Exito : Estilo.TextoSecundario;
                }
                int falta = Mathf.CeilToInt(lobby.FaltaParaInvitarATodos);
                todos.GetComponentInChildren<Text>(true).text = lobby.SalaLlena ? "SALA LLENA" : falta > 0 ? $"INVITAR A TODOS ({falta})" : "INVITAR A TODOS";
                todos.interactable = lobby.PuedoInvitarATodos;
                empezar.interactable = s.Red.Lista && s.Red.Estado == EstadoDeSala.EnSala;
            }
            if (Actual == Vista.Espera)
            {
                bool adentro = s.Fase == FaseDeSala.Adentro && lobby.Sala != null;
                esperaTitulo.text = adentro ? $"EN LA SALA · {lobby.Sala.Personas.Count} DE {ReglasDeLobby.MAX_PLAYERS}" : "ENTRANDO A LA SALA...";
                esperaPartida.text = adentro ? TextosDeLobby.Partida(lobby.Sala.Partida) + "\nEmpieza cuando lo decida quien creó la sala." : "Mientras tanto, pegale a la bolsa.";
                Personas(enEspera);
            }
        }

        void Personas(Text[] donde)
        {
            var l = Nucleo.Lobby.Sala?.Personas;
            for (int i = 0; i < donde.Length; i++)
            {
                bool hay = l != null && i < l.Count;
                donde[i].text = hay ? l[i].Nombre + (l[i].ClientId == Nucleo.Lobby.Yo.ClientId ? " (vos)" : "") + (l[i].Duenio ? "  ·  DUEÑO" : "") : l == null ? "" : "Lugar libre";
                donde[i].color = !hay ? new Color(1f, 1f, 1f, 0.35f) : l[i].Duenio ? Estilo.Ambar : Color.white;
            }
        }

        void Update() => Paso(Time.unscaledDeltaTime);

        public void Paso(float dt)
        {
            tiempo += dt;
            if (cargando) return;
            if (!Application.isPlaying) Nucleo.Paso(dt);   // en Play lo mueve ServicioDeLobby
            else
            {
                if (Atras.Primero == gameObject && Atras.Pedido(gameObject)) { UnPasoAtras(); return; }
                var lienzo = PiezasDeMenu.Lienzo(raiz);
                if ((lienzo - dispuesto).sqrMagnitude > 1f) Disponer(lienzo);
                // Fundido entre vistas: la que entra sube un poco mientras aparece.
                for (int i = 0; i < vistas.Length; i++)
                {
                    var v = vistas[i];
                    if (!v.gameObject.activeSelf) continue;
                    bool es = i == (int)Actual;
                    v.alpha = Mathf.MoveTowards(v.alpha, es ? 1f : 0f, dt / Transiciones.Duracion);
                    ((RectTransform)v.transform).anchoredPosition = new Vector2(0f, es ? (1f - v.alpha) * -18f : 0f);
                    if (!es && v.alpha <= 0f) v.gameObject.SetActive(false);
                }
                if (empezar.interactable && Actual == Vista.Creador) empezar.transform.localScale = Vector3.one * (1f + 0.015f * Mathf.Sin(tiempo * 3.5f));
            }
            if (cargando) return;
            if (avisoHasta > 0f && tiempo > avisoHasta) { aviso.text = ""; avisoHasta = 0f; }
            if ((relojDeTextos += dt) >= 0.25f) { relojDeTextos = 0f; Refrescar(); }
        }
    }
}
