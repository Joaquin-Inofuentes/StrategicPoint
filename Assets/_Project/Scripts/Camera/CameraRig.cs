using System.Collections;
using UnityEngine;
using SP.Actors;
using SP.Presentation;

namespace SP.CameraSystem
{
    public enum ControlMode { Fps, Rts }

    // Posee la cámara y delega su posición en el modo activo (FPS u RTS).
    public class CameraRig : MonoBehaviour
    {
        // Acceso directo para los sistemas que necesitan sacudir la camara
        // muy seguido (cada disparo del cañon, cada explosion). Antes
        // TurretWeapon hacia un FindAnyObjectByType POR DISPARO, que es un
        // barrido de escena en el peor momento posible.
        public static CameraRig Instance { get; private set; }

        void OnEnable() { Instance = this; AplicarRutasEnCamara(); }
        void OnDisable()
        {
            if (Instance == this) Instance = null;
            // Unity corta las corrutinas al desactivar el objeto: sin esto IsTransitioning quedaba en true para siempre y todos los Follow* se frenaban.
            transitionRoutine = null;
            IsTransitioning = false;
        }

        // Solo para HeadlessTestRunner: ese harness corre en Edit Mode, y
        // Unity no manda OnEnable a un MonoBehaviour comun (sin
        // ExecuteAlways) fuera de Play -- medido: ni siquiera forzando un
        // ciclo enabled=false/true en el rig real de la escena, Instance
        // se queda en null. Sin este hook, cualquier sistema que dependa
        // de CameraRig.Instance (WorldUiDirector, AttackLineManager) es
        // imposible de probar en ese harness.
        public static void EnsureInstanceForTests(CameraRig rig)
        {
            if (rig != null) Instance = rig;
        }

        // Pedido explicito: "el nombre del gameobject de la camara de RTS para cambiar su posicion
        // inicial y rotacion yo manualmente antes del play". MainCamera es una sola para FPS y RTS y su
        // transform lo pisan los dos modos en cada frame, asi que mover ESA no sirve. Este marcador
        // (GameObject "RtsCamaraInicial", hijo de Cameras) SI: se mueve/rota a mano en la escena y la
        // PRIMERA vez que se entra a la vista RTS la camara arranca exactamente ahi (posicion, yaw e
        // inclinacion; la altura se acota a rtsMinHeight..rtsMaxHeight y el foco al mapa).
        [Header("Vista RTS inicial")]
        public bool usarPoseInicialRts = true;
        public Transform rtsPoseInicial;
        internal bool poseInicialRtsConsumida;

        [SerializeField] Camera cam;
        [SerializeField] float rtsHeight = 30f;
        [SerializeField] float rtsMinHeight = 12f;
        [SerializeField] float rtsMaxHeight = 70f;
        // #124: Q/E suben y bajan la camara RTS hasta 120 m (el valor serializado de la escena, 70, queda como minimo del tope).
        public const float AlturaMaximaRts = 120f;
        public float AlturaMinimaRts => rtsMinHeight;
        // Pedido explicito: "no quiero que sea ortogonal, quiero que sea
        // perspectiva". 90° puros (mirando derecho hacia abajo) en una
        // camara en perspectiva se ve IGUAL que ortografico -- sin angulo no
        // hay profundidad que mostrar.
        //
        // Pedido explicito (ronda nueva): "en la camara RTS quiero q tenga
        // ligera inclinacion hacia adelante 20°... y q sea ajustado por
        // variable publica". rtsLookEuler era un Vector3 fijo (90,0,0);
        // ahora la inclinacion es este unico float ajustable desde el
        // Inspector -- 0 = cenital puro (derecho hacia abajo), mayor valor =
        // mas inclinada hacia adelante (mas picado, estilo Age of
        // Empires/Company of Heroes: se sigue leyendo el mapa desde arriba
        // pero el terreno y los soldados muestran volumen de verdad).
        //
        // Pedido explicito: "en RTS quiero que la camara este rotada por defecto 20 grados
        // para adelante extra" -- se suma a los 20 que ya habia: 40 por defecto. El maximo sube
        // a 75 porque ahora tambien se puede inclinar orbitando (OrbitarRts).
        [SerializeField, Range(0f, 75f)]
        public float rtsInclinacionAdelante = 40f;
        public float rtsYaw = 0f;

