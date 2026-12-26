// VFXFinal · WP-14 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>ViewScope y CueViewBehaviour: qué se enlaza, cuándo se escucha y que al desenlazar no quede nada.</summary>
    [Category("ViewBase")]
    public sealed class ViewScopeTests
    {
        private TestScope _scope;

        [SetUp]
        public void SetUp()
        {
            _scope = new TestScope();
        }

        [TearDown]
        public void TearDown()
        {
            _scope.Dispose();
        }

        [Test]
        public void Bind_BindsActiveAndInactiveViewsOfItsHierarchy()
        {
            ProbeView active = _scope.AddView<ProbeView>("Activa");
            ProbeView inactive = _scope.AddView<ProbeView>("Inactiva");
            inactive.gameObject.SetActive(false);

            _scope.Bind();

            Assert.That(_scope.ViewScope.BoundCount, Is.EqualTo(2));
            Assert.That(active.Bound, Is.True);
            Assert.That(inactive.Bound, Is.True, "las vistas inactivas también se enlazan");
            Assert.That(active.BindCalls, Is.EqualTo(1));
        }

        [Test]
        public void Bind_IgnoresViewsOutsideItsHierarchy()
        {
            var outside = new GameObject("Afuera");
            try
            {
                ProbeView stranger = outside.AddComponent<ProbeView>();
                _scope.AddView<ProbeView>("Adentro");

                _scope.Bind();

                Assert.That(stranger.Bound, Is.False);
                Assert.That(_scope.ViewScope.BoundCount, Is.EqualTo(1));
            }
            finally
            {
                Object.DestroyImmediate(outside);
            }
        }

        [Test]
        public void Listen_DeliversCues_AndUnbindReleasesEverySubscription()
        {
            ProbeView view = _scope.AddView<ProbeView>("Vista");
            _scope.Bind();
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(2), "WindCue + ResetCue");

            _scope.Publish(new WindCue(Vector3.right, 0.5f, 0.1f));
            Assert.That(view.Winds, Is.EqualTo(1));

            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(view.Bound, Is.False);
            Assert.That(view.UnbindCalls, Is.EqualTo(1));
            _scope.Publish(new WindCue(Vector3.right, 0.7f, 0.1f));
            Assert.That(view.Winds, Is.EqualTo(1), "desenlazada no recibe");
        }

        [Test]
        public void ResetCue_CallsOnReset_EvenOnInactiveViews()
        {
            ProbeView view = _scope.AddView<ProbeView>("Vista");
            view.gameObject.SetActive(false);
            _scope.Bind();

            _scope.Publish(new ResetCue());

            Assert.That(view.Resets, Is.EqualTo(1));
        }

        [Test]
        public void Bind_Twice_DoesNotDuplicateSubscriptions()
        {
            ProbeView view = _scope.AddView<ProbeView>("Vista");
            _scope.Bind();
            _scope.Bind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(2));
            Assert.That(view.BindCalls, Is.EqualTo(2));
            Assert.That(view.UnbindCalls, Is.EqualTo(1));
            _scope.Publish(new WindCue(Vector3.right, 0.5f, 0.1f));
            Assert.That(view.Winds, Is.EqualTo(1));
        }

        [Test]
        public void Unbind_IsIdempotent()
        {
            ProbeView view = _scope.AddView<ProbeView>("Vista");
            _scope.Bind();

            _scope.Unbind();
            _scope.Unbind();
            view.Unbind();

            Assert.That(view.UnbindCalls, Is.EqualTo(1));
        }

        [Test]
        public void BindSpawned_BindsAnInstanceCreatedLater_WithoutDuplicates()
        {
            _scope.Bind();
            var spawned = new GameObject("Instancia");
            spawned.transform.SetParent(_scope.Root.transform, false);
            ProbeView view = spawned.AddComponent<ProbeView>();

            _scope.ViewScope.BindSpawned(spawned);
            _scope.ViewScope.BindSpawned(spawned);

            Assert.That(view.Bound, Is.True);
            Assert.That(view.BindCalls, Is.EqualTo(1));
            Assert.That(_scope.ViewScope.BoundCount, Is.EqualTo(1));
        }

        [Test]
        public void BindSpawned_WithoutBind_Throws()
        {
            var spawned = new GameObject("Instancia");
            spawned.transform.SetParent(_scope.Root.transform, false);

            Assert.Throws<InvalidOperationException>(() => _scope.ViewScope.BindSpawned(spawned));
        }

        [Test]
        public void ViewThatThrowsOnBind_IsLogged_AndTheOthersStillBind()
        {
            _scope.AddView<ThrowingView>("Rota");
            ProbeView good = _scope.AddView<ProbeView>("Buena");

            _scope.Bind();

            Assert.That(good.Bound, Is.True);
            Assert.That(_scope.ViewScope.BoundCount, Is.EqualTo(1));
            Assert.That(_scope.Log.HasError("ThrowingView"), Is.True);
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(2), "la rota no deja suscripciones colgadas");
            _scope.Log.Clear();
        }

        [Test]
        public void DestroyedView_UnbindsItself_AndScopeUnbindSkipsIt()
        {
            ProbeView view = _scope.AddView<ProbeView>("Vista");
            _scope.Bind();

            Object.DestroyImmediate(view.gameObject);

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.DoesNotThrow(() => _scope.Unbind());
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Listen_OutsideBind_Throws()
        {
            ProbeView view = _scope.AddView<ProbeView>("Vista");

            Assert.Throws<InvalidOperationException>(view.ListenWithoutBind);
        }

        [Test]
        public void Context_IsAvailableInOnUnbind_AndClearedAfter()
        {
            ProbeView view = _scope.AddView<ProbeView>("Vista");
            _scope.Bind();

            _scope.Unbind();

            Assert.That(view.HadContextInUnbind, Is.True);
            Assert.That(view.HasContext, Is.False);
        }

        [Test]
        public void Registry_LetsAGroupViewFindItemViews()
        {
            _scope.AddView<RegisteringView>("A");
            _scope.AddView<RegisteringView>("B");

            _scope.Bind();
            IReadOnlyList<RegisteringView> all = _scope.Registry.All<RegisteringView>();
            Assert.That(all.Count, Is.EqualTo(2));

            _scope.Unbind();
            Assert.That(all.Count, Is.EqualTo(0), "se dan de baja en OnUnbind");
        }
    }

    /// <summary>Vista de prueba: cuenta enlaces, cues y resets.</summary>
    internal sealed class ProbeView : CueViewBehaviour
    {
        public int BindCalls;
        public int UnbindCalls;
        public int Resets;
        public int Winds;
        public bool HadContextInUnbind;
        public int RandomSeed;

        public bool Bound => IsBound;

        public bool HasContext => Context.Cues != null;

        public void ListenWithoutBind()
        {
            Listen<WindCue>(OnWind);
        }

        protected override void OnBind()
        {
            BindCalls++;
            RandomSeed = Context.Random != null ? Context.Random.Seed : 0;
            Listen<WindCue>(OnWind);
        }

        protected override void OnReset()
        {
            Resets++;
        }

        protected override void OnUnbind()
        {
            UnbindCalls++;
            HadContextInUnbind = Context.Cues != null;
        }

        private void OnWind(in WindCue cue)
        {
            Winds++;
        }
    }

    /// <summary>Vista que lanza al enlazarse, después de suscribirse.</summary>
    internal sealed class ThrowingView : CueViewBehaviour
    {
        protected override void OnBind()
        {
            Listen<WindCue>(OnWind);
            throw new InvalidOperationException("ThrowingView: falla a propósito");
        }

        protected override void OnReset()
        {
        }

        private static void OnWind(in WindCue cue)
        {
        }
    }

    /// <summary>Vista "de objeto" que se anota en el registro del ámbito.</summary>
    internal sealed class RegisteringView : CueViewBehaviour
    {
        protected override void OnBind()
        {
            Context.Registry.Register(this);
        }

        protected override void OnReset()
        {
        }

        protected override void OnUnbind()
        {
            Context.Registry.Unregister(this);
        }
    }
}
