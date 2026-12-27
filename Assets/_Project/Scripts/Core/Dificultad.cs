using UnityEngine;
using SP.Actors;
using SP.Combat;

namespace SP.Core
{
    public enum NivelDificultad { Facil, Medio, Dificil }

    // Dificultad de la partida: se elige al tocar JUGAR y reparte "potenciadores" de vida y
    // dano a tres grupos: los ENEMIGOS, los ALIADOS (la escuadra que no manejas) y el
    // JUGADOR (el soldado que tenes en las manos).
    //
    //   vida enemigos / aliados : se multiplica la vida maxima al empezar la partida.
    //   vida del jugador        : equivale a "mas vida" pero sin tocar los numeros del HUD:
    //                             el dano que recibe el soldado que manejas se divide por ese factor.
    //   dano                    : se multiplica el dano de cada golpe segun QUIEN lo da.
    //
    // MEDIO es el balance pensado (la escuadra tiene una ventaja chica); DIFICIL es el equilibrio parejo de las armas. Solo corre en la partida principal
    // (Activa); el tutorial y la suite de pruebas quedan siempre en x1.
    public static class Dificultad
    {
        public struct Perfil
        {
            public string Nombre;
            public float VidaEnemigos, DanoEnemigos, VidaAliados, DanoAliados, VidaJugador, DanoJugador;
            public float CantidadDeOleadas;      // multiplica el tamano de las oleadas de la mision
            public int GranadasEnemigas;         // C2: granadas que lleva cada enemigo (las tira en TODAS las dificultades, no solo en DIFICIL)
            public float RitmoDeGranadas;        // C2: multiplica el tiempo entre granadas enemigas (mayor = menos seguido)
            public string Frase;
        }

        // "_v2": la bajada global de dificultad reinicia la eleccion guardada; por defecto la partida arranca en FACIL.
        const string Pref = "sp_dificultad_v2";
        static NivelDificultad? actual;

        public static bool Activa { get; set; }

        // Dominio (auditoria A2-A1): es una partida real (granadas, punteria, alcances y vegetacion) pero sin el perfil de vida y
        // dano de la campana: el aguante lo pone DesafioDeDominio y lo unico que protege es al soldado manejado a mano.
        public static bool SinEscala { get; set; }
        public static float ProteccionDelJugador { get; set; } = 1f;
        public static NivelDificultad? Forzada { get; set; }   // Dominio tiene su preferencia propia; no pisa la guardada

        // En DIFICIL las explosiones de tu propio bando (tus granadas, tus cohetes) tambien te dañan, al 50 %.
        public static bool FuegoAmigoExplosivo => Activa && Actual == NivelDificultad.Dificil;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Activa = false; actual = null; SoltarModoDeDominio(); }

        public static void SoltarModoDeDominio() { SinEscala = false; ProteccionDelJugador = 1f; Forzada = null; }

        public static NivelDificultad Actual
        {
            get
            {
                if (Forzada.HasValue) return Forzada.Value;
                if (!actual.HasValue) actual = (NivelDificultad)Mathf.Clamp(PlayerPrefs.GetInt(Pref, (int)NivelDificultad.Facil), 0, 2);
                return actual.Value;
            }
            set
            {
                actual = value;
                PlayerPrefs.SetInt(Pref, (int)value);
                PlayerPrefs.Save();
            }
        }

        // Bajada GLOBAL de dificultad (pedido explicito): en TODOS los niveles el enemigo hace la mitad de dano y los aliados
        // tienen el doble de vida. Se multiplica sobre el perfil de cada nivel, asi la diferencia entre FACIL/MEDIO/DIFICIL se mantiene.
        public const float FactorDanoEnemigoGlobal = 0.9f;   // bug #181 ("hacen muy poco dano"): antes 0.5
        public const float FactorVidaAliadosGlobal = 4f;   // 2026-11-13: "la vida actual el doble" (2 -> 4)

        public static Perfil Datos(NivelDificultad n)
        {
            var p = DatosBase(n);
            p.DanoEnemigos *= FactorDanoEnemigoGlobal;
            p.VidaAliados *= FactorVidaAliadosGlobal;
            return p;
        }

