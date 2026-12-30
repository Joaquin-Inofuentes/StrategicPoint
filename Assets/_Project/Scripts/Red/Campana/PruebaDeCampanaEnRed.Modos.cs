using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Combat;
using SP.Core;
using SP.Moba;
using SP.Rts;
using TipoDeUnidad = SP.Rts.TipoDeUnidad;

namespace SP.Red
{
    // Tercera parte: los modos sin soldado propio. RTS: el azul del anfitrion lo juega la IA y el invitado manda obreros, entrena y construye.
    // MOBA: dos personas con comandos al azar; se mira que la suma de control sea la misma en las dos maquinas (-redapuro 10: partida entera).
    public sealed partial class PruebaDeCampanaEnRed
    {
        static bool SinSoldado => ModoEnRed.Actual != null && !ModoEnRed.Actual.ConSoldado;

        IEnumerator GuionSinSoldado()
        {
            muestreando = true;
            if (RtsDirector.Activo != null) { if (anfitrion) yield return RtsAnfitrion(); else yield return RtsInvitado(); }
            else if (anfitrion) yield return MobaAnfitrion(); else yield return MobaInvitado();
        }

        bool muestreando;
        void LateUpdate() { if (muestreando && Coop != null && Coop.Jugando) { cuadros.Add(Time.unscaledDeltaTime); Muestrear(); } }

        static string Estado(RtsDirector d)
        {
            int[] u = new int[2], e = new int[2]; int obras = 0;
            foreach (var x in d.Unidades) if (x.Viva) u[(int)x.Bando]++;
            foreach (var x in d.Edificios) if (x.Viva) { e[(int)x.Bando]++; if (!x.Listo) obras++; }
            return $"t {d.Tiempo:0} unidades {u[0]}/{u[1]} edificios {e[0]}/{e[1]} en obra {obras} chatarra {d.Bandos[0].Chatarra}/{d.Bandos[1].Chatarra}";
        }

        // ------------------------------------------------------------ RTS
        IEnumerator RtsAnfitrion()
        {
            var d = RtsDirector.Activo;
            // En equipo la maquina toma el azul recien cuando el invitado termino de mandar: si no, le reasigna los obreros.
            if (CampanaEnRed.EsDuelo(partida)) d.Comandantes.Add(new RtsIA(d, TeamId.Player, 1));
            Hito($"RTS {(CampanaEnRed.EsDuelo(partida) ? "duelo" : "en equipo")}, comandantes de la maquina {d.Comandantes.Count}");
            float hasta = Time.realtimeSinceStartup + segundosDeJuego + 60f;
            while (Time.realtimeSinceStartup < hasta && !d.Terminada && !File.Exists(Ruta("rts_listo.txt"))) yield return null;
            Ver(File.Exists(Ruta("rts_listo.txt")), "el invitado termino sus pruebas");
            Ver(d.ComandosDeOtros >= 3, $"comandos del invitado cumplidos: {d.ComandosDeOtros}");
            Hito("ESTADO " + Estado(d) + $", {Coop.BytesMandados / 1024f / Mathf.Max(1f, d.Tiempo):0.0} KB por segundo");
            d.Terminar(TeamId.Player, "prueba");
            yield return new WaitForSecondsRealtime(4f);
            int antes = Coop.CargaActual;
            SceneLoader.CargarDirecto(RtsDirector.Escena);
            yield return Esperar(() => Coop != null && Coop.CargaActual > antes && Coop.Jugando && RtsDirector.Activo != null && !RtsDirector.Activo.Terminada, 60f, false);
            yield return new WaitForSecondsRealtime(10f);
            Ver(RtsDirector.Activo.Tiempo > 5f, "revancha en marcha: " + Estado(RtsDirector.Activo));
            yield return Despedida();
        }

        IEnumerator Despedida()
        {
            if (Arg("-redfin", "invitado") == "anfitrion") { Hito("SALE el anfitrion"); yield break; }
            File.WriteAllText(Ruta("salir.txt"), "");
            yield return Esperar(() => Coop.Red.Personas < jugadores, 30f, false);
            Ver(Coop.Red.Personas < jugadores, "se fue el invitado y la partida sigue: " + SceneManager.GetActiveScene().name);
        }

