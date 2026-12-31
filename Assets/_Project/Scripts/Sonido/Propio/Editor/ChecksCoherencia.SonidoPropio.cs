using System;
using System.Collections.Generic;
using System.Linq;
using SP.Combat;
using SP.Presentation;
using SP.Sonido;
using UnityEngine;

namespace SP.EditorTools
{
    // sub37: banco de sonidos propios, eleccion por dato, galeria y entorno.
    public static partial class ChecksCoherencia
    {
        static readonly string[] SonIdsDeZombi = { "zumbido", "grito", "cable", "chispa", "energia", "alarma", "puerta", "clic", "gemido", "caida", "reanimar", "salto", "revienta", "sirena", "viento" };
        // Sin recrear por tiempo (lo dice el informe): la musica en lazo de los modos nuevos.
        static readonly SonidoTotal[] SonTotalSinBanco = { SonidoTotal.MusicaMoba, SonidoTotal.MusicaCine };

        static IEnumerable<string> SonClavesEsperadas()
        {
            foreach (SfxKind k in Enum.GetValues(typeof(SfxKind))) yield return k.ToString();
            foreach (WeaponKind w in Enum.GetValues(typeof(WeaponKind)))
                foreach (var p in new[] { "Shot_", "Reload_", "Draw_", "Dry_" }) yield return p + w;
            foreach (SonidoTotal s in Enum.GetValues(typeof(SonidoTotal))) if (!SonTotalSinBanco.Contains(s)) yield return "Total_" + s;
            foreach (var id in SonIdsDeZombi) yield return "Zombi_" + id;
        }

