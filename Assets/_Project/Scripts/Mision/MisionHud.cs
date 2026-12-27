using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.UI;

namespace SP.Mision
{
    // Cartel de la mision (arriba al centro, debajo de "ENEMIGOS · ESCUADRA"): capitulo,
    // objetivo con su distancia o su temporizador, barra de progreso y la dificultad elegida.
    public class MisionHud : MonoBehaviour
    {
        MisionDirector director;
        Text titulo, detalle, dificultad;
        RectTransform relleno, barra;
        Image panel;

        // Pedido explicito: "el contador de segundos en el centro, que aparezca y desaparezca al
        // terminar; un timer grande y visible". Vive aparte del cartel (que es chico y esta arriba a
        // la izquierda) como hijo directo del canvas del HUD.
        Text timerNumero, timerEtiqueta;
        CanvasGroup timerGrupo;
        RectTransform timerRt;
        bool timerVisible;
        float timerAlpha, timerPulso;
        int timerUltimoSegundo = -1;

        string tituloLogico = "", detalleLogico = "";   // texto completo; en pantalla va la version minima
        public string TextoTitulo => titulo != null ? (titulo.text.Length == 0 ? "" : tituloLogico) : "";
        public string TextoDetalle => detalle != null ? (titulo != null && titulo.text.Length == 0 && detalle.text.Length == 0 ? "" : detalleLogico) : "";
        public string TextoDificultad => dificultad != null ? dificultad.text : "";

        public static MisionHud Crear(MisionDirector d)
        {
            var driver = SP.Player.PlayerInputDriver.Activo;
            Transform raiz = driver != null && driver.AimUiRef != null ? driver.AimUiRef.transform.parent : null;
            if (raiz == null) return null;

            var go = new GameObject("MisionHud", typeof(RectTransform), typeof(Image), typeof(MisionHud));
            go.transform.SetParent(raiz, false);
            var h = go.GetComponent<MisionHud>();
            h.director = d;
            h.panel = go.GetComponent<Image>();
            // Pedido explicito: "el cartel de mision de rescate debe tener
            // 1/3 de tamano y mas sutil" -- menos opaco (0.62 -> 0.4) y todo
            // el panel escalado a un tercio del area (factor de LINEA
            // 1/raiz(3) =~ 0.58, para que el AREA visible sea un tercio).
            h.panel.color = SP.UI.UiKit.Placa;
            SP.UI.UiKit.Redondear(h.panel);
            h.panel.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(20f, -20f);
            rt.sizeDelta = new Vector2(320f, 104f);
            rt.localScale = Vector3.one * 0.90f;

            // Pulido de UI: filete dorado a la izquierda, para que el cartel se lea como panel y no como texto suelto.
            var filete = new GameObject("Filete", typeof(RectTransform), typeof(Image));
            filete.transform.SetParent(go.transform, false);
            filete.GetComponent<Image>().color = new Color(1f, 0.82f, 0.3f, 0.95f);
            filete.GetComponent<Image>().raycastTarget = false;
            var frt = filete.GetComponent<RectTransform>();
            frt.anchorMin = new Vector2(0f, 0f); frt.anchorMax = new Vector2(0f, 1f);
            frt.pivot = new Vector2(0f, 0.5f);
            frt.anchoredPosition = Vector2.zero; frt.sizeDelta = new Vector2(4f, 0f);

            var font = SP.Presentation.FuentesBelicas.Para(0);
            h.titulo = Texto(go.transform, font, 17, new Vector2(0f, 34f), new Vector2(304f, 20f), new Color(1f, 0.82f, 0.3f));
            h.detalle = Texto(go.transform, font, 19, new Vector2(0f, 4f), new Vector2(304f, 42f), Color.white);
            h.dificultad = Texto(go.transform, font, 11, new Vector2(0f, -43f), new Vector2(304f, 16f), new Color(0.72f, 0.8f, 0.9f));
            TextoSoloMision.Permitir(h.titulo); TextoSoloMision.Permitir(h.detalle);
            h.detalle.horizontalOverflow = HorizontalWrapMode.Wrap;
            h.dificultad.resizeTextForBestFit = true; h.dificultad.resizeTextMinSize = 8; h.dificultad.resizeTextMaxSize = 11;

            var fondoBarra = new GameObject("Barra", typeof(RectTransform), typeof(Image));
            fondoBarra.transform.SetParent(go.transform, false);
            fondoBarra.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
            h.barra = fondoBarra.GetComponent<RectTransform>();
            h.barra.anchorMin = h.barra.anchorMax = new Vector2(0.5f, 0.5f);
            h.barra.anchoredPosition = new Vector2(0f, -34f);
            h.barra.sizeDelta = new Vector2(296f, 8f);
            var fill = new GameObject("Relleno", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fondoBarra.transform, false);
            fill.GetComponent<Image>().color = new Color(1f, 0.82f, 0.3f);
            h.relleno = fill.GetComponent<RectTransform>();
            h.relleno.anchorMin = Vector2.zero; h.relleno.anchorMax = new Vector2(0f, 1f);
            h.relleno.pivot = new Vector2(0f, 0.5f);
            h.relleno.offsetMin = h.relleno.offsetMax = Vector2.zero;
            h.relleno.sizeDelta = new Vector2(0f, 0f);

            h.CrearTimerGrande(raiz, font);

            var p = Dificultad.PerfilActual;
            h.dificultad.text = "";   // pulido: la dificultad ya no ocupa un renglon del HUD (se ve en Configuraciones)   // el detalle (enemigos/aliados/vos) vive en Configuraciones, no en el HUD
            h.Refrescar();
            
            CartelVolverView.Crear();
            // Bug #36 (14/12): "hay una especie de sol abajo, quitalo". Era el icono de exposicion (sol = a la luz / luna = en sombra) abajo al centro: ya no se crea.
            // La iluminacion tactica (IluminacionTactica) sigue funcionando; solo se quita el icono del HUD.
            return h;
        }

