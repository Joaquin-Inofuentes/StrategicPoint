using UnityEditor;

namespace SP.EditorTools
{
    // 2026-12-15: una corrida de la suite lanzada justo al salir de Play se cruzaba con la recarga/limpieza que el editor termina despues (escena sin
    // guardar, dominio recargandose): la corrida se cortaba sin escribir resultado y la SIGUIENTE arrancaba con restos (SC_TestLevel a medio armar) y
    // fallaba en checks sin relacion ("Se apunto al suelo"). Ahora RunAll se niega con un mensaje claro durante los primeros segundos tras salir de Play.
    public static partial class HeadlessTestRunner
    {
        public const double SegundosDeAsentadoTrasPlay = 20.0;
        const string ClaveSalidaDePlay = "sp_suite_salio_de_play";

        [InitializeOnLoadMethod]
        static void VigilarSalidaDePlay()
        {
            EditorApplication.playModeStateChanged -= AlCambiarPlay;
            EditorApplication.playModeStateChanged += AlCambiarPlay;
        }

        static void AlCambiarPlay(PlayModeStateChange e)
        {
            if (e == PlayModeStateChange.EnteredEditMode) SessionState.SetFloat(ClaveSalidaDePlay, (float)EditorApplication.timeSinceStartup);
        }

        // null = se puede correr; texto = motivo para no correr todavia.
        static string AvisoSiSalioDePlayHaceUnRato()
        {
            float t = SessionState.GetFloat(ClaveSalidaDePlay, -9999f);
            double hace = EditorApplication.timeSinceStartup - t;
            if (hace >= 0 && hace < SegundosDeAsentadoTrasPlay)
                return $"NO CORRIDA: el editor salio de Play hace {hace:0} s; esperar {SegundosDeAsentadoTrasPlay:0} s para que termine de asentarse y repetir";
            return null;
        }
    }
}
