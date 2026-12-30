// VFXFinal · WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Cues.Ports;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// El contrato v2-SP congelado: los mensajes nuevos existen con su interfaz, son <c>readonly struct</c> con un
    /// solo constructor en el orden de los campos y guardan cada argumento en su campo; los valores de las
    /// enumeraciones no cambian (agregar está permitido, cambiar o quitar no: ver Docs/CONTRATOS_CHANGELOG.md); los
    /// puertos nuevos tienen sus miembros. Sólo reflexión: corren también en VfxTestRunner.
    /// </summary>
    [Category("Contract")]
    public sealed class ContractV2Tests
    {
        private static readonly Type[] Commands =
        {
            typeof(HitZoneResolved), typeof(PickupCollected), typeof(AchievementProfileLoaded), typeof(DamageObserved),
            typeof(DeathObserved), typeof(ExplosionObserved), typeof(GrenadeObserved), typeof(DestructibleObserved),
            typeof(IgnitionObserved), typeof(FireSpreadObserved), typeof(ObjectivePhaseObserved),
            typeof(SubObjectiveObserved), typeof(StreakObserved), typeof(MultiKillObserved),
            typeof(PlayerEntityChanged), typeof(WorldResyncRequested),
        };

        private static readonly Type[] Facts =
        {
            typeof(HitConfirmed), typeof(KillConfirmed), typeof(StreakChanged), typeof(StreakEnded), typeof(MultiKill),
            typeof(ScoreChanged), typeof(AchievementUnlocked), typeof(ObjectiveActivated), typeof(ObjectiveCompleted),
            typeof(MissionStarted), typeof(MissionCompleted), typeof(MissionFailed), typeof(ItemPickedUp),
            typeof(GameWon), typeof(LevelSegmentChanged), typeof(SubObjectiveCompleted),
        };

        private static readonly Type[] Cues =
        {
            typeof(HitMarkerCue), typeof(HeadshotBurstCue), typeof(KillConfirmCue), typeof(StreakAuraCue),
            typeof(KillTrailCue), typeof(MultiKillCue), typeof(ObjectiveBeaconCue), typeof(PickupAbsorbCue),
            typeof(MissionBannerCue), typeof(MedalToastCue), typeof(VictoryFinaleCue), typeof(SoundLoopCue),
            typeof(EffectTuningCue), typeof(OutlineStyleCue), typeof(CursadaPostCue),
        };

        /// <summary>Tipo, nombre y valor de cada miembro de enumeración del contrato (v1 y v2-SP).</summary>
        private static readonly object[][] EnumValues =
        {
            new object[] { typeof(EntityKind), "Unknown", 0 },
            new object[] { typeof(EntityKind), "Player", 1 },
            new object[] { typeof(EntityKind), "Soldier", 2 },
            new object[] { typeof(EntityKind), "Enemy", 3 },
            new object[] { typeof(EntityKind), "Ally", 4 },
            new object[] { typeof(EntityKind), "Destructible", 5 },
            new object[] { typeof(EntityKind), "Flammable", 6 },
            new object[] { typeof(EntityKind), "Prop", 7 },
            new object[] { typeof(SurfaceKind), "Dirt", 0 },
            new object[] { typeof(SurfaceKind), "Grass", 1 },
            new object[] { typeof(SurfaceKind), "Wood", 2 },
            new object[] { typeof(SurfaceKind), "Concrete", 3 },
            new object[] { typeof(SurfaceKind), "Metal", 4 },
            new object[] { typeof(SurfaceKind), "Glass", 5 },
            new object[] { typeof(SurfaceKind), "Flesh", 6 },
            new object[] { typeof(SurfaceKind), "Water", 7 },
            new object[] { typeof(SurfaceKind), "Snow", 8 },
            new object[] { typeof(DamageKind), "Bullet", 0 },
            new object[] { typeof(DamageKind), "Explosion", 1 },
            new object[] { typeof(DamageKind), "Fire", 2 },
            new object[] { typeof(DamageKind), "Melee", 3 },
            new object[] { typeof(DamageKind), "Fall", 4 },
            new object[] { typeof(ExplosionKind), "Shell", 0 },
            new object[] { typeof(ExplosionKind), "Grenade", 1 },
            new object[] { typeof(ExplosionKind), "Incendiary", 2 },
            new object[] { typeof(ExplosionKind), "Barrel", 3 },
            new object[] { typeof(GrenadeKind), "Incendiary", 0 },
            new object[] { typeof(GrenadeKind), "Fragmentation", 1 },
            new object[] { typeof(LevelTheme), "Forest", 0 },
            new object[] { typeof(LevelTheme), "City", 1 },
            new object[] { typeof(LevelTheme), "Road", 2 },
            new object[] { typeof(PrecipitationKind), "None", 0 },
            new object[] { typeof(PrecipitationKind), "Rain", 1 },
            new object[] { typeof(PrecipitationKind), "Ash", 2 },
            new object[] { typeof(OutlineCategory), "None", 0 },
            new object[] { typeof(OutlineCategory), "Ally", 1 },
            new object[] { typeof(OutlineCategory), "Item", 2 },
            new object[] { typeof(OutlineCategory), "Weapon", 3 },
            new object[] { typeof(OutlineCategory), "Objective", 4 },
            new object[] { typeof(OutlineCategory), "Enemy", 5 },
            new object[] { typeof(OutlineCategory), "EnemyElite", 6 },
            new object[] { typeof(SoldierState), "Alive", 0 },
            new object[] { typeof(SoldierState), "Hit", 1 },
            new object[] { typeof(SoldierState), "Falling", 2 },
            new object[] { typeof(SoldierState), "Dead", 3 },
            new object[] { typeof(SoldierState), "Dissolving", 4 },
            new object[] { typeof(SoldierState), "Gone", 5 },
            new object[] { typeof(SignalColor), "Red", 0 },
            new object[] { typeof(SignalColor), "Green", 1 },
            new object[] { typeof(SignalColor), "Yellow", 2 },
            new object[] { typeof(SignalColor), "Violet", 3 },
            new object[] { typeof(SoundId), "None", 0 },
            new object[] { typeof(SoundId), "ShellWhistle", 1 },
            new object[] { typeof(SoundId), "ExplosionNear", 2 },
            new object[] { typeof(SoundId), "ExplosionFar", 3 },
            new object[] { typeof(SoundId), "GrenadeBounce", 4 },
            new object[] { typeof(SoundId), "FireLoop", 5 },
            new object[] { typeof(SoundId), "GlassBreak", 6 },
            new object[] { typeof(SoundId), "BulletImpact", 7 },
            new object[] { typeof(SoundId), "Collapse", 8 },
            new object[] { typeof(SoundId), "Flare", 9 },
            new object[] { typeof(SoundId), "RainLoop", 10 },
            new object[] { typeof(SoundId), "HitMarker", 11 },
            new object[] { typeof(SoundId), "HitMarkerKill", 12 },
            new object[] { typeof(SoundId), "Headshot", 13 },
            new object[] { typeof(SoundId), "KillConfirm", 14 },
            new object[] { typeof(SoundId), "StreakUp", 15 },
            new object[] { typeof(SoundId), "StreakLost", 16 },
            new object[] { typeof(SoundId), "MultiKill2", 17 },
            new object[] { typeof(SoundId), "MultiKill3", 18 },
            new object[] { typeof(SoundId), "ObjectiveDone", 19 },
            new object[] { typeof(SoundId), "Pickup", 20 },
            new object[] { typeof(SoundId), "MissionComplete", 21 },
            new object[] { typeof(SoundId), "MissionFailed", 22 },
            new object[] { typeof(SoundId), "MedalUnlock", 23 },
            new object[] { typeof(SoundId), "Victory", 24 },
            new object[] { typeof(SoundId), "Defeat", 25 },
            new object[] { typeof(SoundId), "WindLoop", 26 },
            new object[] { typeof(SoundId), "AshWind", 27 },
            new object[] { typeof(SoundId), "FireIgnite", 28 },
            new object[] { typeof(SoundId), "EmbersCrackle", 29 },
            new object[] { typeof(SoundId), "FlareIgnite", 30 },
            new object[] { typeof(SoundId), "FlareLoop", 31 },
            new object[] { typeof(SoundId), "FlareLaunch", 32 },
            new object[] { typeof(SoundId), "FlareBurst", 33 },
            new object[] { typeof(SoundId), "EarRing", 34 },
            new object[] { typeof(SoundId), "DebrisFall", 35 },
            new object[] { typeof(SoundId), "UiToggle", 36 },
            new object[] { typeof(SoundId), "UiSlider", 37 },
            new object[] { typeof(HitZone), "Body", 0 },
            new object[] { typeof(HitZone), "Head", 1 },
            new object[] { typeof(ObjectiveKind), "Collect", 0 },
            new object[] { typeof(ObjectiveKind), "Eliminate", 1 },
            new object[] { typeof(ObjectiveKind), "Burn", 2 },
            new object[] { typeof(ObjectiveKind), "CallStrike", 3 },
            new object[] { typeof(ObjectiveKind), "Destroy", 4 },
            new object[] { typeof(ObjectiveKind), "Reach", 5 },
            new object[] { typeof(ObjectiveKind), "Defend", 6 },
            new object[] { typeof(ObjectiveKind), "Interact", 7 },
            new object[] { typeof(ObjectiveKind), "Survive", 8 },
            new object[] { typeof(ObjectiveState), "Hidden", 0 },
            new object[] { typeof(ObjectiveState), "Active", 1 },
            new object[] { typeof(ObjectiveState), "Completed", 2 },
            new object[] { typeof(ObjectiveState), "Failed", 3 },
            new object[] { typeof(MissionFailReason), "PlayerDead", 0 },
            new object[] { typeof(MissionFailReason), "ObjectiveLost", 1 },
            new object[] { typeof(MissionFailReason), "Timeout", 2 },
            new object[] { typeof(MissionFailReason), "Aborted", 3 },
            new object[] { typeof(PickupKind), "Weapon", 0 },
            new object[] { typeof(PickupKind), "Grenades", 1 },
            new object[] { typeof(PickupKind), "Flares", 2 },
            new object[] { typeof(PickupKind), "Medkit", 3 },
            new object[] { typeof(PickupKind), "Ammo", 4 },
            new object[] { typeof(AchievementId), "PrimeraSangre", 0 },
            new object[] { typeof(AchievementId), "Tirador", 1 },
            new object[] { typeof(AchievementId), "Furia", 2 },
            new object[] { typeof(AchievementId), "DobleBaja", 3 },
            new object[] { typeof(AchievementId), "TripleBaja", 4 },
            new object[] { typeof(AchievementId), "Granadero", 5 },
            new object[] { typeof(AchievementId), "Demoledor", 6 },
            new object[] { typeof(AchievementId), "Apagon", 7 },
            new object[] { typeof(AchievementId), "Derribatorres", 8 },
            new object[] { typeof(AchievementId), "Cazatanques", 9 },
            new object[] { typeof(AchievementId), "Medico", 10 },
            new object[] { typeof(AchievementId), "Veterano", 11 },
            new object[] { typeof(MedalTier), "Bronze", 0 },
            new object[] { typeof(MedalTier), "Silver", 1 },
            new object[] { typeof(MedalTier), "Gold", 2 },
            new object[] { typeof(BannerKind), "MissionStart", 0 },
            new object[] { typeof(BannerKind), "MissionComplete", 1 },
            new object[] { typeof(BannerKind), "MissionFailed", 2 },
            new object[] { typeof(SubObjectiveKind), "Generator", 0 },
            new object[] { typeof(SubObjectiveKind), "Tower", 1 },
            new object[] { typeof(SubObjectiveKind), "Searchlight", 2 },
            new object[] { typeof(SubObjectiveKind), "Terminal", 3 },
            new object[] { typeof(SubObjectiveKind), "Charge", 4 },
            new object[] { typeof(SubObjectiveKind), "Helicopter", 5 },
            new object[] { typeof(SubObjectiveKind), "Tank", 6 },
            new object[] { typeof(SubObjectiveKind), "Revive", 7 },
            new object[] { typeof(ExplosionSource), "Unknown", 0 },
            new object[] { typeof(ExplosionSource), "HandGrenade", 1 },
            new object[] { typeof(ExplosionSource), "Projectile", 2 },
            new object[] { typeof(ExplosionSource), "Vehicle", 3 },
            new object[] { typeof(ExplosionSource), "Charge", 4 },
            new object[] { typeof(ExplosionSource), "Structure", 5 },
            new object[] { typeof(MissionTrack), "Operation", 0 },
            new object[] { typeof(MissionTrack), "Village", 1 },
            new object[] { typeof(MissionTrack), "Tutorial", 2 },
            new object[] { typeof(MissionTrack), "Campaign", 3 },
            new object[] { typeof(PhaseOutcome), "InProgress", 0 },
            new object[] { typeof(PhaseOutcome), "Victory", 1 },
            new object[] { typeof(PhaseOutcome), "Defeat", 2 },
            new object[] { typeof(GrenadeStage), "Thrown", 0 },
            new object[] { typeof(GrenadeStage), "Bounced", 1 },
            new object[] { typeof(GrenadeStage), "Gone", 2 },
            new object[] { typeof(DestructibleChange), "Hit", 0 },
            new object[] { typeof(DestructibleChange), "Collapsed", 1 },
            new object[] { typeof(DestructibleChange), "Demolished", 2 },
            new object[] { typeof(IgnitionState), "Ignited", 0 },
            new object[] { typeof(IgnitionState), "Burning", 1 },
            new object[] { typeof(IgnitionState), "BurnedOut", 2 },
            new object[] { typeof(SubObjectiveStage), "Started", 0 },
            new object[] { typeof(SubObjectiveStage), "Completed", 1 },
            new object[] { typeof(ResyncReason), "SaveRestored", 0 },
            new object[] { typeof(ResyncReason), "PhaseJump", 1 },
            new object[] { typeof(ResyncReason), "SectorLoaded", 2 },
            new object[] { typeof(EffectControlKind), "Event", 0 },
            new object[] { typeof(EffectControlKind), "Persistent", 1 },
            new object[] { typeof(EffectControlKind), "Screen", 2 },
            new object[] { typeof(AudioChannel), "Sfx", 0 },
            new object[] { typeof(AudioChannel), "Ui", 1 },
            new object[] { typeof(AudioChannel), "Ambient", 2 },
            new object[] { typeof(AudioSpatial), "Flat2D", 0 },
            new object[] { typeof(AudioSpatial), "Default3D", 1 },
            new object[] { typeof(AudioSpatial), "Shot3D", 2 },
            new object[] { typeof(AudioSpatial), "Explosion3D", 3 },
            new object[] { typeof(CursadaPass), "Pixelate", 0 },
            new object[] { typeof(CursadaPass), "Dither", 1 },
        };

        private static IEnumerable<Type> AllMessages => Commands.Concat(Facts).Concat(Cues);

        [Test]
        public void Counts_MatchTheContract()
        {
            Assert.That(Commands.Length, Is.EqualTo(16), "comandos");
            Assert.That(Facts.Length, Is.EqualTo(16), "hechos");
            Assert.That(Cues.Length, Is.EqualTo(15), "cues");
            Assert.That(AllMessages.Distinct().Count(), Is.EqualTo(47), "sin repetidos");
        }

        [Test]
        public void Messages_ImplementTheirInterface_InTheirNamespace()
        {
            var problems = new List<string>();
            Check(Commands, typeof(IDomainCommand), "DaVinci.VFXFinal.Events.Domain", problems);
            Check(Facts, typeof(IDomainEvent), "DaVinci.VFXFinal.Events.Domain", problems);
            Check(Cues, typeof(ICue), "DaVinci.VFXFinal.Events.Cues", problems);
            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void Messages_AreReadonlyStructs_WithOneConstructorInFieldOrder()
        {
            var problems = new List<string>();
            foreach (Type type in AllMessages)
            {
                if (!type.IsValueType)
                {
                    problems.Add(type.Name + ": no es struct");
                    continue;
                }

                if (!type.GetCustomAttributes(false).Any(a => a.GetType().FullName == "System.Runtime.CompilerServices.IsReadOnlyAttribute"))
                {
                    problems.Add(type.Name + ": no es readonly struct");
                }

                FieldInfo[] fields = Fields(type);
                if (fields.Any(f => !f.IsInitOnly))
                {
                    problems.Add(type.Name + ": hay campos públicos que no son readonly");
                }

                if (type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance).Length > 0)
                {
                    problems.Add(type.Name + ": tiene campos privados (el contrato son sólo campos públicos)");
                }

                ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
                if (constructors.Length != 1)
                {
                    problems.Add(type.Name + ": " + constructors.Length + " constructores públicos (se espera 1)");
                    continue;
                }

                ParameterInfo[] parameters = constructors[0].GetParameters();
                if (parameters.Length != fields.Length)
                {
                    problems.Add(type.Name + ": " + parameters.Length + " parámetros y " + fields.Length + " campos");
                    continue;
                }

                for (int i = 0; i < fields.Length; i++)
                {
                    string expected = char.ToLowerInvariant(fields[i].Name[0]) + fields[i].Name.Substring(1);
                    if (parameters[i].Name != expected || parameters[i].ParameterType != fields[i].FieldType)
                    {
                        problems.Add(type.Name + ": el parámetro " + i + " es " + parameters[i].ParameterType.Name + " "
                            + parameters[i].Name + " y el campo " + fields[i].FieldType.Name + " " + fields[i].Name);
                    }
                }
            }

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void Messages_KeepEveryArgumentInItsField()
        {
            var problems = new List<string>();
            foreach (Type type in AllMessages)
            {
                ConstructorInfo constructor = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance).Single();
                FieldInfo[] fields = Fields(type);
                for (int salt = 0; salt < 2; salt++)
                {
                    ParameterInfo[] parameters = constructor.GetParameters();
                    var args = new object[parameters.Length];
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        args[i] = Sample(parameters[i].ParameterType, i, salt);
                    }

                    object message = constructor.Invoke(args);
                    for (int i = 0; i < fields.Length && i < args.Length; i++)
                    {
                        object value = fields[i].GetValue(message);
                        if (!Equals(value, args[i]))
                        {
                            problems.Add(type.Name + "." + fields[i].Name + ": guardó " + value + " y se le pasó " + args[i]);
                        }
                    }
                }
            }

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void Enums_KeepTheirValues()
        {
            var problems = new List<string>();
            foreach (object[] row in EnumValues)
            {
                var type = (Type)row[0];
                var name = (string)row[1];
                var value = (int)row[2];
                if (!Enum.GetNames(type).Contains(name))
                {
                    problems.Add(type.Name + "." + name + ": no existe");
                    continue;
                }

                int actual = Convert.ToInt32(Enum.Parse(type, name));
                if (actual != value)
                {
                    problems.Add(type.Name + "." + name + " = " + actual + " (el contrato dice " + value + ")");
                }
            }

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void Enums_HaveNoRepeatedValues()
        {
            var problems = new List<string>();
            foreach (Type type in EnumValues.Select(row => (Type)row[0]).Distinct())
            {
                int[] values = Enum.GetValues(type).Cast<object>().Select(Convert.ToInt32).ToArray();
                if (values.Distinct().Count() != values.Length)
                {
                    problems.Add(type.Name + ": hay dos nombres con el mismo valor");
                }
            }

            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void Ports_HaveTheirMembers()
        {
            var problems = new List<string>();
            Members(typeof(IEffectTuning), problems, "IsEnabled", "Intensity");
            Members(typeof(ICueScalers), problems, "TryScale", "IsRelease");
            Members(typeof(ICueGateObserver), problems, "OnCuePassed", "OnCueBlocked");
            Members(typeof(ITextProvider), problems, "Text", "add_Changed", "remove_Changed");
            Members(typeof(IAchievementStore), problems, "get_UnlockedMask", "MarkUnlocked", "ResetAll");
            Members(typeof(IEntityLocator), problems, "TryGetPosition", "TryGetAimPoint");
            Members(typeof(IAudioSink), problems, "PlayOneShot", "SetLoop", "StopLoop", "StopAllLoops");
            // G2a (Integrador): los dos puertos aditivos aprobados tras los pedidos 1 y 2 de WP-14.
            Members(typeof(IAudioVolume), problems, "get_MasterVolume");
            Members(typeof(IScreenShakeScale), problems, "get_ShakeScale");
            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        [Test]
        public void AchievementIds_AreBitsOfAnInt()
        {
            // AchievementProfileLoaded.UnlockedMask e IAchievementStore.UnlockedMask: bit (1 << id) por logro.
            int[] values = Enum.GetValues(typeof(AchievementId)).Cast<object>().Select(Convert.ToInt32).OrderBy(v => v).ToArray();
            Assert.That(values.Length, Is.LessThanOrEqualTo(31));
            Assert.That(values, Is.EqualTo(Enumerable.Range(0, values.Length).ToArray()), "de 0 en adelante, sin huecos");
        }

        // ---------------------------------------------------------------- ayudas

        private static void Check(IEnumerable<Type> types, Type contract, string ns, List<string> problems)
        {
            foreach (Type type in types)
            {
                if (!contract.IsAssignableFrom(type))
                {
                    problems.Add(type.Name + ": no implementa " + contract.Name);
                }

                if (type.Namespace != ns)
                {
                    problems.Add(type.Name + ": está en " + type.Namespace + " (se espera " + ns + ")");
                }

                if (!type.IsPublic)
                {
                    problems.Add(type.Name + ": no es público");
                }
            }
        }

        private static FieldInfo[] Fields(Type type)
        {
            return type.GetFields(BindingFlags.Public | BindingFlags.Instance).OrderBy(f => f.MetadataToken).ToArray();
        }

        private static void Members(Type port, List<string> problems, params string[] names)
        {
            if (!port.IsInterface)
            {
                problems.Add(port.Name + ": no es una interfaz");
                return;
            }

            string[] declared = port.GetMethods().Select(m => m.Name).ToArray();
            foreach (string name in names)
            {
                if (!declared.Contains(name))
                {
                    problems.Add(port.Name + ": falta " + name);
                }
            }

            foreach (string name in declared)
            {
                if (!names.Contains(name))
                {
                    problems.Add(port.Name + ": tiene " + name + ", que no está en el contrato");
                }
            }
        }

        /// <summary>Un valor distinto por posición (y por pasada, para los bool).</summary>
        private static object Sample(Type type, int index, int salt)
        {
            if (type == typeof(int))
            {
                return 100 + index + 10 * salt;
            }

            if (type == typeof(float))
            {
                return 0.25f + index + 0.5f * salt;
            }

            if (type == typeof(bool))
            {
                return (index + salt) % 2 == 0;
            }

            if (type == typeof(string))
            {
                return "v" + index + "_" + salt;
            }

            if (type == typeof(EntityId))
            {
                return new EntityId(1000 + index + 100 * salt);
            }

            if (type == typeof(Vector3))
            {
                return new Vector3(index + salt, index + 0.5f, -index);
            }

            if (type == typeof(Color))
            {
                return new Color(0.05f * index, 0.5f, 0.25f * salt, 1f);
            }

            if (type.IsEnum)
            {
                Array values = Enum.GetValues(type);
                return values.GetValue((values.Length - 1 - index - salt + 4 * values.Length) % values.Length);
            }

            throw new NotSupportedException("Sin valor de prueba para " + type.FullName);
        }
    }
}
