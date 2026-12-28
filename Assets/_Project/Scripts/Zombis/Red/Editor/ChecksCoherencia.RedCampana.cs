using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Player;
using SP.Red;
using SP.Vehicles;

namespace SP.EditorTools
{
    // CoopDeCampana de verdad, sin Photon ni Play. Como hay una sola sesion por proceso, primero corre el anfitrion con una partida de Puestos y
    // una persona simulada que manda pedidos crudos; se graba todo lo que el anfitrion manda y despues un invitado de verdad lo reproduce en otra
    // escena. No prueba: carga de escenas, camara, HUD ni una red real (eso, Tools/Online/tanda.sh y Docs/ONLINE/registros).
    public static partial class ChecksCoherencia
    {
        const float DtCampana = 0.05f;

        sealed class MesaDeCampana
        {
            public RedSimulada Red;
            public List<SesionEnRed> Sala;
            public CoopDeCampana Coop;
            public DominioDirector Modo;
            public Soldier Mio, Suyo, Aliado, Rival;
            public Vehicle Tanque;
            public readonly List<(bool foto, byte[] datos)> Grabado = new List<(bool, byte[])>();
            public byte Correccion;

            public void Correr(float segundos)
            {
                for (float t = 0f; t < segundos; t += DtCampana) { Red.Avanzar(DtCampana); Sala[1].Paso(DtCampana); Coop.Cuadro(DtCampana); }
            }

            public void Pedir(CoopDeCampana.P que, Action<BinaryWriter> resto = null, bool esperar = true)
            {
                Sala[1].EnviarPedido(Volcar(w => { w.Write((byte)que); w.Write((byte)Coop.CargaActual); resto?.Invoke(w); }), true);
                if (esperar) Correr(0.4f);
            }

            public void Estado(Vector3 donde, Action<BinaryWriter> puesto = null) => Pedir(CoopDeCampana.P.Estado, w =>
            {
                w.Write((ushort)CoopDeCampana.NumeroDe(Suyo)); w.Write(Correccion); Vec3(w, donde); w.Write(90f); w.Write(0f); w.Write((byte)0); w.Write((byte)Suyo.Weapon.CurrentWeaponKind); w.Write(false);
                if (puesto != null) puesto(w); else w.Write((byte)0);
            });
        }

        static void Vec3(BinaryWriter w, Vector3 v) { w.Write(v.x); w.Write(v.y); w.Write(v.z); }

        static MesaDeCampana ArmarMesa()
        {
            var m = new MesaDeCampana { Modo = DomEscenario() };
            var c = MapaDeDominio.Cuartel(TeamId.Player);
            m.Mio = DomSoldado(m.Modo, TeamId.Player, c); m.Suyo = DomSoldado(m.Modo, TeamId.Player, c + Vector3.right * 3f); m.Aliado = DomSoldado(m.Modo, TeamId.Player, c + Vector3.right * 30f);
            m.Rival = DomSoldado(m.Modo, TeamId.Enemy, c + Vector3.forward * 20f);
            m.Tanque = m.Modo.Tienda.Regalar(TeamId.Player, TipoDeCompra.Blindado).Vehiculo;
            m.Tanque.transform.position = c + Vector3.right * 8f + Vector3.up * 0.6f;
            foreach (var s in new List<Soldier>(m.Tanque.Occupants)) m.Tanque.Dismount(s);
            var servicios = new GameObject("Servicios");
            var cerebro = servicios.AddComponent<PlayerBrain>(); cerebro.Registrar(); cerebro.Possess(m.Mio);
            var mandos = servicios.AddComponent<PlayerInputDriver>(); mandos.Brain = cerebro; mandos.Registrar();

            m.Red = new RedSimulada(5) { Latencia = 0.03f, Variacion = 0f };
            m.Sala = ArmarSala(m.Red, 1);
            m.Sala[0].Empezar(CampanaEnRed.PrimerModo, 7);
            RedSimuladaCorrerSala(m);
            Sesion.Abrir(m.Sala[0]);
            ModoEnRed.Registrar(m.Modo);
            m.Coop = CoopDeCampana.Armar(m.Sala[0]);
            m.Sala[1].AlRecibirEvento = d => { m.Grabado.Add((false, d)); if (d[0] == (byte)CoopDeCampana.E.Turno) m.Correccion = d[5]; else if (d[0] == (byte)CoopDeCampana.E.Corregir || d[0] == (byte)CoopDeCampana.E.CorregirVehiculo) m.Correccion = d[3]; };
            m.Sala[1].AlRecibirEstado = (d, n) => m.Grabado.Add((true, d));
            m.Coop.AbrirEscena(SceneManager.GetActiveScene());
            m.Pedir(CoopDeCampana.P.Listo);
            return m;
        }

