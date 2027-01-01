using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SP.Presentation
{
    // Boton de la esquina de la pausa para volver a pantalla completa (en el navegador Esc la suelta). Se ve solo si hace
    // falta. Actua al APRETAR: el navegador solo concede pantalla completa dentro de un gesto, y al soltar el boton es ese gesto.
    public class BotonDePantallaCompleta : MonoBehaviour, IPointerDownHandler
    {
        public const string Nombre = "BotonPantallaCompleta", Rotulo = "PANTALLA COMPLETA";
        public const float Ancho = 220f, Alto = 44f, Margen = 12f;

        public static BotonDePantallaCompleta Crear(Transform padre)
        {
            var go = new GameObject(Nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.one;
            rt.sizeDelta = new Vector2(Ancho, Alto);
            rt.anchoredPosition = new Vector2(-Margen, -Margen);
            var fondo = go.GetComponent<Image>();
            fondo.color = SP.UI.UiKit.Neutro;

            var texto = new GameObject("Label", typeof(RectTransform), typeof(Text));
            texto.transform.SetParent(go.transform, false);
            var t = (RectTransform)texto.transform;
            t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero;
            var tx = texto.GetComponent<Text>();
            tx.font = FuentesBelicas.Para(16); tx.fontSize = 16; tx.fontStyle = FontStyle.Bold;
            tx.alignment = TextAnchor.MiddleCenter; tx.color = Color.white; tx.text = Rotulo; tx.raycastTarget = false;

            var vista = go.AddComponent<BotonDePantallaCompleta>();
            go.GetComponent<Button>().onClick.AddListener(Pedir);
            SP.UI.ButtonSfx.Attach(go.GetComponent<Button>());
            return vista;
        }

        public void Refrescar(bool pausaALaVista)
        {
            bool ver = pausaALaVista && !SP.Core.PantallaCompleta.Activa;
            if (gameObject.activeSelf != ver) gameObject.SetActive(ver);
        }

        public void OnPointerDown(PointerEventData e) => Pedir();

        static void Pedir() => SP.Core.PantallaCompleta.Pedir();
    }
}
