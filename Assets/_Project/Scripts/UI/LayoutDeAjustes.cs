using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.UI
{
    // Acomoda toda la pantalla de Configuraciones en una sola tarjeta de dos columnas, en tiempo de ejecucion (las posiciones
    // guardadas en la escena no se usan):
    //   izquierda: SONIDO (Volumen, General, VFX, Voces) e INTERFAZ (tamano de HUD y de mirilla, idioma);
    //   derecha:   MIRA Y CONTROL (sensibilidades, invertir eje Y, efectos de camara) y PANTALLA (modo, resolucion + aplicar).
    // Titulo arriba, nota del mando y VOLVER abajo. Las filas tienen alturas fijas y toda la tarjeta se escala para entrar en el
    // area util del canvas; se reaplica cuando cambia el area (resolucion), el idioma o cualquier texto, asi ninguna fila se
    // pisa ni se sale. Antecedentes (ronda 13): etiquetas con Truncate que desaparecian, etiqueta y valor en la misma caja y
    // paneles fuera de pantalla al cambiar la resolucion.
    [DisallowMultipleComponent]
    public class LayoutDeAjustes : MonoBehaviour
    {
        public const float Relleno = 28f, Columna = 410f, Hueco = 36f;
        public const float AnchoTarjeta = Relleno * 2f + Columna * 2f + Hueco;
        public const float FraccionDelArea = 0.96f;
        // En pantallas anchas la tarjeta se reparte en tres columnas: con dos quedaba tan alta que a 540 de alto la letra bajaba a ~9 px.
        public const float ColumnaDeTres = 370f, ProporcionDeTresColumnas = 1.5f;
        // Alturas de fila.
        const float AltoSeccion = 28f, AltoSlider = 52f, AltoInterruptor = 40f, AltoBoton = 38f, HuecoSecciones = 12f, AnchoChip = 68f, HuecoBoton = 6f;

        static readonly string[] Sonido = { "Volumen", "General", "VFX", "Musica", "Voces" };   // PM2: General=Ambiente, VFX=Efectos, + Musica
        static readonly string[] Interfaz = { "Tamaño de HUD", "Tamaño de mirilla" };
        static readonly string[] Control = { "Sensibilidad de mouse", "Sensibilidad de torreta" };
        static readonly string[] Interruptores = { "InvertirEjeY", "EfectosDeCamara" };
        static readonly string[] Dano = { "Daño propio", "Daño enemigo" };   // R13 (T3): seccion DAÑO en la columna derecha

        public struct Resultado
        {
            public float Alto, Escala;
        }

        RectTransform panel;
        Vector2 areaAplicada = new Vector2(-1f, -1f);
        float anchoColumna = Columna, anchoTarjeta = AnchoTarjeta;
        int firma = int.MinValue;
        public Resultado Ultimo { get; private set; }
        public int Aplicaciones { get; private set; }

        struct Fila
        {
            public RectTransform rt;
            public float x, y, w, h;
            public TextAnchor? alineacion;
        }
        readonly List<Fila> filas = new List<Fila>();

        public static LayoutDeAjustes Asegurar(GameObject settingsPanel)
        {
            if (settingsPanel == null) return null;
            var l = settingsPanel.GetComponent<LayoutDeAjustes>();
            if (l == null) l = settingsPanel.AddComponent<LayoutDeAjustes>();
            l.panel = (RectTransform)settingsPanel.transform;
            return l;
        }

        void Awake() { panel = (RectTransform)transform; }
        void OnEnable() { SP.Core.Loc.Cambio += AlCambiarIdioma; firma = int.MinValue; }
        void OnDisable() { SP.Core.Loc.Cambio -= AlCambiarIdioma; }

        // El idioma cambia con F12 o con el boton: el texto del boton IDIOMA y el de los demas se reescriben antes del reacomodo.
        void AlCambiarIdioma()
        {
            if (panel == null) return;
            PanelAjustesExtra.Refrescar(panel);
            firma = int.MinValue;
        }

        void Update()
        {
            if (panel == null || !panel.gameObject.activeInHierarchy) return;
            int f = Firma();
            var area = AreaDelCanvas();
            if (f == firma && (area - areaAplicada).sqrMagnitude < 0.01f) return;
            Aplicar(area);
        }

        int Firma()
        {
            int h = SP.Core.Loc.Actual == SP.Core.Idioma.En ? 7 : 3;
            h = h * 31 + Mathf.RoundToInt(AjustesDeJuego.Escala * 100f);
            // Los numeros de los sliders (*_Value) cambian en cada tic y no mueven ninguna fila: fuera de la firma, si no el panel se
            // reacomodaba (y se corria) mientras se arrastraba un slider.
            foreach (var t in panel.GetComponentsInChildren<Text>(true))
                if (t != null && t.text != null && !t.name.EndsWith("_Value") && !t.name.StartsWith("Info_")) h = h * 31 + t.text.GetHashCode();
            return h;
        }

        public Vector2 AreaDelCanvas()
        {
            var canvas = panel != null ? panel.GetComponentInParent<Canvas>() : null;
            var raiz = canvas != null ? canvas.rootCanvas.transform as RectTransform : null;
            if (raiz != null && raiz.rect.width > 1f && raiz.rect.height > 1f) return raiz.rect.size;
            return new Vector2(960f, 540f);
        }

        public void Aplicar() => Aplicar(AreaDelCanvas());

        public void Aplicar(Vector2 area)
        {
            if (panel == null) panel = (RectTransform)transform;
            areaAplicada = area;
            Aplicaciones++;

            bool tres = area.x >= area.y * ProporcionDeTresColumnas;
            anchoColumna = tres ? ColumnaDeTres : Columna;
            anchoTarjeta = Relleno * 2f + anchoColumna * (tres ? 3 : 2) + Hueco * (tres ? 2 : 1);
            float alto = Acomodar(tres);
            float k = Mathf.Min(1f, area.y * FraccionDelArea / alto, area.x * FraccionDelArea / anchoTarjeta);

            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.sizeDelta = new Vector2(anchoTarjeta, alto);
            panel.anchoredPosition = Vector2.zero;
            panel.localScale = new Vector3(k, k, 1f);

            Ultimo = new Resultado { Alto = alto, Escala = k };
            firma = Firma();
        }

        // ---------------- la tarjeta ----------------
        // Devuelve el alto total. Todo se mide "desde el borde de arriba, hacia abajo" y se traduce al centro del panel.
        float Acomodar(bool tres)
        {
            ArreglarTextos(panel);
            filas.Clear();
            float col = anchoColumna;
            float xIzq = tres ? -(col + Hueco) : -(col + Hueco) * 0.5f, xDer = tres ? 0f : (col + Hueco) * 0.5f, xTres = col + Hueco;
            float anchoInterior = anchoTarjeta - Relleno * 2f;

            var notaTr = SP.Core.BuscarHijo.Ruta(panel, "Nota");
            var nota = notaTr != null ? notaTr.GetComponent<Text>() : null;
            float altoNota = 0f;
            if (nota != null)
            {
                nota.rectTransform.sizeDelta = new Vector2(anchoInterior, 20f);
                altoNota = Mathf.Ceil(nota.preferredHeight) + 4f;
            }

            // 1) titulo
            const float yInicio = 76f;
            Poner("Title", 0f, 16f, anchoInterior, 44f, TextAnchor.MiddleCenter);
            Poner("TituloSep", 0f, 64f, anchoInterior, 2f);

            // Tres bloques que van en la columna que toque segun haya dos o tres.
            float Interfaces(float x, float y)
            {
                y = Seccion("Interfaz", x, y, Interfaz, null);
                y += HuecoBoton;
                foreach (var b in new[] { "Idioma", "Subtitulos", "TamanoSubtitulos", "Ayudas", "Contenido" }) { Poner(b, x, y, col, AltoBoton); y += AltoBoton + HuecoBoton; }
                return y - HuecoBoton;
            }
            float Graficos(float x, float y)
            {
                Poner("Sec_Graficos", x, y, col, 24f, TextAnchor.MiddleLeft);
                Poner("SecSep_Graficos", x, y + 26f, col, 2f);
                y += AltoSeccion;
                Poner("Calidad", x, y, col, AltoBoton); y += AltoBoton + HuecoBoton;
                Poner("Iluminacion", x, y, col, AltoBoton); y += AltoBoton + HuecoBoton;
                Poner("Brillo", x, y, col, AltoBoton);
                return y + AltoBoton;
            }
            float Danos(float x, float y)
            {
                y = Seccion("Dano", x, y, Dano, null);
                y += 4f;
                Poner("RestablecerDano", x, y, col, AltoBoton);
                return y + AltoBoton;
            }
            // Fase 3: PRIVACIDAD (interruptor de estadisticas anonimas y su aviso, que ocupa las lineas que necesite).
            float Privacidad(float x, float y)
            {
                if (SP.Core.BuscarHijo.Ruta(panel, PanelAjustesExtra.FilaEstadisticas + "_Toggle") == null) return y - HuecoSecciones;
                Poner("Sec_" + PanelAjustesExtra.SeccionPrivacidad, x, y, col, 24f, TextAnchor.MiddleLeft);
                Poner("SecSep_" + PanelAjustesExtra.SeccionPrivacidad, x, y + 26f, col, 2f);
                y += AltoSeccion;
                Poner(PanelAjustesExtra.FilaEstadisticas + "_Toggle", x, y + 4f, col, 34f);
                y += AltoInterruptor;
                var avisoTr = SP.Core.BuscarHijo.Ruta(panel, PanelAjustesExtra.AvisoDeEstadisticas);
                var aviso = avisoTr != null ? avisoTr.GetComponent<Text>() : null;
                if (aviso == null) return y;
                aviso.rectTransform.sizeDelta = new Vector2(col, 20f);
                float altoAviso = Mathf.Ceil(aviso.preferredHeight) + 4f;
                Poner(PanelAjustesExtra.AvisoDeEstadisticas, x, y, col, altoAviso, TextAnchor.UpperLeft);
                return y + altoAviso;
            }
            float ControlYPantalla(float x, float y)
            {
                y = Seccion("Control", x, y, Control, Interruptores);
                Poner("HorizonteEstable", x, y + 2f, col, AltoBoton); y += AltoBoton + HuecoBoton;
                Poner("Controles", x, y, col, AltoBoton); y += AltoBoton + HuecoBoton;
                Poner("VerControles", x, y, col, AltoBoton); y += AltoBoton + HuecoSecciones;
                Poner("Sec_Pantalla", x, y, col, 24f, TextAnchor.MiddleLeft);
                Poner("SecSep_Pantalla", x, y + 26f, col, 2f);
                y += AltoSeccion;
                Poner("Pantalla", x, y, col, AltoBoton);
                y += AltoBoton + HuecoBoton;
                Poner("ResolucionLabel", x, y, col, 20f, TextAnchor.MiddleLeft);
                y += 22f;
                const float anchoAplicar = 112f, huecoFila = 8f;
                float anchoLista = col - anchoAplicar - huecoFila;
                Poner("Resolucion", x - col * 0.5f + anchoLista * 0.5f, y, anchoLista, AltoBoton);
                Poner("Aplicar", x + col * 0.5f - anchoAplicar * 0.5f, y, anchoAplicar, AltoBoton);
                return y + AltoBoton;
            }

            // 2) columnas
            float finIzq, finDer;
            if (tres)
            {
                float y1 = Privacidad(xIzq, Danos(xIzq, Seccion("Sonido", xIzq, yInicio, Sonido, null) + HuecoSecciones) + HuecoSecciones);
                float y2 = ControlYPantalla(xDer, yInicio);
                float y3 = Graficos(xTres, Interfaces(xTres, yInicio) + HuecoSecciones);
                finIzq = y1; finDer = Mathf.Max(y2, y3);
            }
            else
            {
                finIzq = Graficos(xIzq, Interfaces(xIzq, Seccion("Sonido", xIzq, yInicio, Sonido, null) + HuecoSecciones) + HuecoSecciones);
                finDer = Privacidad(xDer, Danos(xDer, ControlYPantalla(xDer, yInicio) + HuecoSecciones) + HuecoSecciones);
            }

            float alto = Mathf.Max(finIzq, finDer) + 14f + altoNota + 10f + 50f + 22f;

            // 5) pie: nota y VOLVER
            float yPie = alto - 22f - 50f - 10f - altoNota;
            if (notaTr != null) Poner("Nota", 0f, yPie, anchoInterior, altoNota, TextAnchor.MiddleCenter);
            Poner("BackButton", 0f, alto - 22f - 50f, 260f, 50f);

            foreach (var f in filas)
            {
                Colocar(f.rt, f.x, f.y, f.w, f.h, alto, f.alineacion);
                if (f.rt.GetComponent<Button>() != null)
                    foreach (var et in f.rt.GetComponentsInChildren<Text>(true))
                    {
                        et.resizeTextForBestFit = true; et.resizeTextMinSize = 13; et.resizeTextMaxSize = 20;
                        et.verticalOverflow = VerticalWrapMode.Overflow;
                    }
            }
            return alto;
        }

        void Poner(string nombre, float x, float y, float w, float h, TextAnchor? alineacion = null)
        {
            var rt = SP.Core.BuscarHijo.Ruta(panel, nombre) as RectTransform;
            if (rt != null) filas.Add(new Fila { rt = rt, x = x, y = y, w = w, h = h, alineacion = alineacion });
        }

        // Titulo de seccion con su linea, los sliders (etiqueta, chip con el valor, barra) y los interruptores. Devuelve la y siguiente.
        float Seccion(string id, float x, float y, string[] sliders, string[] interruptores)
        {
            Poner("Sec_" + id, x, y, anchoColumna, 24f, TextAnchor.MiddleLeft);
            Poner("SecSep_" + id, x, y + 26f, anchoColumna, 2f);
            y += AltoSeccion;
            foreach (var n in sliders)
            {
                Poner(n + "_Label", x - AnchoChip * 0.5f - 4f, y, anchoColumna - AnchoChip - 8f, 24f, TextAnchor.MiddleLeft);
                Poner(n + "_Chip", x + anchoColumna * 0.5f - AnchoChip * 0.5f, y, AnchoChip, 24f);
                Poner(n + "_Value", x + anchoColumna * 0.5f - AnchoChip * 0.5f, y, AnchoChip, 24f, TextAnchor.MiddleCenter);
                Poner(n + "_Slider", x, y + 26f, anchoColumna, 24f);
                y += AltoSlider;
            }
            if (interruptores != null)
                foreach (var n in interruptores)
                {
                    Poner(n + "_Toggle", x, y + 4f, anchoColumna, 34f);
                    y += AltoInterruptor;
                }
            return y;
        }

        // Pone un rect por su borde superior (yTop, medido hacia abajo desde el borde de arriba del panel) y su centro x.
        static void Colocar(RectTransform rt, float xCentro, float yTop, float ancho, float alto, float altoPanel, TextAnchor? alineacion)
        {
            if (rt == null) return;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(ancho, alto);
            rt.anchoredPosition = new Vector2(xCentro, altoPanel * 0.5f - yTop - alto * 0.5f);
            var t = rt.GetComponent<Text>();
            if (t != null && alineacion.HasValue) t.alignment = alineacion.Value;
        }

        // Ningun texto se trunca (era la causa de las etiquetas invisibles) y los largos se parten en vez de desbordar.
        static void ArreglarTextos(Transform raiz)
        {
            foreach (var t in raiz.GetComponentsInChildren<Text>(true))
            {
                t.verticalOverflow = VerticalWrapMode.Overflow;
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.raycastTarget = false;
            }
        }

        // ---------------- diagnostico (suite y pruebas) ----------------
        // Devuelve una descripcion por cada defecto; lista vacia = el panel esta bien para esa area.
        public static List<string> Diagnosticar(GameObject settingsPanel, Vector2 area)
        {
            var problemas = new List<string>();
            if (settingsPanel == null) { problemas.Add("sin panel"); return problemas; }
            var l = settingsPanel.GetComponent<LayoutDeAjustes>();
            if (l == null) { problemas.Add("sin LayoutDeAjustes"); return problemas; }
            var r = l.Ultimo;

            float ancho = ((RectTransform)settingsPanel.transform).sizeDelta.x;
            if (ancho * r.Escala > area.x + 0.5f) problemas.Add($"la tarjeta ({ancho * r.Escala:0}) es mas ancha que el area ({area.x:0})");
            if (r.Alto * r.Escala > area.y + 0.5f) problemas.Add($"la tarjeta ({r.Alto * r.Escala:0}) es mas alta que el area ({area.y:0})");

            RevisarPanel((RectTransform)settingsPanel.transform, problemas);
            var medida = MedirFuera(settingsPanel, area);
            if (medida.fuera > 0) problemas.Add($"fuera={medida.fuera} peor={medida.peor:0}%");
            return problemas;
        }

        // Ronda 13 (T3): mide TODOS los graficos activos del panel (no solo los hijos directos) contra el area util del canvas: un rectangulo del
        // tamano 'area' centrado en el padre del panel (donde LayoutDeAjustes lo ancla). fuera = cuantos se salen mas de 1 unidad;
        // peor = el mayor porcentaje de area fuera (0-100).
        public static (int fuera, float peor) MedirFuera(GameObject settingsPanel, Vector2 area)
        {
            if (settingsPanel == null) return (0, 0f);
            var padre = settingsPanel.transform.parent as RectTransform;
            if (padre == null) return (0, 0f);
            var centro = padre.rect.center;
            var limite = Rect.MinMaxRect(centro.x - area.x * 0.5f, centro.y - area.y * 0.5f, centro.x + area.x * 0.5f, centro.y + area.y * 0.5f);
            const float tol = 1f;
            int fuera = 0; float peor = 0f;
            var c = new Vector3[4];
            foreach (var g in settingsPanel.GetComponentsInChildren<Graphic>(false))
            {
                if (g == null || !g.gameObject.activeInHierarchy || g.color.a < 0.01f) continue;
                var txt = g as Text; if (txt != null && string.IsNullOrWhiteSpace(txt.text)) continue;
                g.rectTransform.GetWorldCorners(c);
                var a0 = (Vector2)padre.InverseTransformPoint(c[0]); var a1 = (Vector2)padre.InverseTransformPoint(c[2]);
                float x0 = Mathf.Min(a0.x, a1.x), x1 = Mathf.Max(a0.x, a1.x), y0 = Mathf.Min(a0.y, a1.y), y1 = Mathf.Max(a0.y, a1.y);
                float ar = (x1 - x0) * (y1 - y0); if (ar < 1e-4f) continue;
                if (x0 >= limite.xMin - tol && x1 <= limite.xMax + tol && y0 >= limite.yMin - tol && y1 <= limite.yMax + tol) continue;
                float w = Mathf.Max(0f, Mathf.Min(x1, limite.xMax) - Mathf.Max(x0, limite.xMin)), h = Mathf.Max(0f, Mathf.Min(y1, limite.yMax) - Mathf.Max(y0, limite.yMin));
                float pct = 100f * (1f - w * h / ar);
                fuera++; if (pct > peor) peor = pct;
            }
            return (fuera, peor);
        }

        static bool TieneContenido(RectTransform rt)
        {
            if (rt == null || !rt.gameObject.activeInHierarchy) return false;
            var t = rt.GetComponent<Text>();
            if (t != null) return !string.IsNullOrWhiteSpace(t.text);
            return rt.GetComponent<Slider>() != null || rt.GetComponent<Toggle>() != null || rt.GetComponent<Button>() != null || rt.GetComponent<Dropdown>() != null;
        }

        static Rect CajaEn(RectTransform panel, RectTransform hijo)
        {
            var c = new Vector3[4];
            hijo.GetWorldCorners(c);
            var min = (Vector2)panel.InverseTransformPoint(c[0]);
            var max = (Vector2)panel.InverseTransformPoint(c[2]);
            return Rect.MinMaxRect(Mathf.Min(min.x, max.x), Mathf.Min(min.y, max.y), Mathf.Max(min.x, max.x), Mathf.Max(min.y, max.y));
        }

        static void RevisarPanel(RectTransform panel, List<string> problemas)
        {
            var cajas = new List<(RectTransform rt, Rect caja)>();
            foreach (Transform h in panel)
            {
                var rt = h as RectTransform;
                if (!TieneContenido(rt)) continue;
                cajas.Add((rt, CajaEn(panel, rt)));
            }
            var limite = panel.rect;
            for (int i = 0; i < cajas.Count; i++)
            {
                var (rt, c) = cajas[i];
                if (c.xMin < limite.xMin - 0.5f || c.xMax > limite.xMax + 0.5f || c.yMin < limite.yMin - 0.5f || c.yMax > limite.yMax + 0.5f)
                    problemas.Add($"'{rt.name}' se sale del panel");
                var t = rt.GetComponent<Text>();
                if (t != null)
                {
                    float need = t.preferredHeight;
                    if (need > rt.rect.height + 2f) problemas.Add($"'{rt.name}' necesita {need:0} de alto y tiene {rt.rect.height:0} ('{t.text.Replace('\n', '|')}')");
                }
                for (int j = i + 1; j < cajas.Count; j++)
                    if (c.Overlaps(cajas[j].caja)) problemas.Add($"'{rt.name}' se pisa con '{cajas[j].rt.name}'");
            }
            // Botones y rotulos de interruptor: la etiqueta tiene que caber.
            foreach (Transform h in panel)
            {
                if (!h.gameObject.activeInHierarchy) continue;
                if (h.GetComponent<Button>() == null && h.GetComponent<Toggle>() == null) continue;
                foreach (var et in h.GetComponentsInChildren<Text>())
                {
                    float need = et.preferredHeight;
                    if (need > ((RectTransform)et.transform).rect.height + 2f && et.text.Length > 0)
                        problemas.Add($"la etiqueta de '{h.name}' no cabe ('{et.text}')");
                }
            }
        }
    }
}
