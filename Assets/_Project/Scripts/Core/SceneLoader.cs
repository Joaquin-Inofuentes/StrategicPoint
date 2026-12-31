using UnityEngine.SceneManagement;

namespace SP.Core
{
    // Unico punto de entrada para cambiar de escena en el juego real. Antes cada
    // pantalla (menu, victoria/derrota, pausa, tutorial) llamaba a
    // SceneManager.LoadScene directo: un corte seco, sin ningun aviso si la carga
    // tarda. Ahora todas pasan primero por SC_Loading, que carga la escena destino
    // de forma asincronica (SceneManager.LoadSceneAsync) y muestra una barra de
    // progreso -- ver LoadingScreenController, que es quien la lee.
    public static class SceneLoader
    {
        public const string EscenaDeCarga = "SC_Loading";

        public static string Destino { get; private set; }

        // La historia de campana puede quedarse con el pedido (muestra su escena y despues llama a CargarDirecto). Nulo en pruebas y pilotos.
        public static System.Func<string, bool> Interceptor;

        public static void Cargar(string escenaDestino)
        {
            if (Interceptor != null && Interceptor(escenaDestino)) return;
            CargarDirecto(escenaDestino);
        }

        public static void CargarDirecto(string escenaDestino)
        {
            Destino = escenaDestino;
            // Fase 3: el cambio funde a negro y la pantalla de carga entra desde negro (en los recorridos automaticos es inmediato).
            SP.UI.Transiciones.CambiarDeEscena(() => SceneManager.LoadScene(EscenaDeCarga));
        }
    }
}
