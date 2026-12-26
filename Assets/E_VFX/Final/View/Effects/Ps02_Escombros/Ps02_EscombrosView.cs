// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Vista de escombros por material (PS-02). Tiene una instancia hija del mismo <c>PS-02_Escombros.vfx</c> por familia
    /// (Concrete, Wood, Dirt, Metal, Glass): la malla de una salida de VFX no puede cambiar por evento. Al enlazarse fija en
    /// cada instancia las propiedades de su <see cref="Ps02_DebrisProfile"/>; con cada <see cref="DebrisBurstCue"/> elige la
    /// instancia del material (Grass y Snow → Dirt; Flesh y Water no emiten), fija origen, dirección, cantidades y alturas
    /// del piso y manda el evento <c>Estallar</c>. Después escribe la edad de fragmentos, chispas y polvo y el calor de los
    /// trozos (el DSL no tiene operadores de edad). La altura del piso es la Y de mundo de esta vista: el builder la apoya
    /// en el piso. <see cref="WindCue"/> empuja polvo y fragmentos. <c>OnReset</c> reinicia las instancias (0 partículas).
    /// Ola 5 (REV-B §17): el polvo vive lo que dice su perfil (2 a 4 s, propiedades VidaPolvoMin/Max); la edad que recibe
    /// VFX_Humo se sostiene baja casi toda la vida (<see cref="Ps02_EscombrosMath.DustShaderAge"/>: ese shader lo erosiona
    /// y lo aclara hacia gris con la edad, y a la mitad ya no quedaba nada) y el color va en lineal
    /// (<see cref="Ps02_EscombrosMath.ToLinear"/>: un Color pasado como Vector4 al VFX se lee lineal y salía lavado, L27).
    /// </summary>
    public sealed class Ps02_EscombrosView : CueViewBehaviour
    {
        private static readonly int EstallarId = Shader.PropertyToID("Estallar");
        private static readonly int OrigenId = Shader.PropertyToID("OrigenEstallido");
        private static readonly int DireccionId = Shader.PropertyToID("DireccionEstallido");
        private static readonly int FocoId = Shader.PropertyToID("FocoDireccion");
        private static readonly int VelocidadMinimaId = Shader.PropertyToID("VelocidadMinima");
        private static readonly int VelocidadMaximaId = Shader.PropertyToID("VelocidadMaxima");
        private static readonly int GravedadId = Shader.PropertyToID("Gravedad");
        private static readonly int AlturaSueloId = Shader.PropertyToID("AlturaSuelo");
        private static readonly int AlturaApoyoId = Shader.PropertyToID("AlturaApoyoTrozos");
        private static readonly int ReboteId = Shader.PropertyToID("Rebote");
        private static readonly int MallaId = Shader.PropertyToID("MallaEscombro");
        private static readonly int ColorEscombroId = Shader.PropertyToID("ColorEscombro");
        private static readonly int CalorId = Shader.PropertyToID("CalorTrozos");
        private static readonly int CantidadTrozosId = Shader.PropertyToID("CantidadTrozos");
        private static readonly int EscalaTrozosId = Shader.PropertyToID("EscalaTrozos");
        private static readonly int CantidadFragmentosId = Shader.PropertyToID("CantidadFragmentos");
        private static readonly int ColorFragmentoId = Shader.PropertyToID("ColorFragmento");
        private static readonly int EdadFragmentosId = Shader.PropertyToID("EdadFragmentos");
        private static readonly int CantidadChispasId = Shader.PropertyToID("CantidadChispas");
        private static readonly int ColorChispaId = Shader.PropertyToID("ColorChispa");
        private static readonly int EdadChispasId = Shader.PropertyToID("EdadChispas");
        private static readonly int CantidadPolvoId = Shader.PropertyToID("CantidadPolvo");
        private static readonly int ColorPolvoId = Shader.PropertyToID("ColorPolvo");
        private static readonly int EdadPolvoId = Shader.PropertyToID("EdadPolvo");
        private static readonly int EscalaPolvoId = Shader.PropertyToID("EscalaPolvo");
        private static readonly int VidaPolvoMinId = Shader.PropertyToID("VidaPolvoMin");
        private static readonly int VidaPolvoMaxId = Shader.PropertyToID("VidaPolvoMax");
        private static readonly int VientoId = Shader.PropertyToID("Viento");

        [SerializeField] private Ps02_EscombrosViewConfig config;

        [Tooltip("Una instancia por familia, en el orden de Ps02_EscombrosViewConfig.Families(): Concrete, Wood, Dirt, Metal, Glass.")]
        [SerializeField] private VisualEffect[] instances = new VisualEffect[0];

        [Tooltip("Opcional: renderers de los objetos que se rompen; el que está a menos de HideSourceRadius del punto de una ráfaga se oculta hasta el reset.")]
        [SerializeField] private Renderer[] sources = new Renderer[0];

        private Burst[] _bursts = new Burst[0];

        /// <summary>Config asignada.</summary>
        public Ps02_EscombrosViewConfig Config => config;

        /// <summary>Familia de la última ráfaga emitida (para tests); null si no hubo.</summary>
        public SurfaceKind? LastBurstFamily { get; private set; }

        /// <summary>Ráfagas emitidas desde el último reset (para tests).</summary>
        public int BurstCount { get; private set; }

        /// <summary>Para builders: config e instancias (en el orden de las familias).</summary>
        public void Configure(Ps02_EscombrosViewConfig viewConfig, VisualEffect[] familyInstances)
        {
            config = viewConfig;
            instances = familyInstances ?? new VisualEffect[0];
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
#endif
        }

        /// <summary>Para builders: objetos que se ocultan cuando estallan (opcional).</summary>
        public void SetSources(Renderer[] sourceRenderers)
        {
            sources = sourceRenderers ?? new Renderer[0];
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
#endif
        }

        /// <summary>Instancia de esa familia (null si no hay).</summary>
        public VisualEffect InstanceOf(SurfaceKind family)
        {
            int index = IndexOf(family);
            return index >= 0 && index < instances.Length ? instances[index] : null;
        }

        protected override void OnBind()
        {
            if (config == null)
            {
                Context.Log.Error(name + ": falta Ps02_EscombrosViewConfig.");
            }

            _bursts = new Burst[instances.Length];
            for (int i = 0; i < _bursts.Length; i++)
            {
                _bursts[i] = new Burst();
            }

            Listen<DebrisBurstCue>(OnDebris);
            Listen<WindCue>(OnWind);
            OnReset();
        }

        protected override void OnReset()
        {
            LastBurstFamily = null;
            BurstCount = 0;
            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i] != null)
                {
                    sources[i].enabled = true;
                }
            }

            SurfaceKind[] families = Ps02_EscombrosViewConfig.Families();
            for (int i = 0; i < instances.Length; i++)
            {
                VisualEffect vfx = instances[i];
                if (vfx == null)
                {
                    continue;
                }

                vfx.Reinit();
                if (i < _bursts.Length)
                {
                    _bursts[i].Active = false;
                    _bursts[i].Hot = false;
                }

                Ps02_DebrisProfile profile = config != null && i < families.Length ? config.ProfileOf(families[i]) : null;
                ApplyProfile(vfx, profile);
                WriteAges(vfx, 1f, 1f, 1f, 0f);
                SetVector(vfx, VientoId, Vector3.zero);
            }
        }

        protected override void OnUnbind()
        {
            for (int i = 0; i < instances.Length; i++)
            {
                if (instances[i] != null)
                {
                    instances[i].Reinit();
                }
            }
        }

        private void OnDebris(in DebrisBurstCue cue)
        {
            if (config == null || !Ps02_EscombrosViewConfig.TryFamilyOf(cue.Material, out SurfaceKind family))
            {
                return;
            }

            int index = IndexOf(family);
            VisualEffect vfx = index >= 0 && index < instances.Length ? instances[index] : null;
            Ps02_DebrisProfile profile = config.ProfileOf(family);
            if (vfx == null || profile == null)
            {
                return;
            }

            float floor = transform.position.y;
            float factor = Ps02_EscombrosMath.AmountFactor(cue.Amount01, config.MinAmountFactor);
            int sparks = Ps02_EscombrosMath.Count(profile.Sparks, factor) + (cue.Hot ? Ps02_EscombrosMath.Count(config.HotExtraSparks, factor) : 0);
            // INT-3: los slots de posición del .vfx están en espacio LOCAL (el sistema es de mundo): Unity les suma el
            // transform de la instancia. Con la estación lejos del origen las partículas salían al doble de distancia
            // (vivas pero fuera de cuadro). Se pasan en local de la instancia.
            Transform space = vfx.transform;
            SetVector(vfx, OrigenId, space.InverseTransformPoint(cue.Position));
            SetVector(vfx, DireccionId, cue.Direction.sqrMagnitude > 1e-8f ? cue.Direction.normalized : Vector3.up);
            SetFloat(vfx, CantidadTrozosId, Ps02_EscombrosMath.Count(profile.Chunks, factor));
            SetFloat(vfx, CantidadFragmentosId, Ps02_EscombrosMath.Count(profile.Fragments, factor));
            SetFloat(vfx, CantidadPolvoId, Ps02_EscombrosMath.Count(profile.Dust, factor));
            SetFloat(vfx, CantidadChispasId, sparks);
            SetFloat(vfx, AlturaSueloId, space.InverseTransformPoint(new Vector3(cue.Position.x, floor, cue.Position.z)).y);
            SetFloat(vfx, AlturaApoyoId, space.InverseTransformPoint(new Vector3(cue.Position.x, floor + profile.RestOffset, cue.Position.z)).y);
            WriteAges(vfx, 0f, 0f, 0f, cue.Hot ? 1f : 0f);
            vfx.SendEvent(EstallarId);

            HideSourcesNear(cue.Position);
            Burst burst = _bursts[index];
            burst.Active = true;
            burst.Hot = cue.Hot;
            burst.Start = Context.Clock.Time;
            burst.DustSeconds = profile.DustLifeMax;
            LastBurstFamily = family;
            BurstCount++;
        }

        private void OnWind(in WindCue cue)
        {
            if (config == null)
            {
                return;
            }

            Vector3 wind = cue.Direction * (Mathf.Clamp01(cue.Strength01) * (1f + Mathf.Clamp01(cue.Gust01)) * config.WindAcceleration);
            for (int i = 0; i < instances.Length; i++)
            {
                if (instances[i] != null)
                {
                    SetVector(instances[i], VientoId, wind);
                }
            }
        }

        private float _lastClock = float.NaN;

        private void Update()
        {
            if (!IsBound || config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            // INT-3: los VFX avanzan con el reloj del ámbito (ver VfxClockStep); en batch el tiempo real no alcanza.
            float delta = float.IsNaN(_lastClock) ? 0f : now - _lastClock;
            _lastClock = now;
            for (int i = 0; i < instances.Length; i++)
            {
                VfxClockStep.Advance(instances[i], delta);
            }

            for (int i = 0; i < _bursts.Length && i < instances.Length; i++)
            {
                Burst burst = _bursts[i];
                if (!burst.Active || instances[i] == null)
                {
                    continue;
                }

                float elapsed = now - burst.Start;
                float fragments = Ps02_EscombrosMath.Age(elapsed, config.FragmentLifeSeconds);
                float sparks = Ps02_EscombrosMath.Age(elapsed, config.SparkLifeSeconds);
                float dust = Ps02_EscombrosMath.Age(elapsed, burst.DustSeconds);
                float dustShader = Ps02_EscombrosMath.DustShaderAge(dust, config.DustHoldFraction, config.DustHoldAge, config.DustEndAge);
                float heat = burst.Hot ? Ps02_EscombrosMath.Heat(elapsed, config.HotCoolSeconds, config.HotCoolPower) : 0f;
                WriteAges(instances[i], fragments, sparks, dustShader, heat);
                if (fragments >= 1f && sparks >= 1f && dust >= 1f && heat <= 0f)
                {
                    burst.Active = false;
                }
            }
        }

        private void HideSourcesNear(Vector3 point)
        {
            float radius = config.HideSourceRadius;
            for (int i = 0; i < sources.Length; i++)
            {
                Renderer source = sources[i];
                if (source != null && (source.bounds.center - point).sqrMagnitude <= radius * radius)
                {
                    source.enabled = false;
                }
            }
        }

        private void ApplyProfile(VisualEffect vfx, Ps02_DebrisProfile profile)
        {
            if (profile == null)
            {
                return;
            }

            if (profile.DebrisMesh != null && vfx.HasMesh(MallaId))
            {
                vfx.SetMesh(MallaId, profile.DebrisMesh);
            }

            SetColor(vfx, ColorEscombroId, profile.DebrisColor);
            SetColor(vfx, ColorFragmentoId, profile.FragmentColor);
            SetColor(vfx, ColorPolvoId, Ps02_EscombrosMath.ToLinear(profile.DustColor));
            SetColor(vfx, ColorChispaId, profile.SparkColor);
            SetFloat(vfx, FocoId, profile.DirectionFocus);
            SetFloat(vfx, VelocidadMinimaId, profile.MinSpeed);
            SetFloat(vfx, VelocidadMaximaId, Mathf.Max(profile.MinSpeed, profile.MaxSpeed));
            SetVector(vfx, GravedadId, new Vector3(0f, -profile.Gravity, 0f));
            SetFloat(vfx, ReboteId, profile.Bounce);
            SetFloat(vfx, EscalaTrozosId, profile.ChunkScale);
            SetFloat(vfx, EscalaPolvoId, profile.DustScale);
            SetFloat(vfx, VidaPolvoMinId, profile.DustLifeMin);
            SetFloat(vfx, VidaPolvoMaxId, profile.DustLifeMax);
            float floor = transform.position.y;
            Vector3 at = transform.position;   // INT-3: en local de la instancia (ver OnDebris)
            SetFloat(vfx, AlturaSueloId, vfx.transform.InverseTransformPoint(new Vector3(at.x, floor, at.z)).y);
            SetFloat(vfx, AlturaApoyoId, vfx.transform.InverseTransformPoint(new Vector3(at.x, floor + profile.RestOffset, at.z)).y);
        }

        private static void WriteAges(VisualEffect vfx, float fragments, float sparks, float dust, float heat)
        {
            SetFloat(vfx, EdadFragmentosId, fragments);
            SetFloat(vfx, EdadChispasId, sparks);
            SetFloat(vfx, EdadPolvoId, dust);
            SetFloat(vfx, CalorId, heat);
        }

        private static void SetFloat(VisualEffect vfx, int id, float value)
        {
            if (vfx.HasFloat(id))
            {
                vfx.SetFloat(id, value);
            }
        }

        private static void SetVector(VisualEffect vfx, int id, Vector3 value)
        {
            if (vfx.HasVector3(id))
            {
                vfx.SetVector3(id, value);
            }
        }

        private static void SetColor(VisualEffect vfx, int id, Color value)
        {
            // Las propiedades Color del VFX se leen como Vector4.
            if (vfx.HasVector4(id))
            {
                vfx.SetVector4(id, value);
            }
        }

        private static int IndexOf(SurfaceKind family)
        {
            SurfaceKind[] families = Ps02_EscombrosViewConfig.Families();
            for (int i = 0; i < families.Length; i++)
            {
                if (families[i] == family)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Estado de la última ráfaga de una instancia.</summary>
        private sealed class Burst
        {
            public bool Active;
            public bool Hot;
            public float Start;
            public float DustSeconds = 1f;
        }
    }

    /// <summary>Cuentas puras de la vista de escombros (se prueban en EditMode sin Unity).</summary>
    public static class Ps02_EscombrosMath
    {
        /// <summary>Factor de cantidad: de <paramref name="minFactor"/> (Amount01 = 0) a 1 (Amount01 = 1).</summary>
        public static float AmountFactor(float amount01, float minFactor)
        {
            return Mathf.Lerp(Mathf.Clamp01(minFactor), 1f, Mathf.Clamp01(amount01));
        }

        /// <summary>Cantidad entera de partículas (redondeada, nunca negativa).</summary>
        public static int Count(int baseCount, float factor)
        {
            return Mathf.Max(0, Mathf.RoundToInt(baseCount * Mathf.Max(0f, factor)));
        }

        /// <summary>Edad normalizada 0..1 de algo que vive <paramref name="lifeSeconds"/>.</summary>
        public static float Age(float elapsed, float lifeSeconds)
        {
            return lifeSeconds > 1e-5f ? Mathf.Clamp01(elapsed / lifeSeconds) : 1f;
        }

        /// <summary>Calor que se enfría: (1 - t)^potencia, con t = elapsed / coolSeconds; 0 al terminar.</summary>
        public static float Heat(float elapsed, float coolSeconds, float power)
        {
            float t = coolSeconds > 1e-5f ? Mathf.Clamp01(elapsed / coolSeconds) : 1f;
            return Mathf.Pow(1f - t, Mathf.Max(0.1f, power));
        }

        /// <summary>
        /// Ola 5: Edad Normalizada para VFX_Humo a partir de la vida real del polvo (0..1). Ese shader corta la partícula
        /// con Smoothstep(edad, edad + 0,2) sobre ruido x forma y aclara el color hacia gris con la edad: con la edad real, a
        /// la mitad de la vida ya no quedaba polvo. Sube lento hasta <paramref name="holdAge"/> durante
        /// <paramref name="holdFraction"/> de la vida (nube densa y del color del material) y después hasta
        /// <paramref name="endAge"/> (se deshace).
        /// </summary>
        public static float DustShaderAge(float life01, float holdFraction, float holdAge, float endAge)
        {
            float t = Mathf.Clamp01(life01);
            float hold = Mathf.Clamp(holdFraction, 0.05f, 0.95f);
            float low = Mathf.Clamp01(holdAge);
            float high = Mathf.Max(low, Mathf.Clamp01(endAge));
            if (t <= hold)
            {
                return low * (t / hold);
            }

            return low + (high - low) * ((t - hold) / (1f - hold));
        }

        /// <summary>
        /// Color sRGB (el que se ve) a lineal, alfa igual. Las propiedades Color del VFX se fijan como Vector4 y el shader las
        /// toma lineales: sin esto un marrón 0,5/0,37/0,24 salía beige claro (L27). Cuenta propia (sin llamadas nativas).
        /// </summary>
        public static Color ToLinear(Color srgb)
        {
            return new Color(ChannelToLinear(srgb.r), ChannelToLinear(srgb.g), ChannelToLinear(srgb.b), srgb.a);
        }

        private static float ChannelToLinear(float c)
        {
            if (c <= 0.04045f)
            {
                return c / 12.92f;
            }

            return Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);
        }
    }
}
