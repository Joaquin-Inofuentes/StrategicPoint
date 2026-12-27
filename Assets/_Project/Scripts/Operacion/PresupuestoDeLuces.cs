using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SP.Operacion
{
    // A01, punto 10: con OpenGL (Linux) o movil URP admite 32 luces por camara y avisa si hay mas a la vista; con Direct3D (Windows) son
    // 256 y esto no hace nada. Cuando el tope es 32, justo antes de dibujar cada camara (tambien el minimapa) se apagan las que sobran,
    // las mas lejanas a lo que mira, y al terminar se vuelven a encender: la logica del juego nunca ve una luz cambiada.
    public static class PresupuestoDeLuces
    {
        public const int Tope = 24;        // puntuales y focos; un segundo sol y las recien creadas tambien cuentan para URP
        const float SegundosEntreBusquedas = 0.5f;

        static readonly List<Light> todas = new List<Light>(512);
        static readonly List<Light> aLaVista = new List<Light>(128);
        static readonly List<Light> apagadas = new List<Light>(128);
        static readonly Plane[] planos = new Plane[6];
        static float proximaBusqueda;
        static Vector3 foco;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Enganchar()
        {
            todas.Clear(); apagadas.Clear(); proximaBusqueda = 0f;
            RenderPipelineManager.beginCameraRendering -= Antes;
            RenderPipelineManager.endCameraRendering -= Despues;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargar;
            if (UniversalRenderPipeline.maxVisibleAdditionalLights > 32) return;
            RenderPipelineManager.beginCameraRendering += Antes;
            RenderPipelineManager.endCameraRendering += Despues;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(UnityEngine.SceneManagement.Scene e, UnityEngine.SceneManagement.LoadSceneMode m) => proximaBusqueda = 0f;

        static void Antes(ScriptableRenderContext contexto, Camera cam)
        {
            Despues(contexto, cam);
            if (cam == null || !Application.isPlaying) return;
            if (Time.unscaledTime >= proximaBusqueda)
            {
                proximaBusqueda = Time.unscaledTime + SegundosEntreBusquedas;
                todas.Clear();
                // FindObjectsByType se saltea las marcadas DontSave (los fogonazos de MuzzleLightPool).
                foreach (var l in Resources.FindObjectsOfTypeAll<Light>())
                    if (l != null && l.gameObject.scene.IsValid()) todas.Add(l);
            }
            GeometryUtility.CalculateFrustumPlanes(cam, planos);
            aLaVista.Clear();
            foreach (var l in todas)
                if (l != null && l.isActiveAndEnabled && (l.type == LightType.Point || l.type == LightType.Spot)
                    && GeometryUtility.TestPlanesAABB(planos, new Bounds(l.transform.position, Vector3.one * (l.range * 2f))))
                    aLaVista.Add(l);
            var t = cam.transform;
            var puntoMirado = cam.orthographic ? t.position : SP.Presentation.SombrasDeLuces.FocoDe(t);
            Limitar(aLaVista, puntoMirado, Tope, apagadas);
        }

        static void Despues(ScriptableRenderContext contexto, Camera cam)
        {
            foreach (var l in apagadas) if (l != null) l.enabled = true;
            apagadas.Clear();
        }

        // Deja encendidas las 'tope' mas cercanas a 'puntoMirado' (en el plano del piso) y anota en 'fuera' las que apago.
        public static void Limitar(List<Light> lista, Vector3 puntoMirado, int tope, List<Light> fuera)
        {
            if (lista.Count <= tope) return;
            foco = puntoMirado;
            lista.Sort(PorCercania);
            for (int i = tope; i < lista.Count; i++) { lista[i].enabled = false; fuera.Add(lista[i]); }
        }

        static readonly System.Comparison<Light> PorCercania = (a, b) => EnElPiso(a).CompareTo(EnElPiso(b));
        static float EnElPiso(Light l) { var d = l.transform.position - foco; d.y = 0f; return d.sqrMagnitude; }
    }
}
