using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Campana;
using SP.Dominio;
using SP.Tropa;
using SP.Combat;
using SP.Core;
using SP.Mision;
using SP.Niveles;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.UI;
using SP.Vida.Fauna;
using SP.Vida.Gente;

namespace SP.Red
{
    // Lado del invitado: copia el mundo del anfitrion y maneja a su soldado.
    public sealed partial class CoopDeCampana
    {
        Cuerpo miCuerpo;
        byte correccion;
        int cuadrosDesdeLaCarga;
        float relojDePedido, relojDeListo, ultimaFoto;
        bool alDia;
        string textoDelObjetivo = "";
        Vector3 puntoDelObjetivo;

        public Soldier MiSoldado => miCuerpo?.Soldado;
        public string TextoDelObjetivo => textoDelObjetivo;
        public Vector3 PuntoDelObjetivo => puntoDelObjetivo;
        public bool UsarForzado;                       // pruebas: [E] apretado sin teclado
        // Mientras copia algo del anfitrion: lo que en un invitado normalmente se pide (explosion, granada, reanimar) ahora se muestra.
        public static bool Copiando { get; private set; }
        static bool Pide => CampanaEnRed.SoyInvitado && !Copiando && Activo != null;

        // Los llaman Granada y Reanimacion. true = lo resuelve el anfitrion.
        public static void PedirGranada(Vector3 origen, Vector3 v, Soldier dueno)
        {
            if (Activo == null || Copiando || !Activo.preparada) return;
            if (Activo.red.EsAnfitrion)
            {
                var c = Activo.DeSoldado(dueno);
                if (c != null) Activo.Avisar(E.Granada, w => { w.Write(c.Numero); Escribir(w, origen); Escribir(w, v); });
            }
            else if (dueno != null && dueno == Activo.MiSoldado) Activo.Pedir(P.Granada, w => { Escribir(w, origen); Escribir(w, v); });
        }

        public static bool PedirRevivir(Soldier caido)
        {
            if (!Pide) return false;
            var c = Activo.DeSoldado(caido);
            if (c != null) Activo.Pedir(P.Revivir, w => w.Write(c.Numero));
            return true;
        }

        // Lo llama cada bala que da en un soldado. true = el dano no se cobra aca: o lo pide el invitado que tiro, o ya lo va a pedir.
        public static bool GolpeEnRed(int tirador, Soldier blanco, int dano, bool mortal)
        {
            var a = Activo;
            if (a == null || !a.preparada) return false;
            if (a.red.EsAnfitrion)
            {
                for (int j = 1; j < a.invitados.Length; j++) { var s = a.invitados[j]?.Suyo?.Soldado; if (s != null && s.Id == tirador) return true; }
                return false;
            }
            var c = a.miCuerpo != null && a.miCuerpo.Soldado != null && a.miCuerpo.Soldado.Id == tirador ? a.DeSoldado(blanco) : null;
            // Un infectado de Sal Negra no esta en la replica comun: el golpe se lo pide el capitulo.
            if (c == null && a.miCuerpo?.Soldado != null && a.miCuerpo.Soldado.Id == tirador && SP.Zombis.Infectado.De(blanco) is var bicho && bicho != null)
                SP.Zombis.SalNegraDirector.Activo?.PedirGolpe(bicho, dano, mortal);
            if (c == null || !blanco.Health.IsAlive) return true;
            c.MiGolpe = Ahora;
            a.Pedir(P.Golpe, w => { w.Write(c.Numero); w.Write((ushort)Mathf.Clamp(dano, 0, 65535)); w.Write(mortal); });
            return true;
        }

        void PrepararInvitado(Scene nueva)
        {
            cuadrosDesdeLaCarga = 0; relojDeListo = 0f; ultimaFoto = 0f; alDia = false;
            textoDelObjetivo = "";
            // Corre despues de los Awake y antes de los Start: los directores no llegan a arrancar.
            foreach (var raiz in nueva.GetRootGameObjects())
                foreach (var m in raiz.GetComponentsInChildren<MonoBehaviour>(true))
                    if (m is IModoEnRed && MisionActiva.Actual == null) continue;   // el modo se prepara solo para mostrar lo que le mandan
                    else if (m is MisionDirector || m is OperacionDirector || m is DirectorDeNivelBase || m is BattleManager) m.enabled = false;
            escuchas.Add(EventBus.Instance.Subscribe<MeleeAttackEvent>(e =>
            {
                if (miCuerpo != null && miCuerpo.Soldado != null && e.AttackerId == miCuerpo.Soldado.Id) Pedir(P.Cuchillo, null);
            }));
            if (Application.isPlaying) ObjectiveDiamondMarker.Crear(() => puntoDelObjetivo);
        }

