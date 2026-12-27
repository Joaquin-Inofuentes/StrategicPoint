using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace SP.Vida.Fauna
{
    // Puebla un nivel con fauna de su bioma. Apagado de fabrica: se prende con FaunaDeNivel.Activo (o el argumento -fauna).
    public sealed class FaunaDeNivel : MonoBehaviour
    {
        public const int MaxActivos = 40;
        public static bool Activo;
        public static readonly Dictionary<string, string[]> Biomas = new Dictionary<string, string[]>
        {
            {"SC_Nivel3", new[] { "bosque", "montana", "pradera" }},
            {"SC_Nivel4", new[] { "desierto", "sabana" }},
            {"SC_Dominio", new[] { "sabana", "pradera", "desierto", "cielo" }},
            {"SC_Zombi_Estacion", new[] { "ciudad", "hogar", "cueva" }},
            {"SC_Gameplay", new[] { "granja", "ciudad", "hogar" }},
        };
        public readonly List<AnimalVida> Animales = new List<AnimalVida>();
        readonly FabricaAnimales fabrica = new FabricaAnimales();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Activo = false; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Enganchar()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-fauna") >= 0) Activo = true;
            SceneManager.sceneLoaded -= AlCargar; SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene s, LoadSceneMode modo)
        {
            if (!Activo || !Biomas.ContainsKey(s.name)) return;
            var go = new GameObject("FaunaDeNivel");
            SceneManager.MoveGameObjectToScene(go, s);
            go.AddComponent<FaunaDeNivel>();
        }

        void Start() => Poblar(gameObject.scene.name);

        public int Poblar(string escena)
        {
            if (!Biomas.TryGetValue(escena, out var habitats)) return 0;
            var candidatos = new List<FichaAnimal>();
            var cat = FabricaAnimales.Cargar();
            foreach (var f in cat.Todos)
                if (!cat.EsVariante(f.Id) && !f.Acuatico && System.Array.IndexOf(habitats, f.Habitat) >= 0) candidatos.Add(f);
            if (candidatos.Count == 0) return 0;
            var malla = NavMesh.CalculateTriangulation();
            if (malla.vertices.Length == 0) return 0;
            var azar = new System.Random(escena.Length * 7919);
            int intentos = 0;
            while (Animales.Count < MaxActivos && intentos++ < 200)
            {
                var f = candidatos[azar.Next(candidatos.Count)];
                int grupo = f.Social == "solo" ? 1 : f.Social == "pareja" ? 2 : 4;
                var centro = malla.vertices[azar.Next(malla.vertices.Length)];
                AnimalVida lider = null;
                for (int i = 0; i < grupo && Animales.Count < MaxActivos; i++)
                {
                    var p = centro + new Vector3((float)azar.NextDouble() * 4f - 2f, 0f, (float)azar.NextDouble() * 4f - 2f);
                    if (!NavMesh.SamplePosition(p, out var h, 3f, NavMesh.AllAreas)) continue;
                    var go = fabrica.Crear(f.Id, h.position, Quaternion.Euler(0f, azar.Next(360), 0f), transform);
                    if (go == null) break;
                    var a = go.GetComponent<AnimalVida>();
                    if (lider == null) lider = a; else { a.Lider = lider; a.Puesto = new Vector3((i % 2 == 0 ? 1f : -1f) * i * 0.8f, 0f, -i * 0.9f); }
                    Animales.Add(a);
                }
            }
            return Animales.Count;
        }
    }
}
