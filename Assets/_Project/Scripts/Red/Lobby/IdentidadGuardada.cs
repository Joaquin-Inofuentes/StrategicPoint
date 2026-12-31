using System;
using UnityEngine;

namespace SP.Red.Lobby
{
    // sessionClientId: uno por pestaña (sessionStorage), el mismo despues de F5. Fuera del navegador, uno por proceso.
    // El nombre es un indicativo al azar: no se le pide ningun dato a la persona ni se muestra texto libre a desconocidos.
    public static class IdentidadGuardada
    {
        const string ClaveId = "sp_sessionClientId", ClaveInstancia = "sp_instancia", ClaveNombre = "lobby_nombre", ClaveInvitar = "lobby_allowInvites";
        static readonly string[] Indicativos = { "HALCÓN", "PUMA", "CÓNDOR", "LINCE", "TERO", "ZORRO", "YAGUAR", "ÑANDÚ", "CARPINCHO", "GUANACO", "TATÚ", "CARANCHO", "HORNERO", "BAGUAL", "PAMPERO", "CEIBO" };

        public static IdentidadDeCliente Tomar()
        {
            string id = Leer(ClaveId);
            if (id.Length < 8 || id.Length > 40) { id = Guid.NewGuid().ToString("N"); Guardar(ClaveId, id); }
            int.TryParse(Leer(ClaveInstancia), out int n);
            Guardar(ClaveInstancia, (++n).ToString());
            string nombre = PlayerPrefs.GetString(ClaveNombre, "");
            if (nombre.Length == 0)
            {
                var azar = new System.Random(id.GetHashCode());
                nombre = Indicativos[azar.Next(Indicativos.Length)] + " " + azar.Next(10, 100);
                PlayerPrefs.SetString(ClaveNombre, nombre);
            }
            return new IdentidadDeCliente { ClientId = id, Nombre = nombre, Instancia = n };
        }

        public static bool AllowInvites
        {
            get => PlayerPrefs.GetInt(ClaveInvitar, 1) != 0;
            set => PlayerPrefs.SetInt(ClaveInvitar, value ? 1 : 0);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern string SP_PestaniaLeer(string clave);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SP_PestaniaGuardar(string clave, string valor);
        static string Leer(string clave) => SP_PestaniaLeer(clave) ?? "";
        static void Guardar(string clave, string valor) => SP_PestaniaGuardar(clave, valor);
#else
        static readonly System.Collections.Generic.Dictionary<string, string> memoria = new System.Collections.Generic.Dictionary<string, string>();
        static string Leer(string clave) => memoria.TryGetValue(clave, out var v) ? v : "";
        static void Guardar(string clave, string valor) => memoria[clave] = valor;
#endif
    }
}
