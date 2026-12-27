using UnityEngine;
using UnityEngine.UI;

namespace SP.UI.Modos
{
    // Aspecto comun de las pantallas de fin y de pausa de los modos: cada modulo arma la suya y la pasa por aca.
    public static class EstiloDeModo
    {
        public static bool Apagado;   // para las capturas "antes"

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { if (!Application.isEditor) Apagado = false; }

        // Con la pantalla comun de resultado puesta, el HUD propio del modo se apaga: su velo es translucido y quedaba todo encimado.
        public static void ApartarHud(Canvas hud)
        {
            var comun = SP.Presentation.GameOutcomeController.Activo;
            if (hud != null) hud.enabled = comun == null || !comun.IsShowing;
        }

        // En pausa, ir al menu pierde la partida: va en rojo. En el final ya no se pierde nada.
        public static void Vestir(GameObject panel, bool pausa)
        {
            if (panel == null || Apagado) return;
            var fondo = panel.GetComponent<Image>();
            if (fondo != null)
            {
                var rt = fondo.rectTransform;
                bool entera = rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one;
                fondo.color = new Color(UiKit.Placa.r, UiKit.Placa.g, UiKit.Placa.b, !entera ? 0.95f : pausa ? 0.98f : 0.9f);
                if (!entera) UiKit.Redondear(fondo);
            }
            bool primero = true;
            foreach (var b in panel.GetComponentsInChildren<Button>(true))
            {
                var img = b.GetComponent<Image>();
                if (img == null) continue;
                var t = b.GetComponentInChildren<Text>(true);
                bool alMenu = t != null && (t.text.Contains("MENU") || t.text.Contains("MENÚ"));
                img.sprite = MilitaryButtonSkin.Shared; img.type = Image.Type.Sliced;
                img.color = primero ? UiKit.Primario : alMenu && pausa ? UiKit.Peligro : UiKit.Neutro;
                primero = false;
                var c = b.colors;
                c.highlightedColor = c.selectedColor = new Color(1.45f, 1.45f, 1.45f, 1f);
                b.colors = c;
            }
        }
    }
}
