using UnityEngine;

namespace SP.UI.Modos
{
    // Algunos modulos agregan su boton despues de que el menu despierta (vehiculos al cargar la escena, diario en su Update).
    public sealed class RecogedorDeBotones : MonoBehaviour
    {
        public void Recoger()
        {
            foreach (var modo in CatalogoDeModos.Todos)
            {
                if (modo.Boton == null) continue;
                var b = transform.Find(modo.Boton);
                if (b != null) BotonRecogido.Recoger(b.gameObject);
            }
        }

        void LateUpdate() => Recoger();
    }
}
