using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SP.Core;
using SP.Metricas;
using SP.Presentation;
using SP.UI.Inicio;

namespace SP.UI.Modos
{
    // [fase 3] Pantalla de modos: un boton por modo (con su miniatura), todos con reaccion al cursor, al dedo y al foco. Elegir uno
    // muestra la ANIMACION DE LOGRO y despues sus niveles o mapas (PantallaDeMapas); los modos de consulta (diario, bestiario,
    // galerias, sala cooperativa) abren su ventana de siempre. ESC / B / VOLVER: un paso atras, a la pantalla inicial.
    public sealed class PantallaDeModos : MonoBehaviour
    {
        public const string NombreDelBoton = "ModosButton", NombreDelPanel = "PanelModos", NombreDeVolver = "VolverDeModos";
        public const string TextoNuevo = "NUEVO", TextoCompletado = "COMPLETADO";
        // Columnas de la disposicion actual (cambia con la forma de la pantalla).
        public static int Columnas { get; private set; } = 5;

        MainMenuController menu;
        Transform raiz;
        CanvasGroup grupo;
        Transform contenido;        // todo menos el fondo: se oculta cuando hay una ventana o los mapas encima
        GameObject encima;          // mapas del modo o ventana de un modulo; mientras viva, las tarjetas no se navegan
        bool encimaCierraSola;      // la ventana atiende ESC por su cuenta
        bool animando, cerrando;
        Button ultima, abridor;
        readonly List<Button> tarjetas = new List<Button>();
        readonly List<Text> marcas = new List<Text>();

        public IReadOnlyList<Button> Tarjetas => tarjetas;
        public string MarcaDe(int i) => marcas[i].text;
        public PantallaDeMapas Mapas { get; private set; }
        public GameObject Encima => encima;
        public bool Animando => animando;

        // Unico enganche de MainMenuController. El boton MODOS ya no se ve (la pantalla inicial tiene solo tres botones): queda
        // recogido, como molde y para los recorridos automaticos de otros modulos que lo "tocan".
        public static Button Instalar(MainMenuController menu, Transform raiz, Button jugar, Button moba, Button ambiente, Button rts)
        {
            if (jugar == null) return null;
            var go = Instantiate(jugar.gameObject, raiz);
            go.name = NombreDelBoton;
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) t.text = "MODOS";
            var b = go.GetComponent<Button>();
            b.onClick = new Button.ButtonClickedEvent();
            b.onClick.AddListener(() => Abrir(menu, raiz, jugar));
            BotonRecogido.Recoger(go);
            var recogedor = raiz.GetComponent<RecogedorDeBotones>();
            if (recogedor == null) recogedor = raiz.gameObject.AddComponent<RecogedorDeBotones>();
            recogedor.Menu = menu; recogedor.Moba = moba; recogedor.Ambiente = ambiente; recogedor.Rts = rts;
            recogedor.Recoger();
            return b;
        }

        public static PantallaDeModos Abrir(MainMenuController menu, Transform raiz, Button abridor)
        {
            var recogedor = raiz.GetComponent<RecogedorDeBotones>();
            if (recogedor == null) recogedor = raiz.gameObject.AddComponent<RecogedorDeBotones>();
            var p = recogedor.Panel;
            if (p == null)
            {
                var go = PiezasDeMenu.Panel(raiz, NombreDelPanel, PiezasDeMenu.Fondo);
                p = recogedor.Panel = go.AddComponent<PantallaDeModos>();
                p.menu = menu; p.raiz = raiz; p.grupo = go.GetComponent<CanvasGroup>();
                p.Armar();
            }
            else if (p.gameObject.activeSelf && !p.cerrando && p.encima == null && !p.animando) { UiKit.Elegir(p.ultima != null ? p.ultima : p.tarjetas[0]); return p; }
            p.abridor = abridor;
            p.transform.SetAsLastSibling();
            p.grupo.interactable = true;
            p.contenido.gameObject.SetActive(true);
            p.encima = null; p.animando = false; p.cerrando = false;   // si se estaba yendo (fundido de salida), vuelve a entrar
            p.Refrescar();
            p.Disponer(PiezasDeMenu.Lienzo(raiz));
            Transiciones.Aparecer(p.gameObject);
            PiezasDeMenu.Pantalla("modos");
            UiKit.Elegir(p.tarjetas[0]);
            return p;
        }

