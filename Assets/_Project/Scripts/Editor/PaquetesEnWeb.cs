using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SP.Core;

namespace SP.EditorTools
{
    // Arma los archivos que la version web baja aparte (ver PaquetesWeb). En el arranque quedan el menu, la pantalla de carga y
    // lo que se usa en todos lados. Solo mueve archivos mientras dura el build; BuildWeb los devuelve.
    static class PaquetesEnWeb
    {
        sealed class Grupo { public string nombre, raiz = Raiz; public bool deFondo; public string[] carpetas, extensiones; }
        // Lo que suena con solo mirar el menu: queda en el arranque.
        static readonly string[] SonidosDelMenu = { "UiClick", "UiHover", "RadialOpen", "RadialTick", "RadialConfirm", "RadialCancel", "Logro", "ObjetivoCumplido", "CompraRechazada" };

        const string Raiz = "Assets/_Project/Resources/", Variantes = "Assets/_Project/Resources/VariantesWeb";
        static readonly string[] EnElArranque = { "SC_MainMenu", "SC_Loading" };
        static readonly string[] MusicaDelMenu = { "menu", "selector" };

        // El orden es el de bajada. "deFondo": empieza con el menu a la vista.
        static readonly Grupo[] Grupos =
        {
            new Grupo { nombre = "sonidos", deFondo = true, carpetas = new[] { "Audio/Propio/", "Audio/Sfx/", "Audio/Heli/" }, extensiones = new[] { ".ogg", ".wav" } },
            new Grupo { nombre = "historia", deFondo = true, carpetas = new[] { "Audio/Historia/", "Audio/Cine/" }, extensiones = new[] { ".ogg", ".wav" } },
            new Grupo { nombre = "apoyo", deFondo = true, carpetas = new[] { "Ayudas/", "UI/Impactos/" }, extensiones = new[] { ".png", ".jpg" } },
            new Grupo { nombre = "voces", deFondo = true, carpetas = new[] { "Audio/Voces/", "Audio/Zombis/" }, extensiones = new[] { ".ogg", ".wav" } },
            new Grupo { nombre = "musica", deFondo = true, carpetas = new[] { "Audio/Usuario/", "Audio/Music/" }, extensiones = new[] { ".ogg", ".wav" } },
        };
        // Lo que usan todos los niveles y no el menu: va con "comun", asi no se repite lo que ya comparten las escenas.
        static readonly Grupo Tropa = new Grupo { nombre = "comun", deFondo = true, carpetas = new[] { "Soldados/", "Weapons/", "Pickups/", "Campana/", "Mil/", "Minimapas/" },
            extensiones = new[] { ".prefab", ".mat", ".asset", ".controller", ".png" } };
        // Los efectos (sombreadores, mallas, sonidos) cuelgan de un solo prefab que se pide al entrar a un nivel.
        const string RaizDeEfectos = "Assets/E_VFX/Final/Integration/SP/Resources/";
        static readonly Grupo Efectos = new Grupo { nombre = "comun", raiz = RaizDeEfectos, carpetas = new[] { "VFXFinal/" }, extensiones = new[] { ".prefab" } };
        // Una "carpeta" que no existe vale como principio del nombre.
        static readonly Grupo Cursada = new Grupo { nombre = "comun", raiz = "Assets/E_VFX/Cursada/Resources/", carpetas = new[] { "VFXF_Cursada" }, extensiones = new[] { ".asset", ".shader" } };
        // Lo que un nivel espera en su pantalla de carga ademas de lo suyo. La musica no: entra cuando llega.
        static readonly string[] ParaTodoNivel = { "comun", "sonidos", "historia", "apoyo", "voces" };

        public static string Manifiesto { get; private set; }
        public static string[] EscenasDelArranque => EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes).Where(e => EnElArranque.Contains(Path.GetFileNameWithoutExtension(e))).ToArray();
        static string Temporal => Path.GetFullPath("Temp/PaquetesWeb");

