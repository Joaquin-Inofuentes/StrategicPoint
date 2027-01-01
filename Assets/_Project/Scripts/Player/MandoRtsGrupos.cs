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
    // Grupos de control.
    sealed class MandoRtsGrupos : MandoRtsContexto
    {
        internal MandoRtsGrupos(IMandoRts mando, EstadoDelRts estado) : base(mando, estado) { }

        // Se guardan IDS y no referencias a Soldier: si un miembro del
        // grupo cae, su id simplemente no resuelve al recuperarlo, en vez
        // de arrastrar una referencia a un objeto muerto para siempre.
        readonly Dictionary<int, List<int>> controlGroups = new Dictionary<int, List<int>>();

        // Traduce los ids guardados a soldados vivos para las tarjetas.
        // Se llama al GUARDAR un grupo y a intervalo desde la vista, no por
        // frame desde aca.
        void RefreshGroupCards()
        {
            if (GroupCards == null) return;
            var listas = new System.Collections.Generic.List<System.Collections.Generic.List<Soldier>>();
            for (int g = 1; g <= SP.UI.GroupCardsView.SlotCount; g++)
            {
                var miembros = new System.Collections.Generic.List<Soldier>();
                if (controlGroups.TryGetValue(g, out var ids))
                    foreach (var id in ids)
                    {
                        var s = SP.Core.ActorRegistry.FindById(id);
                        if (s != null) miembros.Add(s);
                    }
                listas.Add(miembros);
            }
            GroupCards.SetGroups(listas);
        }

        internal void UpdateControlGroups(Keyboard kb)
        {
            // BUG REAL: wasPressedThisFrame no "consume" la tecla -- el
            // mismo [1]-[5] usado para elegir una orden del menu ([Q]
            // sostenido) tambien llegaba aca en el mismo frame y
            // guardaba/recuperaba un grupo de control sin que el jugador
            // lo pidiera (y con [G] sostenida, hasta PISABA un grupo
            // guardado). Mientras el menu esta abierto, estas teclas son
            // suyas.
            if (OrdenesMenu != null && OrdenesMenu.Abierto) return;

            var digitKeys = new[] { kb.digit1Key, kb.digit2Key, kb.digit3Key, kb.digit4Key, kb.digit5Key,
                                    kb.digit6Key, kb.digit7Key, kb.digit8Key, kb.digit9Key };
            bool guardar = KeyBindings.ModificadorTactico;

            for (int i = 0; i < digitKeys.Length; i++)
            {
                if (!digitKeys[i].wasPressedThisFrame) continue;
                int group = i + 1;

                // Ronda 11 (punto 18): en RTS [1] [2] [3] seleccionan al soldado 1/2/3 de la escuadra (Shift suma; doble toque centra).
                // Los grupos de control pasan a [4]-[9] (G + numero guarda, numero recupera).
                if (i < 3)
                {
                    if (!guardar) SeleccionarSoldadoDeEscuadra(i, kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
                    continue;
                }

                if (guardar)
                {
                    if (Selection.Selected.Count == 0) continue;
                    var ids = new List<int>();
                    foreach (var s in Selection.Selected) ids.Add(s.Id);
                    controlGroups[group] = ids;
                    RefreshGroupCards();
                    if (ModeToast != null) ModeToast.Show($"GRUPO {group} GUARDADO ({ids.Count})", 1.0f);
                    GameLog.Line($"Se guardo el grupo de control {group} con {ids.Count} soldados");
                    continue;
                }

                if (!controlGroups.TryGetValue(group, out var savedIds)) continue;

                var alive = new List<Soldier>();
                foreach (var id in savedIds)
                {
                    var s = ActorRegistry.FindById(id);
                    if (s != null && s.Health.IsAlive) alive.Add(s);
                }
                if (alive.Count == 0) { RejectOrder($"GRUPO {group} SIN SOBREVIVIENTES"); continue; }

                Selection.SelectAll(alive);

                // Doble pulsacion de la MISMA tecla: ademas de seleccionar,
                // lleva la vista hasta el grupo. La primera solo selecciona
                // -- recuperar un grupo no deberia mover la camara sin que
                // el jugador lo pida.
                bool doubleTap = lastRecalledGroup == group && Time.time - lastRecallTime <= GroupDoubleTapSeconds;
                lastRecalledGroup = group;
                lastRecallTime = Time.time;

                if (doubleTap)
                {
                    Vector3 sum = Vector3.zero;
                    foreach (var s in alive) sum += s.transform.position;
                    Rig.RecenterOn(sum / alive.Count);
                }
            }
        }
    }
}
