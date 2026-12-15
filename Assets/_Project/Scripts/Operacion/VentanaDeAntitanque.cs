using UnityEngine;
using UnityEngine.UI;
using SP.Actors;
using SP.Combat;
using SP.Player;

namespace SP.Operacion
{
    // Bug #24 (14/12): "quiero que al iniciar esta escena se cambie al soldado de antitanque y aparezca una ventana que diga que debes usar este soldado
    // con el lanzacohetes apretando la tecla 3, y cuando apretes la tecla 3 cambiaras de arma y usaras el lanzacohetes".
    // El soldado de ASALTO es el unico con lanzacohetes (ranura 3). Al empezar la reparacion del blindado (llegan las camionetas y los blindados enemigos)
    // el director pasa al jugador a ese soldado y esta ventana le explica que hacer. No pausa el juego: se cierra sola al sacar el lanzacohetes
    // (la tecla [3] cambia de arma por el camino normal) o a los 25 s.
    public class VentanaDeAntitanque : MonoBehaviour
    {
        public static VentanaDeAntitanque Actual { get; private set; }
        public static bool Visible => Actual != null && Actual.panel != null && Actual.panel.activeSelf;
        public static string TextoActual => Visible ? Actual.cuerpo.text : "";

        GameObject panel;
        Text titulo, cuerpo;
        Soldier soldado;
        float desde, cierraEn = -1f;
        const float SegundosMaximos = 25f, SegundosDeConfirmacion = 3f;

        // Pasa al jugador al soldado antitanque (si hay uno vivo) y abre la ventana. Devuelve el soldado, o null si no hay quien lleve lanzacohetes.
        public static Soldier Activar(System.Collections.Generic.IEnumerable<Soldier> escuadra)
        {
            Soldier antitanque = null;
            if (escuadra != null)
                foreach (var s in escuadra)
                    if (s != null && s.Health != null && s.Health.IsAlive && s.Weapon != null && s.Weapon.Loadout.Contains(WeaponKind.Rocket)) { antitanque = s; break; }
            if (antitanque == null) return null;
            var driver = PlayerInputDriver.Activo;
            if (driver != null && driver.Brain != null && driver.Brain.Current != antitanque && !driver.CurrentSeat.HasValue) driver.TryPossess(antitanque);
            Mostrar(antitanque);
            return antitanque;
        }

        public static void Mostrar(Soldier s)
        {
            if (Actual == null)
            {
                var go = new GameObject("VentanaDeAntitanque", typeof(Canvas), typeof(CanvasScaler));
                var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 840;
                var sc = go.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920f, 1080f);
                Actual = go.AddComponent<VentanaDeAntitanque>();
                Actual.Construir(go.transform);
            }
            Actual.soldado = s;
            Actual.desde = Time.unscaledTime;
            Actual.cierraEn = -1f;
            Actual.titulo.text = "SOLDADO ANTITANQUE";
            Actual.cuerpo.text = "Usá este soldado (" + (s != null ? s.ClassName : "ASALTO") + ") con el LANZACOHETES.\nApretá la tecla [3] para cambiar de arma y usar el lanzacohetes contra los vehículos.";
            Actual.panel.SetActive(true);
        }

        public static void Ocultar()
        {
            if (Actual != null && Actual.panel != null) Actual.panel.SetActive(false);
        }

        void Construir(Transform raiz)
        {
            panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(raiz, false);
            var rt = (RectTransform)panel.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.80f);
            rt.sizeDelta = new Vector2(1060f, 190f);
            var img = panel.GetComponent<Image>();
            img.color = new Color(0.05f, 0.07f, 0.11f, 0.93f);
            img.raycastTarget = false;
            var borde = new GameObject("Borde", typeof(RectTransform), typeof(Image));
            borde.transform.SetParent(panel.transform, false);
            var brt = (RectTransform)borde.transform;
            brt.anchorMin = new Vector2(0f, 1f); brt.anchorMax = new Vector2(1f, 1f); brt.pivot = new Vector2(0.5f, 1f); brt.sizeDelta = new Vector2(0f, 6f);
            var bi = borde.GetComponent<Image>(); bi.color = new Color(1f, 0.55f, 0.2f); bi.raycastTarget = false;
            titulo = Texto(panel.transform, "Titulo", 38, FontStyle.Bold, new Color(1f, 0.62f, 0.25f), new Vector2(0f, 62f), new Vector2(1000f, 50f));
            cuerpo = Texto(panel.transform, "Cuerpo", 30, FontStyle.Normal, Color.white, new Vector2(0f, -20f), new Vector2(1000f, 110f));
            panel.SetActive(false);
        }

        static Text Texto(Transform padre, string nombre, int tam, FontStyle est, Color col, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var t = go.GetComponent<Text>();
            t.font = SP.Presentation.FuentesBelicas.Para(tam); t.fontSize = tam; t.fontStyle = est; t.color = col;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        void Update()
        {
            if (panel == null || !panel.activeSelf) return;
            var driver = PlayerInputDriver.Activo;
            var yo = driver != null && driver.Brain != null ? driver.Brain.Current : null;
            if (cierraEn < 0f)
            {
                if (yo != null && yo.Weapon != null && yo.Weapon.CurrentWeaponKind == WeaponKind.Rocket)
                {
                    // [3] ya cambio de arma: confirmacion corta y se cierra.
                    titulo.text = "LANZACOHETES LISTO";
                    cuerpo.text = "Clic izquierdo para disparar. Un cohete destruye a las camionetas.";
                    cierraEn = Time.unscaledTime + SegundosDeConfirmacion;
                }
                else if (Time.unscaledTime - desde > SegundosMaximos) panel.SetActive(false);
            }
            else if (Time.unscaledTime >= cierraEn) panel.SetActive(false);
        }

        void OnDestroy() { if (Actual == this) Actual = null; }
    }
}
