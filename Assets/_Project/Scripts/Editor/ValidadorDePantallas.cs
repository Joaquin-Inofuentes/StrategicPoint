using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;

namespace SP.EditorTools
{
    // Reglas de una pantalla ya dibujada: texto cortado, encimado, fuera de la zona segura, letra chica y boton chico para el dedo.
    // Las dos ultimas solo en tactil (en computadora no cambia lo que se ve).
    public static class ValidadorDePantallas
    {
        public struct Falla { public string Tipo, Ruta, Detalle; }

        struct Pieza { public Text T; public Rect R; public int Orden; public string Ruta; }
        struct Tapa { public Rect R; public int Orden; public Transform T; }

        static readonly List<string> informe = new List<string>();
        static bool tactilDeLaMedida;

        // Antes de dibujar cada medida: modo celular (y una muesca a los costados o arriba) salvo en las dos de computadora.
        public static void Modo(int ancho, int alto)
        {
            bool tactil = !((ancho == 1280 && alto == 720) || (ancho == 1920 && alto == 1080));
            float muesca = tactil && Mathf.Max(ancho, alto) >= 1.6f * Mathf.Min(ancho, alto) ? Mathf.Round(Mathf.Min(ancho, alto) * 48f / 720f) : 0f;
            tactilDeLaMedida = tactil;
            EscalaDeUi.TactilDePrueba = tactil;
            EscalaDeUi.MargenesDePrueba = alto > ancho ? new Vector4(0f, 0f, 0f, muesca) : new Vector4(muesca, 0f, muesca, 0f);
        }

        public static void Preparar(int ancho, int alto)
        {
            EscalaDeUi.Adoptar();
            // El CanvasScaler recalcula en su Update: se fuerza para medir con la escala de ESTA medida y no con la anterior.
            var recalcular = typeof(CanvasScaler).GetMethod("Handle", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            foreach (var cs in Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Exclude)) recalcular?.Invoke(cs, null);
            Canvas.ForceUpdateCanvases();
            foreach (var l in Object.FindObjectsByType<EscalaDeLienzo>(FindObjectsInactive.Exclude)) l.Aplicar();
            foreach (var p in Object.FindObjectsByType<PanelConZoomTactil>(FindObjectsInactive.Exclude)) p.LateUpdate();
            var registro = GameObject.Find("SesionLog_Indicador");
            if (registro != null && tactilDeLaMedida) registro.GetComponent<Canvas>().enabled = false;
            else if (registro != null) registro.GetComponent<Canvas>().enabled = true;
            var aviso = Object.FindFirstObjectByType<AvisoDeGiro>();
            if (aviso != null) aviso.Refrescar();
        }

        public static void Anotar(string pantalla, Camera camara, int ancho, int alto)
        {
            foreach (var l in Object.FindObjectsByType<EscalaDeLienzo>(FindObjectsInactive.Exclude)) l.Aplicar();   // con la escala ya asentada
            foreach (var f in Revisar(camara, ancho, alto, EscalaDeUi.TactilDePrueba == true))
                informe.Add($"{pantalla}\t{ancho}x{alto}\t{f.Tipo}\t{f.Ruta}\t{f.Detalle}");
        }

        // Deja fallas.tsv junto a las fotos; devuelve cuantas hay (la corrida sale con 1 si hay alguna).
        public static int Informar(string carpeta)
        {
            System.IO.File.WriteAllLines(carpeta + "/fallas.tsv", informe);
            foreach (var g in informe.GroupBy(l => l.Split('\t')[2])) Debug.Log($"[Pantallas] {g.Key}: {g.Count()}");
            Debug.Log($"[Pantallas] {informe.Count} fallas");
            return informe.Count;
        }

        public static List<Falla> Revisar(Camera camara, int ancho, int alto, bool tactil)
        {
            var fallas = new List<Falla>();
            var textos = new List<Pieza>();
            var tapas = new List<Tapa>();
            var botones = new List<(Selectable b, int orden, string ruta)>();
            int orden = 0;
            var lienzos = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude)
                .Where(c => c.isRootCanvas && c.enabled && c.renderMode != RenderMode.WorldSpace && c.name != "__fondoMundo")
                .OrderBy(c => c.sortingOrder).ToList();
            foreach (var c in lienzos) Recorrer(c.transform, 1f, new Rect(0, 0, ancho, alto), c, camara, ref orden, textos, tapas, botones);

