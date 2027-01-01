using SP.Mensajeria;
using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI.Modos;

namespace SP.UI.Inicio
{
    // [fase 3] Animacion de logro al elegir un modo (~0,8 s): destello blanco, rayos que giran, el emblema del modo que salta dentro
    // de una medalla dorada, su nombre y el sonido de logro. Todo dibujado por codigo (sin imagenes ni material de terceros).
    // Corre en tiempo real y tapa los toques mientras dura; al terminar se borra sola y llama a alTerminar.
    public sealed class AnimacionDeLogro : MonoBehaviour
    {
        public const string Nombre = "AnimacionDeLogro";
        public const float Duracion = 0.8f;
        public const string Rotulo = "¡MODO ELEGIDO!";

        // Para las pruebas: cuantas se mostraron y de que modo fue la ultima.
        public static int Mostradas { get; private set; }
        public static string UltimoModo { get; private set; } = "";
        public static AnimacionDeLogro Activa { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Mostradas = 0; UltimoModo = ""; Activa = null; }

        Action alTerminar;
        float t;
        Image destello;
        RectTransform medalla, rayos;
        Rayos dibujoDeRayos;
        Text nombre, rotulo;
        CanvasGroup grupo;
        Transform raiz;
        bool terminada;

        public RectTransform Medalla => medalla;
        public Text NombreDelModo => nombre;

        public static void Mostrar(Transform raiz, Modo modo, Action alTerminar)
        {
            Mostradas++;
            UltimoModo = modo.Id;
            Suena.Ui(SfxKind.Logro, 0.8f, 1f);
            // Sin cuadros (pruebas) no hay nada que animar: se sigue de inmediato.
            if (Transiciones.Inmediatas || !Application.isPlaying || raiz == null) { alTerminar?.Invoke(); return; }
            Crear(raiz, modo).alTerminar = alTerminar;
        }

        // La arma (tambien la usan las capturas y la prueba de rectangulos, fuera de Play).
        public static AnimacionDeLogro Crear(Transform raiz, Modo modo)
        {
            var go = PiezasDeMenu.Panel(raiz, Nombre, new Color(0.01f, 0.015f, 0.03f, 0.78f));
            var a = go.AddComponent<AnimacionDeLogro>();
            a.raiz = raiz; a.grupo = go.GetComponent<CanvasGroup>();
            Activa = a;

            var r = new GameObject("Rayos", typeof(RectTransform), typeof(CanvasRenderer), typeof(Rayos));
            r.transform.SetParent(go.transform, false);
            a.rayos = (RectTransform)r.transform;
            a.dibujoDeRayos = r.GetComponent<Rayos>();
            a.dibujoDeRayos.color = new Color(1f, 0.82f, 0.30f, 0.55f); a.dibujoDeRayos.raycastTarget = false;

            var m = new GameObject("Medalla", typeof(RectTransform), typeof(Image));
            m.transform.SetParent(go.transform, false);
            a.medalla = (RectTransform)m.transform;
            var borde = m.GetComponent<Image>(); borde.color = UiKit.Dorado; UiKit.Redondear(borde); borde.raycastTarget = false;
            var fondo = new GameObject("Fondo", typeof(RectTransform), typeof(Image));
            fondo.transform.SetParent(m.transform, false);
            var frt = (RectTransform)fondo.transform;
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = new Vector2(5f, 5f); frt.offsetMax = new Vector2(-5f, -5f);
            var fi = fondo.GetComponent<Image>(); fi.color = modo.Color; UiKit.Redondear(fi); fi.raycastTarget = false;
            var emblema = Dibujo.Crear(fondo.transform, "Emblema", Laminas.Miniatura(modo.Id));
            var ert = emblema.rectTransform;
            ert.anchorMin = Vector2.zero; ert.anchorMax = Vector2.one; ert.offsetMin = new Vector2(5f, 5f); ert.offsetMax = new Vector2(-5f, -5f);

            a.rotulo = PiezasDeMenu.Texto(go.transform, "Rotulo", Rotulo, 20, Color.white);
            a.nombre = PiezasDeMenu.Texto(go.transform, "NombreDelModo", modo.Nombre, 34, UiKit.Dorado);

            var d = new GameObject("Destello", typeof(RectTransform), typeof(Image));
            d.transform.SetParent(go.transform, false);
            var drt = (RectTransform)d.transform;
            drt.anchorMin = Vector2.zero; drt.anchorMax = Vector2.one; drt.offsetMin = drt.offsetMax = Vector2.zero;
            a.destello = d.GetComponent<Image>(); a.destello.color = new Color(1f, 1f, 1f, 0f); a.destello.raycastTarget = false;

            a.Disponer(PiezasDeMenu.Lienzo(raiz));
            go.transform.SetAsLastSibling();
            a.Pintar(Application.isPlaying ? 0f : 0.6f);   // fuera de Play (capturas): a mitad de camino, con todo a la vista
            return a;
        }

