using System.Collections.Generic;
using UnityEngine;

namespace SP.Ambiente
{
    // Zona techada y cerrada: adentro el huracan y el tornado no empujan, no arrastran y no danan. Se coloca en el centro de la
    // zona y se le pone el tamano.
    public sealed class Resguardo : MonoBehaviour
    {
        public Vector3 Tamano = new Vector3(5f, 3f, 5f);
        static readonly List<Resguardo> todos = new List<Resguardo>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => todos.Clear();

        public static Resguardo Crear(Transform padre, Vector3 centro, Vector3 tamano)
        {
            var go = new GameObject("Resguardo");
            go.transform.SetParent(padre, false);
            go.transform.position = centro;
            var r = go.AddComponent<Resguardo>();
            r.Tamano = tamano;
            r.Anotar();
            return r;
        }

        void Anotar() { if (!todos.Contains(this)) todos.Add(this); }
        void OnEnable() => Anotar();
        void OnDestroy() => todos.Remove(this);

        public static bool Dentro(Vector3 p)
        {
            for (int i = todos.Count - 1; i >= 0; i--)
            {
                var r = todos[i];
                if (r == null) { todos.RemoveAt(i); continue; }
                if (!r.gameObject.activeInHierarchy) continue;
                var d = p - r.transform.position;
                if (Mathf.Abs(d.x) <= r.Tamano.x * 0.5f && Mathf.Abs(d.z) <= r.Tamano.z * 0.5f && Mathf.Abs(d.y) <= r.Tamano.y) return true;
            }
            return false;
        }
    }
}
