// VFXFinal · WP-17 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Editor.Rendering
{
    /// <summary>
    /// Crea o actualiza <c>Data/Rendering/VP_VFXFinal.asset</c>: Bloom suave y Tonemapping Neutral, como ambientación
    /// opcional del showcase (plan, 10.4). No cuenta como post proceso de la consigna y NADIE lo activa todavía: lo
    /// decide el spike S6 (un <c>Volume</c> global que lo referencie). Idempotente: conserva GUID y componentes.
    /// </summary>
    public static class VolumeProfileBuilder
    {
        public const string AssetPath = "Assets/E_VFX/Final/Data/Rendering/VP_VFXFinal.asset";

        public const float BloomThreshold = 1.0f;
        public const float BloomIntensity = 0.35f;
        public const float BloomScatter = 0.6f;

        public static VolumeProfile Build(ILog log)
        {
            return Build(log, AssetPath);
        }

        public static VolumeProfile Build(ILog log, string assetPath)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            RendererDataBuilder.EnsureFolder(System.IO.Path.GetDirectoryName(assetPath).Replace('\\', '/'));
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(assetPath);
            if (profile == null)
            {
                if (AssetDatabase.LoadMainAssetAtPath(assetPath) != null)
                {
                    string message = "VolumeProfileBuilder: " + assetPath + " existe pero no es un VolumeProfile; no se pisa.";
                    log.Error(message);
                    throw new InvalidOperationException(message);
                }

                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, assetPath);
                log.Info("VolumeProfileBuilder: perfil creado en " + assetPath + ".");
            }

            Bloom bloom = GetOrAdd<Bloom>(profile);
            bloom.active = true;
            bloom.threshold.Override(BloomThreshold);
            bloom.intensity.Override(BloomIntensity);
            bloom.scatter.Override(BloomScatter);
            bloom.highQualityFiltering.Override(false);
            EditorUtility.SetDirty(bloom);

            Tonemapping tonemapping = GetOrAdd<Tonemapping>(profile);
            tonemapping.active = true;
            tonemapping.mode.Override(TonemappingMode.Neutral);
            EditorUtility.SetDirty(tonemapping);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssetIfDirty(profile);
            return profile;
        }

        private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T component) && component != null)
            {
                if (string.IsNullOrEmpty(AssetDatabase.GetAssetPath(component)))
                {
                    AssetDatabase.AddObjectToAsset(component, profile);
                }

                return component;
            }

            component = profile.Add<T>(false);
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }
    }
}
