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
    // La reticula del arma y el icono de lo interactuable.
    sealed class MandoAPieMira : MandoAPieContexto
    {
        internal MandoAPieMira(IMandoAPie mando) : base(mando) { }

        internal void ActualizarMirilla(AimResult result)
        {
            if (Brain.Current == null || Rig == null) return;
            var spec = WeaponCatalog.Get(Brain.Current.Weapon.CurrentWeaponKind);
            Rig.SetZoomFactor(spec.ZoomFactor);
            var canvasRoot = AimUiRef != null ? AimUiRef.transform.parent : null;
            var mirilla = MirillaView.Asegurar(canvasRoot);
            if (mirilla == null) return;
            // Bug #041: "el engranaje esta bueno pero mejor encima del interactuable, no sobre el cursor: me tapa la vista".
            // La mira ya NO se reemplaza por el icono grande: queda la del arma, en dorado, y el rombo con engranaje va arriba
            // del objeto (InteractGearMarker, desde ActualizarPromptContextual).
            var icono = IconoDeMiraInteractiva(result);
            var tinte = result.Type == AimTargetType.Enemy ? new Color(1f, 0.32f, 0.26f)
                      : icono != null ? new Color(1f, 0.82f, 0.15f)
                      : result.Type == AimTargetType.Ally ? new Color(0.45f, 1f, 0.55f)
                      : new Color(1f, 1f, 1f, 0.95f);
            mirilla.Actualizar(Rig.EstaConZoom && Rig.AdsBlend > 0.55f, spec.Reticle, tinte);
            if (AimUiRef != null)
            {
                AimUiRef.SetCrosshairStyle(MirillaView.SpriteDe(spec.Reticle), spec.Reticle == ReticleStyle.Punto ? 23f : 27f);
                AimUiRef.SetBaseCrosshairHidden(mirilla.Alfa > 0.5f);
                MiraInteractivaActual = icono != null ? result.Type.ToString() : null;
            }
        }

        // Tambien son interactuables el vehiculo propio ([E] subir) y el aliado herido con medico disponible ([E] curar).
        Sprite IconoDeMiraInteractiva(AimResult r)
        {
            if (r.Type == AimTargetType.Vehicle && r.Vehicle != null && !r.Vehicle.IsDestroyed && r.Vehicle.Bando == TeamId.Player && !currentSeat.HasValue)
                return SP.UI.RadialIconFactory.ForCategoria(SP.UI.MenuDeOrdenes.Tanque);
            if (r.Type == AimTargetType.Ally && r.Soldier != null && Herido(r.Soldier) && PedidoDeCuracion.MedicoDisponible(r.Soldier) != null)
                return SP.UI.RadialIconFactory.ForCategoria(SP.UI.MenuDeOrdenes.Curar);
            return IconoDeMiraInteractiva(r.Type);
        }

        static Sprite IconoDeMiraInteractiva(AimTargetType t)
        {
            switch (t)
            {
                case AimTargetType.Interactuar: return SP.UI.RadialIconFactory.ForCategoria(SP.UI.MenuDeOrdenes.Interactuar);
                case AimTargetType.Caido: return SP.UI.RadialIconFactory.ForCategoria(SP.UI.MenuDeOrdenes.Curar);
                case AimTargetType.Torreta: return SP.UI.RadialIconFactory.ForCategoria(SP.UI.MenuDeOrdenes.Torreta);
                case AimTargetType.Recoger: return SP.UI.RadialIconFactory.ForCategoria(SP.UI.MenuDeOrdenes.Interactuar);
                default: return null;
            }
        }
    }
}
