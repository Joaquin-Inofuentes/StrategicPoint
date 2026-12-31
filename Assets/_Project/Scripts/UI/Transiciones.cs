using System;
using System.Collections;
using UnityEngine;

namespace SP.UI
{
    // Transiciones de interfaz en un solo lugar: los paneles aparecen y se van con fundido (tiempo real: sirve con el juego
    // en pausa) y los cambios de escena funden a negro. Contrato de la fase 3: los menus y la pausa llaman a Aparecer y
    // Desaparecer; el sonido, el postproceso y el fundido entre escenas se completan aca sin cambiar las firmas.
    public static class Transiciones
    {
        public enum Tipo { PanelEntra, PanelSale, EscenaSale, EscenaEntra }

        public const float Duracion = 0.22f;

        // Para que el sonido (y las pruebas) sepan que empezo una transicion.
        public static event Action<Tipo> Empezo;

        // En pruebas sin cuadros (o si se quiere apagar) todo es inmediato.
        public static bool Inmediatas;

        public static void Aparecer(GameObject panel, Action alTerminar = null)
        {
            if (panel == null) { alTerminar?.Invoke(); return; }
            var grupo = Grupo(panel);
            panel.SetActive(true);
            Avisar(Tipo.PanelEntra);
            if (Inmediatas || !Application.isPlaying) { grupo.alpha = 1f; alTerminar?.Invoke(); return; }
            Corredor.Correr(panel, Fundir(grupo, 0f, 1f, null, alTerminar));
        }

        // Funde y recien entonces apaga el panel.
        public static void Desaparecer(GameObject panel, Action alTerminar = null)
        {
            if (panel == null) { alTerminar?.Invoke(); return; }
            if (!panel.activeSelf) { alTerminar?.Invoke(); return; }
            var grupo = Grupo(panel);
            Avisar(Tipo.PanelSale);
            if (Inmediatas || !Application.isPlaying) { grupo.alpha = 1f; panel.SetActive(false); alTerminar?.Invoke(); return; }
            Corredor.Correr(panel, Fundir(grupo, grupo.alpha, 0f, panel, alTerminar));
        }

        // Cambio de escena: avisa, y llama a cargar. El fundido a negro lo completa quien implemente las transiciones.
        public static void CambiarDeEscena(Action cargar)
        {
            Avisar(Tipo.EscenaSale);
            cargar?.Invoke();
        }

        public static void Avisar(Tipo t)
        {
            try { Empezo?.Invoke(t); } catch (Exception e) { Debug.LogException(e); }
        }

        static CanvasGroup Grupo(GameObject panel)
        {
            var g = panel.GetComponent<CanvasGroup>();
            return g != null ? g : panel.AddComponent<CanvasGroup>();
        }

        static IEnumerator Fundir(CanvasGroup grupo, float desde, float hasta, GameObject apagar, Action alTerminar)
        {
            float t = 0f;
            while (t < Duracion && grupo != null)
            {
                t += Time.unscaledDeltaTime;
                grupo.alpha = Mathf.Lerp(desde, hasta, Mathf.Clamp01(t / Duracion));
                yield return null;
            }
            if (grupo != null) grupo.alpha = apagar != null ? 1f : hasta;
            if (apagar != null) apagar.SetActive(false);
            alTerminar?.Invoke();
        }

        // Las corrutinas viven en un objeto propio para que apagar el panel no las corte a mitad.
        sealed class Corredor : MonoBehaviour
        {
            static Corredor uno;
            readonly System.Collections.Generic.Dictionary<GameObject, Coroutine> enCurso = new System.Collections.Generic.Dictionary<GameObject, Coroutine>();

            public static void Correr(GameObject panel, IEnumerator rutina)
            {
                if (uno == null)
                {
                    var go = new GameObject("Transiciones") { hideFlags = HideFlags.HideAndDontSave };
                    UnityEngine.Object.DontDestroyOnLoad(go);
                    uno = go.AddComponent<Corredor>();
                }
                if (uno.enCurso.TryGetValue(panel, out var vieja) && vieja != null) uno.StopCoroutine(vieja);
                uno.enCurso[panel] = uno.StartCoroutine(rutina);
            }
        }
    }
}
