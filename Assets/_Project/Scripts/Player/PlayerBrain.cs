using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;

namespace SP.Player
{
    // La consciencia que salta de cuerpo en cuerpo. Traduce intención en
    // llamadas al soldado que ocupa. Es único en la escena.
    [DefaultExecutionOrder(-200)]
    public class PlayerBrain : MonoBehaviour
    {
        // Servicio unico de la escena: se registra al activarse en vez de que cada consumidor lo busque con un barrido.
        // El suite (Edit mode, donde no corren Awake/OnEnable) llama Registrar() a mano.
        public static PlayerBrain Activo { get; private set; }
        public static void ReiniciarActivo() => Activo = null;
        public void Registrar()
        {
            if (Activo != null && Activo != this) SP.Core.GameLog.Line($"[AVISO] Segundo PlayerBrain en la escena: {name}");
            Activo = this;
        }
        void QuitarRegistro() { if (Activo == this) Activo = null; }
        void Awake() => Registrar();
        void OnDestroy() => QuitarRegistro();

        public Soldier Current { get; private set; }

        // Devuelve false si no se pudo poseer. Antes esto no tenia ninguna
        // guarda: Possess(null) reventaba en la linea del GetComponent, y
        // PossessionService.Swap volvia a reventar leyendo target.Id. La
        // llamada de arranque (PlayerInputDriver hace Possess(Squad[0]))
        // depende de que la lista este bien cableada en la escena: si esa
        // primera posicion quedaba vacia, el juego moria en el Start con
        // un NullReferenceException que no dice cual es la lista.
        //
        // Tampoco se puede poseer un cadaver: varias rutas de posesion ya
        // lo verificaban por su cuenta y otras no, asi que la regla vive
        // aca, donde no se puede saltear.
        public bool Possess(Soldier soldier)
        {
            if (soldier == null)
            {
                Debug.LogError("[PlayerBrain] Possess(null): revisa que la escuadra este cableada en la escena.");
                return false;
            }
            if (soldier.Health != null && !soldier.Health.IsAlive)
            {
                Debug.LogWarning($"[PlayerBrain] No se puede poseer a {soldier.DisplayName}: esta muerto.");
                return false;
            }

            if (Current != null)
            {
                var previousBrain = Current.GetComponent<AiBrain>();
                if (previousBrain != null) previousBrain.IsPossessedByPlayer = false;
                if (Current.Weapon != null) Current.Weapon.LimitaMunicion = false;
            }

            Current = soldier;

            var brain = soldier.GetComponent<AiBrain>();
            if (brain != null) { brain.IdDeJugador = SP.Red.Sesion.JugadorLocal; brain.IsPossessedByPlayer = true; }
            if (soldier.Weapon != null) soldier.Weapon.LimitaMunicion = true;
            return true;
        }

        // 'Current?.' no sirve con objetos Unity: salta el chequeo de "destruido" y revienta con MissingReferenceException.
        public void Move(Vector3 worldDirection, float dt) { if (Current != null && Current.Motor != null) Current.Motor.Move(worldDirection, dt); }

        public void RotateYaw(float yawDeltaDegrees) { if (Current != null && Current.Motor != null) Current.Motor.RotateYaw(yawDeltaDegrees); }

