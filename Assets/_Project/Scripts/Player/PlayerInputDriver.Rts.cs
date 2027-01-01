using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.Interaction;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;

namespace SP.Player
{
    // PlayerInputDriver (parte): vista RTS (seleccion, ordenes, camara, grupos de control).
    // La logica vive en las clases MandoRts*; aca quedan los datos publicos, las delegaciones y el adaptador.
    public partial class PlayerInputDriver
    {
        // -----------------------------------------------------------
        // RTS
        // -----------------------------------------------------------
        void UpdateRts(Keyboard kb, Mouse mouse)
        {
            // El balanceo es solo de caminar en primera persona: sin
            // apagarlo aca seguiria oscilando la camara en RTS y dentro
            // del vehiculo, donde no hay pisadas que representar.
            Rig.SetWalking(false);
            Rig.SetZoomed(false); // el zoom de mirilla es solo a pie
            if (WeaponStatus != null) WeaponStatus.gameObject.SetActive(false);
            if (VehicleStatus != null) VehicleStatus.gameObject.SetActive(false);
            if (TurretAim != null) TurretAim.SetVisible(false);
            if (weaponViewmodel != null) weaponViewmodel.SetActive(false);
            if (AimUiRef != null) AimUiRef.SetVisible(false);
            if (PlayerHealth != null) PlayerHealth.gameObject.SetActive(false); MirillaView.Instancia?.Ocultar();
            if (SelectionCount != null) SelectionCount.SetModeVisible(true);
            HideFpsOnlyIndicators();
            if (bodyHiddenFor != null) { bodyHiddenFor.SetBodyVisible(true); bodyHiddenFor.Motor.SetCrouching(false); bodyHiddenFor = null; }
            UpdateVehicleSelectionRing();

            PartesDelRts.Cuadro.Actualizar(kb, mouse);
        }

        MandoRtsPartes partesDelRts;
        MandoRtsPartes PartesDelRts => partesDelRts ?? (partesDelRts = new MandoRtsPartes(new AdaptadorDelRts(this)));

        // ---- [Q] poseer en RTS: aro de resalte sobre el aliado apuntado
        SelectionRingFx aroDePosesion { get => PartesDelRts.Estado.aroDePosesion; set => PartesDelRts.Estado.aroDePosesion = value; }
        Soldier aroDePosesionDe { set => PartesDelRts.Estado.aroDePosesionDe = value; }
        public Soldier AliadoApuntadoRts { get; private set; }
        public string MotivoDelResalte { get; private set; } = "";

        void UpdateVehicleSelectionRing() => PartesDelRts.Vistas.UpdateVehicleSelectionRing();

        public void AvisarRechazo(string reason) => RejectOrder(reason);

        void RejectOrder(string reason)
        {
            if (ModeToast != null && reason != null) ModeToast.Show(reason, 1.2f);   // null: rechazo sin texto (solo sonido)
            OrderService.PlayRejectSound();
            GameLog.Line($"Orden rechazada: {reason}");
        }

        internal const float GroupDoubleTapSeconds = 0.4f;
        int lastRecalledGroup { get => PartesDelRts.Estado.lastRecalledGroup; set => PartesDelRts.Estado.lastRecalledGroup = value; }
        float lastRecallTime { get => PartesDelRts.Estado.lastRecallTime; set => PartesDelRts.Estado.lastRecallTime = value; }

        // Bug #323 ("si hago doble click en un soldado me entre a el para FPS"): un segundo clic sobre el MISMO aliado dentro de la ventana lo posee.
        public const float VentanaDeDobleClic = 0.4f;
        public bool ClicSobreAliado(Soldier s, bool shift) => PartesDelRts.Seleccion.ClicSobreAliado(s, shift);

        // #115: aliado cuyo rombo (sobre la cabeza) cae a menos de RadioDeRomboPx del cursor. Publico para los checks.
        public const float RadioDeRomboPx = 30f;
        public Soldier AliadoBajoElRombo(Vector2 pantalla) => PartesDelRts.Seleccion.AliadoBajoElRombo(pantalla);

        // Lo unico que las partes de la vista tactica ven del mando.
        sealed class AdaptadorDelRts : IMandoRts
        {
            readonly PlayerInputDriver d;
            internal AdaptadorDelRts(PlayerInputDriver mando) { d = mando; }

