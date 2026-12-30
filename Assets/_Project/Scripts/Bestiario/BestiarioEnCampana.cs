using SP.Zombis;
using UnityEngine;

namespace SP.Bestiario
{
    // Algunos tipos del bestiario sueltos en los capitulos de la campaña de zombis. Apagado de fabrica: se prende desde la pantalla del
    // bestiario. Tope: uno vivo a la vez, uno cada 45 s, fuera de la alarma y la huida, solo tipos que caminan hasta la escuadra, sin colosales y sin variantes.
    public static class BestiarioEnCampana
    {
        public const int Tope = 1;
        public const float Cada = 45f, Primero = 30f, Mordida = 0.5f;
        // Ajuste del jugador: se guarda (PlayerPrefs). La copia en memoria se vuelve a leer al entrar a jugar (R4).
        public const string Clave = "sp_bestiario_en_sal_negra";
        static bool? activo;
        public static bool Activo
        {
            get => activo ?? (activo = PlayerPrefs.GetInt(Clave, 0) == 1).Value;
            set { activo = value; PlayerPrefs.SetInt(Clave, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        static NivelZombi nivel;
        static float proximo;
        static int creados, derrotas;
        static System.Random azar;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { activo = null; nivel = null; }

        public static bool Sirve(FichaDeEnemigo f) => f.Locomocion != Locomocion.Fijo && f.Silueta != Silueta.Coloso && f.Silueta != Silueta.Centauro
            && !CatalogoDeEnemigos.EsVariante(f.Id);

        // Aparte: la lambda captura el nivel y pedia memoria en cada paso aunque no se volviera a cablear.
        static void CablearCrias(NivelZombi n) => CampoDePeligros.AlPedirCrias = (donde, cuantas) =>
        {
            for (int k = 0; k < cuantas; k++) n.Horda.Aparecer(donde + new Vector3((k % 2 == 0 ? 0.8f : -0.8f) * (1 + k / 2), 0f, 0.4f));
        };

        // Lo llama el nivel (la autoridad) en cada paso, despues de mover a los especiales.
        public static void Paso(NivelZombi n, float dt)
        {
            if (!Activo) return;
            if (nivel != n || derrotas != n.Derrotas)   // capitulo nuevo o vuelta al punto de control: la arena arranca limpia
            {
                nivel = n; derrotas = n.Derrotas; proximo = Primero; azar = new System.Random(n.Semilla);
                CampoDePeligros.Limpiar();
                CablearCrias(n);
            }
            CampoDePeligros.Paso(dt, n.Supervivientes);
            // Ni al salir del refugio ni en el climax (alarma y huida): ahi el capitulo ya aprieta solo.
            if (n.Fase == FaseDelNivel.Refugio || n.Fase == FaseDelNivel.Alarma || n.Fase == FaseDelNivel.Refugiarse) return;
            proximo -= dt;
            if (proximo > 0f) return;
            int vivos = 0;
            foreach (var e in n.Especiales) if (e is InfectadoDeBestiario b && (b.Salud.IsAlive || b.PorVolver)) vivos++;
            if (vivos >= Tope || !Lugar(n, out var donde)) { proximo = 3f; return; }
            proximo = Cada;
            var todos = CatalogoDeEnemigos.Todos;
            FichaDeEnemigo f;
            do f = todos[azar.Next(todos.Count)]; while (!Sirve(f));
            var bestia = InfectadoDeBestiario.Crear(n.transform, f, (SP.Red.Sesion.EnRed ? 1200 : 900) + creados++);   // el numero influye en como se mueve: sin red, el de siempre; en red, 900-999 son de figurantes y jefe
            bestia.Aparecer(donde);
            bestia.Mordida = Mordida;
            n.Especiales.Add(bestia);
        }

        // El punto de aparicion mas cercano que igual quede a 9 m o mas de todos.
        static bool Lugar(NivelZombi n, out Vector3 punto)
        {
            punto = default;
            float mejor = float.MaxValue;
            foreach (var t in n.Apariciones)
            {
                float cerca = float.MaxValue;
                foreach (var s in n.Supervivientes) if (s.Vivo) cerca = Mathf.Min(cerca, (s.transform.position - t.position).magnitude);
                if (cerca >= 9f && cerca < mejor) { mejor = cerca; punto = t.position; }
            }
            return mejor < float.MaxValue;
        }
    }
}
