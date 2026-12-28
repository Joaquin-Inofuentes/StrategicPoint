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
        static readonly Dictionary<string, string> Permanentes = new Dictionary<string, string>
        {
        };

        static readonly HashSet<GameObject> previos = new HashSet<GameObject>();
        static List<GameObject> deLaEscena;
        static readonly SortedDictionary<string, string> fugas = new SortedDictionary<string, string>(StringComparer.Ordinal);
        static readonly SortedDictionary<string, string> permitidos = new SortedDictionary<string, string>(StringComparer.Ordinal);
        static int cuadros, ultimoCuadro = -1, escena = -1;

        static PruebaDeSupervivientes() { if (SessionState.GetBool(Clave, false)) EditorApplication.update += Cuadro; }

        public static void Correr()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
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
                foreach (var g in Raices()) previos.Add(g);
                Siguiente();
                return;
            }
            if (++cuadros < CuadrosPorEscena) return;
            deLaEscena = Raices().Where(g => !previos.Contains(g)).ToList();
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
