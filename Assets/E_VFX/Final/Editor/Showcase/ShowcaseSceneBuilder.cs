// VFXFinal · WP-18 · contrato v1 · WP-27: 39 estaciones (filas 7 y 8 de logro por catálogo)
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.View;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Editor.Showcase
{
    /// <summary>
    /// Genera <c>Scenes/VFX_Showcase.unity</c> desde el catálogo (plan, 8.1 y 8.4). Por cada efecto instancia
    /// <c>Prefabs/Stations/&lt;C&gt;_&lt;S&gt;_Station.prefab</c> o, si no existe, una estación PENDIENTE (utilería gris +
    /// cartel), le pone su ficha y la ubica en la grilla: una fila por <c>Station.Row</c>, columnas por
    /// <c>Station.Column</c>, anchos según Kind y Span (tarima y monitor 6 m, arena 12 m por columna), 4 m de paso
    /// entre estaciones y profundidad de fila calculada para que el ancla de cámara de una fila quede en el pasillo
    /// libre detrás de la anterior (14 m entre filas de tarimas). Agrega luz direccional, ambiente por gradiente,
    /// cielo propio, piso, la cámara principal en su pivote y las piezas del showcase, todo conectado por referencias
    /// serializadas. Sobrescribe la escena si ya existe (conserva su GUID).
    /// WP-27: con el catálogo v2 son 39 estaciones (las filas 7 y 8 son los logros LG-01 a LG-10). Cada estación sale del
    /// catálogo por convención (<see cref="LogroStationRegistry"/>): sin rebanada integrada queda PENDIENTE; con estación
    /// y sin escenario propio corre el guion de respaldo. Llegar una rebanada no exige editar este archivo.
    /// </summary>
    public static class ShowcaseSceneBuilder
    {
        public const string ScenePath = ShowcaseBuildUtil.FinalRoot + "Scenes/VFX_Showcase.unity";
        public const float ColumnGap = 4f;
        public const float RowGap = 4f;
        public const float FloorMargin = 25f;
        public const float FloorY = -0.02f;
        public const float MainFieldOfView = 60f;
        public const float MainFarClip = 300f;

        public static void Build(ILog log, EffectCatalog catalog)
        {
            log = log ?? new NullLog();
            if (catalog == null)
            {
                throw new ArgumentNullException(nameof(catalog), "ShowcaseSceneBuilder: falta el catálogo.");
            }

            // INT: NewScene(Single) descarga los assets que sólo tienen referencias administradas (el catálogo y sus
            // definiciones quedaban "null" y la escena salía con 0 estaciones). Se abre la escena primero y se recarga
            // el catálogo por ruta; el prefab de ficha se arma después.
            string catalogPath = AssetDatabase.GetAssetPath(catalog);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (!string.IsNullOrEmpty(catalogPath))
            {
                EffectCatalog fresh = AssetDatabase.LoadAssetAtPath<EffectCatalog>(catalogPath);
                if (fresh != null)
                {
                    catalog = fresh;
                }
            }

            LogroStationRegistry.Audit(catalog, log);
            GameObject fichaPrefab = FichaPrefabBuilder.Build(log);

            BuildEnvironment(log);
            var stationsRoot = new GameObject("Estaciones").transform;
            List<Placed> placed = CreateStations(catalog, stationsRoot, log);
            Layout(placed);

            // INT-5: ajuste por estación de la ubicación de la ficha (Seeds/Shared/ubicacion_fichas.json).
            FichaPlacementTable fichaTable = FichaPlacementTable.Load(log);
            int adjusted = 0;
            int pending = 0;
            var stations = new List<StationRoot>(placed.Count);
            for (int i = 0; i < placed.Count; i++)
            {
                Placed item = placed[i];
                string code = item.Definition != null ? item.Definition.Code : item.Station.EffectCode;
                FichaPlacement placement = fichaTable.For(code);
                adjusted += placement.IsStandard ? 0 : 1;
                FichaPrefabBuilder.Place(fichaPrefab, item.Station, item.Definition, placement, log);
                // G2b (Integrador, C-03): la estación integrada es una instancia de prefab; lo que se le asigna por código
                // (ficha, definición, escenario de respaldo) hay que registrarlo como modificación de la instancia. Sin esto
                // la escena se guardó con las 29 estaciones de Fase 1 sin ficha (ShowcaseSmokeTests, G2b con W27).
                if (PrefabUtility.IsPartOfPrefabInstance(item.Station))
                {
                    PrefabUtility.RecordPrefabInstancePropertyModifications(item.Station);
                }

                stations.Add(item.Station);
                if (item.Station.IsPlaceholder)
                {
                    pending++;
                }
            }

            BuildFloor(placed, log);
            Camera main = BuildCamera(placed, log, out ShowcaseCameraRig rig);
            BuildShowcase(stations, main, rig);

            EditorSceneManager.MarkSceneDirty(scene);
            ShowcaseBuildUtil.EnsureFolder(ShowcaseBuildUtil.Directory(ScenePath));
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                throw new InvalidOperationException("ShowcaseSceneBuilder: no se pudo guardar " + ScenePath + ".");
            }

            AssetDatabase.SaveAssets();
            log.Info("ShowcaseSceneBuilder: " + ScenePath + " con " + stations.Count + " estaciones (" + pending + " PENDIENTE, "
                + adjusted + " fichas con ubicación propia).");
        }

        // ------------------------------------------------------------------ estaciones

        private static List<Placed> CreateStations(EffectCatalog catalog, Transform parent, ILog log)
        {
            var definitions = new List<EffectDefinition>();
            IReadOnlyList<EffectDefinition> effects = catalog.Effects;
            for (int i = 0; i < effects.Count; i++)
            {
                EffectDefinition definition = effects[i];
                if (definition == null && !ReferenceEquals(definition, null))
                {
                    // envoltorio de un asset descargado: se recarga por su identificador
#if UNITY_6000_0_OR_NEWER
                    definition = EditorUtility.EntityIdToObject(definition.GetEntityId()) as EffectDefinition;
#else
                    definition = EditorUtility.InstanceIDToObject(definition.GetInstanceID()) as EffectDefinition;
#endif
                }

                if (definition != null)
                {
                    definitions.Add(definition);
                }
                else
                {
                    log.Warn("ShowcaseSceneBuilder: el catálogo tiene una entrada " + i + " nula.");
                }
            }

            definitions.Sort(CompareByGrid);
            var placed = new List<Placed>(definitions.Count);
            for (int i = 0; i < definitions.Count; i++)
            {
                EffectDefinition definition = definitions[i];
                StationRoot station = InstantiateStation(definition, log);
                if (station == null)
                {
                    station = CreatePlaceholder(definition, log);
                }

                station.transform.SetParent(parent, true);
                station.transform.position = Vector3.zero;
                station.transform.rotation = Quaternion.identity;
                station.SetDefinition(definition);
                placed.Add(new Placed(definition, station, CameraBack(station)));
            }

            return placed;
        }

        private static StationRoot InstantiateStation(EffectDefinition definition, ILog log)
        {
            string path = StationBuilder.DefaultPrefabPath(definition);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                return null;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            StationRoot station = instance.GetComponent<StationRoot>();
            if (station == null)
            {
                log.Error("ShowcaseSceneBuilder: " + path + " no tiene StationRoot; se usa una estación PENDIENTE.");
                UnityEngine.Object.DestroyImmediate(instance);
                return null;
            }

            if (!definition.Integrated)
            {
                log.Warn("ShowcaseSceneBuilder: " + definition.Code + " tiene prefab pero el catálogo lo marca sin integrar (la ficha dice PENDIENTE).");
            }

            if (station.ScenarioAsset == null)
            {
                var scenario = AssetDatabase.LoadAssetAtPath<ScenarioAsset>(ShowcaseBuildUtil.FinalRoot + "Data/Scenarios/" + definition.Slug + "Scenario.asset");
                if (scenario == null)
                {
                    scenario = LogroStationRegistry.BackupScenarioFor(definition, log);   // WP-27: sólo para efectos de logro
                }

                if (scenario != null)
                {
                    station.SetScenario(scenario);
                }
                else
                {
                    log.Warn("ShowcaseSceneBuilder: " + definition.Code + " no tiene escenario (Data/Scenarios/" + definition.Slug + "Scenario.asset).");
                }
            }

            return station;
        }

        /// <summary>Estación estándar sin efecto: utilería gris y cartel "PENDIENTE"; corre su loop sin escenario.</summary>
        private static StationRoot CreatePlaceholder(EffectDefinition definition, ILog log)
        {
            if (definition.Integrated)
            {
                log.Warn("ShowcaseSceneBuilder: " + definition.Code + " figura integrado pero no existe su prefab; queda PENDIENTE.");
            }

            var builder = new StationBuilder(definition, null, log);
            Material gray = ShowcaseBuildUtil.PropMaterial(log);
            Vector3 content = builder.ContentOrigin + new Vector3(0f, builder.FloorHeight, 0f);
            builder.Prop("Bloque", ShowcaseBuildUtil.Primitive(PrimitiveType.Cube), gray, content + new Vector3(-1.1f, 0.5f, 0.4f), Vector3.zero, Vector3.one);
            builder.Prop("Columna", ShowcaseBuildUtil.Primitive(PrimitiveType.Cylinder), gray, content + new Vector3(0.2f, 0.75f, 0.9f), Vector3.zero, new Vector3(0.6f, 0.75f, 0.6f));
            builder.Prop("Esfera", ShowcaseBuildUtil.Primitive(PrimitiveType.Sphere), gray, content + new Vector3(1.2f, 0.4f, -0.2f), Vector3.zero, new Vector3(0.8f, 0.8f, 0.8f));

            GameObject root = builder.Complete();
            Vector3 labelPosition = definition.Station.Kind == StationKind.Monitor
                ? new Vector3(0f, builder.StageTop + StationBuilder.ScreenBottomAboveStage + StationBuilder.ScreenHeight + 0.45f, StationBuilder.ScreenZ - 0.1f)
                : new Vector3(0f, builder.StageTop + 2.4f, 0.4f);
            TMP_Text label = PendingLabel(builder.Props, labelPosition, log);
            StationPlaceholder marker = root.AddComponent<StationPlaceholder>();
            marker.Configure(definition.Code, label);
            StationRoot station = root.GetComponent<StationRoot>();
            station.SetPlaceholder(marker);
            return station;
        }

        private static TMP_Text PendingLabel(Transform parent, Vector3 localPosition, ILog log)
        {
            var go = new GameObject("CartelPendiente", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            TextMeshPro text = go.AddComponent<TextMeshPro>();
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FichaPrefabBuilder.FontPath);
            if (font != null)
            {
                text.font = font;
            }
            else
            {
                log.Warn("ShowcaseSceneBuilder: no está la fuente " + FichaPrefabBuilder.FontPath + ".");
            }

            text.fontSize = 0.45f * FichaLayout.FontSizePerMeter;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
#if UNITY_6000_0_OR_NEWER
            text.textWrappingMode = TextWrappingModes.NoWrap;
#else
            text.enableWordWrapping = false;
#endif
            text.color = FichaLayout.PendingColor;
            text.text = StationPlaceholder.PendingText;
            text.rectTransform.sizeDelta = new Vector2(4f, 0.7f);
            go.transform.localPosition = localPosition;
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }

            return text;
        }

        // ------------------------------------------------------------------ grilla

        private static void Layout(List<Placed> placed)
        {
            var rows = new SortedDictionary<int, List<int>>();
            for (int i = 0; i < placed.Count; i++)
            {
                int row = placed[i].Definition.Station.Row;
                if (!rows.TryGetValue(row, out List<int> members))
                {
                    members = new List<int>();
                    rows.Add(row, members);
                }

                members.Add(i);
            }

            bool first = true;
            float z = 0f;
            float previousBack = 0f;
            foreach (KeyValuePair<int, List<int>> pair in rows)
            {
                List<int> members = pair.Value;
                float front = 0f;
                float back = 0f;
                float total = 0f;
                for (int k = 0; k < members.Count; k++)
                {
                    Placed item = placed[members[k]];
                    front = Mathf.Max(front, Mathf.Max(item.CameraBack, item.HalfDepth));
                    back = Mathf.Max(back, item.HalfDepth);
                    total += item.Width + (k > 0 ? ColumnGap : 0f);
                }

                if (!first)
                {
                    z += previousBack + RowGap + front;
                }

                float x = -total * 0.5f;
                for (int k = 0; k < members.Count; k++)
                {
                    Placed item = placed[members[k]];
                    item.Station.transform.position = new Vector3(x + item.Width * 0.5f, 0f, z);
                    x += item.Width + ColumnGap;
                }

                previousBack = back;
                first = false;
            }
        }

        private static float CameraBack(StationRoot station)
        {
            station.GetCameraPose(out Vector3 position, out _);
            float local = -station.transform.InverseTransformPoint(position).z;
            return local > 0f ? local : 0f;
        }

        private static int CompareByGrid(EffectDefinition a, EffectDefinition b)
        {
            int byRow = a.Station.Row.CompareTo(b.Station.Row);
            if (byRow != 0)
            {
                return byRow;
            }

            int byColumn = a.Station.Column.CompareTo(b.Station.Column);
            return byColumn != 0 ? byColumn : a.Number.CompareTo(b.Number);
        }

        // ------------------------------------------------------------------ entorno

        private static void BuildEnvironment(ILog log)
        {
            var sunObject = new GameObject("Sol");
            Light sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.96f, 0.9f);
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            sunObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                string path = ShowcaseBuildUtil.FinalRoot + ShowcaseBuildUtil.MaterialsFolder + "MAT_Showcase_Cielo.mat";
                var sky = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (sky == null)
                {
                    ShowcaseBuildUtil.EnsureFolder(ShowcaseBuildUtil.Directory(path));
                    sky = new Material(skyShader) { name = "MAT_Showcase_Cielo" };
                    AssetDatabase.CreateAsset(sky, path);
                }
                else if (sky.shader != skyShader)
                {
                    sky.shader = skyShader;
                }

                sky.SetFloat("_SunDisk", 2f);
                sky.SetFloat("_SunSize", 0.04f);
                sky.SetFloat("_SunSizeConvergence", 5f);
                sky.SetFloat("_AtmosphereThickness", 0.9f);
                sky.SetColor("_SkyTint", new Color(0.5f, 0.55f, 0.65f));
                sky.SetColor("_GroundColor", new Color(0.33f, 0.31f, 0.29f));
                sky.SetFloat("_Exposure", 1.1f);
                EditorUtility.SetDirty(sky);
                RenderSettings.skybox = sky;
            }
            else
            {
                log.Warn("ShowcaseSceneBuilder: no está el shader Skybox/Procedural; la escena queda sin cielo propio.");
            }

            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.62f, 0.72f);
            RenderSettings.ambientEquatorColor = new Color(0.42f, 0.42f, 0.42f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.2f, 0.18f);
            RenderSettings.ambientIntensity = 1f;
            RenderSettings.fog = false;
        }

        private static void BuildFloor(List<Placed> placed, ILog log)
        {
            if (placed.Count == 0)
            {
                return;
            }

            var bounds = new Bounds(placed[0].Station.transform.position, Vector3.zero);
            for (int i = 0; i < placed.Count; i++)
            {
                StationRoot station = placed[i].Station;
                bounds.Encapsulate(station.WorldBounds);
                station.GetCameraPose(out Vector3 cameraPosition, out _);
                bounds.Encapsulate(cameraPosition);
            }

            Mesh quad = ShowcaseBuildUtil.ForgeMesh("M_Quad", PrimitiveType.Quad, ShowcaseBuildUtil.ThinAxis.Z, log);
            GameObject floor = ShowcaseBuildUtil.MeshObject(null, "Suelo", quad, ShowcaseBuildUtil.FloorMaterial(log));
            Vector3 size = quad.bounds.size;
            float sx = (bounds.size.x + FloorMargin * 2f) / Mathf.Max(size.x, 1e-4f);
            float sz = (bounds.size.z + FloorMargin * 2f) / Mathf.Max(size.y, 1e-4f);
            floor.transform.SetPositionAndRotation(new Vector3(bounds.center.x, FloorY, bounds.center.z), Quaternion.Euler(90f, 0f, 0f));
            floor.transform.localScale = new Vector3(sx, sz, 1f);
            MeshRenderer renderer = floor.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;   // no tapa el sol de los dioramas
            renderer.receiveShadows = true;
        }

        private static Camera BuildCamera(List<Placed> placed, ILog log, out ShowcaseCameraRig rig)
        {
            var rigObject = new GameObject("Camara");
            rig = rigObject.AddComponent<ShowcaseCameraRig>();
            Transform pivot = ShowcaseBuildUtil.Child(rigObject.transform, "Pivote");
            var cameraObject = new GameObject("CamaraPrincipal");
            cameraObject.transform.SetParent(pivot, false);
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = MainFieldOfView;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = MainFarClip;
            camera.clearFlags = CameraClearFlags.Skybox;
            cameraObject.AddComponent<AudioListener>();
            ShowcaseBuildUtil.ConfigureCamera(camera, log);
            cameraObject.AddComponent<CameraShakeReceiver>();
            rig.Configure(pivot, camera);

            if (placed.Count > 0)
            {
                placed[0].Station.GetCameraPose(out Vector3 position, out Quaternion rotation);
                pivot.SetPositionAndRotation(position, rotation);
            }

            return camera;
        }

        private static void BuildShowcase(List<StationRoot> stations, Camera main, ShowcaseCameraRig rig)
        {
            var showcase = new GameObject("Showcase");
            ShowcaseCompositionRoot root = showcase.AddComponent<ShowcaseCompositionRoot>();
            ShowcaseDirector director = showcase.AddComponent<ShowcaseDirector>();
            ShowcaseInput input = showcase.AddComponent<ShowcaseInput>();
            ShowcaseHelpPanel help = showcase.AddComponent<ShowcaseHelpPanel>();
            root.Configure(stations, main);
            director.Configure(root, rig, main, ShowcaseMode.All);
            input.Configure(director);
            help.Configure(director);

            // INT-4: sonda de humo del ejecutable (inerte salvo con -vfxSmoke <carpeta> en la línea de comandos).
            showcase.AddComponent<ShowcaseSmokeProbe>().Configure(director, input);
        }

        private readonly struct Placed
        {
            public readonly EffectDefinition Definition;
            public readonly StationRoot Station;
            public readonly float CameraBack;

            public Placed(EffectDefinition definition, StationRoot station, float cameraBack)
            {
                Definition = definition;
                Station = station;
                CameraBack = cameraBack;
            }

            public float Width => Station.Footprint.x;

            public float HalfDepth => Station.Footprint.z * 0.5f;
        }
    }
}
