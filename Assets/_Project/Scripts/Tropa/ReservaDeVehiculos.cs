using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Presentation;
using SP.Vehicles;

namespace SP.Tropa
{
    // Reserva de vehiculos, con el mismo criterio que la de soldados (y la activa el mismo modo): armados en la carga, los restos vuelven
    // en vez de destruirse y salen limpios desde la foto que se les tomo al nacer. El ligero es otra pila: su canon ya no existe.
    public static class ReservaDeVehiculos
    {
        static readonly Vector3 Deposito = new Vector3(0f, -2000f, 0f);
        static readonly Dictionary<(GameObject, bool), List<FotoDeSoldado>> libres = new Dictionary<(GameObject, bool), List<FotoDeSoldado>>();
        static readonly Dictionary<FotoDeSoldado, (GameObject, bool)> pilaDe = new Dictionary<FotoDeSoldado, (GameObject, bool)>();
        static readonly List<VehicleBrain> cerebros = new List<VehicleBrain>(2);
        static readonly List<TurretWeapon> torretas = new List<TurretWeapon>(4);
        static readonly List<TurretAI> artilleros = new List<TurretAI>(4);
        static Transform raiz;
        static object dueno;

        public static bool Activa => dueno != null;
        public static int Reusados { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { libres.Clear(); pilaDe.Clear(); raiz = null; dueno = null; Reusados = 0; }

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
            libres.Clear(); pilaDe.Clear();
            if (raiz != null) { if (Application.isPlaying) Object.Destroy(raiz.gameObject); else Object.DestroyImmediate(raiz.gameObject); }
            raiz = null;
            Reusados = 0;
        }

        public static void Precalentar(GameObject prefab, bool ligero, int cuantos, Vector3 enElPiso)
        {
            if (!Activa || prefab == null) return;
            WorldSystemsRegistry.EnsurePopulated();   // su unico barrido de la escena, antes de que haya vehiculos guardados en ella
            if (raiz == null) raiz = new GameObject("ReservaDeVehiculos").transform;
            for (int i = 0; i < cuantos; i++)
            {
                var go = Nuevo(prefab, ligero, enElPiso + Vector3.up * 0.6f, Quaternion.identity, raiz);
                if (go.TryGetComponent<FotoDeSoldado>(out var f)) Guardar(f, float.NegativeInfinity);
            }
        }

        // El vehiculo ya sin canon si es ligero. De la reserva si hay uno libre; si no, nuevo. Bando, vida y modelo los pone el modo.
        public static GameObject Sacar(GameObject prefab, bool ligero, Vector3 punto, Quaternion rumbo, Transform padre)
        {
            if (Activa && libres.TryGetValue((prefab, ligero), out var l))
                for (int i = 0; i < l.Count; i++)
                {
                    var f = l[i];
                    if (f != null && Application.isPlaying && Time.time - f.GuardadoEn < ReservaDeSoldados.Cuarentena) continue;
                    l.RemoveAt(i);
                    if (f == null) { i--; continue; }
                    var go = f.gameObject;
                    f.Restaurar();
                    go.transform.SetParent(padre, false);
                    go.transform.SetPositionAndRotation(punto, rumbo);
                    go.SetActive(true);
                    Registrar(go, true);
                    Reusados++;
                    return go;
                }
            return Nuevo(prefab, ligero, punto, rumbo, padre);
        }

        static GameObject Nuevo(GameObject prefab, bool ligero, Vector3 punto, Quaternion rumbo, Transform padre)
        {
            var go = Object.Instantiate(prefab, punto, rumbo, padre);
            if (!go.TryGetComponent<Vehicle>(out var v)) return go;
            if (ligero)
            {
                v.QuitarCanon();
                var metralleta = v.TorretaMetralleta;
                if (metralleta != null && !metralleta.TryGetComponent<TurretAI>(out _))
                    metralleta.gameObject.AddComponent<TurretAI>().ConfigurarAsiento(VehicleSeatRole.Passenger1, 30f);
            }
            if (!Activa) return go;
            _ = v.Health;
            if (go.TryGetComponent<VehicleBrain>(out var cerebro)) cerebro.Bootstrap();
            BarraDeVidaVehiculo.Asegurar(v);
            v.RefreshOccupancyColor();   // copia sus materiales y guarda los colores de base antes de la foto
            var f = go.AddComponent<FotoDeSoldado>();
            f.Prefab = prefab;
            f.Tomar();
            pilaDe[f] = (prefab, ligero);
            return go;
        }

        // false: no es de la reserva o todavia lleva gente; el que retira tiene que destruirlo.
        public static bool Devolver(Vehicle v)
        {
            if (!Activa || v == null || !v.TryGetComponent<FotoDeSoldado>(out var f) || !pilaDe.ContainsKey(f) || v.OccupantCount > 0) return false;
            v.CancelInvoke();
            v.StopAllCoroutines();
            if (raiz == null) raiz = new GameObject("ReservaDeVehiculos").transform;
            Guardar(f, Time.time);
            return true;
        }

        static void Guardar(FotoDeSoldado f, float cuando)
        {
            var go = f.gameObject;
            Registrar(go, false);
            go.SetActive(false);
            go.transform.SetParent(raiz, false);
            go.transform.position = Deposito;
            f.GuardadoEn = cuando;
            var clave = pilaDe[f];
            if (!libres.TryGetValue(clave, out var l)) libres[clave] = l = new List<FotoDeSoldado>(8);
            l.Add(f);
        }

        // La simulacion recorre estas listas: un vehiculo guardado no esta, y al salir vuelve a estar.
        static void Registrar(GameObject go, bool si)
        {
            go.GetComponentsInChildren(true, cerebros);
            foreach (var c in cerebros) if (si) WorldSystemsRegistry.Register(c); else WorldSystemsRegistry.Unregister(c);
            go.GetComponentsInChildren(true, torretas);
            foreach (var t in torretas) if (si) WorldSystemsRegistry.Register(t); else WorldSystemsRegistry.Unregister(t);
            go.GetComponentsInChildren(true, artilleros);
            foreach (var a in artilleros) if (si) WorldSystemsRegistry.Register(a); else WorldSystemsRegistry.Unregister(a);
            if (!go.TryGetComponent<Vehicle>(out var v)) return;
            if (si) { WorldSystemsRegistry.Register(v); if (!Vehicle.Todos.Contains(v)) Vehicle.Todos.Add(v); }
            else { WorldSystemsRegistry.Unregister(v); Vehicle.Todos.Remove(v); }
        }
    }
}
