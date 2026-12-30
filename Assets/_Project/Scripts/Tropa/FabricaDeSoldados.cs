using System;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Player;

namespace SP.Tropa
{
    // Lo que un modo pide al reclutar. Solo cambian los datos; el alta es siempre la misma.
    public struct PedidoDeSoldado
    {
        public GameObject Prefab;
        public Transform Padre;
        public string Nombre;
        public TeamId Bando;
        public ClaseDeTropa Clase;            // SinDefinir: lo viste su nombre (enemigos especiales y escenas viejas)
        public RoleType? Rol;                 // null = el de la clase
        public int Vida;                      // vida final, ya con el aguante del modo
        public Vector3 Punto;                 // en el piso
        public Quaternion Rumbo;
        public float RadioDeMalla;            // hasta donde se busca piso caminable
        public ProjectilePool Balas;          // null = la activa
        public float Vision, Ataque;          // 0 = los del prefab
        public bool MismasArmas;              // los dos bandos con el arsenal propio (RTS, Bandera)
        // Distinto de 0: va a convertirse en un enemigo especial de esa clase (un infectado de tal especie). Sale de la pila de los ya
        // convertidos si hay alguno y, al retirarse, vuelve a ella armado (ReservaDeSoldados.MarcarEspecial).
        public int Especial;
    }

    // Unico lugar donde nace y se va un soldado reclutado. La reserva de soldados precalentados (ReservaDeSoldados) se engancha aca.
    public static class FabricaDeSoldados
    {
        public static int Creados { get; private set; }
        public static int Retirados { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Creados = Retirados = 0; }

        public static Soldier Crear(in PedidoDeSoldado p)
        {
            if (p.Prefab == null) return null;
            var punto = p.Punto;
            if (NavMesh.SamplePosition(punto, out var hit, p.RadioDeMalla > 0f ? p.RadioDeMalla : 4f, NavMesh.AllAreas)) punto = hit.position;
            var nace = punto + Vector3.up * SoldierMotor.PivoteSobrePiso;
            var s = p.Especial != 0 ? ReservaDeSoldados.Tomar(p.Prefab, nace, p.Rumbo, p.Padre, p.Especial) : null;
            if (s == null) s = ReservaDeSoldados.Tomar(p.Prefab, nace, p.Rumbo, p.Padre);
            GameObject go;
            if (s != null) go = s.gameObject;
            else
            {
                go = UnityEngine.Object.Instantiate(p.Prefab, nace, p.Rumbo, p.Padre);
                s = go.GetComponent<Soldier>();
                if (s == null) { Quitar(go); return null; }
                // Al que va a ser especial la foto se le toma ya convertido (al montarse): la de recien nacido no se usaria nunca.
                if (p.Especial == 0) ReservaDeSoldados.Marcar(go, p.Prefab);
            }
            go.name = p.Nombre;
            s.Clase = p.Clase;
            var rol = p.Rol ?? (CatalogoDeTropa.Existe(p.Clase) ? CatalogoDeTropa.De(p.Clase).Rol : RoleType.Enemy);
            s.Configure(p.Nombre, p.Bando, rol, p.Vida);
            s.Bootstrap();
            s.Weapon?.Bootstrap();
            s.Brain?.Bootstrap();
            ApoyoEnElPiso.Apoyar(go.transform);
            var balas = p.Balas != null ? p.Balas : ProjectilePool.Activo;
            if (s.Weapon != null && balas != null) s.Weapon.SetPool(balas);
            Equipar(s, p.MismasArmas);
            if (s.Brain != null)
            {
                s.Brain.SetPatrolWaypoints(null);   // el prefab del rival trae una ronda fija a (20,20)-(30,30): sin orden, se iban todos ahi
                if (p.Vision > 0f) s.Brain.ConfigurarAlcances(p.Vision, p.Ataque);
                AlcancesDelTipo(s);
                if (Application.isPlaying) s.Brain.ReactivarNavegacion();
            }
            Creados++;
            return s;
        }

