using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;
using SP.Mil.Piezas.Controlador;

namespace SP.EditorTools
{
    // Pruebas MIL-PRE-*: recorren TODO el catalogo.
    public static partial class ChecksCoherencia
    {
        public const string CarpetaMil = "Assets/_Project/Scripts/Mil/Prefabs";
        public const string CarpetaRes = "Assets/_Project/Resources/Mil/Prefabs";

        static CatalogoDePiezas MilCatalogo()
        {
            FuenteDeFichas.Registrar();
            ArmadoDePieza.Vaciar();
            return CatalogoDePiezas.Actual;
        }

        static List<string> Recortar(List<string> f)
        {
            if (f.Count <= 25) return f;
            var r = f.Take(25).ToList(); r.Add($"... y {f.Count - 25} mas"); return r;
        }

        static Conteo milConteo;
        static Conteo MilConteo() => milConteo ?? (milConteo = Conteo.Medir(MilCatalogo().Todos));

        [Coherencia("MIL-PRE-FICHAS lectura de fichas y familias")]
        public static List<string> MilPre_Fichas()
        {
            var c = MilCatalogo(); var f = new List<string>(c.Errores);
            foreach (var fam in c.Familias)
            {
                if (!RegistroDeFamilias.Todas.ContainsKey(fam)) f.Add("fichas sin clase de familia: " + fam);
                if (c.Familia(fam).Count > 15) f.Add($"familia {fam} con {c.Familia(fam).Count} (>15)");
            }
            var dup = c.Todos.GroupBy(x => x.Firma).Where(g => g.Count() > 1).Select(g => "firma repetida " + string.Join("=", g.Select(x => x.Id)));
            f.AddRange(dup);
            return Recortar(f);
        }

        // El conteo oficial. Con -escribirConteo lo guarda; sin el, falla si quedo viejo.
        [Coherencia("MIL-PRE-CONTEO distintos >= 1000 con >= 120 familias")]
        public static List<string> MilPre_Conteo()
        {
            var n = MilConteo(); var f = new List<string>();
            var ruta = CarpetaRes + "/conteo.txt";
            if (Environment.GetCommandLineArgs().Contains("-escribirConteo"))
            {
                File.WriteAllText(ruta, n.Texto());
                AssetDatabase.ImportAsset(ruta);
            }
            else if (!File.Exists(ruta) || File.ReadAllText(ruta) != n.Texto()) f.Add("conteo.txt viejo: correr con -escribirConteo");
            UnityEngine.Debug.Log($"[MIL-PRE] candidatos={n.Candidatos} distintos={n.Distintos} variantes={n.Variantes.Count} fallan={n.Fallan.Count} familias={n.Familias}");
            if (n.Distintos < 1000) f.Add($"distintos={n.Distintos} < 1000");
            if (n.Familias < 120) f.Add($"familias={n.Familias} < 120");
            if (n.FamiliasExcedidas > 0) f.Add($"{n.FamiliasExcedidas} familias con mas de 15");
            return f;
        }

        [Coherencia("MIL-PRE-CALIDAD tope, colision, pivote y tamano")]
        public static List<string> MilPre_Calidad() => Recortar(MilConteo().Fallan.Select(x => x.id + ": " + x.motivo).ToList());

        static void Limpiar(GameObject go) { if (go != null) UnityEngine.Object.DestroyImmediate(go); }

        [Coherencia("MIL-PRE-INST crear y devolver sin excepciones ni huerfanos, material y normales validos, pivote")]
        public static List<string> MilPre_Inst()
        {
            var c = MilCatalogo(); var f = new List<string>(); var fab = FabricaDePiezas.Actual; fab.Vaciar();
            int errores = 0;
            Application.LogCallback oyente = (m, s, t) => { if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) { errores++; if (errores <= 5) f.Add("log: " + m); } };
            Application.logMessageReceived += oyente;
            try
            {
                var mallasVistas = new HashSet<Mesh>();
                foreach (var ficha in c.Todos)
                {
                    int antes = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
                    GameObject go = null;
                    try
                    {
                        go = fab.Crear(ficha.Id, Vector3.zero, Quaternion.identity);
                        if (go == null) { f.Add(ficha.Id + " no se creo"); continue; }
                        var mats = new HashSet<Material>(); Bounds b = default; bool hay = false;
                        foreach (var r in go.GetComponentsInChildren<MeshRenderer>(false))
                        {
                            var mat = r.sharedMaterial;
                            if (mat == null || mat.shader == null || !mat.shader.isSupported && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null || mat.shader.name.Contains("InternalError")) f.Add(ficha.Id + " ROSA material sin shader");
                            mats.Add(mat);
                            var malla = r.GetComponent<MeshFilter>().sharedMesh;
                            if (mallasVistas.Add(malla))
                                foreach (var nor in malla.normals)
                                    if (float.IsNaN(nor.x + nor.y + nor.z) || nor.sqrMagnitude < 0.5f) { f.Add(ficha.Id + " NORMALES nulas o no finitas"); break; }
                            if (!hay) { b = r.bounds; hay = true; } else b.Encapsulate(r.bounds);
                        }
                        if (!hay) f.Add(ficha.Id + " sin renderers");
                        else if (Mathf.Abs(b.min.y) > 0.01f) f.Add($"{ficha.Id} PIVOTE base en {b.min.y:0.000}");
                        if (mats.Count > Calidad.MaterialesPorPieza) f.Add(ficha.Id + " TOPE materiales " + mats.Count);
                        var cols = go.GetComponentsInChildren<Collider>(true);
                        if (cols.Length < 1 || cols.Length > 3 || cols.Any(x => !(x is BoxCollider))) f.Add($"{ficha.Id} COLISION {cols.Length}");
                    }
                    catch (Exception e) { f.Add(ficha.Id + " excepcion " + e.Message); }
                    if (go != null) { fab.Devolver(go); }
                    fab.Vaciar();
                    ArmadoDePieza.Vaciar();
                    mallasVistas.Clear();
                    int despues = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
                    if (despues != antes) f.Add($"{ficha.Id} deja {despues - antes} objetos huerfanos");
                    if (f.Count > 40) break;
                }
            }
            finally { Application.logMessageReceived -= oyente; fab.Vaciar(); }
            return Recortar(f);
        }

