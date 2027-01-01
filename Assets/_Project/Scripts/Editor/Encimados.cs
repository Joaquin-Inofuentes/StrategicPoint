using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using SP.Player;

namespace SP.EditorTools
{
    // Que ninguna zona tactil pise a otra ni quede debajo de un panel del juego. Se mira con la interfaz ya acomodada a 1600x720.
    public static class Encimados
    {
        static Rect EnPantalla(RectTransform t)
        {
            var e = new Vector3[4]; t.GetWorldCorners(e);
            var lienzo = t.GetComponentInParent<Canvas>().rootCanvas;
            Vector2 a = e[0], b = e[2];
            if (lienzo.renderMode != RenderMode.ScreenSpaceOverlay && lienzo.worldCamera != null)
            { a = lienzo.worldCamera.WorldToScreenPoint(e[0]); b = lienzo.worldCamera.WorldToScreenPoint(e[2]); }
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }

        static bool Visible(Graphic g)
        {
            if (!g.isActiveAndEnabled || g.color.a < 0.3f || g.canvas == null || !g.canvas.enabled) return false;
            foreach (var grupo in g.GetComponentsInParent<CanvasGroup>()) if (grupo.alpha < 0.3f) return false;
            return true;
        }

        public static List<string> Revisar()
        {
            var fallas = new List<string>();
            var vista = MandoTactilVista.Instancia;
            if (vista == null || !vista.Visible) return fallas;
            var zonas = new List<(string nombre, Vector2 centro, float radio)>();
            foreach (var img in vista.GetComponentsInChildren<Image>())
            {
                string n = img.name;
                if (!img.isActiveAndEnabled || !(n.StartsWith("Boton") || n.StartsWith("Perfil ") || n == "StickBase")) continue;
                var r = EnPantalla(img.rectTransform);
                zonas.Add((n, r.center, r.width * 0.5f));
            }
            for (int i = 0; i < zonas.Count; i++)
                for (int j = 0; j < i; j++)
                    if ((zonas[i].centro - zonas[j].centro).magnitude < (zonas[i].radio + zonas[j].radio) * 0.95f) fallas.Add($"{zonas[i].nombre} pisa {zonas[j].nombre}");
            float pantalla = vista.Disposicion.Ancho * vista.Disposicion.Alto;
            foreach (var g in Object.FindObjectsByType<Image>(FindObjectsInactive.Exclude))
            {
                if (g.transform.IsChildOf(vista.transform) || !Visible(g)) continue;
                var r = EnPantalla(g.rectTransform);
                if (r.width < 40f || r.height < 24f || r.width * r.height > pantalla * 0.35f || g.name == "__fondo" || g.transform.parent != null && g.transform.parent.name == "Cinematica") continue;
                foreach (var z in zonas)
                {
                    var cerca = new Vector2(Mathf.Clamp(z.centro.x, r.xMin, r.xMax), Mathf.Clamp(z.centro.y, r.yMin, r.yMax));
                    if ((cerca - z.centro).magnitude < z.radio * 0.75f) fallas.Add($"{z.nombre} tapado por {g.transform.parent?.name}/{g.name} ({r.xMin:0},{r.yMin:0} {r.width:0}x{r.height:0})");
                }
            }
            return fallas.Distinct().ToList();
        }
    }
}
