using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Fase 4 (H): inventario de TODO texto que se dice. Recorre las salidas de texto del codigo (las funciones que muestran avisos,
    // carteles, subtitulos y ordenes) y los guiones de datos. Lo usan la prueba F4-H-DIALOGOS y el generador de voces.
    // Criterio: es dialogo lo que un personaje o el narrador le dice al jugador (historia, radio, ordenes, avisos, tutorial, pistas,
    // diario, fichas). No lo es: rotulos, botones, contadores, marcadores, rachas, [E] de interaccion ni las etiquetas de sonido.
    public static class EscanerDeDialogos
    {
        public const string Raiz = "Assets/_Project/Scripts";

        // Salidas de texto. La primera cadena de los argumentos es lo que se dice.
        static readonly Regex Salida = new Regex(@"(?<![\w.])(?:[\w]+[?]?\.)*(Avisar|AvisarDeCombate|AvisarRechazo|Aviso|RejectOrder|Cartel|Subtitulo|Decir|Anunciar|Mensaje|DestelloDePaso|ABandera|AlertQueue\.Push|AvisoUnico\.Mostrar|CurandoAnimacion\.Mostrar|AvisoCentral\.Mostrar|AlAvisar[?]?\.Invoke|DeadNotice[?]?\.Show|ModeToast[?]?\.Show|\w*[Bb]anner\w*[?]?\.(?:Show|SetText))\s*\(");

        // Carteles de aviso que se escriben a mano (el texto se les asigna).
        static readonly Regex Asignacion = new Regex(@"(?<![\w.])(?:aviso|avisoTexto)\.text\s*=(?!=)");

        // Rts/Tutorial: carteles con icono. El usuario pidio que en el RTS la unica voz sea la de las ordenes de mover y atacar.
        static readonly string[] Afuera = { "/Rts/Tutorial/", "/Presentation/PauseController", "/Bestiario/DesfileDeBestiario", "/Operacion/AnilloDeSubida", "/Editor/", "/Metricas/", "/Core/", "/Operacion/MenuDeTrampas", "/Operacion/CinematicaDeRapel", "/UI/Transiciones", "/Vida/", "/Tutorial/AutoplayRegistro", "/Galerias/", "/Sonido/", "/Mil/", "/UI/CreditosDeMenu", "/Presentation/AjustesDeNivel" };

        public sealed class Parte
        {
            public string Texto;      // fijo
            public string Hueco;      // expresion que se completa en juego
            public override string ToString() => Hueco != null ? "{" + Hueco + "}" : Texto;
        }

        public sealed class Dialogo
        {
            public string Archivo, Salida;
            public string Personaje = "Aviso", Id;     // Id: clip con nombre propio ("Historia/n1_a1")
            public bool Radio;
            public float Maximo;                       // segundos de su toma (0 = sin limite)
            public int Linea;
            public List<Parte> Partes;
            public bool Fijo => Partes.All(p => p.Hueco == null);
            public string Plantilla => string.Concat(Partes.Select(p => p.ToString()));
            public override string ToString() => $"{Archivo}:{Linea} {Plantilla}";
        }

        public sealed class Resultado
        {
            public readonly List<Dialogo> Dialogos = new List<Dialogo>();
            public readonly List<string> SinResolver = new List<string>();   // expresiones de las que no se encontro el texto
        }

        static Dictionary<string, string> fuentes;

        public static Resultado Escanear()
        {
            fuentes = Directory.GetFiles(Raiz, "*.cs", SearchOption.AllDirectories).Select(r => r.Replace('\\', '/'))
                .Where(r => !r.Contains("/Editor/")).OrderBy(r => r, System.StringComparer.Ordinal)
                .ToDictionary(r => r, r => SinComentarios(File.ReadAllText(r)));
            var res = new Resultado();
            foreach (var par in fuentes)
            {
                if (Afuera.Any(a => par.Key.Contains(a))) continue;
                var codigo = par.Value;
                foreach (Match m in Asignacion.Matches(codigo))
                {
                    var valor = Hasta(codigo, m.Index + m.Length).Trim();
                    if (valor == "\"\"" || valor.Contains("usable") || valor == "dicho" || valor == "estado" || valor == "texto" || valor == "s" || valor == "t") continue;
                    Sumar(res, par.Key, codigo, m.Index, "aviso.text", valor);
                }
                foreach (var local in new[] { "dicho", "estado" })
                    foreach (Match m in Regex.Matches(codigo, @"var " + local + @" = (?=[^;]*)"))
                        Sumar(res, par.Key, codigo, m.Index, "aviso.text", Hasta(codigo, m.Index + m.Length).Trim());
                foreach (Match m in Salida.Matches(codigo))
                {
                    if (DentroDeCadena(codigo, m.Index) || m.Value.Contains("Dialogo.")) continue;
                    int abre = m.Index + m.Length - 1, cierra = Cierre(codigo, abre);
                    if (cierra < 0) continue;
                    if (EsDeclaracion(codigo, m.Index, cierra)) continue;
                    var args = Cortar(codigo.Substring(abre + 1, cierra - abre - 1), ',');
                    // Subtitulo(quien, texto, ...): lo dicho es el segundo; el resto son nombres y encabezados
                    var arg = m.Groups[1].Value == "Subtitulo" && args.Count >= 3 ? args[1] : args.FirstOrDefault(a => a.Contains("\"")) ?? args.FirstOrDefault(a => Regex.IsMatch(a.Trim(), @"^[A-Za-z_][\w.\[\]\(\)]*$") && !a.Trim().StartsWith("TeamId."));
                    if (arg == null || Regex.IsMatch(arg.Trim(), @"^(p|t|l|a\.Linea|actual|lineas\[Indice\])\.Texto$")) continue;   // guion: entra por Guiones
                    Sumar(res, par.Key, codigo, m.Index, m.Groups[1].Value, arg.Trim());
                }
            }
            Guiones(res);
            foreach (var d in res.Dialogos) if (d.Salida == "Mensaje" || d.Salida == "DestelloDePaso") d.Personaje = "Instructor";
            // avisos que el constructor de la escena deja guardados en ella
            foreach (var ruta in Directory.GetFiles(Raiz + "/Editor", "OperacionBuilder*.cs"))
                foreach (var (_, literal) in Literales(SinComentarios(File.ReadAllText(ruta))))
                    if (literal.StartsWith("\"") && literal.Contains("¡") || literal.Contains("REFUERZOS"))
                        res.Dialogos.Add(new Dialogo { Archivo = "Editor/" + Path.GetFileName(ruta), Salida = "guion", Partes = new List<Parte> { new Parte { Texto = Cruda(literal.Trim('$', '"')) } } });
            // variantes que el juego arma reemplazando una palabra
            foreach (var d in res.Dialogos.Where(d => d.Fijo && d.Plantilla.Contains("¡DRONES ")).ToList())
                res.Dialogos.Add(new Dialogo { Archivo = d.Archivo, Salida = d.Salida, Partes = new List<Parte> { new Parte { Texto = d.Plantilla.Replace("DRONES", "SUICIDAS") } } });

            // las indicaciones de tecla se sacan igual que al publicar
            for (int i = res.Dialogos.Count - 1; i >= 0; i--)
            {
                var d = res.Dialogos[i];
                if (d.Id != null) continue;
                var huecos = d.Partes.Where(p => p.Hueco != null).ToList();
                int n = 0;
                var junto = string.Concat(d.Partes.Select(p => p.Hueco != null ? "\u0001" + n++ + "\u0001" : p.Texto));
                var dicho = SP.Sonido.Voz.Dialogo.LoDicho(junto);
                if (dicho == null) { res.Dialogos.RemoveAt(i); continue; }
                if (dicho == junto) continue;
                var trozos = dicho.Split('\u0001');
                d.Partes = trozos.Select((t, k) => k % 2 == 1 ? huecos[int.Parse(t)] : new Parte { Texto = t }).Where(p => p.Hueco != null || p.Texto.Length > 0).ToList();
            }
            res.Dialogos.RemoveAll(d => d.Fijo && d.Plantilla.Count(char.IsLetter) < 4);
            return res;
        }

        static void Sumar(Resultado res, string archivo, string codigo, int donde, string salida, string expresion)
        {
            int linea = codigo.Take(donde).Count(c => c == '\n') + 1;
            foreach (var alternativa in Alternativas(expresion, archivo, donde, res, 0))
                res.Dialogos.Add(new Dialogo { Archivo = archivo.Substring(Raiz.Length + 1), Linea = linea, Salida = salida, Partes = Juntar(alternativa) });
        }

        // ------------------------------------------------------------------ guiones: texto que esta en datos y no en una llamada
        static void Guiones(Resultado res)
        {
            void Uno(string archivo, string personaje, string texto, string id = null, bool radio = false, float maximo = 0f)
                => res.Dialogos.Add(new Dialogo { Archivo = archivo, Salida = "guion", Personaje = personaje, Id = id, Radio = radio, Maximo = maximo,
                    Partes = new List<Parte> { new Parte { Texto = texto } } });

            var capitulos = SP.Historia.GuionDeCampana.Capitulos.ToList();
            foreach (SP.Historia.FinalDeCampana f in System.Enum.GetValues(typeof(SP.Historia.FinalDeCampana))) capitulos.Add(SP.Historia.GuionDeCampana.EscenaFinal(f));
            const string G = "Historia/GuionDeCampana.cs";
            var vistos = new HashSet<string>();
            foreach (var c in capitulos)
            {
                foreach (var m in new[] { SP.Historia.Momento.Antes, SP.Historia.Momento.Despues })
                {
                    var lineas = c.De(m);
                    for (int i = 0; lineas != null && i < lineas.Length; i++)
                    {
                        var id = $"Historia/{c.Id}_{(m == SP.Historia.Momento.Antes ? "a" : "d")}{i + 1}";
                        if (vistos.Add(id + lineas[i].Texto)) Uno(G, lineas[i].Quien.ToString(), lineas[i].Texto, id, lineas[i].PorRadio);
                    }
                }
                if (c.Radio != null) foreach (var a in c.Radio) Uno(G, a.Linea.Quien.ToString(), a.Linea.Texto, null, true);
                if (!string.IsNullOrEmpty(c.Diario)) Uno(G, "Doc", c.Diario);
            }
            foreach (var p in SP.Historia.GuionDeCampana.Personajes) Uno(G, "Narrador", p.Ficha); foreach (var t in SP.Tutorial.TextosTactiles.Voces) Uno("Tutorial/TextosTactiles.cs", "Instructor", t, null, true);

            const string Q = "\"((?:[^\"\\\\]|\\\\.)*)\"";
            foreach (var par in fuentes)
            {
                var a = par.Key.Substring(Raiz.Length + 1);
                var s = par.Value;
                foreach (Match m in Regex.Matches(s, @"new Toma\(""(\w+)"", ([\d.]+)f,.*?" + Q + @",\s*" + Q + @"\)", RegexOptions.Singleline))
                    Uno(a, Quien(m.Groups[3].Value, m.Groups[4].Value), Cruda(m.Groups[4].Value), "Zombis/" + m.Groups[1].Value, m.Groups[3].Value.Contains("radio"), Seg(m.Groups[2].Value));
                foreach (Match m in Regex.Matches(s, @"new Plano\(([\d.]+)f,.*?" + Q + ", " + Q + @"\)"))
                    Uno(a, Quien(m.Groups[2].Value, m.Groups[3].Value), Cruda(m.Groups[3].Value), null, false, Seg(m.Groups[1].Value));
                foreach (Match m in Regex.Matches(s, @"(?:new (?:VozDeCinematica\.)?Linea\(|new Linea\()""(cmd_\w+)"", ([\d.]+)f,\s*" + Q))
                    Uno(a, "Aldana", Cruda(m.Groups[3].Value), "Cine/" + m.Groups[1].Value, true, Seg(m.Groups[2].Value));
                if (a.StartsWith("Tutorial/"))
                {
                    foreach (Match m in Regex.Matches(s, @"(?<![\w.])S\(\s*" + Q + @",\s*" + Q + @",\s*" + Q)) for (int g = 2; g <= 3; g++) { var t = Cruda(m.Groups[g].Value); Uno(a, "Instructor", t, null, true); var d = SP.Tutorial.TextosTactiles.Buscar(t); if (d != t) Uno(a, "Instructor", d, null, true); }
                    foreach (Match m in Regex.Matches(s, @"MensajeVivo\s*=\s*\(\)\s*=>\s*" + Q)) Uno(a, "Instructor", Cruda(m.Groups[1].Value), null, true);
                }
                foreach (Match m in Regex.Matches(s, @"string TextoDePista => (?=\$)"))
                    foreach (var alt in Alternativas(Hasta(s, m.Index + m.Length), par.Key, m.Index, res, 0))
                        res.Dialogos.Add(new Dialogo { Archivo = a, Salida = "guion", Personaje = "Vera", Partes = Juntar(new List<Parte> { new Parte { Texto = "PISTA: " } }.Concat(alt).ToList()) });
                foreach (Match m in Regex.Matches(s, @"(?<![\w])[Mm]otivo\w*\s*=\s*" + Q)) Uno(a, "Aviso", Cruda(m.Groups[1].Value));
                // objetivos de las fases y de las secuencias, que llegan al cartel como dato
                foreach (Match m in Regex.Matches(s, @"AgregarFase\(\s*""\w+"",\s*" + Q)) Uno(a, "Aviso", Cruda(m.Groups[1].Value));
                foreach (Match m in Regex.Matches(s, @"\bObjetivo\s*=>\s*" + Q)) Uno(a, "Aviso", Cruda(m.Groups[1].Value));
                // avisos y objetivos guardados como dato (arreglos, constantes, variables, funciones propias de cada nivel): toda
                // frase escrita en mayusculas o con exclamacion en las carpetas del juego, con sus huecos si es armada
                if (CarpetasDeJuego.Any(c => a.StartsWith(c)) && !Afuera.Any(x => par.Key.Contains(x)))
                    foreach (var (desde, literal) in Literales(s))
                    {
                        if (!EsFrase(literal, a.StartsWith("Tutorial/"))) continue;
                        var personaje = a.StartsWith("Tutorial/") ? "Instructor" : "Aviso";
                        var expresion = Hasta(s, desde).Trim();
                        var alternativas = expresion.StartsWith("\"") || expresion.StartsWith("$\"") ? Alternativas(expresion, par.Key, desde, new Resultado(), 3) : new List<List<Parte>>();
                        if (alternativas.Count == 0) alternativas = Alternativas(literal, par.Key, desde, new Resultado(), 3);
                        foreach (var alt in alternativas)
                            res.Dialogos.Add(new Dialogo { Archivo = a, Salida = "guion", Personaje = personaje, Partes = Juntar(alt) });
                    }
                if (a.StartsWith("Zombis/Puzles/") || a.StartsWith("Zombis/Campana/Puzles"))
                    foreach (Match m in Regex.Matches(s, @"(?<![\w.])Soltar\((?="")|(?<![\w.])Soltar\((?=s\.Nombre)"))
                        foreach (var alt in Alternativas(Hasta(s, m.Index + m.Length), par.Key, m.Index, new Resultado(), 3))
                            res.Dialogos.Add(new Dialogo { Archivo = a, Salida = "guion", Partes = Juntar(alt) });
                if (s.Contains("NombreDeRacha"))
                    foreach (Match m in Regex.Matches(s, @"""([\p{Lu} ]+ BAJA)""")) Uno(a, "Aviso", m.Groups[1].Value);
                if (a.StartsWith("Tutorial/TutorialManager") || a.StartsWith("Zombis/"))
                    foreach (Match m in Regex.Matches(s, @"(?:\breturn|\?|:)\s*" + Q)) { var t = m.Groups[1].Value; if (a.StartsWith("Tutorial/") ? t.Count(c => c == ' ') >= 1 : t.Count(c => c == ' ') >= 2 && char.IsUpper(t.TrimStart('¡', '¿')[0]) && !t.Contains("[Voz]")) Uno(a, a.StartsWith("Tutorial/") ? "Instructor" : "Aviso", Cruda(t), null, a.StartsWith("Tutorial/")); }
                foreach (Match m in Regex.Matches(s, @"override string Pista => " + Q)) Uno(a, "Vera", "PISTA: " + Cruda(m.Groups[1].Value), null, true);
                // avisos de los peligros del ambiente: los devuelve un metodo que mira donde esta el jugador
                foreach (Match m in Regex.Matches(s, @"\bstring\s+(?:Aviso|AvisoActual)\s*\([^)]*\)\s*"))
                {
                    int i = m.Index + m.Length;
                    var cuerpo = i < s.Length && s[i] == '{' ? s.Substring(i, Cierre(s, i) - i + 1) : Hasta(s, i + 2);
                    foreach (Match c in Regex.Matches(cuerpo, Q)) if (c.Groups[1].Value.Contains(" ")) Uno(a, "Aviso", Cruda(c.Groups[1].Value));
                }
            }
        }

        static readonly string[] CarpetasDeJuego = { "Niveles/", "Campana/", "Operacion/", "Mision/", "Secuencias/", "Dominio/", "Ambiente/", "Estandarte/",
            "Tutorial/", "Horda/", "Moba/", "Zombis/", "Rts/", "Player/", "Interaction/", "Vehicles/", "Presentation/" };

        // Las cadenas del archivo, con su $ si son interpoladas, sin desalinearse con las comillas anidadas.
        static IEnumerable<(int, string)> Literales(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\'') { i = FinDeCaracter(s, i); continue; }
                if (s[i] != '"') continue;
                int fin = FinDeCadena(s, i);
                if (fin < 0) continue;
                int desde = i > 0 && s[i - 1] == '$' ? i - 1 : i;
                yield return (desde, s.Substring(desde, fin - desde + 1));
                i = fin;
            }
        }

        // Frase para el jugador: dos palabras o mas, en mayusculas o con exclamacion (en el tutorial, cualquier oracion).
        static bool EsFrase(string literal, bool tutorial)
        {
            var t = Regex.Replace(literal.TrimStart('$'), @"\{[^{}]*\}|\\n", " ").Trim('"').Trim();
            if (t.Length < 5 || t.Contains("[Voz]") || t.StartsWith("[") || Regex.IsMatch(t, @"[_=<>]|\.cs|://")) return false;
            int letras = t.Count(char.IsLetter);
            if (letras < 5) return false;
            bool exclama = t.Contains("¡") || t.EndsWith("!");
            if (t.IndexOf(' ') < 0) return t == "RAFAGA";
            return exclama || t.Count(char.IsUpper) >= letras * 0.9f || tutorial && (t.EndsWith(".") || t.EndsWith(":"));
        }

        static string Cruda(string s) => s.Replace("\\n", " ").Replace("\\\"", "\"");
        static float Seg(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);

        static string Quien(string nombre, string texto)
        {
            var n = nombre.ToUpperInvariant();
            foreach (var (trozo, p) in new[] { ("ALDANA", "Aldana"), ("VEGA", "Vega"), ("KES", "Kes"), ("DOC", "Doc"), ("TADEO", "Tadeo"), ("KRELL", "Krell"),
                         ("IN\u00c9S", "Ines"), ("INES", "Ines"), ("VERA", "Vera"), ("TANO", "Tano"), ("EL\u00cdAS", "Elias"), ("MALENA", "Malena") })
                if (n.Contains(trozo)) return p;
            return texto.StartsWith("VERA:") ? "Vera" : "Narrador";
        }

        // ------------------------------------------------------------------ expresiones de texto
        static List<List<Parte>> Alternativas(string e, string archivo, int donde, Resultado res, int hondo)
        {
            var nada = new List<List<Parte>>();
            e = e.Trim();
            while (e.StartsWith("(") && Cierre(e, 0) == e.Length - 1) e = e.Substring(1, e.Length - 2).Trim();
            if (e.Length == 0 || e == "null" || e == "string.Empty") return nada;

            var t = Ternario(e);
            if (t != null) return Alternativas(t.Value.si, archivo, donde, res, hondo).Concat(Alternativas(t.Value.no, archivo, donde, res, hondo)).ToList();
            var nulo = Cortar(e, "??");
            if (nulo.Count > 1) return nulo.SelectMany(x => Alternativas(x, archivo, donde, res, hondo)).ToList();

            var sumandos = Cortar(e, '+');
            if (sumandos.Count > 1)
            {
                if (!sumandos.Any(s => s.Contains("\""))) return new List<List<Parte>> { new List<Parte> { new Parte { Hueco = e } } };
                var acumulado = new List<List<Parte>> { new List<Parte>() };
                foreach (var s in sumandos)
                {
                    var x = s.Trim();
                    var opciones = x.Contains("\"") ? Alternativas(x, archivo, donde, res, hondo) : new List<List<Parte>> { new List<Parte> { new Parte { Hueco = x } } };
                    if (opciones.Count == 0) opciones.Add(new List<Parte>());
                    acumulado = acumulado.SelectMany(a => opciones.Select(o => a.Concat(o).ToList())).Take(24).ToList();
                }
                return acumulado;
            }

            if (e.StartsWith("\"") || e.StartsWith("$\"") || e.StartsWith("@\"") || e.StartsWith("$@\""))
            {
                int fin = FinDeCadena(e, e.IndexOf('"'));
                if (fin == e.Length - 1) return Cadena(e, archivo, donde, res, hondo);
                // "texto".ToUpperInvariant() y parecidos
                if (fin > 0 && e.Substring(fin + 1).StartsWith(".")) return Cadena(e.Substring(0, fin + 1), archivo, donde, res, hondo);
            }

            var transforma = Regex.Match(e, @"^(.*)\.(ToUpperInvariant|ToUpper|Trim|ToLower|ToLowerInvariant)\(\)$", RegexOptions.Singleline);
            if (transforma.Success) return Alternativas(transforma.Groups[1].Value, archivo, donde, res, hondo);
            var frase = Regex.Match(e, @"^(?:[\w.]*\.)?Frase\((.*)\)$", RegexOptions.Singleline);
            if (frase.Success) return Alternativas(string.Join(" + ", Cortar(frase.Groups[1].Value, ',')), archivo, donde, res, hondo);
            var envuelto = Regex.Match(e, @"^(?:[\w.]*\.)?(Tildes|T|AvisoDeCombate|Mayus)\((.*)\)$", RegexOptions.Singleline);
            if (envuelto.Success) return Alternativas(Cortar(envuelto.Groups[2].Value, ',')[0], archivo, donde, res, hondo);

            return Resolver(e, archivo, donde, res, hondo);
        }

        static List<List<Parte>> Cadena(string e, string archivo, int donde, Resultado res, int hondo)
        {
            bool interpolada = e.StartsWith("$");
            var cuerpo = e.Substring(e.IndexOf('"') + 1); cuerpo = cuerpo.Substring(0, cuerpo.Length - 1);
            var alts = new List<List<Parte>> { new List<Parte>() };
            var lit = new StringBuilder();
            void Volcar() { if (lit.Length == 0) return; var s = lit.ToString(); foreach (var a in alts) a.Add(new Parte { Texto = s }); lit.Length = 0; }
            for (int i = 0; i < cuerpo.Length; i++)
            {
                char c = cuerpo[i];
                if (c == '\\' && i + 1 < cuerpo.Length) { char n = cuerpo[++i]; lit.Append(n == 'n' || n == 't' ? ' ' : n); continue; }
                if (interpolada && (c == '{' || c == '}') && i + 1 < cuerpo.Length && cuerpo[i + 1] == c) { lit.Append(c); i++; continue; }
                if (interpolada && c == '{')
                {
                    int j = Cierre(cuerpo, i);
                    var dentro = cuerpo.Substring(i + 1, j - i - 1);
                    var formato = Cortar(dentro, ':');
                    if (Ternario(dentro) == null && formato.Count > 1) dentro = formato[0];
                    Volcar();
                    var opciones = dentro.Contains("\"") ? Alternativas(dentro, archivo, donde, res, hondo + 1)
                        : new List<List<Parte>> { new List<Parte> { new Parte { Hueco = dentro.Trim() } } };
                    if (opciones.Count == 0) opciones.Add(new List<Parte>());
                    alts = alts.SelectMany(a => opciones.Select(o => a.Concat(o).ToList())).Take(24).ToList();
                    i = j;
                    continue;
                }
                lit.Append(c);
            }
            Volcar();
            return alts;
        }

        // El argumento es una variable, propiedad o llamada: se buscan los textos que la llenan (primero en el mismo archivo).
        static List<List<Parte>> Resolver(string e, string archivo, int donde, Resultado res, int hondo)
        {
            var nada = new List<List<Parte>>();
            var nombre = Regex.Match(Regex.Replace(e, @"\(.*\)$|\[.*\]$", "", RegexOptions.Singleline), @"[A-Za-z_]\w*$").Value;
            if (nombre.Length == 0 || hondo > 3) { res.SinResolver.Add(archivo.Substring(Raiz.Length + 1) + " : " + e); return nada; }
            if (EsParametro(fuentes[archivo], donde, nombre)) return nada;   // lo reenvia: el texto se ve en quien llama

            bool llamada = e.EndsWith(")");
            var lugares = new[] { archivo }.Concat(fuentes.Keys.Where(k => k != archivo));
            foreach (var f in lugares)
            {
                if (f != archivo && !e.Contains(".") && !llamada && nombre.Length < 5) continue;
                var codigo = fuentes[f];
                var hallados = new List<List<Parte>>();
                var patron = llamada
                    ? new Regex(@"\bstring\s+" + nombre + @"\s*\([^)]*\)\s*(?=\{|=>)")
                    : new Regex(@"(?<![\w.])(?:this\.)?" + nombre + @"\s*(?:=>|(?<![=!<>+])=(?!=))");
                foreach (Match m in patron.Matches(codigo))
                {
                    int i = m.Index + m.Length;
                    string cuerpo;
                    if (llamada)
                    {
                        if (codigo.Substring(i).StartsWith("=>")) cuerpo = Hasta(codigo, i + 2);
                        else { int llave = codigo.IndexOf('{', m.Index + m.Length - 1); cuerpo = codigo.Substring(llave, Cierre(codigo, llave) - llave + 1); }
                    }
                    else cuerpo = Hasta(codigo, i);
                    if (!cuerpo.Contains("\"")) continue;
                    if (llamada && cuerpo.StartsWith("{"))
                        foreach (Match r in Regex.Matches(cuerpo, @"return\s+([^;]*"".*?);", RegexOptions.Singleline)) hallados.AddRange(Alternativas(r.Groups[1].Value, f, m.Index, res, hondo + 1));
                    else
                    {
                        var x = cuerpo.Trim();
                        var lista = Regex.Match(x, @"^(?:new\s*[\w\[\]]*\s*)?\{(.*)\}$", RegexOptions.Singleline);
                        if (lista.Success) foreach (var uno in Cortar(lista.Groups[1].Value, ',')) hallados.AddRange(Alternativas(uno, f, m.Index, res, hondo + 1));
                        else hallados.AddRange(Alternativas(x, f, m.Index, res, hondo + 1));
                    }
                }
                if (hallados.Count > 0) return hallados;
            }
            res.SinResolver.Add(archivo.Substring(Raiz.Length + 1) + " : " + e);
            return nada;
        }

        // ------------------------------------------------------------------ lectura de C#
        static List<Parte> Juntar(List<Parte> p)
        {
            var r = new List<Parte>();
            foreach (var x in p)
                if (x.Hueco == null && r.Count > 0 && r[r.Count - 1].Hueco == null) r[r.Count - 1] = new Parte { Texto = r[r.Count - 1].Texto + x.Texto };
                else r.Add(x);
            return r;
        }

        static string Hasta(string s, int i)
        {
            int n = 0;
            for (int j = i; j < s.Length; j++)
            {
                char c = s[j];
                if (c == '"') { j = FinDeCadena(s, j); if (j < 0) break; continue; }
                if (c == '\'') { j = FinDeCaracter(s, j); continue; }
                if ("([{".IndexOf(c) >= 0) n++;
                else if (")]}".IndexOf(c) >= 0) { if (n == 0) return s.Substring(i, j - i); n--; }
                else if ((c == ';' || c == ',') && n == 0) return s.Substring(i, j - i);
            }
            return s.Substring(i);
        }

        static string SinComentarios(string s)
        {
            var r = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '/' && i + 1 < s.Length && s[i + 1] == '/') { while (i < s.Length && s[i] != '\n') i++; r.Append('\n'); continue; }
                if (c == '/' && i + 1 < s.Length && s[i + 1] == '*') { i += 2; while (i + 1 < s.Length && !(s[i] == '*' && s[i + 1] == '/')) { if (s[i] == '\n') r.Append('\n'); i++; } i++; continue; }
                if (c == '"') { int f = FinDeCadena(s, i); if (f > 0) { r.Append(s, i, f - i + 1); i = f; continue; } }
                if (c == '\'') { int f = FinDeCaracter(s, i); r.Append(s, i, f - i + 1); i = f; continue; }
                r.Append(c);
            }
            return r.ToString();
        }

        static int FinDeCaracter(string s, int i)
        {
            int j = i + 1;
            if (j < s.Length && s[j] == '\\') j += 2; else j += 1;
            while (j < s.Length && s[j] != '\'' && j - i < 8) j++;
            return j < s.Length && s[j] == '\'' ? j : i;
        }

        // i apunta a la comilla. Cuenta las llaves de una interpolada, que pueden traer comillas adentro.
        static int FinDeCadena(string s, int i)
        {
            bool verbatim = i > 0 && (s[i - 1] == '@' || i > 1 && s[i - 2] == '@' && s[i - 1] == '$');
            bool interpolada = i > 0 && (s[i - 1] == '$' || i > 1 && s[i - 2] == '$' && s[i - 1] == '@');
            for (int j = i + 1; j < s.Length; j++)
            {
                if (verbatim) { if (s[j] == '"') { if (j + 1 < s.Length && s[j + 1] == '"') { j++; continue; } return j; } continue; }
                if (s[j] == '\\') { j++; continue; }
                if (interpolada && s[j] == '{')
                {
                    if (j + 1 < s.Length && s[j + 1] == '{') { j++; continue; }
                    int n = 1;
                    while (++j < s.Length && n > 0) { if (s[j] == '"') j = FinDeCadena(s, j); else if (s[j] == '{') n++; else if (s[j] == '}') n--; if (j < 0) return -1; }
                    j--; continue;
                }
                if (s[j] == '"') return j;
                if (s[j] == '\n') return -1;
            }
            return -1;
        }

        static int Cierre(string s, int abre)
        {
            int n = 0;
            for (int j = abre; j < s.Length; j++)
            {
                char c = s[j];
                if (c == '"') { j = FinDeCadena(s, j); if (j < 0) return -1; continue; }
                if (c == '\'') { j = FinDeCaracter(s, j); continue; }
                if ("([{".IndexOf(c) >= 0) n++;
                else if (")]}".IndexOf(c) >= 0 && --n == 0) return j;
            }
            return -1;
        }

        static List<string> Cortar(string s, char sep) => Cortar(s, sep.ToString());

        static List<string> Cortar(string s, string sep)
        {
            var r = new List<string>();
            int n = 0, desde = 0;
            for (int j = 0; j < s.Length; j++)
            {
                char c = s[j];
                if (c == '"') { j = FinDeCadena(s, j); if (j < 0) break; continue; }
                if (c == '\'') { j = FinDeCaracter(s, j); continue; }
                if ("([{".IndexOf(c) >= 0) n++;
                else if (")]}".IndexOf(c) >= 0) n--;
                else if (n == 0 && string.CompareOrdinal(s, j, sep, 0, sep.Length) == 0 && !(sep == "+" && (j + 1 < s.Length && s[j + 1] == '+' || j > 0 && s[j - 1] == '+')) && !(sep == ":" && j + 1 < s.Length && s[j + 1] == ':'))
                { r.Add(s.Substring(desde, j - desde)); desde = j + sep.Length; j += sep.Length - 1; }
            }
            r.Add(s.Substring(Mathf.Min(desde, s.Length)));
            return r;
        }

        static (string si, string no)? Ternario(string s)
        {
            int n = 0, preguntas = 0, q = -1;
            for (int j = 0; j < s.Length; j++)
            {
                char c = s[j];
                if (c == '"') { j = FinDeCadena(s, j); if (j < 0) return null; continue; }
                if (c == '\'') { j = FinDeCaracter(s, j); continue; }
                if ("([{".IndexOf(c) >= 0) n++;
                else if (")]}".IndexOf(c) >= 0) n--;
                else if (n != 0) continue;
                else if (c == '?' && j + 1 < s.Length && s[j + 1] != '?' && s[j + 1] != '.' && (j == 0 || s[j - 1] != '?')) { if (q < 0) q = j; preguntas++; }
                else if (c == ':' && q >= 0 && --preguntas == 0) return (s.Substring(q + 1, j - q - 1), s.Substring(j + 1));
            }
            return null;
        }

        static bool DentroDeCadena(string s, int i)
        {
            int ini = s.LastIndexOf('\n', i) + 1;
            for (int j = ini; j < i; j++)
                if (s[j] == '"') { int f = FinDeCadena(s, j); if (f < 0 || f >= i) return true; j = f; }
                else if (s[j] == '\'') j = FinDeCaracter(s, j);
            return false;
        }

        static bool EsDeclaracion(string s, int nombre, int cierra)
        {
            int ini = s.LastIndexOf('\n', nombre) + 1;
            var antes = s.Substring(ini, nombre - ini);
            return Regex.IsMatch(antes, @"\b(void|bool|string|int|float|Text)\s*$");
        }

        static bool EsParametro(string codigo, int donde, string nombre)
        {
            var cabeceras = Regex.Matches(codigo.Substring(0, donde), @"(?:(?:public|private|internal|protected|static|override|virtual|void|bool|int|float|string)\s+)+[\w<>\[\]]+\s*\(([^()]*)\)\s*(?:\{|=>)");
            if (cabeceras.Count > 0 && Regex.IsMatch(cabeceras[cabeceras.Count - 1].Groups[1].Value, @"\b" + nombre + @"\b")) return true;
            // parametro de una lambda cercana: nombre => ... o (a, nombre) => ...
            var cerca = codigo.Substring(Mathf.Max(0, donde - 200), donde - Mathf.Max(0, donde - 200));
            return Regex.IsMatch(cerca, @"(?:\b" + nombre + @"\b|\([^()]*\b" + nombre + @"\b[^()]*\))\s*=>\s*\{?[^{}]*$");
        }

        [MenuItem("Strategic Point/Audio/Inventario de dialogos")]
        public static void Exportar()
        {
            var r = Escanear();
            var sb = new StringBuilder();
            foreach (var d in r.Dialogos) sb.Append(d.Fijo ? "fijo" : "armado").Append('\t').Append(d.Salida).Append('\t').Append(d.Archivo).Append(':').Append(d.Linea).Append('\t').Append(d.Plantilla).Append('\n');
            foreach (var s in r.SinResolver.Distinct()) sb.Append("sin_resolver\t\t").Append(s.Replace('\n', ' ')).Append('\n');
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/dialogos.tsv", sb.ToString());
            Debug.Log($"[Dialogos] {r.Dialogos.Count} textos ({r.Dialogos.Count(d => d.Fijo)} fijos), {r.SinResolver.Distinct().Count()} sin resolver");
        }
    }
}