        public void Disponer(Vector2 lienzo)
        {
            float k = PiezasDeMenu.Escala(lienzo);
            var tam = new Vector2(250f * k, 160f * k);
            PiezasDeMenu.Poner(medalla, new Vector2(0f, 38f * k), tam);
            PiezasDeMenu.Poner(rayos, new Vector2(0f, 38f * k), new Vector2(520f * k, 520f * k));
            PiezasDeMenu.Poner(rotulo, new Vector2(0f, 38f * k + tam.y * 0.5f + 26f * k), new Vector2(Mathf.Min(lienzo.x - 40f, 600f * k), 30f * k), 20f * k);
            PiezasDeMenu.Poner(nombre, new Vector2(0f, 38f * k - tam.y * 0.5f - 34f * k), new Vector2(Mathf.Min(lienzo.x - 40f, 760f * k), 46f * k), 34f * k);
            if (Application.isPlaying) foreach (var d in GetComponentsInChildren<Dibujo>(true)) d.Recolocar();
        }

        void Start() => Pintar(0f);

        void Update()
        {
            if (terminada) return;
            t += Time.unscaledDeltaTime;
            Pintar(Mathf.Clamp01(t / Duracion));
            if (t < Duracion) return;
            terminada = true;
            if (Activa == this) Activa = null;
            var hecho = alTerminar; alTerminar = null;
            Destroy(gameObject);
            hecho?.Invoke();
        }

        // u = 0..1 de la animacion.
        public void Pintar(float u)
        {
            // Destello: blanco fuerte al empezar que se va en el primer tercio.
            destello.color = new Color(1f, 1f, 1f, 0.85f * Mathf.Clamp01(1f - u / 0.32f));
            // Medalla: entra chica, se pasa y asienta (rebote).
            float e = Mathf.Clamp01(u / 0.55f), s = 1f + 2.2f * Mathf.Pow(e - 1f, 3f) + 1.2f * Mathf.Pow(e - 1f, 2f);
            medalla.localScale = Vector3.one * Mathf.Lerp(0.25f, 1f, s);
            // Rayos: giran y crecen; se apagan al final.
            rayos.localRotation = Quaternion.Euler(0f, 0f, -70f * u);
            rayos.localScale = Vector3.one * Mathf.Lerp(0.5f, 1.1f, Mathf.Clamp01(u / 0.6f));
            var c = dibujoDeRayos.color; c.a = 0.55f * Mathf.Clamp01(u / 0.15f) * Mathf.Clamp01((1f - u) / 0.2f + 0.35f); dibujoDeRayos.color = c;
            float letras = Mathf.Clamp01((u - 0.2f) / 0.25f);
            nombre.color = new Color(UiKit.Dorado.r, UiKit.Dorado.g, UiKit.Dorado.b, letras);
            rotulo.color = new Color(1f, 1f, 1f, letras);
            if (grupo != null) grupo.alpha = Mathf.Clamp01((1f - u) / 0.12f + (u < 0.9f ? 1f : 0f));
        }
    }

    // Abanico de rayos (triangulos desde el centro), para el fondo de la medalla.
    public sealed class Rayos : MaskableGraphic
    {
        public const int Cantidad = 12;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            float radio = Mathf.Min(r.width, r.height) * 0.5f;
            var centro = r.center;
            Color32 adentro = color, afuera = new Color(color.r, color.g, color.b, 0f);
            float paso = Mathf.PI * 2f / Cantidad, medio = paso * 0.22f;
            for (int i = 0; i < Cantidad; i++)
            {
                float a = i * paso;
                int n = vh.currentVertCount;
                vh.AddVert(centro, adentro, Vector2.zero);
                vh.AddVert(centro + new Vector2(Mathf.Cos(a - medio), Mathf.Sin(a - medio)) * radio, afuera, Vector2.zero);
                vh.AddVert(centro + new Vector2(Mathf.Cos(a + medio), Mathf.Sin(a + medio)) * radio, afuera, Vector2.zero);
                vh.AddTriangle(n, n + 1, n + 2);
            }
        }
    }
}
