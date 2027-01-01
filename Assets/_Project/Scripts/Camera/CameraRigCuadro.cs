using UnityEngine;
using static SP.CameraSystem.CameraRig;

namespace SP.CameraSystem
{
    // El paso por cuadro (LateUpdate): zoom de mira, respiracion, balanceo y sacudida.
    internal sealed class CameraRigCuadro : CameraRigContexto
    {
        readonly CameraRigVista vista;
        readonly CameraRigPaneo paneo;

        internal CameraRigCuadro(CameraRig m, CameraRigVista vista, CameraRigPaneo paneo) : base(m)
        { this.vista = vista; this.paneo = paneo; }

        float PisoRtsBajoElFoco() => vista.PisoRtsBajoElFoco();
        Vector3 RtsCameraPositionFor(Vector3 focus, float height) => vista.RtsCameraPositionFor(focus, height);
        void AnimarZoom(float dt) => paneo.AnimarZoom(dt);

        internal void SetZoomed(bool value)
        {
            if (zoomed == value) return;
            zoomed = value;
            zoomFovAlEmpezar = cam != null ? cam.fieldOfView : normalFov;
            zoomTransicionElapsed = 0f;
        }

        // R14 (#9): las cinematicas toman la camara con el FOV que tenga en ese momento y lo restauran al terminar. Si el jugador estaba mirando
        // por el periscopio del tanque (FOV ~16) la cinematica salia rota. Antes de bloquear se suelta el zoom y se vuelve al FOV normal.
        internal void ReiniciarZoom()
        {
            zoomed = false; adsBlend = 0f; reboteDeZoomT = DuracionDelReboteDeZoom;
            if (cam != null) cam.fieldOfView = normalFov;
        }

        // Multiplicador del FOV: arranca en 1 - amp (mas zoom), oscila alrededor de 1 y vuelve a 1 exacto al terminar.
        internal float FactorDeReboteDeZoom()
        {
            if (reboteDeZoomT >= DuracionDelReboteDeZoom) return 1f;
            reboteDeZoomT = Mathf.Min(DuracionDelReboteDeZoom, reboteDeZoomT + Time.unscaledDeltaTime);
            float u = reboteDeZoomT / DuracionDelReboteDeZoom;
            float envolvente = Mathf.Exp(-4.5f * u) - Mathf.Exp(-4.5f) * u;   // decae y llega a 0 exacto en u = 1
            return 1f - reboteDeZoomAmp * envolvente * Mathf.Cos(2f * Mathf.PI * CiclosDelReboteDeZoom * u);
        }

        void AplicarRespiracion()
        {
            float e = SmoothStep01(adsBlend);
            if (!zoomed || e < 0.6f) { Respiracion = Vector2.zero; return; }
            float amp = 0.11f * Mathf.Sqrt(Mathf.Max(1f, ZoomFactor)) * EscalaDeRespiracion * (e - 0.6f) / 0.4f;
            float t = Time.time;
            var r = new Vector2((Mathf.PerlinNoise(t * 0.85f, 0.13f) - 0.5f) * 2f * amp, (Mathf.PerlinNoise(0.71f, t * 0.7f) - 0.5f) * 2f * amp);
            Respiracion = r;
            transform.rotation = transform.rotation * Quaternion.Euler(r.y, r.x, 0f);
        }

        internal void SetZoomFactor(float factor)
        {
            ZoomFactor = Mathf.Max(1.05f, factor);
            zoomFov = 2f * Mathf.Atan(Mathf.Tan(normalFov * 0.5f * Mathf.Deg2Rad) / ZoomFactor) * Mathf.Rad2Deg;
        }

