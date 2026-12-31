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
            var t = SP.Core.RecursosCache.Cargar<Texture2D>("UI/Estilo/" + nombre);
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
            var capas = padre.GetComponent<CapasDeEstilo>();
            if (capas == null) capas = padre.gameObject.AddComponent<CapasDeEstilo>();
            var img = capas.Buscar(nombre);
            if (img == null)
            {
                var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                go.transform.SetParent(padre, false);
                go.GetComponent<LayoutElement>().ignoreLayout = true;
                img = go.GetComponent<Image>();
                img.raycastTarget = false;
                capas.Capas.Add(img);
                if (orden >= 0) go.transform.SetSiblingIndex(orden);
            }
            img.sprite = sprite;
            img.type = sprite != null && sprite.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
            var rt = img.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            var desborde = img.GetComponent<Desborde>();
            if (sobra > 0f)
            {
                if (desborde == null) desborde = img.gameObject.AddComponent<Desborde>();
                desborde.Sobra = sobra;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
            }
            else { rt.offsetMin = new Vector2(-sobra, -sobra); rt.offsetMax = new Vector2(sobra, sobra); }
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

        // Ilustracion a pantalla completa, recortada para cubrir cualquier proporcion (la caja es la de la pantalla: se recorta la textura).
        public static RectTransform Fondo(Transform padre, string nombre, int orden)
        {
            var sprite = Arte(nombre);
            if (padre == null || sprite == null) return null;
            RectTransform t = null;
            foreach (Transform hijo in padre) if (hijo.TryGetComponent<FondoCubriente>(out _)) { t = (RectTransform)hijo; break; }
            if (t == null)
            {
                var go = new GameObject("FondoIlustrado", typeof(RectTransform), typeof(FondoCubriente));
                go.transform.SetParent(padre, false);
                t = (RectTransform)go.transform;
                t.SetSiblingIndex(orden);
                t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero;
                var img = go.GetComponent<FondoCubriente>();
                img.texture = sprite.texture; img.raycastTarget = false;
            }
            return t;
        }
    }

    // Las capas que Estilo le puso a un objeto. La lista es publica para que, al clonar el boton, apunte a las capas del clon.
    public sealed class CapasDeEstilo : MonoBehaviour
    {
        public List<Image> Capas = new List<Image>();

        public Image Buscar(string nombre)
        {
            foreach (var c in Capas) if (c != null && c.name == nombre) return c;
            return null;
        }
    }

    // La textura entera tapa la caja sin deformarse: lo que sobra de ancho o de alto queda afuera, centrado.
    public sealed class FondoCubriente : RawImage
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            var r = rectTransform.rect;
            if (texture != null && r.width > 0f && r.height > 0f)
            {
                float caja = r.width / r.height, imagen = (float)texture.width / texture.height;
                var uv = caja > imagen ? new Rect(0f, (1f - imagen / caja) * 0.5f, 1f, imagen / caja) : new Rect((1f - caja / imagen) * 0.5f, 0f, caja / imagen, 1f);
                // Sin tocar uvRect: asignarlo aca pide otro redibujado en medio del redibujado (error de Unity y, en modo batch, caida).
                Color32 tono = color;
                vh.Clear();
                vh.AddVert(new Vector3(r.xMin, r.yMin), tono, new Vector2(uv.xMin, uv.yMin));
                vh.AddVert(new Vector3(r.xMin, r.yMax), tono, new Vector2(uv.xMin, uv.yMax));
                vh.AddVert(new Vector3(r.xMax, r.yMax), tono, new Vector2(uv.xMax, uv.yMax));
                vh.AddVert(new Vector3(r.xMax, r.yMin), tono, new Vector2(uv.xMax, uv.yMin));
                vh.AddTriangle(0, 1, 2); vh.AddTriangle(2, 3, 0);
                return;
            }
            base.OnPopulateMesh(vh);
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            SetVerticesDirty();
        }
    }

    // Dibuja la imagen (entera o en nueve partes) 'Sobra' mas alla de su caja. La caja queda igual a la del boton: el resplandor es
    // adorno y no cuenta como sitio ocupado ni se pisa con el vecino.
    public sealed class Desborde : BaseMeshEffect
    {
        public float Sobra;

        public override void ModifyMesh(VertexHelper vh)
        {
            var img = graphic as Image;
            if (!IsActive() || img == null || img.sprite == null) return;
            var r = img.rectTransform.rect;
            r = new Rect(r.xMin - Sobra, r.yMin - Sobra, r.width + Sobra * 2f, r.height + Sobra * 2f);
            var borde = img.type == Image.Type.Sliced ? img.sprite.border : Vector4.zero;   // izquierda, abajo, derecha, arriba
            float ancho = img.sprite.rect.width, alto = img.sprite.rect.height;
            float kx = Mathf.Min(1f, r.width / Mathf.Max(1f, borde.x + borde.z)), ky = Mathf.Min(1f, r.height / Mathf.Max(1f, borde.y + borde.w));
            var x = new[] { r.xMin, r.xMin + borde.x * kx, r.xMax - borde.z * kx, r.xMax };
            var y = new[] { r.yMin, r.yMin + borde.y * ky, r.yMax - borde.w * ky, r.yMax };
            var u = new[] { 0f, borde.x / ancho, 1f - borde.z / ancho, 1f };
            var v = new[] { 0f, borde.y / alto, 1f - borde.w / alto, 1f };
            Color32 color = img.color;
            vh.Clear();
            for (int j = 0; j < 3; j++)
                for (int i = 0; i < 3; i++)
                {
                    if (x[i + 1] - x[i] <= 0f || y[j + 1] - y[j] <= 0f) continue;
                    int n = vh.currentVertCount;
                    vh.AddVert(new Vector3(x[i], y[j]), color, new Vector2(u[i], v[j]));
                    vh.AddVert(new Vector3(x[i], y[j + 1]), color, new Vector2(u[i], v[j + 1]));
                    vh.AddVert(new Vector3(x[i + 1], y[j + 1]), color, new Vector2(u[i + 1], v[j + 1]));
                    vh.AddVert(new Vector3(x[i + 1], y[j]), color, new Vector2(u[i + 1], v[j]));
                    vh.AddTriangle(n, n + 1, n + 2); vh.AddTriangle(n + 2, n + 3, n);
                }
        }
    }

    // Pinta una palabra de un Text sin meter etiquetas en su texto. Debe agregarse antes que la sombra.
    public sealed class PalabraDeColor : BaseMeshEffect
    {
        public string Palabra;
        public Color Color;

        public override void ModifyMesh(VertexHelper vh)
        {
            var t = graphic as Text;
            if (!IsActive() || t == null || string.IsNullOrEmpty(Palabra)) return;
            int desde = t.text.IndexOf(Palabra, System.StringComparison.Ordinal);
            if (desde < 0) return;
            // El generador puede no crear cuadros para los espacios: entonces las letras se cuentan sin ellos.
            if (vh.currentVertCount / 4 < t.text.Length)
                for (int i = desde - 1; i >= 0; i--) if (char.IsWhiteSpace(t.text[i])) desde--;
            var vertice = new UIVertex();
            for (int i = desde * 4; i < (desde + Palabra.Length) * 4 && i < vh.currentVertCount; i++)
            {
                vh.PopulateUIVertex(ref vertice, i);
                vertice.color = Color;
                vh.SetUIVertex(vertice, i);
            }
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
