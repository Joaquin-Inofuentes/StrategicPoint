using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Integration.SP.Variantes;
using SP.EditorTools;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Coherencia
{
    // COH-VAR-A/B/C (7.D): 200 eventos con semillas distintas dan >= 4 variantes por cue; la misma semilla repite.
    // Vive del lado de los efectos (I-2: el juego no los nombra). ChecksCoherencia.CorrerTodos las encuentra por [Coherencia].
    public static class CoherenciaVariantes
    {
        sealed class VarBus : ICueBus
        {
            public readonly List<object> Cues = new List<object>();
            public void Publish<T>(in T cue) where T : struct, ICue => Cues.Add(cue);
            public ISubscription Subscribe<T>(MessageHandler<T> handler) where T : struct, ICue => null;
        }

        sealed class VarAjuste : IEffectTuning
        {
            public float Valor = 1f;
            public bool IsEnabled(string effectCode) => Valor > 0f;
            public float Intensity(string effectCode) => Valor;
        }

        static Vector3 VarPos(int i) => new Vector3(i * 1.7f, 0.5f, (i % 17) * 2.3f);

        // Lo que distingue a un evento de otro: cada campo publicado, con los vectores medidos contra la entrada.
        static string VarFirma(object entrada, List<object> salida)
        {
            var sb = new StringBuilder();
            foreach (var cue in salida)
            {
                sb.Append(cue.GetType().Name);
                foreach (var f in cue.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance).OrderBy(x => x.Name))
                {
                    object v = f.GetValue(cue);
                    if (v is Vector3 p)
                    {
                        if (cue.GetType() == entrada.GetType()) p -= (Vector3)f.GetValue(entrada);
                        sb.Append(' ').Append(p.ToString("F2"));
                    }
                    else if (v is float n) sb.Append(' ').Append(n.ToString("F3"));
                }
                sb.Append(';');
            }
            return sb.ToString();
        }

        static void VarProbar<T>(List<string> fallas, Func<int, T> entrada) where T : struct, ICue
        {
            string nombre = typeof(T).Name;
            var firmas = new HashSet<string>();
            for (int i = 0; i < 200; i++)
            {
                T cue = entrada(i);
                float t = i * 50f;
                string a = null;
                for (int pasada = 0; pasada < 2; pasada++)
                {
                    var v = VarianteEfectos.Crear();
                    v.Segundos = () => t;
                    if (!v.TieneRegla(typeof(T))) { fallas.Add(nombre + ": sin regla"); return; }
                    var bus = new VarBus();
                    v.Publish("LG-08", 1f, in cue, bus);
                    string firma = VarFirma(cue, bus.Cues);
                    if (pasada == 0) a = firma;
                    else if (a != firma) { fallas.Add(nombre + ": la semilla " + i + " no repite"); return; }
                }
                firmas.Add(a);
            }
            if (firmas.Count < 4) fallas.Add(nombre + ": solo " + firmas.Count + " variantes");
        }

        [Coherencia("COH-VAR-A")]
        public static List<string> VarA_Impactos()
        {
            var f = new List<string>();
            var obj = new EntityId(1);
            VarProbar(f, i => new ImpactCue(VarPos(i), Vector3.up, SurfaceKind.Concrete));
            VarProbar(f, i => new DebrisBurstCue(VarPos(i), Vector3.forward, SurfaceKind.Wood, 0.5f, false));
            VarProbar(f, i => new GlassCrackCue(obj, VarPos(i), 0.5f, false, Vector3.forward));
            VarProbar(f, i => new BloodSplatterCue(VarPos(i), Vector3.forward, 0.5f));
            VarProbar(f, i => new BloodDripCue(obj, VarPos(i), Vector3.forward, 0.5f));
            VarProbar(f, i => new BloodPoolCue(i, VarPos(i), Vector3.up, 1f, 4f, true));
            VarProbar(f, i => new TracerCue(Vector3.zero, VarPos(i), 100f));
            return f;
        }

        [Coherencia("COH-VAR-B")]
        public static List<string> VarB_Fuego()
        {
            var f = new List<string>();
            VarProbar(f, i => new ExplosionBurstCue(ExplosionKind.Shell, VarPos(i), Vector3.up, 1f, SurfaceKind.Dirt));
            VarProbar(f, i => new CraterCue(i, VarPos(i), Vector3.up, 2f, SurfaceKind.Dirt, true));
            VarProbar(f, i => new FireFxCue(i, VarPos(i), 1f, 0.5f, true));
            VarProbar(f, i => new FlameCue(i, VarPos(i), 1f, 0.5f, true));
            VarProbar(f, i => new FirePoolCue(i, VarPos(i), 2f, 6f, true));
            VarProbar(f, i => new FireSpreadCue(VarPos(i), VarPos(i) + Vector3.right));
            VarProbar(f, i => new BurnVisualCue(new EntityId(i + 1), 0.5f, 0.5f, VarPos(i)));
            VarProbar(f, i => new HeatGlowCue(new EntityId(i + 1), 0.5f, 4f));
            VarProbar(f, i => new HeatHazeCue(i, VarPos(i), 1f, 0.5f, true));
            VarProbar(f, i => new SignalSmokeCue(i, VarPos(i), SignalColor.Green, true));
            VarProbar(f, i => new AtmosphereCue(LevelTheme.Forest, 0.5f, 0.5f, 2f));
            VarProbar(f, i => new PrecipitationCue(PrecipitationKind.Rain, 0.5f, Vector3.right));
            VarProbar(f, i => new CameraShakeCue(VarPos(i), 0.5f, 1f));

            // El humo apaga exactamente los penachos que encendio.
            var v = VarianteEfectos.Crear();
            for (int i = 0; i < 20; i++)
            {
                var on = new VarBus();
                var off = new VarBus();
                v.Publish("EX-01", 1f, new SignalSmokeCue(i, VarPos(i), SignalColor.Red, true), on);
                v.Publish("EX-01", 0f, new SignalSmokeCue(i, VarPos(i), SignalColor.Red, false), off);
                var a = on.Cues.Cast<SignalSmokeCue>().Select(c => c.FlareId).ToArray();
                var b = off.Cues.Cast<SignalSmokeCue>().Select(c => c.FlareId).ToArray();
                if (!a.SequenceEqual(b)) { f.Add("SignalSmokeCue: quedan penachos encendidos en " + i); break; }
            }
            return f;
        }

        [Coherencia("COH-VAR-C")]
        public static List<string> VarC_Mundo()
        {
            var f = new List<string>();
            Func<int, EntityId> id = i => new EntityId(i + 1);
            VarProbar(f, i => new DestructionStageCue(id(i), 1, 4, VarPos(i), Vector3.forward, DamageKind.Explosion));
            VarProbar(f, i => new SurfaceDamageCue(id(i), 0.5f, 1, VarPos(i), 1f, 0.5f));
            VarProbar(f, i => new SoldierPoseCue(id(i), SoldierState.Falling, Vector3.forward, 1f, DamageKind.Bullet));
            VarProbar(f, i => new DissolveCue(id(i), 2f, Vector3.forward, false));
            VarProbar(f, i => new SurfaceWetnessCue(0.5f, 0.5f, 0.5f));
            VarProbar(f, i => new FoliageImpulseCue(VarPos(i), 3f, 0.5f));
            VarProbar(f, i => new FoliageBurnCue(id(i), 0.5f));
            VarProbar(f, i => new OutlineStateCue(id(i), OutlineCategory.Enemy, true, 0.2f));
            VarProbar(f, i => new ScreenShockCue(VarPos(i), 0.5f, 1f));
            VarProbar(f, i => new DamageVignetteCue(0.5f, 0f, 0.5f, Quaternion.Euler(0f, i * 7f, 0f) * Vector3.forward));
            VarProbar(f, i => new CursadaPostCue(CursadaPass.Pixelate, true, 0.5f));
            VarProbar(f, i => new HitMarkerCue(default, false, 0.5f));
            VarProbar(f, i => new HeadshotBurstCue(VarPos(i), Vector3.forward));
            VarProbar(f, i => new KillConfirmCue(VarPos(i), 10, false, false));
            VarProbar(f, i => new KillTrailCue(VarPos(i)));
            VarProbar(f, i => new StreakAuraCue(2, 0.5f, 0.5f, false));
            VarProbar(f, i => new PickupAbsorbCue(VarPos(i), id(i), default));
            VarProbar(f, i => new ObjectiveBeaconCue(i, VarPos(i), ObjectiveState.Active, default));
            VarProbar(f, i => new MissionBannerCue(default, i, 1f, i, 0, 0));
            VarProbar(f, i => new VictoryFinaleCue(VarPos(i), i));
            VarProbar(f, i => new SoundCue(SoundId.Pickup, VarPos(i), 0.5f, 1f));

            // Por la compuerta: el efecto encendido pasa por el variador y el apagado no publica nada.
            var bus = new VarBus();
            var ajuste = new VarAjuste();
            var gate = new GatedCueBus(bus, "EX-03", ajuste, null, null, VarianteEfectos.Crear());
            for (int i = 0; i < 40; i++) gate.Publish(new ImpactCue(VarPos(i), Vector3.up, SurfaceKind.Metal));
            if (bus.Cues.Count <= 40) f.Add("compuerta: no llegan las variantes dobles");
            ajuste.Valor = 0f;
            bus.Cues.Clear();
            gate.Publish(new ImpactCue(VarPos(1), Vector3.up, SurfaceKind.Metal));
            if (bus.Cues.Count != 0) f.Add("compuerta: un efecto apagado publico");
            return f;
        }
    }
}
