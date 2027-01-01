using System;
using System.Collections.Generic;
using SP.Combat;
using SP.Efectos;
using SP.Presentation;
using SP.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace SP.Dominio
{
    // DOMINIO (7.H): barra con las 5 banderas, puntajes, reloj, creditos e ingreso, mando, tienda, resultado y banderas en el
    // minimapa. Se arma por codigo sobre un canvas propio a 960x540 (escala Expand: entra entero en cualquier pantalla) y
    // lee el Marcador y la Economia cada 0,2 s.
    // Como se nombran los cinco puntos en botones, frases y minimapa. Otro modo sobre la misma tienda pone los suyos.
    public sealed class RotulosDePuntos
    {
        public string[] Boton, Frase, Mini;
        public static readonly RotulosDePuntos DeDominio = new RotulosDePuntos
        {
            Boton = new[] { "A", "B", "C", "D", "E" },
            Frase = new[] { "LA BANDERA A", "LA BANDERA B", "LA BANDERA C", "LA BANDERA D", "LA BANDERA E" },
            Mini = new[] { "A", "B", "C", "D", "E" },
        };
    }

    public partial class DominioHud : MonoBehaviour
    {
        public static readonly Vector2 Referencia = new Vector2(960f, 540f);
        public const float SegundosDeRefresco = 0.2f;
        public const int FilasDeTienda = 8;
        const float SegundosDeAviso = 3f, SegundosDeAyuda = 20f, SegundosEntreAlarmas = 8f;
        readonly float[] proximaAlarma = new float[ReglasDeDominio.CantidadDeBanderas];
        bool parpadeo;


        static readonly Color Fondo = UiKit.Placa;
        static readonly Color Boton = new Color(0.14f, 0.18f, 0.22f, 0.92f);
        static readonly Color Elegido = new Color(0.42f, 0.33f, 0.12f, 0.95f);
        static readonly Color Apagado = new Color(0.55f, 0.55f, 0.55f);

        sealed class Ficha
        {
            public Image Fondo, Relleno;
            public Text Letra;
            public Image Mini;
            public RectTransform Marca;   // forma por duenio (cuadrado propio, rombo enemigo): no depende solo del color
        }

        sealed class Articulo
        {
            public TipoDeCompra Tipo;
            public Image Fondo;
            public Text Texto, Precio, Motivo;
        }

        public static DominioHud Activo { get; private set; }
        public bool TiendaAbierta => tiendaPanel != null && tiendaPanel.gameObject.activeSelf;
        public SelectorDeTienda Selector { get; private set; }
        public int Destino => Selector != null ? Selector.Destino : -1;   // bandera a la que van las compras; -1: siguen al jugador
        public bool Jugando => marcador != null && marcador.Fase != FaseDePartida.Terminada;
        public RectTransform Raiz { get; private set; }
        public RectTransform BarraDelMarcador { get; private set; }
        public SfxKind? UltimoSonido { get; private set; }
        public string TextoCreditos => creditos != null ? creditos.text : "";
        public string TextoAviso => aviso != null ? aviso.text : "";
        public string TextoObjetivo => objetivoTexto != null ? objetivoTexto.text : "";
        DominioDirector director;
        public string TextoPuntos(TeamId bando) => bando == this.bando ? puntosPropios.text : puntosRivales.text;
        public Color ColorDeBandera(int i) => fichas[i].Fondo.color;
        public bool ResultadoVisible => resultado != null && resultado.gameObject.activeSelf;

        TeamId bando;
        Marcador marcador;
        Economia economia;
        Vector3[] banderas;
        ITiendaDeDominio tienda;
        MandoDeDominio mando;

        Font fuente;
        Text puntosPropios, puntosRivales, reloj, creditos, aviso, objetivoTexto, resultadoTexto, destinoTexto, detalleTexto, familiaTexto, cupoTexto;
        RectTransform tiendaPanel, resultado;
        Canvas lienzo;
        readonly Ficha[] fichas = new Ficha[ReglasDeDominio.CantidadDeBanderas];
        readonly List<Articulo> articulos = new List<Articulo>();
        readonly List<Image> destinos = new List<Image>();   // [0] conmigo, [1..] banderas
        readonly List<Image> pestanas = new List<Image>();
        float hastaRefrescar, restoDeAviso;

        public RotulosDePuntos Rotulos = RotulosDePuntos.DeDominio;   // se asigna antes de Configurar
        public Func<int, TeamId?> DuenoEnMinimapa;                       // null = el del tablero

        public void Configurar(TeamId bando, Marcador marcador, Economia economia, Vector3[] posicionesDeBanderas,
            ITiendaDeDominio tienda, MandoDeDominio mando)
        {
            Soltar();
            Activo = this;
            this.bando = bando;
            this.marcador = marcador;
            this.economia = economia;
            banderas = posicionesDeBanderas;
            this.tienda = tienda;
            this.mando = mando;
            director = GetComponent<DominioDirector>();
            if (director != null && Application.isPlaying && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                SP.Operacion.GuiaDeObjetivo.Asegurar();
            fuente = FuentesBelicas.Para(0);
            Selector = new SelectorDeTienda(bando, i => marcador.Banderas[i].Dueno == bando);
            Armar();
            if (Application.isPlaying && GetComponent<EntradaDeTienda>() == null) gameObject.AddComponent<EntradaDeTienda>();
            marcador.Capturada += AlCapturar;
            marcador.Neutralizada += AlNeutralizar;
            marcador.Terminada += AlTerminar;
            economia.IngresoCobrado += AlCobrar;
            if (mando != null) { mando.Aviso += Avisar; mando.Comprado += AlComprar; }
            Refrescar();
            if (Application.isPlaying)
            {
                Avisar(mando != null && mando.Autonomas
                    ? SP.Tutorial.TextosTactiles.De("TU TROPA ACTÚA SOLA  ·  MANTENÉ [Q] SOBRE UNA UNIDAD: TE SIGUE  ·  [Ñ] COMPRAR")
                    : "META " + marcador.Meta + SP.Tutorial.TextosTactiles.De(" PUNTOS  ·  [Ñ] COMPRAR  ·  F5-F8 / F11: MANDAR A UNA BANDERA"));
                restoDeAviso = SegundosDeAyuda;
            }
        }

        void Soltar()
        {
            if (marcador != null)
            {
                marcador.Capturada -= AlCapturar;
                marcador.Neutralizada -= AlNeutralizar;
                marcador.Terminada -= AlTerminar;
            }
            if (economia != null) economia.IngresoCobrado -= AlCobrar;
            if (mando != null) { mando.Aviso -= Avisar; mando.Comprado -= AlComprar; }
            if (Raiz != null) Destruir(Raiz.gameObject);
            foreach (var f in fichas)
                if (f != null && f.Mini != null) Destruir(f.Mini.gameObject);
            rotulos.Clear();
            porRondaTexto = conductasTexto = null;
            articulos.Clear();
            marcador = null;
        }

        void OnDestroy()
        {
            Soltar();
            if (Activo == this) Activo = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Activo = null;

        static void Destruir(UnityEngine.Object o)
        {
            if (Application.isPlaying) Destroy(o);
            else DestroyImmediate(o);
        }

        // ------------------------------------------------------------ avisos y sonido
        void Sonar(SfxKind kind, float volumen)
        {
            UltimoSonido = kind;
            if (Application.isPlaying) SP.Mensajeria.Suena.Tono2D(GenericSfx.Get(kind), volumen, 1f, "Dominio");
        }

        public void Avisar(string texto)
        {
            if (aviso == null) return;
            SP.Sonido.Voz.Dialogo.Decir(texto);
            aviso.text = texto;
            restoDeAviso = SegundosDeAviso;
        }

        void AlCapturar(EstadoDeBandera b, TeamId quien)
        {
            bool propia = quien == bando;
            Avisar("BANDERA " + ReglasDeDominio.Letra(b.Id) + (propia ? " CAPTURADA" : " TOMADA POR EL ENEMIGO"));
            Sonar(propia ? SfxKind.BanderaCapturada : SfxKind.BanderaPerdida, 0.8f);
        }

        void AlNeutralizar(EstadoDeBandera b, TeamId quien)
        {
            if (quien == bando) return;
            Avisar("BANDERA " + ReglasDeDominio.Letra(b.Id) + " PERDIDA");
            Sonar(SfxKind.BanderaPerdida, 0.8f);
        }

        void AlCobrar(TeamId quien, int monto)
        {
            if (quien == bando) Sonar(SfxKind.IngresoDeCreditos, 0.25f);
        }

        void AlComprar(TipoDeCompra tipo, ResultadoDeCompra r)
        {
            bool ok = r == ResultadoDeCompra.Ok;
            Avisar(ok ? CatalogoDeUnidades.Item(tipo).Nombre + " EN CAMINO" : Motivo(r));
            Sonar(ok ? SfxKind.CompraHecha : SfxKind.CompraRechazada, 0.7f);
            Refrescar();
        }

        public static string Motivo(ResultadoDeCompra r)
        {
            switch (r)
            {
                case ResultadoDeCompra.SinCreditos: return "CREDITOS INSUFICIENTES";
                case ResultadoDeCompra.TopeDeSoldados: return "TOPE DE SOLDADOS";
                case ResultadoDeCompra.TopeDeVehiculos: return "TOPE DE VEHICULOS";
                case ResultadoDeCompra.TopeDelTipo: return "TOPE DE ESE TIPO";
                case ResultadoDeCompra.SinBanderaPropia: return "NECESITÁS UNA BANDERA";
                default: return "NO DISPONIBLE";
            }
        }

        public static string QueHace(TipoDeCompra tipo) => CatalogoDeUnidades.QueHace(tipo);

        // Lo que se lee en la fila de un articulo que no se puede comprar: que falta para poder.
        public static string PorQueNo(ResultadoDeCompra r, ItemDeCompra item, int creditosDisponibles, int banderasPropias)
        {
            switch (r)
            {
                case ResultadoDeCompra.SinCreditos: return "FALTAN " + (item.Costo - creditosDisponibles) + " CREDITOS";
                case ResultadoDeCompra.TopeDeSoldados: return "TROPA " + CatalogoDeUnidades.TopeDeSoldadosCon(banderasPropias) + "/" + CatalogoDeUnidades.TopeDeSoldadosCon(banderasPropias) + ": MAS BANDERAS";
                case ResultadoDeCompra.TopeDeVehiculos: return "VEHICULOS AL TOPE: MAS BANDERAS";
                case ResultadoDeCompra.TopeDelTipo: return "YA TENÉS " + item.MaximoSimultaneo + " DE " + item.MaximoSimultaneo;
                case ResultadoDeCompra.SinBanderaPropia: return "CAPTURÁ UNA BANDERA";
                default: return Motivo(r);
            }
        }

        void AlTerminar(TeamId ganador, MotivoDeFin motivo)
        {
            bool gane = ganador == bando;
            var rival = ReglasDeDominio.Rival(bando);
            string porQue = motivo == MotivoDeFin.Meta ? "META DE PUNTOS" : motivo == MotivoDeFin.Tiempo ? "FIN DEL TIEMPO"
                : motivo == MotivoDeFin.DominioTotal ? "DOMINIO TOTAL" : "MUERTE SUBITA";
            tiendaPanel.gameObject.SetActive(false);
            SP.UI.Transiciones.Entrar(resultado.gameObject);   // fase 3: fundido (el sonido va unas lineas abajo)
            resultadoTexto.text = "<size=48>" + (gane ? "VICTORIA" : "DERROTA") + "</size>\n<size=20><color=#bdc9de>" + porQue + "</color></size>\nVOS " + marcador.Puntos(bando) + "   -   " + marcador.Puntos(rival) + " ENEMIGO"
                + (DominioDirector.MedirFin(gane, marcador.Puntos(bando), motivo) ? "\n<size=20>" + SP.Metricas.Partida.TextoDeRecord + "</size>" : "");
            resultadoTexto.color = gane ? PaletaDeCampo.Aliado : PaletaDeCampo.Enemigo;
            Sonar(gane ? SfxKind.VictoriaDominio : SfxKind.BanderaPerdida, 0.9f);
            Refrescar();
        }

        // ------------------------------------------------------------ entrada
        void Update()
        {
            if (marcador == null) return;
            if (lienzo == null && Raiz != null) lienzo = Raiz.GetComponentInParent<Canvas>();
            SP.UI.Modos.EstiloDeModo.ApartarHud(lienzo);
            Tick(Time.unscaledDeltaTime);
        }

        void LateUpdate()
        {
            if (marcador != null) { ActualizarMinimapa(); ActualizarEtiquetas(); }
        }

        public void MoverCursor(int paso) { Selector.Mover(paso); Refrescar(); }

        public void ElegirSeccion(SeccionDeTienda seccion, int paso = 0)
        {
            Selector.ElegirSeccion(seccion);
            if (paso != 0) Selector.PasarSeccion(paso);
            Refrescar();
        }

        public void PasarFamilia(int paso) { Selector.PasarFamilia(paso); Refrescar(); }

        public void PasarDestino(int paso)
        {
            int n = banderas.Length + 1;   // -1 (conmigo) y los puntos
            FijarDestino((Destino + 1 + paso + n) % n - 1);
        }

        public void AbrirTienda(bool abrir)
        {
            if (tiendaPanel == null || (abrir && marcador.Fase == FaseDePartida.Terminada)) return;
            tiendaPanel.gameObject.SetActive(abrir);
            Refrescar();
        }

        public void FijarDestino(int bandera)
        {
            Selector.ElegirDestino(bandera);
            Refrescar();
        }

        public void TocarBandera(int bandera)
        {
            if (TiendaAbierta) FijarDestino(bandera);
            else mando?.TodosABandera(bandera);
        }

        public void Comprar(TipoDeCompra tipo) => mando?.ComprarYEnviar(tipo, Destino);

        void TocarGrupo(int grupo)
        {
            if (mando == null) return;
            if (SP.Player.KeyBindings.ModificadorTactico) mando.GuardarSeleccion(grupo);
            else mando.SeleccionarGrupo(grupo);
        }

        // ------------------------------------------------------------ estado
        public void Tick(float dt)
        {
            if (marcador == null) return;
            if (restoDeAviso > 0f && (restoDeAviso -= dt) <= 0f) aviso.text = "";
            hastaRefrescar -= dt;
            if (hastaRefrescar > 0f) return;
            hastaRefrescar = SegundosDeRefresco;
            Refrescar();
        }

        static Color ColorDe(TeamId? dueno, TeamId propio)
            => dueno == null ? new Color(0.3f, 0.3f, 0.32f, 0.95f) : dueno == propio ? PaletaDeCampo.Aliado : PaletaDeCampo.Enemigo;

        static void Poner(Text t, string s)
        {
            if (t.text != s) t.text = s;
        }

        public void Refrescar()
        {
            if (marcador == null || Raiz == null) return;
            var rival = ReglasDeDominio.Rival(bando);
            Poner(puntosPropios, marcador.Puntos(bando) + " / " + marcador.Meta + "\n" + (marcador.Reagrupando(bando) ? "REAGRUPANDO  +" : "VOS  +") + marcador.PuntosPorSegundo(bando).ToString("0.#") + "/S");
            Poner(puntosRivales, marcador.Puntos(rival) + " / " + marcador.Meta + "\n" + (marcador.Reagrupando(rival) ? "REAGRUPANDO  +" : "ENEMIGO  +") + marcador.PuntosPorSegundo(rival).ToString("0.#") + "/S");
            int seg = Mathf.CeilToInt(marcador.Restante);
            float propio = marcador.SegundosDeDominio(bando), ajeno = marcador.SegundosDeDominio(rival);
            if (propio > 0f || ajeno > 0f)
            {
                Poner(reloj, "DOMINIO " + Mathf.CeilToInt(marcador.SegundosParaDominioTotal - Mathf.Max(propio, ajeno)) + " S");
                reloj.color = propio > 0f ? PaletaDeCampo.Aliado : PaletaDeCampo.Enemigo;
            }
            else
            {
                Poner(reloj, marcador.Fase == FaseDePartida.MuerteSubita ? "MUERTE SUBITA" : (seg / 60).ToString("00") + ":" + (seg % 60).ToString("00"));
                reloj.color = Color.white;
            }
            Poner(creditos, "CREDITOS " + economia.Creditos(bando) + "   +" + Mathf.RoundToInt(economia.IngresoPorCiclo(bando)) + " CADA " + (int)Economia.SegundosPorIngreso + " S");

            Poner(objetivoTexto, LineaDeObjetivo());

            parpadeo = !parpadeo;
            for (int i = 0; i < fichas.Length; i++)
            {
                var b = marcador.Banderas[i];
                var f = fichas[i];
                bool atacada = marcador.Fase != FaseDePartida.Terminada && DominioDirector.BajoAtaque(b, bando);
                if (atacada && Time.unscaledTime >= proximaAlarma[i])
                {
                    proximaAlarma[i] = Time.unscaledTime + SegundosEntreAlarmas;
                    Avisar("BANDERA " + ReglasDeDominio.Letra(i) + " BAJO ATAQUE");
                    Sonar(SfxKind.BanderaPerdida, 0.6f);
                }
                f.Fondo.color = ColorDe(atacada && parpadeo ? rival : b.Dueno, bando);
                var quien = b.Tomando ?? b.Aspirante;
                float p = b.Dueno.HasValue ? 1f - b.Progreso / ReglasDeDominio.ProgresoMaximo : b.Progreso / ReglasDeDominio.ProgresoMaximo;
                f.Relleno.rectTransform.sizeDelta = new Vector2(48f * Mathf.Clamp01(p), 6f);
                f.Relleno.color = quien.HasValue ? ColorDe(quien, bando) : PaletaDeCampo.Objetivo;
                Poner(f.Letra, ReglasDeDominio.Letra(i) + (b.Disputada ? " !" : b.Valor > 1 ? " x" + b.Valor : ""));
                f.Marca.gameObject.SetActive(b.Dueno.HasValue);
                f.Marca.localEulerAngles = new Vector3(0f, 0f, b.Dueno.HasValue && b.Dueno.Value != bando ? 45f : 0f);
                f.Letra.color = b.Disputada || Destino == i && TiendaAbierta ? PaletaDeCampo.Objetivo : Color.white;
            }

            RefrescarRefuerzos();
            if (!TiendaAbierta) return;
            Poner(destinoTexto, Destino >= 0 ? "LOS REFUERZOS VAN A " + Rotulos.Frase[Destino]
                : mando != null && mando.Autonomas ? "LOS REFUERZOS ACTÚAN SOLOS" : "LOS REFUERZOS VAN: CONMIGO");
            Selector.Actualizar();
            Poner(familiaTexto, Selector.Seccion == SeccionDeTienda.Tropa ? "TROPA " + OfertaDeReclutamiento.NombresDeFamilia[(int)Selector.Familia] : "RECLUTAR");
            Poner(detalleTexto, QueHace(Selector.Elegido));
            for (int i = 0; i < pestanas.Count; i++) pestanas[i].color = i == (int)Selector.Seccion ? UiKit.Primario : Boton;
            if (tienda != null)
            {
                var tropa = tienda.Contar(bando, TipoDeCompra.Fusilero);
                int mias = marcador.BanderasDe(bando);
                Poner(cupoTexto, "TROPA " + tropa.Soldados + "/" + (CatalogoDeUnidades.TopeDeSoldadosCon(mias) + tropa.TopeExtraDeSoldados)
                    + "   VEH. " + tropa.Vehiculos + "/" + (CatalogoDeUnidades.TopeDeVehiculosCon(mias) + tropa.TopeExtraDeVehiculos));
            }
            for (int i = 0; i < destinos.Count; i++)
                destinos[i].color = i == Destino + 1 ? UiKit.Primario : Boton;
            for (int i = 0; i < articulos.Count; i++)
            {
                var a = articulos[i];
                bool hay = i < Selector.Lista.Count;
                if (a.Fondo.gameObject.activeSelf != hay) a.Fondo.gameObject.SetActive(hay);
                if (!hay) continue;
                a.Tipo = Selector.Lista[i];
                var item = CatalogoDeUnidades.Item(a.Tipo);
                bool recomendado = OfertaDeReclutamiento.Recomendado(a.Tipo, Selector.Clase);
                Poner(a.Texto, item.Nombre);
                Poner(a.Precio, item.Costo.ToString());
                var estado = tienda == null ? ResultadoDeCompra.Ok : CatalogoDeUnidades.Validar(a.Tipo, bando, economia.Creditos(bando), tienda.Contar(bando, a.Tipo), marcador.BanderasDe(bando));
                bool ok = estado == ResultadoDeCompra.Ok;
                a.Fondo.color = i == Selector.Cursor ? Elegido : ok ? UiKit.Fila : UiKit.FilaApagada;
                a.Texto.color = ok ? Color.white : UiKit.TextoSuave;
                a.Precio.color = ok ? UiKit.Dorado : UiKit.TextoSuave;
                Poner(a.Motivo, ok ? (recomendado ? "RECOMENDADO" : "DISPONIBLE") : PorQueNo(estado, item, economia.Creditos(bando), marcador.BanderasDeCupo(bando)));
                a.Motivo.color = !ok ? UiKit.Falta : recomendado ? UiKit.Dorado : UiKit.Exito;
            }
        }

        // "TOMÁ/DEFENDÉ LA BANDERA X · 120 m", desde el soldado manejado.
        string LineaDeObjetivo()
        {
            if (director == null || director.Terminado || marcador.Fase == FaseDePartida.Terminada || string.IsNullOrEmpty(director.TextoObjetivo)) return "";
            var drv = SP.Player.PlayerInputDriver.Activo;
            var yo = drv != null && drv.Brain != null ? drv.Brain.Current : null;
            if (yo == null) return director.TextoObjetivo;
            var d = director.PuntoObjetivo() - yo.transform.position;
            d.y = 0f;
            return director.TextoObjetivo + "  ·  " + Mathf.RoundToInt(d.magnitude) + " m";
        }

        void ActualizarMinimapa()
        {
            var mapa = MinimapFollow.Activo;
            var rect = mapa != null ? mapa.MinimapRect : null;
            var camara = mapa != null ? mapa.MinimapCamera : null;
            if (rect == null || camara == null) return;
            var centro = camara.transform.position;
            for (int i = 0; i < fichas.Length && i < banderas.Length; i++)
            {
                var f = fichas[i];
                if (f.Mini == null)
                {
                    f.Mini = Imagen(rect, "Bandera" + ReglasDeDominio.Letra(i), Color.white, false);
                    f.Mini.rectTransform.sizeDelta = new Vector2(12f, 12f);
                    var letra = Texto(f.Mini.rectTransform, Rotulos.Mini[i], 10, Vector2.one * 0.5f, Vector2.zero, new Vector2(12f, 12f));
                    letra.color = Color.black;
                }
                // Fuera del encuadre: se trae hacia el centro hasta que entre (queda en el borde, en su direccion).
                Vector2 local = Vector2.zero;
                bool hay = false;
                for (float k = 1f; k > 0.05f && !hay; k -= 0.05f)
                    hay = mapa.TryWorldToMinimapPoint(centro + (banderas[i] - centro) * k, out local);
                f.Mini.enabled = hay;
                f.Mini.rectTransform.localPosition = local;
                var duenio = DuenoEnMinimapa != null ? DuenoEnMinimapa(i) : marcador.Banderas[i].Dueno;
                f.Mini.color = duenio.HasValue ? ColorDe(duenio, bando) : Color.white;
            }
        }

        // ------------------------------------------------------------ armado
        void Armar()
        {
            var go = new GameObject("SP_DominioHud", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 57;
            var escala = go.GetComponent<CanvasScaler>();
            SP.Core.EscalaDeUi.Aplicar(escala, Referencia);
            Raiz = (RectTransform)go.transform;
            if (Application.isPlaying && EventSystem.current == null) new GameObject("EventSystem_Dominio", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var barra = BarraDelMarcador = Panel(Raiz, "Barra", new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(560f, 76f));
            var arriba = new Vector2(0.5f, 1f);
            puntosPropios = Texto(barra, "", 17, arriba, new Vector2(-212f, -8f), new Vector2(130f, 54f));
            puntosPropios.color = PaletaDeCampo.Aliado;
            puntosRivales = Texto(barra, "", 17, arriba, new Vector2(212f, -8f), new Vector2(130f, 54f));
            puntosRivales.color = PaletaDeCampo.Enemigo;
            for (int i = 0; i < fichas.Length; i++)
            {
                int cual = i;
                var f = fichas[i] = new Ficha();
                f.Fondo = BotonDe(barra, "Bandera" + i, arriba, new Vector2((i - 2) * 56f, -6f), new Vector2(48f, 40f), () => TocarBandera(cual));
                UiKit.Redondear(f.Fondo);
                f.Letra = Texto(f.Fondo.rectTransform, "", 22, Vector2.one * 0.5f, new Vector2(0f, -1f), new Vector2(46f, 26f));
                f.Letra.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.9f);
                var marca = Imagen(f.Fondo.rectTransform, "Marca", Color.white, false);
                f.Marca = marca.rectTransform;
                Ubicar(f.Marca, new Vector2(0.5f, 1f), new Vector2(0f, -5f), new Vector2(8f, 8f), new Vector2(0.5f, 0.5f));   // dentro de la ficha (COH-DOM-18)
                var tecla = Texto(f.Fondo.rectTransform, SP.Core.EscalaDeUi.Tactil ? "" : TeclaDeBandera(i), 9, new Vector2(0f, 1f), new Vector2(1f, -1f), new Vector2(18f, 11f));
                tecla.alignment = TextAnchor.UpperLeft;
                f.Relleno = Imagen(f.Fondo.rectTransform, "Progreso", PaletaDeCampo.Objetivo, false);
                Ubicar(f.Relleno.rectTransform, Vector2.zero, Vector2.zero, new Vector2(0f, 6f), Vector2.zero);
            }
            reloj = Texto(barra, "", 20, arriba, new Vector2(0f, -49f), new Vector2(220f, 24f));

            var caja = Panel(Raiz, "Creditos", new Vector2(0.5f, 1f), new Vector2(0f, -84f), new Vector2(380f, 28f));
            UiKit.Redondear(caja.GetComponent<Image>());
            creditos = Texto(caja, "", 19, Vector2.one * 0.5f, Vector2.zero, new Vector2(372f, 26f));
            creditos.color = PaletaDeCampo.Objetivo;
            var linea = Panel(Raiz, "Aviso", new Vector2(0.5f, 1f), new Vector2(0f, -116f), new Vector2(760f, 28f));
            linea.GetComponent<Image>().color = Color.clear;
            aviso = Texto(linea, "", 21, Vector2.one * 0.5f, Vector2.zero, new Vector2(756f, 28f));
            aviso.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.9f);
            restoDeAviso = 0f;
            var guia = Panel(Raiz, "Objetivo", new Vector2(0.5f, 1f), new Vector2(0f, -144f), new Vector2(420f, 24f));
            guia.GetComponent<Image>().color = Color.clear;
            objetivoTexto = Texto(guia, "", 17, Vector2.one * 0.5f, Vector2.zero, new Vector2(416f, 24f));
            objetivoTexto.color = PaletaDeCampo.Objetivo;
            objetivoTexto.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.9f);

            if (mando != null && mando.Autonomas) ArmarRefuerzos();
            else ArmarOrdenes(arriba);

            ArmarResultado();
            ArmarTienda();
        }

        void ArmarOrdenes(Vector2 arriba)
        {
            var ordenes = Panel(Raiz, "Mando", new Vector2(0f, 0.5f), new Vector2(8f, 0f), new Vector2(178f, 196f));
            UiKit.Redondear(ordenes.GetComponent<Image>()); SP.Tutorial.TextosTactiles.UbicarMando(ordenes);
            Texto(ordenes, "ORDENES", 14, arriba, new Vector2(0f, -4f), new Vector2(170f, 18f)).color = UiKit.TextoSuave;
            FondoDe(BotonConTexto(ordenes, SP.Tutorial.TextosTactiles.De("TIENDA  [Ñ]"), arriba, new Vector2(0f, -26f), new Vector2(166f, 36f), () => AbrirTienda(!TiendaAbierta))).color = UiKit.Primario;
            BotonConTexto(ordenes, SP.Tutorial.TextosTactiles.De("CONMIGO  [INSERT]"), arriba, new Vector2(0f, -68f), new Vector2(166f, 30f), () => mando?.TodosConmigo());
            BotonConTexto(ordenes, SP.Tutorial.TextosTactiles.De("DEFENDER  [INICIO]"), arriba, new Vector2(0f, -102f), new Vector2(166f, 30f), () => mando?.DefenderAqui());
            for (int i = 0; i < MandoDeDominio.Grupos; i++)
            {
                int grupo = i + 1;
                BotonConTexto(ordenes, "G" + grupo, arriba, new Vector2((i - 1.5f) * 42f, -138f), new Vector2(39f, 32f), () => TocarGrupo(grupo));
            }
            Texto(ordenes, SP.Tutorial.TextosTactiles.De("GRUPOS: TECLADO NUM. 1-4"), 10, arriba, new Vector2(0f, -174f), new Vector2(170f, 16f)).color = UiKit.TextoSuave;
        }

        void ArmarResultado()
        {
            resultado = Panel(Raiz, "Resultado", Vector2.one * 0.5f, Vector2.zero, new Vector2(560f, 200f));
            resultado.GetComponent<Image>().color = new Color(UiKit.Placa.r, UiKit.Placa.g, UiKit.Placa.b, 0.97f);
            UiKit.Redondear(resultado.GetComponent<Image>());
            resultadoTexto = Texto(resultado, "", 30, Vector2.one * 0.5f, Vector2.zero, new Vector2(540f, 184f));
            resultadoTexto.supportRichText = true;
            resultado.gameObject.SetActive(false);
        }

        void ArmarTienda()
        {
            tiendaPanel = Panel(Raiz, "Tienda", Vector2.one * 0.5f, new Vector2(0f, -48f), new Vector2(600f, 368f));
            tiendaPanel.localScale = new Vector3(0.92f, 0.92f, 1f);   // no pisa la escuadra ni el panel del arma
            UiKit.Redondear(tiendaPanel.GetComponent<Image>());
            var arriba = new Vector2(0.5f, 1f);
            // El titulo es la pagina de tropa que se esta viendo; las flechas pasan de familia.
            familiaTexto = Texto(tiendaPanel, "", 22, arriba, new Vector2(0f, -8f), new Vector2(228f, 28f));
            familiaTexto.color = PaletaDeCampo.Objetivo;
            BotonConTexto(tiendaPanel, "<", arriba, new Vector2(-124f, -8f), new Vector2(24f, 28f), () => PasarFamilia(-1));
            BotonConTexto(tiendaPanel, ">", arriba, new Vector2(124f, -8f), new Vector2(24f, 28f), () => PasarFamilia(1));
            destinoTexto = Texto(tiendaPanel, "", 16, arriba, new Vector2(0f, -40f), new Vector2(560f, 20f));
            destinos.Clear();
            destinos.Add(FondoDe(BotonConTexto(tiendaPanel, mando != null && mando.Autonomas ? "SOLOS" : "CONMIGO", arriba, new Vector2(-170f, -64f), new Vector2(130f, 30f), () => FijarDestino(-1))));
            for (int i = 0; i < ReglasDeDominio.CantidadDeBanderas; i++)
            {
                int cual = i;
                destinos.Add(FondoDe(BotonConTexto(tiendaPanel, Rotulos.Boton[i], arriba, new Vector2(-64f + i * 66f, -64f), new Vector2(60f, 30f), () => FijarDestino(cual))));
            }
            FondoDe(BotonConTexto(tiendaPanel, "X", new Vector2(1f, 1f), new Vector2(-8f, -8f), new Vector2(36f, 32f), () => AbrirTienda(false))).color = UiKit.Neutro;
            pestanas.Clear();
            foreach (var seccion in OfertaDeReclutamiento.Secciones)
            {
                var cual = seccion;
                pestanas.Add(FondoDe(BotonConTexto(tiendaPanel, OfertaDeReclutamiento.Nombres[(int)seccion], arriba,
                    new Vector2(((int)seccion - 1.5f) * 144f, -100f), new Vector2(138f, 28f), () => ElegirSeccion(cual))));
            }
            articulos.Clear();
            for (int n = 0; n < FilasDeTienda; n++)
            {
                var a = new Articulo();
                a.Fondo = BotonDe(tiendaPanel, "Articulo" + n, arriba, new Vector2(n % 2 == 0 ? -146f : 146f, -134f - 44f * (n / 2)),
                    new Vector2(284f, 40f), () => Comprar(a.Tipo));
                UiKit.Redondear(a.Fondo);
                var fila = a.Fondo.rectTransform;
                a.Texto = Texto(fila, "", 17, new Vector2(0f, 0.5f), new Vector2(10f, 7f), new Vector2(200f, 20f));
                a.Precio = Texto(fila, "", 20, new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(60f, 28f));
                a.Motivo = Texto(fila, "", 13, new Vector2(0f, 0.5f), new Vector2(10f, -11f), new Vector2(200f, 16f));
                a.Texto.alignment = a.Motivo.alignment = TextAnchor.MiddleLeft;
                a.Precio.alignment = TextAnchor.MiddleRight;
                articulos.Add(a);
            }
            detalleTexto = Texto(tiendaPanel, "", 15, arriba, new Vector2(0f, -322f), new Vector2(570f, 18f));
            cupoTexto = Texto(tiendaPanel, "", 15, new Vector2(0f, 1f), new Vector2(14f, -12f), new Vector2(150f, 22f));
            cupoTexto.alignment = TextAnchor.MiddleLeft; cupoTexto.color = UiKit.TextoSuave;
            Texto(tiendaPanel, SP.Tutorial.TextosTactiles.De("FLECHAS: ELEGIR Y ENVIAR    , .: FAMILIA    RE PAG / AV PAG: SECCION    ENTER: COMPRAR    Ñ: CERRAR"), 14, arriba, new Vector2(0f, -344f), new Vector2(560f, 18f)).color = Apagado;
            tiendaPanel.gameObject.SetActive(false);
        }

        string TeclaDeBandera(int i)
        {
            var teclas = mando != null ? mando.TeclasDeBandera : null;
            return teclas != null && i < teclas.Length && !SP.Player.PerfilesEnPantalla.EsTactil ? teclas[i].ToString() : "";
        }

        static void Ubicar(RectTransform rt, Vector2 ancla, Vector2 posicion, Vector2 tamano, Vector2 pivote)
        {
            rt.anchorMin = rt.anchorMax = ancla;
            rt.pivot = pivote;
            rt.anchoredPosition = posicion;
            rt.sizeDelta = tamano;
        }

        static Image Imagen(RectTransform padre, string nombre, Color color, bool clicable)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = clicable;
            return img;
        }

        // El pivote es el mismo punto que el ancla: la posicion se mide desde ese borde o esquina.
        static RectTransform Panel(RectTransform padre, string nombre, Vector2 ancla, Vector2 posicion, Vector2 tamano)
        {
            var img = Imagen(padre, nombre, Fondo, false);
            Ubicar(img.rectTransform, ancla, posicion, tamano, ancla);
            return img.rectTransform;
        }

        static Image BotonDe(RectTransform padre, string nombre, Vector2 ancla, Vector2 posicion, Vector2 tamano, Action alTocar)
        {
            var img = Imagen(padre, nombre, Boton, true);
            Ubicar(img.rectTransform, ancla, posicion, tamano, ancla);
            var b = img.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.navigation = new Navigation { mode = Navigation.Mode.None };   // Enter y flechas son de la tienda, no del boton
            b.onClick.AddListener(() => alTocar());
            return img;
        }

        Text BotonConTexto(RectTransform padre, string texto, Vector2 ancla, Vector2 posicion, Vector2 tamano, Action alTocar)
        {
            var img = BotonDe(padre, texto, ancla, posicion, tamano, alTocar);
            UiKit.Redondear(img);
            return Texto(img.rectTransform, texto, 16, Vector2.one * 0.5f, Vector2.zero, tamano - new Vector2(4f, 2f));
        }

        static Image FondoDe(Text textoDeBoton) => textoDeBoton.transform.parent.GetComponent<Image>();

        Text Texto(RectTransform padre, string texto, int cuerpo, Vector2 ancla, Vector2 posicion, Vector2 tamano)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            Ubicar((RectTransform)go.transform, ancla, posicion, tamano, ancla);
            var t = go.GetComponent<Text>();
            t.font = fuente;
            t.fontSize = cuerpo;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 8;
            t.resizeTextMaxSize = cuerpo;
            t.raycastTarget = false;
            t.color = Color.white;
            t.text = texto;
            TextoSoloMision.Permitir(t);
            return t;
        }
    }
}