        public const float InclinacionOrbitaMin = 10f, InclinacionOrbitaMax = 75f;

        internal Vector3 RtsLookEuler => new Vector3(90f - rtsInclinacionAdelante, rtsYaw, 0f);

        // Punto del SUELO que la camara de RTS esta mirando. En ortografico
        // alcanzaba con la posicion XZ de la camara (miraba derecho hacia
        // abajo, asi que lo que habia debajo YA era el foco); en perspectiva
        // con picado la camara tiene que vivir detras-y-arriba de ese punto,
        // no exactamente encima, o el encuadre queda corrido. Ver
        // RtsCameraPositionFor.
        internal Vector3 rtsFocusPoint;
        internal float rtsCurrentHeight;
        // El zoom con la rueda anima hacia esta altura (y ancla el punto bajo el cursor mientras dura).
        internal float rtsTargetHeight = -1f;
        internal Vector2 zoomPixel;
        internal bool zoomAnclado;

        // Pitch (mirar arriba/abajo) es propio de la cámara, no del cuerpo
        // del soldado: el cuerpo solo gira en yaw (RotateYaw), y acá se le
        // suma un pitch local para que el mouse en Y también haga algo.
        internal float pitch;
        const float MaxPitch = 80f;

        // Zoom de mirilla: mantener click derecho angosta el FOV, como
        // apuntar con la mira. Un lerp simple, no un corte seco.
        [SerializeField] float normalFov = 60f;
        [SerializeField] float zoomFov = 25f;
        internal bool zoomed;

        // Pedido explicito: "al hacer zoom click derecho quiero un lerp
        // zoom de medio segundo al entrar y salir". El Lerp de arriba
        // (velocidad fija) era asintotico -- se acercaba rapido al
        // principio y se quedaba "casi llegando" varios frames mas, nunca
        // una duracion pareja. Esto persigue el FOV con un tiempo FIJO de
        // 0.5s de punta a punta, para adentro y para afuera por igual, sin
        // importar desde donde arranque (si se interrumpe a mitad de
        // camino, arranca de nuevo desde el FOV actual, no pega un salto).
        public const float ZoomLerpDuration = 0.22f;   // MDA 2026-12-26: antes 0,5 (el ojo llegaba en 0,2 y el aumento medio segundo despues)
        internal float zoomTransicionElapsed = ZoomLerpDuration;
        internal float zoomFovAlEmpezar;

        public ControlMode Mode { get; internal set; } = ControlMode.Fps;

        // Las partes se arman una sola vez por rig, en el primer uso.
        CameraRigPartes partes;
        CameraRigPartes Partes => partes ?? (partes = new CameraRigPartes(this));

        // Campos serializados que las partes leen (el zoom de mira tambien lo escribe SetZoomFactor).
        internal ref float ZoomFovRef => ref zoomFov;
        internal float RtsHeightSerializado => rtsHeight;
        internal float RtsMinHeightSerializado => rtsMinHeight;
        internal float NormalFovSerializado => normalFov;
        internal float RecoilRecoverySpeedSerializado => recoilRecoverySpeed;
        internal float ShakeRecoverySpeedSerializado => shakeRecoverySpeed;
        internal float MaxShakeMagnitudeSerializado => maxShakeMagnitude;
        internal float BobAmplitudeSerializado => bobAmplitude;
        internal float BobFrequencySerializado => bobFrequency;
        internal float NormalFollowSpeedSerializado => normalFollowSpeed;
        internal float ShoulderSideOffsetSerializado => shoulderSideOffset;
        internal float MapHalfExtentSerializado => mapHalfExtent;
        internal float PanSmoothSpeedSerializado => panSmoothSpeed;

