using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using SP.Efectos;
using SP.Presentation;
using SP.Red;
using SP.Zombis;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        static string ConCapitulo(System.Func<JuegoZombi, NivelZombi, string> prueba, int semilla = 7)
        {
            Sesion.Reiniciar();
            var juego = BuilderZombiNivel1.Armar();
            var nivel = juego.Nivel;
            bool completado = ModoZombi.CapituloCompletado(1);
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
                if (!completado) { PlayerPrefs.DeleteKey(ModoZombi.ClaveDeCapitulo(1)); PlayerPrefs.Save(); }
            }
        }

        static void Comandar(int jugador, ComandoDeJugador c, NivelZombi n, float segundos)
        {
            for (float t = 0f; t < segundos; t += 0.05f) { Sesion.Actual.EnviarComando(jugador, c); n.Paso(0.05f); }
        }

        [Coherencia("COH-ZOM-10 capitulo 1: la partida automatica lo termina de principio a fin")]
        static string ZombisPartida() => ConCapitulo((juego, n) =>
        {
            n.Automatico = true;
            n.Empezar();
            var fases = new List<string>();
            var fase = n.Fase;
            while (n.Fase != FaseDelNivel.Completado && n.Tiempo < 900f && n.Derrotas < 3)
            {
                n.Paso(0.05f);
                if (n.Fase != fase) { fase = n.Fase; fases.Add($"{fase}@{n.Tiempo:0}s"); }
            }
            string resumen = $"{string.Join(" ", fases)} | tiempo {n.Tiempo:0}s bajas {n.Bajas} reanimados {n.Reanimados} derrotas {n.Derrotas} tandas {n.Director.Tandas}";
            Debug.Log("[Zombis] partida automatica: " + resumen);
            if (n.Fase != FaseDelNivel.Completado) return "no termino: " + n.Fase + " | " + resumen + " | lider " + (n.Lider() != null ? n.Lider().transform.position.ToString() : "-");
            return n.Bajas >= 20 && n.Director.Tandas >= 4 ? null : "partida vacia: " + resumen;
        });

        [Coherencia("COH-ZOM-11 puzle de fusibles: mal puesto no da luz, segun el esquema si, con pista a los 3 minutos")]
        static string ZombisPuzle() => ConCapitulo((juego, n) =>
        {
            if (n.BajarPalanca()) return "la palanca funciono sin fusibles";
            n.Abrir(n.PuertaInicio, true);
            typeof(NivelZombi).GetMethod("Cambiar", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(n, new object[] { FaseDelNivel.Fusibles });
            for (int i = 0; i < 3; i++) n.TomarFusible(i);
            if (n.Fase != FaseDelNivel.Tablero) return "con 3 fusibles no paso al tablero";
            for (int i = 0; i < 3; i++) n.Rotar(i);
            if (n.TableroCorrecto() || n.BajarPalanca()) return "se resolvio sin mirar el esquema";
            foreach (var luz in n.LucesDeEnergia) if (luz.enabled) return "luz antes de resolver";
            if (n.HayPista) return "pista de entrada";
            n.Director.Activo = false;
            foreach (var s in n.Supervivientes) s.Salud.Invulnerable = true;
            Comandar(0, default, n, NivelZombi.SegundosDePista + 1f);
            if (!n.HayPista) return "sin pista a los 3 minutos";
            for (int k = 0; k < 3; k++)
                for (int v = 0; v < 4 && n.EnZocalo[k] >= 0; v++) n.Rotar(k);
            for (int k = 0; k < 3; k++)
                for (int v = 0; v < 6 && n.EnZocalo[k] != n.Solucion[k]; v++) n.Rotar(k);
            if (!n.TableroCorrecto() || !n.BajarPalanca() || n.Fase != FaseDelNivel.Alarma) return "bien puesto no da luz";
            foreach (var luz in n.LucesDeEnergia) if (!luz.enabled) return "no prendio las luces";
            return n.PuntoDeControlDeEnergia ? null : "sin punto de control";
        });

        [Coherencia("COH-ZOM-12 caida, reanimacion, muerte y vuelta al punto de control")]
        static string ZombisCaida() => ConCapitulo((juego, n) =>
        {
            var a = n.Supervivientes[0]; var b = n.Supervivientes[1];
            a.Salud.TakeDamage(500, -1);
            Comandar(0, default, n, 0.1f);
            if (a.Estado != EstadoDeSuperviviente.Caido) return "sin vida no quedo caido: " + a.Estado;
            b.Teletransportar(a.transform.position + Vector3.right * 1.2f);
            Comandar(0, default, n, 0.2f);   // los bots (1..3) se acercan y lo levantan solos
            for (int i = 0; i < 200 && !a.EnPie; i++) n.Paso(0.05f);
            if (!a.EnPie || n.Reanimados != 1) return "los bots no reanimaron";
            if (a.Salud.Current != SupervivienteZombi.VidaAlReanimar) return "vida al reanimar " + a.Salud.Current;
            // Antes media "a la tercera caida muere en el acto" (45 s de desangre, la mitad la segunda vez). Hoy rige la regla de todos los modos:
            // cada caida, sea la que sea, da 10 s de auxilio y despues muere.
            for (int caida = 2; caida <= 4; caida++)
            {
                a.Salud.TakeDamage(500, -1); a.Paso(0.05f);
                if (a.Estado != EstadoDeSuperviviente.Caido) return $"caida {caida}: {a.Estado}";
                for (int i = 0; i < 190; i++) a.Paso(0.05f);   // 9,5 s
                if (a.Estado != EstadoDeSuperviviente.Caido) return $"caida {caida}: a los 9,5 s ya no se lo puede levantar";
                if (caida < 4) { a.Reanimar(99f); a.Paso(0.05f); if (!a.EnPie) return $"caida {caida}: no se levanta a los 9,5 s"; }
            }
            for (int i = 0; i < 14; i++) a.Paso(0.05f);   // 10,2 s
            if (a.Estado != EstadoDeSuperviviente.Muerto) return "a los 10 s sin auxilio no murio: " + a.Estado;
            if (a.Reanimar(99f)) return "muerto y lo reanimaron";
            foreach (var s in n.Supervivientes) { if (s.Vivo) { s.Salud.TakeDamage(500, -1); } }
            Comandar(0, default, n, 0.1f);
            if (n.Fase != FaseDelNivel.Derrota) return "todos caidos y no es derrota: " + n.Fase;
            Comandar(0, default, n, NivelZombi.SegundosDeDerrota + 0.2f);
            foreach (var s in n.Supervivientes) if (!s.EnPie) return "el punto de control no repuso a " + s.Nombre;
            return n.Fase == FaseDelNivel.Refugio && !n.PuertaInicio.Abierta && n.Derrotas == 1 ? null : "reinicio mal: " + n.Fase;
        });

        [Coherencia("COH-ZOM-13 Anzuelo agarra y se lo puede liberar; el Campanero avisa y llama la horda")]
        static string ZombisEspeciales() => ConCapitulo((juego, n) =>
        {
            var yo = n.Supervivientes[0];
            n.Abrir(n.PuertaInicio, true);
            for (int i = 0; i < 4; i++) n.Supervivientes[i].Teletransportar(new Vector3(-1.5f + i, 1.05f, 30f));
            Physics.SyncTransforms();
            var objetivos = new List<SupervivienteZombi> { yo };
            var a = n.CrearAnzuelo(new Vector3(0f, 0f, 40f));
            for (int i = 0; i < 60 && a.Presa == null; i++) { a.Paso(0.05f, objetivos); Physics.SyncTransforms(); }
            if (a.Presa != yo || yo.AgarradoPor != a) return "no agarro";
            float z = yo.transform.position.z;
            for (int i = 0; i < 40; i++) { a.Paso(0.05f, objetivos); Physics.SyncTransforms(); }
            if (yo.transform.position.z < z + 1f) return "no arrastro: " + (yo.transform.position.z - z);
            a.Salud.TakeDamage(InfectadoAnzuelo.DanoParaSoltar + 4, SupervivienteZombi.PrimerId + 1);
            a.Paso(0.05f, objetivos);
            if (yo.AgarradoPor != null || a.Presa != null) return "no solto al recibir dano";

            var c = n.CrearCampanero(new Vector3(2f, 0f, 38f));
            int tandas = n.Director.Tandas;
            c.Paso(0.05f, objetivos);
            if (c.TomandoAire <= 0f || c.Gritos != 0) return "grito sin aviso previo";
            for (int i = 0; i < 80 && c.Gritos == 0; i++) c.Paso(0.05f, objetivos);
            return c.Gritos == 1 && n.Director.Tandas == tandas + 1 ? null : $"gritos {c.Gritos}, tandas {n.Director.Tandas - tandas}";
        });

        [Coherencia("COH-ZOM-14 el Director sube, hace pico, baja y relaja, y no aparece nada a la vista")]
        static string ZombisDirector() => ConCapitulo((juego, n) =>
        {
            var d = n.Director;
            d.Activo = true;
            var vistos = new List<RitmoDelDirector> { d.Ritmo };
            for (int i = 0; i < 1600; i++)
            {
                if (d.Ritmo == RitmoDelDirector.Subida && i % 20 == 0) n.Supervivientes[0].Salud.TakeDamage(12, -1);
                if (n.Supervivientes[0].Salud.Current < 30) n.Supervivientes[0].Salud.Heal(100);
                d.Paso(0.1f);
                if (vistos[vistos.Count - 1] != d.Ritmo) vistos.Add(d.Ritmo);
            }
            string recorrido = string.Join(">", vistos);
            if (!recorrido.Contains("Relajacion>Subida>Pico>Descenso>Relajacion")) return "ciclo: " + recorrido;
            Physics.SyncTransforms();
            for (int i = 0; i < 30; i++)
            {
                if (!d.ElegirAparicion(true, out var p)) continue;
                if (n.EnElRefugio(p)) return "aparicion en el refugio";
                foreach (var s in n.Supervivientes)
                    if (Vector3.Distance(s.transform.position, p) < DirectorZombi.DistanciaMinima) return "aparicion encima de " + s.Nombre;
            }
            return n.Horda.EnUso.Count <= HordaZombi.Tope ? null : "paso el tope";
        });

        [Coherencia("COH-ZOM-15 las escenas zombi no heredan clima ni luz de la campana (no llueve)")]
        static string ZombisSinLluvia()
        {
            var malos = new List<string>();
            foreach (var e in new[] { "SC_ZombiPrototipo", ModoZombi.EscenaDelCapitulo1 })
            {
                if (DirectorDeEfectos.DebeExistir(e, new string[0])) malos.Add(e + ": efectos de campo (lluvia)");
                if (AmbienteDeBioma.CamaDe(e, BiomaDeCampo.Bosque) != null) malos.Add(e + ": sonido de lluvia");
                if (LuzLegible.EsDeJuego(e)) malos.Add(e + ": luz de la campana");
            }
            if (!DirectorDeEfectos.DebeExistir("SC_Nivel3", new string[0])) malos.Add("la campana perdio sus efectos");
            return string.Join(", ", malos);
        }

        [Coherencia("COH-ZOM-16 el capitulo 1 esta en la build y se entra desde el menu")]
        static string ZombisMenu()
        {
            if (!File.Exists(BuilderZombiNivel1.Ruta)) return "falta la escena";
            if (Path.GetFileNameWithoutExtension(BuilderZombiNivel1.Ruta) != ModoZombi.EscenaDelCapitulo1) return "nombre de escena";
            bool esta = false;
            foreach (var e in EditorBuildSettings.scenes) esta |= e.enabled && e.path == BuilderZombiNivel1.Ruta;
            if (!esta) return "no esta en la lista de la build";
            var fuente = File.ReadAllText("Assets/_Project/Scripts/Presentation/MainMenuController.cs");
            return fuente.Contains("PrepararModoZombi(canvasRoot, playBtn)") ? null : "el menu no tiene el boton";
        }

        [Coherencia("COH-ZOM-17 historia: intro y final con textos, camara y voz opcional")]
        static string ZombisHistoria()
        {
            foreach (var guion in new[] { HistoriaSalNegra.Intro, HistoriaSalNegra.Final })
            {
                float total = 0f;
                foreach (var t in guion)
                {
                    total += t.Segundos;
                    if (string.IsNullOrEmpty(t.Texto) || string.IsNullOrEmpty(t.Voz) || t.Desde == t.MiraA) return "toma incompleta " + t.Voz;
                }
                if (total < 20f || total > 60f) return "duracion " + total;
            }
            return null;
        }
    }
}
