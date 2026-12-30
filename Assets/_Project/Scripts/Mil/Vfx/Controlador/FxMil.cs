using System.Collections.Generic;
using SP.Efectos;
using SP.Mil.Fx.Modelo;
using SP.Mil.Fx.Vista;
using SP.Vfx;
using UnityEngine;

namespace SP.Mil.Fx.Controlador
{
    // API de juego de los efectos "mil": agenda los retardos, respeta -vfxoff y el presupuesto, y recicla sus instancias.
    //   FxMil.Lanzar("explosion_polvo-03", punto, normal);   int id = FxMil.Seguir("aura_fuego-01", unidad, 5f);  FxMil.Quitar(id);
    public static class FxMil
    {
        public const int MaxActivos = 64;

        sealed class Instancia
        {
            public int Id, Siguiente, Ciclo;
            public FichaFx Ficha;
            public IReproductorFx Reproductor;
            public List<(float t, PasoFx p, float fase)> Guion;
            public float Reloj, Resta, Escala;
            public Vector3 Punto, Normal;
            public Color? Tinte;
            public Transform Sigue;
        }

        static readonly List<Instancia> activas = new List<Instancia>(MaxActivos);
        static readonly Stack<Instancia> libres = new Stack<Instancia>(MaxActivos);
        static readonly Dictionary<FichaFx, List<(float, PasoFx, float)>> guiones = new Dictionary<FichaFx, List<(float, PasoFx, float)>>();
        static int ultimo;

        public static int Activos => activas.Count;
        public static int Creadas => activas.Count + libres.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar()
        {
            activas.Clear();
            libres.Clear();
            guiones.Clear();
            ultimo = 0;
        }

        public static int Lanzar(string id, Vector3 punto, Vector3 normal, float escala = 1f, Color? tinte = null) => Crear(id, punto, normal, escala, tinte, null, 0f);

        public static int Seguir(string id, Transform a, float segundos) =>
            a == null ? 0 : Crear(id, a.position, Vector3.up, 1f, null, a, Mathf.Max(0.05f, segundos));

        public static void Quitar(int manejador)
        {
            for (int i = 0; i < activas.Count; i++)
                if (activas[i].Id == manejador) { Liberar(i); return; }
        }

        public static void QuitarTodos()
        {
            for (int i = activas.Count - 1; i >= 0; i--) Liberar(i);
        }

        // Al cargar el nivel: el guion de cada efecto que el juego puede pedir en esta escena (armarlo en el primer impacto pedia memoria
        // en plena pelea). No lanza nada.
        public static void Precalentar(IEnumerable<string> ids)
        {
            // Las instancias se reciclan, pero la pila arrancaba vacia: las primeras 64 se creaban de a una, en los primeros efectos.
            while (activas.Count + libres.Count < MaxActivos) libres.Push(new Instancia());
            if (Application.isPlaying) FxMilReloj.Asegurar();
            foreach (var id in ids)
            {
                var f = id != null ? CatalogoFx.Actual.Buscar(id) : null;
                if (f != null && !guiones.ContainsKey(f)) guiones[f] = Medicion.Guion(f);
            }
        }

        static int Crear(string id, Vector3 punto, Vector3 normal, float escala, Color? tinte, Transform sigue, float segundos)
        {
            if (SP.Vfx.Vfx.Apagado || !VfxNucleo.Valido(punto)) return 0;
            var f = CatalogoFx.Actual.Buscar(id);
            if (f == null || !(CatalogoFx.Actual.Receta(f.Familia) is IReproductorFx rep)) return 0;
            if (!VfxNucleo.Actual.EnRango(punto)) return 0;
            if (!guiones.TryGetValue(f, out var guion)) guiones[f] = guion = Medicion.Guion(f);
            if (activas.Count >= MaxActivos) Liberar(0);    // se recicla el mas viejo
            var x = libres.Count > 0 ? libres.Pop() : new Instancia();
            x.Id = ++ultimo; x.Ficha = f; x.Reproductor = rep; x.Guion = guion; x.Reloj = 0f; x.Siguiente = 0; x.Ciclo = 0; x.Resta = segundos;
            x.Punto = punto; x.Normal = VfxNucleo.Valido(normal) && normal.sqrMagnitude > 1e-4f ? normal.normalized : Vector3.up;
            x.Escala = VfxNucleo.Valido(escala) ? Mathf.Clamp(escala, 0.1f, 5f) : 1f; x.Tinte = tinte; x.Sigue = sigue;
            activas.Add(x);
            if (Application.isPlaying) FxMilReloj.Asegurar();
            Emitir(x);
            return x.Id;
        }

        static void Liberar(int i)
        {
            var x = activas[i];
            activas.RemoveAt(i);
            x.Ficha = null; x.Sigue = null; x.Reproductor = null;
            libres.Push(x);
        }

        static void Emitir(Instancia x)
        {
            if (x.Siguiente >= x.Guion.Count) return;
            if (x.Sigue != null) x.Punto = x.Sigue.position;
            var pedido = new PedidoFx(x.Punto, x.Normal, x.Escala, x.Tinte, x.Sigue, x.Ciclo);
            var n = VfxNucleo.Actual;
            while (x.Siguiente < x.Guion.Count && x.Guion[x.Siguiente].t <= x.Reloj + 1e-4f)
            {
                var (_, p, fase) = x.Guion[x.Siguiente++];
                x.Reproductor.Paso(n, x.Ficha, p, pedido, fase);
            }
        }

        public static void Tick(float dt)
        {
            if (!(dt > 0f)) return;
            for (int i = activas.Count - 1; i >= 0; i--)
            {
                var x = activas[i];
                x.Reloj += dt;
                bool seguido = x.Resta > 0f;
                if (seguido)
                {
                    x.Resta -= dt;
                    if (x.Sigue == null || !x.Sigue.gameObject.activeInHierarchy || x.Resta <= 0f) { Liberar(i); continue; }   // los soldados de pool se apagan
                }
                Emitir(x);
                if (x.Siguiente < x.Guion.Count) continue;
                // Un efecto seguido vuelve a empezar; los demas terminan cuando vence lo ultimo emitido.
                if (seguido)
                {
                    float periodo = x.Ficha.Sigue ? Mathf.Max(0.1f, x.Guion[x.Guion.Count - 1].t + 0.1f) : x.Ficha.Duracion;
                    if (x.Reloj >= periodo) { x.Reloj = 0f; x.Siguiente = 0; x.Ciclo++; }
                }
                else if (x.Reloj >= x.Ficha.Duracion) Liberar(i);
            }
        }
    }

    // El reloj de juego; se crea solo con el primer efecto y se va con la escena.
    public sealed class FxMilReloj : MonoBehaviour
    {
        static FxMilReloj actual;
        public static void Asegurar() { if (actual == null) actual = new GameObject("SP_FxMil").AddComponent<FxMilReloj>(); }
        void Update() => FxMil.Tick(Time.deltaTime);
        void OnDestroy() => FxMil.QuitarTodos();
    }
}
