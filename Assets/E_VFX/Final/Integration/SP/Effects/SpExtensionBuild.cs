// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.View;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>Lo que una extensión puede tocar antes del armado del ámbito.</summary>
    public sealed class SpExtensionBuild
    {
        public SpExtensionBuild(Scene scene, List<InstallerAsset> installers, ViewScope views, List<Object> created)
        {
            Scene = scene;
            Installers = installers ?? throw new ArgumentNullException(nameof(installers));
            Views = views;
            Created = created ?? throw new ArgumentNullException(nameof(created));
        }

        /// <summary>Escena principal que se integra.</summary>
        public Scene Scene { get; }

        /// <summary>Lista de instaladores, en orden; el primero con una clave gana (<c>ScopeBuilder</c>).</summary>
        public List<InstallerAsset> Installers { get; }

        /// <summary>Raíz de vistas (<c>VFXF_Vistas</c>): lo que cuelgue de acá antes del armado se enlaza solo.</summary>
        public ViewScope Views { get; }

        /// <summary>Objetos creados en tiempo de ejecución que el anfitrión destruye al soltar.</summary>
        public List<Object> Created { get; }
    }
}
