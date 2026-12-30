using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace SP.Tropa.Tipos
{
    // Que clase de conducta le toca a cada tipo, y la reserva de conductas: se reusan como los cuerpos, sin crear una por recluta.
    public static class RepartoDeTipos
    {
        static Dictionary<ClaseDeTropa, Type> clases;
        static readonly Dictionary<Type, Stack<ConductaDeTipo>> libres = new Dictionary<Type, Stack<ConductaDeTipo>>();
        static readonly Dictionary<Type, (FieldInfo campo, object valor)[]> nuevas = new Dictionary<Type, (FieldInfo, object)[]>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => libres.Clear();

        public static IReadOnlyDictionary<ClaseDeTropa, Type> Clases
        {
            get
            {
                if (clases != null) return clases;
                clases = new Dictionary<ClaseDeTropa, Type>();
                foreach (var t in typeof(ConductaDeTipo).Assembly.GetTypes())
                {
                    if (t.IsAbstract || !typeof(ConductaDeTipo).IsAssignableFrom(t)) continue;
                    var a = (ConductaDeAttribute)Attribute.GetCustomAttribute(t, typeof(ConductaDeAttribute));
                    if (a != null) clases.Add(a.Clase, t);
                }
                return clases;
            }
        }

        public static ConductaDeTipo Sacar(ClaseDeTropa clase)
        {
            if (!Clases.TryGetValue(clase, out var t)) throw new InvalidOperationException("no hay conducta para " + clase);
            if (libres.TryGetValue(t, out var pila) && pila.Count > 0) return pila.Pop();
            var c = (ConductaDeTipo)Activator.CreateInstance(t);
            if (!nuevas.ContainsKey(t)) nuevas[t] = Foto(c);
            return c;
        }

        public static void Guardar(ConductaDeTipo c)
        {
            var t = c.GetType();
            foreach (var (campo, valor) in nuevas[t])
            {
                if (campo.GetValue(c) is IDisposable d) d.Dispose();   // lo que escuchaba
                if (!campo.IsInitOnly) { campo.SetValue(c, valor); continue; }
                var actual = campo.GetValue(c);
                if (actual is Array a) Array.Clear(a, 0, a.Length);
                else if (actual is IDictionary dic) dic.Clear();
                else if (actual is IList lista) lista.Clear();
                else if (actual is IReusable r) r.Reiniciar();
                else if (actual != null) throw new InvalidOperationException(t.Name + "." + campo.Name + ": no se sabe como dejarlo como nuevo");
            }
            if (!libres.TryGetValue(t, out var pila)) libres[t] = pila = new Stack<ConductaDeTipo>();
            pila.Push(c);
        }

        // Los campos propios de la conducta (los de la base los repone Enganchar), con el valor de recien creada.
        static (FieldInfo, object)[] Foto(ConductaDeTipo c)
        {
            var l = new List<(FieldInfo, object)>();
            for (var t = c.GetType(); t != typeof(ConductaDeTipo); t = t.BaseType)
                foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    l.Add((f, f.GetValue(c)));
            return l.ToArray();
        }
    }

    public interface IReusable { void Reiniciar(); }
}
