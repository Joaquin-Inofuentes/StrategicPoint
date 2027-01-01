using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
    // Lo unico del mando que usan las partes de a pie. Lo implementa un adaptador anidado en PlayerInputDriver.Interaccion.cs.
    interface IMandoAPie
    {
        PlayerBrain Brain { get; }
        CameraRig Rig { get; }
        AimTargeting Aim { get; }
        SelectionController Selection { get; }
        List<Soldier> Squad { get; }
        AimUI AimUiRef { get; }
        MenuDeOrdenes OrdenesMenu { get; }
        UI.ModeToastView ModeToast { get; }
        WeaponStatusView WeaponStatus { get; }
        PlayerHealthView PlayerHealth { get; }
        Vehicle Vehicle { get; }
        float interactRadius { get; }
        bool AtajosDeTecladoHeredados { get; }
        bool TorretaFijaActiva { get; }
        bool ReviviendoActivo { get; }
        bool DemolicionEnCurso { get; }
        bool eToque { get; }
        VehicleSeatRole? currentSeat { get; }
        float apuntadoVisual { get; set; }
        MiraOptica Mira { get; set; }
        string MiraInteractivaActual { get; set; }
        int GranadasLanzadasPorElJugador { get; set; }

        void SetInstructionText(string texto);
        void RejectOrder(string reason);
        bool TryPossess(Soldier s);
        void TickReordenarEscuadra(Keyboard kb);
        void TickArsenal(Keyboard kb);
        void EquipSlot(int slot);
        void CycleWeapon(int direction);
        IEnumerable<Soldier> SoloBrainCurrente();
        bool TryResolverCobertura(AimResult r, out Vector3 punto, out Collider dueno);
        bool IssueCoverOrderT(Vector3 punto, Collider dueno);
        void IssueGroundOrderT(Vector3 punto, bool shiftHeld);
        void GOrderOnVehicle(Vehicle vehicle);
        Vehicle FindTheVehicle();
        Soldier FindNextSquadmateToBoard(Vehicle vehicle);
        void DismountAll(Vehicle vehicle);
        void ActualizarPrecisionAlApuntar();
        bool TryIssueVehicleMoveOrder(Vector3 point, Vehicle vehicle = null);
        bool BloqueaAtajo(string pista);
        void SalirDeTorreta();
        bool UsarTorreta(TorretaFija t);
        WeaponPickup FindNearestPickup(Vector3 from);
        void EnterVehicle(Vehicle vehicle);
        string PromptDeInteraccion();
        string SufijoDelRadial(bool seMuestra);
        string BuildFpsInstruction(AimResult result);
    }

    // Base de las partes: los mismos nombres que tenian dentro de PlayerInputDriver, para mover sin reescribir.
    abstract class MandoAPieContexto
    {
        protected const float MemoriaDeDisparo = PlayerInputDriver.MemoriaDeDisparo;
        protected const float TiempoDeRevivir = PlayerInputDriver.TiempoDeRevivir;
        protected const float RetardoDeBloqueoAlRevivir = PlayerInputDriver.RetardoDeBloqueoAlRevivir;
        protected const float TiempoDeReanimarMedico = PlayerInputDriver.TiempoDeReanimarMedico;
        protected const float CuracionMedicoPorSegundo = PlayerInputDriver.CuracionMedicoPorSegundo;
        protected const float TiempoDeEnfoqueMax = PlayerInputDriver.TiempoDeEnfoqueMax;
        protected const float SostenerParaEspecial = PlayerInputDriver.SostenerParaEspecial;
        protected static bool SoloEscuadraParaRevivir => PlayerInputDriver.SoloEscuadraParaRevivir;
        protected static bool Herido(Soldier s) => PlayerInputDriver.Herido(s);
        protected static void DestroyImmediate(UnityEngine.Object o) => UnityEngine.Object.DestroyImmediate(o);

        private protected readonly IMandoAPie m;
        private protected MandoAPieContexto(IMandoAPie mando) { m = mando; }

        protected PlayerBrain Brain => m.Brain;
        protected CameraRig Rig => m.Rig;
        protected AimTargeting Aim => m.Aim;
        protected SelectionController Selection => m.Selection;
        protected List<Soldier> Squad => m.Squad;
        protected AimUI AimUiRef => m.AimUiRef;
        protected MenuDeOrdenes OrdenesMenu => m.OrdenesMenu;
        protected UI.ModeToastView ModeToast => m.ModeToast;
        protected WeaponStatusView WeaponStatus => m.WeaponStatus;
        protected PlayerHealthView PlayerHealth => m.PlayerHealth;
        protected Vehicle Vehicle => m.Vehicle;
        protected float interactRadius => m.interactRadius;
        protected bool AtajosDeTecladoHeredados => m.AtajosDeTecladoHeredados;
        protected bool TorretaFijaActiva => m.TorretaFijaActiva;
        protected bool ReviviendoActivo => m.ReviviendoActivo;
        protected bool DemolicionEnCurso => m.DemolicionEnCurso;
        protected bool eToque => m.eToque;
        protected VehicleSeatRole? currentSeat => m.currentSeat;
        protected float apuntadoVisual { get => m.apuntadoVisual; set => m.apuntadoVisual = value; }
        protected MiraOptica Mira { get => m.Mira; set => m.Mira = value; }
        protected string MiraInteractivaActual { get => m.MiraInteractivaActual; set => m.MiraInteractivaActual = value; }
        protected int GranadasLanzadasPorElJugador { get => m.GranadasLanzadasPorElJugador; set => m.GranadasLanzadasPorElJugador = value; }

        protected void SetInstructionText(string texto) => m.SetInstructionText(texto);
        protected void RejectOrder(string reason) => m.RejectOrder(reason);
        protected bool TryPossess(Soldier s) => m.TryPossess(s);
        protected void TickReordenarEscuadra(Keyboard kb) => m.TickReordenarEscuadra(kb);
        protected void TickArsenal(Keyboard kb) => m.TickArsenal(kb);
        protected void EquipSlot(int slot) => m.EquipSlot(slot);
        protected void CycleWeapon(int direction) => m.CycleWeapon(direction);
        protected IEnumerable<Soldier> SoloBrainCurrente() => m.SoloBrainCurrente();
        protected bool TryResolverCobertura(AimResult r, out Vector3 punto, out Collider dueno) => m.TryResolverCobertura(r, out punto, out dueno);
        protected bool IssueCoverOrderT(Vector3 punto, Collider dueno) => m.IssueCoverOrderT(punto, dueno);
        protected void IssueGroundOrderT(Vector3 punto, bool shiftHeld) => m.IssueGroundOrderT(punto, shiftHeld);
        protected void GOrderOnVehicle(Vehicle vehicle) => m.GOrderOnVehicle(vehicle);
        protected Vehicle FindTheVehicle() => m.FindTheVehicle();
        protected Soldier FindNextSquadmateToBoard(Vehicle vehicle) => m.FindNextSquadmateToBoard(vehicle);
        protected void DismountAll(Vehicle vehicle) => m.DismountAll(vehicle);
        protected void ActualizarPrecisionAlApuntar() => m.ActualizarPrecisionAlApuntar();
        protected bool TryIssueVehicleMoveOrder(Vector3 point, Vehicle vehicle = null) => m.TryIssueVehicleMoveOrder(point, vehicle);
        protected bool BloqueaAtajo(string pista) => m.BloqueaAtajo(pista);
        protected void SalirDeTorreta() => m.SalirDeTorreta();
        protected bool UsarTorreta(TorretaFija t) => m.UsarTorreta(t);
        protected WeaponPickup FindNearestPickup(Vector3 from) => m.FindNearestPickup(from);
        protected void EnterVehicle(Vehicle vehicle) => m.EnterVehicle(vehicle);
        protected string PromptDeInteraccion() => m.PromptDeInteraccion();
        protected string SufijoDelRadial(bool seMuestra) => m.SufijoDelRadial(seMuestra);
        protected string BuildFpsInstruction(AimResult result) => m.BuildFpsInstruction(result);
    }
}
