// VFXFinal · WP-25 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Composition;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Perfil de efectos de una escena principal (PED-W20-02, PED-W21-09, PED-W22-06, PED-W23-05): instaladores de
    /// efecto (los 29 de Fase 1 y los diez de logro que tocan) y prefabs de vista que se cuelgan de <c>VFXF_Vistas</c> antes
    /// del armado. Lo llena <c>SpNivelesBuilder</c> desde <c>ScenePlan</c>, buscando los assets por nombre.
    /// </summary>
    [Serializable]
    public sealed class SpLevelSceneEntry
    {
        [Tooltip("SC_Operacion, SC_Gameplay o SC_Tutorial.")]
        public string SceneName;

        [Tooltip("Instaladores de efecto (Data/Installers/Effects/*Installer.asset). Los modelos los pone WP-13.")]
        public InstallerAsset[] Installers = Array.Empty<InstallerAsset>();

        [Tooltip("Prefabs de vista sin objetivos (Prefabs/Views/*View.prefab). Las vistas dirigidas van aparte.")]
        public GameObject[] ViewPrefabs = Array.Empty<GameObject>();

        [Tooltip("Códigos que la herramienta no encontró (instalador o vista sin generar).")]
        public string[] Missing = Array.Empty<string>();
    }
}