        static void RedSimuladaCorrerSala(MesaDeCampana m) => Correr(m.Red, m.Sala, 1f);

        static void LevantarMesa(CoopDeCampana coop, DominioDirector modo)
        {
            if (coop != null) coop.Desarmar();
            ModoEnRed.Quitar(modo);
            if (modo != null) modo.Liberar();
            Sesion.Reiniciar();
            PlayerInputDriver.ReiniciarActivo(); PlayerBrain.ReiniciarActivo();
            OrderService.ManejadoAMano = null;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ActorRegistry.Clear(); Vehicle.Todos.Clear();
        }

        static Dictionary<int, (Vector3 lugar, int vida, bool visto)> Muestra(CoopDeCampana c)
        {
            var a = new StringBuilder(); c.Muestra(a, 0);
            var r = new Dictionary<int, (Vector3, int, bool)>();
            foreach (var l in a.ToString().Split('\n'))
            {
                if (l.Length == 0) continue;
                var x = l.Split(';'); float F(int i) => float.Parse(x[i], CultureInfo.InvariantCulture);
                r[int.Parse(x[2])] = (new Vector3(F(3), F(4), F(5)), int.Parse(x[6]), x[7] != "0");
            }
            return r;
        }

        [Coherencia("TOT-RED-CAMPANA-ANFITRION CoopDeCampana cumple lo que pide un invitado y rechaza lo que no puede pedir")]
        static string RedCampanaAnfitrion()
        {
            var m = ArmarMesa();
            try
            {
                if (!CampanaEnRed.EsDeOtroJugador(m.Suyo) || m.Suyo.Brain.IdDeJugador != 1) return "no le entrego el soldado mas cercano al invitado";
                if (CampanaEnRed.EsDeOtroJugador(m.Mio)) return "el soldado del anfitrion quedo como ajeno";

                // Movimiento: un paso corto vale; un salto de 60 m se corrige.
                var desde = m.Suyo.transform.position; var cerca = desde + Vector3.forward * 2f;
                m.Estado(cerca); m.Correr(0.6f);
                if (Vector3.Distance(m.Suyo.transform.position, cerca) > 0.3f) return "no siguio al invitado: quedo a " + Vector3.Distance(m.Suyo.transform.position, cerca).ToString("0.00") + " m";
                int corregidas = m.Coop.Correcciones;
                m.Estado(cerca + Vector3.right * 60f); m.Correr(0.5f);
                if (m.Coop.Correcciones == corregidas || Vector3.Distance(m.Suyo.transform.position, cerca) > 3f) return "acepto un salto de 60 m";
                m.Correr(0.3f);

                // Dano: sin tiros aceptados no se cobra nada; con tiros, como mucho lo que dan esas balas y nunca a un aliado.
                int vida = m.Rival.Health.Current; int rival = CoopDeCampana.NumeroDe(m.Rival), aliado = CoopDeCampana.NumeroDe(m.Aliado);
                void Golpe(int a) => m.Pedir(CoopDeCampana.P.Golpe, w => { w.Write((ushort)a); w.Write((ushort)60000); w.Write(false); });
                Golpe(rival);
                if (m.Rival.Health.Current != vida) return "cobro un acierto sin tiro";
                for (int i = 0; i < 20; i++) m.Pedir(CoopDeCampana.P.Tiro, w => { w.Write((byte)m.Suyo.Weapon.CurrentWeaponKind); Vec3(w, m.Suyo.transform.position + Vector3.up); Vec3(w, Vector3.forward); }, false);
                m.Correr(0.4f);
                if (m.Coop.TirosPedidos == 0 || m.Coop.TirosRechazados == 0) return $"cadencia: aceptados {m.Coop.TirosPedidos}, rechazados {m.Coop.TirosRechazados} de 20 en el mismo instante";
                Golpe(rival);
                int tope = WeaponCatalog.Get(m.Suyo.Weapon.CurrentWeaponKind).Damage * 2, quito = vida - m.Rival.Health.Current;
                if (quito <= 0 || quito > tope) return $"un acierto de 60000 saco {quito} (tope {tope})";
                int suya = m.Aliado.Health.Current; Golpe(aliado);
                if (m.Aliado.Health.Current != suya) return "dejo pegarle a un aliado";

                // Ordenes: al aliado si; al rival y al soldado del anfitrion, no.
                var punto = m.Aliado.transform.position + Vector3.forward * 12f;
                void Mandar(int a, Vector3 p) => m.Pedir(CoopDeCampana.P.Orden, w => { w.Write((byte)CoopDeCampana.Orden.Mover); w.Write((ushort)a); Vec3(w, p); w.Write((ushort)0); w.Write((short)0); w.Write((short)0); w.Write((short)0); w.Write(0f); });
                Mandar(aliado, punto);
                if (!m.Aliado.Brain.CurrentOrderDestination.HasValue || Vector3.Distance(m.Aliado.Brain.CurrentOrderDestination.Value, punto) > 1f) return "el aliado no recibio la orden";
                OrderService.ManejadoAMano = m.Mio;
                Mandar(rival, punto); Mandar(CoopDeCampana.NumeroDe(m.Mio), punto);
                if (m.Rival.Brain.TieneOrden) return "mando a un enemigo";
                if (m.Mio.Brain.TieneOrden || !m.Mio.Brain.IsPossessedByPlayer) return "le saco el soldado al anfitrion";

                // Vehiculo: lejos no; al lado si; lo mueve; un salto se corrige; al bajar queda libre.
                int tanque = CoopDeCampana.NumeroDe(m.Tanque);
                void Asiento(byte rol) => m.Pedir(CoopDeCampana.P.Asiento, w => { w.Write((ushort)tanque); w.Write((ushort)CoopDeCampana.NumeroDe(m.Suyo)); w.Write(rol); });
                var lejos = m.Tanque.transform.position; m.Tanque.transform.position = lejos + Vector3.right * 80f; Asiento(254);
                if (m.Tanque.OccupantCount != 0) return "subio a 80 m";
                m.Tanque.transform.position = lejos; Asiento(254);
                if (m.Tanque.Driver != m.Suyo || !m.Tanque.PlayerAboard) return "no subio de conductor";
                void Manejar(Vector3 a) => m.Estado(m.Suyo.transform.position, w => { w.Write((byte)1); w.Write((ushort)tanque); w.Write(m.Correccion); Vec3(w, a); w.Write(0f); w.Write(0f); w.Write(0f); w.Write(1f); w.Write(4f); });
                var destino = lejos + Vector3.forward * 5f;
                for (int i = 0; i < 4; i++) Manejar(destino);
                if (Vector3.Distance(m.Tanque.transform.position, destino) > 0.5f) return "el vehiculo no siguio al que maneja: " + m.Tanque.transform.position;
                corregidas = m.Coop.Correcciones; Manejar(destino + Vector3.right * 200f);
                if (m.Coop.Correcciones == corregidas || Vector3.Distance(m.Tanque.transform.position, destino) > 1f) return "acepto un vehiculo que salta 200 m";
                Asiento(255);
                if (m.Tanque.OccupantCount != 0 || m.Tanque.PlayerAboard || m.Tanque.GetComponent<VehicleBrain>().IsPlayerDriving) return "al bajar, el vehiculo no quedo libre";

                // Compra del modo.
                int compras = 0; m.Modo.Economia.Subsidiar(TeamId.Player, 500);
                var mando = m.Modo.gameObject.AddComponent<MandoDeDominio>();
                mando.Configurar(TeamId.Player, new Vector3[ReglasDeDominio.CantidadDeBanderas], m.Modo.Tienda);
                m.Modo.Tienda.Intento += (b, t, r) => { if (b == TeamId.Player && t == TipoDeCompra.Asalto && r == ResultadoDeCompra.Ok) compras++; };
                m.Pedir(CoopDeCampana.P.Modo, w => { w.Write((byte)TipoDeCompra.Asalto); w.Write((sbyte)-1); });
                if (compras != 1) return "compras del invitado: " + compras;

                // Basura: no tira excepcion ni cambia nada.
                var azar = new System.Random(3);
                for (int i = 0; i < 200; i++) { var b = new byte[azar.Next(1, 60)]; azar.NextBytes(b); if (b.Length > 1) { b[0] = (byte)(b[0] % 14); b[1] = (byte)m.Coop.CargaActual; } m.Sala[1].EnviarPedido(b, true); m.Correr(DtCampana); }

                m.Sala[1].Cerrar(); m.Correr(1f);
                return m.Suyo.Brain.IsPossessedByPlayer && m.Suyo.Health.IsAlive ? "al irse, su soldado no volvio a la IA" : null;
            }
            finally { LevantarMesa(m.Coop, m.Modo); }
        }

