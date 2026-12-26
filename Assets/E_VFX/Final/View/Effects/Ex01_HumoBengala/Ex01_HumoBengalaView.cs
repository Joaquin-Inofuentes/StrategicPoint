// VFXFinal · A6 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Vista del humo de bengala (EX-01). Escucha <see cref="SignalSmokeCue"/> y <see cref="WindCue"/>: una bengala activa
    /// alquila del pool un <see cref="SignalSmokeEmitterView"/> en su posición (tope 4, recicla la más vieja), con el color
    /// de la tabla <see cref="SignalColor"/> -> color de la config; la inactiva lo apaga (Stop) y el emisor vuelve solo al
    /// pool cuando no puede quedar humo. El viento llega a todos los emisores vivos. <c>OnReset</c> devuelve todo.
    /// Prefab reutilizable: <c>Prefabs/Views/Ex01_HumoBengalaView.prefab</c> (EC-01 lo usa por ruta).
    /// </summary>
    public sealed class Ex01_HumoBengalaView : CueViewBehaviour
    {
        [SerializeField] private Ex01_HumoBengalaViewConfig config;
        [SerializeField] private SignalSmokeEmitterView emitterPrefab;

        private readonly Dictionary<int, SignalSmokeEmitterView> _byFlare = new Dictionary<int, SignalSmokeEmitterView>();
        private readonly List<SignalSmokeEmitterView> _all = new List<SignalSmokeEmitterView>();
        private readonly List<int> _scratch = new List<int>();
        private Vector3 _wind;

        public Ex01_HumoBengalaViewConfig Config => config;

        /// <summary>Viento actual (m/s), sin la subida del humo.</summary>
        public Vector3 CurrentWind => _wind;

        /// <summary>Bengalas que siguen emitiendo.</summary>
        public int EmittingCount
        {
            get
            {
                Prune();
                int count = 0;
                for (int i = 0; i < _all.Count; i++)
                {
                    if (_all[i].IsEmitting)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Emisores vivos (emitiendo o apagándose).</summary>
        public int LiveEmitters
        {
            get
            {
                Prune();
                return _all.Count;
            }
        }

        /// <summary>El emisor de una bengala (null si no hay).</summary>
        public SignalSmokeEmitterView EmitterOf(int flareId)
        {
            Prune();
            return _byFlare.TryGetValue(flareId, out SignalSmokeEmitterView emitter) ? emitter : null;
        }

        public void Configure(Ex01_HumoBengalaViewConfig viewConfig, SignalSmokeEmitterView emitter)
        {
            config = viewConfig;
            emitterPrefab = emitter;
        }

        protected override void OnBind()
        {
            if (config == null || emitterPrefab == null)
            {
                Context.Log.Warn(name + ": Ex01_HumoBengalaView sin config o sin prefab del emisor; no va a echar humo.");
            }
            else if (Context.Pools != null)
            {
                Context.Pools.Prewarm(emitterPrefab, config.Pool);
            }

            Listen<SignalSmokeCue>(OnSignalSmoke);
            Listen<WindCue>(OnWind);
            OnReset();
        }

        protected override void OnReset()
        {
            ReturnAll();   // el viento no se borra: es del ambiente
        }

        protected override void OnUnbind()
        {
            ReturnAll();
        }

        private void OnSignalSmoke(in SignalSmokeCue cue)
        {
            if (config == null || emitterPrefab == null || Context.Pools == null)
            {
                return;
            }

            Prune();
            if (!cue.Active)
            {
                if (_byFlare.TryGetValue(cue.FlareId, out SignalSmokeEmitterView stopping))
                {
                    stopping.Stop();
                    _byFlare.Remove(cue.FlareId);
                }

                return;
            }

            if (_byFlare.TryGetValue(cue.FlareId, out SignalSmokeEmitterView existing) && existing.IsEmitting)
            {
                return;   // ya está encendida
            }

            SignalSmokeEmitterView emitter = Context.Pools.Rent(emitterPrefab, cue.Position, Quaternion.identity, config.Pool);
            if (emitter == null)
            {
                return;
            }

            Ex01_SmokeSettings settings = Ex01_HumoBengalaMath.SettingsFor(config, cue.Color);
            emitter.Play(cue.FlareId, in settings, _wind);
            _byFlare[cue.FlareId] = emitter;
            if (!_all.Contains(emitter))
            {
                _all.Add(emitter);
            }
        }

        private void OnWind(in WindCue cue)
        {
            if (config == null)
            {
                return;
            }

            _wind = Ex01_HumoBengalaMath.WindVector(cue.Direction, cue.Strength01, cue.Gust01, config.WindSpeedMax);
            Prune();
            for (int i = 0; i < _all.Count; i++)
            {
                _all[i].SetWind(_wind);
            }
        }

        /// <summary>Saca los emisores que ya volvieron al pool (o fueron reciclados para otra bengala).</summary>
        private void Prune()
        {
            for (int i = _all.Count - 1; i >= 0; i--)
            {
                if (_all[i] == null || !_all[i].IsPlaying)
                {
                    _all.RemoveAt(i);
                }
            }

            _scratch.Clear();
            foreach (KeyValuePair<int, SignalSmokeEmitterView> pair in _byFlare)
            {
                if (pair.Value == null || !pair.Value.IsEmitting || pair.Value.FlareId != pair.Key)
                {
                    _scratch.Add(pair.Key);
                }
            }

            for (int i = 0; i < _scratch.Count; i++)
            {
                _byFlare.Remove(_scratch[i]);
            }
        }

        private void ReturnAll()
        {
            if (Context.Pools != null)
            {
                for (int i = _all.Count - 1; i >= 0; i--)
                {
                    if (_all[i] != null)
                    {
                        Context.Pools.Return(_all[i]);
                    }
                }
            }

            _all.Clear();
            _byFlare.Clear();
        }
    }

    /// <summary>Lo que el director le pasa a un emisor de EX-01.</summary>
    public struct Ex01_SmokeSettings
    {
        public Color SmokeColor;
        public Color SparkColor;
        public float SmokeRate;
        public float SparkRate;
        public float Buoyancy;
        public float TopHeight;
        public float SmokeLifetimeMax;
        public float ActiveSmokeAge;
        public float LightIntensity;
        public float LightRange;
        public float FlickerAmount;
        public float FlickerHz;
        public float GlowIntensity;
        public int StillFramesToPause;
    }

    /// <summary>Cálculos puros de EX-01 (sin llamadas nativas de Unity: los prueban los tests sin el Editor).</summary>
    public static class Ex01_HumoBengalaMath
    {
        /// <summary>Margen después de la vida máxima del humo para devolver el emisor.</summary>
        public const float DrainMargin = 0.5f;

        /// <summary>Segundos entre Stop y la devolución: ya no puede quedar humo vivo.</summary>
        public static float DrainSeconds(float smokeLifetimeMax)
        {
            return (smokeLifetimeMax > 0f ? smokeLifetimeMax : 7f) + DrainMargin;
        }

        /// <summary>Color de chispa y resplandor: el del humo acercado al blanco, alfa 1.</summary>
        public static Color SparkColor(Color smoke, float whiteness)
        {
            float w = whiteness > 0f ? (whiteness < 1f ? whiteness : 1f) : 0f;
            return new Color(smoke.r + (1f - smoke.r) * w, smoke.g + (1f - smoke.g) * w, smoke.b + (1f - smoke.b) * w, 1f);
        }

        /// <summary>Viento en m/s: dirección normalizada x fuerza x velocidad máxima, con la ráfaga sumando hasta 50 %.</summary>
        public static Vector3 WindVector(Vector3 direction, float strength01, float gust01, float maxSpeed)
        {
            float sq = direction.x * direction.x + direction.y * direction.y + direction.z * direction.z;
            if (!(sq > 1e-10f) || float.IsInfinity(sq))
            {
                return Vector3.zero;
            }

            float speed = Clamp01(strength01) * (maxSpeed > 0f ? maxSpeed : 0f) * (1f + 0.5f * Clamp01(gust01));
            float k = speed / Mathf.Sqrt(sq);
            return new Vector3(direction.x * k, direction.y * k, direction.z * k);
        }

        /// <summary>Fuerza sobre el humo (propiedad Viento): el viento más la subida.</summary>
        public static Vector3 SmokeForce(Vector3 wind, float buoyancy)
        {
            return new Vector3(wind.x, wind.y + (buoyancy > 0f ? buoyancy : 0f), wind.z);
        }

        /// <summary>
        /// Parpadeo de la luz y del resplandor: entre 1 - <paramref name="amount"/> y 1, dos senos de frecuencias que no
        /// se repiten y una fase por bengala (dos bengalas no parpadean igual).
        /// </summary>
        public static float Flicker(float t, int seed, float amount, float hz)
        {
            float a = Clamp01(amount);
            float w = 2f * Mathf.PI * (hz > 0f ? hz : 1f);
            float phase = seed * 1.618f;
            float wave = 0.6f * Mathf.Sin(w * t + phase) + 0.4f * Mathf.Sin(w * 2.37f * t + phase * 1.7f);   // -1..1
            return 1f - a * (0.5f + 0.5f * wave);
        }

        /// <summary>Edad del humo: la de encendida; al apagar sube hasta 1 a lo largo de la vida máxima.</summary>
        public static float SmokeAge(bool stopping, float secondsSinceStop, float activeAge, float lifetimeMax)
        {
            float active = Clamp01(activeAge);
            if (!stopping)
            {
                return active;
            }

            float k = Clamp01(secondsSinceStop / (lifetimeMax > 0f ? lifetimeMax : 7f));
            return active + (1f - active) * k;
        }

        /// <summary>Ajustes de un emisor para una bengala del color pedido.</summary>
        public static Ex01_SmokeSettings SettingsFor(Ex01_HumoBengalaViewConfig config, SignalColor color)
        {
            Color smoke = config.ColorFor(color);
            return new Ex01_SmokeSettings
            {
                SmokeColor = smoke,
                SparkColor = SparkColor(smoke, config.SparkWhiteness),
                SmokeRate = config.SmokeRate * config.Density,
                SparkRate = config.SparkRate,
                Buoyancy = config.Buoyancy,
                TopHeight = config.TopHeight,
                SmokeLifetimeMax = config.SmokeLifetimeMax,
                ActiveSmokeAge = config.ActiveSmokeAge,
                LightIntensity = config.LightIntensity,
                LightRange = config.LightRange,
                FlickerAmount = config.FlickerAmount,
                FlickerHz = config.FlickerHz,
                GlowIntensity = config.GlowIntensity,
                StillFramesToPause = config.StillFramesToPause,
            };
        }

        private static float Clamp01(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
