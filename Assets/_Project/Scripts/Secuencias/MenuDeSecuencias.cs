using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Core;
using SP.Presentation;

namespace SP.Secuencias
{
    // Boton "MISIONES EN VEHICULO" del menu principal y su ventana. Se agrega solo al cargar el menu (no toca MainMenuController).
    public static class MenuDeSecuencias
    {
        public const string NombreDelBoton = "SecuenciasButton";
        public const string NombreDelPanel = "PanelSecuencias";

        static Button botonDelMenu;
        public static Button BotonDelMenu => botonDelMenu;
        static GameObject panelAbierto;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { botonDelMenu = null; panelAbierto = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
            AlCargar(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (escena.name != "SC_MainMenu") return;
            foreach (var raiz in escena.GetRootGameObjects())
            {
                var menu = raiz.GetComponentInChildren<MainMenuController>(true);
                if (menu == null || menu.BotonZombi == null) continue;
                var boton = Agregar(menu.BotonZombi.transform.parent, menu.BotonZombi, menu.BotonJugar);
                if (Application.isPlaying && AutoSecuencia.Activa) AutoSecuencia.DesdeElMenu(boton);
                if (Application.isPlaying && RecorridoSecuencia.Activo) RecorridoSecuencia.Empezar();
                return;
            }
        }

        // A la izquierda de JUGAR; si otro boton ya ocupa ese lugar, baja un escalon.
        public static Button Agregar(Transform raiz, Button modelo, Button botonJugar = null)
        {
            if (botonDelMenu != null && botonDelMenu.transform.parent == raiz) return botonDelMenu;
            var jugar = (botonJugar != null ? botonJugar : modelo).transform as RectTransform;   // sin JUGAR, el molde hace de referencia
            var go = Object.Instantiate(modelo.gameObject, raiz);
            go.name = NombreDelBoton;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(150f, 58f);
            if (jugar != null)
            {
                var pos = jugar.anchoredPosition - new Vector2(jugar.sizeDelta.x * 0.5f + 75f + 12f, 0f);
                for (int i = 0; i < 4 && Ocupado(raiz, rt, pos); i++) pos.y -= 66f;
                rt.anchoredPosition = pos;
            }
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = "MISIONES EN\nVEHICULO"; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = 17; }
            go.GetComponent<Image>().color = new Color(0.16f, 0.27f, 0.36f, 0.95f);
            var b = go.GetComponent<Button>();
            b.onClick = new Button.ButtonClickedEvent();
            b.onClick.AddListener(() => Abrir(raiz, b));
            SP.UI.ButtonSfx.Attach(b);
            return botonDelMenu = b;
        }

        static bool Ocupado(Transform raiz, RectTransform mio, Vector2 pos)
        {
            foreach (Transform h in raiz)
            {
                if (h == mio || h.GetComponent<Button>() == null || !h.gameObject.activeSelf) continue;
                var r = (RectTransform)h;
                var d = r.anchoredPosition - pos;
                if (Mathf.Abs(d.x) < (r.sizeDelta.x + mio.sizeDelta.x) * 0.5f && Mathf.Abs(d.y) < (r.sizeDelta.y + mio.sizeDelta.y) * 0.5f) return true;
            }
            return false;
        }

        public static GameObject Abrir(Transform raiz, Button modelo)
        {
            if (panelAbierto != null && panelAbierto.transform.parent == raiz) return panelAbierto;
            var fondo = panelAbierto = new GameObject(NombreDelPanel, typeof(RectTransform), typeof(Image));
            fondo.transform.SetParent(raiz, false);
            var rt = (RectTransform)fondo.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            fondo.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.06f, 0.96f);

            var titulo = new GameObject("Titulo", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            titulo.transform.SetParent(fondo.transform, false);
            titulo.font = FuentesBelicas.Para(0); titulo.fontSize = 40; titulo.alignment = TextAnchor.MiddleCenter;
            titulo.color = new Color(1f, 0.85f, 0.4f); titulo.text = "MISIONES EN VEHICULO";
            titulo.rectTransform.sizeDelta = new Vector2(800f, 80f); titulo.rectTransform.anchoredPosition = new Vector2(0f, 170f);

            void Boton(string nombre, string texto, float y, System.Action accion)
            {
                var go = Object.Instantiate(modelo.gameObject, fondo.transform);
                go.name = nombre;
                var r = (RectTransform)go.transform;
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
                r.sizeDelta = new Vector2(440f, 56f); r.anchoredPosition = new Vector2(0f, y);
                var t = go.GetComponentInChildren<Text>(true);
                if (t != null) { t.text = texto; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = 22; }
                var b = go.GetComponent<Button>();
                b.onClick = new Button.ButtonClickedEvent();
                b.onClick.AddListener(() => accion());
                SP.UI.ButtonSfx.Attach(b);
            }

            for (int i = 0; i < Catalogo.Escenas.Length; i++)
            {
                int n = i;
                Boton(Catalogo.Escenas[i], Catalogo.Nombres[i] + (Catalogo.Completada(i) ? "  (completada)" : ""), 80f - 70f * i, () =>
                {
                    MisionDeCampana.Cancelar();
                    GameLog.Line("Se selecciono la mision en vehiculo " + Catalogo.Escenas[n]);
                    SceneLoader.Cargar(Catalogo.Escenas[n]);
                });
            }
            Boton("Volver", "VOLVER", -150f, () => Piezas.Borrar(fondo));
            return fondo;
        }
    }
}
