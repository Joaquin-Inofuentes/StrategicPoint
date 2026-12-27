using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Vida;
using SP.Vida.Tropa;

namespace SP.EditorTools
{
    // Pruebas VIDA-SOL-*. Opciones por linea de comandos: -tipo <id|familia> limita los tipos; -escribirConteo escribe conteo.txt.
    public static partial class ChecksCoherencia
    {
        const string CarpetaTropa = "Assets/_Project/Scripts/Vida/Soldados";
        const string FichaConteo = "Assets/_Project/Resources/Vida/Soldados/conteo.txt";
        const string PlayTsv = "Docs/FASE_VIDA/soldados/play.tsv";

        static string Arg(string nombre)
        {
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        }

        static List<FichaDeSoldado> TiposDeTropa(bool filtrar = true)
        {
            RepartoDeTropa.Reiniciar();
            var todos = RepartoDeTropa.Catalogo.Todos.ToList();
            var f = filtrar ? Arg("-tipo") : null;
            if (f == null) return todos;
            var pedidos = f.Split(',');
            return todos.Where(x => pedidos.Contains(x.Id) || pedidos.Contains(x.Familia)).ToList();
        }

        [Coherencia("VIDA-SOL-CATALOGO fichas legibles, con clase, codigo y firma unicos")]
        public static List<string> VidaSol_Catalogo()
        {
            var fallas = new List<string>();
            var tipos = TiposDeTropa(false);
            fallas.AddRange(RepartoDeTropa.Catalogo.Errores);
            if (tipos.Count == 0) fallas.Add("catalogo vacio");
            foreach (var t in tipos)
            {
                if (!RepartoDeTropa.Clases.ContainsKey(t.Id)) fallas.Add(t.Id + ": sin clase Soldado_");
                if (CuerpoDeTropa.FamiliaDe(t.Familia) == null) fallas.Add(t.Familia + ": sin vista");
                if (!Regex.IsMatch(t.Codigo, @"^SOL-\d\d$")) fallas.Add(t.Id + ": codigo " + t.Codigo);
                if (Clips.Base.Contains(t.ClipPropio)) fallas.Add(t.Id + ": el clip propio es un clip base");
            }
            foreach (var g in tipos.GroupBy(t => t.Firma).Where(g => g.Count() > 1)) fallas.Add("firma repetida: " + string.Join(",", g.Select(x => x.Id)));
            foreach (var g in tipos.GroupBy(t => t.ClipPropio).Where(g => g.Count() > 1)) fallas.Add("clip repetido: " + string.Join(",", g.Select(x => x.Id)));
            foreach (var fam in tipos.GroupBy(t => t.Familia))
            {
                if (fam.Count() > 8) fallas.Add(fam.Key + ": mas de 8 tipos");
                var l = fam.ToList();
                for (int i = 0; i < l.Count; i++)
                    for (int j = i + 1; j < l.Count; j++)
                    {
                        if (SiluetasDeTropa.CasillasDistintas(l[i], l[j]) < 2) fallas.Add($"F {l[i].Id}/{l[j].Id}: firma difiere en menos de 2 casillas");
                        if (SiluetasDeTropa.ComponentesDistintas(l[i], l[j]) < 2) fallas.Add($"P {l[i].Id}/{l[j].Id}: menos de 2 proporciones difieren 15%");
                    }
            }
            return fallas;
        }

        [Coherencia("VIDA-SOL-MVC el modelo sin UnityEngine y la vista sin juego ni fisica")]
        public static List<string> VidaSol_Mvc()
        {
            var fallas = new List<string>();
            var deControlador = Directory.GetFiles(CarpetaTropa + "/Controlador", "*.cs", SearchOption.AllDirectories)
                .SelectMany(p => Regex.Matches(File.ReadAllText(p), @"\b(?:class|struct)\s+(\w+)").Cast<Match>().Select(m => m.Groups[1].Value)).ToHashSet();
            foreach (var p in Directory.GetFiles(CarpetaTropa, "*.cs", SearchOption.AllDirectories))
            {
                var ruta = p.Replace('\\', '/');
                var s = Regex.Replace(File.ReadAllText(p), @"//.*", "");
                if (ruta.Contains("/Modelo/") && s.Contains("UnityEngine")) fallas.Add(ruta + ": el modelo usa UnityEngine");
                if (!ruta.Contains("/Vista/")) continue;
                foreach (var prohibido in new[] { "SP.Combat", "SP.Ai", "SP.Zombis", "Physics.", ".Controlador" })
                    if (s.Contains(prohibido)) fallas.Add(ruta + ": la vista usa " + prohibido);
                foreach (var c in deControlador)
                    if (Regex.IsMatch(s, @"\b" + c + @"\b")) fallas.Add(ruta + ": la vista nombra " + c + " (controlador)");
            }
            return fallas;
        }

