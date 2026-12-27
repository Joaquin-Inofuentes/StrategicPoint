using System.Collections;
using UnityEngine;
using SP.Core;
using SP.Combat;

namespace SP.Grabacion
{
    public sealed partial class Piloto
    {
        IEnumerator Zombi()
        {
            SP.Zombis.JuegoZombi j = null;
            yield return Aparecer<SP.Zombis.JuegoZombi>(x => j = x);
            if (j == null) yield break;
            while (j.Nivel == null || !j.Nivel.Preparado) yield return null;
            j.Nivel.Automatico = true;
            var fase = j.Nivel.Fase;
            g.Anotar("PILOTO", "bots manejan los cuatro supervivientes; fase " + fase);
            while (j.Nivel.Fase != SP.Zombis.FaseDelNivel.Completado)
            {
                if (j.Nivel.Fase != fase) { fase = j.Nivel.Fase; g.Anotar("FASE", $"{fase} (bajas {j.Nivel.Bajas}, derrotas {j.Nivel.Derrotas})"); }
                yield return null;
            }
            g.Terminar(true, $"capitulo completado, bajas {j.Nivel.Bajas}, derrotas {j.Nivel.Derrotas}", 20f);
        }

        IEnumerator Olas()
        {
            SP.Zombis.Olas.JuegoDeOlas j = null;
            yield return Aparecer<SP.Zombis.Olas.JuegoDeOlas>(x => j = x);
            if (j == null) yield break;
            while (j.Arena == null || !j.Arena.Preparado) yield return null;
            j.Arena.Automatico = true;
            var estado = j.Arena.Estado;
            while (!j.Terminado)
            {
                if (j.Arena.Estado != estado) { estado = j.Arena.Estado; g.Anotar("FASE", $"{estado} ola {j.Arena.Ola} (bajas {j.Arena.Bajas})"); }
                if (j.Arena.Superadas >= 10) break;
                yield return null;
            }
            g.Terminar(j.Arena.Superadas >= 3, $"olas superadas {j.Arena.Superadas}, bajas {j.Arena.Bajas}");
        }

        IEnumerator Moba()
        {
            SP.Moba.JuegoMoba j = null;
            yield return Aparecer<SP.Moba.JuegoMoba>(x => j = x);
            if (j == null) yield break;
            yield return Esperar(4f);   // pantalla de seleccion
            j.Empezar(11);
            j.Yo.Bot.Activo = true;
            float informe = 0f;
            while (!j.Sim.Ganador.HasValue)
            {
                if (j.Sim.Tiempo >= informe)
                {
                    informe += 60f;
                    g.Anotar("MOBA", $"t={j.Sim.Tiempo:0}s bajas {j.Sim.Bajas[0]}-{j.Sim.Bajas[1]} torres {j.Sim.TorresDerribadas[0]}-{j.Sim.TorresDerribadas[1]}");
                }
                yield return null;
            }
            g.Terminar(true, $"gana {SP.Moba.DatosMoba.NombresDeBando[(int)j.Sim.Ganador.Value]} en {j.Sim.Tiempo:0}s");
        }

