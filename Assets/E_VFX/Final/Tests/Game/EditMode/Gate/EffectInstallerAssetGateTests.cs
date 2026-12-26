// VFXFinal · WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// La compuerta con instaladores-asset reales (<see cref="EffectInstallerAsset"/> y <see cref="ModelInstallerAsset"/>,
    /// que son ScriptableObject): sólo corre dentro de Unity. Fuera (VfxTestRunner) queda inconclusa; ahí lo cubre
    /// ScopeBuilderGateTests con <see cref="IEffectInstaller"/>.
    /// </summary>
    [Category("Gate")]
    public sealed class EffectInstallerAssetGateTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            if (_created.Count > 0)
            {
                DestroyAll(_created);
            }
        }

        [Test]
        public void EffectAsset_WithTuning_GetsAGateWithItsEffectCode()
        {
            RequireUnity();
            var effect = Create<FakeEffectAsset>();
            var model = Create<FakeModelAsset>();
            effect.Code = "EX-03";
            var ports = new TuningPorts();

            using (Scope scope = ScopeBuilder.Build(new InstallerAsset[] { model, effect }, ports, 1, new ListLog()))
            {
                var gate = effect.SeenCues as GatedCueBus;
                Assert.That(gate, Is.Not.Null, "un EffectInstallerAsset recibe la compuerta");
                Assert.That(gate.EffectCode, Is.EqualTo("EX-03"));
                Assert.That(gate.Inner, Is.SameAs(scope.Cues));
                Assert.That(model.SeenCues, Is.SameAs(scope.Cues), "un ModelInstallerAsset no");
            }
        }

        [Test]
        public void EffectAsset_WithoutTuning_GetsTheSceneBus()
        {
            RequireUnity();
            var effect = Create<FakeEffectAsset>();
            effect.Code = "EX-03";

            using (Scope scope = ScopeBuilder.Build(new InstallerAsset[] { effect }, (IPortSource)null, 1, new ListLog()))
            {
                Assert.That(effect.SeenCues, Is.SameAs(scope.Cues));
            }
        }

        // ---------------------------------------------------------------- ayudas

        private T Create<T>() where T : ScriptableObject
        {
            T instance = CreateNative<T>();
            _created.Add(instance);
            return instance;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static T CreateNative<T>() where T : ScriptableObject
        {
            return ScriptableObject.CreateInstance<T>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void DestroyAll(List<Object> objects)
        {
            foreach (Object item in objects)
            {
                if (item != null)
                {
                    Object.DestroyImmediate(item);
                }
            }

            objects.Clear();
        }

        private static void RequireUnity()
        {
            bool inside;
            try
            {
                inside = UnityVersion().Length > 0;
            }
            catch (Exception)
            {
                inside = false;
            }

            if (!inside)
            {
                Assert.Inconclusive("Necesita Unity (ScriptableObject.CreateInstance es nativo).");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityVersion()
        {
            return Application.unityVersion ?? string.Empty;
        }

        private sealed class FakeEffectAsset : EffectInstallerAsset
        {
            public string Code = "XX-00";

            public ICueBus SeenCues { get; private set; }

            public override string EffectCode => Code;

            public override string Key => "fake.effect." + Code;

            public override int Order => 100;

            public override void Install(IInstallContext context)
            {
                SeenCues = context.Cues;
            }
        }

        private sealed class FakeModelAsset : ModelInstallerAsset
        {
            public ICueBus SeenCues { get; private set; }

            public override string Key => "fake.model";

            public override int Order => 1;

            public override void Install(IInstallContext context)
            {
                SeenCues = context.Cues;
            }
        }

        private sealed class TuningPorts : IPortSource, IEffectTuning
        {
            public void Register(IPortRegistry registry)
            {
                registry.Register<IEffectTuning>(this);
            }

            public bool IsEnabled(string effectCode) => true;

            public float Intensity(string effectCode) => 1f;
        }
    }
}
