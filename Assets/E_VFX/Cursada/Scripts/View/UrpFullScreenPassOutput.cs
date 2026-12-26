// VFXFinal · WP-28 · efectos de cursada (U-03)
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada.Controller;
using DaVinci.VFXFinal.Cursada.Model;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>
    /// Vista de las pasadas de cursada sobre URP: enciende o apaga cada <see cref="FullScreenPassRendererFeature"/> y
    /// escribe las propiedades en su material. Los valores originales del material se guardan al armar y se
    /// restauran al liberar, para no dejar el asset modificado.
    /// </summary>
    public sealed class UrpFullScreenPassOutput : ICursadaPassOutput, IDisposable
    {
        private readonly FullScreenPassRendererFeature[] _pixelFeatures;
        private readonly Material _pixelMaterial;
        private readonly FullScreenPassRendererFeature[] _ditherFeatures;
        private readonly Material _ditherMaterial;
        private readonly CursadaPassSettings _settings;
        private readonly float _pixelsOriginal;
        private readonly float _ditherResolutionOriginal;
        private readonly float _ditherSpreadOriginal;

        public UrpFullScreenPassOutput(
            FullScreenPassRendererFeature[] pixelFeatures, Material pixelMaterial,
            FullScreenPassRendererFeature[] ditherFeatures, Material ditherMaterial,
            CursadaPassSettings settings)
        {
            _pixelFeatures = pixelFeatures ?? Array.Empty<FullScreenPassRendererFeature>();
            _pixelMaterial = pixelMaterial;
            _ditherFeatures = ditherFeatures ?? Array.Empty<FullScreenPassRendererFeature>();
            _ditherMaterial = ditherMaterial;
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _pixelsOriginal = Read(_pixelMaterial, CursadaPassMapping.PixelsProperty, settings.PixelsOff);
            _ditherResolutionOriginal = Read(_ditherMaterial, CursadaPassMapping.DitherResolutionProperty, settings.DitherResolutionFull);
            _ditherSpreadOriginal = Read(_ditherMaterial, CursadaPassMapping.DitherSpreadProperty, settings.DitherSpreadFull);
            SetActive(_pixelFeatures, false);
            SetActive(_ditherFeatures, false);
        }

        /// <summary>Arma la salida con lo que guarda el binding; null si falta algo esencial (se anota en el log).</summary>
        public static UrpFullScreenPassOutput FromBinding(CursadaBindingAsset binding, CursadaPassSettings settings, ILog log)
        {
            if (binding == null)
            {
                log?.Warn("Cursada: no hay VFXF_CursadaBinding en Resources (correr VFXFinal/Cursada/Instalar).");
                return null;
            }

            if (binding.PixelateFeatures == null || binding.PixelateFeatures.Length == 0 || binding.DitherFeatures == null || binding.DitherFeatures.Length == 0
                || binding.PixelateMaterial == null || binding.DitherMaterial == null)
            {
                log?.Warn("Cursada: el binding no tiene las dos pasadas de pantalla completa; Pixelado y Dither no se verán.");
                return null;
            }

            return new UrpFullScreenPassOutput(
                binding.PixelateFeatures, binding.PixelateMaterial, binding.DitherFeatures, binding.DitherMaterial, settings);
        }

        public void Apply(CursadaPass pass, bool visible, float amount01)
        {
            float amount = CursadaPassMapping.Clamp01(amount01);
            switch (pass)
            {
                case CursadaPass.Pixelate:
                    if (visible && _pixelMaterial != null)
                    {
                        _pixelMaterial.SetFloat(CursadaPassMapping.PixelsProperty, CursadaPassMapping.PixelCount(amount, _settings));
                    }

                    SetActive(_pixelFeatures, visible);
                    break;
                case CursadaPass.Dither:
                    if (visible && _ditherMaterial != null)
                    {
                        _ditherMaterial.SetFloat(CursadaPassMapping.DitherResolutionProperty, CursadaPassMapping.DitherResolution(amount, _settings));
                        _ditherMaterial.SetFloat(CursadaPassMapping.DitherSpreadProperty, CursadaPassMapping.DitherSpread(amount, _settings));
                    }

                    SetActive(_ditherFeatures, visible);
                    break;
            }
        }

        public void Dispose()
        {
            SetActive(_pixelFeatures, false);
            SetActive(_ditherFeatures, false);
            Write(_pixelMaterial, CursadaPassMapping.PixelsProperty, _pixelsOriginal);
            Write(_ditherMaterial, CursadaPassMapping.DitherResolutionProperty, _ditherResolutionOriginal);
            Write(_ditherMaterial, CursadaPassMapping.DitherSpreadProperty, _ditherSpreadOriginal);
        }

        private static void SetActive(FullScreenPassRendererFeature[] features, bool active)
        {
            for (int i = 0; i < features.Length; i++)
            {
                ScriptableRendererFeature feature = features[i];
                if (feature != null && feature.isActive != active)
                {
                    feature.SetActive(active);
                }
            }
        }

        private static float Read(Material material, string property, float fallback)
        {
            return material != null && material.HasProperty(property) ? material.GetFloat(property) : fallback;
        }

        private static void Write(Material material, string property, float value)
        {
            if (material != null && material.HasProperty(property))
            {
                material.SetFloat(property, value);
            }
        }
    }
}