        // Arma todo en Temp y devuelve lo movido de Resources (de, a) para que BuildWeb lo restaure.
        public static IndiceDePaquetes Armar(List<(string de, string a)> movidos)
        {
            var indice = new IndiceDePaquetes();
            var armado = new List<AssetBundleBuild>();
            foreach (var g in Grupos) armado.Add(Sacar(g, movidos));
            var tropa = Sacar(Tropa, movidos);
            foreach (var efectos in new[] { Sacar(Efectos, movidos), Sacar(Cursada, movidos) })
            {
                tropa.assetNames = tropa.assetNames.Concat(efectos.assetNames).ToArray(); tropa.addressableNames = tropa.addressableNames.Concat(efectos.addressableNames).ToArray();
            }
            CieloDeFabricaEnWeb.Crear();
            tropa.assetNames = tropa.assetNames.Append(CieloDeFabricaEnWeb.Copia).ToArray(); tropa.addressableNames = tropa.addressableNames.Append("cielo_de_fabrica").ToArray();
            AssetDatabase.Refresh();

            var escenas = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes).Where(e => !EnElArranque.Contains(Path.GetFileNameWithoutExtension(e))).ToArray();
            var niveles = Agrupar(escenas);
            var usos = new Dictionary<string, int>();
            foreach (var n in niveles)
                foreach (var d in AssetDatabase.GetDependencies(n.Value.ToArray(), true).Where(Empaquetable)) { usos.TryGetValue(d, out int u); usos[d] = u + 1; }
            var yaPuestos = new HashSet<string>(armado.SelectMany(a => a.assetNames).Concat(tropa.assetNames));
            var comunes = usos.Where(u => u.Value > 1 && !yaPuestos.Contains(u.Key)).Select(u => u.Key).OrderBy(x => x, System.StringComparer.Ordinal).ToArray();
            armado.Add(new AssetBundleBuild { assetBundleName = "comun", assetNames = tropa.assetNames.Concat(comunes).ToArray(),
                addressableNames = tropa.addressableNames.Concat(comunes).ToArray() });
            foreach (var n in niveles) armado.Add(new AssetBundleBuild { assetBundleName = n.Key, assetNames = n.Value.ToArray() });
            PonerVariantes(usos.Keys.Concat(AssetDatabase.GetDependencies(tropa.assetNames, true)));

            if (Directory.Exists(Temporal)) Directory.Delete(Temporal, true);
            Directory.CreateDirectory(Temporal);
            var m = BuildPipeline.BuildAssetBundles(Temporal, armado.ToArray(), BuildAssetBundleOptions.StrictMode | BuildAssetBundleOptions.DisableWriteTypeTree, BuildTarget.WebGL);
            if (m == null) throw new System.Exception("no se pudieron armar los paquetes web");
            Manifiesto = Temporal + "/" + Path.GetFileName(Temporal) + ".manifest";

