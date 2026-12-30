using UnityEngine;
using SP.Combat;

namespace SP.Ambiente
{
    // Lo que el jugador (teclado, mando o bot) le pide al personaje en un paso.
    // Lo del personaje viaja en un ComandoDeJugador (listo para red, R7); saltar y correr son propios de estas demos.
    public struct MandoAmbiente
    {
        public SP.Red.ComandoDeJugador comando;
        public bool saltar, correr;
        public Vector2 mover { get => comando.Mover; set => comando.Mover = value; }
        public float rumbo { get => comando.Rumbo; set => comando.Rumbo = value; }
        public float elevacion { get => comando.Elevacion; set => comando.Elevacion = value; }
        public bool disparar { get => comando.Disparar; set => comando.Disparar = value; }
        public bool usar { get => comando.Usar; set => comando.Usar = value; }
        public bool recargar { get => comando.Recargar; set => comando.Recargar = value; }
    }

    // Personaje en primera persona de los niveles de demostracion. Pivote en los pies.
    [RequireComponent(typeof(Health), typeof(CharacterController))]
    public sealed class JugadorAmbiente : MonoBehaviour, IConBando
    {
        public const int Id = 3500000, VidaMaxima = 150, Cargador = 30, DanoPorTiro = 14;
        public const float Velocidad = 5.2f, AlturaDeOjos = 1.65f, Cadencia = 0.11f, SegundosDeRecarga = 1.4f;
        public Bando Bando => Bando.Aliado;
        public Health Salud { get; private set; }
        public int Balas { get; private set; } = Cargador;
        public float Recargando { get; private set; }
        public float Rumbo, Elevacion;
        public Vector3 Ojos => transform.position + Vector3.up * AlturaDeOjos;
        public Vector3 Mirada => Quaternion.Euler(-Elevacion, Rumbo, 0f) * Vector3.forward;

        CharacterController control;
        float enfriando, vertical;

        public void Armar()
        {
            control = GetComponent<CharacterController>();
            control.height = 1.8f; control.radius = 0.35f; control.center = new Vector3(0f, 0.9f, 0f);
            Afectables.Refrescar(control);
            Salud = GetComponent<Health>();
            Salud.Initialize(Id, VidaMaxima);
        }

        // Devuelve true si en este paso salio un tiro.
        public bool Paso(in MandoAmbiente m, float dt)
        {
            if (!Salud.IsAlive) return false;
            Salud.Tick(dt);
            Rumbo = m.rumbo; Elevacion = Mathf.Clamp(m.elevacion, -80f, 80f);
            transform.rotation = Quaternion.Euler(0f, Rumbo, 0f);
            var v = Vector2.ClampMagnitude(m.mover, 1f);
            if (control.isGrounded) vertical = m.saltar ? 5.5f : -2f;
            else vertical += Physics.gravity.y * dt;
            float vel = Velocidad * (m.correr ? 1.35f : 1f);
            control.Move((transform.right * v.x + transform.forward * v.y) * (vel * dt) + Vector3.up * (vertical * dt));
            enfriando -= dt;
            if (Recargando > 0f) { Recargando -= dt; if (Recargando <= 0f) Balas = Cargador; return false; }
            if ((m.recargar && Balas < Cargador) || Balas == 0) { Recargando = SegundosDeRecarga; return false; }
            if (!m.disparar || enfriando > 0f) return false;
            enfriando = Cadencia; Balas--;
            return true;
        }
    }
}