        // Medidas de referencia del lienzo del menu; en Play se usa el tamaño real (cambia al girar el celular).
        public static readonly Vector2 Referencia = PiezasDeMenu.Referencia;
        Vector2 dispuesto;
        Text titulo, ayuda;
        Button volver;
        public const string AyudaDeTeclas = "Elegí con el mouse, el dedo o las flechas  ·  ESC vuelve";

        void Armar()
        {
            contenido = new GameObject("Contenido", typeof(RectTransform)).transform;
            contenido.SetParent(transform, false);

            titulo = PiezasDeMenu.Texto(contenido, "Titulo", "ELEGÍ EL MODO", 32, UiKit.Dorado);
            ayuda = PiezasDeMenu.Texto(contenido, "Ayuda", AyudaDeTeclas, 15, UiKit.TextoSuave);

            foreach (var modo in CatalogoDeModos.Todos)
            {
                var m = modo;
                var t = TarjetaDeModo.Crear(contenido, m, "Modo_" + m.Id);
                var b = t.Boton;
                b.onClick.AddListener(() => Elegir(m, b));
                // Con la tarjeta elegida (flechas, mando o mouse encima), el renglon de ayuda dice de que va el modo.
                var aviso = b.gameObject.AddComponent<AvisoDeElegido>();
                aviso.AlElegir = () => { if (ayuda != null) ayuda.text = m.Descripcion; };
                tarjetas.Add(b); fichas.Add(t); marcas.Add(t.Marca);
            }

            volver = PiezasDeMenu.Boton(contenido, NombreDeVolver, PiezasDeMenu.Volver);
            PiezasDeMenu.Texto(volver.transform, "Texto", "VOLVER", 20, Color.white);
            volver.onClick.AddListener(Cerrar);
            Disponer(PiezasDeMenu.Lienzo(raiz));
        }

        readonly List<TarjetaDeModo> fichas = new List<TarjetaDeModo>();
        public IReadOnlyList<TarjetaDeModo> Fichas => fichas;
        public Button Volver => volver;
        public Text Titulo => titulo;
        public Text Ayuda => ayuda;

        // Reparte titulo, tarjetas y VOLVER en un lienzo de ese tamaño (las columnas las decide Grilla).
        public void Disponer(Vector2 lienzo)
        {
            dispuesto = lienzo;
            float W = lienzo.x, H = lienzo.y, k = PiezasDeMenu.Escala(lienzo);
            bool vertical = PiezasDeMenu.EsVertical(lienzo);
            float margen = 14f * k, altoTitulo = 40f * k, altoAyuda = (vertical ? 52f : 26f) * k, altoVolver = PiezasDeMenu.AltoDeBoton * k;   // en vertical la ayuda va en dos renglones
            float arriba = H * 0.5f - margen;
            PiezasDeMenu.Poner(titulo, new Vector2(0f, arriba - altoTitulo * 0.5f), new Vector2(Mathf.Min(W - 40f, 700f * k), altoTitulo), 32f * k);
            arriba -= altoTitulo;
            PiezasDeMenu.Poner(ayuda, new Vector2(0f, arriba - altoAyuda * 0.5f), new Vector2(W - 40f, altoAyuda), 17f * k);
            arriba -= altoAyuda + 8f * k;
            float abajo = -H * 0.5f + margen;
            PiezasDeMenu.Poner(volver, new Vector2(0f, abajo + altoVolver * 0.5f), new Vector2(200f * k, altoVolver), 20f * k);
            abajo += altoVolver + 8f * k;

            const float Aire = 8f;
            var zona = new Vector2(W - 40f, arriba - abajo);
            Grilla.Calcular(fichas.Count, zona, Aire, 1.4f, out int columnas, out Vector2 tarjeta);
            if (vertical)
            {
                // Celular parado: dos columnas de tarjetas anchas, que usan todo el alto, con el nombre grande.
                columnas = 2;
                int filas = (fichas.Count + 1) / 2;
                tarjeta = new Vector2((zona.x - Aire) * 0.5f, Mathf.Min((zona.y - Aire * (filas - 1)) / filas, 300f));
            }
            foreach (var ficha in fichas) ficha.Grande = vertical;
            Columnas = columnas;
            Vestir(k, margen, altoTitulo, altoVolver);
            var centro = new Vector2(0f, (arriba + abajo) * 0.5f);
            for (int i = 0; i < fichas.Count; i++)
            {
                fichas[i].Medir(tarjeta);
                ((RectTransform)fichas[i].transform).anchoredPosition = centro + Grilla.Centro(i, fichas.Count, columnas, tarjeta, Aire);
            }
            Navegacion();
        }

