using UnityEngine;

namespace SP.Zombis.Olas
{
    // Record local por arena: olas superadas y, a igual cantidad, el mayor tiempo aguantado. Las pruebas usan otra clave.
    public static class RecordDeOlas
    {
        public const string Clave = "sp_zombi_olas";

        static string K(string clave, string arena, string dato) => clave + "_" + arena + "_" + dato;

        public static int Ola(string arena, string clave = Clave) => PlayerPrefs.GetInt(K(clave, arena, "ola"), 0);
        public static float Tiempo(string arena, string clave = Clave) => PlayerPrefs.GetFloat(K(clave, arena, "tiempo"), 0f);

        public static bool Anotar(string arena, int ola, float tiempo, string clave = Clave)
        {
            int antes = Ola(arena, clave);
            if (ola <= 0 || ola < antes || (ola == antes && tiempo <= Tiempo(arena, clave))) return false;
            PlayerPrefs.SetInt(K(clave, arena, "ola"), ola);
            PlayerPrefs.SetFloat(K(clave, arena, "tiempo"), tiempo);
            PlayerPrefs.Save();
            return true;
        }

        public static void Borrar(string arena, string clave)
        {
            PlayerPrefs.DeleteKey(K(clave, arena, "ola"));
            PlayerPrefs.DeleteKey(K(clave, arena, "tiempo"));
            PlayerPrefs.Save();
        }

        public static string Texto(string arena, string clave = Clave) =>
            Ola(arena, clave) == 0 ? "sin record" : $"record: ola {Ola(arena, clave)} en {SP.Core.ProgresoDeNiveles.Formato(Tiempo(arena, clave))}";
    }
}
