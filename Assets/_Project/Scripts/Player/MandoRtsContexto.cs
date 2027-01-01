using System;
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
using SP.UI;
using SP.Vehicles;
using SP.Presentation;
using SP.Interaction;

namespace SP.Player
{
    // Lo unico del mando que usan las partes de la vista tactica. Lo implementa un adaptador anidado en PlayerInputDriver.Rts.cs.
    interface IMandoRts
    {
        CameraRig Rig { get; }
        PlayerBrain Brain { get; }
        List<Soldier> Squad { get; }
        SelectionController Selection { get; }
        AimTargeting Aim { get; }
        MenuDeOrdenes OrdenesMenu { get; }
        ModeToastView ModeToast { get; }
        MinimapFollow MinimapRef { get; }
        Image SelectionBox { get; }
        GroupCardsView GroupCards { get; }
        FormationKind currentFormation { get; set; }
        AimResult ultimoResultadoDeMira { get; set; }
        bool dragging { get; set; }
        Vector2 dragStart { get; set; }
        bool rightPressStartedOverUi { get; set; }
        int ultimaSeleccion { get; set; }
        bool orbitandoRts { get; set; }
        int framesOrbitando { get; set; }
        int devolverCursorFrames { get; set; }
        Vector2 cursorAntesDeOrbitar { get; set; }
        float dragThresholdPixels { get; }
        float sensibilidadOrbitaRts { get; }
        Soldier AliadoApuntadoRts { get; set; }
        string MotivoDelResalte { get; set; }
        bool AtajosDeTecladoHeredados { get; }

        void RejectOrder(string reason);
        bool TryPossess(Soldier s);
        void PanearRts(Vector3 direccion, bool rapido, float dt);
        void SetInstructionText(string texto);
        void UpdateAimRing(AimResult result);
        void TickGestoMoverAliado(Keyboard kb, AimResult aim, Ray rayo);
        void UpdateVehicleMountIndicatorRts(AimResult result);
        void ActualizarCursorRts(AimResult r);
        bool PunteroSobreUiInteractiva(Vector2 pantalla);
        void UpdateCoverPreviewRts(Keyboard kb, Ray screenRay);
        IOrdenableAAliados OrdenableBajoRayoRts(Ray ray);
        bool NecesitaCuracion(Soldier s);
        bool TryResolverCobertura(AimResult r, out Vector3 punto, out Collider dueno);
        bool DemolerDesdeRts(AimResult r);
        bool EnviarAInteractuarDesdeRts(IOrdenableAAliados o);
        bool EnviarACurarDesdeRts(Soldier herido);
        int IssueCoverOrderForSelection(IReadOnlyList<Soldier> seleccion, Vector3 puntoApuntado, Transform obstaculo);
        Coroutine StartCoroutine(IEnumerator rutina);
        IEnumerator EsperarYMontarTorreta(Soldier s, TorretaFija t);
        void Avisar(string texto);
        bool TryIssueVehicleMoveOrder(Vector3 punto, Vehicle vehiculo);
        int MontarDesdeRts(AimResult result);
        void EnterVehicleViewFromRts(Vehicle vehicle);
        bool SeleccionarSoldadoDeEscuadra(int indice, bool sumar);
    }

    // Lo que la vista tactica comparte con el resto del mando.
    sealed class EstadoDelRts
    {
        internal  SelectionRingFx aroDePosesion; internal  Soldier aroDePosesionDe;
        internal  int lastRecalledGroup = -1;
        internal  float lastRecallTime = -99f;
    }

    // Base de las partes: los mismos nombres que tenian dentro de PlayerInputDriver, para mover sin reescribir.
    abstract class MandoRtsContexto
    {
        protected const float rtsZoomSpeed = PlayerInputDriver.rtsZoomSpeed;
        protected const float RadioCoberturaPiso = PlayerInputDriver.RadioCoberturaPiso;
        protected const float GroupDoubleTapSeconds = PlayerInputDriver.GroupDoubleTapSeconds;
        protected const float VentanaDeDobleClic = PlayerInputDriver.VentanaDeDobleClic;
        protected const float RadioDeRomboPx = PlayerInputDriver.RadioDeRomboPx;
        protected static bool AlturaRtsPruebaE => PlayerInputDriver.AlturaRtsPruebaE;
        protected static bool AlturaRtsPruebaQ => PlayerInputDriver.AlturaRtsPruebaQ;
        protected static void Destroy(UnityEngine.Object o) => UnityEngine.Object.Destroy(o);

        private protected readonly IMandoRts m;
        private protected readonly EstadoDelRts e;
        private protected MandoRtsContexto(IMandoRts mando, EstadoDelRts estado) { m = mando; e = estado; }

        private protected ref SelectionRingFx aroDePosesion => ref e.aroDePosesion;
        private protected ref Soldier aroDePosesionDe => ref e.aroDePosesionDe;
        private protected ref int lastRecalledGroup => ref e.lastRecalledGroup;
        private protected ref float lastRecallTime => ref e.lastRecallTime;