        IEnumerator RtsInvitado()
        {
            yield return new WaitForSecondsRealtime(3f);
            var d = RtsDirector.Activo;
            var control = d.GetComponent<RtsControles>();
            var mio = d.Vista;
            Ver(mio == RtsDirector.LadoDe(Coop.Red.JugadorLocal), "mando el lado " + mio);
            yield return Esperar(() => d.Unidades.Count >= 8, 20f, false);
            Ver(d.Unidades.Count >= 8 && d.Edificios.Count >= 2, "veo las bases: " + Estado(d));
            RtsEdificio centro = d.Buscar(mio, TipoDeEdificio.Centro);
            int obreros = d.Unidades.FindAll(u => u.Bando == mio && u.Viva).Count;
            // Mover: un obrero a un punto libre.
            var uno = d.Unidades.Find(u => u.Bando == mio && u.Tipo == TipoDeUnidad.Obrero && u.Viva);
            var punto = centro.Posicion - centro.Posicion.normalized * 14f; float primera = Vector3.Distance(uno.Posicion, punto), cerca = primera;
            control.Seleccionar(new[] { uno });
            control.OrdenEn(punto, null, null);
            for (float t = 0f; t < 12f && cerca > 3f; t += Time.unscaledDeltaTime) { cerca = Mathf.Min(cerca, Vector3.Distance(uno.Posicion, punto)); yield return null; }
            Ver(cerca < 3f, $"mi obrero fue a donde lo mande: de {primera:0.0} a {cerca:0.0} m");
            Ver(d.Entrenar(centro, TipoDeUnidad.Obrero), "pido un obrero nuevo");
            yield return Esperar(() => centro.Cola.Count > 0, 6f, false);
            Ver(centro.Cola.Count > 0, "la produccion se ve en mi maquina");
            // Construir: la vivienda, cerca de la base, en el primer lugar que valga.
            int casas = d.Edificios.FindAll(e => e.Bando == mio && e.Tipo == TipoDeEdificio.Vivienda).Count; bool pedida = false;
            float hasta = Time.realtimeSinceStartup + 45f;
            while (!pedida && Time.realtimeSinceStartup < hasta)
            {
                uno = d.Unidades.Find(u => u.Bando == mio && u.Tipo == TipoDeUnidad.Obrero && u.Viva);
                if (uno == null) break;
                control.Seleccionar(new[] { uno });
                control.ElegirObra(TipoDeEdificio.Vivienda);
                for (int k = 0; k < 24 && !pedida && control.Modo == ModoDeClic.Construir; k++)
                    pedida = control.Colocar(centro.Posicion + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * (11f + 3f * (k / 8)));
                control.Cancelar();
                yield return new WaitForSecondsRealtime(1f);
            }
            Ver(pedida, "pido construir una vivienda");
            yield return Esperar(() => d.Edificios.FindAll(e => e.Bando == mio && e.Tipo == TipoDeEdificio.Vivienda).Count > casas, 8f, false);
            var casa = d.Edificios.FindLast(e => e.Bando == mio && e.Tipo == TipoDeEdificio.Vivienda);
            Ver(casa != null, "la obra aparecio");
            if (casa != null) { yield return Esperar(() => casa.Avance > 0.2f, 25f, false); Ver(casa.Avance > 0.2f, $"la obra avanza: {casa.Avance * 100f:0} %"); }
            float seguir = Mathf.Max(0f, segundosDeJuego - d.Tiempo);
            yield return new WaitForSecondsRealtime(seguir);
            Hito("ESTADO " + Estado(d) + $", obreros al empezar {obreros}, estados recibidos {Coop.EstadosDeModo}");
            File.WriteAllText(Ruta("rts_listo.txt"), "");
            yield return Esperar(() => d == null || d.Terminada, 20f, false);
            Ver(d != null && d.Terminada && d.Ganador == TeamId.Player, "recibi el final: " + (d != null ? d.MotivoDeFin : "-"));
            int carga = Coop.CargaActual;
            yield return Esperar(() => Coop != null && Coop.CargaActual != carga && Coop.Jugando && RtsDirector.Activo != null && RtsDirector.Activo.Unidades.Count >= 8, 60f, false);
            Ver(Coop != null && Coop.CargaActual != carga && RtsDirector.Activo != null && RtsDirector.Activo.Unidades.Count >= 8, "sigo al anfitrion en la revancha");
            yield return SalidaDelInvitado();
        }

