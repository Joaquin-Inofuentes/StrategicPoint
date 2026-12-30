using UnityEngine;
using SP.Core;

namespace SP.Vehicles
{
    // Motor del vehículo: acelera y frena de forma progresiva (no es
    // instantáneo como el motor de un soldado), y gira más rápido cuanto
    // más rápido va.
    //
    // BUG REAL: esto escribia el transform sin consultar fisica nunca, asi
    // que el tanque atravesaba el Muro, los arboles, las barricadas y los
    // barriles como si no existieran -- el mismo agujero que tenia el
    // soldado. Ahora los dos pasan por SP.Core.Deslizador, que ademas
    // frena el vehiculo al chocar: seguir acelerando contra una pared
    // dejaba CurrentSpeed al maximo y el tanque salia disparado en cuanto
    // encontraba un hueco.
    public class VehicleMotor : MonoBehaviour
    {
        [SerializeField] float maxSpeed = 12f;
        [SerializeField] float acceleration = 8f;
        [SerializeField] float brakeDeceleration = 14f;
        [SerializeField] float dragWhenIdle = 4f;
        [SerializeField] float turnDegPerSec = 70f;

        public float CurrentSpeed { get; private set; }
        // #85 (15/12): "aumenta a 1,5 la velocidad de todos los vehiculos". Multiplicador global sobre la velocidad y la aceleracion de TODOS los motores.
        public const float MultiplicadorDeVelocidad = 1.5f;
        public float MaxSpeed => maxSpeed * MultiplicadorDeVelocidad;   // velocidad efectiva
        public float VelocidadBase => maxSpeed;   // la configurada (sin multiplicador): para guardar/restaurar sin acumular el 1,5
        // Pedido 2026-11-07: en la huida la velocidad de navegacion del tanque VARIA entre la normal (x1) y rapida (x1,6), en ondas lentas.
        public bool VariarRitmo { get; set; }
        public float FactorDeRitmo => VariarRitmo ? Mathf.Lerp(1f, 1.6f, 0.5f + 0.5f * Mathf.Sin(Time.time * 0.35f)) : 1f;
        // WP9b: velocidad maxima y aceleracion por codigo (el jefe patrulla a 4 m/s; la carrera la calcula del largo de la ruta).
        public float Aceleracion => acceleration;   // base (sin multiplicador)
        public void Configurar(float velocidadMaxima, float aceleracionNueva = -1f)
        {
            maxSpeed = Mathf.Max(0.5f, velocidadMaxima);
            if (aceleracionNueva > 0f) acceleration = aceleracionNueva;
        }

        // throttle: -1..1 (atrás/adelante). steer: -1..1 (izq/der).
        public void Drive(float throttle, float steer, float dt)
        {
            if (Mathf.Abs(throttle) > 0.01f)
            {
                CurrentSpeed += throttle * acceleration * MultiplicadorDeVelocidad * dt;
            }
            else
            {
                CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, 0f, dragWhenIdle * dt);
            }

            float tope = MaxSpeed * FactorDeRitmo;
            CurrentSpeed = Mathf.Clamp(CurrentSpeed, -tope * 0.5f, tope);

            float speedFactor = Mathf.Clamp01(Mathf.Abs(CurrentSpeed) / tope);
            if (Mathf.Abs(CurrentSpeed) > 0.05f)
                transform.Rotate(Vector3.up, steer * turnDegPerSec * speedFactor * Mathf.Sign(CurrentSpeed) * dt, Space.World);

            Avanzar(CurrentSpeed * dt, dt);
            KnockNearbyProps();
            AtropellarSoldados();
        }

