using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.Zombis
{
    // Ventana del modo zombi en el menu principal: continuar por refugio y seleccion de capitulo (se desbloquean en orden).
    public static class MenuZombi
    {
        public static readonly string[] Titulos = { "TURNO DE NOCHE", "CORDON", "EL ARCHIVO", "VIA MUERTA", "GALERIA 9", "LA CUENCA", "COMPUERTAS" };
        public const string Nombre = "PanelZombi";

        public static bool Desbloqueado(int capitulo) => capitulo == 1 || ModoZombi.CapituloCompletado(capitulo - 1);

        // 'modelo' es un boton del menu: los de la ventana se clonan de el para verse igual.
        public static GameObject Abrir(Transform raiz, Button modelo, System.Action<int, bool> elegir, System.Action volver)
        {
            var fondo = new GameObject(Nombre, typeof(RectTransform), typeof(Image));
            fondo.transform.SetParent(raiz, false);
            var rt = (RectTransform)fondo.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            fondo.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.06f, 0.96f);

            var titulo = new GameObject("Titulo", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            titulo.transform.SetParent(fondo.transform, false);
            titulo.font = FuentesBelicas.Para(0); titulo.fontSize = 40; titulo.alignment = TextAnchor.MiddleCenter;
            titulo.color = new Color(1f, 0.85f, 0.4f); titulo.text = HistoriaSalNegra.Titulo + "\nCAMPAÑA ZOMBIS";
            titulo.rectTransform.sizeDelta = new Vector2(700f, 110f); titulo.rectTransform.anchoredPosition = new Vector2(0f, 190f);

            var partida = GuardadoZombi.Leer();
            float y = 100f;
            // Los capitulos van en dos columnas; el resto, al centro.
            void Boton(string nombre, string texto, bool activo, System.Action accion, int columna = 0, bool baja = true)
            {
                var go = Object.Instantiate(modelo.gameObject, fondo.transform);
                go.name = nombre;
                var r = (RectTransform)go.transform;
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
                r.sizeDelta = new Vector2(440f, 52f); r.anchoredPosition = new Vector2(columna * 228f, y);
                if (baja) y -= 56f;
                var t = go.GetComponentInChildren<Text>(true);
                if (t != null) { t.text = texto; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = 20; }
                var b = go.GetComponent<Button>();
                b.onClick = new Button.ButtonClickedEvent();
                b.interactable = activo;
                if (activo) b.onClick.AddListener(() => accion());
                SP.UI.ButtonSfx.Attach(b);
            }

            if (partida != null && !partida.campanaCompleta)
                Boton("Continuar", $"CONTINUAR · CAPITULO {partida.capitulo}", true, () => elegir(partida.capitulo, true));
            for (int i = 1; i <= ModoZombi.CantidadDeCapitulos; i++)
            {
                int n = i;
                bool libre = Desbloqueado(n);
                bool sola = n == ModoZombi.CantidadDeCapitulos && n % 2 == 1;
                Boton("Capitulo" + n, $"{n}. {Titulos[n - 1]}" + (ModoZombi.CapituloCompletado(n) ? "  (completado)" : libre ? "" : "  (bloqueado)"), libre, () => elegir(n, false),
                    sola ? 0 : n % 2 == 1 ? -1 : 1, sola || n % 2 == 0);
            }
            Boton("Supervivencia_Olas", "SUPERVIVENCIA POR OLAS", true, () => Olas.MenuDeOlas.Abrir(raiz, modelo), -1, false);
            Boton("Cooperativo", "COOPERATIVO (SALA)", true, () => MenuSalaZombi.Abrir(raiz, modelo), 1);
            Boton("Bestiario", "BESTIARIO", true, () => SP.Bestiario.PantallaDeBestiario.Abrir(raiz, modelo, null), -1, false);
            Boton("Volver", "VOLVER", true, () => { Object.Destroy(fondo); volver?.Invoke(); }, 1);
            return fondo;
        }
    }
}
