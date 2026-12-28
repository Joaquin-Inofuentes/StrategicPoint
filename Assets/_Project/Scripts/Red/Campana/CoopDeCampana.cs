using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Campana;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Operacion;
using SP.Player;
using SP.Vehicles;
using SP.Vida.Fauna;
using SP.Vida.Gente;

namespace SP.Red
{
    // Cooperativo de la campana sobre SesionEnRed. El anfitrion juega la mision de siempre (directores, IA, dano) y manda lo que se ve; el
    // invitado carga la misma escena sin directores ni IA, copia ese mundo y maneja a UN soldado: su movimiento lo decide su maquina (se siente
    // inmediato) y el anfitrion lo revisa; tiros, granadas, cuchillo, reanimar y [E] se piden y los resuelve el anfitrion.
    // Vive entre escenas: si el anfitrion cambia de escena (siguiente acto, reintentar) los invitados lo siguen.
    [DefaultExecutionOrder(-300)]
    public sealed partial class CoopDeCampana : MonoBehaviour
    {
        public const float TicDeFoto = 1f / 20f, TicDePedido = 1f / 30f;
        const string Menu = "SC_MainMenu";
        const float PorMetro = 50f;   // 2 cm; alcanza hasta 655 m del centro

        public enum E : byte { Escena, Altas, Bajas, Cambios, Tiros, Explosion, Granada, Clips, Turno, Objetivo, Resultado, Corregir, Asientos, Canon, CorregirVehiculo, Modo, ModoAviso }
        public enum P : byte { Listo, Estado, Tiro, Granada, Cuchillo, Revivir, Golpe, Orden, OrdenDeVehiculo, Asiento, Canon, Modo }
        [Flags] enum F : byte { Vivo = 1, Activo = 2, Agachado = 4, Corre = 8, Salta = 16 }   // los 3 bits altos: dueno + 1

        sealed class Cuerpo
        {
            public ushort Numero;
            public int Clave;
            public Transform T;
            public Soldier Soldado;
            public Vehicle Vehiculo;
            public CivilVida Civil;
            public AnimalVida Animal;
            public string Clip = "";
            public float MiGolpe = -10f;   // invitado: cuando le pegue por ultima vez
            public Health Salud => Soldado != null ? Soldado.Health : Vehiculo != null ? Vehiculo.Health : Civil != null ? Civil.Salud : Animal.Vida;
            public string ClipActual => Civil != null ? Civil.ClipActual : Animal != null ? Animal.Clip : "";
            public byte[] Ultima;       // anfitrion: lo ultimo mandado
            public int Repetir;         // cuadros que todavia se manda aunque no cambie
            public Vector3 Desde, Hasta;
            public Quaternion GiroDesde, GiroHasta;
            public float Avance = 1f, Duracion = TicDeFoto, UltimaFoto;
            public bool ConFoto;
            public F Banderas;
            public ushort[] Sentados;   // vehiculos: quien va en cada asiento
            public bool ConCanon, ConMetralleta;
            public Quaternion GiroCanon, GiroMetralleta;
        }

        public static CoopDeCampana Activo { get; private set; }
        public static string UltimoMotivo { get; private set; } = "";

        SesionEnRed red;
        CatalogoDeEscena catalogo;
        readonly Dictionary<ushort, Cuerpo> porNumero = new Dictionary<ushort, Cuerpo>();
        readonly Dictionary<Transform, Cuerpo> porCuerpo = new Dictionary<Transform, Cuerpo>();
        readonly List<Cuerpo> cuerpos = new List<Cuerpo>();
        readonly List<IDisposable> escuchas = new List<IDisposable>();
        string escena = "";
        byte carga;           // numero de carga de escena: lo que llega de la anterior se ignora
        bool preparada, cerrando;

