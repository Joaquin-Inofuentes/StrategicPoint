using UnityEngine;
using UnityEngine.InputSystem;

namespace SP.Dominio
{
    // Teclado de la tienda (controlador): traduce teclas a acciones de DominioHud, que solo muestra.
    [RequireComponent(typeof(DominioHud))]
    public sealed class EntradaDeTienda : MonoBehaviour
    {
        public Key TeclaTienda = Key.Semicolon;   // la N con tilde del teclado espanol; no pausa
        DominioHud hud;

        void Awake() => hud = GetComponent<DominioHud>();

        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null || !hud.Jugando || Time.timeScale < 0.05f) return;
            if (kb[TeclaTienda].wasPressedThisFrame) hud.AbrirTienda(!hud.TiendaAbierta);
            int cambio = kb.rightBracketKey.wasPressedThisFrame || kb.numpadPlusKey.wasPressedThisFrame ? 1
                : kb.slashKey.wasPressedThisFrame || kb.numpadMinusKey.wasPressedThisFrame ? -1 : 0;
            if (cambio != 0) hud.CambiarPorRonda(cambio);
            if (!hud.TiendaAbierta) return;
            var t = hud.Selector;
            if (kb.pageUpKey.wasPressedThisFrame) hud.ElegirSeccion(t.Seccion, -1);
            if (kb.pageDownKey.wasPressedThisFrame) hud.ElegirSeccion(t.Seccion, 1);
            if (kb.commaKey.wasPressedThisFrame) hud.PasarFamilia(-1);
            if (kb.periodKey.wasPressedThisFrame) hud.PasarFamilia(1);
            if (kb.upArrowKey.wasPressedThisFrame) hud.MoverCursor(-1);
            if (kb.downArrowKey.wasPressedThisFrame) hud.MoverCursor(1);
            if (kb.leftArrowKey.wasPressedThisFrame) hud.PasarDestino(-1);
            if (kb.rightArrowKey.wasPressedThisFrame) hud.PasarDestino(1);
            if (kb.enterKey.wasPressedThisFrame) hud.Comprar(t.Elegido);
        }
    }
}
