using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    // D2 (2026-12-15): "limpia un poco mas la plaza, que no haya tantos obstaculos genericos". Retoque EN SITIO e idempotente de la Operacion (nunca reconstruye).
    // Genericos = bancos, canteros, pedestales, contenedores, muretes, props sueltos (cajas, neumaticos, palet, cartel, poste caido) y arboles/jardineras de adorno.
    // Se CONSERVA lo tactico/necesario: la fuente, los 4 sacos del sector, las barricadas (concreto y sacos), la pila de escombros, 2 jardineras (con su arbol),
    // 2 arboles, los autos viejos de las esquinas, farolas/postes y las columnas de los soportales (arquitectura).
    public static class LimpiezaDePlazaD2
    {
        public static readonly Vector3 Centro = new Vector3(322f, 0f, 228f);
        public const float Radio = 28f;

        // Categoria generica de un objeto (null = no es generico). Se decide por nombre y padre; la posicion la filtra Recuento/Limpiar.
        public static string Categoria(Transform t)
        {
            string n = t.name, p = t.parent != null ? t.parent.name : "";
            if (n == "Banco" && p == "P_Op_Ciudad_PlazaCivica") return "Banco";
            if (n == "Jardinera" && p == "P_Op_Ciudad_PlazaCivica") return "Jardinera";
            if (n == "Arbol_Jardinera" && p == "P_Op_Ciudad_PlazaCivica") return "Arbol de jardinera";
            if (n == "Arbol_Plaza" && p == "P_Op_Ciudad_PlazaCivica") return "Arbol de plaza";
            if (n == "Cantero" && p == "P_Op_Pres_Calles") return "Cantero";
            if (n == "Pedestal" && p == "P_Op_Pres_Calles") return "Pedestal";
            if (n == "Contenedor" && p == "P_Op_Ciudad_Mobiliario") return "Contenedor";
            if (n == "Murete_Plaza" && p == "P_Op_Cam_Calles") return "Murete";
            if (p == "PropsDeLaCiudad")
            {
                if (n == "P_Env_Caja_Madera" || n == "P_Env_Neumaticos" || n == "P_Env_Palet" || n == "P_Env_Cartel" || n == "P_Env_Poste_Caido") return "Prop suelto";
                if (n == "P_Env_Barricada_Concreto" || n == "P_Env_Barricada_Sacos" || n == "P_Env_Escombro_Pila_B") return "Barricada/escombro (se conserva)";
            }
            if (n.StartsWith("Auto_Viejo") && p == "6_Ciudad") return "Auto viejo (se conserva)";
            if (n.StartsWith("Saco_Plaza") && p == "6_Ciudad") return "Saco del sector (se conserva)";
            return null;
        }

        static bool Cerca(Transform t) { var d = t.position - Centro; d.y = 0f; return d.magnitude <= Radio; }

        // Regla de conservacion dentro de las categorias genericas: 2 arboles de plaza y 2 jardineras (+ su arbol) del lado sur (la fuente tambien esta al sur).
        static bool Conservar(Transform t, string cat)
        {
            bool sur = t.position.z < Centro.z;
            switch (cat)
            {
                case "Arbol de plaza": return sur && Mathf.Abs(t.position.x - Centro.x) > 10f;
                case "Jardinera":
                case "Arbol de jardinera": return sur;
                default: return false;
            }
        }

        static IEnumerable<Transform> Candidatos()
        {
            for (int k = 0; k < SceneManager.sceneCount; k++)
            {
                var sc = SceneManager.GetSceneAt(k); if (!sc.isLoaded) continue;
                foreach (var r in sc.GetRootGameObjects()) foreach (var t in r.GetComponentsInChildren<Transform>(true)) yield return t;
            }
        }

        // Recuento de objetos genericos ACTIVOS dentro del radio de la plaza: categoria -> cantidad.
        public static SortedDictionary<string, int> Recuento()
        {
            var d = new SortedDictionary<string, int>();
            foreach (var t in Candidatos())
            {
                if (!t.gameObject.activeInHierarchy || !Cerca(t)) continue;
                string c = Categoria(t); if (c == null) continue;
                d[c] = d.TryGetValue(c, out var v) ? v + 1 : 1;
            }
            return d;
        }

        public static int GenericosActivos() => Recuento().Where(kv => !kv.Key.Contains("se conserva")).Sum(kv => kv.Value) +
            0;   // el total de "genericos" que cuenta el check excluye lo tactico conservado

        public static int TotalObstaculosDeLaPlaza() => Recuento().Sum(kv => kv.Value);

        // Quita los genericos que no se conservan. Devuelve cuantos. Destruye lo que es raiz de instancia o suelto; desactiva lo que es hijo de un prefab.
        public static int Limpiar(List<string> detalle = null)
        {
            var aQuitar = new List<(Transform t, string cat)>();
            foreach (var t in Candidatos())
            {
                if (!t.gameObject.activeInHierarchy || !Cerca(t)) continue;
                string c = Categoria(t); if (c == null || c.Contains("se conserva") || Conservar(t, c)) continue;
                aQuitar.Add((t, c));
            }
            int n = 0;
            foreach (var (t, c) in aQuitar)
            {
                if (t == null) continue;
                var sc = t.gameObject.scene;
                detalle?.Add($"{c} :: {t.name} ({t.position.x:F0},{t.position.z:F0}) en {sc.name}");
                bool hijoDePrefab = PrefabUtility.IsPartOfPrefabInstance(t.gameObject) && !PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject);
                if (hijoDePrefab) t.gameObject.SetActive(false); else Object.DestroyImmediate(t.gameObject);
                EditorSceneManager.MarkSceneDirty(sc);
                n++;
            }
            return n;
        }

        public static string Tabla(SortedDictionary<string, int> r)
        {
            var sb = new StringBuilder("| Categoria | Cantidad |\n|---|---|\n");
            foreach (var kv in r) sb.AppendLine($"| {kv.Key} | {kv.Value} |");
            return sb.ToString();
        }
    }
}
