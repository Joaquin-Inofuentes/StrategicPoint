// VFXFinal · WP-27 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Guion de respaldo de una estación de logro (LG-01 a LG-10): el mock del juego publica, en el bus de dominio, los
    /// MISMOS comandos que publicará el puente (<c>HitZoneResolved</c>, <c>DamageObserved</c>, <c>DeathObserved</c>,
    /// <c>StreakObserved</c>, <c>MultiKillObserved</c>, <c>ObjectivePhaseObserved</c>, <c>PickupCollected</c>...), así
    /// los modelos reales (HitAttribution, Streak, Objective, Pickup, Achievement...) producen los hechos y el
    /// controller del efecto publica sus cues. Nunca publica hechos ni cues (regla de Fase 1).
    /// <para>
    /// Se usa cuando la rebanada del efecto trae su estación pero no su propio escenario
    /// (<c>Data/Scenarios/&lt;Slug&gt;Scenario.asset</c>): <c>LogroStationRegistry</c> lo asigna por catálogo. Supone que
    /// el ámbito de la estación instala los modelos espejo del juego (anexo D SP, 5.1) que necesita cada efecto; si no
    /// están, los comandos se pierden sin error. Cada guion cabe en el loop declarado en el seed del efecto (lo prueba
    /// <c>LogroGuionTests</c> contra los seeds) y la tecla E o el clic repite la acción principal.
    /// </para>
    /// </summary>
    public sealed class LogroGuionScenario : TimelineScenario
    {
        /// <summary>Radio de las esferas que representan a los actores en el MockWorld (m).</summary>
        public const float ActorRadius = 0.35f;

        /// <summary>Distancia del tirador al blanco que se informa en <c>HitZoneResolved</c> (m).</summary>
        public const float ShotDistance = 12f;

        /// <summary>Misión 1 (Bosque), 2 (Ruta) y 3 (Extraer): los ids que usa el puente (PED-W12-02).</summary>
        public const int MissionForest = 1;

        public const int MissionRoad = 2;

        public const int MissionExtract = 3;

        private static readonly string[] SupportedCodes =
        {
            "LG-01", "LG-02", "LG-03", "LG-04", "LG-05", "LG-06", "LG-07", "LG-08", "LG-09", "LG-10",
        };

        private readonly string _code;
        private readonly List<EntityId> _enemies = new List<EntityId>();
        private EntityId _player;
        private Action _interaction;
        private int _nextEnemy;

        public LogroGuionScenario(string effectCode)
        {
            _code = effectCode ?? string.Empty;
        }

        public string EffectCode => _code;

        /// <summary>true si hay guion para ese código.</summary>
        public static bool Supports(string effectCode)
        {
            return Array.IndexOf(SupportedCodes, effectCode) >= 0;
        }

        protected override void Build()
        {
            _enemies.Clear();
            _nextEnemy = 0;
            _interaction = null;
            _player = Context.World != null ? Context.World.AddEntity(EntityKind.Player, StationAnchors.CameraName, ActorRadius) : EntityId.None;
            Enemy(StationAnchors.TargetName, Vector3.zero);
            Enemy(StationAnchors.CenterName, new Vector3(-1.4f, 0f, 0.6f));
            Enemy(StationAnchors.CenterName, new Vector3(1.4f, 0f, 0.6f));
            Enemy(StationAnchors.CenterName, new Vector3(-2.4f, 0f, 1.4f));
            Enemy(StationAnchors.CenterName, new Vector3(2.4f, 0f, 1.4f));
            Enemy(StationAnchors.CenterName, new Vector3(0f, 0f, 1.8f));
            At(0.05f, () => Context.Domain.Publish(new PlayerEntityChanged(EntityId.None, _player)));

            switch (_code)
            {
                case "LG-01": BuildMarker(); break;
                case "LG-02": BuildHeadshot(); break;
                case "LG-03": BuildKill(); break;
                case "LG-04": BuildStreak(); break;
                case "LG-05": BuildMultiKill(); break;
                case "LG-06": BuildObjective(); break;
                case "LG-07": BuildPickup(); break;
                case "LG-08": BuildMission(); break;
                case "LG-09": BuildMedal(); break;
                case "LG-10": BuildVictory(); break;
                default:
                    throw new InvalidOperationException("LogroGuionScenario: no hay guion para '" + _code + "'.");
            }
        }

        protected override void OnInteraction()
        {
            _interaction?.Invoke();
        }

        // ------------------------------------------------------------------ guiones

        /// <summary>LG-01 (6 s): un tiro al cuerpo cada 1,2 s; el maniquí pierde vida pero no cae.</summary>
        private void BuildMarker()
        {
            float[] health = { 1f, 0.82f, 0.64f, 0.46f, 0.28f };
            for (int i = 0; i + 1 < health.Length; i++)
            {
                int shot = i;
                At(0.8f + 1.2f * i, () => Hit(0, HitZone.Body, health[shot], health[shot + 1]));
            }

            _interaction = () => Hit(0, HitZone.Body, 0.9f, 0.8f);
        }

        /// <summary>LG-02 (6 s): tres tiros a la cabeza que dejan al maniquí con poca vida.</summary>
        private void BuildHeadshot()
        {
            float[] health = { 1f, 0.7f, 0.4f, 0.1f };
            for (int i = 0; i + 1 < health.Length; i++)
            {
                int shot = i;
                At(0.7f + 1.7f * i, () => Hit(0, HitZone.Head, health[shot], health[shot + 1]));
            }

            _interaction = () => Hit(0, HitZone.Head, 0.9f, 0.8f);
        }

        /// <summary>LG-03 (8 s): tres bajas, la segunda de cabeza; la interacción derriba al siguiente maniquí.</summary>
        private void BuildKill()
        {
            At(1.0f, () => Kill(0, false));
            At(4.0f, () => Kill(1, true));
            At(6.0f, () => Kill(2, false));
            _interaction = KillNext;
        }

        /// <summary>LG-04 (12 s): la racha sube de nivel, entra en furia y se corta.</summary>
        private void BuildStreak()
        {
            At(1.5f, () => Streak(1, false, 0f));
            At(3.0f, () => Streak(2, false, 0f));
            At(4.5f, () => Streak(3, true, 5f));
            At(7.5f, () => Streak(4, true, 2f));
            At(10.0f, () => Streak(0, false, 0f));
            _interaction = () => Streak(2, false, 0f);
        }

        /// <summary>LG-05 (10 s): tres bajas seguidas (doble y triple) y, más tarde, una doble con otros dos maniquíes.</summary>
        private void BuildMultiKill()
        {
            At(2.0f, () => Kill(0, false));
            At(2.3f, () => Kill(1, false));
            At(2.4f, () => MultiKill(2, 1));
            At(2.7f, () => Kill(2, true));
            At(2.9f, () => MultiKill(3, 2));
            At(6.0f, () => Kill(3, false));
            At(6.4f, () => Kill(4, false));
            At(6.5f, () => MultiKill(2, 4));
            _interaction = () =>
            {
                KillNext();
                KillNext();
                MultiKill(2, 1);
            };
        }

        /// <summary>LG-06 (12 s): se activa un objetivo, se cumple, se activa el siguiente y se cumple.</summary>
        private void BuildObjective()
        {
            At(0.1f, () => Phase(0, -1, MissionForest, 0, ObjectiveKind.Eliminate, PhaseOutcome.InProgress, true, 0, 0, 0f));
            At(3.5f, () => Phase(1, 0, MissionForest, 1, ObjectiveKind.Destroy, PhaseOutcome.InProgress, false, 2, 1, 35f));
            At(8.0f, () => Phase(2, 1, MissionForest, 2, ObjectiveKind.Reach, PhaseOutcome.InProgress, false, 4, 1, 70f));
            _interaction = () => Phase(3, 2, MissionForest, 3, ObjectiveKind.Interact, PhaseOutcome.InProgress, false, 5, 1, 90f);
        }

        /// <summary>LG-07 (8 s): se levanta un arma, granadas y un botiquín (separados más de 1 m y 0,3 s).</summary>
        private void BuildPickup()
        {
            Vector3 center = Position(StationAnchors.CenterName);
            At(1.0f, () => Pickup(PickupKind.Weapon, 1, center + new Vector3(-1.2f, 0f, 0.5f)));
            At(3.5f, () => Pickup(PickupKind.Grenades, 2, center + new Vector3(0f, 0f, 1.2f)));
            At(6.0f, () => Pickup(PickupKind.Medkit, 1, center + new Vector3(1.2f, 0f, 0.5f)));
            _interaction = () => Pickup(PickupKind.Ammo, 30, center + new Vector3(0.6f, 0f, -0.8f));
        }

        /// <summary>LG-08 (14 s): termina el Bosque (misión cumplida), arranca la Ruta y se pierde (versión roja).</summary>
        private void BuildMission()
        {
            At(0.1f, () => Phase(0, -1, MissionForest, 0, ObjectiveKind.Eliminate, PhaseOutcome.InProgress, true, 0, 0, 0f));
            At(1.0f, () => Phase(1, 0, MissionForest, 1, ObjectiveKind.Destroy, PhaseOutcome.InProgress, false, 3, 1, 40f));
            At(3.0f, () => Phase(2, 1, MissionRoad, 0, ObjectiveKind.Reach, PhaseOutcome.InProgress, false, 8, 2, 95f, LevelTheme.Road));
            At(9.0f, () => Phase(2, 2, MissionRoad, 0, ObjectiveKind.Reach, PhaseOutcome.Defeat, false, 9, 2, 140f, LevelTheme.Road));
            _interaction = () => Phase(3, 2, MissionExtract, 0, ObjectiveKind.Survive, PhaseOutcome.InProgress, false, 12, 3, 180f, LevelTheme.City);
        }

        /// <summary>LG-09 (10 s): primera baja, furia, doble y triple baja: cada una desbloquea una medalla.</summary>
        private void BuildMedal()
        {
            At(1.0f, () => Kill(0, true));
            At(3.0f, () => Streak(3, true, 6f));
            At(5.0f, () => Kill(1, false));
            At(5.3f, () => Kill(2, false));
            At(5.4f, () => MultiKill(2, 1));
            At(7.5f, () => MultiKill(3, 2));
            _interaction = () => MultiKill(3, 2);
        }

        /// <summary>LG-10 (20 s): arranca la extracción, avanza y llega la victoria.</summary>
        private void BuildVictory()
        {
            At(0.1f, () => Phase(0, -1, MissionExtract, 0, ObjectiveKind.Reach, PhaseOutcome.InProgress, true, 0, 0, 0f, LevelTheme.City));
            At(3.0f, () => Phase(1, 0, MissionExtract, 1, ObjectiveKind.Survive, PhaseOutcome.InProgress, false, 6, 2, 60f, LevelTheme.City));
            At(8.0f, () => Phase(1, 1, MissionExtract, 1, ObjectiveKind.Survive, PhaseOutcome.Victory, false, 14, 4, 120f, LevelTheme.City));
            _interaction = () => Phase(1, 1, MissionExtract, 1, ObjectiveKind.Survive, PhaseOutcome.Victory, false, 14, 4, 120f, LevelTheme.City);
        }

        // ------------------------------------------------------------------ acciones

        private void Enemy(string anchor, Vector3 offset)
        {
            if (Context.World == null)
            {
                return;
            }

            EntityId id = Context.World.AddEntity(EntityKind.Enemy, anchor, ActorRadius);
            if (offset != Vector3.zero)
            {
                Context.World.SetPosition(id, Context.World.PositionOf(id) + offset);
            }

            _enemies.Add(id);
        }

        private EntityId EnemyAt(int index)
        {
            return index >= 0 && index < _enemies.Count ? _enemies[index] : EntityId.None;
        }

        private Vector3 Position(string anchor)
        {
            return Context.Anchors != null ? Context.Anchors.Position(anchor) : Vector3.zero;
        }

        private Vector3 PointOf(EntityId id, HitZone zone)
        {
            Vector3 position = Context.World != null ? Context.World.PositionOf(id) : Vector3.zero;
            return position + new Vector3(0f, zone == HitZone.Head ? 1.7f : 1.1f, 0f);
        }

        private Vector3 Direction(EntityId id)
        {
            Vector3 from = Context.World != null ? Context.World.PositionOf(_player) : Vector3.zero;
            Vector3 to = Context.World != null ? Context.World.PositionOf(id) : Vector3.forward;
            Vector3 direction = to - from;
            direction.y = 0f;
            return direction.sqrMagnitude > 1e-6f ? direction.normalized : Vector3.forward;
        }

        /// <summary>Un tiro del jugador al maniquí <paramref name="index"/>: la zona primero y el daño del mismo golpe después.</summary>
        private void Hit(int index, HitZone zone, float healthBefore, float healthAfter)
        {
            EntityId target = EnemyAt(index);
            Vector3 point = PointOf(target, zone);
            Vector3 direction = Direction(target);
            Context.Domain.Publish(new HitZoneResolved(_player, target, zone, point, direction, ShotDistance));
            Context.Domain.Publish(new DamageObserved(target, EntityKind.Enemy, _player, Mathf.Max(0.01f, (healthBefore - healthAfter) * 100f),
                healthBefore, healthAfter, DamageKind.Bullet, point, direction));
        }

        /// <summary>Un tiro letal y la muerte atribuida al jugador (la muerte la decide el juego, no el daño).</summary>
        private void Kill(int index, bool headshot)
        {
            EntityId target = EnemyAt(index);
            HitZone zone = headshot ? HitZone.Head : HitZone.Body;
            Hit(index, zone, 1f, 0f);
            Context.Domain.Publish(new DeathObserved(target, EntityKind.Enemy, _player, DamageKind.Bullet, headshot,
                Context.World != null ? Context.World.PositionOf(target) : Vector3.zero, Direction(target)));
        }

        private void KillNext()
        {
            if (_enemies.Count == 0)
            {
                return;
            }

            Kill(_nextEnemy % _enemies.Count, false);
            _nextEnemy++;
        }

        private void Streak(int level, bool fury, float furySeconds)
        {
            Context.Domain.Publish(new StreakObserved(_player, level, fury, furySeconds));
        }

        private void MultiKill(int count, int enemyIndex)
        {
            EntityId at = EnemyAt(enemyIndex);
            Vector3 position = Context.World != null ? Context.World.PositionOf(at) : Vector3.zero;
            Context.Domain.Publish(new MultiKillObserved(_player, count, position));
        }

        private void Pickup(PickupKind kind, int amount, Vector3 position)
        {
            Context.Domain.Publish(new PickupCollected(_player, kind, amount, position));
        }

        private void Phase(int phase, int previous, int mission, int objective, ObjectiveKind kind, PhaseOutcome outcome,
            bool jumpBack, int kills, int headshots, float seconds, LevelTheme segment = LevelTheme.Forest)
        {
            Context.Domain.Publish(new ObjectivePhaseObserved(MissionTrack.Operation, phase, previous, mission, objective, kind,
                outcome, segment, jumpBack, Position(StationAnchors.TargetName), true, kills, headshots, seconds));
        }
    }
}