        Image franjaIzquierda, franjaDerecha;

        void Vestir(float k, float margen, float altoTitulo, float altoVolver)
        {
            Estilo.Fondo(transform, "fondo_suave", 0);
            Estilo.Letra(titulo, true, Color.white);
            Estilo.Letra(ayuda, false, Estilo.TextoSecundario);
            var rayas = Estilo.Arte("franjas");
            if (rayas != null)
            {
                if (franjaIzquierda == null) franjaIzquierda = Estilo.Capa(contenido, "FranjaIzquierda", rayas, 0f, -1);
                if (franjaDerecha == null) franjaDerecha = Estilo.Capa(contenido, "FranjaDerecha", rayas, 0f, -1);
                float y = dispuesto.y * 0.5f - margen - altoTitulo * 0.5f, x = Mathf.Min(dispuesto.x * 0.5f - 60f * k, 250f * k);
                bool entran = dispuesto.x > 560f * k;
                franjaIzquierda.gameObject.SetActive(entran); franjaDerecha.gameObject.SetActive(entran);
                PiezasDeMenu.Poner(franjaIzquierda.rectTransform, new Vector2(-x, y), new Vector2(72f * k, 12f * k));
                PiezasDeMenu.Poner(franjaDerecha.rectTransform, new Vector2(x, y), new Vector2(72f * k, 12f * k));
            }
            Estilo.Placa(volver, "btn_secundario");
            Estilo.Icono(volver, "atras", 24f * k, 34f * k);
            Estilo.Letra(volver.GetComponentInChildren<Text>(true), true);
        }