        void LateUpdate() => Partes.cuadro.LateUpdate();
        void OnDrawGizmosSelected() => Partes.vista.OnDrawGizmosSelected();
        void AplicarRutasEnCamara() => Partes.vista.AplicarRutasEnCamara();
        public void OrbitarRts(float deltaYaw, float deltaInclinacion) => Partes.vista.OrbitarRts(deltaYaw, deltaInclinacion);
        public void MostrarRutas(bool visibles) => Partes.vista.MostrarRutas(visibles);
        public void SetZoomed(bool value) => Partes.cuadro.SetZoomed(value);
        public void ReiniciarZoom() => Partes.cuadro.ReiniciarZoom();
        public float FactorDeReboteDeZoom() => Partes.cuadro.FactorDeReboteDeZoom();
        public void SetZoomFactor(float factor) => Partes.cuadro.SetZoomFactor(factor);
        public float PisoRtsBajoElFoco() => Partes.vista.PisoRtsBajoElFoco();
        public void SetMode(ControlMode mode, Vector3? rtsFallbackCenter = null) => Partes.vista.SetMode(mode, rtsFallbackCenter);
        public void RestoreOrSetRtsView(Vector3 fallbackCenter) => Partes.vista.RestoreOrSetRtsView(fallbackCenter);
        public void CentrarRtsEn(Vector3 foco, float radio) => Partes.vista.CentrarRtsEn(foco, radio);
        public void SetRtsView(Vector3 center) => Partes.vista.SetRtsView(center);
        public void BeginTransition(Transform target, float duration = 0.35f) => Partes.transicion.BeginTransition(target, duration);
        public void BeginFollowBlend(float seconds) => Partes.transicion.BeginFollowBlend(seconds);
        public void FollowFps(Soldier soldier) => Partes.seguimiento.FollowFps(soldier);
        public void FollowOverShoulder(Transform target, float distance = 4f, float height = 1.53f, float heightOffset = 0f, Vector3? ojo = null) => Partes.seguimiento.FollowOverShoulder(target, distance, height, heightOffset, ojo);
        public void FollowAnchor(Transform anchor) => Partes.seguimiento.FollowAnchor(anchor);
        public void FollowThirdPerson(Transform target, float distance = 7f, float height = 3f) => Partes.seguimiento.FollowThirdPerson(target, distance, height);
        public void FollowThirdPersonAimed(Vector3 pivotPos, Vector3 aimForward, float distance = 7f, float height = 3f,
            Vector3? miraPos = null, Quaternion? miraRot = null, float? inclinacion = null) => Partes.seguimiento.FollowThirdPersonAimed(pivotPos, aimForward, distance, height, miraPos, miraRot, inclinacion);
        public float MoverAlturaRts(float eje, float dt) => Partes.paneo.MoverAlturaRts(eje, dt);
        public void Pan(Vector3 worldDelta) => Partes.paneo.Pan(worldDelta);
        public void RecenterOn(Vector3 point) => Partes.paneo.RecenterOn(point);
        public void Zoom(float delta) => Partes.paneo.Zoom(delta);
        public void ZoomHaciaCursor(float delta, Vector2 pantalla) => Partes.paneo.ZoomHaciaCursor(delta, pantalla);

        public void SetCamera(Camera c)
        {
            cam = c;
            // La camara es SIEMPRE en perspectiva ahora (RTS incluido):
            // pedido explicito de que no sea ortogonal.
            if (cam != null) { cam.orthographic = false; normalFov = cam.fieldOfView; }
            AplicarRutasEnCamara();
        }

