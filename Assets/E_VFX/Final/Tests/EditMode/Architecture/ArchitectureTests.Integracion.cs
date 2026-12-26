// VFXFinal · WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// Reglas del puente a StrategicPoint (anexo D SP, 7.2: I-1 a I-14) y las de la consigna de WP-10 para
    /// <c>Integration/SP/</c> (sin asmdef, espacio de nombres propio, sin singletons propios ni búsquedas obsoletas,
    /// prefijo VFXF_). Leen archivos: si una carpeta todavía no existe, la regla pasa sin nada que revisar. Las que miran
    /// el juego (I-2, I-3, I-11) necesitan la carpeta Assets del proyecto: en Unity es <c>Application.dataPath</c>;
    /// fuera de Unity, <c>VFXFINAL_ASSETS_ROOT</c> (o <c>VFXFINAL_ARCH_ROOT</c> dentro de un proyecto); si no hay,
    /// quedan inconclusas (no fallan ni se ignoran).
    /// </summary>
    public sealed partial class ArchitectureTests
    {
        private const string IntegrationSpFolder = "Integration/SP/";
        private const string AudioRuntimeFolder = "Audio/Runtime/";
        private const string SpBootstrapFolder = IntegrationSpFolder + "Bootstrap/";
        private const string SpEditorFolder = IntegrationSpFolder + "Editor/";
        private const string SpNamespace = "DaVinci.VFXFinal.Integration.SP";
        private const string GameInstallersFolder = "Composition/Installers/Game/";
        private const string GameInstallersNamespace = "DaVinci.VFXFinal.Composition.Installers.Game";
        private const string AssetsRootVariable = "VFXFINAL_ASSETS_ROOT";
        private const string FingerprintVariable = "VFXFINAL_HUELLA_LEGADO";
        private const string ObjectPrefix = "VFXF_";

        /// <summary>Modelos de Fase 1 que el perfil del juego usa tal cual (anexo D SP, 5.2), por su instalador.</summary>
        private static readonly string[] ReusedModelInstallers =
        {
            "BallisticsModelInstaller", "OutlineModelInstaller", "WeatherModelInstaller", "WindModelInstaller",
            "SignalSmokeModelInstaller", "CraterModelInstaller", "BombardmentModelInstaller",
        };

        /// <summary>Hechos con dos dueños permitidos en el ámbito del juego: (hecho, dueños).</summary>
        private static readonly string[][] SharedFacts =
        {
            new[] { "ExplosionOccurred", "ExplosionMirrorModel", "BombardmentModel" },   // EC-01 con su adaptador
        };

        // ================================================================== I-1 a I-14

        [Test]
        public void OnlyIntegrationFolder_NamesSP()
        {
            // I-1: fuera de Integration/SP/ nadie nombra al juego (ni con using ni calificado).
            var patterns = new[]
            {
                Rule(@"\busing\s+(static\s+)?(global\s*::\s*)?SP\s*[.;]", "using SP"),
                Rule(@"(?<![\w.])SP\s*\.\s*[A-Za-z_]", "SP.* (tipo del juego)"),
            };

            AssertNoViolations("I-1: sólo Integration/SP/ nombra a SP", Scan(SourceFiles(string.Empty, IntegrationSpFolder), patterns));
        }

        [Test]
        public void Legacy_DoesNotKnowVfx()
        {
            // I-2: el juego no nos conoce.
            string assets = AssetsRootOrInconclusive();
            var violations = new List<string>();
            foreach (string folder in new[] { "_Project", "Editor" })
            {
                string path = Path.Combine(assets, folder);
                if (!Directory.Exists(path))
                {
                    continue;
                }

                foreach (string file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                {
                    string extension = Path.GetExtension(file).ToLowerInvariant();
                    if (extension != ".cs" && extension != ".asmdef" && extension != ".asmref" && extension != ".rsp")
                    {
                        continue;
                    }

                    if (File.ReadAllText(file).IndexOf("DaVinci.VFXFinal", StringComparison.Ordinal) >= 0)
                    {
                        violations.Add(RelativeTo(Path.GetDirectoryName(assets), file) + ": nombra DaVinci.VFXFinal");
                    }
                }
            }

            AssertNoViolations("I-2: el juego conoce a los efectos", violations);
        }

        [Test]
        public void LegacyFingerprint_Matches()
        {
            // I-3: StrategicPoint no cambió salvo los toques declarados (anexo D SP, 8) y los volátiles de la huella.
            string assets = AssetsRootOrInconclusive();
            string project = Path.GetDirectoryName(Path.GetFullPath(assets).TrimEnd('\\', '/'));
            string reference = FingerprintFileOrInconclusive();
            var violations = new List<string>();
            if (reference.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                CompareJsonFingerprint(project, reference, violations);
            }
            else
            {
                CompareSha256Fingerprint(project, reference, violations);
            }

            AssertNoViolations("I-3: el legado cambió fuera de los toques declarados (" + Path.GetFileName(reference) + ")", violations);
        }

        [Test]
        public void Bridge_IsReadOnly()
        {
            // I-4: el puente escucha y lee; no cambia el estado del juego.
            var patterns = new[]
            {
                Rule(@"\bEventBus\s*\.\s*Instance\s*\.\s*Publish\b", "EventBus.Instance.Publish"),
                Rule(@"\.\s*TakeDamage\s*\(", ".TakeDamage("),
                Rule(@"\.\s*Heal\s*\(", ".Heal("),
                Rule(@"\.\s*Demoler\s*\(", ".Demoler("),
                Rule(@"\.\s*SaltarA\s*\(", ".SaltarA("),
                Rule(@"\.\s*EntrarFase\s*\(", ".EntrarFase("),
                Rule(@"\bPlayerPrefs\s*\.", "PlayerPrefs."),
                Rule(@"\bTime\s*\.\s*timeScale\s*=(?!=)", "Time.timeScale ="),
            };

            // WP-29: el arnés de medición del ejecutable (Bootstrap/SpMetrics*.cs, sólo con -vfxmetrics, excluible con
            // VFXF_SIN_METRICAS) puede saltar de objetivo; el resto de I-4 le sigue valiendo.
            var metricsPatterns = new[]
            {
                Rule(@"\bEventBus\s*\.\s*Instance\s*\.\s*Publish\b", "EventBus.Instance.Publish"),
                Rule(@"\.\s*TakeDamage\s*\(", ".TakeDamage("),
                Rule(@"\.\s*Heal\s*\(", ".Heal("),
                Rule(@"\.\s*Demoler\s*\(", ".Demoler("),
                Rule(@"\bPlayerPrefs\s*\.", "PlayerPrefs."),
                Rule(@"\bTime\s*\.\s*timeScale\s*=(?!=)", "Time.timeScale ="),
            };
            var bridge = new List<string>();
            var metrics = new List<string>();
            foreach (string file in SpRuntimeFiles())
            {
                bool isMetrics = Relative(file).StartsWith(IntegrationSpFolder + "Bootstrap/SpMetrics", StringComparison.Ordinal);
                (isMetrics ? metrics : bridge).Add(file);
            }

            List<string> violations = Scan(bridge, patterns);
            violations.AddRange(Scan(metrics, metricsPatterns));
            AssertNoViolations("I-4: el puente cambia el estado del juego", violations);
        }

        [Test]
        public void Adapters_PublishOnlyCommands()
        {
            // I-5: adaptadores y sondas publican comandos; nunca hechos ni cues.
            var patterns = new List<TextRule>
            {
                Rule(@"\bEvents\s*\.\s*Cues\b", "espacio de nombres de cues"),
                Rule(@"\bICueBus\b", "ICueBus"),
            };

            List<string> facts = DomainFactNames();
            if (facts.Count > 0)
            {
                patterns.Add(Rule(@"\bnew\s+(global\s*::\s*)?(DaVinci\s*\.\s*VFXFinal\s*\.\s*Events\s*\.\s*Domain\s*\.\s*)?("
                    + string.Join("|", facts) + @")\s*\(", "construye un hecho"));
            }

            List<string> files = SourceFiles(IntegrationSpFolder + "Adapters");
            files.AddRange(SourceFiles(IntegrationSpFolder + "Probes"));
            AssertNoViolations("I-5: un adaptador o una sonda publica algo que no es un comando", Scan(files, patterns.ToArray()));
        }

        [Test]
        public void Adapters_AreHumble()
        {
            // I-6: menos de 150 líneas de código y no más de 12 bifurcaciones por archivo.
            var branches = new Regex(@"\b(if|for|foreach|while)\s*\(|\bswitch\b|(?<=\s)\?(?=\s)", RegexOptions.CultureInvariant);
            var violations = new List<string>();
            List<string> files = SourceFiles(IntegrationSpFolder + "Adapters");
            files.AddRange(SourceFiles(IntegrationSpFolder + "Probes"));
            foreach (string file in files)
            {
                string code = CodeOnly(File.ReadAllText(file));
                int lines = 0;
                foreach (string line in code.Split('\n'))
                {
                    if (line.Trim().Length > 0)
                    {
                        lines++;
                    }
                }

                int count = branches.Matches(code).Count;
                if (lines >= 150)
                {
                    violations.Add(Relative(file) + ": " + lines + " líneas de código (menos de 150; la lógica va en Bridge/)");
                }

                if (count > 12)
                {
                    violations.Add(Relative(file) + ": " + count + " bifurcaciones (12 como máximo; la lógica va en Bridge/)");
                }
            }

            AssertNoViolations("I-6: adaptadores que deciden", violations);
        }

        [Test]
        public void Bridge_HasSingleLoop()
        {
            // I-7: sólo SpBridgeHost tiene bucle (Update/LateUpdate/FixedUpdate); nada de corrutinas ni InvokeRepeating.
            var patterns = new[]
            {
                Rule(@"\bvoid\s+(Update|LateUpdate|FixedUpdate)\s*\(", "declara Update/LateUpdate/FixedUpdate"),
                Rule(@"\bStartCoroutine\s*\(", "StartCoroutine"),
                Rule(@"\bInvokeRepeating\s*\(", "InvokeRepeating"),
            };

            var files = new List<string>();
            foreach (string file in SpRuntimeFiles())
            {
                if (Path.GetFileName(file) != "SpBridgeHost.cs")
                {
                    files.Add(file);
                }
            }

            AssertNoViolations("I-7: más de un bucle en el puente", Scan(files, patterns));
        }

        [Test]
        public void Bridge_DisposesSubscriptions()
        {
            // I-8: cada Subscribe termina en la bolsa (…Add( / Own( en la misma sentencia); cada += de un método a un
            // evento (estático o de instancia del juego) tiene su -= en el mismo archivo; nada de lambdas en +=.
            var subscribe = new Regex(@"\bSubscribe\s*(<|\()", RegexOptions.CultureInvariant);
            var bag = new Regex(@"\.\s*Add\s*\(|\bOwn\s*\(|\bTrack\s*\(", RegexOptions.CultureInvariant);
            var declaration = new Regex(@"\b(public|private|internal|protected)\b", RegexOptions.CultureInvariant);
            var plusEquals = new Regex(@"(?<lhs>(?:[A-Za-z_]\w*\s*\.\s*)+(?<ev>[A-Za-z_]\w*))\s*\+=\s*(?<rhs>[^;]+);",
                RegexOptions.CultureInvariant);
            var methodGroup = new Regex(@"^(?:[A-Za-z_]\w*\s*\.\s*)*(?<m>[A-Za-z_]\w*)$", RegexOptions.CultureInvariant);
            var violations = new List<string>();
            foreach (string file in SpRuntimeFiles())
            {
                string code = CodeOnly(File.ReadAllText(file));
                string relative = Relative(file);
                foreach (Match match in subscribe.Matches(code))
                {
                    string statement = StatementPrefix(code, match.Index);
                    if (!bag.IsMatch(statement) && !declaration.IsMatch(statement))
                    {
                        violations.Add(relative + ":" + LineOf(code, match.Index)
                            + ": Subscribe sin guardar la suscripción (…Add(…Subscribe…) u Own(…))");
                    }
                }

                foreach (Match match in plusEquals.Matches(code))
                {
                    string rhs = match.Groups["rhs"].Value.Trim();
                    if (rhs.IndexOf("=>", StringComparison.Ordinal) >= 0 || rhs.StartsWith("delegate", StringComparison.Ordinal))
                    {
                        violations.Add(relative + ":" + LineOf(code, match.Index) + ": lambda en += (no se puede desuscribir: usar un método)");
                        continue;
                    }

                    Match group = methodGroup.Match(rhs);
                    if (!group.Success || !char.IsUpper(group.Groups["m"].Value[0]))
                    {
                        continue;   // aritmética u otra cosa: no es una suscripción
                    }

                    string ev = match.Groups["ev"].Value;
                    string removal = @"\.\s*" + Regex.Escape(ev) + @"\s*-=\s*" + Regex.Escape(Regex.Replace(rhs, @"\s+", string.Empty))
                        .Replace(@"\.", @"\s*\.\s*") + @"\s*;";
                    if (!Regex.IsMatch(code, removal, RegexOptions.CultureInvariant))
                    {
                        violations.Add(relative + ":" + LineOf(code, match.Index) + ": " + ev + " += " + rhs + " sin su -= en el mismo archivo");
                    }
                }
            }

            AssertNoViolations("I-8: suscripciones que no se liberan", violations);
        }

        [Test]
        public void BridgeLogic_IsSceneFree()
        {
            // I-9: la lógica del puente (Bridge/) no depende de escena.
            var patterns = new[]
            {
                Rule(@"\bMonoBehaviour\b", "MonoBehaviour"),
                Rule(@"\bGameObject\b", "GameObject"),
                Rule(@"\bTransform\b", "Transform"),
                Rule(@"\bPhysics(2D)?\b", "Physics"),
                Rule(@"\bUnityEngine\s*\.\s*Time\b", "UnityEngine.Time"),
                Rule(@"(?<![\w.])Time\s*\.", "Time."),
            };

            AssertNoViolations("I-9: Bridge/ depende de la escena", Scan(SourceFiles("Bridge"), patterns));
        }

        [Test]
        public void Scope_OneOwnerPerFact()
        {
            // I-10: en el ámbito del juego, cada tipo de hecho lo construye un solo modelo. Análisis estático del IL: los
            // modelos que crean los instaladores del juego (Composition/Installers/Game/) más los de Fase 1 que se usan
            // tal cual (anexo D SP, 5.2), y los hechos que construye cada modelo (con sus tipos anidados y sus ayudantes
            // del assembly Model).
            Assembly composition = LoadAssemblyOrNull(AsmComposition);
            Assembly model = LoadAssemblyOrNull(AsmModel);
            if (composition == null || model == null)
            {
                Assert.Inconclusive("Faltan los assemblies Composition o Model.");
            }

            HashSet<string> declaredInGameFolder = TypeNamesDeclaredIn(GameInstallersFolder);
            var installers = new List<Type>();
            int gameInstallers = 0;
            foreach (Type type in SafeTypes(composition))
            {
                if (type.IsAbstract || !Implements(type, "DaVinci.VFXFinal.Composition.IInstaller"))
                {
                    continue;
                }

                bool game = (type.Namespace != null && type.Namespace.StartsWith(GameInstallersNamespace, StringComparison.Ordinal))
                    || declaredInGameFolder.Contains(type.Name);
                if (game)
                {
                    gameInstallers++;
                    installers.Add(type);
                }
                else if (Array.IndexOf(ReusedModelInstallers, type.Name) >= 0)
                {
                    installers.Add(type);
                }
            }

            if (gameInstallers == 0)
            {
                Assert.Inconclusive("Todavía no hay instaladores del juego (" + GameInstallersFolder + ", espacio de nombres "
                    + GameInstallersNamespace + "; los escribe WP-11).");
            }

            var models = new HashSet<Type>();
            foreach (Type installer in installers)
            {
                foreach (Type constructed in ConstructedTypes(installer))
                {
                    if (constructed.Assembly == model && constructed.IsClass && !constructed.IsAbstract)
                    {
                        models.Add(constructed);
                    }
                }
            }

            var owners = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
            var memo = new Dictionary<Type, HashSet<Type>>();
            foreach (Type owner in models)
            {
                foreach (Type fact in FactsBuiltBy(owner, model, models, memo, 0))
                {
                    if (!owners.TryGetValue(fact.Name, out SortedSet<string> set))
                    {
                        set = new SortedSet<string>(StringComparer.Ordinal);
                        owners.Add(fact.Name, set);
                    }

                    set.Add(owner.Name);
                }
            }

            var violations = new List<string>();
            foreach (KeyValuePair<string, SortedSet<string>> pair in owners)
            {
                if (pair.Value.Count > 1 && !IsSharedFactAllowed(pair.Key, pair.Value))
                {
                    violations.Add(pair.Key + ": lo publican " + string.Join(", ", pair.Value));
                }
            }

            AssertNoViolations("I-10: hechos con más de un dueño en el ámbito del juego (" + models.Count + " modelos)", violations);
        }

        [Test]
        public void Legacy_ScenesHaveNoVfx()
        {
            // I-11 (también nada_en_escenas_bin.py en cada gate): ni GUID de Assets/E_VFX ni objetos VFXF_ guardados en las
            // escenas del juego. Las escenas de StrategicPoint son binarias: el GUID va con los nibbles de cada byte
            // invertidos (comprobado sobre SC_Operacion); las de texto se leen como YAML.
            string assets = AssetsRootOrInconclusive();
            Dictionary<string, string> ours = OurGuids(assets);
            if (ours.Count == 0)
            {
                Assert.Inconclusive("No hay GUID en Assets/E_VFX/**.meta: no se puede comprobar.");
            }

            string scenes = Path.Combine(assets, "_Project", "Scenes");
            var violations = new List<string>();
            if (Directory.Exists(scenes))
            {
                foreach (string scene in Directory.GetFiles(scenes, "*.unity", SearchOption.AllDirectories))
                {
                    foreach (string problem in SceneLeaks(File.ReadAllBytes(scene), ours))
                    {
                        violations.Add(RelativeTo(Path.GetDirectoryName(assets), scene) + ": " + problem);
                    }
                }
            }

            AssertNoViolations("I-11: algo nuestro quedó guardado en una escena del juego", violations);
        }

        [Test]
        public void IntegrationOff_HasSingleEntryPoint()
        {
            // I-12, parte estática (la dinámica es el check Bug850b de WP-18): un solo punto de entrada en Bootstrap/,
            // que conoce el interruptor -vfxoff; nadie más arranca solo ni escucha cargas de escena.
            var patterns = new[]
            {
                Rule(@"\bRuntimeInitializeOnLoadMethod\b", "RuntimeInitializeOnLoadMethod fuera de Bootstrap/"),
                Rule(@"\bSceneManager\s*\.\s*sceneLoaded\s*\+=", "SceneManager.sceneLoaded += fuera de Bootstrap/"),
            };

            var outside = new List<string>();
            var bootstrap = new List<string>();
            foreach (string file in SpRuntimeFiles())
            {
                (Relative(file).StartsWith(SpBootstrapFolder, StringComparison.Ordinal) ? bootstrap : outside).Add(file);
            }

            List<string> violations = Scan(outside, patterns);
            if (bootstrap.Count > 0)
            {
                bool knowsSwitch = false;
                foreach (string file in bootstrap)
                {
                    knowsSwitch |= File.ReadAllText(file).IndexOf("-vfxoff", StringComparison.Ordinal) >= 0;
                }

                if (!knowsSwitch)
                {
                    violations.Add(SpBootstrapFolder + ": ningún archivo conoce el argumento -vfxoff");
                }
            }

            AssertNoViolations("I-12: la integración apagada no tiene un único punto de entrada", violations);
        }

        [Test]
        public void Bridge_SingleResourceLoad()
        {
            // I-13: sin Resources.Load; una sola carga, por RecursosCache, en Bootstrap/.
            var violations = Scan(SpRuntimeFiles(), new[] { Rule(@"\bResources\s*\.\s*Load\w*", "Resources.Load (usar RecursosCache.Cargar en Bootstrap/)") });
            var cache = new Regex(@"\bRecursosCache\s*\.\s*Cargar\b", RegexOptions.CultureInvariant);
            int loads = 0;
            foreach (string file in SpRuntimeFiles())
            {
                string code = CodeOnly(File.ReadAllText(file));
                foreach (Match match in cache.Matches(code))
                {
                    loads++;
                    if (!Relative(file).StartsWith(SpBootstrapFolder, StringComparison.Ordinal))
                    {
                        violations.Add(Relative(file) + ":" + LineOf(code, match.Index) + ": RecursosCache.Cargar fuera de Bootstrap/");
                    }
                }
            }

            if (loads > 1)
            {
                violations.Add("RecursosCache.Cargar aparece " + loads + " veces (una sola carga)");
            }

            AssertNoViolations("I-13: cargas de recursos sueltas", violations);
        }

        [Test]
        public void Settings_DoNotUsePlayerPrefs()
        {
            // I-14.
            List<string> files = SourceFiles("Settings");
            files.AddRange(SourceFiles("Game/UI"));
            AssertNoViolations("I-14: los ajustes usan PlayerPrefs", Scan(files, new[] { Rule(@"\bPlayerPrefs\b", "PlayerPrefs") }));
        }

        // ================================================================== consigna de WP-10 para Integration/SP/

        [Test]
        public void IntegrationSP_HasNoAsmdef()
        {
            // Integration/SP/ compila en Assembly-CSharp (y Editor/ en Assembly-CSharp-Editor): ve a SP.* y a los asmdef.
            string folder = Path.Combine(RootOrFail(), IntegrationSpFolder);
            var violations = new List<string>();
            if (Directory.Exists(folder))
            {
                foreach (string pattern in new[] { "*.asmdef", "*.asmref" })
                {
                    foreach (string file in Directory.GetFiles(folder, pattern, SearchOption.AllDirectories))
                    {
                        violations.Add(Relative(file) + ": Integration/SP/ va sin asmdef (anexo D SP, 2)");
                    }
                }
            }

            AssertNoViolations("Integration/SP/ con asmdef", violations);
        }

        [Test]
        public void IntegrationSP_UsesOwnNamespace()
        {
            // Todo en DaVinci.VFXFinal.Integration.SP(.*). Adentro, "SP." resolvería a ese espacio: los tipos del juego se
            // nombran con using arriba del namespace o con global::SP. Única excepción: el archivo parcial de
            // ChecksBugs065 (WP-18), que vive en SP.EditorTools.
            var declaredNamespace = new Regex(@"\bnamespace\s+(?<name>[\w.]+)", RegexOptions.CultureInvariant);
            var typeDeclaration = new Regex(@"\b(class|struct|interface|enum)\s+\w+", RegexOptions.CultureInvariant);
            var qualified = new Regex(@"(?<!global\s*::\s*)(?<![\w.:])SP\s*\.\s*[A-Za-z_]", RegexOptions.CultureInvariant);
            var violations = new List<string>();
            foreach (string file in SourceFiles(IntegrationSpFolder))
            {
                string code = CodeOnly(File.ReadAllText(file));
                string relative = Relative(file);
                MatchCollection namespaces = declaredNamespace.Matches(code);
                bool checksPartial = relative.StartsWith(SpEditorFolder, StringComparison.Ordinal)
                    && Regex.IsMatch(code, @"\bpartial\s+class\s+ChecksBugs065\b");
                if (namespaces.Count == 0 && typeDeclaration.IsMatch(code))
                {
                    violations.Add(relative + ": tipos sin namespace (usar " + SpNamespace + ")");
                }

                foreach (Match ns in namespaces)
                {
                    string name = ns.Groups["name"].Value;
                    bool own = name == SpNamespace || name.StartsWith(SpNamespace + ".", StringComparison.Ordinal);
                    if (!own && !(checksPartial && name == "SP.EditorTools"))
                    {
                        violations.Add(relative + ":" + LineOf(code, ns.Index) + ": namespace " + name + " (se espera " + SpNamespace + ")");
                    }
                }

                if (namespaces.Count > 0 && !checksPartial)
                {
                    int body = namespaces[0].Index;
                    foreach (Match match in qualified.Matches(code))
                    {
                        if (match.Index > body)
                        {
                            violations.Add(relative + ":" + LineOf(code, match.Index) + ": SP. dentro del namespace (usar global::SP.)");
                        }
                    }
                }
            }

            AssertNoViolations("Integration/SP/ fuera de su espacio de nombres", violations);
        }

        [Test]
        public void IntegrationSP_NoObsoleteFindsNorOwnSingletons()
        {
            // Lee los estáticos del juego, pero no crea los suyos: sin singletons propios, sin estado estático mutable
            // (salvo Bootstrap/, que lo limpia en SubsystemRegistration), sin búsquedas obsoletas en Unity 6 y con las
            // búsquedas por tipo sólo en Bootstrap/ y UI/ (enganches de una sola vez).
            var forbidden = new[]
            {
                Rule(@"\bFindObjectOfType\b", "FindObjectOfType (obsoleto en Unity 6)"),
                Rule(@"\bFindObjectsOfType\b", "FindObjectsOfType (obsoleto en Unity 6)"),
                Rule(@"\bFindObjectsOfTypeAll\b", "FindObjectsOfTypeAll"),
                Rule(@"\bGameObject\s*\.\s*Find\w*", "GameObject.Find"),
                Rule(@"\bSendMessage(Upwards)?\s*\(", "SendMessage("),
                Rule(@"\bBroadcastMessage\s*\(", "BroadcastMessage("),
                Rule(@"\bstatic\b[^;{}()=]*\b(Instance|Instancia|Current|Default)\b\s*(\{|=>|=|;)", "singleton propio (miembro estático Instance/Instancia/Current/Default)"),
            };
            var byType = new[] { Rule(@"\bFind(First|Any)ObjectByType\b|\bFindObjectsByType\b", "búsqueda por tipo fuera de Bootstrap/ y UI/") };
            var mutable = new[]
            {
                Rule(@"\bstatic\s+(?!readonly\b|class\b|struct\b|void\b|extern\b|partial\b|operator\b|implicit\b|explicit\b|async\b)[\w<>\[\],.?: ]+?\s+[A-Za-z_]\w*\s*(=(?!>)[^;{]*)?;", "campo estático mutable"),
                Rule(@"\bstatic\s+event\b", "evento estático"),
                Rule(@"\bstatic\b[^;{}()=]*\{\s*get\s*;\s*((private|internal|protected)\s+)?set\s*;", "propiedad estática con setter"),
            };

            List<string> files = SpRuntimeFiles();
            List<string> violations = Scan(files, forbidden);
            var notHooks = new List<string>();
            var notBootstrap = new List<string>();
            foreach (string file in files)
            {
                string relative = Relative(file);
                bool bootstrap = relative.StartsWith(SpBootstrapFolder, StringComparison.Ordinal);
                if (!bootstrap && !relative.StartsWith(IntegrationSpFolder + "UI/", StringComparison.Ordinal))
                {
                    notHooks.Add(file);
                }

                if (!bootstrap)
                {
                    notBootstrap.Add(file);
                }
                else if (Scan(new List<string> { file }, mutable).Count > 0
                    && File.ReadAllText(file).IndexOf("SubsystemRegistration", StringComparison.Ordinal) < 0)
                {
                    violations.Add(relative + ": estado estático en Bootstrap/ sin limpieza en RuntimeInitializeLoadType.SubsystemRegistration");
                }
            }

            violations.AddRange(Scan(notHooks, byType));
            violations.AddRange(Scan(notBootstrap, mutable));
            AssertNoViolations("Integration/SP/ con singletons, estado global o búsquedas no permitidas", violations);
        }

        [Test]
        public void NewObjects_UseVfxfPrefix()
        {
            // Todo objeto que creamos en el juego se llama VFXF_…: no choca con nombres del juego (PlaymodeCleanup borra
            // raíces como DecalPool o ImpactFxPool) y se reconoce en las escenas (I-11). Sólo se revisan literales.
            var creation = new Regex(@"\bnew\s+(UnityEngine\s*\.\s*)?GameObject\s*\(\s*(?=[$@]*"")|\.\s*name\s*=\s*(?=[$@]*"")",
                RegexOptions.CultureInvariant);
            var files = new List<string>(SpRuntimeFiles());
            files.AddRange(SourceFiles("View/Game"));
            files.AddRange(SourceFiles("Game/UI"));
            files.AddRange(SourceFiles(AudioRuntimeFolder));
            var violations = new List<string>();
            foreach (string file in files)
            {
                string source = File.ReadAllText(file);
                string code = CodeOnly(source);
                foreach (Match match in creation.Matches(code))
                {
                    int quote = source.IndexOf('"', match.Index + match.Length);
                    if (quote < 0)
                    {
                        continue;
                    }

                    string literal = source.Substring(quote + 1, Math.Min(ObjectPrefix.Length, source.Length - quote - 1));
                    if (!string.Equals(literal, ObjectPrefix, StringComparison.Ordinal))
                    {
                        violations.Add(Relative(file) + ":" + LineOf(code, match.Index) + ": nombre de objeto sin el prefijo " + ObjectPrefix);
                    }
                }
            }

            AssertNoViolations("Objetos nuestros sin prefijo " + ObjectPrefix, violations);
        }

        // ================================================================== ayudas de Integration/SP

        /// <summary>Los .cs de Integration/SP/ que corren en el juego (sin Editor/).</summary>
        private static List<string> SpRuntimeFiles()
        {
            var files = new List<string>();
            foreach (string file in SourceFiles(IntegrationSpFolder))
            {
                if (!Relative(file).StartsWith(SpEditorFolder, StringComparison.Ordinal))
                {
                    files.Add(file);
                }
            }

            return files;
        }

        /// <summary>Desde el último ';', '{' o '}' anterior a <paramref name="index"/> hasta <paramref name="index"/>.</summary>
        private static string StatementPrefix(string code, int index)
        {
            int start = index - 1;
            while (start >= 0 && code[start] != ';' && code[start] != '{' && code[start] != '}')
            {
                start--;
            }

            return code.Substring(start + 1, index - start - 1);
        }

        /// <summary>Nombres de los tipos declarados en los .cs de una carpeta de Final (por texto).</summary>
        private static HashSet<string> TypeNamesDeclaredIn(string subfolder)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            var declaration = new Regex(@"\b(class|struct)\s+(?<name>[A-Za-z_]\w*)", RegexOptions.CultureInvariant);
            foreach (string file in SourceFiles(subfolder))
            {
                foreach (Match match in declaration.Matches(CodeOnly(File.ReadAllText(file))))
                {
                    names.Add(match.Groups["name"].Value);
                }
            }

            return names;
        }

        private static List<string> DomainFactNames()
        {
            var names = new List<string>();
            Assembly domain = LoadAssemblyOrNull(AsmEventsDomain);
            if (domain == null)
            {
                return names;
            }

            foreach (Type type in SafeTypes(domain))
            {
                if (type.IsValueType && typeof(IDomainEvent).IsAssignableFrom(type))
                {
                    names.Add(type.Name);
                }
            }

            names.Sort(StringComparer.Ordinal);
            return names;
        }

        private static Assembly LoadAssemblyOrNull(string name)
        {
            foreach (Assembly candidate in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (candidate.GetName().Name == name)
                {
                    return candidate;
                }
            }

            try
            {
                return Assembly.Load(new AssemblyName(name));
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static Type[] SafeTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException exception)
            {
                var types = new List<Type>();
                foreach (Type type in exception.Types)
                {
                    if (type != null)
                    {
                        types.Add(type);
                    }
                }

                return types.ToArray();
            }
        }

        private static bool IsSharedFactAllowed(string fact, SortedSet<string> owners)
        {
            foreach (string[] shared in SharedFacts)
            {
                if (shared[0] != fact)
                {
                    continue;
                }

                foreach (string owner in owners)
                {
                    if (Array.IndexOf(shared, owner, 1) < 0)
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }

        // ---------------------------------------------------------------- I-10: lectura de IL

        private static readonly Dictionary<short, OpCode> OpCodesByValue = BuildOpCodeTable();

        private static Dictionary<short, OpCode> BuildOpCodeTable()
        {
            var table = new Dictionary<short, OpCode>();
            foreach (FieldInfo field in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (field.GetValue(null) is OpCode code)
                {
                    table[code.Value] = code;
                }
            }

            return table;
        }

        /// <summary>El tipo y sus anidados (lambdas, clausuras, clases internas), recursivo.</summary>
        private static List<Type> WithNestedTypes(Type type)
        {
            var all = new List<Type> { type };
            for (int i = 0; i < all.Count; i++)
            {
                all.AddRange(all[i].GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic));
            }

            return all;
        }

        private static List<MethodBase> MethodsOf(Type type)
        {
            const BindingFlags All = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic
                | BindingFlags.DeclaredOnly;
            var methods = new List<MethodBase>();
            methods.AddRange(type.GetMethods(All));
            methods.AddRange(type.GetConstructors(All));
            return methods;
        }

        /// <summary>Métodos y constructores que nombra el IL de <paramref name="method"/> (newobj, call, callvirt, ldftn).</summary>
        private static List<MethodBase> ReferencedMethods(MethodBase method)
        {
            var found = new List<MethodBase>();
            byte[] il;
            try
            {
                il = method.GetMethodBody()?.GetILAsByteArray();
            }
            catch (Exception)
            {
                return found;
            }

            if (il == null)
            {
                return found;
            }

            Type[] typeArguments = method.DeclaringType != null && method.DeclaringType.IsGenericType
                ? method.DeclaringType.GetGenericArguments() : null;
            Type[] methodArguments = method.IsGenericMethod ? method.GetGenericArguments() : null;
            int i = 0;
            while (i < il.Length)
            {
                short value = il[i++];
                if (value == 0xFE && i < il.Length)
                {
                    value = unchecked((short)(0xFE00 | il[i++]));
                }

                if (!OpCodesByValue.TryGetValue(value, out OpCode code))
                {
                    break;   // IL que no se entiende: se corta (sólo se pierde precisión)
                }

                int size;
                switch (code.OperandType)
                {
                    case OperandType.InlineNone:
                        size = 0;
                        break;
                    case OperandType.ShortInlineBrTarget:
                    case OperandType.ShortInlineI:
                    case OperandType.ShortInlineVar:
                        size = 1;
                        break;
                    case OperandType.InlineVar:
                        size = 2;
                        break;
                    case OperandType.InlineI8:
                    case OperandType.InlineR:
                        size = 8;
                        break;
                    case OperandType.InlineSwitch:
                        size = i + 4 <= il.Length ? 4 + 4 * BitConverter.ToInt32(il, i) : 4;
                        break;
                    default:
                        size = 4;
                        break;
                }

                if ((code == OpCodes.Newobj || code == OpCodes.Call || code == OpCodes.Callvirt || code == OpCodes.Ldftn)
                    && i + 4 <= il.Length)
                {
                    try
                    {
                        MethodBase target = method.Module.ResolveMethod(BitConverter.ToInt32(il, i), typeArguments, methodArguments);
                        if (target != null)
                        {
                            found.Add(target);
                        }
                    }
                    catch (Exception)
                    {
                        // token de otro contexto genérico o de un assembly que no carga: se saltea
                    }
                }

                i += size;
            }

            return found;
        }

        /// <summary>Tipos cuyos constructores llama el IL de <paramref name="type"/> (y sus anidados).</summary>
        private static HashSet<Type> ConstructedTypes(Type type)
        {
            var constructed = new HashSet<Type>();
            foreach (Type part in WithNestedTypes(type))
            {
                foreach (MethodBase method in MethodsOf(part))
                {
                    foreach (MethodBase target in ReferencedMethods(method))
                    {
                        if (target is ConstructorInfo && target.DeclaringType != null)
                        {
                            constructed.Add(target.DeclaringType);
                        }
                    }
                }
            }

            return constructed;
        }

        /// <summary>
        /// Hechos que construye <paramref name="type"/> (con anidados), más los de sus ayudantes del assembly Model que
        /// no son otro modelo instalado (hasta tres niveles).
        /// </summary>
        private static HashSet<Type> FactsBuiltBy(Type type, Assembly model, HashSet<Type> installed, Dictionary<Type, HashSet<Type>> memo,
            int depth)
        {
            if (memo.TryGetValue(type, out HashSet<Type> cached))
            {
                return cached;
            }

            var facts = new HashSet<Type>();
            memo[type] = facts;   // corta ciclos
            List<Type> parts = WithNestedTypes(type);
            foreach (Type part in parts)
            {
                foreach (MethodBase method in MethodsOf(part))
                {
                    foreach (MethodBase target in ReferencedMethods(method))
                    {
                        Type declaring = target.DeclaringType;
                        if (declaring == null)
                        {
                            continue;
                        }

                        if (target is ConstructorInfo && declaring.IsValueType && typeof(IDomainEvent).IsAssignableFrom(declaring))
                        {
                            facts.Add(declaring);
                        }
                        else if (depth < 3 && declaring.Assembly == model && !parts.Contains(declaring) && !installed.Contains(declaring)
                            && !typeof(IDomainEvent).IsAssignableFrom(declaring))
                        {
                            facts.UnionWith(FactsBuiltBy(declaring, model, installed, memo, depth + 1));
                        }
                    }
                }
            }

            return facts;
        }

        // ---------------------------------------------------------------- I-2, I-3, I-11: el proyecto del juego

        /// <summary>La carpeta Assets del proyecto, o inconcluso si no se puede saber (staging suelto fuera de Unity).</summary>
        private static string AssetsRootOrInconclusive()
        {
            string fromVariable = Environment.GetEnvironmentVariable(AssetsRootVariable);
            if (!string.IsNullOrEmpty(fromVariable))
            {
                if (!Directory.Exists(fromVariable))
                {
                    Assert.Inconclusive(AssetsRootVariable + " apunta a una carpeta que no existe: " + fromVariable);
                }

                return Path.GetFullPath(fromVariable);
            }

            string overrideRoot = Environment.GetEnvironmentVariable(RootOverrideVariable);
            if (!string.IsNullOrEmpty(overrideRoot))
            {
                var final = new DirectoryInfo(Path.GetFullPath(overrideRoot).TrimEnd('\\', '/'));
                DirectoryInfo eVfx = final.Parent;
                DirectoryInfo assets = eVfx?.Parent;
                if (eVfx != null && assets != null && eVfx.Name == "E_VFX" && assets.Name == "Assets")
                {
                    return assets.FullName;
                }

                Assert.Inconclusive("Fuera de Unity y sin " + AssetsRootVariable + ": no hay proyecto del juego para revisar.");
            }

            return Path.GetFullPath(UnityDataPath());
        }

        private static string RelativeTo(string baseDirectory, string fullPath)
        {
            string root = Path.GetFullPath(baseDirectory).Replace('\\', '/').TrimEnd('/') + "/";
            string path = Path.GetFullPath(fullPath).Replace('\\', '/');
            return path.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? path.Substring(root.Length) : path;
        }

        private static string FingerprintFileOrInconclusive()
        {
            string fromVariable = Environment.GetEnvironmentVariable(FingerprintVariable);
            if (!string.IsNullOrEmpty(fromVariable))
            {
                if (!File.Exists(fromVariable))
                {
                    Assert.Inconclusive(FingerprintVariable + " apunta a un archivo que no existe: " + fromVariable);
                }

                return fromVariable;
            }

            foreach (string name in new[] { "Docs/HUELLA_LEGADO.json", "Docs/HUELLA_LEGADO.sha256" })
            {
                string path = Path.Combine(RootOrFail(), name);
                if (File.Exists(path))
                {
                    return path;
                }
            }

            Assert.Inconclusive("Falta la huella del legado: Docs/HUELLA_LEGADO.json (huella_legado.py tomar) o "
                + "Docs/HUELLA_LEGADO.sha256 (+ _volatiles.txt y _toques.txt), tomada al cerrar la ola 0.");
            return null;
        }

        /// <summary>Formato de huella_legado.py: {"archivos": {ruta: sha1}, "volatiles": [...]}, Assets/Packages/ProjectSettings.</summary>
        private static void CompareJsonFingerprint(string project, string reference, List<string> violations)
        {
            var document = MiniJson.Parse(File.ReadAllText(reference)) as Dictionary<string, object>;
            var files = document != null && document.TryGetValue("archivos", out object a) ? a as Dictionary<string, object> : null;
            if (files == null)
            {
                violations.Add(Path.GetFileName(reference) + ": no tiene \"archivos\"");
                return;
            }

            var volatiles = new List<Regex>();
            if (document.TryGetValue("volatiles", out object v) && v is List<object> list)
            {
                foreach (object item in list)
                {
                    if (item is string pattern)
                    {
                        volatiles.Add(Glob(pattern));
                    }
                }
            }

            var expected = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, object> pair in files)
            {
                expected[pair.Key] = pair.Value as string ?? string.Empty;
            }

            Dictionary<string, string> actual = HashLegacy(project, SHA1.Create());
            CompareFingerprints(expected, actual, volatiles, DeclaredTouches(), violations);
        }

        /// <summary>Formato de S00 (sha256sum): "hash  ruta" por línea; volátiles y toques en _volatiles.txt y _toques.txt.</summary>
        private static void CompareSha256Fingerprint(string project, string reference, List<string> violations)
        {
            var expected = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string line in File.ReadAllLines(reference))
            {
                int split = line.IndexOf("  ", StringComparison.Ordinal);
                if (split == 64)
                {
                    string path = line.Substring(66).Replace('\\', '/');
                    if (IsLegacyScope(path))
                    {
                        expected[path] = line.Substring(0, 64);
                    }
                }
            }

            // Los toques del archivo se suman a los volátiles: los dos son "puede cambiar".
            string stem = Path.Combine(Path.GetDirectoryName(reference), Path.GetFileNameWithoutExtension(reference));
            List<Regex> allowed = GlobFile(stem + "_volatiles.txt");
            allowed.AddRange(GlobFile(stem + "_toques.txt"));
            Dictionary<string, string> actual = HashLegacy(project, SHA256.Create());
            CompareFingerprints(expected, actual, allowed, DeclaredTouches(), violations);
        }

        private static void CompareFingerprints(Dictionary<string, string> expected, Dictionary<string, string> actual,
            List<Regex> volatiles, HashSet<string> touches, List<string> violations)
        {
            foreach (KeyValuePair<string, string> pair in expected)
            {
                if (IsTouchOrVolatile(pair.Key, volatiles, touches))
                {
                    continue;
                }

                if (!actual.TryGetValue(pair.Key, out string hash))
                {
                    violations.Add("BORRADO  " + pair.Key);
                }
                else if (!string.Equals(hash, pair.Value, StringComparison.OrdinalIgnoreCase))
                {
                    violations.Add("CAMBIADO " + pair.Key);
                }
            }

            foreach (string path in actual.Keys)
            {
                if (!expected.ContainsKey(path) && !IsTouchOrVolatile(path, volatiles, touches))
                {
                    violations.Add("NUEVO    " + path);
                }
            }

            violations.Sort(StringComparer.Ordinal);
        }

        private static bool IsTouchOrVolatile(string path, List<Regex> volatiles, HashSet<string> touches)
        {
            if (touches.Contains(path))
            {
                return true;
            }

            foreach (Regex pattern in volatiles)
            {
                if (pattern.IsMatch(path))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>T-1 a T-3 del anexo D SP, 8 (T-4 sólo si se agrega a los volátiles con el visto bueno del usuario).</summary>
        private static HashSet<string> DeclaredTouches()
        {
            return new HashSet<string>(StringComparer.Ordinal)
            {
                "ProjectSettings/ProjectSettings.asset",
                "Packages/manifest.json",
                "Packages/packages-lock.json",
                "Assets/Settings/PC_RPAsset.asset",
                "Assets/Settings/Mobile_RPAsset.asset",
            };
        }

        /// <summary>Lo del juego que cuenta para la huella: Assets (sin E_VFX, TextMesh Pro ni Validacion~), Packages, ProjectSettings.</summary>
        private static bool IsLegacyScope(string path)
        {
            string low = path.ToLowerInvariant();
            if (!(low.StartsWith("assets/", StringComparison.Ordinal) || low.StartsWith("packages/", StringComparison.Ordinal)
                || low.StartsWith("projectsettings/", StringComparison.Ordinal)))
            {
                return false;
            }

            // InitTestScene*.unity: escena temporal que el Test Framework crea en Assets/ mientras corren pruebas de Play.
            return !(low.StartsWith("assets/e_vfx/", StringComparison.Ordinal) || low == "assets/e_vfx.meta"
                || low.StartsWith("assets/textmesh pro/", StringComparison.Ordinal) || low == "assets/textmesh pro.meta"
                || low.StartsWith("assets/validacion~/", StringComparison.Ordinal)
                || low.StartsWith("assets/inittestscene", StringComparison.Ordinal));
        }

        private static Dictionary<string, string> HashLegacy(string project, HashAlgorithm algorithm)
        {
            var hashes = new Dictionary<string, string>(StringComparer.Ordinal);
            using (algorithm)
            {
                foreach (string root in new[] { "Assets", "Packages", "ProjectSettings" })
                {
                    string folder = Path.Combine(project, root);
                    if (!Directory.Exists(folder))
                    {
                        continue;
                    }

                    foreach (string file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
                    {
                        string relative = RelativeTo(project, file);
                        if (!IsLegacyScope(relative))
                        {
                            continue;
                        }

                        using (FileStream stream = File.OpenRead(file))
                        {
                            hashes[relative] = Hex(algorithm.ComputeHash(stream));
                        }
                    }
                }
            }

            return hashes;
        }

        private static string Hex(byte[] bytes)
        {
            var text = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                text.Append(b.ToString("x2"));
            }

            return text.ToString();
        }

        /// <summary>Patrón fnmatch (como el de las herramientas de Python: '*' cruza '/') a expresión regular.</summary>
        private static Regex Glob(string pattern)
        {
            string body = Regex.Escape(pattern.Trim().Replace('\\', '/')).Replace(@"\*", ".*").Replace(@"\?", ".");
            return new Regex("^" + body + "$", RegexOptions.CultureInvariant);
        }

        private static List<Regex> GlobFile(string path)
        {
            var patterns = new List<Regex>();
            if (File.Exists(path))
            {
                foreach (string line in File.ReadAllLines(path))
                {
                    string trimmed = line.Trim().TrimStart('﻿');
                    if (trimmed.Length > 0 && !trimmed.StartsWith("#", StringComparison.Ordinal))
                    {
                        patterns.Add(Glob(trimmed));
                    }
                }
            }

            return patterns;
        }

        /// <summary>GUID (32 hex) de cada .meta de Assets/E_VFX/** y de Assets/E_VFX.meta, con la ruta del asset.</summary>
        private static Dictionary<string, string> OurGuids(string assets)
        {
            var guids = new Dictionary<string, string>(StringComparer.Ordinal);
            var guid = new Regex(@"^guid:\s*([0-9a-f]{32})\s*$", RegexOptions.Multiline | RegexOptions.CultureInvariant);
            var metas = new List<string>();
            string folder = Path.Combine(assets, "E_VFX");
            if (Directory.Exists(folder))
            {
                metas.AddRange(Directory.GetFiles(folder, "*.meta", SearchOption.AllDirectories));
            }

            string rootMeta = Path.Combine(assets, "E_VFX.meta");
            if (File.Exists(rootMeta))
            {
                metas.Add(rootMeta);
            }

            foreach (string meta in metas)
            {
                Match match = guid.Match(File.ReadAllText(meta));
                if (match.Success)
                {
                    guids[match.Groups[1].Value] = RelativeTo(Path.GetDirectoryName(assets), meta.Substring(0, meta.Length - 5));
                }
            }

            return guids;
        }

        /// <summary>Lo nuestro que aparece en una escena (texto YAML o binaria).</summary>
        private static List<string> SceneLeaks(byte[] scene, Dictionary<string, string> ours)
        {
            var problems = new List<string>();
            byte[] prefix = Encoding.ASCII.GetBytes(ObjectPrefix);
            if (IndexOf(scene, prefix, 0) >= 0)
            {
                problems.Add("contiene un nombre " + ObjectPrefix + "…");
            }

            bool text = scene.Length >= 5 && scene[0] == (byte)'%' && scene[1] == (byte)'Y' && scene[2] == (byte)'A';
            if (text)
            {
                var reference = new Regex(@"guid:\s*([0-9a-f]{32})", RegexOptions.CultureInvariant);
                foreach (Match match in reference.Matches(Encoding.UTF8.GetString(scene)))
                {
                    if (ours.TryGetValue(match.Groups[1].Value, out string asset))
                    {
                        problems.Add("referencia " + asset + " (" + match.Groups[1].Value + ")");
                    }
                }

                return problems;
            }

            // Binaria: cada GUID son 16 bytes con los dos nibbles de cada byte invertidos. Se busca por los primeros 8.
            var byHead = new Dictionary<ulong, List<KeyValuePair<byte[], string>>>();
            foreach (KeyValuePair<string, string> pair in ours)
            {
                byte[] encoded = BinaryGuid(pair.Key);
                ulong head = BitConverter.ToUInt64(encoded, 0);
                if (!byHead.TryGetValue(head, out List<KeyValuePair<byte[], string>> bucket))
                {
                    bucket = new List<KeyValuePair<byte[], string>>();
                    byHead.Add(head, bucket);
                }

                bucket.Add(new KeyValuePair<byte[], string>(encoded, pair.Value + " (" + pair.Key + ")"));
            }

            var reported = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i + 16 <= scene.Length; i++)
            {
                if (!byHead.TryGetValue(BitConverter.ToUInt64(scene, i), out List<KeyValuePair<byte[], string>> bucket))
                {
                    continue;
                }

                foreach (KeyValuePair<byte[], string> candidate in bucket)
                {
                    if (MatchesAt(scene, candidate.Key, i) && reported.Add(candidate.Value))
                    {
                        problems.Add("referencia " + candidate.Value);
                    }
                }
            }

            return problems;
        }

        /// <summary>GUID de texto a como lo guarda una escena binaria: hex a bytes con los nibbles de cada byte invertidos.</summary>
        private static byte[] BinaryGuid(string hex)
        {
            var bytes = new byte[16];
            for (int i = 0; i < 16; i++)
            {
                bytes[i] = Convert.ToByte(new string(new[] { hex[2 * i + 1], hex[2 * i] }), 16);
            }

            return bytes;
        }

        private static int IndexOf(byte[] data, byte[] pattern, int start)
        {
            for (int i = start; i + pattern.Length <= data.Length; i++)
            {
                if (MatchesAt(data, pattern, i))
                {
                    return i;
                }
            }

            return -1;
        }

        private static bool MatchesAt(byte[] data, byte[] pattern, int at)
        {
            if (at < 0 || at + pattern.Length > data.Length)
            {
                return false;
            }

            for (int j = 0; j < pattern.Length; j++)
            {
                if (data[at + j] != pattern[j])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