        [Coherencia("MIL-PRE-POOL 200 ciclos sin crecer")]
        public static List<string> MilPre_Pool()
        {
            var c = MilCatalogo(); var f = new List<string>(); var fab = FabricaDePiezas.Actual; fab.Vaciar();
            var muestra = c.Familias.Select(x => c.Familia(x)[0]).Where(x => x.Clase != ClaseDePieza.Vehiculo).Take(40).ToList();
            foreach (var ficha in muestra) fab.Devolver(fab.Crear(ficha.Id, Vector3.zero, Quaternion.identity));
            int creadas = fab.Creadas, mallas = ArmadoDePieza.EnCache;
            int antes = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            for (int i = 0; i < 200; i++)
                foreach (var ficha in muestra) fab.Devolver(fab.Crear(ficha.Id, Vector3.zero, Quaternion.identity));
            int despues = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            if (fab.Creadas != creadas) f.Add($"el pool creo {fab.Creadas - creadas} de mas");
            if (ArmadoDePieza.EnCache != mallas) f.Add("crecio la cache de mallas");
            if (despues != antes) f.Add($"objetos {antes} -> {despues}");
            fab.Vaciar();
            return f;
        }

        [Coherencia("MIL-PRE-COSTO armar <= 2 ms de mediana")]
        public static string MilPre_Costo()
        {
            var c = MilCatalogo(); var reloj = new Stopwatch();
            var raiz = new GameObject("costo");
            double Armar(FichaDePieza ficha)
            {
                ArmadoDePieza.Vaciar();
                var v = new VistaDePiezas();
                reloj.Restart(); var go = v.Armar(ficha, raiz.transform); reloj.Stop();
                Limpiar(go);
                return reloj.Elapsed.TotalMilliseconds;
            }
            var todas = new List<double>();
            double mediana = MedicionEstable.Mediana(
                () => { foreach (var ficha in c.Todos.Take(100)) Armar(ficha); },
                () => { var t = new List<double>(); foreach (var ficha in c.Todos) t.Add(Armar(ficha)); todas.AddRange(t); return t; },
                out var detalle);
            Limpiar(raiz); ArmadoDePieza.Vaciar();
            if (todas.Count == 0) return "sin piezas";
            todas.Sort();
            UnityEngine.Debug.Log($"[MIL-PRE] costo mediana={mediana:0.00} ms p95={todas[(int)(todas.Count * 0.95)]:0.00} ms ({detalle})");
            return mediana <= 2.0 ? "" : $"mediana {mediana:0.00} ms > 2 ms ({detalle})";
        }

        [Coherencia("MIL-PRE-MVC modelo sin motor, vista sin controlador ni juego, interfaces solo en controlador")]
        public static List<string> MilPre_Mvc()
        {
            var f = new List<string>();
            void Revisar(string carpeta, string patron, string regla)
            {
                foreach (var ruta in Directory.GetFiles(CarpetaMil + "/" + carpeta, "*.cs", SearchOption.AllDirectories))
                {
                    var codigo = Regex.Replace(File.ReadAllText(ruta), @"//[^\n]*", "");
                    foreach (Match m in Regex.Matches(codigo, patron)) f.Add($"{regla}: {Path.GetFileName(ruta)} usa {m.Value}");
                }
            }
            Revisar("Modelo", @"\bUnityEngine\b|\bUnityEditor\b|\.Controlador\b|\.Vista\b|\bSystem\.Random\b", "MODELO");
            Revisar("Vista", @"\.Controlador\b|SP\.Combat|SP\.Vehicles|SP\.Player|SP\.Ai\b|\bPhysics\.", "VISTA");
            Revisar("Modelo", @"\b(IPoolable|IInteractable|IWeapon|IConBando|IEstadoGuardable)\b", "INTERFAZ");
            Revisar("Vista", @"\b(IPoolable|IInteractable|IWeapon|IConBando|IEstadoGuardable|ProjectilePool|SP\.Vfx)\b", "INTERFAZ");
            return Recortar(f);
        }
    }
}
