using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Presentation;

namespace SP.UI.Inicio
{
    // [fase 3] Pantalla inicial: SOLO tres botones (JUGAR, CONFIGURACIONES, CRÉDITOS) y, abajo y chico, el aviso de estadisticas
    // anonimas. La pantalla de la fase 2 (columna de seis acciones y una miniatura por modo a la vista) se rehizo por pedido del
    // usuario: los modos, el tutorial y CONTINUAR viven ahora detras de JUGAR.
    public sealed class PantallaInicial : MonoBehaviour
    {
        public const string NombreDelAviso = "AvisoDeMetricas", Subtitulo = "COMANDO TÁCTICO EN PRIMERA PERSONA";

        RectTransform raiz, titulo, linea, subtitulo, panel, version;
        Button jugar, ajustes, creditos;
        Text aviso;
        Vector2 dispuesto;

        public Button Jugar => jugar;
        public Button Ajustes => ajustes;
        public Button Creditos => creditos;
        public Text Aviso => aviso;
        public bool Vertical { get; private set; }
        public Button[] Botones => new[] { jugar, ajustes, creditos };

        public static PantallaInicial Instalar(Transform raiz, Button jugar, Button ajustes, Button creditos)
        {
            if (jugar == null || raiz == null) return null;
            var p = raiz.GetComponent<PantallaInicial>();
            if (p == null) p = raiz.gameObject.AddComponent<PantallaInicial>();
            p.raiz = (RectTransform)raiz; p.jugar = jugar; p.ajustes = ajustes; p.creditos = creditos;
            // Un solo recorrido de los hijos del lienzo (la suite no deja crecer las busquedas por nombre).
            foreach (Transform hijo in raiz)
                switch (hijo.name)
                {
                    case "Title": p.titulo = hijo as RectTransform; break;
                    case "LineaTitulo": p.linea = hijo as RectTransform; break;
                    case "Subtitulo":
                        p.subtitulo = hijo as RectTransform;
                        var st = hijo.GetComponent<Text>();
                        if (st != null) st.text = Subtitulo;   // la escena lo traia sin tilde
                        break;
                    case "PanelBotones": p.panel = hijo as RectTransform; break;
                    case "Version": p.version = hijo as RectTransform; break;
                    case "Consejo": hijo.gameObject.SetActive(false); break;   // hablaba del boton TUTORIAL, que ya no esta suelto
                    case NombreDelAviso: p.aviso = hijo.GetComponent<Text>(); break;
                }
            if (p.aviso == null)
            {
                p.aviso = PiezasDeMenu.Texto(raiz, NombreDelAviso, ConsentimientoDeMetricas.Aviso, 13, new Color(0.70f, 0.75f, 0.84f));
                p.aviso.fontStyle = FontStyle.Normal;
                p.aviso.transform.SetSiblingIndex(jugar.transform.GetSiblingIndex());   // debajo de los carteles que la escena trae al final
            }
            var img = jugar.GetComponent<Image>(); if (img != null) img.color = UiKit.Primario;
            img = ajustes != null ? ajustes.GetComponent<Image>() : null; if (img != null) img.color = UiKit.Neutro;
            img = creditos != null ? creditos.GetComponent<Image>() : null; if (img != null) img.color = UiKit.Neutro;
            foreach (var b in p.Botones) if (b != null) PiezasDeMenu.Reaccion(b);
            p.Navegacion();
            p.Disponer(PiezasDeMenu.Lienzo(raiz));
            UiKit.Elegir(jugar);
            return p;
        }

        // Flechas y mando: solo entre los tres botones (con la navegacion automatica se podia caer en botones que quedan detras).
        void Navegacion()
        {
            var b = Botones;
            for (int i = 0; i < b.Length; i++)
            {
                if (b[i] == null) continue;
                var n = new Navigation { mode = Navigation.Mode.Explicit };
                for (int j = i - 1; j >= 0; j--) if (b[j] != null) { n.selectOnUp = n.selectOnLeft = b[j]; break; }
                for (int j = i + 1; j < b.Length; j++) if (b[j] != null) { n.selectOnDown = n.selectOnRight = b[j]; break; }
                b[i].navigation = n;
            }
        }

        void Update()
        {
            var lienzo = PiezasDeMenu.Lienzo(raiz);
            if ((lienzo - dispuesto).sqrMagnitude > 1f) Disponer(lienzo);
        }

