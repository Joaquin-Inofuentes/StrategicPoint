using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using SP.Sonido;
using SP.Sonido.Voz;
using UnityEditor;
using UnityEngine;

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
            var hoja = File.ReadAllText("Assets/_Project/Resources/Audio/Usuario/LEEME.md");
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

        [Coherencia("F4-H-MUSICA cada tema con sus tres partes, ver o perseguir no trae la accion, alternancia y salidas")]
        static List<string> F4HMusica()
        {
            var f = new List<string>();
            foreach (Pista p in System.Enum.GetValues(typeof(Pista)))
            {
                int n = MusicaDeUsuario.Cantidad(p);
                if (n == 0 && p != Pista.Selector) f.Add("sin tema: " + p);
                for (int i = 0; i < n; i++)
                {
                    var t = MusicaDeUsuario.Tema(p, i);
                    if (t.Intro == null || t.Loop == null || t.Final == null) f.Add($"{p} {i + 1}: falta una parte");
                }
            }
            foreach (var viejo in new[] { "Calm", "Action", "SA_Calma", "SA_Accion" })
                if (F4HHayClip("Audio/Music/" + viejo)) f.Add("la musica vieja sigue en el build: " + viejo);

            var pedidos = new List<MusicaPedidaEvent>();
            var c = new ControladorDeMusica(p => p == Pista.Selector ? 0 : p == Pista.Calma ? 2 : 1, pedidos.Add);
            var mision = new MomentoDeMusica { Mision = true };
            float reloj = 0f;
            c.Paso(new MomentoDeMusica { Menu = true }, reloj);
            c.Paso(new MomentoDeMusica { Menu = true, Selector = true }, reloj);
            if (pedidos.Count != 1 || pedidos[0].Ranura != Pista.Menu) f.Add("el selector sin tema propio tenia que seguir con el del menu");
            c.Paso(mision, reloj);
            if (pedidos.Last().Ranura != Pista.Calma || pedidos.Last().Tema != 0) f.Add("en la mision sin golpes va la calma 1");
            c.Combate.Golpe(1f); c.Combate.Golpe(20f); c.Combate.Golpe(21f); c.Paso(mision, 21f);
            if (pedidos.Last().Ranura != Pista.Calma) f.Add("golpes sueltos no son combate");
            c.Combate.Golpe(22f); c.Paso(mision, 22f);
            if (pedidos.Last().Ranura != Pista.Accion || pedidos.Last().Salida != Salida.Cruce) f.Add("tres golpes seguidos tenian que traer la accion");
            c.Paso(mision, 36f);
            if (pedidos.Last().Ranura != Pista.Accion) f.Add("la accion se fue antes del minimo");
            c.Paso(mision, 38f);
            var vuelta = pedidos.Last();
            if (vuelta.Ranura != Pista.Calma || vuelta.Tema != 1 || vuelta.Salida != Salida.EsperarFinal) f.Add("al terminar el combate: calma 2 despues del final de la accion");
            mision.CombateForzado = true; c.Paso(mision, 40f);
            if (pedidos.Last().Ranura != Pista.Accion) f.Add("la emboscada fuerza la accion");
            c.Paso(new MomentoDeMusica { Introduccion = true, Menu = true }, 41f);
            if (pedidos.Last().Ranura != Pista.Introduccion) f.Add("la introduccion gana");
            c.Paso(default, 42f);
            if (pedidos.Last().Ranura != null || pedidos.Last().Salida != Salida.ConFinal) f.Add("al salir tiene que sonar el final");

            var rampa = VistaDeMusica.Rampa(new[] { 0f, 0.5f }, new[] { 0.1f, -0.1f }, 100);
            if (Mathf.Abs(rampa[0] + 0.1f) > 1e-5f || Mathf.Abs(rampa[1] - 0.6f) > 1e-5f || Mathf.Abs(rampa[198]) > 0.002f || Mathf.Abs(rampa[199]) > 0.007f)
                f.Add("la rampa de union no parte del final de la intro o no termina en cero");
            return f;
        }

        static bool F4HHayClip(string ruta) => Resources.Load<AudioClip>(ruta) != null;

        [Coherencia("F4-H-DIALOGOS todo texto que se dice tiene voz y ninguna quedo vieja respecto de su texto")]
        static List<string> F4HDialogos()
        {
            var f = new List<string>();
            var r = EscanerDeDialogos.Escanear();
            foreach (var s in r.SinResolver.Distinct())
                if (!F4HNoEsTexto(s)) f.Add("no se encuentra el texto de " + s);
            var plantillas = ManifiestoDeVoces.TextoDePlantillas(r);
            if (!File.Exists(ManifiestoDeVoces.Plantillas) || File.ReadAllText(ManifiestoDeVoces.Plantillas) != plantillas)
                f.Add("plantillas.txt esta vieja: correr ManifiestoDeVoces.Exportar y generar_voces.py");
            var armado = new ArmadoDeFrases(F4HHayClip, plantillas);
            var grabado = new Dictionary<string, string>();
            foreach (var l in File.ReadAllLines(ManifiestoDeVoces.Lista).Skip(1)) { var c = l.Split('\t'); if (c.Length == 4) grabado[c[0]] = c[3]; }

            // huella: cada clip tiene que decir el texto de hoy
            foreach (var c in ManifiestoDeVoces.Armar(r))
            {
                if (!F4HHayClip("Audio/" + c.Ruta)) f.Add($"sin voz: {c.Ruta} «{c.Texto}»");
                else if (!grabado.TryGetValue(c.Ruta, out var dicho) || ArmadoDeFrases.Clave(dicho) != ArmadoDeFrases.Clave(c.Texto)) f.Add($"voz vieja: {c.Ruta} «{c.Texto}»");
            }
            // los textos armados se pueden decir enteros
            foreach (var d in r.Dialogos.Where(d => !d.Fijo))
            {
                var muestra = "";
                bool conocido = true;
                foreach (var p in d.Partes)
                {
                    if (p.Hueco == null) { muestra += p.Texto; continue; }
                    var m = ManifiestoDeVoces.MuestraDe(p.Hueco);
                    if (m == null) { f.Add($"hueco sin clasificar {{{p.Hueco}}} en {d.Archivo}:{d.Linea} (ManifiestoDeVoces.Huecos)"); conocido = false; }
                    muestra += m;
                }
                if (conocido && muestra.Any(char.IsLetter) && armado.Resolver(muestra) == null) f.Add($"no se arma: «{muestra}» ({d.Archivo}:{d.Linea})");
            }
            foreach (var n in ManifiestoDeVoces.Vocabulario()) if (armado.Resolver(n) == null) f.Add("nombre sin voz: " + n);
            foreach (var n in new long[] { 0, 7, 45, 100, 135, 999, 1000, 2350 })
                if (armado.Resolver(n.ToString()) == null) f.Add("numero que no se dice: " + n);
            return f.Count > 40 ? f.Take(40).Append($"... y {f.Count - 40} mas").ToList() : f;
        }

        // Argumentos que el escaner no resuelve porque no son texto hablado (red, sonidos, posiciones, carteles en 3D).
        static bool F4HNoEsTexto(string s)
            => Regex.IsMatch(s, @" : (E\.|M\.|SfxKind\.|Tipo\.|SP\.UI\.Transiciones|Transiciones\.|w =>|Sonar\(|camara\.|go\.|arena\.|a\.transform|transform|new GameObject|SP_|v$|punto$|false$|par$|p$|p\.De|g\.Par|System\.Math|UiDeHistoria|ResultadoDeCompra|CatalogoDeUnidades\.Validar|new Texture2D|Cartel\(Camara|cartel$|alerta$|\(EstadoDeOlas\)|motivo\w*$|f\.S\(|Figurante|bando$|claves\[q\]\.voz|linea\.Value|capitulo\.Radio|SP\.Core)")
               || Regex.IsMatch(s, @"^(Red/(SesionEnRed|Campana|Lobby)|Enemigos/|Horda/EnemigoInfectado|Mil/|Vida/|Core/)")
               || Regex.IsMatch(s, @": (texto|m|quien|visible)$");   // reenvian lo que les llega: se ve en quien llama

        sealed class F4HSalida : ISalidaDeVoz
        {
            public bool Sonando { get; set; }
            public readonly List<string> Sonaron = new List<string>();
            public int Cortes;
            public void Reproducir(IReadOnlyList<string> clips, bool enPausaTambien) { Sonaron.Add(string.Join("+", clips)); Sonando = true; }
            public void Cortar() { Cortes++; Sonando = false; }
        }

        [Coherencia("F4-H-CONTROLADOR el dialogo gana, la guia espera, no se repite, callar vacia la cola y los numeros se arman")]
        static List<string> F4HControlador()
        {
            var f = new List<string>();
            float t = 100f;
            var hay = new HashSet<string>();
            foreach (var x in new[] { "uno", "guia", "charla", "otra", "ciento", "35", "mil", "2", "Kes", "cayó" }) hay.Add(ArmadoDeFrases.Voces + ArmadoDeFrases.Clave(x));
            var salida = new F4HSalida();
            var c = new ControladorDeVoz(new ArmadoDeFrases(hay.Contains, "\t cayó\n"), hay.Contains, salida, () => t);
            string R(string x) => ArmadoDeFrases.Voces + ArmadoDeFrases.Clave(x);
            void Decir(string x, PrioridadDeVoz p, bool cadena = false) => c.Recibir(new DialogoEvent(null, "x", x, p, false, cadena));

            Decir("charla", PrioridadDeVoz.Historia);
            Decir("uno", PrioridadDeVoz.Aviso);
            Decir("guia", PrioridadDeVoz.Guia);
            if (salida.Sonaron.Count != 1) f.Add("algo le hablo encima al dialogo");
            salida.Sonando = true; c.Paso();
            if (salida.Sonaron.Count != 1) f.Add("la cola avanzo mientras sonaba (o en pausa)");
            salida.Sonando = false; c.Paso();
            if (salida.Sonaron.Last() != R("guia")) f.Add("la guia no retomo al terminar el dialogo");
            salida.Sonando = false; c.Paso();
            if (salida.Sonaron.Count != 2) f.Add("el aviso tapado tenia que perderse");
            Decir("uno", PrioridadDeVoz.Aviso); salida.Sonando = false; Decir("uno", PrioridadDeVoz.Aviso);
            if (salida.Sonaron.Count != 3) f.Add("el mismo aviso se repitio en seguida");
            t += 20f;
            Decir("charla", PrioridadDeVoz.Historia); Decir("otra", PrioridadDeVoz.Historia, true);
            c.Callar(); c.Paso();
            if (salida.Cortes == 0 || salida.Sonaron.Last() == R("otra")) f.Add("callar (saltar escena) no vacio la cola");
            var a = new ArmadoDeFrases(hay.Contains, "\t cayó\n");
            var n = a.Resolver("135");
            if (n == null || string.Join("+", n) != R("ciento") + "+" + R("35")) f.Add("135 mal armado");
            var caido = a.Resolver("SOLDADO_2_KES cayó");
            if (caido == null || string.Join("+", caido) != R("Kes") + "+" + R("cayó")) f.Add("nombre + frase mal armado");
            if (a.Resolver("Nadie cayó") != null) f.Add("una frase con una parte sin voz no se dice a medias");
            return f;
        }

        [Coherencia("F4-H-SINCARGAR un clip que todavia no cargo (web) no se da por terminado, no se lee su duracion y la tabla coincide")]
        static List<string> F4HSinCargar()
        {
            var f = new List<string>();
            float t = 0f;
            var estado = new Dictionary<string, CargaDeClip> { { "a", CargaDeClip.SinCargar }, { "b", CargaDeClip.Cargado }, { "c", CargaDeClip.Cargando } };
            var pedidos = new List<string>();
            var fila = new FilaDeVoz(r => estado[r], pedidos.Add, () => t);
            fila.Poner(new[] { "a", "b" });
            if (string.Join(",", pedidos) != "a,b") f.Add("la carga no se pide antes de reproducir");
            if (fila.Siguiente() != null || !fila.Pendiente) f.Add("con el clip sin cargar se dio por dicho o se salteo");
            estado["a"] = CargaDeClip.Cargando; t = 2f;
            if (fila.Siguiente() != null || !fila.Pendiente) f.Add("mientras carga tiene que seguir esperando");
            estado["a"] = CargaDeClip.Cargado;
            if (fila.Siguiente() != "a" || fila.Siguiente() != "b" || fila.Pendiente) f.Add("al cargar no salieron en orden");
            fila.Poner(new[] { "c", "b" }); fila.Siguiente(); t += FilaDeVoz.EsperaMaxima + 1f;
            if (fila.Siguiente() != null || fila.Siguiente() != "b") f.Add("un clip que nunca llega traba la voz");

            var recientes = new ClipsRecientes();
            string soltado = null;
            for (int i = 0; i <= ClipsRecientes.Tope; i++) soltado = recientes.Usar("c" + i);
            if (soltado != "c0" || recientes.Cantidad != ClipsRecientes.Tope) f.Add("la memoria de voces no suelta el clip mas viejo al pasar el tope");

            var tabla = new TablaDeDuraciones(Resources.Load<TextAsset>(ArmadoDeFrases.Voces + "duraciones").text);
            var n1 = "Audio/Historia/n1_a1";
            var clip = Resources.Load<AudioClip>(n1);
            if (!tabla.Existe(n1) || Mathf.Abs(tabla.Total(new[] { n1 }) - clip.length) > 0.15f) f.Add("la tabla de duraciones no coincide con los clips");
            if (tabla.Cantidad != File.ReadAllLines(ManifiestoDeVoces.Lista).Length - 1) f.Add("la tabla no tiene todos los clips");

            // un clip real sin sus datos: nadie lee su duracion
            clip.UnloadAudioData();
            if (clip.loadState != AudioDataLoadState.Loaded && Mathf.Abs(SP.Presentation.SfxDuracion.De(clip, 7f) - 7f) > 0.001f && !SP.Presentation.SfxDuracion.Cargado(clip))
                f.Add("con el clip sin cargar no devolvio el valor de reserva");

            var lee = new Regex(@"\b\w*([Cc]lip|seco|[Vv]oz)\w*(\.clip)?\??\.length\b");
            foreach (var ruta in Directory.GetFiles(EscanerDeDialogos.Raiz, "*.cs", SearchOption.AllDirectories))
            {
                var r = ruta.Replace('\\', '/');
                if (r.Contains("/Editor/") || r.EndsWith("SfxDuracion.cs") || r.EndsWith("VozDeCinematica.cs") || r.EndsWith("EntornoSonoro.cs")) continue;
                int n = 0;
                foreach (var l in File.ReadAllLines(ruta)) { n++; if (lee.IsMatch(l.Split(new[] { "//" }, System.StringSplitOptions.None)[0])) f.Add($"{r}:{n} lee la duracion de un clip sin SfxDuracion"); }
            }
            return f;
        }

        [Coherencia("F4-H-VISTOS todo lo que alguna corrida en Play pidio decir se puede decir (las indicaciones de tecla no se piden)")]
        static List<string> F4HVistos()
        {
            var f = new List<string>();
            var armado = new ArmadoDeFrases(F4HHayClip, File.ReadAllText(ManifiestoDeVoces.Plantillas));
            foreach (var l in File.ReadAllLines("Assets/_Project/Scripts/Sonido/Voz/Editor/vistos_en_juego.txt"))
            {
                var dicho = l.Length == 0 || l[0] == '#' ? null : Dialogo.LoDicho(l);
                if (dicho != null && armado.Resolver(dicho) == null) f.Add("sin voz: " + l);
            }
            if (Dialogo.LoDicho("[E] Subir al vehículo") != null || Dialogo.LoDicho("Mantener [E] para revivir a Kes") != null
                || Dialogo.LoDicho("DEBÉS SER ASALTO  ·  [Q] ENVIAR A VEGA") != "DEBÉS SER ASALTO") f.Add("las indicaciones de tecla no se filtran");
            if (SP.UI.NombresVisibles.Limpiar("SOLDADO_1_VEGA VA A CARGA PORTON") != "VEGA VA A CARGA PORTÓN") f.Add("se ve un nombre interno");
            return f.Count > 60 ? f.Take(60).Append($"... y {f.Count - 60} mas").ToList() : f;
        }

        [Coherencia("F4-H-LFS ningun audio del proyecto es un puntero de Git LFS sin bajar")]
        static List<string> F4HLfs()
        {
            var f = new List<string>();
            var cabeza = new byte[40];
            foreach (var ruta in Directory.GetFiles("Assets/_Project/Resources/Audio", "*.*", SearchOption.AllDirectories))
            {
                if (!Regex.IsMatch(ruta, @"\.(ogg|wav|mp3)$")) continue;
                int n;
                using (var a = File.OpenRead(ruta)) n = a.Read(cabeza, 0, cabeza.Length);
                if (System.Text.Encoding.ASCII.GetString(cabeza, 0, n).StartsWith("version https://git-lfs")) f.Add("puntero de LFS sin bajar: " + ruta);
            }
            return f.Count > 20 ? f.Take(20).Append($"... y {f.Count - 20} mas").ToList() : f;
        }

        [Coherencia("F4-H-MVC fuera de Sonido/Voz nadie llama al controlador ni a la vista ni carga clips de voz")]
        static List<string> F4HMvc()
        {
            var f = new List<string>();
            var prohibido = new Regex(@"ControladorDeVoz|VistaDeVoz|ArmadoDeFrases|VocesGrabadas|""Audio/(Voces|Historia|Cine)[/""]|Audio/Zombis/""\s*\+\s*(tomas|t\.Voz)");
            foreach (var ruta in Directory.GetFiles(EscanerDeDialogos.Raiz, "*.cs", SearchOption.AllDirectories))
            {
                var r = ruta.Replace('\\', '/');
                if (r.Contains("/Editor/") || r.Contains("/Sonido/Voz/")) continue;
                int n = 0;
                foreach (var l in File.ReadAllLines(ruta)) { n++; var codigo = l.Split(new[] { "//" }, System.StringSplitOptions.None)[0]; if (prohibido.IsMatch(codigo)) f.Add($"{r}:{n} llama a la voz sin pasar por el bus"); }
            }
            return f;
        }

        [Coherencia("F4-H-ZOMBIS grabaciones CC0 con variantes, acreditadas, sin saturar, e invitacion presente")]
        static List<string> F4HZombis()
        {
            var f = new List<string>();
            var creditos = File.ReadAllText("Assets/_Project/Resources/Audio/Zombis/CREDITOS.txt");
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

        [Coherencia("F4-H-PESO lo que suma el audio nuevo importado, para el informe (tope de resguardo 40 MB)")]
        static List<string> F4HPeso()
        {
            var f = new List<string>();
            var medida = typeof(AudioImporter).GetProperty("compSize", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            long total = 0, origen = 0; int clips = 0; float segundos = 0f;
            foreach (var carpeta in new[] { "Voces", "Historia", "Cine", "Zombis", "UI", "Usuario" })
                foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/_Project/Resources/Audio/" + carpeta }))
                {
                    var ruta = AssetDatabase.GUIDToAssetPath(guid);
                    origen += new FileInfo(ruta).Length; clips++;
                    segundos += AssetDatabase.LoadAssetAtPath<AudioClip>(ruta).length;
                    if (medida != null) total += System.Convert.ToInt64(medida.GetValue(AssetImporter.GetAtPath(ruta)));
                }
            Debug.Log($"[F4-H] audio nuevo: {clips} clips, {segundos / 60f:0} min, {origen / 1048576f:0.0} MB en origen, {total / 1048576f:0.0} MB importado; todo decodificado serian {segundos * 22050 * 2 / 1048576f:0} MB");
            if (total > 40 * 1048576L) f.Add($"pesa {total / 1048576f:0.0} MB importado");
            return f;
        }
    }
}