        // El cuerpo de Decidir de cada clase, sin espacios ni nombres: dos clases no pueden decidir igual.
        [Coherencia("VIDA-SOL-CLASES cada tipo decide con su propio metodo")]
        public static List<string> VidaSol_Clases()
        {
            var fallas = new List<string>();
            var vistos = new Dictionary<string, string>();
            var palabras = new HashSet<string>("if else return switch case for foreach while break continue var new true false null default bool int float".Split(' '));
            foreach (var p in Directory.GetFiles(CarpetaTropa + "/Controlador", "*.cs", SearchOption.AllDirectories))
            {
                var s = Regex.Replace(File.ReadAllText(p), @"//.*", "");
                foreach (Match m in Regex.Matches(s, @"class\s+(Soldado_\w+)"))
                {
                    int i = s.IndexOf("override bool Decidir(", m.Index, StringComparison.Ordinal);
                    int siguiente = s.IndexOf("class ", m.Index + m.Length, StringComparison.Ordinal);
                    if (i < 0 || (siguiente > 0 && i > siguiente)) { fallas.Add(m.Groups[1].Value + ": sin Decidir propio"); continue; }
                    int a = s.IndexOf('{', i), prof = 0, b = a;
                    for (; b < s.Length; b++) { if (s[b] == '{') prof++; else if (s[b] == '}' && --prof == 0) break; }
                    var cuerpo = s.Substring(a, b - a + 1);
                    cuerpo = Regex.Replace(cuerpo, "\"[^\"]*\"", "\"\"");
                    cuerpo = Regex.Replace(cuerpo, @"\b[A-Za-z_]\w*\b", x => palabras.Contains(x.Value) ? x.Value : "n");
                    cuerpo = Regex.Replace(cuerpo, @"\s+|\d+(\.\d+)?f?", "");
                    if (vistos.TryGetValue(cuerpo, out var otro)) fallas.Add(m.Groups[1].Value + " decide igual que " + otro);
                    else vistos[cuerpo] = m.Groups[1].Value;
                }
            }
            return fallas;
        }

        [Coherencia("VIDA-SOL-ARENA cada tipo cumple su hecho")]
        public static List<string> VidaSol_Arena()
        {
            var fallas = new List<string>();
            foreach (var t in TiposDeTropa())
            {
                try
                {
                    bool ok = BancoDeTropaEdicion.Correr(t.Id, t.Id, out var detalle, out var tardo);
                    Debug.Log($"[VidaSol] ARENA {t.Codigo} {t.Id} {(ok ? "OK" : "FALLA")} {tardo:0.0}s {detalle}");
                    if (!ok) fallas.Add($"{t.Id}: no cumple su hecho ({detalle})");
                }
                catch (Exception e) { fallas.Add(t.Id + ": " + e.Message); Debug.LogException(e); }
            }
            return fallas;
        }

        [Coherencia("VIDA-SOL-ARENA-CRUZ el hecho de un tipo falla con cualquier otro puesto en su lugar")]
        public static List<string> VidaSol_ArenaCruzada()
        {
            var fallas = new List<string>();
            var todos = TiposDeTropa(false);
            int corridas = 0;
            foreach (var t in TiposDeTropa())
                foreach (var otro in todos)
                {
                    if (otro.Id == t.Id) continue;
                    try { corridas++; if (BancoDeTropaEdicion.Correr(t.Id, otro.Id, out var d, out _)) fallas.Add($"el hecho de {t.Id} tambien lo cumple {otro.Id} ({d})"); }
                    catch (Exception e) { fallas.Add($"{t.Id} con {otro.Id}: {e.Message}"); }
                }
            Debug.Log($"[VidaSol] CRUZ {corridas} corridas, {fallas.Count} cumplidas por un tipo ajeno");
            return fallas;
        }

        static List<SiluetasDeTropa.Medida> Medidas(List<FichaDeSoldado> tipos, List<string> fallas)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var l = new List<SiluetasDeTropa.Medida>();
            foreach (var f in tipos)
                try { l.Add(SiluetasDeTropa.Medir(f)); }
                catch (Exception e) { fallas.Add(f.Id + ": " + e.Message); Debug.LogException(e); }
            return l;
        }

