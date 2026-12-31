using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SP.UI
{
    // Cartel grande centrado al completar una fase ("Felicidades, terminaste
    // la Fase 1..."), con una animación de tamaño (lerp de escala).
    public class PhaseBannerView : MonoBehaviour
    {
        Text label;
        RectTransform rt;

        public void Bind(Text text)
        {
            if (text == null) return;
            label = text;
            rt = text.rectTransform;
            text.gameObject.SetActive(false);
        }

        // El fondo opaco (FondoOpaco) es un hijo aparte del texto: en juego tampoco se dibuja.
        void OcultarHijos()
        {
            for (int i = 0; i < transform.childCount; i++) transform.GetChild(i).gameObject.SetActive(false);
        }

        void OnEnable()
        {
            if (!Application.isPlaying) return;
            if (label == null) label = GetComponentInChildren<Text>(true);
            if (label != null) label.gameObject.SetActive(false);   // nunca se dibuja en juego: el texto va al aviso unico
            OcultarHijos();
        }

        void OnDisable()
        {
            StopAllCoroutines();
            if (rt != null) rt.localScale = Vector3.one;
            if (label != null) label.gameObject.SetActive(false);
        }

        public void Show(string message, float holdSeconds = 2.2f)
        {
            // `label`/`rt` no se serializan: tras el domain reload al entrar
            // en Play mode (escena construida en editor) quedan null, así
            // que se re-buscan solos en vez de quedar mudos para siempre.
            if (label == null) label = GetComponentInChildren<Text>(true);
            if (label == null) return;
            if (rt == null) rt = label.rectTransform;

            SP.Sonido.Voz.Dialogo.Decir(message);
            label.text = message;
            AvisoUnico.Mostrar(message, holdSeconds + 1f, new Color(1f, 0.9f, 0.4f), AvisoUnico.PrioridadAlta);
            if (Application.isPlaying) { label.gameObject.SetActive(false); OcultarHijos(); return; }   // en juego el cartel no se dibuja: va al texto unico de abajo al centro
            label.gameObject.SetActive(true);

            // BUG REAL ("hay textos que no se ven"): a diferencia de
            // InstructionBannerView/AimUI, este cartel nunca paso por
            // FondoOpaco -- el objetivo de la mision ("Elimina a todos
            // los enemigos...") se dibujaba en texto claro suelto,
            // directo sobre el cielo/terreno del fondo, sin ningun panel
            // detras. Mismo arreglo que el resto: fondo opaco + contorno.
            FondoOpaco.Poner(label);

            if (Application.isPlaying)
            {
                StopAllCoroutines();
                StartCoroutine(PunchAndHide(holdSeconds));
            }
        }

        IEnumerator PunchAndHide(float holdSeconds)
        {
            yield return ScaleOver(0.2f, 1.15f, 0.25f);
            yield return ScaleOver(1.15f, 1f, 0.12f);
            yield return new WaitForSecondsRealtime(holdSeconds);
            yield return ScaleOver(1f, 0.2f, 0.3f);
            label.gameObject.SetActive(false);
        }

        IEnumerator ScaleOver(float from, float to, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                rt.localScale = Vector3.one * Mathf.Lerp(from, to, t / duration);
                yield return null;
            }
            rt.localScale = Vector3.one * to;
        }
    }
}
