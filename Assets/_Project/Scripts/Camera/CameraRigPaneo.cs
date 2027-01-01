using UnityEngine;
using static SP.CameraSystem.CameraRig;

namespace SP.CameraSystem
{
    // Paneo, altura y zoom de la vista tactica.
    internal sealed class CameraRigPaneo : CameraRigContexto
    {
        readonly CameraRigVista vista;

        internal CameraRigPaneo(CameraRig m, CameraRigVista vista) : base(m)
        { this.vista = vista; }

        Vector3 RtsCameraPositionFor(Vector3 focus, float height) => vista.RtsCameraPositionFor(focus, height);
        void AcotarAlMapa(ref Vector3 punto) => vista.AcotarAlMapa(ref punto);

        // Antes Pan sumaba directo a la posicion sin ningun limite: se
        // podia alejar infinitamente del mapa y quedar mirando el vacio
        // sin saber como volver. Ahora acumula en un objetivo acotado a
        // los bordes del mapa, y LateUpdate interpola la posicion real
        // hacia ese objetivo -- el paneo deja de ser un salto duro
        // dependiente del framerate y pasa a converger suave.

        internal float MoverAlturaRts(float eje, float dt)
        {
            if (Mode != ControlMode.Rts || IsTransitioning) { velAlturaRts = 0f; return 0f; }
            velAlturaRts = Mathf.MoveTowards(velAlturaRts, Mathf.Clamp(eje, -1f, 1f) * VelocidadAlturaRts, AceleracionAlturaRts * dt);
            if (Mathf.Abs(velAlturaRts) < 0.001f) return 0f;
            float actual = rtsTargetHeight < 0f ? rtsCurrentHeight : rtsTargetHeight;
            float nueva = Mathf.Clamp(actual + velAlturaRts * dt, rtsMinHeight, AlturaMaximaRts);
            if (Mathf.Approximately(nueva, actual)) velAlturaRts = 0f;
            rtsTargetHeight = nueva; zoomAnclado = false;
            return velAlturaRts;
        }

        internal void Pan(Vector3 worldDelta)
        {
            if (!panTargetInitialized) { panTarget = rtsFocusPoint; panTargetInitialized = true; }
            panTarget += worldDelta;
            AcotarAlMapa(ref panTarget);
        }

        // Si la camara se pierde en RTS no habia forma rapida de volver a
        // la accion salvo panear a ciegas hasta encontrar a la tropa.
        // Manda el objetivo de paneo directo al punto pedido (acotado
        // igual que Pan) y deja que el mismo lerp de LateUpdate lo lleve
        // ahi con suavidad, en vez de teletransportar.
        internal void RecenterOn(Vector3 point)
        {
            panTargetInitialized = true;
            var destino = new Vector3(point.x, 0f, point.z);
            AcotarAlMapa(ref destino);
            panTarget = destino;
        }

        // En perspectiva no hay "orthographicSize" que acercar/alejar: el
        // equivalente es la ALTURA de la camara sobre su foco (mas cerca
        // del suelo = mas zoom). Mismo signo que antes (delta positivo
        // acerca) para que la rueda del mouse se siga sintiendo igual.
        internal void Zoom(float delta)
        {
            float raw = rtsCurrentHeight - delta;
            float clamped = Mathf.Clamp(raw, rtsMinHeight, AlturaMaximaRts);
            ZoomAtLimit = Mathf.Abs(raw - clamped) > 0.001f;
            rtsCurrentHeight = clamped;
            rtsTargetHeight = clamped;
            zoomAnclado = false;
        }

        // Punto del suelo (y = 0) que cae bajo un pixel de la pantalla.
        bool SueloBajoPixel(Vector2 pantalla, out Vector3 punto)
        {
            punto = default;
            if (cam == null) return false;
            var rayo = cam.ScreenPointToRay(pantalla);
            if (Mathf.Abs(rayo.direction.y) < 0.0001f) return false;
            float t = -rayo.origin.y / rayo.direction.y;
            if (t <= 0f) return false;
            punto = rayo.origin + rayo.direction * t;
            return true;
        }

        // Zoom HACIA EL CURSOR: el punto del mapa que esta bajo el mouse se queda bajo el mouse
        // mientras se acerca o se aleja (como Google Maps o cualquier RTS). La altura no salta:
        // se anima hacia el objetivo y, en cada frame, se mide el suelo bajo el pixel antes y
        // despues del cambio de altura y la diferencia se le suma al foco de la camara.
        internal void ZoomHaciaCursor(float delta, Vector2 pantalla)
        {
            if (cam == null || Mode != ControlMode.Rts || IsTransitioning) { Zoom(delta); return; }
            if (rtsTargetHeight < 0f) rtsTargetHeight = rtsCurrentHeight;
            float raw = rtsTargetHeight - delta;
            float clamped = Mathf.Clamp(raw, rtsMinHeight, AlturaMaximaRts);
            ZoomAtLimit = Mathf.Abs(raw - clamped) > 0.001f;
            rtsTargetHeight = clamped;
            zoomPixel = pantalla;
            zoomAnclado = true;
        }

        internal void AnimarZoom(float dt)
        {
            if (rtsTargetHeight < 0f || Mathf.Abs(rtsCurrentHeight - rtsTargetHeight) < 0.002f)
            {
                if (rtsTargetHeight >= 0f) rtsCurrentHeight = rtsTargetHeight;
                return;
            }
            Vector3 antes = default;
            bool habia = zoomAnclado && SueloBajoPixel(zoomPixel, out antes);
            rtsCurrentHeight = rtsTargetHeight;   // Ronda 11: zoom sin lerp (pedido); VelocidadDeZoomAnimado queda por compatibilidad
            transform.position = RtsCameraPositionFor(rtsFocusPoint, rtsCurrentHeight);
            if (!habia || !SueloBajoPixel(zoomPixel, out var despues)) return;

            var corrimiento = new Vector3(antes.x - despues.x, 0f, antes.z - despues.z);
            if (!panTargetInitialized) { panTarget = rtsFocusPoint; panTargetInitialized = true; }
            var foco = rtsFocusPoint + corrimiento;
            var objetivo = panTarget + corrimiento;
            AcotarAlMapa(ref foco);
            AcotarAlMapa(ref objetivo);
            rtsFocusPoint = new Vector3(foco.x, rtsFocusPoint.y, foco.z);
            panTarget = objetivo;
            transform.position = RtsCameraPositionFor(rtsFocusPoint, rtsCurrentHeight);
        }
    }
}
