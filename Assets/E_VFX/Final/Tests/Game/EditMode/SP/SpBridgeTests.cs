// VFXFinal · WP-13 · regresiones de la integración SP
using System;
using System.Collections.Generic;
using System.Reflection;
using DaVinci.VFXFinal.Audio;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.View;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.SP
{
    /// <summary>La integración vive en Assembly-CSharp, que este asmdef no puede referenciar: se arma por reflexión.</summary>
    public sealed class SpBridgeTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private const string Bootstrap = "DaVinci.VFXFinal.Integration.SP.Bootstrap.";

        private readonly List<Object> _created = new List<Object>();
        private readonly List<string> _leaks = new List<string>();

        [SetUp]
        public void SetUp()
        {
            _leaks.Clear();
            Application.logMessageReceived += OnLog;
        }

        [TearDown]
        public void TearDown()
        {
            Application.logMessageReceived -= OnLog;
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null)
                {
                    Object.DestroyImmediate(_created[i]);
                }
            }

            _created.Clear();
        }

        [Test]
        public void AlDescargarLaEscena_ElRootCaePrimero_YNoQuedanSuscripciones()
        {
            var go = new GameObject("VFXF_SpRoot");
            _created.Add(go);
            var child = new GameObject("VFXF_Vistas");
            child.transform.SetParent(go.transform, false);
            ViewScope views = child.AddComponent<ViewScope>();
            SceneCompositionRoot root = go.AddComponent<SceneCompositionRoot>();
            root.Configure(Array.Empty<InstallerAsset>(), views, null, Array.Empty<Camera>(), 1, false, false);
            root.Build();
            Scope scope = root.Scope;

            object ids = New("DaVinci.VFXFinal.Integration.SP.Ports.SpEntityIds");
            object surfaces = New("DaVinci.VFXFinal.Integration.SP.Ports.SpSurfaceLookup", SurfaceClassifier.CreateStrategicPoint());
            object settings = Find(Bootstrap + "SpBridgeSettings").GetMethod("Standard", Any).Invoke(null, null);
            object context = New(Bootstrap + "SpBridgeContext",
                New(Bootstrap + "SpCommandPublisher", scope.Domain, "prueba"), scope.Clock, ids, surfaces, settings,
                "prueba", default(MissionTrack), false);

            var bank = ScriptableObject.CreateInstance<SoundBankAsset>();
            _created.Add(bank);
            object audio = Find(Bootstrap + "SpAudioWiring").GetMethod("TryCreate", Any).Invoke(null, new object[] { bank });
            Call(audio, "Start", scope);

            object parts = New(Bootstrap + "SpBridgeParts", context, null, null);
            Call(parts, "Add", New("DaVinci.VFXFinal.Integration.SP.Effects.SpOutlineLinker", scope.Domain, ids, views, 0), 1f);
            Call(parts, "Add", New("DaVinci.VFXFinal.Integration.SP.Effects.SpLevelSegmentListener", scope.Domain, null, null), 1f);

            object setup = New(Bootstrap + "SpHostSetup");
            Set(setup, "SceneName", "prueba");
            Set(setup, "Root", root);
            Set(setup, "Context", context);
            Set(setup, "Parts", parts);
            Set(setup, "Audio", audio);
            Set(setup, "Camera", New(Bootstrap + "SpCameraBinder"));
            Set(setup, "Materials", New("DaVinci.VFXFinal.Integration.SP.Materials.SpMaterialSwapper", null, null));

            Component host = go.AddComponent(Find(Bootstrap + "SpBridgeHost"));
            Call(host, "Run", setup);

            // El orden de Unity al descargar la escena: primero el componente agregado primero.
            Call(root, "OnDestroy");
            Call(host, "OnDestroy");

            CollectionAssert.IsEmpty(_leaks);
            Assert.AreEqual(0, scope.DomainDiagnostics.SubscriptionCount, "dominio");
            Assert.AreEqual(0, scope.CueDiagnostics.SubscriptionCount, "cues");
        }

        [Test]
        public void EnLaAldea_ElObjetivoEnCursoTieneLugar()
        {
            Type type = Find("SP.Mision.MisionDirector");
            var go = new GameObject("MisionDirector");
            _created.Add(go);
            Component director = go.AddComponent(type);
            PropertyInfo instance = type.GetProperty("Instancia", Any);
            object previous = instance.GetValue(null);
            try
            {
                instance.SetValue(null, director);
                PropertyInfo phase = type.GetProperty("Fase", Any);
                phase.SetValue(director, Enum.Parse(phase.PropertyType, "Escapar"));
                var args = new object[] { MissionTrack.Village, 3, Vector3.zero };

                bool found = (bool)Find("DaVinci.VFXFinal.Integration.SP.Ports.SpMissionState")
                    .GetMethod("TryObjectivePosition", Any).Invoke(null, args);

                Assert.IsTrue(found);
                Assert.AreEqual((Vector3)type.GetProperty("Helipuerto", Any).GetValue(director), (Vector3)args[2]);
            }
            finally
            {
                instance.SetValue(null, previous);
            }
        }

        private void OnLog(string message, string stack, LogType type)
        {
            if (message.Contains("suscripciones vivas"))
            {
                _leaks.Add(message);
            }
        }

        private static Type Find(string name)
        {
            Type type = Type.GetType(name + ", Assembly-CSharp");
            Assert.IsNotNull(type, name);
            return type;
        }

        private static object New(string name, params object[] args)
        {
            ConstructorInfo[] constructors = Find(name).GetConstructors();
            Assert.AreEqual(1, constructors.Length, name);
            return constructors[0].Invoke(args);
        }

        private static void Call(object target, string method, params object[] args)
        {
            MethodInfo info = target.GetType().GetMethod(method, Any);
            Assert.IsNotNull(info, method);
            info.Invoke(target, args);
        }

        private static void Set(object target, string field, object value)
        {
            target.GetType().GetField(field, Any).SetValue(target, value);
        }
    }
}
