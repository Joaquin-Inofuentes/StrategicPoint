using UnityEngine;

namespace SP.Vehicles
{
    // El cañon desprendido en la explosion final: sale hacia arriba con
    // algo de giro y cae. Gravedad a mano, no Rigidbody -- el proyecto no
    // usa fisica en ningun otro lado y meter un cuerpo rigido solo para
    // esto traeria colisiones que nadie mas maneja.
    public class DetachedTurretFlight : MonoBehaviour
    {
        Vector3 velocity;
        Vector3 spin;
        bool landed;
        float landedTimer;

        // De un vehiculo de la reserva: no se destruye, se apaga, y vuelve a su lugar cuando el vehiculo se reusa.
        [System.NonSerialized] public bool Conservar;

        const float Gravity = -18f;
        const float DestroyAfterLandedSeconds = 6f;

        public void Launch()
        {
            velocity = new Vector3(Random.Range(-2.5f, 2.5f), Random.Range(9f, 13f), Random.Range(-2.5f, 2.5f));
            spin = new Vector3(Random.Range(-260f, 260f), Random.Range(-180f, 180f), Random.Range(-260f, 260f));
        }

        void Update()
        {
            if (landed)
            {
                landedTimer += Time.deltaTime;
                if (landedTimer >= DestroyAfterLandedSeconds) { if (Conservar) gameObject.SetActive(false); else Destroy(gameObject); }
                return;
            }

            float dt = Time.deltaTime;
            velocity.y += Gravity * dt;
            transform.position += velocity * dt;
            transform.Rotate(spin * dt, Space.Self);

            float piso = SP.Core.SueloDeTerreno.Activo != null ? SP.Core.SueloDeTerreno.Activo.Altura(transform.position) : 0f;
            if (transform.position.y <= piso + 0.25f)
            {
                var p = transform.position;
                p.y = piso + 0.25f;
                transform.position = p;
                landed = true;
            }
        }
    }
}
