using UnityEngine;
using SP.Core;
using SP.Presentation;
using SP.Mensajeria;
using static SP.Combat.Projectile;

namespace SP.Combat
{
    // El disparo (Configure) y el paso por cuadro (Tick).
    internal sealed class ProjectileVuelo : ProjectileContexto
    {
        readonly ProjectileTrazadora trazadora;
        readonly ProjectileSoldados soldados;
        readonly ProjectileMundo mundo;

        internal ProjectileVuelo(Projectile m, ProjectileTrazadora trazadora, ProjectileSoldados soldados, ProjectileMundo mundo) : base(m)
        { this.trazadora = trazadora; this.soldados = soldados; this.mundo = mundo; }

        void ConfigurarHalo(bool activo, string sprite = "flare_01", Color? tinte = null, float tamano = 2.6f) => trazadora.ConfigurarHalo(activo, sprite, tinte, tamano);
        void OcultarSiPegadaALaCamara() => trazadora.OcultarSiPegadaALaCamara();
        void AsegurarMaterial() => trazadora.AsegurarMaterial();
        void SuprimirCercanos() => soldados.SuprimirCercanos();
        void TryPlayNearMissWhizz() => soldados.TryPlayNearMissWhizz();
        static void EfectoDeHeadshotMortal(Vector3 punto) => ProjectileSoldados.EfectoDeHeadshotMortal(punto);
        SP.Actors.Soldier BuscarBlancoEnElTramo(Vector3 desde, Vector3 hasta, ref Vector3 punto) => soldados.BuscarBlancoEnElTramo(desde, hasta, ref punto);
        static void AnunciarHeadshot(Vector3 punto, bool mata) => ProjectileSoldados.AnunciarHeadshot(punto, mata);
        bool BuscarChoqueDelMundo(Vector3 desde, out Vector3 puntoReal, out Vector3 normalReal, out Collider colImpacto) => mundo.BuscarChoqueDelMundo(desde, out puntoReal, out normalReal, out colImpacto);
        bool CobrarChoqueDelMundo(Vector3 puntoReal, Vector3 normalReal, Collider colImpacto) => mundo.CobrarChoqueDelMundo(puntoReal, normalReal, colImpacto);
        static void PlayImpactSfx(EnvironmentHitKind kind, Vector3 point, float volume, float priority = 0.4f) => ProjectileMundo.PlayImpactSfx(kind, point, volume, priority);

