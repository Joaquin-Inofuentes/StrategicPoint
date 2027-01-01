using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Interaction;
using SP.Player;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;

namespace SP.Mil.Piezas.Controlador
{
    // Arma del catalogo: semi/auto/rafaga/cerrojo/bomba/carga disparan con ProjectilePool; melee golpea en cono; arrojar lanza con gravedad;
    // mina se planta y estalla al acercarse un rival. Sin Time.time: todo avanza con Tick(dt).
    public sealed class ArmaMil : MonoBehaviour, IWeapon, IPoolable, IInteractable
    {
        public DatosDeArma Datos { get; private set; }
        public VistaPiezaMil Vista { get; private set; }
        public TeamId Equipo = TeamId.Player;
        public int TiradorId = -1;
        public int Municion { get; private set; }
        public float RecargaRestante { get; private set; }
        public float CooldownRemaining => Mathf.Max(0f, enfriamiento);
        public bool MinaArmada { get; private set; }
        public int Disparos { get; private set; }

        float enfriamiento, esperaDeRafaga, armadoDeMina;
        int rafaga;
        Vector3 origenDeRafaga, direccionDeRafaga, puntoDeMina;
        struct Vuelo { public Projectile bala; public int instancia; public Vector3 origen; }
        readonly List<Vuelo> vuelos = new List<Vuelo>();
        static readonly List<Soldier> blancos = new List<Soldier>();

        void Awake() => Asegurar();

        public bool Asegurar()
        {
            if (Datos != null) return true;
            Vista = GetComponent<VistaPiezaMil>();
            if (Vista == null || !Vista.Asegurar()) return false;
            Datos = DatosDeArma.Desde(Vista.Ficha);
            Municion = Datos.Cargador;
            return true;
        }

        public void OnSpawn()
        {
            if (!Asegurar()) return;
            Municion = Datos.Cargador; enfriamiento = 0f; RecargaRestante = 0f; rafaga = 0; MinaArmada = false; Disparos = 0; vuelos.Clear(); Vista.Reiniciar();
        }

        public void OnDespawn() { rafaga = 0; MinaArmada = false; vuelos.Clear(); }

        public bool TryFire(Vector3 origin, Vector3 direction)
        {
            if (!Asegurar() || enfriamiento > 0f || RecargaRestante > 0f || rafaga > 0) return false;
            if (Municion <= 0) { Recargar(); return false; }
            if (direction.sqrMagnitude < 1e-6f) direction = transform.forward;
            direction.Normalize();
            if (!Soltar(origin, direction)) return false;
            enfriamiento = Datos.Cadencia;
            if (Datos.Modo == "rafaga" && Municion > 0) { rafaga = 2; esperaDeRafaga = Datos.Cadencia * 0.2f; origenDeRafaga = origin; direccionDeRafaga = direction; }
            return true;
        }

        public void Recargar()
        {
            if (!Asegurar() || RecargaRestante > 0f || Municion >= Datos.Cargador) return;
            RecargaRestante = Mathf.Max(0.05f, Datos.Recarga);
        }

        bool Soltar(Vector3 origen, Vector3 dir)
        {
            if (Datos.Modo == "melee") Golpear(origen, dir);
            else if (Datos.Modo == "mina") { if (MinaArmada) return false; MinaArmada = true; armadoDeMina = 0.6f; puntoDeMina = origen; }
            else
            {
                var pool = ProjectilePool.Activo;
                if (pool == null) return false;
                for (int i = 0; i < Datos.Perdigones; i++)
                {
                    var d = Datos.Dispersion > 0f ? WeaponHolder.ApplySpread(dir, Datos.Dispersion) : dir;
                    var p = pool.Spawn(origen, d, TiradorId, Equipo, Datos.Dano, null, Datos.Radio, Datos.Gravedad, null, Datos.Velocidad);
                    if (p != null) vuelos.Add(new Vuelo { bala = p, instancia = p.InstanciaId, origen = origen });
                }
                if (Application.isPlaying) SP.Mensajeria.Dibuja.Zona.Impacto(SP.Vfx.SuperficieVfx.Energia, origen, dir, 0.25f);
            }
            Municion--; Disparos++;
            Vista.Disparo();
            if (Municion == 0) Vista.Estado(1, 1f);   // lo que se lanza (cohete, arpon) desaparece al quedarse sin municion
            return true;
        }

