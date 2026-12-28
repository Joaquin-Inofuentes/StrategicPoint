using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using SP.Operacion;
using SP.Core;
using SP.Actors;

namespace SP.Vida.Gente
{
    // Puebla niveles existentes con civiles. No reemplaza CivilesDeAmbiente: convive y comparte el tope de activos.
    public sealed class GenteDeNivel : MonoBehaviour
    {
        public static readonly string[] Escenas = { "SC_Operacion", "SC_Gameplay", "SC_Nivel3" };
        // Integracion (coordinador): apagada de fabrica hasta medir balance y rendimiento de los tres niveles con civiles
        // (partidas automaticas antes y despues, bala real contra civil). La enciende sub24 con su opcion en CONTENIDO.
        public static bool Activa = false;
        public const int TopeComun = 60, Cuantos = 24, PorCorrillo = 6;
        readonly List<CivilVida> gente = new List<CivilVida>();
        public IReadOnlyList<CivilVida> Gente => gente;   // todos, activos o no
        float proximo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Escuchar()
        {
            SceneManager.sceneLoaded -= AlCargar; SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (SP.Red.CampanaEnRed.SoyInvitado) return;   // en red la gente llega del anfitrion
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
            var ambiente = CivilesDeAmbiente.Actual;
            if (ambiente != null)
                foreach (var r in ambiente.rutas)
                    if (r?.puntos != null) centros.AddRange(r.puntos);
            if (centros.Count == 0) centros.AddRange(malla.vertices);
            if (centros.Count == 0) return 0;
            var fabrica = new FabricaCiviles();
            var todos = fabrica.Catalogo.Todos;
            if (todos.Count == 0) return 0;
            // Corrillos de 6 (no gente suelta por todo el mapa). Fuera de la ciudad, entre 15 y 60 m de donde arranca el jugador.
            if (ambiente == null)
            {
                foreach (var s in ActorRegistry.All)
                    if (s != null && s.Team == SP.Combat.TeamId.Player)
                    {
                        var origen = s.transform.position;
                        var cerca = centros.FindAll(p => { float d = (p - origen).sqrMagnitude; return d > 15f * 15f && d < 60f * 60f; });
                        if (cerca.Count > 0) centros = cerca;
                        break;
                    }
            }
            var anclas = new List<Vector3>();
            for (int i = 0; i < 200 && anclas.Count < cuantos / PorCorrillo; i++)
            {
                var c = centros[azar.Next(centros.Count)];
                if (!NavMesh.SamplePosition(c, out var h, 3f, NavMesh.AllAreas)) continue;
                if (anclas.TrueForAll(a => (a - h.position).sqrMagnitude > 14f * 14f)) anclas.Add(h.position);
            }
            if (anclas.Count == 0) return 0;
            int salto = azar.Next(todos.Count);
            for (int i = 0; i < cuantos * 6 && gente.Count < cuantos; i++)
            {
                var ancla = anclas[(gente.Count / PorCorrillo) % anclas.Count];
                var p = ancla + new Vector3((float)azar.NextDouble() * 12f - 6f, 0f, (float)azar.NextDouble() * 12f - 6f);
                if (!NavMesh.SamplePosition(p, out var hit, 2f, NavMesh.AllAreas)) continue;
                if (gente.Exists(g => (g.transform.position - hit.position).sqrMagnitude < 1.6f * 1.6f)) continue;
                var f = todos[(salto + gente.Count * 13) % todos.Count];
                var go = fabrica.Crear(f.Id, hit.position, Quaternion.Euler(0f, azar.Next(360), 0f), transform);
                var civil = go.GetComponent<CivilVida>();
                if (NavMesh.SamplePosition(hit.position + Quaternion.Euler(0f, azar.Next(360), 0f) * Vector3.forward * 6f, out var otro, 3f, NavMesh.AllAreas)) civil.Ruta = new[] { otro.position };
                gente.Add(civil);
                if (gente.Count % PorCorrillo == 1) RefugiosCiviles.Puntos.Add(hit.position + new Vector3(0f, 0f, 8f));
            }
            return gente.Count;
        }

        // [integracion] acceso sin busqueda global de escena (lo consulta RecorridoCiviles).
        public static GenteDeNivel Actual { get; private set; }
        void Awake() => Actual = this;
        void OnDestroy() { if (Actual == this) Actual = null; RefugiosCiviles.Puntos.Clear(); }

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + 0.4f;
            var cam = CamaraPrincipal.Actual;
            var c = cam != null ? cam.transform.position : Vector3.zero;
            var ambiente = CivilesDeAmbiente.Actual;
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