        static Dictionary<string, string> Variantes(List<SiluetasDeTropa.Medida> medidas)
        {
            var variantes = new Dictionary<string, string>();
            for (int j = 1; j < medidas.Count; j++)
                for (int i = 0; i < j; i++)
                {
                    if (variantes.ContainsKey(medidas[i].Ficha.Id)) continue;
                    var motivo = SiluetasDeTropa.Variante(medidas[i], medidas[j]);
                    if (motivo == null) continue;
                    variantes[medidas[j].Ficha.Id] = $"de {medidas[i].Ficha.Id}: {motivo}";
                    break;
                }
            return variantes;
        }

        [Coherencia("VIDA-SOL-DISTINTOS silueta, proporciones, animacion y firma contra todos")]
        public static List<string> VidaSol_Distintos()
        {
            var fallas = new List<string>();
            var medidas = Medidas(TiposDeTropa(), fallas);
            var v = Variantes(medidas);
            foreach (var p in v) fallas.Add(p.Key + " variante " + p.Value);
            // Margenes: las parejas mas parecidas, para ver lo que quedo cerca del umbral.
            var cerca = new List<(float, string)>();
            for (int j = 1; j < medidas.Count; j++)
                for (int i = 0; i < j; i++)
                {
                    float r = SiluetasDeTropa.Correlar(medidas[i].Trayectoria, medidas[j].Trayectoria);
                    var ious = new float[3];
                    for (int k = 0; k < 3; k++) ious[k] = (SiluetasDeTropa.Iou(medidas[i].Vistas[k], medidas[j].Vistas[k]) + SiluetasDeTropa.Iou(medidas[i].Vistas[3 + k], medidas[j].Vistas[3 + k])) * 0.5f;
                    Array.Sort(ious);
                    cerca.Add((Mathf.Max(ious[1] / SiluetasDeTropa.Superposicion, r / SiluetasDeTropa.Correlacion), $"{medidas[i].Ficha.Id}/{medidas[j].Ficha.Id} iou2={ious[1]:0.00} corr={r:0.00}"));
                }
            foreach (var c in cerca.OrderByDescending(c => c.Item1).Take(8)) Debug.Log("[VidaSol] CERCA " + c.Item2);
            Debug.Log($"[VidaSol] DISTINTOS {medidas.Count - v.Count} de {medidas.Count}");
            return fallas;
        }

        [Coherencia("VIDA-SOL-CONTROL recolor, escala 1,2 y clon de un numero salen como variante")]
        public static List<string> VidaSol_Control()
        {
            var fallas = new List<string>();
            foreach (var familia in TiposDeTropa(false).GroupBy(t => t.Familia))
            {
                var f = familia.First();
                var original = Medidas(new List<FichaDeSoldado> { f }, fallas);
                if (original.Count == 0) continue;
                var o = original[0];
                // Recolor: la misma ficha con otro color.
                var recolor = SiluetasDeTropa.Medir(Clonar(f, color: 0x102030));
                if (SiluetasDeTropa.Variante(o, recolor) == null) fallas.Add(f.Id + ": el recolor paso como tipo nuevo");
                // Escala x1,2 del cuerpo entero: las mascaras normalizadas no cambian.
                var escalado = BancoDeTropaEdicion.Cuerpo(f, Vector3.zero, out var go);
                UnityEngine.Object.DestroyImmediate(go);
                var escala = SiluetasDeTropa.Medir(Clonar(f, escala: 1.2f));
                if (SiluetasDeTropa.Variante(o, escala) == null) fallas.Add(f.Id + ": la escala 1,2 paso como tipo nuevo");
                var unNumero = SiluetasDeTropa.Medir(Clonar(f, unNumero: true));
                if (SiluetasDeTropa.Variante(o, unNumero) == null) fallas.Add(f.Id + ": el clon con un numero cambiado paso como tipo nuevo");
                Debug.Log($"[VidaSol] CONTROL {f.Id}: recolor [{SiluetasDeTropa.Variante(o, recolor)}] escala [{SiluetasDeTropa.Variante(o, escala)}] numero [{SiluetasDeTropa.Variante(o, unNumero)}]");
            }
            return fallas;
        }

