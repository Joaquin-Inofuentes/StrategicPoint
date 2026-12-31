using System;
using UnityEngine;

namespace SP.Core
{
    // Record por modo y mapa: el puntaje mas alto y en cuanto tiempo se logro. Se guarda en PlayerPrefs (en el navegador
    // persiste entre visitas). Contrato de la fase 3: el fin de partida de cada modo llama a Anotar; los menus leen Mejor.
    public static class Records
    {
        public struct Marca
        {
            public bool Hay;
            public int Puntaje;
            public float Segundos;
        }

        // (modo, mapa, marca nueva) cada vez que se supera el record.
        public static event Action<string, string, Marca> Mejorado;

        public static string Clave(string modo, string mapa) => "record." + Limpiar(modo) + "." + Limpiar(mapa);

        public static Marca Mejor(string modo, string mapa)
        {
            string k = Clave(modo, mapa);
            if (!PlayerPrefs.HasKey(k + ".p")) return default;
            return new Marca { Hay = true, Puntaje = PlayerPrefs.GetInt(k + ".p", 0), Segundos = PlayerPrefs.GetFloat(k + ".t", 0f) };
        }

        // Es record si no habia marca, si el puntaje es mayor, o si es el mismo puntaje en menos tiempo.
        public static bool EsMejor(Marca vieja, int puntaje, float segundos)
        {
            if (!vieja.Hay) return true;
            if (puntaje != vieja.Puntaje) return puntaje > vieja.Puntaje;
            return segundos < vieja.Segundos;
        }

        // Devuelve true si la partida supero el record guardado (y lo guarda).
        public static bool Anotar(string modo, string mapa, int puntaje, float segundos)
        {
            if (string.IsNullOrEmpty(modo)) return false;
            segundos = Mathf.Max(0f, segundos);
            if (!EsMejor(Mejor(modo, mapa), puntaje, segundos)) return false;
            string k = Clave(modo, mapa);
            PlayerPrefs.SetInt(k + ".p", puntaje);
            PlayerPrefs.SetFloat(k + ".t", segundos);
            PlayerPrefs.Save();
            var m = new Marca { Hay = true, Puntaje = puntaje, Segundos = segundos };
            try { Mejorado?.Invoke(modo, mapa, m); } catch (Exception e) { Debug.LogException(e); }
            return true;
        }

        public static void Borrar(string modo, string mapa)
        {
            string k = Clave(modo, mapa);
            PlayerPrefs.DeleteKey(k + ".p");
            PlayerPrefs.DeleteKey(k + ".t");
            PlayerPrefs.Save();
        }

        // "RÉCORD 1250 · 3:42" o "SIN RÉCORD TODAVÍA".
        public static string Texto(Marca m) => m.Hay ? "RÉCORD " + m.Puntaje + " · " + Reloj(m.Segundos) : "SIN RÉCORD TODAVÍA";

        public static string Reloj(float segundos)
        {
            int s = Mathf.Max(0, Mathf.RoundToInt(segundos));
            return (s / 60) + ":" + (s % 60).ToString("00");
        }

        static string Limpiar(string s) => string.IsNullOrEmpty(s) ? "_" : s.Trim().ToLowerInvariant().Replace(' ', '_').Replace('.', '_');
    }
}