        // Navegacion explicita: con la automatica las flechas podian saltar a botones del menu que quedan detras.
        void Navegacion()
        {
            for (int i = 0; i < tarjetas.Count; i++)
            {
                int col = i % Columnas;
                var n = new Navigation { mode = Navigation.Mode.Explicit };
                if (col > 0) n.selectOnLeft = tarjetas[i - 1];
                if (col < Columnas - 1 && i + 1 < tarjetas.Count) n.selectOnRight = tarjetas[i + 1];
                if (i >= Columnas) n.selectOnUp = tarjetas[i - Columnas];
                n.selectOnDown = i + Columnas < tarjetas.Count ? tarjetas[i + Columnas]
                    : i / Columnas < (tarjetas.Count - 1) / Columnas ? tarjetas[tarjetas.Count - 1] : volver;
                tarjetas[i].navigation = n;
            }
            volver.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = tarjetas[tarjetas.Count - 1] };
        }

        public void Refrescar()
        {
            var modos = CatalogoDeModos.Todos;
            for (int i = 0; i < marcas.Count; i++)
            {
                bool hecho = CatalogoDeModos.Completado(modos[i].Id), nuevo = !hecho && CatalogoDeModos.Nuevo(modos[i].Id);
                string marca = hecho ? TextoCompletado : nuevo ? TextoNuevo : "";
                if (modos[i].Id == "galerias" && !SP.Galerias.ListaDeGalerias.Activas) marca = "APAGADO EN CONTENIDO";
                fichas[i].PonerMarca(marca, hecho ? UiKit.Exito : UiKit.Dorado);
            }
        }

        // Un paso atras: a la pantalla inicial.
        public void Cerrar()
        {
            if (animando || encima != null || cerrando) return;
            cerrando = true;
            Transiciones.Desaparecer(gameObject);
            UiKit.Elegir(abridor);
        }

        void Elegir(Modo modo, Button tarjeta)
        {
            if (animando || encima != null || cerrando) return;
            if (modo.Id == "galerias" && !SP.Galerias.ListaDeGalerias.Activas) return;   // [sub22] apagadas en CONTENIDO
            ultima = tarjeta;
            GameLog.Line("Se selecciono en MODOS: " + modo.Nombre);
            CatalogoDeModos.MarcarAbierto(modo.Id);
            Refrescar();
            MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", modo.Id));
            animando = true;
            grupo.interactable = false;
            AnimacionDeLogro.Mostrar(raiz, modo, () => Despues(modo));
        }

        // Terminada la animacion de logro: los mapas del modo, o la ventana del modo de consulta.
        void Despues(Modo modo)
        {
            if (this == null) return;
            animando = false;
            if (!modo.EsDeConsulta)
            {
                Mapas = PantallaDeMapas.Abrir(raiz, modo);
                encima = Mapas.gameObject; encimaCierraSola = true;
            }
            else
            {
                encima = Lanzar(modo);
                encimaCierraSola = modo.Id == "historia" || modo.Id == "galerias";
                if (encima != null)
                {
                    PiezasDeMenu.Pantalla("ventana");
                    var primero = encima.GetComponentInChildren<Selectable>();
                    if (primero != null) UiKit.Elegir(primero);
                }
            }
            if (encima != null) contenido.gameObject.SetActive(false);   // las ventanas de los modulos son casi opacas: sin esto se transparentaba
            else Volvio();
        }

        // Lo mismo que tocar la tarjeta de ese modo.
        public void ElegirPorId(string id)
        {
            var modos = CatalogoDeModos.Todos;
            for (int i = 0; i < modos.Length && i < tarjetas.Count; i++)
                if (modos[i].Id == id) { Elegir(modos[i], tarjetas[i]); return; }
        }

        // Abre la ventana del modo de consulta y la devuelve.
        GameObject Lanzar(Modo modo)
        {
            var antes = new HashSet<Transform>();
            foreach (Transform h in raiz) if (h.gameObject.activeSelf) antes.Add(h);
            var modelo = menu != null ? menu.BotonZombi : null;
            switch (modo.Id)
            {
                case "cooperativo": Vestir(SP.Zombis.MenuSalaZombi.Abrir(raiz, modelo).gameObject); break;
                case "historia": return SP.Historia.DiarioDeHistoria.Abrir().gameObject;
                case "galerias": return SP.Galerias.PantallaDeGalerias.Abrir(raiz).gameObject;
                case "bestiario": SP.Bestiario.PantallaDeBestiario.Abrir(raiz, modelo, null); break;
                default: Debug.LogError("[Modos] el modo " + modo.Id + " no tiene mapas ni ventana"); return null;
            }
            GameObject nueva = null;
            foreach (Transform h in raiz)
                if (h != transform && h.gameObject.activeSelf && !antes.Contains(h) && h.GetComponent<Button>() == null) nueva = h.gameObject;
            if (nueva != null) nueva.transform.SetAsLastSibling();
            return nueva;
        }

#if SP_FUSION
        public const string NotaDeCooperativo = "Armá una sala y pasales el código a tus compañeros para jugar por internet.";
#else
        public const string NotaDeCooperativo = "Armá una sala y practicá con compañeros en esta compu. El juego por internet todavía no está disponible.";
