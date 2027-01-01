using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SP.Sonido.Voz;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Fase 4 (H): que clips tienen que existir (a partir del inventario), las plantillas de los textos armados y el vocabulario de
    // los huecos. Es la unica fuente: el generador (Tools/Sonido/generar_voces.py) sintetiza lo que dice este manifiesto y la
    // prueba F4-H-DIALOGOS comprueba que este todo y que no haya quedado viejo.
    public static class ManifiestoDeVoces
    {
        public sealed class Clip
        {
            public string Ruta, Personaje, Texto;   // Ruta bajo Resources/Audio, sin extension
            public bool Radio;
            public float Maximo;
        }

        public const string Plantillas = "Assets/_Project/Resources/Audio/Voces/plantillas.txt";
        public const string Lista = "Assets/_Project/Resources/Audio/Voces/lista.tsv";
        static readonly string[] Ordenes = { "Entendido.", "Voy.", "Listo, jefe.", "En camino.", "Recibido.", "Dale, voy." };

        // Que puede entrar en un hueco. Un hueco cuya expresion no este aca pone la prueba en rojo: hay que decidir como se dice.
        public static readonly (string patron, string muestra)[] Huecos =
        {
            (@"Nombre|nombre|DisplayName|ClassName|quien|operador|Presa|caido|Titulo|titulo|QuienDebe|nombreDelRol|NombreParaOrden|NombreCorto|Jefe\.NombreDelJefe", "Kes"),
            (@"Rotulos|CurrentWeaponKind|currentFormation|Simbolos|PuzleCambioDeVia|FormulaDeOlas\.Nombre|Letra\(|\.letra|\.lado|Torres", "RECTA"),
            (@"^que$|^accion$|^verbo$|VerboDeUso|^lado$|ladoMecha|^Ayuda$|^por$|TextoDeRecord|motivo|TextoDePista|TextoRecordatorioDeLaToma|TextoOcupadoEnLaRadio|TextoDeRecuperar|AvisoDeAlivio|AvisoDeInicio|marea|nuevo|LetrasDe|Objetivo|Sesion\.Motivo|HistoriaSalNegra|Opciones|^texto$", null),
            (@"TextoActual|^m$|Bajas|^seg$|^total$|partida\.capitulo|[Cc]hapas|^van$|MaximoSimultaneo|^numero$|Superadas|Enviada|AliadosPara|CamionetasDel|IndexOf|Restantes|granadasNuevas|Distancia|Alcance|Granadas|^Dano$|Agresividad|Punteria|faltan|Join|Cantidad|^tramos$|^esperando$|guardado|Indice|^s$|Count|Length|Ola|ola|Ronda|Capturas|Rondas|Puntos|puntos|Meta|grupo|group|premio|Premio|precio|Costo|indice|^[kijnd]( \+ 1)?$|\(.*\+ 1\)|sub|Segundos|segundos|ToInt|torretas|Torres|TorresDeTorreta|Total|Juntad|Cuenta|radio|Radio|milicias|PorRonda|Punto|Fusibles|Destruid|Desactivad|Vivos|Solucion|\.numero|EnemigosDe|Puntaje|Reloj|faltan|mecha|Largo|Progreso|CantidadDe|Alivio", "3"),
        };

        public static string MuestraDe(string hueco)
        {
            foreach (var (patron, muestra) in Huecos) if (Regex.IsMatch(hueco, patron)) return muestra ?? "";
            return null;
        }

        // Nombres que se meten en los textos armados.
        public static List<string> Vocabulario()
        {
            var v = new HashSet<string> { "Vega", "Kes", "Doc", "Ines", "Tano", "Malena", "Elias", "Aliado", "Refuerzo", "Civil", "Enemigo",
                "Asalto", "Médico", "Francotirador", "Flanqueador", "Pesado", "Escudero", "Fusilero", "Ingeniero", "Comandante",
                "A", "B", "C", "D", "E", "F", "A y B", "A y C", "B y C", "TU BANDERA", "LA BANDERA ENEMIGA", "DESVIO", "RECTA", "CUALQUIER ALIADO" };
            var asignado = new Regex(@"(?<![\w])(?:Nombre|nombre|titulo|Titulo|nombreDelRol|Truco|accion|verbo|VerboDeUso|lado|ladoMecha)\s*(?:=|=>)\s*""([^""{}\\]{2,48})""");
            foreach (var ruta in Directory.GetFiles(EscanerDeDialogos.Raiz, "*.cs", SearchOption.AllDirectories))
            {
                var r = ruta.Replace('\\', '/');
                if (r.Contains("/Editor/") || r.Contains("/Core/") || r.Contains("/Mil/") || r.Contains("/Vida/") || r.Contains("/Galerias/")) continue;
                foreach (Match m in asignado.Matches(File.ReadAllText(ruta))) if (m.Groups[1].Value.Any(char.IsLetter)) v.Add(m.Groups[1].Value);
            }
            foreach (var n in SP.Dominio.RotulosDePuntos.DeDominio.Frase) v.Add(n);
            foreach (var c in new[] { "Fusilero", "Asalto", "Médico", "Medico", "Francotirador", "Pesado", "Explorador", "Comando" }) v.Add("Recluta " + c);
            foreach (var n in new[] { "Recluta", "CARGA PORTÓN", "CARGA PORTÓN NORTE", "CARGA OESTE", "CARGA ESTE", "PORTÓN NORTE", "COMPUTADORA",
                         SP.Operacion.TanqueJefe.NombreDelJefe, SP.Operacion.ReparacionDeTanque.AvisoDeInicio, "KES:" }) v.Add(n);
            // tutorial: las teclas que faltan apretar, en cualquier combinacion
            for (int mascara = 1; mascara < 16; mascara++)
                v.Add(string.Join("  ", new[] { "W", "A", "S", "D" }.Where((t, i) => (mascara & (1 << i)) != 0)));
            foreach (var n in System.Enum.GetNames(typeof(SP.Player.FormationKind))) v.Add(n);
            foreach (SP.Rts.TipoDeEdificio t in System.Enum.GetValues(typeof(SP.Rts.TipoDeEdificio))) v.Add(SP.Rts.RtsCatalogo.De(t).Nombre);
            foreach (SP.Rts.TipoDeUnidad t in System.Enum.GetValues(typeof(SP.Rts.TipoDeUnidad))) v.Add(SP.Rts.RtsCatalogo.De(t).Nombre);
            foreach (SP.Rts.Mejora t in System.Enum.GetValues(typeof(SP.Rts.Mejora))) v.Add(SP.Rts.RtsCatalogo.De(t).Nombre);
            v.Add("la batería"); v.Add("el bulto");
            foreach (var n in SP.Zombis.NivelZombi.Nombres.Concat(SP.Zombis.NivelZombi.Simbolos)) v.Add(n);
            foreach (var n in SP.Moba.DatosMoba.NombresDeBando.Concat(SP.Moba.MapaMoba.NombresDeCarril)) v.Add(n);
            foreach (var f in SP.Bestiario.CatalogoDeEnemigos.Todos) v.Add(f.Nombre);
            foreach (var f in SP.Horda.CatalogoDeInfectados.Todas) { v.Add(f.Nombre); v.Add(f.Truco); }
            foreach (SP.Combat.WeaponKind w in System.Enum.GetValues(typeof(SP.Combat.WeaponKind))) v.Add(w.ToString());
            return v.Where(x => !string.IsNullOrWhiteSpace(x) && !x.Contains("_")).OrderBy(x => x, System.StringComparer.Ordinal).ToList();
        }

        public static string TextoDePlantillas(EscanerDeDialogos.Resultado r)
        {
            var lineas = new SortedSet<string>(System.StringComparer.Ordinal);
            foreach (var d in r.Dialogos.Where(d => !d.Fijo))
            {
                var trozos = new List<string> { "" };
                foreach (var p in d.Partes)
                    if (p.Hueco != null) trozos.Add("");
                    else trozos[trozos.Count - 1] += ArmadoDeFrases.Normalizar(p.Texto.Replace('\t', ' ')) is string s ? (p.Texto.StartsWith(" ") ? " " : "") + s + (p.Texto.EndsWith(" ") ? " " : "") : "";
                if (trozos.Sum(t => t.Count(char.IsLetter)) >= 2) lineas.Add(string.Join("\t", trozos));
            }
            return string.Join("\n", lineas) + "\n";
        }

        public static List<Clip> Armar(EscanerDeDialogos.Resultado r)
        {
            var clips = new Dictionary<string, Clip>();
            void Sumar(string ruta, string personaje, string texto, bool radio = false, float maximo = 0f)
            {
                if (clips.TryGetValue(ruta, out var ya) && ArmadoDeFrases.SinTildes(ya.Texto) == ya.Texto && ArmadoDeFrases.SinTildes(texto) != texto) ya.Texto = texto;
                if (texto.Any(char.IsLetterOrDigit) && !clips.ContainsKey(ruta)) clips[ruta] = new Clip { Ruta = ruta, Personaje = personaje, Texto = texto, Radio = radio, Maximo = maximo };
            }
            void Frase(string personaje, string texto, bool radio = false, float maximo = 0f)
            {
                var t = ArmadoDeFrases.Normalizar(texto);
                Sumar("Voces/" + ArmadoDeFrases.Clave(t), personaje, t, radio, maximo);
            }
            foreach (var d in r.Dialogos.Where(d => d.Id != null)) Sumar(d.Id, d.Personaje, d.Plantilla, d.Radio, d.Maximo);
            foreach (var d in r.Dialogos.Where(d => d.Id == null && d.Fijo)) Frase(d.Personaje, d.Plantilla, d.Radio, d.Maximo);
            foreach (var d in r.Dialogos.Where(d => !d.Fijo))
                foreach (var p in d.Partes.Where(p => p.Hueco == null)) Frase(d.Personaje, p.Texto);
            foreach (var n in Vocabulario()) Frase("Aviso", n);
            for (int i = 0; i < 100; i++) Frase("Aviso", i.ToString());
            foreach (var n in new[] { "cien", "ciento", "200", "300", "400", "500", "600", "700", "800", "900", "mil", "de", "a", "más", "por ciento" }) Frase("Aviso", n);
            for (int i = 0; i < Ordenes.Length; i++) Sumar("Voces/orden_" + (i + 1), i % 2 == 0 ? "Soldado" : "Soldado2", Ordenes[i], true);
            return clips.Values.OrderBy(c => c.Ruta, System.StringComparer.Ordinal).ToList();
        }

        public static void Exportar()
        {
            var r = EscanerDeDialogos.Escanear();
            var sb = new StringBuilder();
            foreach (var c in Armar(r))
                sb.Append(c.Ruta).Append('\t').Append(c.Personaje).Append('\t').Append(c.Radio ? 1 : 0).Append('\t')
                  .Append(c.Maximo.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('\t').Append(c.Texto.Replace('\t', ' ').Replace('\n', ' ')).Append('\n');
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/voces.tsv", sb.ToString());
            File.WriteAllText(Plantillas, TextoDePlantillas(r));
            EscanerDeDialogos.Exportar();
        }
    }
}
