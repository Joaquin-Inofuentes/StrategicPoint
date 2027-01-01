using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using SP.CameraSystem;
using SP.Presentation;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Interaction;
using SP.Vehicles;
using SP.UI;
using SP.Core;

namespace SP.Player
{
    // PlayerInputDriver (parte): detector central de IInteractable.
    //
    // Archivo NUEVO y aditivo: no reemplaza nada de PlayerInputDriver.Radial.cs,
    // solo agrega un paso previo que ResolverGestoDeQ consulta en el TAP de [Q]
    // (ver el cambio quirurgico de dos lineas en ese archivo). Si hay un
    // IInteractable valido en la mira o pegado al jugador, un TAP de [Q] lo
    // dispara; si no hay ninguno, [Q] sigue comportandose exactamente igual que
    // antes (ciclar aliado / abrir el radial de ordenes).
    //
    // A la fecha ningun objeto del proyecto implementa IInteractable todavia
    // (ver comentario en IInteractable.cs), asi que este detector hoy nunca
    // encuentra nada y el TAP de [Q] cae siempre al comportamiento previo: queda
    // listo para el proximo interactuable que se agregue.
    public partial class PlayerInputDriver
    {
        // Las partes de a pie (MandoAPie*): disparo, granada, mira, habilidad de clase y revivir.
        MandoAPiePartes partesDeAPie;
        MandoAPiePartes PartesDeAPie => partesDeAPie ?? (partesDeAPie = new MandoAPiePartes(new AdaptadorDeAPie(this)));

        // Lo unico que las partes de a pie ven del mando.
        sealed class AdaptadorDeAPie : IMandoAPie
        {
            readonly PlayerInputDriver d;
            internal AdaptadorDeAPie(PlayerInputDriver mando) { d = mando; }

            public PlayerBrain Brain => d.Brain;
            public CameraRig Rig => d.Rig;
            public AimTargeting Aim => d.Aim;
            public SelectionController Selection => d.Selection;
            public List<Soldier> Squad => d.Squad;
            public AimUI AimUiRef => d.AimUiRef;
            public MenuDeOrdenes OrdenesMenu => d.OrdenesMenu;
            public UI.ModeToastView ModeToast => d.ModeToast;
            public WeaponStatusView WeaponStatus => d.WeaponStatus;
            public PlayerHealthView PlayerHealth => d.PlayerHealth;
            public Vehicle Vehicle => d.Vehicle;
            public float interactRadius => d.interactRadius;
            public bool AtajosDeTecladoHeredados => d.AtajosDeTecladoHeredados;
            public bool TorretaFijaActiva => d.TorretaFijaActiva;
            public bool ReviviendoActivo => d.ReviviendoActivo;
            public bool DemolicionEnCurso => d.DemolicionEnCurso;
            public bool eToque => d.eToque;
            public VehicleSeatRole? currentSeat => d.currentSeat;
            public float apuntadoVisual { get => d.apuntadoVisual; set => d.apuntadoVisual = value; }
            public MiraOptica Mira { get => d.Mira; set => d.Mira = value; }
            public string MiraInteractivaActual { get => d.MiraInteractivaActual; set => d.MiraInteractivaActual = value; }
            public int GranadasLanzadasPorElJugador { get => d.GranadasLanzadasPorElJugador; set => d.GranadasLanzadasPorElJugador = value; }

            public void SetInstructionText(string texto) => d.SetInstructionText(texto);
            public void RejectOrder(string reason) => d.RejectOrder(reason);
            public bool TryPossess(Soldier s) => d.TryPossess(s);
            public void TickReordenarEscuadra(Keyboard kb) => d.TickReordenarEscuadra(kb);
            public void TickArsenal(Keyboard kb) => d.TickArsenal(kb);
            public void EquipSlot(int slot) => d.EquipSlot(slot);
            public void CycleWeapon(int direction) => d.CycleWeapon(direction);
            public IEnumerable<Soldier> SoloBrainCurrente() => d.SoloBrainCurrente();
            public bool TryResolverCobertura(AimResult r, out Vector3 punto, out Collider dueno) => d.TryResolverCobertura(r, out punto, out dueno);
            public bool IssueCoverOrderT(Vector3 punto, Collider dueno) => d.IssueCoverOrderT(punto, dueno);
            public void IssueGroundOrderT(Vector3 punto, bool shiftHeld) => d.IssueGroundOrderT(punto, shiftHeld);
            public void GOrderOnVehicle(Vehicle vehicle) => d.GOrderOnVehicle(vehicle);
            public Vehicle FindTheVehicle() => d.FindTheVehicle();
            public Soldier FindNextSquadmateToBoard(Vehicle vehicle) => d.FindNextSquadmateToBoard(vehicle);
            public void DismountAll(Vehicle vehicle) => d.DismountAll(vehicle);
            public void ActualizarPrecisionAlApuntar() => d.ActualizarPrecisionAlApuntar();
            public bool TryIssueVehicleMoveOrder(Vector3 point, Vehicle vehicle = null) => d.TryIssueVehicleMoveOrder(point, vehicle);
            public bool BloqueaAtajo(string pista) => d.BloqueaAtajo(pista);
            public void SalirDeTorreta() => d.SalirDeTorreta();
            public bool UsarTorreta(TorretaFija t) => d.UsarTorreta(t);
            public WeaponPickup FindNearestPickup(Vector3 from) => d.FindNearestPickup(from);
            public void EnterVehicle(Vehicle vehicle) => d.EnterVehicle(vehicle);
            public string PromptDeInteraccion() => d.PromptDeInteraccion();
            public string SufijoDelRadial(bool seMuestra) => d.SufijoDelRadial(seMuestra);
            public string BuildFpsInstruction(AimResult result) => d.BuildFpsInstruction(result);
        }

