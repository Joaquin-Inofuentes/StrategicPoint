using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Campana;
using SP.Combat;
using SP.Core;
using SP.Mision;
using SP.Niveles;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Vehicles;
using SP.Vida.Fauna;
using SP.Vida.Gente;

namespace SP.Red
{
    // Lado del anfitrion: numera los cuerpos, manda la foto y los avisos, y aplica lo que piden los invitados.
    public sealed partial class CoopDeCampana
    {
        const float VelocidadMaxima = 16f, SaltoTolerado = 3f, RadioDeUso = 4f;
        const byte MurioDeVerdad = 255;
        const int Repeticiones = 4, RefrescoPorFoto = 4;

        sealed class Invitado
        {
            public bool Listo;
            public Cuerpo Suyo;
            public Vector3 Lugar;            // a donde va (lo que dice su maquina)
            public float Rumbo, Elevacion;
            public bool ConLugar, Usando;
            public byte Correccion;          // el invitado la devuelve: hasta entonces sus posiciones no valen
            public Vector3 Puesto;           // donde lo dejo el ultimo cuadro: si cambio, lo movio la mision
            public float UltimoTiro, Margen, RelojDeRevivir, SinSoldado, Arrastre;
            public Vehicle Abordo, Maneja;   // donde va montado y, si maneja, a donde lo lleva su maquina
            public Vector3 VehiculoA;
            public Quaternion VehiculoGiro;
            public float VehiculoRapidez, UltimoCanon, MargenDeCanon;
            public bool AvisarLugar;
            public int Golpes;               // aciertos que puede cobrar por los tiros aceptados
        }

        readonly Invitado[] invitados = new Invitado[IdsDeJugador.Maximo];
        readonly List<(ushort quien, Vector3 dir, byte arma)> tiros = new List<(ushort, Vector3, byte)>();
        readonly List<byte[]> filas = new List<byte[]>();
        ushort siguienteNumero;
        float relojDeFoto, relojDeObjetivo, relojDeCarga;
        int refresco;
        bool resultadoAvisado;
        string objetivoMandado;
        PobladorDeMision poblador;

        void PrepararAnfitrion()
        {
            carga++;
            siguienteNumero = 0; relojDeFoto = relojDeCarga = 0f; resultadoAvisado = false; objetivoMandado = null;
            tiros.Clear();
            poblador = null;
            foreach (var raiz in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) if (poblador == null) poblador = raiz.GetComponentInChildren<PobladorDeMision>(true);
            for (int i = 1; i < invitados.Length; i++) invitados[i] = red.Ocupado[i] ? new Invitado() : null;
            Projectile.AlExplotar -= AvisarExplosion; Projectile.AlExplotar += AvisarExplosion;   // los animales tambien la escuchan
            escuchas.Add(EventBus.Instance.Subscribe<EntityDiedEvent>(AlMorirAlguien));
            MandarEscena();
        }

        void AvisarExplosion(Vector3 punto, float radio, SP.Presentation.TipoDeExplosion tipo) => Avisar(E.Explosion, w => { Escribir(w, punto); w.Write(radio); w.Write((byte)tipo); });

        const short SupervivenciaEnElMapa = -2;
        void MandarEscena() => Avisar(E.Escena, w => { w.Write((short)(MisionActiva.Actual != null ? MisionActiva.Actual.Numero : SP.Horda.HordaActiva.Mapa != null ? SupervivenciaEnElMapa : -1)); w.Write(escena); });

        void Entro(int jugador)
        {
            if (!red.EsAnfitrion) return;
            invitados[jugador] = new Invitado();
            if (preparada) MandarEscena();
        }

        void Salio(int jugador)
        {
            if (!red.EsAnfitrion) return;
            Soltar(invitados[jugador]);
            invitados[jugador] = null;
            AlertQueue_("UN JUGADOR SE FUE: SU SOLDADO SIGUE CON LA IA");
        }

        static void AlertQueue_(string texto) => SP.UI.AlertQueue.Push(texto, SP.UI.AlertPriority.Alta, 3f);

