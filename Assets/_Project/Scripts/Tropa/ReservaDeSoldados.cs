using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Vehicles;

namespace SP.Tropa
{
    // Reserva de soldados: en los modos que la activan (Dominio, Bandera, RTS) el cuerpo retirado no se destruye, se guarda y vuelve a
    // entrar como nuevo. "Como nuevo" sale de la foto tomada al nacer (campos de sus componentes, jerarquia y encendidos) y no de una
    // lista de campos escrita a mano: lo que mañana se agregue a la IA o al arma se limpia solo.
    public static class ReservaDeSoldados
    {
        public const float Cuarentena = 2f;   // quien todavia lo apunta lo ve muerto y lo suelta antes de que vuelva
        static readonly Vector3 Deposito = new Vector3(0f, -2000f, 0f);

        static readonly Dictionary<GameObject, List<FotoDeSoldado>> libres = new Dictionary<GameObject, List<FotoDeSoldado>>();
        // Los que se guardaron ya convertidos en un enemigo especial (un infectado), por prefab y clase: vuelven a salir armados.
        static readonly Dictionary<(GameObject, int), List<FotoDeSoldado>> especiales = new Dictionary<(GameObject, int), List<FotoDeSoldado>>();
        static Transform raiz;
        static object dueno;

        public static bool Activa => dueno != null;
        public static int Reusados { get; private set; }
        public static int Guardados { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { libres.Clear(); especiales.Clear(); raiz = null; dueno = null; Reusados = Guardados = 0; }

        public static void Activar(object quien)
        {
            if (quien == null || ReferenceEquals(dueno, quien)) return;
            Vaciar();
            dueno = quien;
        }

        public static void Desactivar(object quien)
        {
            if (!ReferenceEquals(dueno, quien)) return;
            Vaciar();
            dueno = null;
        }

        static void Vaciar()
        {
            libres.Clear(); especiales.Clear();
            if (raiz != null) Quitar(raiz.gameObject);
            raiz = null;
            Reusados = Guardados = 0;
        }

        static void Quitar(UnityEngine.Object o)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(o); else UnityEngine.Object.DestroyImmediate(o);
        }

        static Transform Raiz()
        {
            if (raiz == null) raiz = new GameObject("ReservaDeSoldados").transform;
            return raiz;
        }

        static List<FotoDeSoldado> De(GameObject prefab, int especial = 0)
        {
            if (especial != 0)
            {
                if (!especiales.TryGetValue((prefab, especial), out var e)) especiales[(prefab, especial)] = e = new List<FotoDeSoldado>(16);
                return e;
            }
            if (!libres.TryGetValue(prefab, out var l)) libres[prefab] = l = new List<FotoDeSoldado>(32);
            return l;
        }

        // Un enemigo especial ya montado (cuerpo humano oculto, modelo propio armado) pide volver a la reserva tal como esta ahora. Antes,
        // Devolver los rechazaba a todos: en Horda cada infectado se llevaba un cuerpo precalentado y no lo devolvia, asi que agotada la
        // reserva cada aparicion instanciaba un soldado entero, le tomaba una foto que no se usaba y armaba el modelo de nuevo.
        public static void MarcarEspecial(Soldier s, GameObject prefab, int especial)
        {
            if (!Activa || s == null || prefab == null || especial == 0) return;
            if (!s.TryGetComponent<FotoDeSoldado>(out var f)) f = s.gameObject.AddComponent<FotoDeSoldado>();
            f.Prefab = prefab; f.Especial = especial;
            f.Tomar();
        }

        // Carga del modo: cuerpos armados de antemano, apagados en el deposito. Sus Start corren la primera vez que salen.
        public static void Precalentar(GameObject prefab, int cuantos, Vector3 enElPiso, Action<Soldier> vestir = null)
        {
            if (!Activa || prefab == null) return;
            for (int i = 0; i < cuantos; i++)
            {
                // Nace sobre la malla (afuera, el NavMeshAgent protesta) y en el mismo cuadro se apaga y se guarda.
                var go = UnityEngine.Object.Instantiate(prefab, enElPiso + Vector3.up * SP.Actors.SoldierMotor.PivoteSobrePiso, Quaternion.identity, Raiz());
                var s = go.GetComponent<Soldier>();
                if (s == null) { Quitar(go); return; }
                var f = Marcar(go, prefab);
                ActorRegistry.Unregister(s);   // nadie lo ve ni lo cuenta
                vestir?.Invoke(s);             // lo que el modo le cuelga a cada uno (carteles): tambien de antemano
                // Vestirlo una vez crea las insignias y el modelo del arma; los datos vuelven a la foto cuando sale.
                if (go.TryGetComponent<SoldierLook>(out var look)) look.Aplicar();
                f.MirarHijos();   // los nombres de lo que ya cuelga se leen ahora, no la primera vez que sale
                Guardar(f);
                f.GuardadoEn = float.NegativeInfinity;   // nunca estuvo en juego: sin cuarentena
            }
        }

