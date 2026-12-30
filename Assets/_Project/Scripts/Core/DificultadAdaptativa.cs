using System;
using UnityEngine;
using SP.Actors;
using SP.Combat;

namespace SP.Core
{
    // Bug #240 ("que vayan variando los danos de los enemigos"): la PALANCA DE DANO de la dificultad adaptativa (SP.Adaptativa). El nivel
    // lo decide un solo controlador, alimentado por MedidorDeDesempeno en la partida; aca se traduce a dano (x0,7 a x1,4) y se le suma la
    // variacion: una ola lenta de +-12 % y un rasgo fijo por enemigo (+-15 %). Apagada en Configuraciones, todo vale x1.
    public static class DificultadAdaptativa
    {
        public const float Minimo = 0.7f, Maximo = 1.4f;
        public const float AmplitudDeLaOla = 0.12f, SegundosDeLaOla = 22f, AmplitudDeRasgo = 0.15f, VentanaDeCaidos = 45f;

        public static bool Habilitada = true;
        // Para checks: congela el factor (null = se mueve solo).
        public static float? Forzado;
        // Para mediciones sin Play (Time.time no avanza en el Editor): el reloj de la ola.
        public static Func<float> RelojDeLaOla;

        public static float Factor => SP.Adaptativa.ControladorAdaptativo.De(SP.Adaptativa.Adaptacion.Controlador.Nivel).Dano;
        public static float VidaPromedioDeLaEscuadra { get; private set; } = 1f;
        public static int CaidosRecientes { get; private set; }

        static readonly System.Collections.Generic.List<float> caidos = new System.Collections.Generic.List<float>();
        static float ultimoDano = -99f;
        static IDisposable subMuerte, subDano;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Resetear();
            VidaPromedioDeLaEscuadra = 1f;
            subMuerte?.Dispose(); subDano?.Dispose(); subMuerte = subDano = null; Forzado = null; RelojDeLaOla = null; Habilitada = true;
        }

        // Una partida nueva arranca otra vez en x1.
        public static void Resetear()
        {
            SP.Adaptativa.Adaptacion.Reiniciar(); CaidosRecientes = 0; caidos.Clear(); ultimoDano = -99f;
        }

        static void Suscribir()
        {
            if (subMuerte != null) return;
            subMuerte = EventBus.Instance.Subscribe<EntityDiedEvent>(e =>
            {
                var s = ActorRegistry.FindById(e.ActorId);
                if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian) caidos.Add(Time.time);
            });
            subDano = EventBus.Instance.Subscribe<DamageTakenEvent>(e =>
            {
                var s = ActorRegistry.FindById(e.TargetId);
                if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian) ultimoDano = Time.time;
            });
        }

        // Multiplicador del dano de UN golpe enemigo (id del atacante; -1 = sin dueno: torreta, explosion, vehiculo).
        public static float MultiplicadorEnemigo(int atacanteId)
        {
            if (!Habilitada) return 1f;
            float f = Forzado ?? Factor;
            float ola = 1f + AmplitudDeLaOla * Mathf.Sin((RelojDeLaOla?.Invoke() ?? (Application.isBatchMode ? 0f : Time.time)) / SegundosDeLaOla * 2f * Mathf.PI);
            return f * ola * RasgoDelEnemigo(atacanteId);
        }

        // Cada enemigo trae un rasgo fijo (segun su id): 0,85 a 1,15.
        public static float RasgoDelEnemigo(int id)
        {
            if (id < 0) return 1f;
            uint h = (uint)id * 2654435761u;
            h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            float u = (h & 0xFFFFu) / 65535f;
            return 1f + (u * 2f - 1f) * AmplitudDeRasgo;
        }

        // Evaluacion por estado de la escuadra (sin medidor: pruebas y comandos).
        public static void Evaluar(float ahora)
        {
            if (!Habilitada) return;
            Suscribir();
            caidos.RemoveAll(t => ahora - t > VentanaDeCaidos);
            CaidosRecientes = caidos.Count;

            float suma = 0f; int n = 0, muertos = 0;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Player || s.Role == RoleType.Civilian || s.Health == null || !s.gameObject.activeInHierarchy) continue;
                n++;
                if (s.Health.IsAlive && s.Health.MaxHealth > 0) suma += (float)s.Health.Current / s.Health.MaxHealth;
                else muertos++;
            }
            VidaPromedioDeLaEscuadra = n > 0 ? suma / n : 1f;
            SP.Adaptativa.Adaptacion.Evaluar("campania", new SP.Adaptativa.Muestra
            {
                Vida = VidaPromedioDeLaEscuadra, Caidas = Mathf.Max(CaidosRecientes, muertos),
                SegundosSinDano = ahora - ultimoDano, Recursos = -1f,
            });
        }
    }
}
