// VFXFinal · WP-11 · contrato v1 · Fase 2 SP (assemblies del juego, Integration/SP, catálogo v2): WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// Test de arquitectura (anexo B, sección 13). Los chequeos de texto trabajan sobre el código sin comentarios
    /// ni literales de texto (salvo el código de los huecos de las cadenas interpoladas, que sí se revisa). Los de
    /// reflexión miran sólo los assemblies de runtime DaVinci.VFXFinal.*: si uno todavía no existe, se saltea.
    /// <c>_Spikes/</c> es temporal por plan (WP-01 lo borra) y no se revisa.
    /// <para>
    /// Fase 2 SP (WP-10, contrato v2-SP): las 18 reglas de Fase 1 se amplían a los assemblies del juego (Bridge,
    /// Settings, Audio, Game.UI y sus pruebas) y a <c>Seeds/Logros/</c>; <c>Integration/SP/</c> (sin asmdef, habla con
    /// el juego) queda fuera de NoGlobalLookups y NoStrayScripts y tiene sus reglas propias I-1 a I-14 en
    /// <c>ArchitectureTests.Integracion.cs</c>; el catálogo v2 se revisa en <c>ArchitectureTests.CatalogoV2.cs</c>.
    /// </para>
    /// </summary>
    [Category("Architecture")]
    public sealed partial class ArchitectureTests
    {
        // ------------------------------------------------------------------ nombres de assemblies

        private const string AsmCore = "DaVinci.VFXFinal.Core";
        private const string AsmEventsDomain = "DaVinci.VFXFinal.Events.Domain";
        private const string AsmEventsCues = "DaVinci.VFXFinal.Events.Cues";
        private const string AsmModel = "DaVinci.VFXFinal.Model";
        private const string AsmController = "DaVinci.VFXFinal.Controller";
        private const string AsmConfigGameplay = "DaVinci.VFXFinal.Config.Gameplay";
        private const string AsmConfigView = "DaVinci.VFXFinal.Config.View";
        private const string AsmCatalog = "DaVinci.VFXFinal.Catalog";
        private const string AsmRendering = "DaVinci.VFXFinal.Rendering";
        private const string AsmView = "DaVinci.VFXFinal.View";
        private const string AsmComposition = "DaVinci.VFXFinal.Composition";
        private const string AsmShowcase = "DaVinci.VFXFinal.Showcase";
        private const string AsmEditor = "DaVinci.VFXFinal.Editor";
        private const string AsmGraphAuthoring = "Unity.VisualEffectGraph.EditorTests";
        private const string AsmTestsEditMode = "DaVinci.VFXFinal.Tests.EditMode";
        private const string AsmTestsPlayMode = "DaVinci.VFXFinal.Tests.PlayMode";

        // v2-SP (anexo D SP, 2.1): assemblies del juego y sus pruebas.
        private const string AsmBridge = "DaVinci.VFXFinal.Bridge";
        private const string AsmSettings = "DaVinci.VFXFinal.Settings";
        private const string AsmAudio = "DaVinci.VFXFinal.Audio";
        private const string AsmGameUi = "DaVinci.VFXFinal.Game.UI";
        private const string AsmTestsGameEditMode = "DaVinci.VFXFinal.Tests.Game.EditMode";
        private const string AsmTestsGamePlayMode = "DaVinci.VFXFinal.Tests.Game.PlayMode";

        private const string UrpCore = "Unity.RenderPipelines.Core.Runtime";
        private const string Urp = "Unity.RenderPipelines.Universal.Runtime";
        private const string Vfx = "Unity.VisualEffectGraph.Runtime";
        private const string Tmp = "Unity.TextMeshPro";
        private const string Ui = "UnityEngine.UI"; // TMP_Text hereda de MaskableGraphic (DECISIONES.md D-INT-07)
        private const string InputSystem = "Unity.InputSystem"; // G1/P6: el showcase lee el Input System (anexo C, C5; PED-P5-01)
        private const string GpuDriven = "Unity.RenderPipelines.GPUDriven.Runtime"; // G1/P1: URP 17 (IGPUResidentRenderPipeline), CS0012
        private const string UrpEditor = "Unity.RenderPipelines.Universal.Editor";
        private const string UrpCoreEditor = "Unity.RenderPipelines.Core.Editor";
        private const string ShaderGraphEditor = "Unity.ShaderGraph.Editor";
        private const string VfxEditor = "Unity.VisualEffectGraph.Editor";
        private const string TestRunner = "UnityEngine.TestRunner";
        private const string EditorTestRunner = "UnityEditor.TestRunner";

        private static readonly string[] RuntimeAssemblies =
        {
            AsmCore, AsmEventsDomain, AsmEventsCues, AsmModel, AsmController, AsmConfigGameplay, AsmConfigView,
            AsmCatalog, AsmRendering, AsmView, AsmComposition, AsmShowcase,
        };

        /// <summary>Assemblies de runtime del juego (v2-SP): la lógica de la integración vive acá, no en Integration/SP/.</summary>
        private static readonly string[] GameRuntimeAssemblies = { AsmBridge, AsmSettings, AsmAudio, AsmGameUi };

        /// <summary>Todos los de runtime: las reglas de reflexión (estáticos, singletons, mensajes) miran todos.</summary>
        private static readonly string[] AllRuntimeAssemblies = Concat(RuntimeAssemblies, GameRuntimeAssemblies);

        /// <summary>
        /// Matriz de la sección 1 del anexo B (con los agregados de los tests acordados para WP-10), los de G1
        /// (Unity.InputSystem en Showcase por PED-P5-01; GPUDriven en Rendering, Editor y Tests.EditMode por P1) y las seis
        /// filas del anexo D SP, 2.1.
        /// </summary>
        private static readonly AsmdefExpectation[] ExpectedAsmdefs =
        {
            AsmdefExpectation.Runtime("Core/DaVinci.VFXFinal.Core.asmdef", AsmCore, true),
            AsmdefExpectation.Runtime("Events/Domain/DaVinci.VFXFinal.Events.Domain.asmdef", AsmEventsDomain, false, AsmCore),
            AsmdefExpectation.Runtime("Events/Cues/DaVinci.VFXFinal.Events.Cues.asmdef", AsmEventsCues, false, AsmCore),
            AsmdefExpectation.Runtime("Model/DaVinci.VFXFinal.Model.asmdef", AsmModel, false, AsmCore, AsmEventsDomain),
            AsmdefExpectation.Runtime("Controller/DaVinci.VFXFinal.Controller.asmdef", AsmController, false,
                AsmCore, AsmEventsDomain, AsmEventsCues),
            AsmdefExpectation.Runtime("Config/Gameplay/DaVinci.VFXFinal.Config.Gameplay.asmdef", AsmConfigGameplay, false,
                AsmCore, AsmModel),
            AsmdefExpectation.Runtime("Config/View/DaVinci.VFXFinal.Config.View.asmdef", AsmConfigView, false, AsmCore),
            AsmdefExpectation.Runtime("Catalog/DaVinci.VFXFinal.Catalog.asmdef", AsmCatalog, false, AsmCore),
            AsmdefExpectation.Runtime("Rendering/DaVinci.VFXFinal.Rendering.asmdef", AsmRendering, false, UrpCore, Urp, GpuDriven),
            AsmdefExpectation.Runtime("View/DaVinci.VFXFinal.View.asmdef", AsmView, false,
                AsmCore, AsmEventsCues, AsmConfigView, AsmRendering, UrpCore, Urp, Vfx, Tmp, Ui),
            AsmdefExpectation.Runtime("Composition/DaVinci.VFXFinal.Composition.asmdef", AsmComposition, false,
                AsmCore, AsmEventsDomain, AsmEventsCues, AsmModel, AsmController, AsmView, AsmConfigGameplay,
                AsmConfigView, AsmRendering),
            AsmdefExpectation.Runtime("Showcase/DaVinci.VFXFinal.Showcase.asmdef", AsmShowcase, false,
                AsmCore, AsmEventsDomain, AsmEventsCues, AsmCatalog, AsmComposition, AsmView, AsmConfigView,
                AsmRendering, Tmp, Urp, UrpCore, Ui, InputSystem),
            AsmdefExpectation.Editor("Editor/DaVinci.VFXFinal.Editor.asmdef", AsmEditor, AsmEditor,
                Concat(RuntimeAssemblies, AsmGraphAuthoring, Urp, UrpEditor, Vfx, Tmp, UrpCore, UrpCoreEditor, Ui, GpuDriven)),
            AsmdefExpectation.Editor("Editor/GraphAuthoring/Unity.VisualEffectGraph.EditorTests.asmdef", AsmGraphAuthoring,
                "DaVinci.VFXFinal.GraphAuthoring",
                new[] { AsmCore, AsmCatalog, ShaderGraphEditor, VfxEditor, Vfx, UrpCoreEditor, UrpEditor, Urp }),
            AsmdefExpectation.Tests("Tests/EditMode/DaVinci.VFXFinal.Tests.EditMode.asmdef", AsmTestsEditMode, true,
                Concat(RuntimeAssemblies, AsmEditor, AsmGraphAuthoring, TestRunner, EditorTestRunner, UrpCore, Urp, Vfx, Tmp, GpuDriven)),
            AsmdefExpectation.Tests("Tests/PlayMode/DaVinci.VFXFinal.Tests.PlayMode.asmdef", AsmTestsPlayMode, false,
                Concat(RuntimeAssemblies, TestRunner, UrpCore, Urp, Vfx, Tmp)),

            // v2-SP: assemblies del juego (anexo D SP, 2.1).
            AsmdefExpectation.Runtime("Bridge/DaVinci.VFXFinal.Bridge.asmdef", AsmBridge, false, AsmCore, AsmEventsDomain),
            AsmdefExpectation.Runtime("Settings/DaVinci.VFXFinal.Settings.asmdef", AsmSettings, false, AsmCore, AsmEventsCues),
            AsmdefExpectation.Runtime("Audio/Runtime/DaVinci.VFXFinal.Audio.asmdef", AsmAudio, false,
                AsmCore, AsmEventsCues, AsmConfigView),
            AsmdefExpectation.Runtime("Game/UI/DaVinci.VFXFinal.Game.UI.asmdef", AsmGameUi, false,
                AsmCore, AsmEventsCues, AsmConfigView, AsmSettings, Tmp, Ui),
            AsmdefExpectation.Tests("Tests/Game/EditMode/DaVinci.VFXFinal.Tests.Game.EditMode.asmdef", AsmTestsGameEditMode, true,
                Concat(AllRuntimeAssemblies, AsmEditor, AsmGraphAuthoring, TestRunner, EditorTestRunner, UrpCore, Urp, Vfx, Tmp, Ui)),
            AsmdefExpectation.Tests("Tests/Game/PlayMode/DaVinci.VFXFinal.Tests.Game.PlayMode.asmdef", AsmTestsGamePlayMode, false,
                Concat(AllRuntimeAssemblies, TestRunner, UrpCore, Urp, Vfx, Tmp, Ui)),
        };

        /// <summary>
        /// Carpetas que sólo escribe el INT corriendo los builders (plan, 4.7). v2-SP: <c>Audio/Runtime/</c> es código
        /// (assembly Audio); los clips siguen en <c>Audio/</c> (anexo D SP, 2).
        /// </summary>
        private static readonly string[] GeneratedFolders =
        {
            "Shaders", "VFXGraphs", "Textures", "Meshes", "Materials", "Audio", "Prefabs", "Data", "Scenes",
        };

        /// <summary>Variable de entorno que reemplaza la raíz revisada (sólo para correr estos tests fuera de Unity).</summary>
        private const string RootOverrideVariable = "VFXFINAL_ARCH_ROOT";

        /// <summary>
        /// Assets/E_VFX/Final del proyecto. Si está definida <see cref="RootOverrideVariable"/> (VfxTestRunner sobre una
        /// carpeta de staging), se revisa esa carpeta; en Unity no está definida.
        /// </summary>
        private static string Root
        {
            get
            {
                string overrideRoot = Environment.GetEnvironmentVariable(RootOverrideVariable);
                return string.IsNullOrEmpty(overrideRoot) ? Path.Combine(UnityDataPath(), "E_VFX/Final") : overrideRoot;
            }
        }

        /// <summary>
        /// Application.dataPath es nativo: fuera de Unity, el runtime no puede compilar ningún método que lo llame. Aislado
        /// acá (sin inlining), sólo se compila si de verdad se usa.
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityDataPath()
        {
            return Application.dataPath;
        }

        // ------------------------------------------------------------------ asmdefs

        [Test]
        public void Asmdefs_MatchReferenceMatrix()
        {
            var violations = new List<string>();
            var expectedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (AsmdefExpectation expected in ExpectedAsmdefs)
            {
                expectedPaths.Add(expected.Path);
                string fullPath = Path.Combine(Root, expected.Path);
                if (!File.Exists(fullPath))
                {
                    violations.Add("falta " + expected.Path);
                    continue;
                }

                AsmdefFile actual = JsonUtility.FromJson<AsmdefFile>(File.ReadAllText(fullPath));
                if (actual == null)
                {
                    violations.Add(expected.Path + ": no se pudo leer como JSON");
                    continue;
                }

                expected.Compare(actual, violations);
            }

            foreach (string file in Directory.GetFiles(RootOrFail(), "*.asmdef", SearchOption.AllDirectories))
            {
                string relative = Relative(file);
                if (!IsTemporary(relative) && !expectedPaths.Contains(relative))
                {
                    violations.Add("asmdef que no está en la matriz (los asmdef son de WP-10): " + relative);
                }
            }

            foreach (string file in Directory.GetFiles(Root, "*.asmref", SearchOption.AllDirectories))
            {
                string relative = Relative(file);
                if (!IsTemporary(relative))
                {
                    violations.Add("asmref no permitido (mueve código a otro assembly): " + relative);
                }
            }

            AssertNoViolations("La matriz de asmdef no coincide con el anexo B, sección 1", violations);
        }

        [Test]
        public void Asmdefs_UseNamesNotGuids()
        {
            var violations = new List<string>();
            var files = new List<string>(Directory.GetFiles(RootOrFail(), "*.asmdef", SearchOption.AllDirectories));
            files.AddRange(Directory.GetFiles(Root, "*.asmref", SearchOption.AllDirectories));

            foreach (string file in files)
            {
                string relative = Relative(file);
                if (IsTemporary(relative))
                {
                    continue;
                }

                string text = File.ReadAllText(file);
                if (text.IndexOf("GUID:", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    violations.Add(relative + ": usa una referencia por GUID (deben ser por nombre)");
                }
            }

            AssertNoViolations("Referencias de asmdef por GUID", violations);
        }

        // ------------------------------------------------------------------ reglas de texto por capa

        [Test]
        public void Model_HasNoForbiddenApis()
        {
            var patterns = new[]
            {
                Rule(@"\bUnityEngine\s*\.\s*Time\b", "UnityEngine.Time (usar IClock)"),
                Rule(@"(?<![\w.])Time\s*\.", "Time. (usar IClock)"),
                Rule(@"\bUnityEngine\s*\.\s*Random\b", "UnityEngine.Random (usar IRandom)"),
                Rule(@"(?<![\w.])Random\s*\.", "Random. de Unity (usar IRandom)"),
                Rule(@"\bUnityEngine\s*\.\s*Debug\b", "UnityEngine.Debug (usar ILog)"),
                Rule(@"(?<![\w.])Debug\s*\.", "Debug. (usar ILog)"),
                Rule(@"\bMathf\s*\.\s*PerlinNoise\b", "Mathf.PerlinNoise"),
                Rule(@"\bQuaternion\s*\.\s*Euler\b", "Quaternion.Euler"),
                Rule(@"\bQuaternion\s*\.\s*LookRotation\b", "Quaternion.LookRotation"),
                Rule(@"\bAnimationCurve\b", "AnimationCurve"),
                Rule(@"\bPhysics(2D)?\b", "Physics (usar los puertos de Events.Domain.Ports)"),
                Rule(@"\bGameObject\b", "GameObject"),
                Rule(@"\bTransform\b", "Transform"),
                Rule(@"\bMonoBehaviour\b", "MonoBehaviour"),
                Rule(@"\bScriptableObject\b", "ScriptableObject"),
                Rule(@"\bUnityEngine\s*\.\s*Rendering\b", "UnityEngine.Rendering"),
            };

            AssertNoViolations("Model usa APIs prohibidas (anexo B, sección 5)", Scan(SourceFiles("Model"), patterns));
        }

        [Test]
        public void View_DoesNotKnowDomain()
        {
            var patterns = new[]
            {
                Rule(@"\bEvents\s*\.\s*Domain\b", "Events.Domain"),
                Rule(@"\bVFXFinal\s*\.\s*Model\b", "DaVinci.VFXFinal.Model"),
                Rule(@"\bVFXFinal\s*\.\s*Controller\b", "DaVinci.VFXFinal.Controller"),
            };

            // v2-SP: las mismas reglas para los assemblies de presentación del juego (anexo D SP, 2.1).
            List<string> files = SourceFiles("View");
            files.AddRange(SourceFiles("Audio/Runtime"));
            files.AddRange(SourceFiles("Game/UI"));
            files.AddRange(SourceFiles("Settings"));
            AssertNoViolations("View (y Audio/Runtime, Game/UI, Settings) conoce capas que no le corresponden", Scan(files, patterns));
        }

        [Test]
        public void Controller_DoesNotKnowViewOrModel()
        {
            var patterns = new[]
            {
                Rule(@"\bVFXFinal\s*\.\s*View\b", "DaVinci.VFXFinal.View"),
                Rule(@"\bVFXFinal\s*\.\s*Model\b", "DaVinci.VFXFinal.Model"),
                Rule(@"\bUnityEngine\s*\.\s*GameObject\b", "UnityEngine.GameObject"),
                Rule(@"\bGameObject\b", "GameObject"),
                Rule(@"\bMonoBehaviour\b", "MonoBehaviour"),
            };

            AssertNoViolations("Controller conoce capas que no le corresponden", Scan(SourceFiles("Controller"), patterns));
        }

        [Test]
        public void NoGlobalLookups()
        {
            var patterns = new[]
            {
                Rule(@"\bFindObjectOfType\b", "FindObjectOfType"),
                Rule(@"\bFindObjectsOfType\b", "FindObjectsOfType"),
                Rule(@"\bFindObjectsOfTypeAll\b", "FindObjectsOfTypeAll"),
                Rule(@"\bFindFirstObjectByType\b", "FindFirstObjectByType"),
                Rule(@"\bFindAnyObjectByType\b", "FindAnyObjectByType"),
                Rule(@"\bFindObjectsByType\b", "FindObjectsByType"),
                Rule(@"\bGameObject\s*\.\s*Find\w*", "GameObject.Find"),
                Rule(@"\bResources\s*\.\s*Load\w*", "Resources.Load"),
                Rule(@"\bSendMessage(Upwards)?\s*\(", "SendMessage("),
                Rule(@"\bBroadcastMessage\s*\(", "BroadcastMessage("),
            };

            // v2-SP: Integration/SP/ habla con los estáticos del juego; sus reglas son I-1 a I-14 (anexo D SP, 7.1).
            var files = SourceFiles(string.Empty, "IntegrationLegacy/", "Tests/", IntegrationSpFolder);
            AssertNoViolations("Búsquedas globales (prohibidas fuera de IntegrationLegacy/, Integration/SP/ y Tests/)", Scan(files, patterns));
        }

        [Test]
        public void ShaderGlobals_OnlyFromAllowedTypes()
        {
            var patterns = new[] { Rule(@"\bShader\s*\.\s*SetGlobal\w*", "Shader.SetGlobal*") };
            var files = new List<string>();
            foreach (string file in SourceFiles(string.Empty, "Tests/"))
            {
                string relative = Relative(file);
                string name = Path.GetFileName(relative);
                bool allowed = name == "CameraShaderGlobals.cs" || name == "WindGlobalsView.cs"
                    || relative.StartsWith("Rendering/Outline/", StringComparison.Ordinal);
                if (!allowed)
                {
                    files.Add(file);
                }
            }

            AssertNoViolations("Shader.SetGlobal* fuera de CameraShaderGlobals, Rendering/Outline/ y WindGlobalsView",
                Scan(files, patterns));
        }

        [Test]
        public void Views_DoNotInstantiateMaterials()
        {
            var patterns = new[]
            {
                Rule(@"\.material\b", ".material (instancia un material: usar MaterialDriver)"),
                Rule(@"\.materials\b", ".materials (instancia materiales: usar MaterialDriver)"),
                Rule(@"\.sharedMaterial\s*=(?!=)", ".sharedMaterial = (cambia el asset compartido)"),
                Rule(@"\.sharedMaterials\s*=(?!=)", ".sharedMaterials = (cambia el asset compartido)"),
                Rule(@"\bnew\s+(global\s*::\s*)?(UnityEngine\s*\.\s*)?Material\s*\(", "new Material("),
            };

            var files = new List<string>();
            foreach (string file in SourceFiles("View"))
            {
                if (Path.GetFileName(file) != "BloodPoolDecalView.cs")
                {
                    files.Add(file);
                }
            }

            AssertNoViolations("Vistas que instancian materiales (única excepción: BloodPoolDecalView)", Scan(files, patterns));
        }

        [Test]
        public void Views_UseContextClock()
        {
            var patterns = new[]
            {
                Rule(@"\bUnityEngine\s*\.\s*Time\b", "UnityEngine.Time (usar Context.Clock)"),
                Rule(@"(?<![\w.])Time\s*\.\s*\w+", "Time.* (usar Context.Clock)"),
            };

            AssertNoViolations("Vistas de efectos que leen el tiempo de Unity", Scan(SourceFiles("View/Effects"), patterns));
        }

        // ------------------------------------------------------------------ reflexión

        [Test]
        public void NoMutableStatics()
        {
            var violations = new List<string>();
            const BindingFlags Statics = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            foreach (Type type in RuntimeTypes(violations))
            {
                if (IsCompilerGenerated(type))
                {
                    continue;
                }

                foreach (FieldInfo field in type.GetFields(Statics))
                {
                    if (field.IsLiteral || field.IsInitOnly || field.Name.IndexOf('<') >= 0
                        || field.IsDefined(typeof(CompilerGeneratedAttribute), false))
                    {
                        continue;
                    }

                    violations.Add(type.FullName + "." + field.Name + ": campo estático mutable (usar static readonly o const)");
                }

                foreach (PropertyInfo property in type.GetProperties(Statics))
                {
                    if (property.GetSetMethod(true) != null)
                    {
                        violations.Add(type.FullName + "." + property.Name + ": propiedad estática con setter");
                    }
                }

                foreach (EventInfo staticEvent in type.GetEvents(Statics))
                {
                    violations.Add(type.FullName + "." + staticEvent.Name + ": evento estático (estado global mutable)");
                }
            }

            AssertNoViolations("Estado estático mutable en los assemblies de runtime", violations);
        }

        [Test]
        public void NoSingletons()
        {
            var violations = new List<string>();
            const BindingFlags Statics = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            var names = new HashSet<string>(StringComparer.Ordinal) { "Instance", "Current", "Default" };

            foreach (Type type in RuntimeTypes(violations))
            {
                // G2a (Integrador): un valor de enum (p. ej. Settings.OutlinePalette.Default de WP-14) no es un singleton.
                if (IsCompilerGenerated(type) || type.IsEnum)
                {
                    continue;
                }

                foreach (MemberInfo member in type.GetMembers(Statics))
                {
                    if (!names.Contains(member.Name))
                    {
                        continue;
                    }

                    Type returned = null;
                    if (member is FieldInfo field)
                    {
                        returned = field.FieldType;
                    }
                    else if (member is PropertyInfo property)
                    {
                        returned = property.PropertyType;
                    }
                    else if (member is MethodInfo method)
                    {
                        returned = method.ReturnType;
                    }

                    if (returned != null && (returned == type || type.IsAssignableFrom(returned)))
                    {
                        violations.Add(type.FullName + "." + member.Name + ": singleton (miembro estático que devuelve su propio tipo)");
                    }
                }
            }

            AssertNoViolations("Singletons en los assemblies de runtime", violations);
        }

        [Test]
        public void Messages_AreReadonlyStructs()
        {
            var violations = new List<string>();
            foreach (Type type in MessageTypes(violations))
            {
                if (!type.IsValueType)
                {
                    violations.Add(type.FullName + ": implementa IMessage pero no es struct");
                }
                else if (!HasAttribute(type, "System.Runtime.CompilerServices.IsReadOnlyAttribute"))
                {
                    violations.Add(type.FullName + ": es struct pero no readonly struct");
                }
            }

            AssertNoViolations("Mensajes que no son readonly struct", violations);
        }

        [Test]
        public void Messages_HaveConstructorWithAllFieldsInOrder()
        {
            // Anexo B: "Todos los mensajes son readonly struct con constructor que recibe los campos en el orden listado".
            var violations = new List<string>();
            foreach (Type type in MessageTypes(violations))
            {
                if (!type.IsValueType)
                {
                    continue;   // ya lo informa Messages_AreReadonlyStructs
                }

                FieldInfo[] fields = InstanceFieldsInDeclarationOrder(type);
                foreach (FieldInfo field in fields)
                {
                    if (!field.IsPublic || !field.IsInitOnly)
                    {
                        violations.Add(type.FullName + "." + field.Name + ": los campos de un mensaje son public readonly");
                    }
                }

                if (fields.Length == 0)
                {
                    continue;
                }

                bool found = false;
                foreach (ConstructorInfo constructor in type.GetConstructors(BindingFlags.Public | BindingFlags.Instance))
                {
                    ParameterInfo[] parameters = constructor.GetParameters();
                    if (parameters.Length != fields.Length)
                    {
                        continue;
                    }

                    bool same = true;
                    for (int i = 0; i < parameters.Length && same; i++)
                    {
                        same = parameters[i].ParameterType == fields[i].FieldType;
                    }

                    found |= same;
                }

                if (!found)
                {
                    violations.Add(type.FullName + ": falta el constructor público con todos los campos en orden");
                }
            }

            AssertNoViolations("Mensajes sin constructor completo", violations);
        }

        [Test]
        public void Views_InheritCueViewBehaviour()
        {
            var violations = new List<string>();
            foreach (Type type in RuntimeTypes(violations))
            {
                if (type.Namespace == null
                    || !type.Namespace.StartsWith("DaVinci.VFXFinal.View.Effects", StringComparison.Ordinal)
                    || !typeof(MonoBehaviour).IsAssignableFrom(type))
                {
                    continue;
                }

                if (!InheritsFrom(type, "DaVinci.VFXFinal.View.CueViewBehaviour")
                    && !Implements(type, "DaVinci.VFXFinal.View.IPooledView"))
                {
                    violations.Add(type.FullName + ": MonoBehaviour de View.Effects que no hereda de CueViewBehaviour ni implementa IPooledView");
                }
            }

            AssertNoViolations("Vistas de efectos fuera del contrato de View", violations);
        }

        // ------------------------------------------------------------------ rebanadas y seeds

        [Test]
        [Category("Slices")]
        public void EveryEffect_HasFullSlice()
        {
            string[] seeds = SeedFiles();
            if (seeds.Length == 0)
            {
                Assert.Ignore("Todavía no hay seeds en Seeds/*.effect.json (los escribe WP-12).");
            }

            var violations = new List<string>();
            foreach (string seedFile in seeds)
            {
                string relative = Relative(seedFile);
                Dictionary<string, object> seed;
                try
                {
                    seed = MiniJson.Parse(File.ReadAllText(seedFile)) as Dictionary<string, object>;
                }
                catch (FormatException exception)
                {
                    violations.Add(relative + ": JSON inválido: " + exception.Message);
                    continue;
                }

                string code = seed != null && seed.TryGetValue("code", out object c) ? c as string : null;
                string slug = seed != null && seed.TryGetValue("slug", out object s) ? s as string : null;
                if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(slug))
                {
                    violations.Add(relative + ": le faltan code o slug");
                    continue;
                }

                if (IsLogroCode(code))
                {
                    // v2-SP: la semilla de un logro sube de Seeds/Logros/ a Seeds/ cuando su rebanada está completa.
                    violations.AddRange(MissingLogroSliceFiles(code, slug));
                    continue;
                }

                foreach (string required in SliceFiles(code, slug))
                {
                    if (!File.Exists(Path.Combine(Root, required)))
                    {
                        violations.Add(code + " (" + slug + "): falta " + required);
                    }
                }
            }

            AssertNoViolations("Rebanadas incompletas (anexo C, 6.1)", violations);
        }

        [Test]
        public void Seeds_MatchSchema()
        {
            string[] seeds = SeedFiles();
            if (seeds.Length == 0)
            {
                Assert.Ignore("Todavía no hay seeds en Seeds/*.effect.json (los escribe WP-12).");
            }

            string schemaPath = Path.Combine(Root, "Seeds/Shared/effect.schema.json");
            Assert.That(File.Exists(schemaPath), Is.True, "Falta Seeds/Shared/effect.schema.json");

            var violations = new List<string>();
            object schema;
            try
            {
                schema = MiniJson.Parse(File.ReadAllText(schemaPath));
            }
            catch (FormatException exception)
            {
                Assert.Fail("effect.schema.json no es JSON válido: " + exception.Message);
                return;
            }

            var validator = new SchemaValidator(schema);
            var codes = new Dictionary<string, string>(StringComparer.Ordinal);
            var numbers = new Dictionary<long, string>();

            // v2-SP: las de logro pendientes (Seeds/Logros/) se validan con el mismo esquema y comparten códigos y números.
            var allSeeds = new List<string>(seeds);
            allSeeds.AddRange(LogroSeedFiles());

            foreach (string seedFile in allSeeds)
            {
                string relative = Relative(seedFile);
                object document;
                try
                {
                    document = MiniJson.Parse(File.ReadAllText(seedFile));
                }
                catch (FormatException exception)
                {
                    violations.Add(relative + ": JSON inválido: " + exception.Message);
                    continue;
                }

                foreach (string error in validator.Validate(document))
                {
                    violations.Add(relative + ": " + error);
                }

                var seed = document as Dictionary<string, object>;
                if (seed == null)
                {
                    continue;
                }

                string code = seed.TryGetValue("code", out object c) ? c as string : null;
                string slug = seed.TryGetValue("slug", out object s) ? s as string : null;
                if (code != null)
                {
                    if (codes.TryGetValue(code, out string other))
                    {
                        violations.Add(relative + ": código " + code + " repetido (también en " + other + ")");
                    }
                    else
                    {
                        codes.Add(code, relative);
                    }

                    if (slug != null && Path.GetFileName(seedFile) != code + "_" + slug + ".effect.json")
                    {
                        violations.Add(relative + ": el archivo debe llamarse " + code + "_" + slug + ".effect.json");
                    }
                }

                if (seed.TryGetValue("number", out object n) && n is long number)
                {
                    if (numbers.TryGetValue(number, out string other))
                    {
                        violations.Add(relative + ": número " + number + " repetido (también en " + other + ")");
                    }
                    else
                    {
                        numbers.Add(number, relative);
                    }
                }

                if (seed.TryGetValue("description", out object d) && d is string description)
                {
                    int words = WordCount(description);
                    if (words > 10)
                    {
                        violations.Add(relative + ": la descripción tiene " + words + " palabras (máximo 10)");
                    }
                }
            }

            // v2-SP: 29 de Fase 1 en Seeds/ y 10 de logro entre Seeds/ y Seeds/Logros/ (o ninguna, si todavía no existen).
            int logros = 0;
            foreach (string code in codes.Keys)
            {
                if (IsLogroCode(code))
                {
                    logros++;
                }
            }

            int phaseOne = codes.Count - logros;
            if (seeds.Length - CountLogroFiles(seeds) != 29 || phaseOne != 29)
            {
                violations.Add("hay " + (seeds.Length - CountLogroFiles(seeds)) + " seeds de Fase 1 en Seeds/; deben ser 29");
            }

            if (logros != 0 && logros != 10)
            {
                violations.Add("hay " + logros + " seeds de logro (Seeds/ y Seeds/Logros/); deben ser 10");
            }

            if (validator.Unsupported.Count > 0)
            {
                violations.Add("el esquema usa palabras clave que este validador no implementa (pedir a ARQ que las agregue): "
                    + string.Join(", ", SortedCopy(validator.Unsupported)));
            }

            AssertNoViolations("Seeds que no cumplen el esquema", violations);
        }

        // ------------------------------------------------------------------ archivos

        [Test]
        public void NoStrayScripts()
        {
            var violations = new List<string>();
            string root = Path.GetFullPath(RootOrFail());
            foreach (string file in CsFiles(root))
            {
                string relative = Relative(file);
                if (IsTemporary(relative) || relative.StartsWith("IntegrationLegacy/", StringComparison.Ordinal)
                    || relative.StartsWith(IntegrationSpFolder, StringComparison.Ordinal))
                {
                    continue;   // v2-SP: Integration/SP/ va sin asmdef a propósito (IntegrationSP_HasNoAsmdef)
                }

                string directory = Path.GetFullPath(Path.GetDirectoryName(file));
                if (SamePath(directory, root))
                {
                    violations.Add(relative + ": .cs directamente en Assets/E_VFX/Final/ (compila en Assembly-CSharp)");
                    continue;
                }

                if (!HasAsmdefUpTo(directory, root))
                {
                    violations.Add(relative + ": .cs en una carpeta sin asmdef (compila en Assembly-CSharp)");
                }
            }

            AssertNoViolations("Scripts sueltos", violations);
        }

        [Test]
        public void GeneratedFolders_OnlyGenerated()
        {
            var violations = new List<string>();
            foreach (string folder in GeneratedFolders)
            {
                string path = Path.Combine(RootOrFail(), folder);
                if (!Directory.Exists(path))
                {
                    continue;
                }

                foreach (string file in CsFiles(path))
                {
                    string relative = Relative(file);
                    if (relative.StartsWith(AudioRuntimeFolder, StringComparison.Ordinal))
                    {
                        continue;   // v2-SP: assembly Audio (los clips siguen en Audio/)
                    }

                    violations.Add(relative + ": código dentro de una carpeta generada");
                }
            }

            AssertNoViolations("Carpetas generadas con código", violations);
        }

        // ================================================================== ayudas: archivos y texto

        private static string RootOrFail()
        {
            string root = Root;
            if (!Directory.Exists(root))
            {
                Assert.Fail("No existe la carpeta " + root);
            }

            return root;
        }

        private static string Relative(string fullPath)
        {
            string root = Path.GetFullPath(Root).Replace('\\', '/').TrimEnd('/') + "/";
            string path = Path.GetFullPath(fullPath).Replace('\\', '/');
            return path.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? path.Substring(root.Length) : path;
        }

        private static bool IsTemporary(string relative)
        {
            return relative.StartsWith("_Spikes/", StringComparison.OrdinalIgnoreCase);
        }

        private static bool SamePath(string a, string b)
        {
            return string.Equals(a.Replace('\\', '/').TrimEnd('/'), b.Replace('\\', '/').TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
        }

        private static bool HasAsmdefUpTo(string directory, string root)
        {
            string current = directory;
            while (current != null && !SamePath(current, root))
            {
                if (Directory.GetFiles(current, "*.asmdef", SearchOption.TopDirectoryOnly).Length > 0)
                {
                    return true;
                }

                current = Path.GetDirectoryName(current);
            }

            return false;
        }

        /// <summary>Los .cs bajo <paramref name="subfolder"/> (relativo a Final/), sin _Spikes/ ni los prefijos excluidos.</summary>
        private static List<string> SourceFiles(string subfolder, params string[] excludedPrefixes)
        {
            var files = new List<string>();
            string folder = string.IsNullOrEmpty(subfolder) ? RootOrFail() : Path.Combine(RootOrFail(), subfolder);
            if (!Directory.Exists(folder))
            {
                return files;
            }

            foreach (string file in CsFiles(folder))
            {
                string relative = Relative(file);
                if (IsTemporary(relative))
                {
                    continue;
                }

                bool excluded = false;
                foreach (string prefix in excludedPrefixes)
                {
                    excluded |= relative.StartsWith(prefix, StringComparison.Ordinal);
                }

                if (!excluded)
                {
                    files.Add(file);
                }
            }

            files.Sort(StringComparer.Ordinal);
            return files;
        }

        /// <summary>
        /// Los .cs de una carpeta y sus subcarpetas. Se filtra por extensión exacta porque en Windows el patrón "*.cs"
        /// (extensión de tres letras) también trae .csv o .csx.
        /// </summary>
        private static List<string> CsFiles(string folder)
        {
            var files = new List<string>();
            foreach (string file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
            {
                if (string.Equals(Path.GetExtension(file), ".cs", StringComparison.OrdinalIgnoreCase))
                {
                    files.Add(file);
                }
            }

            return files;
        }

        private static string[] SeedFiles()
        {
            string folder = Path.Combine(RootOrFail(), "Seeds");
            if (!Directory.Exists(folder))
            {
                return new string[0];
            }

            string[] files = Directory.GetFiles(folder, "*.effect.json", SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.Ordinal);
            return files;
        }

        /// <summary>Los 10 archivos escribibles de toda rebanada (anexo C, 6.1).</summary>
        private static string[] SliceFiles(string code, string slug)
        {
            return new[]
            {
                "Controller/Effects/" + slug + "/" + slug + "Controller.cs",
                "View/Effects/" + slug + "/" + slug + "View.cs",
                "Config/View/Effects/" + slug + "ViewConfig.cs",
                "Composition/Installers/Effects/" + slug + "Installer.cs",
                "Showcase/Scenarios/" + slug + "Scenario.cs",
                "Editor/GraphBuilders/Effects/" + slug + "Graphs.cs",
                "Editor/AssetBuilders/Effects/" + slug + "Assets.cs",
                "Tests/EditMode/Effects/" + slug + "Tests.cs",
                "Tests/PlayMode/Effects/" + slug + "PlayTests.cs",
                "Docs/Effects/" + code + "_" + slug + ".md",
            };
        }

        private static TextRule Rule(string pattern, string description)
        {
            return new TextRule(new Regex(pattern, RegexOptions.CultureInvariant), description);
        }

        private static List<string> Scan(List<string> files, TextRule[] rules)
        {
            var violations = new List<string>();
            var found = new List<KeyValuePair<int, string>>();
            foreach (string file in files)
            {
                string code = CodeOnly(File.ReadAllText(file));
                string relative = Relative(file);
                found.Clear();
                foreach (TextRule rule in rules)
                {
                    foreach (Match match in rule.Pattern.Matches(code))
                    {
                        found.Add(new KeyValuePair<int, string>(LineOf(code, match.Index), rule.Description));
                    }
                }

                found.Sort((a, b) => a.Key.CompareTo(b.Key));   // por línea dentro de cada archivo
                foreach (KeyValuePair<int, string> item in found)
                {
                    violations.Add(relative + ":" + item.Key + ": " + item.Value);
                }
            }

            return violations;
        }

        private static int LineOf(string text, int index)
        {
            int line = 1;
            for (int i = 0; i < index && i < text.Length; i++)
            {
                if (text[i] == '\n')
                {
                    line++;
                }
            }

            return line;
        }

        private static void AssertNoViolations(string title, List<string> violations)
        {
            if (violations.Count > 0)
            {
                Assert.Fail(title + " (" + violations.Count + "):\n  " + string.Join("\n  ", violations));
            }
        }

        private static List<string> SortedCopy(IEnumerable<string> items)
        {
            var list = new List<string>(items);
            list.Sort(StringComparer.Ordinal);
            return list;
        }

        private static string[] Concat(string[] first, params string[] rest)
        {
            var all = new string[first.Length + rest.Length];
            first.CopyTo(all, 0);
            rest.CopyTo(all, first.Length);
            return all;
        }

        private static int WordCount(string text)
        {
            // Misma cuenta que el validador del catálogo, si FichaText ya existe; si no, palabras separadas por blancos.
            Type fichaText = FindRuntimeType(AsmCatalog, "DaVinci.VFXFinal.Catalog.FichaText");
            MethodInfo method = fichaText?.GetMethod("WordCount", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string) }, null);
            if (method != null && method.ReturnType == typeof(int))
            {
                return (int)method.Invoke(null, new object[] { text });
            }

            int words = 0;
            bool inWord = false;
            foreach (char ch in text)
            {
                bool blank = char.IsWhiteSpace(ch);
                if (!blank && !inWord)
                {
                    words++;
                }

                inWord = !blank;
            }

            return words;
        }

        /// <summary>
        /// Devuelve el código con los comentarios y el contenido de los literales reemplazados por espacios (se
        /// conservan los saltos de línea y las posiciones). El código de los huecos <c>{...}</c> de las cadenas
        /// interpoladas se conserva: también se revisa.
        /// </summary>
        internal static string CodeOnly(string source)
        {
            var output = source.ToCharArray();
            int index = 0;
            ScanCode(source, ref index, output, false);
            return new string(output);
        }

        private static void ScanCode(string s, ref int i, char[] o, bool insideHole)
        {
            int depth = 0;
            while (i < s.Length)
            {
                char c = s[i];
                char next = i + 1 < s.Length ? s[i + 1] : '\0';

                if (c == '/' && next == '/')
                {
                    while (i < s.Length && s[i] != '\n')
                    {
                        Blank(o, i++);
                    }

                    continue;
                }

                if (c == '/' && next == '*')
                {
                    Blank(o, i++);
                    Blank(o, i++);
                    while (i < s.Length && !(s[i] == '*' && i + 1 < s.Length && s[i + 1] == '/'))
                    {
                        Blank(o, i++);
                    }

                    if (i < s.Length)
                    {
                        Blank(o, i++);
                        Blank(o, i++);
                    }

                    continue;
                }

                if (c == '\'')
                {
                    i++;   // la comilla queda
                    while (i < s.Length && s[i] != '\'' && s[i] != '\n')
                    {
                        if (s[i] == '\\' && i + 1 < s.Length)
                        {
                            Blank(o, i++);
                        }

                        Blank(o, i++);
                    }

                    if (i < s.Length && s[i] == '\'')
                    {
                        i++;
                    }

                    continue;
                }

                if (c == '"' || ((c == '@' || c == '$') && (next == '"' || next == '@' || next == '$')))
                {
                    bool verbatim = false;
                    bool interpolated = false;
                    int j = i;
                    while (j < s.Length && (s[j] == '@' || s[j] == '$'))
                    {
                        verbatim |= s[j] == '@';
                        interpolated |= s[j] == '$';
                        j++;
                    }

                    if (j < s.Length && s[j] == '"')
                    {
                        i = j + 1;   // prefijo y comilla de apertura quedan
                        ScanString(s, ref i, o, verbatim, interpolated);
                        continue;
                    }
                }

                if (insideHole)
                {
                    if (c == '{')
                    {
                        depth++;
                    }
                    else if (c == '}')
                    {
                        if (depth == 0)
                        {
                            return;   // cierra el hueco: lo consume ScanString
                        }

                        depth--;
                    }
                }

                i++;
            }
        }

        private static void ScanString(string s, ref int i, char[] o, bool verbatim, bool interpolated)
        {
            while (i < s.Length)
            {
                char c = s[i];
                char next = i + 1 < s.Length ? s[i + 1] : '\0';

                if (verbatim && c == '"')
                {
                    if (next == '"')
                    {
                        Blank(o, i++);
                        Blank(o, i++);
                        continue;
                    }

                    i++;   // cierre
                    return;
                }

                if (!verbatim)
                {
                    if (c == '\\' && i + 1 < s.Length)
                    {
                        Blank(o, i++);
                        Blank(o, i++);
                        continue;
                    }

                    if (c == '"')
                    {
                        i++;   // cierre
                        return;
                    }

                    if (c == '\n')
                    {
                        return;   // cadena sin cerrar: se corta en el fin de línea
                    }
                }

                if (interpolated && c == '{')
                {
                    if (next == '{')
                    {
                        Blank(o, i++);
                        Blank(o, i++);
                        continue;
                    }

                    Blank(o, i++);
                    ScanCode(s, ref i, o, true);   // el hueco es código
                    if (i < s.Length)
                    {
                        Blank(o, i++);   // la llave que lo cierra
                    }

                    continue;
                }

                if (interpolated && c == '}' && next == '}')
                {
                    Blank(o, i++);
                    Blank(o, i++);
                    continue;
                }

                Blank(o, i++);
            }
        }

        private static void Blank(char[] output, int index)
        {
            if (output[index] != '\n' && output[index] != '\r')
            {
                output[index] = ' ';
            }
        }

        // ================================================================== ayudas: reflexión

        private static List<Assembly> LoadRuntimeAssemblies()
        {
            var found = new List<Assembly>();
            Assembly[] loaded = AppDomain.CurrentDomain.GetAssemblies();
            foreach (string name in AllRuntimeAssemblies)
            {
                Assembly assembly = null;
                foreach (Assembly candidate in loaded)
                {
                    if (candidate.GetName().Name == name)
                    {
                        assembly = candidate;
                        break;
                    }
                }

                if (assembly == null)
                {
                    try
                    {
                        assembly = Assembly.Load(new AssemblyName(name));
                    }
                    catch (Exception)
                    {
                        assembly = null;   // todavía no existe: se saltea
                    }
                }

                if (assembly != null)
                {
                    found.Add(assembly);
                }
            }

            if (found.Count == 0)
            {
                Assert.Ignore("No hay ningún assembly de runtime DaVinci.VFXFinal.* cargado todavía.");
            }

            return found;
        }

        private static List<Type> RuntimeTypes(List<string> violations)
        {
            var types = new List<Type>();
            foreach (Assembly assembly in LoadRuntimeAssemblies())
            {
                try
                {
                    types.AddRange(assembly.GetTypes());
                }
                catch (ReflectionTypeLoadException exception)
                {
                    foreach (Type type in exception.Types)
                    {
                        if (type != null)
                        {
                            types.Add(type);
                        }
                    }

                    violations.Add(assembly.GetName().Name + ": hay tipos que no se pudieron cargar ("
                        + exception.LoaderExceptions.Length + ")");
                }
            }

            return types;
        }

        private static List<Type> MessageTypes(List<string> violations)
        {
            var messages = new List<Type>();
            foreach (Type type in RuntimeTypes(violations))
            {
                if (!type.IsInterface && typeof(IMessage).IsAssignableFrom(type))
                {
                    messages.Add(type);
                }
            }

            return messages;
        }

        private static Type FindRuntimeType(string assemblyName, string fullName)
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.GetName().Name == assemblyName)
                {
                    return assembly.GetType(fullName, false);
                }
            }

            return null;
        }

        private static bool IsCompilerGenerated(Type type)
        {
            for (Type current = type; current != null; current = current.DeclaringType)
            {
                if (current.Name.IndexOf('<') >= 0 || current.IsDefined(typeof(CompilerGeneratedAttribute), false))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasAttribute(Type type, string attributeFullName)
        {
            foreach (CustomAttributeData attribute in type.GetCustomAttributesData())
            {
                if (attribute.AttributeType.FullName == attributeFullName)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool InheritsFrom(Type type, string baseFullName)
        {
            for (Type current = type.BaseType; current != null; current = current.BaseType)
            {
                if (current.FullName == baseFullName)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Implements(Type type, string interfaceFullName)
        {
            foreach (Type implemented in type.GetInterfaces())
            {
                if (implemented.FullName == interfaceFullName)
                {
                    return true;
                }
            }

            return false;
        }

        private static FieldInfo[] InstanceFieldsInDeclarationOrder(Type type)
        {
            FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            Array.Sort(fields, (a, b) => a.MetadataToken.CompareTo(b.MetadataToken));
            return fields;
        }

        // ================================================================== tipos de apoyo

        private readonly struct TextRule
        {
            public readonly Regex Pattern;
            public readonly string Description;

            public TextRule(Regex pattern, string description)
            {
                Pattern = pattern;
                Description = description;
            }
        }

        /// <summary>
        /// Forma del JSON de un .asmdef para <see cref="JsonUtility"/>, que asigna los campos por reflexión. Los
        /// inicializadores son el valor de Unity cuando la clave falta (y evitan el aviso CS0649).
        /// </summary>
        [Serializable]
        private sealed class AsmdefFile
        {
            public string name = string.Empty;
            public string rootNamespace = string.Empty;
            public string[] references = new string[0];
            public string[] includePlatforms = new string[0];
            public string[] excludePlatforms = new string[0];
            public bool allowUnsafeCode = false;
            public bool overrideReferences = false;
            public string[] precompiledReferences = new string[0];
            public bool autoReferenced = true;
            public string[] defineConstraints = new string[0];
            public AsmdefVersionDefine[] versionDefines = new AsmdefVersionDefine[0];
            public bool noEngineReferences = false;
        }

        [Serializable]
        private sealed class AsmdefVersionDefine
        {
            public string name = string.Empty;
            public string expression = string.Empty;
            public string define = string.Empty;
        }

        private sealed class AsmdefExpectation
        {
            private AsmdefExpectation(string path, string name, string rootNamespace, string[] references)
            {
                Path = path;
                Name = name;
                RootNamespace = rootNamespace;
                References = references;
                IncludePlatforms = new string[0];
                PrecompiledReferences = new string[0];
                DefineConstraints = new string[0];
                AutoReferenced = true;
            }

            public string Path { get; }

            private string Name { get; }

            private string RootNamespace { get; }

            private string[] References { get; }

            private string[] IncludePlatforms { get; set; }

            private string[] PrecompiledReferences { get; set; }

            private string[] DefineConstraints { get; set; }

            private bool OverrideReferences { get; set; }

            private bool AutoReferenced { get; set; }

            private bool NoEngineReferences { get; set; }

            public static AsmdefExpectation Runtime(string path, string name, bool noEngineReferences, params string[] references)
            {
                return new AsmdefExpectation(path, name, name, references) { NoEngineReferences = noEngineReferences };
            }

            public static AsmdefExpectation Editor(string path, string name, string rootNamespace, string[] references)
            {
                return new AsmdefExpectation(path, name, rootNamespace, references) { IncludePlatforms = new[] { "Editor" } };
            }

            public static AsmdefExpectation Tests(string path, string name, bool editorOnly, string[] references)
            {
                return new AsmdefExpectation(path, name, name, references)
                {
                    IncludePlatforms = editorOnly ? new[] { "Editor" } : new string[0],
                    PrecompiledReferences = new[] { "nunit.framework.dll" },
                    DefineConstraints = new[] { "UNITY_INCLUDE_TESTS" },
                    OverrideReferences = true,
                    AutoReferenced = false,
                };
            }

            public void Compare(AsmdefFile actual, List<string> violations)
            {
                string at = Path + ": ";
                if (actual.name != Name)
                {
                    violations.Add(at + "name es '" + actual.name + "', se esperaba '" + Name + "'");
                }

                if (actual.rootNamespace != RootNamespace)
                {
                    violations.Add(at + "rootNamespace es '" + actual.rootNamespace + "', se esperaba '" + RootNamespace + "'");
                }

                CompareSet(at + "references", actual.references, References, violations);
                CompareSet(at + "includePlatforms", actual.includePlatforms, IncludePlatforms, violations);
                CompareSet(at + "excludePlatforms", actual.excludePlatforms, new string[0], violations);
                CompareSet(at + "precompiledReferences", actual.precompiledReferences, PrecompiledReferences, violations);
                CompareSet(at + "defineConstraints", actual.defineConstraints, DefineConstraints, violations);
                CompareFlag(at + "overrideReferences", actual.overrideReferences, OverrideReferences, violations);
                CompareFlag(at + "autoReferenced", actual.autoReferenced, AutoReferenced, violations);
                CompareFlag(at + "noEngineReferences", actual.noEngineReferences, NoEngineReferences, violations);
                CompareFlag(at + "allowUnsafeCode", actual.allowUnsafeCode, false, violations);
                if (actual.versionDefines != null && actual.versionDefines.Length > 0)
                {
                    violations.Add(at + "versionDefines debe estar vacío");
                }
            }

            private static void CompareSet(string what, string[] actual, string[] expected, List<string> violations)
            {
                var actualSet = new HashSet<string>(StringComparer.Ordinal);
                foreach (string item in actual ?? new string[0])
                {
                    if (!actualSet.Add(item))
                    {
                        violations.Add(what + ": '" + item + "' repetido");
                    }
                }

                var expectedSet = new HashSet<string>(expected, StringComparer.Ordinal);
                foreach (string item in expectedSet)
                {
                    if (!actualSet.Contains(item))
                    {
                        violations.Add(what + ": falta '" + item + "'");
                    }
                }

                foreach (string item in actualSet)
                {
                    if (!expectedSet.Contains(item))
                    {
                        violations.Add(what + ": sobra '" + item + "'");
                    }
                }
            }

            private static void CompareFlag(string what, bool actual, bool expected, List<string> violations)
            {
                if (actual != expected)
                {
                    violations.Add(what + " es " + (actual ? "true" : "false") + ", se esperaba " + (expected ? "true" : "false"));
                }
            }
        }

        /// <summary>
        /// Lector de JSON mínimo: objetos (Dictionary), arreglos (List), textos, enteros (long), reales (double),
        /// booleanos y null. Lanza <see cref="FormatException"/> con la posición del error.
        /// </summary>
        private static class MiniJson
        {
            public static object Parse(string text)
            {
                int i = 0;
                object value = ParseValue(text, ref i);
                SkipBlanks(text, ref i);
                if (i != text.Length)
                {
                    throw Error(i, "texto de sobra después del valor");
                }

                return value;
            }

            private static object ParseValue(string s, ref int i)
            {
                SkipBlanks(s, ref i);
                if (i >= s.Length)
                {
                    throw Error(i, "se esperaba un valor");
                }

                char c = s[i];
                if (c == '{')
                {
                    return ParseObject(s, ref i);
                }

                if (c == '[')
                {
                    return ParseArray(s, ref i);
                }

                if (c == '"')
                {
                    return ParseString(s, ref i);
                }

                if (c == '-' || (c >= '0' && c <= '9'))
                {
                    return ParseNumber(s, ref i);
                }

                if (Literal(s, ref i, "true"))
                {
                    return true;
                }

                if (Literal(s, ref i, "false"))
                {
                    return false;
                }

                if (Literal(s, ref i, "null"))
                {
                    return null;
                }

                throw Error(i, "carácter inesperado '" + c + "'");
            }

            private static Dictionary<string, object> ParseObject(string s, ref int i)
            {
                var result = new Dictionary<string, object>(StringComparer.Ordinal);
                i++;
                SkipBlanks(s, ref i);
                if (i < s.Length && s[i] == '}')
                {
                    i++;
                    return result;
                }

                while (true)
                {
                    SkipBlanks(s, ref i);
                    if (i >= s.Length || s[i] != '"')
                    {
                        throw Error(i, "se esperaba el nombre de una propiedad");
                    }

                    string key = ParseString(s, ref i);
                    SkipBlanks(s, ref i);
                    if (i >= s.Length || s[i] != ':')
                    {
                        throw Error(i, "se esperaba ':'");
                    }

                    i++;
                    object value = ParseValue(s, ref i);
                    if (result.ContainsKey(key))
                    {
                        throw Error(i, "propiedad repetida '" + key + "'");
                    }

                    result.Add(key, value);
                    SkipBlanks(s, ref i);
                    if (i < s.Length && s[i] == ',')
                    {
                        i++;
                        continue;
                    }

                    if (i < s.Length && s[i] == '}')
                    {
                        i++;
                        return result;
                    }

                    throw Error(i, "se esperaba ',' o '}'");
                }
            }

            private static List<object> ParseArray(string s, ref int i)
            {
                var result = new List<object>();
                i++;
                SkipBlanks(s, ref i);
                if (i < s.Length && s[i] == ']')
                {
                    i++;
                    return result;
                }

                while (true)
                {
                    result.Add(ParseValue(s, ref i));
                    SkipBlanks(s, ref i);
                    if (i < s.Length && s[i] == ',')
                    {
                        i++;
                        continue;
                    }

                    if (i < s.Length && s[i] == ']')
                    {
                        i++;
                        return result;
                    }

                    throw Error(i, "se esperaba ',' o ']'");
                }
            }

            private static string ParseString(string s, ref int i)
            {
                var builder = new StringBuilder();
                i++;
                while (i < s.Length)
                {
                    char c = s[i++];
                    if (c == '"')
                    {
                        return builder.ToString();
                    }

                    if (c != '\\')
                    {
                        builder.Append(c);
                        continue;
                    }

                    if (i >= s.Length)
                    {
                        break;
                    }

                    char e = s[i++];
                    switch (e)
                    {
                        case '"': builder.Append('"'); break;
                        case '\\': builder.Append('\\'); break;
                        case '/': builder.Append('/'); break;
                        case 'b': builder.Append('\b'); break;
                        case 'f': builder.Append('\f'); break;
                        case 'n': builder.Append('\n'); break;
                        case 'r': builder.Append('\r'); break;
                        case 't': builder.Append('\t'); break;
                        case 'u':
                            if (i + 4 > s.Length)
                            {
                                throw Error(i, "escape \\u incompleto");
                            }

                            builder.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                            i += 4;
                            break;
                        default:
                            throw Error(i, "escape inválido \\" + e);
                    }
                }

                throw Error(i, "texto sin cerrar");
            }

            private static object ParseNumber(string s, ref int i)
            {
                int start = i;
                bool real = false;
                if (s[i] == '-')
                {
                    i++;
                }

                while (i < s.Length)
                {
                    char c = s[i];
                    if (c >= '0' && c <= '9')
                    {
                        i++;
                    }
                    else if (c == '.' || c == 'e' || c == 'E' || c == '+' || c == '-')
                    {
                        real = true;
                        i++;
                    }
                    else
                    {
                        break;
                    }
                }

                string literal = s.Substring(start, i - start);
                if (!real && long.TryParse(literal, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long integer))
                {
                    return integer;
                }

                if (double.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                {
                    return number;
                }

                throw Error(start, "número inválido '" + literal + "'");
            }

            private static bool Literal(string s, ref int i, string word)
            {
                if (string.CompareOrdinal(s, i, word, 0, word.Length) != 0)
                {
                    return false;
                }

                i += word.Length;
                return true;
            }

            private static void SkipBlanks(string s, ref int i)
            {
                while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\n' || s[i] == '\r' || s[i] == '﻿'))
                {
                    i++;
                }
            }

            private static FormatException Error(int position, string message)
            {
                return new FormatException(message + " (carácter " + position + ")");
            }
        }

        /// <summary>
        /// Validador de JSON Schema (draft-07, con las palabras clave de validación usuales). Las anotaciones
        /// (title, description, format...) se ignoran; cualquier otra palabra clave desconocida se anota en
        /// <see cref="Unsupported"/> para que el test lo informe en lugar de validar a medias en silencio.
        /// </summary>
        private sealed class SchemaValidator
        {
            private static readonly HashSet<string> Annotations = new HashSet<string>(StringComparer.Ordinal)
            {
                "$schema", "$id", "id", "title", "description", "default", "examples", "$comment", "format",
                "readOnly", "writeOnly", "deprecated", "contentMediaType", "contentEncoding", "definitions", "$defs",
            };

            private static readonly HashSet<string> Keywords = new HashSet<string>(StringComparer.Ordinal)
            {
                "type", "enum", "const", "required", "properties", "additionalProperties", "patternProperties",
                "propertyNames", "minProperties", "maxProperties", "dependencies", "dependentRequired", "items",
                "additionalItems", "minItems", "maxItems", "uniqueItems", "contains", "minimum", "maximum",
                "exclusiveMinimum", "exclusiveMaximum", "multipleOf", "minLength", "maxLength", "pattern", "allOf",
                "anyOf", "oneOf", "not", "$ref", "if", "then", "else",
            };

            private readonly object _root;

            public SchemaValidator(object root)
            {
                _root = root;
            }

            public HashSet<string> Unsupported { get; } = new HashSet<string>(StringComparer.Ordinal);

            public List<string> Validate(object instance)
            {
                var errors = new List<string>();
                Check(instance, _root, "$", errors, 0);
                return errors;
            }

            private void Check(object value, object schemaNode, string path, List<string> errors, int depth)
            {
                if (depth > 64)
                {
                    errors.Add(path + ": el esquema se anida demasiado (¿$ref circular?)");
                    return;
                }

                if (schemaNode is bool allowed)
                {
                    if (!allowed)
                    {
                        errors.Add(path + ": el esquema no admite un valor acá");
                    }

                    return;
                }

                var schema = schemaNode as Dictionary<string, object>;
                if (schema == null)
                {
                    errors.Add(path + ": nodo de esquema inválido");
                    return;
                }

                foreach (string key in schema.Keys)
                {
                    if (!Keywords.Contains(key) && !Annotations.Contains(key))
                    {
                        Unsupported.Add(key);
                    }
                }

                if (schema.TryGetValue("$ref", out object reference))
                {
                    object target = Resolve(reference as string);
                    if (target == null)
                    {
                        errors.Add(path + ": $ref sin resolver '" + reference + "'");
                    }
                    else
                    {
                        Check(value, target, path, errors, depth + 1);
                    }
                }

                CheckType(value, schema, path, errors);
                CheckEnumAndConst(value, schema, path, errors);
                CheckObject(value, schema, path, errors, depth);
                CheckArray(value, schema, path, errors, depth);
                CheckNumber(value, schema, path, errors);
                CheckString(value, schema, path, errors);
                CheckCombinators(value, schema, path, errors, depth);
            }

            private static void CheckType(object value, Dictionary<string, object> schema, string path, List<string> errors)
            {
                if (!schema.TryGetValue("type", out object type))
                {
                    return;
                }

                var names = new List<string>();
                if (type is string single)
                {
                    names.Add(single);
                }
                else if (type is List<object> many)
                {
                    foreach (object item in many)
                    {
                        names.Add(item as string);
                    }
                }

                foreach (string name in names)
                {
                    if (IsType(value, name))
                    {
                        return;
                    }
                }

                errors.Add(path + ": se esperaba " + string.Join(" o ", names) + " y hay " + Describe(value));
            }

            private static void CheckEnumAndConst(object value, Dictionary<string, object> schema, string path, List<string> errors)
            {
                if (schema.TryGetValue("enum", out object options) && options is List<object> list)
                {
                    bool found = false;
                    foreach (object option in list)
                    {
                        found |= JsonEquals(value, option);
                    }

                    if (!found)
                    {
                        errors.Add(path + ": " + Describe(value) + " no está entre los valores permitidos");
                    }
                }

                if (schema.TryGetValue("const", out object constant) && !JsonEquals(value, constant))
                {
                    errors.Add(path + ": debe valer " + Describe(constant));
                }
            }

            private void CheckObject(object value, Dictionary<string, object> schema, string path, List<string> errors, int depth)
            {
                if (!(value is Dictionary<string, object> instance))
                {
                    return;
                }

                if (schema.TryGetValue("required", out object required) && required is List<object> requiredList)
                {
                    foreach (object name in requiredList)
                    {
                        if (name is string key && !instance.ContainsKey(key))
                        {
                            errors.Add(path + ": falta la propiedad obligatoria '" + key + "'");
                        }
                    }
                }

                CheckCount(instance.Count, schema, "minProperties", "maxProperties", path, "propiedades", errors);

                var properties = schema.TryGetValue("properties", out object p) ? p as Dictionary<string, object> : null;
                var patterns = schema.TryGetValue("patternProperties", out object pp) ? pp as Dictionary<string, object> : null;
                schema.TryGetValue("additionalProperties", out object additional);

                foreach (KeyValuePair<string, object> entry in instance)
                {
                    string childPath = path + "." + entry.Key;
                    bool matched = false;
                    if (properties != null && properties.TryGetValue(entry.Key, out object propertySchema))
                    {
                        matched = true;
                        Check(entry.Value, propertySchema, childPath, errors, depth + 1);
                    }

                    if (patterns != null)
                    {
                        foreach (KeyValuePair<string, object> pattern in patterns)
                        {
                            if (Regex.IsMatch(entry.Key, pattern.Key))
                            {
                                matched = true;
                                Check(entry.Value, pattern.Value, childPath, errors, depth + 1);
                            }
                        }
                    }

                    if (!matched && additional != null)
                    {
                        if (additional is bool allowAdditional)
                        {
                            if (!allowAdditional)
                            {
                                errors.Add(path + ": propiedad no prevista '" + entry.Key + "'");
                            }
                        }
                        else
                        {
                            Check(entry.Value, additional, childPath, errors, depth + 1);
                        }
                    }

                    if (schema.TryGetValue("propertyNames", out object propertyNames))
                    {
                        Check(entry.Key, propertyNames, path + "[nombre '" + entry.Key + "']", errors, depth + 1);
                    }
                }

                CheckDependencies(instance, schema, "dependencies", path, errors, depth);
                CheckDependencies(instance, schema, "dependentRequired", path, errors, depth);
            }

            private void CheckDependencies(Dictionary<string, object> instance, Dictionary<string, object> schema, string keyword,
                string path, List<string> errors, int depth)
            {
                if (!schema.TryGetValue(keyword, out object node) || !(node is Dictionary<string, object> dependencies))
                {
                    return;
                }

                foreach (KeyValuePair<string, object> dependency in dependencies)
                {
                    if (!instance.ContainsKey(dependency.Key))
                    {
                        continue;
                    }

                    if (dependency.Value is List<object> names)
                    {
                        foreach (object name in names)
                        {
                            if (name is string key && !instance.ContainsKey(key))
                            {
                                errors.Add(path + ": '" + dependency.Key + "' exige también '" + key + "'");
                            }
                        }
                    }
                    else
                    {
                        Check(instance, dependency.Value, path, errors, depth + 1);
                    }
                }
            }

            private void CheckArray(object value, Dictionary<string, object> schema, string path, List<string> errors, int depth)
            {
                if (!(value is List<object> items))
                {
                    return;
                }

                CheckCount(items.Count, schema, "minItems", "maxItems", path, "elementos", errors);

                if (schema.TryGetValue("items", out object itemSchema))
                {
                    if (itemSchema is List<object> tuple)
                    {
                        for (int i = 0; i < items.Count; i++)
                        {
                            if (i < tuple.Count)
                            {
                                Check(items[i], tuple[i], path + "[" + i + "]", errors, depth + 1);
                            }
                            else if (schema.TryGetValue("additionalItems", out object extra))
                            {
                                Check(items[i], extra, path + "[" + i + "]", errors, depth + 1);
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < items.Count; i++)
                        {
                            Check(items[i], itemSchema, path + "[" + i + "]", errors, depth + 1);
                        }
                    }
                }

                if (schema.TryGetValue("uniqueItems", out object unique) && unique is bool mustBeUnique && mustBeUnique)
                {
                    for (int i = 0; i < items.Count; i++)
                    {
                        for (int j = i + 1; j < items.Count; j++)
                        {
                            if (JsonEquals(items[i], items[j]))
                            {
                                errors.Add(path + ": elementos repetidos en " + i + " y " + j);
                            }
                        }
                    }
                }

                if (schema.TryGetValue("contains", out object contains))
                {
                    bool any = false;
                    foreach (object item in items)
                    {
                        any |= Passes(item, contains, depth);
                    }

                    if (!any)
                    {
                        errors.Add(path + ": ningún elemento cumple 'contains'");
                    }
                }
            }

            private static void CheckNumber(object value, Dictionary<string, object> schema, string path, List<string> errors)
            {
                if (!(value is long) && !(value is double))
                {
                    return;
                }

                double number = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                bool exclusiveMinFlag = schema.TryGetValue("exclusiveMinimum", out object exMin) && exMin is bool emf && emf;
                bool exclusiveMaxFlag = schema.TryGetValue("exclusiveMaximum", out object exMax) && exMax is bool exf && exf;

                if (TryNumber(schema, "minimum", out double minimum)
                    && (exclusiveMinFlag ? number <= minimum : number < minimum))
                {
                    errors.Add(path + ": " + Describe(value) + " es menor que el mínimo " + minimum.ToString(CultureInfo.InvariantCulture));
                }

                if (TryNumber(schema, "maximum", out double maximum)
                    && (exclusiveMaxFlag ? number >= maximum : number > maximum))
                {
                    errors.Add(path + ": " + Describe(value) + " es mayor que el máximo " + maximum.ToString(CultureInfo.InvariantCulture));
                }

                if (TryNumber(schema, "exclusiveMinimum", out double exclusiveMinimum) && number <= exclusiveMinimum)
                {
                    errors.Add(path + ": " + Describe(value) + " debe ser mayor que " + exclusiveMinimum.ToString(CultureInfo.InvariantCulture));
                }

                if (TryNumber(schema, "exclusiveMaximum", out double exclusiveMaximum) && number >= exclusiveMaximum)
                {
                    errors.Add(path + ": " + Describe(value) + " debe ser menor que " + exclusiveMaximum.ToString(CultureInfo.InvariantCulture));
                }

                if (TryNumber(schema, "multipleOf", out double multiple) && multiple > 0)
                {
                    double quotient = number / multiple;
                    if (Math.Abs(quotient - Math.Round(quotient)) > 1e-9)
                    {
                        errors.Add(path + ": " + Describe(value) + " no es múltiplo de " + multiple.ToString(CultureInfo.InvariantCulture));
                    }
                }
            }

            private static void CheckString(object value, Dictionary<string, object> schema, string path, List<string> errors)
            {
                if (!(value is string text))
                {
                    return;
                }

                CheckCount(text.Length, schema, "minLength", "maxLength", path, "caracteres", errors);

                if (schema.TryGetValue("pattern", out object pattern) && pattern is string regex && !Regex.IsMatch(text, regex))
                {
                    errors.Add(path + ": '" + text + "' no cumple el patrón " + regex);
                }
            }

            private void CheckCombinators(object value, Dictionary<string, object> schema, string path, List<string> errors, int depth)
            {
                if (schema.TryGetValue("allOf", out object allOf) && allOf is List<object> all)
                {
                    foreach (object sub in all)
                    {
                        Check(value, sub, path, errors, depth + 1);
                    }
                }

                if (schema.TryGetValue("anyOf", out object anyOf) && anyOf is List<object> any)
                {
                    bool passed = false;
                    foreach (object sub in any)
                    {
                        passed |= Passes(value, sub, depth);
                    }

                    if (!passed)
                    {
                        errors.Add(path + ": no cumple ninguna opción de anyOf");
                    }
                }

                if (schema.TryGetValue("oneOf", out object oneOf) && oneOf is List<object> one)
                {
                    int passed = 0;
                    foreach (object sub in one)
                    {
                        passed += Passes(value, sub, depth) ? 1 : 0;
                    }

                    if (passed != 1)
                    {
                        errors.Add(path + ": debe cumplir exactamente una opción de oneOf (cumple " + passed + ")");
                    }
                }

                if (schema.TryGetValue("not", out object not) && Passes(value, not, depth))
                {
                    errors.Add(path + ": cumple un esquema prohibido por 'not'");
                }

                if (schema.TryGetValue("if", out object condition))
                {
                    object branch = null;
                    if (Passes(value, condition, depth))
                    {
                        schema.TryGetValue("then", out branch);
                    }
                    else
                    {
                        schema.TryGetValue("else", out branch);
                    }

                    if (branch != null)
                    {
                        Check(value, branch, path, errors, depth + 1);
                    }
                }
            }

            private bool Passes(object value, object schemaNode, int depth)
            {
                var scratch = new List<string>();
                Check(value, schemaNode, "$", scratch, depth + 1);
                return scratch.Count == 0;
            }

            private object Resolve(string reference)
            {
                if (reference == null || !reference.StartsWith("#", StringComparison.Ordinal))
                {
                    return null;   // sólo referencias locales
                }

                object node = _root;
                foreach (string rawPart in reference.Substring(1).Split('/'))
                {
                    if (rawPart.Length == 0)
                    {
                        continue;
                    }

                    string part = rawPart.Replace("~1", "/").Replace("~0", "~");
                    if (node is Dictionary<string, object> map && map.TryGetValue(part, out object child))
                    {
                        node = child;
                    }
                    else if (node is List<object> list && int.TryParse(part, out int index) && index >= 0 && index < list.Count)
                    {
                        node = list[index];
                    }
                    else
                    {
                        return null;
                    }
                }

                return node;
            }

            private static void CheckCount(int count, Dictionary<string, object> schema, string minKey, string maxKey, string path,
                string unit, List<string> errors)
            {
                if (TryNumber(schema, minKey, out double min) && count < min)
                {
                    errors.Add(path + ": tiene " + count + " " + unit + ", el mínimo es " + min.ToString(CultureInfo.InvariantCulture));
                }

                if (TryNumber(schema, maxKey, out double max) && count > max)
                {
                    errors.Add(path + ": tiene " + count + " " + unit + ", el máximo es " + max.ToString(CultureInfo.InvariantCulture));
                }
            }

            private static bool TryNumber(Dictionary<string, object> schema, string key, out double number)
            {
                number = 0;
                if (!schema.TryGetValue(key, out object raw) || !(raw is long || raw is double))
                {
                    return false;
                }

                number = Convert.ToDouble(raw, CultureInfo.InvariantCulture);
                return true;
            }

            private static bool IsType(object value, string name)
            {
                switch (name)
                {
                    case "object": return value is Dictionary<string, object>;
                    case "array": return value is List<object>;
                    case "string": return value is string;
                    case "boolean": return value is bool;
                    case "null": return value == null;
                    case "integer": return value is long || (value is double d && Math.Floor(d) == d && !double.IsInfinity(d));
                    case "number": return value is long || value is double;
                    default: return false;
                }
            }

            private static bool JsonEquals(object a, object b)
            {
                if (a == null || b == null)
                {
                    return a == null && b == null;
                }

                if ((a is long || a is double) && (b is long || b is double))
                {
                    return Convert.ToDouble(a, CultureInfo.InvariantCulture) == Convert.ToDouble(b, CultureInfo.InvariantCulture);
                }

                if (a is List<object> listA && b is List<object> listB)
                {
                    if (listA.Count != listB.Count)
                    {
                        return false;
                    }

                    for (int i = 0; i < listA.Count; i++)
                    {
                        if (!JsonEquals(listA[i], listB[i]))
                        {
                            return false;
                        }
                    }

                    return true;
                }

                if (a is Dictionary<string, object> mapA && b is Dictionary<string, object> mapB)
                {
                    if (mapA.Count != mapB.Count)
                    {
                        return false;
                    }

                    foreach (KeyValuePair<string, object> entry in mapA)
                    {
                        if (!mapB.TryGetValue(entry.Key, out object other) || !JsonEquals(entry.Value, other))
                        {
                            return false;
                        }
                    }

                    return true;
                }

                return a.Equals(b);
            }

            private static string Describe(object value)
            {
                switch (value)
                {
                    case null: return "null";
                    case string text: return "'" + text + "'";
                    case bool flag: return flag ? "true" : "false";
                    case long integer: return integer.ToString(CultureInfo.InvariantCulture);
                    case double real: return real.ToString(CultureInfo.InvariantCulture);
                    case List<object> _: return "un arreglo";
                    case Dictionary<string, object> _: return "un objeto";
                    default: return value.ToString();
                }
            }
        }
    }
}
