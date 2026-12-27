using UnityEngine;
using SP.Red;

namespace SP.Zombis
{
    // Prediccion del cliente: solo el paso (lo mismo que hace Paso al moverse). Disparar, usar y todo lo demas lo decide la autoridad.
    public sealed partial class SupervivienteZombi
    {
        public void Predecir(in ComandoDeJugador c, float dt)
        {
            transform.rotation = Quaternion.Euler(0f, c.Rumbo, 0f);
            if (Estado != EstadoDeSuperviviente.EnPie || AgarradoPor != null) return;
            Vector2 m = Vector2.ClampMagnitude(c.Mover, 1f);
            if (Curando > 0f) m *= 0.4f;
            if (Cargando) m *= 0.65f;
            float caida = control.isGrounded ? -2f : -2f + Physics.gravity.y * dt;
            control.Move((transform.right * m.x + transform.forward * m.y) * (Velocidad * dt) + Vector3.up * (caida * dt));
        }
    }
}
