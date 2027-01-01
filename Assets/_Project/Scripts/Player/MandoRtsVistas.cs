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
    // Aros (posesion y vehiculo) y vista previa de la formacion.
    sealed class MandoRtsVistas : MandoRtsContexto
    {
        readonly MandoRtsSeleccion seleccion;
        internal MandoRtsVistas(IMandoRts mando, EstadoDelRts estado, MandoRtsSeleccion seleccionP) : base(mando, estado) { seleccion = seleccionP; }
        Soldier AliadoBajoElRombo(Vector2 pantalla) => seleccion.AliadoBajoElRombo(pantalla);

        static readonly Color ColorAroPosesion = new Color(1f, 0.92f, 0.3f);
        internal Soldier ActualizarResaltadoDePosesion()
        {
            Soldier objetivo = null; MotivoDelResalte = "sin mouse/rig/aim";
            var mouse = Mouse.current;
            if (mouse != null && Rig != null && Rig.Cam != null && Aim != null && (OrdenesMenu == null || !OrdenesMenu.Abierto) && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                var pos = mouse.position.ReadValue(); MotivoDelResalte = "sobre UI";
                var res = Aim.Evaluate(Rig.Cam.ScreenPointToRay(pos), null); MotivoDelResalte = "aim=" + res.Type + " pos=" + pos;
                if (res.Type == AimTargetType.Ally) objetivo = res.Soldier;
                else if (res.Type != AimTargetType.Vehicle) objetivo = AliadoBajoElRombo(pos);
                if (objetivo != null && (objetivo == Brain?.Current || objetivo.Health == null || !objetivo.Health.IsAlive || objetivo.Role == RoleType.Civilian)) objetivo = null;
            }
            AliadoApuntadoRts = objetivo;
            if (objetivo != aroDePosesionDe)
            {
                if (aroDePosesion != null) Destroy(aroDePosesion.gameObject);
                aroDePosesion = objetivo != null ? SelectionRingFx.Spawn(objetivo.transform, ColorAroPosesion, 1.15f) : null;
                aroDePosesionDe = objetivo;
            }
            return objetivo;
        }

        // Anillo de selección para el vehículo (mismo look que el de los
        // soldados, SelectionRingFx, solo que esto no pasa por
        // SelectionRingManager porque ese escucha SelectionChangedEvent,
        // que es pura selección de soldados).
        Vehicle ringedVehicle;
        SelectionRingFx vehicleSelectionRing;
        static readonly Color VehicleSelectionRingColor = new Color(0.3f, 0.75f, 0.95f);
        internal void UpdateVehicleSelectionRing()
        {
            if (Selection.SelectedVehicle == ringedVehicle) return;
            ringedVehicle = Selection.SelectedVehicle;
            if (vehicleSelectionRing != null) Destroy(vehicleSelectionRing.gameObject);
            // Radio bien más grande que el de un soldado: el anillo por
            // defecto (pensado para una cápsula chica) quedaba adentro de
            // la sombra del propio chasis del tanque -- invisible, tapado
            // por el mismo vehículo.
            vehicleSelectionRing = ringedVehicle != null ? SelectionRingFx.Spawn(ringedVehicle.transform, VehicleSelectionRingColor, 2.6f) : null;
        }

        // El jugador no veia donde iba a quedar cada soldado hasta DESPUES
        // de dar la orden, cuando ya no podia corregirla. Mientras se
        // mantiene el boton derecho apretado se dibujan los puestos
        // fantasma; se descartan al soltar (la orden real, que se emite en
        // wasPressedThisFrame, dibuja sus propios marcadores).
        readonly List<GameObject> formationGhosts = new List<GameObject>();

        internal void UpdateFormationPreview(Mouse mouse, Ray screenRay)
        {
            bool showing = mouse.rightButton.isPressed && !dragging
                && Selection.Selected.Count > 1 && Selection.SelectedVehicle == null;

            if (!showing)
            {
                if (formationGhosts.Count > 0) ClearFormationGhosts();
                // Item 218: la linea de ruta tiene que desaparecer en el
                // mismo instante que los fantasmas de destino, no un frame
                // despues -- si no, quedaba una linea vieja pegada en
                // pantalla apuntando a un destino que ya no se estaba
                // previsualizando.
                if (SP.Ai.PathPreview.Instance != null) SP.Ai.PathPreview.Instance.Hide();
                return;
            }

            var result = Aim.Evaluate(screenRay, null);
            if (result.Type != AimTargetType.Ground) { ClearFormationGhosts(); if (SP.Ai.PathPreview.Instance != null) SP.Ai.PathPreview.Instance.Hide(); return; }

            var spots = OrderService.FormationPoints(result.Point, Vector3.forward, Selection.Selected.Count, currentFormation);
            EnsureGhostCount(spots.Length);
            for (int i = 0; i < spots.Length; i++)
                formationGhosts[i].transform.position = new Vector3(spots[i].x, 0.06f, spots[i].z);

            // 218: vista previa de la ruta, no solo del destino. Antes el
            // jugador veia DONDE iban a terminar los fantasmas pero no
            // POR DONDE iba a ir la escuadra -- si habia un obstaculo en
            // el medio, se enteraba recien cuando los soldados chocaban
            // contra el. El origen es el centroide de la seleccion, que
            // es de donde parte la orden en conjunto.
            if (SP.Ai.PathPreview.Instance != null)
            {
                Vector3 centroide = Vector3.zero;
                int vivos = 0;
                foreach (var s in Selection.Selected)
                {
                    if (s == null || s.Health == null || !s.Health.IsAlive) continue;
                    centroide += s.transform.position;
                    vivos++;
                }
                if (vivos > 0) SP.Ai.PathPreview.Instance.Show(centroide / vivos, result.Point);
            }
        }

        void EnsureGhostCount(int count)
        {
            while (formationGhosts.Count < count)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                go.name = "FormationGhost";
                var col = go.GetComponent<Collider>();
                if (col != null) SP.Core.Decorado.SinColision(col);
                go.transform.localScale = new Vector3(0.9f, 0.03f, 0.9f);
                var rendGhost = go.GetComponent<MeshRenderer>();
                rendGhost.sharedMaterial = SP.Presentation.SafeMaterial.Create(new Color(0.35f, 0.85f, 0.35f));
                rendGhost.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                formationGhosts.Add(go);
            }
            while (formationGhosts.Count > count)
            {
                var last = formationGhosts[formationGhosts.Count - 1];
                formationGhosts.RemoveAt(formationGhosts.Count - 1);
                if (last != null) Destroy(last);
            }
        }

        void ClearFormationGhosts()
        {
            foreach (var g in formationGhosts) if (g != null) Destroy(g);
            formationGhosts.Clear();
        }
    }
}