        static bool SonLeer(AudioClip c, out float[] d)
        {
            d = null;
            if (c == null || c.samples <= 0) return false;
            if (c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData();
            d = new float[c.samples * c.channels];
            return c.GetData(d, 0);
        }

        [Coherencia("SON-BANCO todo SfxKind, arma, sonido de modo y sonido zombi tiene clave, 10 variantes y un dueño en el juego")]
        static List<string> SonBanco()
        {
            var f = new List<string>();
            var esperadas = SonClavesEsperadas().ToList();
            foreach (var clave in esperadas)
            {
                var ficha = SonidosPropios.De(clave);
                if (ficha == null) { f.Add(clave + ": sin entrada en el indice"); continue; }
                if (ficha.DeFabrica.Length == 0) f.Add(clave + ": sin elegida");
                for (int v = 1; v <= SonidosPropios.Variantes; v++)
                {
                    var c = SonidosPropios.Variante(clave, v);
                    if (c == null) { f.Add($"{clave}: falta la variante {v}"); break; }
                    if (c.name != clave) f.Add($"{clave}: la variante {v} se llama '{c.name}'");
                    if (c.channels != 1) f.Add($"{clave}: la variante {v} no es mono");
                }
                var enJuego = SonidosPropios.ComoSuenaEnJuego(clave);
                if (enJuego == null) f.Add(clave + ": ningun sistema del juego la reproduce");
            }
            foreach (var ficha in SonidosPropios.Todas) if (!esperadas.Contains(ficha.Clave)) f.Add(ficha.Clave + ": esta en el indice y nadie la usa");
            Debug.Log($"[Sonido] banco: {SonidosPropios.Todas.Count} sonidos x {SonidosPropios.Variantes} variantes; esperadas {esperadas.Count}; sin banco a proposito: {string.Join(", ", SonTotalSinBanco)}");
            return f;
        }

        [Coherencia("SON-NIVELES ninguna variante satura, queda inaudible ni trae componente continua; lo que suena en juego no pasa de 0,96")]
        static List<string> SonNiveles()
        {
            var f = new List<string>();
            float picoMin = 9f, picoMax = 0f, peor = 0f; int medidas = 0; string cualPeor = "";
            foreach (var ficha in SonidosPropios.Todas)
            {
                bool lecho = ficha.Clave.StartsWith("Total_Lecho");
                for (int v = 1; v <= SonidosPropios.Variantes; v++)
                {
                    var c = SonidosPropios.Variante(ficha.Clave, v);
                    if (!SonLeer(c, out var d)) { f.Add($"{ficha.Clave} v{v}: no se pudo leer"); continue; }
                    float pico = 0f; double suma = 0, cuad = 0; bool mal = false;
                    foreach (var x in d) { if (float.IsNaN(x) || float.IsInfinity(x)) { mal = true; break; } float a = Mathf.Abs(x); if (a > pico) pico = a; suma += x; cuad += x * x; }
                    if (mal) { f.Add($"{ficha.Clave} v{v}: muestras no finitas"); continue; }
                    float rms = (float)Math.Sqrt(cuad / d.Length);
                    medidas++;
                    if (!lecho) { picoMin = Mathf.Min(picoMin, pico); picoMax = Mathf.Max(picoMax, pico); }
                    if (!lecho && pico > peor) { peor = pico; cualPeor = ficha.Clave + " v" + v; }
                    if (pico > 0.95f) f.Add($"{ficha.Clave} v{v}: pico {pico:F3} (satura)");
                    if (pico < (lecho ? 0.06f : 0.25f)) f.Add($"{ficha.Clave} v{v}: pico {pico:F3} (inaudible)");
                    if (rms < (lecho ? 0.01f : 0.004f)) f.Add($"{ficha.Clave} v{v}: rms {rms:F4}");
                    if (Math.Abs(suma / d.Length) > 0.01) f.Add($"{ficha.Clave} v{v}: componente continua {suma / d.Length:F4}");
                    if (c.length < 0.03f || c.length > 30f) f.Add($"{ficha.Clave} v{v}: dura {c.length:F2} s");
                }
                var enJuego = SonidosPropios.ComoSuenaEnJuego(ficha.Clave);
                if (SonLeer(enJuego, out var dj)) { float p = 0f; foreach (var x in dj) p = Mathf.Max(p, Mathf.Abs(x)); if (p > 0.96f) f.Add($"{ficha.Clave}: en juego ({enJuego.name}) pico {p:F3}"); }
            }
            Debug.Log($"[Sonido] niveles: {medidas} variantes medidas, pico entre {picoMin:F3} y {picoMax:F3} (sin contar lechos); el mas alto es {cualPeor}");
            SP.Core.RecursosCache.Vaciar();
            return f;
        }

        [Coherencia("SON-ELECCION la eleccion es un dato: cambiarla cambia lo que suena, 0 devuelve el anterior y -1 la de fabrica")]
        static List<string> SonEleccion()
        {
            var f = new List<string>();
            foreach (var clave in new[] { "Hit", "Shot_Rifle", "Reload_Pistol", "Total_RtsOrden", "Zombi_gemido", "Explosion" })
            {
                var ficha = SonidosPropios.De(clave);
                if (ficha == null) { f.Add(clave + ": sin ficha"); continue; }
                int otra = ficha.DeFabrica[0] == 4 ? 5 : 4;
                try
                {
                    SonidosPropios.Elegir(clave, otra);
                    var vig = SonidosPropios.Vigentes(clave);
                    if (vig.Length != 1 || vig[0] != SonidosPropios.Variante(clave, otra)) f.Add($"{clave}: elegir {otra} no dejo esa variante");
                    var a = SonidosPropios.ComoSuenaEnJuego(clave);
                    SonidosPropios.Elegir(clave, otra == 4 ? 6 : 7);
                    var b = SonidosPropios.ComoSuenaEnJuego(clave);
                    if (a == null || b == null || a == b) f.Add($"{clave}: el juego reproduce el mismo clip tras cambiar la eleccion");
                    SonidosPropios.Elegir(clave, 0);
                    var anterior = SonidosPropios.ComoSuenaEnJuego(clave);
                    if (SonidosPropios.Vigentes(clave).Length != 0 || anterior == null || anterior == a || anterior == b) f.Add($"{clave}: 0 no devuelve el sonido anterior");
                    if (!SonidosPropios.EsElegida(clave, 0)) f.Add($"{clave}: 0 no queda marcada");
                }
                finally { SonidosPropios.Elegir(clave, -1); }
                if (!ficha.Elegidas.SequenceEqual(ficha.DeFabrica)) f.Add($"{clave}: -1 no restaura la de fabrica");
            }
            if (SonidosPropios.SoloAnteriores) f.Add("quedo activo SoloAnteriores");
            return f;
        }

        [Coherencia("SON-GALERIA la galeria de sonidos lista todos, muestra las 10 variantes, marca la elegida y deja cambiarla")]
        static List<string> SonGaleria()
        {
            var f = new List<string>();
            var lienzo = new GameObject("LienzoSon", typeof(RectTransform), typeof(Canvas));
            try
            {
                var galerias = SP.Galerias.PantallaDeGalerias.Abrir(lienzo.transform);
                var entrada = galerias.GetComponentsInChildren<UnityEngine.UI.Button>(true).FirstOrDefault(b => b.name == SP.Galerias.PantallaDeGalerias.NombreDeSonidos);
                if (entrada == null) { f.Add("GALERIAS no tiene el boton SONIDOS"); return f; }
                if (!entrada.GetComponentsInChildren<UnityEngine.UI.Text>(true).Any(t => t.text.Contains(SonidosPropios.Todas.Count.ToString()))) f.Add("el boton SONIDOS no muestra la cuenta");
                entrada.onClick.Invoke();
                var p = PantallaDeSonidos.Actual;
                if (p == null || !PantallaDeSonidos.Abierta) { f.Add("el boton no abre el panel"); return f; }
                if (p.Visibles.Count != SonidosPropios.Todas.Count) f.Add($"lista {p.Visibles.Count} de {SonidosPropios.Todas.Count}");
                var vistas = new HashSet<string>();
                for (int pag = 0; pag < p.Paginas; pag++)
                {
                    for (int i = 0; i < PantallaDeSonidos.FilasPorPagina && pag * PantallaDeSonidos.FilasPorPagina + i < p.Visibles.Count; i++) vistas.Add(p.TextoDeFila(i).Split(' ')[0]);
                    p.Pagina(1);
                }
                foreach (var ficha in SonidosPropios.Todas) if (!vistas.Contains(ficha.Clave)) { f.Add(ficha.Clave + ": no aparece en ninguna pagina"); break; }
                if (p.BotonesDeVariante.Count != SonidosPropios.Variantes + 1 || p.BotonesDeVariante.Any(b => b == null)) f.Add("faltan botones de variante");
                int cual = SonidosPropios.Todas.ToList().FindIndex(x => x.Clave == "Shot_Rifle");
                p.Mostrar(cual);
                var ficha0 = p.Mostrada;
                if (ficha0 == null || ficha0.Clave != "Shot_Rifle") { f.Add("no muestra el sonido pedido"); return f; }
                int fab = ficha0.DeFabrica[0], otra = fab == 3 ? 4 : 3;
                if (!p.TextoDeVariante(fab).StartsWith("*")) f.Add("la elegida de fabrica no esta marcada");
                if (p.TextoDeVariante(otra).StartsWith("*")) f.Add("una variante no elegida esta marcada");
                if (!p.TextoDeVariante(otra).Contains("LUFS") || !p.TextoDeVariante(otra).Contains("Hz")) f.Add("la variante no muestra sus medidas");
                try
                {
                    for (int v = 0; v <= SonidosPropios.Variantes; v++)
                    {
                        var c = p.Escuchar(v);
                        if (c == null) f.Add($"la variante {v} no da clip");
                        else if (v > 0 && c != SonidosPropios.Variante("Shot_Rifle", v)) f.Add($"la variante {v} da otro clip");
                        else if (v == 0 && Enumerable.Range(1, SonidosPropios.Variantes).Any(k => SonidosPropios.Variante("Shot_Rifle", k) == c)) f.Add("'el anterior' da una variante nueva");
                    }
                    p.Escuchar(otra);
                    p.ElegirEscuchada();
                    if (!SonidosPropios.EsElegida("Shot_Rifle", otra) || !p.TextoDeVariante(otra).StartsWith("*") || p.TextoDeVariante(fab).StartsWith("*")) f.Add("ELEGIR no cambia la marca");
                    if (SonidosPropios.Vigentes("Shot_Rifle").FirstOrDefault() != SonidosPropios.Variante("Shot_Rifle", otra)) f.Add("ELEGIR no cambia lo que suena");
                }
                finally { SonidosPropios.Elegir("Shot_Rifle", -1); }
                if (!PantallaDeSonidos.Aviso.Contains("Ninguna persona")) f.Add("el panel no avisa que nadie escucho las variantes");
                p.Cerrar();
                if (PantallaDeSonidos.Abierta) f.Add("no cierra");
            }
            finally { UnityEngine.Object.DestroyImmediate(lienzo); }
            return f;
        }

        static float SonCaida(float[] y, int sr, float db)
        {
            // segundos hasta que la energia que queda cae 'db' bajo el total (integral de Schroeder)
            double total = 0; foreach (var v in y) total += v * v;
            double resto = total, umbral = total * Math.Pow(10, -db / 10.0);
            for (int i = 0; i < y.Length; i++) { resto -= y[i] * y[i]; if (resto <= umbral) return i / (float)sr; }
            return y.Length / (float)sr;
        }

        static float SonAgudos(float[] d, int sr)
        {
            // fraccion de energia sobre ~3 kHz (diferencia de un polo)
            float a = 1f - Mathf.Exp(-2f * Mathf.PI * 3000f / sr), lp = 0f; double alto = 0, todo = 0;
            foreach (var v in d) { lp += a * (v - lp); float h = v - lp; alto += h * h; todo += v * v; }
            return todo > 0 ? (float)(alto / todo) : 0f;
        }

        [Coherencia("SON-ENTORNO-COLAS interior, bajo techo y exterior dan colas distintas, solo mojadas, finitas y sin saturar")]
        static List<string> SonEntornoColas()
        {
            var f = new List<string>();
            const int sr = 16000;
            var seco = new float[sr / 10];
            var azar = new System.Random(37);
            for (int i = 0; i < seco.Length; i++) seco[i] = (float)(azar.NextDouble() * 2 - 1) * Mathf.Exp(-i / (0.012f * sr));
            var cola = new Dictionary<Entorno, float[]>();
            foreach (Entorno e in Enum.GetValues(typeof(Entorno)))
            {
                var y = EntornoSonoro.Hornear(seco, sr, e);
                cola[e] = y;
                float pico = 0f; bool mal = false; double en = 0;
                foreach (var v in y) { if (float.IsNaN(v) || float.IsInfinity(v)) mal = true; pico = Mathf.Max(pico, Mathf.Abs(v)); en += v * v; }
                if (mal) f.Add(e + ": muestras no finitas");
                if (pico > 0.9001f || pico < 0.02f) f.Add($"{e}: pico {pico:F3}");
                if (y.Length <= seco.Length) f.Add(e + ": la cola no dura mas que el seco");
                double inicio = 0; int n0 = (int)(0.006f * sr); for (int i = 0; i < n0; i++) inicio += y[i] * y[i];
                if (inicio > en * 0.001) f.Add($"{e}: trae sonido directo (los primeros 6 ms llevan {inicio / en:P1} de la energia)");
            }
            float tI = SonCaida(cola[Entorno.Interior], sr, 30f), tT = SonCaida(cola[Entorno.BajoTecho], sr, 30f), tE = SonCaida(cola[Entorno.Exterior], sr, 30f);
            if (!(tI < tT * 0.7f)) f.Add($"el interior ({tI:F2} s a -30 dB) no es mas corto que bajo techo ({tT:F2} s)");
            // Afuera: los primeros 150 ms estan vacios (el primer rebote vuelve de lejos); adentro llegan enseguida.
            double eExt = 0, eInt = 0; int n150 = (int)(0.15f * sr);
            for (int i = 0; i < n150; i++) { eExt += cola[Entorno.Exterior][i] * cola[Entorno.Exterior][i]; eInt += cola[Entorno.Interior][i] * cola[Entorno.Interior][i]; }
            double tExt = 0, tInt = 0;
            foreach (var v in cola[Entorno.Exterior]) tExt += v * v;
            foreach (var v in cola[Entorno.Interior]) tInt += v * v;
            if (eExt > tExt * 0.002) f.Add($"el exterior tiene reflexiones antes de 150 ms ({eExt / tExt:P2} de la energia)");
            if (eInt < tInt * 0.2) f.Add($"el interior no tiene reflexiones tempranas ({eInt / tInt:P1} de la energia antes de 150 ms)");
            if (SonAgudos(cola[Entorno.Exterior], sr) >= SonAgudos(cola[Entorno.Interior], sr)) f.Add("el eco de afuera no llega mas apagado que el de adentro");
            Debug.Log($"[Sonido] colas: caida de 30 dB interior {tI:F2} s, bajo techo {tT:F2} s, exterior {tE:F2} s; agudos interior {SonAgudos(cola[Entorno.Interior], sr):F3}, exterior {SonAgudos(cola[Entorno.Exterior], sr):F3}");

            // Afuera solo llevan eco los sonidos de largo alcance; adentro y bajo techo, todos.
            if (EntornoSonoro.LlevaCola(Entorno.Exterior, AudioDirector.MaxDistance)) f.Add("un paso a cielo abierto lleva eco lejano");
            if (!EntornoSonoro.LlevaCola(Entorno.Exterior, PerfilEspacial.Disparo.max) || !EntornoSonoro.LlevaCola(Entorno.Exterior, PerfilEspacial.Explosion.max)) f.Add("un disparo o una explosion afuera no llevan eco");
            if (!EntornoSonoro.LlevaCola(Entorno.Interior, AudioDirector.MaxDistance) || !EntornoSonoro.LlevaCola(Entorno.BajoTecho, AudioDirector.MaxDistance)) f.Add("un paso bajo techo no lleva cola");

            // Con un clip real del banco: una cola por entorno, a media frecuencia, recordada; los largos no llevan.
            var disparo = SonidosPropios.Variante("Shot_Rifle", 1);
            var c1 = EntornoSonoro.Cola(disparo, Entorno.Interior);
            if (c1 == null) f.Add("no hornea la cola de un disparo");
            else
            {
                if (c1 != EntornoSonoro.Cola(disparo, Entorno.Interior)) f.Add("hornea dos veces la misma cola");
                if (c1 == EntornoSonoro.Cola(disparo, Entorno.Exterior)) f.Add("interior y exterior comparten clip");
                if (c1.frequency != disparo.frequency / 2 || c1.length <= disparo.length) f.Add($"cola de {c1.frequency} Hz y {c1.length:F2} s");
            }
            if (EntornoSonoro.Cola(SonidosPropios.Variante("AmbienteValleViento", 1), Entorno.Interior) != null) f.Add("un fondo de 24 s recibio cola");
            return f;
        }

        [Coherencia("SON-ENTORNO-LUGAR techo y paredes = interior, techo solo = bajo techo, cielo = exterior; la consulta se recuerda por celda")]
        static List<string> SonEntornoLugar()
        {
            var f = new List<string>();
            var raiz = new GameObject("SonLugar");
            try
            {
                var o = new Vector3(4000f, 3000f, 4000f);   // lejos de todo
                GameObject Caja(Vector3 centro, Vector3 tam)
                {
                    var g = new GameObject("Pared", typeof(BoxCollider));
                    g.transform.SetParent(raiz.transform, false);
                    g.transform.position = centro; g.GetComponent<BoxCollider>().size = tam;
                    return g;
                }
                Physics.SyncTransforms();
                EntornoSonoro.Olvidar();
                if (EntornoSonoro.Medir(o) != Entorno.Exterior || EntornoSonoro.BajoTecho(o)) f.Add("a cielo abierto no da exterior");
                var techo = Caja(o + Vector3.up * 3.5f, new Vector3(12f, 0.3f, 12f));
                Physics.SyncTransforms();
                if (EntornoSonoro.Medir(o) != Entorno.BajoTecho) f.Add($"techo solo: {EntornoSonoro.Medir(o)}");
                Caja(o + Vector3.forward * 5f, new Vector3(12f, 8f, 0.3f)); Caja(o + Vector3.back * 5f, new Vector3(12f, 8f, 0.3f));
                Physics.SyncTransforms();
                if (EntornoSonoro.Medir(o) != Entorno.BajoTecho) f.Add($"techo y dos paredes enfrentadas (tunel): {EntornoSonoro.Medir(o)}");
                Caja(o + Vector3.left * 5f, new Vector3(0.3f, 8f, 12f)); Caja(o + Vector3.right * 5f, new Vector3(0.3f, 8f, 12f));
                Physics.SyncTransforms();
                if (EntornoSonoro.Medir(o) != Entorno.Interior) f.Add($"techo y cuatro paredes: {EntornoSonoro.Medir(o)}");
                // El cuerpo de un vehiculo (con Rigidbody) no cuenta como techo.
                techo.AddComponent<Rigidbody>().isKinematic = true;
                Physics.SyncTransforms();
                if (EntornoSonoro.BajoTecho(o)) f.Add("un cuerpo con Rigidbody cuenta como techo");
                // Sin techo visible pero con pared en los cuatro lados: recinto cerrado, suena como bajo techo (asi estan hechas las
                // salas de zombis, con techo de decorado sin colisionador); con tres paredes ya es exterior.
                if (EntornoSonoro.Medir(o) != Entorno.BajoTecho) f.Add($"recinto de cuatro paredes sin techo: {EntornoSonoro.Medir(o)}");
                var q = o + new Vector3(300f, 0f, 0f);
                Caja(q + Vector3.forward * 5f, new Vector3(12f, 8f, 0.3f)); Caja(q + Vector3.back * 5f, new Vector3(12f, 8f, 0.3f)); Caja(q + Vector3.left * 5f, new Vector3(0.3f, 8f, 12f));
                Physics.SyncTransforms();
                if (EntornoSonoro.Medir(q) != Entorno.Exterior) f.Add($"tres paredes sin techo: {EntornoSonoro.Medir(q)}");
                // El enchufe para el sistema de interiores: si el dice que hay techo, lo hay.
                EntornoSonoro.TechoExterno = punto => Mathf.Abs(punto.x - q.x) < 6f && Mathf.Abs(punto.z - q.z) < 6f;
                if (!EntornoSonoro.BajoTecho(q) || EntornoSonoro.Medir(q) != Entorno.Interior) f.Add($"con TechoExterno: {EntornoSonoro.Medir(q)}");
                if (EntornoSonoro.BajoTecho(q + new Vector3(50f, 0f, 0f))) f.Add("TechoExterno da techo donde no lo dijo");
                EntornoSonoro.TechoExterno = null;
                UnityEngine.Object.DestroyImmediate(techo.GetComponent<Rigidbody>());
                Physics.SyncTransforms();
                EntornoSonoro.Olvidar();
                int antes = EntornoSonoro.Mediciones;
                for (int i = 0; i < 200; i++) EntornoSonoro.De(o + new Vector3(0.01f * i, 0f, 0f));
                if (EntornoSonoro.Mediciones - antes != 1) f.Add($"200 consultas en la misma celda midieron {EntornoSonoro.Mediciones - antes} veces");
                if (!EntornoSonoro.BajoTecho(o)) f.Add("BajoTecho no ve el techo");
                // Costo: con la celda ya medida, consultar no reserva memoria.
                EntornoSonoro.De(o);
                long antesDe = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 1000; i++) EntornoSonoro.De(o);
                long reservado = GC.GetAllocatedBytesForCurrentThread() - antesDe;
                if (reservado > 0) f.Add($"1000 consultas en cache reservaron {reservado} bytes");
                // Y medir de nuevo (5 rayos) tampoco.
                antesDe = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 100; i++) EntornoSonoro.Medir(o);
                reservado = GC.GetAllocatedBytesForCurrentThread() - antesDe;
                if (reservado > 0) f.Add($"100 mediciones reservaron {reservado} bytes");
            }
            finally { EntornoSonoro.TechoExterno = null; UnityEngine.Object.DestroyImmediate(raiz); Physics.SyncTransforms(); EntornoSonoro.Olvidar(); }
            return f;
        }