        // Un duplicado plantado: conserva vista y animacion del original (mismo id) y cambia solo lo pedido.
        static FichaDeSoldado Clonar(FichaDeSoldado f, uint? color = null, float escala = 1f, bool unNumero = false)
        {
            var p = f.Proporciones.ToArray();
            if (unNumero) p[(int)Prop.Cabeza] *= 1.3f;
            // La escala uniforme no cambia ninguna proporcion relativa al alto. La copia declara otra firma a proposito: asi la
            // tienen que frenar la silueta, las proporciones o la animacion, no el texto.
            var casillas = f.Casillas.ToArray(); casillas[0] += "_copia"; casillas[1] += "_copia";
            return new FichaDeSoldado(f.Id, f.Codigo, f.Nombre + " (copia)", f.Indicativo, f.Familia, f.Semilla, casillas, p, f.ClipPropio,
                Mathf.RoundToInt(f.Vida * escala), f.Alcance * escala, f.Aviso, color ?? f.Color, f.Malla, f.Rasgo, f.Contra, f.Etiquetas.ToArray());
        }

        [Coherencia("VIDA-SOL-ANIM poses finitas, huesos de largo constante, 3 huesos se mueven y pies sobre el piso")]
        public static List<string> VidaSol_Anim()
        {
            var fallas = new List<string>();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            foreach (var f in TiposDeTropa())
            {
                var c = BancoDeTropaEdicion.Cuerpo(f, Vector3.zero, out var go);
                var huesos = c.Huesos;
                var largo = new float[huesos.Count];
                c.Posar(Clips.Quieto, 0f, 0f);
                for (int i = 0; i < huesos.Count; i++) largo[i] = huesos[i].localPosition.magnitude;
                var cadera = c.Rig.Cadera;
                foreach (var clip in c.Clips)
                {
                    float dur = c.Duracion(clip); if (dur <= 0f) dur = clip == Clips.Quieto ? 3f : 1.2f;
                    var primera = new Quaternion[huesos.Count]; var giro = new float[huesos.Count];
                    float minPie = 9f;
                    for (int m = 0; m < 16; m++)
                    {
                        float t = dur * m / 15f, metros = clip == Clips.Correr ? 3f * m / 16f : clip == Clips.Caminar ? 1.5f * m / 16f : 0f;
                        c.Posar(clip, t, metros);
                        for (int i = 0; i < huesos.Count; i++)
                        {
                            var h = huesos[i];
                            var q = h.localRotation;
                            if (float.IsNaN(q.x) || float.IsNaN(h.position.x)) { fallas.Add($"{f.Id} {clip}: pose no finita"); break; }
                            if (m == 0) primera[i] = q; else giro[i] = Mathf.Max(giro[i], Quaternion.Angle(primera[i], q));
                            if (h != cadera && Mathf.Abs(h.localPosition.magnitude - largo[i]) > 0.01f * Mathf.Max(0.02f, largo[i]))
                                fallas.Add($"{f.Id} {clip}: el hueso {h.name} cambia de largo");
                        }
                        foreach (var pie in c.Apoyos) minPie = Mathf.Min(minPie, pie.position.y - c.Rig.Piso - c.Rig.AlturaDeTobillo);
                    }
                    int mueven = giro.Count(g => g >= 5f);
                    if (clip != Clips.Quieto && mueven < 3) fallas.Add($"{f.Id} {clip}: solo {mueven} huesos se mueven 5 grados");
                    if (clip != Clips.Morir && clip != Clips.Correr && clip != Clips.Caminar && minPie < -0.06f) fallas.Add($"{f.Id} {clip}: un pie baja {minPie:0.00} m bajo el apoyo");
                    Debug.Log($"[VidaSol] ANIM {f.Id} {clip} mueven={mueven} minPie={minPie:0.000}");
                }
                UnityEngine.Object.DestroyImmediate(go);
            }
            return fallas.Distinct().ToList();
        }

