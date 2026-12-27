using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SP.Red;
using SP.Zombis;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Arma un capitulo sin tocar la partida guardada ni el progreso reales.
        static T EnCapitulo<T>(int capitulo, System.Func<JuegoZombi, NivelZombi, T> prueba, int semilla = 7)
        {
            Sesion.Reiniciar();
            var progreso = new bool[ModoZombi.CantidadDeCapitulos];
            for (int i = 0; i < progreso.Length; i++) progreso[i] = ModoZombi.CapituloCompletado(i + 1);
            GuardadoZombi.RutaDePrueba = Path.Combine("Temp", "partida_zombi_prueba.json");
            File.Delete(GuardadoZombi.RutaDePrueba);
            // Lo que arma la prueba se borra al terminar (COH-ZOM-40 arma varios capitulos seguidos).
            var escena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var previos = new HashSet<GameObject>(escena.GetRootGameObjects());
            var juego = BuilderZombiCampana.Armar(capitulo);
            var nivel = juego.Nivel;
            try
            {
                nivel.Preparar(semilla);
                return prueba(juego, nivel);
            }
            finally
            {
                nivel.Desarmar();
                Infectado.Vivos.Clear();
                Sesion.Reiniciar();
                File.Delete(GuardadoZombi.RutaDePrueba);
                GuardadoZombi.RutaDePrueba = null; GuardadoZombi.Continuando = false;
                for (int i = 0; i < progreso.Length; i++)
                    if (!progreso[i]) PlayerPrefs.DeleteKey(ModoZombi.ClaveDeCapitulo(i + 1));
                PlayerPrefs.Save();
                foreach (var go in escena.GetRootGameObjects()) if (!previos.Contains(go)) Object.DestroyImmediate(go);
            }
        }

        static (bool termino, string resumen, int caidas) PartidaSola(int capitulo, int semilla) => EnCapitulo(capitulo, (juego, n) =>
        {
            n.Automatico = true;
            n.Empezar();
            var fases = new List<string>();
            var fase = n.Fase;
            while (n.Fase != FaseDelNivel.Completado && n.Tiempo < 900f && n.Derrotas < 4)
            {
                n.Paso(0.05f);
                if (n.Fase != fase) { fase = n.Fase; fases.Add($"{fase}@{n.Tiempo:0}s"); }
            }
            string resumen = $"cap {capitulo} semilla {semilla}: {string.Join(" ", fases)} | tiempo {n.Tiempo:0}s bajas {n.Bajas} caidas {n.Caidas} reanimados {n.Reanimados} derrotas {n.Derrotas}"
                + $" lider {(n.Lider() != null ? n.Lider().transform.position.ToString("0.0") : "-")}";
            if (n.Fase != FaseDelNivel.Completado)   // donde se trabo: objetivo y lo que hace cada uno
                resumen += " | " + n.TextoDelObjetivo() + " | " + string.Join(" ", n.Supervivientes.Select(s => $"{s.Nombre} {s.Estado} {s.Salud.Current} {s.transform.position:0.0}{(s.Cargando ? " carga" : "")}"));
            Debug.Log("[Zombis] partida automatica: " + resumen);
            return (n.Fase == FaseDelNivel.Completado, resumen, n.Caidas);
        }, semilla);

        [Coherencia("COH-ZOM-40 capitulos 2 y 3: la partida automatica los termina y el equipo no sale siempre ileso")]
        static string ZombisCampanaEntera()
        {
            var malos = new List<string>();
            int caidas = 0;
            for (int c = 1; c <= ModoZombi.CantidadDeCapitulos; c++)
                foreach (var semilla in new[] { 1, 2, 7, 11 })   // 2 trababa el capitulo 6
                {
                    var r = PartidaSola(c, semilla);
                    caidas += r.caidas;
                    if (!r.termino) malos.Add("no termino " + r.resumen);
                }
            if (caidas < 3) malos.Add("equilibrio: solo " + caidas + " caidas en 28 partidas");
            return string.Join(" | ", malos);
        }

        static void Poner(SupervivienteZombi s, PasoDeBot p) => s.Teletransportar(new Vector3(p.Destino.x, s.transform.position.y, p.Destino.z));

        [Coherencia("COH-ZOM-41 dos a la vez: con 1 persona un bot toma la otra llave; con 4, dos personas; uno solo no alcanza")]
        static string ZombisDosALaVez() => EnCapitulo(2, (juego, n) =>
        {
            var c = (NivelCordon)n;
            n.ForzarPuzle(); n.ForzarPuzle();
            if (c.Actual == null || c.Actual.Puzle != c.Garita) return "no llego a las garitas: etapa " + c.EtapaActual;
            var yo = n.Supervivientes[0];
            c.Director.Activo = false; c.Horda.RetirarTodos();
            foreach (var s in n.Supervivientes) s.Salud.Invulnerable = true;
            c.Garita.ParaElLider(yo, out var paso);
            Poner(yo, paso);
            var sostener = new ComandoDeJugador { Usar = true };
            // uno solo (sin nadie mas en pie) no alcanza
            for (float t = 0f; t < 4f; t += 0.05f) { Sesion.Actual.EnviarComando(0, sostener); c.Garita.Paso(new[] { yo }, 0.05f); }
            if (c.Garita.Resuelto) return "se resolvio con un solo puesto";
            // una persona: el bot va al otro puesto
            for (float t = 0f; t < 60f && !c.Garita.Resuelto; t += 0.05f) { Sesion.Actual.EnviarComando(0, sostener); n.Paso(0.05f); }
            if (!c.Garita.Resuelto) return "con 1 persona el bot no llego al otro puesto";
            // cuatro personas: dos sostienen
            c.Garita.Reiniciar();
            var otro = n.Supervivientes[1];
            otro.Teletransportar(new Vector3(c.Garitas[1].position.x, 1.05f, c.Garitas[1].position.z - 0.9f));
            yo.Teletransportar(new Vector3(c.Garitas[0].position.x, 1.05f, c.Garitas[0].position.z - 0.9f));
            var equipo = n.Supervivientes.ToArray();
            for (float t = 0f; t < 3f; t += 0.05f)
            {
                for (int i = 0; i < 4; i++) Sesion.Actual.EnviarComando(i, i < 2 ? sostener : default);
                c.Garita.Paso(equipo, 0.05f);
            }
            return c.Garita.Resuelto ? null : "con 4 personas no se resolvio";
        });

        [Coherencia("COH-ZOM-42 kit de puzles: codigo, valvulas, zona y recoger se resuelven a mano y avanzan el capitulo")]
        static string ZombisKit()
        {
            var cordon = EnCapitulo(2, (juego, n) =>
            {
                var c = (NivelCordon)n;
                n.Abrir(n.PuertaInicio, true); n.ForzarPuzle();   // abre y salta el codigo
                c.Codigo.Reiniciar();
                if (c.Codigo.Anotado.Contains(c.Codigo.Solucion[0].ToString())) return "la clave viene anotada";
                for (int k = 0; k < 3; k++) { c.Codigo.Leer(k); for (int v = 0; v < c.Codigo.Solucion[k]; v++) c.Codigo.Girar(k); }
                if (!c.Codigo.Resuelto) return "el codigo bien puesto no abre";
                if (c.Armero.Resuelto) return "llaves antes de juntarlas";
                c.Armero.Tomar(0); c.Armero.Tomar(1);
                if (!c.Armero.Resuelto) return "con las dos llaves no paso";
                var yo = n.Supervivientes[0];
                yo.Teletransportar(new Vector3(0f, 1.05f, 20f));
                c.Defensa.Paso(new[] { yo }, 100f);
                if (c.Defensa.Resuelto) return "el porton sube sin defensores";
                yo.Teletransportar(c.ZonaDelPorton.position + Vector3.up);
                c.Defensa.Paso(new[] { yo }, NivelCordon.SegundosDelPorton + 1f);
                return c.Defensa.Resuelto ? "" : "el porton no subio defendido";
            });
            var archivo = EnCapitulo(3, (juego, n) =>
            {
                var a = (NivelArchivo)n;
                if (a.Plano.text.IndexOf(PuzleValvulas.Posiciones[a.Valvuleo.Solucion[0]]) < 0) return "el plano no dice la valvula";
                if (a.Valvuleo.Bomba.Bajar()) return "la bomba arranco sin orientar";
                for (int k = 0; k < 3; k++) for (int v = 0; v < 4 && a.Valvuleo.Puesta[k] != a.Valvuleo.Solucion[k]; v++) a.Valvuleo.Girar(k);
                return a.Valvuleo.Bomba.Bajar() && a.Valvuleo.Resuelto ? "" : "las valvulas bien puestas no vacian";
            });
            return cordon + archivo;
        }

        [Coherencia("COH-ZOM-43 guardado por refugio: continuar carga el capitulo y el inventario; la vuelta al control respeta la etapa")]
        static string ZombisGuardado()
        {
            var r = EnCapitulo(2, (juego, n) =>
            {
                GuardadoZombi.AlEmpezar(n);
                if (GuardadoZombi.Leer()?.capitulo != 2) return "no guardo al entrar";
                n.ForzarPuzle();
                foreach (var s in n.Supervivientes) s.Salud.TakeDamage(500, -1);
                for (float t = 0f; t < NivelZombi.SegundosDeDerrota + 0.3f; t += 0.05f) n.Paso(0.05f);
                var p = (NivelDePuzles)n;
                if (p.EtapaActual != 1 || n.Fase != FaseDelNivel.Tablero) return "volvio a la etapa " + p.EtapaActual + " " + n.Fase;
                for (int i = 0; i < p.Etapas.Count; i++) n.ForzarPuzle();
                if (n.Fase != FaseDelNivel.Refugiarse || !n.PuertaRefugio.Abierta) return "forzando todo no abrio el refugio: " + n.Fase;
                n.Supervivientes[2].Restaurar(false, 150);
                typeof(NivelZombi).GetMethod("TerminarCapitulo", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(n, null);
                var g = GuardadoZombi.Leer();
                if (g == null || g.capitulo != 3 || g.reserva[2] != 150 || g.botiquin[2]) return "fin mal guardado";
                n.Supervivientes[2].Restaurar(true, 240);
                return "";
            });
            if (!string.IsNullOrEmpty(r)) return r;
            return EnCapitulo(3, (juego, n) =>
            {
                File.WriteAllText(GuardadoZombi.Ruta, JsonUtility.ToJson(new GuardadoZombi.Partida { capitulo = 3, botiquin = new[] { true, true, false, true }, reserva = new[] { 240, 200, 150, 240 } }));
                GuardadoZombi.Continuando = true;
                GuardadoZombi.AlEmpezar(n);
                return n.Supervivientes[2].Botiquines == 0 && n.Supervivientes[2].Reserva == 150 && n.Supervivientes[1].Reserva == 200 ? null : "continuar no restauro el inventario";
            });
        }

        [Coherencia("COH-ZOM-44 Zancudo salta, inmoviliza y se lo saca de un empujon; el Odre revienta, ciega y llama a la horda")]
        static string ZombisNuevos() => EnCapitulo(1, (juego, n) =>
        {
            var yo = n.Supervivientes[0];
            n.Abrir(n.PuertaInicio, true);
            for (int i = 0; i < 4; i++) n.Supervivientes[i].Teletransportar(new Vector3(-1.5f + i * 0.9f, 1.05f, 30f - (i > 0 ? 8f : 0f)));
            Physics.SyncTransforms();
            var objetivos = new List<SupervivienteZombi> { yo };
            var z = n.CrearZancudo(new Vector3(yo.transform.position.x, 0f, 39f));
            float altura = 0f;
            for (int i = 0; i < 200 && z.Presa == null; i++) { z.Paso(0.05f, objetivos); altura = Mathf.Max(altura, z.transform.position.y); Physics.SyncTransforms(); }
            if (z.Presa != yo || yo.AgarradoPor != z) return "no inmovilizo";
            if (altura < 1.5f) return "no salto: " + altura;
            int vida = yo.Salud.Current;
            for (int i = 0; i < 30; i++) z.Paso(0.05f, objetivos);
            if (yo.Salud.Current >= vida) return "clavado y no lastima";
            z.Empujar(yo.transform.position);
            if (yo.AgarradoPor != null) return "el empujon no lo saco";

            var o = n.CrearOdre(yo.transform.position + new Vector3(1.5f, -1.05f, 0f));
            int tandas = n.Director.Tandas;
            for (int i = 0; i < 60 && !o.Reventado; i++) o.Paso(0.05f, objetivos);
            if (!o.Reventado) return "no revento al llegar encima";
            if (n.Cegado(0) <= 0f) return "no cego";
            if (n.Cegado(1) > 0f) return "cego a uno lejano";
            return n.Director.Tandas == tandas + 1 ? null : "no llamo a la horda";
        });

        [Coherencia("COH-ZOM-45 capitulos 2 y 3 en la build, seleccion y desbloqueo desde el menu, historia completa")]
        static string ZombisMenuDeCapitulos()
        {
            for (int c = 1; c <= ModoZombi.CantidadDeCapitulos; c++)
            {
                string ruta = BuilderZombiCampana.Ruta(c);
                if (!File.Exists(ruta)) return "falta " + ruta;
                if (!EditorBuildSettings.scenes.Any(e => e.enabled && e.path == ruta)) return "no esta en la build " + ruta;
                if (MenuZombi.Titulos.Length < c) return "sin titulo " + c;
            }
            foreach (var guion in new[] { HistoriaDeCampana.IntroDelCordon, HistoriaDeCampana.FinalDelCordon, HistoriaDeCampana.IntroDelArchivo, HistoriaDeCampana.FinalDelArchivo })
            {
                float total = 0f;
                foreach (var t in guion)
                {
                    total += t.Segundos;
                    if (string.IsNullOrEmpty(t.Texto) || string.IsNullOrEmpty(t.Voz) || t.Desde == t.MiraA) return "toma incompleta " + t.Voz;
                }
                if (total < 20f || total > 60f) return "duracion " + total;
            }
            if (!MenuZombi.Desbloqueado(1)) return "el capitulo 1 esta bloqueado";
            var fuente = File.ReadAllText("Assets/_Project/Scripts/Presentation/MainMenuController.cs");
            return fuente.Contains("MenuZombi.Abrir(") ? null : "el menu no abre la seleccion";
        }
    }
}
