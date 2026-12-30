using UnityEngine;

namespace SP.Zombis.Olas
{
    // Record local por arena: olas superadas y, a igual cantidad, el mayor tiempo aguantado. Las pruebas usan otra clave.
    public static class RecordDeOlas
    {
        public const string Clave = "sp_zombi_olas";

        // sub06: el HUD consulta el record cada cuadro; las claves y el texto se arman una sola vez.
        static readonly System.Collections.Generic.Dictionary<(string, string, string), string> claves = new System.Collections.Generic.Dictionary<(string, string, string), string>();
        static readonly System.Collections.Generic.Dictionary<(int, float), string> textos = new System.Collections.Generic.Dictionary<(int, float), string>();

        static string K(string clave, string arena, string dato)
        {
            if (!claves.TryGetValue((clave, arena, dato), out var k)) claves[(clave, arena, dato)] = k = clave + "_" + arena + "_" + dato;
            return k;
        }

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

        public static string Texto(string arena, string clave = Clave)
        {
            int ola = Ola(arena, clave);
            if (ola == 0) return "sin record";
            float t = Tiempo(arena, clave);
            if (!textos.TryGetValue((ola, t), out var s)) textos[(ola, t)] = s = $"record: ola {ola} en {SP.Core.ProgresoDeNiveles.Formato(t)}";
            return s;
        }
    }
}
