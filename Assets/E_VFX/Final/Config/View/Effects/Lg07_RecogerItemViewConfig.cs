// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista de LG-07 (recoger arma o ítem, n° 36). Una copia holográfica del objeto aparece donde estaba,
    /// tiembla con líneas que suben y se estira hacia la mano (un punto fijo respecto de la cámara). Las cuentas puras
    /// están en <see cref="Lg07_RecogerItemMath"/> (las usan la vista y las pruebas sin escena).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/LG-07 Recoger arma o ítem", fileName = "Lg07_RecogerItemViewConfig")]
    public sealed class Lg07_RecogerItemViewConfig : ScriptableObject
    {
        [Header("Tiempos (segundos del reloj del ámbito)")]
        [Tooltip("La copia aparece (opacidad 0 -> 1) antes de empezar a estirarse.")]
        [Min(0f)]
        public float MaterializeSeconds = Lg07_RecogerItemMath.DefaultMaterializeSeconds;

        [Tooltip("Duración de la absorción: _Absorcion va de 0 a 1 en este tiempo.")]
        [Min(0.05f)]
        public float AbsorbSeconds = Lg07_RecogerItemMath.DefaultAbsorbSeconds;

        [Header("Holograma")]
        [Tooltip("Espera máxima de los vértices lejanos (0 = todos a la vez; 0,9 = los cercanos salen mucho antes).")]
        [Range(0f, 0.9f)]
        public float Delay = Lg07_RecogerItemMath.DefaultDelay;

        [Tooltip("Líneas de escaneo por metro.")]
        [Min(0.5f)]
        public float LineDensity = Lg07_RecogerItemMath.DefaultLineDensity;

        [Tooltip("Velocidad de las líneas (líneas por segundo).")]
        public float LineSpeed = Lg07_RecogerItemMath.DefaultLineSpeed;

        [Tooltip("Amplitud del temblor por franjas, en metros (se apaga mientras se absorbe).")]
        [Min(0f)]
        public float ShakeAmplitude = Lg07_RecogerItemMath.DefaultShakeAmplitude;

        [Tooltip("Brillo del holograma (multiplica el color; aditivo).")]
        [Min(0f)]
        public float Brightness = 1.6f;

        [Header("Color por tipo de ítem")]
        public Color WeaponColor = Lg07_RecogerItemMath.DefaultWeaponColor;
        public Color GrenadesColor = Lg07_RecogerItemMath.DefaultGrenadesColor;
        public Color FlaresColor = Lg07_RecogerItemMath.DefaultFlaresColor;
        public Color MedkitColor = Lg07_RecogerItemMath.DefaultMedkitColor;
        public Color AmmoColor = Lg07_RecogerItemMath.DefaultAmmoColor;

        [Header("Malla de la copia por tipo (vacío = la del prefab)")]
        public Mesh WeaponMesh;
        public Mesh GrenadesMesh;
        public Mesh FlaresMesh;
        public Mesh MedkitMesh;
        public Mesh AmmoMesh;

        [Tooltip("Escala uniforme de la copia por tipo, en el orden Weapon, Grenades, Flares, Medkit, Ammo.")]
        public Vector4 ScaleWeaponGrenadesFlaresMedkit = new Vector4(1f, 0.6f, 0.6f, 0.7f);

        [Tooltip("Escala uniforme de la copia de munición.")]
        [Min(0.01f)]
        public float AmmoScale = 0.6f;

        [Header("Destino (la mano)")]
        [Tooltip("Punto de la mano en el espacio local de la cámara (x a la derecha, y arriba, z adelante), en metros.")]
        public Vector3 HandOffset = Lg07_RecogerItemMath.DefaultHandOffset;

        [Tooltip("Sin cámara: el destino queda esta altura por encima del objeto.")]
        [Min(0f)]
        public float FallbackLift = Lg07_RecogerItemMath.DefaultFallbackLift;

        [Tooltip("La copia se dibuja levantada del suelo esta altura (evita que se corte contra el piso).")]
        [Min(0f)]
        public float GroundLift = 0.05f;

        [Header("Absorción en quien recoge")]
        [Tooltip("La copia se absorbe en el pecho de quien recoge y no en la mano de la cámara.")]
        public bool AbsorbIntoSource = false;

        [Tooltip("Cuánto adelante de quien recoge llega el cue (m): el pecho se busca esa distancia hacia atrás, según la cámara.")]
        [Min(0f)]
        public float SourceBackMeters = 0f;

        [Tooltip("Altura del pecho sobre el punto del cue (m).")]
        [Min(0f)]
        public float SourceChestHeight = 1.2f;

        [Header("Pool")]
        public PoolSettings Pool = new PoolSettings(2, 6, OverflowPolicy.RecycleOldest, 2f);

        /// <summary>Color de la copia para ese tipo.</summary>
        public Color ColorFor(PickupKind kind)
        {
            switch (kind)
            {
                case PickupKind.Weapon: return WeaponColor;
                case PickupKind.Grenades: return GrenadesColor;
                case PickupKind.Flares: return FlaresColor;
                case PickupKind.Medkit: return MedkitColor;
                default: return AmmoColor;
            }
        }

        /// <summary>Malla de la copia para ese tipo (null = la del prefab).</summary>
        public Mesh MeshFor(PickupKind kind)
        {
            switch (kind)
            {
                case PickupKind.Weapon: return WeaponMesh;
                case PickupKind.Grenades: return GrenadesMesh;
                case PickupKind.Flares: return FlaresMesh;
                case PickupKind.Medkit: return MedkitMesh;
                default: return AmmoMesh;
            }
        }

        /// <summary>Escala uniforme de la copia para ese tipo (nunca menor a 0,01).</summary>
        public float ScaleFor(PickupKind kind)
        {
            float value;
            switch (kind)
            {
                case PickupKind.Weapon: value = ScaleWeaponGrenadesFlaresMedkit.x; break;
                case PickupKind.Grenades: value = ScaleWeaponGrenadesFlaresMedkit.y; break;
                case PickupKind.Flares: value = ScaleWeaponGrenadesFlaresMedkit.z; break;
                case PickupKind.Medkit: value = ScaleWeaponGrenadesFlaresMedkit.w; break;
                default: value = AmmoScale; break;
            }

            return value > 0.01f ? value : 0.01f;
        }
    }
}
