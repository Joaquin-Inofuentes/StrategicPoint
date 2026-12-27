using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SP.Vida;
using SP.Vida.Fauna;
using UnityEngine;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        static List<string> VidaDe(params string[] categorias)
        {
            var l = new List<string>();
            foreach (var m in EvaluadorAnimales.Todas())
                foreach (var p in m.Problemas)
                    if (categorias.Contains(p.Key)) l.Add(m.Ficha.Id + " " + p.Value);
            if (EvaluadorAnimales.Todas().Count == 0) l.Add("no hay fichas");
            return l.Take(40).ToList();
        }

        [Coherencia("VIDA-ANI-FICHAS")] public static List<string> VidaAni_Fichas() => FabricaAnimales.Cargar().Errores.Concat(VidaDe("ficha", "firma", "error")).ToList();
        [Coherencia("VIDA-ANI-PROP")] public static List<string> VidaAni_Prop() => VidaDe("proporcion");
        [Coherencia("VIDA-ANI-SILUETA")] public static List<string> VidaAni_Silueta() => VidaDe("silueta");
        [Coherencia("VIDA-ANI-CLIP")] public static List<string> VidaAni_Clip() => VidaDe("clip");
        [Coherencia("VIDA-ANI-ANIM")] public static List<string> VidaAni_Anim() => VidaDe("anim");
        [Coherencia("VIDA-ANI-TOPE")] public static List<string> VidaAni_Tope() => VidaDe("tope", "rosa", "normales", "pivote", "costo");

        [Coherencia("VIDA-ANI-INST")]
        public static List<string> VidaAni_Inst()
        {
            var fallas = new List<string>();
            var fab = new FabricaAnimales(); var padre = new GameObject("inst");
            var muestra = fab.Catalogo.Todos.Where((f, i) => i % 9 == 0).Take(40).ToList();
            foreach (var f in muestra)
            {
                var go = fab.Crear(f.Id, Vector3.zero, Quaternion.identity, padre.transform);
                if (go == null) { fallas.Add(f.Id + " no se creo"); continue; }
                if (go.GetComponentsInChildren<Collider>().Length > 3) fallas.Add(f.Id + " tiene demasiados colliders");
                fab.Devolver(go);
            }
            int antes = padre.transform.childCount;
            for (int i = 0; i < 200 && muestra.Count > 0; i++) { var go = fab.Crear(muestra[i % muestra.Count].Id, Vector3.zero, Quaternion.identity, padre.transform); fab.Devolver(go); }
            if (padre.transform.childCount != antes) fallas.Add($"el pool crecio de {antes} a {padre.transform.childCount}");
            UnityEngine.Object.DestroyImmediate(padre);
            return fallas;
        }

        [Coherencia("VIDA-ANI-MVC")]
        public static List<string> VidaAni_Mvc()
        {
            var fallas = new List<string>();
            const string dir = "Assets/_Project/Scripts/Vida/Animales/";
            foreach (var r in Directory.GetFiles(dir + "Modelo", "*.cs")) if (File.ReadAllText(r).Contains("UnityEngine;")) fallas.Add(r + " usa UnityEngine");
            foreach (var r in Directory.GetFiles(dir + "Vista", "*.cs", SearchOption.AllDirectories))
            {
                var t = File.ReadAllText(r);
                foreach (var mal in new[] { "SP.Combat", "SP.Ai", "SP.Zombis", "Physics.", "AnimalVida", "FabricaAnimales", "BancoAnimales", "FaunaDeNivel" })
                    if (t.Contains(mal)) fallas.Add(r + " referencia " + mal);
            }
            return fallas;
        }

        // Recolor, escala x1,2 y clon con un numero cambiado de una especie por familia deben salir como variante.
        [Coherencia("VIDA-ANI-CONTROL")]
        public static List<string> VidaAni_Control()
        {
            var fallas = new List<string>();
            var cat = FabricaAnimales.Cargar();
            foreach (var fam in cat.Familias)
            {
                var o = cat.Familia(fam)[0];
                var medidas = new List<EvaluadorAnimales.Medida> { EvaluadorAnimales.Medir(o) };
                FichaAnimal Copia(string id, float escala, string color, bool numero)
                {
                    var f = new FichaAnimal { Id = id, Codigo = id, Nombre = id, Familia = o.Familia, Esqueleto = o.Esqueleto, Semilla = o.Semilla, Alto = o.Alto * escala, ClipPropio = o.ClipPropio, Vida = o.Vida, Dano = o.Dano, VelPaso = o.VelPaso, VelCorre = o.VelCorre,
                        Props = (float[])o.Props.Clone(), Habitat = o.Habitat, Marcha = o.Marcha, Reaccion = o.Reaccion, Social = o.Social, Actividad = o.Actividad, Rasgo = o.Rasgo, Contra = o.Contra,
                        Colores = color == null ? o.Colores : new[] { color, color, color } };
                    f.Adornos.AddRange(o.Adornos);
                    if (numero) f.Props[0] *= 1.2f;
                    return f;
                }
                var controles = new[] { Copia(o.Id + "x1", 1f, "violeta", false), Copia(o.Id + "x2", 1.2f, null, false), Copia(o.Id + "x3", 1f, null, true) };
                foreach (var f in controles) medidas.Add(EvaluadorAnimales.Medir(f));
                EvaluadorAnimales.Distinguir(medidas);
                for (int i = 1; i < medidas.Count; i++)
                    if (!EvaluadorAnimales.EsVariante(medidas[i])) fallas.Add(fam + ": el control " + medidas[i].Ficha.Id + " paso como distinto");
            }
            return fallas;
        }

        // Escribe conteo.txt con -escribirConteo: variantes (edicion) y verificados (play.tsv con OK y no variantes).
        [Coherencia("VIDA-ANI-CONTEO")]
        public static List<string> VidaAni_Conteo()
        {
            var todas = EvaluadorAnimales.Todas();
            var ok = new HashSet<string>();
            if (File.Exists(BancoAnimales.Tsv))
                foreach (var l in File.ReadAllLines(BancoAnimales.Tsv)) { var c = l.Split('\t'); if (c.Length > 3 && c[3] == "OK") ok.Add(c[0]); }
            var sb = new StringBuilder();
            int variantes = 0, verificados = 0;
            foreach (var m in todas)
            {
                if (EvaluadorAnimales.EsVariante(m)) { sb.Append("variante|").Append(m.Ficha.Id).Append('\n'); variantes++; }
                else if (m.Problemas.Count == 0 && ok.Contains(m.Ficha.Id)) { sb.Append("verificado|").Append(m.Ficha.Id).Append('\n'); verificados++; }
            }
            Debug.Log($"[VIDA] CONTEO escritos {todas.Count} distintos {todas.Count - variantes} verificados {verificados}");
            if (Environment.GetCommandLineArgs().Contains("-escribirConteo"))
                File.WriteAllText("Assets/_Project/Resources/Vida/Animales/conteo.txt", sb.ToString());
            return verificados >= 300 ? new List<string>() : new List<string> { $"verificados {verificados} de 300 (escritos {todas.Count}, distintos {todas.Count - variantes})" };
        }
    }
}
