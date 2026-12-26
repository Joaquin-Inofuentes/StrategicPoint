// VFXFinal · WP-18 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Rendering;
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.Rendering;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Editor.Showcase
{
    /// <summary>
    /// Arma una estación estándar según el tipo del seed (contrato v1.1, C) y la guarda como
    /// <c>Prefabs/Stations/&lt;C&gt;_&lt;S&gt;_Station.prefab</c>. Estructura:
    /// <code>
    /// &lt;C&gt;_&lt;S&gt;_Station   StationRoot + SceneCompositionRoot(autoBuild=false, autoTick=false) + MockWorld
    ///   Utileria/            tarima 6 x 6 x 0,3 + fondo 6 x 3,5 | arena 12 x 12 (24 x 12 si Span = 2) | tarima del monitor
    ///   Anclas/              StationAnchors: "Centro", "Objetivo", "Suelo", "Camara" (+ "Pantalla" en Monitor)
    ///   Vistas/              ViewScope: todas las vistas del efecto (y la ficha, que agrega la escena)
    ///   Monitor/             sólo Monitor: CamaraMonitor (renderer 2, RT 960 x 540) + Pantalla 4,8 x 2,7 + Marco
    ///     Diorama/           lo que ve la cámara del monitor, en DioramaOffset (lejos de la vista principal)
    /// </code>
    /// Espacio local: origen en el centro a nivel del suelo, +Z hacia el fondo, la cámara mira desde -Z.
    /// En Monitor el efecto se arma DENTRO del diorama: <see cref="FloorHeight"/> es la del piso del diorama (0) y las
    /// anclas por defecto "Centro", "Objetivo" y "Suelo" quedan en el diorama (sumar <c>Diorama.localPosition</c>).
    /// Lo construye en una escena de previsualización: no toca la escena abierta.
    /// </summary>
    public sealed class StationBuilder
    {
        public const float TarimaSize = 6f;
        public const float TarimaHeight = 0.3f;
        public const float BackdropWidth = 6f;
        public const float BackdropHeight = 3.5f;
        public const float BackdropThickness = 0.1f;
        public const float ArenaSize = 12f;
        public const float ArenaThickness = 0.05f;
        public const float ScreenWidth = 4.8f;
        public const float ScreenHeight = 2.7f;
        public const float ScreenBottomAboveStage = 0.6f;
        public const float ScreenZ = 1f;
        public const int MonitorTextureWidth = 960;
        public const int MonitorTextureHeight = 540;
        public const float MonitorFieldOfView = 50f;
        public const float MonitorFarClip = 40f;

        /// <summary>Ancla "Camara" por defecto: 7 m al frente, 1,7 m de alto.</summary>
        public static readonly Vector3 DefaultCameraAnchor = new Vector3(0f, 1.7f, -7f);

        /// <summary>Hacia dónde mira el ancla "Camara" por defecto.</summary>
        public static readonly Vector3 DefaultCameraTarget = new Vector3(0f, 1.2f, 0f);

        /// <summary>Ancla "Camara" de la arena doble (24 x 12): más atrás y más alta para que entre entera.</summary>
        public static readonly Vector3 DoubleArenaCameraAnchor = new Vector3(0f, 3.5f, -13f);

        public static readonly Vector3 DoubleArenaCameraTarget = new Vector3(0f, 1f, 0f);

        private readonly ILog _log;
        private readonly string _prefabPath;
        private readonly List<InstallerAsset> _installers = new List<InstallerAsset>();
        private readonly StationRoot _station;
        private readonly SceneCompositionRoot _composition;
        private readonly MockWorld _world;
        private readonly StationAnchors _anchorSet;
        private readonly ViewScope _viewScope;
        private Scene _previewScene;
        private bool _hasPreviewScene;
        private ScenarioAsset _scenario;
        private SurfaceKind _groundSurface;
        private float _groundHeight;
        private Vector3 _cameraTarget;
        private bool _completed;
        private bool _sharedLoaded;
        private InstallerAsset _windInstaller;
        private InstallerAsset _soundInstaller;

        /// <summary>Constructor que usa el pipeline (WP-19): todo sale de la definición del catálogo.</summary>
        /// <param name="definition">Efecto (si es null se avisa y se arma una tarima con el código del nombre del prefab).</param>
        /// <param name="prefabPath">"Assets/E_VFX/Final/Prefabs/Stations/..." o relativo a Assets/E_VFX/Final/; null = no se va a guardar (estación en escena).</param>
        public StationBuilder(EffectDefinition definition, string prefabPath, ILog log)
            : this(definition,
                definition != null ? definition.Code : CodeFromPath(prefabPath),
                definition != null ? definition.Slug : string.Empty,
                definition != null ? definition.Station.Kind : StationKind.Tarima,
                definition != null ? definition.Station.Span : 1,
                definition != null ? definition.Station.Column : 0,
                prefabPath, log)
        {
        }

        /// <summary>Para cuando el catálogo todavía no existe (paso 6 del pipeline antes del 8): datos sueltos del seed.</summary>
        public StationBuilder(string effectCode, string slug, StationKind kind, int span, int column, string prefabPath, ILog log)
            : this(null, effectCode, slug, kind, span, column, prefabPath, log)
        {
        }

        private StationBuilder(EffectDefinition definition, string code, string slug, StationKind kind, int span, int column,
            string prefabPath, ILog log)
        {
            _log = log ?? new NullLog();
            Definition = definition;
            EffectCode = code ?? string.Empty;
            Slug = slug ?? string.Empty;
            Kind = kind;
            Span = span < 1 ? 1 : span;
            Column = column;
            _prefabPath = string.IsNullOrEmpty(prefabPath) ? null : ShowcaseBuildUtil.FullPath(prefabPath);
            if (definition == null && _prefabPath != null)
            {
                _log.Warn("StationBuilder: " + EffectCode + " sin EffectDefinition; se arma con los datos sueltos.");
            }

            Root = new GameObject(StationName(EffectCode, Slug));
            if (_prefabPath != null)
            {
                _previewScene = EditorSceneManager.NewPreviewScene();
                _hasPreviewScene = true;
                SceneManager.MoveGameObjectToScene(Root, _previewScene);
            }

            _station = Root.AddComponent<StationRoot>();
            _composition = Root.AddComponent<SceneCompositionRoot>();
            _world = Root.AddComponent<MockWorld>();

            Props = ShowcaseBuildUtil.Child(Root.transform, "Utileria");
            Anchors = ShowcaseBuildUtil.Child(Root.transform, "Anclas");
            _anchorSet = Anchors.gameObject.AddComponent<StationAnchors>();
            _anchorSet.Configure(Root.transform);
            Views = ShowcaseBuildUtil.Child(Root.transform, "Vistas");
            _viewScope = Views.gameObject.AddComponent<ViewScope>();

            BuildStandard();
        }

        // ------------------------------------------------------------------ contrato v1.1, C

        public string EffectCode { get; }

        public GameObject Root { get; }

        /// <summary>"Utileria".</summary>
        public Transform Props { get; }

        /// <summary>"Vistas" (tiene ViewScope).</summary>
        public Transform Views { get; }

        /// <summary>"Anclas" (tiene StationAnchors).</summary>
        public Transform Anchors { get; }

        /// <summary>Tarima 0,3; arena 0; Monitor 0 (piso del diorama).</summary>
        public float FloorHeight { get; private set; }

        /// <summary>null salvo Monitor.</summary>
        public Camera MonitorCamera { get; private set; }

        /// <summary>null salvo Monitor.</summary>
        public Transform Diorama { get; private set; }

        // ------------------------------------------------------------------ extras

        public EffectDefinition Definition { get; }

        public string Slug { get; }

        public StationKind Kind { get; }

        public int Span { get; }

        public int Column { get; }

        /// <summary>Altura de lo que se ve desde la cámara principal (tope de la tarima, 0 en la arena).</summary>
        public float StageTop => Kind == StationKind.Arena ? 0f : TarimaHeight;

        /// <summary>Dónde se arma el efecto: el origen, o el diorama en Monitor.</summary>
        public Vector3 ContentOrigin => Diorama != null ? Diorama.localPosition : Vector3.zero;

        public StationRoot Station => _station;

        public MockWorld World => _world;

        public SceneCompositionRoot Composition => _composition;

        public string PrefabPath => _prefabPath;

        /// <summary>"Prefabs/Stations/&lt;C&gt;_&lt;S&gt;_Station.prefab" (completa, desde Assets/).</summary>
        public static string DefaultPrefabPath(string effectCode, string slug)
        {
            return ShowcaseBuildUtil.FinalRoot + "Prefabs/Stations/" + StationName(effectCode, slug) + ".prefab";
        }

        public static string DefaultPrefabPath(EffectDefinition definition)
        {
            return definition == null ? null : DefaultPrefabPath(definition.Code, definition.Slug);
        }

        /// <summary>Lejos de la vista principal (300 m detrás de la grilla) y separado por columna (80 m).</summary>
        public static Vector3 DioramaOffset(int column)
        {
            return new Vector3(80f * column, 0f, -400f);
        }

        /// <summary>Crea (o mueve) un ancla con nombre. "Camara" además mira al objetivo de cámara de la estación.</summary>
        public Transform Anchor(string name, Vector3 localPosition)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("El ancla necesita nombre.", nameof(name));
            }

            Transform anchor = _anchorSet.Find(name);
            if (anchor == null)
            {
                anchor = ShowcaseBuildUtil.Child(Anchors, name);
            }

            anchor.position = Root.transform.TransformPoint(localPosition);
            if (string.Equals(name, StationAnchors.CameraName, StringComparison.Ordinal))
            {
                Vector3 target = Root.transform.TransformPoint(_cameraTarget);
                Vector3 look = target - anchor.position;
                anchor.rotation = look.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(look, Vector3.up) : Quaternion.identity;
            }

            _anchorSet.Register(anchor);
            return anchor;
        }

        /// <summary>Ancla "Camara" en <paramref name="localPosition"/> mirando a <paramref name="localTarget"/>.</summary>
        public Transform CameraAnchor(Vector3 localPosition, Vector3 localTarget)
        {
            _cameraTarget = localTarget;
            return Anchor(StationAnchors.CameraName, localPosition);
        }

        /// <summary>Utilería estática (hijo de Utileria o de <paramref name="parent"/>). Malla null = cubo (con aviso).</summary>
        public GameObject Prop(string name, Mesh mesh, Material material, Vector3 localPosition, Vector3 localEuler,
            Vector3 localScale, Transform parent = null)
        {
            if (mesh == null)
            {
                _log.Warn("StationBuilder " + EffectCode + ": '" + name + "' sin malla; se usa un cubo.");
                mesh = ShowcaseBuildUtil.Primitive(PrimitiveType.Cube);
            }

            if (material == null)
            {
                material = ShowcaseBuildUtil.PropMaterial(_log);
            }

            GameObject go = ShowcaseBuildUtil.MeshObject(parent != null ? parent : Props, name, mesh, material);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.Euler(localEuler);
            go.transform.localScale = localScale;
            return go;
        }

        /// <summary>Vista (o cualquier componente) en un hijo nuevo de Vistas (o de <paramref name="parent"/>).</summary>
        public T View<T>(string name, Vector3 localPosition, Transform parent = null) where T : Component
        {
            GameObject go = ViewObject(name, localPosition, parent);
            if (typeof(T) == typeof(Transform))
            {
                return go.transform as T;
            }

            T existing = go.GetComponent<T>();
            return existing != null ? existing : go.AddComponent<T>();
        }

        public GameObject ViewObject(string name, Vector3 localPosition, Transform parent = null)
        {
            Transform child = ShowcaseBuildUtil.Child(parent != null ? parent : Views, name);
            child.localPosition = localPosition;
            return child.gameObject;
        }

        /// <summary>
        /// (INT, aditivo) Instancia un prefab de vista (ej. <c>Prefabs/Views/&lt;S&gt;View.prefab</c> de un atómico) bajo
        /// Vistas/ como prefab anidado. Lo usan los complejos para reutilizar vistas sin depender de sus clases: los
        /// objetivos se agregan después con <see cref="AddTargets"/> (vistas que implementan <see cref="ITargetedView"/>).
        /// </summary>
        public GameObject ViewPrefab(GameObject prefab, Vector3 localPosition, Transform parent = null)
        {
            if (prefab == null)
            {
                throw new ArgumentNullException(nameof(prefab), "StationBuilder.ViewPrefab: prefab null (¿el atómico no está integrado?).");
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent != null ? parent : Views);
            instance.transform.localPosition = localPosition;
            instance.transform.localRotation = Quaternion.identity;
            return instance;
        }

        /// <summary>(INT, aditivo) Agrega <paramref name="target"/> a todas las vistas dirigidas bajo <paramref name="viewRoot"/>.</summary>
        public int AddTargets(GameObject viewRoot, GameObject target)
        {
            if (viewRoot == null || target == null)
            {
                return 0;
            }

            ITargetedView[] views = viewRoot.GetComponentsInChildren<ITargetedView>(true);
            for (int i = 0; i < views.Length; i++)
            {
                views[i].AddTarget(target);
                // INT-3 (pedido de A1/A8): en una instancia de prefab anidada, la lista de objetivos tiene que quedar
                // como override; si no, se pierde al guardar la estación.
                if (views[i] is UnityEngine.Object component)
                {
                    EditorUtility.SetDirty(component);
                    if (PrefabUtility.IsPartOfPrefabInstance(component))
                    {
                        PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                    }
                }
            }

            return views.Length;
        }

        /// <summary>Marca un objeto como entidad lógica: el MockWorld le asigna el Id de AddEntity(kind, key, r).</summary>
        public EntityLink Entity(GameObject go, string key)
        {
            if (go == null)
            {
                throw new ArgumentNullException(nameof(go));
            }

            EntityLink link = go.GetComponent<EntityLink>();
            if (link == null)
            {
                link = go.AddComponent<EntityLink>();
            }

            link.SetKey(key);
            _world.RegisterLink(link);
            return link;
        }

        /// <summary>Instaladores del ámbito (modelos y efecto). Siempre se suman WindCueInstaller y SoundCueInstaller.</summary>
        public void Installers(params InstallerAsset[] installers)
        {
            _installers.Clear();
            if (installers != null)
            {
                for (int i = 0; i < installers.Length; i++)
                {
                    if (installers[i] == null)
                    {
                        _log.Warn("StationBuilder " + EffectCode + ": instalador nulo en la posición " + i + "; se saltea.");
                        continue;
                    }

                    if (!_installers.Contains(installers[i]))
                    {
                        _installers.Add(installers[i]);
                    }
                }
            }

            AddSharedInstallers();
        }

        public void Scenario(ScenarioAsset scenario)
        {
            _scenario = scenario;
        }

        /// <summary>Suelo del MockWorld (altura local).</summary>
        public void Ground(SurfaceKind surface, float heightLocal)
        {
            _groundSurface = surface;
            _groundHeight = heightLocal;
        }

        /// <summary>Guarda el prefab (conserva el GUID si ya existía), destruye el temporal y devuelve el asset.</summary>
        public GameObject Save()
        {
            if (_prefabPath == null)
            {
                throw new InvalidOperationException("StationBuilder " + EffectCode + ": sin ruta de prefab no se puede guardar.");
            }

            Complete();
            ShowcaseBuildUtil.EnsureFolder(ShowcaseBuildUtil.Directory(_prefabPath));
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(Root, _prefabPath, out bool success);
            UnityEngine.Object.DestroyImmediate(Root);
            if (_hasPreviewScene)
            {
                EditorSceneManager.ClosePreviewScene(_previewScene);
                _hasPreviewScene = false;
            }

            if (!success || saved == null)
            {
                throw new InvalidOperationException("StationBuilder " + EffectCode + ": no se pudo guardar " + _prefabPath + ".");
            }

            _log.Info("StationBuilder: " + _prefabPath + " guardado.");
            return saved;
        }

        /// <summary>Conecta todo por referencias serializadas y devuelve la raíz sin guardarla (estaciones de escena).</summary>
        internal GameObject Complete()
        {
            if (_completed)
            {
                return Root;
            }

            _completed = true;
            AddSharedInstallers();

            Camera[] cameras = MonitorCamera != null ? new[] { MonitorCamera } : Array.Empty<Camera>();
            int seed = 1000 + (Definition != null ? Definition.Number : 0);
            _composition.Configure(_installers.ToArray(), _viewScope, _world, cameras, seed, false, false);
            _world.Configure(Root.transform, _anchorSet, _composition, _groundSurface, _groundHeight);
            StationCameraPolicy policy = StationRoot.PolicyFor(Kind, Definition != null ? Definition.Composes : null);
            float width = Kind == StationKind.Arena ? ArenaSize * Span : TarimaSize;
            float depth = Kind == StationKind.Arena ? ArenaSize : TarimaSize;
            _station.Configure(Definition, EffectCode, Kind, Span, policy, new Vector3(width, 4f, depth), _composition, _world,
                _anchorSet, _viewScope, MonitorCamera);
            _station.SetScenario(_scenario);
            if (Definition != null && Definition.LoopSeconds > 0f)
            {
                _station.SetFallbackLoopSeconds(Definition.LoopSeconds);
            }

            return Root;
        }

        /// <summary>Descarta el temporal sin guardar (si el builder de la rebanada falla a mitad).</summary>
        public void Discard()
        {
            if (Root != null)
            {
                UnityEngine.Object.DestroyImmediate(Root);
            }

            if (_hasPreviewScene)
            {
                EditorSceneManager.ClosePreviewScene(_previewScene);
                _hasPreviewScene = false;
            }
        }

        // ------------------------------------------------------------------ interno

        private void AddSharedInstallers()
        {
            if (!_sharedLoaded)
            {
                _sharedLoaded = true;
                _windInstaller = ShowcaseBuildUtil.SharedInstaller(ShowcaseBuildUtil.WindInstallerPath, _log);
                _soundInstaller = ShowcaseBuildUtil.SharedInstaller(ShowcaseBuildUtil.SoundInstallerPath, _log);
            }

            AddIfMissing(_windInstaller);
            AddIfMissing(_soundInstaller);
        }

        private void AddIfMissing(InstallerAsset installer)
        {
            if (installer != null && !_installers.Contains(installer))
            {
                _installers.Add(installer);
            }
        }

        private void BuildStandard()
        {
            bool doubleArena = Kind == StationKind.Arena && Span >= 2;
            _cameraTarget = doubleArena ? DoubleArenaCameraTarget : DefaultCameraTarget;
            if (Kind == StationKind.Monitor)
            {
                // Mismo lugar que el ancla por defecto, pero mirando al centro de la pantalla.
                _cameraTarget = new Vector3(0f, TarimaHeight + ScreenBottomAboveStage + ScreenHeight * 0.5f, ScreenZ);
            }

            switch (Kind)
            {
                case StationKind.Arena:
                    BuildArena();
                    break;
                case StationKind.Monitor:
                    BuildTarima(false);
                    BuildMonitor();
                    break;
                default:
                    BuildTarima(true);
                    break;
            }

            Vector3 content = ContentOrigin;
            Anchor(StationAnchors.CenterName, content + new Vector3(0f, FloorHeight, 0f));
            Anchor(StationAnchors.GroundName, content + new Vector3(0f, FloorHeight, 0f));
            Anchor(StationAnchors.TargetName, content + new Vector3(0f, FloorHeight + 1f, 0f));
            Anchor(StationAnchors.CameraName, doubleArena ? DoubleArenaCameraAnchor : DefaultCameraAnchor);
            if (Kind == StationKind.Monitor)
            {
                Anchor("Pantalla", new Vector3(0f, StageTop + ScreenBottomAboveStage + ScreenHeight * 0.5f, ScreenZ));
            }

            _groundSurface = Kind == StationKind.Arena ? SurfaceKind.Dirt : SurfaceKind.Concrete;
            _groundHeight = FloorHeight;
            AddSharedInstallers();
        }

        private void BuildTarima(bool withBackdrop)
        {
            FloorHeight = TarimaHeight;
            Mesh tarima = ShowcaseBuildUtil.ForgeMesh("M_Tarima", PrimitiveType.Cube, ShowcaseBuildUtil.ThinAxis.Y, _log);
            GameObject stage = ShowcaseBuildUtil.MeshObject(Props, "Tarima", tarima, ShowcaseBuildUtil.StageMaterial(_log));
            ShowcaseBuildUtil.Fit(stage.transform, tarima, new Vector3(0f, TarimaHeight * 0.5f, 0f), new Vector3(TarimaSize, TarimaHeight, TarimaSize));
            if (!withBackdrop)
            {
                return;
            }

            Mesh backdrop = ShowcaseBuildUtil.ForgeMesh("M_Fondo", PrimitiveType.Cube, ShowcaseBuildUtil.ThinAxis.Z, _log);
            GameObject back = ShowcaseBuildUtil.MeshObject(Props, "Fondo", backdrop, ShowcaseBuildUtil.BackdropMaterial(_log));
            ShowcaseBuildUtil.Fit(back.transform, backdrop,
                new Vector3(0f, TarimaHeight + BackdropHeight * 0.5f, TarimaSize * 0.5f + BackdropThickness * 0.5f),
                new Vector3(BackdropWidth, BackdropHeight, BackdropThickness));
        }

        private void BuildArena()
        {
            FloorHeight = 0f;
            Mesh slab = ShowcaseBuildUtil.Primitive(PrimitiveType.Cube);
            GameObject arena = ShowcaseBuildUtil.MeshObject(Props, "Arena", slab, ShowcaseBuildUtil.ArenaMaterial(_log));
            ShowcaseBuildUtil.Fit(arena.transform, slab, new Vector3(0f, -ArenaThickness * 0.5f, 0f),
                new Vector3(ArenaSize * Span, ArenaThickness, ArenaSize));
        }

        private void BuildMonitor()
        {
            Transform monitor = ShowcaseBuildUtil.Child(Root.transform, "Monitor");
            float screenCenterY = StageTop + ScreenBottomAboveStage + ScreenHeight * 0.5f;

            RenderTexture texture = ShowcaseBuildUtil.MonitorTexture(EffectCode, MonitorTextureWidth, MonitorTextureHeight, _log);
            Material screenMaterial = ShowcaseBuildUtil.ScreenMaterial(EffectCode, texture, _log);
            Mesh quad = ShowcaseBuildUtil.ForgeMesh("M_Quad", PrimitiveType.Quad, ShowcaseBuildUtil.ThinAxis.Z, _log);
            GameObject screen = ShowcaseBuildUtil.MeshObject(monitor, "Pantalla", quad, screenMaterial);
            ShowcaseBuildUtil.Fit(screen.transform, quad, new Vector3(0f, screenCenterY, ScreenZ), new Vector3(ScreenWidth, ScreenHeight, 0f));
            screen.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            Mesh cube = ShowcaseBuildUtil.Primitive(PrimitiveType.Cube);
            GameObject frame = ShowcaseBuildUtil.MeshObject(monitor, "Marco", cube, ShowcaseBuildUtil.FrameMaterial(_log));
            ShowcaseBuildUtil.Fit(frame.transform, cube, new Vector3(0f, screenCenterY, ScreenZ + 0.06f), new Vector3(ScreenWidth + 0.2f, ScreenHeight + 0.2f, 0.1f));
            GameObject stand = ShowcaseBuildUtil.MeshObject(monitor, "Soporte", cube, ShowcaseBuildUtil.FrameMaterial(_log));
            ShowcaseBuildUtil.Fit(stand.transform, cube, new Vector3(0f, StageTop + ScreenBottomAboveStage * 0.5f, ScreenZ + 0.06f),
                new Vector3(0.25f, ScreenBottomAboveStage, 0.25f));

            Diorama = ShowcaseBuildUtil.Child(monitor, "Diorama");
            Diorama.localPosition = DioramaOffset(Column);
            GameObject floor = ShowcaseBuildUtil.MeshObject(Diorama, "Piso", cube, ShowcaseBuildUtil.ArenaMaterial(_log));
            ShowcaseBuildUtil.Fit(floor.transform, cube, new Vector3(0f, -ArenaThickness * 0.5f, 0f), new Vector3(ArenaSize, ArenaThickness, ArenaSize));
            GameObject backdrop = ShowcaseBuildUtil.MeshObject(Diorama, "Fondo", cube, ShowcaseBuildUtil.BackdropMaterial(_log));
            ShowcaseBuildUtil.Fit(backdrop.transform, cube, new Vector3(0f, 3f, ArenaSize * 0.5f), new Vector3(ArenaSize, 6f, BackdropThickness));

            var cameraObject = new GameObject("CamaraMonitor");
            cameraObject.transform.SetParent(monitor, false);
            Vector3 eye = Diorama.localPosition + DefaultCameraAnchor;
            Vector3 target = Diorama.localPosition + DefaultCameraTarget;
            cameraObject.transform.localPosition = eye;
            cameraObject.transform.localRotation = Quaternion.LookRotation(target - eye, Vector3.up);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = MonitorFieldOfView;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = MonitorFarClip;
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.targetTexture = texture;
            ShowcaseBuildUtil.ConfigureCamera(camera, _log);
            MonitorCamera = camera;
            FloorHeight = 0f;   // el efecto vive en el diorama
        }

        private static string StationName(string code, string slug)
        {
            return string.IsNullOrEmpty(slug) ? code + "_Station" : code + "_" + slug + "_Station";
        }

        private static string CodeFromPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return "SIN-CODIGO";
            }

            string file = System.IO.Path.GetFileNameWithoutExtension(path);
            int underscore = file.IndexOf('_');
            return underscore > 0 ? file.Substring(0, underscore) : file;
        }
    }

    /// <summary>Utilidades compartidas por los constructores del showcase (sólo escriben bajo carpetas generadas).</summary>
    internal static class ShowcaseBuildUtil
    {
        public const string FinalRoot = "Assets/E_VFX/Final/";
        public const string MaterialsFolder = "Materials/Showcase/";
        public const string WindInstallerPath = "Data/Installers/Shared/WindCueInstaller.asset";
        public const string SoundInstallerPath = "Data/Installers/Shared/SoundCueInstaller.asset";
        public const string LitShader = "Universal Render Pipeline/Lit";
        public const string UnlitShader = "Universal Render Pipeline/Unlit";

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        public enum ThinAxis { X, Y, Z }

        public static string FullPath(string path)
        {
            if (path.StartsWith("Assets/", StringComparison.Ordinal))
            {
                return path;
            }

            return FinalRoot + path.TrimStart('/');
        }

        public static string Directory(string assetPath)
        {
            int slash = assetPath.LastIndexOf('/');
            return slash > 0 ? assetPath.Substring(0, slash) : assetPath;
        }

        /// <summary>Crea las carpetas que falten ("Assets/E_VFX/Final/Prefabs/Stations").</summary>
        public static void EnsureFolder(string folder)
        {
            folder = folder.TrimEnd('/');
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = Directory(folder);
            if (parent != folder)
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folder.Substring(parent.Length + 1));
        }

        public static Transform Child(Transform parent, string name)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform existing = parent.GetChild(i);
                if (string.Equals(existing.name, name, StringComparison.Ordinal))
                {
                    return existing;
                }
            }

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        public static GameObject MeshObject(Transform parent, string name, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        public static Mesh Primitive(PrimitiveType type)
        {
            switch (type)
            {
                case PrimitiveType.Quad: return Resources.GetBuiltinResource<Mesh>("Quad.fbx");
                case PrimitiveType.Sphere: return Resources.GetBuiltinResource<Mesh>("New-Sphere.fbx");
                case PrimitiveType.Cylinder: return Resources.GetBuiltinResource<Mesh>("New-Cylinder.fbx");
                case PrimitiveType.Capsule: return Resources.GetBuiltinResource<Mesh>("New-Capsule.fbx");
                case PrimitiveType.Plane: return Resources.GetBuiltinResource<Mesh>("New-Plane.fbx");
                default: return Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            }
        }

        /// <summary>
        /// Malla de la forja (WP-16c) o, si no existe o su eje más delgado no es el esperado, la primitiva de Unity
        /// (con aviso).
        /// </summary>
        public static Mesh ForgeMesh(string name, PrimitiveType fallback, ThinAxis thin, ILog log)
        {
            Mesh mesh = SharedAssets.LoadMesh(name);
            if (mesh == null)
            {
                log.Warn("Showcase: falta la malla " + name + " de la forja; se usa la primitiva " + fallback + ".");
                return Primitive(fallback);
            }

            Vector3 size = mesh.bounds.size;
            float axis = thin == ThinAxis.X ? size.x : thin == ThinAxis.Y ? size.y : size.z;
            if (axis > Mathf.Min(size.x, Mathf.Min(size.y, size.z)) + 1e-4f)
            {
                log.Warn("Showcase: la malla " + name + " no es delgada en " + thin + " (" + size + "); se usa la primitiva " + fallback + ".");
                return Primitive(fallback);
            }

            return mesh;
        }

        /// <summary>Escala y ubica <paramref name="target"/> para que los límites de la malla ocupen la caja (local, sin rotación).</summary>
        public static void Fit(Transform target, Mesh mesh, Vector3 center, Vector3 size)
        {
            Bounds bounds = mesh != null ? mesh.bounds : new Bounds(Vector3.zero, Vector3.one);
            var scale = new Vector3(Ratio(size.x, bounds.size.x), Ratio(size.y, bounds.size.y), Ratio(size.z, bounds.size.z));
            target.localScale = scale;
            target.localRotation = Quaternion.identity;
            target.localPosition = center - Vector3.Scale(scale, bounds.center);
        }

        private static float Ratio(float wanted, float actual)
        {
            if (actual < 1e-4f)
            {
                return 1f;   // malla plana en ese eje
            }

            return wanted < 1e-4f ? 1f : wanted / actual;
        }

        // ------------------------------------------------------------------ materiales

        public static Material PropMaterial(ILog log) => Lit("MAT_Showcase_Utileria", new Color(0.55f, 0.56f, 0.58f), log);

        public static Material StageMaterial(ILog log) => Lit("MAT_Showcase_Tarima", new Color(0.36f, 0.37f, 0.4f), log);

        public static Material BackdropMaterial(ILog log) => Lit("MAT_Showcase_Fondo", new Color(0.62f, 0.63f, 0.65f), log);

        public static Material ArenaMaterial(ILog log) => Lit("MAT_Showcase_Arena", new Color(0.42f, 0.38f, 0.33f), log);

        public static Material FrameMaterial(ILog log) => Lit("MAT_Showcase_Marco", new Color(0.12f, 0.12f, 0.13f), log);

        public static Material FloorMaterial(ILog log) => Lit("MAT_Showcase_Suelo", new Color(0.30f, 0.31f, 0.30f), log);

        public static Material Lit(string name, Color color, ILog log)
        {
            Material material = LoadOrCreate(MaterialsFolder + name + ".mat", LitShader, log);
            material.SetColor(BaseColorId, color);
            if (material.HasProperty(ColorId))
            {
                material.SetColor(ColorId, color);
            }

            if (material.HasProperty(SmoothnessId))
            {
                material.SetFloat(SmoothnessId, 0.15f);
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        public static Material Unlit(string name, Color color, ILog log)
        {
            Material material = LoadOrCreate(MaterialsFolder + name + ".mat", UnlitShader, log);
            material.SetColor(BaseColorId, color);
            if (material.HasProperty(ColorId))
            {
                material.SetColor(ColorId, color);
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        public static Material ScreenMaterial(string effectCode, Texture texture, ILog log)
        {
            Material material = LoadOrCreate(MaterialsFolder + "MAT_Pantalla_" + effectCode + ".mat", UnlitShader, log);
            material.SetColor(BaseColorId, Color.white);
            material.SetTexture(BaseMapId, texture);
            if (material.HasProperty("_MainTex"))
            {
                material.SetTexture("_MainTex", texture);
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material LoadOrCreate(string relativePath, string shaderName, ILog log)
        {
            string path = FinalRoot + relativePath;
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                log.Warn("Showcase: no se encontró el shader " + shaderName + "; se usa Unlit/Color.");
                shader = Shader.Find("Unlit/Color");
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                EnsureFolder(Directory(path));
                material = new Material(shader) { name = System.IO.Path.GetFileNameWithoutExtension(path) };
                AssetDatabase.CreateAsset(material, path);
            }
            else if (shader != null && material.shader != shader)
            {
                material.shader = shader;
            }

            return material;
        }

        // ------------------------------------------------------------------ texturas, instaladores, cámaras

        /// <summary><c>Data/Rendering/RT_&lt;código&gt;.renderTexture</c> (carga o crea; conserva el GUID).</summary>
        public static RenderTexture MonitorTexture(string effectCode, int width, int height, ILog log)
        {
            string path = FinalRoot + "Data/Rendering/RT_" + effectCode + ".renderTexture";
            RenderTexture texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (texture == null)
            {
                EnsureFolder(Directory(path));
                texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
                {
                    name = "RT_" + effectCode,
                    antiAliasing = 1,
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear,
                };
                AssetDatabase.CreateAsset(texture, path);
                log.Info("Showcase: creada " + path + ".");
            }
            else if (texture.width != width || texture.height != height)
            {
                texture.Release();
                texture.width = width;
                texture.height = height;
                EditorUtility.SetDirty(texture);
            }

            return texture;
        }

        public static InstallerAsset SharedInstaller(string relativePath, ILog log)
        {
            InstallerAsset installer = AssetDatabase.LoadAssetAtPath<InstallerAsset>(FinalRoot + relativePath);
            if (installer == null)
            {
                log.Warn("Showcase: falta " + FinalRoot + relativePath + " (instalador compartido); la estación queda sin él.");
            }

            return installer;
        }

        /// <summary>
        /// Índice del renderer del showcase (<c>VFXFinal_Renderer</c>, buscado por nombre) en el asset de URP activo;
        /// -1 = el de por defecto. Fase 2 SP: ya no es el 2 fijo (ver <see cref="ShowcaseRendererIndex"/>).
        /// </summary>
        public static int RendererIndexOrDefault(ILog log)
        {
            return ShowcaseRendererIndex.Resolve(log);
        }

        /// <summary>
        /// Cámara nueva del showcase (plan, 10.2): renderer 2 si existe, profundidad y color On, CameraShaderGlobals y
        /// OutlineCameraSettings.
        /// </summary>
        public static void ConfigureCamera(Camera camera, ILog log)
        {
            UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
            int index = RendererIndexOrDefault(log);
            if (index >= 0)
            {
                data.SetRenderer(index);
            }

            data.requiresDepthOption = CameraOverrideOption.On;
            data.requiresColorOption = CameraOverrideOption.On;
            data.renderShadows = true;
            if (camera.GetComponent<CameraShaderGlobals>() == null)
            {
                camera.gameObject.AddComponent<CameraShaderGlobals>();
            }

            if (camera.GetComponent<OutlineCameraSettings>() == null)
            {
                camera.gameObject.AddComponent<OutlineCameraSettings>();
            }
        }
    }
}
