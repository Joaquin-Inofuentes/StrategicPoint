using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SP.Mil.Geo.Controlador;
using SP.Mil.Geo.Modelo;
using SP.Mil.Geo.Pruebas;
using SP.Mil.Geo.Vista;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        const string ArchivoDeConteoGeo = "Assets/_Project/Resources/Mil/Geo/conteo.txt";
        public const string IndiceDeAtlasGeo = "Docs/FASE_MIL/geo/atlas_indice.txt";
        static List<Medida> medidasGeo;
        static Dictionary<string, List<string>> instanciasGeo;

        static CatalogoGeo CatalogoMilGeo { get { FuenteDeFichas.Conectar(); return CatalogoGeo.Actual; } }

        static List<Medida> MedidasGeo()
        {
            if (medidasGeo == null) medidasGeo = MedicionGeo.MedirTodo(CatalogoMilGeo.Todos);
            return medidasGeo;
        }

        static List<string> Tope(IEnumerable<string> fallas)
        {
            var l = fallas.ToList();
            if (l.Count > 25) { int n = l.Count; l = l.Take(25).ToList(); l.Add($"... y {n - 25} más"); }
            return l;
        }

        static List<string> FallasDeMedida(string regla) =>
            Tope(MedidasGeo().SelectMany(m => m.Fallas.Where(x => x.StartsWith(regla)).Select(x => m.Id + " " + x)));

        // Una sola pasada por Unity para todo lo que necesita objetos reales.
        static Dictionary<string, List<string>> InstanciasGeo()
        {
            if (instanciasGeo != null) return instanciasGeo;
            var r = new[] { "INST", "ROSA", "NORMALES", "PIVOTE", "COLISION" }.ToDictionary(k => k, k => new List<string>());
            var fabrica = FabricaGeo.Actual;
            int n = 0;
            foreach (var f in CatalogoMilGeo.Todos)
            {
                GameObject go = null;
                try
                {
                    go = fabrica.Crear(f.Id, Vector3.zero, Quaternion.identity);
                    if (go == null) { r["INST"].Add(f.Id + " no se creó"); continue; }
                    var b = new Bounds(); bool hay = false;
                    foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
                    {
                        var m = mf.sharedMesh;
                        foreach (var mat in mf.GetComponent<MeshRenderer>().sharedMaterials)
                            if (mat == null || mat.shader == null || mat.shader.name.Contains("InternalError")) { r["ROSA"].Add(f.Id); break; }
                        var normales = m.normals;
                        if (normales.Length != m.vertexCount || normales.Any(x => !(x.sqrMagnitude > 0.5f)) || m.vertices.Any(x => float.IsNaN(x.x + x.y + x.z) || float.IsInfinity(x.x + x.y + x.z)))
                            r["NORMALES"].Add(f.Id + " " + mf.name);
                        if (mf.name == "LOD0") { b = m.bounds; hay = true; }
                    }
                    if (!hay || Mathf.Abs(b.min.y) > 0.01f) r["PIVOTE"].Add($"{f.Id} base en y={b.min.y:0.###}");
                    var cols = go.GetComponentsInChildren<Collider>(true);
                    if (cols.Length > 3 || (f.Solida && cols.Length == 0) || cols.Any(c => c is MeshCollider)) r["COLISION"].Add($"{f.Id}: {cols.Length} colisionadores");
                    fabrica.Devolver(go);
                    if (go.activeSelf) r["INST"].Add(f.Id + " quedó activo al devolverlo");
                }
                catch (Exception e) { r["INST"].Add(f.Id + " " + e.Message.Split('\n')[0]); }
                if (++n % 100 == 0) { fabrica.Vaciar(); VistaGeo.Vaciar(); }
            }
            fabrica.Vaciar(); VistaGeo.Vaciar();
            return instanciasGeo = r;
        }

        [Coherencia("MIL-GEO-CONTEO 1000 geometrías de entorno distintas, 120 familias, medidas")]
        static List<string> MilGeoConteo()
        {
            var catalogo = CatalogoMilGeo;
            var fallas = catalogo.Errores.Take(10).ToList();
            var m = MedidasGeo();
            var texto = MedicionGeo.TextoDeConteo(m);
            if (Environment.GetCommandLineArgs().Contains("-escribirConteo")) { File.WriteAllText(ArchivoDeConteoGeo, texto); AssetDatabase.ImportAsset(ArchivoDeConteoGeo); }
            else if (!File.Exists(ArchivoDeConteoGeo) || File.ReadAllText(ArchivoDeConteoGeo).Replace("\r", "") != texto)
                fallas.Add("conteo.txt viejo (correr con -escribirConteo)");
            int distintos = m.Count(x => x.Cuenta), familias = m.Where(x => x.Cuenta).Select(x => x.Familia).Distinct().Count();
            int variantes = m.Count(x => x.Fallas.Count == 0 && x.Confundido != null), mal = m.Count(x => x.Fallas.Count > 0);
            UnityEngine.Debug.Log($"[MilGeo] candidatos={m.Count} distintos={distintos} variantes={variantes} fallan={mal} familias={familias}");
            if (distintos < 1000) fallas.Add($"distintos {distintos} de 1000 (candidatos {m.Count}, variantes {variantes}, fallan {mal})");
            if (familias < 120) fallas.Add($"familias {familias} de 120");
            return fallas;
        }

        [Coherencia("MIL-GEO-INST se crea y se devuelve sin excepciones")]
        static List<string> MilGeoInst() => Tope(InstanciasGeo()["INST"]);
        [Coherencia("MIL-GEO-ROSA ningún material sin shader")]
        static List<string> MilGeoRosa() => Tope(InstanciasGeo()["ROSA"]);
        [Coherencia("MIL-GEO-NORMALES posiciones y normales finitas y no nulas")]
        static List<string> MilGeoNormales() => Tope(InstanciasGeo()["NORMALES"].Concat(FallasDeMedida("NORMALES")));
        [Coherencia("MIL-GEO-PIVOTE base en y=0")]
        static List<string> MilGeoPivote() => Tope(InstanciasGeo()["PIVOTE"]);
        [Coherencia("MIL-GEO-COLISION simple, hasta 3 primitivas")]
        static List<string> MilGeoColision() => Tope(InstanciasGeo()["COLISION"].Concat(FallasDeMedida("COLISION")));
        [Coherencia("MIL-GEO-TOPE triángulos, materiales y tamaño dentro de presupuesto")]
        static List<string> MilGeoTope() => FallasDeMedida("TOPE");
        [Coherencia("MIL-GEO-COSTO armar en 2 ms de mediana")]
        static List<string> MilGeoCosto()
        {
            var reloj = new Stopwatch();
            double Armar(FichaGeo f)
            {
                reloj.Restart();
                var (malla, _) = VistaGeo.Malla(f.Id, ArmadoGeo.Construir(f, 1).Lods[0]);
                reloj.Stop();
                UnityEngine.Object.DestroyImmediate(malla);
                return reloj.Elapsed.TotalMilliseconds;
            }
            double mediana = MedicionEstable.Mediana(
                () => { foreach (var f in CatalogoMilGeo.Todos.Take(100)) Armar(f); },
                () => CatalogoMilGeo.Todos.Select(Armar).ToList(), out var detalle);
            VistaGeo.Vaciar();
            UnityEngine.Debug.Log($"[MilGeo] armar LOD0: mediana {mediana:0.00} ms ({detalle})");
            return mediana <= 2.0 ? new List<string>() : new List<string> { $"mediana de armado {mediana:0.00} ms (máx. 2; {detalle})" };
        }

        [Coherencia("MIL-GEO-NIVEL curvas, detalle, LOD y mediana de triángulos ≥2× el kit anterior")]
        static List<string> MilGeoNivel()
        {
            var fallas = FallasDeMedida("NIVEL").Concat(FallasDeMedida("FLOTA")).ToList();
            var kit = new List<int>();
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project/Prefabs/Escena" }))
            {
                var p = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                int t = p.GetComponentsInChildren<MeshFilter>(true).Where(x => x.sharedMesh != null)
                    .Sum(x => Enumerable.Range(0, x.sharedMesh.subMeshCount).Sum(s => (int)x.sharedMesh.GetIndexCount(s) / 3));
                if (t > 0) kit.Add(t);
            }
            kit.Sort();
            var nuestros = MedidasGeo().Where(x => x.Cuenta).Select(x => x.Triangulos[0]).OrderBy(x => x).ToList();
            if (kit.Count == 0 || nuestros.Count == 0) { fallas.Add("sin muestra para comparar"); return fallas; }
            int mk = kit[kit.Count / 2], mn = nuestros[nuestros.Count / 2];
            UnityEngine.Debug.Log($"[MilGeo] mediana de triángulos: kit anterior {mk} ({kit.Count} prefabs), Mil {mn}");
            if (mn < mk * 2) fallas.Add($"mediana {mn} < 2× la del kit ({mk})");
            return fallas;
        }

        [Coherencia("MIL-GEO-POOL 200 ciclos sin crecer")]
        static List<string> MilGeoPool()
        {
            var fallas = new List<string>();
            var ids = CatalogoMilGeo.Todos.Take(20).Select(f => f.Id).ToList();
            var fabrica = FabricaGeo.Actual;
            fabrica.Vaciar();
            Func<int> contar = () => Resources.FindObjectsOfTypeAll<PiezaGeo>().Length;
            foreach (var id in ids) fabrica.Devolver(fabrica.Crear(id, Vector3.zero, Quaternion.identity));
            int antes = contar();
            for (int i = 0; i < 200; i++) fabrica.Devolver(fabrica.Crear(ids[i % ids.Count], Vector3.right * i, Quaternion.identity));
            if (contar() != antes) fallas.Add($"las instancias crecieron de {antes} a {contar()}");
            fabrica.Vaciar();
            return fallas;
        }

        [Coherencia("MIL-GEO-ATLAS cada distinto aparece en su atlas")]
        static List<string> MilGeoAtlas()
        {
            var en = File.Exists(IndiceDeAtlasGeo) ? new HashSet<string>(File.ReadAllLines(IndiceDeAtlasGeo)) : new HashSet<string>();
            var faltan = MedidasGeo().Where(m => m.Cuenta && !en.Contains(m.Id)).Select(m => m.Id).ToList();
            return faltan.Count == 0 ? new List<string>() : new List<string> { $"{faltan.Count} sin atlas, p. ej. {faltan[0]}" };
        }

        [Coherencia("MIL-GEO-MVC Modelo, Vista y Controlador separados")]
        static List<string> MilGeoMvc()
        {
            var fallas = new List<string>();
            const string raiz = "Assets/_Project/Scripts/Mil";
            foreach (var ruta in Directory.GetFiles(raiz, "*.cs", SearchOption.AllDirectories))
            {
                var r = ruta.Replace('\\', '/');
                if (r.Contains("/Editor/")) continue;
                var codigo = Regex.Replace(File.ReadAllText(r), "//.*", "");
                if (r.Contains("/Modelo/") && codigo.Contains("UnityEngine")) fallas.Add(r + ": el Modelo usa UnityEngine");
                if (r.Contains("/Vista/") && Regex.IsMatch(codigo, @"\.Controlador\b|SP\.(Combat|Vehicles|Player|Ai)\b|\bPhysics\.")) fallas.Add(r + ": la Vista toca Controlador, juego o física");
                if (!r.Contains("/Controlador/") && Regex.IsMatch(codigo, @"[:,]\s*(IPoolable|IInteractable|IWeapon|IConBando|IEstadoGuardable)\b")) fallas.Add(r + ": interfaz de juego fuera del Controlador");
            }
            return fallas;
        }
    }
}
