// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Cursada;
using DaVinci.VFXFinal.Integration.SP.Effects;
using DaVinci.VFXFinal.Integration.SP.Materials;
using DaVinci.VFXFinal.Integration.SP.Ports;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.View;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Arma el puente de una escena principal (anexo D SP, 3, pasos 3 a 8):
    /// <list type="number">
    /// <item>Objeto raíz <c>VFXF_SpRoot</c>: instancia del prefab <c>Resources/VFXFinal/SpRoot</c> si existe (perfil,
    /// vistas, tablas, banco) o uno vacío; un solo <see cref="ViewScope"/> (el del prefab o <c>VFXF_Vistas</c>).</item>
    /// <item>Puertos (<see cref="SpPortsProvider"/>): mundo, ajustes de WP-14 (o el ajuste fijo de los checks,
    /// PED-W18-03), relevo de la compuerta (editor, PED-W18-01), sumidero de sonido y proveedores extra.</item>
    /// <item>Instaladores: primero los de código (<see cref="SpGameInstallers"/>: cinco de Fase 1 + los doce de WP-11),
    /// después los del perfil de la escena; <c>SceneCompositionRoot</c> con <c>autoBuild</c> y <c>autoTick</c> apagados y
    /// <c>Build()</c> acá. Si el armado falla, se deshace todo y se avisa: el juego sigue sin efectos.</item>
    /// <item>Con los ajustes del jugador, la degradación automática de WP-29 envolviendo el ajuste (PED-W29-02).</item>
    /// <item>Contexto, adaptadores y sondas; ajustes conectados al bus de cues (sólo en modo jugador) y
    /// <c>PublishAll</c> cuando las vistas ya escuchan; sonido; materiales de la escena y de los sectores ya cargados;
    /// cámara.</item>
    /// <item>En la Operación, los efectos de cursada en contexto como una parte más
    /// del ámbito (<see cref="SpCursadaEnContexto"/>, PED-W28-02).</item>
    /// </list>
    /// </summary>
    public static class SpRootFactory
    {
        public const string RootObjectName = "VFXF_SpRoot";
        public const string ViewsObjectName = "VFXF_Vistas";

        /// <summary>Arma el puente; null si falló (ya avisado y deshecho).</summary>
        public static SpBridgeHost Create(Scene scene, GameObject prefab, IReadOnlyList<IPortSource> extraSources)
        {
            GameObject root = prefab != null ? Object.Instantiate(prefab) : new GameObject(RootObjectName);
            root.name = RootObjectName;
            var setup = new SpHostSetup { SceneName = scene.name };
            try
            {
                return Assemble(root, scene, setup, extraSources);
            }
            catch (Exception exception)
            {
                Debug.LogError("[VFXFinal] No se pudo armar la integración en " + scene.name + "; el juego sigue sin efectos. " + exception);
                setup.Audio?.Dispose();
                DestroyAll(setup.Created);
                Object.Destroy(root);
                return null;
            }
        }

        private static SpBridgeHost Assemble(GameObject root, Scene scene, SpHostSetup setup, IReadOnlyList<IPortSource> extraSources)
        {
            SpRootProfile profile = root.GetComponent<SpRootProfile>();
            SpBridgeSettings settings = profile != null ? profile.Settings : SpBridgeSettings.Standard();
            SpSceneProfile sceneProfile = null;
            if (profile == null || !profile.TryGetScene(scene.name, out sceneProfile))
            {
                sceneProfile = new SpSceneProfile(scene.name, Array.Empty<InstallerAsset>(), 1234, true);
            }

            SpCheckEffectsMode mode = SpCheckSession.EffectsMode;
            SettingsService service = SpSettingsHub.Service;
            ISpBridgeExtension[] extensions = SpBridgeExtensions.Find(root);   // PED-W25-02
            var ids = new SpEntityIds();
            var surfaces = new SpSurfaceLookup(SpBridgeExtensions.SurfaceClassifierOf(extensions) ?? SurfaceClassifier.CreateStrategicPoint());
            if (SpSceneTable.TryTheme(scene.name, out LevelTheme theme))
            {
                surfaces.SetTheme(theme);
            }

            setup.Audio = SpAudioWiring.TryCreate(profile != null ? profile.SoundBank : null);
            SpPortsProvider ports = GetOrAdd<SpPortsProvider>(root);
            ports.Configure(new SpWorldPorts(ids, surfaces), service, mode, setup.Audio?.Sink, extraSources);
            ports.ReplaceTuning(SpBridgeExtensions.DecorateTuning(extensions, ports.EffectTuning, mode, scene.name));
            if (scene.name == "SC_DominioBruma") ports.ReplaceTuning(new SpDayTuning(ports.EffectTuning));
            SpPerformanceGovernor performance = PerformanceFor(mode, root.transform, service, ports);   // PED-W29-02

            var installers = new List<InstallerAsset>(32);
            if (sceneProfile.IncludeGameModels)
            {
                SpGameInstallers.AddDefaults(installers, setup.Created);
            }

            installers.AddRange(sceneProfile.Installers);
            ViewScope views = ViewsOf(root);
            SpBridgeExtensions.BeforeBuild(extensions, new SpExtensionBuild(scene, installers, views, setup.Created));
            SceneCompositionRoot composition = GetOrAdd<SceneCompositionRoot>(root);
            setup.Camera = new SpCameraBinder();
            composition.Configure(installers.ToArray(), views, ports, Array.Empty<Camera>(), sceneProfile.Seed, false, false);
            composition.Build();
            setup.Root = composition;

            Scope scope = composition.Scope;
            bool hasTrack = SpSceneTable.TryTrack(scene.name, out MissionTrack track);
            setup.Context = new SpBridgeContext(new SpCommandPublisher(scope.Domain, scene.name), scope.Clock, ids, surfaces, settings,
                scene.name, track, hasTrack);
            setup.Audio?.Start(scope);
            setup.Parts = new SpBridgeParts(setup.Context, service, performance);
            SpBridgeExtensions.AfterBuild(extensions, new SpExtensionAttach(setup.Context, composition, setup.Parts, scene));
            if (SpCursadaEnContexto.IsRequested(scene.name))
            {
                setup.Parts.Add(new SpCursadaEnContexto(), SpCursadaEnContexto.Period);   // PED-W28-02, 2.ª parte: cursada en contexto
            }

            setup.Settings = service;
            setup.SettingsAttached = service != null && mode == SpCheckEffectsMode.Player;
            if (setup.SettingsAttached)
            {
                service.AttachBus(scope.Cues);
                service.PublishAll();
            }

            setup.Materials = new SpMaterialSwapper(profile != null ? profile.MaterialTables : null, ports.EffectTuning);
            ApplyLoadedScenes(setup.Materials, scene);
            SpBridgeHost host = GetOrAdd<SpBridgeHost>(root);
            host.Run(setup);
            return host;
        }

        /// <summary>
        /// La degradación automática de WP-29 (PED-W29-02): sólo con los ajustes del jugador (en los modos "todos" y
        /// "ninguno" de los checks se mide sin degradar) y sólo si hay compuerta que envolver. Envuelve el ajuste por fuera
        /// de la capa de tramo de WP-25, para que el apagado de los opcionales gane, y antes de <c>Build()</c>, que es
        /// cuando se registran los puertos. null si no corresponde.
        /// </summary>
        private static SpPerformanceGovernor PerformanceFor(SpCheckEffectsMode mode, Transform root, SettingsService service, SpPortsProvider ports)
        {
            // G4 (PED-G3-10): sin gobernador en el Editor (el cuadro nunca entra en el objetivo y cambia todo Play a mano).
            if (mode != SpCheckEffectsMode.Player || ports.EffectTuning == null || Application.isEditor)
            {
                return null;
            }

            var performance = new SpPerformanceGovernor(root, service);
            ports.ReplaceTuning(performance.Wrap(ports.EffectTuning));
            return performance;
        }

        /// <summary>El componente del prefab si ya lo trae (uno solo por raíz, <c>Bug850a</c> H1); si no, uno nuevo.</summary>
        private static T GetOrAdd<T>(GameObject root) where T : Component
        {
            T existing = root.GetComponent<T>();
            return existing != null ? existing : root.AddComponent<T>();
        }

        private static ViewScope ViewsOf(GameObject root)
        {
            ViewScope views = root.GetComponentInChildren<ViewScope>(true);
            if (views != null)
            {
                return views;
            }

            var child = new GameObject(ViewsObjectName);
            child.transform.SetParent(root.transform, false);
            return child.AddComponent<ViewScope>();
        }

        /// <summary>Tablas de la escena principal y de los sectores que ya estaban cargados.</summary>
        private static void ApplyLoadedScenes(SpMaterialSwapper materials, Scene main)
        {
            materials.ApplyScene(main);
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && SpSceneTable.IsSector(scene.name))
                {
                    materials.ApplyScene(scene);
                }
            }
        }

        private static void DestroyAll(List<Object> created)
        {
            for (int i = 0; i < created.Count; i++)
            {
                if (created[i] != null)
                {
                    Object.Destroy(created[i]);
                }
            }

            created.Clear();
        }
    }
}
