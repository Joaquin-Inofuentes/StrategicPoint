using UnityEngine;
using UnityEngine.UI;
using SP.Combat;
using SP.Efectos;
using SP.Presentation;
using SP.UI;

namespace SP.Estandarte
{
    // Marcador del modo arriba al centro (reemplaza la barra de puestos de Dominio): capturas, rondas, reloj, donde esta cada
    // bandera y el resultado. La tienda, las ordenes y el minimapa son los de Dominio.
    public class HudDeBandera : MonoBehaviour
    {
        BanderaDirector director;
        Font fuente;
        Text propio, rival, reloj, estadoPropio, estadoRival, resultado;
        GameObject raiz, panelResultado;
        Canvas lienzo;
        float hasta;

        public string TextoMarcador => propio != null ? propio.text + " | " + rival.text : "";
        public string TextoEstado => estadoPropio != null ? estadoPropio.text + " | " + estadoRival.text : "";
        public bool ResultadoVisible => panelResultado != null && panelResultado.activeSelf;

        public void Configurar(BanderaDirector d)
        {
            director = d;
            if (raiz != null) return;
            fuente = FuentesBelicas.Para(0);
            raiz = new GameObject("SP_BanderaHud", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            raiz.transform.SetParent(transform, false);
            var canvas = raiz.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 58;
            var escala = raiz.GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(960f, 540f);
            escala.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            var barra = Caja(raiz.transform, "Marcador", new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(560f, 78f), UiKit.Placa);
            propio = Texto(barra, 19, new Vector2(-180f, -5f), new Vector2(190f, 46f), PaletaDeCampo.Aliado);
            rival = Texto(barra, 19, new Vector2(180f, -5f), new Vector2(190f, 46f), PaletaDeCampo.Enemigo);
            reloj = Texto(barra, 22, new Vector2(0f, -10f), new Vector2(170f, 34f), Color.white);
            estadoPropio = Texto(barra, 13, new Vector2(-140f, -54f), new Vector2(270f, 20f), Color.white);
            estadoRival = Texto(barra, 13, new Vector2(140f, -54f), new Vector2(270f, 20f), Color.white);
            var fin = Caja(raiz.transform, "Resultado", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 190f), UiKit.Placa);
            resultado = Texto(fin, 28, new Vector2(0f, -10f), new Vector2(540f, 170f), Color.white);
            resultado.supportRichText = true;
            panelResultado = fin.gameObject;
            panelResultado.SetActive(false);
            Refrescar();
        }

        void Update()
        {
            if (lienzo == null && raiz != null) lienzo = raiz.GetComponent<Canvas>();
            SP.UI.Modos.EstiloDeModo.ApartarHud(lienzo);
            if ((hasta -= Time.unscaledDeltaTime) > 0f) return;
            hasta = 0.2f;
            Refrescar();
        }

        public void Refrescar()
        {
            var p = director != null ? director.Partida : null;
            if (p == null || raiz == null) return;
            propio.text = "VOS " + p.Capturas(TeamId.Player) + "/" + p.CapturasPorRonda + "\nRONDAS " + p.Rondas(TeamId.Player) + "/" + p.RondasParaGanar;
            rival.text = "ENEMIGO " + p.Capturas(TeamId.Enemy) + "/" + p.CapturasPorRonda + "\nRONDAS " + p.Rondas(TeamId.Enemy) + "/" + p.RondasParaGanar;
            int s = Mathf.CeilToInt(p.Restante);
            reloj.text = p.Fase == FaseDeBandera.Intermedio ? "DESCANSO"
                : (p.Fase == FaseDeBandera.MuerteSubita ? "SUBITA " : "R" + p.Ronda + "  ") + (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
            reloj.color = p.Fase == FaseDeBandera.MuerteSubita ? PaletaDeCampo.Objetivo : Color.white;
            estadoPropio.text = Estado("TUYA", p.De(TeamId.Player), director.Portador(TeamId.Player));
            estadoRival.text = Estado("SUYA", p.De(TeamId.Enemy), director.Portador(TeamId.Enemy));
            bool fin = p.Fase == FaseDeBandera.Terminada;
            panelResultado.SetActive(fin);
            if (!fin) return;
            bool gane = p.Ganador == TeamId.Player;
            resultado.text = "<size=46>" + (gane ? "VICTORIA" : "DERROTA") + "</size>\nRONDAS " + p.Rondas(TeamId.Player) + " - " + p.Rondas(TeamId.Enemy)
                + "\n<size=18>CAPTURAS " + p.CapturasTotales(TeamId.Player) + " - " + p.CapturasTotales(TeamId.Enemy) + "</size>";
            resultado.color = gane ? PaletaDeCampo.Aliado : PaletaDeCampo.Enemigo;
        }

        static string Estado(string de, Estandarte e, SP.Actors.Soldier portador)
            => de + ": " + (e.Estado == EstadoDeEstandarte.EnBase ? "EN LA BASE"
                : e.Estado == EstadoDeEstandarte.Tirado ? "EN EL PISO " + Mathf.CeilToInt(e.RelojTirado) + " S"
                : "LA LLEVA " + (portador != null && portador.Team == TeamId.Player ? "UNO TUYO" : "UN ENEMIGO"));

        static RectTransform Caja(Transform padre, string nombre, Vector2 ancla, Vector2 posicion, Vector2 tamano, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            UiKit.Redondear(img);
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = ancla;
            rt.anchoredPosition = posicion;
            rt.sizeDelta = tamano;
            return rt;
        }

        Text Texto(RectTransform padre, int cuerpo, Vector2 posicion, Vector2 tamano, Color color)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(Text), typeof(Outline));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = posicion;
            rt.sizeDelta = tamano;
            var t = go.GetComponent<Text>();
            t.font = fuente; t.fontSize = cuerpo; t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 8; t.resizeTextMaxSize = cuerpo;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            TextoSoloMision.Permitir(t);
            return t;
        }
    }
}
