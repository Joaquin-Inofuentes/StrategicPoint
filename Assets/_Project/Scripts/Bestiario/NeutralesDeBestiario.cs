using System;
using System.Collections.Generic;
using SP.Actors;
using SP.Core;
using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace SP.Bestiario
{
    // Bestias sueltas, neutrales, en los modos de soldados (campaña y Dominio). Apagado de fabrica. El bestiario solo sabe atacar a un
    // SupervivienteZombi: cada soldado cercano tiene una "sombra" que lo imita, y lo que la sombra recibe se le pasa al soldado. Las balas
    // les pegan por Bala() (enganche de Projectile). Limites: la IA de los soldados no las busca (las mata quien dispara a mano, o una bala
    // perdida); las explosiones no les hacen daño.
    public sealed class NeutralesDeBestiario : MonoBehaviour
    {
        public const int Tope = 2;
        public const float Cada = 45f, Primero = 30f, Cerca = 30f, Mordida = 0.5f;
        // Ajuste del jugador: se guarda (PlayerPrefs). La copia en memoria se vuelve a leer al entrar a jugar (R4).
        public const string Clave = "sp_bestiario_en_soldados";
        static bool? activo;
        public static bool Activo
        {
            get => activo ?? (activo = PlayerPrefs.GetInt(Clave, 0) == 1).Value;
            set { activo = value; PlayerPrefs.SetInt(Clave, value ? 1 : 0); PlayerPrefs.Save(); }
        }
        static NeutralesDeBestiario actual;

        public readonly List<InfectadoDeBestiario> Bestias = new List<InfectadoDeBestiario>();
        readonly Dictionary<Soldier, SupervivienteZombi> sombras = new Dictionary<Soldier, SupervivienteZombi>();
        readonly List<SupervivienteZombi> objetivos = new List<SupervivienteZombi>();
        readonly List<Soldier> presentes = new List<Soldier>();
        NavMeshDataInstance malla;
        System.Random azar = new System.Random(1);
        public int Semilla { set => azar = new System.Random(value); }
        readonly List<Soldier> candidatos = new List<Soldier>();
        // Por posicion: el orden de ActorRegistry depende de como Unity numero los objetos y cambiaba de una corrida a otra.
        static int PorPosicion(Soldier a, Soldier b)
        {
            var p = a.transform.position; var q = b.transform.position;
            return p.x != q.x ? p.x.CompareTo(q.x) : p.z != q.z ? p.z.CompareTo(q.z) : p.y.CompareTo(q.y);
        }
        float proximo = Primero;
        int creados;

        public static bool EsEscenaDeSoldados(string nombre) => nombre.StartsWith("SC_Dominio", StringComparison.Ordinal) || nombre.StartsWith("SC_Blockout_", StringComparison.Ordinal);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { activo = null; actual = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Escuchar() { SceneManager.sceneLoaded -= AlCargar; SceneManager.sceneLoaded += AlCargar; }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (Activo && EsEscenaDeSoldados(escena.name)) Crear(new Bounds(Vector3.zero, new Vector3(160f, 20f, 160f)));
        }

        public static NeutralesDeBestiario Crear(Bounds zona)
        {
            actual = new GameObject("NeutralesDeBestiario").AddComponent<NeutralesDeBestiario>();
            actual.Hornear(zona);
            CampoDePeligros.Limpiar();
            return actual;
        }

        // Las escenas de soldados usan su propia navegacion: los infectados necesitan la de Unity.
        void Hornear(Bounds zona)
        {
            Physics.SyncTransforms();
            var fuentes = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(zona, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), fuentes);
            fuentes.RemoveAll(f => f.component is CharacterController || f.component != null && f.component.GetComponentInParent<Soldier>() != null);
            malla = NavMesh.AddNavMeshData(NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, zona, Vector3.zero, Quaternion.identity));
        }

        public void Desarmar()
        {
            foreach (var b in Bestias) if (b != null) { b.Retirar(); Borrar(b.gameObject); }
            Bestias.Clear();
            foreach (var s in sombras.Values) if (s != null) Borrar(s.gameObject);
            sombras.Clear(); objetivos.Clear();
            CampoDePeligros.Limpiar();
            if (malla.valid) malla.Remove();
            if (actual == this) actual = null;
        }

        static void Borrar(GameObject go) { if (Application.isPlaying) Destroy(go); else DestroyImmediate(go); }

        void OnDestroy() { if (malla.valid) malla.Remove(); if (actual == this) actual = null; }

        void Update() => Paso(Time.deltaTime);

        SupervivienteZombi Sombra(Soldier s)
        {
            if (sombras.TryGetValue(s, out var x) && x != null) return x;
            var go = new GameObject("Sombra_" + s.Id) { layer = 2 };   // Ignore Raycast
            go.transform.SetParent(transform, false);
            var cc = go.AddComponent<CharacterController>(); cc.height = 2f; cc.radius = 0.3f; cc.detectCollisions = false;
            x = go.AddComponent<SupervivienteZombi>();
            x.Jugador = 100 + sombras.Count; x.SeLevantaSolo = false;   // nunca el jugador local: el medidor adaptativo la tomaba por el (A08-09)
            x.Preparar();
            foreach (var c in s.GetComponentsInChildren<Collider>()) Physics.IgnoreCollision(cc, c);
            return sombras[s] = x;
        }

        public void Paso(float dt)
        {
            if (dt <= 0f) return;
            proximo -= dt;
            if (proximo <= 0f) proximo = Soltar() ? Cada : 5f;
            // Sombras solo de quienes estan cerca de alguna bestia o de algo suyo.
            objetivos.Clear(); presentes.Clear();
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || !s.gameObject.activeInHierarchy || !s.Health.IsAlive || !HayAlgoCerca(s.transform.position)) continue;
                var sombra = Sombra(s);
                sombra.Teletransportar(s.transform.position);
                sombra.transform.rotation = s.transform.rotation;
                sombra.Salud.Initialize(sombra.Salud.ActorId, SupervivienteZombi.VidaMaxima);
                objetivos.Add(sombra); presentes.Add(s);
            }
            for (int i = Bestias.Count - 1; i >= 0; i--)
            {
                var b = Bestias[i];
                b.Paso(dt, objetivos);
                if (b.Muerto <= HordaZombi.SegundosDeCuerpoEnElPiso) continue;
                b.Retirar(); Bestias.RemoveAt(i); Borrar(b.gameObject);
            }
            CampoDePeligros.Paso(dt, objetivos);
            for (int i = 0; i < objetivos.Count; i++)
            {
                var sombra = objetivos[i]; var s = presentes[i];
                int dano = sombra.Salud.MaxHealth - sombra.Salud.Current;
                if (dano > 0) s.Health.TakeDamage(dano, -1);
                Vector3 arrastre = sombra.transform.position - s.transform.position; arrastre.y = 0f;   // cables, topetazos, iman
                if (arrastre.sqrMagnitude > 0.0004f && NavMesh.SamplePosition(sombra.transform.position, out _, 1.5f, NavMesh.AllAreas)) s.transform.position += arrastre;
            }
        }

        bool HayAlgoCerca(Vector3 p)
        {
            foreach (var b in Bestias) if ((b.transform.position - p).sqrMagnitude < Cerca * Cerca) return true;
            foreach (var q in CampoDePeligros.Activos) if ((q.Pos - p).sqrMagnitude < 64f) return true;
            return false;
        }

        // Aparece a 15-25 m de algun soldado vivo y a 12 m o mas de todos.
        bool Soltar()
        {
            int vivas = 0;
            foreach (var b in Bestias) if (b.Salud.IsAlive || b.PorVolver) vivas++;
            candidatos.Clear();
            foreach (var s in ActorRegistry.All) if (s != null) candidatos.Add(s);
            candidatos.Sort(PorPosicion);
            var todos = candidatos;
            if (vivas >= Tope || todos.Count == 0) return false;
            for (int intento = 0; intento < 60; intento++)
            {
                var s = todos[azar.Next(todos.Count)];
                if (s == null || !s.Health.IsAlive) continue;
                float a = (float)azar.NextDouble() * Mathf.PI * 2f, r = 15f + 10f * (float)azar.NextDouble();
                if (!NavMesh.SamplePosition(s.transform.position + new Vector3(Mathf.Cos(a) * r, -0.8f, Mathf.Sin(a) * r), out var h, 2f, NavMesh.AllAreas)) continue;
                bool encima = false;
                foreach (var o in todos) if (o != null && o.Health.IsAlive && (o.transform.position - h.position).sqrMagnitude < 144f) { encima = true; break; }
                if (encima) continue;
                // Tiene que verlo desde el piso: detras de una pared quedaba pegada contra ella sin llegar nunca.
                var meta = s.transform.position;
                if (!Vision.Libre(h.position + Vector3.up * 0.5f, new Vector3(meta.x, h.position.y + 0.5f, meta.z)) || !Vision.Libre(h.position + Vector3.up * 1.2f, meta)) continue;
                var fichas = CatalogoDeEnemigos.Todos;
                FichaDeEnemigo f;
                do f = fichas[azar.Next(fichas.Count)]; while (!BestiarioEnCampana.Sirve(f));
                var bestia = InfectadoDeBestiario.Crear(transform, f, 2000 + creados++);
                bestia.Aparecer(h.position);
                bestia.Mordida = Mordida;
                Bestias.Add(bestia);
                return true;
            }
            return false;
        }

        // Una bala de los modos de soldados: ¿el tramo que recorrio toca una bestia antes que la pared? La cobra.
        public static bool Bala(Vector3 desde, Vector3 hasta, int dano, int tirador, Vector3? pared)
        {
            if (actual == null || actual.Bestias.Count == 0) return false;
            var tramo = hasta - desde;
            float largo = tramo.magnitude;
            if (largo < 0.0001f) return false;
            float tope = pared.HasValue ? Vector3.Distance(desde, pared.Value) : largo;
            var rayo = new Ray(desde, tramo / largo);
            foreach (var b in actual.Bestias)
            {
                if (!b.Salud.IsAlive || !b.GetComponent<Collider>().Raycast(rayo, out _, tope)) continue;
                b.Salud.TakeDamage(b.Mitigar(dano, desde), tirador);
                return true;
            }
            return false;
        }
    }
}
