using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SP.EditorTools
{
    // Build para navegador (WebGL), pensado para subir a una pagina de juegos: comprimido con gzip y con el descompresor de respaldo,
    // para que ande en cualquier servidor sin configurar cabeceras. Los ajustes del proyecto quedan como estaban.
    // El recorte de codigo es medio y Assets/_Project/link.xml deja entero lo nuestro: el juego busca clases por reflexion (fuentes
    // de fichas, catalogos) y sin eso no llegan al navegador ("no hay ninguna IFuenteDeFichas" al abrir el menu).
    // Las excepciones lanzadas a mano se dejan atrapables: hay codigo que cuenta con sus try/catch.
    //   -executeMethod SP.EditorTools.BuildWeb.Construir -salida ruta/carpeta [-simbolos] [-entero] [-brotli]
    // -simbolos deja los nombres de las funciones dentro del wasm, para ver en el depurador del navegador donde se traba algo.
    public static class BuildWeb
    {
        public static void Construir()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-salida");
            var salida = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Builds/WebGL";
            var compresion = PlayerSettings.WebGL.compressionFormat;
            string calidades = SacarCalidadDePc();
            bool respaldo = PlayerSettings.WebGL.decompressionFallback;
            bool datos = PlayerSettings.WebGL.dataCaching;
            var excepciones = PlayerSettings.WebGL.exceptionSupport;
            var recorte = PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.WebGL);
            string optimizacion = EditorUserBuildSettings.GetPlatformSettings("WebGL", "CodeOptimization");
            bool wasm2023 = PlayerSettings.WebGL.wasm2023;
            int ancho = PlayerSettings.defaultWebScreenWidth, alto = PlayerSettings.defaultWebScreenHeight;
            var simbolos = PlayerSettings.WebGL.debugSymbolMode;
            bool bloquesPropios = PlayerSettings.GetOverrideShaderChunkSettingsForPlatform(BuildTarget.WebGL);
            int bloqueMb = PlayerSettings.GetShaderChunkSizeInMBForPlatform(BuildTarget.WebGL), bloques = PlayerSettings.GetShaderChunkCountForPlatform(BuildTarget.WebGL);
            var ok = false;
            var apartados = new System.Collections.Generic.List<(string de, string a)>();
            var aparte = new System.Collections.Generic.List<(string de, string a)>();
            var urp = new System.Collections.Generic.List<(string ruta, string antes)>();
            bool entero = System.Array.IndexOf(args, "-entero") >= 0;   // todo en el arranque, sin paquetes
            string graficos = ConservarNieblaYLuzHorneada();
            try
            {
                apartados = ApartarVariantesNoElegidas();
                SelloDelBuild.Poner();
                urp = SobrantesDeUrpEnWeb.Sacar();
                PlayerSettings.WebGL.compressionFormat = System.Array.IndexOf(args, "-brotli") >= 0 ? WebGLCompressionFormat.Brotli : WebGLCompressionFormat.Gzip;
                PlayerSettings.WebGL.decompressionFallback = true;
                PlayerSettings.WebGL.dataCaching = true;
                // "-trazas": errores con la linea exacta (mas pesado y lento; solo para investigar).
                PlayerSettings.WebGL.exceptionSupport = System.Array.IndexOf(args, "-trazas") >= 0 ? WebGLExceptionSupport.FullWithStacktrace : WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
                PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.High);
                EditorUserBuildSettings.SetPlatformSettings("WebGL", "CodeOptimization", "disksizelto");   // programa lo mas chico posible
                PlayerSettings.WebGL.wasm2023 = true;   // instrucciones que todos los navegadores traen desde 2022-2023; las excepciones salen mas cortas
                PlayerSettings.defaultWebScreenWidth = 1280;
                PlayerSettings.defaultWebScreenHeight = 720;
                PlayerSettings.WebGL.debugSymbolMode = System.Array.IndexOf(args, "-simbolos") >= 0 ? WebGLDebugSymbolMode.Embedded : WebGLDebugSymbolMode.Off;
                // Memoria en el navegador: sin limite, al cargar el primer material Unity expande TODAS las variantes del sombreador
                // Lit (62 MB comprimidos) y la memoria del juego salta de 256 MB a 2 GB antes del menu, pegada al tope: caidas por
                // falta de memoria en escritorio y, en un celular, ni arranca. Con bloques chicos y un tope de bloques expandidos a la
                // vez, las variantes se expanden a medida que se usan. Medido con -bloquemb y -bloques (ver coordinador_fase3.md).
                PlayerSettings.SetOverrideShaderChunkSettingsForPlatform(BuildTarget.WebGL, true);
                PlayerSettings.SetShaderChunkSizeInMBForPlatform(BuildTarget.WebGL, Entero(args, "-bloquemb", 4));
                PlayerSettings.SetShaderChunkCountForPlatform(BuildTarget.WebGL, Entero(args, "-bloques", 4));
                var indice = entero ? null : PaquetesEnWeb.Armar(aparte);
                var s = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = entero ? EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes) : PaquetesEnWeb.EscenasDelArranque,
                    assetBundleManifestPath = entero ? null : PaquetesEnWeb.Manifiesto,
                    locationPathName = salida,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None
                }).summary;
                ok = s.result == BuildResult.Succeeded;
                if (ok && !entero) PaquetesEnWeb.Copiar(indice, salida);
                Debug.Log($"[BuildWeb] Resultado: {s.result} | Errores: {s.totalErrors} | Tamaño: {s.totalSize / (1024 * 1024)} MB | Salida: {s.outputPath}");
            }
            finally
            {
                PlayerSettings.WebGL.compressionFormat = compresion;
                PlayerSettings.WebGL.decompressionFallback = respaldo;
                PlayerSettings.WebGL.dataCaching = datos;
                PlayerSettings.WebGL.exceptionSupport = excepciones;
                PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, recorte);
                EditorUserBuildSettings.SetPlatformSettings("WebGL", "CodeOptimization", optimizacion);
                PlayerSettings.WebGL.wasm2023 = wasm2023;
                PlayerSettings.defaultWebScreenWidth = ancho;
                PlayerSettings.defaultWebScreenHeight = alto;
                PlayerSettings.WebGL.debugSymbolMode = simbolos;
                PlayerSettings.SetShaderChunkSizeInMBForPlatform(BuildTarget.WebGL, bloqueMb);
                PlayerSettings.SetShaderChunkCountForPlatform(BuildTarget.WebGL, bloques);
                PlayerSettings.SetOverrideShaderChunkSettingsForPlatform(BuildTarget.WebGL, bloquesPropios);
                SelloDelBuild.Sacar();
                SobrantesDeUrpEnWeb.Devolver(urp);
                DevolverVariantes(apartados);
                AssetDatabase.SaveAssets();
                DevolverCalidades(calidades);
                System.IO.File.WriteAllText(Graficos, graficos);
                PaquetesEnWeb.Devolver(aparte);
            }
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        // La web usa siempre la calidad 0 ("Mobile", ver WebGlOptimizador): con la de PC adentro viajaban tambien todas sus variantes.
        const string Calidades = "ProjectSettings/QualitySettings.asset";
        static string SacarCalidadDePc()
        {
            string antes = System.IO.File.ReadAllText(Calidades);
            var so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath(Calidades)[0]);
            var niveles = so.FindProperty("m_QualitySettings");
            for (int n = 1; n < niveles.arraySize; n++)
            {
                var fuera = niveles.GetArrayElementAtIndex(n).FindPropertyRelative("excludedTargetPlatforms");
                fuera.InsertArrayElementAtIndex(fuera.arraySize);
                fuera.GetArrayElementAtIndex(fuera.arraySize - 1).stringValue = NamedBuildTarget.WebGL.TargetName;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return antes;
        }

        // En automatico Unity mira solo las escenas del arranque, que no tienen niebla ni luz horneada, y sacaria esas variantes.
        const string Graficos = "ProjectSettings/GraphicsSettings.asset";
        static string ConservarNieblaYLuzHorneada()
        {
            string antes = System.IO.File.ReadAllText(Graficos);
            var so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath(Graficos)[0]);
            void Poner(string que, int v) => so.FindProperty(que).intValue = v;
            void Si(string que, bool v) => so.FindProperty(que).boolValue = v;
            Poner("m_FogStripping", 1); Si("m_FogKeepLinear", true); Si("m_FogKeepExp", false); Si("m_FogKeepExp2", true);
            Poner("m_LightmapStripping", 1); Si("m_LightmapKeepPlain", true); Si("m_LightmapKeepDirCombined", true); Si("m_LightmapKeepShadowMask", true);
            Si("m_LightmapKeepDynamicPlain", false); Si("m_LightmapKeepDynamicDirCombined", false); Si("m_LightmapKeepSubtractive", false);
            Poner("m_InstancingStripping", 2);   // todas: el terreno se dibuja por lotes y sin esas variantes el suelo no se ve
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return antes;
        }

        static void DevolverCalidades(string antes) => System.IO.File.WriteAllText(Calidades, antes);

        static int Entero(string[] args, string nombre, int porDefecto)
        {
            int i = System.Array.IndexOf(args, nombre);
            return i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int v) ? v : porDefecto;
        }

        // El banco de sonidos trae 10 variantes de cada uno (2.120 clips). Con todas, el archivo de datos del build paso de 164 a 216 MB
        // y el tope por archivo de una pagina de juegos HTML es 200 MB. Al navegador viajan solo las variantes elegidas de fabrica
        // (columna "elegidas" de indice.txt); las demas se apartan a una carpeta que Unity no mira mientras dura el build y vuelven
        // al terminar. En el juego de navegador, elegir otra variante en GALERIAS > SONIDOS deja el sonido anterior.
        const string RaizDeSonidos = "Assets/_Project/Resources/Audio/Propio", Apartado = "SonidosFueraDelBuildWeb~";

        static System.Collections.Generic.List<(string de, string a)> ApartarVariantesNoElegidas()
        {
            var movidos = new System.Collections.Generic.List<(string de, string a)>();
            DevolverLoQueQuedo();   // un build cortado pudo dejar variantes apartadas
            string indice = RaizDeSonidos + "/indice.txt";
            if (!System.IO.File.Exists(indice)) return movidos;
            foreach (var cruda in System.IO.File.ReadAllLines(indice))
            {
                var linea = cruda.Trim();
                if (linea.Length == 0 || linea[0] == '#') continue;
                var p = linea.Split('|');
                if (p.Length < 3) continue;
                var elegidas = new System.Collections.Generic.HashSet<int>();
                foreach (var n in p[2].Split(',')) if (int.TryParse(n.Trim(), out int v)) elegidas.Add(v);
                for (int v = 1; v <= 10; v++)
                {
                    if (elegidas.Contains(v)) continue;
                    string de = $"{RaizDeSonidos}/{p[0]}/v{v:00}", a = $"{Apartado}/{p[0]}/v{v:00}";
                    if (!System.IO.Directory.Exists(de)) continue;
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(a));
                    System.IO.Directory.Move(de, a);
                    if (System.IO.File.Exists(de + ".meta")) System.IO.File.Move(de + ".meta", a + ".meta");
                    movidos.Add((de, a));
                }
            }
            AssetDatabase.Refresh();
            Debug.Log($"[BuildWeb] Sonidos: {movidos.Count} variantes no elegidas quedan fuera del build de navegador");
            return movidos;
        }

        static void DevolverVariantes(System.Collections.Generic.List<(string de, string a)> movidos)
        {
            foreach (var (de, a) in movidos)
            {
                if (!System.IO.Directory.Exists(a) || System.IO.Directory.Exists(de)) continue;
                System.IO.Directory.Move(a, de);
                if (System.IO.File.Exists(a + ".meta")) System.IO.File.Move(a + ".meta", de + ".meta");
            }
            if (System.IO.Directory.Exists(Apartado)) System.IO.Directory.Delete(Apartado, true);
            if (movidos.Count > 0) AssetDatabase.Refresh();
        }

        static void DevolverLoQueQuedo()
        {
            if (!System.IO.Directory.Exists(Apartado)) return;
            var movidos = new System.Collections.Generic.List<(string de, string a)>();
            foreach (var clave in System.IO.Directory.GetDirectories(Apartado))
                foreach (var v in System.IO.Directory.GetDirectories(clave))
                    movidos.Add(($"{RaizDeSonidos}/{System.IO.Path.GetFileName(clave)}/{System.IO.Path.GetFileName(v)}", v.Replace('\\', '/')));
            DevolverVariantes(movidos);
        }
    }

    // WebGL2 no ejecuta sombreadores de computo: no viajan en el build del navegador (los del paquete de inferencia pesan 9 MB y nadie los usa).
    sealed class SinComputoEnWeb : IPreprocessComputeShaders
    {
        public int callbackOrder => int.MaxValue;
        public void OnProcessComputeShader(ComputeShader shader, string nucleo, System.Collections.Generic.IList<UnityEditor.Rendering.ShaderCompilerData> variantes)
        { if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL) variantes.Clear(); }
    }
}
