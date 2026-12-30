// VFXFinal · cursada dentro del juego (G-D) · efectos de cursada sobre el escenario de la Operación · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Cursada.Model;
using DaVinci.VFXFinal.Cursada.View;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using DaVinci.VFXFinal.Settings;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Core;
using global::SP.Efectos;
using global::SP.Operacion;
using global::SP.Player;
using global::SP.Presentation;
using global::SP.Vehicles;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Integration.SP.Cursada
{
    /// <summary>
    /// Los efectos de cursada dentro del juego, aplicados sobre objetos reales de la Operación según el bioma
    /// (<see cref="CursadaWorld"/>): barro con huellas en el bosque, suciedad sobre vehículos y techos bajos, parabrisas,
    /// balizas en torres y portones cuando la base entra en alerta, contorno en interactuables, ceniza o llovizna, niebla
    /// baja, charcos y humo de restos. Se quita con <c>-vfxsincursada</c>, con <see cref="CursadaOutpostSettings.Enabled"/>
    /// o desde el menú del Editor; con los efectos apagados tampoco se arma.
    /// <para>Es una parte del ámbito del puente (<see cref="SpBridgeParts.Add"/>): sólo crea objetos propios sin colliders
    /// (<c>VFXF_Cursada_*</c>); no cambia el estado del juego (I-4).</para>
    /// </summary>
    public sealed class SpCursadaEnContexto : ISpProbe, IDisposable
    {
        public const string Argument = "-vfxsincursada";
        public const string SessionKey = "VFXF.Cursada.SinPuestos";
        public const string SceneName = "SC_Operacion";
        public const float Period = 0f;

        private const float ScanEvery = 2f;
        private const int CityEntry = 4;   // punto de partida de la fase Resistir
        private const int MaxDirtyTargets = 14;
        private const int MaxWindshields = 2;
        private const int MaxOutlines = 32;
        private const int MaxWrecks = 6;

        private readonly HashSet<UnityEngine.Object> _dirty = new HashSet<UnityEngine.Object>();
        private readonly HashSet<UnityEngine.Object> _outlined = new HashSet<UnityEngine.Object>();
        private readonly HashSet<UnityEngine.Object> _wrecks = new HashSet<UnityEngine.Object>();
        private readonly List<GameObject> _roots = new List<GameObject>();
        private CursadaWorld _world;
        private CursadaOutpostSettings _settings;
        private ContextoDeNivel _context;
        private Transform _focus;
        private CursadaAmbiente _ambient;
        private int _windshields;
        private int _scenes;
        private float _nextScan;
        private bool _done;
        private bool _alert;
        private bool _forestDone;
        private bool _cityDone;
        private bool _beaconsDone;

        public CursadaWorld World => _world;

        /// <summary>true si en esta escena van los efectos en contexto. Sin estado propio: se lee al armar el puente.</summary>
        public static bool IsRequested(string sceneName)
        {
            if (sceneName != SceneName || Array.IndexOf(Environment.GetCommandLineArgs(), Argument) >= 0
                || SpCheckSession.EffectsMode == SpCheckEffectsMode.None)
            {
                return false;
            }

#if UNITY_EDITOR
            if (UnityEditor.SessionState.GetBool(SessionKey, false))
            {
                return false;
            }
#endif
            return CursadaOutpostSettings.LoadOrDefault().Enabled;
        }

        public void Sample(float now)
        {
            Soldier player = SpPlayerLookup.Possessed();
            Camera main = CamaraPrincipal.Actual;
            OperacionDirector director = OperacionDirector.Instancia;
            if (!_done)
            {
                if (player == null || main == null || director == null)
                {
                    return;
                }

                Build(player, main);
            }

            if (_world == null || _focus == null || director == null)
            {
                return;
            }

            if (player != null)
            {
                _focus.position = player.transform.position;
            }

            if (now >= _nextScan)
            {
                _nextScan = now + ScanEvery;
                Scan(director);
            }

            ApplySwitches(_world);
            _world.Tick(_focus.position, main != null ? main.transform.position : _focus.position, _alert, _ambient);
            Footprints();
        }

        public void Dispose()
        {
            _world?.Dispose();
            _world = null;
            if (_focus != null)
            {
                UnityEngine.Object.Destroy(_focus.gameObject);
            }
        }

        /// <summary>Interruptores CU-01..CU-10 del panel (CU-07 y CU-08 se filtran además en su salida).</summary>
        private static void ApplySwitches(CursadaWorld world)
        {
            SettingsService settings = SpSettingsHub.Service;
            if (settings == null)
            {
                return;
            }

            for (int i = 0; i < CursadaSwitches.Count; i++)
            {
                string code = CursadaSwitches.Code(i);
                world.SetStationVisible(code, settings.CursadaEnabled(code));
            }
        }

        private void Build(Soldier player, Camera main)
        {
            _done = true;
            _settings = CursadaOutpostSettings.LoadOrDefault();
            _focus = new GameObject("VFXF_Cursada_Foco").transform;
            _focus.position = player.transform.position;
            _context = new ContextoDeNivel(SceneName);
            _world = CursadaGameInstallers.BuildContext(main, _focus, new UnityLog("VFXFinal Cursada"), _settings);
            _world?.AddClima();
        }

        // Los sectores se cargan de forma aditiva y los vehículos aparecen en partida: se repasa cada tanto.
        private void Scan(OperacionDirector director)
        {
            BiomaDeCampo biome = _context.BiomaEn(_focus.position);
            _ambient = Ambient(biome);
            _alert |= director.Fase != FaseOperacion.Infiltrar || Spotted(director);

            if (!_forestDone)
            {
                _forestDone = Forest(Entry(director, 0));
            }

            if (!_cityDone)
            {
                _cityDone = City(director);
            }

            if (!_beaconsDone)
            {
                _beaconsDone = Beacons(director);
            }

            Vehicles(director);
            Roofs(director);
            Interactables(director);
        }

        // Barro, charcos y niebla delante del primer punto de partida (donde antes había un puesto de exhibición).
        private bool Forest(Transform entry)
        {
            if (entry == null || !HasGround(entry.position))
            {
                return entry == null;
            }

            Vector3 f = Flat(entry.forward);
            Vector3 r = Vector3.Cross(Vector3.up, f);
            Vector3 p = entry.position;
            _world.AddBarro(p + f * 7f - r * 3f, 4f);
            _world.AddBarro(p + f * 17f + r * 2.5f, 3.5f);
            _world.AddBarro(p + f * 30f - r * 1.5f, 3f);
            _world.AddCharco(p + f * 11f + r * 4f, 1.6f);
            _world.AddCharco(p + f * 24f - r * 4f, 1.2f);
            _world.AddNiebla(p + f * 26f + r * 7f);
            _world.AddNiebla(p + f * 40f - r * 8f);
            return true;
        }

        // Humo bajo y agua sucia camino a la plaza.
        private bool City(OperacionDirector director)
        {
            Transform entry = Entry(director, CityEntry);
            Transform plaza = director.plaza;
            if (entry == null || plaza == null || !HasGround(plaza.position))
            {
                return entry == null || plaza == null;
            }

            Vector3 f = Flat(plaza.position - entry.position);
            Vector3 r = Vector3.Cross(Vector3.up, f);
            _world.AddCharco(plaza.position - f * 22f + r * 3f, 1.8f);
            _world.AddNiebla(plaza.position - f * 26f - r * 6f);
            _world.AddNiebla(plaza.position + r * 12f);
            return true;
        }

        private bool Beacons(OperacionDirector director)
        {
            bool any = false;
            if (director.torres != null)
            {
                for (int i = 0; i < director.torres.Length && i < 6; i++)
                {
                    if (director.torres[i] != null)
                    {
                        any |= _world.AddBaliza(director.torres[i].transform);
                    }
                }
            }

            if (director.portonCuartel != null)
            {
                any |= _world.AddBaliza(director.portonCuartel.transform);
            }

            if (director.portonBlindado != null)
            {
                any |= _world.AddBaliza(director.portonBlindado.transform);
            }

            return any;
        }

        private void Vehicles(OperacionDirector director)
        {
            if (director.tanque != null)
            {
                Dress(director.tanque);
            }

            for (int i = 0; i < Vehicle.Todos.Count; i++)
            {
                Vehicle v = Vehicle.Todos[i];
                if (v == null)
                {
                    continue;
                }

                if (v.IsDestroyed && _wrecks.Count < MaxWrecks && !_wrecks.Contains(v) && _world.AddHumo(v.transform))
                {
                    _wrecks.Add(v);
                }

                var motor = v.GetComponent<VehicleMotor>();
                if (v.IsDestroyed || motor == null || Mathf.Abs(motor.CurrentSpeed) < 0.1f)
                {
                    Dress(v);
                }
            }
        }

        private void Dress(Vehicle vehicle)
        {
            if (_dirty.Count >= MaxDirtyTargets || !_dirty.Add(vehicle))
            {
                return;
            }

            CursadaAmbiente ambient = Ambient(_context.BiomaEn(vehicle.transform.position));
            _world.AddAcumulado(vehicle.transform, ambient, IsSoldier);
            if (_windshields < MaxWindshields && !vehicle.IsDestroyed && _world.AddParabrisas(vehicle.transform))
            {
                _windshields++;
            }
        }

        private static bool IsSoldier(Renderer renderer)
        {
            return renderer.GetComponentInParent<Soldier>() != null;
        }

        private void Roofs(OperacionDirector director)
        {
            if (director.puestos == null)
            {
                return;
            }

            for (int i = 0; i < director.puestos.Length; i++)
            {
                Transform bunker = director.puestos[i] != null ? director.puestos[i].bunker : null;
                if (bunker != null && !_dirty.Contains(bunker)
                    && _world.AddAcumulado(bunker, Ambient(_context.BiomaEn(bunker.position)), IsSoldier))
                {
                    _dirty.Add(bunker);
                }
            }
        }

        private void Interactables(OperacionDirector director)
        {
            Outline(director.computadora);
            Outline(director.cargaPorton);
            Outline(director.generador);
            if (director.puestos != null)
            {
                for (int i = 0; i < director.puestos.Length; i++)
                {
                    Outline(director.puestos[i] != null ? director.puestos[i].carga : null);
                }
            }

            // Barriles y armas del piso no tienen registro: se recorren las escenas sólo cuando se carga una nueva.
            if (SceneManager.sceneCount == _scenes)
            {
                return;
            }

            _scenes = SceneManager.sceneCount;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded)
                {
                    _scenes = -1;
                    continue;
                }

                _roots.Clear();
                scene.GetRootGameObjects(_roots);
                foreach (GameObject root in _roots)
                {
                    foreach (WeaponPickup pickup in root.GetComponentsInChildren<WeaponPickup>())
                    {
                        Outline(pickup);
                    }

                    foreach (ObstacleMarker marker in root.GetComponentsInChildren<ObstacleMarker>())
                    {
                        if (marker.EsExplosivo)
                        {
                            Outline(marker);
                        }
                    }
                }
            }
        }

        private void Outline(Component target)
        {
            if (target == null || _outlined.Count >= MaxOutlines || _outlined.Contains(target))
            {
                return;
            }

            MeshRenderer renderer = target.GetComponentInChildren<MeshRenderer>();
            if (renderer != null && _world.AddContorno(renderer))
            {
                _outlined.Add(target);
            }
        }

        private void Footprints()
        {
            if (_world.MudPatches.Count == 0)
            {
                return;
            }

            IReadOnlyList<Soldier> soldiers = ActorRegistry.All;
            for (int i = 0; i < soldiers.Count; i++)
            {
                Soldier s = soldiers[i];
                if (s != null && s.gameObject.activeInHierarchy)
                {
                    _world.Stamp(s, s.transform.position, 0.3f);
                }
            }

            for (int i = 0; i < Vehicle.Todos.Count; i++)
            {
                Vehicle v = Vehicle.Todos[i];
                if (v != null)
                {
                    _world.Stamp(v, v.transform.position, 1.2f);
                }
            }
        }

        private static bool Spotted(OperacionDirector director)
        {
            if (director.reflectores == null)
            {
                return false;
            }

            for (int i = 0; i < director.reflectores.Length; i++)
            {
                if (director.reflectores[i] != null && director.reflectores[i].Blanco != null)
                {
                    return true;
                }
            }

            return false;
        }

        private static CursadaAmbiente Ambient(BiomaDeCampo biome)
        {
            return biome == BiomaDeCampo.Ciudad || biome == BiomaDeCampo.Industrial ? CursadaAmbiente.Ciudad
                : biome == BiomaDeCampo.Ruta ? CursadaAmbiente.Ruta
                : CursadaAmbiente.Bosque;
        }

        private static bool HasGround(Vector3 p)
        {
            return Physics.Raycast(p + Vector3.up * 2.5f, Vector3.down, 30f, ~0, QueryTriggerInteraction.Ignore);
        }

        private static Transform Entry(OperacionDirector director, int index)
        {
            Transform[] entries = director.entradas;
            return entries != null && index < entries.Length ? entries[index] : null;
        }

        private static Vector3 Flat(Vector3 direction)
        {
            direction.y = 0f;
            return direction.sqrMagnitude > 0.01f ? direction.normalized : Vector3.forward;
        }
    }
}
