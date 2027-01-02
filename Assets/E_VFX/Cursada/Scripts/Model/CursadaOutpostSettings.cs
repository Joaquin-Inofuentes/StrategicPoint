// VFXFinal · cursada dentro del juego (G-D) · ajustes (modelo)
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.Model
{
    /// <summary>
    /// Ajustes de los efectos de cursada aplicados sobre el escenario de la Operación. Sin asset valen los valores de este
    /// archivo; para cambiarlos sin tocar código se crea (menú Assets/Create) un asset en una carpeta <c>Resources</c> con
    /// el nombre <see cref="ResourceName"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Cursada/Ajustes de cursada", fileName = ResourceName)]
    public sealed class CursadaOutpostSettings : ScriptableObject
    {
        public const string ResourceName = "VFXF_CursadaOutposts";

        [Header("Dónde")]
        public bool Enabled = true;
        [Tooltip("Más lejos que esto del jugador y de la cámara, cada objeto se apaga (rendimiento).")]
        public float ActivationRadius = 90f;

        [Header("Qué (vacío = los diez; ids CU-01..CU-10, CX-01, CX-02)")]
        public string[] Disabled = Array.Empty<string>();

        [Header("CU-04 balizas de alarma (rojo = alarma, ámbar)")]
        public Color LeftLight = new Color(1f, 0.04f, 0.03f, 1f);
        public Color RightLight = new Color(1f, 0.55f, 0.04f, 1f);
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
            CursadaOutpostSettings asset = CursadaRecursos.Cargar<CursadaOutpostSettings>(ResourceName);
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
