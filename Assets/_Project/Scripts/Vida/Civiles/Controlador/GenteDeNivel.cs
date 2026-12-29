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
        // Niveles donde la integracion existe. De fabrica solo entran los que aguantaron la medicion (DeFabrica, ver sub25.md).
        public static readonly string[] Escenas = { "SC_Operacion", "SC_Gameplay", "SC_Nivel3" };
        public static readonly string[] DeFabrica = { "SC_Operacion", "SC_Gameplay" };   // SC_Nivel3: mediana +29 % (tope 15)
        public const string Clave = "sp_civiles_niveles";
        // Opcion CIVILES EN NIVELES de Configuraciones > Contenido. -civiles / -sinciviles (medicion) mandan sin tocar la preferencia.
        static bool? activa, forzada;
        public static bool Activa
        {
            get => forzada ?? (activa ?? (activa = PlayerPrefs.GetInt(Clave, 1) == 1).Value);
            set { activa = value; PlayerPrefs.SetInt(Clave, value ? 1 : 0); PlayerPrefs.Save(); }
        }
        // Pruebas y recorridos: pone o quita los civiles en TODOS los niveles de Escenas solo en esta corrida.
        public static void Forzar(bool? si) => forzada = si;
        public static bool Puebla(string escena) =>
            Activa && System.Array.IndexOf(forzada == true ? Escenas : DeFabrica, escena) >= 0;
        // TopeComun cuenta a TODOS (ambiente + estos). Minimo: los que el ambiente les deja libres aunque haya de sobra cerca.
        public const int TopeComun = 60, Cuantos = 24, PorCorrillo = 6, Minimo = 8;
        // Operacion ya tiene la gente de ambiente: con 24 la mediana subia mas del 15 %, con la mitad no (ver sub25.md).
        public static int CuantosEn(string escena) => escena == "SC_Operacion" ? 12 : Cuantos;
        public static int Reserva => Actual != null ? Mathf.Min(Minimo, Actual.gente.Count) : 0;
        readonly List<CivilVida> gente = new List<CivilVida>();
        public IReadOnlyList<CivilVida> Gente => gente;   // todos, activos o no
        float proximo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { activa = null; forzada = null; }

        // BeforeSceneLoad: asi tambien llega el aviso de la escena con la que arranca el juego o el Play del Editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Escuchar()
        {
            var args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-civiles") >= 0) forzada = true;
            if (System.Array.IndexOf(args, "-sinciviles") >= 0) forzada = false;
            SceneManager.sceneLoaded -= AlCargar; SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (SP.Red.CampanaEnRed.SoyInvitado) return;   // en red la gente llega del anfitrion
            if (!Puebla(escena.name)) return;
            var go = new GameObject("GenteDeNivel");
            SceneManager.MoveGameObjectToScene(go, escena);
            go.AddComponent<GenteDeNivel>();
        }

        System.Collections.IEnumerator Start()
        {
            yield return null; yield return null;
            int n = Poblar(CuantosEn(gameObject.scene.name), new System.Random(gameObject.scene.name.Length * 7919));
            GameLog.Line("civiles en " + gameObject.scene.name + ": " + n);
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

        // Orden por insercion: List.Sort pide un delegado en cada llamada, y de un repaso al otro la lista casi no cambia.
        void OrdenarPorCercania(Vector3 ojo)
        {
            for (int i = 1; i < gente.Count; i++)
            {
                var g = gente[i];
                float d = (g.transform.position - ojo).sqrMagnitude;
                int j = i - 1;
                while (j >= 0 && (gente[j].transform.position - ojo).sqrMagnitude > d) { gente[j + 1] = gente[j]; j--; }
                gente[j + 1] = g;
            }
        }

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + 0.4f;
            var cam = CamaraPrincipal.Actual;
            var c = cam != null ? cam.transform.position : Vector3.zero;
            var ambiente = CivilesDeAmbiente.Actual;
            // El ambiente ya deja Reserva libre; hasta que repase, los civiles esperan: nunca se pasa el tope.
            int libres = TopeComun - (ambiente != null ? ambiente.ActivosAhora : 0);
            OrdenarPorCercania(c);
            for (int i = 0; i < gente.Count; i++)
            {
                bool activo = i < libres && (gente[i].transform.position - c).sqrMagnitude < 150f * 150f;
                if (gente[i].gameObject.activeSelf != activo) gente[i].gameObject.SetActive(activo);
            }
        }
    }
}
