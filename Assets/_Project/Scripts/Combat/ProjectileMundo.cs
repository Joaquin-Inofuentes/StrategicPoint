using UnityEngine;
using SP.Core;
using SP.Presentation;
using SP.Mensajeria;
using static SP.Combat.Projectile;

namespace SP.Combat
{
    // Choque de la bala contra el escenario, vehiculos y coberturas.
    internal sealed class ProjectileMundo : ProjectileContexto
    {
        internal ProjectileMundo(Projectile m) : base(m) { }

        static int DanoAPropio(ObstacleMarker marca, int amount, int duenoId) => ProjectileExplosion.DanoAPropio(marca, amount, duenoId);

        // Buffer compartido: un barrido por bala por frame no puede estar
        // asignando un array cada vez.
        static readonly RaycastHit[] BufferBarrido = new RaycastHit[16];

        // Devuelve true si la bala se murio contra el escenario.
        bool ChocoContraElMundo(Vector3 desde) => BuscarChoqueDelMundo(desde, out var p, out var n, out var c) && CobrarChoqueDelMundo(p, n, c);

        // R20 (#995): primero se BUSCA el choque contra el escenario (sin efectos) y despues se cobra. Tick lo usa para que la busqueda de soldados
        // se corte en la pared: con el tramo de un cuadro largo (260 m/s, 4-80 m por cuadro segun los fps) un enemigo DETRAS de una pared que
        // quedaba dentro del mismo tramo recibia el tiro a traves de ella.
        internal bool BuscarChoqueDelMundo(Vector3 desde, out Vector3 puntoReal, out Vector3 normalReal, out Collider colImpacto)
        {
            puntoReal = default; normalReal = default; colImpacto = null;
            var tramo = transform.position - desde;
            float largo = tramo.magnitude;
            if (largo < 0.00001f) return false;

            var dir = tramo / largo;
            int n = Physics.RaycastNonAlloc(desde, dir, BufferBarrido, largo, ~0, QueryTriggerInteraction.Ignore);

            float mejor = float.MaxValue;
            RaycastHit impacto = default;
            bool hay = false;
            // Impacto diferido del cuadro anterior (ver abajo): si este tramo pasa por el punto, gana salvo que haya algo antes.
            if (pendienteCol != null)
            {
                float s = Vector3.Dot(pendientePunto - desde, dir);
                if (!pendienteCol.enabled || !pendienteCol.gameObject.activeInHierarchy || s < -0.05f) pendienteCol = null;
                else if (s <= largo)
                {
                    mejor = Mathf.Max(0f, s); hay = true;
                    puntoReal = pendientePunto; normalReal = pendienteNormal;
                    impacto = default;
                }
            }
            Collider colDiferido = hay ? pendienteCol : null;
            for (int i = 0; i < n; i++)
            {
                var h = BufferBarrido[i];
                // Paredes (misma definicion que usa SoldierMotor para no
                // atravesar el Muro: si algo frena a un soldado, frena una
                // bala) MAS vehiculos, que para el movimiento no son pared
                // -- hay que poder caminar hasta el tanque para montarlo --
                // pero para una bala si lo son.
                //
                // Los soldados quedan afuera: tienen su propio camino unas
                // lineas mas arriba, con su daño y sus efectos, y su
                // radio de impacto propio.
                bool esPared = SP.Core.NavService.BlocksMovement(h.collider) && !NoFrenaBalas.Tiene(h.collider);   // #409/#410: la reja invisible no frena balas
                bool esVehiculo = false;
                bool esLuminaria = false;
                if (!esPared && !h.collider.isTrigger)
                {
                    var v = h.collider.GetComponentInParent<SP.Vehicles.Vehicle>();
                    esVehiculo = v != null && v != ignoreVehicle;
                    if (!esVehiculo)
                    {
                        var lum = h.collider.GetComponentInParent<Luminaria>();
                        esLuminaria = lum != null;
                    }
                }
                if (!esPared && !esVehiculo && !esLuminaria) continue;
                if (h.distance >= mejor) continue;
                float dReal = h.distance; Vector3 nReal = h.normal;
                // R20 (#995): la pared tiene que tener una superficie que se vea donde la bala la toca. Sin malla en el alcance la bala sigue de
                // largo (collider invisible); con la malla un poco mas alla (collider mas grande que la pieza), el impacto va sobre la malla.
                if (esPared && !SuperficieVisible.Exento(h.collider)
                    && !SuperficieVisible.Impacto(h.collider, desde, dir, h.distance, h.point, h.normal, out dReal, out nReal)) { InvisiblesAtravesados++; continue; }
                if (dReal >= mejor) continue;
                if (dReal > largo + 0.001f)
                {
                    // la malla queda mas alla de este cuadro: el tiro recto se cobra en el proximo tramo; el de arco (obus) revienta en el collider
                    if (gravity == 0f) { pendienteCol = h.collider; pendientePunto = desde + dir * dReal; pendienteNormal = nReal; continue; }
                    dReal = h.distance; nReal = h.normal;
                }
                mejor = dReal;
                impacto = h;
                puntoReal = dReal == h.distance ? h.point : desde + dir * dReal; normalReal = nReal;
                colDiferido = null;
                hay = true;
            }

            if (!hay) return false;
            colImpacto = colDiferido != null ? colDiferido : impacto.collider;
            return colImpacto != null;
        }