        // speedMultiplier: 1f para todo lo que ya existia (armas de mano,
        // que no lo pasan). El cañon del tanque pide 2f para que su
        // proyectil viaje al doble de la velocidad base sin tocar el
        // campo serializado que comparte el resto del pool.
        internal void Configure(ProjectilePool owningPool, Vector3 position, Vector3 direction, int shooterId, TeamId shooterTeam, int dmg, Color? color = null, float explosionRadiusValue = 0f, float gravityValue = 0f, SP.Vehicles.Vehicle sourceVehicle = null, float speedMultiplier = 1f, float multiplicadorVsVehiculoValue = 1f, bool mataLivianosValue = false)
        {
            mataLivianos = mataLivianosValue;
            gravity = gravityValue;
            ignoreVehicle = sourceVehicle;
            multiplicadorVsVehiculo = multiplicadorVsVehiculoValue;
            pool = owningPool;
            transform.position = position;
            transform.rotation = Quaternion.LookRotation(direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward);
            // Trazadora: a la velocidad real del proyectil, una esfera de
            // 0.2 unidades es practicamente invisible a simple vista. Se
            // estira en Z local (que ya coincide con la direccion de
            // vuelo por el LookRotation de arriba) para que se lea la
            // trayectoria, no solo el punto de impacto.
            transform.localScale = new Vector3(RestScale, RestScale, RestScale * TraceStretch);
            // Pedido: "los disparos de los vehiculos enemigos quiero verlos con mucho contraste". Trazadora al doble de gruesa, de un
            // rojo-naranja saturado y con un halo grande que se lee de noche y de dia (ver ConfigurarHalo).
            esDeVehiculoEnemigo = shooterTeam == TeamId.Enemy && (sourceVehicle != null || shooterId < 0);
            if (esDeVehiculoEnemigo) transform.localScale = new Vector3(RestScale * 2.2f, RestScale * 2.2f, RestScale * TraceStretch * 1.6f);
            // Obus (con explosion): bloque 2x mas grueso y con halo, antes era una caja naranja de 0,2 m casi invisible y sin estela.
            bool esObus = explosionRadiusValue > 0f && !esDeVehiculoEnemigo;
            if (esObus) transform.localScale = new Vector3(RestScale * 2f, RestScale * 2f, RestScale * TraceStretch * 1.3f);
            ownerId = shooterId;
            ownerTeam = shooterTeam;
            // Una vez por proyectil del pool (leen ownerTeam): armarlos en cada disparo pedia memoria.
            if (predicadoObjetivo == null)
            {
                predicadoObjetivo = s => s.Health != null && s.Health.IsAlive && s.Team != ownerTeam && s.gameObject.activeInHierarchy;
                predicadoSupresion = s => s != null && s.Health != null && s.Team != ownerTeam && s.Health.IsAlive;
            }
            // Bug #079: la FURIA (5 bajas seguidas) duplica el dano de TODO lo que dispare el soldado que la tiene (balas y explosiones).
            damage = RachaDeBajas.MultiplicadorPara(shooterId) > 1f ? Mathf.RoundToInt(dmg * RachaDeBajas.MultiplicadorPara(shooterId)) : dmg;
            explosionRadius = explosionRadiusValue;
            effectiveSpeed = VelocidadBase * speedMultiplier;
            velocity = (direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward) * effectiveSpeed;

            // BUG REAL: este bloque vivia entero adentro de "if (color.HasValue)".
            // Un llamador que dispara sin pasar color (ej. pruebas que solo
            // piden daño) dejaba el Renderer SIN material asignar -- nunca,
            // ni una vez, en toda la vida del objeto pooleado -- y Unity
            // dibuja eso en el magenta de "sin material". El material ahora
            // se garantiza SIEMPRE (con blanco de base si no vino color),
            // y el tinte pedido se aplica encima si vino.
            AsegurarMaterial();
            // Etapa A: una trazadora por bando (enemigo rojo-naranja, aliado cian); los obuses conservan el color de su arma.
            Color elegido = color ?? Color.white;
            if (esDeVehiculoEnemigo) elegido = ColorDeTrazadoraEnemiga;
            else if (!esObus && shooterTeam == TeamId.Enemy) elegido = ColorDeTrazadoraEnemiga;
            else if (!esObus && shooterTeam == TeamId.Player) elegido = ColorDeTrazadoraAliada;
            if (color.HasValue && cachedRenderer != null) cachedRenderer.sharedMaterial.color = elegido;
            ConfigurarHalo(esDeVehiculoEnemigo || esObus);
            ocultaPorCamara = false;
            if (cachedRenderer != null) cachedRenderer.enabled = true;
            escalaBase = transform.localScale; origenDeVuelo = transform.position;
            OcultarSiPegadaALaCamara();
        }