        IEnumerator Rts()
        {
            SP.Rts.RtsDirector d = null;
            yield return Aparecer<SP.Rts.RtsDirector>(x => d = x);
            if (d == null) yield break;
            SP.Rts.RtsControles c = null;
            yield return Aparecer<SP.Rts.RtsControles>(x => c = x);
            if (c == null) yield break;
            c.LeerEntrada = false;
            d.Comandantes.Add(new SP.Rts.RtsIA(d, TeamId.Player, 2));
            d.RevelarTodo = true;
            float informe = 0f, proximoCorte = 0f;
            int turno = -1;
            var foco = d.Mapa.Bases[0] * 0.85f;
            float distancia = 40f;
            while (!d.Terminada)
            {
                // Realizador: si hay combate va ahi; si no, recorre base propia, centro y base rival.
                if (d.Tiempo >= proximoCorte)
                {
                    proximoCorte = d.Tiempo + 20f; turno++;
                    foco = turno % 3 == 0 ? d.Mapa.Bases[0] * 0.8f : turno % 3 == 1 ? Vector3.zero : d.Mapa.Bases[1] * 0.8f;
                    distancia = turno % 3 == 1 ? 75f : 48f;
                    foreach (var u in d.Unidades)
                    {
                        if (!u.Viva) continue;
                        bool cerca = false;
                        foreach (var o in d.Unidades) if (o.Viva && o.Bando != u.Bando && (o.Posicion - u.Posicion).sqrMagnitude < 256f) { cerca = true; break; }
                        if (cerca) { foco = u.Posicion; distancia = 36f; break; }
                    }
                }
                c.Foco = Vector3.Lerp(c.Foco, foco, 2f / Time.captureFramerate);
                c.Distancia = Mathf.Lerp(c.Distancia, distancia, 2f / Time.captureFramerate);
                if (d.Tiempo >= informe)
                {
                    informe += 60f;
                    int a = 0, b = 0;
                    foreach (var u in d.Unidades) if (u.Viva) { if (u.Bando == TeamId.Player) a++; else b++; }
                    g.Anotar("RTS", $"t={d.Tiempo:0}s unidades {a}-{b}");
                }
                yield return null;
            }
            g.Terminar(true, $"gana {d.Ganador} en {d.Tiempo:0}s: {d.MotivoDeFin}");
        }

        IEnumerator Secuencia()
        {
            SP.Secuencias.Secuencia s = null;
            yield return Aparecer<SP.Secuencias.Secuencia>(x => s = x);
            if (s == null) yield break;
            while (s.Hud == null) yield return null;
            s.Automatico = true;   // apaga su lectura de teclado; el paso lo da este piloto
            var fase = s.Fase;
            while (s.Fase != SP.Secuencias.FaseDeSecuencia.Completada && s.Caidas < 5)
            {
                var c = new SP.Secuencias.Control();
                if (s.Fase != SP.Secuencias.FaseDeSecuencia.Intro && s.Fase != SP.Secuencias.FaseDeSecuencia.Final) s.Pilotar(ref c);
                s.Paso(c, Mathf.Min(Time.deltaTime, 0.1f));
                if (s.Fase != fase) { fase = s.Fase; g.Anotar("FASE", $"{fase} (avance {s.Avance:0}/{s.Meta:0}, caidas {s.Caidas}, vida {s.Vida:0})"); }
                yield return null;
            }
            g.Terminar(s.Fase == SP.Secuencias.FaseDeSecuencia.Completada, $"{s.Id} avance {s.Avance:0}/{s.Meta:0} caidas {s.Caidas}");
        }

        IEnumerator Ambiente()
        {
            SP.Ambiente.NivelAmbiente n = null;
            yield return Aparecer<SP.Ambiente.NivelAmbiente>(x => n = x);
            if (n == null) yield break;
            n.Automatico = true;
            var bot = new SP.Ambiente.BotAmbiente(n);
            string objetivo = "";
            const float Dt = 1f / 30f;   // el mismo paso que usa la partida automatica del modulo
            float pendiente = 0f;
            while (n.Estado == SP.Ambiente.EstadoAmbiente.Jugando)
            {
                for (pendiente += Time.deltaTime; pendiente >= Dt && n.Estado == SP.Ambiente.EstadoAmbiente.Jugando; pendiente -= Dt)
                    n.Paso(bot.Mandar(Dt), Dt);
                var t = n.TextoDelObjetivo();
                if (Sin(t) != objetivo) { objetivo = Sin(t); g.Anotar("OBJETIVO", t); }
                yield return null;
            }
            g.Terminar(n.Estado == SP.Ambiente.EstadoAmbiente.Ganado, $"{n.Estado} en {n.Tiempo:0}s, bajas {n.Bajas}, vida {n.Jugador.Salud.Current}");
        }

        // El objetivo sin numeros, para anotarlo solo cuando cambia de verdad (no cada segundo de un reloj).
        static string Sin(string t) => System.Text.RegularExpressions.Regex.Replace(t ?? "", @"\d+", "#");