        internal bool CobrarChoqueDelMundo(Vector3 puntoReal, Vector3 normalReal, Collider colImpacto)
        {
            pendienteCol = null;
            if (colImpacto == null) return false;
            transform.position = puntoReal;

            if (explosionRadius > 0f)
            {
                // Ronda 13 (T2): si lo tocado es un vehiculo, el impacto directo cuenta como cercania maxima (no se mide contra su pivote).
                var vehTocado = colImpacto != null ? colImpacto.GetComponentInParent<SP.Vehicles.Vehicle>() : null;
                impactoDirecto = vehTocado != null && vehTocado != ignoreVehicle ? vehTocado : null;
                SP.Operacion.PuntoDebilDelHalcon.EnCurso = colImpacto.GetComponent<SP.Operacion.PuntoDebilDelHalcon>();   // bug #033: lateral del Halcon
                try { Explode(puntoReal); } finally { impactoDirecto = null; SP.Operacion.PuntoDebilDelHalcon.EnCurso = null; }
                Expire();
                return true;
            }

            // VEHICULO. Antes esto se resolvia por distancia al ORIGEN del
            // vehiculo (hitRadius + 1.5 = una esfera de 2,5 m), y el casco
            // mide 1,1 m de medio ancho: se le pegaba al tanque disparando
            // hasta 1,4 metros al costado, con la bala pasando a la vista
            // por afuera. Ahora manda el collider de verdad.
            var vehiculo = colImpacto.GetComponentInParent<SP.Vehicles.Vehicle>();
            if (vehiculo != null)
            {
                int danoDirecto = Mathf.Max(1, Mathf.RoundToInt(damage * multiplicadorVsVehiculo));   // la trazadora de adorno (dano 0) no cobra
                if (mataLivianos && vehiculo.Health != null && vehiculo.Health.MaxHealth <= VidaMaximaDeVehiculoLiviano) danoDirecto = Mathf.Max(danoDirecto, vehiculo.Health.Current);   // Bug #25: el AP del canon tambien
                SP.Operacion.PuntoDebilDelHalcon.EnCurso = colImpacto.GetComponent<SP.Operacion.PuntoDebilDelHalcon>();   // bug #033: lateral del Halcon
                try { if (damage > 0) vehiculo.TakeDamage(danoDirecto, ownerId, velocity.sqrMagnitude > 1e-4f ? puntoReal - velocity.normalized * 5f : origenDeVuelo); }   // Ronda 13 (T4): origen del golpe para el anillo del HUD
                finally { SP.Operacion.PuntoDebilDelHalcon.EnCurso = null; }
                AvisarImpacto(puntoReal, normalReal, transform.forward, colImpacto, ownerTeam);
                EventBus.Instance.Publish(new EnvironmentHitEvent(ownerId, EnvironmentHitKind.Vehicle, puntoReal));
                PlayImpactSfx(EnvironmentHitKind.Vehicle, puntoReal, 0.55f);
                Dibuja.Choque.SpawnArmorSparks(puntoReal, normalReal);
                EstiloDeFuego.DibujarImpacto(puntoReal, normalReal, SP.Efectos.SuperficieDeCampo.Metal, Arma);
                Expire();
                return true;
            }

            // Si lo que frena la bala es un obstaculo destructible, cobra
            // el daño. Antes esto dependia de estar a menos de 1 metro del
            // ORIGEN del obstaculo, que con una barricada de casi 6 metros
            // de largo significaba que solo le pegabas cerca del pivote.
            var marca = colImpacto.GetComponentInParent<ObstacleMarker>();
            var luminaria = colImpacto.GetComponentInParent<Luminaria>();

            if (luminaria != null)
            {
                luminaria.TakeDamage(damage, puntoReal);
                Expire();
                return true;
            }

            var clase = marca != null ? EnvironmentHitKind.Obstacle : EnvironmentHitKind.Ground;
            var tImpacto = colImpacto.transform; var posAntes = tImpacto.position; var escalaAntes = tImpacto.lossyScale;
            if (marca != null) marca.TakeDamage(DanoAPropio(marca, damage, ownerId), puntoReal);
            // R20 (#995): si ESTE tiro derrumbo la cobertura o la aplasto de etapa, el punto ya no esta sobre nada: sin decal.
            bool sinSoporte = colImpacto == null || !colImpacto.enabled || !colImpacto.gameObject.activeInHierarchy || (marca != null && marca.IsCollapsed)
                || (tImpacto.position - posAntes).sqrMagnitude > 0.0025f || (tImpacto.lossyScale - escalaAntes).sqrMagnitude > 0.0025f;

            AvisarImpacto(puntoReal, normalReal, transform.forward, colImpacto, ownerTeam);
            EventBus.Instance.Publish(new EnvironmentHitEvent(ownerId, clase, puntoReal));
            PlayImpactSfx(clase, puntoReal, 0.5f);
            if (esDeVehiculoEnemigo) Dibuja.Choque.SpawnImpactoDeMetralla(puntoReal, normalReal);   // bug #187
            else ImpactCubes.Spawn(puntoReal, normalReal,
                marca != null ? ImpactSurface.Obstacle : ImpactSurface.Ground, damage);
            if (colImpacto != null) EstiloDeFuego.DibujarImpacto(puntoReal, normalReal, EstiloDeFuego.SuperficieEn(puntoReal, colImpacto), Arma);
            // R20 (#995): el decal queda anclado a la pieza tocada: si la pieza se retira, se apaga o se mueve, la marca se va con ella.
            UltimoDecal = sinSoporte ? null : DecalPool.Spawn(DecalKind.BulletHole, puntoReal, normalReal, 0.34f, colImpacto);
            UltimoColliderDelMundo = colImpacto; UltimoPuntoDelMundo = puntoReal; SerieDeImpactosDelMundo++;

            Expire();
            return true;
        }

