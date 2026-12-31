using UnityEngine;
using UnityEngine.UI;
using SP.Operacion;
using SP.Presentation;
using SP.UI;

namespace SP.Niveles
{
    // Guia permanente de N3-N5: cartel "OBJETIVO n/N · texto" (arriba a la izquierda), rombo con los metros (GuiaDeObjetivo)
    // y marca en el minimapa. El punto sale de SenaleticaDeNivel.Objetivo, el mismo de la baliza.
    public sealed class NivelHud : MonoBehaviour
    {
        DirectorDeNivelBase director;
        CanvasGroup grupo;
        Text titulo, detalle;
        Transform marca;

        public static NivelHud Crear(DirectorDeNivelBase director)
        {
            if (director == null || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return null;
            GuiaDeObjetivo.Asegurar();
            var go = new GameObject("NivelHud");
            go.transform.SetParent(director.transform, false);
            var h = go.AddComponent<NivelHud>();
            h.director = director;
            h.Armar();
            return h;
        }

        void Armar()
        {
            var raiz = new GameObject("CartelDeObjetivo", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            raiz.transform.SetParent(transform, false);
            var cv = raiz.GetComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 30;
            var sc = raiz.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1280f, 720f); UiKit.EscaladoSeguro(sc);
            lienzo = cv; escalador = sc;
            grupo = raiz.GetComponent<CanvasGroup>(); grupo.blocksRaycasts = false; grupo.interactable = false;

            var placa = new GameObject("Placa", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)placa.transform; rt.SetParent(raiz.transform, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            // Mismo panel que OperacionHud (N2): placa, filete, letra y medidas.
            rt.anchoredPosition = new Vector2(20f, -20f); rt.sizeDelta = new Vector2(330f, 74f); rt.localScale = Vector3.one * 0.9f;
            var img = placa.GetComponent<Image>(); img.color = UiKit.Placa; img.raycastTarget = false; UiKit.Redondear(img);
            var filete = new GameObject("Filete", typeof(RectTransform), typeof(Image));
            var frt = (RectTransform)filete.transform; frt.SetParent(rt, false);
            frt.anchorMin = Vector2.zero; frt.anchorMax = new Vector2(0f, 1f); frt.pivot = new Vector2(0f, 0.5f);
            frt.anchoredPosition = Vector2.zero; frt.sizeDelta = new Vector2(4f, 0f);
            var fi = filete.GetComponent<Image>(); fi.color = new Color(1f, 0.82f, 0.3f, 0.95f); fi.raycastTarget = false;
            titulo = Texto(rt, 17, 22f, 22f, new Color(1f, 0.82f, 0.3f));
            detalle = Texto(rt, 18, -10f, 40f, Color.white);
            detalle.resizeTextForBestFit = true; detalle.resizeTextMinSize = 13; detalle.resizeTextMaxSize = 18;

            var m = new GameObject("MarcaDeObjetivo");
            m.transform.SetParent(transform, false);
            marca = m.transform;
            int capa = LayerMask.NameToLayer("Minimap");
            var icono = MinimapIcon.Spawn(marca, DiamondGizmo.ColorObjetivo, capa < 0 ? 8 : capa, 2.6f);
            icono.ConvertirEnTrianguloAnidado(DiamondGizmo.ColorObjetivo);
        }

        static Text Texto(RectTransform padre, int tam, float y, float alto, Color color)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(Text), typeof(Shadow));
            var r = (RectTransform)go.transform; r.SetParent(padre, false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2(0f, y); r.sizeDelta = new Vector2(314f, alto);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(0); t.fontSize = tam; t.fontStyle = FontStyle.Bold; t.color = color;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            return t;
        }

        // sub38: en una pantalla vertical (telefono parado) el cartel a escala de 1280 de ancho queda con letras de 5 px. Ahi el ancho de
        // referencia baja a 640 (el doble de grande); sigue entrando al lado del minimapa.
        Canvas lienzo; CanvasScaler escalador;
        void AjustarAVertical()
        {
            if (lienzo == null || escalador == null) return;
            Vector2 px = lienzo.renderingDisplaySize;
            float ancho = px.y > px.x ? 640f : 1280f;
            if (Mathf.Abs(escalador.referenceResolution.x - ancho) > 0.5f) escalador.referenceResolution = new Vector2(ancho, 720f);
        }

        void Update()
        {
            AjustarAVertical();
            if (director == null || grupo == null) return;
            bool ver = !director.Terminado && director.FaseCruda < director.CantidadDeFases;
            grupo.alpha = !ver ? 0f : UiDeInteraccion.Activa ? UiDeInteraccion.AlfaDelPanel : 1f;
            if (marca.gameObject.activeSelf != ver) marca.gameObject.SetActive(ver);
            if (!ver) return;
            titulo.text = director.TituloDelObjetivo;
            detalle.text = director.TextoObjetivo;
            if (SenaleticaDeNivel.Objetivo(out var p)) marca.position = p;
        }
    }
}
