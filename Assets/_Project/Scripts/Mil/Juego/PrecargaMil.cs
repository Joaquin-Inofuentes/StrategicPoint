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

        // Los sonidos que piden las familias de efectos (Sonido("...")): cada uno se sintetiza la primera vez que suena.
        static readonly string[] SonidosDeEfectos =
        {
            "acido", "alarma", "arcano", "averia", "brote", "canon", "cascada", "casquillo", "chapoteo", "chorro_agua", "cofre", "cohete",
            "colapso", "crepitar", "derrape", "disolucion", "disparo", "electrico", "emerge", "emp", "energia", "enjambre", "escudo",
            "explosion", "fuego", "gas", "gota", "grito", "helicoptero", "hielo", "hojas", "impacto_arena", "impacto_carne",
            "impacto_madera", "impacto_piedra", "impacto_tierra", "impacto_vidrio", "invocacion", "lluvia", "mecanismo", "motor",
            "piedra", "portal", "propulsor", "rafaga", "recoger", "refuerzo", "respawn", "rodado", "salpicadura", "silenciado", "siseo",
            "soldadura", "sombra", "trueno", "vapor", "viento",
        };

        static void PrecargarSonidos()
        {
            if (!Application.isPlaying) return;
            foreach (var id in SonidosDeEfectos) SP.Ambiente.KitDeAmbiente.Sonido(id);
            SP.Ambiente.KitDeAmbiente.PrepararFuentes();
        }

        public static void Precargar()
        {
            if (EnganchesMil.Activo && !SP.Vfx.Vfx.Apagado)
            {
                _ = CatalogoFx.Actual;
                NucleoMil.Actual.Precalentar();   // el nucleo es de la escena: se rehace en cada una
                EnganchesMil.Precalentar();
                LienzoNucleo.Precalentar();
                PrecargarSonidos();
            }
            if (ContenidoMil.Decorado)
            {
                _ = CatalogoGeo.Actual;
                _ = CatalogoDePiezas.Actual.Todos.Count;
            }
        }
    }
}
