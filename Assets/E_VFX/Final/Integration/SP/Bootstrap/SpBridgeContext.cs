// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Ports;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Lo que comparten los adaptadores y las sondas de un ámbito: la salida de comandos, las identidades, la
    /// superficie, la lógica de WP-12 (una instancia de cada pieza por ámbito, PED-W12-01: deduplicador de explosiones,
    /// correlador de impactos, etapas de daño) y el estado de la misión que sólo lee el puente (objetivo actual). Lo arma
    /// <see cref="SpRootFactory"/>; se vacía al desarmar. No es estático.
    /// </summary>
    public sealed class SpBridgeContext
    {
        public SpBridgeContext(
            SpCommandPublisher commands, IClock clock, SpEntityIds ids, SpSurfaceLookup surfaces, SpBridgeSettings settings,
            string sceneName, MissionTrack track, bool hasTrack)
        {
            Commands = commands ?? throw new ArgumentNullException(nameof(commands));
            Clock = clock ?? throw new ArgumentNullException(nameof(clock));
            Ids = ids ?? throw new ArgumentNullException(nameof(ids));
            Surfaces = surfaces ?? throw new ArgumentNullException(nameof(surfaces));
            Settings = settings;
            SceneName = sceneName ?? string.Empty;
            Track = track;
            HasTrack = hasTrack;
            Explosions = new ExplosionDeduper(ExplosionDedupSettings.Standard());
            Impacts = new EnvironmentHitCorrelator(surfaces.Classifier, Explosions);
            Stages = new DamageStageMapper(settings.DestructibleStages);
            Fire = new SpFireWatch();
            Glass = new SpGlassPanes();
            ObjectiveIndex = -1;
        }

        /// <summary>La única salida: comandos al bus de dominio del ámbito.</summary>
        public SpCommandPublisher Commands { get; }

        /// <summary>Reloj del ámbito (tiempo de juego: se congela en pausa).</summary>
        public IClock Clock { get; }

        public SpEntityIds Ids { get; }

        public SpSurfaceLookup Surfaces { get; }

        public SpBridgeSettings Settings { get; }

        /// <summary>Escena principal del puente.</summary>
        public string SceneName { get; }

        /// <summary>Guion de la escena (Operación, aldea, tutorial).</summary>
        public MissionTrack Track { get; }

        public bool HasTrack { get; }

        /// <summary>Une los avisos de una misma explosión (WP-12).</summary>
        public ExplosionDeduper Explosions { get; }

        /// <summary>Ordena EnvironmentHitEvent y collider, separa balas de ecos (WP-12).</summary>
        public EnvironmentHitCorrelator Impacts { get; }

        /// <summary>Etapas de daño de los destruibles (WP-12).</summary>
        public DamageStageMapper Stages { get; }

        /// <summary>Barriles y vegetación que el adaptador de destruibles le pasa a la sonda de fuego.</summary>
        public SpFireWatch Fire { get; }

        /// <summary>Paños de vidrio propios (SH-TR-02): los anota SpLevelDressing y los leen los adaptadores.</summary>
        public SpGlassPanes Glass { get; }

        /// <summary>Objetivo en curso según la última fase observada (-1 si no se sabe).</summary>
        public int ObjectiveIndex { get; set; }

        /// <summary>Segundos del reloj del ámbito.</summary>
        public float Now => Clock.Time;

        /// <summary>Olvida lo que depende del mundo (partida restaurada o salto de fase).</summary>
        public void ResetWorldMemory()
        {
            Explosions.Reset();
            Impacts.Reset();
            Fire.Clear();
            Glass.ResetHits();
        }

        /// <summary>Vacía todo (se desarma el puente).</summary>
        public void Clear()
        {
            ResetWorldMemory();
            Stages.Clear();
            Ids.Clear();
            Surfaces.Clear();
        }
    }
}
