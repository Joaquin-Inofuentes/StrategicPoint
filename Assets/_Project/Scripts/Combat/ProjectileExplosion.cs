using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Presentation;
using static SP.Combat.Projectile;
using static SP.Combat.ProjectileEfectosExplosion;

namespace SP.Combat
{
    // El dano de una explosion: linea de vista, caida con la distancia, soldados, vehiculos y coberturas.
    internal static class ProjectileExplosion
    {
        // Granada del tanque: reparte daño a todo lo que esté adentro del
        // radio (soldados enemigos Y vehículos), y dibuja la esfera de
        // explosión que pide el jugador -- crece rápido y se achica de
        // golpe, representando visualmente la zona de daño real.
        // Fraccion de daño que conserva la explosion en el borde del radio.
        // No es 0 a proposito: una esquirla en el limite tiene que doler
        // algo, y con 0 el ultimo metro del radio no haria nada.
        const float DanoMinimoEnElBorde = 0.3f;

        // Buffer del chequeo de cobertura contra la explosion.
        static readonly RaycastHit[] BufferExplosion = new RaycastHit[8];

        // La onda no dobla esquinas: si entre el centro de la explosion y
        // la victima hay un solido, no le llega.
        static bool LaExplosionAlcanza(Vector3 centro, Vector3 victima, Transform ignorar = null)
        {
            var delta = victima - centro;
            float dist = delta.magnitude;
            if (dist < 0.0001f) return true;

            int n = Physics.RaycastNonAlloc(centro, delta / dist, BufferExplosion, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = BufferExplosion[i].collider;
                if (c == null) continue;
                if (ignorar != null && c.transform.IsChildOf(ignorar)) continue;
                if (!SP.Core.NavService.BlocksMovement(c) || NoFrenaBalas.Tiene(c)) continue;
                return false;
            }
            return true;
        }

        // Bug #047: contra un vehiculo la linea de vista iba al PIVOTE, que en las camionetas esta a ras del piso: el rayo
        // chocaba con el suelo (o con el propio casco) y un obus que reventaba pegado a la camioneta no le hacia nada.
        // Se apunta al centro de su caja y se ignoran sus propios colliders.
        static bool LaExplosionAlcanzaVehiculo(Vector3 centro, SP.Vehicles.Vehicle v)
        {
            var col = v.GetComponentInChildren<Collider>();
            var destino = col != null && col.enabled ? col.bounds.center : v.transform.position + Vector3.up * 0.8f;
            return LaExplosionAlcanza(centro, destino, v.transform);
        }

        // Ronda 13 (T3, D5): el coeficiente de dano propio vale tambien contra las torres destruibles (no contra luminarias, barriles ni coberturas),
        // solo cuando pega tu bando.
        internal static int DanoAPropio(ObstacleMarker marca, int amount, int duenoId)
        {
            if (marca == null || duenoId < 0 || marca.GetComponentInParent<SP.Operacion.TorreDestruible>() == null) return amount;
            var atacante = ActorRegistry.FindById(duenoId);
            if (atacante == null || atacante.Team != TeamId.Player) return amount;
            float k = SP.Core.AjustesDeDano.Propio;
            return Mathf.Approximately(k, 1f) ? amount : Mathf.Max(1, Mathf.RoundToInt(amount * k));
        }

        // Ronda 13 (T2): distancia de un punto al casco del vehiculo = la del collider solido mas cercano (ClosestPoint). Sin colliders,
        // cae al pivote. Los MeshCollider no convexos no soportan ClosestPoint: se usa su caja.
        static readonly System.Collections.Generic.List<Collider> bufferCascos = new System.Collections.Generic.List<Collider>(8);
        static float DistanciaAlCasco(SP.Vehicles.Vehicle v, Vector3 punto)
        {
            float pivote = Vector3.Distance(v.transform.position, punto);
            if (pivote > 40f) return pivote;
            v.GetComponentsInChildren(false, bufferCascos);
            float mejor = float.MaxValue;
            for (int i = 0; i < bufferCascos.Count; i++)
            {
                var c = bufferCascos[i];
                if (c == null || !c.enabled || c.isTrigger) continue;
                Vector3 p = c.PuntoMasCercano(punto);
                float d = Vector3.Distance(p, punto);
                if (d < mejor) mejor = d;
            }
            bufferCascos.Clear();
            return mejor == float.MaxValue ? pivote : Mathf.Min(mejor, pivote);
        }