        void Soltar(Invitado i)
        {
            if (i != null) SoltarVehiculo(i);
            var s = i?.Suyo?.Soldado;
            if (s == null || s.Brain == null) return;
            s.Brain.IdDeJugador = IdsDeJugador.Local;
            s.Brain.IsPossessedByPlayer = false;
            s.Motor.SetRunning(false); s.Motor.SetCrouching(false);
            i.Suyo = null;
        }

        void AlMorirAlguien(EntityDiedEvent e)
        {
            for (int j = 1; j < invitados.Length; j++)
            {
                var s = invitados[j]?.Suyo?.Soldado;
                if (s != null && s.Id == e.ActorId) RescateAutomatico.Solicitar(s);
            }
        }

        // ------------------------------------------------------------ pedidos
        void AtenderPedido(int jugador, byte[] datos)
        {
            var i = invitados[jugador];
            if (i == null || !preparada) return;
            using var r = new BinaryReader(new MemoryStream(datos));
            var tipo = (P)r.ReadByte();
            if (r.ReadByte() != carga) return;
            if (tipo == P.Listo) { PonerAlDia(i); return; }
            var s = i.Suyo?.Soldado;
            switch (tipo)
            {
                case P.Estado: AplicarEstado(jugador, i, r); break;
                case P.Tiro: if (s != null) Tirar(i, s, (WeaponKind)r.ReadByte(), Leer(r), Leer(r)); break;
                case P.Granada:
                    Vector3 origen = Leer(r), velocidad = Leer(r);
                    if (s != null && s.Health.IsAlive && (origen - s.transform.position).sqrMagnitude < 9f && velocidad.sqrMagnitude < 900f && s.Weapon.ConsumirGranada())
                        Granada.Lanzar(origen, velocidad, s);
                    break;
                case P.Golpe:
                    ushort aQuien = r.ReadUInt16(); int dano = r.ReadUInt16(); bool mortal = r.ReadBoolean();
                    if (s == null || i.Golpes <= 0 || !porNumero.TryGetValue(aQuien, out var blanco) || blanco.Soldado == null || blanco.Soldado.Team == s.Team) break;
                    i.Golpes--;
                    blanco.Soldado.Health.TakeDamage(Mathf.Min(dano, WeaponCatalog.Get(s.Weapon.CurrentWeaponKind).Damage * 2), s.Id, mortal);
                    break;
                case P.Orden: CumplirOrden(s, r); break;
                case P.OrdenDeVehiculo: CumplirOrdenDeVehiculo(r); break;
                case P.Asiento: Sentar(i, r); break;
                case P.Canon: TirarCanon(i, s, r); break;
                case P.Modo: ModoEnRed.Actual?.Pedido(jugador, s, r); break;
                case P.Cuchillo: if (s != null && s.Health.IsAlive) s.Weapon.TryMelee(); break;
                case P.Revivir:
                    if (s != null && s.Health.IsAlive && porNumero.TryGetValue(r.ReadUInt16(), out var caido) && caido.Soldado != null
                        && Vector3.Distance(caido.T.position, s.transform.position) < 5f && Ahora - i.RelojDeRevivir > 1.5f)
                    {
                        i.RelojDeRevivir = Ahora;
                        Reanimacion.Ejecutar(caido.Soldado);
                    }
                    break;
            }
        }

        void PonerAlDia(Invitado i)
        {
            Descubrir(false);
            MandarAltas(cuerpos);   // tambien vacia (MOBA): es la senal de que ya esta al dia
            var cambios = catalogo.Cambios(true, Ahora);
            if (cambios != null) Avisar(E.Cambios, w => w.Write(cambios));
            MandarAsientos(true);
            objetivoMandado = null; modoMandado = null; relojDeModo = 0f;
            foreach (var c in cuerpos) c.Repetir = Repeticiones;
            i.Listo = true;
        }

