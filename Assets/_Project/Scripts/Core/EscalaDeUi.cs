using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SP.Core
{
    // UN solo lugar para la escala de la interfaz: referencia, proporcion, zona segura, letra minima y boton minimo para el dedo.
    // Cada lienzo conserva SU espacio de diseno (a 16:9 se ve igual que siempre); lo de celular solo actua con pantalla tactil.
    // Esta en Core para que lo usen UI, Presentation y tambien Dominio, Vehicles, etc.
    public static class EscalaDeUi
    {
        // 48 px de dedo y 2 mm de letra medidos sobre un telefono de lado corto 720 px (TCL 30 SE, 6,5"): ahi 1 mm = 10,6 px.
        public const float LadoCortoDeMuestra = 720f, DedoPx = 48f, LetraPx = 21f;

        // Pruebas y capturas: forzar (o negar) el modo celular y simular una muesca (margenes en pixeles: izq, abajo, der, arriba).
        public static bool? TactilDePrueba;
        public static Vector4 MargenesDePrueba;

        static bool huboToque;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { TactilDePrueba = null; MargenesDePrueba = Vector4.zero; huboToque = false; }

        // Los lienzos que vienen armados en las escenas y prefabs toman las mismas reglas al cargar.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Enganchar()
        {
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
            Adoptar();
        }
        static void AlCargar(Scene s, LoadSceneMode m) => Adoptar();
        public static void Adoptar()
        {
            // Solo las raices de las escenas abiertas: los lienzos que crea el codigo ya llaman a Aplicar.
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var escena = SceneManager.GetSceneAt(i);
                if (!escena.isLoaded) continue;
                foreach (var raiz in escena.GetRootGameObjects())
                    foreach (var e in raiz.GetComponentsInChildren<CanvasScaler>(true))
                        if (e.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize) Aplicar(e, e.referenceResolution);
            }
        }

        // Celular o tableta siempre; computadora con pantalla tactil, desde el primer toque.
        public static bool Tactil
        {
            get
            {
                if (TactilDePrueba.HasValue) return TactilDePrueba.Value;
                var t = Touchscreen.current;
                if (t == null) return false;
                if (t.primaryTouch.press.isPressed) huboToque = true;
                return Application.isMobilePlatform || huboToque;
            }
        }

        // Pixeles minimos de letra y de boton para un tamano de pantalla (en una tableta, 4:3, el lado corto fisico es mayor).
        static float Factor(float ancho, float alto)
        {
            float corto = Mathf.Max(1f, Mathf.Min(ancho, alto)), largo = Mathf.Max(ancho, alto);
            float f = corto / LadoCortoDeMuestra;
            return largo / corto >= 1.6f ? f : f * 62f / 110f;
        }
        public static float LetraMinimaPx(float ancho, float alto) => LetraPx * Factor(ancho, alto);
        public static float BotonMinimoPx(float ancho, float alto) => DedoPx * Factor(ancho, alto);

        public static Vector2 Pixeles(Canvas lienzo)
        {
            Vector2 px = lienzo != null ? lienzo.renderingDisplaySize : Vector2.zero;
            if (px.x < 1f || px.y < 1f) px = new Vector2(Screen.width, Screen.height);
            return px;
        }

        // Area util en pixeles (sin muesca ni bordes redondeados).
        public static Rect ZonaSegura(float ancho, float alto)
        {
            var m = MargenesDePrueba;
            if (m != Vector4.zero) return Rect.MinMaxRect(m.x, m.y, ancho - m.z, alto - m.w);
            bool esLaPantalla = Mathf.Abs(ancho - Screen.width) < 1f && Mathf.Abs(alto - Screen.height) < 1f;
            var s = Screen.safeArea;
            return esLaPantalla && s.width >= 1f && s.height >= 1f ? s : new Rect(0f, 0f, ancho, alto);
        }

        // Minimos ya pasados a unidades de un lienzo (para quien dibuja controles, p. ej. los botones tactiles).
        public static float LetraMinima(Canvas lienzo) => EnUnidades(lienzo, true);
        public static float BotonMinimo(Canvas lienzo) => EnUnidades(lienzo, false);
        static float EnUnidades(Canvas lienzo, bool letra)
        {
            var px = Pixeles(lienzo);
            float escala = lienzo != null ? Mathf.Max(0.01f, lienzo.rootCanvas.scaleFactor) : 1f;
            return (letra ? LetraMinimaPx(px.x, px.y) : BotonMinimoPx(px.x, px.y)) / escala;
        }

        // Configura un lienzo: escala con la pantalla sin recortar nunca (Expand) y engancha las reglas de celular.
        public static void Aplicar(CanvasScaler escala, Vector2 referencia)
        {
            if (escala == null) return;
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = referencia;
            escala.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            if (!escala.TryGetComponent<EscalaDeLienzo>(out _)) escala.gameObject.AddComponent<EscalaDeLienzo>();
        }
        public static void Aplicar(GameObject lienzo, Vector2 referencia)
        {
            if (lienzo == null) return;
            if (!lienzo.TryGetComponent<CanvasScaler>(out var e)) e = lienzo.AddComponent<CanvasScaler>();
            Aplicar(e, referencia);
        }
    }
}