        // Todo centrado: cabecera, los tres botones en columna y el pie. En vertical (celular parado) todo se agranda.
        public void Disponer(Vector2 lienzo)
        {
            dispuesto = lienzo;
            float W = lienzo.x, H = lienzo.y;
            Vertical = PiezasDeMenu.EsVertical(lienzo);
            float k = PiezasDeMenu.EscalaDe(lienzo), aire = 12f * k;

            float arriba = H * 0.5f - 46f * k;   // arriba del titulo va el emblema
            Cabecera(titulo, new Vector2(0f, arriba - 58f * k), new Vector2(Mathf.Min(W - 30f, 760f * k), 72f * k), Mathf.RoundToInt(56f * k));
            PiezasDeMenu.Poner(linea, new Vector2(0f, arriba - 96f * k), new Vector2(360f * k, 3f * k));
            Cabecera(subtitulo, new Vector2(0f, arriba - 116f * k), new Vector2(Mathf.Min(W - 40f, 600f * k), 26f * k), Mathf.RoundToInt(19f * k));
            float techo = arriba - 142f * k;

            // Pie: version en un renglon y el aviso arriba de ella.
            float abajo = -H * 0.5f + 8f * k;
            if (version != null)
            {
                PiezasDeMenu.Poner(version, new Vector2(0f, abajo + 9f * k), new Vector2(Mathf.Min(W - 40f, 300f * k), 18f * k));
                var t = version.GetComponent<Text>();
                if (t != null) { t.fontSize = Mathf.RoundToInt(13f * k); t.alignment = TextAnchor.MiddleCenter; }
                abajo += 20f * k;
            }
            // En vertical el aviso va en varios renglones y con letra mas grande (se lee a ~15 px en un celular).
            float altoAviso = (Vertical ? 78f : 34f) * k;
            PiezasDeMenu.Poner(aviso, new Vector2(0f, abajo + altoAviso * 0.5f), new Vector2(Mathf.Min(W - 60f, 640f * k), altoAviso), (Vertical ? 15f : 13f) * k);
            if (Vertical) aviso.resizeTextMinSize = aviso.fontSize;   // no se achica: la caja esta medida para que entre
            float piso = abajo + altoAviso + 10f * k;

            // Los tres botones, centrados en lo que queda.
            float ancho = Mathf.Min(W - 80f, 320f * k), altoJugar = 76f * k, altoOtro = PiezasDeMenu.AltoDeBoton * k;
            float altoCol = altoJugar + aire + altoOtro + aire + altoOtro;
            float y = Mathf.Min(techo - 14f * k, (techo + piso) * 0.5f + altoCol * 0.5f);
            float inicio = y;
            Fila(jugar, ref y, ancho, altoJugar, aire, 32f * k);
            Fila(ajustes, ref y, ancho, altoOtro, aire, 22f * k);
            Fila(creditos, ref y, ancho, altoOtro, aire, 22f * k);
            float fin = y + aire;
            if (panel != null)
            {
                PiezasDeMenu.Poner(panel, new Vector2(0f, (inicio + fin) * 0.5f), new Vector2(ancho + 28f * k, inicio - fin + 28f * k));
                var img = panel.GetComponent<Image>();
                if (img != null) { img.color = new Color(0f, 0f, 0f, 0f); img.raycastTarget = false; }
            }
            Vestir(k, arriba);
        }

        Image emblema;

        void Vestir(float k, float arriba)
        {
            int orden = int.MaxValue;
            foreach (var rt in new[] { panel, titulo, linea, subtitulo }) if (rt != null) orden = Mathf.Min(orden, rt.GetSiblingIndex());
            if (orden != int.MaxValue) Estilo.Fondo(raiz, "fondo", orden);
            var t = titulo != null ? titulo.GetComponent<Text>() : null;
            if (t != null) { t.supportRichText = true; if (!t.text.Contains("<color")) t.text = t.text.Replace("POINT", "<color=#FFB000>POINT</color>"); Estilo.Letra(t, true, Color.white); }
            Estilo.Letra(subtitulo != null ? subtitulo.GetComponent<Text>() : null, false, Color.white);
            var raya = linea != null ? linea.GetComponent<Image>() : null;
            if (raya != null) raya.color = Estilo.Naranja;
            var estrella = Estilo.Arte("emblema");
            if (estrella != null && titulo != null)
            {
                if (emblema == null) { emblema = Estilo.Capa(raiz, "Emblema", estrella, 0f, -1); emblema.transform.SetSiblingIndex(titulo.GetSiblingIndex()); }
                PiezasDeMenu.Poner(emblema.rectTransform, new Vector2(0f, arriba + 4f * k), new Vector2(96f * k, 60f * k));
            }
            Estilo.Placa(jugar, "btn_primario"); Estilo.Placa(ajustes, "btn_secundario"); Estilo.Placa(creditos, "btn_secundario");
            Estilo.Icono(jugar, "jugar", 30f * k, 40f * k);
            Estilo.Icono(ajustes, "engranaje", 30f * k, 34f * k);
            Estilo.Icono(creditos, "creditos", 32f * k, 34f * k);
            foreach (var b in Botones) if (b != null) foreach (var texto in b.GetComponentsInChildren<Text>(true)) Estilo.Letra(texto, true, Color.white);
            Estilo.Letra(aviso, false, Estilo.TextoSecundario);
        }

        static void Cabecera(RectTransform rt, Vector2 pos, Vector2 caja, int cuerpo)
        {
            if (rt == null) return;
            PiezasDeMenu.Poner(rt, pos, caja);
            var t = rt.GetComponent<Text>();
            if (t != null) { t.fontSize = cuerpo; t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.resizeTextMaxSize = cuerpo; }
        }

        static void Fila(Button b, ref float y, float ancho, float alto, float aire, float cuerpo)
        {
            if (b == null) return;
            var rt = (RectTransform)b.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, y - alto * 0.5f); rt.sizeDelta = new Vector2(ancho, alto);
            int c = Mathf.Max(10, Mathf.RoundToInt(cuerpo));
            foreach (var t in b.GetComponentsInChildren<Text>(true)) { t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = c; }
            y -= alto + aire;
        }
    }
}
