using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Dominio;
using SP.Presentation;
using SP.UI;

namespace SP.Estandarte
{
    // Panel del menu: mapa, capturas, rondas, minutos y dificultad (la de Dominio). Se arma por codigo.
    public static class PanelDeBandera
    {
        static GameObject actual;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => actual = null;

        public static GameObject Mostrar(Transform raiz)
        {
            if (actual != null)   // uno solo: se rearma para que los textos digan lo elegido ahora
            {
                if (Application.isPlaying) UnityEngine.Object.Destroy(actual);
                else UnityEngine.Object.DestroyImmediate(actual);
            }
            var font = FuentesBelicas.Para(0);
            var panel = actual = new GameObject("PanelBandera", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(raiz, false);
            panel.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 1f);
            var rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;

            Texto(panel.transform, font, "CAPTURA LA BANDERA", 34, 0.91f, 860f, Color.white);
            Texto(panel.transform, font, "Roba su bandera y traela a tu base con la tuya en casa. Si el portador cae, queda en el piso.", 18, 0.84f, 900f, UiKit.TextoSuave);
            Opcion(panel, font, 0.74f, () => "MAPA: " + AjustesDeBandera.NombresDeMapa[AjustesDeBandera.Mapa],
                () => AjustesDeBandera.Mapa = (AjustesDeBandera.Mapa + 1) % AjustesDeBandera.Escenas.Length);
            Opcion(panel, font, 0.645f, () => "CAPTURAS POR RONDA: " + AjustesDeBandera.CapturasPorRonda,
                () => AjustesDeBandera.CapturasPorRonda = AjustesDeBandera.Siguiente(AjustesDeBandera.Capturas, AjustesDeBandera.CapturasPorRonda));
            Opcion(panel, font, 0.55f, () => "RONDAS PARA GANAR: " + AjustesDeBandera.RondasParaGanar,
                () => AjustesDeBandera.RondasParaGanar = AjustesDeBandera.Siguiente(AjustesDeBandera.Rondas, AjustesDeBandera.RondasParaGanar));
            Opcion(panel, font, 0.455f, () => "MINUTOS POR RONDA: " + AjustesDeBandera.MinutosPorRonda,
                () => AjustesDeBandera.MinutosPorRonda = AjustesDeBandera.Siguiente(AjustesDeBandera.Minutos, AjustesDeBandera.MinutosPorRonda));
            Opcion(panel, font, 0.36f, () => "DIFICULTAD: " + Dificultad.Datos(AjustesDePartida.Dificultad).Nombre,
                () => AjustesDePartida.Dificultad = (NivelDificultad)(((int)AjustesDePartida.Dificultad + 1) % 3));

            var empezar = Boton(panel, font, "EMPEZAR", 0.22f, new Vector2(380f, 56f), 28, UiKit.Primario, () =>
            {
                var escena = AjustesDeBandera.Escenas[AjustesDeBandera.Mapa];
                GameLog.Line("Se selecciono Captura la bandera: " + escena);
                SceneLoader.Cargar(escena);
            });
            Boton(panel, font, "VOLVER", 0.09f, new Vector2(190f, 46f), 22, new Color(0.3f, 0.3f, 0.34f), () => panel.SetActive(false));
            UiKit.Elegir(empezar.GetComponentInParent<Button>());
            return panel;
        }

        static void Opcion(GameObject panel, Font font, float alto, Func<string> texto, Action cambiar)
        {
            Text etiqueta = null;
            etiqueta = Boton(panel, font, texto() + "   >", alto, new Vector2(420f, 44f), 21, UiKit.Neutro, () => { cambiar(); etiqueta.text = texto() + "   >"; });
        }

        static Text Boton(GameObject panel, Font font, string texto, float alto, Vector2 tamano, int cuerpo, Color color, Action alTocar)
        {
            var go = new GameObject("Boton", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(panel.transform, false);
            go.GetComponent<Image>().color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, alto);
            rt.sizeDelta = tamano;
            var t = Texto(go.transform, font, texto, cuerpo, 0.5f, tamano.x - 10f, Color.white);
            var b = go.GetComponent<Button>();
            b.onClick.AddListener(() => alTocar());
            ButtonSfx.Attach(b);
            return t;
        }

        static Text Texto(Transform padre, Font font, string texto, int cuerpo, float alto, float ancho, Color color)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, alto);
            rt.sizeDelta = new Vector2(ancho, cuerpo + 14f);
            var t = go.GetComponent<Text>();
            t.font = font; t.fontSize = cuerpo; t.text = texto; t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
            return t;
        }
    }
}