        static readonly Collider[] bufferExplosion = new Collider[160];
        static readonly HashSet<ObstacleMarker> marcasGolpeadas = new HashSet<ObstacleMarker>();

        static void DanarObstaculos(Vector3 point, float radius, int damage, int ownerId = -1)
        {
            // Sin los trozos en vuelo (capa de fragmentos): son hasta 256 colliders que no son obstaculos y llenaban el buffer.
            int n = Physics.OverlapSphereNonAlloc(point, radius, bufferExplosion, ~(1 << SP.Presentation.Fragmentador.LayerSinRayos), QueryTriggerInteraction.Ignore);
            marcasGolpeadas.Clear();
            DanoDeExplosionEnCurso = true;
            try
            {
                for (int i = 0; i < n; i++)
                {
                    var c = bufferExplosion[i];
                    if (c == null) continue;
                    var luminaria = c.GetComponentInParent<Luminaria>();
                    if (luminaria != null)
                    {
                        if (Vector3.Distance(c.PuntoMasCercano(point), point) <= AlcanceDeExplosionSobreLuminarias) luminaria.TakeDamage(1000, point);
                        continue;
                    }
                    var marca = c.GetComponentInParent<ObstacleMarker>();
                    if (marca == null || marca.IsCollapsed || !marcasGolpeadas.Add(marca)) continue;
                    float d = Vector3.Distance(c.PuntoMasCercano(point), point);
                    float k = 1f - Mathf.Clamp01(d / Mathf.Max(0.1f, radius));
                    marca.TakeDamage(DanoAPropio(marca, Mathf.Max(1, Mathf.RoundToInt(damage * FactorDanoDeExplosionAObstaculos * Mathf.Lerp(0.35f, 1f, k))), ownerId), point);
                }
            }
            finally { DanoDeExplosionEnCurso = false; }
        }

        static readonly List<ObstacleMarker> pendientesDeGranada = new List<ObstacleMarker>();

        internal static void DestruirObstaculosEnRadio(Vector3 point, float radius, int ownerId = -1)
        {
            // Primero se JUNTAN las marcas y despues se derriban: derribar una (un barril que estalla, un arbol que contagia) reutiliza bufferExplosion.
            int n = Physics.OverlapSphereNonAlloc(point, radius, bufferExplosion, ~0, QueryTriggerInteraction.Ignore);
            pendientesDeGranada.Clear();
            for (int i = 0; i < n; i++)
            {
                var c = bufferExplosion[i];
                if (c == null) continue;
                var marca = c.GetComponentInParent<ObstacleMarker>();
                if (marca == null || marca.IsCollapsed || !marca.EsDestruible || pendientesDeGranada.Contains(marca)) continue;
                if (Vector3.Distance(c.PuntoMasCercano(point), point) > radius) continue;
                pendientesDeGranada.Add(marca);
            }
            var lista = pendientesDeGranada.ToArray();
            DanoDeExplosionEnCurso = true;
            try
            {
                foreach (var marca in lista)
                {
                    if (marca == null || marca.IsCollapsed) continue;
                    marca.TakeDamage(Mathf.Max(1, marca.CurrentHealth), point);
                    DestruidosPorGranada++;
                }
            }
            finally { DanoDeExplosionEnCurso = false; }
        }

