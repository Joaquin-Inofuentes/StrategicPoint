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
        public static void Vaciar() { libres.Clear(); almacen = null; arena = null; }

        // Los armados de antemano esperan aca, apagados, hasta que les toca salir.
        static Transform almacen, arena;
        public const int PrimerIndiceDeReserva = 100000;   // lejos de los indices de la partida; al salir se renumeran
        public static int Precalentados { get; private set; }

        // La arena avisa al armarse (sin busquedas globales): con el bestiario puesto, se arman los cuerpos ahi mismo.
        public static void AlArmarLaArena(Transform deLaArena)
        {
            arena = deLaArena;
            if (BestiarioEnOlas.Activo) PrecalentarLaArena();
        }

        // La supervivencia con el bestiario sortea entre todo el catalogo: armar un cuerpo (decenas de objetos, mallas y materiales de
        // su medida) en plena ola pedia entre 80 y 780 B por cuadro medido. Se arman con el nivel: de cada tipo, tantos como puede haber
        // vivos a la vez. La reserva los entrega y los recibe de vuelta como a cualquier bestia retirada.
        public static void PrecalentarLaArena()
        {
            if (!Application.isPlaying || arena == null || (almacen != null && almacen.parent == arena)) return;
            almacen = new GameObject("ReservaDeBestias").transform;
            almacen.SetParent(arena, false);
            int n = 0;
            var todos = CatalogoDeEnemigos.Todos;
            for (int i = 0; i < todos.Count; i++)
                for (int k = 0; k < todos[i].TopeSimultaneo; k++)
                {
                    var b = InfectadoDeBestiario.Crear(almacen, todos[i], PrimerIndiceDeReserva + n++);
                    // Con la escuadra de campana lleva adentro un soldado rival con la vida entera: sin esta marca el barrido del registro
                    // (ActorRegistry.Rebarrer, que mira tambien lo apagado) lo daba de alta y contaba como un rival vivo sin haber aparecido.
                    if (b.Anfitrion != null) b.Anfitrion.EnReserva = true;
                    Devolver(b);
                }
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
                    if (b.Anfitrion != null) b.Anfitrion.EnReserva = false;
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
