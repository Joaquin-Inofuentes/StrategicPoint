// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Composition;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Lo que el puente instala en una escena principal: los instaladores del perfil (efectos de los tramos, perfiles de
    /// WP-25) y la semilla. Los modelos del juego (los doce de WP-11 y los cinco de Fase 1 que se reutilizan, anexo D
    /// SP, 5.2) los agrega <see cref="SpGameInstallers"/> por código, salvo que <see cref="IncludeGameModels"/> sea false.
    /// </summary>
    [Serializable]
    public sealed class SpSceneProfile
    {
        [Tooltip("Nombre exacto de la escena principal (SC_Operacion, SC_Gameplay o SC_Tutorial).")]
        [SerializeField] private string sceneName = string.Empty;

        [Tooltip("Instaladores del perfil de la escena (efectos y compartidos). Los modelos del juego se agregan solos.")]
        [SerializeField] private InstallerAsset[] installers = Array.Empty<InstallerAsset>();

        [Tooltip("Semilla del ámbito (modelos y vistas).")]
        [SerializeField] private int seed = 1234;

        [Tooltip("Agregar por código los modelos del juego (WP-11) y los de Fase 1 reutilizados (anexo D SP, 5.2).")]
        [SerializeField] private bool includeGameModels = true;

        public SpSceneProfile()
        {
        }

        public SpSceneProfile(string sceneName, InstallerAsset[] installers, int seed, bool includeGameModels)
        {
            this.sceneName = sceneName ?? string.Empty;
            this.installers = installers ?? Array.Empty<InstallerAsset>();
            this.seed = seed;
            this.includeGameModels = includeGameModels;
        }

        public string SceneName => sceneName ?? string.Empty;

        public InstallerAsset[] Installers => installers ?? Array.Empty<InstallerAsset>();

        public int Seed => seed;

        public bool IncludeGameModels => includeGameModels;
    }
}
