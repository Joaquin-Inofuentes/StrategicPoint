// VFXFinal · WP-15 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Audio
{
    /// <summary>
    /// Plan del banco de sonidos: a qué clips de WP-16 (<c>Audio/VFXF_*.wav|ogg</c>) apunta cada <see cref="SoundId"/>
    /// del contrato (PED-W10-05). Los clips con nombre de la lista anterior entran como variantes de un SoundId
    /// existente; los que no tienen sonido del contrato donde caer quedan en <see cref="ExtraClips"/> (sólo showcase y
    /// video, ninguna cue los pide). Los SoundId sin clip propio declaran un respaldo.
    /// Dato puro: lo leen el builder de editor, <see cref="AudioService"/> (vía el asset) y las pruebas.
    /// </summary>
    public static class SoundBankPlan
    {
        public const int DefaultMaxTotalVoices = 12;
        public const int DefaultMaxLoops = 8;

        // G2a (Integrador): static readonly en lugar de la caché perezosa; la regla de Fase 1 NoMutableStatics no admite
        // campos estáticos mutables en los assemblies de runtime. Build() no lee otros estáticos de esta clase.
        private static readonly PlannedSound[] _all = Build();

        /// <summary>Todas las filas, una por <see cref="SoundId"/> (1 a 37).</summary>
        public static IReadOnlyList<PlannedSound> All => _all;

        /// <summary>Clips de WP-16 que ningún SoundId del contrato usa: quedan en el proyecto (y en LICENCIAS) para el showcase y el video.</summary>
        public static readonly string[] ExtraClips =
        {
            "VFXF_RifleShot", "VFXF_PistolShot", "VFXF_ShotgunShot",   // disparos: el juego tiene los suyos (anexo E SP, 4.2)
            "VFXF_FootstepDirt", "VFXF_FootstepSnow",                  // pasos: ídem
            "VFXF_Helicopter", "VFXF_PlaneFlyby",                      // sin cue en el contrato
            "VFXF_UiClick", "VFXF_UiHover", "VFXF_UiBack",             // el panel sólo usa UiToggle y UiSlider
            "VFXF_MusicVideo",                                         // sólo el video (anexo G)
        };

        /// <summary>Busca la fila de un sonido.</summary>
        public static PlannedSound Find(SoundId id)
        {
            IReadOnlyList<PlannedSound> all = All;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].Id == id)
                {
                    return all[i];
                }
            }

            return null;
        }

        /// <summary>Nombres de todos los clips que el plan referencia (con repetidos quitados), propios y extras.</summary>
        public static HashSet<string> AllClipNames()
        {
            var names = new HashSet<string>(ExtraClips, StringComparer.Ordinal);
            IReadOnlyList<PlannedSound> all = All;
            for (int i = 0; i < all.Count; i++)
            {
                for (int c = 0; c < all[i].Clips.Length; c++)
                {
                    names.Add(all[i].Clips[c]);
                }
            }

            return names;
        }

        /// <summary>
        /// Arma las reglas de un perfil. <paramref name="loadClip"/> resuelve un nombre a su clip (null si no está);
        /// <paramref name="lengthOf"/> da su duración (puede ser null: entonces se lee del clip).
        /// </summary>
        public static SoundRule[] CreateRules(SoundBankProfile profile, Func<string, AudioClip> loadClip,
            Func<AudioClip, float> lengthOf)
        {
            IReadOnlyList<PlannedSound> all = All;
            var rules = new SoundRule[all.Count];
            for (int i = 0; i < all.Count; i++)
            {
                PlannedSound planned = all[i];
                var clips = new AudioClip[planned.Clips.Length];
                var lengths = new float[planned.Clips.Length];
                for (int c = 0; c < clips.Length; c++)
                {
                    clips[c] = loadClip != null ? loadClip(planned.Clips[c]) : null;
                    lengths[c] = lengthOf != null && !ReferenceEquals(clips[c], null) ? lengthOf(clips[c]) : 0f;
                }

                rules[i] = planned.ToRule(profile, clips, lengths);
            }

            return rules;
        }

        private static PlannedSound[] Build()
        {
            const AudioChannel Sfx = AudioChannel.Sfx;
            const AudioChannel Ui = AudioChannel.Ui;
            const AudioChannel Amb = AudioChannel.Ambient;
            const AudioSpatial Flat = AudioSpatial.Flat2D;
            const AudioSpatial D3 = AudioSpatial.Default3D;
            const AudioSpatial Shot = AudioSpatial.Shot3D;
            const AudioSpatial Boom = AudioSpatial.Explosion3D;

            return new[]
            {
                // ---- Fase 1 (1 a 10). En el juego: apagados los que repiten algo nativo (anexo E SP, 4.2).
                new PlannedSound(SoundId.ShellWhistle)
                {
                    Volume = 0.8f, PitchVariation = 0.04f, Cooldown = 0.5f, MaxSimultaneous = 3, Channel = Sfx, Spatial = D3,
                    Priority01 = 0.5f, GameEnabled = false,
                    FallbackId = SoundId.FlareLaunch, FallbackPitch = 0.55f, FallbackVolume = 0.9f,
                    Note = "Sin clip propio (WP-16 no encontró un silbido descendente CC0): respaldo FlareLaunch bajado de tono. "
                        + "En el juego apagado por la tabla del anexo E SP 4.2; SfxKind no tiene silbido de obús, decide el Integrador.",
                },
                new PlannedSound(SoundId.ExplosionNear, "VFXF_ExplosionGrenade", "VFXF_ExplosionMid", "VFXF_ShellBlast")
                {
                    Volume = 1f, PitchVariation = 0.05f, Cooldown = 0.08f, MaxSimultaneous = 4, Channel = Sfx, Spatial = Boom,
                    Priority01 = 0.9f, GameEnabled = false, Note = "Explosión base: el juego tiene la suya.",
                },
                new PlannedSound(SoundId.ExplosionFar, "VFXF_ExplosionFar", "VFXF_ThunderRumble")
                {
                    Volume = 0.9f, PitchVariation = 0.05f, Cooldown = 0.15f, MaxSimultaneous = 3, Channel = Sfx, Spatial = Boom,
                    Priority01 = 0.7f, GameEnabled = false, Note = "Explosión base: el juego tiene la suya.",
                },
                new PlannedSound(SoundId.GrenadeBounce, "VFXF_ImpactMetal", "VFXF_ImpactConcrete")
                {
                    Volume = 0.7f, Pitch = 0.7f, PitchVariation = 0.06f, Cooldown = 0.1f, MaxSimultaneous = 3, Channel = Sfx, Spatial = D3,
                    Priority01 = 0.4f, GameEnabled = false,
                    Note = "Sin clip propio en WP-16: se prestan dos impactos, bajados de tono. El juego tiene SfxKind.GrenadeBounce.",
                },
                new PlannedSound(SoundId.FireLoop, "VFXF_FireLoop")
                {
                    Volume = 0.6f, MaxSimultaneous = 0, Channel = Sfx, Spatial = D3, Priority01 = 0.5f, Loop = true,
                },
                new PlannedSound(SoundId.GlassBreak, "VFXF_GlassBreak", "VFXF_MirrorBreak")
                {
                    Volume = 0.9f, PitchVariation = 0.04f, Cooldown = 0.1f, MaxSimultaneous = 3, Channel = Sfx, Spatial = D3,
                    Priority01 = 0.6f, GameEnabled = false,
                    Note = "El anexo E SP 4.2 lo enciende sólo si el juego no reproduce SfxKind.VidrioRoto en ese punto: "
                        + "hace falta un aviso del puente (pedido). Hasta entonces, apagado en el juego.",
                },
                new PlannedSound(SoundId.BulletImpact, "VFXF_ImpactFlesh", "VFXF_BoneCrack", "VFXF_ImpactMetal",
                    "VFXF_ImpactWood", "VFXF_ImpactConcrete", "VFXF_ImpactDirt", "VFXF_ImpactSnow")
                {
                    Volume = 0.8f, PitchVariation = 0.08f, Cooldown = 0.03f, MaxSimultaneous = 6, Channel = Sfx, Spatial = Shot,
                    Priority01 = 0.3f, GameEnabled = false,
                    Note = "Siete variantes por material; la cue no lleva superficie, así que se elige al azar. Impactos nativos: apagado en el juego.",
                },
                new PlannedSound(SoundId.Collapse, "VFXF_Collapse")
                {
                    Volume = 1f, PitchVariation = 0.03f, Cooldown = 0.3f, MaxSimultaneous = 2, Channel = Sfx, Spatial = Boom,
                    Priority01 = 0.8f, GameEnabled = false,
                    Note = "No figura entre los que suenan (anexo E SP 4.2); el refuerzo en el juego es DebrisFall.",
                },
                new PlannedSound(SoundId.Flare, "VFXF_FlareIgnite")
                {
                    Volume = 0.8f, PitchVariation = 0.04f, Cooldown = 0.2f, MaxSimultaneous = 2, Channel = Sfx, Spatial = D3,
                    Priority01 = 0.5f, GameEnabled = false,
                    Note = "Alias de FlareIgnite para SoundCueController (Fase 1). En el juego lo cubre FlareIgnite: no se duplica.",
                },
                new PlannedSound(SoundId.RainLoop, "VFXF_RainLoop")
                {
                    Volume = 0.5f, MaxSimultaneous = 0, Channel = Amb, Spatial = Flat, Priority01 = 0.3f, Loop = true,
                },

                // ---- Logros (11 a 25), canal Ui.
                new PlannedSound(SoundId.HitMarker, "VFXF_HitMarker")
                {
                    Volume = 0.6f, PitchVariation = 0.05f, Cooldown = 0.04f, MaxSimultaneous = 3, Channel = Ui, Spatial = Flat, Priority01 = 0.6f,
                },
                new PlannedSound(SoundId.HitMarkerKill, "VFXF_HitMarkerKill")
                {
                    Volume = 0.7f, PitchVariation = 0.03f, Cooldown = 0.06f, MaxSimultaneous = 2, Channel = Ui, Spatial = Flat, Priority01 = 0.7f,
                },
                new PlannedSound(SoundId.Headshot, "VFXF_Headshot")
                {
                    Volume = 0.8f, PitchVariation = 0.03f, Cooldown = 0.08f, MaxSimultaneous = 2, Channel = Ui, Spatial = Flat, Priority01 = 0.8f,
                },
                new PlannedSound(SoundId.KillConfirm, "VFXF_HitMarkerKill")
                {
                    Volume = 0.6f, Pitch = 0.8f, PitchVariation = 0.03f, Cooldown = 0.1f, MaxSimultaneous = 2, Channel = Ui, Spatial = Flat,
                    Priority01 = 0.7f, Note = "Mismo clip que HitMarkerKill, más grave (el catálogo de WP-16 los junta en una fila).",
                },
                new PlannedSound(SoundId.StreakUp, "VFXF_StreakUp")
                {
                    Volume = 0.7f, Cooldown = 0.1f, MaxSimultaneous = 2, Channel = Ui, Spatial = Flat, Priority01 = 0.6f,
                },
                new PlannedSound(SoundId.StreakLost, "VFXF_StreakLost")
                {
                    Volume = 0.6f, Cooldown = 0.3f, MaxSimultaneous = 1, Channel = Ui, Spatial = Flat, Priority01 = 0.5f,
                },
                new PlannedSound(SoundId.MultiKill2, "VFXF_MultiKill2")
                {
                    Volume = 0.8f, Cooldown = 0.3f, MaxSimultaneous = 1, Channel = Ui, Spatial = Flat, Priority01 = 0.8f,
                },
                new PlannedSound(SoundId.MultiKill3, "VFXF_MultiKill3")
                {
                    Volume = 0.9f, Cooldown = 0.3f, MaxSimultaneous = 1, Channel = Ui, Spatial = Flat, Priority01 = 0.9f,
                },
                new PlannedSound(SoundId.ObjectiveDone, "VFXF_ObjectiveDone")
                {
                    Volume = 0.9f, Cooldown = 0.5f, MaxSimultaneous = 1, Channel = Ui, Spatial = Flat, Priority01 = 0.9f,
                },
                new PlannedSound(SoundId.Pickup, "VFXF_Pickup")
                {
                    Volume = 0.7f, PitchVariation = 0.04f, Cooldown = 0.1f, MaxSimultaneous = 2, Channel = Ui, Spatial = Flat, Priority01 = 0.5f,
                },
                new PlannedSound(SoundId.MissionComplete, "VFXF_MissionComplete")
                {
                    Volume = 0.9f, Cooldown = 1f, MaxSimultaneous = 1, Channel = Ui, Spatial = Flat, Priority01 = 1f,
                },
                new PlannedSound(SoundId.MissionFailed, "VFXF_MissionFailed")
                {
                    Volume = 0.8f, Cooldown = 1f, MaxSimultaneous = 1, Channel = Ui, Spatial = Flat, Priority01 = 1f,
                },
                new PlannedSound(SoundId.MedalUnlock, "VFXF_MedalUnlock", "VFXF_GongMedal")
                {
                    Volume = 0.8f, Cooldown = 1f, MaxSimultaneous = 1, Channel = Ui, Spatial = Flat, Priority01 = 1f,
                    Note = "GongMedal entra como variante (WP-16).",
                },
                new PlannedSound(SoundId.Victory, "VFXF_Victory")
                {
                    Volume = 0.9f, Cooldown = 1f, MaxSimultaneous = 1, Channel = Ui, Spatial = Flat, Priority01 = 1f,
                },
                new PlannedSound(SoundId.Defeat, "VFXF_Defeat")
                {
                    Volume = 0.8f, Cooldown = 1f, MaxSimultaneous = 1, Channel = Ui, Spatial = Flat, Priority01 = 1f,
                },

                // ---- Clima (26 y 27).
                new PlannedSound(SoundId.WindLoop, "VFXF_WindLoop")
                {
                    Volume = 0.35f, MaxSimultaneous = 0, Channel = Amb, Spatial = Flat, Priority01 = 0.3f, Loop = true,
                },
                new PlannedSound(SoundId.AshWind, "VFXF_AshWind")
                {
                    Volume = 0.3f, MaxSimultaneous = 0, Channel = Amb, Spatial = Flat, Priority01 = 0.3f, Loop = true,
                },

                // ---- Fuego (28 y 29) y bengala (30 a 33).
                new PlannedSound(SoundId.FireIgnite, "VFXF_FireIgnite")
                {
                    Volume = 0.8f, PitchVariation = 0.04f, Cooldown = 0.3f, MaxSimultaneous = 2, Channel = Sfx, Spatial = D3, Priority01 = 0.5f,
                },
                new PlannedSound(SoundId.EmbersCrackle, "VFXF_EmbersCrackle")
                {
                    Volume = 0.4f, MaxSimultaneous = 0, Channel = Sfx, Spatial = D3, Priority01 = 0.3f, Loop = true,
                },
                new PlannedSound(SoundId.FlareIgnite, "VFXF_FlareIgnite")
                {
                    Volume = 0.8f, PitchVariation = 0.04f, Cooldown = 0.2f, MaxSimultaneous = 2, Channel = Sfx, Spatial = D3, Priority01 = 0.5f,
                },
                new PlannedSound(SoundId.FlareLoop, "VFXF_FlareLoop")
                {
                    Volume = 0.5f, MaxSimultaneous = 0, Channel = Sfx, Spatial = D3, Priority01 = 0.4f, Loop = true,
                },
                new PlannedSound(SoundId.FlareLaunch, "VFXF_FlareLaunch")
                {
                    Volume = 0.8f, PitchVariation = 0.05f, Cooldown = 0.3f, MaxSimultaneous = 2, Channel = Sfx, Spatial = D3, Priority01 = 0.5f,
                },
                new PlannedSound(SoundId.FlareBurst, "VFXF_FlareBurst")
                {
                    Volume = 0.8f, PitchVariation = 0.05f, Cooldown = 0.3f, MaxSimultaneous = 2, Channel = Sfx, Spatial = D3, Priority01 = 0.6f,
                },

                // ---- Refuerzos de explosión (34 y 35), a bajo volumen.
                new PlannedSound(SoundId.EarRing, "VFXF_EarRing")
                {
                    Volume = 0.35f, Cooldown = 3f, MaxSimultaneous = 1, Channel = Sfx, Spatial = Flat, Priority01 = 0.6f,
                },
                new PlannedSound(SoundId.DebrisFall, "VFXF_DebrisFall")
                {
                    Volume = 0.4f, PitchVariation = 0.08f, Cooldown = 0.2f, MaxSimultaneous = 3, Channel = Sfx, Spatial = D3, Priority01 = 0.3f,
                },

                // ---- Panel de opciones (36 y 37).
                new PlannedSound(SoundId.UiToggle, "VFXF_UiToggle")
                {
                    Volume = 0.7f, Cooldown = 0.05f, MaxSimultaneous = 2, Channel = Ui, Spatial = Flat, Priority01 = 0.6f,
                },
                new PlannedSound(SoundId.UiSlider, "VFXF_UiSlider")
                {
                    Volume = 0.5f, Cooldown = 0.05f, MaxSimultaneous = 2, Channel = Ui, Spatial = Flat, Priority01 = 0.4f,
                },
            };
        }
    }
}
