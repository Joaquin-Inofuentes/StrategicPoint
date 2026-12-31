using System.Collections.Generic;
using SP.Galerias;
using SP.Presentation;
using SP.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SP.Sonido
{
    // sub37: GALERIAS > SONIDOS. Lista cada sonido recreado con sus 10 variantes, marca la elegida y deja cambiarla: la eleccion
    // es un dato (PlayerPrefs de este equipo; la de fabrica esta en Resources/Audio/Propio/indice.txt). 0 = el sonido anterior.
    public sealed class PantallaDeSonidos : MonoBehaviour
    {
        public const string NombreDelPanel = "PanelSonidos";
        public const int FilasPorPagina = 12;
        public const string Aviso = "La variante marcada con * la eligió una medición (sonoridad, pico, espectro y duración). Ninguna persona la escuchó todavía: escuchalas y cambiá la que no te guste.";

        static PantallaDeSonidos actual;
        public static PantallaDeSonidos Actual => actual;
        public static bool Abierta => actual != null && actual.gameObject.activeInHierarchy;
        public static int CerradaEnCuadro { get; private set; } = -1;   // el mismo ESC no cierra tambien GALERIAS

        readonly List<SonidosPropios.Ficha> visibles = new List<SonidosPropios.Ficha>();
        readonly List<string> familias = new List<string>();
        readonly Button[] filas = new Button[FilasPorPagina];
        readonly Text[] textosDeFila = new Text[FilasPorPagina];
        readonly Button[] variantes = new Button[SonidosPropios.Variantes + 1];   // 0 = anterior
        readonly Text[] textosDeVariante = new Text[SonidosPropios.Variantes + 1];
        Text titulo, detalle, pagina, filtro, estado;
        Button abridor, elegir;
        AudioSource fuente;
        int primera, familia = -1;   // -1 = todas
        public SonidosPropios.Ficha Mostrada { get; private set; }
        public int Escuchada { get; private set; } = -1;
        public AudioClip UltimoClip { get; private set; }

        public IReadOnlyList<SonidosPropios.Ficha> Visibles => visibles;
        public IReadOnlyList<Button> BotonesDeVariante => variantes;
        public int Paginas => Mathf.Max(1, (visibles.Count + FilasPorPagina - 1) / FilasPorPagina);
        public string TextoDeFila(int i) => textosDeFila[i].text;
        public string TextoDeVariante(int v) => textosDeVariante[v].text;
        // En el navegador viaja solo la variante elegida de cada sonido (el build entero no entraba en el tope por archivo de la pagina).
        static string SinClip =>
#if UNITY_WEBGL && !UNITY_EDITOR
            "Esa variante no viaja en la versión de navegador: ahí va solo la elegida. Las 10 están en la versión de escritorio.";
#else
            "No hay clip para esa variante";
#endif


        public static PantallaDeSonidos Abrir(Transform raiz, Button abridor = null)
        {
            if (actual == null || actual.transform.parent != raiz)
            {
                var go = new GameObject(NombreDelPanel, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(raiz, false);
                actual = go.AddComponent<PantallaDeSonidos>();
                actual.Armar();
            }
            actual.abridor = abridor;
            actual.gameObject.SetActive(true);
            actual.transform.SetAsLastSibling();
            actual.Filtrar(-1);
            UiKit.Elegir(actual.filas[0]);
            return actual;
        }

        void Armar()
        {
            var rt = (RectTransform)transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 1f);
            foreach (var f in SonidosPropios.Todas) if (!familias.Contains(f.Familia)) familias.Add(f.Familia);
            familias.Sort(System.StringComparer.Ordinal);

            PantallaDeGalerias.Texto(transform, "Titulo", "SONIDOS", 30, new Vector2(0f, 244f), new Vector2(500f, 38f), UiKit.Dorado);
            PantallaDeGalerias.Texto(transform, "Ayuda", "Tocá una variante para escucharla. ELEGIR la deja como sonido del juego en este equipo.  ESC para volver", 13, new Vector2(0f, 218f), new Vector2(900f, 18f), UiKit.TextoSuave);

            for (int i = 0; i < FilasPorPagina; i++)
            {
                int fila = i;
                filas[i] = PantallaDeGalerias.Boton(transform, "Sonido_" + i, new Vector2(-310f, 184f - i * 29f), new Vector2(300f, 26f), UiKit.Fila);
                textosDeFila[i] = PantallaDeGalerias.Texto(filas[i].transform, "Texto", "", 14, Vector2.zero, new Vector2(288f, 22f), Color.white);
                filas[i].onClick.AddListener(() => Mostrar(primera + fila));
            }
            var antes = PantallaDeGalerias.Boton(transform, "PaginaAnterior", new Vector2(-420f, -172f), new Vector2(80f, 30f), UiKit.Neutro);
            PantallaDeGalerias.Texto(antes.transform, "Texto", "<", 20, Vector2.zero, new Vector2(70f, 26f), Color.white);
            antes.onClick.AddListener(() => Pagina(-1));
            var despues = PantallaDeGalerias.Boton(transform, "PaginaSiguiente", new Vector2(-200f, -172f), new Vector2(80f, 30f), UiKit.Neutro);
            PantallaDeGalerias.Texto(despues.transform, "Texto", ">", 20, Vector2.zero, new Vector2(70f, 26f), Color.white);
            despues.onClick.AddListener(() => Pagina(1));
            pagina = PantallaDeGalerias.Texto(transform, "Pagina", "", 14, new Vector2(-310f, -172f), new Vector2(130f, 24f), UiKit.TextoSuave);
            var cambiar = PantallaDeGalerias.Boton(transform, "Familia", new Vector2(-310f, -208f), new Vector2(300f, 30f), UiKit.Neutro);
            filtro = PantallaDeGalerias.Texto(cambiar.transform, "Texto", "", 14, Vector2.zero, new Vector2(288f, 24f), Color.white);
            cambiar.onClick.AddListener(() => Filtrar(familia + 1 >= familias.Count ? -1 : familia + 1));

            titulo = PantallaDeGalerias.Texto(transform, "Nombre", "", 24, new Vector2(160f, 184f), new Vector2(560f, 30f), Color.white);
            detalle = PantallaDeGalerias.Texto(transform, "Detalle", "", 13, new Vector2(160f, 158f), new Vector2(560f, 20f), UiKit.TextoSuave);
            for (int v = 1; v <= SonidosPropios.Variantes; v++)
            {
                int cual = v, col = (v - 1) % 5, fil = (v - 1) / 5;
                variantes[v] = PantallaDeGalerias.Boton(transform, "Variante_" + v, new Vector2(160f + (col - 2) * 114f, 100f - fil * 84f), new Vector2(108f, 76f), UiKit.Fila);
                textosDeVariante[v] = PantallaDeGalerias.Texto(variantes[v].transform, "Texto", "", 13, Vector2.zero, new Vector2(100f, 70f), Color.white);
                variantes[v].onClick.AddListener(() => Escuchar(cual));
            }
            variantes[0] = PantallaDeGalerias.Boton(transform, "Variante_0", new Vector2(46f, -62f), new Vector2(222f, 40f), UiKit.FilaApagada);
            textosDeVariante[0] = PantallaDeGalerias.Texto(variantes[0].transform, "Texto", "", 14, Vector2.zero, new Vector2(210f, 34f), Color.white);
            variantes[0].onClick.AddListener(() => Escuchar(0));
            elegir = PantallaDeGalerias.Boton(transform, "Elegir", new Vector2(274f, -62f), new Vector2(222f, 40f), UiKit.Primario);
            PantallaDeGalerias.Texto(elegir.transform, "Texto", "ELEGIR LA QUE SUENA", 15, Vector2.zero, new Vector2(210f, 34f), Color.white);
            elegir.onClick.AddListener(ElegirEscuchada);
            var fabrica = PantallaDeGalerias.Boton(transform, "DeFabrica", new Vector2(160f, -110f), new Vector2(450f, 34f), UiKit.Neutro);
            PantallaDeGalerias.Texto(fabrica.transform, "Texto", "VOLVER A LA ELEGIDA POR MEDICIÓN", 14, Vector2.zero, new Vector2(436f, 28f), Color.white);
            fabrica.onClick.AddListener(() => { if (Mostrada != null) { SonidosPropios.Elegir(Mostrada.Clave, -1); Pintar(); } });
            estado = PantallaDeGalerias.Texto(transform, "Estado", "", 13, new Vector2(160f, -146f), new Vector2(560f, 20f), UiKit.Exito);
            PantallaDeGalerias.Texto(transform, "Aviso", Aviso, 12, new Vector2(160f, -184f), new Vector2(560f, 44f), UiKit.TextoSuave);

            var volver = PantallaDeGalerias.Boton(transform, "VolverDeSonidos", new Vector2(160f, -236f), new Vector2(200f, 40f), new Color(0.3f, 0.3f, 0.34f));
            PantallaDeGalerias.Texto(volver.transform, "Texto", "VOLVER", 20, Vector2.zero, new Vector2(180f, 30f), Color.white);
            volver.onClick.AddListener(Cerrar);

            fuente = gameObject.AddComponent<AudioSource>();
            fuente.playOnAwake = false; fuente.spatialBlend = 0f; fuente.ignoreListenerPause = true;
        }

        public void Filtrar(int cual)
        {
            familia = cual;
            visibles.Clear();
            foreach (var f in SonidosPropios.Todas) if (familia < 0 || f.Familia == familias[familia]) visibles.Add(f);
            filtro.text = familia < 0 ? $"FAMILIA: TODAS ({visibles.Count})" : $"FAMILIA: {familias[familia].ToUpperInvariant()} ({visibles.Count})";
            primera = 0;
            Listar();
            if (visibles.Count > 0) Mostrar(0);
        }

        public void Pagina(int paso)
        {
            int p = Mathf.Clamp(primera / FilasPorPagina + paso, 0, Paginas - 1);
            primera = p * FilasPorPagina;
            Listar();
        }

        void Listar()
        {
            for (int i = 0; i < FilasPorPagina; i++)
            {
                int k = primera + i;
                bool hay = k < visibles.Count;
                filas[i].gameObject.SetActive(hay);
                if (hay) textosDeFila[i].text = visibles[k].Clave + "   " + Marca(visibles[k]);
            }
            pagina.text = $"{primera / FilasPorPagina + 1} / {Paginas}";
        }

        static string Marca(SonidosPropios.Ficha f) => f.Elegidas.Length == 0 ? "[anterior]" : "[* " + string.Join(",", f.Elegidas) + "]";

        public void Mostrar(int indice)
        {
            if (indice < 0 || indice >= visibles.Count) return;
            Mostrada = visibles[indice];
            Escuchada = -1;
            estado.text = "";
            Pintar();
        }

        void Pintar()
        {
            var f = Mostrada;
            if (f == null) return;
            titulo.text = f.Clave;
            detalle.text = $"familia {f.Familia}  ·  de fábrica: {string.Join(",", f.DeFabrica)}  ·  suena: {(f.Elegidas.Length == 0 ? "el anterior" : string.Join(",", f.Elegidas))}";
            for (int v = 1; v <= SonidosPropios.Variantes; v++)
            {
                var m = (f.Medidas[v - 1] ?? "").Split('/');
                string medidas = m.Length >= 4 ? $"{m[0]} LUFS\n{m[2]} Hz · {m[3]} s" : "";
                textosDeVariante[v].text = (SonidosPropios.EsElegida(f.Clave, v) ? "* " : "") + "v" + v.ToString("00") + "\n" + medidas;
                variantes[v].image.color = SonidosPropios.EsElegida(f.Clave, v) ? UiKit.Primario : UiKit.Fila;
            }
            textosDeVariante[0].text = (SonidosPropios.EsElegida(f.Clave, 0) ? "* " : "") + "0 · EL SONIDO ANTERIOR";
            variantes[0].image.color = SonidosPropios.EsElegida(f.Clave, 0) ? UiKit.Primario : UiKit.FilaApagada;
            Listar();
        }

        // Reproduce la variante (1..10) o el sonido anterior (0). Devuelve el clip para poder probarlo sin dispositivo de audio.
        public AudioClip Escuchar(int variante)
        {
            if (Mostrada == null) return null;
            Escuchada = variante;
            UltimoClip = variante == 0 ? SonidosPropios.Anterior(Mostrada.Clave) : SonidosPropios.Variante(Mostrada.Clave, variante);
            estado.text = UltimoClip == null ? SinClip : $"Sonando: {(variante == 0 ? "el anterior" : "v" + variante.ToString("00"))}  ({SP.Presentation.SfxDuracion.De(UltimoClip, 0f):0.00} s)";
            if (UltimoClip != null && Application.isPlaying && fuente != null)
            {
                fuente.Stop();
                fuente.clip = UltimoClip;
                fuente.volume = Mathf.Clamp01(AudioDirector.GainFor(SfxChannel.Sfx));
                fuente.Play();
            }
            return UltimoClip;
        }

        public void ElegirEscuchada()
        {
            if (Mostrada == null) return;
            if (Escuchada < 0) { estado.text = "Primero tocá una variante para escucharla"; return; }
            SonidosPropios.Elegir(Mostrada.Clave, Escuchada);
            int v = Escuchada;
            Pintar();
            estado.text = v == 0 ? "Listo: vuelve a sonar el anterior" : $"Listo: ahora suena v{v:00}";
        }

        public void Cerrar()
        {
            if (fuente != null) fuente.Stop();
            CerradaEnCuadro = Time.frameCount;
            gameObject.SetActive(false);
            UiKit.Elegir(abridor);
        }

        void Update()
        {
            var k = Keyboard.current; var pad = Gamepad.current;
            if ((k != null && k.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame)) Cerrar();
        }
    }
}