        // aimPoint: el punto de mundo que el cursor/mira esta apuntando
        // DE VERDAD (el resultado del mismo rayo de camara que ya usa
        // AimTargeting para resolver a que le apunta el jugador).
        //
        // BUG REAL encontrado al revisar la punteria: sin esto, la
        // direccion del disparo salia de transform.forward del soldado mas
        // el pitch de la camara -- una direccion calculada desde el CUERPO,
        // mientras que la bala en si sale del Muzzle (la punta del arma,
        // colgada de la mano, a una posicion distinta del cuerpo) y el
        // reticulo en pantalla apunta con el rayo de la CAMARA (que ahora
        // ademas esta corrida al costado por el encuadre a hombro). Tres
        // puntos de origen distintos (cuerpo, camara, boca del arma) nunca
        // van a alinearse por casualidad: de cerca, o apuntando al costado,
        // la bala salia notoriamente desviada de donde mostraba la mira.
        // Ahora la bala apunta desde la boca del arma HACIA el mismo punto
        // que el reticulo esta marcando -- sea el impacto real (result.Point)
        // o, si no hay nada que golpear, un punto lejano sobre el mismo
        // rayo de camara -- que es justo lo que cualquier shooter hace.
        public bool Fire(Vector3? aimPoint = null)
        {
            if (Current == null) return false;

            // Sin aimPoint (IA, demo automatica): se mantiene el
            // comportamiento de siempre, forward del cuerpo + pitch de la
            // camara del jugador si la hay.
            Vector3 direction = Current.transform.forward;
            var rig = CameraRig.Instance;
            if (rig != null)
                direction = (Current.transform.rotation * Quaternion.Euler(-rig.Pitch, 0f, 0f)) * Vector3.forward;

            if (aimPoint.HasValue)
            {
                var muzzle = Current.Weapon.Muzzle;
                Vector3 origen = muzzle != null ? muzzle.position : Current.transform.position;
                Vector3 haciaElPunto = aimPoint.Value - origen;
                if (haciaElPunto.sqrMagnitude > 0.0001f) direction = haciaElPunto.normalized;
            }

            // Bug #234 ("dispara pero no le llegan los disparos"): con la mira (o pegado a una cobertura baja) la camara ve por encima del
            // saco pero la boca del arma queda por detras/debajo del borde: la bala nacia dentro del obstaculo. Si el tramo boca->punto
            // esta tapado por algo que el rayo de la camara NO toco, la bala sale de la camara (donde esta la mira) en vez de la boca.
            Vector3? boca = null;
            if (aimPoint.HasValue && Current.Weapon.Muzzle != null)
            {
                var cam = SP.Core.CamaraPrincipal.Actual;
                Vector3 m = Current.Weapon.Muzzle.position;
                Vector3 hacia = aimPoint.Value - m;
                float dist = hacia.magnitude;
                if (cam != null && dist > 1.5f && TramoTapado(m, hacia / dist, Mathf.Min(dist - 0.5f, 3f), Current))
                {
                    Vector3 c = cam.transform.position;
                    Vector3 d2 = aimPoint.Value - c;
                    if (d2.sqrMagnitude > 1f && !TramoTapado(c, d2.normalized, Mathf.Min(d2.magnitude - 0.5f, 1.5f), Current))
                    {
                        direction = d2.normalized;
                        boca = c + direction * 0.8f;
                    }
                }
            }

            // Fix disparo de asalto: el lanzacohetes vuela lento y CAE (ProjectileGravity). Apuntado a lo lejos, con o sin mira, el cohete
            // pasaba por debajo de la cruz (medido: 4,2 m a 175 m). Se corrige el angulo de salida para que la parabola pase por el punto apuntado.
            if (aimPoint.HasValue)
            {
                var espec = SP.Combat.WeaponCatalog.Get(Current.Weapon.CurrentWeaponKind);
                if (espec.ProjectileGravity > 0f)
                {
                    Vector3 desde = boca ?? (Current.Weapon.Muzzle != null ? Current.Weapon.Muzzle.position : Current.transform.position);
                    direction = SP.Combat.WeaponHolder.DireccionBalistica(desde, aimPoint.Value, SP.Combat.Projectile.VelocidadBase * espec.ProjectileSpeed, espec.ProjectileGravity, direction);
                }
            }

            return Current.Weapon.TryFire(Current.transform.position, direction, 0f, boca);
        }

        // true si entre 'desde' y 'largo' metros hay un collider solido que no es un soldado ni un vehiculo.
        static bool TramoTapado(Vector3 desde, Vector3 dir, float largo, Soldier propio)
        {
            if (largo <= 0.05f) return false;
            var hits = Physics.RaycastAll(desde, dir, largo, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits.Length; i++)
            {
                var c = hits[i].collider;
                if (c == null || c.GetComponentInParent<Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                return true;
            }
            return false;
        }
    }
}