        void AplicarEstado(int jugador, Invitado i, BinaryReader r)
        {
            ushort numero = r.ReadUInt16();
            byte correccion = r.ReadByte();
            Vector3 lugar = Leer(r);
            float rumbo = r.ReadSingle(), elevacion = r.ReadSingle();
            var f = (F)r.ReadByte();
            var arma = (WeaponKind)r.ReadByte();
            bool usando = r.ReadBoolean();
            if (i.Suyo == null) return;
            if (numero != i.Suyo.Numero)
            {
                // Cambio de cuerpo (murio y paso a otro aliado): vale si ese soldado esta libre.
                if (porNumero.TryGetValue(numero, out var otro) && Libre(otro.Soldado)) Entregar(jugador, i, otro, false);
                else MandarTurno(jugador, i);
                return;
            }
            LeerPuesto(jugador, i, r);
            if (correccion != i.Correccion) return;
            var s = i.Suyo.Soldado;
            if (s == null || !s.Health.IsAlive) return;
            i.Lugar = lugar; i.Rumbo = rumbo; i.Elevacion = elevacion; i.ConLugar = true; i.Usando = usando;
            s.Motor.SetCrouching((f & F.Agachado) != 0);
            s.Motor.SetRunning((f & F.Corre) != 0);
            i.Suyo.Banderas = f;
            Equipar(s, arma);
        }

        void Tirar(Invitado i, Soldier s, WeaponKind arma, Vector3 boca, Vector3 dir)
        {
            if (!s.Health.IsAlive || dir.sqrMagnitude < 0.5f || (boca - s.transform.position).sqrMagnitude > 25f) { TirosRechazados++; return; }
            Equipar(s, arma);
            // La cadencia la lleva la maquina del invitado; aca se aceptan rafagas juntas por la red, no mas tiros de los que da el arma.
            float ahora = Ahora, cadencia = Mathf.Max(0.02f, WeaponCatalog.Get(arma).Cooldown);
            i.Margen = Mathf.Min(6f, i.Margen + (ahora - i.UltimoTiro) / cadencia * 1.15f);
            i.UltimoTiro = ahora;
            if (i.Margen < 1f) { TirosRechazados++; return; }
            i.Margen -= 1f;
            TirosPedidos++;
            i.Golpes = Mathf.Min(24, i.Golpes + Mathf.Max(1, WeaponCatalog.Get(arma).Pellets));
            s.Weapon.DispararReplicado(boca, dir.normalized);
        }

        // ------------------------------------------------------------ a quien maneja cada uno
        static bool Libre(Soldier s) => s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health.IsAlive
            && s.gameObject.activeInHierarchy && s.Brain != null && !s.Brain.IsPossessedByPlayer;

        void Repartir()
        {
            for (int j = 1; j < invitados.Length; j++)
            {
                var i = invitados[j];
                if (i == null || !i.Listo || (i.Suyo != null && i.Suyo.Soldado != null && !i.Suyo.Soldado.Health.MuerteDefinitiva)) continue;
                var driver = PlayerInputDriver.Activo;
                var yo = driver != null && driver.Brain != null ? driver.Brain.Current : null;
                if (yo == null) continue;
                Cuerpo mejor = null; float cerca = float.MaxValue;
                foreach (var c in cuerpos)
                {
                    if (c.Soldado == yo || !Libre(c.Soldado)) continue;
                    float d = (c.T.position - yo.transform.position).sqrMagnitude;
                    if (d < cerca) { cerca = d; mejor = c; }
                }
                if (mejor != null) { i.SinSoldado = 0f; Entregar(j, i, mejor, true); continue; }
                // Mas personas que soldados: entra un refuerzo. Si los hay pero estan caidos, espera a que lo levanten. En la campana el que murio de
                // verdad tambien cuenta: ahi no hay relevo (si no, el invitado seria inmortal y quien juega solo no) y mira hasta que haya un cuerpo libre.
                i.SinSoldado += Time.unscaledDeltaTime;
                if (i.SinSoldado < 1.5f) continue;
                i.SinSoldado = 0f;
                int propios = 0;
                foreach (var c in cuerpos) if (c.Soldado != null && c.Soldado.Team == TeamId.Player && c.Soldado.Role != RoleType.Civilian && c.Soldado.gameObject.activeInHierarchy && (SP.Tropa.CaidasDeCampana.Rige || !c.Soldado.Health.MuerteDefinitiva)) propios++;
                if (propios >= red.Personas) continue;
                var nuevo = SP.Tropa.FabricaDeSoldados.Crear(new SP.Tropa.PedidoDeSoldado
                {
                    Prefab = MoldeDeSoldado(TeamId.Player, yo.Role), Nombre = "Soldado_" + (propios + 1) + "_Refuerzo", Bando = TeamId.Player, Clase = SP.Tropa.ClaseDeTropa.Fusilero,
                    Vida = yo.Health.VidaBase, Punto = yo.transform.position - yo.transform.forward * 2f, Rumbo = yo.transform.rotation,
                });
                if (nuevo != null) { ActorRegistry.Register(nuevo); GameLog.Line("[Red] entra un refuerzo para el jugador " + (j + 1)); }
            }
        }

