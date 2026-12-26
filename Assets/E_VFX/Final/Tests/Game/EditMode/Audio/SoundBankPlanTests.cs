// VFXFinal · WP-15 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Audio;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>El plan del banco (PED-W10-05): todo SoundId activo tiene clip o respaldo, y lo apagado del juego es lo del anexo E SP, 4.2.</summary>
    [Category("Audio")]
    public sealed class SoundBankPlanTests
    {
        private static IEnumerable<SoundId> AllIds()
        {
            foreach (SoundId id in Enum.GetValues(typeof(SoundId)))
            {
                if (id != SoundId.None)
                {
                    yield return id;
                }
            }
        }

        [Test]
        public void EverySoundId_HasExactlyOnePlannedRow()
        {
            foreach (SoundId id in AllIds())
            {
                int rows = 0;
                foreach (PlannedSound planned in SoundBankPlan.All)
                {
                    if (planned.Id == id)
                    {
                        rows++;
                    }
                }

                Assert.That(rows, Is.EqualTo(1), id + " tiene que aparecer una vez en el plan");
            }
        }

        [Test]
        public void EveryActiveSound_HasClipsOrAWorkingFallback()
        {
            foreach (SoundBankProfile profile in new[] { SoundBankProfile.Showcase, SoundBankProfile.Game })
            {
                SoundRule[] rules = SoundBankPlan.CreateRules(profile, null, null);
                var byId = new Dictionary<SoundId, SoundRule>();
                foreach (SoundRule rule in rules)
                {
                    byId[rule.Id] = rule;
                }

                foreach (SoundRule rule in rules)
                {
                    if (!rule.Enabled)
                    {
                        continue;
                    }

                    SoundRule current = rule;
                    int hops = 0;
                    while (current.Clips.Length == 0)
                    {
                        Assert.That(current.FallbackId, Is.Not.EqualTo(SoundId.None), rule.Id + " (" + profile + "): sin clips ni respaldo");
                        Assert.That(byId.TryGetValue(current.FallbackId, out SoundRule next), Is.True, rule.Id + ": el respaldo no existe");
                        current = next;
                        hops++;
                        Assert.That(hops, Is.LessThan(3), rule.Id + ": cadena de respaldos demasiado larga o en círculo");
                    }
                }
            }
        }

        [Test]
        public void Showcase_HasEverythingOn()
        {
            foreach (SoundRule rule in SoundBankPlan.CreateRules(SoundBankProfile.Showcase, null, null))
            {
                Assert.That(rule.Enabled, Is.True, rule.Id.ToString());
            }
        }

        [Test]
        public void Game_PlaysTheSoundsOfAnnexE42_AndSilencesTheNativeDuplicates()
        {
            var shouldPlay = new List<SoundId> { SoundId.RainLoop, SoundId.FireLoop, SoundId.WindLoop, SoundId.AshWind };
            for (int value = (int)SoundId.HitMarker; value <= (int)SoundId.UiSlider; value++)
            {
                shouldPlay.Add((SoundId)value);
            }

            var shouldBeOff = new[]
            {
                SoundId.ExplosionNear, SoundId.ExplosionFar, SoundId.GrenadeBounce, SoundId.BulletImpact, SoundId.Collapse,
                SoundId.Flare, SoundId.GlassBreak, SoundId.ShellWhistle,
            };

            var rules = new Dictionary<SoundId, SoundRule>();
            foreach (SoundRule rule in SoundBankPlan.CreateRules(SoundBankProfile.Game, null, null))
            {
                rules[rule.Id] = rule;
            }

            foreach (SoundId id in shouldPlay)
            {
                Assert.That(rules[id].Enabled, Is.True, id + " suena en el juego");
            }

            foreach (SoundId id in shouldBeOff)
            {
                Assert.That(rules[id].Enabled, Is.False, id + " va apagado por datos en el juego");
            }
        }

        [Test]
        public void Loops_AreMarkedAndOneShotsAreNot()
        {
            var loops = new[]
            {
                SoundId.FireLoop, SoundId.RainLoop, SoundId.WindLoop, SoundId.AshWind, SoundId.EmbersCrackle, SoundId.FlareLoop,
            };
            foreach (PlannedSound planned in SoundBankPlan.All)
            {
                Assert.That(planned.Loop, Is.EqualTo(Array.IndexOf(loops, planned.Id) >= 0), planned.Id.ToString());
            }
        }

        [Test]
        public void Rules_AreInsideTheirRanges()
        {
            foreach (PlannedSound planned in SoundBankPlan.All)
            {
                Assert.That(planned.Volume, Is.InRange(0f, 1f), planned.Id + " volumen");
                Assert.That(planned.Priority01, Is.InRange(0f, 1f), planned.Id + " prioridad");
                Assert.That(planned.PitchVariation, Is.InRange(0f, 0.5f), planned.Id + " variación");
                Assert.That(planned.Pitch, Is.GreaterThan(0f), planned.Id + " tono");
                Assert.That(planned.Cooldown, Is.GreaterThanOrEqualTo(0f), planned.Id + " enfriamiento");
                Assert.That(planned.MaxSimultaneous, Is.GreaterThanOrEqualTo(0), planned.Id + " máximo");
                Assert.That(planned.FallbackPitch, Is.GreaterThan(0f), planned.Id + " tono de respaldo");
            }
        }

        [Test]
        public void ClipNames_UseThePrefixAndNeverRepeatInsideARow()
        {
            foreach (PlannedSound planned in SoundBankPlan.All)
            {
                var seen = new HashSet<string>();
                foreach (string clip in planned.Clips)
                {
                    Assert.That(clip, Does.StartWith("VFXF_"), planned.Id.ToString());
                    Assert.That(seen.Add(clip), Is.True, planned.Id + " repite " + clip);
                }
            }

            foreach (string extra in SoundBankPlan.ExtraClips)
            {
                Assert.That(extra, Does.StartWith("VFXF_"));
            }
        }

        [Test]
        public void ExtraClips_AreNotUsedByAnySoundId()
        {
            foreach (PlannedSound planned in SoundBankPlan.All)
            {
                foreach (string clip in planned.Clips)
                {
                    Assert.That(SoundBankPlan.ExtraClips, Does.Not.Contain(clip), planned.Id + " usa un clip declarado extra");
                }
            }
        }

        [Test]
        public void CreateRules_KeepsTheRowOrderAndCounts()
        {
            SoundRule[] rules = SoundBankPlan.CreateRules(SoundBankProfile.Game, null, null);

            Assert.That(rules.Length, Is.EqualTo(SoundBankPlan.All.Count));
            for (int i = 0; i < rules.Length; i++)
            {
                Assert.That(rules[i].Id, Is.EqualTo(SoundBankPlan.All[i].Id));
                Assert.That(rules[i].Clips.Length, Is.EqualTo(SoundBankPlan.All[i].Clips.Length));
                Assert.That(rules[i].Lengths.Length, Is.EqualTo(rules[i].Clips.Length));
            }
        }
    }
}
