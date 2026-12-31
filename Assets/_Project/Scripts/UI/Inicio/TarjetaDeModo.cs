using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI.Modos;

namespace SP.UI.Inicio
{
    // Tarjeta de un modo: su miniatura dibujada y el nombre debajo. La usan la pantalla de modos y la pantalla inicial.
    public sealed class TarjetaDeModo : MonoBehaviour
    {
        public const float AltoDelNombre = 0.24f;   // fraccion del alto de la tarjeta

        public Modo Modo { get; private set; }
        public Button Boton { get; private set; }
        public Dibujo Miniatura { get; private set; }
        public Text Nombre { get; private set; }
        public Text Marca { get; private set; }
        Image insignia;
        // Celular parado: el nombre y la marca ocupan mas de la tarjeta para leerse (la tarjeta es ancha y baja).
        public bool Grande;
        Vector2 medida;

        public void PonerMarca(string texto, Color color)
        {
            Marca.text = texto ?? ""; Marca.color = color;
            if (medida.x > 0f) Medir(medida);
        }

        public static TarjetaDeModo Crear(Transform padre, Modo modo, string nombreDelObjeto)
        {
            var go = new GameObject(nombreDelObjeto, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(padre, false);
            var img = go.GetComponent<Image>();
            img.sprite = MilitaryButtonSkin.Shared; img.type = Image.Type.Sliced; img.color = modo.Color;
            var t = go.AddComponent<TarjetaDeModo>();
            t.Modo = modo;
            t.Boton = go.GetComponent<Button>();
            var c = t.Boton.colors;
            c.highlightedColor = c.selectedColor = new Color(1.45f, 1.45f, 1.45f, 1f);
            c.colorMultiplier = 1f;
            t.Boton.colors = c;
            go.AddComponent<BordeDeElegido>().Iniciar();
            ButtonSfx.Attach(t.Boton);

            t.Miniatura = Dibujo.Crear(go.transform, "Miniatura", Laminas.Miniatura(modo.Id));
            t.Nombre = Texto(go.transform, "Nombre", modo.Nombre, Color.white);
            // Insignia (NUEVO / COMPLETADO) en la esquina, sobre una placa oscura: no tapa el dibujo ni se pierde sobre el.
            var placa = new GameObject("Insignia", typeof(RectTransform), typeof(Image));
            placa.transform.SetParent(go.transform, false);
            t.insignia = placa.GetComponent<Image>();
            t.insignia.color = new Color(0.03f, 0.04f, 0.06f, 0.88f); t.insignia.raycastTarget = false; UiKit.Redondear(t.insignia);
            t.Marca = Texto(placa.transform, "Marca", "", UiKit.Dorado);
            placa.SetActive(false);
            t.Medir(new Vector2(180f, 128f));
            return t;
        }

        // Reparte la tarjeta: miniatura arriba (con un margen fino para que se vea el color del modo) y nombre abajo.
        public void Medir(Vector2 tam)
        {
            var rt = (RectTransform)transform;
            medida = tam;
            rt.sizeDelta = tam;
            float margen = Mathf.Max(3f, tam.x * 0.022f), altoNombre = Mathf.Max(16f, tam.y * (Grande ? 0.36f : AltoDelNombre));
            var m = Miniatura.rectTransform;
            m.anchorMin = m.anchorMax = m.pivot = new Vector2(0.5f, 0.5f);
            m.sizeDelta = new Vector2(tam.x - margen * 2f, tam.y - altoNombre - margen * 1.5f);
            m.anchoredPosition = new Vector2(0f, (altoNombre - margen * 0.5f) * 0.5f);
            Miniatura.Recolocar();
            int cuerpo = Mathf.Clamp(Mathf.RoundToInt(altoNombre * 0.62f), 10, Grande ? 64 : 40);
            Caja(Nombre, new Vector2(0f, -tam.y * 0.5f + altoNombre * 0.5f + margen * 0.3f), new Vector2(tam.x - margen * 4f, altoNombre - 2f), cuerpo);
            int cuerpoMarca = Mathf.Clamp(Mathf.RoundToInt(altoNombre * (Grande ? 0.56f : 0.42f)), 9, Grande ? 48 : 30);
            bool hay = !string.IsNullOrEmpty(Marca.text);
            insignia.gameObject.SetActive(hay);
            // Ancho segun el texto (NUEVO es corto; "APAGADO EN CONTENIDO" ocupa casi toda la tarjeta).
            float anchoPlaca = Mathf.Min(tam.x - margen * 2f, Mathf.Max(1, Marca.text.Length) * cuerpoMarca * 0.62f + cuerpoMarca), altoPlaca = cuerpoMarca * 1.5f;
            var prt = insignia.rectTransform;
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(anchoPlaca, altoPlaca);
            prt.anchoredPosition = new Vector2(-tam.x * 0.5f + margen + anchoPlaca * 0.5f, tam.y * 0.5f - margen - altoPlaca * 0.5f);
            Caja(Marca, Vector2.zero, new Vector2(anchoPlaca - 4f, altoPlaca), cuerpoMarca);
            Vestir(tam, altoNombre);
        }

        Image arte, icono, marco, luz;

        // La ilustracion del modo tapa la miniatura dibujada (que queda de respaldo si falta el arte), con su icono y el marco.
        void Vestir(Vector2 tam, float altoNombre)
        {
            var dibujo = Estilo.Arte("modo_" + Modo.Id);
            if (dibujo == null) return;
            var fondo = GetComponent<Image>();
            fondo.sprite = null; fondo.color = new Color(0.04f, 0.06f, 0.09f, 1f);
            if (arte == null) arte = Estilo.Capa(transform, "Arte", dibujo, -2f, Miniatura.transform.GetSiblingIndex() + 1);
            Boton.targetGraphic = arte; arte.color = new Color(0.82f, 0.82f, 0.82f, 1f);
            var signo = Estilo.Arte("ico_" + Modo.Id);
            if (signo != null)
            {
                if (icono == null) { icono = Estilo.Capa(arte.transform, "Icono", signo, 0f, -1); icono.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2f, -2f); }
                float lado = Mathf.Min(tam.x * 0.36f, (tam.y - altoNombre) * 0.56f);
                var rt = icono.rectTransform;
                PiezasDeMenu.Poner(rt, new Vector2(0f, altoNombre * 0.36f), new Vector2(lado, lado));
            }
            if (marco == null) marco = Estilo.Capa(transform, "Marco", Estilo.Arte("marco_tarjeta", 34f), Estilo.Halo, -1);
            if (luz == null) luz = Estilo.Capa(transform, "Resplandor", Estilo.Arte("marco_elegido", 34f), Estilo.Halo, -1);
            insignia.transform.SetAsLastSibling();
            var etiqueta = Estilo.Arte("etiqueta");
            if (etiqueta != null && Marca.text == SP.UI.Modos.PantallaDeModos.TextoNuevo)
            {
                insignia.sprite = etiqueta; insignia.type = Image.Type.Simple; insignia.color = Color.white;
                Marca.color = new Color(0.08f, 0.06f, 0.02f);
            }
            var borde = GetComponent<Outline>();
            if (borde != null) borde.effectColor = new Color(0f, 0f, 0f, 0f);
            var resplandor = GetComponent<ResplandorDeElegido>();
            if (resplandor == null) resplandor = gameObject.AddComponent<ResplandorDeElegido>();
            resplandor.Usar(luz, marco);
            Estilo.Letra(Nombre, true);
            Estilo.Letra(Marca, true, null, false);
        }