        void PasoDeInvitado(float dt)
        {
            if (++cuadrosDesdeLaCarga < 3) return;
            if (!alDia)
            {
                relojDeListo -= dt;
                if (relojDeListo <= 0f) { relojDeListo = 3f; Pedir(P.Listo, null); }
                return;
            }
            if (miAsiento == SP.Vehicles.VehicleSeatRole.Driver && MiVehiculo != null && MiVehiculo.TryGetComponent<SP.Vehicles.VehicleBrain>(out var solo)) solo.Tick(Time.deltaTime);   // conduccion automatica
            var driver = PlayerInputDriver.Activo;
            var actual = driver != null && driver.Brain != null ? driver.Brain.Current : null;
            if (miCuerpo == null || actual == null) return;
            // Murio y la camara paso a otro aliado: se avisa con el numero nuevo y el anfitrion lo entrega (o lo devuelve).
            if (actual != miCuerpo.Soldado) { var c = DeSoldado(actual); if (c != null) miCuerpo = c; }
            relojDePedido += dt;
            if (relojDePedido < TicDePedido) return;
            relojDePedido = Mathf.Min(relojDePedido - TicDePedido, TicDePedido);
            var s = miCuerpo.Soldado;
            var rig = driver.Rig;
            Pedir(P.Estado, w =>
            {
                w.Write(miCuerpo.Numero); w.Write(correccion);
                Escribir(w, s.transform.position); w.Write(s.transform.eulerAngles.y); w.Write(rig != null ? rig.Pitch : 0f);
                w.Write((byte)((s.Motor.IsCrouching ? F.Agachado : 0) | (s.Motor.Corriendo ? F.Corre : 0) | (s.Motor.IsJumping ? F.Salta : 0)));
                w.Write((byte)(s.Weapon != null ? s.Weapon.CurrentWeaponKind : WeaponKind.Rifle));
                w.Write(miVehiculo == null && (UsarForzado || KeyBindings.IsPressed(KeyBindings.Interactuar)));
                EscribirPuesto(w);
            }, false);
        }

        void DispareYo(Soldier s)
        {
            if (Copiando || miCuerpo == null || s != miCuerpo.Soldado) return;
            TirosPedidos++;
            Pedir(P.Tiro, w => { w.Write((byte)s.Weapon.CurrentWeaponKind); Escribir(w, s.Weapon.UltimaBoca); Escribir(w, s.Weapon.UltimaDireccion); });
        }

        // Los demas se mueven entre la foto anterior y la ultima.
        void CierreDeInvitado(float dt)
        {
            var camara = CamaraPrincipal.Actual;
            for (int k = cuerpos.Count - 1; k >= 0; k--)
            {
                var c = cuerpos[k];
                if (c.T == null) { cuerpos.RemoveAt(k); porNumero.Remove(c.Numero); continue; }
                if (!c.ConFoto || c == miCuerpo) continue;
                if (c == miVehiculo && miAsiento == SP.Vehicles.VehicleSeatRole.Driver) { GirarArmas(c, dt); continue; }
                if (c.Soldado != null && c.Soldado.Brain != null && c.Soldado.Brain.MontadoEnVehiculo && !c.Soldado.gameObject.activeSelf) continue;
                c.Avance = Mathf.Min(1f, c.Avance + dt / c.Duracion);
                var antes = c.T.position;
                c.T.SetPositionAndRotation(Vector3.LerpUnclamped(c.Desde, c.Hasta, c.Avance), Quaternion.Slerp(c.GiroDesde, c.GiroHasta, c.Avance));
                if (c.Vehiculo != null) GirarArmas(c, dt);
                if (c.Civil == null && c.Animal == null) continue;
                bool cerca = camara == null || (camara.transform.position - c.T.position).sqrMagnitude < PobladorDeMision.RadioDeActividad * PobladorDeMision.RadioDeActividad;
                if (c.T.gameObject.activeSelf != cerca) c.T.gameObject.SetActive(cerca);
                if (!cerca) continue;
                if (c.Civil != null) c.Civil.MostrarReplica(c.Clip, Vector3.Distance(antes, c.T.position), dt);
                else if (c.Animal != null) c.Animal.MostrarReplica(c.Clip, Vector3.Distance(antes, c.T.position), dt);
            }
        }