        void Golpear(Vector3 origen, Vector3 dir)
        {
            blancos.Clear();
            float alcance = Datos.Alcance;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team == Equipo || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                var d = s.transform.position - origen;
                if (d.magnitude <= alcance && (d.magnitude < 0.6f || Vector3.Angle(dir, d) <= 60f)) blancos.Add(s);
            }
            foreach (var s in blancos) s.Health.TakeDamage(Datos.Dano, TiradorId);
        }

        void Estallar()
        {
            MinaArmada = false;
            float radio = Mathf.Max(1f, Datos.Radio);
            blancos.Clear();
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && (s.transform.position - puntoDeMina).sqrMagnitude <= radio * radio) blancos.Add(s);
            foreach (var s in blancos) s.Health.TakeDamage(Datos.Dano, TiradorId);
            if (Application.isPlaying) SP.Mensajeria.Dibuja.Zona.Explosion(puntoDeMina, radio / 4f);
        }

        void Update() { if (Application.isPlaying) Tick(Time.deltaTime); }

        public void Tick(float dt)
        {
            if (Datos == null) return;
            if (enfriamiento > 0f) enfriamiento -= dt;
            if (RecargaRestante > 0f) { RecargaRestante -= dt; if (RecargaRestante <= 0f) { RecargaRestante = 0f; Municion = Datos.Cargador; Vista.Estado(0, 1f); } }
            if (rafaga > 0 && (esperaDeRafaga -= dt) <= 0f)
            {
                esperaDeRafaga = Datos.Cadencia * 0.2f; rafaga--;
                if (Municion <= 0 || !Soltar(origenDeRafaga, direccionDeRafaga)) rafaga = 0;
            }
            if (MinaArmada && (armadoDeMina -= dt) <= 0f)
            {
                float r = Mathf.Max(1f, Datos.Radio) * 0.6f;
                foreach (var s in ActorRegistry.All)
                    if (s != null && s.Team != Equipo && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && (s.transform.position - puntoDeMina).sqrMagnitude <= r * r) { Estallar(); break; }
            }
            // alcance: las balas que lo superan se devuelven al pool
            for (int i = vuelos.Count - 1; i >= 0; i--)
            {
                var v = vuelos[i];
                if (v.bala == null || !v.bala.gameObject.activeSelf || v.bala.InstanciaId != v.instancia) { vuelos.RemoveAt(i); continue; }
                if ((v.bala.transform.position - v.origen).sqrMagnitude > Datos.Alcance * Datos.Alcance)
                {
                    ProjectilePool.Activo?.Release(v.bala); vuelos.RemoveAt(i);
                }
            }
            Vista.Tick(dt);
        }

        // ---- puesto de tiro: [Q] dispara el arma expuesta hacia donde mira ----
        public string GetPrompt(PlayerInputDriver player) => "PROBAR " + (Vista != null && Vista.Ficha != null ? Vista.Ficha.Texto("nombre", Vista.Ficha.Familia).ToUpperInvariant() : "ARMA");
        public bool CanInteract(PlayerInputDriver player) => Asegurar() && CooldownRemaining <= 0f;
        public void Interact(PlayerInputDriver player)
        {
            if (!Asegurar()) return;
            var yo = player != null && player.Brain != null ? player.Brain.Current : null;
            if (yo != null) TiradorId = yo.Id;
            TryFire(Vista.Boca.position, transform.forward);
        }
    }
}