        static Perfil DatosBase(NivelDificultad n)
        {
            switch (n)
            {
                case NivelDificultad.Facil:
                    return new Perfil { Nombre = "FACIL", VidaEnemigos = 0.75f, DanoEnemigos = 0.65f, VidaAliados = 1.35f, DanoAliados = 1.25f, VidaJugador = 1.5f, DanoJugador = 1.3f, CantidadDeOleadas = 0.75f, GranadasEnemigas = 1, RitmoDeGranadas = 1.8f, Frase = "Para aprender: enemigos debiles, pegan poco y tu escuadra aguanta muchisimo." };
                case NivelDificultad.Dificil:
                    return new Perfil { Nombre = "DIFICIL", VidaEnemigos = 1.05f, DanoEnemigos = 1.05f, VidaAliados = 1f, DanoAliados = 1f, VidaJugador = 1f, DanoJugador = 1f, CantidadDeOleadas = 1.4f, GranadasEnemigas = 3, RitmoDeGranadas = 1f, Frase = "Enemigos potenciados y oleadas 40% mas grandes; tu escuadra sigue aguantando el doble." };
                default:
                    return new Perfil { Nombre = "MEDIO", VidaEnemigos = 0.95f, DanoEnemigos = 0.9f, VidaAliados = 1.15f, DanoAliados = 1.05f, VidaJugador = 1.25f, DanoJugador = 1.1f, CantidadDeOleadas = 1f, GranadasEnemigas = 2, RitmoDeGranadas = 1.3f, Frase = "El balance pensado: tu escuadra tiene una ventaja clara." };
            }
        }

        public static Perfil PerfilActual => Datos(Actual);

        static string Pct(float f)
        {
            int p = Mathf.RoundToInt((f - 1f) * 100f);
            return p == 0 ? "x1" : (p > 0 ? "+" : "") + p + "%";
        }

        // Texto de una linea por grupo, para el menu y el cartel de inicio.
        public static string Resumen(NivelDificultad n)
        {
            var d = Datos(n);
            return $"ENEMIGOS  vida {Pct(d.VidaEnemigos)} · daño {Pct(d.DanoEnemigos)}\n" +
                   $"ALIADOS   vida {Pct(d.VidaAliados)} · daño {Pct(d.DanoAliados)}\n" +
                   $"VOS       vida {Pct(d.VidaJugador)} · daño {Pct(d.DanoJugador)}";
        }

        // ---------------- vida ----------------
        // Se llama una vez al empezar la partida principal. Devuelve cuantos soldados se ajustaron.
        public static int AplicarVida()
        {
            if (SinEscala) return 0;
            int n = 0;
            ActorRegistry.EnsureAllRegistered();   // los que arrancan desactivados (dentro de un vehiculo) todavia no estan registrados
            foreach (var s in ActorRegistry.All) if (AjustarVida(s)) n++;
            return n;
        }

        // C2: IDEMPOTENTE. Antes volvia a llamar Initialize (curaba a tope y, llamada dos veces, escalaba dos veces); ahora recuerda el
        // maximo y el factor aplicados (Health.MaxEscalado/KEscalado) y solo actua si alguien reinicio la vida con otro valor.
        public static bool EscalarVida(Health h, float k)
        {
            if (h == null) return false;
            bool marcado = h.MaxEscalado > 0 && h.MaxEscalado == h.MaxHealth;   // el maximo actual es el que dejo la dificultad
            if (marcado && Mathf.Approximately(h.KEscalado, k)) return false;     // ya escalado con este factor
            if (!marcado && Mathf.Approximately(k, 1f)) return false;              // nada que escalar
            h.EscalarMaximo(Mathf.RoundToInt(h.VidaBase * k), k);
            return true;
        }

        public static float FactorDeVidaDe(Soldier s)
        {
            var d = Datos(Actual);
            return s.Team == TeamId.Enemy ? d.VidaEnemigos : (s.Role == RoleType.Civilian ? 1f : d.VidaAliados);
        }

        // Vehiculos (helicopteros, tanques, camionetas) del bando enemigo: misma vida que un soldado enemigo. Los del jugador no escalan la vida:
        // su dureza va del lado del dano recibido (ver MultiplicadorDeDano).
        public static float FactorDeVidaDe(SP.Vehicles.Vehicle v) => v.Bando == TeamId.Enemy ? Datos(Actual).VidaEnemigos : 1f;

        public static bool AjustarVida(Soldier s)
        {
            if (SinEscala || s == null || s.Health == null || !s.Health.IsAlive) return false;
            return EscalarVida(s.Health, FactorDeVidaDe(s));
        }

        // Cantidad de enemigos de una oleada/guarnicion segun la dificultad (x0,75 / x1 / x1,4). Fuera de la partida principal no cambia nada.
        public static float FactorDeCantidad => Activa && !SinEscala ? Datos(Actual).CantidadDeOleadas * SP.Adaptativa.Adaptacion.Cantidad : 1f;
        public static int Cantidad(int baseN, int minimo = 1)
        {
            if (!Activa || SinEscala || baseN <= 0) return baseN;
            return Mathf.Max(minimo, Mathf.RoundToInt(baseN * FactorDeCantidad));
        }

        // Pasada completa: soldados Y vehiculos. La llama el vigilante cada medio segundo (refuerzos, pesados, perros, helis, tanques que nacen despues).
        public static int AjustarTodo()
        {
            if (SinEscala) return 0;
            int n = AplicarVida();
            // 2026-12-15 (bug #80): antes FindObjectsByType<Vehicle> (barrido de TODA la escena) cada 0,5 s: hasta ~100 ms por pasada con miles de objetos.
            var vehiculos = SP.Core.WorldSystemsRegistry.Vehicles;
            for (int i = 0; i < vehiculos.Count; i++)
            {
                var v = vehiculos[i];
                if (v != null && v.gameObject.activeInHierarchy && v.Health != null && v.Health.IsAlive && EscalarVida(v.Health, FactorDeVidaDe(v))) n++;
            }
            return n;
        }

