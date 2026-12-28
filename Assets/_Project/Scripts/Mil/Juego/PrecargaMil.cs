using SP.Mil.Fx.Controlador;
using SP.Mil.Fx.Modelo;
using SP.Mil.Fx.Vista;
using SP.Mil.Geo.Modelo;
using SP.Mil.Piezas.Modelo;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.Mil.Juego
{
    // Lo caro de los catalogos se hace al arrancar y al cargar cada nivel, no en medio de la pelea: leer el catalogo de efectos
    // (138 familias por reflexion y 1374 fichas) costaba unos 260 ms en el primer disparo, y crear sus sistemas, otros 35 ms.
    public static class PrecargaMil
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
            Precargar();
        }

        static void AlCargar(Scene escena, LoadSceneMode modo) => Precargar();

        public static void Precargar()
        {
            if (EnganchesMil.Activo && !SP.Vfx.Vfx.Apagado)
            {
                _ = CatalogoFx.Actual;
                NucleoMil.Actual.Precalentar();   // el nucleo es de la escena: se rehace en cada una
            }
            if (ContenidoMil.Decorado)
            {
                _ = CatalogoGeo.Actual;
                _ = CatalogoDePiezas.Actual.Todos.Count;
            }
        }
    }
}
