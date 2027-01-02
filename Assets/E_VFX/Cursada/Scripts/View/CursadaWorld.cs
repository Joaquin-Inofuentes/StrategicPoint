// VFXFinal · efectos de cursada (U-03) · cada técnica aplicada sobre el escenario real
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>Qué lugar es: decide color del acumulado, clima y suciedad.</summary>
    public enum CursadaAmbiente
    {
        Bosque,
        Ruta,
        Ciudad,
    }

    /// <summary>
    /// Los efectos de cursada puestos en contexto: barro con huellas, suciedad acumulada sobre restos y techos,
    /// parabrisas sucios, balizas de alarma, contorno de interactuables, ceniza o llovizna, niebla baja, charcos y humo de
    /// restos. Quien la usa le pasa los objetos de la escena; ella sólo crea objetos propios sin colliders
    /// (<c>VFXF_Cursada_*</c>), que siguen a su objetivo sin colgarse de él.
    /// </summary>
    public sealed class CursadaWorld : IDisposable
    {
        public const string HaloShaderName = "VFXF_CursadaHalo";
        public const string OutlineShaderName = "VFXF_CursadaContorno";
        public const string RootName = "VFXF_Cursada_Contexto";

        private sealed class Item
        {
            public string Id;
            public GameObject Go;
            public Transform Target;
            public Vector3 Offset;
            public Quaternion Turn;
            public bool Follows;
            public bool Near = true;
        }

        private readonly List<UnityEngine.Object> _owned = new List<UnityEngine.Object>();
        private readonly List<Item> _items = new List<Item>();
        private readonly List<CursadaTracksRig> _mud = new List<CursadaTracksRig>();
        private readonly Dictionary<object, Vector3> _lastStep = new Dictionary<object, Vector3>();
        private readonly HashSet<string> _off = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, Material> _materials = new Dictionary<string, Material>();
        private CursadaOutpostSettings _settings;
        private CursadaBindingAsset _binding;
        private Camera _main;
        private Transform _focus;
        private ILog _log;
        private GameObject _root;
        private CursadaOutlineRig _outline;
        private GameObject _weather;
        private GameObject _ash;
        private GameObject _drizzle;
        private int _layerOutline;
        private int _layerWiper;
        private int _seed = 7919;
        private bool _alert;

        private CursadaWorld()
        {
        }

        public GameObject Root => _root;

        public bool Alert => _alert;

        public IReadOnlyList<CursadaTracksRig> MudPatches => _mud;

        /// <summary>Efectos (CU y CX) que ya tienen al menos un objeto en la escena.</summary>
        public int StationCount
        {
            get
            {
                var ids = new HashSet<string>();
                for (int i = 0; i < _items.Count; i++)
                {
                    ids.Add(_items[i].Id);
                }

                return ids.Count;
            }
        }

        /// <summary>Objetos propios de un efecto ("CU-01".."CU-10", "CX-01", "CX-02").</summary>
        public void ObjectsOf(string id, List<GameObject> into)
        {
            into.Clear();
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == id && _items[i].Go != null)
                {
                    into.Add(_items[i].Go);
                }
            }
        }

        /// <summary>Muestra u oculta los objetos de un efecto (interruptor del panel).</summary>
        public void SetStationVisible(string id, bool visible)
        {
            bool changed = visible ? _off.Remove(id) : _off.Add(id);
            if (!changed)
            {
                return;
            }

            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == id)
                {
                    Apply(_items[i]);
                }
            }
        }

        /// <summary>Devuelve null si falta el binding.</summary>
        public static CursadaWorld Build(
            CursadaBindingAsset binding, Camera main, Transform focus, ILog log, CursadaOutpostSettings settings = null)
        {
            if (binding == null)
            {
                log?.Warn("Cursada: sin binding, no se arman los efectos en contexto.");
                return null;
            }

            var world = new CursadaWorld
            {
                _settings = settings != null ? settings : CursadaOutpostSettings.LoadOrDefault(),
                _binding = binding,
                _main = main,
                _focus = focus,
                _log = log,
                _root = new GameObject(RootName),
            };
            world._layerOutline = CursadaLayers.FindFree(8, 0);
            world._layerWiper = world._layerOutline < 0
                ? CursadaLayers.NotFound
                : CursadaLayers.FindFree(world._layerOutline + 1, 1 << world._layerOutline);
            return world;
        }

        public void Dispose()
        {
            Kill(_root);
            for (int i = 0; i < _owned.Count; i++)
            {
                Kill(_owned[i]);
            }

            _owned.Clear();
            _items.Clear();
            _mud.Clear();
            _materials.Clear();
            _lastStep.Clear();
        }

        /// <summary>Por cuadro: sigue objetivos, apaga lo lejano, enciende las balizas en alerta y mueve el clima.</summary>
        public void Tick(Vector3 focus, Vector3 eye, bool alert, CursadaAmbiente ambiente)
        {
            _alert = alert;
            float radius = _settings.ActivationRadius * _settings.ActivationRadius;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                Item item = _items[i];
                if (item.Go == null || (item.Follows && item.Target == null))
                {
                    Kill(item.Go);
                    _items.RemoveAt(i);
                    continue;
                }

                if (item.Follows)
                {
                    item.Go.transform.SetPositionAndRotation(item.Target.TransformPoint(item.Offset), item.Target.rotation * item.Turn);
                }

                if (item.Go != _weather)
                {
                    Vector3 at = item.Go.transform.position;
                    item.Near = (focus - at).sqrMagnitude <= radius || (eye - at).sqrMagnitude <= radius;
                }

                Apply(item);
            }

            if (_weather != null)
            {
                _weather.transform.position = focus + Vector3.up * 7f;
                SetActive(_ash, ambiente == CursadaAmbiente.Ciudad);
                SetActive(_drizzle, ambiente == CursadaAmbiente.Bosque);
            }
        }

        private void Apply(Item item)
        {
            if (item.Go != null)
            {
                SetActive(item.Go, !_off.Contains(item.Id) && item.Near && (item.Id != "CU-04" || _alert));
            }
        }

        private static void SetActive(GameObject go, bool active)
        {
            if (go != null && go.activeSelf != active)
            {
                go.SetActive(active);
            }
        }

        private Item Add(string id, GameObject go, Transform target = null)
        {
            var item = new Item { Id = id, Go = go };
            if (target != null)
            {
                item.Target = target;
                item.Follows = true;
                item.Offset = target.InverseTransformPoint(go.transform.position);
                item.Turn = Quaternion.Inverse(target.rotation) * go.transform.rotation;
            }

            go.transform.SetParent(_root.transform, true);
            _items.Add(item);
            Apply(item);
            return item;
        }

        // ---------------- CU-01 barro blando + CU-06 huellas ----------------

        /// <summary>Parche de barro apoyado en el suelo, de borde irregular, que se hunde donde pisan.</summary>
        public void AddBarro(Vector3 position, float radius)
        {
            if (_binding.SnowGround == null || !_settings.IsOn("CU-01"))
            {
                return;
            }

            Material mud = Track(new Material(_binding.SnowGround) { name = "VFXF_Cursada_BarroBlando" });
            SetColor(mud, "_Color", new Color(0.2f, 0.14f, 0.09f, 1f));
            SetColor(mud, "_Color_1", new Color(0.13f, 0.09f, 0.06f, 1f));
            SetFloat(mud, "_Snow_level", 0.06f);
            SetFloat(mud, "_metallic", 0.15f);
            SetFloat(mud, "_rougness", 0.3f);

            Vector3 center = Ground(position);
            var go = MeshObject("VFXF_Cursada_Barro", center, Track(Disc(center, radius, 0.02f, _seed++)), mud);
            Add("CU-01", go);
            if (_settings.IsOn("CU-06"))
            {
                CursadaTracksRig rig = CursadaTracksRig.Create(mud, center, radius);
                _mud.Add(rig);
                Add("CU-06", rig.gameObject);
            }
        }

        /// <summary>Huella de quien se mueve sobre el barro (soldado o vehículo). <paramref name="who"/> lo identifica.</summary>
        public bool Stamp(object who, Vector3 position, float radius)
        {
            if (_lastStep.TryGetValue(who, out Vector3 last) && (position - last).sqrMagnitude < 0.12f)
            {
                return false;
            }

            _lastStep[who] = position;
            bool stamped = false;
            for (int i = 0; i < _mud.Count; i++)
            {
                stamped |= _mud[i] != null && _mud[i].Stamp(position, radius);
            }

            return stamped;
        }

        // ---------------- CU-02 polvo y ceniza acumulados ----------------

        /// <summary>
        /// Capa despareja de suciedad sobre las caras de arriba más grandes del objetivo (restos, vehículos, techos
        /// bajos). <paramref name="skip"/> excluye renderers (nunca sobre soldados).
        /// </summary>
        public bool AddAcumulado(Transform target, CursadaAmbiente ambiente, Predicate<Renderer> skip = null)
        {
            if (target == null || _binding.SnowVehicle == null || !_settings.IsOn("CU-02"))
            {
                return false;
            }

            var tops = new List<MeshFilter>();
            foreach (MeshFilter filter in target.GetComponentsInChildren<MeshFilter>())
            {
                var renderer = filter.GetComponent<MeshRenderer>();
                if (renderer == null || !renderer.enabled || filter.sharedMesh == null || filter.transform.up.y < 0.95f
                    || TopArea(filter) < 0.6f || (skip != null && skip(renderer)))
                {
                    continue;
                }

                tops.Add(filter);
            }

            if (tops.Count == 0)
            {
                return false;
            }

            tops.Sort((a, b) => TopArea(b).CompareTo(TopArea(a)));
            Material dirt = Dirt(ambiente);
            for (int i = 0; i < tops.Count && i < 3; i++)
            {
                Mesh mesh = Track(TopCrust(tops[i], _seed++, out Vector3 center));
                Add("CU-02", MeshObject("VFXF_Cursada_Acumulado", center, mesh, dirt), target);
            }

            return true;
        }

        private static float TopArea(MeshFilter filter)
        {
            Vector3 size = Vector3.Scale(filter.sharedMesh.bounds.size, filter.transform.lossyScale);
            return Mathf.Abs(size.x * size.z);
        }

        private Material Dirt(CursadaAmbiente ambiente)
        {
            string key = "Acumulado_" + ambiente;
            if (_materials.TryGetValue(key, out Material cached))
            {
                return cached;
            }

            Color top = ambiente == CursadaAmbiente.Ruta ? new Color(0.5f, 0.43f, 0.32f, 1f)
                : ambiente == CursadaAmbiente.Ciudad ? new Color(0.36f, 0.35f, 0.34f, 1f)
                : new Color(0.22f, 0.16f, 0.1f, 1f);
            Material material = Track(new Material(_binding.SnowVehicle) { name = "VFXF_Cursada_" + key });
            Texture2D under = Track(new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = "VFXF_Cursada_Base" });
            Color c = top * 0.55f;
            c.a = 1f;
            under.SetPixels(new[] { c, c, c, c });
            under.Apply();
            if (material.HasProperty("_Textura"))
            {
                material.SetTexture("_Textura", under);
            }

            SetColor(material, "_Color", top);
            SetFloat(material, "_snow_level", 0.45f);
            SetFloat(material, "_Snow_angle", 0.85f);
            _materials.Add(key, material);
            return material;
        }

        // ---------------- CU-03 parabrisas con lluvia y polvo ----------------

        /// <summary>Parabrisas con limpiaparabrisas en el frente de un vehículo.</summary>
        public bool AddParabrisas(Transform target)
        {
            if (target == null || _binding.Windshield == null || _layerWiper < 0 || !_settings.IsOn("CU-03")
                || !LocalBounds(target, out Bounds b))
            {
                return false;
            }

            Vector3 scale = target.lossyScale;
            float width = Mathf.Clamp(b.size.x * Mathf.Abs(scale.x) * 0.55f, 0.7f, 1.4f);
            var local = new Vector3(b.center.x, b.min.y + b.size.y * 0.72f, b.max.z);
            Vector3 position = target.TransformPoint(local) + target.forward * 0.12f;
            // El frente del quad es -Z: girado para que mire hacia adelante del vehículo.
            Quaternion rotation = Quaternion.LookRotation(-target.forward, Vector3.up) * Quaternion.Euler(20f, 0f, 0f);
            CursadaWindshieldRig glass = CursadaWindshieldRig.Create(
                _main, _binding.Windshield, _binding.WiperMask, position, rotation, _layerWiper, width / 2.4f);
            glass.name = "VFXF_Cursada_Parabrisas";
            Add("CU-03", glass.gameObject, target);
            return true;
        }

        // ---------------- CU-04 balizas de alarma ----------------

        /// <summary>Baliza roja y ámbar sobre una torre o un portón; sólo se enciende con la base en alerta.</summary>
        public bool AddBaliza(Transform target)
        {
            if (target == null || !_settings.IsOn("CU-04") || !WorldBounds(target, out Bounds b))
            {
                return false;
            }

            var beacon = new GameObject("VFXF_Cursada_Baliza");
            beacon.transform.position = new Vector3(b.center.x, b.max.y + 0.2f, b.center.z);
            Part(beacon.transform, PrimitiveType.Cube, "VFXF_Cursada_BaseBaliza", Vector3.zero, new Vector3(1f, 0.18f, 0.4f), Flat("BaseBaliza", new Color(0.08f, 0.08f, 0.09f, 1f)));

            Shader haloShader = CursadaRecursos.Cargar<Shader>(HaloShaderName);
            var glow = new Material[2];
            var lights = new Light[2];
            var colors = new[] { _settings.LeftLight, _settings.RightLight };
            for (int i = 0; i < 2; i++)
            {
                var at = new Vector3(i == 0 ? -0.3f : 0.3f, 0.22f, 0f);
                if (_binding.PatrolLights != null)
                {
                    Material lens = Shared("Lente_" + i, _binding.PatrolLights);
                    SetColor(lens, "_Color", colors[i]);
                    Part(beacon.transform, PrimitiveType.Cube, "VFXF_Cursada_Lente", at, new Vector3(0.34f, 0.26f, 0.3f), lens);
                }

                if (haloShader != null)
                {
                    glow[i] = Track(new Material(haloShader) { name = "VFXF_Cursada_HaloBaliza" });
                    SetColor(glow[i], "_Color", colors[i]);
                    GameObject halo = Part(beacon.transform, PrimitiveType.Quad, "VFXF_Cursada_LuzBaliza", at, new Vector3(1.6f, 1.6f, 1f), glow[i]);
                    halo.AddComponent<CursadaFacing>().Bind(_main);
                }

                var lamp = new GameObject("VFXF_Cursada_Foco");
                lamp.transform.SetParent(beacon.transform, false);
                lamp.transform.localPosition = at + Vector3.up * 0.4f;
                lights[i] = lamp.AddComponent<Light>();
                lights[i].type = LightType.Point;
                lights[i].color = colors[i];
                lights[i].range = _settings.LightRange;
                lights[i].shadows = LightShadows.None;
            }

            beacon.AddComponent<CursadaPatrolLights>().Bind(glow, lights, colors, _settings);
            Add("CU-04", beacon, target);
            return true;
        }

        // ---------------- CU-05 contorno al apuntar ----------------

        /// <summary>Contornea un objeto real (interactuable, barril, recogible) al apuntarlo o acercarse.</summary>
        public bool AddContorno(Renderer target)
        {
            if (target == null || _focus == null || !_settings.IsOn("CU-05") || _layerOutline < 0 || _main == null)
            {
                return false;
            }

            if (_outline == null)
            {
                Shader overlay = CursadaRecursos.Cargar<Shader>(OutlineShaderName);
                if (_binding.OutlineGeometry == null || overlay == null)
                {
                    _log?.Warn("Cursada: contorno (CU-05) omitido: falta material o shader.");
                    return false;
                }

                _outline = CursadaOutlineRig.Create(
                    _main, _binding.OutlineGeometry, overlay, _layerOutline, _settings.OutlineThickness, _settings.OutlinePulseHz);
                _outline.transform.SetParent(_root.transform, true);
            }

            var anchor = new GameObject("VFXF_Cursada_Contorno");
            anchor.transform.position = target.bounds.center;
            anchor.AddComponent<CursadaProximityHighlight>().Bind(
                _outline, target, _focus, _settings.NearRadius, _main, _settings.AimAngle, _settings.AimDistance);
            Add("CU-05", anchor, target.transform);
            return true;
        }

        // ---------------- CU-09 ceniza y pavesas / llovizna ----------------

        /// <summary>El clima que acompaña al jugador: ceniza con brasas en la ciudad, llovizna fina en el bosque.</summary>
        public void AddClima()
        {
            if (_weather != null || _binding.SnowParticles == null || !_settings.IsOn("CU-09"))
            {
                return;
            }

            _weather = new GameObject("VFXF_Cursada_Clima");
            Texture2D flake = Track(Speck(16, 16, false));
            _ash = new GameObject("VFXF_Cursada_Ceniza");
            _ash.transform.SetParent(_weather.transform, false);
            Weather(_ash.transform, "VFXF_Cursada_Pavesas_Ceniza", Particle("Ceniza", flake, new Color(0.36f, 0.35f, 0.34f, 0.9f), new Color(0.12f, 0.11f, 0.1f, 1f)),
                600, 80f, 7f, 0.04f, 0.05f, 0.12f);
            Weather(_ash.transform, "VFXF_Cursada_Pavesas", Particle("Pavesas", flake, new Color(0.6f, 0.28f, 0.08f, 1f), new Color(0.9f, 0.35f, 0.05f, 1f)),
                40, 5f, 6f, 0.02f, 0.03f, 0.06f);
            _drizzle = new GameObject("VFXF_Cursada_Llovizna");
            _drizzle.transform.SetParent(_weather.transform, false);
            ParticleSystem rain = Weather(_drizzle.transform, "VFXF_Cursada_Gotas", Particle("Llovizna", Track(Speck(4, 32, true)), new Color(0.35f, 0.42f, 0.5f, 0.6f), new Color(0.08f, 0.1f, 0.14f, 1f)),
                700, 420f, 1.3f, 0.9f, 0.04f, 0.07f);
            var streak = rain.GetComponent<ParticleSystemRenderer>();
            streak.renderMode = ParticleSystemRenderMode.Stretch;
            streak.lengthScale = 4f;
            Add("CU-09", _weather);
        }

        private Material Particle(string key, Texture2D texture, Color color, Color emission)
        {
            Material material = Shared(key, _binding.SnowParticles);
            if (material.HasProperty("_Texture2D"))
            {
                material.SetTexture("_Texture2D", texture);
            }

            SetColor(material, "_Color", color);
            SetColor(material, "_coloemissive", emission);
            return material;
        }

        private static ParticleSystem Weather(
            Transform parent, string name, Material material, int max, float rate, float life, float gravity, float minSize, float maxSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var system = go.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = life;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
            main.gravityModifier = gravity;
            main.maxParticles = max;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(18f, 0.2f, 18f);
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            system.Play();
            return system;
        }

        private static Texture2D Speck(int width, int height, bool drop)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { name = drop ? "VFXF_Cursada_Gota" : "VFXF_Cursada_Mota" };
            var random = new System.Random(drop ? 11 : 23);
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f) / width * 2f - 1f;
                    float v = (y + 0.5f) / height * 2f - 1f;
                    float a = Mathf.Clamp01((1f - Mathf.Sqrt(u * u + v * v)) * 2f);
                    if (!drop)
                    {
                        a *= 0.45f + 0.55f * (float)random.NextDouble();   // borde roto, como una ceniza
                    }

                    pixels[y * width + x] = new Color(a, a, a, a);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        // ---------------- CU-10 niebla baja, CX-01 humo, CX-02 charcos ----------------

        public void AddNiebla(Vector3 position)
        {
            if (_binding.FogParticlesPrefab == null || !_settings.IsOn("CU-10"))
            {
                return;
            }

            GameObject fog = UnityEngine.Object.Instantiate(_binding.FogParticlesPrefab);
            fog.name = "VFXF_Cursada_NieblaBaja";
            fog.transform.position = Ground(position) + Vector3.up * 0.5f;
            var grey = new Color(0.3f, 0.32f, 0.34f, 0.4f);
            foreach (ParticleSystemRenderer renderer in fog.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if (renderer.sharedMaterial != null)
                {
                    Material material = Shared("Niebla_" + renderer.sharedMaterial.name, renderer.sharedMaterial);
                    SetColor(material, "_Color", grey);
                    SetColor(material, "_BaseColor", grey);
                    renderer.sharedMaterial = material;
                }

                ParticleSystem.MainModule main = renderer.GetComponent<ParticleSystem>().main;
                main.startColor = grey;
            }

            Add("CU-10", fog);
        }

        /// <summary>Humo oscuro que sale de un resto.</summary>
        public bool AddHumo(Transform wreck)
        {
            if (wreck == null || _binding.FogDomeMesh == null || _binding.FogOuter == null || !_settings.IsOn("CX-01"))
            {
                return false;
            }

            Material smoke = Shared("Humo", _binding.FogOuter);
            SetColor(smoke, "_Color", new Color(0.1f, 0.1f, 0.11f, 0.7f));
            GameObject go = MeshObject("VFXF_Cursada_HumoDeRestos", wreck.position, _binding.FogDomeMesh, smoke);
            go.transform.localScale = Vector3.one * 1.3f;
            Add("CX-01", go, wreck);
            return true;
        }

        public void AddCharco(Vector3 position, float radius)
        {
            if (_binding.Water == null || !_settings.IsOn("CX-02"))
            {
                return;
            }

            // El material de clase es para un plano grande: en un charco las olas se achican y el color se apaga.
            Material water = Shared("Charco", _binding.Water);
            SetFloat(water, "_Noise_scale", 9f);
            SetFloat(water, "_noise_force", 0.03f);
            SetColor(water, "_Color", new Color(0.09f, 0.11f, 0.12f, 0f));
            Vector3 center = Ground(position);
            Add("CX-02", MeshObject("VFXF_Cursada_Charco", center, Track(Disc(center, radius, 0.035f, _seed++)), water));
        }

        // ---------------- mallas y utilidades ----------------

        private static Vector3 Ground(Vector3 p)
        {
            // Desde poca altura: desde muy arriba el rayo pega en techos de carpas y galpones.
            return Physics.Raycast(p + Vector3.up * 2.5f, Vector3.down, out RaycastHit hit, 30f, ~0, QueryTriggerInteraction.Ignore)
                ? hit.point
                : p;
        }

        // Disco de borde irregular pegado al suelo, con las UV de la máscara de huellas.
        private static Mesh Disc(Vector3 center, float radius, float lift, int seed)
        {
            const int Rings = 8;
            const int Sides = 28;
            var random = new System.Random(seed);
            var edge = new float[Sides];
            for (int s = 0; s < Sides; s++)
            {
                edge[s] = radius * (0.68f + 0.3f * (float)random.NextDouble());
            }

            var vertices = new Vector3[1 + Rings * Sides];
            var uv = new Vector2[vertices.Length];
            var triangles = new List<int>(Rings * Sides * 6);
            for (int i = 0; i < vertices.Length; i++)
            {
                int ring = i == 0 ? 0 : (i - 1) / Sides + 1;
                int side = i == 0 ? 0 : (i - 1) % Sides;
                float angle = side * Mathf.PI * 2f / Sides;
                float r = edge[side] * ring / Rings;
                var local = new Vector3(Mathf.Sin(angle) * r, 0f, Mathf.Cos(angle) * r);
                float height = Ground(center + local).y - center.y;
                local.y = (Mathf.Abs(height) < 0.35f ? height : 0f) + (ring == Rings ? 0.005f : lift);
                vertices[i] = local;
                uv[i] = CursadaTracksRig.UvOf(local, radius);
            }

            for (int s = 0; s < Sides; s++)
            {
                int next = (s + 1) % Sides;
                triangles.Add(0);
                triangles.Add(1 + s);
                triangles.Add(1 + next);
                for (int ring = 0; ring < Rings - 1; ring++)
                {
                    int a = 1 + ring * Sides;
                    int b = a + Sides;
                    triangles.AddRange(new[] { a + s, b + s, b + next, a + s, b + next, a + next });
                }
            }

            return Finish("VFXF_Cursada_Disco", vertices, uv, triangles);
        }

        // Capa rala sobre la cara de arriba de una malla: celdas salteadas y relieve leve.
        private static Mesh TopCrust(MeshFilter filter, int seed, out Vector3 center)
        {
            const int Cells = 6;
            Bounds b = filter.sharedMesh.bounds;
            Transform t = filter.transform;
            center = t.TransformPoint(new Vector3(b.center.x, b.max.y, b.center.z));
            var random = new System.Random(seed);
            var vertices = new Vector3[(Cells + 1) * (Cells + 1)];
            var uv = new Vector2[vertices.Length];
            var triangles = new List<int>(Cells * Cells * 6);
            for (int z = 0; z <= Cells; z++)
            {
                for (int x = 0; x <= Cells; x++)
                {
                    int i = z * (Cells + 1) + x;
                    bool rim = x == 0 || z == 0 || x == Cells || z == Cells;
                    var local = new Vector3(
                        Mathf.Lerp(b.min.x, b.max.x, Mathf.Lerp(0.06f, 0.94f, x / (float)Cells)),
                        b.max.y,
                        Mathf.Lerp(b.min.z, b.max.z, Mathf.Lerp(0.06f, 0.94f, z / (float)Cells)));
                    float lift = rim ? 0.008f : 0.02f + 0.04f * (float)random.NextDouble();
                    vertices[i] = t.TransformPoint(local) + Vector3.up * lift - center;
                    uv[i] = new Vector2(x / (float)Cells, z / (float)Cells);
                }
            }

            for (int z = 0; z < Cells; z++)
            {
                for (int x = 0; x < Cells; x++)
                {
                    bool rim = x == 0 || z == 0 || x == Cells - 1 || z == Cells - 1;
                    if (rim && random.NextDouble() < 0.4)
                    {
                        continue;
                    }

                    int a = z * (Cells + 1) + x;
                    int c = a + Cells + 1;
                    triangles.AddRange(new[] { a, c, c + 1, a, c + 1, a + 1 });
                }
            }

            return Finish("VFXF_Cursada_Costra", vertices, uv, triangles);
        }

        private static Mesh Finish(string name, Vector3[] vertices, Vector2[] uv, List<int> triangles)
        {
            var mesh = new Mesh { name = name, vertices = vertices, uv = uv };
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static bool WorldBounds(Transform target, out Bounds bounds)
        {
            bounds = default;
            bool any = false;
            foreach (MeshRenderer renderer in target.GetComponentsInChildren<MeshRenderer>())
            {
                if (any)
                {
                    bounds.Encapsulate(renderer.bounds);
                }
                else
                {
                    bounds = renderer.bounds;
                    any = true;
                }
            }

            return any;
        }

        private static bool LocalBounds(Transform target, out Bounds bounds)
        {
            bounds = default;
            bool any = false;
            foreach (MeshFilter filter in target.GetComponentsInChildren<MeshFilter>())
            {
                var renderer = filter.GetComponent<MeshRenderer>();
                if (filter.sharedMesh == null || renderer == null || !renderer.enabled)
                {
                    continue;
                }

                Bounds m = filter.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var corner = new Vector3((i & 1) == 0 ? m.min.x : m.max.x, (i & 2) == 0 ? m.min.y : m.max.y, (i & 4) == 0 ? m.min.z : m.max.z);
                    Vector3 p = target.InverseTransformPoint(filter.transform.TransformPoint(corner));
                    if (any)
                    {
                        bounds.Encapsulate(p);
                    }
                    else
                    {
                        bounds = new Bounds(p, Vector3.zero);
                        any = true;
                    }
                }
            }

            return any;
        }

        private T Track<T>(T obj) where T : UnityEngine.Object
        {
            _owned.Add(obj);
            return obj;
        }

        // Una copia por clave: nada de materiales por instancia.
        private Material Shared(string key, Material source)
        {
            if (!_materials.TryGetValue(key, out Material material))
            {
                material = Track(new Material(source) { name = "VFXF_Cursada_" + key });
                _materials.Add(key, material);
            }

            return material;
        }

        // En el ejecutable un primitivo sin material propio sale magenta: el de fábrica no es de URP.
        private Material Flat(string key, Color color)
        {
            if (!_materials.TryGetValue(key, out Material material))
            {
                material = Track(new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "VFXF_Cursada_" + key });
                material.SetColor("_BaseColor", color);
                material.SetColor("_Color", color);   // URP lo conserva en blanco si no se escribe
                _materials.Add(key, material);
            }

            return material;
        }

        private static void SetColor(Material material, string property, Color color)
        {
            if (material.HasProperty(property))
            {
                material.SetColor(property, color);
            }
        }

        private static void SetFloat(Material material, string property, float value)
        {
            if (material.HasProperty(property))
            {
                material.SetFloat(property, value);
            }
        }

        private static GameObject MeshObject(string name, Vector3 position, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        private static GameObject Part(Transform parent, PrimitiveType type, string name, Vector3 localPosition, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;   // Destroy es diferido
                Kill(collider);
            }

            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        private static void Kill(UnityEngine.Object obj)
        {
            if (obj == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                UnityEngine.Object.Destroy(obj);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(obj);
            }
        }
    }
}
