using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Red;
using SP.Zombis;

namespace SP.EditorTools
{
    // Multijugador (COH-RED-*): transporte simulado, salas, comandos, cooperativo de 4 sin desincronizacion y preparacion para Photon.
    public static partial class ChecksCoherencia
    {
        const float DtDeRed = 1f / 30f;

        // Anfitrion y clientes sobre la misma red simulada.
        static List<SesionEnRed> ArmarSala(RedSimulada red, int clientes, float segundos = 2f)
        {
            var lista = new List<SesionEnRed> { new SesionEnRed(red.Crear()) };
            for (int i = 0; i < clientes; i++) lista.Add(new SesionEnRed(red.Unirse(lista[0].Codigo)));
            Correr(red, lista, segundos);
            return lista;
        }

        static void Correr(RedSimulada red, List<SesionEnRed> sesiones, float segundos)
        {
            for (float t = 0f; t < segundos; t += DtDeRed) { red.Avanzar(DtDeRed); foreach (var s in sesiones) s.Paso(DtDeRed); }
        }

        [Coherencia("COH-RED-01 red simulada: respeta la latencia, pierde lo no fiable y entrega lo fiable en orden")]
        static string RedTransporte()
        {
            var red = new RedSimulada(3) { Latencia = 0.1f, Variacion = 0.03f, Perdida = 0.3f };
            var a = red.Crear();
            var b = red.Unirse(a.Codigo);
            red.Avanzar(2f);
            while (a.TryRecibir(out _)) { }
            for (int i = 0; i < 500; i++) { b.Enviar(0, BitConverter.GetBytes(i), true); b.Enviar(0, BitConverter.GetBytes(-1 - i), false); }
            red.Avanzar(0.05f);
            if (a.TryRecibir(out _)) return "llego antes que la latencia";
            red.Avanzar(30f);
            int proximo = 0, sueltos = 0;
            while (a.TryRecibir(out var p))
            {
                int v = BitConverter.ToInt32(p.Datos, 0);
                if (v < 0) sueltos++;
                else if (v != proximo++) return "fiable fuera de orden: " + v;
            }
            if (proximo != 500) return "fiables perdidos: " + proximo;
            return sueltos > 300 && sueltos < 400 ? null : "perdida no fiable rara: llegaron " + sueltos + "/500";
        }

        [Coherencia("COH-RED-02 salas: codigo, entrar, sala llena, codigo malo, salir y anfitrion que se va")]
        static string RedSalas()
        {
            var red = new RedSimulada(5) { Perdida = 0.1f };
            var s = ArmarSala(red, 3);
            var anfitrion = s[0];
            if (anfitrion.Codigo.Length != CodigoDeSala.Largo) return "codigo " + anfitrion.Codigo;
            if (anfitrion.Personas != 4) return "personas " + anfitrion.Personas;
            var puestos = new HashSet<int>();
            foreach (var x in s)
            {
                if (x.Estado != EstadoDeSala.EnSala || !puestos.Add(x.JugadorLocal)) return "puesto repetido o sin entrar: " + x.JugadorLocal + " " + x.Estado;
                foreach (var o in x.Ocupado) if (!o) return "un cliente no ve la sala completa";
            }
            var quinto = new SesionEnRed(red.Unirse(anfitrion.Codigo)); quinto.Paso(DtDeRed);
            if (quinto.Estado != EstadoDeSala.Terminada || !quinto.Motivo.Contains("llena")) return "entro un quinto: " + quinto.Motivo;
            var malo = new SesionEnRed(red.Unirse("ZZZZZ")); malo.Paso(DtDeRed);
            if (malo.Estado != EstadoDeSala.Terminada) return "codigo inexistente aceptado";
            var otro = s[2]; int libre = otro.JugadorLocal;
            otro.Cerrar(); s.Remove(otro);
            Correr(red, s, 2f);
            if (anfitrion.Ocupado[libre] || s[1].Ocupado[libre]) return "salir no libero el puesto";
            var vuelve = new SesionEnRed(red.Unirse(anfitrion.Codigo.ToLowerInvariant())); s.Add(vuelve);
            Correr(red, s, 2f);
            if (vuelve.JugadorLocal != libre) return "no tomo el puesto libre";
            anfitrion.Cerrar();
            Correr(red, s, 2f);
            foreach (var x in s) if (x.Estado != EstadoDeSala.Terminada || x.Motivo.Length == 0) return "quedo colgado sin anfitrion";
            return null;
        }