        internal void LateUpdate()
        {
            // El offset continuo se captura y se limpia SIEMPRE, incluso si
            // salimos temprano: LateUpdate tiene varias salidas, y si el
            // reseteo viviera solo en el camino normal, el offset se
            // acumularia sin limite cada vez que el rig sale antes.
            Vector3 frame = frameOffset;
            frameOffset = Vector3.zero;

            if (cam == null) return;

            recoilPitch = Mathf.MoveTowards(recoilPitch, 0f, Time.deltaTime * recoilRecoverySpeed);

            UpdateBob(Mode == ControlMode.Fps);

            if (Mode == ControlMode.Fps)
            {
                adsBlend = Mathf.MoveTowards(adsBlend, zoomed ? 1f : 0f, Time.unscaledDeltaTime * VelocidadDeApuntado);
                float goal = zoomed ? zoomFov : normalFov;
                zoomTransicionElapsed = Mathf.Min(ZoomLerpDuration, zoomTransicionElapsed + Time.deltaTime);
                cam.fieldOfView = Mathf.Lerp(zoomFovAlEmpezar, goal, SmoothStep01(zoomTransicionElapsed / ZoomLerpDuration)) * FactorDeReboteDeZoom();
                ApplyCameraOffsets(frame);
                AplicarRespiracion();
                return;
            }

            // En RTS: converge el PUNTO DE FOCO hacia el objetivo de paneo
            // (ya acotado a los bordes del mapa en Pan()), y la posicion de
            // la camara se deriva de ese foco + altura + el angulo de
            // picado (RtsCameraPositionFor) -- no se mueve directo, porque
            // en perspectiva la camara no vive exactamente encima de lo que
            // mira. No corre durante una transicion de camara
            // (BeginTransition), que ya tiene su propio control total de la
            // posicion.
            if (!IsTransitioning)
            {
                if (panTargetInitialized)
                {
                    var focusXZ = new Vector3(rtsFocusPoint.x, 0f, rtsFocusPoint.z);
                    var targetXZ = new Vector3(panTarget.x, 0f, panTarget.z);
                    var lerped = Vector3.Lerp(focusXZ, targetXZ, Time.deltaTime * panSmoothSpeed);
                    rtsFocusPoint = new Vector3(lerped.x, rtsFocusPoint.y, lerped.z);
                }
                // #90 (15/12): "aqui el RTS se rompe en esta planta" (la azotea de la mansion, y=19,5): el foco vivia siempre en y=0, asi que la camara quedaba a 10 m del techo
                // y el recuadro del minimapa se proyectaba contra el piso de abajo. El foco sube al techo cuando el soldado esta arriba.
                float pisoRts = PisoRtsBajoElFoco();
                if (!Mathf.Approximately(rtsFocusPoint.y, pisoRts)) rtsFocusPoint = new Vector3(rtsFocusPoint.x, Mathf.MoveTowards(rtsFocusPoint.y, pisoRts, 60f * Time.unscaledDeltaTime), rtsFocusPoint.z);
                transform.rotation = Quaternion.Euler(RtsLookEuler);
                transform.position = RtsCameraPositionFor(rtsFocusPoint, rtsCurrentHeight);
                AnimarZoom(Time.unscaledDeltaTime);
            }

            ApplyCameraOffsets(frame);
        }

        void UpdateBob(bool firstPerson)
        {
            bool active = firstPerson && walking && CameraFxSettings.Enabled && bobAmplitude > 0f;
            if (active) bobPhase += Time.deltaTime * bobFrequency;
            float amp = active ? bobAmplitude : 0f;
            // El eje Y usa Abs(sin) para que el paso sea un rebote hacia
            // arriba y nunca hunda la camara por debajo de su altura.
            BobOffset = new Vector3(Mathf.Cos(bobPhase) * amp * 0.6f,
                                    Mathf.Abs(Mathf.Sin(bobPhase)) * amp, 0f);
        }

        // Se aplica DESPUES de posicionar la camara (por eso vive en el
        // final de LateUpdate) y decae solo. Recibe el frameOffset ya
        // capturado por LateUpdate, que lo limpia siempre.
        void ApplyCameraOffsets(Vector3 frame)
        {
            Vector3 total = shakeOffset + frame + BobOffset;
            total = Vector3.ClampMagnitude(total, maxShakeMagnitude);
            offsetAplicado = Vector3.zero;
            if (total.sqrMagnitude > 0.000001f) { transform.position += total; offsetAplicado = total; }
            shakeOffset = Vector3.Lerp(shakeOffset, Vector3.zero, Mathf.Clamp01(Time.deltaTime * shakeRecoverySpeed));
        }

        internal void QuitarOffsetPrevio()
        {
            if (offsetAplicado == Vector3.zero) return;
            transform.position -= offsetAplicado;
            offsetAplicado = Vector3.zero;
        }
    }
}