        [Coherencia("VIDA-SOL-COSTO triangulos, materiales y tiempo de armar y posar")]
        public static List<string> VidaSol_Costo()
        {
            var fallas = new List<string>();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var compartidos = new HashSet<Material>();
            var reloj = new System.Diagnostics.Stopwatch();
            foreach (var f in TiposDeTropa())
            {
                reloj.Restart();
                var c = BancoDeTropaEdicion.Cuerpo(f, Vector3.zero, out var go);
                double armar = reloj.Elapsed.TotalMilliseconds;
                c.Posar(Clips.Quieto, 0f, 0f);
                var m = SiluetasDeTropa.Medir(f);
                reloj.Restart();
                var p = default(PoseSoldado);
                for (int i = 0; i < 200; i++) { p = default; c.Componer(f.ClipPropio, i * 0.01f, 0f, ref p); c.Rig.Aplicar(p, 1f); }
                double posar = reloj.Elapsed.TotalMilliseconds / 200;
                foreach (var r in go.GetComponentsInChildren<Renderer>(true)) if (r.GetComponent<TextMesh>() == null) foreach (var mat in r.sharedMaterials) if (mat != null) compartidos.Add(mat);
                Debug.Log($"[VidaSol] COSTO {f.Id} tris={m.Triangulos} equipo={c.Equipo.Triangulos} mats={m.Materiales} armar={armar:0.0}ms posar={posar:0.000}ms");
                if (c.Equipo.Triangulos > 2500) fallas.Add($"{f.Id}: equipo de {c.Equipo.Triangulos} triangulos");
                if (m.Materiales > 3 + 2) fallas.Add($"{f.Id}: {m.Materiales} materiales");
                if (posar > 0.1) fallas.Add($"{f.Id}: posar {posar:0.000} ms");
                UnityEngine.Object.DestroyImmediate(go);
            }
            Debug.Log($"[VidaSol] COSTO materiales en uso: {compartidos.Count}");
            if (compartidos.Count > 32) fallas.Add("mas de 32 materiales compartidos: " + compartidos.Count);
            return fallas;
        }

        [Coherencia("VIDA-SOL-POOL crear y devolver 200 veces sin crecer ni fallar")]
        public static List<string> VidaSol_Pool()
        {
            var fallas = new List<string>();
            using (var s = new BancoDeTropaEdicion.Sesion())
            {
                var tipos = TiposDeTropa();
                var fab = s.Arena.Fabrica;
                int antes = 0;
                for (int i = 0; i < 200; i++)
                {
                    var t = tipos[i % tipos.Count];
                    var go = fab.Crear(t.Id, new Vector3(0f, Arena.Pivote, 0f), Quaternion.identity, s.Arena.Raiz);
                    if (go == null) { fallas.Add(t.Id + ": no se crea"); break; }
                    s.Paso(null, 0.05f);
                    fab.Devolver(go);
                    if (i == tipos.Count - 1) antes = s.Arena.Raiz.GetComponentsInChildren<Transform>(true).Length;
                }
                int despues = s.Arena.Raiz.GetComponentsInChildren<Transform>(true).Length;
                if (fab.Creados > tipos.Count) fallas.Add($"se crearon {fab.Creados} instancias para {tipos.Count} tipos");
                if (despues > antes + 5) fallas.Add($"la jerarquia crecio de {antes} a {despues}");
                if (SoldadoVivo.Activos.Count != 0) fallas.Add("quedan " + SoldadoVivo.Activos.Count + " activos");
            }
            return fallas;
        }

        // Verificados = filas completas y en OK de play.tsv (solo lo que se vio funcionar en Play).
        public static HashSet<string> VerificadosEnPlay()
        {
            var ok = new HashSet<string>();
            if (!File.Exists(PlayTsv)) return ok;
            foreach (var l in File.ReadAllLines(PlayTsv).Skip(1))
            {
                var c = l.Split('\t');
                if (c.Length > 2 && c[c.Length - 1] == "OK") ok.Add(c[1]);
                else if (c.Length > 2) ok.Remove(c[1]);
            }
            return ok;
        }

        [Coherencia("VIDA-SOL-CONTEO el conteo escrito coincide con lo medido")]
        public static List<string> VidaSol_Conteo()
        {
            var fallas = new List<string>();
            var tipos = TiposDeTropa(false);
            var medidas = Medidas(tipos, fallas);
            var v = Variantes(medidas);
            var play = VerificadosEnPlay();
            int distintos = medidas.Count - v.Count;
            int verificados = medidas.Count(m => !v.ContainsKey(m.Ficha.Id) && play.Contains(m.Ficha.Id));
            var sb = new StringBuilder($"distintos={distintos}\nverificados={verificados}\n");
            foreach (var p in v.Keys.OrderBy(x => x)) sb.Append("variante=").Append(p).Append('\n');
            if (Environment.GetCommandLineArgs().Contains("-escribirConteo")) File.WriteAllText(FichaConteo, sb.ToString());
            else if (!File.Exists(FichaConteo) || File.ReadAllText(FichaConteo).Replace("\r", "") != sb.ToString()) fallas.Add("conteo.txt desactualizado (correr con -escribirConteo)");
            Debug.Log($"[VidaSol] CONTEO escritos={tipos.Count} distintos={distintos} verificados={verificados} variantes={v.Count}");
            return fallas;
        }
    }
}