        internal static void ExplodeAt(Vector3 point, float radius, int damage, int ownerId, TeamId? spareTeam, SP.Vehicles.Vehicle ignoreVehicle = null, float multiplicadorVsVehiculo = 1f, SP.Vehicles.Vehicle impactoDirecto = null, bool mataLivianos = false, TipoDeExplosion tipo = TipoDeExplosion.Canon)
        {
            // En red las explosiones las decide el anfitrion: el invitado muestra las que le avisan.
            if (SP.Red.CampanaEnRed.SoyInvitado && !SP.Red.CoopDeCampana.Copiando && SP.Red.CoopDeCampana.Activo != null) return;
            AlExplotar?.Invoke(point, radius, tipo);
            long pTot = SP.Core.PerfSec.T(), pT = pTot;
            SP.Efectos.InfluenciaDeCampo.Explosion(point, radius);   // D6: prende aceite, levanta polvo y hace ruido
            SP.Enemigos.MinaDeZapador.Explosion(point, radius);   // una explosion cercana hace estallar las minas del zapador
            UnityEngine.Profiling.Profiler.BeginSample("Exp.Obstaculos");
            DanarObstaculos(point, radius, damage, ownerId);
            UnityEngine.Profiling.Profiler.EndSample();
            SP.Core.PerfSec.F(S_ExpObst, pT); pT = SP.Core.PerfSec.T();
            UnityEngine.Profiling.Profiler.BeginSample("Exp.Actores");
            // for por indice y no foreach: TakeDamage publica EntityDiedEvent y cualquier suscriptor que cree o de de baja un soldado modifica
            // la lista mientras se la recorre (InvalidOperationException). El contador se relee cada vuelta.
            var actoresExplosion = ActorRegistry.All;
            for (int ia = 0; ia < actoresExplosion.Count; ia++)
            {
                var s = actoresExplosion[ia];
                if (s == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                bool amigo = spareTeam.HasValue && s.Team == spareTeam.Value;
                if (amigo && !(spareTeam.Value == TeamId.Player && Dificultad.FuegoAmigoExplosivo)) continue;
                float dist = Vector3.Distance(s.transform.position, point);
                if (dist > radius) continue;

                // BUG REAL 1: la onda atravesaba las paredes. Reparte por
                // distancia pura, sin mirar que hay en el medio, asi que
                // un cañonazo del tanque de un lado del Muro mataba a los
                // que estaban del otro. Con el escenario ya solido para
                // balas y para caminar, la cobertura frenaba todo menos lo
                // que mas deberia frenar.
                if (!LaExplosionAlcanza(point, s.transform.position)) continue;

                // BUG REAL 2: el daño era PLANO en todo el radio. El
                // empujon si tenia caida (strength, unas lineas mas
                // abajo), pero el daño no: estar rozando el borde de la
                // explosion dolia exactamente igual que estar sentado en
                // el epicentro. Ahora cae linealmente del centro al borde,
                // con un piso para que el ultimo metro siga contando.
                float cercania = 1f - Mathf.Clamp01(dist / radius);
                int danoReal = Mathf.Max(1, Mathf.RoundToInt(damage * Mathf.Lerp(DanoMinimoEnElBorde, 1f, cercania)));
                if (amigo) danoReal = Mathf.Max(1, danoReal / 2);   // fuego amigo: la mitad
                s.Health.TakeDamage(danoReal, ownerId);
                // Item 55: quien muere por la explosion sale despedido como muneco articulado.
                if (!s.Health.IsAlive) RagdollDeExplosion.Lanzar(s, point, RagdollDeExplosion.FuerzaBase * Mathf.Lerp(0.6f, 1.3f, cercania));

                // Antes el daño en area no movia a nadie: una granada se
                // veia igual que un disparo puntual. El empuje es
                // proporcional a la cercania al centro y no toca el
                // estado de la IA -- el soldado sigue bajo su control
                // normal en el frame siguiente, solo cambio de lugar.
                Vector3 away = s.transform.position - point;
                away.y = 0f;
                if (away.sqrMagnitude < 0.0001f)
                {
                    // Mismo criterio que el vector principal (arriba): el empuje de
                    // una granada es lateral, nunca vertical. Random.insideUnitSphere
                    // tenia componente Y y podia lanzar al soldado para arriba si
                    // caia justo en el epicentro.
                    var randomXZ = Random.insideUnitCircle;
                    away = new Vector3(randomXZ.x, 0f, randomXZ.y);
                    if (away.sqrMagnitude < 0.0001f) away = Vector3.forward; // caso degenerado de insideUnitCircle (~(0,0)): direccion fija
                }
                float strength = 1f - Mathf.Clamp01(dist / radius);
                s.transform.position += away.normalized * strength * 2.2f;
            }

            // Tercer barrido por frame que tambien se va: la explosion si
            // reparte a TODOS los vehiculos en radio, asi que aca el orden
            // no importa y la semantica queda identica.
            UnityEngine.Profiling.Profiler.EndSample();   // Exp.Actores
            SP.Core.PerfSec.F(S_ExpAct, pT); pT = SP.Core.PerfSec.T();
            UnityEngine.Profiling.Profiler.BeginSample("Exp.Vehiculos");
            var explosionVehicles = SP.Core.WorldSystemsRegistry.Vehicles;
            for (int i = 0; i < explosionVehicles.Count; i++)
            {
                var vehicle = explosionVehicles[i];
                if (vehicle == null || vehicle == ignoreVehicle) continue;
                if (spareTeam.HasValue && vehicle.Bando == spareTeam.Value && !(spareTeam.Value == TeamId.Player && Dificultad.FuegoAmigoExplosivo)) continue;   // mismo criterio que con los soldados
                // Ronda 13 (T2): la distancia va al punto MAS CERCANO del casco (no al pivote: en el helicoptero la cola quedaba a >5 m y la nariz a ~0,4).
                float distV = vehicle == impactoDirecto ? 0f : DistanciaAlCasco(vehicle, point);
                if (distV > radius) continue;
                if (vehicle != impactoDirecto && !LaExplosionAlcanzaVehiculo(point, vehicle)) continue;
                float cercaniaV = 1f - Mathf.Clamp01(distV / radius);
                int danoV = Mathf.Max(1, Mathf.RoundToInt(damage * multiplicadorVsVehiculo * Mathf.Lerp(DanoMinimoEnElBorde, 1f, cercaniaV)));
                // Bug #055: "el vehiculo tras recibir un proyectil de estos sea destruido". Un arma antivehiculo (lanzacohetes,
                // multiplicador >= 2) revienta de un impacto a cualquier vehiculo liviano (camionetas: <= 250 de vida).
                if ((multiplicadorVsVehiculo >= 2f || mataLivianos) && vehicle.Health != null && vehicle.Health.MaxHealth <= VidaMaximaDeVehiculoLiviano)
                    danoV = Mathf.Max(danoV, vehicle.Health.Current);
                SP.Vehicles.Vehicle.DanoDeExplosionEnCurso = true;   // WP9b: el jefe solo siente explosiones (una bala directa hace 1)
                try { vehicle.TakeDamage(danoV, ownerId, point); }   // Ronda 13 (T4): origen = punto de la explosion
                finally { SP.Vehicles.Vehicle.DanoDeExplosionEnCurso = false; }
            }

            UnityEngine.Profiling.Profiler.EndSample();   // Exp.Vehiculos
            SP.Core.PerfSec.F(S_ExpVeh, pT);
            // 2026-12-15 (bug #80 "se traba con muchas explosiones"): el DANO ya se aplico arriba y siempre es inmediato; lo VISUAL y SONORO
            // (sprites, crater, polvo, escombros, audio, sacudida de camara) tiene presupuesto por frame. Si caen mas de MaxExplosionesVisualesPorFrame
            // en el mismo frame, el resto se muestra en los frames siguientes (cola); si la cola se llena, las mas viejas se descartan.
            UnityEngine.Profiling.Profiler.BeginSample("Exp.Fx");
            if (Time.frameCount != frameDeEfectos) { frameDeEfectos = Time.frameCount; efectosEnElFrame = 0; }
            if (!Application.isPlaying || efectosEnElFrame < MaxExplosionesVisualesPorFrame) { efectosEnElFrame++; EfectosDeExplosion(point, radius, ownerId, spareTeam, tipo); ExplosionesConEfectoInmediato++; }
            else
            {
                if (colaDeEfectos.Count >= MaxColaDeEfectos) { colaDeEfectos.Dequeue(); ExplosionesSinEfectoPorCola++; }
                colaDeEfectos.Enqueue(new EfectoPendiente { Punto = point, Radio = radius, Dueno = ownerId, Bando = spareTeam, Tipo = tipo });
                ExplosionesDiferidas++;
            }
            UnityEngine.Profiling.Profiler.EndSample();   // Exp.Fx
            SP.Core.PerfSec.F(S_ExpTotal, pTot);
        }

        static readonly int S_ExpObst = SP.Core.PerfSec.Id("Expl.Obstaculos"), S_ExpAct = SP.Core.PerfSec.Id("Expl.Actores"), S_ExpVeh = SP.Core.PerfSec.Id("Expl.Vehiculos"), S_ExpTotal = SP.Core.PerfSec.Id("Expl.TOTAL");
    }
}