        // Para las pruebas y el panel de red.
        public SesionEnRed Red => red;
        public CatalogoDeEscena Catalogo => catalogo;
        public int CuerposReplicados => cuerpos.Count;
        public long BytesMandados { get; private set; }
        public int FotosMandadas { get; private set; }
        public int FotosRecibidas { get; private set; }
        public float RetrasoMaximo { get; private set; }     // invitado: mayor espera entre fotos
        public int TirosPedidos { get; private set; }        // invitado: mandados; anfitrion: aceptados
        public int TirosRechazados { get; private set; }
        public int Correcciones { get; private set; }
        public bool Jugando => preparada && (red.EsAnfitrion || miCuerpo != null || (alDia && ModoEnRed.Actual != null && !ModoEnRed.Actual.ConSoldado));
        public string Poblacion
        {
            get
            {
                int s = 0, e = 0, v = 0, c = 0, a = 0;
                foreach (var x in cuerpos) if (x.Civil != null) c++; else if (x.Animal != null) a++; else if (x.Vehiculo != null) v++; else if (x.Soldado != null && x.Soldado.Team == TeamId.Enemy) e++; else s++;
                return $"{cuerpos.Count} cuerpos: {s} propios, {e} enemigos, {v} vehiculos, {c} civiles, {a} animales";
            }
        }
        public int CargaActual => carga;
        static float Ahora => Application.isPlaying ? Time.unscaledTime : relojDeEditor;   // fuera de Play el reloj de Unity no avanza
        static float relojDeEditor = 100f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Activo = null; UltimoMotivo = ""; }

        // Lo llama la sala cuando la partida empieza (en todas las maquinas).
        public static CoopDeCampana Iniciar()
        {
            if (Activo != null) Destroy(Activo.gameObject);
            var c = Armar(Sesion.Red);
            DontDestroyOnLoad(c.gameObject);
            SceneManager.sceneLoaded += c.AlCargar;
            Application.runInBackground = true;
            while (c.red.Eventos.Count > 0) c.AtenderEvento(c.red.Eventos.Dequeue());   // lo que llego junto con el comienzo
            if (c.red.EsAnfitrion) { MisionActiva.Elegir(CampanaEnRed.Mision(c.red.Capitulo)); SP.Horda.HordaActiva.Elegir(CampanaEnRed.MapaDeHorda(c.red.Capitulo)); SceneLoader.CargarDirecto(CampanaEnRed.Escena(c.red.Capitulo)); }
            return c;
        }

        // Sin cargar escenas: tambien lo usan las comprobaciones del Editor, que llaman a AbrirEscena, Cuadro y Desarmar a mano.
        public static CoopDeCampana Armar(SesionEnRed sesion)
        {
            var c = new GameObject("CoopDeCampana").AddComponent<CoopDeCampana>();
            Activo = c;
            c.red = sesion;
            c.red.EsperaParaCortar = SesionEnRed.SilencioAlCargar;
            UltimoMotivo = "";
            c.red.AlRecibirEvento = c.AtenderEvento;
            c.red.AlRecibirEstado = c.AtenderFoto;
            c.red.AlRecibirPedido = (j, d) => { try { c.AtenderPedido(j, d); } catch (Exception e) when (EsDeLectura(e)) { Debug.LogWarning("[Red] pedido ilegible: " + e.Message); } };
            c.red.AlEntrar = c.Entro;
            c.red.AlSalir = c.Salio;
            GameLog.Line($"[Red] empieza la campana en cooperativo, puesto {c.red.JugadorLocal}");
            return c;
        }

