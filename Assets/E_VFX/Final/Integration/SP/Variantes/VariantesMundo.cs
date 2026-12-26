// VFXFinal · Fase Coherencia · P2.13: destrucción, muerte, vegetación, terreno, outline, pantalla y logros · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using V = DaVinci.VFXFinal.Integration.SP.Variantes.VarianteEfectos;

namespace DaVinci.VFXFinal.Integration.SP.Variantes
{
    public static class VariantesMundo
    {
        public static void Registrar(V v)
        {
            v.Agregar<DestructionStageCue>(Etapa);
            v.Agregar<SurfaceDamageCue>(Degradacion);
            v.Agregar<SoldierPoseCue>(Muerte);
            v.Agregar<DissolveCue>(Disolucion);
            v.Agregar<SurfaceWetnessCue>(Terreno);
            v.Agregar<FoliageImpulseCue>(Rafaga);
            v.Agregar<FoliageBurnCue>(Vegetacion);
            v.Agregar<OutlineStateCue>(Outline);
            v.Agregar<ScreenShockCue>(Shock);
            v.Agregar<DamageVignetteCue>(Vineta);
            v.Agregar<CursadaPostCue>(Pasada);
            v.Agregar<HitMarkerCue>(Marcador);
            v.Agregar<HeadshotBurstCue>(Cabeza);
            v.Agregar<KillConfirmCue>(Baja);
            v.Agregar<KillTrailCue>(Estela);
            v.Agregar<StreakAuraCue>(Racha);
            v.Agregar<PickupAbsorbCue>(Recoger);
            v.Agregar<ObjectiveBeaconCue>(Objetivo);
            v.Agregar<MissionBannerCue>(Mision);
            v.Agregar<VictoryFinaleCue>(Victoria);
            v.Agregar<SoundCue>(Sonido);
        }

        /// <summary>EC-03: los restos salen hacia distinto lado (la etapa es la del juego).</summary>
        private static void Etapa(V v, string efecto, float k, in DestructionStageCue c, ICueBus bus)
        {
            uint s = V.Semilla(40, (int)V.Semilla(40, c.WorldPoint), c.Stage);
            var r = new DestructionStageCue(c.Target, c.Stage, c.StageCount, c.WorldPoint,
                V.Desviar(c.Direction, V.Elegir(s, 0, -40f, -15f, 15f, 40f), V.Elegir(s, 1, 0f, 0.3f, 0.7f)), c.Cause);
            bus.Publish(in r);
        }

        /// <summary>SH-OP-01: picado chico, boquete o mancha ancha con hollín.</summary>
        private static void Degradacion(V v, string efecto, float k, in SurfaceDamageCue c, ICueBus bus)
        {
            uint s = V.Semilla(41, c.WorldPoint);
            var r = new SurfaceDamageCue(c.Target, c.Integrity01, c.Stage, c.WorldPoint,
                c.Radius * V.Elegir(s, 0, 0.7f, 1f, 1.35f, 1.7f), Mathf.Clamp01(c.Burn01 * V.Elegir(s, 1, 0.8f, 1f, 1.25f)));
            bus.Publish(in r);
        }

        /// <summary>EC-04: caída según la causa (explosión rápida y torcida, fuego lenta) con dirección propia.</summary>
        private static void Muerte(V v, string efecto, float k, in SoldierPoseCue c, ICueBus bus)
        {
            if (c.Cause == DamageKind.Fire)
            {
                v.Quemados.Add(c.Target);
            }
            else
            {
                v.Quemados.Remove(c.Target);
            }

            uint s = V.Semilla(42, c.Target);
            float ritmo = c.Cause == DamageKind.Explosion ? 0.8f : c.Cause == DamageKind.Fire ? 1.3f : 1f;
            var r = new SoldierPoseCue(c.Target, c.State, V.Desviar(c.Direction, V.Elegir(s, 0, -35f, -12f, 12f, 35f)),
                c.DurationSeconds * ritmo * V.Elegir(s, 1, 0.85f, 1f, 1.2f), c.Cause);
            bus.Publish(in r);
        }

        /// <summary>SH-EL-03: cuánto tarda y hacia dónde se va; los quemados se deshacen lento y hacia arriba.</summary>
        private static void Disolucion(V v, string efecto, float k, in DissolveCue c, ICueBus bus)
        {
            uint s = V.Semilla(43, c.Target);
            bool ceniza = v.Quemados.Contains(c.Target);
            Vector3 dir = V.Desviar(c.Direction, V.Elegir(s, 0, -45f, 0f, 45f), ceniza ? 1.5f : V.Elegir(s, 1, 0f, 0.4f));
            var r = new DissolveCue(c.Target, c.DurationSeconds * V.Elegir(s, 2, 0.8f, 1f, 1.25f) * (ceniza ? 1.3f : 1f), dir, c.Reverse);
            bus.Publish(in r);
        }

