// VFXFinal · WP-14 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Servicio de ajustes del jugador. Implementa <see cref="IEffectTuning"/> (la compuerta lo consulta en cada cue:
    /// sin asignar memoria), <see cref="ICueScalers"/> (tabla de <see cref="SettingsCueScalers"/>) e
    /// <see cref="IAchievementStore"/>. Publica <see cref="EffectTuningCue"/> al cambiar un efecto Permanente o Pantalla
    /// y <see cref="OutlineStyleCue"/> al cambiar el outline, en el bus que se le da con <see cref="AttachBus"/>. Guarda
    /// a un archivo propio (nunca las preferencias de Unity): <see cref="Tick"/> guarda tras un segundo sin cambios,
    /// <see cref="Flush"/> guarda ya. Se usa desde el hilo principal.
    /// </summary>
    // G2a (Integrador): también IAudioVolume e IScreenShakeScale, puertos aditivos aprobados (pedidos 1 y 2 de WP-14).
    public sealed class SettingsService : IEffectTuning, ICueScalers, IAchievementStore, IAudioVolume, IScreenShakeScale
    {
        private readonly SettingsRepository _repository;
        private readonly SettingsData _data;
        private readonly Dictionary<string, int> _index;
        private readonly bool[] _flashing;
        private readonly CueScalerTable _scalers;
        private ICueBus _bus;
        private bool _dirty;
        private float _dirtySeconds;
        private QualityProfile _autoLevel = QualityProfile.High;

        /// <summary>Cualquier cambio.</summary>
        public event Action Changed;

        /// <summary>Cambió un efecto (código).</summary>
        public event Action<string> EffectChanged;

        /// <summary>Datos ya validados. <paramref name="status"/> es lo que informó la carga.</summary>
        public SettingsService(SettingsRepository repository, SettingsData data, LoadStatus status)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _data = data ?? throw new ArgumentNullException(nameof(data));
            SettingsValidator.Sanitize(_data);
            LoadStatus = status;
            _index = new Dictionary<string, int>(EffectRoster.Count);
            _flashing = new bool[EffectRoster.Count];
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                string code = EffectRoster.At(i).Code;
                _index.Add(code, i);
                _flashing[i] = EffectFlash.IsFlashing(code);
            }

            _scalers = SettingsCueScalers.Build();
        }

        /// <summary>Carga el archivo y arma el servicio.</summary>
        public static SettingsService Load(SettingsRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException(nameof(repository));
            }

            SettingsData data = repository.Load(out LoadStatus status);
            return new SettingsService(repository, data, status);
        }

        /// <summary>Cómo resultó la carga.</summary>
        public LoadStatus LoadStatus { get; }

        /// <summary>true si hay cambios sin guardar.</summary>
        public bool IsDirty => _dirty;

        /// <summary>Bus del ámbito donde se publican los cues de ajustes. null = no se publica.</summary>
        public void AttachBus(ICueBus bus)
        {
            _bus = bus;
        }

        // ---- IEffectTuning ---------------------------------------------------------------------------------------

        /// <summary>Un código desconocido cuenta como encendido: la compuerta no apaga lo que no conoce.</summary>
        public bool IsEnabled(string effectCode)
        {
            return effectCode == null || !_index.TryGetValue(effectCode, out int i) || _data.effects[i].enabled;
        }

        /// <summary>Intensidad efectiva: la elegida, con tope si "reducir destellos" y es un efecto con destellos. Desconocido: 1.</summary>
        public float Intensity(string effectCode)
        {
            if (effectCode == null || !_index.TryGetValue(effectCode, out int i))
            {
                return 1f;
            }

            return EffectiveIntensity(i);
        }

        private float EffectiveIntensity(int i)
        {
            float v = _data.effects[i].intensity;
            if (_data.accessibility.reduceFlashes && _flashing[i] && v > SettingsLimits.FlashCap)
            {
                return SettingsLimits.FlashCap;
            }

            return v;
        }

        /// <summary>Intensidad elegida por el jugador, sin el tope de accesibilidad (la que muestra el panel).</summary>
        public float UserIntensity(string effectCode)
        {
            return effectCode != null && _index.TryGetValue(effectCode, out int i) ? _data.effects[i].intensity : 1f;
        }

        public bool SetEnabled(string effectCode, bool enabled)
        {
            if (effectCode == null || !_index.TryGetValue(effectCode, out int i))
            {
                return false;
            }

            if (_data.effects[i].enabled != enabled)
            {
                _data.effects[i].enabled = enabled;
                EffectTouched(i);
            }

            return true;
        }

        /// <summary>Fija la intensidad (se limita a 0 a 1,5). false si el código no existe o el valor no es un número.</summary>
        public bool SetIntensity(string effectCode, float intensity)
        {
            if (effectCode == null || !_index.TryGetValue(effectCode, out int i) || float.IsNaN(intensity) || float.IsInfinity(intensity))
            {
                return false;
            }

            float v = Mathf.Clamp(intensity, SettingsLimits.MinIntensity, SettingsLimits.MaxIntensity);
            if (!_data.effects[i].intensity.Equals(v))
            {
                _data.effects[i].intensity = v;
                EffectTouched(i);
            }

            return true;
        }

        /// <summary>Un efecto vuelve a encendido al 100 %.</summary>
        public bool ResetEffect(string effectCode)
        {
            if (effectCode == null || !_index.TryGetValue(effectCode, out int i))
            {
                return false;
            }

            EffectSettingData e = _data.effects[i];
            if (!e.enabled || !e.intensity.Equals(1f))
            {
                e.enabled = true;
                e.intensity = 1f;
                EffectTouched(i);
            }

            return true;
        }

        /// <summary>Interruptor de un efecto de cursada ("CU-01".."CU-10"). Un código desconocido cuenta como encendido.</summary>
        public bool CursadaEnabled(string code)
        {
            int i = CursadaSwitches.IndexOf(code);
            return i < 0 || (_data.cursadaOffMask & (1 << i)) == 0;
        }

        public void SetCursadaEnabled(string code, bool enabled)
        {
            int i = CursadaSwitches.IndexOf(code);
            if (i < 0)
            {
                return;
            }

            int mask = enabled ? _data.cursadaOffMask & ~(1 << i) : _data.cursadaOffMask | (1 << i);
            if (mask != _data.cursadaOffMask)
            {
                _data.cursadaOffMask = mask;
                Touched();
            }
        }

        /// <summary>Grupos de efectos de campo apagados (bit por grupo).</summary>
        public int CampoOffMask => _data.campoOffMask;

        /// <summary>Intensidad de los efectos de campo (0 a 1).</summary>
        public float CampoIntensity => _data.campoIntensity;

        public void SetCampoIntensity(float value)
        {
            Set(ref _data.campoIntensity, value, 0f, 1f);
        }

        /// <summary>Un grupo desconocido cuenta como encendido.</summary>
        public bool CampoGroupEnabled(int group)
        {
            return group < 0 || group >= CampoSwitches.Count || (_data.campoOffMask & (1 << group)) == 0;
        }

        public void SetCampoGroupEnabled(int group, bool enabled)
        {
            if (group < 0 || group >= CampoSwitches.Count)
            {
                return;
            }

            int mask = enabled ? _data.campoOffMask & ~(1 << group) : _data.campoOffMask | (1 << group);
            if (mask != _data.campoOffMask)
            {
                _data.campoOffMask = mask;
                Touched();
            }
        }

        /// <summary>Los 39 efectos vuelven a encendido al 100 %, y los 10 de cursada y los de campo a encendidos.</summary>
        public void ResetAllEffects()
        {
            for (int c = 0; c < CursadaSwitches.Count; c++)
            {
                SetCursadaEnabled(CursadaSwitches.Code(c), true);
            }

            for (int g = 0; g < CampoSwitches.Count; g++)
            {
                SetCampoGroupEnabled(g, true);
            }

            SetCampoIntensity(1f);
            for (int i = 0; i < _data.effects.Count; i++)
            {
                ResetEffect(_data.effects[i].code);
            }
        }

        // ---- ICueScalers -----------------------------------------------------------------------------------------

        public bool TryScale<T>(in T cue, float intensity, out T scaled) where T : struct, ICue
        {
            return _scalers.TryScale(in cue, intensity, out scaled);
        }

        public bool IsRelease<T>(in T cue) where T : struct, ICue
        {
            return _scalers.IsRelease(in cue);
        }

        /// <summary>La tabla (para que las pruebas y el Integrador vean qué tipos cubre).</summary>
        public CueScalerTable Scalers => _scalers;

        // ---- IAchievementStore -----------------------------------------------------------------------------------

        public int UnlockedMask => _data.unlockedMask;

        public bool MarkUnlocked(AchievementId id)
        {
            int bit = 1 << (int)id;
            if ((int)id < 0 || (int)id >= SettingsDefaults.AchievementCount || (_data.unlockedMask & bit) != 0)
            {
                return false;
            }

            _data.unlockedMask |= bit;
            Touched();
            Flush();
            return true;
        }

        public void ResetAll()
        {
            if (_data.unlockedMask != 0)
            {
                _data.unlockedMask = 0;
                Touched();
                Flush();
            }
        }

        // ---- General, calidad, sonido, accesibilidad -------------------------------------------------------------

        public bool IntegrationEnabled
        {
            get => _data.integrationEnabled;
            set
            {
                if (_data.integrationEnabled != value)
                {
                    _data.integrationEnabled = value;
                    Touched();
                }
            }
        }

        /// <summary>Perfil elegido (puede ser Auto).</summary>
        public QualityProfile Quality => _data.quality;

        /// <summary>Perfil que rige ahora: el elegido, o el del juego si es Auto.</summary>
        public QualityProfile EffectiveQuality => _data.quality == QualityProfile.Auto ? _autoLevel : _data.quality;

        /// <summary>
        /// Elige el perfil y aplica sus valores a rendimiento y escala de render (el jugador puede retocarlos después).
        /// </summary>
        public void SetQuality(QualityProfile profile)
        {
            if (!Enum.IsDefined(typeof(QualityProfile), profile))
            {
                return;
            }

            _data.quality = profile;
            QualityPresets.Apply(EffectiveQuality, _data);
            Touched();
        }

        /// <summary>
        /// Nivel de calidad del juego (Baja, Media o Alta; Auto se ignora). Si el perfil es Auto, cambia el rendimiento
        /// en consecuencia. Lo llama el adaptador que escucha <c>GraficosCambiaron</c>.
        /// </summary>
        public void SetAutomaticLevel(QualityProfile level)
        {
            if (level == QualityProfile.Auto || !Enum.IsDefined(typeof(QualityProfile), level) || level == _autoLevel)
            {
                return;
            }

            _autoLevel = level;
            if (_data.quality == QualityProfile.Auto)
            {
                QualityPresets.Apply(level, _data);
                Touched();
            }
        }

        public float RenderScale => _data.renderScale;

        public void SetRenderScale(float value)
        {
            Set(ref _data.renderScale, value, SettingsLimits.MinRenderScale, SettingsLimits.MaxRenderScale);
        }

        /// <summary>Volumen de nuestros sonidos (0 a 1): lo aplica el servicio de audio sobre el volumen de cada voz.</summary>
        public float MasterVolume => _data.masterVolume;

        public void SetMasterVolume(float value)
        {
            Set(ref _data.masterVolume, value, 0f, 1f);
        }

        public float ParticleBudget => _data.performance.particleBudget;

        public void SetParticleBudget(float value)
        {
            Set(ref _data.performance.particleBudget, value, SettingsLimits.MinParticleBudget, SettingsLimits.MaxParticleBudget);
        }

        public int MaxDecals => _data.performance.maxDecals;

        public void SetMaxDecals(int value)
        {
            int v = Mathf.Clamp(value, SettingsLimits.MinDecals, SettingsLimits.MaxDecals);
            if (_data.performance.maxDecals != v)
            {
                _data.performance.maxDecals = v;
                Touched();
            }
        }

        public float PrecipitationDensity => _data.performance.precipitationDensity;

        public void SetPrecipitationDensity(float value)
        {
            Set(ref _data.performance.precipitationDensity, value, SettingsLimits.MinPrecipitation, SettingsLimits.MaxPrecipitation);
        }

        public int OutlineBudget => _data.performance.outlineBudget;

        public void SetOutlineBudget(int value)
        {
            int v = Mathf.Clamp(value, SettingsLimits.MinOutlineBudget, SettingsLimits.MaxOutlineBudget);
            if (_data.performance.outlineBudget != v)
            {
                _data.performance.outlineBudget = v;
                Touched();
            }
        }

        public bool ReduceFlashes => _data.accessibility.reduceFlashes;

        /// <summary>Activa o no el tope de destellos; republica el estado de los efectos Pantalla/Permanente afectados.</summary>
        public void SetReduceFlashes(bool value)
        {
            if (_data.accessibility.reduceFlashes == value)
            {
                return;
            }

            _data.accessibility.reduceFlashes = value;
            for (int i = 0; i < _flashing.Length; i++)
            {
                if (_flashing[i])
                {
                    EffectTouched(i);
                }
            }

            Touched();
        }

        /// <summary>Escala del temblor de pantalla (0 a 1): la aplica quien consume <c>CameraShakeCue</c>.</summary>
        public float ShakeScale => _data.accessibility.shakeScale;

        public void SetShakeScale(float value)
        {
            Set(ref _data.accessibility.shakeScale, value, 0f, 1f);
        }

        // ---- Outline ---------------------------------------------------------------------------------------------

        public bool OutlineEnabled => _data.outline.enabled;

        public void SetOutlineEnabled(bool value)
        {
            if (_data.outline.enabled != value)
            {
                _data.outline.enabled = value;
                OutlineTouched();
            }
        }

        public float OutlineWidth => _data.outline.width;

        public void SetOutlineWidth(float value)
        {
            if (SetCore(ref _data.outline.width, value, SettingsLimits.MinOutlineWidth, SettingsLimits.MaxOutlineWidth))
            {
                OutlineTouched();
            }
        }

        public bool OutlineThroughWalls => _data.outline.throughWalls;

        public void SetOutlineThroughWalls(bool value)
        {
            if (_data.outline.throughWalls != value)
            {
                _data.outline.throughWalls = value;
                OutlineTouched();
            }
        }

        public float OutlineMaxDistance => _data.outline.maxDistance;

        public void SetOutlineMaxDistance(float value)
        {
            if (SetCore(ref _data.outline.maxDistance, value, SettingsLimits.MinOutlineDistance, SettingsLimits.MaxOutlineDistance))
            {
                OutlineTouched();
            }
        }

        public OutlinePalette Palette => _data.outline.palette;

        public void SetPalette(OutlinePalette palette)
        {
            if (Enum.IsDefined(typeof(OutlinePalette), palette) && _data.outline.palette != palette)
            {
                _data.outline.palette = palette;
                OutlineTouched();
            }
        }

        public bool OutlineVisible(OutlineCategory category)
        {
            return TryCategory(category, out OutlineCategorySettingData c) && c.visible;
        }

        public bool SetOutlineVisible(OutlineCategory category, bool visible)
        {
            if (!TryCategory(category, out OutlineCategorySettingData c))
            {
                return false;
            }

            if (c.visible != visible)
            {
                c.visible = visible;
                OutlineTouched();
            }

            return true;
        }

        /// <summary>Color efectivo: el propio si lo hay (con su alfa); si no, el de la paleta.</summary>
        public Color OutlineColor(OutlineCategory category)
        {
            if (TryCategory(category, out OutlineCategorySettingData c) && c.useCustomColor)
            {
                return c.color;
            }

            return SettingsDefaults.PaletteColor(_data.outline.palette, category);
        }

        public bool SetOutlineColor(OutlineCategory category, Color color)
        {
            if (!TryCategory(category, out OutlineCategorySettingData c) || !IsFinite(color))
            {
                return false;
            }

            Color clamped = new Color(Mathf.Clamp01(color.r), Mathf.Clamp01(color.g), Mathf.Clamp01(color.b), Mathf.Clamp01(color.a));
            if (!c.useCustomColor || c.color != clamped)
            {
                c.useCustomColor = true;
                c.color = clamped;
                OutlineTouched();
            }

            return true;
        }

        /// <summary>La categoría vuelve al color de la paleta.</summary>
        public bool ResetOutlineColor(OutlineCategory category)
        {
            if (!TryCategory(category, out OutlineCategorySettingData c))
            {
                return false;
            }

            if (c.useCustomColor)
            {
                c.useCustomColor = false;
                OutlineTouched();
            }

            return true;
        }

        /// <summary>El cue de estilo de una categoría con los ajustes de ahora.</summary>
        public OutlineStyleCue OutlineStyle(OutlineCategory category)
        {
            bool visible = _data.outline.enabled && OutlineVisible(category);
            return new OutlineStyleCue(
                category, OutlineColor(category), visible, _data.outline.width, _data.outline.throughWalls, _data.outline.maxDistance);
        }

        // ---- Publicación y guardado ------------------------------------------------------------------------------

        /// <summary>
        /// Publica el estado actual: un <see cref="EffectTuningCue"/> por efecto Permanente o Pantalla y un
        /// <see cref="OutlineStyleCue"/> por categoría. Se llama una vez al armar el ámbito, cuando las vistas ya
        /// escuchan.
        /// </summary>
        public void PublishAll()
        {
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                PublishTuning(i);
            }

            PublishOutline();
        }

        /// <summary>Todo vuelve a fábrica (efectos, outline, calidad, sonido, accesibilidad). Los logros quedan.</summary>
        public void ResetToDefaults()
        {
            SettingsData fresh = SettingsDefaults.Create();
            _data.integrationEnabled = fresh.integrationEnabled;
            _data.quality = fresh.quality;
            _data.renderScale = fresh.renderScale;
            _data.masterVolume = fresh.masterVolume;
            _data.effects.Clear();
            _data.effects.AddRange(fresh.effects);
            _data.outline = fresh.outline;
            _data.performance = fresh.performance;
            _data.accessibility = fresh.accessibility;
            _data.cursadaOffMask = 0;
            _data.campoOffMask = 0;
            _data.campoIntensity = 1f;
            QualityPresets.Apply(EffectiveQuality, _data);
            Touched();
            PublishAll();
        }

        /// <summary>Avanza el reloj sin escala; guarda si lleva <see cref="SettingsLimits.SaveDebounceSeconds"/> con cambios.</summary>
        public void Tick(float unscaledDeltaSeconds)
        {
            if (!_dirty)
            {
                return;
            }

            _dirtySeconds += unscaledDeltaSeconds > 0f ? unscaledDeltaSeconds : 0f;
            if (_dirtySeconds >= SettingsLimits.SaveDebounceSeconds)
            {
                Flush();
            }
        }

        /// <summary>Guarda ya si hay cambios. true si quedó guardado (o no había nada que guardar).</summary>
        public bool Flush()
        {
            if (!_dirty)
            {
                return true;
            }

            if (!_repository.Save(_data))
            {
                return false;
            }

            _dirty = false;
            _dirtySeconds = 0f;
            return true;
        }

        // ---- Internos --------------------------------------------------------------------------------------------

        private void EffectTouched(int i)
        {
            Touched();
            PublishTuning(i);
            EffectChanged?.Invoke(_data.effects[i].code);
        }

        private void OutlineTouched()
        {
            Touched();
            PublishOutline();
        }

        private void Touched()
        {
            _dirty = true;
            _dirtySeconds = 0f;
            Changed?.Invoke();
        }

        private void PublishTuning(int i)
        {
            if (_bus == null || EffectRoster.At(i).Control == EffectControlKind.Event)
            {
                return;
            }

            _bus.Publish(new EffectTuningCue(EffectRoster.At(i).Number, _data.effects[i].enabled, EffectiveIntensity(i)));
        }

        private void PublishOutline()
        {
            if (_bus == null)
            {
                return;
            }

            for (int i = 0; i < SettingsDefaults.OutlineCategories.Length; i++)
            {
                _bus.Publish(OutlineStyle(SettingsDefaults.OutlineCategories[i]));
            }
        }

        private bool TryCategory(OutlineCategory category, out OutlineCategorySettingData found)
        {
            List<OutlineCategorySettingData> list = _data.outline.categories;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].category == category)
                {
                    found = list[i];
                    return true;
                }
            }

            found = null;
            return false;
        }

        private void Set(ref float field, float value, float min, float max)
        {
            if (SetCore(ref field, value, min, max))
            {
                Touched();
            }
        }

        private static bool SetCore(ref float field, float value, float min, float max)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return false;
            }

            float v = Mathf.Clamp(value, min, max);
            if (field.Equals(v))
            {
                return false;
            }

            field = v;
            return true;
        }

        private static bool IsFinite(Color c)
        {
            return !(float.IsNaN(c.r) || float.IsNaN(c.g) || float.IsNaN(c.b) || float.IsNaN(c.a)
                     || float.IsInfinity(c.r) || float.IsInfinity(c.g) || float.IsInfinity(c.b) || float.IsInfinity(c.a));
        }
    }
}
