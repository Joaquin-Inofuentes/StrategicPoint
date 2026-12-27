using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.UI.Modos
{
    // Guarda la referencia a cada boton de modo (sin buscar por nombre) y lo recoge. Algunos modulos agregan el suyo despues
    // de que el menu despierta (vehiculos al cargar la escena, diario en su Update): por eso se repasa en LateUpdate.
    public sealed class RecogedorDeBotones : MonoBehaviour
    {
        public MainMenuController Menu;
        public Button Moba, Ambiente, Rts;
        public PantallaDeModos Panel;

        // El boton de este lienzo que abre ese modo; null si el modo no tiene boton suelto o todavia no se creo.
        public Button BotonDe(string nombre)
        {
            Button b = null;
            if (nombre == "ZombiButton") b = Menu != null ? Menu.BotonZombi : null;
            else if (nombre == SP.Moba.MenuMoba.NombreDeBoton) b = Moba;
            else if (nombre == "AmbienteButton") b = Ambiente;
            else if (nombre == SP.Rts.MenuRts.NombreDeBoton) b = Rts;
            else if (nombre == SP.Secuencias.MenuDeSecuencias.NombreDelBoton) b = SP.Secuencias.MenuDeSecuencias.BotonDelMenu;
            else if (nombre == SP.Historia.DiarioDeHistoria.NombreDelBoton) b = SP.Historia.DiarioDeHistoria.BotonDelMenu;
            return b != null && b.transform.parent == transform ? b : null;
        }

        public void Recoger()
        {
            foreach (var modo in CatalogoDeModos.Todos)
            {
                if (modo.Boton == null) continue;
                var b = BotonDe(modo.Boton);
                if (b != null) BotonRecogido.Recoger(b.gameObject);
            }
        }

        void LateUpdate() => Recoger();
    }
}
