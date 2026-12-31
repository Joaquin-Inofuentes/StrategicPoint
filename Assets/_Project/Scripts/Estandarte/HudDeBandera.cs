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
            Marcador(propio, "VOS ", p, TeamId.Player);
            Marcador(rival, "ENEMIGO ", p, TeamId.Enemy);
            int s = Mathf.CeilToInt(p.Restante);
            sb.Clear();
            if (p.Fase == FaseDeBandera.Intermedio) sb.Append("DESCANSO");
            else
            {
                if (p.Fase == FaseDeBandera.MuerteSubita) sb.Append("SUBITA "); else sb.Append('R').Num(p.Ronda).Append("  ");
                sb.Num(s / 60, 2).Append(':').Num(s % 60, 2);
            }
            TextoSinBasura.Poner(reloj, sb);
            reloj.color = p.Fase == FaseDeBandera.MuerteSubita ? PaletaDeCampo.Objetivo : Color.white;
            Estado(estadoPropio, "TUYA", p.De(TeamId.Player), director.Portador(TeamId.Player));
            Estado(estadoRival, "SUYA", p.De(TeamId.Enemy), director.Portador(TeamId.Enemy));
            bool fin = p.Fase == FaseDeBandera.Terminada;
            bool yaEstaba = panelResultado.activeSelf;
            panelResultado.SetActive(fin);
            if (!fin) return;
            if (!yaEstaba) SP.UI.Transiciones.Entrar(panelResultado);   // fase 3: fundido (el sonido de la ronda ya lo pone SonidosDeBandera)
            bool gane = p.Ganador == TeamId.Player;
            resultado.text = "<size=46>" + (gane ? "VICTORIA" : "DERROTA") + "</size>\nRONDAS " + p.Rondas(TeamId.Player) + " - " + p.Rondas(TeamId.Enemy)
                + "\n<size=18>CAPTURAS " + p.CapturasTotales(TeamId.Player) + " - " + p.CapturasTotales(TeamId.Enemy) + "</size>"
                + (SP.Metricas.Partida.UltimaFueRecord ? "\n<size=18>" + SP.Metricas.Partida.TextoDeRecord + "</size>" : "");
            resultado.color = gane ? PaletaDeCampo.Aliado : PaletaDeCampo.Enemigo;
        }

        readonly System.Text.StringBuilder sb = new System.Text.StringBuilder(128);   // sub06: sin memoria por cuadro

        void Marcador(Text t, string quien, PartidaDeBandera p, TeamId bando)
        {
            sb.Clear().Append(quien).Num(p.Capturas(bando)).Append('/').Num(p.CapturasPorRonda).Append("\nRONDAS ").Num(p.Rondas(bando)).Append('/').Num(p.RondasParaGanar);
            TextoSinBasura.Poner(t, sb);
        }

        void Estado(Text t, string de, Estandarte e, SP.Actors.Soldier portador)
        {
            sb.Clear().Append(de).Append(": ");
            if (e.Estado == EstadoDeEstandarte.EnBase) sb.Append("EN LA BASE");
            else if (e.Estado == EstadoDeEstandarte.Tirado) sb.Append("EN EL PISO ").Num(Mathf.CeilToInt(e.RelojTirado)).Append(" S");
            else sb.Append("LA LLEVA ").Append(portador != null && portador.Team == TeamId.Player ? "UNO TUYO" : "UN ENEMIGO");
            TextoSinBasura.Poner(t, sb);
        }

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
