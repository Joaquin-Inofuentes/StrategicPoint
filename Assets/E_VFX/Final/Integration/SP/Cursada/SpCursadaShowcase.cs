// VFXFinal · cursada dentro del juego (G-D) · controlador de los puestos en la Operación · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Cursada.Model;
using DaVinci.VFXFinal.Cursada.View;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using DaVinci.VFXFinal.Settings;
using global::SP.Actors;
using global::SP.Operacion;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Cursada
{
    /// <summary>
    /// Los efectos de cursada dentro del juego, siempre: un puesto nevado al inicio de Cuarteles-bosque y otro antes de la
    /// plaza de la Ciudad (<see cref="CursadaWorld"/>). Se quita con <c>-vfxsincursada</c>, con
    /// <see cref="CursadaOutpostSettings.Enabled"/> o, en el Editor, con el menú "VFXFinal/Cursada/Sin puestos en la
    /// Operación"; los checks con los efectos apagados tampoco lo arman.
    /// <para>Es una parte del ámbito del puente (<see cref="SpBridgeParts.Add"/>, período <see cref="Period"/>): arma los
    /// puestos una vez, cuando ya hay jugador, cámara y director; cada cuadro lleva el foco a donde está el soldado
    /// poseído y apaga el puesto lejano. Sólo crea objetos propios sin colliders (<c>VFXF_Cursada_*</c>): no cambia el
    /// estado del juego (I-4).</para>
    /// </summary>
    public sealed class SpCursadaShowcase : ISpProbe, IDisposable
    {
        public const string Argument = "-vfxsincursada";
        public const string SessionKey = "VFXF.Cursada.SinPuestos";
        public const string SceneName = "SC_Operacion";
        public const float Period = 0f;

        private const int CityEntry = 4;   // punto de partida de la fase Resistir

        private readonly List<CursadaWorld> _worlds = new List<CursadaWorld>(2);
        private CursadaOutpostSettings _settings;
        private Transform _focus;
        private bool _done;

        /// <summary>Los puestos armados (Bosque primero). Vacío hasta que hay jugador y director.</summary>
        public IReadOnlyList<CursadaWorld> Worlds => _worlds;

        /// <summary>true si en esta escena van los puestos. Sin estado propio: se lee al armar el puente.</summary>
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
            if (!_done)
            {
                Build();
                return;
            }

            if (_focus == null)
            {
                return;
            }

            Soldier player = SpPlayerLookup.Possessed();
            if (player != null)
            {
                _focus.position = player.transform.position;
            }

            Camera main = Camera.main;
            float radius = _settings.ActivationRadius * _settings.ActivationRadius;
            for (int i = 0; i < _worlds.Count; i++)
            {
                GameObject root = _worlds[i].Root;
                if (root == null)
                {
                    continue;
                }

                Vector3 at = root.transform.position;
                ApplySwitches(_worlds[i]);
                bool near = (_focus.position - at).sqrMagnitude <= radius
                    || (main != null && (main.transform.position - at).sqrMagnitude <= radius);
                if (root.activeSelf != near)
                {
                    root.SetActive(near);
                }
            }
        }

        /// <summary>Interruptores CU-01..CU-10 del panel (las dos pasadas, CU-07 y CU-08, se filtran en su salida).</summary>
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

        public void Dispose()
        {
            for (int i = 0; i < _worlds.Count; i++)
            {
                _worlds[i].Dispose();
            }

            _worlds.Clear();
            if (_focus != null)
            {
                UnityEngine.Object.Destroy(_focus.gameObject);
            }
        }

        private void Build()
        {
            Soldier player = SpPlayerLookup.Possessed();
            Camera main = Camera.main;
            OperacionDirector director = OperacionDirector.Instancia;
            if (player == null || main == null || director == null)
            {
                return;
            }

            _done = true;
            _settings = CursadaOutpostSettings.LoadOrDefault();
            _focus = new GameObject("VFXF_Cursada_Foco").transform;
            _focus.position = player.transform.position;
            var log = new UnityLog("VFXFinal Cursada");

            if (_settings.ForestOutpost)
            {
                Transform entry = Entry(director, 0);
                if (entry != null)
                {
                    Vector3 forward = Flat(entry.forward);
                    Add(main, entry.position + forward * _settings.ForestForward, forward, log);
                }
            }

            Transform plaza = director.plaza;
            if (_settings.CityOutpost && plaza != null)
            {
                Transform entry = Entry(director, CityEntry);
                Vector3 forward = Flat(entry != null ? plaza.position - entry.position : plaza.forward);
                Add(main, plaza.position - forward * _settings.CityShortOfPlaza, forward, log);
            }

            for (int i = 0; i < _worlds.Count; i++)
            {
                Debug.Log("[VFXFinal] Puesto de cursada " + _worlds[i].Root.transform.position + ": " + _worlds[i].StationCount + " estaciones");
            }
        }

        private void Add(Camera main, Vector3 origin, Vector3 forward, UnityLog log)
        {
            CursadaWorld world = CursadaGameInstallers.BuildShowcase(
                main, _focus, origin, Quaternion.LookRotation(forward, Vector3.up), log, _settings);
            if (world != null)
            {
                _worlds.Add(world);
            }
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