        // Recien instanciado por la fabrica, todavia sin datos del modo: se le toma la foto y queda marcado para poder volver.
        internal static FotoDeSoldado Marcar(GameObject go, GameObject prefab)
        {
            if (!Activa) return null;
            go.GetComponent<Soldier>().Bootstrap();
            var f = go.AddComponent<FotoDeSoldado>();
            f.Prefab = prefab;
            f.Tomar();
            return f;
        }

        static void Guardar(FotoDeSoldado f)
        {
            var go = f.gameObject;
            go.GetComponent<Soldier>().EnReserva = true;
            go.SetActive(false);
            go.transform.SetParent(Raiz(), false);
            go.transform.position = Deposito;
            f.GuardadoEn = Time.time;
            De(f.Prefab, f.Especial).Add(f);
            Guardados++;
        }

        // El cuerpo en condiciones de recien nacido, apagado; null si no hay ninguno listo.
        internal static Soldier Tomar(GameObject prefab, Vector3 punto, Quaternion rumbo, Transform padre, int especial = 0)
        {
            if (!Activa) return null;
            List<FotoDeSoldado> l;
            if (especial != 0) { if (!especiales.TryGetValue((prefab, especial), out l)) return null; }
            else if (!libres.TryGetValue(prefab, out l)) return null;
            for (int i = 0; i < l.Count; i++)   // el mas viejo primero
            {
                var f = l[i];
                if (f != null && Application.isPlaying && Time.time - f.GuardadoEn < Cuarentena) continue;
                l.RemoveAt(i);
                if (f == null) { i--; continue; }
                var go = f.gameObject;
                f.Restaurar();
                go.transform.SetParent(padre, false);
                go.transform.SetPositionAndRotation(punto, rumbo);
                go.SetActive(true);   // el Animator arranca de cero solo al volver a encenderse
                Reusados++;
                return go.GetComponent<Soldier>();
            }
            return null;
        }

        // false: no es de la reserva (o se volvio especial) y el que retira tiene que destruirlo.
        internal static bool Devolver(Soldier s)
        {
            if (!Activa || s == null) return false;
            var f = s.GetComponent<FotoDeSoldado>();
            if (f == null) return false;
            // Un especial vuelve solo si se le tomo la foto ya montado (MarcarEspecial); el que no llego a montarse se destruye.
            var campo = s.GetComponent<SP.Enemigos.EnemigoDeCampo>();
            if (campo != null && (f.Especial == 0 || !campo.Montado)) return false;
            if (campo == null && f.Especial != 0) return false;
            var v = s.GetComponentInParent<Vehicle>();
            if (v != null) return false;
            if (campo != null) campo.AlGuardarEnReserva();
            CubeDeCadaveres(s);
            Guardar(f);
            return true;
        }

        // CubeFxReactor anota los cadaveres en una lista propia que solo limpia en OnDestroy.
        static IList cadaveres;
        static void CubeDeCadaveres(Soldier s)
        {
            if (cadaveres == null)
                cadaveres = typeof(SP.Presentation.CubeFxReactor).GetField("cadaveres", BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null) as IList;
            cadaveres?.Remove(s);
        }
    }

    // Campo que no vuelve a la foto: va junto con algo que el cuerpo conserva entre una vida y la otra.
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SeConservaAttribute : Attribute { }

    // La foto de un cuerpo recien nacido (soldado o vehiculo) y como volver a ella.
    public sealed class FotoDeSoldado : MonoBehaviour
    {
        internal GameObject Prefab;
        internal float GuardadoEn;
        internal int Especial;   // 0: soldado comun; otro: enemigo especial de esa clase, fotografiado ya montado

        struct Parte { public Transform T, Padre; public Vector3 P, S; public Quaternion R; public bool Activa; public int Capa; }
        struct Encendido { public Component C; public bool Si; }
        struct Valor { public object Donde; public FieldInfo Campo; public object Que; public object[] Elementos; public DictionaryEntry[] Pares; }

        readonly List<Parte> partes = new List<Parte>(64);
        readonly List<Encendido> encendidos = new List<Encendido>(64);
        readonly List<Valor> valores = new List<Valor>(256);
        static readonly object SinArrancar = false;
        static readonly FieldInfo arrancado = typeof(Soldier).GetField("bootstrapped", BindingFlags.NonPublic | BindingFlags.Instance);
        static readonly Dictionary<Type, FieldInfo[]> camposPorTipo = new Dictionary<Type, FieldInfo[]>();
        // Lo que un modo le cuelga a un soldado despues de nacer y no debe sobrevivirle.
        static readonly string[] HijosAjenos = { "CascoDeObra", "Mochila", "Anillo" };
        static readonly string[] ComponentesAjenos = { "CuerpoEnRampa", "RagdollDeExplosion" };

