using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.Ai.Goap
{
    // Escena de demostracion (SC_GoapDemo): arma una arena con coberturas, dos bandos con GOAP y el visor. Se reinicia sola.
    public sealed class DemoGoap : MonoBehaviour
    {
        public GameObject prefabAliado, prefabEnemigo;
        public Projectile prefabProyectil;
        public int aliados = 4, enemigos = 7;

        readonly List<Soldier> spawneados = new List<Soldier>();
        ProjectilePool pool;
        float relojDeFin;
        public int Rondas { get; private set; }

        void Start()
        {
            ActorRegistry.Clear();
            var arena = new GameObject("Arena").transform;
            Caja(arena, "Piso", new Vector3(0f, -0.5f, 0f), new Vector3(60f, 1f, 60f), new Color(0.35f, 0.33f, 0.28f));
            for (int i = -2; i <= 2; i++)
            {
                Caja(arena, "Parapeto", new Vector3(i * 8f, 0.6f, i % 2 == 0 ? -4f : -7f), new Vector3(3f, 1.2f, 0.8f), new Color(0.5f, 0.45f, 0.35f));
                Caja(arena, "Parapeto", new Vector3(i * 8f, 0.6f, i % 2 == 0 ? 5f : 8f), new Vector3(3f, 1.2f, 0.8f), new Color(0.5f, 0.45f, 0.35f));
            }
            Caja(arena, "Bloque", new Vector3(-12f, 1.2f, 0f), new Vector3(2f, 2.4f, 4f), new Color(0.4f, 0.4f, 0.42f));
            Caja(arena, "Bloque", new Vector3(12f, 1.2f, 1f), new Vector3(2f, 2.4f, 4f), new Color(0.4f, 0.4f, 0.42f));
            Physics.SyncTransforms();
            Hornear(arena);
            Coberturas.Registrar();

            var go = new GameObject("Proyectiles");
            pool = go.AddComponent<ProjectilePool>();
            pool.Configure(prefabProyectil, 40);
            pool.Bootstrap();
            if (WorldSimulationDriver.Instance == null) new GameObject("Simulacion").AddComponent<WorldSimulationDriver>();
            var visor = gameObject.AddComponent<VisorGoap>();
            visor.visible = true;
            Ronda();
        }

        NavMeshDataInstance malla;

        void Hornear(Transform arena)
        {
            var fuentes = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(arena, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), fuentes);
            var datos = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(Vector3.zero, new Vector3(70f, 10f, 70f)),
                Vector3.zero, Quaternion.identity);
            malla = NavMesh.AddNavMeshData(datos);
        }

        void OnDestroy() => malla.Remove();

        static void Caja(Transform padre, string nombre, Vector3 pos, Vector3 escala, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = nombre;
            go.transform.SetParent(padre, false);
            go.transform.position = pos;
            go.transform.localScale = escala;
            go.GetComponent<Renderer>().material.color = color;
        }

        void Ronda()
        {
            Rondas++;
            foreach (var s in spawneados) if (s != null) { ActorRegistry.Unregister(s); Destroy(s.gameObject); }
            spawneados.Clear();
            for (int i = 0; i < aliados; i++) Crear(prefabAliado, TeamId.Player, i, aliados, -14f, i == 0 ? RoleType.Medic : RoleType.Assault);
            for (int i = 0; i < enemigos; i++)
                Crear(prefabEnemigo, TeamId.Enemy, i, enemigos, 14f, i == 0 ? RoleType.Medic : i % 3 == 0 ? RoleType.Flanker : RoleType.Assault);
        }

        void Crear(GameObject prefab, TeamId bando, int i, int total, float z, RoleType rol)
        {
            var pos = new Vector3((i - (total - 1) * 0.5f) * 4f, 0.8f, z);
            var go = Instantiate(prefab, pos, Quaternion.Euler(0f, z < 0f ? 0f : 180f, 0f));
            var s = go.GetComponent<Soldier>();
            string nombre = (bando == TeamId.Player ? "Azul " : "Rojo ") + (i + 1) + (rol == RoleType.Medic ? " (medico)" : "");
            go.name = nombre;
            s.Configure(nombre, bando, rol, bando == TeamId.Player ? 160 : 100);
            s.Bootstrap();
            if (s.Weapon != null) s.Weapon.SetPool(pool);
            s.Brain.enabled = true;
            s.Brain.ConfigurarAlcances(34f, 16f);
            ServicioGoap.Activar(s);
            spawneados.Add(s);
        }

        void Update()
        {
            int a = 0, e = 0;
            foreach (var s in spawneados)
                if (s != null && s.Health.IsAlive) { if (s.Team == TeamId.Player) a++; else e++; }
            relojDeFin = a == 0 || e == 0 ? relojDeFin + Time.deltaTime : 0f;
            if (relojDeFin > 4f) { relojDeFin = 0f; Ronda(); }
        }
    }
}