        [Coherencia("SON-ENTORNO-RESPALDO sin filtros del motor (navegador) lo lejano o tapado usa un clip apagado")]
        static List<string> SonEntornoRespaldo()
        {
            var f = new List<string>();
            try
            {
                EntornoSonoro.ForzarSinFiltros = true;
                if (EntornoSonoro.FiltrosNativos) f.Add("ForzarSinFiltros no apaga los filtros nativos");
                var seco = SonidosPropios.Variante("Shot_Smg", 1);
                var ap = EntornoSonoro.Apagado(seco);
                if (ap == null) { f.Add("no hay clip apagado"); return f; }
                if (ap != EntornoSonoro.Apagado(seco)) f.Add("hornea dos veces el mismo clip apagado");
                SonLeer(seco, out var a); SonLeer(ap, out var b);
                float agA = SonAgudos(a, seco.frequency), agB = SonAgudos(b, ap.frequency);
                if (!(agB < agA * 0.25f)) f.Add($"el apagado conserva agudos: {agB:F3} contra {agA:F3}");
                if (Mathf.Abs(ap.length - seco.length) > 0.01f) f.Add("el apagado cambia la duracion");
                Debug.Log($"[Sonido] respaldo: energia sobre 3 kHz {agA:F3} -> {agB:F3}");
            }
            finally { EntornoSonoro.ForzarSinFiltros = false; }
            return f;
        }