            public CameraRig Rig => d.Rig;
            public PlayerBrain Brain => d.Brain;
            public List<Soldier> Squad => d.Squad;
            public SelectionController Selection => d.Selection;
            public AimTargeting Aim => d.Aim;
            public MenuDeOrdenes OrdenesMenu => d.OrdenesMenu;
            public ModeToastView ModeToast => d.ModeToast;
            public MinimapFollow MinimapRef => d.MinimapRef;
            public Image SelectionBox => d.SelectionBox;
            public GroupCardsView GroupCards => d.GroupCards;
            public FormationKind currentFormation { get => d.currentFormation; set => d.currentFormation = value; }
            public AimResult ultimoResultadoDeMira { get => d.ultimoResultadoDeMira; set => d.ultimoResultadoDeMira = value; }
            public bool dragging { get => d.dragging; set => d.dragging = value; }
            public Vector2 dragStart { get => d.dragStart; set => d.dragStart = value; }
            public bool rightPressStartedOverUi { get => d.rightPressStartedOverUi; set => d.rightPressStartedOverUi = value; }
            public int ultimaSeleccion { get => d.ultimaSeleccion; set => d.ultimaSeleccion = value; }
            public bool orbitandoRts { get => d.orbitandoRts; set => d.orbitandoRts = value; }
            public int framesOrbitando { get => d.framesOrbitando; set => d.framesOrbitando = value; }
            public int devolverCursorFrames { get => d.devolverCursorFrames; set => d.devolverCursorFrames = value; }
            public Vector2 cursorAntesDeOrbitar { get => d.cursorAntesDeOrbitar; set => d.cursorAntesDeOrbitar = value; }
            public float dragThresholdPixels => d.dragThresholdPixels;
            public float sensibilidadOrbitaRts => d.sensibilidadOrbitaRts;
            public Soldier AliadoApuntadoRts { get => d.AliadoApuntadoRts; set => d.AliadoApuntadoRts = value; }
            public string MotivoDelResalte { get => d.MotivoDelResalte; set => d.MotivoDelResalte = value; }
            public bool AtajosDeTecladoHeredados => d.AtajosDeTecladoHeredados;

            public void RejectOrder(string reason) => d.RejectOrder(reason);
            public bool TryPossess(Soldier s) => d.TryPossess(s);
            public void PanearRts(Vector3 direccion, bool rapido, float dt) => d.PanearRts(direccion, rapido, dt);
            public void SetInstructionText(string texto) => d.SetInstructionText(texto);
            public void UpdateAimRing(AimResult result) => d.UpdateAimRing(result);
            public void TickGestoMoverAliado(Keyboard kb, AimResult aim, Ray rayo) => d.TickGestoMoverAliado(kb, aim, rayo);
            public void UpdateVehicleMountIndicatorRts(AimResult result) => d.UpdateVehicleMountIndicatorRts(result);
            public void ActualizarCursorRts(AimResult r) => d.ActualizarCursorRts(r);
            public bool PunteroSobreUiInteractiva(Vector2 pantalla) => d.PunteroSobreUiInteractiva(pantalla);
            public void UpdateCoverPreviewRts(Keyboard kb, Ray screenRay) => d.UpdateCoverPreviewRts(kb, screenRay);
            public IOrdenableAAliados OrdenableBajoRayoRts(Ray ray) => d.OrdenableBajoRayoRts(ray);
            public bool NecesitaCuracion(Soldier s) => d.NecesitaCuracion(s);
            public bool TryResolverCobertura(AimResult r, out Vector3 punto, out Collider dueno) => d.TryResolverCobertura(r, out punto, out dueno);
            public bool DemolerDesdeRts(AimResult r) => d.DemolerDesdeRts(r);
            public bool EnviarAInteractuarDesdeRts(IOrdenableAAliados o) => d.EnviarAInteractuarDesdeRts(o);
            public bool EnviarACurarDesdeRts(Soldier herido) => d.EnviarACurarDesdeRts(herido);
            public int IssueCoverOrderForSelection(IReadOnlyList<Soldier> seleccion, Vector3 puntoApuntado, Transform obstaculo) => d.IssueCoverOrderForSelection(seleccion, puntoApuntado, obstaculo);
            public Coroutine StartCoroutine(IEnumerator rutina) => d.StartCoroutine(rutina);
            public IEnumerator EsperarYMontarTorreta(Soldier s, TorretaFija t) => d.EsperarYMontarTorreta(s, t);
            public void Avisar(string texto) => d.Avisar(texto);
            public bool TryIssueVehicleMoveOrder(Vector3 punto, Vehicle vehiculo) => d.TryIssueVehicleMoveOrder(punto, vehiculo);
            public int MontarDesdeRts(AimResult result) => d.MontarDesdeRts(result);
            public void EnterVehicleViewFromRts(Vehicle vehicle) => d.EnterVehicleViewFromRts(vehicle);
            public bool SeleccionarSoldadoDeEscuadra(int indice, bool sumar) => d.SeleccionarSoldadoDeEscuadra(indice, sumar);
        }
    }
}
