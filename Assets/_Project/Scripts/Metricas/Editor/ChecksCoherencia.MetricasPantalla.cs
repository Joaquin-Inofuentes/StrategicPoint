using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Metricas;
using SP.Mision;
using SP.Presentation;

namespace SP.EditorTools
{
    // Fase 3 (sub43): la fila "¡NUEVO RÉCORD!" es una fila mas en la pantalla comun de resultado. Todo entra: con la tabla
    // mas larga posible (fila de la Operacion + fila de record + todas las demas) la tabla queda dentro de la pantalla y
    // por encima de los botones en los cinco tamaños del pedido.
    public static partial class ChecksCoherencia
    {
        static readonly (int ancho, int alto, string nombre)[] PantallasDelPedido =
        {
            (1280, 720, "1280x720"), (960, 540, "960x540"), (1920, 1080, "1920x1080"), (844, 390, "celular apaisado 844x390"), (390, 844, "celular vertical 390x844"),
        };

        [Coherencia("MET-PAN-01 la pantalla de resultado con la fila de nuevo record entra entera y no pisa los botones en 1280x720, 960x540, 1920x1080, 844x390 y 390x844")]
        public static List<string> Met_PantallaDeRecord()
        {
            var fallas = new List<string>();
            foreach (var (ancho, alto, nombre) in PantallasDelPedido)
            {
                // El lienzo del resultado se diagrama en 960x540 y se ata al lado mas justo (UiKit.EscaladoSeguro): mide al menos 960x540.
                float escala = Mathf.Min(ancho / 960f, alto / 540f);
                var medida = new Vector2(ancho / escala, alto / escala);
                var raiz = new GameObject("met_pan_lienzo", typeof(RectTransform), typeof(Canvas));
                try
                {
                    raiz.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
                    var rr = (RectTransform)raiz.transform;
                    rr.sizeDelta = medida;
                    var panel = Hijo(raiz.transform, "VictoryPanel");
                    panel.anchorMin = Vector2.zero; panel.anchorMax = Vector2.one; panel.offsetMin = panel.offsetMax = Vector2.zero;
                    panel.gameObject.AddComponent<Image>().color = new Color(0.1f, 0.5f, 0.1f, 1f);
                    Hijo(panel, "Title").gameObject.AddComponent<Text>().text = "GANASTE";
                    var stats = Hijo(panel, "Stats").gameObject.AddComponent<Text>();
                    var reintentar = Boton(panel, "RetryButton");
                    var salir = Boton(panel, "ExitButton");

                    var filas = new List<EstadisticasDeMision.Fila>
                    {
                        new EstadisticasDeMision.Fila { Etiqueta = EstadisticasDeMision.EtiquetaNivel1Completado, Valor = "COMPLETADO", Numero = -1, Destacada = true },
                        new EstadisticasDeMision.Fila { Etiqueta = Partida.TextoDeRecord, Valor = "12500 PUNTOS", Numero = -1, Destacada = true },
                    };
                    foreach (var e in new[] { "SUPERVIVIENTES", "BAJAS ENEMIGAS", "   por vos", "   por tus aliados", "MEJOR SOLDADO", "TUS MUERTES", "CAIDOS DE LA ESCUADRA", "VEHICULOS DESTRUIDOS", "HEADSHOTS", "PUNTERIA", "TIEMPO" })
                        filas.Add(new EstadisticasDeMision.Fila { Etiqueta = e, Valor = "{0}", Numero = 3 });

                    var rutina = PantallaDeResultado.Animar(panel.gameObject, filas, stats, 92f);
                    rutina.MoveNext();   // el armado (botones, tabla y su escala) ocurre antes de la primera espera
                    Canvas.ForceUpdateCanvases();

                    var tabla = panel.Find("Resumen") as RectTransform;
                    if (tabla == null) { fallas.Add(nombre + ": no se armo la tabla"); continue; }
                    if (tabla.childCount < filas.Count) fallas.Add($"{nombre}: la tabla tiene {tabla.childCount} filas de {filas.Count}");
                    var lienzo = Caja(rr, rr);
                    var t = Caja(tabla, rr);
                    float techo = Mathf.Max(Caja(reintentar, rr).yMax, Caja(salir, rr).yMax);
                    if (t.xMin < lienzo.xMin - 0.5f || t.xMax > lienzo.xMax + 0.5f) fallas.Add($"{nombre}: la tabla se sale de ancho ({t.xMin:0}..{t.xMax:0} en un lienzo de {lienzo.xMin:0}..{lienzo.xMax:0})");
                    if (t.yMax > lienzo.yMax + 0.5f) fallas.Add($"{nombre}: la tabla se sale por arriba");
                    if (t.yMin < techo - 0.5f) fallas.Add($"{nombre}: la tabla baja hasta {t.yMin:0} y los botones llegan a {techo:0}: se pisan");
                    foreach (var b in new[] { reintentar, salir })
                    {
                        var c = Caja(b, rr);
                        if (c.xMin < lienzo.xMin - 0.5f || c.xMax > lienzo.xMax + 0.5f || c.yMin < lienzo.yMin - 0.5f) fallas.Add($"{nombre}: el boton {b.name} se sale de la pantalla");
                    }
                    if (Caja(reintentar, rr).xMax > Caja(salir, rr).xMin + 0.5f) fallas.Add($"{nombre}: los botones se pisan entre si");
                }
                catch (Exception e) { fallas.Add(nombre + ": excepcion " + e.Message); }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(raiz);
                    typeof(PantallaDeResultado).GetProperty(nameof(PantallaDeResultado.Animando)).SetValue(null, false);   // la rutina quedo a medias a proposito
                }
            }
            return fallas;
        }

        static RectTransform Hijo(Transform padre, string nombre)
        {
            var r = new GameObject(nombre, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(padre, false);
            return r;
        }

        static RectTransform Boton(Transform padre, string nombre)
        {
            var b = Hijo(padre, nombre);
            b.gameObject.AddComponent<Image>();
            b.gameObject.AddComponent<Button>();
            Hijo(b, "Text").gameObject.AddComponent<Text>().text = nombre;
            return b;
        }

        // Rectangulo de 'r' en el espacio local de 'raiz' (con su escala y la de sus padres).
        static Rect Caja(RectTransform r, RectTransform raiz)
        {
            var e = new Vector3[4];
            r.GetWorldCorners(e);
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var p in e)
            {
                var l = raiz.InverseTransformPoint(p);
                x0 = Mathf.Min(x0, l.x); y0 = Mathf.Min(y0, l.y); x1 = Mathf.Max(x1, l.x); y1 = Mathf.Max(y1, l.y);
            }
            return Rect.MinMaxRect(x0, y0, x1, y1);
        }
    }
}