        public void Tomar()
        {
            partes.Clear(); encendidos.Clear(); valores.Clear();
            foreach (var t in GetComponentsInChildren<Transform>(true))
                partes.Add(new Parte { T = t, Padre = t.parent, P = t.localPosition, R = t.localRotation, S = t.localScale, Activa = t.gameObject.activeSelf, Capa = t.gameObject.layer });
            foreach (var c in GetComponentsInChildren<Component>(true))
            {
                if (c == null || c == this) continue;
                if (c is Behaviour b) encendidos.Add(new Encendido { C = c, Si = b.enabled });
                else if (c is Renderer r) encendidos.Add(new Encendido { C = c, Si = r.enabled });
                else if (c is Collider k) encendidos.Add(new Encendido { C = c, Si = k.enabled });
                if (c is MonoBehaviour m && EsDelJuego(m.GetType())) Anotar(m);
            }
        }

        static readonly List<MonoBehaviour> puestos = new List<MonoBehaviour>(24);
        static readonly Dictionary<Type, bool> ajenos = new Dictionary<Type, bool>();
        static bool EsAjeno(Type t)
        {
            if (!ajenos.TryGetValue(t, out var si)) ajenos[t] = si = Array.IndexOf(ComponentesAjenos, t.Name) >= 0;
            return si;
        }

        readonly Dictionary<Transform, bool> hijos = new Dictionary<Transform, bool>();
        bool EsHijoAjeno(Transform t)
        {
            if (!hijos.TryGetValue(t, out var si)) hijos[t] = si = Array.IndexOf(HijosAjenos, t.name) >= 0;
            return si;
        }

        internal void MirarHijos()
        {
            for (int i = transform.childCount - 1; i >= 0; i--) { var h = transform.GetChild(i); if (!DeNacimiento(h)) EsHijoAjeno(h); }
        }

        bool DeNacimiento(Transform t)
        {
            for (int i = 0; i < partes.Count; i++) if (partes[i].T == t) return true;
            return false;
        }

        static bool EsDelJuego(Type t) => t.Namespace != null && t.Namespace.StartsWith("SP.", StringComparison.Ordinal);

        public static FieldInfo[] CamposDe(Type tipo)
        {
            if (camposPorTipo.TryGetValue(tipo, out var campos)) return campos;
            var lista = new List<FieldInfo>();
            for (var t = tipo; t != null && t != typeof(MonoBehaviour); t = t.BaseType)
                foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    if (!typeof(IDisposable).IsAssignableFrom(f.FieldType) && !f.IsDefined(typeof(SeConservaAttribute), false)) lista.Add(f);   // las suscripciones las manejan OnEnable y OnDestroy
            return camposPorTipo[tipo] = lista.ToArray();
        }

        void Anotar(MonoBehaviour m)
        {
            foreach (var campo in CamposDe(m.GetType()))
            {
                var v = new Valor { Donde = m, Campo = campo, Que = campo.GetValue(m) };
                if (v.Que is Coroutine) v.Que = null;
                else if (v.Que is UnityEngine.Object o && o != null && EsDeOtro(o)) v.Que = null;
                else if (v.Que is Array a) v.Elementos = Copia(a);
                else if (v.Que is IDictionary d)
                {
                    v.Pares = new DictionaryEntry[d.Count];
                    int i = 0;
                    var e = d.GetEnumerator();
                    while (e.MoveNext()) v.Pares[i++] = e.Entry;
                }
                else if (v.Que is IEnumerable col && !(v.Que is string) && !(v.Que is UnityEngine.Object)) v.Elementos = Copia(col);
                valores.Add(v);
            }
        }

        static object[] Copia(IEnumerable e)
        {
            var l = new List<object>();
            foreach (var x in e) l.Add(x);
            return l.ToArray();
        }

        // Otro soldado o un vehiculo que ya tenia a la vista al tomar la foto: al volver no conoce a nadie.
        bool EsDeOtro(UnityEngine.Object o)
        {
            var t = o is Component c ? c.transform : o is GameObject g ? g.transform : null;
            if (t == null || t.IsChildOf(transform)) return false;
            return t.GetComponentInParent<Soldier>() != null || t.GetComponentInParent<Vehicle>() != null;
        }