        protected CameraRig Rig => m.Rig;
        protected PlayerBrain Brain => m.Brain;
        protected List<Soldier> Squad => m.Squad;
        protected SelectionController Selection => m.Selection;
        protected AimTargeting Aim => m.Aim;
        protected MenuDeOrdenes OrdenesMenu => m.OrdenesMenu;
        protected ModeToastView ModeToast => m.ModeToast;
        protected MinimapFollow MinimapRef => m.MinimapRef;
        protected Image SelectionBox => m.SelectionBox;
        protected GroupCardsView GroupCards => m.GroupCards;
        protected FormationKind currentFormation { get => m.currentFormation; set => m.currentFormation = value; }
        protected AimResult ultimoResultadoDeMira { get => m.ultimoResultadoDeMira; set => m.ultimoResultadoDeMira = value; }
        protected bool dragging { get => m.dragging; set => m.dragging = value; }
        protected Vector2 dragStart { get => m.dragStart; set => m.dragStart = value; }
        protected bool rightPressStartedOverUi { get => m.rightPressStartedOverUi; set => m.rightPressStartedOverUi = value; }
        protected int ultimaSeleccion { get => m.ultimaSeleccion; set => m.ultimaSeleccion = value; }
        protected bool orbitandoRts { get => m.orbitandoRts; set => m.orbitandoRts = value; }
        protected int framesOrbitando { get => m.framesOrbitando; set => m.framesOrbitando = value; }
        protected int devolverCursorFrames { get => m.devolverCursorFrames; set => m.devolverCursorFrames = value; }
        protected Vector2 cursorAntesDeOrbitar { get => m.cursorAntesDeOrbitar; set => m.cursorAntesDeOrbitar = value; }
        protected float dragThresholdPixels => m.dragThresholdPixels;
        protected float sensibilidadOrbitaRts => m.sensibilidadOrbitaRts;
        protected Soldier AliadoApuntadoRts { get => m.AliadoApuntadoRts; set => m.AliadoApuntadoRts = value; }
        protected string MotivoDelResalte { get => m.MotivoDelResalte; set => m.MotivoDelResalte = value; }
        protected bool AtajosDeTecladoHeredados => m.AtajosDeTecladoHeredados;

        protected void RejectOrder(string reason) => m.RejectOrder(reason);
        protected bool TryPossess(Soldier s) => m.TryPossess(s);
        protected void PanearRts(Vector3 direccion, bool rapido, float dt) => m.PanearRts(direccion, rapido, dt);
        protected void SetInstructionText(string texto) => m.SetInstructionText(texto);
        protected void UpdateAimRing(AimResult result) => m.UpdateAimRing(result);
        protected void TickGestoMoverAliado(Keyboard kb, AimResult aim, Ray rayo) => m.TickGestoMoverAliado(kb, aim, rayo);
        protected void UpdateVehicleMountIndicatorRts(AimResult result) => m.UpdateVehicleMountIndicatorRts(result);
        protected void ActualizarCursorRts(AimResult r) => m.ActualizarCursorRts(r);
        protected bool PunteroSobreUiInteractiva(Vector2 pantalla) => m.PunteroSobreUiInteractiva(pantalla);
        protected void UpdateCoverPreviewRts(Keyboard kb, Ray screenRay) => m.UpdateCoverPreviewRts(kb, screenRay);
        protected IOrdenableAAliados OrdenableBajoRayoRts(Ray ray) => m.OrdenableBajoRayoRts(ray);
        protected bool NecesitaCuracion(Soldier s) => m.NecesitaCuracion(s);
        protected bool TryResolverCobertura(AimResult r, out Vector3 punto, out Collider dueno) => m.TryResolverCobertura(r, out punto, out dueno);
        protected bool DemolerDesdeRts(AimResult r) => m.DemolerDesdeRts(r);
        protected bool EnviarAInteractuarDesdeRts(IOrdenableAAliados o) => m.EnviarAInteractuarDesdeRts(o);
        protected bool EnviarACurarDesdeRts(Soldier herido) => m.EnviarACurarDesdeRts(herido);
        protected int IssueCoverOrderForSelection(IReadOnlyList<Soldier> seleccion, Vector3 puntoApuntado, Transform obstaculo) => m.IssueCoverOrderForSelection(seleccion, puntoApuntado, obstaculo);
        protected Coroutine StartCoroutine(IEnumerator rutina) => m.StartCoroutine(rutina);
        protected IEnumerator EsperarYMontarTorreta(Soldier s, TorretaFija t) => m.EsperarYMontarTorreta(s, t);
        protected void Avisar(string texto) => m.Avisar(texto);
        protected bool TryIssueVehicleMoveOrder(Vector3 punto, Vehicle vehiculo) => m.TryIssueVehicleMoveOrder(punto, vehiculo);
        protected int MontarDesdeRts(AimResult result) => m.MontarDesdeRts(result);
        protected void EnterVehicleViewFromRts(Vehicle vehicle) => m.EnterVehicleViewFromRts(vehicle);
        protected bool SeleccionarSoldadoDeEscuadra(int indice, bool sumar) => m.SeleccionarSoldadoDeEscuadra(indice, sumar);
    }
}
