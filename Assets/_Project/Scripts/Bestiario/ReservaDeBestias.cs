using System.Collections.Generic;
using SP.Zombis;
using UnityEngine;

namespace SP.Bestiario
{
    // Las bestias retiradas se guardan apagadas y vuelven a usarse (R5): armar un cuerpo son decenas de objetos.
    public static class ReservaDeBestias
    {
        static readonly Dictionary<string, Stack<InfectadoDeBestiario>> libres = new Dictionary<string, Stack<InfectadoDeBestiario>>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Vaciar() => libres.Clear();

        public static InfectadoDeBestiario Tomar(Transform padre, FichaDeEnemigo f, int indice)
        {
            if (libres.TryGetValue(f.Id, out var pila))
                while (pila.Count > 0)
                {
                    var b = pila.Pop();
                    if (b == null) continue;              // la escena en la que estaba ya no existe
                    if (b.transform.parent != padre) continue;
                    b.Renumerar(indice);                  // id nuevo: para la red y las cuentas es otro enemigo
                    return b;
                }
            return InfectadoDeBestiario.Crear(padre, f, indice);
        }

        // Despues de Retirar().
        public static void Devolver(InfectadoDeBestiario b)
        {
            if (!libres.TryGetValue(b.Ficha.Id, out var pila)) libres[b.Ficha.Id] = pila = new Stack<InfectadoDeBestiario>();
            pila.Push(b);
        }
    }
}
