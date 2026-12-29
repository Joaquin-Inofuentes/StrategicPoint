using System;
using UnityEngine;

namespace SP.Zombis
{
    // Datos comunes del modo zombi. Sus escenas empiezan con SC_Zombi: los sistemas automaticos de la campana (clima, luz legible,
    // efectos de campo) las saltean y el modo pone su propio ambiente.
    public static class ModoZombi
    {
        public const string Prefijo = "SC_Zombi";
        public const string EscenaDelCapitulo1 = "SC_Zombi_N1";
        public const int CantidadDeCapitulos = 7;
        public static string Escena(int capitulo) => "SC_Zombi_N" + capitulo;

        // Sal Negra la juega tu escuadra con el motor de la campana, de a uno o en cooperativo (CoopDeCampana). El driver viejo queda para sus pruebas.
        public static bool Clasico;
        public static bool ConEscuadra => Application.isPlaying && !Clasico && (!SP.Red.Sesion.EnRed || SP.Red.CoopDeCampana.Activo != null)
            && Array.IndexOf(Environment.GetCommandLineArgs(), AutoPartidaZombi.Argumento) < 0;

        public static bool EsEscena(string escena) => escena != null && escena.StartsWith(Prefijo, StringComparison.Ordinal);

        // La linterna pegada a una pared o a la cabeza de un companero quemaba la pantalla: de cerca baja la intensidad.
        public static float IntensidadDeLinterna(Transform camara, float plena) =>
            Physics.Raycast(camara.position, camara.forward, out var h, 3.5f, ~0, QueryTriggerInteraction.Ignore)
                ? plena * Mathf.Clamp(h.distance / 3.5f, 0.15f, 1f) : plena;

        public static string ClaveDeCapitulo(int n) => "sp_zombi_cap" + n;
        public static bool CapituloCompletado(int n) => PlayerPrefs.GetInt(ClaveDeCapitulo(n), 0) == 1;
        public static void CompletarCapitulo(int n) { PlayerPrefs.SetInt(ClaveDeCapitulo(n), 1); PlayerPrefs.Save(); }
    }
}