#endif

        // La sala cooperativa es de otro modulo: aca se la viste como las pantallas nuevas (fondo, titulo dorado, botones con reaccion) y
        // se cambia lo que el jugador no tiene por que leer (avisos de desarrollo, rutas de archivos, textos sin tilde).
        public static void Vestir(GameObject sala)
        {
            var fondo = sala.GetComponent<Image>();
            if (fondo != null) fondo.color = PiezasDeMenu.Fondo;
            foreach (var t in sala.GetComponentsInChildren<Text>(true))
            {
                if (t.name == "Nota" && (t.text.Contains("Docs/") || t.text.Contains("Photon") || t.text.Contains("simulada"))) { t.text = NotaDeCooperativo; t.color = UiKit.TextoSuave; t.fontSize = 17; }
                else if (t.name == "Titulo") { t.color = UiKit.Dorado; t.font = FuentesBelicas.Para(32); t.fontStyle = FontStyle.Bold; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate; t.resizeTextForBestFit = true; t.resizeTextMinSize = 16; t.resizeTextMaxSize = 32; }   // el titulo cambia con la partida elegida: se achica solo para entrar en un renglon
                else if (t.text == "SUMAR JUGADOR DE PRUEBA") t.text = "SUMAR UN COMPAÑERO";
                else t.text = CatalogoDeModos.Tildes(t.text);
            }
            foreach (var b in sala.GetComponentsInChildren<Button>(true))
            {
                var img = b.GetComponent<Image>();
                if (img != null) img.color = b.name == "Salir" ? PiezasDeMenu.Volver : b.name == "Empezar" ? UiKit.Primario : UiKit.Neutro;
                PiezasDeMenu.Reaccion(b);
            }
        }

        // ESC en una ventana que no lo atiende sola: lo mismo que su boton VOLVER.
        void CerrarVentana()
        {
            var volverDeVentana = VolverDeVentana();
            if (volverDeVentana != null) volverDeVentana.onClick.Invoke();
            else PiezasDeMenu.Destruir(encima);
        }

        // El boton VOLVER de la ventana abierta (null si no hay ventana o no tiene).
        public Button VolverDeVentana()
        {
            if (encima == null) return null;
            foreach (var b in encima.GetComponentsInChildren<Button>(false))
            {
                var t = b.GetComponentInChildren<Text>();
                string nombre = b.name.ToUpperInvariant();
                if ((t != null && t.text.ToUpperInvariant().StartsWith("VOLVER")) || nombre.StartsWith("VOLVER") || nombre == "SALIR") return b;
            }
            return null;
        }

        void Update()
        {
            var lienzo = PiezasDeMenu.Lienzo(raiz);
            if ((lienzo - dispuesto).sqrMagnitude > 1f) Disponer(lienzo);
            if (animando || cerrando) return;
            if (encima != null)
            {
                if (encima.activeInHierarchy)
                {
                    if (!encimaCierraSola && Atras.Pedido()) CerrarVentana();
                    return;
                }
                encima = null; Mapas = null;
                Volvio();
                return;
            }
            if (!grupo.interactable) { Volvio(); return; }
            if (Atras.Pedido()) Cerrar();
        }

        void Volvio()
        {
            grupo.interactable = true;
            contenido.gameObject.SetActive(true);
            Refrescar();
            PiezasDeMenu.Pantalla("modos");
            UiKit.Elegir(ultima != null ? ultima : tarjetas[0]);
        }
    }

    // Marco dorado en la tarjeta elegida: con teclado o mando se ve cual es.
    public sealed class BordeDeElegido : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        Outline borde;

        public void Iniciar()
        {
            borde = gameObject.AddComponent<Outline>();
            borde.effectColor = UiKit.Dorado; borde.effectDistance = new Vector2(3f, 3f);
            borde.enabled = false;
        }

        public void OnSelect(BaseEventData e) { if (borde != null) borde.enabled = true; }
        public void OnDeselect(BaseEventData e) { if (borde != null) borde.enabled = false; }
        public void OnPointerEnter(PointerEventData e) => UiKit.Elegir(GetComponent<Selectable>().IsInteractable() ? this : null);
    }

    // Avisa cuando la tarjeta pasa a ser la elegida (teclado, mando o mouse encima).
    public sealed class AvisoDeElegido : MonoBehaviour, ISelectHandler
    {
        public System.Action AlElegir;
        public void OnSelect(BaseEventData e) => AlElegir?.Invoke();
    }
}
