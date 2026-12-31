using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.UI.Inicio
{
    // Capas decorativas que Estilo le puso a un objeto. Van serializadas para que un clon apunte a sus propias copias.
    public sealed class Adornos : MonoBehaviour
    {
        [SerializeField] List<Image> capas = new List<Image>();
        public RectTransform Fondo;

        public static Adornos De(Transform t)
        {
            var a = t.GetComponent<Adornos>();
            return a != null ? a : t.gameObject.AddComponent<Adornos>();
        }

        public Image Capa(string nombre) => capas.Find(c => c != null && c.name == nombre);
        public void Anotar(Image capa) => capas.Add(capa);
        public void Quitar(Image capa) => capas.Remove(capa);
    }
}
