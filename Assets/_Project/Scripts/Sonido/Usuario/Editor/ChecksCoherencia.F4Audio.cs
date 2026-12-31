using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SP.Historia;
using SP.Sonido;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("F4-H-ENGANCHES los cinco nombres de tema, la prioridad entre introduccion y accion y el fundido")]
        static List<string> F4HEnganches()
        {
            var f = new List<string>();
            var nombres = string.Join(",", ((Pista[])System.Enum.GetValues(typeof(Pista))).Select(MusicaDeUsuario.Nombre));
            if (nombres != "introduccion,accion,calma,menu,selector") f.Add("nombres: " + nombres);
            var hoja = System.IO.File.ReadAllText("Assets/_Project/Resources/Audio/Usuario/LEEME.md");
            foreach (var n in nombres.Split(',')) if (!hoja.Contains("`" + n + "`")) f.Add("la hoja no explica " + n);
            if (MusicaDeUsuario.Pedida(true, true) != Pista.Introduccion || MusicaDeUsuario.Pedida(false, true) != Pista.Accion || MusicaDeUsuario.Pedida(false, false) != null)
                f.Add("prioridad entre introduccion y accion");
            var m = MusicaDeUsuario.Siguiente(MusicaDeUsuario.MomentoDeSecuencia.Ninguno, true);
            var j = MusicaDeUsuario.Siguiente(m, false);
            if (m != MusicaDeUsuario.MomentoDeSecuencia.Intro || j != MusicaDeUsuario.MomentoDeSecuencia.Jugando
                || MusicaDeUsuario.Siguiente(j, true) != MusicaDeUsuario.MomentoDeSecuencia.Final) f.Add("intro, juego y final de una secuencia mal separados");
            float v = MusicaDeUsuario.Fundido(0f, 1f, MusicaDeUsuario.SegundosDeFundido * 0.5f);
            if (Mathf.Abs(v - 0.5f) > 0.001f) f.Add("a medio fundido la ganancia es " + v);
            return f;
        }

        [Coherencia("F4-H-VOCES toda linea de historia, radio, toma de zombis, comandante y orden tiene su voz, y la de escena termina antes del avance")]
        static List<string> F4HVoces()
        {
            var f = new List<string>();
            foreach (var cap in GuionDeCampana.Capitulos)
            {
                foreach (var m in new[] { Momento.Antes, Momento.Despues })
                {
                    var lineas = cap.De(m);
                    for (int i = 0; i < lineas.Length; i++)
                    {
                        var id = $"{cap.Id}_{(m == Momento.Antes ? "a" : "d")}{i + 1}";
                        var c = Resources.Load<AudioClip>("Audio/Historia/" + id);
                        int letras = lineas[i].Texto.Length;
                        float avance = letras / EscenaDeHistoria.LetrasPorSegundo + 3.5f + letras * 0.035f;
                        if (c == null) f.Add("sin voz: " + id);
                        else if (c.length > avance) f.Add($"{id}: dura {c.length:0.0} s y la escena avanza a los {avance:0.0}");
                    }
                }
                foreach (var a in cap.Radio) if (VocesGrabadas.Clip(a.Linea.Texto) == null) f.Add("radio sin voz: " + a.Linea.Texto);
            }
            foreach (var t in SP.Zombis.HistoriaSalNegra.Intro.Concat(SP.Zombis.HistoriaSalNegra.Final))
                if (Resources.Load<AudioClip>("Audio/Zombis/" + t.Voz) == null) f.Add("toma sin voz: " + t.Voz);
            foreach (var l in SP.Operacion.VozDeCinematica.Todas) if (SP.Operacion.VozDeCinematica.Clip(l) == null) f.Add("comandante sin voz: " + l.Id);
            for (int i = 1; i <= VocesGrabadas.Ordenes; i++) if (Resources.Load<AudioClip>(VocesGrabadas.Carpeta + "orden_" + i) == null) f.Add("falta orden_" + i);
            if (VocesGrabadas.Clip("¡ESCUADRA REVIVIDA!") == null) f.Add("un aviso fijo (ESCUADRA REVIVIDA) no encuentra su voz por el texto");
            return f;
        }

        [Coherencia("F4-H-TANDA2 diario, fichas, pistas, tutorial y textos armados tienen voz")]
        static List<string> F4HTanda2()
        {
            var f = new List<string>();
            foreach (var cap in GuionDeCampana.Capitulos) if (!string.IsNullOrEmpty(cap.Diario) && VocesGrabadas.Clip(cap.Diario) == null) f.Add("diario sin voz: " + cap.Id);
            foreach (var p in GuionDeCampana.Personajes) if (VocesGrabadas.Clip(p.Ficha) == null) f.Add("ficha sin voz: " + p.Nombre);
            foreach (var t in new[] { "Ahora mové el MOUSE hacia arriba y hacia abajo.", "Subí y bajá el mouse: la mira sigue tu mano.",
                         "PISTA: las dos llaves se giran juntas: uno en cada garita", "¡El Anzuelo agarro a Vera!", "Tano cayo", "Fusible A (1/3)", "BANDERA B PERDIDA" })
                if (VocesGrabadas.Clip(t) == null) f.Add("sin voz: " + t);
            if (VocesGrabadas.Generica("Tano volvio a ponerse en pie") != "Uno de los nuestros volvió a ponerse en pie.") f.Add("la generica de reanimacion no es la primera que coincide");
            foreach (var linea in Resources.Load<TextAsset>(VocesGrabadas.Carpeta + "genericas").text.Split('\n'))
            {
                var p = linea.TrimEnd('\r').Split('\t');
                if (p.Length == 2 && linea[0] != '#' && VocesGrabadas.Clip(p[1]) == null) f.Add("generica sin voz: " + p[1]);
            }
            return f;
        }

        [Coherencia("F4-H-ZOMBIS grabaciones CC0 con variantes, acreditadas, sin saturar, e invitacion presente")]
        static List<string> F4HZombis()
        {
            var f = new List<string>();
            var creditos = System.IO.File.ReadAllText("Assets/_Project/Resources/Audio/Zombis/CREDITOS.txt");
            foreach (var id in new[] { "gemido", "grito", "muerte", "salto", "impacto" })
            {
                var g = SP.Zombis.SonidosZombi.Grabaciones(id);
                if (g.Length < 2) f.Add($"{id}: {g.Length} grabaciones");
                if (!creditos.Contains(id + "/" + id + "_")) f.Add(id + ": sin credito");
                foreach (var c in g) if (c.length > 3f) f.Add($"{c.name}: dura {c.length:0.0} s");
            }
            if (Resources.Load<AudioClip>("Audio/UI/invitacion") == null) f.Add("falta Audio/UI/invitacion");
            return f;
        }

        [Coherencia("F4-H-PESO el audio nuevo importado suma menos de 15 MB")]
        static List<string> F4HPeso()
        {
            var f = new List<string>();
            var medida = typeof(AudioImporter).GetProperty("compSize", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            long total = 0, origen = 0;
            foreach (var carpeta in new[] { "Voces", "Historia", "Cine", "Zombis", "UI", "Usuario" })
            {
                var dir = "Assets/_Project/Resources/Audio/" + carpeta;
                foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { dir }))
                {
                    var ruta = AssetDatabase.GUIDToAssetPath(guid);
                    origen += new System.IO.FileInfo(ruta).Length;
                    if (medida != null) total += System.Convert.ToInt64(medida.GetValue(AssetImporter.GetAtPath(ruta)));
                }
            }
            Debug.Log($"[F4-H] audio nuevo: {origen / 1048576f:0.0} MB en origen, {total / 1048576f:0.0} MB importado");
            if (origen > 15 * 1048576L || total > 15 * 1048576L) f.Add($"pesa {total / 1048576f:0.0} MB importado ({origen / 1048576f:0.0} en origen)");
            return f;
        }
    }
}