        // Pedido explicito: "el enemigo esta muy lejos y no veo las
        // esferas amarillas del waypoints" -- esta capa se habia sacado
        // del culling mask a proposito en una sesion anterior (era
        // referencia de diseño, no algo pensado para el jugador). Ese
        // criterio cambio: ahora el jugador SI tiene que poder verlas
        // (para poder confirmar visualmente que un enemigo sigue su
        // ronda), asi que en vez de excluir la capa, se fuerza a que este
        // incluida. FPS y RTS comparten la unica Camera del juego, asi
        // que esto alcanza para los dos modos.
        // Las rutas y esferas de patrulla ya NO estan siempre a la vista: aparecen solo mientras se
        // sostiene la tecla de vista tactica ([C]). Antes ensuciaban toda la pantalla.
        internal bool rutasVisibles;
        public bool RutasVisibles => rutasVisibles;
        // Pedido explicito: "hay esferas visibles en RTS, no deberian verse, filtralo por capas". Las esferas de
        // patrulla (capa "Waypoints") se sacan del culling mask de la camara SIEMPRE, en FPS y en RTS. Este tilde
        // de Inspector solo existe para depurar rondas enemigas: prendido, se ven donde antes (RTS / radial).
        [Header("Debug")]
        public bool verEsferasDeWaypoints = false;

        // Rebote de zoom del francotirador: al disparar con la mira puesta el zoom se acerca de golpe, rebota hacia atras y adelante (resorte
        // amortiguado) y asienta en el zoom normal en medio segundo. Se mide en tiempo real: la camara lenta del cuchillo no lo estira.
        public const float DuracionDelReboteDeZoom = 0.5f, AmplitudDelReboteDeZoom = 0.22f, CiclosDelReboteDeZoom = 1.75f;
        internal float reboteDeZoomT = DuracionDelReboteDeZoom, reboteDeZoomAmp;
        public bool ReboteDeZoomActivo => reboteDeZoomT < DuracionDelReboteDeZoom;
        public void RebotarZoom(float amplitud = AmplitudDelReboteDeZoom)
        {
            if (!CameraFxSettings.Enabled) return;
            reboteDeZoomT = 0f; reboteDeZoomAmp = amplitud;
        }

        // APUNTAR (mantener click derecho) pasa la camara a PRIMERA PERSONA de verdad: del
        // encuadre por encima del hombro se desliza al ojo del soldado (o a la mira del
        // canon en el tanque). 0 = encuadre normal, 1 = camara en el ojo / mira.
        public const float VelocidadDeApuntado = 6.5f;
        internal float adsBlend;
        public float AdsBlend => adsBlend;
        public float AdsBlendSuave => SmoothStep01(adsBlend);

        // Al apuntar la mira NO esta quieta: respira. Un balanceo lento (ruido suave) que crece con el
        // aumento; agachado se reduce y quieto baja. Mueve la camara de verdad, o sea tambien el tiro.
        public float EscalaDeRespiracion = 1f;
        public Vector2 Respiracion { get; internal set; }

        // Zoom REAL: el aumento (x2, x6...) se traduce a FOV con la tangente,
        // para que "x6" sea de verdad seis veces mas cerca y no una resta de grados.
        public float ZoomFactor { get; internal set; } = 2f;

        // Lo consulta la optica del arma para saber si mostrarse. Estaba
        // guardado en un bool privado que solo leia LateUpdate.
        public bool EstaConZoom => zoomed;
        public float FovDeZoom => zoomFov;
        // Adonde VA el FOV, no donde esta: cam.fieldOfView pasa varios
        // frames lerpeando entre 60 y 25, y quien necesite compararse
        // contra el zoom tiene que mirar el destino o se queda con un
        // valor a mitad de camino.
        public float FovObjetivo => zoomed ? zoomFov : normalFov;

        public const float MargenLibrePublico = 400f;   // bug #203: el paneo puede pasarse del mapa hasta este margen
        public void AddPitch(float delta) => pitch = Mathf.Clamp(pitch + delta, -MaxPitch, MaxPitch);
        public void ResetPitch() => pitch = 0f;

        // Expuesto para quien tenga que apuntar de verdad con este pitch
        // (no solo mostrarlo): el disparo del jugador y el arma en la
        // mano necesitan el mismo angulo que ya mueve la camara, o mirar
        // arriba/abajo giraria la vista sin mover ni la mira ni la bala.
        public float Pitch => pitch;

