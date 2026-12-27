using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using SP.Operacion;
using SP.Core;

namespace SP.Vida.Gente
{
    // Puebla niveles existentes con civiles. No reemplaza CivilesDeAmbiente: convive y comparte el tope de activos.
    public sealed class GenteDeNivel : MonoBehaviour
    {
        public static readonly string[] Escenas = { "SC_Operacion", "SC_Gameplay", "SC_Nivel3" };
        public static bool Activa = true;
        public const int TopeComun = 60, Cuantos = 24;
        readonly List<CivilVida> gente = new List<CivilVida>();
        float proximo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Escuchar()
        {
            SceneManager.sceneLoaded -= AlCargar; SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (!Activa || System.Array.IndexOf(Escenas, escena.name) < 0) return;
            new GameObject("GenteDeNivel").AddComponent<GenteDeNivel>();
        }

        System.Collections.IEnumerator Start()
        {
            yield return null; yield return null;
            Poblar(Cuantos, new System.Random(SceneManager.GetActiveScene().name.Length * 7919));
        }

        public int Poblar(int cuantos, System.Random azar)
        {
            var malla = NavMesh.CalculateTriangulation();
            var centros = new List<Vector3>();
            var ambiente = FindFirstObjectByType<CivilesDeAmbiente>();
            if (ambiente != null)
                foreach (var r in ambiente.rutas)
                    if (r?.puntos != null) centros.AddRange(r.puntos);
            if (centros.Count == 0) centros.AddRange(malla.vertices);
            if (centros.Count == 0) return 0;
            var fabrica = new FabricaCiviles();
            var todos = fabrica.Catalogo.Todos;
            if (todos.Count == 0) return 0;
            int salto = azar.Next(todos.Count);
            for (int i = 0; i < cuantos * 4 && gente.Count < cuantos; i++)
            {
                var c = centros[azar.Next(centros.Count)];
                var p = c + new Vector3((float)azar.NextDouble() * 6f - 3f, 0f, (float)azar.NextDouble() * 6f - 3f);
                if (!NavMesh.SamplePosition(p, out var hit, 2f, NavMesh.AllAreas)) continue;
                var f = todos[(salto + gente.Count * 13) % todos.Count];
                var go = fabrica.Crear(f.Id, hit.position, Quaternion.Euler(0f, azar.Next(360), 0f), transform);
                var civil = go.GetComponent<CivilVida>();
                if (NavMesh.SamplePosition(hit.position + Quaternion.Euler(0f, azar.Next(360), 0f) * Vector3.forward * 6f, out var otro, 3f, NavMesh.AllAreas)) civil.Ruta = new[] { otro.position };
                gente.Add(civil);
                if (i % 7 == 0 && !RefugiosCiviles.Puntos.Contains(hit.position)) RefugiosCiviles.Puntos.Add(hit.position);
            }
            return gente.Count;
        }

        void OnDestroy() => RefugiosCiviles.Puntos.Clear();

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + 0.4f;
            var cam = CamaraPrincipal.Actual;
            var c = cam != null ? cam.transform.position : Vector3.zero;
            var ambiente = FindFirstObjectByType<CivilesDeAmbiente>();
            int libres = TopeComun - (ambiente != null ? ambiente.ActivosAhora : 0);
            gente.Sort((a, b) => (a.transform.position - c).sqrMagnitude.CompareTo((b.transform.position - c).sqrMagnitude));
            for (int i = 0; i < gente.Count; i++)
            {
                bool activo = i < Mathf.Max(8, libres) && (gente[i].transform.position - c).sqrMagnitude < 150f * 150f;
                if (gente[i].gameObject.activeSelf != activo) gente[i].gameObject.SetActive(activo);
            }
        }
    }
}
