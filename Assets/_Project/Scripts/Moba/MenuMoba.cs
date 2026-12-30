using UnityEngine;
using UnityEngine.UI;
using SP.Core;

namespace SP.Moba
{
    // Boton "MOBA" del menu principal, en la columna derecha, dos filas debajo de JUGAR (la primera fila de la izquierda es de CATASTROFES).
    // Se clona de JUGAR para heredar el estilo.
    public static class MenuMoba
    {
        public const string NombreDeBoton = "MobaButton";

        public static Button Agregar(Transform raiz, Button jugar)
        {
            if (jugar == null) return null;
            var go = Object.Instantiate(jugar.gameObject, raiz);
            go.name = NombreDeBoton;
            var rt = (RectTransform)go.transform;
            var rtJ = (RectTransform)jugar.transform;
            const float Ancho = 150f;
            rt.sizeDelta = new Vector2(Ancho, rtJ.sizeDelta.y);
            rt.anchoredPosition = rtJ.anchoredPosition + new Vector2(rtJ.sizeDelta.x * 0.5f + Ancho * 0.5f + 12f, -2f * (rtJ.sizeDelta.y + 8f));
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = "CRUCE DE VÍAS\nMOBA"; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = 17; }
            var img = go.GetComponent<Image>();
            if (img != null) img.color = new Color(0.27f, 0.18f, 0.42f, 0.95f);
            var boton = go.GetComponent<Button>();
            boton.onClick.RemoveAllListeners();
            boton.onClick.AddListener(() =>
            {
                boton.interactable = false;   // un doble clic no carga dos veces
                GameLog.Line("Se selecciono el modo MOBA");
                SceneLoader.Cargar(JuegoMoba.Escena);
            });
            SP.UI.ButtonSfx.Attach(boton);
            return boton;
        }
    }
}