        static void Caja(Text t, Vector2 pos, Vector2 caja, int cuerpo)
        {
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = caja;
            t.font = FuentesBelicas.Para(cuerpo); t.fontSize = cuerpo; t.resizeTextMaxSize = cuerpo;
        }

        static Text Texto(Transform padre, string nombre, string texto, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(16); t.text = texto; t.fontStyle = FontStyle.Bold; t.color = color;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 8; t.resizeTextMaxSize = 16;
            return t;
        }
    }

    // Reparto de n tarjetas en una zona: elige las columnas que dejan la tarjeta mas grande sin deformarla.
    public static class Grilla
    {
        public static void Calcular(int n, Vector2 zona, float aire, float anchoSobreAltoIdeal, out int columnas, out Vector2 tarjeta)
        {
            columnas = 1; tarjeta = Vector2.one; float mejor = -1f;
            for (int c = 1; c <= n; c++)
            {
                int filas = (n + c - 1) / c;
                float w = (zona.x - aire * (c - 1)) / c, h = (zona.y - aire * (filas - 1)) / filas;
                if (w <= 0f || h <= 0f) continue;
                float medida = Mathf.Min(w, h * anchoSobreAltoIdeal);
                if (medida > mejor + 0.01f) { mejor = medida; columnas = c; tarjeta = new Vector2(Mathf.Min(w, h * anchoSobreAltoIdeal * 1.15f), Mathf.Min(h, w / (anchoSobreAltoIdeal * 0.82f))); }
            }
        }

        // Centro de la celda i (fila de arriba primero; la ultima fila, si queda corta, va centrada). Origen = centro de la zona.
        public static Vector2 Centro(int i, int n, int columnas, Vector2 tarjeta, float aire)
        {
            int filas = (n + columnas - 1) / columnas, fila = i / columnas, col = i % columnas;
            int enFila = fila == filas - 1 ? n - fila * columnas : columnas;
            return new Vector2((col - (enFila - 1) * 0.5f) * (tarjeta.x + aire), ((filas - 1) * 0.5f - fila) * (tarjeta.y + aire));
        }
    }
}
