// VFXFinal · WP-13 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Integration.SP.Materials;
using DaVinci.VFXFinal.Settings;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>Lo que <see cref="SpRootFactory"/> arma y le entrega a <see cref="SpBridgeHost"/> (sólo datos).</summary>
    public sealed class SpHostSetup
    {
        public string SceneName;
        public SceneCompositionRoot Root;
        public SpBridgeContext Context;
        public SpBridgeParts Parts;
        public SpCameraBinder Camera;
        public SpMaterialSwapper Materials;
        public SpAudioWiring Audio;
        public SettingsService Settings;

        /// <summary>true si el servicio de ajustes quedó conectado al bus de cues del ámbito (modo jugador).</summary>
        public bool SettingsAttached;

        /// <summary>Objetos creados en memoria (instaladores por código) que se destruyen al desarmar.</summary>
        public List<UnityEngine.Object> Created = new List<UnityEngine.Object>();
    }
}
