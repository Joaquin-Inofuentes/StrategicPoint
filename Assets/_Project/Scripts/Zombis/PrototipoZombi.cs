using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using SP.Red;

namespace SP.Zombis
{
    // Arma el modo aparte de la escena SC_ZombiPrototipo: hornea el NavMesh de la arena, pasa la entrada local a ComandoDeJugador y avanza
    // supervivientes y horda. No usa PlayerInputDriver, CameraRig ni directores de la campana.
    public sealed class PrototipoZombi : MonoBehaviour
    {
        public Transform Arena;
        public HordaZombi Horda;
        public SupervivienteZombi Jugador;
        public Camera Camara;

        NavMeshDataInstance malla;
        float rumbo, elevacion, fase;
        bool automatico;

        public double UltimoPasoMs { get; private set; }
        readonly System.Diagnostics.Stopwatch reloj = new System.Diagnostics.Stopwatch();

        void Start()
        {
            Preparar();
            if (MedidorZombi.Pedido(out var salida))
            {
                automatico = true;
                Jugador.Salud.Invulnerable = true;   // si cae, la horda se queda sin objetivo y se mediria una escena en reposo
                gameObject.AddComponent<MedidorZombi>().Iniciar(this, salida);
            }
        }

        public void Preparar()
        {
            if (malla.valid) return;
            var fuentes = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(Arena, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), fuentes);
            var datos = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(Vector3.zero, new Vector3(80f, 10f, 80f)), Vector3.zero, Quaternion.identity);
            malla = NavMesh.AddNavMeshData(datos);
            Jugador.Preparar();
            if (!Horda.Supervivientes.Contains(Jugador)) Horda.Supervivientes.Add(Jugador);
        }

        public void Desarmar()
        {
            if (malla.valid) malla.Remove();
        }

        void OnDestroy() => Desarmar();

        void Update()
        {
            Sesion.Actual.EnviarComando(Sesion.JugadorLocal, automatico ? ComandoAutomatico(Time.deltaTime) : ComandoLocal());
            reloj.Restart();
            Paso(Time.deltaTime);
            UltimoPasoMs = reloj.Elapsed.TotalMilliseconds;
        }

        public void Paso(float dt)
        {
            Jugador.Paso(dt);
            Horda.Paso(dt);
        }

        ComandoDeJugador ComandoLocal()
        {
            var c = new ComandoDeJugador();
            var t = Keyboard.current;
            var r = Mouse.current;
            if (t != null)
            {
                c.Mover = new Vector2((t.dKey.isPressed ? 1f : 0f) - (t.aKey.isPressed ? 1f : 0f), (t.wKey.isPressed ? 1f : 0f) - (t.sKey.isPressed ? 1f : 0f));
                c.Recargar = t.rKey.isPressed; c.Usar = t.eKey.isPressed; c.Habilidad = t.qKey.isPressed;
            }
            if (r != null)
            {
                if (r.rightButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
                Vector2 d = r.delta.ReadValue() * 0.1f;
                rumbo += d.x;
                elevacion = Mathf.Clamp(elevacion + d.y, -70f, 70f);
                c.Disparar = r.leftButton.isPressed;
            }
            c.Rumbo = rumbo; c.Elevacion = elevacion;
            return c;
        }

        // Para medir sin nadie delante: gira, camina en circulo y dispara al infectado mas cercano.
        ComandoDeJugador ComandoAutomatico(float dt)
        {
            fase += dt;
            Infectado cerca = null;
            float mejor = float.MaxValue;
            foreach (var i in Horda.EnUso)
            {
                if (!i.Salud.IsAlive) continue;
                float d = (i.transform.position - Jugador.transform.position).sqrMagnitude;
                if (d < mejor) { mejor = d; cerca = i; }
            }
            if (cerca != null)
            {
                Vector3 v = cerca.transform.position - Jugador.transform.position;
                rumbo = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
            }
            Vector3 meta = new Vector3(Mathf.Cos(fase * 0.4f), 0f, Mathf.Sin(fase * 0.4f)) * 8f - Jugador.transform.position;
            Vector3 local = Quaternion.Euler(0f, -rumbo, 0f) * new Vector3(meta.x, 0f, meta.z).normalized;
            return new ComandoDeJugador { Rumbo = rumbo, Mover = new Vector2(local.x, local.z), Disparar = fase % 2f < 0.5f };
        }

        void LateUpdate()
        {
            if (Camara == null || Jugador == null) return;
            var ojos = Jugador.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos;
            Camara.transform.SetPositionAndRotation(ojos, Quaternion.Euler(-elevacion, rumbo, 0f));
        }

        void OnGUI()
        {
            if (Jugador == null || Jugador.Salud == null) return;
            GUI.Label(new Rect(16, 12, 600, 24), $"Prototipo zombi  |  vida {Jugador.Salud.Current}  |  infectados {Horda.CuantosVivos()}  |  bajas {Horda.Bajas}");
            GUI.Label(new Rect(16, 32, 600, 24), "WASD mover, clic derecho capturar mouse, clic izquierdo disparar");
            GUI.Label(new Rect(Screen.width * 0.5f - 4, Screen.height * 0.5f - 10, 20, 20), "+");
        }
    }
}
