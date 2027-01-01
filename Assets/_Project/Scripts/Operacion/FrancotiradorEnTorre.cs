using SP.Mensajeria;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;

namespace SP.Operacion
{
    // WP8 (#078): tiradores fijos de las torres del cuartel. Son soldados enemigos comunes (con vida, cuerpo y baja) subidos a una
    // plataforma: el cerebro normal no corre (PuestoElevado.Montar) y esto lo reemplaza. No bajan de la torre; mueren con ella.
    //   - FrancotiradorEnTorre (torre de 12 m): arma Sniper (95 de dano, 1 tiro cada 2,8 s, alcance 90 m) con telegrafia: un laser rojo
    //     sigue al blanco 1,0 s antes de cada tiro (los ultimos 0,25 s queda fijo: se puede esquivar) y despues suena el cerrojo.
    //   - ArtilleroDeTorreta (plataforma de 5 m): ametralladora, rafagas de 8 tiros y pausa de 1,4 a 2,4 s, arco de 120 grados.
    public abstract class TiradorDeTorre : MonoBehaviour
    {
        public Soldier soldado;
        public Vector3 pies;            // donde se para (sobre la plataforma)
        public float yawBase;           // hacia donde mira al empezar
        public float alcance = 90f;
        public float arcoGrados = 360f;

        protected static readonly List<TiradorDeTorre> lista = new List<TiradorDeTorre>();
        public static IReadOnlyList<TiradorDeTorre> Todos => lista;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { lista.Clear(); }

        public Soldier Objetivo { get; protected set; }
        public int Disparos { get; protected set; }
        protected float proximaBusqueda;
        bool montado;

        public bool Activo => soldado != null && soldado.gameObject.activeInHierarchy && soldado.Health != null && soldado.Health.IsAlive;

        protected virtual void Awake() { if (!lista.Contains(this)) lista.Add(this); }
        protected virtual void OnDestroy() { lista.Remove(this); }

        protected virtual void Start()
        {
            if (!Application.isPlaying || soldado == null) return;
            Montar();
        }

        protected void Montar()
        {
            if (montado) return;
            montado = true;
            PuestoElevado.Montar(soldado, pies, yawBase);
            Equipar();
        }

        protected abstract void Equipar();
        protected abstract WeaponKind ArmaEsperada { get; }
        // SoldierLook le pone al soldado el arma de su clase cuando le toca (puede ser despues de Start): se la vuelve a dar si cambio.
        protected void ReafirmarArma()
        {
            if (soldado != null && soldado.Weapon != null && soldado.Weapon.CurrentWeaponKind != ArmaEsperada) Equipar();
        }

        public Vector3 Boca
        {
            get
            {
                var w = soldado.Weapon;
                if (w != null && w.Muzzle != null) return w.Muzzle.position;
                return soldado.transform.position + Vector3.up * 0.3f + soldado.transform.forward * 0.5f;
            }
        }

        public static Vector3 Pecho(Soldier s) => s.transform.position + Vector3.up * 0.25f;

        protected bool EnArco(Vector3 hacia)
        {
            if (arcoGrados >= 359f) return true;
            hacia.y = 0f;
            if (hacia.sqrMagnitude < 0.01f) return true;
            float yaw = Mathf.Atan2(hacia.x, hacia.z) * Mathf.Rad2Deg;
            return Mathf.Abs(Mathf.DeltaAngle(yawBase, yaw)) <= arcoGrados * 0.5f;
        }

        // Blanco valido: soldado del jugador vivo y a la vista (alcance, arco y linea de tiro desde la boca hasta el pecho).
        protected bool Valido(Soldier t)
        {
            if (CinematicaDeOperacion.IntroActiva) return false;   // la cinematica inicial: nadie dispara
            if (t == null || t.Team != TeamId.Player || t.Role == RoleType.Civilian || t.Health == null || !t.Health.IsAlive) return false;
            if (!t.gameObject.activeInHierarchy) return false;
            var boca = Boca; var pecho = Pecho(t);
            var d = pecho - boca;
            if (d.sqrMagnitude > alcance * alcance) return false;
            if (!EnArco(d)) return false;
            return NavService.HayLineaDeTiro(boca, pecho, soldado.transform, t.transform);
        }