        IEnumerator SalidaDelInvitado()
        {
            float hasta = Time.realtimeSinceStartup + 60f;
            while (Time.realtimeSinceStartup < hasta && Coop != null && !File.Exists(Ruta("salir.txt"))) yield return null;
            if (Coop != null)
            {
                Hito($"RED fotos {Coop.FotosRecibidas}, mayor espera entre fotos {Coop.RetrasoMaximo * 1000f:0} ms, cuerpos {Coop.CuerposReplicados}, estados {Coop.EstadosDeModo}{Red}");
                yield break;
            }
            yield return Esperar(() => SceneManager.GetActiveScene().name == "SC_MainMenu", 30f, false);
            Ver(SceneManager.GetActiveScene().name == "SC_MainMenu", "sin anfitrion vuelve al menu: " + CoopDeCampana.UltimoMotivo);
        }

        // ------------------------------------------------------------ MOBA
        static JuegoMoba Moba => ModoEnRed.Actual as JuegoMoba;
        float relojDeMando; int turno;

        void MandarAlAzar(JuegoMoba j)
        {
            relojDeMando -= Time.unscaledDeltaTime;
            if (relojDeMando > 0f || j == null || j.Sim == null || j.Yo == null) return;
            relojDeMando = 0.4f; turno++;
            var yo = j.Yo;
            if (turno % 5 == 1) j.Pedir(6, default, turno / 5 % DatosMoba.Objetos.Length);
            if (turno % 3 == 0) { int r = j.Sim.RangoSugerido(yo); if (r >= 0) j.Pedir(4, default, r); }
            var o = j.Sim.MasCercano(yo.Pos, 12f, x => x.Bando != yo.Bando && x.Viva && j.Sim.Visible(x, yo.Bando));
            if (o != null && turno % 2 == 0) j.Lanzar(turno / 2 % 4, o.Pos);
            else if (o != null && yo.Vida > yo.VidaMax * 0.4f) j.ClicDerecho(o.Pos);
            else j.Pedir(yo.Vida < yo.VidaMax * 0.4f ? 0 : 1, yo.Vida < yo.VidaMax * 0.4f ? MapaMoba.Bases[(int)yo.Bando] : MapaMoba.Bases[1 - (int)yo.Bando]);
        }

        static string Estado(JuegoMoba j) => $"paso {j.PasoActual} ({j.Sim.Tiempo:0} s), bajas {j.Sim.Bajas[0]}-{j.Sim.Bajas[1]}, torres {j.Sim.TorresDerribadas[0]}-{j.Sim.TorresDerribadas[1]}, unidades {j.Sim.Unidades.Count}";

