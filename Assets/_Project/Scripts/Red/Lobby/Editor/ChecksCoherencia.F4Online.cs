using System;
using System.Collections.Generic;
using System.Linq;
using SP.Red;
using SP.Red.Lobby;
using E = SP.Red.Lobby.EstadoDeInvitacion;
using P = SP.Red.Lobby.EstadoDePresencia;

namespace SP.EditorTools
{
    // Lobby unico (fase 4, seccion I): la logica con reloj inyectado, presencia y salas simuladas. Una prueba por caso borde.
    public static partial class ChecksCoherencia
    {
        // Varias maquinas en la misma mesa. Cada una tiene su reloj, corrido de los otros: si alguien restara relojes de equipos distintos, falla.
        sealed class Mesa
        {
            public readonly RedDePresenciaSimulada Presencia = new RedDePresenciaSimulada();
            public readonly RedSimulada Salas = new RedSimulada(5) { Latencia = 0.08f };
            public readonly List<Compu> Compus = new List<Compu>();
            const float Dt = 0.05f;

            public sealed class Compu
            {
                public RelojDePrueba Reloj; public ControladorDeLobby L; public SalaDeLobby S; public ICanalComun Canal; public bool Muerta;
                public readonly List<string> Avisos = new List<string>();
                public int Llegaron;
                public InvitacionEntrante Cartel => L.Entrantes.FirstOrDefault();
                public string Id => L.Yo.ClientId;
            }

            public Compu Sumar(string nombre, string id = null, int instancia = 1)
            {
                var c = new Compu { Reloj = new RelojDePrueba { Ahora = 1000.0 * (Compus.Count + 1) * (Compus.Count % 2 == 0 ? 1 : 37) } };
                c.L = new ControladorDeLobby(c.Reloj, () => c.Canal = Presencia.Conectar(), new IdentidadDeCliente { ClientId = id ?? nombre + "-id", Nombre = nombre, Instancia = instancia });
                c.S = new SalaDeLobby(c.L, () => Salas);
                c.L.Bus.Suscribir<AvisoDeLobby>(a => c.Avisos.Add(a.Texto));
                c.L.Bus.Suscribir<LlegoUnaInvitacion>(a => c.Llegaron++);
                c.L.IrAlMenu();
                Compus.Add(c);
                return c;
            }

            // Se cierra la pestaña: nada de esa maquina vuelve a correr.
            public void Matar(Compu c, bool elServicioAvisa)
            {
                c.Muerta = true;
                if (c.Canal != null) { Presencia.Cortar(c.Canal); if (elServicioAvisa) Presencia.Avisar(c.Canal); }
            }

            public void Pasar(double segundos)
            {
                for (double t = 0; t < segundos - 1e-6; t += Dt)
                {
                    Presencia.Avanzar(Dt); Salas.Avanzar(Dt);
                    foreach (var c in Compus) if (!c.Muerta) { c.Reloj.Ahora += Dt; c.L.Actividad(); c.L.Paso(Dt); c.S.Paso(Dt); }
                }
            }

            public Compu Creador(string nombre = "ANA") { var c = Sumar(nombre); Pasar(1); c.S.Crear(201); Pasar(1); return c; }
        }

        static string Tiene(Mesa.Compu c, params string[] nombres)
        {
            var l = string.Join(",", c.L.Sala == null ? new string[0] : c.L.Sala.Personas.Select(p => p.Nombre).OrderBy(x => x));
            var e = string.Join(",", nombres.OrderBy(x => x));
            return l == e ? null : $"en la sala de {c.L.Yo.Nombre}: '{l}', se esperaba '{e}'";
        }

        static string Lista(Mesa.Compu c) => string.Join(",", c.L.Disponibles().Select(p => p.Nombre).OrderBy(x => x));