        // Copia de un soldado ya armado de la escena (las tandas de Operacion, la practica del tutorial): conserva rol, vida, arsenal y ruta del
        // original y nace exactamente donde se pide. Sin 'conPadre', cuelga de donde cuelga el original.
        public static Soldier Clonar(GameObject plantilla, Vector3 posicion, Quaternion rumbo, string nombre, bool activo = true, Transform padre = null, bool conPadre = false)
        {
            if (plantilla == null) return null;
            var go = UnityEngine.Object.Instantiate(plantilla, posicion, rumbo, conPadre ? padre : plantilla.transform.parent);
            go.name = nombre;
            go.SetActive(activo);
            var s = go.GetComponent<Soldier>();
            if (s == null) { Quitar(go); return null; }
            Creados++;
            return s;
        }

        // Solo el blanco: vida, bando y volumen, sin cuerpo humano, arma ni cerebro. Lo lleva adentro lo que tiene cuerpo y conducta propios (los
        // infectados de Sal Negra) para que balas, mira, minimapa y conteos lo traten como a cualquier rival. 'pies' son los pies de quien lo lleva.
        public static Soldier Anfitrion(Transform pies, string nombre, TeamId bando, int vida, CapsuleCollider forma)
        {
            var go = new GameObject(nombre);
            go.transform.SetParent(pies, false);
            go.transform.localPosition = Vector3.up * SoldierMotor.PivoteSobrePiso;
            var c = go.AddComponent<CapsuleCollider>();
            c.center = forma.center - Vector3.up * SoldierMotor.PivoteSobrePiso; c.height = forma.height; c.radius = forma.radius;
            go.AddComponent<Health>();
            var s = go.AddComponent<Soldier>();
            s.Configure(nombre, bando, RoleType.Enemy, vida);
            s.Bootstrap();
            Creados++;
            return s;
        }

        // Aspecto, arsenal, granadas y velocidad de la clase. Sin clase, el soldado queda como lo deje SoldierLook por su nombre.
        public static void Equipar(Soldier s, bool mismasArmas = false)
        {
            if (s == null || !CatalogoDeTropa.Existe(s.Clase)) return;
            var ficha = CatalogoDeTropa.De(s.Clase);
            var look = s.GetComponent<SoldierLook>();
            if (look != null) look.Aplicar();
            if (s.Motor != null) s.Motor.FactorDeClase = ficha.Rapidez;
            var w = s.Weapon;
            if (w == null) return;
            w.Loadout.Clear();
            w.Loadout.AddRange(mismasArmas ? ficha.Arsenal : ficha.ArsenalPara(s.Team));
            w.EquipFromLoadout(0);
            w.ReponerGranadas(ficha.Granadas);
            Tipos.SoldadoDeTipo.Poner(s, ficha);
        }

        // El tipo especializado ve al menos hasta donde trabaja; con el arma comun (ordenes de ataque) no se aleja mas de lo que rinde.
        static void AlcancesDelTipo(Soldier s)
        {
            var tipo = CatalogoDeTropa.Existe(s.Clase) ? CatalogoDeTropa.De(s.Clase).Tipo : null;
            if (tipo == null) return;
            s.Brain.ConfigurarAlcances(Mathf.Clamp(tipo.Alcance + 6f, 22f, 45f), Mathf.Clamp(tipo.Alcance, 8f, 22f));
        }

        // Baja definitiva del cuerpo: deja de existir para la IA, los conteos y el auxilio.
        public static void Retirar(Soldier s)
        {
            if (s == null) return;
            ActorRegistry.Unregister(s);
            Retirados++;
            Tipos.SoldadoDeTipo.Quitar(s);
            if (!ReservaDeSoldados.Devolver(s)) Quitar(s.gameObject);
        }

        static void Quitar(GameObject go)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(go); else UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
