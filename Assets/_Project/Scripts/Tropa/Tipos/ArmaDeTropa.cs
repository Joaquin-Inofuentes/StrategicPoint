using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.Tropa.Tipos
{
    // Numeros del arma de un tipo (van en su ficha). velocidad = multiplicador de Projectile.VelocidadBase (260 m/s).
    public struct EspecDeArma
    {
        public int Dano, Rafaga, Perdigones, Cargador;
        public float Cadencia, Dispersion, Velocidad, Gravedad, Radio, Recarga, Alcance, VsVehiculo;
        public bool ArcoAlto;     // tiro por elevacion (pasa por encima de muros)

        public static EspecDeArma Fusil => new EspecDeArma { Dano = 14, Rafaga = 1, Perdigones = 1, Cargador = 30, Cadencia = 0.18f, Dispersion = 1.6f, Velocidad = 1f, Recarga = 2f, Alcance = 35f, VsVehiculo = 1f };
    }

    // Como tira un tipo: su arma (IWeapon) sobre el ProjectilePool de la escena. En las manos se ve la primera de su arsenal.
    public sealed class ArmaDeTropa : IWeapon, IReusable
    {
        Soldier duenio;
        public EspecDeArma Espec;
        float enfriamiento, recarga, entreBalas, supresion = 1f;
        int enRafaga;
        Vector3 dirRafaga, origenRafaga;
        public int Balas { get; private set; }
        public int Disparos { get; private set; }          // gatillazos
        public int Proyectiles { get; private set; }       // balas que salieron
        public float FactorDeDispersion = 1f, FactorDeCadencia = 1f;
        public System.Action<Projectile> AlSalir;

        // Se reusa con la conducta: empieza de cero para otro soldado.
        public void Empezar(Soldier quien, EspecDeArma espec)
        {
            duenio = quien; Espec = espec; Balas = espec.Cargador;
            enfriamiento = recarga = entreBalas = 0f; enRafaga = 0; Disparos = Proyectiles = 0;
            FactorDeDispersion = FactorDeCadencia = 1f; AlSalir = null;
        }
        public static ArmaDeTropa Para(Soldier quien, EspecDeArma espec) { var a = new ArmaDeTropa(); a.Empezar(quien, espec); return a; }
        void IReusable.Reiniciar() { duenio = null; AlSalir = null; }

        public float CooldownRemaining => Mathf.Max(0f, Mathf.Max(enfriamiento, recarga));
        public bool Recargando => recarga > 0f;
        public void Reponer() { Balas = Espec.Cargador; recarga = 0f; }
        public void Vaciar() { Balas = 0; }

        public bool TryFire(Vector3 origin, Vector3 direction)
        {
            if (recarga > 0f || enfriamiento > 0f || enRafaga > 0 || ProjectilePool.Activo == null) return false;
            // Las mismas reglas que el arma comun: trabado no tira, y el rival escondido en la vegetacion tampoco.
            if (duenio.Weapon != null && duenio.Weapon.Trabada) return false;
            if (Bandos.ComoRival(duenio.Team) && Vegetacion.Dentro(origin)) return false;
            if (Balas <= 0) { recarga = Espec.Recarga; return false; }
            Disparos++;
            // Bajo supresion o el lavado de un rotor: peor punteria y mas lento, como todos.
            supresion = SP.Efectos.InfluenciaDeCampo.FactorDeCombate(duenio.transform.position);
            enfriamiento = Espec.Cadencia * FactorDeCadencia / Mathf.Max(0.1f, supresion);
            enRafaga = Mathf.Max(1, Espec.Rafaga);
            origenRafaga = origin; dirRafaga = direction.normalized;
            entreBalas = 0f;
            Soltar();
            return true;
        }

        void Soltar()
        {
            var pool = ProjectilePool.Activo;
            if (pool == null || enRafaga <= 0) return;
            enRafaga--;
            if (Balas <= 0) { enRafaga = 0; recarga = Espec.Recarga; return; }
            Balas--;
            for (int p = 0; p < Mathf.Max(1, Espec.Perdigones); p++)
            {
                var dir = WeaponHolder.ApplySpread(dirRafaga, (supresion < 1f ? Mathf.Max(Espec.Dispersion, 1f) / supresion : Espec.Dispersion) * FactorDeDispersion);
                var pr = pool.Spawn(origenRafaga, dir, duenio.Id, duenio.Team, Espec.Dano, null, Espec.Radio, Espec.Gravedad, null, Espec.Velocidad,
                    Espec.VsVehiculo <= 0f ? 1f : Espec.VsVehiculo);
                if (pr == null) continue;
                pr.PonerEstilo(Espec.Radio > 0f ? WeaponKind.Rocket : Espec.Perdigones > 1 ? WeaponKind.Shotgun : WeaponKind.Rifle);
                Proyectiles++;
                if (Espec.Gravedad > 0f) pr.Durar(4f);
                AlSalir?.Invoke(pr);
            }
            EventBus.Instance.Publish(new ShotFiredEvent(duenio.Id));
        }

        public void Tick(float dt)
        {
            enfriamiento -= dt;
            if (recarga > 0f) { recarga -= dt; if (recarga <= 0f) Balas = Espec.Cargador; }
            if (enRafaga > 0) { entreBalas += dt; if (entreBalas >= 0.07f) { entreBalas = 0f; Soltar(); } }
        }

        // Direccion para que el proyectil (con o sin gravedad) pase por el objetivo.
        public Vector3 Apuntar(Vector3 desde, Vector3 objetivo)
        {
            var recta = (objetivo - desde).normalized;
            if (Espec.ArcoAlto && Espec.Gravedad > 0f)
            {
                var d = objetivo - desde; var plano = new Vector3(d.x, 0f, d.z); float x = plano.magnitude;
                float v2 = Mathf.Pow(Projectile.VelocidadBase * Espec.Velocidad, 2f), g = Espec.Gravedad;
                float disc = v2 * v2 - g * (g * x * x + 2f * d.y * v2);
                if (x > 1f && disc >= 0f) return (plano / x + Vector3.up * ((v2 + Mathf.Sqrt(disc)) / (g * x))).normalized;
            }
            return Espec.Gravedad > 0f ? WeaponHolder.DireccionBalistica(desde, objetivo, Projectile.VelocidadBase * Espec.Velocidad, Espec.Gravedad, recta) : recta;
        }
    }
}
