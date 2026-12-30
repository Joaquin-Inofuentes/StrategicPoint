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
        public static void Vaciar()
        {
            libres.Clear(); almacen = null;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargar;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargar;
        }

        // Los armados de antemano esperan aca, apagados, hasta que les toca salir.
        static Transform almacen;
        public const int PrimerIndiceDeReserva = 100000;   // lejos de los indices de la partida; al salir se renumeran
        public static int Precalentados { get; private set; }

        static void AlCargar(UnityEngine.SceneManagement.Scene escena, UnityEngine.SceneManagement.LoadSceneMode modo)
        {
            if (BestiarioEnOlas.Activo) PrecalentarLaArena();
        }

        // La supervivencia con el bestiario sortea entre todo el catalogo: armar un cuerpo (decenas de objetos, mallas y materiales de
        // su medida) en plena ola pedia entre 80 y 780 B por cuadro medido. Se arman con el nivel: de cada tipo, tantos como puede haber
        // vivos a la vez. La reserva los entrega y los recibe de vuelta como a cualquier bestia retirada.
        public static void PrecalentarLaArena()
        {
            if (!Application.isPlaying || almacen != null) return;
            var arena = Object.FindAnyObjectByType<SP.Zombis.Olas.ArenaDeOlas>();
            if (arena == null) return;
            almacen = new GameObject("ReservaDeBestias").transform;
            almacen.SetParent(arena.transform, false);
            int n = 0;
            var todos = CatalogoDeEnemigos.Todos;
            for (int i = 0; i < todos.Count; i++)
                for (int k = 0; k < todos[i].TopeSimultaneo; k++) Devolver(InfectadoDeBestiario.Crear(almacen, todos[i], PrimerIndiceDeReserva + n++));
            Precalentados = n;
        }

        public static InfectadoDeBestiario Tomar(Transform padre, FichaDeEnemigo f, int indice)
        {
            if (libres.TryGetValue(f.Id, out var pila))
                while (pila.Count > 0)
                {
                    var b = pila.Pop();
                    if (b == null) continue;              // la escena en la que estaba ya no existe
                    if (b.transform.parent != padre)
                    {
                        if (almacen == null || b.transform.parent != almacen) continue;   // de otra arena
                        b.transform.SetParent(padre, false);                              // armado de antemano: pasa a la partida
                    }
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