        IEnumerator MobaAnfitrion()
        {
            var j = Moba;
            JuegoMoba.Apuro = float.Parse(Arg("-redapuro", "1"), CultureInfo.InvariantCulture);
            yield return Esperar(() => j.Eligieron >= jugadores - 1, 40f, false);
            Ver(j.Eligieron >= jugadores - 1, $"eligieron heroe {j.Eligieron} invitados");
            j.Elegir(2); j.Jugar();
            var suyo = j.HeroeDe(1);
            Ver(suyo != null && suyo != j.Yo && suyo.Indice != j.Yo.Indice && !suyo.Bot.Activo, $"yo {j.Yo.Nombre}, el invitado {(suyo != null ? suyo.Nombre : "-")}");
            var desde = suyo.Pos; float recorrido = 0f;
            for (float t = 0f; t < segundosDeJuego && !j.Sim.Ganador.HasValue; t += Time.unscaledDeltaTime)
            {
                if (j.HeroeDe(1) != null) recorrido = Mathf.Max(recorrido, Vector2.Distance(desde, j.HeroeDe(1).Pos));
                MandarAlAzar(j);
                yield return null;
            }
            Ver(recorrido > 5f && j.ComandosDeOtros > 10, $"el heroe del invitado recorrio {recorrido:0} m con {j.ComandosDeOtros} comandos");
            Hito("ESTADO " + Estado(j) + (j.Sim.Ganador.HasValue ? ", gana " + j.Sim.Ganador : "") + $", {Coop.BytesMandados / 1024f / Mathf.Max(1f, Time.timeSinceLevelLoad):0.0} KB por segundo");
            if (Hay("-redapuro")) Ver(j.Sim.Ganador.HasValue, "partida entera jugada hasta el final");
            File.WriteAllText(Ruta("moba_listo.txt"), "");
            yield return new WaitForSecondsRealtime(6f);
            JuegoMoba.Apuro = 1f;
            int antes = Coop.CargaActual;
            SceneLoader.CargarDirecto(JuegoMoba.Escena);
            yield return Esperar(() => Coop != null && Coop.CargaActual > antes && Moba != null && Moba.Eligieron >= jugadores - 1, 60f, false);
            j = Moba;
            Ver(j != null && j.Eligieron >= jugadores - 1, "revancha: todos eligen de nuevo");
            j.Jugar();
            yield return new WaitForSecondsRealtime(5f);
            suyo = j.HeroeDe(1);
            yield return Despedida();
            yield return new WaitForSecondsRealtime(1f);
            if (Coop != null && suyo != null && Arg("-redfin", "invitado") != "anfitrion") Ver(suyo.Bot.Activo, "al irse, su heroe siguio con la maquina");
        }

        IEnumerator MobaInvitado()
        {
            var j = Moba;
            j.Elegir(2); j.Jugar();   // el mismo que el anfitrion: tiene que tocarle otro
            yield return Esperar(() => j.Sim != null, 60f, false);
            Ver(j.Sim != null, "empezo la partida");
            if (j.Sim == null) yield break;
            Hito($"juego con {j.Yo.Nombre} del lado {j.Yo.Bando}");
            var primero = j.Yo; bool releve = false; int peor = 0;
            float inicio = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup < limite && Coop != null && !File.Exists(Ruta("moba_listo.txt")))
            {
                MandarAlAzar(j);
                peor = Mathf.Max(peor, j.Atraso);
                if (!releve && Time.realtimeSinceStartup - inicio > 15f) { releve = true; foreach (var h in j.Sim.Heroes) if (h.Bando == j.Yo.Bando && h != j.Yo && h.Viva && h.Bot.Activo) { j.Relevar(h); break; } }
                yield return null;
            }
            if (Coop == null) { Ver(false, "se corto"); yield break; }
            yield return new WaitForSecondsRealtime(3f);
            Hito("ESTADO " + Estado(j) + (j.Sim.Ganador.HasValue ? ", gana " + j.Sim.Ganador : "") + $", atraso ahora {j.Atraso} pasos, peor {peor}");
            Ver(j.SumasIguales > 5 && j.SumasDistintas == 0, $"misma partida en las dos maquinas: {j.SumasIguales} sumas iguales, {j.SumasDistintas} distintas");
            Ver(j.Yo != primero || primero.Bot.Activo == false, "relevo: manejo a " + j.Yo.Nombre);
            int carga = Coop.CargaActual;
            yield return Esperar(() => Coop != null && Coop.CargaActual != carga && Coop.Jugando && Moba != null, 60f, false);
            Ver(Coop != null && Moba != null, "sigo al anfitrion en la revancha");
            if (Moba == null) yield break;
            Moba.Jugar();
            yield return Esperar(() => Moba != null && Moba.Sim != null, 40f, false);
            Ver(Moba != null && Moba.Sim != null, "segunda partida empezada");
            yield return SalidaDelInvitado();
        }
    }
}
