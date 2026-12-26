// VFXFinal · WP-23 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>Ajustes de <see cref="Lg07_RecogerItemController"/>. Para valores iniciales usar <see cref="CreateDefault"/>.</summary>
    [Serializable]
    public struct Lg07_RecogerItemControllerSettings
    {
        /// <summary>Todos los tipos de <see cref="PickupKind"/> (bits 0..4).</summary>
        public const int AllKinds = 0x1F;

        public const float DefaultVolume01 = 0.8f;
        public const float DefaultWeaponPitch = 0.92f;
        public const float DefaultItemPitch = 1.08f;

        [Tooltip("Bits por tipo de ítem (1 << PickupKind) que disparan el efecto. 31 = todos.")]
        public int KindMask;

        [Tooltip("Publica el sonido Pickup junto con el efecto (pasa por la misma compuerta).")]
        public bool PlaySound;

        [Tooltip("Volumen del sonido (0..1).")]
        [Range(0f, 1f)]
        public float Volume01;

        [Tooltip("Tono del sonido al levantar un arma (más grave).")]
        [Min(0.1f)]
        public float WeaponPitch;

        [Tooltip("Tono del sonido para el resto de los ítems.")]
        [Min(0.1f)]
        public float ItemPitch;

        public static Lg07_RecogerItemControllerSettings CreateDefault()
        {
            return new Lg07_RecogerItemControllerSettings
            {
                KindMask = AllKinds,
                PlaySound = true,
                Volume01 = DefaultVolume01,
                WeaponPitch = DefaultWeaponPitch,
                ItemPitch = DefaultItemPitch,
            };
        }

        /// <summary>Copia con los valores no válidos reemplazados por los de defecto.</summary>
        public Lg07_RecogerItemControllerSettings Resolved()
        {
            Lg07_RecogerItemControllerSettings r = this;
            r.KindMask &= AllKinds;
            if (!(r.Volume01 >= 0f) || r.Volume01 > 1f)
            {
                r.Volume01 = DefaultVolume01;
            }

            if (!(r.WeaponPitch > 0.1f) || float.IsInfinity(r.WeaponPitch))
            {
                r.WeaponPitch = DefaultWeaponPitch;
            }

            if (!(r.ItemPitch > 0.1f) || float.IsInfinity(r.ItemPitch))
            {
                r.ItemPitch = DefaultItemPitch;
            }

            return r;
        }

        /// <summary>true si el tipo dispara el efecto.</summary>
        public bool Accepts(PickupKind kind)
        {
            int index = (int)kind;
            return index >= 0 && index < 5 && (KindMask & (1 << index)) != 0;
        }
    }

    /// <summary>
    /// LG-07 (n° 36): traduce <see cref="ItemPickedUp"/> (dueño: <c>PickupModel</c>, WP-11; ya sin duplicados y sólo del
    /// jugador) en un <see cref="PickupAbsorbCue"/> con la posición del objeto, quién lo levantó y el tipo, y en el sonido
    /// <see cref="SoundId.Pickup"/> en el mismo punto. Descarta lo que llega sin quien lo levantó, con una posición no
    /// finita o de un tipo apagado en los ajustes. No guarda estado de juego.
    /// </summary>
    public sealed class Lg07_RecogerItemController : ControllerBase
    {
        private readonly Lg07_RecogerItemControllerSettings _settings;

        public Lg07_RecogerItemController(IDomainBus domain, ICueBus cues, IClock clock, ILog log,
            Lg07_RecogerItemControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<ItemPickedUp>(OnPickedUp);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Lg07_RecogerItemControllerSettings Settings => _settings;

        /// <summary>Cues de absorción publicados (diagnóstico).</summary>
        public int PublishedCount { get; private set; }

        /// <summary>Tono del sonido para ese tipo.</summary>
        public float PitchFor(PickupKind kind)
        {
            return kind == PickupKind.Weapon ? _settings.WeaponPitch : _settings.ItemPitch;
        }

        private void OnPickedUp(in ItemPickedUp fact)
        {
            if (fact.Collector.IsNone || !IsFinite(fact.Position) || !_settings.Accepts(fact.Kind))
            {
                return;
            }

            Cues.Publish(new PickupAbsorbCue(fact.Position, fact.Collector, fact.Kind));
            PublishedCount++;
            if (_settings.PlaySound && _settings.Volume01 > 0f)
            {
                Cues.Publish(new SoundCue(SoundId.Pickup, fact.Position, _settings.Volume01, PitchFor(fact.Kind)));
            }
        }

        private static bool IsFinite(Vector3 v)
        {
            return !float.IsNaN(v.x) && !float.IsNaN(v.y) && !float.IsNaN(v.z)
                && !float.IsInfinity(v.x) && !float.IsInfinity(v.y) && !float.IsInfinity(v.z);
        }
    }
}