        public void Brake(float dt)
        {
            CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, 0f, brakeDeceleration * dt);
            Avanzar(CurrentSpeed * dt, dt);
            KnockNearbyProps();
            AtropellarSoldados();
        }

        // En red: lo maneja otra persona. La postura llega hecha; lo que se lleva puesto se resuelve igual.
        public void LlevarA(Vector3 donde, Quaternion giro, float rapidez)
        {
            EnsureCuerpo();
            CurrentSpeed = Mathf.Clamp(rapidez, -MaxSpeed * 1.6f, MaxSpeed * 1.6f);
            transform.SetPositionAndRotation(donde, giro);
            Atropello.AplastarObstaculos(transform, CurrentSpeed, radio);
            KnockNearbyProps();
            AtropellarSoldados();
        }

        Collider cuerpo;
        float radio = -1f;

        void EnsureCuerpo()
        {
            if (cuerpo != null) return;
            cuerpo = GetComponent<Collider>();
            if (cuerpo == null) cuerpo = GetComponentInChildren<Collider>();
            // usarMayor=true: un tanque es mucho mas largo que ancho (acá
            // 3.6 x 2.2), y el lado corto que usa el resto de los cuerpos
            // (pensado para algo casi cuadrado, como un soldado) dejaba la
            // punta/cola sobresalir del radio de barrido -- ver el
            // comentario en Deslizador.RadioDe.
            radio = Deslizador.RadioDe(cuerpo, transform, 1f, usarMayor: true);
        }

        // BUG REAL que esto corrige ("se siente como rebote, es un tanque,
        // es pesado"): el corte de velocidad al chocar usaba
        // Mathf.MoveTowards(CurrentSpeed, 0f, Mathf.Abs(CurrentSpeed)) --
        // el delta maximo es LA VELOCIDAD ENTERA, asi que un tanque a
        // 9,8 m/s pasaba a 0,00 en UN SOLO frame (0,02s) al tocar algo.
        // Medido: de 9,76 a 0,00 instantaneo. Eso no es una desaceleracion,
        // es un freno de mano infinito -- se siente como pegar contra una
        // pared de goma (rebote), no como el impacto de algo pesado que
        // tarda una fraccion de segundo en frenar. ImpactoDecelPerSec (mas
        // dura que el frenado normal, brakeDeceleration=14, porque no fue
        // una decision del jugador) reemplaza el snap por una frenada
        // fuerte pero real: a 12 m/s tarda ~0,34s en pararse en vez de
        // 0,02s.
        const float ImpactoDecelPerSec = 35f;

        void Avanzar(float distancia, float dt)
        {
            EnsureCuerpo();

            // Ronda 12: el tanque revienta los obstaculos destructibles en su camino (y pierde un poco de velocidad por cada uno).
            int aplastados = Atropello.AplastarObstaculos(transform, CurrentSpeed, radio);
            if (aplastados > 0) CurrentSpeed *= Mathf.Pow(0.88f, aplastados);

            distancia *= SP.Efectos.InfluenciaDeCampo.FactorDeVelocidadDeVehiculo(transform.position);   // D6: barro
            var pedido = transform.forward * distancia;
            var real = Deslizador.Resolver(transform, cuerpo, pedido, radio);
            transform.position += real;
            SeguirTerreno();

            // Si el choque se comio casi todo el avance, la velocidad se
            // corta. Sin esto el tanque queda apoyado contra la pared con
            // el acelerador a fondo y sale disparado al primer hueco.
            float pedidoLargo = Mathf.Abs(distancia);
            if (pedidoLargo > 0.0001f)
            {
                var realPlano = new Vector3(real.x, 0f, real.z);
                if (realPlano.magnitude < pedidoLargo * 0.25f)
                    CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, 0f, ImpactoDecelPerSec * dt);
            }
        }

        // Antes el vehiculo atravesaba el escenario sin alterar nada, lo
        // que reforzaba la sensacion de que flota en vez de pesar. Solo
        // cuenta si va con algo de velocidad: estar apoyado contra un
        // bidon quieto no deberia voltearlo.
        // Los soldados en el camino. Va pegado a KnockNearbyProps porque
        // es el mismo barrido conceptual: lo que el vehiculo se lleva
        // puesto cuando pasa. Ver SP.Vehicles.Atropello.
        Vehicle datos;

        void AtropellarSoldados()
        {
            if (datos == null) datos = GetComponent<Vehicle>();
            Atropello.Barrer(transform, cuerpo, CurrentSpeed, datos);
        }

        void KnockNearbyProps()
        {
            if (Mathf.Abs(CurrentSpeed) < 1f) return;
            var props = SP.Presentation.LightProp.All;
            for (int i = 0; i < props.Count; i++)
            {
                var prop = props[i];
                if (prop == null || prop.IsKnocked) continue;
                var d = prop.transform.position - transform.position;
                d.y = 0f;
                if (d.magnitude <= prop.KnockRadius + 1.4f) prop.Knock(transform.forward * Mathf.Sign(CurrentSpeed));
            }
        }

        public bool IsStopped => Mathf.Abs(CurrentSpeed) < 0.05f;

        // Empujoncito que NO viene de acelerar (el retroceso del cañon al
        // disparar, ver TurretWeapon.KickChassis/RecoverChassisShake).
        // BUG REAL que esto corrige: antes esas dos escribian
        // vehicle.transform.position DIRECTO, sin pasar por Deslizador --
        // un tanque apoyado contra un obstaculo se metia un poco adentro
        // en cada cañonazo (el empuje no chocaba con nada) y, con rafagas
        // sostenidas cerca de una pared, terminaba visiblemente enterrado.
        // Nudge corre el mismo desplazamiento por el resolutor de
        // colisiones que ya usa Avanzar, asi que el retroceso tambien
        // choca contra el escenario en vez de atravesarlo.
        public void Nudge(Vector3 worldDelta)
        {
            EnsureCuerpo();
            var real = Deslizador.Resolver(transform, cuerpo, worldDelta, radio);
            transform.position += real;
            SeguirTerreno();
        }

        // Niveles sobre terreno: el chasis conserva su altura de pivote sobre el piso que tiene debajo.
        float sobreElPiso = -1f;
        void SeguirTerreno()
        {
            var suelo = SueloDeTerreno.Activo;
            if (suelo == null) return;
            var p = transform.position;
            if (sobreElPiso < 0f) sobreElPiso = Mathf.Clamp(p.y - suelo.Altura(p), 0f, 1.2f);
            p.y = suelo.Altura(p) + sobreElPiso;
            transform.position = p;
        }
    }
}
