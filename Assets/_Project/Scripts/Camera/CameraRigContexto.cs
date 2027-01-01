using System.Collections;
using UnityEngine;

namespace SP.CameraSystem
{
    // Base de las partes de CameraRig. El estado sigue en campos de la fachada (escena, inspector y checks por reflexion);
    // aca se lo expone con los mismos nombres de siempre.
    internal abstract class CameraRigContexto
    {
        private protected readonly CameraRig m;

        private protected CameraRigContexto(CameraRig m) { this.m = m; }

        private protected ref bool poseInicialRtsConsumida => ref m.poseInicialRtsConsumida;
        private protected ref Vector3 rtsFocusPoint => ref m.rtsFocusPoint;
        private protected ref float rtsCurrentHeight => ref m.rtsCurrentHeight;
        private protected ref float rtsTargetHeight => ref m.rtsTargetHeight;
        private protected ref Vector2 zoomPixel => ref m.zoomPixel;
        private protected ref bool zoomAnclado => ref m.zoomAnclado;
        private protected ref float pitch => ref m.pitch;
        private protected ref bool zoomed => ref m.zoomed;
        private protected ref float zoomTransicionElapsed => ref m.zoomTransicionElapsed;
        private protected ref float zoomFovAlEmpezar => ref m.zoomFovAlEmpezar;
        private protected ref bool rutasVisibles => ref m.rutasVisibles;
        private protected ref float reboteDeZoomT => ref m.reboteDeZoomT;
        private protected ref float reboteDeZoomAmp => ref m.reboteDeZoomAmp;
        private protected ref float adsBlend => ref m.adsBlend;
        private protected ref float recoilPitch => ref m.recoilPitch;
        private protected ref Vector3 shakeOffset => ref m.shakeOffset;
        private protected ref Vector3 frameOffset => ref m.frameOffset;
        private protected ref bool walking => ref m.walking;
        private protected ref float bobPhase => ref m.bobPhase;
        private protected ref Vector3 offsetAplicado => ref m.offsetAplicado;
        private protected ref Vector3? savedRtsFocus => ref m.savedRtsFocus;
        private protected ref float savedRtsHeight => ref m.savedRtsHeight;
        private protected ref float savedRtsYaw => ref m.savedRtsYaw;
        private protected ref float savedRtsInclinacion => ref m.savedRtsInclinacion;
        private protected ref Coroutine transitionRoutine => ref m.transitionRoutine;
        private protected ref float blendStartRealtime => ref m.blendStartRealtime;
        private protected ref float blendDurationActual => ref m.blendDurationActual;
        private protected ref Vector3 blendStartPos => ref m.blendStartPos;
        private protected ref Quaternion blendStartRot => ref m.blendStartRot;
        private protected ref bool blendActive => ref m.blendActive;
        private protected ref Transform yawObjetivo => ref m.yawObjetivo;
        private protected ref float yawSuave => ref m.yawSuave;
        private protected ref float yawVel => ref m.yawVel;
        private protected ref Vector3 panTarget => ref m.panTarget;
        private protected ref bool panTargetInitialized => ref m.panTargetInitialized;
        private protected ref float velAlturaRts => ref m.velAlturaRts;
        private protected ref bool usarPoseInicialRts => ref m.usarPoseInicialRts;
        private protected ref Transform rtsPoseInicial => ref m.rtsPoseInicial;
        private protected ref float rtsInclinacionAdelante => ref m.rtsInclinacionAdelante;
        private protected ref float rtsYaw => ref m.rtsYaw;
        private protected ref bool verEsferasDeWaypoints => ref m.verEsferasDeWaypoints;
        private protected ref float EscalaDeRespiracion => ref m.EscalaDeRespiracion;

        private protected Camera cam => m.Cam;
        private protected ref float zoomFov => ref m.ZoomFovRef;
        private protected float rtsHeight => m.RtsHeightSerializado;
        private protected float rtsMinHeight => m.RtsMinHeightSerializado;
        private protected float normalFov => m.NormalFovSerializado;
        private protected float recoilRecoverySpeed => m.RecoilRecoverySpeedSerializado;
        private protected float shakeRecoverySpeed => m.ShakeRecoverySpeedSerializado;
        private protected float maxShakeMagnitude => m.MaxShakeMagnitudeSerializado;
        private protected float bobAmplitude => m.BobAmplitudeSerializado;
        private protected float bobFrequency => m.BobFrequencySerializado;
        private protected float normalFollowSpeed => m.NormalFollowSpeedSerializado;
        private protected float shoulderSideOffset => m.ShoulderSideOffsetSerializado;
        private protected float mapHalfExtent => m.MapHalfExtentSerializado;
        private protected float panSmoothSpeed => m.PanSmoothSpeedSerializado;

        private protected ControlMode Mode { get => m.Mode; set => m.Mode = value; }
        private protected Vector2 Respiracion { get => m.Respiracion; set => m.Respiracion = value; }
        private protected float ZoomFactor { get => m.ZoomFactor; set => m.ZoomFactor = value; }
        private protected Vector3 BobOffset { get => m.BobOffset; set => m.BobOffset = value; }
        private protected bool IsTransitioning { get => m.IsTransitioning; set => m.IsTransitioning = value; }
        private protected bool ZoomAtLimit { get => m.ZoomAtLimit; set => m.ZoomAtLimit = value; }
        private protected Vector3 RtsLookEuler => m.RtsLookEuler;
        private protected float AdsBlend => m.AdsBlend;

        private protected Transform transform => m.transform;
        private protected Coroutine StartCoroutine(IEnumerator c) => m.StartCoroutine(c);
        private protected void StopCoroutine(Coroutine c) => m.StopCoroutine(c);
    }
}
