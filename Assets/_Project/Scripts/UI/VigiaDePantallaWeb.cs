using UnityEngine;

namespace SP.UI
{
    // Navegador: si la pagina cambia el tamano del lienzo a mitad de un cuadro (pasa al entrar en pantalla completa con el dedo), URP se
    // queda a veces con una textura de pantalla ya destruida y todo sale oscuro o blanco hasta recargar. Cuando el tamano lleva unos
    // cuadros quieto, se rearma el pipeline una sola vez y vuelve a pedir sus texturas.
    public class VigiaDePantallaWeb : MonoBehaviour
    {
        public const int CuadrosQuieto = 3;
        int ancho, alto, faltan;

#if UNITY_WEBGL && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear() => DontDestroyOnLoad(new GameObject(nameof(VigiaDePantallaWeb), typeof(VigiaDePantallaWeb)));
#endif

        void Update() { if (Avanzar(Screen.width, Screen.height)) AjustesDeJuego.RearmarPipeline(); }

        // true una sola vez por cambio, cuando el tamano nuevo ya se asento.
        public bool Avanzar(int w, int h)
        {
            if (ancho == 0) { ancho = w; alto = h; return false; }
            if (w != ancho || h != alto) { ancho = w; alto = h; faltan = CuadrosQuieto; return false; }
            return faltan > 0 && --faltan == 0;
        }
    }
}