        [Coherencia("COH-RED-03 comandos: viajan cuantizados, los botones sueltos sobreviven a la perdida y el silencio devuelve el bot")]
        static string RedComandos()
        {
            var red = new RedSimulada(11) { Latencia = 0.1f, Variacion = 0.03f, Perdida = 0.25f };
            var s = ArmarSala(red, 1, 4f);
            var h = s[0]; var c = s[1];
            if (h.EsRemoto(1)) return "remoto antes de mandar nada";
            int pulsos = 0; bool antes = false; int enviados = 0;
            var quiere = new ComandoDeJugador { Mover = new Vector2(-1f, 0.5f), Rumbo = 271.3f, Elevacion = -12.5f };
            for (int i = 0; i < 600; i++)
            {
                var cmd = quiere;
                cmd.Usar = i % 15 == 0 && i < 570;   // un solo tic cada medio segundo
                if (cmd.Usar) enviados++;
                c.EnviarComando(1, cmd);
                Correr(red, s, DtDeRed * 0.5f);
                if (!h.TryComando(1, out var r)) continue;
                if (r.Usar && !antes) pulsos++;
                antes = r.Usar;
            }
            for (int i = 0; i < 30; i++) { c.EnviarComando(1, quiere); Correr(red, s, DtDeRed * 0.5f); if (h.TryComando(1, out var r)) { if (r.Usar && !antes) pulsos++; antes = r.Usar; } }
            if (!h.EsRemoto(1) || !h.TryComando(1, out var ultimo)) return "sin comando remoto";
            if (Vector2.Distance(ultimo.Mover, quiere.Mover) > 0.02f || Mathf.Abs(Mathf.DeltaAngle(ultimo.Rumbo, quiere.Rumbo)) > 0.1f || Mathf.Abs(ultimo.Elevacion - quiere.Elevacion) > 0.02f)
                return $"comando deformado {ultimo.Mover} {ultimo.Rumbo} {ultimo.Elevacion}";
            if (pulsos < enviados - 1 || pulsos > enviados) return $"pulsos {pulsos} de {enviados}";
            Correr(red, s, SesionEnRed.SilencioParaBot + 0.5f);   // el cliente deja de mandar: en realidad repite el ultimo
            if (!h.EsRemoto(1)) return "con el cliente vivo no deberia volver el bot";
            for (float t = 0f; t < SesionEnRed.SilencioParaBot + 0.5f; t += DtDeRed) { red.Avanzar(DtDeRed); h.Paso(DtDeRed); }
            return h.EsRemoto(1) ? "el silencio no devolvio el bot" : null;
        }

        sealed class Cooperativo
        {
            public RedSimulada Red;
            public List<SesionEnRed> Sesiones;
            public JuegoEnRed Anfitrion;
            public readonly List<JuegoEnRed> Clientes = new List<JuegoEnRed>();
        }

