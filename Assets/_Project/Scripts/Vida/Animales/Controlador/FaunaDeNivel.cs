using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace SP.Vida.Fauna
{
    // Puebla un nivel con fauna de su bioma. Encendida de fabrica (Configuraciones > CONTENIDO > FAUNA; -fauna la fuerza).
    // Es paisaje: sus capsulas quedan apagadas, asi ninguna consulta de fisica la ve (ni balas, ni apuntado, ni ordenes, ni la IA);
    // en zombis el tiro del superviviente la hiere igual porque Tiro() calcula el cruce por su cuenta.
    public sealed class FaunaDeNivel : MonoBehaviour
    {
        public const int MaxActivos = 40;
        // La Operacion son cuatro escenas que se cargan juntas: el tope es del nivel entero, no de cada una.
        public const int TopeDeOperacion = 20;
        static readonly List<FaunaDeNivel> pobladas = new List<FaunaDeNivel>();
        static int QuedanEn(string escena)
        {
            if (!escena.StartsWith("SC_Operacion")) return MaxActivos;
            int hay = 0;
            for (int i = pobladas.Count - 1; i >= 0; i--)
            {
                if (pobladas[i] == null) pobladas.RemoveAt(i);
                else hay += pobladas[i].Animales.Count;
            }
            return Mathf.Max(0, TopeDeOperacion - hay);
        }
        public const string Clave = "sp_fauna";
        static bool? activo;
        static bool forzada, anulada;
        public static bool Activo
        {
            get => !anulada && (forzada || (activo ?? (activo = PlayerPrefs.GetInt(Clave, 1) == 1).Value));
            set { activo = value; PlayerPrefs.SetInt(Clave, value ? 1 : 0); PlayerPrefs.Save(); }
        }
        public static readonly Dictionary<string, string[]> Biomas = new Dictionary<string, string[]>();
        public static readonly Dictionary<string, int> Densidad = new Dictionary<string, int>();   // animales como mucho en cada escena

        static void Escena(string nombre, int cuantos, params string[] habitats) { Biomas[nombre] = habitats; Densidad[nombre] = cuantos; }

        static FaunaDeNivel()
        {
            Escena("SC_Gameplay", 16, "granja", "ciudad", "hogar");
            Escena("SC_Nivel3", 20, "bosque", "montana", "pradera");
            Escena("SC_Nivel4", 16, "desierto", "sabana");
            Escena("SC_Nivel5", 16, "pradera", "montana", "cielo");
            Escena("SC_Operacion", 5, "pradera", "desierto", "cielo");
            Escena("SC_Operacion_Cuarteles", 5, "ciudad", "hogar");
            Escena("SC_Operacion_Ruta", 5, "pradera", "desierto", "sabana");
            Escena("SC_Operacion_Ciudad", 5, "ciudad", "hogar");
            Escena("SC_Dominio", 20, "sabana", "pradera", "desierto", "cielo");
            Escena("SC_DominioBruma", 16, "bosque", "pradera", "humedal");
            Escena("SC_Bandera_Rio", 14, "humedal", "bosque", "pradera");
            Escena("SC_Bandera_Cantera", 14, "desierto", "montana", "cielo");
            // Zombis: sin fauna en los capitulos 1-3 ni en la Estacion y la Represa (la mediana subia 17-27 % o mas, tope 15; ver sub24.md).
            for (int n = 4; n <= 7; n++) Escena("SC_Zombi_N" + n, 4, "ciudad", "hogar", "cueva");
            Escena("SC_ZombiOlas_Playa", 3, "ciudad", "hogar");
        }
        public readonly List<AnimalVida> Animales = new List<AnimalVida>();
        readonly FabricaAnimales fabrica = new FabricaAnimales();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { activo = null; forzada = anulada = false; pobladas.Clear(); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Enganchar()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-fauna") >= 0) forzada = true;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-sinfauna") >= 0) anulada = true;
            SceneManager.sceneLoaded -= AlCargar; SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene s, LoadSceneMode modo)
        {
            if (SP.Red.CampanaEnRed.SoyInvitado) return;   // en red los animales llegan del anfitrion
            if (!Activo || !Biomas.ContainsKey(s.name)) return;
            var go = new GameObject("FaunaDeNivel");
            SceneManager.MoveGameObjectToScene(go, s);
            go.AddComponent<FaunaDeNivel>();
        }

        // Algunos niveles hornean el NavMesh en su propio Start: se espera a que exista.
        System.Collections.IEnumerator Start()
        {
            for (int i = 0; i < 90; i++)
            {
                yield return null;
                if (NavMesh.SamplePosition(Vector3.zero, out _, 500f, NavMesh.AllAreas)) break;
            }
            Poblar(gameObject.scene.name);
        }

        // En los niveles de zombis no se dispara con ShotFiredEvent: JuegoZombi y JuegoDeOlas suman TiroDeZombis al evento de cada superviviente.
        public static FaunaDeNivel Actual { get; private set; }
        void OnEnable() => Actual = this;
        void OnDisable() { if (Actual == this) Actual = null; }
        public static void TiroDeZombis(SP.Zombis.SupervivienteZombi quien, Vector3 desde, Vector3 hasta) { if (Actual != null) Actual.Tiro(quien, desde, hasta); }

        // El tiro pasa a menos de un radio del medio del animal: la bala no se frena, pero lo hiere.
        public static bool Cruza(AnimalVida a, Vector3 desde, Vector3 hasta)
        {
            var c = a.GetComponent<CapsuleCollider>();
            var centro = a.transform.TransformPoint(c.center);
            var tramo = hasta - desde;
            float k = tramo.sqrMagnitude > 0.0001f ? Mathf.Clamp01(Vector3.Dot(centro - desde, tramo) / tramo.sqrMagnitude) : 0f;
            return (desde + tramo * k - centro).magnitude <= Mathf.Max(c.radius, c.height * 0.35f);
        }

        public void Tiro(SP.Zombis.SupervivienteZombi quien, Vector3 desde, Vector3 hasta)
        {
            foreach (var a in Animales)
            {
                if (a == null || !a.Vida.IsAlive) continue;
                if ((a.transform.position - desde).sqrMagnitude <= AnimalVida.OidoDeDisparo * AnimalVida.OidoDeDisparo) a.Estimular(Estimulo.Disparo, desde, 1f);
                if (Cruza(a, desde, hasta)) a.Vida.TakeDamage(SP.Zombis.SupervivienteZombi.DanoPorTiro, -1);
            }
        }

        static bool HayAlguienCerca(Vector3 p)
        {
            foreach (var s in SP.Core.ActorRegistry.All)
                if (s != null && (s.transform.position - p).sqrMagnitude < 64f) return true;
            return false;
        }

        public int Poblar(string escena)
        {
            if (!Biomas.TryGetValue(escena, out var habitats)) return 0;
            var candidatos = new List<FichaAnimal>();
            var cat = FabricaAnimales.Cargar();
            foreach (var f in cat.Todos)
                if (!cat.EsVariante(f.Id) && !f.Acuatico && f.Reaccion != "embiste" && f.Reaccion != "ataca" && System.Array.IndexOf(habitats, f.Habitat) >= 0) candidatos.Add(f);
            if (candidatos.Count == 0) return 0;
            var malla = NavMesh.CalculateTriangulation();
            if (malla.vertices.Length == 0) return 0;
            int semilla = 7919;
            foreach (var c in escena) semilla = unchecked(semilla * 31 + c);
            var azar = new System.Random(semilla);
            int tope = Densidad.TryGetValue(escena, out var cuantos) ? Mathf.Min(cuantos, MaxActivos) : MaxActivos;
            tope = Mathf.Min(tope, QuedanEn(escena) + Animales.Count);
            pobladas.Remove(this); pobladas.Add(this);
            int intentos = 0;
            while (Animales.Count < tope && intentos++ < 200)
            {
                var f = candidatos[azar.Next(candidatos.Count)];
                int grupo = f.Social == "solo" ? 1 : f.Social == "pareja" ? 2 : 4;
                var centro = malla.vertices[azar.Next(malla.vertices.Length)];
                AnimalVida lider = null;
                for (int i = 0; i < grupo && Animales.Count < tope; i++)
                {
                    var p = centro + new Vector3((float)azar.NextDouble() * 4f - 2f, 0f, (float)azar.NextDouble() * 4f - 2f);
                    if (!NavMesh.SamplePosition(p, out var h, 3f, NavMesh.AllAreas) || HayAlguienCerca(h.position)) continue;
                    var go = fabrica.Crear(f.Id, h.position, Quaternion.Euler(0f, azar.Next(360), 0f), transform);
                    if (go == null) break;
                    var a = go.GetComponent<AnimalVida>();
                    go.GetComponent<CapsuleCollider>().enabled = false;
                    a.Salto = 4;
                    if (lider == null) lider = a; else { a.Lider = lider; a.Puesto = new Vector3((i % 2 == 0 ? 1f : -1f) * i * 0.8f, 0f, -i * 0.9f); }
                    Animales.Add(a);
                }
            }
            return Animales.Count;
        }
    }
}