        // ------------------------------------------------------------ avisos
        void AtenderEvento(byte[] datos)
        {
            try
            {
                using var r = new BinaryReader(new MemoryStream(datos));
                var tipo = (E)r.ReadByte();
                byte deCarga = r.ReadByte();
                if (tipo == E.Escena)
                {
                    if (deCarga == carga) return;
                    carga = deCarga; preparada = false;
                    if (!Application.isPlaying) return;   // comprobaciones: la escena la abren ellas
                    int numeroDeMision = r.ReadInt16(); string cual = TextoDeRed.Leer(r);
                    SP.Horda.HordaActiva.Elegir(numeroDeMision == SupervivenciaEnElMapa ? cual : null);
                    MisionActiva.Elegir(Libreta.Por(numeroDeMision));
                    SceneLoader.CargarDirecto(cual);
                    return;
                }
                if (deCarga != carga || !preparada) return;
                Copiando = true;
                Atender(tipo, r);
            }
            catch (Exception e) when (EsDeLectura(e)) { Debug.LogWarning("[Red] aviso ilegible: " + e.Message); }
            finally { Copiando = false; }
        }

        void Atender(E tipo, BinaryReader r)
        {
            switch (tipo)
            {
                case E.Altas:
                    int n = r.ReadUInt16();
                    for (int k = 0; k < n; k++) DarDeAlta(r);
                    alDia = true;
                    break;
                case E.Bajas:
                    int b = r.ReadUInt16();
                    for (int k = 0; k < b; k++)
                        if (porNumero.TryGetValue(r.ReadUInt16(), out var ido) && ido.T != null) { if (ido == miCuerpo) miCuerpo = null; ido.T.gameObject.SetActive(false); if (Application.isPlaying) Destroy(ido.T.gameObject); else DestroyImmediate(ido.T.gameObject); }
                    break;
                case E.Cambios: catalogo.Aplicar(r); break;
                case E.Tiros:
                    int tirosDados = r.ReadByte();
                    for (int k = 0; k < tirosDados; k++)
                    {
                        ushort quien = r.ReadUInt16(); var arma = (WeaponKind)r.ReadByte();
                        var dir = new Vector3(r.ReadSByte(), r.ReadSByte(), r.ReadSByte());
                        if (!porNumero.TryGetValue(quien, out var c) || c == miCuerpo || c.Soldado == null || c.Soldado.Weapon == null || !c.T.gameObject.activeInHierarchy || dir == Vector3.zero) continue;
                        Equipar(c.Soldado, arma);
                        c.Soldado.Weapon.DispararReplicado(null, dir.normalized);
                    }
                    break;
                case E.Explosion:
                    Vector3 punto = Leer(r); float radio = r.ReadSingle();
                    Projectile.ExplodeAt(punto, radio, 0, -1, null, null, 1f, null, false, (TipoDeExplosion)r.ReadByte());
                    break;
                case E.Granada:
                    if (porNumero.TryGetValue(r.ReadUInt16(), out var tira) && tira != miCuerpo && tira.Soldado != null) Granada.Lanzar(Leer(r), Leer(r), tira.Soldado);
                    break;
                case E.Clips:
                    int clips = r.ReadUInt16();
                    for (int k = 0; k < clips; k++) { ushort de = r.ReadUInt16(); string clip = TextoDeRed.Leer(r); if (porNumero.TryGetValue(de, out var v)) v.Clip = clip; }
                    break;
                case E.Turno:
                    if (r.ReadByte() != red.JugadorLocal) return;
                    ushort mio = r.ReadUInt16(); byte cual = r.ReadByte(); Vector3 donde = Leer(r); float rumbo = r.ReadSingle();
                    if (porNumero.TryGetValue(mio, out var nuevo)) Tomar(nuevo, cual, donde, rumbo);
                    break;
                case E.Corregir:
                    if (r.ReadByte() != red.JugadorLocal || miCuerpo == null) return;
                    correccion = r.ReadByte();
                    miCuerpo.T.SetPositionAndRotation(Leer(r), Quaternion.Euler(0f, r.ReadSingle(), 0f));
                    miCuerpo.Soldado.Motor.ResetMotionState();
                    break;
                case E.Asientos: AplicarAsientos(r); break;
                case E.Canon: MostrarCanon(r); break;
                case E.CorregirVehiculo:
                    if (r.ReadByte() != red.JugadorLocal) return;
                    correccion = r.ReadByte();
                    if (porNumero.TryGetValue(r.ReadUInt16(), out var auto) && auto.T != null) auto.T.SetPositionAndRotation(Leer(r), Quaternion.Euler(0f, r.ReadSingle(), 0f));
                    break;
                case E.Modo: EstadosDeModo++; ModoEnRed.Actual?.Leer(r); break;
                case E.ModoAviso: ModoEnRed.Actual?.Aviso(r); break;
                case E.Objetivo:
                    string texto = TextoDeRed.Leer(r); puntoDelObjetivo = Leer(r);
                    if (texto != textoDelObjetivo)
                    {
                        textoDelObjetivo = texto;
                        AvisoUnico.Fijo("coop_objetivo", texto.Length > 0 ? texto : null);
                    }
                    break;
                case E.Resultado:
                    bool victoria = r.ReadBoolean(); string motivo = TextoDeRed.Leer(r);
                    AvisoUnico.Fijo("coop_objetivo", null);
                    ResultadoRecibido = victoria ? "victoria" : "derrota";
                    var fin = GameOutcomeController.Activo;
                    if (fin == null) break;
                    if (victoria) fin.ShowVictory(); else fin.ShowDefeat(motivo);
                    break;
            }
        }

