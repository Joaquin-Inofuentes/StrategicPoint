using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using static SP.Ai.AiBrain;

namespace SP.Ai
{
    // Elegir cobertura en combate e ir hacia ella.
    internal sealed class AiCoberturaBusqueda : AiContexto
    {
        readonly AiCoberturaPuesto puesto;

        internal AiCoberturaBusqueda(AiBrain m, AiCoberturaPuesto puesto) : base(m) { this.puesto = puesto; }

        const float SegundosEntreGritos = 6f;
        static float proximoGrito;

        // Enemigo en combate: va a una cobertura desde la que pueda seguir
        // disparando, se agacha y dispara. Devuelve true mientras esta
        // CORRIENDO hacia ella (ese tick no dispara).
        internal bool TickCoberturaTactica(float dt)
        {
            if (!BuscaCoberturaSolo || target == null) return false;

            if (yendoACobertura)
            {
                self.Motor.SetCrouching(false);
                if (FuegoDeCoberturaHerido(dt)) return true;
                if (AdvanceTo(coberturaPunto, 0.6f, dt)) EntrarEnCoberturaTactica();
                else return true;
            }

            int version = VersionDeCobertura;
            if (enCobertura)
            {
                // v5: ya cubierto, pero si cambio la situacion (se hirio, recargo, hay otra claramente mejor) se muda.
                if (CoberturasPuntuadas.Usa(version, CoberturasPuntuadas.F_MUDARSE) && !coberturaPorOrden)
                {
                    relojReevaluar -= dt;
                    if (relojReevaluar <= 0f)
                    {
                        relojReevaluar = 2.5f;
                        if (CoberturasPuntuadas.TryElegir(self.transform.position, target, self, 12f, EffectiveAttackRange, Vida01, version, Recargando, coberturaPunto, out var otra)
                            && (otra.punto - coberturaPunto).sqrMagnitude > 2f * 2f)
                        {
                            // Puntaje de la actual: se re-evalua restringido a ella con la histeresis ya sumada.
                            if (CoberturasPuntuadas.TryElegir(coberturaPunto, target, self, 1.2f, EffectiveAttackRange, Vida01, version, Recargando, coberturaPunto, out var actualE)
                                ? otra.puntaje > actualE.puntaje + 0.5f : true)
                            {
                                CambiosDeCobertura++;
                                coberturaPunto = otra.punto; coberturaDueno = otra.dueno;
                                enCobertura = false; yendoACobertura = true;
                                PlanPathTo(otra.punto);
                                return true;
                            }
                        }
                    }
                }
                return false;
            }

            relojTactico -= dt;
            if (relojTactico > 0f) return false;
            if (!CoberturasPuntuadas.PuedeBuscar()) { relojTactico = 0.02f; return false; }   // sin presupuesto este frame (busquedas con raycasts): reintenta el proximo
            relojTactico = 0.5f + (self.Id % 5) * 0.08f;   // #227: antes 1,2 s + 0,15 por Id: tardaban en decidir cubrirse

            float dActual = Vector3.Distance(self.transform.position, target.transform.position);
            // Decision ponderada: sano y sin presion NO se cubre (cubrirse cuesta fuego: solo dispara mientras asoma)...
            bool sinPresion = false;
            if (CoberturasPuntuadas.Usa(version, CoberturasPuntuadas.F_DECIDIR))
            {
                int amenazas = CoberturasPuntuadas.AmenazasSobre(self);
                UltimaPresion = CoberturasPuntuadas.Presion(Vida01, Recargando, amenazas, dActual, EffectiveAttackRange);
                sinPresion = UltimaPresion <= CoberturasPuntuadas.UmbralDeCubrirse;
            }
            Vector3 punto; Collider dueno;
            if (sinPresion)
            {
                // ...salvo (bug #061) una cobertura A MANO desde la que sigue disparando: cuesta poco y es lo que haria
                // cualquiera. Medido en la ciudad: con 26 enemigos peleando se cubria 1, porque la escuadra (3) no alcanza
                // para "presionar" a un enemigo sano.
                if (!CoberturasPuntuadas.TryElegir(self.transform.position, target, self, RadioDeCoberturaAMano, EffectiveAttackRange, Vida01, version, Recargando, null, out var cerca, Herido ? float.MaxValue : dActual + MargenParaCubrirse)
                    || !cerca.puedeDisparar) { sinCoberturaAMano = true; return false; }
                punto = cerca.punto; dueno = cerca.dueno;
            }
            else if (version >= 1)
            {
                // WP4: un sano no se aleja del blanco para cubrirse (el herido si: se protege); el filtro va DENTRO de la eleccion para que
                // no descarte la mejor por una peor que si sirve.
                float tope = Herido ? float.MaxValue : dActual + MargenParaCubrirse;
                if (!CoberturasPuntuadas.TryElegir(self.transform.position, target, self, RadioDeCoberturaAMano, EffectiveAttackRange, Vida01, version, Recargando, null, out var el, tope)) { sinCoberturaAMano = true; return false; }
                punto = el.punto; dueno = el.dueno;
            }
            else if (!Coberturas.TryCoberturaDeTiro(self.transform.position, target, self, 12f,
                    EffectiveAttackRange * 0.45f, EffectiveAttackRange * 0.9f, out punto, out dueno)) return false;
            sinCoberturaAMano = false;
            CoberturasElegidas++;
            // Solo si de verdad cambia algo: no correr 1 m, ni alejarse.
            if ((punto - self.transform.position).sqrMagnitude < 1.5f * 1.5f)
            {
                // WP4: ya esta parado en la cobertura que eligio (la tomo en el camino o es su puesto): la ocupa de verdad (agachado y con el
                // ciclo oculto/asoma) en vez de quedarse al descubierto a un paso de ella.
                coberturaPunto = punto; coberturaDueno = dueno; coberturaPorOrden = false;
                EntrarEnCoberturaTactica();
                return false;
            }
            if (!Herido && Vector3.Distance(punto, target.transform.position) > dActual + MargenParaCubrirse) return false;   // WP4: el herido si puede alejarse

            coberturaPunto = punto;
            coberturaDueno = dueno;
            coberturaPorOrden = false;
            yendoACobertura = true;
            PlanPathTo(punto);
            // Un solo grito por escuadra cada 6 s (sonaba 37 veces en 2 min), y con su sonido, no el de "enemigo a la vista".
            if (Time.time >= proximoGrito || proximoGrito - Time.time > SegundosEntreGritos + 0.1f)   // lo segundo: partida nueva (con margen: el redondeo lo gritaba dos veces)
            {
                proximoGrito = Time.time + SegundosEntreGritos;
                Feedback.Accion(SfxKind.CoverTake, "¡A CUBIERTO!", self.transform.position, Feedback.Bad, aviso: false, pulso: false, volumen: 0.45f);
            }
            return true;
        }

