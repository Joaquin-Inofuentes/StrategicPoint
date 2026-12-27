using UnityEngine;

namespace SP.Vida.Fauna
{
    // Lo unico que guarda la escena banco: al entrar en Play crea el banco y, al terminar, cierra el Editor o el juego.
    public sealed class ArranqueDeBanco : MonoBehaviour
    {
        void Start()
        {
            var b = gameObject.AddComponent<BancoAnimales>();
            b.Terminado = () =>
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.Exit(0);
#else
                Application.Quit();
#endif
            };
        }
    }
}