        public string ResultadoRecibido { get; private set; } = "";

        void Tomar(Cuerpo c, byte cual, Vector3 donde, float rumbo)
        {
            correccion = cual;
            var driver = PlayerInputDriver.Activo;
            var s = c.Soldado;
            if (driver == null || driver.Brain == null || s == null) return;
            if (c == miCuerpo && driver.Brain.Current == s) return;
            if (!s.Health.IsAlive) return;
            c.T.SetPositionAndRotation(donde, Quaternion.Euler(0f, rumbo, 0f));
            s.Motor.ResetMotionState();
            if (driver.Brain.Current != s && !PossessionService.Swap(driver.Brain, s)) return;
            miCuerpo = c;
            if (driver.Rig != null)
            {
                driver.Rig.SetMode(SP.CameraSystem.ControlMode.Fps);
                driver.Rig.ResetPitch();
                driver.Rig.FollowOverShoulder(s.transform);
            }
            GameLog.Line($"[Red] manejas a {s.DisplayName}");
            AlertQueue.Push($"MANEJAS A {s.DisplayName.ToUpperInvariant()}", AlertPriority.Alta, 3f);
        }

        // ------------------------------------------------------------ cuerpos
        void DarDeAlta(BinaryReader r)
        {
            ushort numero = r.ReadUInt16(); int clave = r.ReadInt32(); byte clase = r.ReadByte(); bool soldado = clase == 0;
            string nombre = TextoDeRed.Leer(r); Vector3 lugar = Leer(r); float rumbo = r.ReadSingle();
            string mostrado = ""; TeamId bando = TeamId.Enemy; RoleType rol = RoleType.Enemy; WeaponKind arma = WeaponKind.Rifle; byte especial = 0; var claseDeTropa = ClaseDeTropa.SinDefinir;
            if (soldado) mostrado = TextoDeRed.Leer(r);
            if (soldado) { bando = (TeamId)r.ReadByte(); rol = (RoleType)r.ReadByte(); }
            int vida = r.ReadUInt16();
            string clip = "";
            if (soldado) { arma = (WeaponKind)r.ReadByte(); especial = r.ReadByte(); claseDeTropa = (ClaseDeTropa)r.ReadByte(); } else clip = TextoDeRed.Leer(r);
            TeamId deQuien = TeamId.Player; bool conCanon = true; float velocidad = 0f, aceleracion = 0f;
            if (clase == 1) { deQuien = (TeamId)r.ReadByte(); conCanon = r.ReadBoolean(); velocidad = r.ReadSingle(); aceleracion = r.ReadSingle(); }
            if (porNumero.ContainsKey(numero)) return;   // ya la tenia: el alta general se repite cuando entra otro

            var t = clave != 0 ? catalogo.Buscar(clave) : null;
            var c = new Cuerpo { Numero = numero, Clave = clave, Clip = clip };
            if (soldado)
            {
                var s = t != null ? t.GetComponent<Soldier>() : null;
                if (s == null) s = Clonar(MoldeDeSoldado(bando, rol), lugar, rumbo);
                if (s == null) { Debug.LogWarning($"[Red] sin molde para {nombre} ({bando}, {rol})"); return; }
                bool deEscena = t != null;
                s.gameObject.name = nombre;
                s.Clase = claseDeTropa;
                if (!deEscena || s.DisplayName != mostrado || s.Team != bando || s.Role != rol) s.Configure(mostrado, bando, rol, vida);
                s.Bootstrap();
                if (s.Weapon != null && ProjectilePool.Activo != null) s.Weapon.SetPool(ProjectilePool.Activo);
                if (especial > 0 && especial <= Especiales.Count && Especiales[especial - 1].tiene(s) == null) { Especiales[especial - 1].poner(s); s.gameObject.name = nombre; }
                if (!deEscena) FabricaDeSoldados.Equipar(s);
                s.Health.Initialize(s.Id, vida);
                Equipar(s, arma);
                c.Soldado = s; t = s.transform;
            }
            else if (clase >= 2)
            {
                var giro = Quaternion.Euler(0f, rumbo, 0f);
                var go = clase == 2 ? (gente ??= new FabricaCiviles()).Crear(nombre, lugar, giro) : (fauna ??= new FabricaAnimales()).Crear(nombre, lugar, giro);
                if (go == null) return;
                t = go.transform;
                if (clase == 2) { c.Civil = go.GetComponent<CivilVida>(); c.Civil.AutoPaso = false; c.Civil.Salud.Initialize(c.Civil.Salud.ActorId, vida); }
                else { c.Animal = go.GetComponent<AnimalVida>(); c.Animal.Manual = true; c.Animal.Vida.Initialize(c.Animal.Vida.ActorId, vida); }
            }
            else
            {
                var v = t != null ? t.GetComponent<SP.Vehicles.Vehicle>() : null;
                if (v == null) v = ClonarVehiculo(nombre, lugar, rumbo);
                if (v == null) return;
                v.Health.Initialize(v.Health.ActorId, vida);
                if (!conCanon) v.QuitarCanon();
                if (v.Bando != deQuien) { if (deQuien == TeamId.Enemy) v.AsignarBando(TeamId.Enemy, new Color(0.55f, 0.13f, 0.11f)); else v.MarcarBando(deQuien); }
                if (velocidad > 0f && v.TryGetComponent<SP.Vehicles.VehicleMotor>(out var motor)) motor.Configurar(velocidad, aceleracion);
                if (v.TryGetComponent<Rigidbody>(out var cuerpoFisico)) cuerpoFisico.isKinematic = true;
                c.Vehiculo = v; t = v.transform;
            }
            c.T = t;
            cuerpos.Add(c); porNumero[numero] = c; porCuerpo[t] = c;
        }