        IEnumerator Desfile()
        {
            int familias = SP.Bestiario.PantallaDeBestiario.Familias.Length;
            yield return Esperar(familias * SP.Bestiario.DesfileDeBestiario.SegundosPorFila);
            g.Terminar(true, $"{familias} familias recorridas", 1f);
        }

        // La historia no se muestra sola con "-bot": se abren las escenas de cada capitulo y se avanzan linea por linea.
        IEnumerator Historia()
        {
            yield return Esperar(1f);
            int n = 0;
            foreach (var cap in SP.Historia.GuionDeCampana.Capitulos)
                foreach (var momento in new[] { SP.Historia.Momento.Antes, SP.Historia.Momento.Despues })
                {
                    var e = SP.Historia.EscenaDeHistoria.Abrir(cap, momento);
                    if (e == null) continue;
                    g.Anotar("HISTORIA", $"capitulo {cap.Numero} {momento}: {e.Total} lineas");
                    while (e != null && !e.Cerrada)
                    {
                        var linea = e.LineaActual;
                        yield return Esperar(1.6f + linea.Texto.Length / 40f);
                        if (e == null || e.Cerrada) break;
                        e.Tick(0.5f, true, false);
                        yield return null;
                    }
                    n++;
                    yield return Esperar(0.5f);
                }
            g.Terminar(n > 0, $"{n} escenas", 2f);
        }

        IEnumerator Tutorial()
        {
            float limite = Reloj + 30f;
            while (SP.Tutorial.TutorialManager.Instance == null && Reloj < limite) yield return null;
            if (SP.Tutorial.TutorialManager.Instance == null) { g.Terminar(false, "no arranco el tutorial", 1f); yield break; }
            yield return Esperar(4f);
            var p = SP.Tutorial.TutorialAutoPlayer.Lanzar(0, true, false);
            while (!p.Cerrada) yield return null;
            g.Terminar(p.PasosFallidos == 0, $"pasos ok {p.PasosOk}, con reintento {p.PasosConReintento}, saltados {p.PasosSaltados}, fallidos {p.PasosFallidos}");
        }

        IEnumerator Dominio()
        {
            SP.Dominio.DominioDirector d = null;
            yield return Aparecer<SP.Dominio.DominioDirector>(x => d = x);
            if (d == null) yield break;
            bool fin = false;
            d.PartidaTerminada += (ganador, motivo) => { fin = true; g.Terminar(true, $"gana {ganador} por {motivo}"); };
            var vista = StartCoroutine(AlternarVista());
            while (!fin) yield return null;
            StopCoroutine(vista);
        }

        // El piloto del modo no mueve al soldado del jugador: para que se vea la batalla se alterna con la vista tactica ([Tab]).
        IEnumerator AlternarVista()
        {
            var entrada = SP.Tutorial.EntradaVirtual.Asegurar(gameObject);
            yield return Esperar(8f);
            bool arriba = false;
            while (true)
            {
                entrada.Apretar(UnityEngine.InputSystem.Key.Tab); yield return null; yield return null;
                entrada.Soltar(UnityEngine.InputSystem.Key.Tab);
                arriba = !arriba;
                yield return Esperar(arriba ? 18f : 12f);
            }
        }

        IEnumerator Bandera()
        {
            SP.Estandarte.BanderaDirector d = null;
            yield return Aparecer<SP.Estandarte.BanderaDirector>(x => d = x);
            if (d == null) yield break;
            var vista = StartCoroutine(AlternarVista());
            float informe = 0f;
            while (d.Partida == null || d.Partida.Fase != SP.Estandarte.FaseDeBandera.Terminada)
            {
                var p = d.Partida;
                if (p != null && Time.timeSinceLevelLoad >= informe)
                {
                    informe += 30f;
                    g.Anotar("BANDERA", $"ronda {p.Ronda} rondas {p.Rondas(TeamId.Player)}-{p.Rondas(TeamId.Enemy)} capturas {p.CapturasTotales(TeamId.Player)}-{p.CapturasTotales(TeamId.Enemy)}");
                }
                yield return null;
            }
            StopCoroutine(vista);
            g.Terminar(true, $"gana {d.Partida.Ganador}");
        }
    }
}
