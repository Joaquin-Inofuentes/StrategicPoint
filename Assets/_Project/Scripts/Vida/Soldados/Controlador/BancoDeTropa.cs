using UnityEngine;
using SP.Ai;
using SP.Combat;
using SP.Core;

namespace SP.Vida.Tropa
{
    // Escena banco (SC_Vida_Soldados_Banco): piso con malla de navegacion, luz, camara, balas y simulacion.
    // El bot (-bot vidasol) pone ahi a cada tipo y lo filma.
    public sealed class BancoDeTropa : MonoBehaviour
    {
        public const string Escena = "SC_Vida_Soldados_Banco";
        public GameObject prefabAliado, prefabEnemigo;
        public Projectile prefabProyectil;
        public Camera Camara { get; private set; }
        public static BancoDeTropa Actual { get; private set; }
        SueloDeArena suelo;

        void Awake()
        {
            Actual = this;
            ActorRegistry.Clear();
            ObrasDeTropa.Limpiar();
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.52f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional; sol.intensity = 1.25f; sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            Camara = new GameObject("CamaraDeBanco", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            Camara.tag = "MainCamera";
            Camara.fieldOfView = 42f; Camara.clearFlags = CameraClearFlags.SolidColor; Camara.backgroundColor = new Color(0.55f, 0.66f, 0.78f);
            suelo = new SueloDeArena(transform, Vector3.zero, 160f, new Color(0.36f, 0.38f, 0.3f));
            // Rayas cada 2 m: se ve cuanto camina y si los pies patinan.
            for (int i = -20; i <= 20; i++)
            {
                var raya = ObrasDeTropa.Bloque("Raya", new Vector3(0f, 0.001f, i * 2f), new Vector3(60f, 0.002f, 0.04f), Tinta.Gris);
                raya.transform.SetParent(transform, true);
            }
            var pool = new GameObject("Proyectiles").AddComponent<ProjectilePool>();
            pool.Configure(prefabProyectil, 60);
            pool.Bootstrap();
            if (WorldSimulationDriver.Instance == null) new GameObject("Simulacion").AddComponent<WorldSimulationDriver>();
            Coberturas.Registrar();
        }

        void OnDestroy() { suelo?.Quitar(); if (Actual == this) Actual = null; }
    }
}