        // Culatazo de camara: un canal SEPARADO del pitch que controla el
        // mouse, para que decaiga solo sin que el jugador tenga que
        // compensarlo bajando el mouse el mismo tanto que subio (eso
        // seria acumular error de puntería en cada disparo). Sube de
        // golpe con cada tiro y se recupera con un MoveTowards.
        internal float recoilPitch;
        [SerializeField] float recoilRecoverySpeed = 40f; // grados/seg
        [SerializeField] float maxRecoilPitch = 25f; // tope duro: varias fuentes sumando no deben mandar la mira al cielo
        public void KickRecoil(float degrees)
        {
            if (!CameraFxSettings.Enabled) return;
            recoilPitch = Mathf.Clamp(recoilPitch + degrees, 0f, maxRecoilPitch);
        }
        public float RecoilPitch => recoilPitch;

        // Sacudida DIRECCIONAL: una vibracion aleatoria no comunica de
        // donde vino la fuerza. El culatazo del cañon tiene que empujar la
        // camara en un sentido concreto -- el opuesto al eje de disparo --
        // para que se lea como retroceso y no como ruido.
        internal Vector3 shakeOffset;
        [SerializeField] float shakeRecoverySpeed = 9f;
        public Vector3 ShakeOffset => shakeOffset;

        // Sin tope, varias fuentes sumando a la vez (disparo del cañon +
        // explosion cercana + impacto recibido) podian mandar la camara
        // lejos del personaje. El presupuesto unico es lo que garantiza
        // que la sacudida sea legible y no un temblor infinito.
        [SerializeField] float maxShakeMagnitude = 0.45f;
        public float MaxShakeMagnitude => maxShakeMagnitude;

        public void KickDirectional(Vector3 worldDirection, float magnitude)
        {
            if (!CameraFxSettings.Enabled) return;
            if (worldDirection.sqrMagnitude < 0.0001f) return;
            shakeOffset += worldDirection.normalized * magnitude;
            shakeOffset = Vector3.ClampMagnitude(shakeOffset, maxShakeMagnitude);
        }

        // Canal aparte para fuentes CONTINUAS (inercia del vehiculo,
        // balanceo al caminar): si entraran por shakeOffset pelearian
        // contra su propio decaimiento cada frame. Se consume y se limpia
        // una vez por LateUpdate.
        internal Vector3 frameOffset;

        public void AddFrameOffset(Vector3 offset)
        {
            if (!CameraFxSettings.Enabled) return;
            frameOffset += offset;
        }

        // Balanceo al caminar (183). Solo en primera persona: en RTS la
        // camara mira el mapa desde arriba con picado fijo, balancearla
        // ahi solo marea.
        // BUG REAL (pedido: "no quiero q vibre la pantalla al caminar"):
        // amp=0.035 con bobFrequency=9 rad/s hacia un rebote vertical en
        // Abs(sin) -- a esa frecuencia el "paso" se sentia como un
        // temblor constante, no una caminata. Se expone como campos
        // serializados (antes eran literales fijos en el codigo) y el
        // default baja a 0: sigue disponible para quien quiera un bob
        // sutil, pero no vibra por default.
        [SerializeField] float bobAmplitude = 0f;
        [SerializeField] float bobFrequency = 9f;
        internal bool walking;
        internal float bobPhase;
        public Vector3 BobOffset { get; internal set; }

        public void SetWalking(bool value) => walking = value;

        // Ronda 12 ("el tanque tambalea la camara"): la sacudida/inercia/balanceo se SUMABA a transform.position y el frame
        // siguiente el seguimiento (Lerp desde la posicion actual) partia de esa posicion ya movida. Como el Lerp solo
        // recupera una fraccion por frame, un empujon continuo se acumulaba ~1/k veces (con k=0,17, casi 6 veces el
        // offset pedido) y la camara oscilaba de un lado a otro. Ahora se guarda lo aplicado y el seguimiento lo quita
        // antes de interpolar: el offset es un adorno de UN frame, no parte de la posicion base.
        internal Vector3 offsetAplicado;

