using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Combat;
using SP.Rts;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-RTS-01 mapas: dos, simetricos, con recursos y camino entre las bases")]
        static string RtsMapas()
        {
            for (int i = 0; i < RtsMapa.Nombres.Length; i++)
            {
                var m = RtsMapa.Crear(i);
                if (!m.Conectados(m.Bases[0], m.Bases[1])) return m.Nombre + ": las bases no estan conectadas";
                foreach (var y in m.Yacimientos)
                {
                    if (m.Bloqueado(y.Punto.x, y.Punto.z, 1.5f)) return m.Nombre + ": yacimiento dentro de una roca " + y.Punto;
                    if (!m.Conectados(m.Bases[0], y.Punto)) return m.Nombre + ": yacimiento inalcanzable " + y.Punto;
                    if (!m.Yacimientos.Exists(o => o.Tipo == y.Tipo && (o.Punto + y.Punto).sqrMagnitude < 0.01f)) return m.Nombre + ": sin espejo " + y.Punto;
                }
                foreach (var b in m.Bases) if (m.Bloqueado(b.x, b.z, 5f)) return m.Nombre + ": base tapada";
            }
            return RtsMapa.Nombres.Length >= 2 ? null : "hace falta otro mapa";
        }

        [Coherencia("COH-RTS-02 catalogo y arbol de mejoras coherentes")]
        static string RtsArbol()
        {
            for (int i = 0; i < RtsCatalogo.Unidades.Length; i++) if ((int)RtsCatalogo.Unidades[i].Tipo != i) return "orden de unidades";
            for (int i = 0; i < RtsCatalogo.Edificios.Length; i++) if ((int)RtsCatalogo.Edificios[i].Tipo != i) return "orden de edificios";
            for (int i = 0; i < RtsCatalogo.Mejoras.Length; i++) if ((int)RtsCatalogo.Mejoras[i].Id != i) return "orden de mejoras";
            var b = new RtsBando { Chatarra = 9999, Combustible = 9999 };
            if (b.PuedeInvestigar(Mejora.Municion2, t => true)) return "deja saltear la previa";
            b.Hechas.Add(Mejora.Municion1);
            if (b.PuedeInvestigar(Mejora.Municion2, t => false)) return "deja saltear el edificio";
            if (!b.PuedeInvestigar(Mejora.Municion2, t => true)) return "no deja investigar";
            if (b.FactorDeDano <= 1f) return "la municion no sube el dano";
            int carga = b.Carga;
            b.Hechas.Add(Mejora.Cosecha);
            if (b.Carga <= carga) return "la cosecha no sube la carga";
            var pobre = new RtsBando { Chatarra = 10, Combustible = 0 };
            return pobre.Cobrar(new Costo(50, 0)) || pobre.Chatarra != 10 ? "cobra sin fondos" : null;
        }

        [Coherencia("COH-RTS-03 niebla: a la vista, explorado y sin explorar")]
        static string RtsNieblaDeGuerra()
        {
            var n = new RtsNiebla();
            var p = new Vector3(10f, 0f, -20f);
            if (n.Explorado(p)) return "arranca explorada";
            n.Revelar(p, 10f);
            if (!n.Visible(p) || n.Visible(p + Vector3.right * 20f)) return "mal radio";
            n.Apagar();
            return n.Visible(p) || !n.Explorado(p) ? "no queda como explorada" : null;
        }

        [Coherencia("COH-RTS-04 la escena esta en el build y el menu tiene la entrada")]
        static string RtsEntrada()
        {
            if (!File.Exists(BuilderRts.Ruta)) return "falta la escena";
            if (!System.Array.Exists(EditorBuildSettings.scenes, e => e.enabled && e.path == BuilderRts.Ruta)) return "no esta en el build";
            var escena = EditorSceneManager.OpenScene(BuilderRts.Ruta);
            foreach (var raiz in escena.GetRootGameObjects())
            {
                var d = raiz.GetComponent<RtsDirector>();
                if (d == null) continue;
                if (d.prefabAliado == null || d.prefabEnemigo == null || d.prefabVehiculo == null || d.prefabProyectil == null) return "prefabs sin asignar";
                return File.ReadAllText("Assets/_Project/Scripts/Presentation/MainMenuController.cs").Contains("SP.Rts.MenuRts.Agregar(") ? null : "el menu no tiene el boton";
            }
            return "la escena no tiene director";
        }

        // La campana favorece al bando del jugador (dano enemigo x0,5 de fabrica, entre otras); en el RTS los dos pegan igual.
        [Coherencia("COH-RTS-06 en el RTS un golpe azul y uno rojo sacan lo mismo")]
        static string RtsBandosIguales()
        {
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<RtsDirector>();
            BuilderRts.Asignar(d);
            SP.Core.AjustesDeDano.ForzarParaPrueba(SP.Core.AjustesDeDano.PropioPorDefecto, SP.Core.AjustesDeDano.EnemigoPorDefecto);
            try
            {
                d.Preparar(0);
                var azul = d.Unidades.Find(u => u.Bando == TeamId.Player);
                var rojo = d.Unidades.Find(u => u.Bando == TeamId.Enemy);
                int vidaAzul = azul.Salud.Current, vidaRojo = rojo.Salud.Current;
                azul.Salud.TakeDamage(20, rojo.Soldado.Id);
                rojo.Salud.TakeDamage(20, azul.Soldado.Id);
                int alAzul = vidaAzul - azul.Salud.Current, alRojo = vidaRojo - rojo.Salud.Current;
                return alAzul == 20 && alRojo == 20 ? null : $"20 de dano: al azul le saca {alAzul} y al rojo {alRojo}";
            }
            finally
            {
                SP.Core.AjustesDeDano.Liberar();
                Object.DestroyImmediate(go);
                var raiz = GameObject.Find("RTS");
                if (raiz != null) Object.DestroyImmediate(raiz);
                SP.Ai.AiBrain.IAPausada = false;
                SP.Core.Dificultad.SoltarModoDeDominio();
                Projectile.BandosIguales = false;
            }
        }

        // A02-70. El canon azul tiraba al doble de ritmo, tres veces mas rapido y con el doble de dano a vehiculos tambien en el RTS; y a los
        // vehiculos sin vida nadie los daba por muertos: dos grupos de tanques se tiraban para siempre.
        [Coherencia("COH-RTS-07 los tanques de los dos bandos tiran igual y el que se queda sin vida deja de estar")]
        static string RtsTanques()
        {
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<RtsDirector>();
            BuilderRts.Asignar(d);
            try
            {
                d.Preparar(0);
                var azul = d.CrearUnidad(TeamId.Player, TipoDeUnidad.Tanque, new Vector3(-30f, 0f, -36f));
                var rojo = d.CrearUnidad(TeamId.Enemy, TipoDeUnidad.Tanque, new Vector3(-30f, 0f, -24f));
                var a = azul.Vehiculo.TorretaCanon; var r = rojo.Vehiculo.TorretaCanon;
                if (a == null || r == null) return "tanque sin canon";
                if (!Mathf.Approximately(a.FactorDeCadencia, r.FactorDeCadencia)) return $"cadencia del canon: azul {a.FactorDeCadencia}, rojo {r.FactorDeCadencia}";
                if (!Mathf.Approximately(a.MultiplicadorDeVelocidad, r.MultiplicadorDeVelocidad)) return $"velocidad del obus: azul {a.MultiplicadorDeVelocidad}, rojo {r.MultiplicadorDeVelocidad}";
                foreach (var (tira, recibe) in new[] { (azul, rojo), (rojo, azul) })
                {
                    if (!tira.Viva || !recibe.Viva) break;   // el primero ya volteo al segundo: el orden inverso se prueba con uno nuevo
                    recibe.Salud.RestaurarVida(1);
                    d.Atacar(tira, recibe);
                    for (int i = 0; i < 40 && recibe.Viva; i++) d.Avanzar(0.1f);
                    if (recibe.Viva) return $"el tanque {recibe.Bando} quedo con {recibe.Salud.Current} de vida y sigue contando como vivo";
                }
                return null;
            }
            finally
            {
                foreach (var u in d.Unidades) if (u.Vehiculo != null) u.Vehiculo.LiberarMateriales();
                Object.DestroyImmediate(go);
                var raiz = GameObject.Find("RTS");
                if (raiz != null) Object.DestroyImmediate(raiz);
                SP.Ai.AiBrain.IAPausada = false;
                SP.Core.Dificultad.SoltarModoDeDominio();
                Projectile.BandosIguales = false;
            }
        }

        // ------------------------------------------------------------ la tabla de partidas enteras (Tools/Linux/espejos_rts.py)
        const string TablaDeEspejos = "Docs/FASE_TOTAL/rts_espejos.tsv";
        const int MinimoDeEspejos = 48;

        // Huella de lo que decide una partida: si cambia, la tabla es de otro juego y hay que volver a correrla. Igual en espejos_rts.py.
        static readonly string[] CodigoDelRts = { "Rts/RtsIA.cs", "Rts/RtsOrdenes.cs", "Rts/RtsCatalogo.cs", "Rts/RtsDirector.cs", "Rts/RtsMapas.cs", "Combat/Bandos.cs",
            "Rts/Combate/ModeloDeCobertura.cs", "Rts/Combate/ReglasDeCombate.cs", "Rts/Combate/CombateRts.cs", "Rts/Combate/SoldadoEnCombate.cs", "Rts/Combate/EsquivaDeGranada.cs",
            "Rts/Combate/GranadasDelSoldado.cs", "Rts/Combate/TiroDeFrancotirador.cs", "Rts/Combate/CaminoDeCombate.cs" };
        static string HuellaDelRts()
        {
            using var md5 = System.Security.Cryptography.MD5.Create();
            var todo = new List<byte>();
            foreach (var f in CodigoDelRts) todo.AddRange(File.ReadAllBytes("Assets/_Project/Scripts/" + f));
            return System.BitConverter.ToString(md5.ComputeHash(todo.ToArray())).Replace("-", "").ToLowerInvariant().Substring(0, 12);
        }

        static List<string[]> Espejos(out string falla)
        {
            falla = null;
            var filas = new List<string[]>();
            if (!File.Exists(TablaDeEspejos)) { falla = "falta " + TablaDeEspejos + " (Tools/Linux/espejos_rts.py --guardar)"; return filas; }
            var lineas = File.ReadAllLines(TablaDeEspejos);
            if (!lineas[0].Contains("huella " + HuellaDelRts())) { falla = "NO VERIFICADA: la tabla es de otra version del RTS (Tools/Linux/espejos_rts.py --guardar)"; return filas; }
            for (int i = 2; i < lineas.Length; i++) if (lineas[i].Length > 0) filas.Add(lineas[i].Split('\t'));
            if (filas.Count < MinimoDeEspejos) falla = $"{filas.Count} partidas de {MinimoDeEspejos}";
            return filas;
        }

        [Coherencia("TOT-RTS-PARIDAD IA NORMAL contra IA NORMAL: ningun bando gana mas de lo que da el azar")]
        static string RtsParidad()
        {
            var filas = Espejos(out var falla);
            if (falla != null) return falla;
            int n = filas.Count, azul = filas.FindAll(f => f[5] == "azul").Count;
            // Intervalo de Wilson del 95 %: tiene que contener la mitad, y ademas el resultado no puede pasar de dos tercios.
            double p = azul / (double)n, z = 1.96, den = 1 + z * z / n, centro = p + z * z / (2 * n), ancho = z * System.Math.Sqrt(p * (1 - p) / n + z * z / (4.0 * n * n));
            double bajo = (centro - ancho) / den, alto = (centro + ancho) / den;
            Debug.Log($"[RTS] espejos: azul {azul} de {n} ({p:0%}, {bajo:0%} a {alto:0%})");
            return bajo <= 0.5 && alto >= 0.5 && p >= 1 / 3.0 && p <= 2 / 3.0 ? null : $"azul gana {azul} de {n} ({bajo:0%} a {alto:0%})";
        }

        // A04-02: el rival NORMAL perdia o empataba sin haber atacado nunca, y una de cada cinco partidas se cortaba por tiempo.
        [Coherencia("TOT-RTS-RIVAL el rival NORMAL ataca en todas las partidas, a tiempo, y las partidas se definen en la base")]
        static List<string> RtsRival()
        {
            var filas = Espejos(out var falla);
            if (falla != null) return new List<string> { falla };
            var f = new List<string>();
            float tope = PerfilDeIA.Todos[1].PrimerAtaque + RtsIA.EsperaMaximaDeOla + 5f;
            int tarde = filas.FindAll(x => x[9] == "0" || float.Parse(x[11], System.Globalization.CultureInfo.InvariantCulture) > tope).Count;
            int porPuntos = filas.FindAll(x => x[7] == "puntos").Count, conErrores = filas.FindAll(x => x[14] != "0").Count;
            if (tarde > 0) f.Add($"en {tarde} de {filas.Count} el rojo no ataco antes de los {tope:0} s");
            if (porPuntos * 10 > filas.Count) f.Add($"{porPuntos} de {filas.Count} partidas llegan al tope de tiempo");
            if (conErrores > 0) f.Add($"{conErrores} partidas con errores");
            return f;
        }

        // Partida en edicion (sin fisica ni IA de soldados): economia, obra, produccion, niebla, torreta del arbol y final.
        [Coherencia("COH-RTS-05 partida minima: cobrar, construir, producir, investigar y ganar")]
        static string RtsPartidaMinima()
        {
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<RtsDirector>();
            BuilderRts.Asignar(d);
            try
            {
                d.Preparar(0);
                if (d.Edificios.Count != 2 || d.Unidades.Count != 8) return $"arranque: {d.Edificios.Count} edificios, {d.Unidades.Count} unidades";
                if (d.CupoUsado(TeamId.Player) != 4 || d.CupoTotal(TeamId.Player) != 12) return "cupo inicial";
                if (d.Niebla(TeamId.Player).Visible(d.Mapa.Bases[1])) return "ve la base rival desde el arranque";
                var b = d.Bando(TeamId.Player);
                b.Chatarra = 2000; b.Combustible = 2000;
                if (d.Construir(TeamId.Player, TipoDeEdificio.Fabrica, new Vector3(-30f, 0f, -44f), null) != null) return "fabrica sin cuartel";
                if (d.PuedeUbicar(TipoDeEdificio.Cuartel, d.Mapa.Bases[0])) return "se puede construir encima del centro";
                var ia = new RtsIA(d, TeamId.Player, 1);
                var sitio = ia.Sitio(TipoDeEdificio.Cuartel, 12f);
                if (!sitio.HasValue) return "sin sitio para el cuartel";
                var obreros = d.Unidades.FindAll(u => u.Bando == TeamId.Player);
                var obra = d.Construir(TeamId.Player, TipoDeEdificio.Cuartel, sitio.Value, obreros);
                if (obra == null || obra.Listo || b.Chatarra != 1850) return "no cobra la obra";
                if (d.Entrenar(obra, TipoDeUnidad.Fusilero)) return "entrena en obra";
                var arsenal = d.CrearEdificio(TeamId.Player, TipoDeEdificio.Arsenal, ia.Sitio(TipoDeEdificio.Arsenal, -4f) ?? Vector3.zero, true);
                if (!d.Investigar(arsenal, Mejora.Municion1) || d.Investigar(arsenal, Mejora.Municion1)) return "investigacion";
                var centro = d.Buscar(TeamId.Player, TipoDeEdificio.Centro);
                int antes = d.Unidades.Count;
                if (!d.Entrenar(centro, TipoDeUnidad.Obrero)) return "no entrena";
                for (int i = 0; i < 400; i++) d.Avanzar(0.1f);
                if (d.Unidades.Count != antes + 1) return "no salio el obrero";
                if (!b.Tiene(Mejora.Municion1)) return "no termino la mejora";
                d.Buscar(TeamId.Enemy, TipoDeEdificio.Centro).Salud.TakeDamage(999999, -1);
                d.Avanzar(0.1f);
                return d.Terminada && d.Ganador == TeamId.Player ? null : "no declara ganador";
            }
            finally
            {
                foreach (var u in d.Unidades) if (u.Vehiculo != null) u.Vehiculo.LiberarMateriales();
                Object.DestroyImmediate(go);
                var raiz = GameObject.Find("RTS");
                if (raiz != null) Object.DestroyImmediate(raiz);
                SP.Ai.AiBrain.IAPausada = false;
                SP.Core.Dificultad.SoltarModoDeDominio();
                Projectile.BandosIguales = false;
            }
        }
    }
}
