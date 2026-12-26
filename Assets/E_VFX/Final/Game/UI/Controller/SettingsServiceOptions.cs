// VFXFinal · WP-26 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Settings;
using UnityEngine;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Traduce el id de cada fila al ajuste del <see cref="SettingsService"/>. Es la única clase del panel que conoce los
    /// nombres de los ajustes: si el servicio crece, se agrega acá y en <see cref="OptionsCatalog"/>.
    /// </summary>
    public sealed class SettingsServiceOptions : IOptionsSettings
    {
        private readonly SettingsService _service;

        public SettingsServiceOptions(SettingsService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public event Action Changed
        {
            add => _service.Changed += value;
            remove => _service.Changed -= value;
        }

        public bool GetBool(string id)
        {
            if (OptionRowIds.TryEffect(id, out string code))
            {
                return _service.IsEnabled(code);
            }

            if (OptionRowIds.TryCursada(id, out string cursada))
            {
                return _service.CursadaEnabled(cursada);
            }

            if (OptionRowIds.TryCampo(id, out int group))
            {
                return _service.CampoGroupEnabled(group);
            }

            if (OptionRowIds.TryOutlineVisible(id, out OutlineCategory category))
            {
                return _service.OutlineVisible(category);
            }

            if (OptionRowIds.TryAchievement(id, out AchievementId achievement))
            {
                return (_service.UnlockedMask & (1 << (int)achievement)) != 0;
            }

            switch (id)
            {
                case OptionRowIds.Integration: return _service.IntegrationEnabled;
                case OptionRowIds.OutlineEnabled: return _service.OutlineEnabled;
                case OptionRowIds.OutlineWalls: return _service.OutlineThroughWalls;
                case OptionRowIds.ReduceFlashes: return _service.ReduceFlashes;
                default: return false;
            }
        }

        public void SetBool(string id, bool value)
        {
            if (OptionRowIds.TryEffect(id, out string code))
            {
                _service.SetEnabled(code, value);
                return;
            }

            if (OptionRowIds.TryCursada(id, out string cursada))
            {
                _service.SetCursadaEnabled(cursada, value);
                return;
            }

            if (OptionRowIds.TryCampo(id, out int group))
            {
                _service.SetCampoGroupEnabled(group, value);
                return;
            }

            if (OptionRowIds.TryOutlineVisible(id, out OutlineCategory category))
            {
                _service.SetOutlineVisible(category, value);
                return;
            }

            switch (id)
            {
                case OptionRowIds.Integration: _service.IntegrationEnabled = value; break;
                case OptionRowIds.OutlineEnabled: _service.SetOutlineEnabled(value); break;
                case OptionRowIds.OutlineWalls: _service.SetOutlineThroughWalls(value); break;
                case OptionRowIds.ReduceFlashes: _service.SetReduceFlashes(value); break;
            }
        }

        public float GetFloat(string id)
        {
            if (OptionRowIds.TryEffect(id, out string code))
            {
                return _service.UserIntensity(code);
            }

            switch (id)
            {
                case OptionRowIds.RenderScale: return _service.RenderScale;
                case OptionRowIds.Volume: return _service.MasterVolume;
                case OptionRowIds.OutlineWidth: return _service.OutlineWidth;
                case OptionRowIds.OutlineDistance: return _service.OutlineMaxDistance;
                case OptionRowIds.Particles: return _service.ParticleBudget;
                case OptionRowIds.Decals: return _service.MaxDecals;
                case OptionRowIds.Precipitation: return _service.PrecipitationDensity;
                case OptionRowIds.OutlineBudget: return _service.OutlineBudget;
                case OptionRowIds.ShakeScale: return _service.ShakeScale;
                case OptionRowIds.CampoIntensity: return _service.CampoIntensity;
                default: return 0f;
            }
        }

        public void SetFloat(string id, float value)
        {
            if (OptionRowIds.TryEffect(id, out string code))
            {
                _service.SetIntensity(code, value);
                return;
            }

            switch (id)
            {
                case OptionRowIds.RenderScale: _service.SetRenderScale(value); break;
                case OptionRowIds.Volume: _service.SetMasterVolume(value); break;
                case OptionRowIds.OutlineWidth: _service.SetOutlineWidth(value); break;
                case OptionRowIds.OutlineDistance: _service.SetOutlineMaxDistance(value); break;
                case OptionRowIds.Particles: _service.SetParticleBudget(value); break;
                case OptionRowIds.Decals: _service.SetMaxDecals(Mathf.RoundToInt(value)); break;
                case OptionRowIds.Precipitation: _service.SetPrecipitationDensity(value); break;
                case OptionRowIds.OutlineBudget: _service.SetOutlineBudget(Mathf.RoundToInt(value)); break;
                case OptionRowIds.ShakeScale: _service.SetShakeScale(value); break;
                case OptionRowIds.CampoIntensity: _service.SetCampoIntensity(value); break;
            }
        }

        public int GetChoice(string id)
        {
            if (OptionRowIds.TryOutlineColor(id, out OutlineCategory category))
            {
                Color effective = _service.OutlineColor(category);
                if (OutlineColorPresets.SameRgb(effective, SettingsDefaults.PaletteColor(_service.Palette, category)))
                {
                    return OptionsCatalog.ChoiceColorPalette;
                }

                int preset = OutlineColorPresets.IndexOf(effective);
                return preset > 0 ? preset : -1;
            }

            switch (id)
            {
                case OptionRowIds.Quality: return (int)_service.Quality;
                case OptionRowIds.OutlinePalette: return (int)_service.Palette;
                default: return -1;
            }
        }

        public void SetChoice(string id, int index)
        {
            if (OptionRowIds.TryOutlineColor(id, out OutlineCategory category))
            {
                if (index == OptionsCatalog.ChoiceColorPalette)
                {
                    _service.ResetOutlineColor(category);
                }
                else if (OutlineColorPresets.TryGet(index, out Color color))
                {
                    _service.SetOutlineColor(category, color);
                }

                return;
            }

            switch (id)
            {
                case OptionRowIds.Quality:
                    if (Enum.IsDefined(typeof(QualityProfile), index))
                    {
                        _service.SetQuality((QualityProfile)index);
                    }

                    break;
                case OptionRowIds.OutlinePalette:
                    if (Enum.IsDefined(typeof(OutlinePalette), index))
                    {
                        _service.SetPalette((OutlinePalette)index);
                    }

                    break;
            }
        }

        public Color GetSwatch(string id)
        {
            return OptionRowIds.TryOutlineColor(id, out OutlineCategory category) ? _service.OutlineColor(category) : Color.clear;
        }

        public bool IsCapped(string effectCode)
        {
            return _service.ReduceFlashes && EffectFlash.IsFlashing(effectCode)
                   && _service.UserIntensity(effectCode) > SettingsLimits.FlashCap;
        }

        public void Invoke(string id)
        {
            if (OptionRowIds.TryEffectReset(id, out string code))
            {
                _service.ResetEffect(code);
                return;
            }

            switch (id)
            {
                case OptionRowIds.ResetAll: _service.ResetToDefaults(); break;
                case OptionRowIds.EffectsResetAll: _service.ResetAllEffects(); break;
                case OptionRowIds.AchievementsReset: _service.ResetAll(); break;
            }
        }
    }
}
