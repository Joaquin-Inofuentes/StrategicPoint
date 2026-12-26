// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.View;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Los 29 efectos de Fase 1 y los diez de logro en los niveles de StrategicPoint (WP-25). Componente del prefab
    /// <c>VFXF_SpRoot</c> que entra al armado por <see cref="ISpBridgeExtension"/>:
    /// <list type="number">
    /// <item>Superficies desde datos (<see cref="SurfaceRuleSet"/>).</item>
    /// <item>Capa de tramo sobre el ajuste del jugador (<see cref="SpLevelEffectTuning"/>: convivencia, tramo, Mobile).</item>
    /// <item>Antes del armado: el <c>LevelSegmentModel</c> con los perfiles de tramo (va primero: gana la clave
    /// "LevelSegment"), los instaladores de efecto de la escena y sus vistas sin objetivos.</item>
    /// <item>Después: oyente de tramo, outline de actores (<see cref="SpOutlineLinker"/> y <see cref="SpPickupOutlineProbe"/>),
    /// registro de inflamables, destruibles y soldados, intercambio de materiales por prefab y vistas dirigidas por sector.</item>
    /// </list>
    /// No tiene bucle propio: todo lo que muestrea lo hace <c>SpBridgeHost</c> por <c>SpBridgeParts</c>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpLevelEffects : MonoBehaviour, ISpBridgeExtension
    {
        public const float SegmentPeriod = 1f;
        public const float OutlinePeriod = 0.5f;
        public const float RegistrationPeriod = 1f;
        public const float SwapPeriod = 0.5f;
        public const float BinderPeriod = 1f;

        [Tooltip("Perfil de cada escena principal (lo llena SpNivelesBuilder).")]
        [SerializeField] private SpLevelSceneEntry[] scenes = Array.Empty<SpLevelSceneEntry>();

        [Tooltip("Vistas dirigidas que se instancian por sector con sus objetivos.")]
        [SerializeField] private SpTargetedViewEntry[] targetedViews = Array.Empty<SpTargetedViewEntry>();

        [Tooltip("LevelEffectProfile_Bosque, _Ruta, _Ciudad, _Aldea, _Tutorial, _Showcase.")]
        [SerializeField] private LevelEffectProfile[] profiles = Array.Empty<LevelEffectProfile>();

        [SerializeField] private PrefabSwapRuleSet swapRules;

        [SerializeField] private SurfaceRuleSet surfaceRules;

        [Tooltip("Usa materiales que TransparenciaDeOclusores no puede fundir (sólo para mirar en el editor).")]
        [SerializeField] private bool allowSwapWithoutOcclusionFade = false;

        [Tooltip("Materiales de lo que SpLevelDressing agrega al nivel (SH-OP-02, SH-OP-04, SH-TR-02, SH-EL-03).")]
        [SerializeField] private SpDressingMaterials dressing = new SpDressingMaterials();

        [Tooltip("Arma el LevelSegmentModel de WP-11 con los perfiles de tramo.")]
        [SerializeField] private bool overrideLevelSegmentSettings = true;

        private SpLevelEffectTuning _tuning;
        private IEffectTuning _portTuning;
        private SpCheckEffectsMode _mode;

        public IReadOnlyList<SpLevelSceneEntry> Scenes => scenes;

        public IReadOnlyList<SpTargetedViewEntry> TargetedViews => targetedViews;

        public IReadOnlyList<LevelEffectProfile> Profiles => profiles;

        public PrefabSwapRuleSet SwapRules => swapRules;

        public SurfaceRuleSet SurfaceRules => surfaceRules;

        public SpDressingMaterials Dressing => dressing;

        /// <summary>Partes del último armado (para los checks de WP-18).</summary>
        public SpLevelEffectsParts LastParts { get; private set; }

        /// <summary>Datos que escribe la herramienta del editor.</summary>
        public void Configure(SpLevelSceneEntry[] sceneEntries, SpTargetedViewEntry[] targeted, LevelEffectProfile[] tramoProfiles,
            PrefabSwapRuleSet swapTable, SurfaceRuleSet surfaceTable)
        {
            scenes = sceneEntries ?? Array.Empty<SpLevelSceneEntry>();
            targetedViews = targeted ?? Array.Empty<SpTargetedViewEntry>();
            profiles = tramoProfiles ?? Array.Empty<LevelEffectProfile>();
            swapRules = swapTable;
            surfaceRules = surfaceTable;
        }

        public void ConfigureDressing(SpDressingMaterials materials)
        {
            dressing = materials ?? new SpDressingMaterials();
        }

        public SurfaceClassifier CreateSurfaceClassifier()
        {
            return surfaceRules != null ? surfaceRules.CreateClassifier() : null;
        }

        public IEffectTuning DecorateTuning(IEffectTuning inner, SpCheckEffectsMode mode, string sceneName)
        {
            _mode = mode;
            SceneKind kind = ScenePlan.KindOf(sceneName);
            _tuning = mode == SpCheckEffectsMode.None || kind == SceneKind.None
                ? null
                : new SpLevelEffectTuning(inner, kind, SpRenderPipelineProbe.LacksSceneTextures());
            _portTuning = _tuning != null ? _tuning : inner;
            return _portTuning;
        }

        public void BeforeBuild(SpExtensionBuild build)
        {
            SceneKind kind = ScenePlan.KindOf(build.Scene.name);
            if (kind == SceneKind.None)
            {
                return;
            }

            if (overrideLevelSegmentSettings && kind == SceneKind.Operacion)
            {
                var installer = new LevelSegmentInstaller(SpLevelSegmentSettingsFactory.Create(ProfileFor(SegmentMask.Bosque),
                    ProfileFor(SegmentMask.Ruta), ProfileFor(SegmentMask.Ciudad)));
                SpCodeInstallerAsset wrapper = SpCodeInstallerAsset.Wrap(installer);
                ReplaceOrPrepend(build.Installers, wrapper);
                build.Created.Add(wrapper);
            }

            SpLevelSceneEntry entry = FindScene(build.Scene.name);
            if (entry == null)
            {
                Debug.LogWarning("[VFXFinal] SpLevelEffects sin perfil para " + build.Scene.name
                    + ": correr VFXFinal/Juego/Armar perfiles de nivel (WP-25).");
                return;
            }

            AddInstallers(entry, build.Installers);
            SpawnViews(entry, build.Views);
        }

        public void AfterBuild(SpExtensionAttach attach)
        {
            SceneKind kind = ScenePlan.KindOf(attach.Scene.name);
            if (kind == SceneKind.None || _mode == SpCheckEffectsMode.None)
            {
                LastParts = null;
                return;
            }

            SceneCompositionRoot root = attach.Root;
            IDomainBus domain = root.Scope.Domain;
            _tuning?.AttachClock(root.Scope.Clock);
            TramoProfile start = kind == SceneKind.Operacion ? ProfileFor(SegmentMask.Bosque) : TramoProfiles.ForScene(kind);

            var listener = new SpLevelSegmentListener(domain, _tuning, ProfileFor);
            attach.Parts.Add(listener, SegmentPeriod);
            var linker = new SpOutlineLinker(domain, attach.Context.Ids, root.ViewScope, start.OutlineCategories);
            listener.Add(linker);
            attach.Parts.Add(linker, OutlinePeriod);
            var pickups = new SpPickupOutlineProbe(attach.Context);
            attach.Parts.Add(pickups, OutlinePeriod);
            var registration = new SpRegistrationAdapter(attach.Context, attach.Scene);
            attach.Parts.Add(registration, RegistrationPeriod);
            var swapper = new SpPrefabMaterialSwapper(swapRules, _portTuning, allowSwapWithoutOcclusionFade);
            attach.Parts.Add(swapper, SwapPeriod);
            var binder = new SpTargetedViewBinder(attach.Context, root.ViewScope, swapper, TargetedPrefabs(), attach.Scene);
            attach.Parts.Add(binder, BinderPeriod);
            registration.OnWorldChanged();
            binder.OnWorldChanged();
            if (kind == SceneKind.Operacion)
            {
                var level = new SpLevelDressing(attach.Context, root, attach.Scene, dressing, TargetedPrefabs());
                attach.Parts.Add(level, SpLevelDressing.Period);
            }

            LastParts = new SpLevelEffectsParts(_tuning, listener, linker, pickups, registration, swapper, binder);
        }

        /// <summary>Perfil puro de un tramo: el asset si está, si no el de <see cref="TramoProfiles"/>.</summary>
        public TramoProfile ProfileFor(SegmentMask segment)
        {
            TramoProfile fallback = TramoProfiles.ForSegment(segment);
            for (int i = 0; i < profiles.Length; i++)
            {
                if (profiles[i] != null && profiles[i].Segment == segment && segment != SegmentMask.None)
                {
                    return profiles[i].ToProfile();
                }
            }

            return fallback;
        }

        private SpLevelSceneEntry FindScene(string sceneName)
        {
            for (int i = 0; i < scenes.Length; i++)
            {
                if (scenes[i] != null && string.Equals(scenes[i].SceneName, sceneName, StringComparison.Ordinal))
                {
                    return scenes[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Pone el instalador en el lugar del que tenga su misma clave (el de WP-11 por defecto, que agrega WP-13) o, si no
        /// hay, al principio: en <c>ScopeBuilder</c> gana el primero con cada clave, y así no queda un aviso de clave repetida.
        /// </summary>
        private static void ReplaceOrPrepend(List<InstallerAsset> installers, InstallerAsset installer)
        {
            for (int i = 0; i < installers.Count; i++)
            {
                if (installers[i] != null && string.Equals(installers[i].Key, installer.Key, StringComparison.Ordinal))
                {
                    installers[i] = installer;
                    return;
                }
            }

            installers.Insert(0, installer);
        }

        private static void AddInstallers(SpLevelSceneEntry entry, List<InstallerAsset> installers)
        {
            InstallerAsset[] list = entry.Installers ?? Array.Empty<InstallerAsset>();
            for (int i = 0; i < list.Length; i++)
            {
                if (list[i] != null && !installers.Contains(list[i]))
                {
                    installers.Add(list[i]);
                }
            }
        }

        private static void SpawnViews(SpLevelSceneEntry entry, ViewScope views)
        {
            if (views == null)
            {
                return;
            }

            GameObject[] prefabs = entry.ViewPrefabs ?? Array.Empty<GameObject>();
            for (int i = 0; i < prefabs.Length; i++)
            {
                if (prefabs[i] == null)
                {
                    continue;
                }

                GameObject instance = Object.Instantiate(prefabs[i], views.transform, false);
                instance.name = VfxfName(prefabs[i].name);
            }
        }

        /// <summary>Nombre con el prefijo propio (las herramientas del juego barren otros prefijos; S01, N-11).</summary>
        private static string VfxfName(string prefabName)
        {
            return prefabName.StartsWith("VFXF_", StringComparison.Ordinal) ? prefabName : "VFXF_" + prefabName;
        }

        private Dictionary<string, GameObject> TargetedPrefabs()
        {
            var map = new Dictionary<string, GameObject>(StringComparer.Ordinal);
            for (int i = 0; i < targetedViews.Length; i++)
            {
                SpTargetedViewEntry entry = targetedViews[i];
                if (entry != null && entry.ViewPrefab != null && !string.IsNullOrEmpty(entry.EffectCode))
                {
                    map[entry.EffectCode] = entry.ViewPrefab;
                }
            }

            return map;
        }
    }
}
