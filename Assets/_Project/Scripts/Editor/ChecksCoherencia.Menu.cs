using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SP.EditorTools
{
    // Cada modo agrega su boton al menu principal desde su propio archivo: nadie comprueba que no caigan en el mismo lugar.
    public static partial class ChecksCoherencia
    {
        [Coherencia("TOT-INT-MENU")]
        public static List<string> TotIntMenu_SinBotonesEncimados()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity", OpenSceneMode.Single);
            var menu = Object.FindAnyObjectByType<SP.Presentation.MainMenuController>();
            var lienzo = menu.transform.parent;
            // Los botones se arman como en las capturas de historia (Awake no corre fuera de Play).
            typeof(CapturasDeHistoria).GetMethod("ArmarMenu", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { menu, lienzo });
            Canvas.ForceUpdateCanvases();
            var botones = lienzo.Cast<Transform>().Where(t => t.gameObject.activeSelf && t.GetComponent<Button>() != null).Select(t =>
            {
                // En coordenadas del lienzo: sin graficos la escala del Canvas es 0 y las esquinas de mundo se aplastan.
                var rt = (RectTransform)t;
                var p = (Vector2)rt.localPosition;
                return (nombre: t.name, caja: Rect.MinMaxRect(p.x + rt.rect.xMin + 1f, p.y + rt.rect.yMin + 1f, p.x + rt.rect.xMax - 1f, p.y + rt.rect.yMax - 1f));
            }).ToList();
            var fallas = new List<string>();
            foreach (var n in new[] { "MobaButton", "AmbienteButton", "RtsButton", "SecuenciasButton" })
                if (!botones.Any(b => b.nombre == n)) fallas.Add("falta el boton " + n);
            for (int i = 0; i < botones.Count; i++)
                for (int j = i + 1; j < botones.Count; j++)
                    if (botones[i].caja.Overlaps(botones[j].caja)) fallas.Add(botones[i].nombre + " encimado con " + botones[j].nombre);
            return fallas;
        }
    }
}