        /// <summary>SH-OP-02: barro más o menos cargado según el momento del punto de humedad.</summary>
        private static void Terreno(V v, string efecto, float k, in SurfaceWetnessCue c, ICueBus bus)
        {
            uint s = V.Semilla(44, Mathf.FloorToInt(v.Segundos() / VariantesFuego.SegundosDeRegimen));
            var r = new SurfaceWetnessCue(Mathf.Clamp01(c.Wetness01 * V.Elegir(s, 0, 0.8f, 0.95f, 1.1f, 1.25f)),
                Mathf.Clamp01(c.AshCover01 * V.Elegir(s, 1, 0.8f, 1f, 1.2f)), c.RainIntensity01);
            bus.Publish(in r);
        }

        /// <summary>SH-TR-01: la onda sobre la vegetación llega más o menos lejos.</summary>
        private static void Rafaga(V v, string efecto, float k, in FoliageImpulseCue c, ICueBus bus)
        {
            uint s = V.Semilla(45, c.Position);
            var r = new FoliageImpulseCue(c.Position, c.Radius * V.Elegir(s, 0, 0.8f, 1f, 1.25f, 1.5f),
                Mathf.Clamp01(c.Strength01 * V.Elegir(s, 1, 0.75f, 1f, 1.3f)));
            bus.Publish(in r);
        }

        private static void Vegetacion(V v, string efecto, float k, in FoliageBurnCue c, ICueBus bus)
        {
            uint s = V.Semilla(46, c.Target);
            var r = new FoliageBurnCue(c.Target, Mathf.Clamp01(c.Burn01 * V.Elegir(s, 0, 0.75f, 0.9f, 1.05f, 1.2f)));
            bus.Publish(in r);
        }

        /// <summary>SH-EL-01: realce propio de cada blanco (la categoría, y con ella el color, no cambia).</summary>
        private static void Outline(V v, string efecto, float k, in OutlineStateCue c, ICueBus bus)
        {
            uint s = V.Semilla(47, c.Target);
            float realce = c.Enabled ? Mathf.Clamp01(c.Boost01 + V.Elegir(s, 0, 0f, 0.08f, 0.16f, 0.24f)) : c.Boost01;
            var r = new OutlineStateCue(c.Target, c.Category, c.Enabled, realce);
            bus.Publish(in r);
        }

        /// <summary>PP-01: golpe corto o aturdimiento largo.</summary>
        private static void Shock(V v, string efecto, float k, in ScreenShockCue c, ICueBus bus)
        {
            uint s = V.Semilla(48, c.WorldPosition);
            var r = new ScreenShockCue(c.WorldPosition, Mathf.Clamp01(c.Strength01 * V.Elegir(s, 0, 0.8f, 1f, 1.2f)),
                c.DurationSeconds * V.Elegir(s, 1, 0.75f, 1f, 1.3f));
            bus.Publish(in r);
        }

        /// <summary>PP-03: perfiles de bala y de fuego; el lado del golpe se respeta.</summary>
        private static void Vineta(V v, string efecto, float k, in DamageVignetteCue c, ICueBus bus)
        {
            uint s = V.Semilla(49, c.WorldDirection * 3f);
            var r = new DamageVignetteCue(Mathf.Clamp01(c.Hit01 * V.Elegir(s, 0, 0.8f, 1f, 1.15f, 1.3f)), c.LowHealth01,
                Mathf.Clamp01(c.Burning01 * V.Elegir(s, 1, 0.85f, 1f, 1.15f)), c.WorldDirection);
            bus.Publish(in r);
        }

        /// <summary>CU-07 / CU-08: cuánto pixela o trama.</summary>
        private static void Pasada(V v, string efecto, float k, in CursadaPostCue c, ICueBus bus)
        {
            uint s = V.Semilla(50, (int)c.Pass, Mathf.FloorToInt(v.Segundos()));
            var r = new CursadaPostCue(c.Pass, c.On, Mathf.Clamp01(c.Amount01 * V.Elegir(s, 0, 0.75f, 0.9f, 1.05f, 1.2f)));
            bus.Publish(in r);
        }

        private static void Marcador(V v, string efecto, float k, in HitMarkerCue c, ICueBus bus)
        {
            uint s = V.Semilla(51, (int)c.Zone, Mathf.FloorToInt(v.Segundos() * 10f));
            var r = new HitMarkerCue(c.Zone, c.Lethal, Mathf.Clamp01(c.Strength01 * V.Elegir(s, 0, 0.75f, 0.9f, 1.05f, 1.2f)));
            bus.Publish(in r);
        }

