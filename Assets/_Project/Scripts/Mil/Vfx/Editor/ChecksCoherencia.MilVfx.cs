using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SP.Mil.Fx.Controlador;
using SP.Mil.Fx.Modelo;
using SP.Mil.Fx.Vista;
using SP.Vfx;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // MIL-VFX-*: -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh MIL-VFX
    //   -escribirConteo actualiza Resources/Mil/Vfx/conteo.txt
    public static partial class ChecksCoherencia
    {
        const string CarpetaMilVfx = "Assets/_Project/Resources/Mil/Vfx";

        static CatalogoFx CatalogoMil()
        {
            CatalogoFx.Olvidar();
            SP.Core.RecursosCache.Cargar<TextAsset>("Mil/Vfx/conteo");
            return CatalogoFx.Actual;
        }

        static FamiliaFx RecetaMil(CatalogoFx c, FichaFx f) => (FamiliaFx)c.Receta(f.Familia);

        static string HuellaMil()
        {
            var s = new StringBuilder();
            foreach (var r in Directory.GetFiles(CarpetaMilVfx + "/fichas", "*.txt").OrderBy(x => x, StringComparer.Ordinal))
                s.Append(Path.GetFileName(r)).Append(File.ReadAllText(r).Replace("\r", ""));
            using (var md5 = System.Security.Cryptography.MD5.Create())
                return BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(s.ToString()))).Replace("-", "").ToLowerInvariant();
        }

        [Coherencia("MIL-VFX-FICHAS")]
        public static List<string> MilVfx_Fichas()
        {
            var c = CatalogoMil();
            var fallas = new List<string>(c.Errores);
            var firmas = new Dictionary<string, string>();
            foreach (var f in c.Todos)
            {
                if (firmas.TryGetValue(f.Firma, out var otro)) fallas.Add(f.Id + ": misma firma que " + otro);
                else firmas[f.Firma] = f.Id;
                if (!f.Id.StartsWith(f.Familia + "-", StringComparison.Ordinal)) fallas.Add(f.Id + ": el id no empieza por su familia");
            }
            foreach (var fam in c.Familias) if (c.Familia(fam).Count > 15) fallas.Add(fam + ": mas de 15 fichas");
            return fallas.Take(40).ToList();
        }

        [Coherencia("MIL-VFX-CONTEO")]
        public static string MilVfx_Conteo()
        {
            var c = CatalogoMil();
            var reloj = Stopwatch.StartNew();
            var buenos = new List<DescriptorFx>();
            var fallan = new List<string>();
            int conParticulasPedidas = 0, conParticulasLeidas = 0;
            float particulas40 = 0f;
            foreach (var f in c.Todos)
            {
                var errores = SP.Mil.Fx.Vista.Medicion.Calidad(f);
                DescriptorFx d = null;
                if (errores.Count == 0)
                {
                    try { d = MedidorUnity.Descriptor(f, RecetaMil(c, f)); }
                    catch (Exception e) { errores.Add("excepcion: " + e.Message); }
                    if (d != null && d.Vacio[1]) errores.Add("no se ve nada en t=40 %");
                }
                if (errores.Count > 0) fallan.Add("falla " + f.Id + ": " + string.Join("; ", errores));
                else
                {
                    buenos.Add(d);
                    if (f.Pasos.Any(p => p.Tipo <= TipoDePaso.Espiral))
                    {
                        conParticulasPedidas++;
                        if (d.Conteo[0, 0] + d.Conteo[1, 0] + d.Conteo[2, 0] > 0f) conParticulasLeidas++;
                        particulas40 += d.Conteo[1, 0];
                    }
                }
            }
            // La medicion tiene que haber leido particulas de verdad de los ParticleSystem.
            UnityEngine.Debug.Log($"[Coherencia] MIL-VFX-CONTEO particulas: {conParticulasLeidas}/{conParticulasPedidas} efectos con particulas leidas, media {particulas40 / Mathf.Max(1, conParticulasPedidas):F1} vivas en t=40 %");
            if (conParticulasLeidas < conParticulasPedidas * 0.98f) return "solo se leyeron particulas en " + conParticulasLeidas + " de " + conParticulasPedidas;
            var variantes = DescriptorFx.Variantes(buenos);
            var estrictas = DescriptorFx.Variantes(buenos, true);
            int distintos = buenos.Count - variantes.Count, estrictos = buenos.Count - estrictas.Count;
            var texto = new StringBuilder();
            texto.Append("distintos=").Append(distintos).Append('\n').Append("estrictos=").Append(estrictos).Append('\n')
                 .Append("total=").Append(c.Todos.Count).Append('\n').Append("fallan=").Append(fallan.Count).Append('\n')
                 .Append("familias=").Append(c.Familias.Count).Append('\n').Append("huella=").Append(HuellaMil()).Append('\n');
            foreach (var v in variantes) texto.Append("variante ").Append(v.Key).Append(": ").Append(v.Value).Append('\n');
            foreach (var x in fallan) texto.Append(x).Append('\n');
            string ruta = CarpetaMilVfx + "/conteo.txt";
            var lineaResumen = $"distintos={distintos} estrictos={estrictos} candidatos={c.Todos.Count} variantes={variantes.Count} fallan={fallan.Count} familias={c.Familias.Count} ({reloj.Elapsed.TotalSeconds:F0} s)";
            UnityEngine.Debug.Log("[Coherencia] MIL-VFX-CONTEO " + lineaResumen);
            Directory.CreateDirectory("Logs/mil");
            File.WriteAllText("Logs/mil/conteo_resumen.txt", lineaResumen + "\n" + texto);
            if (Environment.GetCommandLineArgs().Contains("-escribirConteo"))
            {
                File.WriteAllText(ruta, texto.ToString());
                AssetDatabase.ImportAsset(ruta);
            }
            else if (!File.Exists(ruta) || File.ReadAllText(ruta).Replace("\r", "") != texto.ToString()) return "conteo.txt viejo: correr con -escribirConteo (" + lineaResumen + ")";
            if (distintos < 1000) return "faltan " + (1000 - distintos) + " (" + lineaResumen + ")";
            return c.Familias.Count >= 120 ? null : "menos de 120 familias";
        }

        [Coherencia("MIL-VFX-INST")]
        public static List<string> MilVfx_Instancias()
        {
            var fallas = new List<string>();
            var c = CatalogoMil();
            FxMil.Reiniciar();
            MedidorUnity.Limpiar();
            foreach (var f in c.Todos)
            {
                try
                {
                    int id = FxMil.Lanzar(f.Id, Vector3.zero, Vector3.up);
                    if (id == 0) { fallas.Add(f.Id + ": no se pudo lanzar"); continue; }
                    for (int i = 0; i < 4; i++) FxMil.Tick(f.Duracion / 3f);
                    if (FxMil.Activos != 0) { fallas.Add(f.Id + ": no termina"); FxMil.QuitarTodos(); }
                    VfxNucleo.Actual.Tick(0.25f);
                }
                catch (Exception e) { fallas.Add(f.Id + ": " + e.Message); }
            }
            if (VfxNucleo.Actual.GetComponentsInChildren<Collider>(true).Length + NucleoMil.Actual.GetComponentsInChildren<Collider>(true).Length > 0) fallas.Add("un efecto crea colisionadores");
            var huerfanos = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Where(g => g.transform.parent == null && g != VfxNucleo.Actual.gameObject && g != NucleoMil.Actual.gameObject).Select(g => g.name).ToList();
            if (huerfanos.Count > 0) fallas.Add("objetos huerfanos: " + string.Join(",", huerfanos.Take(10)));
            return fallas.Take(30).ToList();
        }

        [Coherencia("MIL-VFX-ROSA")]
        public static List<string> MilVfx_SinRosa()
        {
            var fallas = new List<string>();
            var c = CatalogoMil();
            MedidorUnity.Limpiar();
            foreach (var fam in c.Familias)
                foreach (var f in c.Familia(fam))
                {
                    FxMil.Lanzar(f.Id, Vector3.zero, Vector3.up);
                    for (int i = 0; i < 3; i++) FxMil.Tick(f.Duracion / 4f);
                    FxMil.QuitarTodos();
                }
            foreach (var raiz in new[] { VfxNucleo.Actual.gameObject, NucleoMil.Actual.gameObject })
                foreach (var r in raiz.GetComponentsInChildren<Renderer>(true))
                {
                    var m = r.sharedMaterial;
                    if (r is MeshRenderer && r.GetComponent<TextMesh>() == null && r.GetComponent<MeshFilter>()?.sharedMesh == null) continue;
                    if (m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader") fallas.Add(r.name + " sin shader");
                }
            return fallas.Distinct().Take(20).ToList();
        }

        [Coherencia("MIL-VFX-NORMALES")]
        public static List<string> MilVfx_Mallas()
        {
            var fallas = new List<string>();
            foreach (var nombre in FormulasDeMalla.Nombres)
            {
                var d = FormulasDeMalla.De(nombre);
                if (d.V.Count == 0 || d.V.Count != d.A.Count || d.T.Count % 3 != 0) fallas.Add(nombre + ": malla incompleta");
                if (d.V.Any(v => !VfxNucleo.Valido(v))) fallas.Add(nombre + ": vertice no finito");
                if (d.T.Any(i => i < 0 || i >= d.V.Count)) fallas.Add(nombre + ": indice fuera de rango");
            }
            return fallas;
        }

        [Coherencia("MIL-VFX-TOPE")]
        public static List<string> MilVfx_Topes()
        {
            var fallas = new List<string>();
            var c = CatalogoMil();
            foreach (var f in c.Todos) foreach (var e in SP.Mil.Fx.Vista.Medicion.Calidad(f)) fallas.Add(f.Id + ": " + e);
            MedidorUnity.Limpiar();
            int pico = 0;
            for (int i = 0; i < 600 && c.Todos.Count > 0; i++)
            {
                FxMil.Lanzar(c.Todos[(i * 37) % c.Todos.Count].Id, Vector3.zero, Vector3.up);
                FxMil.Tick(0.03f);
                VfxNucleo.Actual.Simular(0.03f, 0.03f);
                NucleoMil.Actual.Simular(0.03f, 0.03f);
                pico = Mathf.Max(pico, VfxNucleo.Actual.ParticulasVivas + NucleoMil.Actual.ParticulasVivas);
            }
            var n = NucleoMil.Actual;
            if (pico > SP.Efectos.PresupuestoDeEfectos.MaxParticulas) fallas.Add("particulas vivas " + pico);
            if (n.CintasActivas > NucleoMil.MaxCintas || n.MallasActivas > NucleoMil.MaxMallas || n.SellosActivos > NucleoMil.MaxSellos || FxMil.Activos > FxMil.MaxActivos) fallas.Add("un pool se pasa");
            FxMil.QuitarTodos();
            return fallas.Take(30).ToList();
        }

        [Coherencia("MIL-VFX-POOL")]
        public static string MilVfx_Pool()
        {
            var c = CatalogoMil();
            FxMil.Reiniciar();
            MedidorUnity.Limpiar();
            var muestra = c.Todos.Where((f, i) => i % Mathf.Max(1, c.Todos.Count / 40) == 0).ToList();
            int hijos = 0, instancias = 0;
            for (int ciclo = 0; ciclo < 200; ciclo++)
            {
                FxMil.Lanzar(muestra[ciclo % muestra.Count].Id, Vector3.zero, Vector3.up);
                for (int i = 0; i < 6; i++) FxMil.Tick(0.5f);
                VfxNucleo.Actual.Tick(0.5f);
                NucleoMil.Actual.Tick(0.5f);
                if (ciclo == 120) { hijos = VfxNucleo.Actual.transform.childCount + NucleoMil.Actual.transform.childCount; instancias = FxMil.Creadas; }
            }
            FxMil.QuitarTodos();
            int final = VfxNucleo.Actual.transform.childCount + NucleoMil.Actual.transform.childCount;
            return final <= hijos && FxMil.Creadas <= instancias ? null : $"crece: objetos {hijos}->{final}, instancias {instancias}->{FxMil.Creadas}";
        }

        [Coherencia("MIL-VFX-COSTO")]
        public static string MilVfx_Costo()
        {
            var c = CatalogoMil();
            const float dt = 1f / 60f;
            var reloj = new Stopwatch();
            var todos = new List<double>();
            // Cada tanda arranca igual: sin efectos vivos y con la misma secuencia de 900 cuadros (se miden los 780 ultimos).
            List<double> Tanda()
            {
                FxMil.Reiniciar();
                MedidorUnity.Limpiar();
                var tiempos = new List<double>();
                int sig = 0;
                for (int cuadro = 0; cuadro < 900 && c.Todos.Count > 0; cuadro++)
                {
                    reloj.Restart();
                    while (FxMil.Activos < 10) FxMil.Lanzar(c.Todos[(sig++ * 53) % c.Todos.Count].Id, Vector3.zero, Vector3.up);
                    FxMil.Tick(dt);
                    VfxNucleo.Actual.Tick(dt);
                    NucleoMil.Actual.Tick(dt);
                    foreach (var s in MedidorUnity.Sistemas()) if (s.particleCount > 0) s.Simulate(dt, false, false, false);
                    reloj.Stop();
                    if (cuadro >= 120) tiempos.Add(reloj.Elapsed.TotalMilliseconds);
                }
                FxMil.QuitarTodos();
                todos.AddRange(tiempos);
                return tiempos;
            }
            double mediana = MedicionEstable.Mediana(() => Tanda(), Tanda, out var detalle);
            todos.Sort();
            double p95 = todos[todos.Count * 95 / 100];
            UnityEngine.Debug.Log($"[Coherencia] MIL-VFX-COSTO mediana {mediana:F3} ms, p95 {p95:F3} ms con 10 simultaneos ({detalle})");
            return mediana <= 0.5 ? null : $"mediana {mediana:F3} ms (p95 {p95:F3}) sobre 0,5 ms";
        }

        [Coherencia("MIL-VFX-ENGANCHE")]
        public static List<string> MilVfx_Enganche()
        {
            var fallas = new List<string>();
            var c = CatalogoMil();
            if (EnganchesMil.Tabla.Count < 30) fallas.Add("solo " + EnganchesMil.Tabla.Count + " eventos cableados");
            foreach (var par in EnganchesMil.Tabla) if (c.Buscar(par.Value) == null) fallas.Add(par.Key + ": no existe " + par.Value);
            bool antes = EnganchesMil.Activo;
            try
            {
                FxMil.Reiniciar();
                MedidorUnity.Limpiar();
                EnganchesMil.Activar(false);
                SP.Vfx.Vfx.Impacto(SuperficieVfx.Metal, Vector3.zero, Vector3.up);
                if (FxMil.Activos != 0) fallas.Add("apagado y aun asi sustituye");
                EnganchesMil.Activar(true);
                SP.Vfx.Vfx.Impacto(SuperficieVfx.Metal, Vector3.zero, Vector3.up);
                SP.Vfx.Vfx.Explosion(ExplosionVfx.Grande, Vector3.zero);
                SP.Vfx.Vfx.Habilidad(HabilidadVfx.OndaDeChoque, Vector3.zero);
                var u = new GameObject("unidad").transform;
                int id = SP.Vfx.Vfx.Estado(u, EstadoVfx.Quemado, 4f);
                if (FxMil.Activos != 4 || id >= 0) fallas.Add("se esperaban 4 efectos mil, hay " + FxMil.Activos);
                SP.Vfx.Vfx.Quitar(id);
                if (FxMil.Activos != 3) fallas.Add("Quitar no retira el estado sustituido");
                SP.Vfx.Vfx.Estado(u, EstadoVfx.Quemado, 4f);
                SP.Vfx.Vfx.QuitarEstado(u, EstadoVfx.Quemado);
                if (FxMil.Activos != 3) fallas.Add("QuitarEstado no retira el estado sustituido");
                UnityEngine.Object.DestroyImmediate(u.gameObject);
            }
            finally { FxMil.QuitarTodos(); EnganchesMil.Activar(antes); }
            return fallas;
        }

        [Coherencia("MIL-VFX-MVC")]
        public static List<string> MilVfx_Mvc()
        {
            var fallas = new List<string>();
            const string raiz = "Assets/_Project/Scripts/Mil/Vfx/";
            foreach (var ruta in Directory.GetFiles(raiz, "*.cs", SearchOption.AllDirectories))
            {
                var r = ruta.Replace('\\', '/');
                var codigo = Regex.Replace(File.ReadAllText(r), @"//[^\n]*", "");
                if (r.Contains("/Modelo/") && Regex.IsMatch(codigo, @"\bUnityEngine\b|\bUnityEditor\b|UnityEngine\.Random|\bGameObject\b")) fallas.Add(r + ": el modelo depende del motor");
                if (r.Contains("/Vista/") && Regex.IsMatch(codigo, @"\.Controlador\b|SP\.Combat|SP\.Vehicles|SP\.Player|SP\.Ai\b|\bPhysics\.|\bFxMil\b")) fallas.Add(r + ": la vista conoce el controlador o el juego");
                if (!r.Contains("/Controlador/") && !r.Contains("/Editor/") && Regex.IsMatch(codigo, @"\bIPoolable\b|\bIInteractable\b|\bIWeapon\b|\bIConBando\b|\bIEstadoGuardable\b")) fallas.Add(r + ": interfaz de juego fuera del controlador");
            }
            return fallas;
        }
    }
}
