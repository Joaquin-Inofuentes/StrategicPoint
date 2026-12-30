using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.Presentation
{
    // Fondo del minimapa: la camara del minimapa solo ve su capa, asi que terreno, rio, caminos y casas van en una vista
    // cenital horneada (Editor/Niveles/MinimapaHorneado) que se apoya en esa capa. Una por escena, en Resources.
    public static class FondoDeMinimapa
    {
        public const string Carpeta = "Minimapas/";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Suscribir()
        {
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (modo != LoadSceneMode.Single) return;
            if (SP.Zombis.ModoZombi.EsEscena(escena.name) && SP.Zombis.SalNegraDirector.Activo == null) return;   // el cooperativo viejo no tiene minimapa
            var fondo = SP.Core.RecursosCache.Cargar<GameObject>(Carpeta + escena.name);
            if (fondo != null) Object.Instantiate(fondo).name = fondo.name;
        }
    }
}
