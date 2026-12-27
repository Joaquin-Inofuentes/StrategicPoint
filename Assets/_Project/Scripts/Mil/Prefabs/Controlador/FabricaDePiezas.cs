using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;

namespace SP.Mil.Piezas.Controlador
{
    // Crea, recicla y conecta con el juego.
    public sealed class FabricaDePiezas : IFabricaMil<FichaDePieza>
    {
        public static FabricaDePiezas Actual { get; } = new FabricaDePiezas();
        public ICatalogo<FichaDePieza> Catalogo => CatalogoDePiezas.Actual;

        readonly Dictionary<string, Stack<GameObject>> libres = new Dictionary<string, Stack<GameObject>>();
        public int Creadas { get; private set; }

        public GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null)
        {
            var f = Catalogo.Buscar(id);
            if (f == null) return null;
            GameObject go = null;
            if (libres.TryGetValue(id, out var pila))
                while (pila.Count > 0 && go == null) go = pila.Pop();
            if (go == null)
            {
                go = new GameObject(id);
                go.transform.SetPositionAndRotation(posicion, giro);
                if (padre != null) go.transform.SetParent(padre, true);
                go.AddComponent<VistaPiezaMil>().Configurar(id);
                Conectar(go, f);
                Creadas++;
            }
            else
            {
                go.transform.SetParent(padre, true);
                go.transform.SetPositionAndRotation(posicion, giro);
                go.SetActive(true);
                foreach (var p in go.GetComponents<IPoolable>()) p.OnSpawn();
            }
            return go;
        }

        // Agrega los controladores que correspondan a la clase de la ficha.
        public static void Conectar(GameObject go, FichaDePieza f)
        {
            switch (f.Clase)
            {
                case ClaseDePieza.Arma: go.AddComponent<ArmaMil>().Asegurar(); break;
                case ClaseDePieza.Vehiculo: go.AddComponent<VehiculoMil>().Asegurar(); break;
                default:
                    go.AddComponent<InteractuableMil>().Asegurar();
                    if (f.Clase == ClaseDePieza.Desplegable && f.Tiene("dano")) { go.AddComponent<ArmaMil>().Asegurar(); go.AddComponent<TorretaMil>().Asegurar(); }
                    break;
            }
        }

        public void Devolver(GameObject instancia)
        {
            if (instancia == null) return;
            var v = instancia.GetComponent<VistaPiezaMil>();
            if (v == null || !instancia.activeSelf) return;
            // los vehiculos llevan estado propio del juego (vida, tripulacion): no se reciclan
            if (instancia.GetComponent<VehiculoMil>() != null) { SP.Ambiente.KitDeAmbiente.Borrar(instancia); return; }
            foreach (var p in instancia.GetComponents<IPoolable>()) p.OnDespawn();
            instancia.SetActive(false);
            if (!libres.TryGetValue(v.Id, out var pila)) libres[v.Id] = pila = new Stack<GameObject>();
            pila.Push(instancia);
        }

        public void Vaciar()
        {
            foreach (var pila in libres.Values) foreach (var g in pila) if (g != null) SP.Ambiente.KitDeAmbiente.Borrar(g);
            libres.Clear(); Creadas = 0;
        }
    }
}
