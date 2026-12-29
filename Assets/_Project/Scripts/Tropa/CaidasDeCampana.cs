using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Red;

namespace SP.Tropa
{
    // La regla de caidos de los modos donde no se recluta: La Libreta, los niveles 1 a 5, Operacion, Sal Negra y lo que se sume despues. No la crea
    // ningun director: la avanza WorldSimulationDriver.Step, que corre en todos, y por eso ninguno puede olvidarse. El muerto no se retira de la
    // escena (hay conteos, objetivos y puntos de control que lo nombran): deja de verse y de poder levantarse.
    public static class CaidasDeCampana
    {
        public static CaidasDeTropa Regla { get; private set; } = Nueva();
        static CaidasDeTropa Nueva() => new CaidasDeTropa(null, _ => { });

        // Dominio (con Bandera y Horda) y RTS llevan la suya: ahi el cuerpo se retira y llega otro.
        public static bool Rige => SP.Dominio.DominioDirector.Activo == null && SP.Rts.RtsDirector.Activo == null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar() => Regla = Nueva();

        // Partida cargada: el muerto sigue muerto y al caido le queda lo que le quedaba (0: guardada antes de que hubiera reloj, los 10 s enteros).
        public static void Restaurar(Soldier s, float caida)
        {
            if (s == null || s.Health == null || s.Health.IsAlive || !Rige) return;
            s.Health.PermitirAuxilio();
            Regla.Soltar(s);
            if (caida < 0f) { s.RestoDeCaida = -1f; s.Health.MorirDeVerdad(); }
            else Regla.Caer(s, caida > 0f ? caida : ReglasDeCaida.SegundosCaido);
        }

        public static void Tick(float dt)
        {
            if (dt <= 0f || !Rige || !Sesion.TengoAutoridad) return;
            // Se mira quien esta caido en vez de escuchar la muerte: tambien vale para el que cae al cargar una partida o por un guion.
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Health == null) continue;
                if (s.Health.IsAlive) { s.Estabilizado = false; continue; }
                // Caer no repite al que ya lleva. No alcanza con mirar si tiene reloj: se lo pudo poner la cuenta de otra partida que nadie avanza.
                if (!s.Estabilizado && SP.Player.Reanimacion.EstaCaido(s)) Regla.Caer(s);
            }
            Regla.Tick(dt);
        }
    }
}
