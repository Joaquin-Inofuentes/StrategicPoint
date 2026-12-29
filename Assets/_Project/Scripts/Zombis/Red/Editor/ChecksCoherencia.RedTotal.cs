using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Red;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // Red simulada de la fase total (TOT-RED-SIMULADA-*): anfitrion + un cliente (dos personas simuladas; los otros dos puestos son bots del
    // anfitrion) terminan cada capitulo 2-7 y aguantan en cada arena, con latencia, variacion (reordena) y perdida. No prueba red real.
    public static partial class ChecksCoherencia
    {
        const float DtTotal = 1f / 30f;
        const int CadaCuantasFotos = 10;   // una huella cada medio segundo de juego

        sealed class Condicion
        {
            public float Latencia, Variacion, Perdida;
            public override string ToString() => $"{Latencia * 1000f:0} ms ±{Variacion * 1000f:0}, {Perdida:P0} perdida";
        }

        static readonly Condicion Buena = new Condicion { Latencia = 0.08f, Variacion = 0.03f, Perdida = 0.03f };
        static readonly Condicion Mala = new Condicion { Latencia = 0.2f, Variacion = 0.06f, Perdida = 0.1f };

        sealed class CorridaEnRed
        {
            public string Falla, Resumen;
            public ulong Huella;                                  // de todas las huellas, en orden
            public readonly List<byte[]> Fotos = new List<byte[]>();   // las que recibio el cliente, una de cada CadaCuantasFotos
            public readonly List<string> Vistas = new List<string>();  // lo que mostraba el anfitrion al sacar cada una
        }

        // Lo que un jugador ve del mundo y que no es un campo de la foto: textos de uso de cada persona. Si el cliente no replica algo de un
        // puzle, su texto sale distinto aunque los bytes coincidan.
        static string Vista(IReadOnlyList<SupervivienteZombi> equipo, List<Usable> usables, string objetivo)
        {
            var t = new StringBuilder(objetivo);
            for (int k = 0; k < usables.Count; k++)
                foreach (var s in equipo)
                    if (usables[k].Disponible(s)) t.Append('|').Append(k).Append(':').Append(s.Jugador).Append(' ').Append(usables[k].Texto(s));
            return t.ToString();
        }

        static ulong Mezclar(ulong h, ulong x) => (h ^ x) * 1099511628211UL;

        // Bucle comun: la red avanza, el cliente decide (con un bot) y manda su comando, el anfitrion simula y manda la foto.
        static CorridaEnRed CorrerEnRed(IMundoEnRed mundo, int partida, Condicion red, int semilla, Func<SupervivienteZombi, ComandoDeJugador> piloto,
            Action empezar, Action paso, Func<bool> termino, Func<float> tiempo, Func<string> vista, Func<string> estado, Func<bool> entra = null)
        {
            var corrida = new CorridaEnRed();
            var simulada = new RedSimulada(semilla * 31 + 1) { Latencia = red.Latencia, Variacion = red.Variacion, Perdida = red.Perdida };
            // Sin 'entra' el cliente esta desde la sala; con 'entra' se suma con la partida empezada, cuando 'entra' da verdadero.
            var sala = ArmarSala(simulada, entra == null ? 1 : 0, 4f);
            var h = sala[0]; SesionEnRed c = entra == null ? sala[1] : null;
            if (entra == null && (h.Personas != 2 || c.Estado != EstadoDeSala.EnSala)) { corrida.Falla = "no entro el cliente"; return corrida; }
            Sesion.Abrir(h);
            h.Empezar(partida, semilla);
            var mandadas = new Dictionary<uint, ulong>();
            var vistas = new Dictionary<uint, string>();
            var avisos = new List<string>();
            var recibidos = new List<string>();
            uint numero = 0, anterior = 0;
            string desacuerdo = null;
            ulong total = 14695981039346656037UL;
            mundo.AlAvisar += avisos.Add;
            var anfitrion = new JuegoEnRed(h, mundo);
            anfitrion.AlMandar = d =>
            {
                numero++;
                mandadas[numero] = EstadoDeRed.Huella(d);
                if (numero % CadaCuantasFotos == 0) { total = Mezclar(total, mandadas[numero]); vistas[numero] = vista(); }
                else if (entra != null) vistas[numero] = vista();   // la primera que reciba puede ser cualquiera
            };
            JuegoEnRed cliente = null;
            int comparadas = 0, atraso = 0;
            uint primera = 0;
            void Conectar() { cliente = new JuegoEnRed(c, null); cliente.AlAvisar = recibidos.Add; c.AlRecibirEstado = Recibir; }
            void Recibir(byte[] d, uint n)
            {
                if (n <= anterior) desacuerdo ??= "foto repetida o vieja aceptada: " + n;
                anterior = n;
                if (!mandadas.TryGetValue(n, out var esperada) || esperada != EstadoDeRed.Huella(EstadoDeRed.Leer(d).Escribir()))
                { desacuerdo ??= "foto " + n + " distinta de la del anfitrion"; return; }
                comparadas++;
                atraso = Mathf.Max(atraso, (int)(numero - n));
                if (primera == 0) primera = n;
                if (n % CadaCuantasFotos == 0 || (entra != null && n == primera)) { corrida.Fotos.Add((byte[])d.Clone()); corrida.Vistas.Add(vistas[n]); }
            }
            if (c != null) Conectar();
            empezar();
            int tics = 0, conPersona = 0, desdeQueEntro = 0;
            while (!termino() && desacuerdo == null)
            {
                simulada.Avanzar(DtTotal);
                foreach (var s in sala) s.Paso(DtTotal);
                if (c == null && entra()) { c = new SesionEnRed(simulada.Unirse(h.Codigo)); sala.Add(c); Conectar(); }
                if (c != null && c.Estado == EstadoDeSala.Jugando)
                {
                    c.EnviarComando(c.JugadorLocal, piloto(mundo.Equipo[c.JugadorLocal]));
                    if (desdeQueEntro++ > 45 && h.EsRemoto(c.JugadorLocal)) conPersona++;   // 1,5 s para que llegue su primer comando
                }
                cliente?.Paso(DtTotal);
                paso();
                anfitrion.Paso(DtTotal);
                tics++;
            }
            float jugado = tiempo();
            for (int k = 0; k < 120; k++)   // que la red se vacie
            {
                simulada.Avanzar(DtTotal);
                foreach (var s in sala) s.Paso(DtTotal);
                cliente?.Paso(DtTotal);
                anfitrion.Paso(DtTotal);
            }
            if (cliente == null) { corrida.Falla = "nunca se dio la condicion para entrar"; return corrida; }
            var verdad = mundo.Capturar().Escribir();
            corrida.Fotos.Add(verdad); corrida.Vistas.Add(vista());
            total = Mezclar(total, EstadoDeRed.Huella(verdad));
            corrida.Huella = total;
            float persona = conPersona / (float)Mathf.Max(1, desdeQueEntro - 46);
            corrida.Resumen = $"[{red}] {estado()} en {jugado:0}s, {numero} fotos ({comparadas} iguales, atraso max {atraso}), perdidos {simulada.Perdidos}, " +
                $"anfitrion {simulada.BytesDelAnfitrion / 1024f / (tics * DtTotal):0.0} KB/s, cliente con persona {persona:P0}, huella {total:x16}";
            if (desacuerdo != null) corrida.Falla = desacuerdo;
            else if (cliente.Replica == null || EstadoDeRed.Huella(cliente.Replica.Escribir()) != EstadoDeRed.Huella(verdad)) corrida.Falla = "el cliente termino desincronizado";
            else if (persona < 0.95f) corrida.Falla = "el remoto casi no jugo: " + persona;
            else if (comparadas < (numero - primera) * (1f - red.Perdida) * 0.5f) corrida.Falla = "llegaron muy pocas fotos";
            else if (entra != null && !c.EntroEnPartida) corrida.Falla = "la sesion no sabe que entro a mitad";
            else if (entra == null ? string.Join("|", recibidos) != string.Join("|", avisos) : !string.Join("|", avisos).EndsWith(string.Join("|", recibidos), StringComparison.Ordinal)) corrida.Falla = $"avisos distintos: {recibidos.Count} contra {avisos.Count}";
            Sesion.Reiniciar();
            return corrida;
        }

        // Un cliente con su propio mundo aplica las fotos recibidas: tiene que volver a armar los mismos bytes y mostrar lo mismo.
        static string Reproducir(CorridaEnRed corrida, IMundoEnRed mundo, Func<string> vista)
        {
            var simulada = new RedSimulada(2);
            var sala = ArmarSala(simulada, 1);
            Sesion.Abrir(sala[1]);
            if (Sesion.TengoAutoridad) return "el cliente tiene autoridad";
            for (int i = 0; i < corrida.Fotos.Count; i++)
            {
                var foto = EstadoDeRed.Leer(corrida.Fotos[i]);
                mundo.Replicar(foto);
                var copia = mundo.Capturar().Escribir();
                if (EstadoDeRed.Huella(copia) != EstadoDeRed.Huella(corrida.Fotos[i]))
                {
                    var c = EstadoDeRed.Leer(copia);
                    return $"replica {i}/{corrida.Fotos.Count} distinta: {Diferencia(foto, c)} (extra {foto.Extra.Length}/{c.Extra.Length} bytes, primer byte {PrimeraDiferencia(foto.Extra, c.Extra)})";
                }
                string v = vista();
                if (v != corrida.Vistas[i]) return $"replica {i}/{corrida.Fotos.Count} muestra otra cosa: '{corrida.Vistas[i]}' contra '{v}'";
            }
            return null;
        }

        static int PrimeraDiferencia(byte[] a, byte[] b)
        {
            for (int i = 0; i < Mathf.Min(a.Length, b.Length); i++) if (a[i] != b[i]) return i;
            return -1;
        }

        // ------------------------------------------------------------ capitulos
        static CorridaEnRed CorridaDeCapitulo(int capitulo, Condicion red, Func<CorridaEnRed, NivelZombi, string> despues = null, bool aMitad = false)
        {
            CorridaEnRed corrida = null;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            string falla = EnCapitulo<string>(capitulo, (juego, n) =>
            {
                GuardadoZombi.RutaDePrueba = "Temp/partida_zombi_red.json";
                BotZombi piloto = null;
                corrida = CorrerEnRed(n, capitulo, red, 7,
                    // Si el lider cae, la persona que queda primera toma su lugar (va al punto de rescate, abre, cierra): con 'false' fijo
                    // nadie mandaba y la partida quedaba parada hasta el tope.
                    s => (piloto ??= new BotZombi(n, s, 500) { SinAtajos = true, Demora = red.Latencia * 2f + 0.07f }).Comando(DtTotal, n.Lider() == s),
                    () => { n.Automatico = true; n.Empezar(); },
                    () => n.Paso(DtTotal),
                    () => n.Fase == FaseDelNivel.Completado || n.Tiempo >= 1500f || n.Derrotas >= 6,
                    () => n.Tiempo,
                    () => Vista(n.Supervivientes, n.Usables, n.TextoDelObjetivo() + (n.HayPista ? n.TextoDePista : "")),
                    () => $"{n.Fase}, derrotas {n.Derrotas}, bajas {n.Bajas}",
                    aMitad ? () => n is NivelDePuzles d && d.PuntoDeControl >= 1 : (Func<bool>)null);
                if (corrida.Falla == null && n.Fase != FaseDelNivel.Completado)
                    corrida.Falla = $"no termino: {n.Fase} etapa {(n is NivelDePuzles p ? p.EtapaActual : 0)} {n.TextoDelObjetivo()}";
                return null;
            });
            if (falla != null) return new CorridaEnRed { Falla = falla };
            if (corrida.Falla != null || despues == null) return corrida;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            corrida.Falla = EnCapitulo<string>(capitulo, (juego, n) => despues(corrida, n));
            return corrida;
        }

        // Dos veces con 80 ms (misma semilla: misma huella; la primera ademas se reproduce en un cliente) y una con 200 ms.
        static string Capitulo_EnRed(int capitulo)
        {
            var a = CorridaDeCapitulo(capitulo, Buena, (c, n) => Reproducir(c, n, () => Vista(n.Supervivientes, n.Usables, n.TextoDelObjetivo() + (n.HayPista ? n.TextoDePista : ""))));
            Debug.Log($"[RedTotal] capitulo {capitulo}: {a.Resumen} {a.Falla}");
            if (a.Falla != null) return a.Falla + " | " + a.Resumen;
            var b = CorridaDeCapitulo(capitulo, Buena);
            Debug.Log($"[RedTotal] capitulo {capitulo} (repetida): {b.Resumen} {b.Falla}");
            if (b.Falla != null) return "repeticion: " + b.Falla;
            if (a.Huella != b.Huella) return $"no es determinista: {a.Huella:x16} contra {b.Huella:x16} | {a.Resumen} | {b.Resumen}";
            var c2 = CorridaDeCapitulo(capitulo, Mala);
            Debug.Log($"[RedTotal] capitulo {capitulo}: {c2.Resumen} {c2.Falla}");
            return c2.Falla == null ? null : c2.Falla + " | " + c2.Resumen;
        }

        [Coherencia("TOT-RED-SIMULADA-N2 capitulo 2 en red simulada: dos personas, 80 y 200 ms, sin desacuerdo y determinista")]
        static string RedSimuladaN2() => Capitulo_EnRed(2);
        [Coherencia("TOT-RED-SIMULADA-N3 capitulo 3 en red simulada: dos personas, 80 y 200 ms, sin desacuerdo y determinista")]
        static string RedSimuladaN3() => Capitulo_EnRed(3);
        [Coherencia("TOT-RED-SIMULADA-N4 capitulo 4 en red simulada: dos personas, 80 y 200 ms, sin desacuerdo y determinista")]
        static string RedSimuladaN4() => Capitulo_EnRed(4);
        [Coherencia("TOT-RED-SIMULADA-N5 capitulo 5 en red simulada: dos personas, 80 y 200 ms, sin desacuerdo y determinista")]
        static string RedSimuladaN5() => Capitulo_EnRed(5);
        [Coherencia("TOT-RED-SIMULADA-N6 capitulo 6 en red simulada: dos personas, 80 y 200 ms, sin desacuerdo y determinista")]
        static string RedSimuladaN6() => Capitulo_EnRed(6);
        [Coherencia("TOT-RED-SIMULADA-N7 capitulo 7 en red simulada: dos personas, 80 y 200 ms, sin desacuerdo y determinista")]
        static string RedSimuladaN7() => Capitulo_EnRed(7);

        // ------------------------------------------------------------ entrar con la partida empezada
        [Coherencia("TOT-RED-SIMULADA-ENTRADA un cliente que entra a mitad de un capitulo 2-7 o de una arena recibe todo y sigue (200 ms)")]
        static string RedSimuladaEntrada()
        {
            var malos = new List<string>();
            for (int capitulo = 2; capitulo <= ModoZombi.CantidadDeCapitulos; capitulo++)
            {
                int k = capitulo;
                var r = CorridaDeCapitulo(k, Mala, (c, n) => Reproducir(c, n, () => Vista(n.Supervivientes, n.Usables, n.TextoDelObjetivo() + (n.HayPista ? n.TextoDePista : ""))), true);
                Debug.Log($"[RedTotal] entrada, capitulo {k}: {r.Resumen} {r.Falla}");
                if (r.Falla != null) malos.Add($"capitulo {k}: {r.Falla}");
            }
            for (int k = 0; k < MenuDeOlas.Arenas.Length; k++)
            {
                var r = CorridaDeArena(k, Mala, true, true);
                Debug.Log($"[RedTotal] entrada, {r.Resumen} {r.Falla}");
                if (r.Falla != null) malos.Add($"{MenuDeOlas.Arenas[k]}: {r.Falla}");
            }
            return string.Join("; ", malos);
        }

        // ------------------------------------------------------------ peligros del bestiario
        static string VistaConPeligros(ArenaDeOlas a)
        {
            var t = new StringBuilder(Vista(a.Supervivientes, a.Usables, $"{a.Estado} {a.Ola}"));
            foreach (var p in SP.Bestiario.CampoDePeligros.Activos)
            {
                var d = new EstadoDeRed.Punto(p.Dibujo.transform.position);
                t.Append('|').Append(p.Tipo).Append(' ').Append(d.X).Append(' ').Append(d.Y).Append(' ').Append(d.Z);
            }
            return t.ToString();
        }

        // La partida no siempre saca los seis tipos: aca se ponen a mano, se mueven y se quita uno.
        static string UnoDeCadaTipo(Func<Func<IMundoEnRed, Func<string>, string>, string> conMundo)
        {
            var corrida = new CorridaEnRed();
            var tipos = (SP.Bestiario.TipoDePeligro[])Enum.GetValues(typeof(SP.Bestiario.TipoDePeligro));
            string error = conMundo((a, vista) =>
            {
                void Foto() { corrida.Fotos.Add(a.Capturar().Escribir()); corrida.Vistas.Add(vista()); }
                for (int i = 0; i < tipos.Length; i++)
                    SP.Bestiario.CampoDePeligros.Crear(tipos[i], new Vector3(i * 1.234f, 0.5f, -i), 1.5f, 30f, 5, -1, new Color(0.2f, 0.1f * i, 0.9f));
                Foto();
                foreach (var p in SP.Bestiario.CampoDePeligros.Activos) { p.Pos += new Vector3(0.371f, 0f, 0.5f); p.Dibujo.transform.position = p.Pos; }
                Foto();
                UnityEngine.Object.DestroyImmediate(SP.Bestiario.CampoDePeligros.Activos[0].Dibujo);
                SP.Bestiario.CampoDePeligros.Activos.RemoveAt(0);
                Foto();
                return null;
            });
            if (error != null) return error;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return conMundo((a, vista) =>
            {
                string falla = Reproducir(corrida, a, vista);
                if (falla != null) return falla;
                int dibujos = 0;
                foreach (var g in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) if (g.name.StartsWith("Peligro_", StringComparison.Ordinal)) dibujos++;
                return dibujos == tipos.Length - 1 ? null : "dibujos en el cliente: " + dibujos;
            });
        }

        [Coherencia("TOT-RED-SIMULADA-PELIGROS en una arena con bestiario el cliente ve los proyectiles y charcos de la autoridad (200 ms)")]
        static string RedSimuladaPeligros()
        {
            string id = MenuDeOlas.Arenas[0];
            CorridaEnRed corrida = null;
            var tipos = new HashSet<SP.Bestiario.TipoDePeligro>();
            int maximo = 0, bestias = 0;
            bool antes = SP.Bestiario.BestiarioEnOlas.Activo;
            try
            {
                SP.Bestiario.BestiarioEnOlas.Activo = true;
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                ConArena(id, a =>
                {
                    BotDeOlas piloto = null;
                    corrida = CorrerEnRed(a, MenuSalaZombi.PrimeraArena, Mala, 7,
                        s => (piloto ??= new BotDeOlas(a, s, 500)).Comando(DtTotal, false),
                        () => a.Automatico = true,
                        () =>
                        {
                            a.Paso(DtTotal);
                            maximo = Mathf.Max(maximo, SP.Bestiario.CampoDePeligros.Activos.Count);
                            foreach (var p in SP.Bestiario.CampoDePeligros.Activos) tipos.Add(p.Tipo);
                            foreach (var e in a.Especiales) if (e is SP.Bestiario.InfectadoDeBestiario) bestias = Mathf.Max(bestias, 1);
                        },
                        () => a.Superadas >= 3 || a.Estado == EstadoDeOlas.Terminada || a.Tiempo >= 600f,
                        () => a.Tiempo, () => VistaConPeligros(a), () => $"{id}: {a.Superadas} olas, {a.Estado}");
                    return null;
                });
                if (corrida.Falla != null) return corrida.Falla;
                int conPeligros = 0;
                foreach (var v in corrida.Vistas)
                    foreach (SP.Bestiario.TipoDePeligro t in Enum.GetValues(typeof(SP.Bestiario.TipoDePeligro)))
                        if (v.Contains("|" + t + " ")) { conPeligros++; break; }
                Debug.Log($"[RedTotal] peligros: {corrida.Resumen}; tipos {string.Join(",", tipos)}, max {maximo} a la vez, {conPeligros}/{corrida.Fotos.Count} fotos comparadas con peligros");
                if (bestias == 0 || conPeligros == 0) return $"no hubo nada que comparar: bestias {bestias}, fotos con peligros {conPeligros}";
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                string falla = ConArena(id, a => Reproducir(corrida, a, () => VistaConPeligros(a)));
                if (falla != null) return falla;
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                return UnoDeCadaTipo(p => ConArena(id, a => p(a, () => VistaConPeligros(a))));
            }
            finally { SP.Bestiario.BestiarioEnOlas.Activo = antes; SP.Bestiario.CampoDePeligros.Limpiar(); }
        }

        // ------------------------------------------------------------ sala y control de la arena
        [Coherencia("TOT-RED-SIMULADA-SALA la sala ofrece los 7 capitulos, las 3 arenas y las misiones de campana, y el control de olas entra como cliente")]
        static string RedSimuladaSala()
        {
            var lienzo = new GameObject("Lienzo", typeof(RectTransform), typeof(Canvas));
            var modelo = new GameObject("Modelo", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            modelo.transform.SetParent(lienzo.transform, false);
            var enLaBuild = new HashSet<string>();
            foreach (var e in UnityEditor.EditorBuildSettings.scenes) if (e.enabled) enLaBuild.Add(System.IO.Path.GetFileNameWithoutExtension(e.path));
            var menu = MenuSalaZombi.Abrir(lienzo.transform, modelo.GetComponent<UnityEngine.UI.Button>());
            // Los 7 capitulos y las 3 arenas siguen teniendo que ser 10 escenas distintas (A13-05). La campana y los modos comparten mapas a
            // proposito: ahi lo que no se puede repetir es el titulo, ni faltar ninguna partida del catalogo.
            var vistas = new HashSet<int>(); var deZombis = new HashSet<string>(); var titulos = new HashSet<string>();
            int ofrecidas = 10 + SP.Red.CampanaEnRed.Cantidad;
            for (int i = 0; i < ofrecidas; i++)
            {
                if (!enLaBuild.Contains(MenuSalaZombi.Escena(menu.Partida))) return "sin escena: " + MenuSalaZombi.Titulo(menu.Partida);
                vistas.Add(menu.Partida); titulos.Add(MenuSalaZombi.Titulo(menu.Partida));
                if (!SP.Red.CampanaEnRed.Valida(menu.Partida) || SP.Red.CampanaEnRed.EsSalNegra(menu.Partida)) deZombis.Add(MenuSalaZombi.Escena(menu.Partida));
                menu.Cambiar();
            }
            if (vistas.Count != ofrecidas || menu.Partida != 1) return $"partidas ofrecidas: {vistas.Count} de {ofrecidas}";
            if (deZombis.Count != 10) return "escenas distintas entre los 7 capitulos y las 3 arenas: " + deZombis.Count;
            if (titulos.Count != ofrecidas) return $"titulos repetidos: {titulos.Count} de {ofrecidas}";
            for (int i = 0; i < SP.Red.CampanaEnRed.Cantidad; i++) if (!vistas.Contains(SP.Red.CampanaEnRed.Partida(i))) return "la sala no ofrece " + SP.Red.CampanaEnRed.Titulo(SP.Red.CampanaEnRed.Partida(i));

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return ConArena(MenuDeOlas.Arenas[0], a =>
            {
                var juego = UnityEngine.Object.FindFirstObjectByType<JuegoDeOlas>();
                var servicio = Salas.Servicio;
                var red = new RedSimulada(13);
                Salas.Servicio = red;
                try
                {
                    var s = ArmarSala(red, 1);
                    s[0].Empezar(MenuSalaZombi.PrimeraArena, 7);
                    Correr(red, s, 1f);
                    Sesion.Abrir(s[1]);
                    juego.Armar(s[1].Semilla);
                    if (juego.Red == null || juego.Yo != a.Supervivientes[1]) return "no tomo su puesto";
                    var foto = a.Capturar();
                    foto.Personas[1].Vida = 55;
                    s[0].EnviarEstado(foto.Escribir());
                    for (int i = 0; i < 30; i++)
                    {
                        red.Avanzar(DtTotal); s[0].Paso(DtTotal); s[1].Paso(DtTotal);
                        juego.Avanzar(new ComandoDeJugador { Rumbo = 30f, SinLuz = true }, DtTotal);
                    }
                    if (juego.Yo.Salud.Current != 55 || a.Tiempo > 0f) return $"no aplico la foto o simulo: vida {juego.Yo.Salud.Current}, tiempo {a.Tiempo}";
                    return s[0].TryComando(1, out var c) && c.SinLuz && Mathf.Abs(c.Rumbo - 30f) < 0.1f ? null : "el anfitrion no recibio su comando";
                }
                finally
                {
                    Salas.Servicio = servicio;
                    if (juego.Hud != null) UnityEngine.Object.DestroyImmediate(juego.Hud.gameObject);
                }
            });
        }

        // ------------------------------------------------------------ olas
        const int OlasEnRed = 5;   // incluye el jefe de la quinta

        static CorridaEnRed CorridaDeArena(int k, Condicion red, bool reproducir, bool aMitad = false)
        {
            string id = MenuDeOlas.Arenas[k];
            CorridaEnRed corrida = null;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            bool jefe = false;
            ConArena(id, a =>
            {
                BotDeOlas piloto = null;
                corrida = CorrerEnRed(a, MenuSalaZombi.PrimeraArena + k, red, 7,
                    s => (piloto ??= new BotDeOlas(a, s, 500)).Comando(DtTotal, false),
                    () => a.Automatico = true,
                    () => { a.Paso(DtTotal); jefe |= a.Jefe != null; },
                    () => a.Superadas >= OlasEnRed || a.Estado == EstadoDeOlas.Terminada || a.Tiempo >= 900f,
                    () => a.Tiempo,
                    () => Vista(a.Supervivientes, a.Usables, $"{a.Estado} {a.Ola} {a.Chapas} {a.Marea} {a.Torreta.Municion}"),
                    () => $"{id}: {a.Superadas} olas, {a.Estado}, bajas {a.Bajas}, compras {a.Compras}",
                    aMitad ? () => a.Ola >= 2 && a.Estado == EstadoDeOlas.Ola && a.TiempoDeLaOla > 3f : (Func<bool>)null);
                if (corrida.Falla == null && a.Superadas < OlasEnRed) corrida.Falla = "no aguanto " + OlasEnRed + " olas";
                if (corrida.Falla == null && !jefe) corrida.Falla = "no salio el jefe";
                return null;
            });
            if (corrida.Falla != null || !reproducir) return corrida;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            corrida.Falla = ConArena(id, a => Reproducir(corrida, a, () => Vista(a.Supervivientes, a.Usables, $"{a.Estado} {a.Ola} {a.Chapas} {a.Marea} {a.Torreta.Municion}")));
            return corrida;
        }

        [Coherencia("TOT-RED-SIMULADA-OLAS las tres arenas en red simulada: dos personas, 80 y 200 ms, sin desacuerdo y determinista")]
        static string RedSimuladaOlas()
        {
            var malos = new List<string>();
            for (int k = 0; k < MenuDeOlas.Arenas.Length; k++)
            {
                var a = CorridaDeArena(k, Buena, true);
                Debug.Log($"[RedTotal] {a.Resumen} {a.Falla}");
                if (a.Falla != null) { malos.Add(MenuDeOlas.Arenas[k] + ": " + a.Falla + " | " + a.Resumen); continue; }
                var b = CorridaDeArena(k, Buena, false);
                Debug.Log($"[RedTotal] (repetida) {b.Resumen} {b.Falla}");
                if (b.Falla != null || a.Huella != b.Huella) { malos.Add($"{MenuDeOlas.Arenas[k]} no es determinista: {a.Huella:x16} contra {b.Huella:x16} {b.Falla}"); continue; }
                var c = CorridaDeArena(k, Mala, false);
                Debug.Log($"[RedTotal] {c.Resumen} {c.Falla}");
                if (c.Falla != null) malos.Add(MenuDeOlas.Arenas[k] + ": " + c.Falla + " | " + c.Resumen);
            }
            return string.Join("; ", malos);
        }
    }
}
