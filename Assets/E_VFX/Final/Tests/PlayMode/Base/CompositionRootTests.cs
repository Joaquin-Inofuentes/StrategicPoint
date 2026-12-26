// VFXFinal · WP-15 · contrato v1
using System;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.View;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// SceneCompositionRoot de punta a punta con los instaladores compartidos reales: Build (instaladores, puertos,
    /// contexto de vistas, enlace), Tick, cámaras vivas, Teardown, Rebuild y OnDestroy.
    /// </summary>
    [Category("Composition")]
    public sealed class CompositionRootTests
    {
        private const int Seed = 77;

        private GameObject _station;
        private SceneCompositionRoot _root;
        private ViewScope _views;
        private ProbeView _probe;
        private WindCueInstaller _wind;
        private SoundCueInstaller _sound;
        private GameObject _template;

        [SetUp]
        public void SetUp()
        {
            _station = new GameObject("Estacion");
            _root = _station.AddComponent<SceneCompositionRoot>();
            var views = new GameObject("Vistas");
            views.transform.SetParent(_station.transform, false);
            _views = views.AddComponent<ViewScope>();
            var probe = new GameObject("Sonda");
            probe.transform.SetParent(views.transform, false);
            _probe = probe.AddComponent<ProbeView>();

            _wind = ScriptableObject.CreateInstance<WindCueInstaller>();
            _sound = ScriptableObject.CreateInstance<SoundCueInstaller>();
            Configure(null, new InstallerAsset[] { _sound, _wind });
        }

        [TearDown]
        public void TearDown()
        {
            if (_station != null)
            {
                Object.DestroyImmediate(_station);
            }

            if (_template != null)
            {
                Object.DestroyImmediate(_template);
            }

            Object.DestroyImmediate(_wind);
            Object.DestroyImmediate(_sound);
        }

        private void Configure(PortsProviderBehaviour ports, InstallerAsset[] installers)
        {
            _root.Configure(installers, _views, ports, Array.Empty<Camera>(), Seed, false, false);
        }

        [Test]
        public void Build_RunsTheInstallers_AndBindsTheViews()
        {
            _root.Build();

            Assert.That(_root.IsBuilt, Is.True);
            Assert.That(_root.Scope.InstalledKeys, Is.EqualTo(new[] { "SoundCue", "WindCue" }), "por Order y después por Key");
            Assert.That(_views.BoundCount, Is.EqualTo(1));
            Assert.That(_probe.Bound, Is.True);
            Assert.That(_probe.RandomSeed, Is.EqualTo(Seed ^ SceneCompositionRoot.ViewSeedSalt));

            var wind = new WindChanged(Vector3.forward, 5f, 0.2f);
            _root.Scope.Domain.Publish(in wind);

            Assert.That(_probe.Winds, Is.EqualTo(1), "WindChanged -> WindCueController -> WindCue -> vista");
        }

        [Test]
        public void Build_Twice_DoesNothingTheSecondTime()
        {
            _root.Build();
            Scope first = _root.Scope;

            _root.Build();

            Assert.That(_root.Scope, Is.SameAs(first));
            Assert.That(_probe.BindCalls, Is.EqualTo(1));
        }

        [Test]
        public void Teardown_PublishesReset_UnbindsTheViews_AndClosesTheScope()
        {
            _root.Build();
            Scope scope = _root.Scope;

            _root.Teardown();

            Assert.That(_probe.Resets, Is.EqualTo(1), "ResetCue antes de desenlazar");
            Assert.That(_probe.Bound, Is.False);
            Assert.That(_root.IsBuilt, Is.False);
            Assert.That(_root.Pools, Is.Null);
            Assert.That(scope.IsDisposed, Is.True);
            Assert.That(scope.CueDiagnostics.SubscriptionCount, Is.EqualTo(0));
            Assert.That(scope.DomainDiagnostics.SubscriptionCount, Is.EqualTo(0), "los controllers se liberaron");
        }

        [Test]
        public void Rebuild_GivesAFreshScope_AndRebindsTheSameViewsOnce()
        {
            _root.Build();
            Scope first = _root.Scope;

            _root.Rebuild();

            Assert.That(_root.Scope, Is.Not.SameAs(first));
            Assert.That(first.IsDisposed, Is.True);
            Assert.That(_probe.BindCalls, Is.EqualTo(2));
            Assert.That(_views.BoundCount, Is.EqualTo(1));
            Assert.That(CountChildrenNamed(_views.transform, SceneCompositionRoot.PoolRootName), Is.EqualTo(1),
                "el pool viejo salió de la jerarquía");
        }

        [Test]
        public void Rebuild_DoesNotBindOldPoolInstances()
        {
            _template = new GameObject("Plantilla");
            PooledProbe prefab = _template.AddComponent<PooledProbe>();
            var settings = new PoolSettings(0, 4, OverflowPolicy.DropNew, 0f);
            _root.Build();
            _root.Pools.Rent(prefab, Vector3.zero, Quaternion.identity, settings);
            Assert.That(_views.BoundCount, Is.EqualTo(2));

            _root.Rebuild();

            Assert.That(_views.BoundCount, Is.EqualTo(1), "sólo la sonda; la instancia vieja quedó afuera");
            Assert.That(_root.Pools.RentedCount, Is.EqualTo(0));
        }

        [Test]
        public void Tick_AdvancesTheScopeClock_AndThePools()
        {
            _template = new GameObject("Plantilla");
            PooledProbe prefab = _template.AddComponent<PooledProbe>();
            var settings = new PoolSettings(0, 4, OverflowPolicy.DropNew, 1f);
            _root.Build();
            _root.Pools.Rent(prefab, Vector3.zero, Quaternion.identity, settings);

            _root.Tick(0.5f);
            Assert.That(_root.Scope.Clock.Time, Is.EqualTo(0.5f).Within(1e-6f));
            Assert.That(_root.Pools.RentedCount, Is.EqualTo(1));

            _root.Tick(0.6f);
            Assert.That(_root.Pools.RentedCount, Is.EqualTo(0), "venció MaxLifetimeSeconds con el reloj del ámbito");
        }

        [Test]
        public void SetCameras_ChangesTheLiveList_WithoutRebuilding()
        {
            var cameraObject = new GameObject("Camara");
            cameraObject.transform.SetParent(_station.transform, false);
            Camera camera = cameraObject.AddComponent<Camera>();
            _root.Build();
            Scope scope = _root.Scope;

            _root.SetCameras(new[] { camera });
            Assert.That(_root.Cameras.Count, Is.EqualTo(1));
            Assert.That(_root.Cameras.Primary, Is.SameAs(camera));

            _root.SetCameras(Array.Empty<Camera>());
            Assert.That(_root.Cameras.Primary, Is.Null);
            Assert.That(_root.Scope, Is.SameAs(scope));
        }

        [Test]
        public void Ports_FromTheProvider_ReachTheInstallers()
        {
            TestPorts ports = _station.AddComponent<TestPorts>();
            PortProbeInstaller installer = ScriptableObject.CreateInstance<PortProbeInstaller>();
            try
            {
                Configure(ports, new InstallerAsset[] { installer });

                _root.Build();

                Assert.That(installer.Found, Is.SameAs(ports.Probe));
                Assert.That(_root.Scope.Port<ISurfaceProbe>(), Is.SameAs(ports.Probe));
            }
            finally
            {
                _root.Teardown();
                Object.DestroyImmediate(installer);
            }
        }

        [Test]
        public void MissingPort_BuildThrows_AndLeavesNothingBuilt()
        {
            PortProbeInstaller installer = ScriptableObject.CreateInstance<PortProbeInstaller>();
            try
            {
                Configure(null, new InstallerAsset[] { installer });

                var exception = Assert.Throws<InvalidOperationException>(_root.Build);

                StringAssert.Contains("ISurfaceProbe", exception.Message);
                Assert.That(_root.IsBuilt, Is.False);
                Assert.That(_probe.Bound, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(installer);
            }
        }

        [Test]
        public void Destroy_TearsDown()
        {
            _root.Build();
            Scope scope = _root.Scope;

            Object.DestroyImmediate(_station);

            Assert.That(scope.IsDisposed, Is.True);
            Assert.That(scope.CueDiagnostics.SubscriptionCount, Is.EqualTo(0));
        }

        [Test]
        public void Build_WithoutViewScope_Throws()
        {
            _root.Configure(new InstallerAsset[] { _wind }, null, null, null, Seed, false, false);

            Assert.Throws<InvalidOperationException>(_root.Build);
            Assert.That(_root.IsBuilt, Is.False);
        }

        private static int CountChildrenNamed(Transform parent, string childName)
        {
            int count = 0;
            for (int i = 0; i < parent.childCount; i++)
            {
                if (parent.GetChild(i).name == childName)
                {
                    count++;
                }
            }

            return count;
        }
    }

    /// <summary>Proveedor de puertos de prueba: registra un ISurfaceProbe.</summary>
    internal sealed class TestPorts : PortsProviderBehaviour
    {
        public readonly FlatGround Probe = new FlatGround();

        public override void Register(IPortRegistry registry)
        {
            registry.Register<ISurfaceProbe>(Probe);
        }
    }

    /// <summary>Suelo plano de concreto a altura 0.</summary>
    internal sealed class FlatGround : ISurfaceProbe
    {
        public SurfaceKind SurfaceAt(Vector3 point)
        {
            return SurfaceKind.Concrete;
        }

        public float GroundHeightAt(Vector3 point)
        {
            return 0f;
        }
    }

    /// <summary>Instalador de prueba que pide un puerto.</summary>
    internal sealed class PortProbeInstaller : InstallerAsset
    {
        public ISurfaceProbe Found;

        public override string Key => "PortProbe";

        public override int Order => 0;

        public override void Install(IInstallContext context)
        {
            Found = context.Port<ISurfaceProbe>();
        }
    }
}