        // Ir a la cobertura mas cercana DESDE LA QUE SE LE PUEDE DISPARAR al blanco. Devuelve false si no hay ninguna que sirva.
        internal bool CubrirseDe(Soldier objetivo, float dt, float radio = RadioDeBusquedaDeCobertura, float maxDistAlBlanco = float.MaxValue, float factorRango = 1f)
        {
            relojDeCobertura += dt;
            bool toca = !tieneCobertura || relojDeCobertura >= RefrescoDeCobertura;
            if (toca && !SP.Core.CoberturasPuntuadas.PuedeBuscar()) { if (!tieneCobertura) return false; toca = false; }   // presupuesto de busquedas por frame
            if (toca)
            {
                relojDeCobertura = 0f;
                Vector3 elegida = Vector3.zero;
                if (VersionDeCobertura >= 1)
                {
                    tieneCobertura = SP.Core.CoberturasPuntuadas.TryElegir(self.transform.position, objetivo, self, radio,
                        EffectiveAttackRange * factorRango, Vida01, VersionDeCobertura, Recargando, tieneCobertura ? coberturaElegida : (Vector3?)null, out var el, maxDistAlBlanco);
                    if (tieneCobertura) elegida = el.punto;
                }
                else
                    tieneCobertura = SP.Core.Coberturas.TryMejorCobertura(
                        self.transform.position, objetivo, self, RadioDeBusquedaDeCobertura,
                        EffectiveAttackRange * 0.85f, out elegida);
                if (!tieneCobertura) return false;
                coberturaElegida = elegida;
            }
            if (!tieneCobertura) return false;
            AdvanceTo(coberturaElegida, DistanciaEnLaCobertura, dt);
            return true;
        }

        // Herido y corriendo a cubrirse: 0,9 s corriendo, y despues se frena, gira hacia el blanco y le tira una rafaga corta.
        // Devuelve true si este tick lo uso para disparar (no camina).
        internal bool FuegoDeCoberturaHerido(float dt)
        {
            if (!Humanizada || !Herido || target == null || !target.Health.IsAlive) { disparandoHerido = false; correrHerido = 0f; return false; }
            if (!disparandoHerido)
            {
                correrHerido += dt;
                if (correrHerido < 0.9f || !TieneLineaDeTiro(target)) return false;
                disparandoHerido = true;
                rafagaRestante = Random.Range(2, 4);
                pausaRestante = 0f;
                reaccionPendiente = false;
            }
            self.Motor.LookTowards(target.transform.position, dt);
            self.Weapon.Tick(dt);
            var muzzle = self.Weapon.Muzzle;
            Vector3 origen = muzzle != null ? muzzle.position : self.transform.position;
            Vector3 dir = target.transform.position - origen;
            Vector3 plano = target.transform.position - self.transform.position; plano.y = 0f;
            bool apunta = plano.sqrMagnitude < 0.0001f || Vector3.Angle(self.transform.forward, plano) <= aimToleranceDeg;
            if (apunta && dir.sqrMagnitude > 0.0001f && self.Weapon.TryFire(self.transform.position, dir.normalized, DispersionMinima * 1.5f))
                rafagaRestante--;
            if (rafagaRestante <= 0) { disparandoHerido = false; correrHerido = 0f; }
            return true;
        }

        void EntrarEnCoberturaTactica() => puesto.EntrarEnCoberturaTactica();
    }
}