        void CrearTimerGrande(Transform raiz, Font font)
        {
            var go = new GameObject("TemporizadorResistir", typeof(RectTransform), typeof(CanvasGroup));
            go.transform.SetParent(raiz, false);
            timerRt = go.GetComponent<RectTransform>();
            // Pedido explicito: "el texto de resisti y el numero mas arriba en el centro, y el numero a la mitad de
            // tamaño" (antes: 128 px sobre la mira). Anclado ARRIBA al centro, asi queda alto sea cual sea la resolucion.
            timerRt.anchorMin = timerRt.anchorMax = new Vector2(0.5f, 1f);
            timerRt.pivot = new Vector2(0.5f, 0.5f);
            timerRt.anchoredPosition = new Vector2(0f, -110f);
            timerRt.sizeDelta = new Vector2(560f, 110f);
            timerGrupo = go.GetComponent<CanvasGroup>();
            timerGrupo.alpha = 0f; timerGrupo.interactable = false; timerGrupo.blocksRaycasts = false;

            timerEtiqueta = Texto(go.transform, font, 28, new Vector2(0f, 36f), new Vector2(560f, 40f), new Color(1f, 0.82f, 0.3f));
            timerNumero = Texto(go.transform, font, 64, new Vector2(0f, -22f), new Vector2(560f, 80f), Color.white);
            TextoSoloMision.Permitir(timerNumero);
            var borde = timerNumero.gameObject.AddComponent<Outline>();
            borde.effectColor = new Color(0f, 0f, 0f, 0.85f);
            borde.effectDistance = new Vector2(2f, -2f);
            timerEtiqueta.text = "RESISTÍ";
        }

        void OnDestroy() { if (timerRt != null) Destroy(timerRt.gameObject); }

        void Update()
        {
            if (timerGrupo == null) return;
            // El director deja de llamar Refrescar() al terminar la partida (Victoria/Derrota):
            // sin este chequeo el timer quedaba colgado en pantalla.
            if (timerVisible && (director == null || director.Fase != FaseDeMision.Resistir)) timerVisible = false;
            float dt = Time.unscaledDeltaTime;
            timerAlpha = Mathf.MoveTowards(timerAlpha, timerVisible ? 1f : 0f, dt / (timerVisible ? 0.25f : 0.5f));
            timerGrupo.alpha = timerAlpha;
            timerPulso = Mathf.MoveTowards(timerPulso, 0f, dt * 3f);
            // Entra "cayendo" desde mas grande y sale agrandandose mientras se desvanece.
            float escala = timerVisible ? Mathf.Lerp(1.5f, 1f, timerAlpha) : Mathf.Lerp(1.3f, 1f, timerAlpha);
            timerRt.localScale = Vector3.one * escala * (1f + 0.22f * timerPulso);
        }

