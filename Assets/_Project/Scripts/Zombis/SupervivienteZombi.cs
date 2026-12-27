using UnityEngine;
using SP.Combat;
using SP.Red;

namespace SP.Zombis
{
    // Superviviente del prototipo: obedece el ComandoDeJugador de la sesion (nunca lee teclas). Disparo instantaneo; caido, se levanta solo.
    [RequireComponent(typeof(Health), typeof(CharacterController))]
    public sealed class SupervivienteZombi : MonoBehaviour
    {
        public const int PrimerId = 2000000;
        public const float Velocidad = 5f, AlturaDeOjos = 0.6f, Cadencia = 0.12f, SegundosCaido = 5f;
        public const int DanoPorTiro = 34, VidaMaxima = 100;

        public int Jugador = IdsDeJugador.Local;
        public Health Salud { get; private set; }
        public int Tiros { get; private set; }

        CharacterController control;
        float enfriando, caido;

        public void Preparar()
        {
            Salud = GetComponent<Health>();
            control = GetComponent<CharacterController>();
            Salud.Initialize(PrimerId + Jugador, VidaMaxima);
        }

        public void Paso(float dt)
        {
            if (!Salud.IsAlive)
            {
                caido += dt;
                if (caido >= SegundosCaido) { caido = 0f; Salud.Initialize(PrimerId + Jugador, VidaMaxima); }
                return;
            }
            Salud.Tick(dt);
            enfriando -= dt;
            if (!Sesion.Actual.TryComando(Jugador, out var c)) return;
            transform.rotation = Quaternion.Euler(0f, c.Rumbo, 0f);
            Vector2 m = Vector2.ClampMagnitude(c.Mover, 1f);
            control.Move((transform.right * m.x + transform.forward * m.y) * (Velocidad * dt) + Physics.gravity * (dt * dt * 5f));
            if (c.Disparar && enfriando <= 0f) Disparar(c);
        }

        void Disparar(in ComandoDeJugador c)
        {
            enfriando = Cadencia;
            Tiros++;
            Vector3 ojos = transform.position + Vector3.up * AlturaDeOjos;
            Vector3 dir = Quaternion.Euler(-c.Elevacion, c.Rumbo, 0f) * Vector3.forward;
            if (!Physics.Raycast(ojos + dir * 0.5f, dir, out var h, 80f, ~0, QueryTriggerInteraction.Ignore)) return;
            if (h.collider.TryGetComponent<Infectado>(out var inf)) inf.Salud.TakeDamage(DanoPorTiro, PrimerId + Jugador);
        }
    }
}
