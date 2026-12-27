using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Combat;
using SP.Sonido;

// Solo para la copia de compilacion: -audiomodo moba|rts|bandera|moto|lancha|artillero|vias|temporal|historia
// -audiosalida carpeta [-audiosegundos n]. Juega el modo a 1x y graba la mezcla final en <modo>.f32 + <modo>.formato ("hz canales pedidos").
public static class GrabadorModos
{
    static string Arg(string n, string d = null) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Arrancar()
    {
        if (Arg("-audiomodo") == null || UnityEngine.Object.FindFirstObjectByType<GrabadorDeAudio>() != null) return;
        var g = new GameObject("GrabadorDeAudio").AddComponent<GrabadorDeAudio>();
        UnityEngine.Object.DontDestroyOnLoad(g.gameObject);
        g.StartCoroutine(Correr(g, Arg("-audiomodo")));
    }

    static string Escena(string modo)
    {
        switch (modo)
        {
            case "moba": return SP.Moba.JuegoMoba.Escena;
            case "rts": return SP.Rts.RtsDirector.Escena;
            case "bandera": return SP.Estandarte.AjustesDeBandera.EscenaDeRio;
            case "moto": return SP.Secuencias.Catalogo.Escenas[0];
            case "lancha": return SP.Secuencias.Catalogo.Escenas[1];
            case "artillero": return SP.Secuencias.Catalogo.Escenas[2];
            case "vias": return SP.Ambiente.NivelAmbiente.EscenaDeVias;
            case "temporal": return SP.Ambiente.NivelAmbiente.EscenaDeTemporal;
            default: return "SC_MainMenu";
        }
    }

    static IEnumerator Correr(GrabadorDeAudio g, string modo)
    {
        Application.runInBackground = true;
        UnityEngine.Random.InitState(1234);
        yield return null;
        SceneManager.LoadScene(Escena(modo));
        for (int i = 0; i < 5; i++) yield return null;
        string carpeta = Arg("-audiosalida", "audio");
        Directory.CreateDirectory(carpeta);
        g.Segundos = float.Parse(Arg("-audiosegundos", "90"), System.Globalization.CultureInfo.InvariantCulture);
        g.AlTerminar = (hz, canales) =>
        {
            File.WriteAllText($"{carpeta}/{modo}.formato", $"{hz} {canales} {AudioTotal.Pedidos}");
            Application.Quit(0);
        };
        AudioListener.volume = 1f;
        Preparar(g, modo);
        Debug.Log($"[Grabacion] {modo}: escena {SceneManager.GetActiveScene().name}");
        g.Empezar($"{carpeta}/{modo}.f32");
    }

    static T Buscar<T>() where T : UnityEngine.Object
    {
        var x = UnityEngine.Object.FindFirstObjectByType<T>();
        if (x == null) throw new InvalidOperationException("la escena no tiene " + typeof(T).Name);
        return x;
    }

    static void Preparar(GrabadorDeAudio g, string modo)
    {
        float reloj = 0f; int vuelta = 0;
        bool Cada(float segundos, float dt) { reloj += dt; if (reloj < segundos) return false; reloj = 0f; vuelta++; return true; }
        switch (modo)
        {
            case "moba":
            {
                var j = Buscar<SP.Moba.JuegoMoba>();
                j.Empezar(11);
                j.Yo.Bot.Activo = true;
                // El piloto lanza por la simulacion: se usan tambien los botones del jugador.
                g.AlPaso = dt => { if (Cada(6f, dt)) j.Lanzar(vuelta % 4, j.ApuntadoAutomatico(vuelta % 4)); };
                break;
            }
            case "rts":
            {
                var d = Buscar<SP.Rts.RtsDirector>();
                d.Preparar(0);
                var c = d.gameObject.AddComponent<SP.Rts.RtsControles>();
                c.Iniciar(d);
                c.LeerEntrada = false;
                // DIFICIL contra NORMAL: la IA juega los dos bandos y la partida suele definirse cerca de los 6 minutos.
                d.Comandantes.Add(new SP.Rts.RtsIA(d, TeamId.Player, 2));
                d.Comandantes.Add(new SP.Rts.RtsIA(d, TeamId.Enemy, 1));
                var foco = c.Foco; float distancia = 34f, proximo = 0f; int turno = 0; bool arbol = false;
                g.AlPaso = dt =>
                {
                    proximo -= dt;
                    if (proximo <= 0f && !d.Terminada)
                    {
                        proximo = 5f; turno++;
                        if (c.Arbol) c.AlternarArbol();
                        var casa = d.Mapa.Bases[0];
                        var pelea = d.Unidades.Find(u => u.Viva && u.Bando == TeamId.Player && u.Tipo != SP.Rts.TipoDeUnidad.Obrero && d.UnidadEnemiga(TeamId.Player, u.Posicion, 16f) != null);
                        var arsenal = d.Buscar(TeamId.Player, SP.Rts.TipoDeEdificio.Arsenal);
                        if (pelea != null) { foco = pelea.Posicion; distancia = 32f; c.SeleccionarEjercito(); }
                        else if (!arbol && arsenal != null && arsenal.Cola.Count > 0) { arbol = true; foco = arsenal.Posicion; distancia = 34f; c.SeleccionarEdificio(arsenal); c.AlternarArbol(); }
                        else if (d.Tiempo < 40f || turno % 3 == 0)
                        {
                            foco = casa * 0.85f; distancia = 36f;
                            c.Seleccionar(d.Unidades.FindAll(u => u.Bando == TeamId.Player && u.Tipo == SP.Rts.TipoDeUnidad.Obrero));
                        }
                        else
                        {
                            c.SeleccionarEjercito();
                            foco = c.Seleccion.Count > 0 ? c.Seleccion[c.Seleccion.Count / 2].Posicion : casa * 0.6f; distancia = 42f;
                        }
                    }
                    c.Foco = Vector3.Lerp(c.Foco, foco, Mathf.Clamp01(dt * 2.5f));
                    c.Distancia = Mathf.Lerp(c.Distancia, distancia, Mathf.Clamp01(dt * 2f));
                };
                break;
            }
            case "moto": return SP.Secuencias.Catalogo.Escenas[0];
            case "lancha": return SP.Secuencias.Catalogo.Escenas[1];
            case "artillero": return SP.Secuencias.Catalogo.Escenas[2];
            case "vias": return SP.Ambiente.NivelAmbiente.EscenaDeVias;
            case "temporal": return SP.Ambiente.NivelAmbiente.EscenaDeTemporal;
            default: return "SC_MainMenu";
        }
    }

