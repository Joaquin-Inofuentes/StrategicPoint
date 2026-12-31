using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SP.Presentation
{
    // Boton PAUSA para pantallas tactiles: siempre a la vista mientras hay una partida que se puede pausar. La capa tactil del
    // soldado a pie (MandoTactilVista) ya trae su propio boton de pausa; este cubre todo lo demas (vista tactica, zombis
    // cooperativo, oleadas, MOBA, RTS, vehiculos, catastrofes), donde esa capa no existe. Vive en el lienzo de la pausa.
    public class BotonDePausaTactil : MonoBehaviour
    {
        // Pruebas y capturas: el boton aparece aunque no haya pantalla tactil.
        public static bool Forzar;
        static bool huboToque;
        public const string Nombre = "BotonTactilDePausa";
        public const float Lado = 64f, Margen = 10f;

        PauseController pausa;
        GameObject boton;
        RectTransform rt;
        public bool Visible => boton != null && boton.activeSelf;
        public Button Boton => boton != null ? boton.GetComponent<Button>() : null;
        public RectTransform Rect => rt;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Forzar = false; huboToque = false; }

        // Con pantalla tactil: en un celular o tableta siempre; en una computadora con pantalla tactil, desde el primer toque.
        public static bool HayTactil => Forzar || SP.Player.MandoTactil.Activo || (Touchscreen.current != null && (Application.isMobilePlatform || huboToque));

        // La regla, sin leer nada del motor.
        public static bool DebeVerse(bool tactil, bool capaDelSoldadoVisible, bool sePuedePausar) => tactil && !capaDelSoldadoVisible && sePuedePausar;

        public static BotonDePausaTactil Crear(PauseController pc)
        {
            var go = new GameObject(Nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            // Hermano del controlador en el lienzo de la pausa, por debajo: el velo y los paneles lo tapan cuando se abren.
            go.transform.SetParent(pc.transform.parent, false);
            go.transform.SetAsFirstSibling();
            var r = (RectTransform)go.transform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 1f);
            r.sizeDelta = new Vector2(Lado, Lado);
            r.anchoredPosition = new Vector2(0f, -Margen);
            var fondo = go.GetComponent<Image>();
            fondo.sprite = SP.UI.EstiloDeAjustes.Circulo();
            fondo.color = new Color(0.06f, 0.08f, 0.10f, 0.55f);
            // Las dos barras del simbolo de pausa.
            for (int i = 0; i < 2; i++)
            {
                var barra = new GameObject("Barra" + i, typeof(RectTransform), typeof(Image));
                barra.transform.SetParent(go.transform, false);
                var b = (RectTransform)barra.transform;
                b.anchorMin = b.anchorMax = b.pivot = new Vector2(0.5f, 0.5f);
                b.sizeDelta = new Vector2(8f, 26f);
                b.anchoredPosition = new Vector2(i == 0 ? -8f : 8f, 0f);
                var im = barra.GetComponent<Image>();
                im.color = new Color(1f, 1f, 1f, 0.92f); im.raycastTarget = false;
            }
            var vista = go.AddComponent<BotonDePausaTactil>();
            vista.pausa = pc; vista.boton = go; vista.rt = r;
            go.GetComponent<Button>().onClick.AddListener(vista.AlTocar);
            // Lo apaga y lo prende un objeto aparte: un objeto apagado no corre su propio Update.
            var guardia = new GameObject("GuardiaDelBotonTactil").AddComponent<Guardia>();
            guardia.transform.SetParent(pc.transform, false);
            guardia.vista = vista;
            go.SetActive(false);
            return vista;
        }

        public void AlTocar()
        {
            if (pausa != null) pausa.Abrir(Pausa.PorBoton);
        }

        // Un cuadro: se ve o no, y se corre debajo del recorte de la pantalla (camara frontal).
        public void Refrescar()
        {
            if (boton == null || pausa == null) return;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed) huboToque = true;
            var capa = SP.Player.MandoTactilVista.Instancia;
            bool ver = DebeVerse(HayTactil, capa != null && capa.Visible, pausa.PuedeAbrirse);
            if (boton.activeSelf != ver) boton.SetActive(ver);
            if (!ver) return;
            var lienzo = boton.GetComponentInParent<Canvas>();
            float escala = lienzo != null ? Mathf.Max(0.01f, lienzo.rootCanvas.scaleFactor) : 1f;
            float recorte = Mathf.Max(0f, Screen.height - Screen.safeArea.yMax) / escala;
            rt.anchoredPosition = new Vector2(0f, -Margen - recorte);
        }

        sealed class Guardia : MonoBehaviour
        {
            public BotonDePausaTactil vista;
            void Update() { if (vista != null) vista.Refrescar(); }
        }
    }
}
