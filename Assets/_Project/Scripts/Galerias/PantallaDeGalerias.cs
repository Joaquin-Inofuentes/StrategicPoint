using System.Collections.Generic;
using SP.Core;
using SP.Presentation;
using SP.UI;
using SP.UI.Modos;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SP.Galerias
{
    // Pantalla GALERIAS sobre el menu principal: una tarjeta por catalogo con su conteo leido del catalogo.
    public sealed class PantallaDeGalerias : MonoBehaviour
    {
        public const string NombreDelPanel = "PanelGalerias", NombreDeVolver = "VolverDeGalerias", NombreDeSonidos = "GaleriaDeSonidos";
        public const int Columnas = 3;

        static PantallaDeGalerias actual;
        public static PantallaDeGalerias Actual => actual;

        readonly List<Button> tarjetas = new List<Button>();
        public IReadOnlyList<Button> Tarjetas => tarjetas;
        Button ultima, abridor;
        bool cargando;

        public static PantallaDeGalerias Abrir(Transform raiz, Button abridor = null)
        {
            if (actual == null || actual.transform.parent != raiz)
            {
                var go = new GameObject(NombreDelPanel, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(raiz, false);
                actual = go.AddComponent<PantallaDeGalerias>();
                actual.Armar();
            }
            actual.abridor = abridor;
            actual.cargando = false;
            actual.gameObject.SetActive(true);
            actual.transform.SetAsLastSibling();
            var lista = ListaDeGalerias.Todas;
            int cual = 0;
            for (int i = 0; i < lista.Count; i++) if (lista[i].Clave == VisorDeGaleria.Pedida) cual = i;
            UiKit.Elegir(actual.tarjetas[cual]);
            return actual;
        }

        public static string TextoDeConteo(Exhibidor e) 
        {
            int distintos = e.Distintos;
            return $"{e.Cuenta} {e.Unidad}\n{e.Familias.Count} FAMILIAS" + (distintos < e.Cuenta ? $" · {distintos} DISTINTOS" : "") + (e.Nota.Length > 0 ? "\n" + e.Nota : "");
        }

        void Armar()
        {
            var rt = (RectTransform)transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 1f);
            Texto(transform, "Titulo", "GALERIAS", 32, new Vector2(0f, 228f), new Vector2(700f, 42f), UiKit.Dorado);
            Texto(transform, "Ayuda", "Mouse o flechas y ENTER  -  ESC para volver", 14, new Vector2(0f, 198f), new Vector2(700f, 20f), UiKit.TextoSuave);

            var lista = ListaDeGalerias.Todas;
            const float Ancho = 270f, Alto = 140f, Aire = 14f;
            int cantidadDeFilas = (lista.Count + Columnas - 1) / Columnas;
            for (int i = 0; i < lista.Count; i++)
            {
                var e = lista[i];
                int fila = i / Columnas, col = i % Columnas;
                int enFila = fila == cantidadDeFilas - 1 ? lista.Count - fila * Columnas : Columnas;
                var b = Boton(transform, "Galeria_" + e.Clave, new Vector2((col - (enFila - 1) * 0.5f) * (Ancho + Aire), 90f - fila * (Alto + Aire)), new Vector2(Ancho, Alto), e.Color);
                Texto(b.transform, "Nombre", e.Titulo, 20, new Vector2(0f, 38f), new Vector2(Ancho - 18f, 28f), Color.white);
                Texto(b.transform, "Conteo", TextoDeConteo(e), 17, new Vector2(0f, -20f), new Vector2(Ancho - 22f, 54f), UiKit.Dorado);
                b.onClick.AddListener(() => Entrar(e.Clave, b));
                tarjetas.Add(b);
            }

            var volver = Boton(transform, NombreDeVolver, new Vector2(0f, -232f), new Vector2(200f, 42f), new Color(0.3f, 0.3f, 0.34f));
            Texto(volver.transform, "Texto", "VOLVER", 20, Vector2.zero, new Vector2(180f, 30f), Color.white);
            volver.onClick.AddListener(Cerrar);

            // Navegacion explicita: con la automatica las flechas podian saltar a botones del menu que quedan detras.
            for (int i = 0; i < tarjetas.Count; i++)
            {
                var n = new Navigation { mode = Navigation.Mode.Explicit };
                if (i % Columnas > 0) n.selectOnLeft = tarjetas[i - 1];
                if (i % Columnas < Columnas - 1 && i + 1 < tarjetas.Count) n.selectOnRight = tarjetas[i + 1];
                if (i >= Columnas) n.selectOnUp = tarjetas[i - Columnas];
                n.selectOnDown = i + Columnas < tarjetas.Count ? tarjetas[i + Columnas]
                    : i / Columnas < (tarjetas.Count - 1) / Columnas ? tarjetas[tarjetas.Count - 1] : volver;
                tarjetas[i].navigation = n;
            }
            // sub37: la galeria de SONIDOS no es una escena: es un panel sobre este (lista, 10 variantes por sonido y la elegida).
            var sonidos = Boton(transform, NombreDeSonidos, new Vector2(-250f, -232f), new Vector2(240f, 42f), new Color(0.2f, 0.34f, 0.42f));
            Texto(sonidos.transform, "Texto", $"SONIDOS ({SP.Sonido.SonidosPropios.Todas.Count} x {SP.Sonido.SonidosPropios.Variantes})", 18, Vector2.zero, new Vector2(224f, 30f), Color.white);
            sonidos.onClick.AddListener(() => SP.Sonido.PantallaDeSonidos.Abrir(transform.parent, sonidos));
            sonidos.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = tarjetas[tarjetas.Count - 1], selectOnRight = volver };
            volver.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = tarjetas[tarjetas.Count - 1], selectOnLeft = sonidos };
        }

        void Entrar(string clave, Button tarjeta)
        {
            if (cargando) return;
            cargando = true;
            ultima = tarjeta;
            VisorDeGaleria.Pedida = clave;
            GameLog.Line("Se selecciono en GALERIAS: " + clave);
            SceneLoader.Cargar(VisorDeGaleria.Escena);
        }

        public void Cerrar()
        {
            gameObject.SetActive(false);
            UiKit.Elegir(abridor);
        }

        void Update()
        {
            var k = Keyboard.current; var pad = Gamepad.current;
            if (SP.Sonido.PantallaDeSonidos.Abierta || SP.Sonido.PantallaDeSonidos.CerradaEnCuadro == Time.frameCount) return;   // ESC cierra primero el panel de sonidos
            if ((k != null && k.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame)) Cerrar();
        }

        internal static Button Boton(Transform padre, string nombre, Vector2 pos, Vector2 tam, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = tam; rt.anchoredPosition = pos;
            var img = go.GetComponent<Image>();
            img.sprite = MilitaryButtonSkin.Shared; img.type = Image.Type.Sliced; img.color = color;
            var b = go.GetComponent<Button>();
            var c = b.colors;
            c.highlightedColor = c.selectedColor = new Color(1.45f, 1.45f, 1.45f, 1f);
            c.colorMultiplier = 1f;
            b.colors = c;
            go.AddComponent<BordeDeElegido>().Iniciar();
            ButtonSfx.Attach(b);
            return b;
        }

        internal static Text Texto(Transform padre, string nombre, string texto, int cuerpo, Vector2 pos, Vector2 caja, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(cuerpo); t.text = texto; t.fontSize = cuerpo; t.fontStyle = FontStyle.Bold; t.color = color;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = cuerpo;
            var rt = t.rectTransform;
            rt.sizeDelta = caja; rt.anchoredPosition = pos;
            return t;
        }
    }

    // Al salir de una galeria se vuelve al menu con la pantalla GALERIAS abierta.
    public sealed class RegresoAGalerias : MonoBehaviour
    {
        static bool pedido;

        public static void Pedir() => pedido = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => pedido = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Enganchar()
        {
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (!pedido || escena.name != "SC_MainMenu") return;
            pedido = false;
            new GameObject("RegresoAGalerias").AddComponent<RegresoAGalerias>();
        }

        // Un cuadro despues: el menu ya desperto y armo sus botones.
        System.Collections.IEnumerator Start()
        {
            yield return null;
            var menu = MainMenuController.Activo;
            if (menu != null) PantallaDeGalerias.Abrir(menu.transform.parent);
            Destroy(gameObject);
        }
    }
}
