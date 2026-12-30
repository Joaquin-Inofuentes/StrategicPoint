using UnityEngine;

namespace SP.UI.Modos
{
    // Esconde un boton suelto del menu principal sin desactivarlo: los modulos y los pilotos automaticos lo siguen encontrando y tocando.
    // Los modulos ademas lo CLONAN para armar sus ventanas: la copia (otro nombre) se vuelve visible sola.
    [ExecuteAlways]
    public sealed class BotonRecogido : MonoBehaviour
    {
        [SerializeField] string original;

        public static void Recoger(GameObject boton)
        {
            if (boton.GetComponent<BotonRecogido>() != null) return;
            var grupo = boton.GetComponent<CanvasGroup>();
            if (grupo == null) grupo = boton.AddComponent<CanvasGroup>();
            grupo.alpha = 0f; grupo.interactable = false; grupo.blocksRaycasts = false;
            boton.AddComponent<BotonRecogido>().original = boton.name;
        }

        void Awake()
        {
            if (string.IsNullOrEmpty(original) || name == original) return;
            var grupo = GetComponent<CanvasGroup>();
            if (grupo != null) { grupo.alpha = 1f; grupo.interactable = true; grupo.blocksRaycasts = true; }
            original = null;
            if (Application.isPlaying) Destroy(this); else DestroyImmediate(this);
        }
    }
}
