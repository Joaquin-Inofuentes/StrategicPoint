using System.Collections.Generic;
using SP.Core;
using SP.Mil.Geo.Modelo;
using SP.Mil.Geo.Vista;
using UnityEngine;

namespace SP.Mil.Geo.Controlador
{
    public sealed class PiezaGeo : MonoBehaviour, IPoolable
    {
        public string Id;
        public void OnSpawn() => gameObject.SetActive(true);
        public void OnDespawn() => gameObject.SetActive(false);
    }

    // Crea y recicla geometrías por id.
    public sealed class FabricaGeo : IFabricaMil<FichaGeo>
    {
        static FabricaGeo actual;
        public static FabricaGeo Actual => actual ?? (actual = new FabricaGeo());

        readonly Dictionary<string, Stack<PiezaGeo>> libres = new Dictionary<string, Stack<PiezaGeo>>();
        readonly IVistaMil<FichaGeo> vista = new VistaGeo();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => actual = null;

        public ICatalogo<FichaGeo> Catalogo => CatalogoGeo.Actual;

        public GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null)
        {
            var ficha = Catalogo.Buscar(id);
            if (ficha == null) return null;
            PiezaGeo p = null;
            if (libres.TryGetValue(id, out var pila))
                while (pila.Count > 0 && p == null) p = pila.Pop();   // los destruidos por un cambio de escena salen solos
            if (p == null)
            {
                var go = vista.Armar(ficha, null, -1);
                p = go.AddComponent<PiezaGeo>();
                p.Id = id;
            }
            var t = p.transform;
            t.SetParent(padre, false);
            t.SetPositionAndRotation(posicion, giro);
            p.OnSpawn();
            return p.gameObject;
        }

        public void Devolver(GameObject instancia)
        {
            var p = instancia != null ? instancia.GetComponent<PiezaGeo>() : null;
            if (p == null || !p.gameObject.activeSelf) return;
            p.OnDespawn();
            p.transform.SetParent(null, false);
            if (!libres.TryGetValue(p.Id, out var pila)) libres[p.Id] = pila = new Stack<PiezaGeo>();
            pila.Push(p);
        }

        public void Vaciar()
        {
            foreach (var pila in libres.Values)
                foreach (var p in pila)
                    if (p != null) SP.Ambiente.KitDeAmbiente.Borrar(p.gameObject);
            libres.Clear();
        }
    }
}
