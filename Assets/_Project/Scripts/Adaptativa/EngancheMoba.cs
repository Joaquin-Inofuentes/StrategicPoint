using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Moba;

namespace SP.Adaptativa
{
    // Engancha la dificultad a la partida MOBA sin que el MOBA sepa nada: lo agrega MedidorDeDesempeno en su mismo objeto.
    public sealed class EngancheMoba : MonoBehaviour
    {
        JuegoMoba juego;
        SimMoba enganchada;

        void OnEnable() => SceneManager.sceneLoaded += AlCargar;
        void OnDisable() => SceneManager.sceneLoaded -= AlCargar;
        void Start() => Buscar(SceneManager.GetActiveScene());

        void AlCargar(Scene s, LoadSceneMode m) { if (m == LoadSceneMode.Single) Buscar(s); }

        // Solo en los objetos raiz de la escena recien cargada (nada de busquedas globales).
        void Buscar(Scene s)
        {
            juego = null; enganchada = null;
            foreach (var raiz in s.GetRootGameObjects())
                if ((juego = raiz.GetComponentInChildren<JuegoMoba>(true)) != null) return;
        }

        void Update() => enganchada = Revisar(juego, enganchada);

        // Cada partida nueva (otra SimMoba) se engancha una vez. El heroe se pregunta cada vez: la persona puede relevar.
        public static SimMoba Revisar(JuegoMoba j, SimMoba anterior)
        {
            if (j == null || j.Sim == null || j.Sim == anterior) return anterior;
            MedibleMoba.Enganchar(j.Sim, () => j.Yo);
            return j.Sim;
        }
    }
}