        void Entregar(int jugador, Invitado i, Cuerpo c, bool avisar)
        {
            Soltar(i);
            i.Suyo = c;
            i.ConLugar = false; i.Correccion++; i.Puesto = c.T.position;
            c.Soldado.Brain.CancelOrder();
            c.Soldado.Brain.IdDeJugador = jugador;
            c.Soldado.Brain.IsPossessedByPlayer = true;
            c.Repetir = Repeticiones;
            MandarTurno(jugador, i);
            if (avisar) GameLog.Line($"[Red] {c.Soldado.DisplayName} lo maneja el jugador {jugador + 1}");
        }

        void MandarTurno(int jugador, Invitado i) => Avisar(E.Turno, w =>
        {
            w.Write((byte)jugador); w.Write(i.Suyo.Numero); w.Write(i.Correccion); Escribir(w, i.Suyo.T.position); w.Write(i.Suyo.T.eulerAngles.y);
        });

        void MoverInvitados(float dt)
        {
            for (int j = 1; j < invitados.Length; j++)
            {
                var i = invitados[j];
                var s = i?.Suyo?.Soldado;
                if (s == null) { if (i != null && i.Abordo != null) SoltarVehiculo(i); continue; }
                if (s.Brain != null && s.Brain.MontadoEnVehiculo) { LlevarMontado(i, s, dt); continue; }
                if (i.Abordo != null) { SoltarVehiculo(i); i.Correccion++; i.ConLugar = false; i.Puesto = s.transform.position; i.AvisarLugar = true; }
                if (!s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                var t = s.transform;
                // Atado (lo arrastra un infectado): su maquina no decide donde esta.
                if (s.Motor.Atado)
                {
                    i.ConLugar = false; i.Puesto = t.position; i.Arrastre += dt;
                    if (i.Arrastre >= 0.15f) { i.Arrastre = 0f; i.Correccion++; MandarLugar(j, i); }
                    continue;
                }
                // La mision lo teletransporto (cambio de fase, punto de control): manda el anfitrion.
                bool loMovieron = (t.position - i.Puesto).sqrMagnitude > SaltoTolerado * SaltoTolerado;
                bool imposible = i.ConLugar && (i.Lugar - t.position).sqrMagnitude > 144f;
                if (loMovieron || imposible)
                {
                    Correcciones++;
                    i.Correccion++; i.ConLugar = false; i.Puesto = t.position;
                    MandarLugar(j, i);
                    continue;
                }
                if (i.ConLugar)
                {
                    var hacia = i.Lugar - t.position;
                    t.position += Vector3.ClampMagnitude(hacia * Mathf.Min(1f, dt * 18f), VelocidadMaxima * dt);
                    t.rotation = Quaternion.RotateTowards(t.rotation, Quaternion.Euler(0f, i.Rumbo, 0f), 900f * dt);
                }
                i.Puesto = t.position;
                if (i.Usando) Usar(s, dt);
            }
        }

        void MandarLugar(int jugador, Invitado i) => Avisar(E.Corregir, w =>
        {
            var t = i.Suyo.T; w.Write((byte)jugador); w.Write(i.Correccion); Escribir(w, t.position); w.Write(t.eulerAngles.y);
        });

        // [E] mantenido por un invitado al lado de un panel o de una carga: avanza como si lo hiciera el anfitrion.
        static readonly Collider[] cerca = new Collider[48];
        void Usar(Soldier s, float dt)
        {
            if (SP.Zombis.SalNegraDirector.Activo != null) { SP.Zombis.SalNegraDirector.Activo.UsaOtro(s); return; }
            int n = Physics.OverlapSphereNonAlloc(s.transform.position, RadioDeUso, cerca, ~0, QueryTriggerInteraction.Collide);
            for (int k = 0; k < n; k++)
            {
                var panel = cerca[k].GetComponentInParent<OperacionTerminal>();
                if (panel != null && panel.Habilitado && !panel.Completo && !panel.Bloqueada && panel.PuedeOperar(s))
                {
                    if (panel.modoSostener) panel.Avanzar(dt * (panel.decae ? 1.6f : 1f), s); else if (panel.Operador == null) panel.Enganchar(s);
                    return;
                }
                var c = cerca[k].GetComponentInParent<CargaExplosiva>();
                if (c != null && c.Habilitado && c.Situacion == CargaExplosiva.Estado.Intacta && c.PuedeOperar(s)) { c.Avanzar(dt * 1.6f, s); return; }
            }
        }

        // ------------------------------------------------------------ cada cuadro
        void PasoDeAnfitrion(float dt)
        {
            relojDeCarga += dt;
            // Las cinematicas de apertura frenan a uno solo: en red se saltan.
            if (relojDeCarga < 180f && AiBrain.IAPausada) SaltarCinematicas();
            Repartir();
        }

        static void SaltarCinematicas()
        {
            CinematicaDeRapel.Saltar();
            CinematicaDeOperacion.Saltar();
            if (MisionDirector.Instancia != null && MisionDirector.Instancia.TryGetComponent<CinematicaDeIntro>(out var intro)) intro.Saltar();
        }

        void CierreDeAnfitrion(float dt)
        {
            MoverInvitados(dt);
            relojDeFoto += dt;
            if (relojDeFoto < TicDeFoto) return;
            relojDeFoto = Mathf.Min(relojDeFoto - TicDeFoto, TicDeFoto);
            bool alguien = false;
            for (int j = 1; j < invitados.Length; j++) alguien |= invitados[j] != null && invitados[j].Listo;
            if (!alguien) { tiros.Clear(); return; }

            Descubrir(true);
            MandarAsientos(false);
            for (int j = 1; j < invitados.Length; j++)
                if (invitados[j] != null && invitados[j].AvisarLugar) { invitados[j].AvisarLugar = false; if (invitados[j].Suyo?.T != null) MandarLugar(j, invitados[j]); }
            var cambios = catalogo.Cambios(false, Ahora);
            if (cambios != null) Avisar(E.Cambios, w => w.Write(cambios));
            if (tiros.Count > 0)
            {
                Avisar(E.Tiros, w =>
                {
                    w.Write((byte)Mathf.Min(255, tiros.Count));
                    for (int k = 0; k < tiros.Count && k < 255; k++)
                    {
                        w.Write(tiros[k].quien); w.Write(tiros[k].arma);
                        w.Write((sbyte)(tiros[k].dir.x * 127f)); w.Write((sbyte)(tiros[k].dir.y * 127f)); w.Write((sbyte)(tiros[k].dir.z * 127f));
                    }
                }, false);
                tiros.Clear();
            }
            MandarClips();
            MandarFoto();
            relojDeObjetivo += TicDeFoto;
            if (relojDeObjetivo >= 0.5f) { relojDeObjetivo = 0f; MandarObjetivo(); }
            MandarModo(TicDeFoto);
            MandarResultado();
        }

        void Descubrir(bool avisar)
        {
            List<Cuerpo> nuevos = null; List<ushort> idos = null;
            for (int k = cuerpos.Count - 1; k >= 0; k--)
            {
                var c = cuerpos[k];
                if (c.T != null) continue;
                (idos ??= new List<ushort>()).Add(c.Numero);
                porNumero.Remove(c.Numero); cuerpos.RemoveAt(k);
            }
            var todos = ActorRegistry.All;
            for (int k = 0; k < todos.Count; k++)
                if (todos[k] != null && !porCuerpo.ContainsKey(todos[k].transform) && SP.Zombis.Infectado.De(todos[k]) == null /* los del capitulo van en su foto */) (nuevos ??= new List<Cuerpo>()).Add(Alta(new Cuerpo { T = todos[k].transform, Soldado = todos[k] }));
            var vehiculos = WorldSystemsRegistry.Vehicles;
            for (int k = 0; k < vehiculos.Count; k++)
                if (vehiculos[k] != null && !porCuerpo.ContainsKey(vehiculos[k].transform)) (nuevos ??= new List<Cuerpo>()).Add(Alta(new Cuerpo { T = vehiculos[k].transform, Vehiculo = vehiculos[k] }));
            void Seres(IReadOnlyList<CivilVida> gente, IReadOnlyList<AnimalVida> fauna)
            {
                foreach (var g in gente) if (g != null && !porCuerpo.ContainsKey(g.transform)) (nuevos ??= new List<Cuerpo>()).Add(Alta(new Cuerpo { T = g.transform, Civil = g }));
                foreach (var a in fauna) if (a != null && !porCuerpo.ContainsKey(a.transform)) (nuevos ??= new List<Cuerpo>()).Add(Alta(new Cuerpo { T = a.transform, Animal = a }));
            }
            if (poblador != null) Seres(poblador.Gente, poblador.Fauna);
            if (GenteDeNivel.Actual != null) Seres(GenteDeNivel.Actual.Gente, Array.Empty<AnimalVida>());
            if (FaunaDeNivel.Actual != null) Seres(Array.Empty<CivilVida>(), FaunaDeNivel.Actual.Animales);
            if (!avisar) return;
            if (nuevos != null) MandarAltas(nuevos);
            if (idos != null) Avisar(E.Bajas, w => { w.Write((ushort)idos.Count); foreach (var n in idos) w.Write(n); });
        }

        Cuerpo Alta(Cuerpo c)
        {
            c.Numero = ++siguienteNumero; c.Clave = catalogo.ClaveDe(c.T); c.Repetir = Repeticiones; c.Clip = c.ClipActual;
            cuerpos.Add(c); porNumero[c.Numero] = c; porCuerpo[c.T] = c;
            return c;
        }

        void MandarAltas(List<Cuerpo> lista) => Avisar(E.Altas, w =>
        {
            w.Write((ushort)lista.Count);
            foreach (var c in lista)
            {
                w.Write(c.Numero); w.Write(c.Clave); w.Write((byte)(c.Soldado != null ? 0 : c.Vehiculo != null ? 1 : c.Civil != null ? 2 : 3));
                w.Write(c.Civil != null ? c.Civil.Ficha.Id : c.Animal != null ? c.Animal.Ficha.Id : c.T.name);
                Escribir(w, c.T.position); w.Write(c.T.eulerAngles.y);
                if (c.Soldado != null)
                {
                    var s = c.Soldado;
                    w.Write(s.DisplayName ?? ""); w.Write((byte)s.Team); w.Write((byte)s.Role); w.Write((ushort)Mathf.Min(65535, s.Health.MaxHealth));
                    w.Write((byte)(s.Weapon != null ? s.Weapon.CurrentWeaponKind : WeaponKind.Rifle)); w.Write(EspecialDe(s)); w.Write((byte)s.Clase);
                }
                else { w.Write((ushort)Mathf.Min(65535, c.Salud.MaxHealth)); w.Write(c.Clip); }
                if (c.Vehiculo != null)
                {
                    var motor = c.Vehiculo.GetComponent<VehicleMotor>();
                    w.Write((byte)c.Vehiculo.Bando); w.Write(c.Vehiculo.TorretaCanon != null); w.Write(motor != null ? motor.VelocidadBase : 0f); w.Write(motor != null ? motor.Aceleracion : 0f);
                }
            }
        });

        byte[] Fila(Cuerpo c)
        {
            var m = new MemoryStream(20);
            using var w = new BinaryWriter(m);
            w.Write(c.Numero);
            if (c.Soldado != null)
            {
                var s = c.Soldado;
                bool remoto = CampanaEnRed.EsDeOtroJugador(s);
                int dueno = s.Brain != null && s.Brain.IsPossessedByPlayer ? s.Brain.IdDeJugador + 1 : 0;
                var f = (s.Health.IsAlive ? F.Vivo : 0) | (s.gameObject.activeInHierarchy ? F.Activo : 0) | (s.Motor.IsCrouching ? F.Agachado : 0) | (s.Motor.Corriendo ? F.Corre : 0)
                    | ((remoto ? (c.Banderas & F.Salta) != 0 : s.Motor.IsJumping) ? F.Salta : 0);
                w.Write((byte)((int)f | dueno << 5));
                EscribirCorto(w, c.T.position);
                w.Write(Angulo(c.T.eulerAngles.y));
                w.Write((ushort)Mathf.Clamp(s.Health.Current, 0, 65535));
                w.Write((byte)(s.Weapon != null ? s.Weapon.CurrentWeaponKind : WeaponKind.Rifle));
                w.Write(s.Health.MuerteDefinitiva ? MurioDeVerdad : s.RestoDeCaida < 0f ? (byte)0 : (byte)(1 + Mathf.Min(200, Mathf.CeilToInt(s.RestoDeCaida * 10f))));   // cuanto le queda para que lo levanten
            }
            else if (c.Vehiculo == null)
            {
                w.Write((byte)((c.Salud.IsAlive ? F.Vivo : 0) | (c.T.gameObject.activeInHierarchy ? F.Activo : 0)));
                EscribirCorto(w, c.T.position);
                w.Write(Angulo(c.T.eulerAngles.y));
                w.Write((ushort)Mathf.Clamp(c.Salud.Current, 0, 65535));
            }
            else
            {
                w.Write((byte)((c.Vehiculo.IsDestroyed ? 0 : F.Vivo) | (c.T.gameObject.activeInHierarchy ? F.Activo : 0)));
                EscribirCorto(w, c.T.position);
                var q = c.T.rotation; if (q.w < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                w.Write((short)(q.x * 32767f)); w.Write((short)(q.y * 32767f)); w.Write((short)(q.z * 32767f));
                w.Write((ushort)Mathf.Clamp(c.Vehiculo.Health.Current, 0, 65535));
                TurretWeapon canon = c.Vehiculo.IsDestroyed ? null : c.Vehiculo.TorretaCanon, metralleta = c.Vehiculo.IsDestroyed ? null : c.Vehiculo.TorretaMetralleta;
                w.Write((byte)((canon != null ? 1 : 0) | (metralleta != null ? 2 : 0)));
                EscribirArma(w, canon); EscribirArma(w, metralleta);
            }
            w.Flush();
            return m.ToArray();
        }

        static bool Iguales(byte[] a, byte[] b)
        {
            if (a == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        // Solo van los que cambiaron (repetidos unas fotos, por si se pierde una) mas unos pocos por turno: nadie queda viejo para siempre.
        void MandarFoto()
        {
            filas.Clear();
            for (int k = 0; k < cuerpos.Count; k++)
            {
                var c = cuerpos[k];
                if (c.T == null) continue;
                var fila = Fila(c);
                if (!Iguales(c.Ultima, fila)) { c.Ultima = fila; c.Repetir = Repeticiones; }
                bool turno = (k + cuerpos.Count - refresco) % cuerpos.Count < RefrescoPorFoto;
                if (c.Repetir <= 0 && !turno) continue;
                c.Repetir--;
                filas.Add(fila);
            }
            if (cuerpos.Count > 0) refresco = (refresco + RefrescoPorFoto) % cuerpos.Count;
            var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            w.Write(carga); w.Write((ushort)filas.Count);
            foreach (var f in filas) w.Write(f);
            w.Flush();
            var datos = m.ToArray();
            BytesMandados += datos.Length; FotosMandadas++;
            red.EnviarEstado(datos);
        }

        // Civiles y animales: que animacion llevan, solo cuando cambia.
        void MandarClips()
        {
            List<Cuerpo> cambio = null;
            foreach (var c in cuerpos)
            {
                if (c.T == null || (c.Civil == null && c.Animal == null) || c.ClipActual == c.Clip) continue;
                c.Clip = c.ClipActual; (cambio ??= new List<Cuerpo>()).Add(c);
            }
            if (cambio != null) Avisar(E.Clips, w => { w.Write((ushort)cambio.Count); foreach (var c in cambio) { w.Write(c.Numero); w.Write(c.Clip); } });
        }

        void AlDisparar(ShotFiredEvent e)
        {
            var s = ActorRegistry.FindById(e.ShooterId);
            if (s == null || s.Weapon == null) return;
            if (!red.EsAnfitrion) { DispareYo(s); return; }
            var c = DeSoldado(s);
            if (c != null) tiros.Add((c.Numero, s.Weapon.UltimaDireccion, (byte)s.Weapon.CurrentWeaponKind));
        }

        // ------------------------------------------------------------ objetivo y final
        public static bool ObjetivoActual(out string texto, out Vector3 punto)
        {
            texto = ""; punto = default;
            var guia = GuiaDeNivel.Actual;
            if (guia != null) { texto = guia.TextoObjetivo; punto = guia.PuntoObjetivo(); return !string.IsNullOrEmpty(texto); }
            if (MisionDirector.Activo)
            {
                var m = MisionDirector.Instancia;
                punto = m.PuntoObjetivoActual();
                texto = m.Fase == FaseDeMision.Infiltrar ? "LLEGUEN AL CENTRO" : m.Fase == FaseDeMision.Resistir ? $"RESISTAN EN LA PLAZA · {Mathf.CeilToInt(m.Restante)} s"
                    : m.Fase == FaseDeMision.Rescatar ? "SAQUEN AL CIVIL DEL REFUGIO" : m.Fase == FaseDeMision.Escapar ? "VUELVAN AL HELICOPTERO CON EL CIVIL" : "";
                return texto.Length > 0;
            }
            if (OperacionDirector.Activo)
            {
                var o = OperacionDirector.Instancia;
                texto = o.Fase.ToString().ToUpperInvariant();
                if (!o.GuiaPermitida(out punto)) punto = PosicionDelAnfitrion();
                return true;
            }
            return false;
        }

        static Vector3 PosicionDelAnfitrion()
        {
            var d = PlayerInputDriver.Activo;
            return d != null && d.Brain != null && d.Brain.Current != null ? d.Brain.Current.transform.position : Vector3.zero;
        }

        void MandarObjetivo()
        {
            ObjetivoActual(out string texto, out var punto);
            string firma = texto + punto.ToString("0");
            if (firma == objetivoMandado) return;
            objetivoMandado = firma;
            Avisar(E.Objetivo, w => { w.Write(texto); Escribir(w, punto); });
        }

        void MandarResultado()
        {
            var fin = GameOutcomeController.Activo;
            if (resultadoAvisado || fin == null || !fin.IsShowing) return;
            resultadoAvisado = true;
            Avisar(E.Resultado, w => { w.Write(fin.VictoriaEnPantalla); w.Write(fin.MotivoMostrado ?? ""); });
        }
    }
}