        [Coherencia("TOT-RED-CAMPANA-INVITADO CoopDeCampana reconstruye en otra maquina los cuerpos, la vida, los asientos y el modo que manda el anfitrion")]
        static string RedCampanaInvitado()
        {
            var m = ArmarMesa();
            Dictionary<int, (Vector3 lugar, int vida, bool visto)> esperado; int nSuyo, nAliado, nTanque, nPerdido, creditos;
            try
            {
                m.Correr(0.5f);
                nSuyo = CoopDeCampana.NumeroDe(m.Suyo); nAliado = CoopDeCampana.NumeroDe(m.Aliado); nTanque = CoopDeCampana.NumeroDe(m.Tanque);
                // Cosas que cambian despues del alta: lugar, dano, un asiento, una baja y un alta nueva.
                m.Rival.transform.position += Vector3.right * 9f; m.Rival.Health.TakeDamage(30, m.Mio.Id);
                m.Tanque.transform.SetPositionAndRotation(m.Tanque.transform.position + Vector3.forward * 4f, Quaternion.Euler(0f, 70f, 0f));
                m.Tanque.Mount(m.Aliado, VehicleSeatRole.Gunner, true);
                var perdido = DomSoldado(m.Modo, TeamId.Enemy, m.Mio.transform.position + Vector3.back * 25f);
                m.Correr(0.5f); nPerdido = CoopDeCampana.NumeroDe(perdido);
                if (nPerdido == 0) return "el anfitrion no numero al que llego despues";
                SP.Tropa.FabricaDeSoldados.Retirar(perdido);
                m.Modo.Economia.Subsidiar(TeamId.Player, 321); m.Modo.Tablero.FijarDueno(ReglasDeDominio.BanderaB, TeamId.Enemy);
                m.Correr(1.5f);
                esperado = Muestra(m.Coop); creditos = m.Modo.Economia.Creditos(TeamId.Player);
            }
            catch { LevantarMesa(m.Coop, m.Modo); throw; }
            var grabado = m.Grabado; var sala = m.Sala; m.Coop.Desarmar(); ModoEnRed.Quitar(m.Modo); m.Modo.Liberar();
            PlayerInputDriver.ReiniciarActivo(); PlayerBrain.ReiniciarActivo();

            // La otra maquina: escena recien abierta, solo con lo que trae el nivel.
            var otro = DomEscenario();
            ActorRegistry.Clear(); Vehicle.Todos.Clear();
            Sesion.Abrir(sala[1]);
            ModoEnRed.Registrar(otro);
            var servicios = new GameObject("Servicios");
            var cerebro = servicios.AddComponent<PlayerBrain>(); cerebro.Registrar();
            var mandos = servicios.AddComponent<PlayerInputDriver>(); mandos.Brain = cerebro; mandos.Registrar();
            var coop = CoopDeCampana.Armar(sala[1]);
            try
            {
                foreach (var (foto, d) in grabado) if (!foto && d[0] == (byte)CoopDeCampana.E.Escena) { sala[1].AlRecibirEvento(d); break; }
                coop.AbrirEscena(SceneManager.GetActiveScene());
                foreach (var (foto, d) in grabado) if (foto) sala[1].AlRecibirEstado(d, 1); else if (d[0] != (byte)CoopDeCampana.E.Escena) sala[1].AlRecibirEvento(d);
                for (int i = 0; i < 20; i++) coop.Cuadro(DtCampana);

                var hay = Muestra(coop);
                foreach (var par in esperado)
                {
                    if (!hay.TryGetValue(par.Key, out var x)) return "falta el cuerpo " + par.Key;
                    if (par.Key == nSuyo) continue;   // el propio lo mueve su maquina
                    if (x.vida != par.Value.vida) return $"cuerpo {par.Key}: vida {x.vida} y en el anfitrion {par.Value.vida}";
                    if (x.visto != par.Value.visto) return $"cuerpo {par.Key}: uno lo ve y el otro no";
                    if (par.Value.visto && Vector3.Distance(x.lugar, par.Value.lugar) > 0.1f) return $"cuerpo {par.Key} a {Vector3.Distance(x.lugar, par.Value.lugar):0.00} m de su lugar";
                }
                if (hay.Count != esperado.Count) return $"cuerpos {hay.Count} y en el anfitrion {esperado.Count}";
                if (hay.ContainsKey(nPerdido)) return "sigue el soldado retirado";
                if (CoopDeCampana.VehiculoDe(nTanque)?.Gunner == null || CoopDeCampana.VehiculoDe(nTanque).Gunner != CoopDeCampana.SoldadoDe(nAliado)) return "el artillero no es el mismo";
                if (coop.MiSoldado == null || coop.MiSoldado != CoopDeCampana.SoldadoDe(nSuyo) || cerebro.Current != coop.MiSoldado) return "no tomo el soldado que le dieron";
                if (otro.Economia.Creditos(TeamId.Player) != creditos || otro.Tablero.Banderas[ReglasDeDominio.BanderaB].Dueno != TeamId.Enemy) return "el estado del modo no llego";

                // Aca no se decide nada: el dano no baja la vida y las ordenes y asientos no se cumplen (se piden).
                var ally = CoopDeCampana.SoldadoDe(nAliado); int antes = ally.Health.Current; ally.Health.TakeDamage(50, -1);
                if (ally.Health.Current != antes) return "el invitado cobro dano por su cuenta";
                foreach (var s in new List<Soldier>(ActorRegistry.All))
                    if (s.Team == TeamId.Player && s != coop.MiSoldado && s != ally && s.Health.IsAlive && !CampanaEnRed.EsDeOtroJugador(s)) { int p = coop.OrdenesPedidas; s.Brain.IssueMoveOrder(s.transform.position + Vector3.forward * 9f); if (s.Brain.TieneOrden || coop.OrdenesPedidas != p + 1) return "el invitado cumplio la orden en vez de pedirla"; break; }
                CoopDeCampana.VehiculoDe(nTanque).Dismount(ally);
                return CoopDeCampana.VehiculoDe(nTanque).Gunner != ally ? "el invitado bajo a alguien por su cuenta" : null;
            }
            finally { LevantarMesa(coop, otro); }
        }
    }
}