        // Leen Resources: no pueden crearse en el constructor (en el Editor revienta y el componente queda a medias).
        FabricaCiviles gente; FabricaAnimales fauna;

        static GameObject MoldeDeSoldado(TeamId bando, RoleType rol)
        {
            var delModo = rol != RoleType.Civilian ? ModoEnRed.Actual?.Molde(bando, false) : null;
            if (delModo != null) return delModo;
            if (rol == RoleType.Civilian && MisionDirector.Instancia != null && MisionDirector.Instancia.PrefabDeCivil != null) return MisionDirector.Instancia.PrefabDeCivil;
            if (bando == TeamId.Enemy)
            {
                if (MisionDirector.Instancia != null && MisionDirector.Instancia.PrefabDeEnemigo != null) return MisionDirector.Instancia.PrefabDeEnemigo;
                foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    var d = raiz.GetComponentInChildren<DirectorDeNivelBase>(true);
                    if (d != null && d.prefabEnemigo != null) return d.prefabEnemigo;
                }
            }
            foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                var d = bando == TeamId.Player ? raiz.GetComponentInChildren<DominioDirector>(true) : null;
                if (d != null && d.prefabAliado != null) return d.prefabAliado;
            }
            Soldier respaldo = null;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != bando || EspecialDe(s) != 0) continue;
                if (s.Role == rol) return s.gameObject;
                respaldo = s;
            }
            return respaldo != null ? respaldo.gameObject : null;
        }

        static Soldier Clonar(GameObject molde, Vector3 lugar, float rumbo)
        {
            if (molde == null) return null;
            var go = Instantiate(molde, lugar, Quaternion.Euler(0f, rumbo, 0f));
            go.SetActive(true);
            return go.GetComponent<Soldier>();
        }

        static SP.Vehicles.Vehicle ClonarVehiculo(string nombre, Vector3 lugar, float rumbo)
        {
            var delModo = ModoEnRed.Actual?.Molde(TeamId.Player, true);
            if (delModo != null)
            {
                var copia = Instantiate(delModo, lugar, Quaternion.Euler(0f, rumbo, 0f));
                copia.name = nombre; copia.SetActive(true);
                return copia.GetComponent<SP.Vehicles.Vehicle>();
            }
            string raizDelNombre = nombre.Split('(', '_')[0];
            SP.Vehicles.Vehicle molde = null;
            foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var v in raiz.GetComponentsInChildren<SP.Vehicles.Vehicle>(true))
                    if (molde == null || v.name.StartsWith(raizDelNombre)) molde = v;
            if (molde == null) return null;
            var go = Instantiate(molde.gameObject, lugar, Quaternion.Euler(0f, rumbo, 0f));
            go.name = nombre; go.SetActive(true);
            return go.GetComponent<SP.Vehicles.Vehicle>();
        }

        // ------------------------------------------------------------ foto
        void AtenderFoto(byte[] datos, uint numero)
        {
            if (!preparada || !alDia) return;
            try
            {
                Copiando = true;
                using var r = new BinaryReader(new MemoryStream(datos));
                if (r.ReadByte() != carga) return;
                float ahora = Ahora;
                if (ultimaFoto > 0f && FotosRecibidas > 20) RetrasoMaximo = Mathf.Max(RetrasoMaximo, ahora - ultimaFoto);
                ultimaFoto = ahora; FotosRecibidas++;
                int n = r.ReadUInt16();
                for (int k = 0; k < n; k++) AplicarFila(r, ahora);
            }
            catch (Exception e) when (EsDeLectura(e)) { Debug.LogWarning("[Red] foto ilegible: " + e.Message); }
            finally { Copiando = false; }
        }

        void AplicarFila(BinaryReader r, float ahora)
        {
            ushort numero = r.ReadUInt16();
            if (!porNumero.TryGetValue(numero, out var c)) throw new IOException("cuerpo sin alta " + numero);   // el alta viaja aparte: el resto llega en la foto que sigue
            byte bits = r.ReadByte();
            var f = (F)(bits & 31); int dueno = (bits >> 5) - 1;
            Vector3 lugar = LeerCorto(r);
            Quaternion giro;
            if (c.Soldado != null || c.Vehiculo == null) giro = Quaternion.Euler(0f, Angulo(r.ReadUInt16()), 0f);
            else
            {
                float x = r.ReadInt16() / 32767f, y = r.ReadInt16() / 32767f, z = r.ReadInt16() / 32767f;
                giro = new Quaternion(x, y, z, Mathf.Sqrt(Mathf.Max(0f, 1f - x * x - y * y - z * z)));
            }
            int vida = r.ReadUInt16();
            if (c.Vehiculo != null)
            {
                byte armas = r.ReadByte();
                c.ConCanon = (armas & 1) != 0; c.ConMetralleta = (armas & 2) != 0;
                if (c.ConCanon) c.GiroCanon = Quaternion.Euler(r.ReadByte() / 255f * 360f, Angulo(r.ReadUInt16()), 0f);
                if (c.ConMetralleta) c.GiroMetralleta = Quaternion.Euler(r.ReadByte() / 255f * 360f, Angulo(r.ReadUInt16()), 0f);
            }
            var arma = c.Soldado != null ? (WeaponKind)r.ReadByte() : WeaponKind.Rifle;
            byte caida = c.Soldado != null ? r.ReadByte() : (byte)0;
            if (c.T == null) return;

            bool primera = !c.ConFoto || (lugar - c.T.position).sqrMagnitude > 64f;
            c.Desde = primera ? lugar : c.T.position; c.GiroDesde = primera ? giro : c.T.rotation;
            c.Hasta = lugar; c.GiroHasta = giro;
            c.Duracion = Mathf.Clamp(ahora - c.UltimaFoto, TicDeFoto, 0.15f);
            c.UltimaFoto = ahora; c.Avance = 0f; c.ConFoto = true; c.Banderas = f;

            // Los seres se duermen lejos de la camara de cada uno, no de la del anfitrion (CierreDeInvitado).
            bool activo = (f & F.Activo) != 0;
            bool montado = c.Soldado != null && c.Soldado.Brain != null && c.Soldado.Brain.MontadoEnVehiculo;   // de eso se ocupa AplicarAsientos
            if ((c.Soldado != null || c.Vehiculo != null) && !(montado && c == miCuerpo) && c.T.gameObject.activeSelf != activo) c.T.gameObject.SetActive(activo);
            if (c.Vehiculo != null) { c.Vehiculo.ReplicarVida(vida); return; }
            if (c.Soldado == null) { c.Salud.Replicar(vida); return; }

            var s = c.Soldado;
            CopiarVida(s, vida, ahora - c.MiGolpe < 1.5f && miCuerpo != null && miCuerpo.Soldado != null ? miCuerpo.Soldado.Id : -1);
            s.RestoDeCaida = caida == 0 || caida == MurioDeVerdad ? -1f : (caida - 1) / 10f;
            if (caida == MurioDeVerdad && !s.Health.MuerteDefinitiva && !s.Health.IsAlive) { s.Health.MorirDeVerdad(); CaidasDeTropa.Anunciar(s); }
            if (c == miCuerpo) return;
            s.Motor.SetCrouching((f & F.Agachado) != 0);
            s.Motor.SetRunning((f & F.Corre) != 0);
            Equipar(s, arma);
            if (s.Brain == null) return;
            bool deOtro = dueno >= 0 && dueno != red.JugadorLocal;
            s.Brain.IdDeJugador = deOtro ? dueno : IdsDeJugador.Local;
            var driver = PlayerInputDriver.Activo;
            if (driver == null || driver.Brain == null || driver.Brain.Current != s) s.Brain.IsPossessedByPlayer = deOtro;
        }

        // La vida la decide el anfitrion, pero aca tienen que salir los mismos avisos que en una partida normal: golpe, caida, cura, vuelta a la vida.
        static void CopiarVida(Soldier s, int vida, int deQuien)
        {
            var h = s.Health;
            int antes = h.Current;
            if (vida == antes) return;
            if (antes <= 0) Reanimacion.Ejecutar(s);
            if (vida > h.MaxHealth) h.EscalarMaximo(vida, 1f);   // la dificultad pudo subirle el tope despues del alta
            h.Replicar(vida);
            var bus = EventBus.Instance;
            if (vida > antes) { if (antes > 0) bus.Publish(new HealedEvent(s.Id, vida - antes, vida)); return; }
            bus.Publish(new DamageTakenEvent(s.Id, deQuien, antes - vida, vida));
            if (vida <= 0) bus.Publish(new EntityDiedEvent(s.Id));
        }
    }
}