        internal void Tick(float dt)
        {
            if (!active) return;

            var posPrevia = transform.position;

            // Viento de huracanes y tornados (SP.Ambiente): empuja la trayectoria.
            var deriva = SP.Ambiente.Viento.DerivaDeBala(posPrevia);
            if (deriva != Vector3.zero)
            {
                if (gravity != 0f) velocity += deriva * dt;
                else transform.rotation = Quaternion.LookRotation(transform.forward * effectiveSpeed + deriva * dt);
            }

            if (gravity != 0f)
            {
                // Integracion exacta para aceleracion constante (velocity
                // Verlet): pos += v*dt + 0.5*a*dt^2. Con el Euler simple
                // de antes, la trayectoria real dependia del tamaño del
                // paso, asi que la marca de impacto previsto no podia
                // coincidir salvo que simulara con EXACTAMENTE el mismo dt
                // -- que es variable. Asi las dos describen la misma
                // parabola sin importar los fps.
                transform.position += velocity * dt + new Vector3(0f, -0.5f * gravity * dt * dt, 0f);
                velocity.y -= gravity * dt;
                // La trazadora tiene que seguir mirando hacia donde va
                // realmente, no hacia donde salio: si no, el arco se ve
                // como un proyectil recto desplazandose de costado.
                if (velocity.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(velocity.normalized);
            }
            else
            {
                transform.position += transform.forward * effectiveSpeed * dt;
            }
            age += dt;
            OcultarSiPegadaALaCamara();

            // Un soldado montado en un vehículo queda inactivo (oculto); no
            // debe poder recibir impactos mientras está ahí adentro.
            //
            // SpatialGrid y no ActorRegistry.FindNearest: esa version
            // barria linealmente a TODOS los soldados vivos, por bala y por
            // frame. El benchmark del proyecto lo dejaba a la vista -- con
            // N=200 el peor paso eran 20,7 ms totales de los cuales 16,9 ms
            // (el 81%) se los llevaban los proyectiles, mas que la IA, los
            // vehiculos y la grilla juntos. Es exactamente el mismo O(n*m)
            // que SpatialGrid vino a resolver para el sensado, solo que
            // este camino nunca se habia pasado a la grilla.
            //
            // La grilla ya esta reconstruida: WorldSimulationDriver tiene
            // orden de ejecucion -100 y la rehace al principio del tick,
            // antes de que ningun proyectil actualice.
            // Se barre el TRAMO, igual que ya se hacia contra el mundo
            // solido. Antes esto era un test PUNTUAL en la posicion del
            // frame y colaba de casualidad: a 40 m/s la bala avanzaba
            // 66 cm por frame, menos que hitRadius (1 m), asi que ningun
            // soldado cabia entero en el hueco entre dos muestras. Al
            // cuadruplicar la velocidad el paso pasa a 2,7 m y una bala
            // apuntada al centro del pecho atraviesa al soldado sin
            // tocarlo. Sin esto, subir la velocidad es cambiar un defecto
            // por otro mucho peor.
            var puntoDeImpacto = transform.position;
            // R20 (#995): los soldados se buscan solo HASTA la primera pared del tramo (un enemigo pegado a la pared sigue recibiendo el tiro).
            bool hayMundo = BuscarChoqueDelMundo(posPrevia, out var puntoMundo, out var normalMundo, out var colMundo);
            // Bestias neutrales del bestiario (apagadas de fabrica: sin ellas devuelve false).
            if (SP.Bestiario.NeutralesDeBestiario.Bala(posPrevia, transform.position, damage, ownerId, hayMundo ? puntoMundo : (Vector3?)null)) { Expire(); return; }
            var hit = BuscarBlancoEnElTramo(posPrevia, hayMundo ? puntoMundo : transform.position, ref puntoDeImpacto);

            if (hit != null)
            {
                if (explosionRadius > 0f) Explode(puntoDeImpacto);
                else
                {
                    bool headshot = ultimoImpactoFueCabeza;
                    // R17: un headshot de frente contra el escudero lo absorbe el escudo: ni cartel ni sangre de headshot mortal.
                    if (headshot && hit.Health.BloqueaGolpeDe != null && hit.Health.BloqueaGolpeDe(ownerId)) headshot = false;
                    UltimoImpactoEnSoldado = puntoDeImpacto; UltimoImpactoFueCabeza = headshot; UltimoSoldadoImpactado = hit; SerieDeImpactosEnSoldado++;   // R20 (#995)   // para los checks (#094)
                    // #107/#108: el headshot del bando jugador sobre un enemigo humano MATA al toque (Health.TakeDamage(..., true) se lleva
                    // toda la vida). Solo llega aca como headshot si el tirador es del bando jugador y la victima enemiga (ver LeDioAlCuerpo);
                    // los vehiculos y torretas no pasan por este camino. Un enemigo pegandole a la cabeza del jugador sigue siendo dano normal.
                    bool instakill = headshot && HeadshotMataAlInstante && ownerTeam == TeamId.Player && hit.Team == TeamId.Enemy && !hit.Health.Invulnerable;
                    int finalDamage = headshot ? damage * 2 : damage;
                    // R17 (pedido 5): con mascara puesta el headshot no mata (Health gasta la capa): ni "mortal" ni efecto de muerte.
                    bool mascara = instakill && hit.Health.CapasDeCabeza > 0;
                    if (headshot)
                    {
                        EventBus.Instance.Publish(new HeadshotEvent(ownerId, hit.Id, puntoDeImpacto));
                        // Bug #044: el tiro a la cabeza del soldado que maneja el jugador se anuncia.
                        var poseido = SP.Player.PlayerInputDriver.Activo != null && SP.Player.PlayerInputDriver.Activo.Brain != null ? SP.Player.PlayerInputDriver.Activo.Brain.Current : null;
                        if (poseido != null && poseido.Id == ownerId) AnunciarHeadshot(puntoDeImpacto, !mascara && (instakill || hit.Health.Current <= finalDamage));
                        if (instakill && !mascara) EfectoDeHeadshotMortal(puntoDeImpacto);
                    }
                    // En cooperativo el acierto de un invitado lo ve su maquina (aca el blanco ya se movio) y lo cobra el anfitrion.
                    if (ignoreVehicle != null || !SP.Red.CoopDeCampana.GolpeEnRed(ownerId, hit, finalDamage, instakill)) hit.Health.TakeDamage(finalDamage, ownerId, instakill);
                    ImpactCubes.Spawn(puntoDeImpacto, -transform.forward, ImpactSurface.Soldier, finalDamage);
                }
                Expire();
                return;
            }

            // MUNDO SOLIDO. Hasta aca el proyectil solo sabia de soldados,
            // vehiculos y obstaculos REGISTRADOS, todos por distancia a su
            // origen: nunca consultaba fisica. O sea que las balas
            // atravesaban el Muro, los arboles, las barricadas y los
            // barriles como si no existieran. Justo despues de dejar el
            // Muro solido para caminar, seguia sin serlo para disparar:
            // el jugador se cubria detras de una barricada y le pegaban
            // igual.
            //
            // Se barre el TRAMO recorrido este frame, no la posicion
            // puntual: a 40 m/s y 60 fps la bala avanza 66 cm por frame, y
            // un chequeo puntual se saltea cualquier pared mas fina que
            // eso. Va DESPUES del chequeo de soldados a proposito: un
            // enemigo pegado a la pared tiene que seguir recibiendo el
            // tiro, no que se lo coma el muro que tiene atras.
            if (hayMundo && CobrarChoqueDelMundo(puntoMundo, normalMundo, colMundo)) return;

            // Los barridos por distancia al ORIGEN del vehiculo y del
            // obstaculo que habia aca se fueron enteros: los dos estan
            // resueltos arriba contra el collider real, en el mismo
            // barrido del tramo. Eran la version que le pegaba al tanque
            // por afuera del casco y que solo dañaba la barricada cerca
            // de su pivote.

            // Suelo: el proyectil no tiene gravedad (viaja recto), así que
            // esto solo dispara si se apunta hacia abajo o desde baja
            // altura -- pero cuando pasa, tiene que avisar igual que
            // cualquier otro impacto (antes lo atravesaba sin más).
            if (transform.position.y <= groundImpactHeight)
            {
                if (explosionRadius > 0f) Explode(transform.position);
                else
                {
                    AvisarImpacto(transform.position, Vector3.up, transform.forward, null, ownerTeam);
                    EventBus.Instance.Publish(new EnvironmentHitEvent(ownerId, EnvironmentHitKind.Ground, transform.position));
                    PlayImpactSfx(EnvironmentHitKind.Ground, transform.position, 0.45f);
                    if (esDeVehiculoEnemigo) Dibuja.Choque.SpawnImpactoDeMetralla(transform.position, Vector3.up);   // bug #187
                    else ImpactCubes.Spawn(transform.position, Vector3.up, ImpactSurface.Ground, damage);
                    EstiloDeFuego.DibujarImpacto(transform.position, Vector3.up, EstiloDeFuego.SuperficieEn(transform.position, null), Arma);
                    // Bug #238: el decal se apoya sobre el piso real (los pisos miden 5-9 cm: a 0,02 la marca quedaba enterrada).
                    DecalPool.Spawn(DecalKind.BulletHole, new Vector3(transform.position.x, DestruccionDeVehiculo.AlturaDelPiso(transform.position) + 0.03f, transform.position.z), Vector3.up, 0.34f);
                }
                Expire();
                return;
            }

            // Item 194: va DESPUES de todos los chequeos de impacto y de
            // los return tempranos que traen. Una bala que te acaba de
            // pegar (o que pego al lado) ya no "pasa cerca": el silbido es
            // el sonido de la que FALLA, y sonarlo en el mismo tick del
            // impacto se leeria como que erraron cuando en realidad
            // acertaron.
            TryPlayNearMissWhizz();
            SuprimirCercanos();

            if (age >= lifetime + vidaExtra) Expire();
        }
    }
}