        [Coherencia("COH-RED-04 cooperativo: anfitrion y 3 remotos terminan el capitulo 1 con latencia y perdida sin desincronizarse")]
        static string RedCooperativo() => ConCapitulo((juego, n) =>
        {
            var c = new Cooperativo { Red = new RedSimulada(21) { Latencia = 0.06f, Variacion = 0.02f, Perdida = 0.1f } };
            var sala = c.Sesiones = new List<SesionEnRed> { new SesionEnRed(c.Red.Crear()) };
            for (int i = 0; i < 3; i++) sala.Add(new SesionEnRed(c.Red.Unirse(sala[0].Codigo)));
            Correr(c.Red, sala, 2f);
            var h = sala[0];
            if (h.Personas != 4) return "no entraron los 4: " + h.Personas;
            Sesion.Abrir(h);
            GuardadoZombi.RutaDePrueba = "Temp/partida_zombi_red.json";
            var huellas = new HashSet<ulong>[sala.Count];
            var mandadas = new Dictionary<uint, ulong>();
            var avisos = new List<string>();
            var recibidos = new List<string>[3];
            var errores = new List<string>();
            uint numero = 0;
            n.AlAvisar += avisos.Add;
            c.Anfitrion = new JuegoEnRed(h, n);
            c.Anfitrion.AlMandar = d => mandadas[++numero] = EstadoDeRed.Huella(d);
            var pilotos = new BotZombi[3];
            for (int i = 0; i < 3; i++)
            {
                int k = i;
                var sesion = sala[i + 1];
                var cliente = new JuegoEnRed(sesion, null);
                recibidos[i] = new List<string>();
                cliente.AlAvisar = recibidos[i].Add;
                // Toda instantanea aceptada tiene que ser byte a byte la que armo el anfitrion, y releida dar lo mismo.
                sesion.AlRecibirEstado = (d, num) =>
                {
                    ulong huella = EstadoDeRed.Huella(EstadoDeRed.Leer(d).Escribir());
                    if (errores.Count < 3 && (!mandadas.TryGetValue(num, out var esperada) || esperada != huella)) errores.Add($"cliente {k}: instantanea {num} distinta");
                };
                c.Clientes.Add(cliente);
                pilotos[i] = new BotZombi(n, n.Supervivientes[sesion.JugadorLocal], 500 + i);
            }
            h.Empezar(1, 7);
            n.Automatico = true;
            n.Empezar();
            int tics = 0, conPersona = 0;
            const float dt = DtDeRed;
            while (n.Fase != FaseDelNivel.Completado && n.Tiempo < 900f && n.Derrotas < 4)
            {
                c.Red.Avanzar(dt);
                foreach (var s in sala) s.Paso(dt);
                for (int i = 0; i < 3; i++)
                {
                    var sesion = sala[i + 1];
                    // La "persona" del cliente: decide como un bot y su comando viaja por la red.
                    sesion.EnviarComando(sesion.JugadorLocal, pilotos[i].Comando(dt, false));
                    c.Clientes[i].Paso(dt);
                    if (h.EsRemoto(sesion.JugadorLocal)) conPersona++;
                }
                n.Paso(dt);
                c.Anfitrion.Paso(dt);
                tics++;
            }
            if (n.Fase != FaseDelNivel.Completado) return $"no termino: {n.Fase} tiempo {n.Tiempo:0}s derrotas {n.Derrotas} lider {(n.Lider() != null ? n.Lider().transform.position.ToString() : "-")}";
            float jugado = n.Tiempo;
            for (int k = 0; k < 90; k++)   // que la red se vacie
            {
                c.Red.Avanzar(dt);
                foreach (var s in sala) s.Paso(dt);
                foreach (var cl in c.Clientes) cl.Paso(dt);
                c.Anfitrion.Paso(dt);
            }
            if (errores.Count > 0) return string.Join("; ", errores);
            var verdad = n.Capturar().Escribir();
            ulong final = EstadoDeRed.Huella(verdad);
            for (int i = 0; i < 3; i++)
            {
                var r = c.Clientes[i].Replica;
                if (r == null || EstadoDeRed.Huella(r.Escribir()) != final) return "el cliente " + i + " termino desincronizado";
                if (r.Fase != (byte)FaseDelNivel.Completado || r.Fusibles != 7 || !r.Energia) return "replica sin el final: fase " + r.Fase;
                if (string.Join("|", recibidos[i]) != string.Join("|", avisos)) return $"avisos distintos: {recibidos[i].Count} contra {avisos.Count}";
            }
            float kbs = c.Red.BytesDelAnfitrion / 1024f / (tics * dt), sube = c.Red.BytesDeClientes / 1024f / (tics * dt) / 3f;
            float persona = conPersona / (3f * tics);
            Debug.Log($"[Red] cooperativo: {jugado:0}s, derrotas {n.Derrotas}, {mandadas.Count} instantaneas, anfitrion {kbs:0.0} KB/s, cada cliente {sube:0.0} KB/s, puestos con persona {persona:P0}, perdidos {c.Red.Perdidos}, ultima {verdad.Length} bytes");
            if (persona < 0.95f) return "los remotos casi no jugaron: " + persona;
            return kbs <= 100f ? null : "sube demasiado: " + kbs + " KB/s";
        });