        public void AbrirEscena(Scene escena) => AlCargar(escena, LoadSceneMode.Single);
        public void Cuadro(float dt)
        {
            relojDeEditor += dt;
            Update_(dt);
            if (cerrando || !preparada) return;
            if (red.EsAnfitrion) CierreDeAnfitrion(dt); else CierreDeInvitado(dt);
        }
        public void Desarmar() { OnDestroy(); DestroyImmediate(gameObject); }

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= AlCargar;
            DejarDeEscuchar();
            if (Activo == this) Activo = null;
        }

        void AlCargar(Scene nueva, LoadSceneMode modo)
        {
            if (modo != LoadSceneMode.Single || cerrando) return;
            preparada = false;
            miCuerpo = miVehiculo = null; miAsiento = null; modoMandado = null; relojDeModo = 0f;
            cuerpos.Clear(); porNumero.Clear(); porCuerpo.Clear();
            DejarDeEscuchar();
            if (nueva.name == SceneLoader.EscenaDeCarga) return;
            if (nueva.name == Menu) { Irse("Saliste de la partida"); return; }
            escena = nueva.name;
            catalogo = new CatalogoDeEscena(nueva);
            var bus = EventBus.Instance;
            escuchas.Add(bus.Subscribe<ShotFiredEvent>(AlDisparar));
            SP.Vehicles.TurretWeapon.AlTirar = AlTirarCanon;
            if (red.EsAnfitrion) PrepararAnfitrion(); else PrepararInvitado(nueva);
            preparada = true;
        }

        void DejarDeEscuchar()
        {
            foreach (var e in escuchas) e.Dispose();
            escuchas.Clear();
            Projectile.AlExplotar = null;
            SP.Vehicles.TurretWeapon.AlTirar = null;
        }

        void Irse(string motivo)
        {
            if (cerrando) return;
            cerrando = true;
            UltimoMotivo = string.IsNullOrEmpty(red.Motivo) ? motivo : red.Motivo;
            GameLog.Line("[Red] fin del cooperativo: " + UltimoMotivo);
            Sesion.Cerrar();
            Destroy(gameObject);
        }

        void Update() => Update_(Time.unscaledDeltaTime);

        void Update_(float dt)
        {
            if (cerrando) return;
            red.Paso(dt);
            if (red.Estado == EstadoDeSala.Terminada)
            {
                bool enMenu = SceneManager.GetActiveScene().name == Menu;
                Irse("Se corto la partida");
                if (!enMenu) SceneLoader.CargarDirecto(Menu);
                return;
            }
            if (!preparada) return;
            if (red.EsAnfitrion) PasoDeAnfitrion(dt); else PasoDeInvitado(dt);
        }

        // Pruebas: "ms;carga;numero;x;y;z;vida;activo" de cada cuerpo.
        public void Muestra(System.Text.StringBuilder a, long ms)
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var c in cuerpos)
            {
                if (c.T == null) continue;
                var p = c.T.position;
                int vida = c.Salud.Current;
                a.Append(ms).Append(';').Append(carga).Append(';').Append(c.Numero).Append(';').Append(p.x.ToString("0.00", ci)).Append(';').Append(p.y.ToString("0.00", ci)).Append(';').Append(p.z.ToString("0.00", ci))
                    .Append(';').Append(vida).Append(';').Append(!c.T.gameObject.activeInHierarchy ? 0 : c == miCuerpo ? 2 : 1).Append('\n');
            }
        }

        // Despues de que todos se movieron.
        [DefaultExecutionOrder(20000)]
        sealed class Tarde : MonoBehaviour
        {
            public CoopDeCampana Dueno;
            void LateUpdate()
            {
                if (Dueno.cerrando || !Dueno.preparada) return;
                if (Dueno.red.EsAnfitrion) Dueno.CierreDeAnfitrion(Time.unscaledDeltaTime); else Dueno.CierreDeInvitado(Time.unscaledDeltaTime);
            }
        }

        void Awake() => gameObject.AddComponent<Tarde>().Dueno = this;

        // ------------------------------------------------------------ mensajes
        byte[] Armar(byte tipo, Action<BinaryWriter> cuerpo)
        {
            var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            w.Write(tipo); w.Write(carga); cuerpo?.Invoke(w); w.Flush();
            return m.ToArray();
        }

        void Avisar(E tipo, Action<BinaryWriter> cuerpo, bool fiable = true)
        {
            var d = Armar((byte)tipo, cuerpo);
            BytesMandados += d.Length;
            red.EnviarEvento(d, fiable);
        }

        void Pedir(P tipo, Action<BinaryWriter> cuerpo, bool fiable = true)
        {
            var d = Armar((byte)tipo, cuerpo);
            BytesMandados += d.Length;
            red.EnviarPedido(d, fiable);
        }

        static void Escribir(BinaryWriter w, Vector3 v) => CatalogoDeEscena.Escribir(w, v);
        static Vector3 Leer(BinaryReader r) => CatalogoDeEscena.LeerVector(r);

        static void EscribirCorto(BinaryWriter w, Vector3 v)
        {
            w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v.x * PorMetro), short.MinValue, short.MaxValue));
            w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v.y * PorMetro), short.MinValue, short.MaxValue));
            w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v.z * PorMetro), short.MinValue, short.MaxValue));
        }
        static Vector3 LeerCorto(BinaryReader r) => new Vector3(r.ReadInt16() / PorMetro, r.ReadInt16() / PorMetro, r.ReadInt16() / PorMetro);
        static ushort Angulo(float g) => unchecked((ushort)(long)Math.Round(g / 360.0 * 65536.0));
        static float Angulo(ushort a) => a * (360f / 65536f);

        static bool EsDeLectura(Exception e) => e is IOException || e is ArgumentException || e is IndexOutOfRangeException;

        Cuerpo DeSoldado(Soldier s) => s != null && porCuerpo.TryGetValue(s.transform, out var c) ? c : null;

        // El mismo soldado en todas las maquinas (0 / null: no esta en la replica). Los Id de ActorRegistry son de cada maquina.
        public static int NumeroDe(Soldier s) => Activo?.DeSoldado(s)?.Numero ?? 0;
        public static int NumeroDe(Vehicle v) => v != null && Activo != null && Activo.porCuerpo.TryGetValue(v.transform, out var c) ? c.Numero : 0;
        public static Vehicle VehiculoDe(int numero) => Activo != null && Activo.porNumero.TryGetValue((ushort)numero, out var c) ? c.Vehiculo : null;
        public static Soldier SoldadoDe(int numero) => Activo != null && Activo.porNumero.TryGetValue((ushort)numero, out var c) ? c.Soldado : null;

        static void Equipar(Soldier s, WeaponKind arma)
        {
            if (s.Weapon == null || s.Weapon.CurrentWeaponKind == arma) return;
            var e = WeaponCatalog.Get(arma);
            s.Weapon.EquipWeapon(arma, e.Damage, e.Cooldown, e.Color);
        }

        // Enemigos con cuerpo propio: el componente que los viste se agrega igual en el invitado.
        static readonly (string nombre, Func<Soldier, Component> tiene, Action<Soldier> poner)[] Especiales =
        {
            ("pesado", s => s.GetComponent<EnemigoPesado>(), s => EnemigoPesado.Aplicar(s)),
            ("franco", s => s.GetComponent<EnemigoFrancotirador>(), s => EnemigoFrancotirador.Aplicar(s)),
            ("escudero", s => s.GetComponent<EnemigoEscudero>(), s => EnemigoEscudero.Aplicar(s)),
            ("perro", s => s.GetComponent<PerroEnemigo>(), s => PerroEnemigo.Aplicar(s)),
            ("dron", s => s.GetComponent<EnemigoDron>(), s => EnemigoDron.Aplicar(s)),
            ("fogonero", s => s.GetComponent<EnemigoFogonero>(), s => EnemigoFogonero.Aplicar(s)),
            ("mortero", s => s.GetComponent<EnemigoMortero>(), s => EnemigoMortero.Aplicar(s)),
            ("mula", s => s.GetComponent<EnemigoMula>(), s => EnemigoMula.Aplicar(s)),
            ("oficial", s => s.GetComponent<EnemigoOficial>(), s => EnemigoOficial.Aplicar(s)),
            ("zapador", s => s.GetComponent<EnemigoZapador>(), s => EnemigoZapador.Aplicar(s)),
            Infectado(SP.Horda.EspecieDeInfectado.Salado), Infectado(SP.Horda.EspecieDeInfectado.Corredor), Infectado(SP.Horda.EspecieDeInfectado.Odre),
            Infectado(SP.Horda.EspecieDeInfectado.Campanero), Infectado(SP.Horda.EspecieDeInfectado.Coloso), Infectado(SP.Horda.EspecieDeInfectado.Anzuelo), Infectado(SP.Horda.EspecieDeInfectado.Zancudo),
        };

        static (string, Func<Soldier, Component>, Action<Soldier>) Infectado(SP.Horda.EspecieDeInfectado especie) =>
            ("infectado " + especie, s => s.TryGetComponent<SP.Horda.EnemigoInfectado>(out var i) && i.Especie == especie ? i : null, s => SP.Horda.EnemigoInfectado.Aplicar(s, especie, s.Health.MaxHealth));

        static byte EspecialDe(Soldier s)
        {
            for (int i = 0; i < Especiales.Length; i++) if (Especiales[i].tiene(s) != null) return (byte)(i + 1);
            return 0;
        }
    }
}
