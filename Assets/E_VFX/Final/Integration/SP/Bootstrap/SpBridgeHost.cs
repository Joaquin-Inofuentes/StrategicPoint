// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Materials;
using DaVinci.VFXFinal.Settings;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// El único bucle de la integración (regla I-7; anexo D SP, 3, paso 8). Va en el objeto <c>VFXF_SpRoot</c> de la
    /// escena principal, junto al <see cref="SceneCompositionRoot"/> (con <c>autoTick</c> apagado):
    /// <list type="bullet">
    /// <item><c>Update</c>: sondas que tocan → guardado diferido de ajustes (tiempo sin escala) →
    /// <c>SceneCompositionRoot.Tick(Time.deltaTime)</c> → cada <c>CameraCheckPeriod</c>, la cámara del juego → una vez
    /// por segundo, las ganancias de los bucles de sonido (PED-W15-01).</item>
    /// <item><c>LateUpdate</c>: lo juntado en el cuadro, en el orden de <see cref="SpBridgeParts"/> (PED-W12-01).</item>
    /// </list>
    /// Al desarmar (integración apagada o escena descargada): suelta adaptadores y sondas, desconecta los ajustes del
    /// bus, apaga el sonido, devuelve materiales y renderer de cámara, desarma el ámbito y destruye lo creado en memoria.
    /// Nada se guarda en la escena: todo se crea en juego.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpBridgeHost : MonoBehaviour
    {
        private SpHostSetup _setup;
        private SpBridgeSettings _settings;
        private float _nextCamera;
        private float _nextGains;
        private bool _running;

        /// <summary>Escena principal del puente.</summary>
        public string SceneName => _setup != null ? _setup.SceneName : string.Empty;

        public bool IsRunning => _running;

        public SceneCompositionRoot Root => _setup?.Root;

        public SpBridgeContext Context => _setup?.Context;

        public SpBridgeParts Parts => _setup?.Parts;

        public SpCameraBinder CameraBinder => _setup?.Camera;

        public SpMaterialSwapper Materials => _setup?.Materials;

        /// <summary>Lo llama <see cref="SpRootFactory"/> con el ámbito ya armado.</summary>
        public void Run(SpHostSetup setup)
        {
            _setup = setup ?? throw new ArgumentNullException(nameof(setup));
            _settings = setup.Context.Settings;
            _running = true;
            setup.Root.Destroying += OnRootDestroying;
            if (setup.SettingsAttached)
            {
                setup.Settings.EffectChanged += OnEffectChanged;
            }

            RefreshCamera();
        }

        /// <summary>Se cargó un sector de la Operación (aditivo): resync blando, tablas del sector, instancias nuevas.</summary>
        public void OnSectorLoaded(Scene scene)
        {
            if (!_running)
            {
                return;
            }

            _setup.Context.Commands.Publish(new WorldResyncRequested(ResyncReason.SectorLoaded));
            _setup.Materials.ApplyScene(scene);
            _setup.Parts.NotifyWorldChanged();
        }

        /// <summary>Desarma todo y destruye el objeto raíz (integración apagada).</summary>
        public void Shutdown()
        {
            Release();
            Destroy(gameObject);
        }

        private void Update()
        {
            if (!_running)
            {
                return;
            }

            _setup.Parts.Sample(_setup.Context.Now);
            SpSettingsHub.Tick(Time.unscaledDeltaTime);
            _setup.Root.Tick(Time.deltaTime);
            float real = Time.unscaledTime;
            if (real >= _nextCamera)
            {
                _nextCamera = real + _settings.CameraCheckPeriod;
                RefreshCamera();
            }

            if (_setup.Audio != null && real >= _nextGains)
            {
                _nextGains = real + _settings.AudioGainsPeriod;
                _setup.Audio.RefreshGains();
            }
        }

        private void LateUpdate()
        {
            if (_running)
            {
                _setup.Parts.Flush(_setup.Context.Now);
            }
        }

        /// <summary>
        /// La escena se descarga y el root cae primero: hay que soltar sondas y sonido antes de que cierre el ámbito.
        /// </summary>
        private void OnRootDestroying()
        {
            Release(true);
        }

        private void OnDestroy()
        {
            Release();
            SpBridgeBootstrap.OnHostGone(this);
        }

        private void RefreshCamera()
        {
            if (_setup.Camera.Refresh())
            {
                _setup.Root.SetCameras(_setup.Camera.Cameras);
            }
        }

        private void OnEffectChanged(string effectCode)
        {
            if (_running)
            {
                _setup.Materials.RefreshEffect(effectCode);
            }
        }

        /// <param name="rootDestroying">true si avisa el root desde su <c>OnDestroy</c>: el ámbito lo cierra él.</param>
        private void Release(bool rootDestroying = false)
        {
            if (!_running)
            {
                return;
            }

            _running = false;
            SpHostSetup setup = _setup;
            setup.Root.Destroying -= OnRootDestroying;
            if (setup.SettingsAttached)
            {
                setup.Settings.EffectChanged -= OnEffectChanged;
                setup.Settings.AttachBus(null);
                SpSettingsHub.Flush();
            }

            Step("adaptadores y sondas", setup.Parts.Dispose);
            if (setup.Audio != null)
            {
                Step("sonido", setup.Audio.Dispose);
            }

            Step("materiales", setup.Materials.RestoreAll);
            Step("cámara", setup.Camera.Release);
            if (!rootDestroying)
            {
                Step("ámbito", setup.Root.Teardown);
            }

            Step("contexto", setup.Context.Clear);
            DestroyCreated(setup.Created);
        }

        private static void DestroyCreated(List<Object> created)
        {
            for (int i = 0; i < created.Count; i++)
            {
                if (created[i] != null)
                {
                    Destroy(created[i]);
                }
            }

            created.Clear();
        }

        private static void Step(string what, Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[VFXFinal] Al desarmar el puente (" + what + "): " + exception.Message);
            }
        }
    }
}
