using SP.Core;
using SP.Mil.Piezas.Vista;
using UnityEngine;

namespace SP.Mil.Juego
{
    // Mecanismo del decorado (porton, generador, grua, radar...): se mueve solo cuando hay alguien cerca. Es solo vista: sin
    // colisionador ni uso, no da ventaja a nadie.
    public sealed class MecanismoDeVista : MonoBehaviour
    {
        public const float Alcance = 14f, Velocidad = 0.6f;
        const float CadaCuanto = 0.4f;

        VistaPiezaMil vista;
        float progreso, reloj;
        bool cerca;

        void Awake()
        {
            vista = GetComponent<VistaPiezaMil>();
            reloj = (transform.position.x * 0.137f + transform.position.z * 0.071f) % CadaCuanto;   // no todos en el mismo cuadro
        }

        void Update() => Paso(Time.deltaTime);

        public float Progreso => progreso;

        public void Paso(float dt)
        {
            if (vista == null && (vista = GetComponent<VistaPiezaMil>()) == null) return;
            if ((reloj -= dt) <= 0f)
            {
                reloj = CadaCuanto;
                cerca = HayAlguien();
            }
            float antes = progreso;
            progreso = Mathf.MoveTowards(progreso, cerca ? 1f : 0f, Velocidad * dt);
            if (progreso != antes) vista.Estado(1, progreso);
            if (progreso > 0f) vista.Tick(dt * progreso);   // lo que gira, gira mientras esta activo
        }

        bool HayAlguien()
        {
            var yo = transform.position;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (todos[i] != null && todos[i].Health.IsAlive && (todos[i].transform.position - yo).sqrMagnitude < Alcance * Alcance) return true;
            return false;
        }
    }
}