        protected Soldier Buscar()
        {
            Soldier mejor = null; float md = float.MaxValue;
            var todos = ActorRegistry.All;
            var origen = soldado.transform.position;
            for (int i = 0; i < todos.Count; i++)
            {
                var t = todos[i];
                if (t == null || t.Team != TeamId.Player) continue;
                float d = (t.transform.position - origen).sqrMagnitude;
                if (d >= md || d > alcance * alcance) continue;
                if (!Valido(t)) continue;
                md = d; mejor = t;
            }
            return mejor;
        }

        protected void Girar(Vector3 haciaPunto, float dt, float grados = 400f)
        {
            var v = haciaPunto - soldado.transform.position; v.y = 0f;
            if (v.sqrMagnitude < 0.01f) return;
            float yaw = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
            if (arcoGrados < 359f) yaw = yawBase + Mathf.Clamp(Mathf.DeltaAngle(yawBase, yaw), -arcoGrados * 0.5f, arcoGrados * 0.5f);
            float actual = soldado.transform.eulerAngles.y;
            soldado.transform.rotation = Quaternion.Euler(0f, Mathf.MoveTowardsAngle(actual, yaw, grados * dt), 0f);
        }
    }

    public class FrancotiradorEnTorre : TiradorDeTorre
    {
        public const int Dano = 95;
        public const float Cadencia = 2.8f;        // segundos entre tiros
        public const float Telegrafia = 1.0f;      // laser antes del tiro
        public const float BloqueoDeMira = 0.75f;  // desde aca el laser queda fijo
        public const float AlcanceDelTiro = 90f;
        public const float DispersionBase = 0.5f;

        enum Fase { Libre, Apuntando, Enfriando }
        Fase fase;
        float tFase, proximoCiclo, sinVista;
        Vector3 puntoFijo;
        bool cerrojoSono;
        LineRenderer laser;

        public bool LaserActivo => laser != null && laser.enabled;
        public float LaserEncendidoDesde { get; private set; } = -1f;   // Time.time en que se prendio el laser actual
        public float UltimoDisparoT { get; private set; } = -1f;
        public float LaserAntesDelUltimoTiro { get; private set; } = -1f;
        public bool Apuntando => fase == Fase.Apuntando;

        protected override void Awake() { base.Awake(); alcance = AlcanceDelTiro; arcoGrados = 360f; }

        // Bug #295: los francotiradores de azotea (FrancotiradorDeAzotea) tiran mas suave que los de las torres del cuartel.
        protected virtual int DanoDelTiro => Dano;
        protected virtual float CadenciaDelTiro => Cadencia;

        protected override WeaponKind ArmaEsperada => WeaponKind.Sniper;
        protected override void Equipar()
        {
            var w = soldado.Weapon;
            w.EquipWeapon(WeaponKind.Sniper, DanoDelTiro, CadenciaDelTiro, new Color(0.7f, 0.8f, 0.95f));
            w.ConfigurarCargador(60, 2.4f);
            if (laser == null) CrearLaser();
            PonerDestelloDeMira();
        }

        // Bug #148/#151 ("no veo al francotirador"): de lejos y de noche no se distinguia. Luz roja de la mira, siempre encendida, sobre el tirador
        // (parpadea apenas) + una luz de silueta mas fuerte (TorreDestruible.LuzDeSilueta): se lo ve desde el patio sin atravesar paredes.
        void PonerDestelloDeMira()
        {
            if (soldado == null || soldado.transform.Find("DestelloDeMira") != null) return;
            var go = new GameObject("DestelloDeMira");
            go.transform.SetParent(soldado.transform, false);
            go.transform.localPosition = new Vector3(0.12f, 1.45f, 0.55f);
            var l = go.AddComponent<Light>();
            l.type = LightType.Point; l.range = 7f; l.intensity = 3.2f; l.color = new Color(1f, 0.12f, 0.06f); l.shadows = LightShadows.None;
            var punto = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            punto.name = "DestelloDeMira_Punto";
            punto.transform.SetParent(go.transform, false);
            punto.transform.localScale = Vector3.one * 0.16f;
            SP.Core.Decorado.SinColision(punto.GetComponent<Collider>());
            var rd = punto.GetComponent<MeshRenderer>();
            matPunto = new Material(Shader.Find("Sprites/Default")) { color = new Color(1f, 0.15f, 0.08f, 1f) };
            var mat = matPunto;
            rd.sharedMaterial = mat; rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; rd.receiveShadows = false;
        }

