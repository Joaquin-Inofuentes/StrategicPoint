using System.Collections.Generic;
using SP.Zombis;
using UnityEngine;

namespace SP.Bestiario
{
    // La supervivencia con el bestiario: se activa desde la pantalla del bestiario; la partida normal no cambia.
    public static class BestiarioEnOlas
    {
        // Al prenderse con una arena ya cargada, los cuerpos se arman en el acto (ReservaDeBestias): si no, cada tipo se armaba la
        // primera vez que aparecia, en plena ola.
        public static bool Activo
        {
            get => activo;
            set { bool antes = activo; activo = value; if (value && !antes && Application.isPlaying) ReservaDeBestias.PrecalentarLaArena(); }
        }
        static bool activo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => activo = false;

        public const int ComunesPorBestia = 2;
        public const int Tope = 6;            // bestias vivas a la vez, sumando todos los tipos
        public const float Mordida = 0.6f;   // vienen ademas de los especiales de siempre: pegan menos
        public static int Cuantos(int ola) => Mathf.Min(1 + ola, 10);

        public static int Vivas(IReadOnlyList<Infectado> especiales, string id = null)
        {
            int n = 0;
            for (int i = 0; i < especiales.Count; i++)
                if (especiales[i] is InfectadoDeBestiario b && (b.Salud.IsAlive || b.PorVolver) && (id == null || b.Ficha.Id == id)) n++;
            return n;
        }

        // Las primeras olas traen solo cuerpos chicos; desde la tercera, cualquiera.
        public static FichaDeEnemigo Elegir(int ola, System.Random azar)
        {
            var todos = CatalogoDeEnemigos.Todos;
            for (int intento = 0; ; intento++)
            {
                var f = todos[azar.Next(todos.Count)];
                if (intento > 40 || ola >= 3 || f.CostoDeDirector <= 1) return f;
            }
        }

        // Las que flotan pasan por encima de las barricadas y las que cavan, por debajo (enterradas no se les puede tirar: si la barricada
        // las frenaba, la ola no terminaba mas).
        public static bool PasaPorArriba(Infectado i) => i is InfectadoDeBestiario b && (b.Ficha.Locomocion == Locomocion.Flota || b.BajoTierra);

        // Las ocultas se ven como sombras (queda el brillo de los ojos): los bots les tiran si no hay nada mas. Bajo tierra, no.
        public static bool SombraTirable(Infectado i) => i is InfectadoDeBestiario b && !b.BajoTierra;
    }
}