            foreach (var g in Grupos) indice.paquetes.Add(Ficha(m, g.nombre, g.deFondo, g.carpetas));
            indice.paquetes.Insert(1, Ficha(m, "comun", true, Tropa.carpetas.Concat(Efectos.carpetas).Concat(Cursada.carpetas).ToArray()));
            foreach (var n in niveles)
            {
                indice.paquetes.Add(Ficha(m, n.Key, false));
                foreach (var e in n.Value)
                    indice.niveles.Add(new IndiceDePaquetes.Nivel { escena = Path.GetFileNameWithoutExtension(e), paquetes = ParaTodoNivel.Concat(new[] { n.Key }).ToList() });
            }
            return indice;
        }

        static IndiceDePaquetes.Paquete Ficha(AssetBundleManifest m, string nombre, bool deFondo, string[] carpetas = null) => new IndiceDePaquetes.Paquete
        {
            nombre = nombre, deFondo = deFondo, archivo = nombre + "-" + m.GetAssetBundleHash(nombre).ToString().Substring(0, 10) + ".paquete",
            bytes = new FileInfo(Temporal + "/" + nombre).Length, carpetas = (carpetas ?? new string[0]).ToList()
        };

        public static void Copiar(IndiceDePaquetes indice, string salida)
        {
            string destino = salida + "/StreamingAssets/paquetes";
            if (Directory.Exists(destino)) Directory.Delete(destino, true);
            Directory.CreateDirectory(destino);
            foreach (var p in indice.paquetes) File.Copy(Temporal + "/" + p.nombre, destino + "/" + p.archivo);
            File.WriteAllText(destino + "/indice.json", JsonUtility.ToJson(indice, true));
            Debug.Log("[PaquetesEnWeb] " + string.Join(", ", indice.paquetes.Select(p => $"{p.nombre} {p.bytes / 1048576f:0.0} MB")));
        }

        // Cada escena es un paquete. La Operacion abre otras tres encima: van juntas.
        static SortedDictionary<string, List<string>> Agrupar(string[] escenas)
        {
            var r = new SortedDictionary<string, List<string>>(System.StringComparer.Ordinal);
            foreach (var e in escenas)
            {
                string n = Path.GetFileNameWithoutExtension(e).ToLowerInvariant();
                if (n.StartsWith("sc_operacion_")) n = "sc_operacion";
                string k = "nivel-" + n;
                if (!r.TryGetValue(k, out var l)) r[k] = l = new List<string>();
                l.Add(e);
            }
            return r;
        }

        static bool Empaquetable(string ruta)
        {
            if (!ruta.StartsWith("Assets/") && !ruta.StartsWith("Packages/")) return false;
            string x = Path.GetExtension(ruta).ToLowerInvariant();
            return x != ".cs" && x != ".dll" && x != ".asmdef" && x != ".unity" && x != ".hlsl" && x != ".cginc" && !ruta.EndsWith("LightingData.asset") && !ruta.Contains("/Editor/");
        }

        static AssetBundleBuild Sacar(Grupo g, List<(string de, string a)> movidos)
        {
            var archivos = new List<string>(); var nombres = new List<string>();
            foreach (var c in g.carpetas)
            {
                bool carpeta = Directory.Exists(g.raiz + c);
                if (!carpeta && !Directory.Exists(Path.GetDirectoryName(g.raiz + c))) continue;
                foreach (var f in Directory.GetFiles(carpeta ? g.raiz + c : Path.GetDirectoryName(g.raiz + c), carpeta ? "*" : Path.GetFileName(c) + "*", SearchOption.AllDirectories).Select(x => x.Replace('\\', '/')).OrderBy(x => x, System.StringComparer.Ordinal))
                {
                    if (!g.extensiones.Contains(Path.GetExtension(f).ToLowerInvariant())) continue;
                    if (c == "Audio/Usuario/" && MusicaDelMenu.Any(m => Path.GetFileName(f).StartsWith(m))) continue;
                    if (g.nombre == "sonidos" && f.Split('/').Any(SonidosDelMenu.Contains)) continue;
                    string a = Destino(f, g.raiz);
                    Directory.CreateDirectory(Path.GetDirectoryName(a));
                    Mover(f, a); movidos.Add((f, a));
                    // El minimapa se pide por su prefab; la imagen y el material de igual nombre entran detras de el.
                    if (c == "Minimapas/" && !f.EndsWith(".prefab")) continue;
                    archivos.Add(a); nombres.Add(Path.ChangeExtension(f.Substring(g.raiz.Length), null).ToLowerInvariant());
                }
            }
            return new AssetBundleBuild { assetBundleName = g.nombre, assetNames = archivos.ToArray(), addressableNames = nombres.ToArray() };
        }

        static string Destino(string f, string raiz) => "Assets/_Project/FueraDelArranqueWeb/" + f.Substring(raiz.Length);
        static void Mover(string de, string a) { File.Move(de, a); if (File.Exists(de + ".meta")) File.Move(de + ".meta", a + ".meta"); }

        public static void Devolver(List<(string de, string a)> movidos)
        {
            foreach (var (de, a) in movidos) if (File.Exists(a) && !File.Exists(de)) Mover(a, de);
            AssetDatabase.DeleteAsset("Assets/_Project/FueraDelArranqueWeb");
            AssetDatabase.DeleteAsset(Variantes);
            AssetDatabase.Refresh();
        }

        // Los materiales hechos por codigo (Shader.Find) usan variantes que en el arranque solo entran si algun material las pide:
        // va uno vacio por cada combinacion de sombreador y palabras que usan los niveles.
        static void PonerVariantes(IEnumerable<string> rutas)
        {
            AssetDatabase.DeleteAsset(Variantes);
            Directory.CreateDirectory(Variantes); AssetDatabase.Refresh();
            var vistas = new HashSet<string>();
            foreach (var ruta in rutas.Where(r => r.EndsWith(".mat") && !r.StartsWith("Assets/E_VFX/")).Distinct())
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
                if (m == null || m.shader == null) continue;
                var palabras = m.shaderKeywords.OrderBy(x => x, System.StringComparer.Ordinal).ToArray();
                if (!vistas.Add(m.shader.name + "|" + string.Join(" ", palabras))) continue;
                AssetDatabase.CreateAsset(new Material(m.shader) { shaderKeywords = palabras, enableInstancing = m.enableInstancing }, Variantes + "/v" + vistas.Count + ".mat");
            }
            Debug.Log($"[PaquetesEnWeb] variantes de sombreador para el arranque: {vistas.Count}");
        }
    }
}