        [Coherencia("SON-PALETA cada familia cae en su registro (centroide de la elegida) y la interfaz no invade el grave del combate")]
        static List<string> SonPaleta()
        {
            var f = new List<string>();
            // familia -> centroide minimo y maximo en Hz (Docs/FASE_TOTAL/sub/sub37.md, "Identidad")
            var registro = new Dictionary<string, (float, float)>
            {
                { "ui", (300f, 3200f) }, { "fanfarria", (350f, 2600f) }, { "aviso", (100f, 6500f) }, { "explosion", (90f, 1600f) }, { "disparo", (300f, 6500f) },
                { "zombi", (120f, 1400f) }, { "voz", (400f, 1800f) }, { "paso", (80f, 3000f) }, { "motor", (60f, 8000f) }, { "ambiente", (120f, 5000f) },
            };
            var porFamilia = new Dictionary<string, List<float>>();
            foreach (var ficha in SonidosPropios.Todas)
            {
                var m = (ficha.Medidas[ficha.DeFabrica[0] - 1] ?? "").Split('/');
                if (m.Length < 4 || !float.TryParse(m[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float cent)) { f.Add(ficha.Clave + ": sin medidas en el indice"); continue; }
                if (!porFamilia.TryGetValue(ficha.Familia, out var l)) porFamilia[ficha.Familia] = l = new List<float>();
                l.Add(cent);
                if (registro.TryGetValue(ficha.Familia, out var r) && (cent < r.Item1 || cent > r.Item2)) f.Add($"{ficha.Clave} ({ficha.Familia}): centroide {cent:F0} Hz fuera de {r.Item1:F0}-{r.Item2:F0}");
            }
            float Mediana(string fam) { var l = porFamilia[fam]; l.Sort(); return l[l.Count / 2]; }
            if (porFamilia.ContainsKey("ui") && porFamilia.ContainsKey("explosion") && Mediana("ui") < Mediana("explosion") * 2f) f.Add("la interfaz y las explosiones comparten registro");
            if (porFamilia.ContainsKey("zombi") && porFamilia.ContainsKey("ui") && Mediana("zombi") > Mediana("ui")) f.Add("la voz zombi suena mas aguda que la interfaz");
            Debug.Log("[Sonido] paleta: " + string.Join("; ", porFamilia.Select(k => $"{k.Key} mediana {Mediana(k.Key):F0} Hz ({k.Value.Count})")));
            return f;
        }
    }
}