        // Vista RTS guardada al salir, para no perder el encuadre que el
        // jugador armo (paneo + zoom) cada vez que vuelve. Sin esto, cada
        // regreso a RTS recentraba en el poseido, tirando cualquier
        // observacion de otra zona del mapa.
        internal Vector3? savedRtsFocus;
        internal float savedRtsHeight = -1f;
        internal float savedRtsYaw = 0f;
        internal float savedRtsInclinacion = -1f;

        // WP10 (#101): mientras el operador esta en la radio de campana la vista tactica es obligatoria: ninguna ruta (Tab, posesion, roster, [Espacio])
        // puede sacar la camara de RTS. Lo prende y lo apaga MandoTactico; las pruebas lo leen.
        public static System.Func<bool> ProveedorDeRtsForzado;
        public static bool RtsForzado => ProveedorDeRtsForzado != null && ProveedorDeRtsForzado();

        public void ToggleMode(Vector3? rtsFallbackCenter = null) => SetMode(Mode == ControlMode.Fps ? ControlMode.Rts : ControlMode.Fps, rtsFallbackCenter);

        public Vector3 RtsFoco => rtsFocusPoint;

        // Mientras hay una transición en curso (BeginTransition), el resto
        // de los métodos Follow* no deben pisarla escribiendo la transform
        // de golpe cada frame; por eso todos arrancan chequeando esto.
        public bool IsTransitioning { get; internal set; }
        internal Coroutine transitionRoutine;

        [SerializeField] float normalFollowSpeed = 10f;

        internal float blendStartRealtime = -1f;
        internal float blendDurationActual = 1f;
        internal Vector3 blendStartPos;
        internal Quaternion blendStartRot;
        internal bool blendActive;

        internal static float SmoothStep01(float f) => f * f * (3f - 2f * f);

        // Pedido explicito: "quiero poder ver el soldado q manejo y sus
        // armas en su espalda" -- una camara en el ojo (FollowFps) nunca
        [SerializeField] float shoulderSideOffset = 1.0f;
        public const float RadioDeCamara = 0.28f;

        internal Transform yawObjetivo;
        internal float yawSuave, yawVel;
        public const float TiempoDeYawDeVehiculo = 0.16f;

        public Ray GetForwardRay() => new Ray(transform.position, transform.forward);

        public Camera Cam => cam;

        [SerializeField] float mapHalfExtent = 90f;
        [SerializeField] float panSmoothSpeed = 10f;
        internal Vector3 panTarget;
        internal bool panTargetInitialized;

        // #116: zona jugable del momento (la pone el director de la Operacion mientras se defiende la ciudad); null = todo el mapa.
        public static Rect? LimiteDePaneoRts;
        public Vector3 PanTargetActual => panTargetInitialized ? panTarget : rtsFocusPoint;
        public bool TieneVistaRtsGuardada => savedRtsFocus.HasValue && savedRtsHeight > 0f;

        // #124: sube (+) o baja (-) la camara RTS con aceleracion suave. eje en [-1,1]; devuelve la velocidad vertical actual (u/s).
        internal float velAlturaRts;
        public const float VelocidadAlturaRts = 45f, AceleracionAlturaRts = 140f;

        // Zoom ya hacia clamp, pero no decia nada al llegar al limite: el
        // jugador seguia girando la rueda sin entender por que no pasaba
        // nada mas. Expone si el ultimo Zoom se topo con un extremo.
        public bool ZoomAtLimit { get; internal set; }

        // Alturas a las que converge el zoom (para las pruebas).
        public float RtsTargetHeight => rtsTargetHeight < 0f ? rtsCurrentHeight : rtsTargetHeight;
        public const float VelocidadDeZoomAnimado = 14f;

        // Alturas de la vista RTS (para las pruebas y para mostrar el zoom).
        public float RtsHeight => rtsCurrentHeight;
        public Vector3 RtsFocus => rtsFocusPoint;
    }
}
