// VFXFinal · WP-15 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Composition root de un ámbito (plan, 4.4): uno por estación del showcase, uno por escena de juego. No busca nada
    /// fuera de lo serializado (ni <c>FindObjectOfType</c> ni estáticos).
    /// <list type="bullet">
    /// <item><see cref="Build"/>: <see cref="ScopeBuilder"/> (instaladores + puertos + semilla) -> pool bajo un hijo
    /// "Pool" nuevo del <see cref="ViewScope"/> -> <see cref="ViewContext"/> (cues, reloj del ámbito, pools, cámaras
    /// vivas, registro, azar de vistas con semilla <c>seed ^ ViewSeedSalt</c>, log) -> <c>viewScope.Bind</c>. Si algo
    /// lanza, deshace lo armado y relanza.</item>
    /// <item><see cref="Teardown"/>: publica <see cref="ResetCue"/> -> <c>viewScope.Unbind</c> -> <c>pools.ReturnAll</c>
    /// (y destruye las instancias del pool) -> <c>scope.Dispose</c>.</item>
    /// <item><see cref="Tick"/>: <c>scope.Tick</c> y después <c>pools.Tick</c>. Con <c>autoTick</c>, lo llama
    /// <c>Update</c> con <c>Time.deltaTime</c>; el showcase lo apaga para pausar o avanzar a mano.</item>
    /// <item><see cref="Cameras"/> es la lista viva del ámbito: <see cref="SetCameras"/> la cambia sin reconstruir.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SceneCompositionRoot : MonoBehaviour
    {
        /// <summary>Se mezcla con la semilla del ámbito para el azar de las vistas (distinto del de los modelos).</summary>
        public const int ViewSeedSalt = 0x5A17C0DE;

        /// <summary>Nombre del hijo del ViewScope que cuelga las instancias de pool.</summary>
        public const string PoolRootName = "Pool";

        [Tooltip("Instaladores del ámbito (modelos, efectos y compartidos). Se ordenan por Order y Key.")]
        [SerializeField]
        private InstallerAsset[] installers = Array.Empty<InstallerAsset>();

        [Tooltip("Raíz de las vistas del ámbito (en una estación, el objeto \"Vistas\").")]
        [SerializeField]
        private ViewScope viewScope;

        [Tooltip("Proveedor de puertos (MockWorld en el showcase). Opcional.")]
        [SerializeField]
        private PortsProviderBehaviour ports;

        [Tooltip("Cámaras iniciales del ámbito (después las puede cambiar SetCameras).")]
        [SerializeField]
        private Camera[] cameras = Array.Empty<Camera>();

        [Tooltip("Semilla del ámbito (modelos y vistas).")]
        [SerializeField]
        private int seed = 1234;

        [Tooltip("Construir en Start.")]
        [SerializeField]
        private bool autoBuild = true;

        [Tooltip("Avanzar en Update con Time.deltaTime.")]
        [SerializeField]
        private bool autoTick = true;

        private readonly ViewCameras _cameras = new ViewCameras();
        private bool _camerasInitialized;
        private Scope _scope;
        private ViewPoolService _pools;
        private ViewRegistry _registry;
        private Transform _poolRoot;

        /// <summary>
        /// Sale desde <c>OnDestroy</c>, antes de cerrar el ámbito: lo que alguien de afuera suscribió a sus buses se suelta
        /// acá (Unity destruye este componente antes que a los que se agregaron después en el mismo objeto).
        /// </summary>
        public event Action Destroying;

        public Scope Scope => _scope;

        public bool IsBuilt => _scope != null;

        /// <summary>Lista viva de cámaras del ámbito (la comparten todas sus vistas).</summary>
        public ViewCameras Cameras
        {
            get
            {
                EnsureCameras();
                return _cameras;
            }
        }

        /// <summary>Pools del ámbito; null si no está construido.</summary>
        public IViewPools Pools => _pools;

        /// <summary>Registro de vistas del ámbito; null si no está construido.</summary>
        public ViewRegistry Registry => _registry;

        public ViewScope ViewScope => viewScope;

        public int Seed
        {
            get => seed;
            set => seed = value;
        }

        public bool AutoBuild => autoBuild;

        public bool AutoTick
        {
            get => autoTick;
            set => autoTick = value;
        }

        /// <summary>Para builders y tests: reemplaza lo serializado. Si ya está construido, rige desde el próximo Build.</summary>
        public void Configure(InstallerAsset[] installers, ViewScope viewScope, PortsProviderBehaviour ports, Camera[] cameras, int seed, bool autoBuild, bool autoTick)
        {
            this.installers = installers ?? Array.Empty<InstallerAsset>();
            this.viewScope = viewScope;
            this.ports = ports;
            this.cameras = cameras ?? Array.Empty<Camera>();
            this.seed = seed;
            this.autoBuild = autoBuild;
            this.autoTick = autoTick;
            _cameras.Set(this.cameras);
            _camerasInitialized = true;
        }

        public void Build()
        {
            if (IsBuilt)
            {
                return;
            }

            if (viewScope == null)
            {
                throw new InvalidOperationException("SceneCompositionRoot '" + name + "': falta el ViewScope.");
            }

            EnsureCameras();
            var log = new UnityLog(name, this);
            Scope scope = ScopeBuilder.Build(installers, ports, seed, log);
            try
            {
                var poolRoot = new GameObject(PoolRootName).transform;
                poolRoot.SetParent(viewScope.transform, false);
                _poolRoot = poolRoot;
                _registry = new ViewRegistry();
                _pools = new ViewPoolService(poolRoot, viewScope, scope.Clock, log);
                var context = new ViewContext(scope.Cues, scope.Clock, _pools, _cameras, _registry,
                    new XorShiftRandom(seed ^ ViewSeedSalt), log);
                _scope = scope;
                viewScope.Bind(in context);
            }
            catch
            {
                _scope = scope;
                Teardown(false);
                throw;
            }
        }

        public void Teardown()
        {
            Teardown(false);
        }

        public void Rebuild()
        {
            Teardown(false);
            Build();
        }

        public void Tick(float deltaTime)
        {
            if (!IsBuilt)
            {
                return;
            }

            _scope.Tick(deltaTime);
            _pools.Tick();
        }

        /// <summary>Reemplaza la lista viva de cámaras sin reconstruir (las vistas la ven en su próximo uso).</summary>
        public void SetCameras(IReadOnlyList<Camera> cameras)
        {
            _cameras.Set(cameras);
            _camerasInitialized = true;
        }

        private void Awake()
        {
            EnsureCameras();
        }

        private void Start()
        {
            if (autoBuild && !IsBuilt)
            {
                Build();
            }
        }

        private void Update()
        {
            if (autoTick && IsBuilt)
            {
                Tick(Time.deltaTime);
            }
        }

        private void OnDestroy()
        {
            if (_scope != null && Destroying != null)
            {
                Step(_scope.Log, "avisar que se destruye", Destroying);
            }

            Teardown(true);
        }

        private void EnsureCameras()
        {
            if (!_camerasInitialized)
            {
                _cameras.Set(cameras);
                _camerasInitialized = true;
            }
        }

        /// <param name="destroying">true desde OnDestroy: la jerarquía ya se está destruyendo, no se reparenta nada.</param>
        private void Teardown(bool destroying)
        {
            Scope scope = _scope;
            if (scope == null)
            {
                return;
            }

            ILog log = scope.Log;
            Step(log, "publicar ResetCue", () =>
            {
                var reset = new ResetCue();
                scope.Cues.Publish(in reset);
            });

            if (viewScope != null)
            {
                Step(log, "desenlazar las vistas", viewScope.Unbind);
            }

            if (_pools != null)
            {
                ViewPoolService pools = _pools;
                Step(log, "devolver el pool", pools.ReturnAll);
                if (!destroying)
                {
                    // Desde OnDestroy no: las instancias se destruyen con la jerarquía (destruirlas acá sería
                    // destruirlas dos veces).
                    Step(log, "liberar el pool", pools.Dispose);
                }
            }

            if (_poolRoot != null && !destroying)
            {
                // Se saca de la jerarquía ya: Destroy es diferido y un Build en este mismo cuadro no debe ver las
                // instancias viejas.
                GameObject poolRoot = _poolRoot.gameObject;
                poolRoot.transform.SetParent(null, false);
                if (Application.isPlaying)
                {
                    Destroy(poolRoot);
                }
                else
                {
                    DestroyImmediate(poolRoot);
                }
            }

            _registry?.Clear();
            _pools = null;
            _poolRoot = null;
            _registry = null;
            _scope = null;
            Step(log, "cerrar el ámbito", scope.Dispose);
        }

        private static void Step(ILog log, string what, Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                log.Error("SceneCompositionRoot: falló " + what + " al cerrar el ámbito. " + exception);
            }
        }
    }
}