        private static void Cabeza(V v, string efecto, float k, in HeadshotBurstCue c, ICueBus bus)
        {
            uint s = V.Semilla(52, c.Point);
            var r = new HeadshotBurstCue(c.Point, V.Desviar(c.Direction, V.Elegir(s, 0, -30f, -10f, 10f, 30f), V.Elegir(s, 1, 0f, 0.35f)));
            bus.Publish(in r);
        }

        private static void Baja(V v, string efecto, float k, in KillConfirmCue c, ICueBus bus)
        {
            uint s = V.Semilla(53, c.Position);
            Vector3 corrido = new Vector3(V.Elegir(s, 0, -0.2f, 0f, 0.2f), V.Elegir(s, 1, 0f, 0.15f, 0.3f), 0f);
            var r = new KillConfirmCue(c.Position + corrido, c.Value, c.ValueIsMeters, c.Headshot);
            bus.Publish(in r);
        }

        /// <summary>LG-05: la estela sale desde alturas distintas.</summary>
        private static void Estela(V v, string efecto, float k, in KillTrailCue c, ICueBus bus)
        {
            uint s = V.Semilla(54, c.From);
            var r = new KillTrailCue(c.From + new Vector3(V.Elegir(s, 0, -0.25f, 0.25f), V.Elegir(s, 1, 0f, 0.4f, 0.8f),
                V.Elegir(s, 2, -0.25f, 0.25f)));
            bus.Publish(in r);
        }

        private static void Racha(V v, string efecto, float k, in StreakAuraCue c, ICueBus bus)
        {
            uint s = V.Semilla(55, c.Level, Mathf.FloorToInt(v.Segundos()));
            var r = new StreakAuraCue(c.Level, c.Level01, Mathf.Clamp01(c.Pulse01 * V.Elegir(s, 0, 0.7f, 0.9f, 1.1f, 1.3f)), c.Fury);
            bus.Publish(in r);
        }

        private static void Recoger(V v, string efecto, float k, in PickupAbsorbCue c, ICueBus bus)
        {
            uint s = V.Semilla(56, c.Position);
            var r = new PickupAbsorbCue(c.Position + Vector3.up * V.Elegir(s, 0, 0f, 0.1f, 0.2f, 0.3f), c.Collector, c.Kind);
            bus.Publish(in r);
        }

        /// <summary>
        /// Los logros que leen <see cref="EffectTuningCue"/> (LG-06, 08 y 10) reciben antes una de cuatro intensidades
        /// sobre la del jugador. Apagado (intensidad 0) no se les manda nada.
        /// </summary>
        private static void Intensidad(int numero, uint semilla, float intensidad, ICueBus bus)
        {
            if (intensidad <= 0f)
            {
                return;
            }

            var ajuste = new EffectTuningCue(numero, true, Mathf.Min(1.5f, intensidad * V.Elegir(semilla, 0, 0.8f, 0.95f, 1.1f, 1.25f)));
            bus.Publish(in ajuste);
        }

        private static void Objetivo(V v, string efecto, float k, in ObjectiveBeaconCue c, ICueBus bus)
        {
            if (c.State != ObjectiveState.Hidden)
            {
                Intensidad(35, V.Semilla(57, c.Index, (int)c.State), k, bus);
            }

            bus.Publish(in c);
        }

        private static void Mision(V v, string efecto, float k, in MissionBannerCue c, ICueBus bus)
        {
            Intensidad(37, V.Semilla(58, c.MissionId, (int)c.Kind, c.Kills), k, bus);
            bus.Publish(in c);
        }

        private static void Victoria(V v, string efecto, float k, in VictoryFinaleCue c, ICueBus bus)
        {
            Intensidad(39, V.Semilla(59, c.Score), k, bus);
            bus.Publish(in c);
        }

        /// <summary>Todo sonido puntual de un efecto sale con uno de cinco tonos.</summary>
        private static void Sonido(V v, string efecto, float k, in SoundCue c, ICueBus bus)
        {
            uint s = V.Semilla(60, (int)c.Id, (int)V.Semilla(60, c.Position), Mathf.FloorToInt(v.Segundos() * 10f));
            var r = new SoundCue(c.Id, c.Position, c.Volume01, c.Pitch * V.Elegir(s, 0, 0.93f, 0.97f, 1f, 1.03f, 1.07f));
            bus.Publish(in r);
        }
    }
}
