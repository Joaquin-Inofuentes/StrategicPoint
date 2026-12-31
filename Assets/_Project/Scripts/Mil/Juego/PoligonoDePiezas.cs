using System.Linq;
using SP.Core;
using SP.Mil.Piezas.Controlador;
using SP.Mil.Piezas.Modelo;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace SP.Mil.Juego
{
    // Poligono jugable de piezas (Configuraciones > CONTENIDO > POLIGONO DE PIEZAS, o -poligonomil): en la escena de pruebas, armas
    // para probar, vehiculos para subirse y mecanismos para usar, todos con su comportamiento ([Q] frente a cada uno). No toca
    // ningun nivel de la campaña.
    public static class PoligonoDePiezas
    {
        public const string Escena = "SC_TestLevel", Raiz = "SP_PoligonoMil";

        public static readonly (string familia, float radio, float alto, int cuantas)[] Estaciones =
        {
            ("pistolas", 6f, 1.1f, 2), ("fusiles_asalto", 6f, 1.1f, 2), ("escopetas_corredera", 6f, 1.1f, 1), ("lanzacohetes_tubo", 6f, 1.1f, 1),
            ("palancas", 9f, 0f, 2), ("puertas_corredizas", 9f, 0f, 1), ("generadores", 9f, 0f, 1), ("terminales", 9f, 0f, 1), ("barriles", 9f, 0f, 3),
            ("todoterrenos", 16f, 0f, 2), ("motos", 16f, 0f, 1), ("tanques_ligeros", 16f, 0f, 1),
        };

        static bool pendiente;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Enganchar()
        {
            pendiente = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-poligonomil") >= 0;
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
        }

        public static void Abrir()
        {
            pendiente = true;
            SP.Core.RelojDeJuego.PedirEscala(1f);
            SP.Core.SceneLoader.Cargar(Escena);   // fase 3: pasa por la pantalla de carga (AlCargar espera a la escena por su nombre)
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (!pendiente || escena.name != Escena) return;
            pendiente = false;
            var yo = ActorRegistry.All.FirstOrDefault(s => s != null && s.Team == SP.Combat.TeamId.Player);
            var centro = yo != null ? yo.transform.position - Vector3.up * yo.transform.position.y : Vector3.zero;
            Armar(escena, centro);
        }

        public static GameObject Armar(Scene escena, Vector3 centro)
        {
            var raiz = new GameObject(Raiz);
            SceneManager.MoveGameObjectToScene(raiz, escena);
            var catalogo = CatalogoDePiezas.Actual;
            int total = Estaciones.Sum(e => e.cuantas), i = 0;
            foreach (var e in Estaciones)
            {
                var fichas = catalogo.Familia(e.familia).Where(f => !catalogo.EsVariante(f.Id)).Take(e.cuantas);
                foreach (var f in fichas)
                {
                    float a = i++ * Mathf.PI * 2f / total;
                    var p = centro + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * e.radio;
                    if (NavMesh.SamplePosition(p, out var h, 4f, NavMesh.AllAreas)) p = h.position;
                    FabricaDePiezas.Actual.Crear(f.Id, p + Vector3.up * e.alto, Quaternion.Euler(0f, a * Mathf.Rad2Deg + 180f, 0f), raiz.transform);
                }
            }
            return raiz;
        }
    }
}
