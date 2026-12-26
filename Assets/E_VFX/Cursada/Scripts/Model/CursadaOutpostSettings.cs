// VFXFinal · cursada dentro del juego (G-D) · ajustes de los puestos (modelo)
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.Model
{
    /// <summary>
    /// Ajustes de los "puestos nevados" que muestran los efectos de cursada dentro de la Operación. Sin asset valen los
    /// valores de este archivo; para cambiarlos sin tocar código se crea (menú Assets/Create) un asset en una carpeta
    /// <c>Resources</c> con el nombre <see cref="ResourceName"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Cursada/Puestos de cursada", fileName = ResourceName)]
    public sealed class CursadaOutpostSettings : ScriptableObject
    {
        public const string ResourceName = "VFXF_CursadaOutposts";

        [Header("Dónde")]
        public bool Enabled = true;
        public bool ForestOutpost = true;
        public bool CityOutpost = true;
        [Tooltip("Metros delante del punto de partida del objetivo 1 (Cuarteles-bosque).")]
        public float ForestForward = 2f;
        [Tooltip("Metros antes de la plaza, viniendo del punto de partida de la Ciudad.")]
        public float CityShortOfPlaza = 24f;
        [Tooltip("Más lejos que esto del jugador y de la cámara, el puesto se apaga (rendimiento).")]
        public float ActivationRadius = 90f;
        [Tooltip("Cuánto puede correrse una estación para no caer encima de carpas o muros.")]
        public float FreeSpotSearchRadius = 14f;

        [Header("Qué (vacío = los diez; ids CU-01..CU-10, CX-01, CX-02)")]
        public string[] Disabled = Array.Empty<string>();

        [Header("CU-02")]
        [Tooltip("Color de la pintura del vehículo bajo la nieve (oscuro para que la nieve se distinga).")]
        public Color VehiclePaint = new Color(0.09f, 0.13f, 0.17f, 1f);

        [Header("CU-04 luces del patrullero")]
        public Color LeftLight = new Color(1f, 0.04f, 0.03f, 1f);
        public Color RightLight = new Color(0.05f, 0.2f, 1f, 1f);
        public float BlinkHz = 1.6f;
        public float GlowIntensity = 4f;
        public float LightIntensity = 14f;
        public float LightRange = 10f;

        [Header("CU-05 contorno al apuntar")]
        public float AimAngle = 10f;
        public float AimDistance = 40f;
        public float NearRadius = 8f;
        [Tooltip("Grosor del contorno, en fracción del alto de pantalla.")]
        public float OutlineThickness = 0.004f;
        public float OutlinePulseHz = 2f;

        public bool IsOn(string id)
        {
            return Disabled == null || Array.IndexOf(Disabled, id) < 0;
        }

        /// <summary>El asset de <c>Resources</c> si existe; si no, una copia en memoria con los valores por omisión.</summary>
        public static CursadaOutpostSettings LoadOrDefault()
        {
            CursadaOutpostSettings asset = Resources.Load<CursadaOutpostSettings>(ResourceName);
            if (asset != null)
            {
                return asset;
            }

            var settings = CreateInstance<CursadaOutpostSettings>();
            settings.hideFlags = HideFlags.DontSave;
            return settings;
        }
    }
}
