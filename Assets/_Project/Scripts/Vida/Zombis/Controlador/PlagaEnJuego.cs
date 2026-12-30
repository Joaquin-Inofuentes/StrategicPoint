using System.Collections.Generic;
using SP.Zombis;
using SP.Zombis.Olas;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // La plaga en la partida real: olas de supervivencia y capitulos de Sal Negra. Encendida de fabrica; se apaga en
    // Configuraciones > CONTENIDO o desde el bestiario. Cada capitulo y arena sortea solo sus familias (RepartoDePlaga).
    // Paso lo llama la autoridad en cada cuadro; aunque este apagada avanza lo que ya este suelto en el mundo.
    public static class PlagaEnJuego
    {
        public const string Clave = "sp_plaga";
        public const int Tope = 3, TopePorTipo = 1;
        public const float CadaEnOlas = 24f, CadaEnCapitulo = 45f;
        public const float Aguante = 2.25f, Prisa = 1.2f;   // especiales: tienen que llegar a atacar contra cuatro armas y la torreta
        static bool? activa;
        public static bool Activa
        {
            get => activa ?? (activa = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-sinplaga") < 0 && PlayerPrefs.GetInt(Clave, 1) == 1).Value;
            set { activa = value; PlayerPrefs.SetInt(Clave, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        static object partida;
        static float proximo;
        static int ola;
        static System.Random azar;
        static int creados;
        static readonly List<FichaZombi> elegibles = new List<FichaZombi>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { activa = null; partida = null; enterrados.Clear(); reserva.Clear(); Prearmados = 0; }

        // Sus proyectiles y charcos lo siguen usando: un zombi retirado queda apagado hasta que todos vencieron.
        public const float SegundosEnterrado = 45f;
        static readonly List<(ZombiVida z, float desde)> enterrados = new List<(ZombiVida, float)>();
        static float reloj;
        static int derrotas;

        public static bool Enterrar(Infectado e)
        {
            if (!(e is ZombiVida z)) return false;
            enterrados.Add((z, reloj));
            return true;
        }

        static void Barrer(float dt)
        {
            reloj += dt;
            while (enterrados.Count > 0 && reloj - enterrados[0].desde > SegundosEnterrado)
            {
                var z = enterrados[0].z;
                // En partida vuelve a la reserva (ya nada suyo queda suelto); fuera de Play se destruye como siempre.
                if (z != null) { if (Application.isPlaying) Guardar(z); else CampoDeEfectos.Destruir(z.gameObject); }
                enterrados.RemoveAt(0);
            }
        }

        // Los cuerpos de la partida, por tipo. Armar uno son decenas de objetos y mallas de su medida: en plena ola pedia unos 400 B por
        // cuadro medido y un tiron. Se arman al empezar (uno por tipo que puede salir: TopePorTipo) y, vencido el entierro, se reusan.
        static readonly Dictionary<string, Stack<ZombiVida>> reserva = new Dictionary<string, Stack<ZombiVida>>();
        public const int PrimerIndiceDeReserva = 500000;   // lejos de los de la partida; al salir se renumeran
        public static int Prearmados { get; private set; }

        static void Guardar(ZombiVida z)
        {
            // Para el registro de soldados, guardado es lo mismo que destruido (lo que pasaba antes): ni figura ni lo levanta el barrido,
            // que mira tambien lo apagado. Un cuerpo recien armado lleva la vida entera: sin esto contaria como un rival vivo.
            if (z.Anfitrion != null) { SP.Core.ActorRegistry.Unregister(z.Anfitrion); z.Anfitrion.EnReserva = true; }
            if (!reserva.TryGetValue(z.Ficha.Id, out var pila)) reserva[z.Ficha.Id] = pila = new Stack<ZombiVida>();
            pila.Push(z);
        }

        static ZombiVida Tomar(FichaZombi f, Transform padre, int indice)
        {
            if (!reserva.TryGetValue(f.Id, out var pila)) return null;
            while (pila.Count > 0)
            {
                var z = pila.Pop();
                if (z == null) continue;   // se fue con su escena
                z.Renumerar(3000 + indice);   // el mismo numero que le daria ZombiVida.Crear: en red es el que nombra al zombi
                if (z.Anfitrion != null) z.Anfitrion.EnReserva = false;
                if (z.transform.parent != padre) z.transform.SetParent(padre, false);
                return z;
            }
            return null;
        }

        static void Prearmar(Transform padre, string[] familias)
        {
            reserva.Clear(); Prearmados = 0;
            if (!Application.isPlaying || !Activa || familias == null) return;
            var todos = FabricaZombi.Fichas.Todos;
            for (int i = 0; i < todos.Count; i++)
                if (System.Array.IndexOf(familias, todos[i].Familia) >= 0)
                    for (int k = 0; k < TopePorTipo; k++) Guardar(ZombiVida.Crear(padre, todos[i], PrimerIndiceDeReserva + Prearmados++));
        }

        static void Arrancar(object quien, Transform padre, int semilla, IReadOnlyList<SupervivienteZombi> equipo, System.Func<Vector3, Infectado> cria)
        {
            if (partida == quien) return;
            partida = quien; proximo = 6f; ola = 0; azar = new System.Random(semilla + 977); creados = 0; derrotas = 0; enterrados.Clear();
            reloj = 0f;   // cada partida cuenta desde cero: con el reloj de la anterior, los 45 s de un enterrado redondeaban distinto
            CampoDeEfectos.Limpiar(); EstadosDeVictima.Limpiar();
            EstadosDeVictima.AlLevantarseInfectado = donde => cria?.Invoke(donde);
            if (Application.isPlaying) PantallaDeEfectos.Crear(padre, equipo);
        }

        // Aparte: las lambdas que capturan piden memoria al entrar al metodo, y Arena y Capitulo corren en cada cuadro.
        static void Arrancar(ArenaDeOlas a)
        {
            Arrancar(a, a.transform, a.Semilla, a.Supervivientes, p => a.Horda.Aparecer(p));
            Prearmar(a.transform, RepartoDePlaga.DeArena(a.Id));
        }
        static void Arrancar(NivelZombi n)
        {
            Arrancar(n, n.transform, n.Semilla, n.Supervivientes, p => n.Horda.Aparecer(p));
            Prearmar(n.transform, RepartoDePlaga.DeCapitulo(n.Capitulo));
        }

        public static void Arena(ArenaDeOlas a, float dt)
        {
            if (partida != (object)a) Arrancar(a);
            CampoDeEfectos.Paso(dt, a.Supervivientes);
            Barrer(dt);
            // [integracion] Con la dificultad adaptativa rigiendo, la Plaga no suma en olas: juntas hacian oscilar el nivel (TOT-DDA-ESTABLE, novato 3 giros por minuto).
            if (!Activa || SP.Adaptativa.Adaptacion.Rige || a.Estado != EstadoDeOlas.Ola) return;
            if (ola != a.Ola) { ola = a.Ola; proximo = 4f; }
            proximo -= dt;
            if (proximo > 0f) return;
            proximo = CadaEnOlas * Holgura();
            if (Vivos(a.Especiales) >= Mathf.Min(Tope, a.Ola + 1) || !a.ElegirAparicion(out var donde)) return;
            Sumar(a.transform, donde, a.Especiales, RepartoDePlaga.DeArena(a.Id));
        }

        public static void Capitulo(NivelZombi n, float dt)
        {
            if (partida != (object)n) Arrancar(n);
            if (derrotas != n.Derrotas) { derrotas = n.Derrotas; CampoDeEfectos.Limpiar(); }   // vuelta al punto de control: sin charcos viejos
            CampoDeEfectos.Paso(dt, n.Supervivientes);
            Barrer(dt);
            // Con el bestiario puesto en la campaña los especiales ya son los suyos: no se suman dos catalogos.
            if (!Activa || SP.Bestiario.BestiarioEnCampana.Activo || n.Fase == FaseDelNivel.Refugio || n.Fase == FaseDelNivel.Alarma || n.Fase == FaseDelNivel.Refugiarse) return;
            proximo -= dt;
            if (proximo > 0f) return;
            proximo = CadaEnCapitulo * Holgura();
            if (Vivos(n.Especiales) >= (n.Capitulo == 1 ? 1 : 2)) return;
            foreach (var t in n.Apariciones)
            {
                float cerca = float.MaxValue;
                foreach (var s in n.Supervivientes) if (s.Vivo) cerca = Mathf.Min(cerca, (s.transform.position - t.position).magnitude);
                if (cerca < 10f || cerca > 30f) continue;
                Sumar(n.transform, t.position, n.Especiales, RepartoDePlaga.DeCapitulo(n.Capitulo));
                return;
            }
            proximo = 3f;
        }

        // Con la dificultad adaptativa apretando, la plaga se espacia: los dos refuerzos juntos volvian injusta la supervivencia.
        static float Holgura() { float c = Mathf.Max(1f, SP.Adaptativa.Adaptacion.Cantidad); return c * c * c; }

        public static int Vivos(IReadOnlyList<Infectado> especiales, string id = null)
        {
            int n = 0;
            for (int i = 0; i < especiales.Count; i++)
                if (especiales[i] is ZombiVida z && z.Salud.IsAlive && (id == null || z.Ficha.Id == id)) n++;
            return n;
        }

        public static ZombiVida Sumar(Transform padre, Vector3 donde, List<Infectado> especiales, string[] familias = null)
        {
            var todos = FabricaZombi.Fichas.Todos;
            if (familias != null)
            {
                elegibles.Clear();
                foreach (var f in todos) if (System.Array.IndexOf(familias, f.Familia) >= 0) elegibles.Add(f);
                todos = elegibles;
            }
            for (int intento = 0; intento < 10; intento++)
            {
                var f = todos[azar.Next(todos.Count)];
                if (Vivos(especiales, f.Id) >= TopePorTipo) continue;
                int indice = creados++;
                var z = Tomar(f, padre, indice) ?? ZombiVida.Crear(padre, f, indice);
                z.Aguante = Aguante; z.Apuro = Prisa;
                z.Aparecer(donde);
                z.Alerta = true;
                especiales.Add(z);
                return z;
            }
            return null;
        }
    }
}
