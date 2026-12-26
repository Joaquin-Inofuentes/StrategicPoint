// VFXFinal · WP-P4 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// Dónde vive el renderer de efectos en cada proyecto (anexo C, 2.2 A3/A4 y 9): qué assets de URP lo reciben, qué
    /// renderer tiene que seguir en el índice 0 de cada uno y cómo se llama el renderer de efectos. Son datos, no
    /// lógica: el mismo código compila en Fase 1 (2022.3.5f1, <c>URP-HighFidelity</c>) y en la copia de StrategicPoint
    /// (6000.6.2f1, <c>PC_RPAsset</c> + <c>Mobile_RPAsset</c>). El índice del renderer NUNCA se guarda acá: se resuelve
    /// por <see cref="EffectsRendererName"/> con <see cref="RendererIndexResolver"/>.
    /// Inmutable: las instancias son seguras como <c>static readonly</c>.
    /// </summary>
    public sealed class ProjectRenderingProfile
    {
        /// <summary>
        /// Nombre del renderer de efectos (outline, calcomanías y pasadas de pantalla completa). Es el nombre del
        /// asset <c>Data/Rendering/VFXFinal_Renderer.asset</c>: renombrar uno obliga a renombrar el otro (lo prueba
        /// <c>RendererIndexResolverTests.EffectsRendererName_MatchesRendererAssetFile</c>).
        /// </summary>
        public const string EffectsRendererName = "VFXFinal_Renderer";

        /// <summary>Copia de trabajo de StrategicPoint: calidad "PC" y calidad "Mobile", un renderer propio cada una.</summary>
        public static readonly ProjectRenderingProfile StrategicPoint = new ProjectRenderingProfile("StrategicPoint", new[]
        {
            new UrpRendererTarget("Assets/Settings/PC_RPAsset.asset", "PC_Renderer", 1),
            new UrpRendererTarget("Assets/Settings/Mobile_RPAsset.asset", "Mobile_Renderer", 1),
        });

        /// <summary>Proyecto de Fase 1 (<c>DV_C4_Juego</c>): un solo asset con dos renderers propios.</summary>
        public static readonly ProjectRenderingProfile Fase1 = new ProjectRenderingProfile("Fase1", new[]
        {
            new UrpRendererTarget("Assets/Settings/URP-HighFidelity.asset", "URP-HighFidelity-Renderer", 2),
        });

        private readonly ReadOnlyCollection<UrpRendererTarget> _targets;

        public ProjectRenderingProfile(string name, IList<UrpRendererTarget> targets)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("El perfil necesita un nombre.", nameof(name));
            }

            if (targets == null || targets.Count == 0)
            {
                throw new ArgumentException("El perfil necesita al menos un asset de URP.", nameof(targets));
            }

            var copy = new UrpRendererTarget[targets.Count];
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < copy.Length; i++)
            {
                if (targets[i].AssetPath == null)
                {
                    throw new ArgumentException("Destino " + i + " sin inicializar.", nameof(targets));
                }

                if (!seen.Add(targets[i].AssetPath))
                {
                    throw new ArgumentException("Asset de URP repetido en el perfil: " + targets[i].AssetPath, nameof(targets));
                }

                copy[i] = targets[i];
            }

            Name = name;
            _targets = Array.AsReadOnly(copy);
        }

        public string Name { get; }

        /// <summary>Assets de URP que reciben el renderer de efectos, en el orden en que se parchean.</summary>
        public IReadOnlyList<UrpRendererTarget> Targets => _targets;

        /// <summary>
        /// Elige el perfil según qué assets existen: StrategicPoint si existen TODOS los suyos; si no, Fase 1 si existe
        /// el suyo; si no, null (el que llama falla con un mensaje: nunca se adivina un asset).
        /// </summary>
        public static ProjectRenderingProfile Detect(Func<string, bool> assetExists)
        {
            if (assetExists == null)
            {
                throw new ArgumentNullException(nameof(assetExists));
            }

            if (AllExist(StrategicPoint, assetExists))
            {
                return StrategicPoint;
            }

            return AllExist(Fase1, assetExists) ? Fase1 : null;
        }

        public override string ToString()
        {
            return "ProjectRenderingProfile " + Name + " (" + _targets.Count + " asset(s) de URP)";
        }

        private static bool AllExist(ProjectRenderingProfile profile, Func<string, bool> assetExists)
        {
            for (int i = 0; i < profile._targets.Count; i++)
            {
                if (!assetExists(profile._targets[i].AssetPath))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