        public void Restaurar()
        {
            // Sin leer nombres ni buscar por texto: las dos cosas piden memoria.
            GetComponents(puestos);
            foreach (var m in puestos)
                if (m != null && EsAjeno(m.GetType())) DestroyImmediate(m);
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var h = transform.GetChild(i);
                // Solo se le mira el nombre (pide memoria) a lo que no estaba al nacer, y una sola vez por hijo.
                if (!DeNacimiento(h) && EsHijoAjeno(h)) DestroyImmediate(h.gameObject);
            }
            foreach (var p in partes)
            {
                if (p.T == null) continue;
                if (p.T != transform)
                {
                    // Lo que salio volando (el canon de un vehiculo reventado) vuelve a colgar de donde colgaba.
                    if (p.T.parent != p.Padre && p.Padre != null)
                    {
                        if (p.T.TryGetComponent<DetachedTurretFlight>(out var vuelo)) DestroyImmediate(vuelo);
                        p.T.SetParent(p.Padre, false);
                    }
                    p.T.localPosition = p.P; p.T.localRotation = p.R;
                    if (p.T.gameObject.activeSelf != p.Activa) p.T.gameObject.SetActive(p.Activa);
                }
                p.T.localScale = p.S;
                p.T.gameObject.layer = p.Capa;
            }
            foreach (var e in encendidos)
            {
                if (e.C == null) continue;
                if (e.C is Behaviour b) b.enabled = e.Si;
                else if (e.C is Renderer r) { r.enabled = e.Si; r.SetPropertyBlock(null); }
                else if (e.C is Collider k) k.enabled = e.Si;
            }
            foreach (var v in valores) Poner(v);
            // Vuelve a presentarse: identidad nueva, vida entera y alta en el registro.
            if (!TryGetComponent<Soldier>(out var s)) return;
            arrancado.SetValue(s, SinArrancar);   // ya encajado: pasar 'false' suelto pediria memoria en cada vuelta
            s.Bootstrap();
        }

        static readonly Dictionary<Type, (MethodInfo vaciar, MethodInfo sumar)> metodos = new Dictionary<Type, (MethodInfo, MethodInfo)>();
        static (MethodInfo vaciar, MethodInfo sumar) MetodosDe(Type t)
        {
            if (!metodos.TryGetValue(t, out var m))
                metodos[t] = m = (t.GetMethod("Clear", Type.EmptyTypes), t.GetMethod("Add") ?? t.GetMethod("Enqueue") ?? t.GetMethod("Push"));
            return m;
        }

        void Poner(in Valor v)
        {
            if (v.Donde is UnityEngine.Object quien && quien == null) return;
            // Solo las referencias miran lo que hay ahora (leer un numero por reflexion pide memoria).
            if (!v.Campo.FieldType.IsValueType && (v.Que == null || v.Que is UnityEngine.Object))
            {
                var actual = v.Campo.GetValue(v.Donde) as UnityEngine.Object;
                if (v.Que is UnityEngine.Object o && o == null) { if (!ReferenceEquals(actual, null)) return; }   // se cambio de modelo
                // Lo que se arma recien cuando hace falta (una barra, una marca) se conserva: es del propio cuerpo.
                else if (v.Que == null && actual != null && EsPropio(actual)) return;
            }
            // Un opcional vacio que sigue vacio tampoco: escribirlo pide memoria (leerlo vacio, no).
            if (v.Que == null && Nullable.GetUnderlyingType(v.Campo.FieldType) != null && v.Campo.GetValue(v.Donde) == null) return;
            // Una cola vacia que sigue vacia no se toca (llamar a sus metodos por reflexion pide memoria).
            if (v.Elementos != null && v.Elementos.Length == 0 && v.Que is ICollection vacia && vacia.Count == 0) return;
            if (v.Pares != null)
            {
                var d = (IDictionary)v.Que;
                d.Clear();
                foreach (var p in v.Pares) d.Add(p.Key, p.Value);
            }
            else if (v.Elementos != null)
            {
                if (v.Que is Array a) { for (int i = 0; i < a.Length; i++) a.SetValue(v.Elementos[i], i); }
                else if (v.Que is IList l) { l.Clear(); foreach (var x in v.Elementos) l.Add(x); }
                else
                {
                    // Conjuntos, colas y pilas: sus metodos se buscan una vez (buscarlos pide memoria).
                    var m = MetodosDe(v.Que.GetType());
                    m.vaciar?.Invoke(v.Que, null);
                    foreach (var x in v.Elementos) m.sumar?.Invoke(v.Que, new[] { x });
                }
            }
            v.Campo.SetValue(v.Donde, v.Que);
        }

        bool EsPropio(UnityEngine.Object o)
        {
            var t = o is Component c ? c.transform : o is GameObject g ? g.transform : null;
            return t != null && t.IsChildOf(transform);
        }
    }
}