        // Reusa el mismo radio que ya usan pickups/vehiculo/torreta (interactRadius,
        // ver el campo en PlayerInputDriver.cs): un IInteractable pegado al jugador
        // se detecta al mismo alcance que el resto de las interacciones por [E],
        // en vez de inventar otra distancia que hay que sincronizar aparte.
        // Busca primero en lo que se esta apuntando (raycast de mira), y si no
        // hay nada ahi, en lo mas cercano dentro de interactRadius.

        public IInteractable ObjetivoInteractuable() => PartesDeAvisos.Toque.ObjetivoInteractuable();
        public string PromptDeInteraccion() => PartesDeAvisos.Toque.PromptDeInteraccion();

        // DOBLE toque de [Q] (dos toques seguidos, el segundo a menos de 1 s del primero, sin elegir nada en el radial):
        // TODA la escuadra te sigue, si o si. Un toque solo NO hace nada (antes seguian con un toque y salia sin querer).
        // Pedido explicito; reemplaza la accion contextual de la ronda 12 (atacar al apuntado, curar, seguir a un aliado,
        // subir al tanque), que sigue disponible manteniendo [Q] en el radial. Unica excepcion: si apuntas a un aliado
        // CAIDO y hay medico, UN toque lo reanima (es lo que promete el cartel "[Q] REVIVIR").
        // Devuelve en UltimaAccionRapida lo que hizo (para la suite y el tutorial).
        public string UltimaAccionRapida { get; private set; }

        // Tiempo maximo entre los dos toques.
        public const float VentanaDobleToque = 1f;


        // Q tocada: orden CONTEXTUAL segun lo que se apunta (ver PlayerInputDriver.Contextual.cs). Antes un toque solo no hacia
        // nada y hacia falta el doble toque; el doble toque sigue sirviendo (en terreno ya es seguir).
        // Bug #096: "margen de 1 segundo para que Q ataque al enemigo que recien apuntaste". La mira salta de un enemigo al
        // terreno en cuanto el cursor se corre un poco; sin esto, un Q tardio mandaba a SEGUIR en vez de atacar. Se recuerda el
        // ultimo enemigo bajo la mira y vale un toque simple de Q sobre terreno/obstaculo durante MargenDeQ segundos.
        public const float MargenDeQ = 1f;
        public Soldier UltimoEnemigoApuntado => PartesDeAvisos.Toque.UltimoEnemigoApuntado;

        void RecordarEnemigoApuntado(AimResult r) => PartesDeAvisos.Toque.RecordarEnemigoApuntado(r);
        public void RecordarEnemigoApuntadoHace(Soldier s, float haceSegundos) => PartesDeAvisos.Toque.RecordarEnemigoApuntadoHace(s, haceSegundos);
        AimResult ConMargenDeQ(AimResult aim, bool consumir) => PartesDeAvisos.Toque.ConMargenDeQ(aim, consumir);
        void AccionRapidaDeQ() => PartesDeAvisos.Toque.AccionRapidaDeQ();
        public bool TryInteractuarConMira() => PartesDeAvisos.Toque.TryInteractuarConMira();

        // Ronda 13 (punto 10): apuntar (click derecho) hace al arma MUCHO mas precisa. El arma lee esto en su dispersion,
        // el crecimiento por tiro y la recuperacion; la respiracion de la mira tambien baja a la mitad.
        void ActualizarPrecisionAlApuntar()
        {
            if (Rig == null || Brain == null || Brain.Current == null || Brain.Current.Weapon == null) return;
            bool ads = Rig.EstaConZoom && !TorretaFijaActiva;
            Brain.Current.Weapon.SetApuntado(ads ? Rig.AdsBlendSuave : 0f);
        }
    }
}