            var s = EscalaDeUi.ZonaSegura(ancho, alto);
            float letra = EscalaDeUi.LetraMinimaPx(ancho, alto), dedo = EscalaDeUi.BotonMinimoPx(ancho, alto);
            var visibles = textos.Where(p => !Tapado(p.R, p.Orden, p.T.transform, tapas)).ToList();
            foreach (var p in visibles)
            {
                var t = p.T;
                void F(string tipo, string d) => fallas.Add(new Falla { Tipo = tipo, Ruta = p.Ruta, Detalle = d + " «" + Corto(t.text) + "»" });
                var caja = t.rectTransform.rect;
                if (t.verticalOverflow == VerticalWrapMode.Truncate && !t.resizeTextForBestFit && t.preferredHeight > caja.height + 2f && Generar(t).characterCountVisible < SinMarcas(t.text).TrimEnd().Length)
                    F("cortado", $"alto {caja.height:0} de {t.preferredHeight:0}");
                bool recorre = t.GetComponentInParent<PanelConZoomTactil>() != null && tactil;   // lo de arriba y abajo se alcanza arrastrando
                if (p.R.xMin < s.xMin - 2f || p.R.xMax > s.xMax + 2f || (!recorre && (p.R.yMin < s.yMin - 2f || p.R.yMax > s.yMax + 2f)))
                    F("fuera", $"{p.R.xMin:0},{p.R.yMin:0} {p.R.width:0}x{p.R.height:0}");
                if (tactil)
                {
                    float u = t.resizeTextForBestFit ? Generar(t).fontSizeUsedForBestFit / Mathf.Max(0.01f, t.pixelsPerUnit) : t.fontSize;
                    float px = u * t.canvas.rootCanvas.scaleFactor * Mathf.Abs(t.transform.localScale.y);
                    if (px < letra - 1f) F("letra", $"{px:0.0} px < {letra:0.0}");
                }
            }
            for (int i = 0; i < visibles.Count; i++)
                for (int j = i + 1; j < visibles.Count; j++)
                {
                    Rect a = visibles[i].R, b = visibles[j].R;
                    float w = Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin), h = Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin);
                    if (w <= 3f || h <= 3f || w * h < 0.12f * Mathf.Min(a.width * a.height, b.width * b.height)) continue;
                    if (visibles[i].T.text == visibles[j].T.text && Vector2.Distance(a.center, b.center) < 4f) continue;   // sombra dibujada aparte
                    fallas.Add(new Falla { Tipo = "encimado", Ruta = visibles[i].Ruta, Detalle = $"con {visibles[j].Ruta} «{Corto(visibles[i].T.text)}» / «{Corto(visibles[j].T.text)}»" });
                }
            if (tactil)
                foreach (var (b, o, ruta) in botones)
                {
                    var g = b.targetGraphic;
                    var r = EnPantalla(g.rectTransform, g.rectTransform.rect, camara);
                    if (Tapado(r, o, g.transform, tapas)) continue;
                    float k = Mathf.Abs(g.rectTransform.lossyScale.x / Mathf.Max(0.0001f, g.canvas.rootCanvas.transform.lossyScale.x));
                    var pad = g.raycastPadding * (k * g.canvas.rootCanvas.scaleFactor);
                    float w = r.width - pad.x - pad.z, h = r.height - pad.y - pad.w;
                    if (w < dedo - 1f || h < dedo - 1f) fallas.Add(new Falla { Tipo = "boton", Ruta = ruta, Detalle = $"{w:0}x{h:0} px < {dedo:0} (margen {pad.x:0},{pad.y:0})" });
                }
            return fallas;
        }

        static void Recorrer(Transform t, float alfa, Rect recorte, Canvas lienzo, Camera camara, ref int orden, List<Pieza> textos, List<Tapa> tapas, List<(Selectable, int, string)> botones)
        {
            if (!t.gameObject.activeInHierarchy) return;
            if (t.TryGetComponent<CanvasGroup>(out var g)) alfa = g.ignoreParentGroups ? g.alpha : alfa * g.alpha;
            if (alfa < 0.05f) return;
            orden++;
            if (t is RectTransform rt)
            {
                if (t.TryGetComponent<Image>(out var img) && img.enabled && img.color.a * alfa > 0.6f && (img.sprite == null || img.type == Image.Type.Sliced))
                    tapas.Add(new Tapa { R = Cruce(EnPantalla(rt, rt.rect, camara), recorte), Orden = orden, T = t });
                if (t.TryGetComponent<Text>(out var tx) && tx.enabled && tx.color.a * alfa > 0.1f && !string.IsNullOrWhiteSpace(tx.text))
                {
                    var r = Cruce(Glifos(tx, camara), recorte);
                    if (r.width > 1f && r.height > 1f) textos.Add(new Pieza { T = tx, R = r, Orden = orden, Ruta = Ruta(t) });
                }
                if (t.TryGetComponent<Selectable>(out var b) && b.IsInteractable() && b.targetGraphic != null && b.targetGraphic.raycastTarget && !(b is Scrollbar))
                {
                    var r = Cruce(EnPantalla(rt, rt.rect, camara), recorte);
                    if (r.width > 1f && r.height > 1f) botones.Add((b, orden, Ruta(t)));
                }
                if (t.TryGetComponent<RectMask2D>(out _) || t.TryGetComponent<Mask>(out _)) recorte = Cruce(EnPantalla(rt, rt.rect, camara), recorte);
            }
            foreach (Transform h in t) Recorrer(h, alfa, recorte, lienzo, camara, ref orden, textos, tapas, botones);
        }

        static bool Tapado(Rect r, int orden, Transform quien, List<Tapa> tapas) =>
            tapas.Any(a => a.Orden > orden && !a.T.IsChildOf(quien) && a.R.Contains(r.center));

        // El texto se genera de nuevo con la escala de esta medida (el generador guardado puede ser de la anterior).
        static TextGenerator Generar(Text t)
        {
            var g = new TextGenerator();
            g.Populate(t.text, t.GetGenerationSettings(t.rectTransform.rect.size));
            return g;
        }

        static Rect Glifos(Text t, Camera camara)
        {
            var v = Generar(t).verts;
            var caja = t.rectTransform.rect;
            if (v.Count < 4) return EnPantalla(t.rectTransform, caja, camara);
            float k = 1f / Mathf.Max(0.01f, t.pixelsPerUnit);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = -min;
            for (int i = 0; i + 3 < v.Count; i += 4)
            {
                Vector2 a = v[i].position, c = v[i + 2].position;
                if (Mathf.Abs(a.x - c.x) < 0.5f || Mathf.Abs(a.y - c.y) < 0.5f) continue;   // espacios
                min = Vector2.Min(min, Vector2.Min(a, c) * k); max = Vector2.Max(max, Vector2.Max(a, c) * k);
            }
            if (min.x > max.x) return new Rect();
            return EnPantalla(t.rectTransform, Rect.MinMaxRect(min.x, min.y, max.x, max.y), camara);
        }

        static Rect EnPantalla(RectTransform rt, Rect local, Camera camara)
        {
            Vector2 a = RectTransformUtility.WorldToScreenPoint(camara, rt.TransformPoint(local.min));
            Vector2 b = RectTransformUtility.WorldToScreenPoint(camara, rt.TransformPoint(local.max));
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        static Rect Cruce(Rect a, Rect b)
        {
            float x = Mathf.Max(a.xMin, b.xMin), y = Mathf.Max(a.yMin, b.yMin);
            return new Rect(x, y, Mathf.Max(0f, Mathf.Min(a.xMax, b.xMax) - x), Mathf.Max(0f, Mathf.Min(a.yMax, b.yMax) - y));
        }

        static string SinMarcas(string s) => System.Text.RegularExpressions.Regex.Replace(s, "<[^>]+>", "");
        static string Corto(string s) { s = SinMarcas(s).Replace('\n', ' ').Trim(); return s.Length > 32 ? s.Substring(0, 32) + "…" : s; }
        static string Ruta(Transform t)
        {
            var p = t.name;
            for (int i = 0; i < 3 && t.parent != null; i++) { t = t.parent; p = t.name + "/" + p; }
            return p;
        }
    }
}