        [Coherencia("F4-I-01 el flujo entero: crear, invitar, pendiente, aceptar, los dos en la sala con nombre y dueño, y empezar")]
        static string LobbyFlujo()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); m.Pasar(1);
            if (Lista(a) != "BETO") return "disponibles: " + Lista(a);
            if (!a.L.Invitar(b.Id) || a.L.EstadoDe(b.Id) != E.SENDING) return "no queda en SENDING";
            m.Pasar(1);
            if (a.L.EstadoDe(b.Id) != E.PENDING) return "no pasa a PENDING: " + a.L.EstadoDe(b.Id);
            var i = b.Cartel;
            if (i == null || i.Creador != "ANA" || i.Ocupados != 1 || i.Maximo != 4 || i.Partida != 201) return "cartel mal armado";
            if (!b.L.Aceptar(i)) return "no deja aceptar";
            m.Pasar(3);
            if (a.L.EstadoDe(b.Id) != E.ACCEPTED) return "no queda ACCEPTED: " + a.L.EstadoDe(b.Id);
            var falla = Tiene(a, "ANA", "BETO") ?? Tiene(b, "ANA", "BETO");
            if (falla != null) return falla;
            if (!b.L.Sala.Personas.First(p => p.Nombre == "ANA").Duenio || b.L.Sala.SoyDuenio) return "el invitado no ve quien es el dueño";
            if (b.L.Lugar != P.IN_ROOM || a.L.Disponibles().Count != 0) return "el que entro sigue figurando disponible";
            a.S.Elegir(301); m.Pasar(1);
            if (b.L.Sala.Partida != 301) return "el invitado no ve la partida elegida";
            a.S.Empezar(7); m.Pasar(1);
            return a.S.Fase == FaseDeSala.Jugando && b.S.Fase == FaseDeSala.Jugando && b.S.Partida == 301 && b.L.Lugar == P.IN_MATCH ? null : $"no empezaron: {a.S.Fase} {b.S.Fase}";
        }

        [Coherencia("F4-I-02 presencia: solo AVAILABLE figura en Disponibles (ni en sala, ni en partida, ni jugando solo, ni sin permitir invitaciones)")]
        static string LobbyPresencia()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); var d = m.Sumar("DINO"); var e = m.Sumar("EVA");
            m.Pasar(1);
            if (Lista(a) != "BETO,CORA,DINO,EVA") return "al principio: " + Lista(a);
            b.L.JugarSolo(); c.S.Crear(202); d.L.AllowInvites = false; m.Pasar(1);
            if (Lista(a) != "EVA") return "deberia quedar solo EVA: " + Lista(a);
            b.L.IrAlMenu(); c.S.Salir(); d.L.AllowInvites = true; m.Pasar(2);
            if (Lista(a) != "BETO,CORA,DINO,EVA") return "al volver al menu: " + Lista(a);
            // Diez minutos quietos en el menu con latidos: siguen, y nadie vence por error.
            m.Pasar(120);
            if (Lista(a) != "BETO,CORA,DINO,EVA") return "despues de dos minutos: " + Lista(a);
            // Creado despues: igual ve a los que ya estaban.
            var f = m.Sumar("FITO"); m.Pasar(1); f.S.Crear(203); m.Pasar(1);
            return Lista(f) == "BETO,CORA,DINO,EVA" ? null : "el segundo creador ve: " + Lista(f);
        }

        [Coherencia("F4-I-03 dos aceptan el ultimo cupo: entra uno, al segundo le sale 'Sala llena' y vuelve a estar disponible")]
        static string LobbyUltimoCupo()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); var d = m.Sumar("DINO"); var e = m.Sumar("EVA");
            m.Pasar(1);
            b.S.Unirse(a.S.Red.Codigo); c.S.Unirse(a.S.Red.Codigo); m.Pasar(2);
            var falla = Tiene(a, "ANA", "BETO", "CORA"); if (falla != null) return falla;
            a.L.Invitar(d.Id); a.L.Invitar(e.Id); m.Pasar(1);
            d.L.Aceptar(d.Cartel); e.L.Aceptar(e.Cartel); m.Pasar(3);
            var adentro = new[] { d, e }.Where(x => x.S.Fase == FaseDeSala.Adentro).ToList(); var afuera = new[] { d, e }.Where(x => x.S.Fase == FaseDeSala.Afuera).ToList();
            if (adentro.Count != 1 || afuera.Count != 1) return $"entraron {adentro.Count}";
            if (a.L.Sala.Personas.Count != 4) return "en la sala hay " + a.L.Sala.Personas.Count;
            if (!afuera[0].Avisos.Any(x => x.StartsWith("Sala llena"))) return "sin aviso: " + string.Join("/", afuera[0].Avisos);
            if (afuera[0].L.Lugar != P.AVAILABLE || afuera[0].L.EsperandoEntrar) return "el segundo quedo trabado";
            if (afuera[0].S.Red != null) return "recibio el codigo de una sala sin lugar";
            if (a.L.PuedoInvitar(afuera[0].Id)) return "deja invitar con la sala llena";
            // La carrera contra uno que entra con el codigo la define la sala: tampoco entran cinco.
            var f = m.Sumar("FITO"); m.Pasar(1); f.S.Unirse(a.S.Red.Codigo); m.Pasar(2);
            return f.S.Fase == FaseDeSala.Afuera && f.Avisos.Contains("Sala llena") ? null : "el quinto con codigo: " + f.S.Fase;
        }

        [Coherencia("F4-I-04 el creador empieza con invitaciones pendientes: los carteles se van con 'La partida ya empezó'")]
        static string LobbyEmpiezaConPendientes()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); m.Pasar(1);
            b.S.Unirse(a.S.Red.Codigo); m.Pasar(1); a.L.Invitar(c.Id); m.Pasar(1);
            if (c.Cartel == null) return "no llego el cartel";
            a.S.Empezar(1); m.Pasar(1);
            if (c.Cartel != null || !c.Avisos.Any(x => x.StartsWith("La partida ya empezó"))) return "el cartel sigue: " + string.Join("/", c.Avisos);
            m.Pasar(2);
            return m.Presencia.Conectados == 1 && c.L.Lugar == P.AVAILABLE ? null : "los que juegan siguen gastando el canal: " + m.Presencia.Conectados;
        }

        [Coherencia("F4-I-05 el creador cierra la sala con invitaciones pendientes: se cancelan, y el que aceptaba en ese instante no queda trabado")]
        static string LobbyCierraConPendientes()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); m.Pasar(1);
            a.L.Invitar(b.Id); a.L.Invitar(c.Id); m.Pasar(1);
            b.L.Aceptar(b.Cartel); a.S.Salir(); m.Pasar(1);
            if (c.Cartel != null || !c.Avisos.Any(x => x.StartsWith("La sala se cerró"))) return "CORA: " + string.Join("/", c.Avisos);
            if (b.L.EsperandoEntrar || b.S.Fase != FaseDeSala.Afuera || b.L.Lugar != P.AVAILABLE) return "BETO quedo esperando";
            if (a.L.EstadoDe(b.Id) != E.IDLE || a.L.Lugar != P.AVAILABLE) return "el creador no volvio al menu limpio";
            return b.L.Aceptar(b.Cartel ?? new InvitacionEntrante()) ? "acepta una invitacion que no existe" : null;
        }

        [Coherencia("F4-I-06 invitaciones de varias salas: hasta tres carteles a la vista, y aceptar una cancela las demas para sus creadores")]
        static string LobbyVariasSalas()
        {
            var m = new Mesa(); var cs = new[] { "ANA", "BETO", "CORA", "DINO" }.Select(n => m.Creador(n)).ToList(); var z = m.Sumar("ZOE"); m.Pasar(1);
            foreach (var c in cs) if (!c.L.Invitar(z.Id)) return c.L.Yo.Nombre + " no puede invitar";
            m.Pasar(1);
            if (z.L.Entrantes.Count != 4 || ReglasDeLobby.AVISOS_A_LA_VEZ != 3) return "llegaron " + z.L.Entrantes.Count;
            z.L.Aceptar(z.L.Entrantes.First(x => x.Creador == "BETO"));
            if (z.L.Entrantes.Count != 1) return "las otras siguen a la vista mientras entra";
            m.Pasar(3);
            var falla = Tiene(cs[1], "BETO", "ZOE"); if (falla != null) return falla;
            foreach (int i in new[] { 0, 2, 3 }) if (cs[i].L.EstadoDe(z.Id) != E.IDLE) return $"en la sala {i} sigue {cs[i].L.EstadoDe(z.Id)}";
            return z.L.Entrantes.Count == 0 && Lista(cs[0]) == "" ? null : "quedaron carteles";
        }

        [Coherencia("F4-I-07 pestaña cerrada sin aviso: deja de figurar a los 25 s del ultimo latido y su invitacion se cancela; si el servicio avisa, al instante")]
        static string LobbyPestaniaCerrada()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); m.Pasar(11);
            a.L.Invitar(b.Id); a.L.Invitar(c.Id); m.Pasar(1);
            m.Matar(b, false); m.Matar(c, true); m.Pasar(1);
            if (Lista(a) != "BETO" || a.L.EstadoDe(c.Id) != E.IDLE) return "al avisar el servicio: " + Lista(a) + " " + a.L.EstadoDe(c.Id);
            m.Pasar(13);
            if (Lista(a) != "BETO") return "se fue antes de tiempo";
            m.Pasar(12);
            return Lista(a) == "" && a.L.EstadoDe(b.Id) != E.PENDING && !a.L.PuedoInvitar(b.Id) ? null : $"sigue figurando: {Lista(a)} {a.L.EstadoDe(b.Id)}";
        }

        [Coherencia("F4-I-08 caida del creador: la sala se cierra, los de adentro vuelven a disponibles con aviso y los carteles pendientes se van")]
        static string LobbyCaidaDelCreador()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); m.Pasar(1);
            b.S.Unirse(a.S.Red.Codigo); m.Pasar(2); a.L.Invitar(c.Id); m.Pasar(1);
            m.Matar(a, false); m.Pasar(ReglasDeLobby.PRESENCIA_VENCE_SEC + 2);
            if (b.S.Fase != FaseDeSala.Afuera || b.L.Lugar != P.AVAILABLE) return "BETO sigue en la sala";
            if (!b.Avisos.Contains("La sala se cerró: el creador se fue")) return "BETO sin aviso: " + string.Join("/", b.Avisos);
            if (c.L.Entrantes.Count != 0) return "CORA sigue con el cartel";
            var d = m.Creador("DINO"); m.Pasar(1);
            if (Lista(d) != "BETO,CORA") return "no volvieron a disponibles: " + Lista(d);
            // Si el servicio avisa la caida, el cartel se va al instante.
            d.L.Invitar(c.Id); m.Pasar(1); m.Matar(d, true); m.Pasar(0.5);
            return c.L.Entrantes.Count == 0 ? null : "con aviso del servicio el cartel sigue";
        }

        [Coherencia("F4-I-09 F5: el mismo sessionClientId vuelve con otra conexion y no aparece dos veces, ni en Disponibles ni en la sala")]
        static string LobbyRecarga()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); m.Pasar(1);
            a.L.Invitar(b.Id); m.Pasar(1);
            m.Matar(b, false); var b2 = m.Sumar("BETO", b.Id, 2); m.Pasar(1);
            if (a.L.Disponibles().Count(g => g.ClientId == b.Id) != 1) return "duplicado en Disponibles";
            if (a.L.EstadoDe(b.Id) != E.IDLE) return "la invitacion a la pagina vieja quedo " + a.L.EstadoDe(b.Id);
            m.Presencia.Avisar(b.Canal); m.Pasar(1);
            if (Lista(a) != "BETO,CORA") return "la despedida de la conexion vieja borro a la nueva: " + Lista(a);
            if (!a.L.Invitar(b.Id)) return "no se lo puede volver a invitar";
            m.Pasar(1); b2.L.Aceptar(b2.Cartel); m.Pasar(2);
            // Recarga estando adentro de la sala.
            m.Matar(b2, false); var b3 = m.Sumar("BETO", b.Id, 3); m.Pasar(1.5);
            var falla = Tiene(a, "ANA"); if (falla != null) return "tras recargar adentro, " + falla;
            if (Lista(a) != "BETO,CORA") return "no volvio a Disponibles: " + Lista(a);
            b3.S.Unirse(a.S.Red.Codigo); m.Pasar(2);
            falla = Tiene(a, "ANA", "BETO"); if (falla != null) return "al reentrar, " + falla;
            // Y si vuelve a entrar sin pasar por el menu (la conexion vieja sigue tomando su puesto), tampoco hay dos.
            m.Matar(b3, false); var b4 = m.Sumar("BETO", b.Id, 4); b4.L.AllowInvites = false; b4.S.Unirse(a.S.Red.Codigo); m.Pasar(2);
            falla = Tiene(a, "ANA", "BETO"); if (falla != null) return "sin pasar por el menu, " + falla;
            // Pestaña duplicada: el navegador copia sessionStorage. Las dos laten con el mismo id; cuenta una sola, la mas nueva.
            var d1 = m.Sumar("DINO"); m.Pasar(1); var d2 = m.Sumar("DINO", d1.Id, 2); m.Pasar(12);
            if (a.L.Disponibles().Count(g => g.ClientId == d1.Id) != 1) return "pestaña duplicada: figura dos veces";
            a.L.Invitar(d1.Id); m.Pasar(1);
            return d1.Llegaron == 0 && d2.Llegaron == 1 ? null : $"la invitacion fue a la pestaña vieja: {d1.Llegaron}/{d2.Llegaron}";
        }

        [Coherencia("F4-I-10 tiempos: rechazo 30 s, sin respuesta 10 s, vence a los 20 s, y el que acepta en el ultimo segundo entra")]
        static string LobbyTiempos()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); m.Pasar(1);
            a.L.Invitar(b.Id); a.L.Invitar(c.Id); m.Pasar(1);
            b.L.Rechazar(b.Cartel); m.Pasar(0.5);
            if (a.L.EstadoDe(b.Id) != E.REJECTED || a.L.Invitar(b.Id)) return "tras el rechazo: " + a.L.EstadoDe(b.Id);
            m.Pasar(18);
            if (a.L.EstadoDe(c.Id) != E.PENDING) return "a los 19,5 s: " + a.L.EstadoDe(c.Id);
            m.Pasar(1);
            if (a.L.EstadoDe(c.Id) != E.EXPIRED || a.L.Invitar(c.Id) || c.Cartel != null) return "a los 20,5 s: " + a.L.EstadoDe(c.Id);
            m.Pasar(8);
            if (a.L.EstadoDe(b.Id) != E.REJECTED || a.L.EstadoDe(c.Id) != E.EXPIRED) return "se liberaron antes";
            m.Pasar(2.6);
            if (a.L.EstadoDe(b.Id) != E.IDLE || a.L.EstadoDe(c.Id) != E.IDLE) return $"no se liberaron: {a.L.EstadoDe(b.Id)} {a.L.EstadoDe(c.Id)}";
            // El que rechazo no puede ser molestado de nuevo saliendo y entrando, pero pasados los 30 s si le llega.
            a.L.Invitar(b.Id); m.Pasar(0.5);
            if (b.Cartel == null) return "pasados los 30 s no le llega";
            while (b.L.Resta(b.Cartel) > 0.06f) m.Pasar(0.05);
            if (!b.L.Aceptar(b.Cartel)) return "no deja aceptar al final";
            m.Pasar(3);
            return Tiene(a, "ANA", "BETO");
        }

        [Coherencia("F4-I-11 invitar a todos: solo a los IDLE, 20 como mucho y los mas recientes, con 15 s de espera")]
        static string LobbyInvitarATodos()
        {
            var m = new Mesa(); var a = m.Creador(); var gente = new List<Mesa.Compu>();
            for (int i = 0; i < 24; i++) { gente.Add(m.Sumar("G" + i.ToString("00"))); m.Pasar(0.2); }
            m.Pasar(1);
            var ultimo = gente[23]; a.L.Invitar(ultimo.Id); m.Pasar(0.5); ultimo.L.Rechazar(ultimo.Cartel); m.Pasar(0.5);
            int n = a.L.InvitarATodos(); m.Pasar(1);
            if (n != 20) return "invito a " + n;
            if (ultimo.Llegaron != 1) return "le llego de nuevo al que habia rechazado";
            for (int i = 0; i < 23; i++) if (gente[i].Llegaron != (i >= 3 ? 1 : 0)) return $"G{i:00} recibio {gente[i].Llegaron}: no son los 20 mas recientes";
            if (a.L.PuedoInvitarATodos || a.L.InvitarATodos() != 0) return "deja repetir enseguida";
            if (a.L.FaltaParaInvitarATodos < 13f || a.L.FaltaParaInvitarATodos > 14.5f) return "cuenta regresiva: " + a.L.FaltaParaInvitarATodos;
            m.Pasar(14.2);
            return a.L.InvitarATodos() == 3 ? null : "a los 15 s deberian quedar 3 sin invitar";
        }

        [Coherencia("F4-I-12 entrar a mano cancela la invitacion previa, a esa sala o a otra")]
        static string LobbyEntrarAMano()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Creador("BETO"); var c = m.Sumar("CORA"); m.Pasar(1);
            a.L.Invitar(c.Id); b.L.Invitar(c.Id); m.Pasar(1);
            c.S.Unirse(a.S.Red.Codigo); m.Pasar(2);
            if (c.L.Entrantes.Count != 0) return "le quedaron carteles";
            if (b.L.EstadoDe(c.Id) != E.IDLE || a.L.EstadoDe(c.Id) != E.IDLE) return $"a: {a.L.EstadoDe(c.Id)}, b: {b.L.EstadoDe(c.Id)}";
            return Tiene(a, "ANA", "CORA") ?? Tiene(b, "BETO");
        }

        [Coherencia("F4-I-13 acepto y no llego: el lugar reservado vuelve; el que sale de la sala se puede volver a invitar")]
        static string LobbyReserva()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); m.Pasar(1);
            a.L.Invitar(b.Id); m.Pasar(1); b.L.Aceptar(b.Cartel); m.Pasar(0.1);
            m.Matar(b, false); m.Pasar(0.5);
            if (a.L.Ocupados != 2) return "no reservo: " + a.L.Ocupados;
            m.Pasar(ReglasDeLobby.RESERVA_SEC);
            if (a.L.Ocupados != 1) return "el lugar no vuelve: " + a.L.Ocupados;
            a.L.Invitar(c.Id); m.Pasar(1); c.L.Aceptar(c.Cartel); m.Pasar(2); c.S.Salir(); m.Pasar(2);
            return a.L.PuedoInvitar(c.Id) ? Tiene(a, "ANA") : "no se puede reinvitar al que salio: " + a.L.EstadoDe(c.Id);
        }

        [Coherencia("F4-I-14 el canal cuesta usuarios de Photon: uno por persona en el menu, uno mas por sala abierta, ninguno en partida, solo, inactivo o sin permitir invitaciones")]
        static string LobbyConsumo()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); var c = m.Sumar("CORA"); var d = m.Sumar("DINO"); m.Pasar(1);
            if (m.Presencia.Conectados != 4) return "conectados: " + m.Presencia.Conectados;
            b.S.Unirse(a.S.Red.Codigo); c.L.JugarSolo(); d.L.AllowInvites = false; m.Pasar(3);
            if (m.Presencia.Conectados != 1) return "deberia quedar solo el creador: " + m.Presencia.Conectados;
            a.S.Empezar(1); m.Pasar(3);
            if (m.Presencia.Conectados != 0) return "en partida siguen " + m.Presencia.Conectados;
            // Menu abierto sin nadie enfrente.
            var r = new RelojDePrueba(); var quieto = new ControladorDeLobby(r, () => m.Presencia.Conectar(), new IdentidadDeCliente { ClientId = "q", Nombre = "Q" });
            quieto.IrAlMenu(); quieto.Paso(0.1f);
            if (m.Presencia.Conectados != 1) return "no se conecta en el menu";
            r.Ahora += ReglasDeLobby.INACTIVIDAD_SEC + 1; quieto.Paso(0.1f); r.Ahora += 2; quieto.Paso(0.1f);
            if (m.Presencia.Conectados != 0) return "inactivo y conectado";
            quieto.Actividad(); quieto.Paso(0.1f);
            if (m.Presencia.Conectados != 1) return "no vuelve al tocar algo";
            // Entre dos que solo miran el menu no hay latidos: el trafico no crece al cuadrado.
            var n = new Mesa(); for (int i = 0; i < 20; i++) n.Sumar("P" + i); n.Pasar(2);
            long antes = n.Presencia.Mensajes; n.Pasar(60);
            return n.Presencia.Mensajes == antes ? null : $"{n.Presencia.Mensajes - antes} mensajes en un minuto sin ninguna sala";
        }

        [Coherencia("F4-I-15 sin canal comun (sin internet o con el cupo de Photon lleno) se sigue jugando con el codigo, y se reintenta cada vez mas espaciado")]
        static string LobbySinCanal()
        {
            var m = new Mesa(); m.Presencia.SinServicio = true;
            var a = m.Creador(); var b = m.Sumar("BETO"); m.Pasar(2);
            if (a.L.Conectado || a.L.FallaDelCanal.Length == 0) return "no se entera de la falla";
            b.S.Unirse(a.S.Red.Codigo); m.Pasar(2);
            var falla = Tiene(a, "ANA", "BETO"); if (falla != null) return falla;
            var c = m.Sumar("CORA"); m.Pasar(1); m.Presencia.SinServicio = false; m.Pasar(130);
            return a.L.Conectado && Lista(a) == "CORA" ? null : "no se recupera: " + Lista(a);
        }

        // Un servicio donde no se puede abrir una sala mientras esta tomado el canal comun (dos conexiones a la vez).
        sealed class SalasDeAUna : IServicioDeSalas
        {
            public RedSimulada Red; public Func<bool> Ocupado; public int Intentos;
            public bool EsSimulado => true;
            public ITransporte Unirse(string c) => Red.Unirse(c);
            public ITransporte Crear() { Intentos++; return Ocupado() ? new NoAbre() : Red.Crear(); }
            sealed class NoAbre : ITransporte
            {
                bool dicho;
                public bool EsAnfitrion => true; public string Codigo => "AAAAA"; public bool Listo => false;
                public void Paso(float dt) { } public void Enviar(int par, byte[] d, bool f) { } public void Expulsar(int par) { } public void Cerrar() { }
                public bool TryRecibir(out Paquete p) { p = new Paquete { Tipo = TipoDePaquete.Fallo, Motivo = "no abre" }; bool hay = !dicho; dicho = true; return hay; }
            }
        }

        [Coherencia("F4-I-17 si la sala no abre con el canal comun tomado, se suelta el canal y se prueba una vez mas: queda el codigo; si tampoco, se avisa")]
        static string LobbyUnaConexion()
        {
            var m = new Mesa(); var a = m.Sumar("ANA"); var b = m.Sumar("BETO"); m.Pasar(1);
            var de = new SalasDeAUna { Red = m.Salas, Ocupado = () => a.L.Conectado };
            a.S = new SalaDeLobby(a.L, () => de);
            a.S.Crear(201); m.Pasar(2);
            if (a.S.Fase != FaseDeSala.Adentro || !a.S.Red.Lista || de.Intentos != 2) return $"no abrio al segundo intento: {a.S.Fase}, {de.Intentos}";
            if (a.L.Conectado || !a.L.SinCanal || a.L.Lugar != P.IN_ROOM) return "sigue con el canal";
            b.S.Unirse(a.S.Red.Codigo); m.Pasar(2);
            var falla = Tiene(a, "ANA", "BETO"); if (falla != null) return falla;
            a.S.Salir(); m.Pasar(2);
            if (!a.L.Conectado) return "al cerrar la sala no vuelve al canal";
            de.Ocupado = () => true; de.Intentos = 0; a.S.Crear(201); m.Pasar(3);
            return de.Intentos == 2 && a.S.Fase == FaseDeSala.Afuera && a.L.Lugar == P.AVAILABLE && a.S.UltimoAviso == "no abre" ? null : $"si no abre nunca: {de.Intentos} intentos, {a.S.Fase}, '{a.S.UltimoAviso}'";
        }

        [Coherencia("F4-I-18 un aviso de 'disponible' que llega tarde no saca de la sala al que acaba de entrar; el de una pagina recargada si libera su lugar")]
        static string LobbyAvisoAtrasado()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); m.Pasar(2);
            m.Presencia.Latencia = 1.5f;   // el canal comun va mas lento que la sala
            b.L.AllowInvites = false; b.L.AllowInvites = true;   // manda "disponible" y entra enseguida
            b.S.Unirse(a.S.Red.Codigo); m.Pasar(1);
            var falla = Tiene(a, "ANA", "BETO"); if (falla != null) return "antes del aviso, " + falla;
            m.Pasar(4);
            falla = Tiene(a, "ANA", "BETO"); if (falla != null) return "tras el aviso atrasado, " + falla;
            if (b.S.Fase != FaseDeSala.Adentro) return "lo sacaron de la sala: " + string.Join("/", b.Avisos);
            m.Matar(b, true); m.Sumar("BETO", b.Id, 2); m.Pasar(5);
            return Tiene(a, "ANA") ?? (Lista(a) == "BETO" ? null : "la recarga no libera su lugar: " + Lista(a));
        }

        [Coherencia("F4-I-19 dos personas con el mismo nombre son dos: el rechazo de una no alcanza a la otra ni se pierde porque llegue la otra")]
        static string LobbyMismoNombre()
        {
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); m.Pasar(1);
            a.L.Invitar(b.Id); m.Pasar(1); b.L.Rechazar(b.Cartel); m.Pasar(12);
            var otro = m.Sumar("BETO", "otro-beto"); m.Pasar(1);
            if (Lista(a) != "BETO,BETO") return "disponibles: " + Lista(a);
            if (a.L.EstadoDe(b.Id) != E.REJECTED || a.L.PuedoInvitar(b.Id)) return "se perdio el rechazo: " + a.L.EstadoDe(b.Id);
            return a.L.PuedoInvitar(otro.Id) && a.L.InvitarATodos() == 1 ? null : "no deja invitar al otro";
        }

        [Coherencia("F4-I-16 lo que llega de otra maquina no rompe nada: basura, respuestas ajenas, nombres con etiquetas y codigos inventados")]
        static string LobbyBasura()
        {
            if (ReglasDeLobby.NombreLimpio("<color=red>\nA</color> muy largo de verdad").Contains("<") || ReglasDeLobby.NombreLimpio("  ") != "JUGADOR") return "nombre sin limpiar";
            var m = new Mesa(); var a = m.Creador(); var b = m.Sumar("BETO"); m.Pasar(1);
            var malo = m.Presencia.Conectar(); m.Pasar(0.5);
            var azar = new Random(3);
            for (int par = 1; par <= 2; par++)
            {
                for (int i = 0; i < 300; i++) { var d = new byte[azar.Next(0, 60)]; azar.NextBytes(d); if (d.Length > 2) { d[0] = ProtocoloDeLobby.Version; d[1] = (byte)azar.Next(1, 9); } malo.Enviar(par, d); }
                malo.Enviar(par, new byte[4000]);
                malo.Enviar(par, ProtocoloDeLobby.Entrar(1, a.S.Red.Codigo));
            }
            a.L.Invitar(b.Id); m.Pasar(0.5);
            int id = a.L.Registro(b.Id).InviteId;
            malo.Enviar(1, ProtocoloDeLobby.Simple(MensajeDeLobby.Rechazar, id, MotivoDeLobby.Rechazada)); malo.Enviar(1, ProtocoloDeLobby.Simple(MensajeDeLobby.Aceptar, id));
            m.Pasar(1);
            if (a.L.EstadoDe(b.Id) != E.PENDING) return "un tercero contesto por el: " + a.L.EstadoDe(b.Id);
            while (malo.TryRecibir(out var p)) if (p.Datos != null && System.Text.Encoding.UTF8.GetString(p.Datos).Contains(a.S.Red.Codigo)) return "le dio el codigo a quien no invito";
            return b.S.Fase == FaseDeSala.Afuera && a.S.Fase == FaseDeSala.Adentro ? null : "alguien termino donde no iba";
        }
    }
}
