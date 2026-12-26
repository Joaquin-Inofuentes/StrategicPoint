// VFXFinal · WP-14 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.View;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// Ámbito mínimo para probar una vista aislada (plan, 6.3): bus de cues real, reloj manual, espía, cámaras, log en
    /// lista, registro, pool y un <see cref="Root"/> con <see cref="ViewScope"/>. Sin modelos ni controllers: el test
    /// publica los cues a mano.
    /// <code>
    /// using var scope = new TestScope();
    /// var view = scope.AddView&lt;MiVista&gt;("Vista");   // o scope.Instantiate(prefab)
    /// scope.Bind();
    /// scope.Publish(new MiCue(...));
    /// scope.Advance(0.5f);
    /// ...
    /// scope.Unbind();
    /// Assert.That(scope.LiveSubscriptions, Is.EqualTo(0));
    /// Assert.That(scope.RentedCount, Is.EqualTo(0));
    /// Assert.That(scope.Log.Errors, Is.Empty);
    /// </code>
    /// <see cref="Dispose"/> desenlaza, libera el pool y destruye todo lo creado (inmediato).
    /// </summary>
    public sealed class TestScope : IDisposable
    {
        private readonly ViewScope _viewScope;
        private readonly ViewPoolService _pools;
        private readonly ViewRegistry _registry;
        private readonly XorShiftRandom _random;
        private bool _disposed;

        public TestScope(int seed = 1)
        {
            Log = new ListLog();
            Cues = new CueBus(Log);
            Clock = new ManualClock();
            Spy = new CueSpy(Cues);
            Cameras = new ViewCameras();
            _registry = new ViewRegistry();
            _random = new XorShiftRandom(seed);

            Root = new GameObject("TestScope");
            _viewScope = Root.AddComponent<ViewScope>();
            var poolRoot = new GameObject("Pool");
            poolRoot.transform.SetParent(Root.transform, false);
            _pools = new ViewPoolService(poolRoot.transform, _viewScope, Clock, Log);
        }

        public CueBus Cues { get; }

        public ManualClock Clock { get; }

        public CueSpy Spy { get; }

        public ViewCameras Cameras { get; }

        public ListLog Log { get; }

        /// <summary>GameObject con el <see cref="ViewScope"/>; todo lo del test cuelga de acá.</summary>
        public GameObject Root { get; }

        public ViewScope ViewScope => _viewScope;

        public ViewPoolService Pools => _pools;

        public ViewRegistry Registry => _registry;

        public IRandom Random => _random;

        /// <summary>El contexto que reciben las vistas en <see cref="Bind"/>.</summary>
        public ViewContext Context => new ViewContext(Cues, Clock, _pools, Cameras, _registry, _random, Log);

        /// <summary>Suscripciones vivas en el bus de cues.</summary>
        public int LiveSubscriptions => Cues.SubscriptionCount;

        /// <summary>Instancias de pool alquiladas.</summary>
        public int RentedCount => _pools.RentedCount;

        /// <summary>Crea un hijo de <see cref="Root"/> con la vista (sin enlazar: llamar a <see cref="Bind"/>).</summary>
        public T AddView<T>(string name) where T : CueViewBehaviour
        {
            var child = new GameObject(string.IsNullOrEmpty(name) ? typeof(T).Name : name);
            child.transform.SetParent(Root.transform, false);
            return child.AddComponent<T>();
        }

        /// <summary>Instancia un prefab bajo <see cref="Root"/> (sin enlazar).</summary>
        public GameObject Instantiate(GameObject prefab)
        {
            if (prefab == null)
            {
                throw new ArgumentNullException(nameof(prefab));
            }

            return Object.Instantiate(prefab, Root.transform, false);
        }

        /// <summary>Enlaza todas las vistas bajo <see cref="Root"/> (volver a llamarlo vuelve a enlazar).</summary>
        public void Bind()
        {
            ViewContext context = Context;
            _viewScope.Bind(in context);
        }

        public void Unbind()
        {
            _viewScope.Unbind();
        }

        public void Publish<T>(in T cue) where T : struct, ICue
        {
            Cues.Publish(in cue);
        }

        /// <summary>Avanza el reloj <paramref name="seconds"/> en <paramref name="steps"/> pasos iguales; tras cada paso, Tick del pool.</summary>
        public void Advance(float seconds, int steps = 10)
        {
            int count = steps > 0 ? steps : 1;
            float delta = seconds > 0f ? seconds / count : 0f;
            for (int i = 0; i < count; i++)
            {
                Clock.Advance(delta);
                _pools.Tick();
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _viewScope.Unbind();
            _pools.Dispose();
            Spy.Dispose();
            Object.DestroyImmediate(Root);
        }
    }
}
