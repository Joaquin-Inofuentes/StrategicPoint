using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SP.UI.Inicio
{
    // Aspecto de las tres primeras pantallas (inicio, pregunta del tutorial y modos): placas de esquinas cortadas, ambar sobre azul
    // noche, iconos blancos e ilustraciones. Solo viste: no cambia medidas, navegacion ni textos de las pantallas.
    public static class Estilo
    {
        public static readonly Color Ambar = new Color(1f, 0.69f, 0f), Naranja = new Color(0.90f, 0.49f, 0f);
        public static readonly Color TextoSecundario = new Color(0.80f, 0.83f, 0.88f);
        static readonly Color Reposo = new Color(0.86f, 0.86f, 0.86f, 1f);   // el brillo al pasar (x1,4) lo lleva al blanco
        public const float Halo = 14f;   // aire que cada placa trae alrededor para el resplandor

        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => cache.Clear();

        public static Sprite Arte(string nombre, float borde = 0f)
        {
            if (cache.TryGetValue(nombre, out var s) && s != null) return s;
            var t = Resources.Load<Texture2D>("UI/Estilo/" + nombre);
            if (t == null) return null;
            s = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * borde);
            s.hideFlags = HideFlags.HideAndDontSave;
            return cache[nombre] = s;
        }

        public static Font Titulo => Fuente("UI/Fuentes/Exo2-ExtraBoldItalic");
        public static Font Cuerpo => Fuente("UI/Fuentes/Exo2-SemiBold");
        static Font Fuente(string ruta) => SP.Core.RecursosCache.Cargar<Font>(ruta);

        public static void Letra(Text t, bool titulo, Color? color = null, bool sombra = true)
        {
            if (t == null) return;
            var f = titulo ? Titulo : Cuerpo;
            if (f != null) { t.font = f; t.fontStyle = FontStyle.Normal; }
            if (color.HasValue) t.color = color.Value;
            if (sombra && t.GetComponent<Shadow>() == null)
            {
                var s = t.gameObject.AddComponent<Shadow>();
                s.effectColor = new Color(0f, 0f, 0f, 0.75f); s.effectDistance = new Vector2(2f, -2f);
            }
        }

        // Hijo decorativo (sin toques). 'sobra' es cuanto se sale del padre por cada lado.
        public static Image Capa(Transform padre, string nombre, Sprite sprite, float sobra, int orden = 0)
        {
            var t = padre.Find(nombre);
            Image img = t != null ? t.GetComponent<Image>() : null;
            if (img == null)
            {
                var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                go.transform.SetParent(padre, false);
                go.GetComponent<LayoutElement>().ignoreLayout = true;
                img = go.GetComponent<Image>();
                img.raycastTarget = false;
                if (orden >= 0) go.transform.SetSiblingIndex(orden);
            }
            img.sprite = sprite;
            img.type = sprite != null && sprite.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
            var rt = img.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(-sobra, -sobra); rt.offsetMax = new Vector2(sobra, sobra);
            return img;
        }

        // El boton conserva su caja (y sus toques); la placa va como primer hijo y es la que se ilumina.
        public static void Placa(Button b, string nombre)
        {
            var sprite = Arte(nombre, 34f);
            if (b == null || sprite == null) return;
            var placa = Capa(b.transform, "Placa", sprite, Halo);
            placa.color = Reposo;
            var propia = b.GetComponent<Image>();
            if (propia != null && b.targetGraphic != placa)
            {
                propia.sprite = null; propia.color = new Color(0f, 0f, 0f, 0f);
                b.targetGraphic.CrossFadeColor(Color.white, 0f, true, true);
                b.targetGraphic = placa;
            }
            var borde = b.GetComponent<Outline>();
            if (borde != null) borde.effectColor = new Color(0f, 0f, 0f, 0f);   // el marco viejo: ahora el elegido es el resplandor
            var marco = b.GetComponent<ResplandorDeElegido>();
            if (marco == null) marco = b.gameObject.AddComponent<ResplandorDeElegido>();
            marco.Usar(Capa(b.transform, "Resplandor", Arte("marco_elegido", 34f), Halo, 1), null);
        }

        public static void Icono(Button b, string nombre, float lado, float desdeLaIzquierda)
        {
            var sprite = Arte("ico_" + nombre);
            if (b == null || sprite == null) return;
            var img = Capa(b.transform, "Icono", sprite, 0f, -1);
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f); rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(lado, lado); rt.anchoredPosition = new Vector2(desdeLaIzquierda, 0f);
        }

        // Ilustracion a pantalla completa, recortada para cubrir cualquier proporcion.
        public static RectTransform Fondo(Transform padre, string nombre, int orden)
        {
            var sprite = Arte(nombre);
            if (padre == null || sprite == null) return null;
            var t = padre.Find("FondoIlustrado") as RectTransform;
            if (t == null)
            {
                var go = new GameObject("FondoIlustrado", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
                go.transform.SetParent(padre, false);
                t = (RectTransform)go.transform;
                t.SetSiblingIndex(orden);
                var img = go.GetComponent<Image>();
                img.sprite = sprite; img.raycastTarget = false;
                var ajuste = go.GetComponent<AspectRatioFitter>();
                ajuste.aspectRatio = sprite.rect.width / sprite.rect.height;
                ajuste.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            }
            return t;
        }
    }

    // Resplandor ambar en la placa o tarjeta elegida (teclado, mando, mouse o dedo).
    public sealed class ResplandorDeElegido : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        Image encendido, apagado;

        public void Usar(Image luz, Image reposo)
        {
            encendido = luz; apagado = reposo;
            var es = EventSystem.current;
            Poner(es != null && es.currentSelectedGameObject == gameObject);
        }

        void Poner(bool si)
        {
            if (encendido != null) encendido.enabled = si;
            if (apagado != null) apagado.enabled = !si;
        }

        public void OnSelect(BaseEventData e) => Poner(true);
        public void OnDeselect(BaseEventData e) => Poner(false);
    }
}
