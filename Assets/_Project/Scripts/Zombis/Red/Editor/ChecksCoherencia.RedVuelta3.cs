using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Ambiente;
using SP.Bestiario;
using SP.Red;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // Avisos del bestiario, peligros en capitulos, y las novedades de zombis (limpiarse, marcadores, tormenta) vistas desde un cliente.
    public static partial class ChecksCoherencia
    {
        static void EscenaVacia() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ------------------------------------------------------------ avisos del bestiario
        static string VistaDeBestias(IEnumerable<Infectado> especiales)
        {
            var lista = new List<string>();
            foreach (var e in especiales)
                if (e is InfectadoDeBestiario b && b.gameObject.activeSelf && b.Salud.IsAlive)
                    lista.Add($"{b.Id - Infectado.PrimerId} amaga {b.Amague > 0f} enterrado {b.BajoTierra} oculto {b.Oculto} presa {(b.Presa != null ? b.Presa.Jugador : -1)}");
            lista.Sort(StringComparer.Ordinal);
            return string.Join("|", lista);
        }

        static FichaDeEnemigo FichaCon(Func<FichaDeEnemigo, bool> sirve)
        {
            foreach (var f in CatalogoDeEnemigos.Todos) if (sirve(f)) return f;
            return null;
        }

        static bool Caminante(FichaDeEnemigo f) => f.Locomocion != Locomocion.Fijo && f.Locomocion != Locomocion.Cava && f.Locomocion != Locomocion.Acecha
            && f.Locomocion != Locomocion.Parpadea && f.Locomocion != Locomocion.Salta && f.Locomocion != Locomocion.Embiste;

        sealed class Golpe
        {
            public string Nombre;
            public float Visto = -1f, Decidido = -1f, Recibido = -1f;   // segundos: el cliente ve el aviso / la autoridad pega / el cliente ve el dano
        }

        // Cada tipo de ataque contra el jugador remoto, quieto. El cliente solo sabe lo que le llega en las fotos.
        static string MedirAvisos(Condicion red, List<Golpe> golpes, CorridaEnRed corrida)
        {
            var casos = new List<(string, FichaDeEnemigo, float)>();
            foreach (Ataque ataque in Enum.GetValues(typeof(Ataque)))
            {
                var ficha = FichaCon(f => f.Ataque == ataque && Caminante(f));
                if (ficha == null) return "no hay ficha que camine con ataque " + ataque;
                var d = InfectadoDeBestiario.Ataques[(int)ataque];
                casos.Add((ataque.ToString(), ficha, d.Alcance > 3f ? Mathf.Clamp(d.Alcance * 0.7f, d.Minimo + 0.5f, 8f) : 1.2f));
            }
            casos.Add(("Cava (enterrado)", FichaCon(f => f.Locomocion == Locomocion.Cava), 12f));
            casos.Add(("Sigilo (oculto)", FichaCon(f => f.Defensa == Defensa.Sigilo && Caminante(f)), 24f));   // lejos: se oculta antes de tenerlo a tiro

            return ConArena(MenuDeOlas.Arenas[0], a =>
            {
                var simulada = new RedSimulada(5) { Latencia = red.Latencia, Variacion = red.Variacion, Perdida = red.Perdida };
                var sala = ArmarSala(simulada, 1, 4f);
                var h = sala[0]; var c = sala[1];
                Sesion.Abrir(h);
                h.Empezar(MenuSalaZombi.PrimeraArena, 7);
                var anfitrion = new JuegoEnRed(h, a);
                var vistas = new Dictionary<uint, string>();
                anfitrion.AlMandar = _ => vistas[h.UltimaFotoEnviada] = VistaDeBestias(a.Especiales);
                float t = 0f;
                Golpe actual = null;
                int indice = -1, vidaCliente = 0;
                c.AlRecibirEstado = (d, num) =>
                {
                    var foto = EstadoDeRed.Leer(d);
                    bool interesa = false;
                    foreach (var b in foto.Infectados)
                    {
                        if (b.Tipo != EstadoDeRed.EsBestia || b.Indice != indice) continue;
                        if (b.Amague > 0 && actual.Visto < 0f) actual.Visto = t;
                        interesa = b.Amague > 0 || (b.Dato & 3) != 0;
                    }
                    int vida = foto.Personas[1].Vida;
                    if ((vida < vidaCliente || foto.Personas[1].Presa > 0) && actual.Recibido < 0f) actual.Recibido = t;
                    vidaCliente = vida;
                    if (interesa && corrida != null) { corrida.Fotos.Add((byte[])d.Clone()); corrida.Vistas.Add(vistas[num]); }
                };
                var reloj = typeof(ArenaDeOlas).GetProperty("Reloj");
                var yo = a.Supervivientes[1];
                void Tic()
                {
                    t += DtTotal;
                    reloj.SetValue(a, 999f);   // sin olas: solo la bestia que se esta midiendo
                    simulada.Avanzar(DtTotal);
                    foreach (var s in sala) s.Paso(DtTotal);
                    c.EnviarComando(1, new ComandoDeJugador { Rumbo = 0f });
                    a.Paso(DtTotal);
                    anfitrion.Paso(DtTotal);
                }
                for (int k = 0; k < casos.Count; k++)
                {
                    var (nombre, ficha, distancia) = casos[k];
                    for (int i = 0; i < 4; i++) a.Supervivientes[i].Reponer(i == 1 ? new Vector3(0f, 1.05f, 0f) : a.Puestos[i].position, 100);
                    CampoDePeligros.Limpiar();
                    indice = 700 + 40 + k;
                    actual = new Golpe { Nombre = nombre };
                    // Los bots quedan fuera (caidos seguirian disparando): la bestia elige al mas cercano y aca se mide contra el remoto.
                    for (int i = 0; i < 4; i++)
                    {
                        if (i == 1) continue;
                        a.Supervivientes[i].Salud.TakeDamage(999, -1);
                        a.Supervivientes[i].Replicar(EstadoDeSuperviviente.Muerto, 0, 0, 0, 0, 0f, 0f, 0f, 0f, null);
                    }
                    for (int i = 0; i < 30; i++) Tic();   // que el cliente vea la vida repuesta
                    var bestia = InfectadoDeBestiario.Crear(a.transform, ficha, indice);
                    bestia.Aparecer(new Vector3(0f, 0f, distancia));
                    bestia.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                    bestia.Salud.Initialize(bestia.Id, 60000);
                    a.Especiales.Add(bestia);
                    actual.Visto = actual.Recibido = -1f;
                    int vida = yo.Salud.Current;
                    for (float s = 0f; s < 14f && (actual.Recibido < 0f || s < 1f); s += DtTotal)
                    {
                        Tic();
                        if (actual.Decidido < 0f && (yo.Salud.Current < vida || yo.AgarradoPor != null)) actual.Decidido = t;   // el cable agarra sin sacar vida
                        vida = yo.Salud.Current;
                    }
                    golpes.Add(actual);
                    bestia.Retirar(); a.Especiales.Remove(bestia); UnityEngine.Object.DestroyImmediate(bestia.gameObject);
                }
                Sesion.Reiniciar();
                return null;
            });
        }

        static string Tabla(List<Golpe> golpes)
        {
            var t = new StringBuilder();
            foreach (var g in golpes)
                t.Append(g.Visto < 0f ? $"{g.Nombre}: sin aviso; " : g.Decidido < 0f ? $"{g.Nombre}: aviso, sin golpe; "
                    : $"{g.Nombre}: {g.Decidido - g.Visto:0.00}/{g.Recibido - g.Visto:0.00} s; ");
            return t.ToString();
        }

        [Coherencia("TOT-RED-BESTIAS-AVISO el cliente ve el aviso de cada ataque del bestiario al menos 0,8 s antes del golpe (80 ms) y ve enterrarse y ocultarse")]
        static string RedBestiasAviso()
        {
            var corrida = new CorridaEnRed();
            var buena = new List<Golpe>(); var mala = new List<Golpe>();
            EscenaVacia();
            string falla = MedirAvisos(Buena, buena, corrida);
            if (falla != null) return falla;
            EscenaVacia();
            falla = MedirAvisos(Mala, mala, null);
            if (falla != null) return falla;
            Debug.Log($"[RedTotal] avisos [{Buena}] (aviso visto -> golpe decidido / dano visto): {Tabla(buena)}");
            Debug.Log($"[RedTotal] avisos [{Mala}]: {Tabla(mala)}");
            int conGolpe = 0;
            foreach (var g in buena)
            {
                if (g.Decidido < 0f) continue;
                conGolpe++;
                if (g.Visto < 0f) return g.Nombre + ": pego sin que el cliente viera aviso";
                if (g.Decidido - g.Visto < 0.8f - 0.001f) return $"{g.Nombre}: solo {g.Decidido - g.Visto:0.00} s entre ver el aviso y el golpe";
            }
            if (conGolpe < Enum.GetValues(typeof(Ataque)).Length + 2) return "pocos ataques llegaron a pegar: " + Tabla(buena);
            // Un cliente con su mundo muestra lo mismo: amague, bajo tierra, oculto y a quien tiene agarrado.
            bool enterrado = false, oculto = false, amagando = false;
            foreach (var v in corrida.Vistas) { enterrado |= v.Contains("enterrado True"); oculto |= v.Contains("oculto True"); amagando |= v.Contains("amaga True"); }
            if (!enterrado || !oculto || !amagando) return $"no hubo que comparar: amague {amagando}, enterrado {enterrado}, oculto {oculto}";
            EscenaVacia();
            return ConArena(MenuDeOlas.Arenas[0], a =>
            {
                var conAviso = new HashSet<int>();   // las bestias ya retiradas salen de la lista: se anotan foto a foto
                string error = Reproducir(corrida, a, () =>
                {
                    foreach (var e in a.Especiales) if (e is InfectadoDeBestiario b && b.AvisosVistos > 0) conAviso.Add(b.Id);
                    return VistaDeBestias(a.Especiales);
                });
                if (error != null) return error;
                int avisos = conAviso.Count;
                Debug.Log($"[RedTotal] replica de bestias: {corrida.Fotos.Count} fotos, {avisos} avisos mostrados por el cliente");
                return avisos >= conGolpe ? null : $"el cliente mostro {avisos} avisos de {conGolpe}";
            });
        }

        // ------------------------------------------------------------ peligros del bestiario en un capitulo
        static string VistaDeCapituloConPeligros(NivelZombi n)
        {
            var t = new StringBuilder(VistaDeBestias(n.Especiales));
            foreach (var p in CampoDePeligros.Activos)
            {
                var d = new EstadoDeRed.Punto(p.Dibujo.transform.position);
                t.Append('|').Append(p.Tipo).Append(' ').Append(d.X).Append(' ').Append(d.Y).Append(' ').Append(d.Z);
            }
            return t.ToString();
        }

        [Coherencia("TOT-RED-SIMULADA-PELIGROS-CAP en un capitulo con el bestiario activo el cliente ve las bestias y sus peligros (200 ms)")]
        static string RedPeligrosDeCapitulo()
        {
            bool antes = BestiarioEnCampana.Activo;
            try
            {
                BestiarioEnCampana.Activo = true;
                CorridaEnRed corrida = null;
                int bestias = 0, peligros = 0;
                EscenaVacia();
                EnCapitulo<string>(2, (juego, n) =>
                {
                    GuardadoZombi.RutaDePrueba = "Temp/partida_zombi_red.json";
                    BotZombi piloto = null;
                    corrida = CorrerEnRed(n, 2, Mala, 7,
                        s => (piloto ??= new BotZombi(n, s, 500) { SinAtajos = true, Demora = Mala.Latencia * 2f + 0.07f }).Comando(DtTotal, n.Lider() == s),
                        () => { n.Automatico = true; n.Empezar(); },
                        () =>
                        {
                            n.Paso(DtTotal);
                            peligros = Mathf.Max(peligros, CampoDePeligros.Activos.Count);
                            foreach (var e in n.Especiales) if (e is InfectadoDeBestiario) bestias = 1;
                        },
                        () => n.Fase == FaseDelNivel.Completado || n.Tiempo >= 300f || n.Derrotas >= 4,
                        () => n.Tiempo, () => VistaDeCapituloConPeligros(n), () => $"{n.Fase}, derrotas {n.Derrotas}");
                    return null;
                });
                Debug.Log($"[RedTotal] bestiario en capitulo 2: {corrida.Resumen}; bestias {bestias}, max {peligros} peligros a la vez");
                if (corrida.Falla != null) return corrida.Falla;
                if (bestias == 0) return "no salio ninguna bestia";
                EscenaVacia();
                string falla = EnCapitulo<string>(2, (juego, n) => Reproducir(corrida, n, () => VistaDeCapituloConPeligros(n)));
                if (falla != null) return falla;
                EscenaVacia();
                return UnoDeCadaTipo(p => EnCapitulo<string>(2, (juego, n) => p(n, () => VistaDeCapituloConPeligros(n))));
            }
            finally { BestiarioEnCampana.Activo = antes; CampoDePeligros.Limpiar(); }
        }

        // ------------------------------------------------------------ novedades de zombis
        static string VistaDeMarcadores(NivelZombi n, Camera camara, MarcadoresZombi marcadores)
        {
            var yo = n.Supervivientes[1];
            camara.transform.SetPositionAndRotation(yo.transform.position + Vector3.up * 0.6f, yo.transform.rotation);
            marcadores.Refrescar(camara, n.Supervivientes, yo, n.Especiales);
            var t = new StringBuilder();
            for (int i = 0; i < marcadores.Visibles; i++) t.Append(marcadores.TextoDe(i)).Append('|');
            t.Append("salmuera");
            for (int i = 0; i < 4; i++) t.Append(' ').Append(Mathf.CeilToInt(n.Cegado(i)));
            return t.ToString();
        }

        static (Camera, MarcadoresZombi) CamaraYMarcadores()
        {
            var camara = new GameObject("CamaraDePrueba").AddComponent<Camera>();
            camara.fieldOfView = 75f; camara.aspect = 16f / 9f;
            var lienzo = new GameObject("LienzoDePrueba", typeof(RectTransform), typeof(Canvas));
            return (camara, new MarcadoresZombi(lienzo.transform));
        }

        [Coherencia("TOT-RED-SIMULADA-NUEVOS el jugador remoto se limpia con [V] y el cliente ve salmuera, caidos y especiales como el anfitrion")]
        static string RedNovedades()
        {
            var corrida = new CorridaEnRed();
            float conV = 0f, sinV = 0f;
            EscenaVacia();
            string falla = EnCapitulo<string>(2, (juego, n) =>
            {
                var simulada = new RedSimulada(8) { Latencia = 0.2f, Variacion = 0.06f, Perdida = 0.1f };
                var sala = ArmarSala(simulada, 1, 4f);
                var h = sala[0]; var c = sala[1];
                Sesion.Abrir(h);
                h.Empezar(2, 7);
                var anfitrion = new JuegoEnRed(h, n);
                var cegado = (float[])typeof(NivelZombi).GetField("cegado", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(n);
                var (camara, marcadores) = CamaraYMarcadores();
                bool apretaV = false;
                void Tic()
                {
                    simulada.Avanzar(DtTotal);
                    foreach (var s in sala) s.Paso(DtTotal);
                    c.EnviarComando(1, new ComandoDeJugador { Empujar = apretaV });
                    n.Paso(DtTotal);
                    anfitrion.Paso(DtTotal);
                }
                for (int i = 0; i < 30; i++) Tic();
                if (!h.EsRemoto(1)) return "el cliente no tomo su puesto";
                // Sin [V] y despues con [V], con las ordenes llegando por la red.
                for (int vuelta = 0; vuelta < 2; vuelta++)
                {
                    apretaV = vuelta == 1;
                    for (int i = 0; i < 30; i++) Tic();
                    cegado[1] = InfectadoOdre.SegundosCegado;
                    float s = 0f;
                    while (cegado[1] > 0f && s < 20f) { Tic(); s += DtTotal; }
                    if (vuelta == 0) sinV = s; else conV = s;
                }
                apretaV = false;
                // Un caido lejos, un Odre a la espalda del cliente y salmuera en dos caras.
                cegado[1] = 4.02f; cegado[2] = 5.5f;
                n.Supervivientes[2].Salud.TakeDamage(999, -1);
                var yo = n.Supervivientes[1];
                n.CrearOdre(yo.transform.position - yo.transform.forward * 8f - Vector3.up);
                for (int i = 0; i < 20; i++)
                {
                    Tic();
                    corrida.Fotos.Add(n.Capturar().Escribir()); corrida.Vistas.Add(VistaDeMarcadores(n, camara, marcadores));
                }
                return null;
            });
            if (falla != null) return falla;
            Debug.Log($"[RedTotal] limpiarse en red (200 ms): sin [V] {sinV:0.00} s, con [V] {conV:0.00} s; anfitrion ve: {corrida.Vistas[corrida.Vistas.Count - 1].Replace('\n', ' ')}");
            if (!(sinV > 5.8f && conV < 2.3f)) return $"[V] remoto no limpia: {conV:0.00} contra {sinV:0.00}";
            var ultima = corrida.Vistas[corrida.Vistas.Count - 1];
            if (!ultima.Contains("CAIDO") || !ultima.Contains("ODRE")) return "faltaba que comparar: " + ultima;
            EscenaVacia();
            return EnCapitulo<string>(2, (juego, n) =>
            {
                var (camara, marcadores) = CamaraYMarcadores();
                return Reproducir(corrida, n, () => VistaDeMarcadores(n, camara, marcadores));
            });
        }

        // ------------------------------------------------------------ tormenta de la cuenca
        static string VistaDeTormenta(NivelCuenca n)
        {
            var t = n.Tormenta;
            if (t == null) return "sin tormenta";
            var h = t.Huracan;
            return $"{h.Fase} vuelta {h.DeVuelta} rafagas {h.Rafagas} viento {h.Fuerza:0.00} aviso {h.Aviso(n.Supervivientes[1].transform.position)}";
        }

        [Coherencia("TOT-RED-SIMULADA-TORMENTA la tormenta opcional del capitulo 6 la decide el anfitrion y el cliente la ve igual, sin empujar por su cuenta")]
        static string RedTormenta()
        {
            var corrida = new CorridaEnRed();
            EscenaVacia();
            try
            {
                string falla = EnCapitulo<string>(6, (juego, n) =>
                {
                    var cuenca = (NivelCuenca)n;
                    n.Empezar();
                    var tormenta = TormentaDeCuenca.Colocar(juego);
                    if (tormenta == null || cuenca.Tormenta != tormenta) return "el nivel no conoce su tormenta";
                    tormenta.Huracan.Manual = true;
                    var fases = new HashSet<FaseDelHuracan>();
                    for (int i = 0; i < 3300; i++)
                    {
                        tormenta.Huracan.Paso(DtTotal);
                        fases.Add(tormenta.Huracan.Fase);
                        if (i % 20 != 0) continue;
                        corrida.Fotos.Add(n.Capturar().Escribir()); corrida.Vistas.Add(VistaDeTormenta(cuenca));
                    }
                    return fases.Count >= 4 ? null : "no paso por todas las fases: " + fases.Count;
                });
                if (falla != null) return falla;
                EscenaVacia();
                return EnCapitulo<string>(6, (juego, n) =>
                {
                    var cuenca = (NivelCuenca)n;
                    var red = new RedSimulada(2);
                    var s = ArmarSala(red, 1);
                    Sesion.Abrir(s[1]);
                    for (int i = 0; i < corrida.Fotos.Count; i++)
                    {
                        n.Replicar(EstadoDeRed.Leer(corrida.Fotos[i]));
                        if (VistaDeTormenta(cuenca) != corrida.Vistas[i]) return $"foto {i}: '{corrida.Vistas[i]}' contra '{VistaDeTormenta(cuenca)}'";
                    }
                    var antes = n.Supervivientes[1].transform.position;
                    cuenca.Tormenta.Huracan.Manual = true;
                    for (int i = 0; i < 600; i++) cuenca.Tormenta.Huracan.Paso(DtTotal);
                    if ((n.Supervivientes[1].transform.position - antes).magnitude > 0.01f) return "la tormenta empujo al cliente por su cuenta";
                    // Una foto sin tormenta (el anfitrion la tiene apagada) la saca del cliente.
                    var sin = EstadoDeRed.Leer(corrida.Fotos[0]);
                    var extra = new byte[sin.Extra.Length - 17];
                    Array.Copy(sin.Extra, extra, extra.Length);
                    extra[extra.Length - 1] = 0;
                    sin.Extra = extra;
                    n.Replicar(sin);
                    return cuenca.Tormenta == null ? null : "la tormenta quedo prendida en el cliente";
                });
            }
            finally { foreach (var p in new List<SP.Ambiente.Peligro>(SP.Ambiente.Peligro.Activos)) if (p != null) UnityEngine.Object.DestroyImmediate(p.gameObject); SP.Ambiente.Peligro.Activos.Clear(); }
        }
    }
}
