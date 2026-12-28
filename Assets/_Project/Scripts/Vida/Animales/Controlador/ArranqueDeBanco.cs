using UnityEngine;

namespace SP.Vida.Fauna
{
    // Lo unico que guarda la escena banco: al entrar en Play crea el banco y, al terminar, cierra el Editor o el juego.
    public sealed class ArranqueDeBanco : MonoBehaviour
    {
        void Start()
        {
            System.Action salir = () =>
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.Exit(0);
#else
                Application.Quit();
#endif
            };
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-vidaint");
            if (i >= 0) { var x = gameObject.AddComponent<IntegracionAnimales>(); x.Terminado = salir; x.Correr(args[i + 1]); return; }
            gameObject.AddComponent<BancoAnimales>().Terminado = salir;
        }
    }
}