        void RefrescarTimerGrande(FaseDeMision f, bool dentro)
        {
            if (timerGrupo == null) return;
            timerVisible = f == FaseDeMision.Resistir;
            if (!timerVisible) { timerUltimoSegundo = -1; return; }

            int seg = Mathf.Max(0, Mathf.CeilToInt(director.Restante));
            timerNumero.text = seg.ToString();
            bool ultimos = dentro && seg <= 5;
            timerNumero.color = !dentro ? new Color(1f, 0.55f, 0.3f) : ultimos ? new Color(1f, 0.3f, 0.25f) : Color.white;
            timerEtiqueta.text = dentro ? "RESISTÍ" : "VOLVÉ AL CENTRO";
            timerEtiqueta.color = dentro ? new Color(1f, 0.82f, 0.3f) : new Color(1f, 0.3f, 0.25f);
            if (ultimos && seg != timerUltimoSegundo) timerPulso = 1f;
            timerUltimoSegundo = seg;
        }

        static string Pct(float f)
        {
            int p = Mathf.RoundToInt((f - 1f) * 100f);
            return p == 0 ? "x1" : (p > 0 ? "+" : "") + p + "%";
        }

        static Text Texto(Transform padre, Font font, int tam, Vector2 pos, Vector2 caja, Color color)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(Text), typeof(Shadow));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = font; t.fontSize = tam; t.fontStyle = FontStyle.Bold; t.color = color;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = caja;
            return t;
        }

        void SetBarra(float f01, Color c)
        {
            if (relleno == null) return;
            relleno.sizeDelta = new Vector2(barra.sizeDelta.x * Mathf.Clamp01(f01), 0f);
            relleno.GetComponent<Image>().color = c;
        }

        public void Refrescar()
        {
            if (director == null || titulo == null) return;
            var f = director.Fase;
            RefrescarTimerGrande(f, director.DistanciaAlObjetivo() <= director.RadioResistencia);
            bool visible = f != FaseDeMision.Victoria && f != FaseDeMision.Derrota;
            if (panel.enabled != visible) { panel.enabled = visible; foreach (var t in GetComponentsInChildren<Graphic>(true)) t.enabled = visible; }
            if (!visible) return;

            float d = director.DistanciaAlObjetivo();
            var amarillo = new Color(1f, 0.82f, 0.3f);
            switch (f)
            {
                case FaseDeMision.Infiltrar:
                    titulo.text = "OBJETIVO 1/4 · INFILTRAR";
                    detalle.text = $"Avanzá entre las lineas enemigas hasta el CENTRO · {Mathf.RoundToInt(d)} m";
                    SetBarra(0f, amarillo);
                    break;
                case FaseDeMision.Resistir:
                {
                    titulo.text = "OBJETIVO 2/4 · RESISTIR EN EL CENTRO";
                    bool dentro = d <= director.RadioResistencia;
                    detalle.text = dentro ? $"Resistí {Mathf.CeilToInt(director.Restante)} s · oleadas {director.OleadasLanzadas}/3"
                                          : "VOLVÉ AL CENTRO: el temporizador esta detenido";
                    SetBarra(1f - director.Restante / director.SegundosDeResistencia, dentro ? amarillo : new Color(1f, 0.3f, 0.25f));
                    break;
                }
                case FaseDeMision.Rescatar:
                {
                    titulo.text = "OBJETIVO 3/4 · RESCATAR AL CIVIL";
                    detalle.text = director.CustodiaEnPie ? $"Limpiá los puestos que custodian al civil · {Mathf.RoundToInt(d)} m"
                                                       : $"Llegá al refugio del civil (norte) y acercate para rescatarlo · {Mathf.RoundToInt(d)} m";
                    SetBarra(0f, amarillo);
                    break;
                }
                default:
                {
                    titulo.text = "OBJETIVO 4/4 · ESCAPAR EN EL HELICOPTERO";
                    string civil = director.Civil != null && director.Civil.Health != null
                        ? $" · civil {director.Civil.Health.Current}/{director.Civil.Health.MaxHealth}" : "";
                    bool cerca = d <= director.RadioDeAlertaDelHeli;
                    detalle.text = (cerca ? "¡LLEGANDO! " : "Llevá al civil al helicoptero (punto de origen) · ") + Mathf.RoundToInt(d) + " m" + civil;
                    SetBarra(cerca ? 1f - Mathf.Clamp01(d / director.RadioDeAlertaDelHeli) : 0f, cerca ? new Color(1f, 0.3f, 0.25f) : new Color(0.35f, 1f, 0.5f));
                    detalle.color = cerca ? new Color(1f, 0.45f, 0.35f) : Color.white;
                    break;
                }
            }
            // Minimas palabras posibles: el titulo a una palabra y el detalle a sus cifras.
            tituloLogico = titulo.text; detalleLogico = detalle.text;
            titulo.text = TextoMinimo.Titulo(titulo.text);
            detalle.text = TextoMinimo.Detalle(detalle.text);
        }
    }
}
