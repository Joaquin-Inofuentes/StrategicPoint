// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Integration.SP.Materials;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Datos del prefab <c>Resources/VFXFinal/SpRoot</c> (anexo D SP, 3, paso 3): qué se instala en cada escena
    /// principal, las tablas de materiales por sector, los ajustes del puente y el banco de sonidos del juego. Sólo datos:
    /// no tiene bucle ni busca nada. Si el prefab falta, el puente arranca igual con los modelos por código y sin tablas.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpRootProfile : MonoBehaviour
    {
        [Tooltip("Una entrada por escena principal (SC_Operacion, SC_Gameplay, SC_Tutorial).")]
        [SerializeField] private SpSceneProfile[] scenes = Array.Empty<SpSceneProfile>();

        [Tooltip("Tablas de intercambio de materiales; cada una dice su sector (anexo B SP, 6).")]
        [SerializeField] private MaterialSwapTable[] materialTables = Array.Empty<MaterialSwapTable>();

        [Tooltip("Frecuencias de las sondas, radios y cupos (opcional).")]
        [SerializeField] private BridgeSettingsAsset bridgeSettings;

        [Tooltip("Banco de sonidos del juego (SoundBankAsset de WP-15, PED-W15-01). Opcional.")]
        [SerializeField] private ScriptableObject soundBank;

        /// <summary>Tablas de materiales (puede tener huecos).</summary>
        public MaterialSwapTable[] MaterialTables => materialTables ?? Array.Empty<MaterialSwapTable>();

        /// <summary>Ajustes del puente: los del asset o los estándar.</summary>
        public SpBridgeSettings Settings => bridgeSettings != null ? bridgeSettings.ToSettings() : SpBridgeSettings.Standard();

        /// <summary>Banco de sonidos (el que arma WP-15); null si no hay.</summary>
        public ScriptableObject SoundBank => soundBank;

        /// <summary>El perfil de una escena principal, si está.</summary>
        public bool TryGetScene(string sceneName, out SpSceneProfile profile)
        {
            if (scenes != null)
            {
                for (int i = 0; i < scenes.Length; i++)
                {
                    SpSceneProfile candidate = scenes[i];
                    if (candidate != null && string.Equals(candidate.SceneName, sceneName, StringComparison.OrdinalIgnoreCase))
                    {
                        profile = candidate;
                        return true;
                    }
                }
            }

            profile = null;
            return false;
        }

        /// <summary>Para builders y pruebas: reemplaza los datos.</summary>
        public void Configure(SpSceneProfile[] sceneProfiles, MaterialSwapTable[] tables, BridgeSettingsAsset settings, ScriptableObject bank)
        {
            scenes = sceneProfiles ?? Array.Empty<SpSceneProfile>();
            materialTables = tables ?? Array.Empty<MaterialSwapTable>();
            bridgeSettings = settings;
            soundBank = bank;
        }
    }
}