    static IEnumerator Correr(GrabadorDeAudio g, string modo)
    {
        Application.runInBackground = true;
        UnityEngine.Random.InitState(1234);
        yield return null;
        SceneManager.LoadScene(Escena(modo));
        for (int i = 0; i < 5; i++) yield return null;
        string carpeta = Arg("-audiosalida", "audio");
        Directory.CreateDirectory(carpeta);
        g.Segundos = float.Parse(Arg("-audiosegundos", "90"), System.Globalization.CultureInfo.InvariantCulture);
        g.AlTerminar = (hz, canales) =>
        {
            File.WriteAllText($"{carpeta}/{modo}.formato", $"{hz} {canales} {AudioTotal.Pedidos}");
            Application.Quit(0);
        };
        AudioListener.volume = 1f;
        Preparar(g, modo);
        Debug.Log($"[Grabacion] {modo}: escena {SceneManager.GetActiveScene().name}");
        g.Empezar($"{carpeta}/{modo}.f32");
    }

    static T Buscar<T>() where T : UnityEngine.Object
    {
        var x = UnityEngine.Object.FindFirstObjectByType<T>();
        if (x == null) throw new InvalidOperationException("la escena no tiene " + typeof(T).Name);
        return x;
    }

    static void Preparar(GrabadorDeAudio g, string modo)
    {
        float reloj = 0f; int vuelta = 0;
        bool Cada(float segundos, float dt) { reloj += dt; if (reloj < segundos) return false; reloj = 0f; vuelta++; return true; }
        switch (modo)
        {
            case "moba":
            {
                var j = Buscar<SP.Moba.JuegoMoba>();
                j.Empezar(11);
                j.Yo.Bot.Activo = true;
                // El piloto lanza por la simulacion: se usan tambien los botones del jugador.
                g.AlPaso = dt => { if (Cada(6f, dt)) j.Lanzar(vuelta % 4, j.ApuntadoAutomatico(vuelta % 4)); };
                break;
            }
            case "rts":
            {
                var d = Buscar<SP.Rts.RtsDirector>();
                d.Preparar(0);
                var c = d.gameObject.AddComponent<SP.Rts.RtsControles>();
                c.Iniciar(d);
                c.LeerEntrada = false;
                d.Comandantes.Add(new SP.Rts.RtsIA(d, TeamId.Player, 2));
                d.Comandantes.Add(new SP.Rts.RtsIA(d, TeamId.Enemy, 2));
                g.AlPaso = dt => { if (Cada(8f, dt)) { c.SeleccionarEjercito(); c.OrdenEn(d.Mapa.Bases[1] * 0.4f, null, null); } };
                break;
            }
            case "moto": case "lancha": case "artillero":
            {
                var s = Buscar<SP.Secuencias.Secuencia>();
                s.Automatico = true;
                s.EmpezarConIntro();
                bool jugando = false;
                g.AlPaso = dt =>
                {
                    // Unos segundos de cinematica y despues juega el piloto de la mision.
                    if (!jugando) { if (Cada(6f, dt)) { jugando = true; s.TerminarCinematica(); } else s.Paso(new SP.Secuencias.Control(), dt); return; }
                    var c = new SP.Secuencias.Control();
                    s.Pilotar(ref c);
                    s.Paso(c, dt);
                };
                break;
            }
            case "vias": case "temporal":
            {
                var n = Buscar<SP.Ambiente.NivelAmbiente>();
                n.Automatico = true;
                var bot = new SP.Ambiente.BotAmbiente(n);
                g.AlPaso = dt => { if (n.Estado == SP.Ambiente.EstadoAmbiente.Jugando) n.Paso(bot.Mandar(dt), dt); };
                break;
            }
            case "historia":
            {
                int capitulo = 0;
                SP.Historia.EscenaDeHistoria e = null;
                g.AlPaso = dt =>
                {
                    if (e == null || e.Cerrada)
                    {
                        e = SP.Historia.EscenaDeHistoria.Abrir(SP.Historia.GuionDeCampana.Capitulos[capitulo++ % SP.Historia.GuionDeCampana.Capitulos.Length], SP.Historia.Momento.Antes);
                        e.enabled = false;   // su Update usa reloj real
                    }
                    e.Tick(dt, false, false);
                };
                break;
            }
            // bandera: la juega su director con -pilotobandera
        }
    }
}