        [Coherencia("COH-RED-05 un cliente con su propio nivel reproduce exactamente las fotos del anfitrion y no decide nada")]
        static string RedReplica()
        {
            var fotos = new List<byte[]>();
            string error = ConCapitulo((juego, n) =>
            {
                n.Automatico = true;
                n.Empezar();
                var fase = n.Fase;
                float proxima = 0f;
                while (n.Fase != FaseDelNivel.Completado && n.Tiempo < 900f && n.Derrotas < 3)
                {
                    n.Paso(0.05f);
                    proxima -= 0.05f;
                    if (proxima <= 0f || n.Fase != fase) { proxima = 6f; fase = n.Fase; fotos.Add(n.Capturar().Escribir()); }
                }
                return n.Fase == FaseDelNivel.Completado ? null : "la partida de origen no termino: " + n.Fase;
            });
            if (error != null) return error;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return ConCapitulo((juego, n) =>
            {
                var red = new RedSimulada(2);
                var s = ArmarSala(red, 1);
                Sesion.Abrir(s[1]);
                if (Sesion.TengoAutoridad) return "el cliente tiene autoridad";
                for (int i = 0; i < fotos.Count; i++)
                {
                    n.Replicar(EstadoDeRed.Leer(fotos[i]));
                    var copia = n.Capturar().Escribir();
                    if (EstadoDeRed.Huella(copia) != EstadoDeRed.Huella(fotos[i])) return $"foto {i} de {fotos.Count} distinta: {Diferencia(EstadoDeRed.Leer(fotos[i]), EstadoDeRed.Leer(copia))}";
                }
                int vida = n.Supervivientes[1].Salud.Current;
                n.Supervivientes[1].Salud.TakeDamage(10, -1);
                n.Paso(1f);
                if (n.Supervivientes[1].Salud.Current != vida || EstadoDeRed.Huella(n.Capturar().Escribir()) != EstadoDeRed.Huella(fotos[fotos.Count - 1])) return "el cliente simulo por su cuenta";
                Debug.Log($"[Red] replica: {fotos.Count} fotos identicas");
                return fotos.Count > 8 ? null : "muy pocas fotos: " + fotos.Count;
            });
        }

        static string Diferencia(EstadoDeRed a, EstadoDeRed b)
        {
            if (a.Fase != b.Fase || a.Puertas != b.Puertas || a.Fusibles != b.Fusibles) return "fase/puertas/fusibles";
            for (int i = 0; i < 4; i++)
                foreach (var f in typeof(EstadoDeRed.Persona).GetFields())
                    if (!Equals(f.GetValue(a.Personas[i]), f.GetValue(b.Personas[i]))) return $"persona {i} {f.Name}: {f.GetValue(a.Personas[i])} -> {f.GetValue(b.Personas[i])}";
            if (a.Infectados.Count != b.Infectados.Count) return $"infectados {a.Infectados.Count} -> {b.Infectados.Count}";
            for (int i = 0; i < a.Infectados.Count; i++)
                foreach (var f in typeof(EstadoDeRed.Bicho).GetFields())
                    if (!Equals(f.GetValue(a.Infectados[i]), f.GetValue(b.Infectados[i]))) return $"infectado {a.Infectados[i].Indice} tipo {a.Infectados[i].Tipo} {f.Name}: {f.GetValue(a.Infectados[i])} -> {f.GetValue(b.Infectados[i])}";
            return "nivel (contadores)";
        }

