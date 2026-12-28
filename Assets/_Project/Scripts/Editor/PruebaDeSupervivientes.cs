using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Core;

namespace SP.EditorTools
{
    // Lo que crea una escena de juego no puede seguir vivo en la siguiente, salvo lo anotado en Permanentes con su motivo.
    // Un objeto con HideFlags.DontSave sobrevive al cambio de escena: asi el vigilante de destruccion volvia rompible la colina de N5.
    // Corre en Play y con graficos (varios ajustes no se crean sin dispositivo grafico):
    //   XVFB=1 Tools/Linux/unity_cola.sh supervivientes -executeMethod SP.EditorTools.PruebaDeSupervivientes.Correr
    // Sale con 1 si queda algo fuera de la lista; cada uno se informa con su nombre y sus componentes.
    [InitializeOnLoad]
    public static class PruebaDeSupervivientes
    {
        const string Clave = "SP.PruebaDeSupervivientes.activa";
        const int CuadrosPorEscena = 300;
        static readonly string[] Escenas = { "SC_Tutorial", "SC_Gameplay", "SC_Nivel3", "SC_Operacion", "SC_Nivel5", "SC_MainMenu" };

        // Persisten a proposito. Nombre del objeto -> motivo.
        static readonly Dictionary<string, string> Permanentes = Armar(
            ("servicio de sesion: se crea una sola vez (con guarda) y se marca DontDestroyOnLoad",
                "AccionesEnCursoView AmbienteDeBioma AvisoUnico AyudaDebugger AyudasContextuales EngranajesDeAccion EstadisticasDeMision FuentesBelicas " +
                "InteractHintView LuminariasEnRts MarcaDeImpacto MenuDeTrampas PuenteDeSonido RachaDeBajas SP_VfxVigia SalaDespejadaEnRts SombrasDeLuces " +
                "SonidosDeOperacion SubtitulosView TeclasEnPantalla VFXF_PanelEfectosVfx"),
            ("servicio de todas las escenas creado una vez al arrancar (RuntimeInitializeOnLoad): atiende cada escena desde su Update o sus eventos",
                "AjustesDeNivelCoherencia AjustesDeNivelOpus AjustesDeNivelR17 BriefingDeNivel CaidaDeCuerpos ImpactoEnVehiculoView SenaleticaDeNivel " +
                "TextoSoloMision TransparenciaDeOclusores"),
            ("herramientas y ajustes que duran toda la sesion: idioma, grabador, registro de la sesion, reporte de bugs y velocidad del modo dios",
                "LocTraductor GrabadorDePartida SesionLog ContextoDeBug VigilanteDeVelocidadDios"),
            ("menu de opciones de efectos: lo reutiliza su panel", "VFXF_OptionsCanvas"),
            ("caja de dialogo de la Operacion: DontDestroyOnLoad a proposito, se reutiliza y queda oculta", "DialogoDeCinematica"),
            ("del motor (paquete App UI de Unity)", "AppUIUpdater"));

        static Dictionary<string, string> Armar(params (string motivo, string nombres)[] grupos)
            => grupos.SelectMany(g => g.nombres.Split(' ').Select(n => (n, g.motivo))).ToDictionary(x => x.n, x => x.motivo);

        const string ClavePrevios = Clave + ".previos";
        static HashSet<string> previos;
        static List<GameObject> deLaEscena;
        static readonly SortedDictionary<string, string> fugas = new SortedDictionary<string, string>(StringComparer.Ordinal);
        static readonly SortedDictionary<string, string> permitidos = new SortedDictionary<string, string>(StringComparer.Ordinal);
        static int cuadros, ultimoCuadro = -1, escena = -1;

        static PruebaDeSupervivientes() { if (SessionState.GetBool(Clave, false)) EditorApplication.update += Cuadro; }

        public static void Correr()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Lo que ya estaba antes de entrar en Play es del editor, no del juego.
            SessionState.SetString(ClavePrevios, string.Join("\n", Raices().Select(g => g.name)));
            SessionState.SetBool(Clave, true);
            EditorApplication.update += Cuadro;
            EditorApplication.isPlaying = true;
        }

        static IEnumerable<GameObject> Raices() => Resources.FindObjectsOfTypeAll<GameObject>().Where(g => g.transform.parent == null && !EditorUtility.IsPersistent(g));

        static void Cuadro()
        {
            if (!Application.isPlaying || Time.frameCount == ultimoCuadro) return;
            ultimoCuadro = Time.frameCount;
            if (escena < 0)
            {
                if (++cuadros < 10) return;
                PartidaGuardada.ModoPrueba = true;
                previos = new HashSet<string>(SessionState.GetString(ClavePrevios, "").Split('\n'));
                Siguiente();
                return;
            }
            if (++cuadros < CuadrosPorEscena) return;
            deLaEscena = Raices().Where(g => !previos.Contains(g.name)).ToList();
            if (escena + 1 < Escenas.Length) { Siguiente(); return; }
            Cerrar();
        }

        static void Siguiente()
        {
            // Lo de la escena anterior que siga vivo se mira despues de unos cuadros de la nueva.
            var viejos = deLaEscena;
            string de = escena >= 0 ? Escenas[escena] : null;
            escena++;
            cuadros = 0;
            SceneLoader.CargarDirecto(Escenas[escena]);
            if (viejos == null) return;
            EditorApplication.CallbackFunction mirar = null;
            int desde = Time.frameCount;
            mirar = () =>
            {
                if (Time.frameCount < desde + 30) return;
                EditorApplication.update -= mirar;
                // Un permitido repetido es una fuga que se acumula escena tras escena.
                foreach (var r in Raices().Where(x => Permanentes.ContainsKey(x.name)).GroupBy(x => x.name).Where(x => x.Count() > 1))
                    fugas[$"{r.Key} repetido ({r.Count()} vivos)"] = de + " -> " + Escenas[escena];
                foreach (var g in viejos)
                {
                    if (g == null) continue;
                    string que = g.name + " [" + string.Join("+", g.GetComponents<Component>().Where(c => c != null && !(c is Transform)).Select(c => c.GetType().Name)) + "] " + g.hideFlags;
                    if (Permanentes.TryGetValue(g.name, out var motivo)) permitidos[que] = motivo;
                    else if (!fugas.ContainsKey(que)) fugas[que] = de + " -> " + Escenas[escena];
                }
            };
            EditorApplication.update += mirar;
        }

        static void Cerrar()
        {
            foreach (var p in permitidos) Debug.Log($"[Supervivientes] permitido {p.Key}: {p.Value}");
            foreach (var f in fugas) Debug.Log($"[Supervivientes] FALLA {f.Key} (de {f.Value})");
            Debug.Log($"[Supervivientes] FIN escenas={Escenas.Length} permitidos={permitidos.Count} fugas={fugas.Count}");
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Cuadro;
            EditorApplication.Exit(fugas.Count == 0 ? 0 : 1);
        }
    }
}