        // ------------------------------------------------------------------
        // Item 192: cola de impacto por material
        // ------------------------------------------------------------------

        // Hasta ahora EnvironmentHitEvent solo movia particulas: pegarle al
        // blindaje de un tanque, a una pared o al piso producia tres
        // efectos visuales distintos y CERO sonido. Con la camara mirando
        // para otro lado el jugador no se enteraba de nada.
        //
        // Prioridad media-baja por defecto: los impactos son el suceso mas
        // frecuente del juego y no pueden ganarle en el pool a un disparo
        // ni a una muerte. Si el limite de voces los descarta, se descartan
        // -- para eso esta.
        internal static void PlayImpactSfx(EnvironmentHitKind kind, Vector3 point, float volume, float priority = 0.4f)
        {
            // La suite headless corre en Edit mode. AudioDirector lo
            // vuelve a chequear, pero salir antes evita hasta generar el
            // clip la primera vez.
            if (!Application.isPlaying) return;

            SfxKind sfx;
            switch (kind)
            {
                // Blindaje: multi-parcial agudo, "tink".
                case EnvironmentHitKind.Vehicle: sfx = SfxKind.ImpactMetal; break;
                // Los obstaculos de este juego son cobertura solida
                // (ObstacleMarker: bloques que bloquean el paso), asi que
                // suenan a piedra y no a chapa ni a tierra.
                case EnvironmentHitKind.Obstacle: sfx = SfxKind.ImpactStone; break;
                default: sfx = SfxKind.ImpactDirt; break;
            }

            // Estatico y con Instance null-safe: si todavia no hay
            // director (Edit mode, o antes de que se construya) devuelve
            // false en silencio en vez de tirar.
            SP.Mensajeria.Suena.En(sfx, point, volume, priority);
            // Capa extra de "tac" + ping de rebote contra blindaje: el impacto contra un vehiculo sonaba plano.
            if (kind == EnvironmentHitKind.Vehicle) SP.Mensajeria.Suena.En(SfxKind.BalaImpacto, point, volume * 0.8f, priority);
        }
    }
}
