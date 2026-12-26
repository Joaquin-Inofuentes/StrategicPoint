// VFXFinal · WP-P4 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Editor.Rendering;
using DaVinci.VFXFinal.Rendering;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// WP-P4: el índice del renderer de efectos se resuelve POR NOMBRE (anexo C, 2.2 A4). Núcleo puro sobre listas de
    /// nombres, el mismo núcleo sobre assets de URP en memoria (sin tocar el disco) y los datos de
    /// <see cref="ProjectRenderingProfile"/>.
    /// </summary>
    public sealed class RendererIndexResolverTests
    {
        private const string Effects = ProjectRenderingProfile.EffectsRendererName;

        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null)
                {
                    Object.DestroyImmediate(_created[i]);
                }
            }

            _created.Clear();
        }

        // ------------------------------------------------------------------ núcleo puro

        [Test]
        public void Find_ReturnsThePositionOfTheName()
        {
            RendererLookup lookup = RendererIndexResolver.Find(new[] { "PC_Renderer", Effects }, Effects);

            Assert.AreEqual(1, lookup.Index);
            Assert.AreEqual(1, lookup.Matches);
            Assert.AreEqual(2, lookup.Count);
            Assert.IsTrue(lookup.IsUnique);
        }

        [Test]
        public void Find_FollowsTheNameWhereverItIs()
        {
            // El caso de Fase 1 (índice 2), el de StrategicPoint (índice 1) y uno futuro: el número sale de la lista.
            Assert.AreEqual(2, RendererIndexResolver.Find(new[] { "URP-HighFidelity-Renderer", "Otro", Effects }, Effects).Index);
            Assert.AreEqual(1, RendererIndexResolver.Find(new[] { "Mobile_Renderer", Effects }, Effects).Index);
            Assert.AreEqual(4, RendererIndexResolver.Find(new[] { "A", "B", "C", "D", Effects }, Effects).Index);
            Assert.AreEqual(0, RendererIndexResolver.Find(new[] { Effects, "A" }, Effects).Index);
        }

        [Test]
        public void Find_IsOrdinalAndExact()
        {
            Assert.AreEqual(RendererLookup.NotFound, RendererIndexResolver.Find(new[] { "PC_Renderer", "vfxfinal_renderer" }, Effects).Index);
            Assert.AreEqual(RendererLookup.NotFound, RendererIndexResolver.Find(new[] { "PC_Renderer", Effects + " " }, Effects).Index);
            Assert.AreEqual(RendererLookup.NotFound, RendererIndexResolver.Find(new[] { "PC_Renderer", Effects + "_Test" }, Effects).Index);
        }

        [Test]
        public void Find_SkipsEmptyEntries()
        {
            RendererLookup lookup = RendererIndexResolver.Find(new[] { "PC_Renderer", null, Effects }, Effects);

            Assert.AreEqual(2, lookup.Index);
            Assert.IsTrue(lookup.IsUnique);
        }

        [Test]
        public void Find_NotFound()
        {
            RendererLookup lookup = RendererIndexResolver.Find(new[] { "PC_Renderer" }, Effects);

            Assert.AreEqual(RendererLookup.NotFound, lookup.Index);
            Assert.AreEqual(0, lookup.Matches);
            Assert.IsFalse(lookup.IsUnique);
            Assert.AreEqual(7, lookup.IndexOr(7));
        }

        [Test]
        public void Find_DuplicatedName_IsAmbiguous()
        {
            RendererLookup lookup = RendererIndexResolver.Find(new[] { Effects, "PC_Renderer", Effects }, Effects);

            Assert.AreEqual(0, lookup.Index, "informa la primera");
            Assert.AreEqual(2, lookup.Matches);
            Assert.IsFalse(lookup.IsUnique);
            Assert.AreEqual(-1, lookup.IndexOr(-1), "ambiguo = no resuelto");
        }

        [Test]
        public void Find_NullOrEmptyInputs()
        {
            Assert.AreEqual(RendererLookup.NotFound, RendererIndexResolver.Find((IReadOnlyList<string>)null, Effects).Index);
            Assert.AreEqual(0, RendererIndexResolver.Find((IReadOnlyList<string>)null, Effects).Count);
            Assert.AreEqual(RendererLookup.NotFound, RendererIndexResolver.Find(new[] { Effects }, null).Index);
            Assert.AreEqual(RendererLookup.NotFound, RendererIndexResolver.Find(new[] { string.Empty }, string.Empty).Index);
            Assert.AreEqual(RendererLookup.NotFound, RendererIndexResolver.Find((UniversalRenderPipelineAsset)null, Effects).Index);
            Assert.AreEqual(0, RendererIndexResolver.RendererNames(null).Length);
        }

        // ------------------------------------------------------------------ sobre un asset de URP (en memoria)

        [Test]
        public void Find_OnAsset_ResolvesByName_AndFollowsReordering()
        {
            ScriptableRendererData a = NewRenderer("PC_Renderer");
            ScriptableRendererData b = NewRenderer("Otro");
            ScriptableRendererData fx = NewRenderer(Effects);
            UniversalRenderPipelineAsset asset = NewAsset(a, b, fx);

            CollectionAssert.AreEqual(new[] { "PC_Renderer", "Otro", Effects }, RendererIndexResolver.RendererNames(asset));
            Assert.AreEqual(2, RendererIndexResolver.Find(asset, Effects).IndexOr(-1));

            SetList(asset, fx, a);
            Assert.AreEqual(0, RendererIndexResolver.Find(asset, Effects).IndexOr(-1), "reordenado: el índice sigue al nombre");

            SetList(asset, a);
            Assert.AreEqual(-1, RendererIndexResolver.Find(asset, Effects).IndexOr(-1), "sin el renderer: no resuelto");
        }

        [Test]
        public void Find_OnAsset_EmptySlotIsNull()
        {
            ScriptableRendererData a = NewRenderer("PC_Renderer");
            ScriptableRendererData fx = NewRenderer(Effects);
            UniversalRenderPipelineAsset asset = NewAsset(a, null, fx);

            string[] names = RendererIndexResolver.RendererNames(asset);
            Assert.AreEqual(3, names.Length);
            Assert.IsNull(names[1]);
            Assert.AreEqual(2, RendererIndexResolver.Find(asset, Effects).Index);
        }

        [Test]
        public void PatcherRendererIndex_IsTheResolverOfTheActiveAsset()
        {
            // El alias de Fase 1 (UrpAssetPatcher.RendererIndex, antes "=> 2") ahora delega en el resolvedor.
            Assert.AreEqual(RendererIndexResolver.ResolveEffectsRenderer(), UrpAssetPatcher.RendererIndex);
        }

        // ------------------------------------------------------------------ perfil

        [Test]
        public void EffectsRendererName_MatchesRendererAssetFile()
        {
            Assert.AreEqual(Effects, Path.GetFileNameWithoutExtension(RendererDataBuilder.AssetPath),
                "el nombre que se busca es el nombre del asset que genera RendererDataBuilder");
        }

        [Test]
        public void Profile_StrategicPoint_TargetsBothQualityAssets()
        {
            IReadOnlyList<UrpRendererTarget> targets = ProjectRenderingProfile.StrategicPoint.Targets;

            Assert.AreEqual(2, targets.Count);
            Assert.AreEqual("Assets/Settings/PC_RPAsset.asset", targets[0].AssetPath);
            Assert.AreEqual("PC_Renderer", targets[0].BaseRendererName);
            Assert.AreEqual(1, targets[0].LegacyRendererCount);
            Assert.AreEqual("Assets/Settings/Mobile_RPAsset.asset", targets[1].AssetPath);
            Assert.AreEqual("Mobile_Renderer", targets[1].BaseRendererName);
            Assert.AreEqual(1, targets[1].LegacyRendererCount);
        }

        [Test]
        public void Profile_Fase1_KeepsTheOriginalAsset()
        {
            IReadOnlyList<UrpRendererTarget> targets = ProjectRenderingProfile.Fase1.Targets;

            Assert.AreEqual(1, targets.Count);
            Assert.AreEqual("Assets/Settings/URP-HighFidelity.asset", targets[0].AssetPath);
            Assert.AreEqual("URP-HighFidelity-Renderer", targets[0].BaseRendererName);
            Assert.AreEqual(2, targets[0].LegacyRendererCount);
        }

        [Test]
        public void Profile_Detect_ByExistingAssets()
        {
            var sp = new HashSet<string> { "Assets/Settings/PC_RPAsset.asset", "Assets/Settings/Mobile_RPAsset.asset" };
            var f1 = new HashSet<string> { "Assets/Settings/URP-HighFidelity.asset" };
            var onlyPc = new HashSet<string> { "Assets/Settings/PC_RPAsset.asset" };
            var both = new HashSet<string>(sp);
            both.UnionWith(f1);

            Assert.AreSame(ProjectRenderingProfile.StrategicPoint, ProjectRenderingProfile.Detect(sp.Contains));
            Assert.AreSame(ProjectRenderingProfile.Fase1, ProjectRenderingProfile.Detect(f1.Contains));
            Assert.AreSame(ProjectRenderingProfile.StrategicPoint, ProjectRenderingProfile.Detect(both.Contains), "StrategicPoint primero");
            Assert.IsNull(ProjectRenderingProfile.Detect(onlyPc.Contains), "a medias no se adivina");
            Assert.IsNull(ProjectRenderingProfile.Detect(_ => false));
            Assert.Throws<ArgumentNullException>(() => ProjectRenderingProfile.Detect(null));
        }

        [Test]
        public void Profile_IsImmutableAndValidated()
        {
            var targets = new[] { new UrpRendererTarget("Assets/X.asset", "X_Renderer", 1) };
            var profile = new ProjectRenderingProfile("Prueba", targets);
            targets[0] = new UrpRendererTarget("Assets/Y.asset", "Y_Renderer", 1);

            Assert.AreEqual("Assets/X.asset", profile.Targets[0].AssetPath, "el perfil copia la lista");
            Assert.IsFalse(profile.Targets is UrpRendererTarget[], "no se expone el arreglo interno");
            Assert.Throws<ArgumentException>(() => new ProjectRenderingProfile("Vacío", new UrpRendererTarget[0]));
            Assert.Throws<ArgumentException>(() => new ProjectRenderingProfile("Repetido", new[]
            {
                new UrpRendererTarget("Assets/X.asset", "X_Renderer", 1),
                new UrpRendererTarget("Assets/X.asset", "X_Renderer", 1),
            }));
            Assert.Throws<ArgumentException>(() => new UrpRendererTarget("Settings/X.asset", "X", 1));
            Assert.Throws<ArgumentException>(() => new UrpRendererTarget("Assets/X.asset", "", 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UrpRendererTarget("Assets/X.asset", "X", 0));
        }

        [Test]
        public void Profile_DetectedInThisProject_MatchesItsAssets()
        {
            ProjectRenderingProfile profile = UrpAssetPatcher.DetectProfile();
            if (profile == null)
            {
                Assert.Inconclusive("Proyecto sin assets de URP reconocidos.");
            }

            foreach (UrpRendererTarget target in profile.Targets)
            {
                var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(target.AssetPath);
                Assert.IsNotNull(asset, target.AssetPath);
                Assert.AreEqual(0, RendererIndexResolver.Find(asset, target.BaseRendererName).IndexOr(-1),
                    target.AssetPath + ": el renderer base sigue en el índice 0");
            }
        }

        // ------------------------------------------------------------------ ayudas

        private ScriptableRendererData NewRenderer(string name)
        {
            var data = ScriptableObject.CreateInstance<UniversalRendererData>();
            data.name = name;
            data.hideFlags = HideFlags.DontSave;
            _created.Add(data);
            return data;
        }

        private UniversalRenderPipelineAsset NewAsset(params ScriptableRendererData[] renderers)
        {
            UniversalRenderPipelineAsset asset = UniversalRenderPipelineAsset.Create(renderers[0]);
            asset.hideFlags = HideFlags.DontSave;
            _created.Add(asset);
            SetList(asset, renderers);
            return asset;
        }

        private static void SetList(UniversalRenderPipelineAsset asset, params ScriptableRendererData[] renderers)
        {
            var serialized = new SerializedObject(asset);
            SerializedProperty list = serialized.FindProperty(UrpAssetPatcher.RendererListProperty);
            list.arraySize = renderers.Length;
            for (int i = 0; i < renderers.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