        // ---------------- dano ----------------
        // Multiplicador total de un golpe: quien lo da y a quien le llega.
        public static float MultiplicadorDeDano(int atacanteId, Health victima)
        {
            if (!Activa) return 1f;
            if (SinEscala) return ProteccionDe(victima) / AyudaPara(victima);
            var d = Datos(Actual);
            float m = 1f;

            var atacante = atacanteId >= 0 ? ActorRegistry.FindById(atacanteId) : null;
            if (atacante != null)
            {
                if (atacante.Team == TeamId.Enemy) m *= d.DanoEnemigos * DificultadAdaptativa.MultiplicadorEnemigo(atacante.Id);   // bug #240
                else if (atacante.Brain != null && atacante.Brain.IsPossessedByPlayer) m *= d.DanoJugador;
                else if (atacante.Role != RoleType.Civilian) m *= d.DanoAliados;
            }

            if (victima != null)
            {
                var v = victima.GetComponent<Soldier>();
                // C2: un vehiculo del jugador. Va con el dano del enemigo (si el golpe no tiene duenio) y con la vida del que lo maneja:
                // si lo conduce el jugador, la vida del jugador; si lo lleva la escuadra o va vacio, la de los aliados (sin el x4 global, que es de soldados).
                var veh = v == null ? victima.GetComponent<SP.Vehicles.Vehicle>() : null;
                if (veh != null && veh.Bando == TeamId.Player)
                {
                    if (atacante == null) m *= d.DanoEnemigos * DificultadAdaptativa.MultiplicadorEnemigo(-1);
                    var cond = veh.Driver;
                    bool jugador = cond != null && cond.Brain != null && cond.Brain.IsPossessedByPlayer;
                    float vidaVeh = jugador ? d.VidaJugador : d.VidaAliados / FactorVidaAliadosGlobal;
                    if (vidaVeh > 0f) m /= vidaVeh;
                }
                // Golpe de origen desconocido (torreta, cañon, explosion sin duenio) contra tu bando: es del enemigo, tambien a la mitad.
                if (atacante == null && v != null && v.Team == TeamId.Player && v.Role != RoleType.Civilian) m *= d.DanoEnemigos * DificultadAdaptativa.MultiplicadorEnemigo(-1);
                if (v != null && v.Brain != null && v.Brain.IsPossessedByPlayer && d.VidaJugador > 0f) m /= d.VidaJugador;
                if (v != null && v.Brain != null && v.Brain.IsPossessedByPlayer && victima.MaxHealth > 0) m *= FactorPorVidaDelJugador((float)victima.Current / victima.MaxHealth);
            }
            return m / AyudaPara(victima);
        }

        // Dificultad adaptativa: menos dano al soldado manejado cuando le esta costando.
        static float AyudaPara(Health victima)
        {
            var v = victima != null ? victima.GetComponent<Soldier>() : null;
            return v != null && v.Brain != null && v.Brain.IsPossessedByPlayer ? SP.Adaptativa.Adaptacion.Ayuda : 1f;
        }

        // Dominio: el soldado que manejas recibe menos dano, y todavia menos con poca vida. Nadie mas se escala.
        public static float ProteccionDe(Health victima)
        {
            if (victima == null || ProteccionDelJugador <= 1f) return 1f;
            var v = victima.GetComponent<Soldier>();
            if (v == null || v.Brain == null || !v.Brain.IsPossessedByPlayer) return 1f;
            float fraccion = victima.MaxHealth > 0 ? (float)victima.Current / victima.MaxHealth : 1f;
            return Mathf.Lerp(0.6f, 1f, Mathf.Clamp01(fraccion * 2f)) / ProteccionDelJugador;
        }

        // Bug #181: x2,0 con la vida llena (antes x1,35) y ~x0,9 a la mitad; sigue bajando hasta x0,18 con la vida casi nula.
        // Bug #157: "si tengo mucha vida los enemigos hacen mas dano y mientras mas baja mi vida hacen menos dano, asi los ultimos puntos de vida
        // duran muchisimo mas". Multiplica el dano que recibe el soldado que manejas segun su vida: x1,35 con la vida llena, ~x0,7 a la mitad,
        // ~x0,3 con el 10 % y x0,18 en el limite (los ultimos puntos aguantan ~5 veces mas golpes).
        public const float FactorConVidaLlena = 2.0f, FactorConVidaCasiNula = 0.18f;
        public static float FactorPorVidaDelJugador(float fraccion)
            => Mathf.Lerp(FactorConVidaCasiNula, FactorConVidaLlena, Mathf.Pow(Mathf.Clamp01(fraccion), 1.3f));
    }
}