        [Coherencia("COH-RED-06 entrar a mitad de partida toma un bot; salir o cortarse lo devuelve; sin anfitrion se corta con aviso")]
        static string RedEntraYSale() => ConCapitulo((juego, n) =>
        {
            var red = new RedSimulada(9) { Perdida = 0.05f };
            var sala = ArmarSala(red, 0);
            var h = sala[0];
            Sesion.Abrir(h);
            h.Empezar(1, 7);
            var yo = n.Supervivientes[0];
            n.Automatico = false;
            n.Empezar();
            var anfitrion = new JuegoEnRed(h, n);
            void Jugar(float segundos, SesionEnRed cliente, Vector2 mover)
            {
                for (float t = 0f; t < segundos; t += DtDeRed)
                {
                    red.Avanzar(DtDeRed);
                    foreach (var s in sala) s.Paso(DtDeRed);
                    cliente?.EnviarComando(cliente.JugadorLocal, new ComandoDeJugador { Mover = mover, Rumbo = 90f });
                    h.EnviarComando(0, default);
                    n.Paso(DtDeRed); anfitrion.Paso(DtDeRed);
                }
            }
            Jugar(1f, null, default);
            var nuevo = new SesionEnRed(red.Unirse(h.Codigo)); sala.Add(nuevo);
            Jugar(1.5f, nuevo, default);
            if (nuevo.Estado != EstadoDeSala.Jugando || nuevo.Semilla != 7 || nuevo.JugadorLocal != 1) return $"entrada en partida: {nuevo.Estado} puesto {nuevo.JugadorLocal}";
            if (!h.EsRemoto(1) || nuevo.UltimoEstado == null) return "no tomo el puesto del bot";
            var s1 = n.Supervivientes[1];
            var antes = s1.transform.position;
            Jugar(1f, nuevo, new Vector2(0f, -1f));
            if (antes.x - s1.transform.position.x < 0.5f) return "su comando no lo mueve: " + (s1.transform.position - antes);
            nuevo.Cerrar(); sala.Remove(nuevo);
            Jugar(1f, null, default);
            if (h.EsRemoto(1) || h.Ocupado[1]) return "salir no devolvio el bot";
            var corta = new SesionEnRed(red.Unirse(h.Codigo)); sala.Add(corta);
            Jugar(1.5f, corta, default);
            sala.Remove(corta);   // se le "cae" la maquina: nadie lo mueve mas
            Jugar(SesionEnRed.SilencioParaBot + 0.5f, null, default);
            if (h.EsRemoto(1)) return "cortado y sin bot";
            Jugar(SesionEnRed.SilencioParaCortar, null, default);
            if (h.Ocupado[1]) return "el puesto del caido no se libero";
            var ultimo = new SesionEnRed(red.Unirse(h.Codigo)); sala.Add(ultimo);
            Jugar(1.5f, ultimo, default);
            sala.Remove(h);
            for (float t = 0f; t < SesionEnRed.SilencioParaCortar + 1f; t += DtDeRed) { red.Avanzar(DtDeRed); ultimo.Paso(DtDeRed); }
            if (ultimo.Estado != EstadoDeSala.Terminada) return "sin anfitrion el cliente sigue esperando";
            Sesion.Cerrar();
            return Sesion.EnRed || Infectado.Vivos.Count > 0 ? "quedaron estaticos tras la sesion" : null;
        });

        [Coherencia("COH-RED-07 listo para Photon: sala en el menu, adaptador apagado, sin App ID en el repo y con instrucciones")]
        static string RedPreparada()
        {
            const string red = "Assets/_Project/Scripts/Red/";
            var malos = new List<string>();
            if (!File.ReadAllText("Assets/_Project/Scripts/Zombis/Campana/MenuZombi.cs").Contains("MenuSalaZombi.Abrir(")) malos.Add("el menu no abre la sala");
            if (!File.ReadAllText(red + "Fusion/TransporteFusion.cs").StartsWith("#if SP_FUSION", StringComparison.Ordinal)) malos.Add("el adaptador no esta tras SP_FUSION");
            if (!File.Exists("Docs/ACTIVAR_PHOTON.md")) malos.Add("falta Docs/ACTIVAR_PHOTON.md");
            if (!File.ReadAllText(".gitignore").Contains("PhotonAppSettings")) malos.Add("PhotonAppSettings no esta ignorado");
            var ajustes = "Assets/Photon/Fusion/Resources/PhotonAppSettings.asset";
            if (!Directory.Exists("Assets/Photon") && File.Exists(ajustes)) malos.Add("hay ajustes de Photon sin SDK");
            if (!Salas.Servicio.EsSimulado && !Directory.Exists("Assets/Photon")) malos.Add("SP_FUSION sin SDK");
            return string.Join(", ", malos);
        }

