using SP.Zombis;
using UnityEngine;

namespace SP.Bestiario
{
    // La supervivencia con el bestiario: se activa desde la pantalla del bestiario; la partida normal no cambia.
    public static class BestiarioEnOlas
    {
        public static bool Activo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Activo = false;

        public const int ComunesPorBestia = 2;
        public const float Mordida = 0.6f;   // vienen ademas de los especiales de siempre: pegan menos
        public static int Cuantos(int ola) => Mathf.Min(1 + ola, 10);

        // Las primeras olas traen solo cuerpos chicos; desde la tercera, cualquiera.
        public static FichaDeEnemigo Elegir(int ola, System.Random azar)
        {
            var todos = CatalogoDeEnemigos.Todos;
            for (int intento = 0; ; intento++)
            {
                var f = todos[azar.Next(todos.Count)];
                if (intento > 40 || ola >= 3 || (f.Silueta != Silueta.Coloso && f.Silueta != Silueta.Centauro && f.Silueta != Silueta.Jorobado)) return f;
            }
        }

        // Las que flotan pasan por encima de las barricadas.
        public static bool PasaPorArriba(Infectado i) => i is InfectadoDeBestiario b && b.Ficha.Locomocion == Locomocion.Flota;
    }
}
