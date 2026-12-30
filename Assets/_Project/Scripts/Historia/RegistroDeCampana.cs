using System.Collections.Generic;
using UnityEngine;

namespace SP.Historia
{
    public enum FinalDeCampana { NadieAtras, ValleEsperando, ATiempoNoEnteros, LoQueCosto }

    // Guardado de la historia: capitulo en curso, avisos de radio ya dichos (para no repetirlos al retomar), y las dos cosas que
    // deciden el final: bajas propias de la escuadra (capitulos 1 a 5) y derrotas (capitulos 1 a 6). El punto de control de la
    // mision lo guarda el juego; esto solo guarda lo que es de la historia.
    public static class RegistroDeCampana
    {
        public const int DerrotasToleradas = 2;
        const string PrefCapitulo = "sp_historia_capitulo", PrefFinal = "sp_historia_final";

        static string ClaveRadio(CapituloDeCampana c) => "sp_historia_dichos_" + c.Id;
        static string ClaveBajas(CapituloDeCampana c) => "sp_historia_bajas_" + c.Id;
        static string ClaveDerrotas(CapituloDeCampana c) => "sp_historia_derrotas_" + c.Id;

        public static IEnumerable<string> Claves()
        {
            yield return PrefCapitulo;
            yield return PrefFinal;
            foreach (var c in GuionDeCampana.Capitulos) { yield return ClaveRadio(c); yield return ClaveBajas(c); yield return ClaveDerrotas(c); }
        }

        public static void Olvidar() { foreach (var k in Claves()) PlayerPrefs.DeleteKey(k); PlayerPrefs.Save(); }

        // -1 = todavia no se entro a ninguna mision.
        public static int CapituloEnCurso => PlayerPrefs.GetInt(PrefCapitulo, -1);

        // Entrar de cero a un capitulo borra su intento anterior; retomar (reintentar o CONTINUAR) lo conserva.
        public static void Entrar(CapituloDeCampana c, bool retoma)
        {
            PlayerPrefs.SetInt(PrefCapitulo, c.Numero);
            if (!retoma) { PlayerPrefs.DeleteKey(ClaveRadio(c)); PlayerPrefs.DeleteKey(ClaveDerrotas(c)); }
            PlayerPrefs.Save();
        }

        static bool EsDeEscuadra(CapituloDeCampana c) => c.Id.Length == 2 && c.Id[0] == 'n';   // n1..n5

        public static bool RadioDicha(CapituloDeCampana c, int aviso) => (PlayerPrefs.GetInt(ClaveRadio(c), 0) & (1 << aviso)) != 0;
        public static void MarcarRadio(CapituloDeCampana c, int aviso)
        {
            PlayerPrefs.SetInt(ClaveRadio(c), PlayerPrefs.GetInt(ClaveRadio(c), 0) | (1 << aviso));
            PlayerPrefs.Save();
        }

        public static void Derrota(CapituloDeCampana c)
        {
            PlayerPrefs.SetInt(ClaveDerrotas(c), PlayerPrefs.GetInt(ClaveDerrotas(c), 0) + 1);
            PlayerPrefs.Save();
        }

        public static void Victoria(CapituloDeCampana c, int bajasPropias)
        {
            // Solo las cinco misiones con escuadra: en el prologo se practica, en el cruce hay refuerzos y en los demas va uno solo.
            if (EsDeEscuadra(c)) PlayerPrefs.SetInt(ClaveBajas(c), bajasPropias);
            PlayerPrefs.DeleteKey(ClaveRadio(c));
            if (c.Id == "dominio") PlayerPrefs.SetInt(PrefFinal, (int)Calcular());
            PlayerPrefs.Save();
        }

        static int Suma(System.Func<CapituloDeCampana, string> clave)
        {
            int n = 0;
            foreach (var c in GuionDeCampana.Capitulos) if (c.Numero >= 1) n += PlayerPrefs.GetInt(clave(c), 0);
            return n;
        }

        public static int Bajas => Suma(ClaveBajas);
        public static int Derrotas => Suma(ClaveDerrotas);

        public static FinalDeCampana Calcular() => Calcular(Bajas, Derrotas);
        public static FinalDeCampana Calcular(int bajas, int derrotas)
        {
            bool enteros = bajas == 0, aTiempo = derrotas <= DerrotasToleradas;
            return enteros ? (aTiempo ? FinalDeCampana.NadieAtras : FinalDeCampana.ValleEsperando)
                : aTiempo ? FinalDeCampana.ATiempoNoEnteros : FinalDeCampana.LoQueCosto;
        }

        public static bool HayFinal => PlayerPrefs.HasKey(PrefFinal);
        // El final alcanzado, o el que corresponderia con lo guardado hasta ahora.
        public static FinalDeCampana Final => HayFinal ? (FinalDeCampana)PlayerPrefs.GetInt(PrefFinal) : Calcular();
    }
}
