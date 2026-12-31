using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.Presentation
{
    // El terreno lejano del Nivel 1 (lomas y 6.000 arboles, "no debo poder ver el vacio") estaba dañado en el repositorio y no cargaba. Reparado,
    // cuesta de 3 a 10 % del dibujo y a ras del piso casi no se nota: en el navegador y en pantallas tactiles queda apagado, como se venia viendo.
    public static class FondoLejano
    {
        public const string Nombre = "Terrain_Fondo";
        public static bool SeVe(bool web, bool tactil) => !web && !tactil;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Enganchar() { SceneManager.sceneLoaded -= AlCargar; SceneManager.sceneLoaded += AlCargar; }

        static void AlCargar(Scene escena, LoadSceneMode modo) => Aplicar(escena, SeVe(Application.platform == RuntimePlatform.WebGLPlayer, SP.UI.Inicio.FichasDeCarga.Tactil));

        // Devuelve cuantos encontro.
        public static int Aplicar(Scene escena, bool seVe)
        {
            int n = 0;
            foreach (var raiz in escena.GetRootGameObjects())
                foreach (var t in raiz.GetComponentsInChildren<Terrain>(true))
                    if (t.name == Nombre) { t.enabled = seVe; n++; }
            return n;
        }
    }
}
