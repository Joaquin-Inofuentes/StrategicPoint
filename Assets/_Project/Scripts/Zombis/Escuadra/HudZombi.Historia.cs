using UnityEngine;

namespace SP.Zombis
{
    // Con el HUD de la campana en pantalla, de este queda solo lo que es de Sal Negra: pista, aviso de [E], progreso, salmuera en los ojos y cinematicas.
    public sealed partial class HudZombi
    {
        public void DejarSoloHistoria()
        {
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            lienzo.sortingOrder = 26;   // debajo del cartel de objetivo y de la pantalla de resultado
            foreach (var n in nombre) n.transform.parent.gameObject.SetActive(false);
            municion.gameObject.SetActive(false); Cursor.gameObject.SetActive(false); objetivo.gameObject.SetActive(false);
            dano.gameObject.SetActive(false); cartel.gameObject.SetActive(false);
        }

        // Devuelve si hay algo que hacer con [E] ahora mismo.
        public bool RefrescarHistoria(NivelZombi n, SupervivienteZombi yo, bool enPrimeraPersona)
        {
            pista.text = n.HayPista ? "PISTA · " + n.TextoDePista : "";
            var usable = enPrimeraPersona && yo.EnPie && n.ParaReanimar(yo) == null ? n.UsableCercano(yo) : null;
            // Agarrado: el cartel, la barra y la tecla son de VistaDeForcejeo (igual en todos los modos).
            aviso.text = VistaDeForcejeo.Seguir(yo, Time.deltaTime) ? "" : usable != null ? usable.Texto(yo) : "";
            float p = usable != null || n.Progreso(yo.Jugador) > 0f ? n.Progreso(yo.Jugador) : 0f;
            progresoFondo.gameObject.SetActive(p > 0.01f);
            progreso.rectTransform.sizeDelta = new Vector2(220f * Mathf.Clamp01(p), 10f);
            Ceguera(yo.Vivo ? n.Cegado(yo.Jugador) : 0f);
            return usable != null;
        }
    }
}