        void CrearLaser()
        {
            var go = new GameObject("LaserDeFrancotirador");
            go.transform.SetParent(transform, false);
            laser = go.AddComponent<LineRenderer>();
            laser.positionCount = 2;
            laser.useWorldSpace = true;
            laser.startWidth = laser.endWidth = 0.06f;
            var sh = Shader.Find("Sprites/Default");
            matLaser = new Material(sh) { color = new Color(1f, 0.08f, 0.05f, 0.95f) };
            laser.sharedMaterial = matLaser;
            laser.startColor = laser.endColor = new Color(1f, 0.1f, 0.05f, 0.95f);
            laser.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            laser.receiveShadows = false;
            laser.enabled = false;
        }

        void PonerLaser(bool si)
        {
            if (laser == null) return;
            if (si && !laser.enabled) LaserEncendidoDesde = Time.time;
            laser.enabled = si;
        }

        void OnDisable() { if (laser != null) laser.enabled = false; }

        // ronda 16: los dos materiales de la mira se creaban con new Material y nadie los liberaba.
        Material matLaser, matPunto;
        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (matLaser != null) Destroy(matLaser);
            if (matPunto != null) Destroy(matPunto);
        }

        void Update()
        {
            if (!Application.isPlaying) return;
            // Bug #209: si el francotirador desaparecio del mundo (cuerpo retirado) su laser no se queda encendido apuntando a la nada.
            if (soldado == null) { if (laser != null) laser.enabled = false; return; }
            if (laser == null) return;   // la torre cayo: TorreDestruible se llevo el laser junto con la raiz
            if (!Activo) { PonerLaser(false); return; }
            ReafirmarArma();
            float dt = Time.deltaTime;
            switch (fase)
            {
                case Fase.Libre:
                    PonerLaser(false);
                    if (Time.time >= proximaBusqueda)
                    {
                        proximaBusqueda = Time.time + 0.2f;
                        Objetivo = Buscar();
                    }
                    if (Objetivo != null && Time.time >= proximoCiclo)
                    {
                        fase = Fase.Apuntando; tFase = 0f; sinVista = 0f; cerrojoSono = false;
                        puntoFijo = Pecho(Objetivo);
                        PonerLaser(true);
                    }
                    break;

                case Fase.Apuntando:
                    tFase += dt;
                    if (!Valido(Objetivo))
                    {
                        sinVista += dt;
                        if (sinVista > 0.35f) { PonerLaser(false); fase = Fase.Libre; proximoCiclo = Time.time + 0.6f; Objetivo = null; break; }
                    }
                    else sinVista = 0f;
                    if (Objetivo != null && tFase < BloqueoDeMira && sinVista <= 0f) puntoFijo = Pecho(Objetivo);
                    Girar(puntoFijo, dt);
                    var boca = Boca;
                    laser.SetPosition(0, boca);
                    laser.SetPosition(1, puntoFijo + (puntoFijo - boca).normalized * 2f);
                    if (tFase >= Telegrafia) Disparar();
                    break;

                case Fase.Enfriando:
                    tFase += dt;
                    if (!cerrojoSono && tFase >= 0.9f)
                    {
                        cerrojoSono = true;
                        Suena.ClipEn(GenericSfx.GetWeaponReload(WeaponKind.Sniper), Boca, 0.85f, 0.6f);
                    }
                    if (tFase >= CadenciaDelTiro - Telegrafia) { fase = Fase.Libre; proximoCiclo = Time.time; }
                    break;
            }
            // #257: detras de la baranda baja el tirador se agacha para cubrirse entre tiro y tiro (o sin blanco) y se para para apuntar.
            if (soldado.Motor != null) soldado.Motor.SetCrouching(fase == Fase.Enfriando ? tFase > 0.5f : (fase == Fase.Libre && Objetivo == null));
        }

        void Disparar()
        {
            float antes = Time.time - LaserEncendidoDesde;
            PonerLaser(false);
            var boca = Boca;
            var dir = (puntoFijo - boca).normalized;
            if (soldado.Weapon.TryFire(boca, dir, DispersionBase))
            {
                Disparos++;
                UltimoDisparoT = Time.time;
                LaserAntesDelUltimoTiro = antes;
            }
            fase = Fase.Enfriando; tFase = 0f;
        }
    }
}
