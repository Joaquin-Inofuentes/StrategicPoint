// VFXFinal · WP-28 · efectos de cursada (U-03)
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>
    /// "Puesto nevado": arma por código, delante de un punto de la Operación, las estaciones de los efectos portados en un
    /// grupo compacto (placa de nieve con huellas y nevada; patrullero nevado con parabrisas y luces; objetivo con
    /// contorno al apuntar; banco de niebla; cúpula y agua). Cada estación busca lugar libre en el escenario. Todo se
    /// crea al armar y se destruye al liberar; nada queda en escenas y ningún objeto tiene colliders.
    /// </summary>
    public sealed class CursadaWorld : IDisposable
    {
        public const float SnowSlabSize = 8f;
        public const string HaloShaderName = "VFXF_CursadaHalo";
        public const string OutlineShaderName = "VFXF_CursadaContorno";

        private readonly List<UnityEngine.Object> _owned = new List<UnityEngine.Object>();
        private readonly Dictionary<string, Vector3> _stations = new Dictionary<string, Vector3>();
        private readonly List<CursadaSpot> _taken = new List<CursadaSpot>();
        private readonly Dictionary<string, List<GameObject>> _objects = new Dictionary<string, List<GameObject>>();
        private CursadaOutpostSettings _settings;
        private GameObject _root;

        private CursadaWorld()
        {
        }

        public GameObject Root => _root;

        /// <summary>Efectos armados (los omitidos por configuración, assets o capas libres no cuentan).</summary>
        public int StationCount => _stations.Count;

        /// <summary>Punto del mundo (a nivel del suelo) de la estación de un efecto ("CU-01".."CU-10").</summary>
        public bool TryGetStation(string id, out Vector3 position)
        {
            return _stations.TryGetValue(id, out position);
        }

        /// <summary>Muestra u oculta los objetos de un efecto (interruptor del panel).</summary>
        public void SetStationVisible(string id, bool visible)
        {
            if (!_objects.TryGetValue(id, out List<GameObject> list))
            {
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && list[i].activeSelf != visible)
                {
                    list[i].SetActive(visible);
                }
            }
        }

        private void Register(string id, GameObject go)
        {
            if (!_objects.TryGetValue(id, out List<GameObject> list))
            {
                list = new List<GameObject>();
                _objects.Add(id, list);
            }

            list.Add(go);
        }

        /// <summary>
        /// Arma el puesto. <paramref name="origin"/> es el punto de la Operación desde el que se lo mira;
        /// <paramref name="facing"/> apunta hacia el puesto; <paramref name="main"/> es la cámara del juego;
        /// <paramref name="focus"/> el jugador (huellas y contorno). Devuelve null si falta el binding.
        /// </summary>
        public static CursadaWorld Build(
            CursadaBindingAsset binding, Camera main, Transform focus, Vector3 origin, Quaternion facing, ILog log,
            CursadaOutpostSettings settings = null)
        {
            if (binding == null)
            {
                log?.Warn("Cursada: sin binding, no se arma el puesto.");
                return null;
            }

            var world = new CursadaWorld { _settings = settings != null ? settings : CursadaOutpostSettings.LoadOrDefault() };
            world._root = new GameObject("VFXF_Cursada_Vitrina");
            world._root.transform.SetPositionAndRotation(Ground(origin), facing);
            world.BuildStations(binding, main, focus, log);
            return world;
        }

        public void Dispose()
        {
            if (_root != null)
            {
                UnityEngine.Object.Destroy(_root);
            }

            for (int i = 0; i < _owned.Count; i++)
            {
                if (_owned[i] != null)
                {
                    UnityEngine.Object.Destroy(_owned[i]);
                }
            }

            _owned.Clear();
            _stations.Clear();
            _taken.Clear();
        }

        private static Vector3 Ground(Vector3 p)
        {
            // Desde poca altura: desde muy arriba el rayo pega en techos de carpas y galpones.
            if (Physics.Raycast(p + Vector3.up * 2.5f, Vector3.down, out RaycastHit hit, 30f, ~0, QueryTriggerInteraction.Ignore))
            {
                return hit.point;
            }

            return p;
        }

        private static bool IsFree(Vector3 world, float radius)
        {
            Vector3 ground = Ground(world);
            return !Physics.CheckBox(ground + Vector3.up * 1.6f, new Vector3(radius, 1.1f, radius), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
        }

        private Vector3 Place(float x, float z, float radius, string what, ILog log)
        {
            Vector3 desired = _root.transform.TransformPoint(new Vector3(x, 0f, z));
            if (!CursadaPlacement.TryFind(desired, radius, _settings.FreeSpotSearchRadius, _taken, IsFree, out Vector3 found))
            {
                log?.Warn("Cursada: sin lugar libre para " + what + "; queda en el lugar pedido.");
            }

            _taken.Add(new CursadaSpot(found, radius));
            return Ground(found);
        }

        private void BuildStations(CursadaBindingAsset b, Camera main, Transform focus, ILog log)
        {
            int layerOutline = CursadaLayers.FindFree(8, 0);
            int layerTracks = layerOutline < 0 ? CursadaLayers.NotFound : CursadaLayers.FindFree(layerOutline + 1, 1 << layerOutline);
            int layerWiper = layerTracks < 0 ? CursadaLayers.NotFound : CursadaLayers.FindFree(layerTracks + 1, (1 << layerOutline) | (1 << layerTracks));

            BuildSnowField(b, main, focus, layerTracks, log);
            BuildPatrolCar(b, main, layerWiper, log);
            BuildOutlineTarget(b, main, focus, layerOutline, log);

            if (b.FogParticlesPrefab != null && _settings.IsOn("CU-10"))
            {
                Vector3 spot = Place(2f, 20f, 3f, "CU-10", log);
                GameObject fog = UnityEngine.Object.Instantiate(b.FogParticlesPrefab, _root.transform);
                fog.name = "VFXF_Cursada_NieblaParticulas";
                fog.transform.position = spot + Vector3.up * 1f;
                Register("CU-10", fog);
                _stations["CU-10"] = spot;
            }

            if (b.FogDomeMesh != null && b.FogOuter != null && _settings.IsOn("CX-01"))
            {
                Vector3 spot = Place(-14f, 17f, 3.5f, "CX-01", log);
                Dome("VFXF_Cursada_NieblaExterior", spot, 3f, b.FogDomeMesh, b.FogOuter);
                if (b.FogInner != null)
                {
                    Dome("VFXF_Cursada_NieblaInterior", spot, 2.96f, b.FogDomeMesh, b.FogInner);
                }

                _stations["CX-01"] = spot;
            }

            if (b.Water != null && _settings.IsOn("CX-02"))
            {
                Vector3 spot = Place(13f, 16f, 2.5f, "CX-02", log);
                Plane("VFXF_Cursada_Agua", spot + Vector3.up * 0.03f, 4f, Water(b.Water));
                _stations["CX-02"] = spot;
            }
        }

        // CU-01 placa de nieve, CU-06 huellas, CU-09 nevada.
        private void BuildSnowField(CursadaBindingAsset b, Camera main, Transform focus, int layerTracks, ILog log)
        {
            bool ground = b.SnowGround != null && _settings.IsOn("CU-01");
            bool tracks = b.TracksEffect != null && _settings.IsOn("CU-06");
            bool flakes = b.SnowParticles != null && _settings.IsOn("CU-09");
            if (!ground && !flakes)
            {
                return;
            }

            Vector3 spot = Place(-5.5f, 8f, SnowSlabSize * 0.5f, "CU-01", log);
            if (ground)
            {
                Material snow = Copy(b.SnowGround, "VFXF_Cursada_NieveCompacta");
                GameObject slab = Plane("VFXF_Cursada_PlacaNieve", spot + Vector3.up * 0.04f, SnowSlabSize, snow);
                _stations["CU-01"] = spot;
                Register("CU-01", slab);
                if (tracks && layerTracks >= 0 && focus != null)
                {
                    var rig = CursadaTracksRig.Create(main, focus, b.TracksEffect, snow, slab.transform.position, SnowSlabSize * 0.5f, layerTracks);
                    rig.transform.SetParent(_root.transform, true);
                    Register("CU-06", rig.gameObject);
                    _stations["CU-06"] = spot;
                }
                else if (tracks)
                {
                    log?.Warn("Cursada: huellas (CU-06) omitidas: falta una capa libre o el jugador.");
                }
            }

            if (flakes)
            {
                Register("CU-09", SnowFall(spot + Vector3.up * 5f, b.SnowParticles));
                _stations["CU-09"] = spot;
            }
        }

        // CU-02 patrullero nevado, CU-03 parabrisas, CU-04 luces. La trompa mira al que llega.
        private void BuildPatrolCar(CursadaBindingAsset b, Camera main, int layerWiper, ILog log)
        {
            if (b.SnowVehicle == null || (!_settings.IsOn("CU-02") && !_settings.IsOn("CU-03") && !_settings.IsOn("CU-04")))
            {
                return;
            }

            Vector3 spot = Place(5f, 9f, 2.8f, "CU-02", log);
            var car = new GameObject("VFXF_Cursada_Patrullero");
            car.transform.SetParent(_root.transform, false);
            car.transform.position = spot;
            car.transform.localRotation = Quaternion.Euler(0f, -20f, 0f);

            Material paint = Copy(b.SnowVehicle, "VFXF_Cursada_NieveVehiculo");
            // El grafo mezcla la textura en Overlay: sin textura (blanca) el bloque salía entero blanco.
            Texture2D dark = Track(new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = "VFXF_Cursada_Pintura" });
            Color c = _settings.VehiclePaint;
            dark.SetPixels(new[] { c, c, c, c });
            dark.Apply();
            if (paint.HasProperty("_Textura"))
            {
                paint.SetTexture("_Textura", dark);
            }

            // El material de cursada trae el umbral en 1,02: el ruido no lo alcanza nunca y no nieva. Con 0,45 (el del grafo)
            // la nieve se junta en el techo y el capó.
            if (paint.HasProperty("_snow_level"))
            {
                paint.SetFloat("_snow_level", 0.45f);
            }

            Part(car.transform, PrimitiveType.Cube, "VFXF_Cursada_Vehiculo", new Vector3(0f, 0.85f, 0f), new Vector3(2.8f, 0.9f, 4.4f), Quaternion.identity, paint);
            Part(car.transform, PrimitiveType.Cube, "VFXF_Cursada_Cabina", new Vector3(0f, 2.05f, 0.9f), new Vector3(2.6f, 1.5f, 2.2f), Quaternion.identity, paint);
            for (int i = 0; i < 4; i++)
            {
                var at = new Vector3((i % 2 == 0 ? -1f : 1f) * 1.35f, 0.45f, (i < 2 ? -1f : 1f) * 1.45f);
                Part(car.transform, PrimitiveType.Cylinder, "VFXF_Cursada_Rueda", at, new Vector3(0.9f, 0.18f, 0.9f), Quaternion.Euler(0f, 0f, 90f), paint);
            }

            if (_settings.IsOn("CU-02"))
            {
                for (int i = 0; i < car.transform.childCount; i++)
                {
                    Register("CU-02", car.transform.GetChild(i).gameObject);
                }

                _stations["CU-02"] = spot;
            }

            if (_settings.IsOn("CU-03"))
            {
                if (b.Windshield != null && layerWiper >= 0)
                {
                    // El frente del quad es -Z: sin girar, mira al que llega.
                    CursadaWindshieldRig glass = CursadaWindshieldRig.Create(
                        main, b.Windshield, b.WiperMask, car.transform.TransformPoint(new Vector3(0f, 2.05f, -0.27f)), car.transform.rotation, layerWiper);
                    glass.transform.SetParent(_root.transform, true);
                    Register("CU-03", glass.gameObject);
                    _stations["CU-03"] = spot;
                }
                else
                {
                    log?.Warn("Cursada: parabrisas (CU-03) omitido: falta el material o una capa libre.");
                }
            }

            if (_settings.IsOn("CU-04"))
            {
                int before = car.transform.childCount;
                PatrolBar(b, main, car.transform, log);
                for (int i = before; i < car.transform.childCount; i++)
                {
                    Register("CU-04", car.transform.GetChild(i).gameObject);
                }
                _stations["CU-04"] = spot;
            }
        }

        private void PatrolBar(CursadaBindingAsset b, Camera main, Transform car, ILog log)
        {
            Shader haloShader = Resources.Load<Shader>(HaloShaderName);
            if (haloShader == null)
            {
                log?.Warn("Cursada: falta el shader del halo; quedan las luces puntuales y las lentes.");
            }

            var glow = new Material[2];
            var lights = new Light[2];
            var colors = new[] { _settings.LeftLight, _settings.RightLight };
            for (int i = 0; i < 2; i++)
            {
                var at = new Vector3(i == 0 ? -0.75f : 0.75f, 3.0f, 0.2f);
                Vector3 world = car.TransformPoint(at);

                // Lente con el material de la cursada (desenfoque del fondo teñido).
                if (b.PatrolLights != null)
                {
                    Material lens = Copy(b.PatrolLights, "VFXF_Cursada_LentePatrullero");
                    lens.SetColor("_Color", colors[i]);
                    Part(car, PrimitiveType.Cube, "VFXF_Cursada_Lente", at, new Vector3(0.6f, 0.3f, 0.4f), Quaternion.identity, lens);
                }

                if (haloShader != null)
                {
                    glow[i] = Track(new Material(haloShader) { name = "VFXF_Cursada_HaloPatrullero" });
                    GameObject halo = Part(car, PrimitiveType.Quad, "VFXF_Cursada_LuzPatrullero", at + new Vector3(0f, 0.05f, -0.25f), new Vector3(1.8f, 1.8f, 1f), Quaternion.identity, glow[i]);
                    halo.AddComponent<CursadaFacing>().Bind(main);
                }

                var lamp = new GameObject("VFXF_Cursada_Foco");
                lamp.transform.SetParent(car, false);
                lamp.transform.position = world + Vector3.up * 0.4f;
                lights[i] = lamp.AddComponent<Light>();
                lights[i].type = LightType.Point;
                lights[i].color = colors[i];
                lights[i].range = _settings.LightRange;
                lights[i].shadows = LightShadows.None;
            }

            car.gameObject.AddComponent<CursadaPatrolLights>().Bind(glow, lights, colors, _settings);
        }

        // CU-05 contorno al apuntar.
        private void BuildOutlineTarget(CursadaBindingAsset b, Camera main, Transform focus, int layerOutline, ILog log)
        {
            if (!_settings.IsOn("CU-05"))
            {
                return;
            }

            Shader overlay = Resources.Load<Shader>(OutlineShaderName);
            if (b.OutlineGeometry == null || overlay == null || layerOutline < 0 || main == null)
            {
                log?.Warn("Cursada: contorno (CU-05) omitido: falta material, shader, capa libre o cámara.");
                return;
            }

            Vector3 spot = Place(0.5f, 11f, 1.2f, "CU-05", log);
            GameObject target = Part(_root.transform, PrimitiveType.Cylinder, "VFXF_Cursada_ObjetoContorno",
                _root.transform.InverseTransformPoint(spot + Vector3.up * 0.8f), new Vector3(1.1f, 0.8f, 1.1f), Quaternion.identity, NeutralMaterial("VFXF_Cursada_ObjetoContorno"));
            CursadaOutlineRig outline = CursadaOutlineRig.Create(
                main, b.OutlineGeometry, overlay, layerOutline, _settings.OutlineThickness, _settings.OutlinePulseHz);
            outline.transform.SetParent(_root.transform, true);
            if (focus != null)
            {
                target.AddComponent<CursadaProximityHighlight>().Bind(
                    outline, target.GetComponent<Renderer>(), focus, _settings.NearRadius, main, _settings.AimAngle, _settings.AimDistance);
            }

            Register("CU-05", target);
            Register("CU-05", outline.gameObject);
            _stations["CU-05"] = spot;
        }

        private T Track<T>(T obj) where T : UnityEngine.Object
        {
            _owned.Add(obj);
            return obj;
        }

        // El material de clase es para un plano grande: en un charco de 4 m sus olas salían como papel arrugado azul puro.
        private Material Water(Material source)
        {
            Material material = Copy(source, "VFXF_Cursada_Agua");
            material.SetFloat("_Noise_scale", 9f);
            material.SetFloat("_noise_force", 0.03f);
            material.SetColor("_Color", new Color(0.03f, 0.16f, 0.3f, 0f));
            return material;
        }

        private Material Copy(Material source, string name)
        {
            return Track(new Material(source) { name = name });
        }

        // En el ejecutable un primitivo sin material propio sale magenta: el de fábrica no es de URP.
        private Material NeutralMaterial(string name)
        {
            var material = Track(new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name });
            material.SetColor("_BaseColor", new Color(0.7f, 0.7f, 0.7f, 1f));
            return material;
        }

        private GameObject Plane(string name, Vector3 worldPosition, float size, Material material)
        {
            return Part(_root.transform, PrimitiveType.Plane, name, _root.transform.InverseTransformPoint(worldPosition),
                new Vector3(size / 10f, 1f, size / 10f), Quaternion.identity, material);
        }

        private static GameObject Part(
            Transform parent, PrimitiveType type, string name, Vector3 localPosition, Vector3 scale, Quaternion rotation, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;   // Destroy es diferido: que no estorbe a la búsqueda de lugar libre.
                UnityEngine.Object.Destroy(collider);
            }

            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = rotation;
            go.transform.localScale = scale;
            if (material != null)
            {
                go.GetComponent<Renderer>().sharedMaterial = material;
            }

            return go;
        }

        private void Dome(string name, Vector3 worldPosition, float scale, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform, false);
            go.transform.position = worldPosition;
            go.transform.localScale = Vector3.one * scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private GameObject SnowFall(Vector3 worldPosition, Material material)
        {
            var go = new GameObject("VFXF_Cursada_Nevada");
            go.transform.SetParent(_root.transform, true);
            go.transform.position = worldPosition;
            var system = go.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = 6f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
            main.gravityModifier = 0.12f;
            main.maxParticles = 900;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 130f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(SnowSlabSize * 1.4f, 0.2f, SnowSlabSize * 1.4f);
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            system.Play();
            return go;
        }
    }
}
