using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.EditorTools
{
    // El bloque de 5 s del registro de sesion se arma en varios cuadros: en el medio se pueden destruir soldados o cambiar de escena.
    public static partial class ChecksCoherencia
    {
        static SesionLog LogConSoldados(out List<Soldier> creados)
        {
            ActorRegistry.Clear();
            creados = new List<Soldier>();
            for (int i = 0; i < 20; i++)
            {
                var go = new GameObject("Enemigo" + i, typeof(BoxCollider), typeof(SP.Combat.Health), typeof(SoldierMotor));
                var s = go.AddComponent<Soldier>();
                s.Configure("Enemigo" + i, TeamId.Enemy, RoleType.Assault, 100);
                ActorRegistry.Register(s);
                creados.Add(s);
            }
            return new GameObject("SesionLog_prueba").AddComponent<SesionLog>();
        }

        static IEnumerator<bool> Bloque(SesionLog log, StringBuilder sb)
            => ((IEnumerable<bool>)typeof(SesionLog).GetMethod("ConstruirBloque", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(log, new object[] { sb })).GetEnumerator();

        [Coherencia("COH-LOG-01 el bloque del registro aguanta soldados destruidos a mitad")]
        public static string Log01_SoldadosDestruidos()
        {
            var log = LogConSoldados(out var creados);
            var sb = new StringBuilder();
            var it = Bloque(log, sb);
            bool hay = it.MoveNext();   // cabecera y aliados
            if (hay) hay = it.MoveNext();   // primeros ocho enemigos
            foreach (var s in creados) Object.DestroyImmediate(s.gameObject);
            while (hay) hay = it.MoveNext();
            ActorRegistry.Clear();
            Object.DestroyImmediate(log.gameObject);
            return sb.ToString().Contains("Enemigo0#") ? null : "el bloque no llego a listar a los primeros enemigos";
        }

        [Coherencia("COH-LOG-02 un cambio de escena corta el bloque en curso")]
        public static string Log02_CambioDeEscena()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var log = LogConSoldados(out _);
            var sb = new StringBuilder();
            var it = Bloque(log, sb);
            bool hay = it.MoveNext();
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Loading.unity", OpenSceneMode.Single);
            while (hay) hay = it.MoveNext();
            ActorRegistry.Clear();
            string texto = sb.ToString();
            if (log != null) Object.DestroyImmediate(log.gameObject);
            return texto.Contains("VEHICULOS") || !texto.Contains("cambio de escena") ? "el bloque siguio armandose con datos de otra escena" : null;
        }
    }
}