        [Coherencia("COH-RED-08 la pantalla de sala crea, muestra el codigo, suma jugadores de prueba y avisa errores")]
        static string RedPantalla()
        {
            var lienzo = new GameObject("Lienzo", typeof(RectTransform), typeof(Canvas));
            var modelo = new GameObject("Modelo", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            modelo.transform.SetParent(lienzo.transform, false);
            var servicio = Salas.Servicio;
            try
            {
                Salas.Servicio = new RedSimulada(4) { Latencia = 0.05f };
                var m = MenuSalaZombi.Abrir(lienzo.transform, modelo.GetComponent<UnityEngine.UI.Button>());
                void Pasar() { for (int i = 0; i < 40; i++) m.Paso(DtDeRed); }
                m.Crear(); Pasar();
                var s = Sesion.Red;
                if (s == null || !s.EsAnfitrion) return "no creo la sala";
                for (int i = 0; i < 5; i++) { m.SumarPrueba(); Pasar(); }
                if (s.Personas != 4) return "jugadores de prueba: " + s.Personas;
                bool conCodigo = false;
                foreach (var t in m.GetComponentsInChildren<UnityEngine.UI.Text>()) conCodigo |= t.text.Contains(s.Codigo);
                if (!conCodigo) return "no muestra el codigo";
                m.Unirse("ZZZZZ"); Pasar();
                return Sesion.Red != null && Sesion.Red.Estado == EstadoDeSala.Terminada && Sesion.Red.Motivo.Contains("ZZZZZ") ? null : "no aviso el codigo malo";
            }
            finally { Sesion.Reiniciar(); Salas.Servicio = servicio; }
        }

        [Coherencia("COH-RED-09 el driver del juego arranca como cliente: maneja su puesto, recibe la foto y avisa sin simular")]
        static string RedDriverCliente() => ConCapitulo((juego, n) =>
        {
            var servicio = Salas.Servicio;
            var red = new RedSimulada(13);
            Salas.Servicio = red;
            try
            {
                var s = ArmarSala(red, 1);
                s[0].Empezar(1, 7);
                Correr(red, s, 1f);
                Sesion.Abrir(s[1]);
                juego.Armar(s[1].Semilla);
                if (juego.Red == null || juego.Yo != n.Supervivientes[1]) return "no tomo su puesto";
                if (Infectado.Vivos.Count != 0) return "el cliente poblo el nivel solo";
                var foto = n.Capturar();
                foto.Personas[1].Vida = 55;
                foto.Infectados.Add(new EstadoDeRed.Bicho { Indice = 3, Vida = 60, Pos = new EstadoDeRed.Punto(new Vector3(0f, 0f, 20f)) });
                s[0].EnviarEstado(foto.Escribir());
                for (int i = 0; i < 30; i++)
                {
                    red.Avanzar(DtDeRed); s[0].Paso(DtDeRed); s[1].Paso(DtDeRed);
                    juego.Avanzar(new ComandoDeJugador { Rumbo = 30f }, DtDeRed);
                }
                if (juego.Yo.Salud.Current != 55 || Infectado.Vivos.Count != 1) return $"no aplico la foto: vida {juego.Yo.Salud.Current}, infectados {Infectado.Vivos.Count}";
                return s[0].TryComando(1, out var c) && Mathf.Abs(c.Rumbo - 30f) < 0.1f ? null : "el anfitrion no recibio su comando";
            }
            finally
            {
                Salas.Servicio = servicio;
                if (juego.Hud != null) UnityEngine.Object.DestroyImmediate(juego.Hud.gameObject);
            }
        });
    }
}
