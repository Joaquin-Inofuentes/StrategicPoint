// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// La tabla de los 39 efectos en StrategicPoint (anexo B SP, 3, 4 y 9). Una sola fuente: de acá salen
    /// <c>Seeds/Shared/uso_en_juego.json</c>, <c>Data/Game/Coexistence/coexistencia_sp.json</c>, la compuerta por tramo
    /// (<see cref="LevelGate"/>) y qué se instala en cada escena (<see cref="ScenePlan"/>). Las pruebas
    /// (<c>Tests/Game/EditMode/Levels</c>) comparan la tabla con el JSON.
    /// <para>Prioridad 0: 21 efectos de Fase 1 con gancho directo. Prioridad 1 y 2: los 8 parciales, cada uno encendido con
    /// su prueba (PP-03 al 80 %) o apagado con el motivo escrito en <see cref="LevelEffectRow.Note"/>.</para>
    /// </summary>
    public static class LevelEffectTable
    {
        private const SegmentMask B = SegmentMask.Bosque;
        private const SegmentMask R = SegmentMask.Ruta;
        private const SegmentMask C = SegmentMask.Ciudad;
        private const SegmentMask T = SegmentMask.Todos;
        private const SegmentMask N = SegmentMask.None;

        private static readonly LevelEffectRow[] Rows =
        {
            Row(1, "SH-OP-01", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpDestructibleAdapter -> DestructibleMirror (DestructibleStageChanged); fuego -> CombustionMirror (BurnProgressChanged)",
                "La vista pinta sólo renderers con el material del efecto: el cambio por prefab (P_Mod_Muro_*, P_Env_Barricada_*, P_Env_Caja_Madera, torres) espera la variante SP del grafo (PED-W25-01)."),
            Row(2, "SH-OP-02", EffectPriority.P1, B | C, B | C, 1, GameHook.Partial, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpLevelDressing (parche de piso) y LevelSegmentModel -> WeatherModel (WeatherChanged)",
                "El piso de Cuarteles es un Terrain: el grafo de malla va sobre un parche propio que arma SpLevelDressing en el claro de arranque y en la plaza."),
            Row(3, "SH-OP-03", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpFireProbe y SpAreaFireProbe -> CombustionMirror (IgnitionStarted, BurnProgressChanged, BurnedOut)",
                "Objetivos: barriles P_Env_Barril (12 en los tres sectores); se ve cuando exista la variante SP del grafo (PED-W25-01)."),
            Row(4, "SH-OP-04", EffectPriority.P1, B | C, B | C, 1, GameHook.Partial, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "VitalsMirror (DamageApplied); SpWorldPorts devuelve el id de los paneles de SpLevelDressing detras de la victima",
                "La sangre escurre en paneles propios con la capa de sangre, junto a los centinelas del porton y al frente de la mansion."),
            Row(5, "SH-TR-01", EffectPriority.P0, B | C, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.5f,
                "ExplosionMirror (ExplosionOccurred) y CombustionMirror (BurnProgressChanged de vegetación); viento: LevelSegmentModel -> WindModel -> WindCueInstaller",
                "Ruta queda afuera (TreeInstance del Terrain). En Ciudad, arboles y arbustos de la plaza (SpLevelDressing agrega un cantero si no hay)."),
            Row(6, "SH-TR-02", EffectPriority.P1, B | C, B | C, 1, GameHook.Partial, CoexistenceMode.Suma, 1f, true, MobileRule.Off, 0f,
                "SpGlassAdapter y SpBallisticsAdapter sobre los paños de SpLevelDressing -> BulletImpactResolved / DestructibleStageChanged",
                "El juego no tiene paños de vidrio: los pone SpLevelDressing. Lee el color de la escena: apagado en Mobile."),
            Row(7, "SH-TR-03", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.75f,
                "SpFireProbe y SpAreaFireProbe -> CombustionMirror; FlammableRegistered de SpRegistrationAdapter (barriles y vegetación)",
                "En Ruta el fuego sale de 4 barriles y 4 cajas (materiales_por_sector.csv); si el check no los rompe, no hay llamas en ese tramo."),
            Row(8, "SH-TR-04", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Off, 0f,
                "EntitySpawned de SpRegistrationAdapter; VitalsMirror (SoldierStateChanged)",
                "Es una calcomanía de URP (DecalProjector): en Mobile, sin la función de calcomanías, queda sólo el cue."),
            Row(9, "SH-EL-01", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpOutlineProbe (soldados, objetivos) y SpPickupOutlineProbe (armas, munición, granadas, vehículos) -> OutlineModel; SpOutlineLinker une cada id con sus renderers",
                "Se ve a través de paredes (pase de máscara con ZTest Always, estilo L4D2). En Mobile necesita VFXFinal_Renderer en la lista del Mobile_RPAsset (PED-W25-05)."),
            Row(10, "SH-EL-02", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "DestructibleMirror (DestructibleStageChanged), CombustionMirror (BurnedOut)",
                "Sin un renderer con su material la brasa no se ve (queda el cue); la variante SP de SH-OP-01 tiene que sumar el calor (PED-W25-01)."),
            Row(11, "SH-EL-03", EffectPriority.P1, B | C, B | C, 1, GameHook.Partial, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "VitalsMirror (SoldierStateChanged) sobre la copia del caido que arma SpLevelDressing",
                "El enemigo caido se reemplaza por una copia propia con el material de disolucion (sin tocar el material del soldado)."),
            Row(12, "SH-EL-04", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Off, 0f,
                "ExplosionMirror (ExplosionOccurred), CombustionMirror (IgnitionStarted, BurnedOut, FireArea*), FlammableRegistered",
                "Lee el color de la escena (SceneColor): apagado en Mobile."),
            Row(13, "PP-01", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.5f,
                "ExplosionMirror (ExplosionOccurred) con IViewerProbe",
                "En Mobile, a la mitad (una sola pasada de pantalla completa, anexo F)."),
            Row(14, "PP-02", EffectPriority.P0, B | C, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Off, 0f,
                "LevelSegmentModel -> WeatherModel (WeatherChanged); ExplosionOccurred; FireArea*",
                "Apagado en Ruta (el polvo es PolvoDelDesierto, nativo). Lee la profundidad (SceneDepth): apagado en Mobile."),
            Row(15, "PP-03", EffectPriority.P1, T, T, 1, GameHook.Partial, CoexistenceMode.Complementa, 0.8f, true, MobileRule.Same, 1f,
                "VitalsMirror (DamageApplied al jugador)",
                "Complementa el rojo de daño nativo: encendido al 80 %, con su prueba (LevelGateTests)."),
            Row(16, "PS-01", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.6f,
                "SpExplosionAdapter / SpGrenadeAdapter -> ExplosionMirror (ExplosionOccurred)", ""),
            Row(17, "PS-02", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.6f,
                "SpDestructibleAdapter -> DestructibleMirror (DestructibleStageChanged, DestructibleDestroyed)", ""),
            Row(18, "PS-03", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.6f,
                "CombustionMirror (IgnitionStarted, BurnProgressChanged, BurnedOut, FireArea*)", ""),
            Row(19, "PS-04", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Complementa, 1f, true, MobileRule.Reduced, 0.6f,
                "BallisticsModel externo (BulletImpactResolved en carne) y VitalsMirror (DamageApplied)",
                "Complementa la sangre nativa: al 100 % (al 50 % no se notaba)."),
            Row(20, "EC-01", EffectPriority.P1, T, B | C, 1, GameHook.Partial, CoexistenceMode.Suma, 1f, true, MobileRule.Off, 0f,
                "SpLevelDressing (BombardmentRequested) -> BombardmentModel (ShellIncoming, ExplosionOccurred)",
                "Bombardeo de apoyo sin daño de juego (sólo presentación), lejos del jugador, en cada tramo. El marcador de piso lee la profundidad."),
            Row(21, "EC-02", EffectPriority.P0, B | C, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.6f,
                "CombustionMirror (FireAreaStarted del contagio vegetal), VitalsMirror (DamageApplied y EntityDied por fuego)",
                "StrategicPoint no tiene granada incendiaria (la G es de fragmentación): la estela y el temblor no aplican; el efecto sale con el fuego que deja la granada en la vegetación."),
            Row(22, "EC-03", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.6f,
                "DestructibleMirror (DestructibleStageChanged, DestructibleDestroyed); DestructibleRegistered de SpRegistrationAdapter",
                "El muro prefracturado es de la estación: en el juego se ven el temblor y el sonido de cada etapa (CameraShakeCue, SoundCue)."),
            Row(23, "EC-04", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "VitalsMirror (SoldierStateChanged)",
                "Publica la pose del maniquí (SoldierPoseCue); en el juego no hay maniquí: el soldado cae con su ragdoll y lo visible lo dan SH-TR-04 y PS-04."),
            Row(24, "EX-01", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.6f,
                "SpRingObjectiveProbe (SignalFlareRequested) -> SignalSmokeModel (SignalFlareStarted)",
                "Bengala verde en cada objetivo del anillo."),
            Row(25, "EX-02", EffectPriority.P0, B | C, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.6f,
                "SpAreaFireProbe -> CombustionMirror (FireSpread)",
                "Sobre vegetación: Cuarteles y los árboles de la plaza."),
            Row(26, "EX-03", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.6f,
                "SpBallisticsAdapter (BulletHit) -> BallisticsModel externo (BulletImpactResolved)", ""),
            Row(27, "EX-04", EffectPriority.P1, T, B | C, 1, GameHook.Partial, CoexistenceMode.Suma, 0.6f, true, MobileRule.Same, 1f,
                "BallisticsModel (TracerSpawned)",
                "Convive con las trazadoras nativas al 60 %: TracerSpawned sale cada N disparos y no dice el arma."),
            Row(28, "EX-05", EffectPriority.P2, T, B | C, 1, GameHook.Partial, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "CraterModel (CraterCreated)",
                "Convive con el CraterPool nativo; el CraterModel lo instala SpGameInstallers."),
            Row(29, "EX-06", EffectPriority.P0, B | C, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Reduced, 0.5f,
                "LevelSegmentModel -> WeatherModel (WeatherChanged)",
                "Lluvia fina en Bosque, ceniza en Ciudad, nada en Ruta; en el juego no hay objetivos de humedad (sólo partículas)."),
            Row(30, "LG-01", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpCombatAdapter -> HitAttribution / VitalsMirror", ""),
            Row(31, "LG-02", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpCombatAdapter (tiro a la cabeza) -> HitAttribution", ""),
            Row(32, "LG-03", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpCombatAdapter -> HitAttribution / VitalsMirror (EntityDied)", ""),
            Row(33, "LG-04", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpStreakProbe -> StreakMirror", ""),
            Row(34, "LG-05", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpStreakProbe (multibaja) -> StreakMirror", ""),
            Row(35, "LG-06", EffectPriority.P0, T, T, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpPhaseProbe / SpObjectiveAdapter -> ObjectiveMirror", ""),
            Row(36, "LG-07", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpPickupAdapter / SpAmmoPickupProbe -> PickupModel", ""),
            Row(37, "LG-08", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpPhaseProbe -> ObjectiveMirror (misión cumplida)",
                "fin del tramo Bosque (entra Huir) y fin de Extraer"),
            Row(38, "LG-09", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "AchievementModel (logros desbloqueados)", ""),
            Row(39, "LG-10", EffectPriority.P0, T, B | C, 1, GameHook.Direct, CoexistenceMode.Suma, 1f, true, MobileRule.Same, 1f,
                "SpPhaseProbe -> ObjectiveMirror (Victoria y cierre del tramo Bosque)",
                "fin del tramo Bosque y fin de la Operación (Victoria)"),
        };

        private static readonly Dictionary<string, int> ByCode = BuildIndex();

        /// <summary>Las 39 filas, en orden de número.</summary>
        public static IReadOnlyList<LevelEffectRow> All => Rows;

        /// <summary>Cantidad de filas (39).</summary>
        public static int Count => Rows.Length;

        /// <summary>La fila de un código; false si el código no es de la tabla (por ejemplo, los de cursada).</summary>
        public static bool TryFind(string code, out LevelEffectRow row)
        {
            if (code != null && ByCode.TryGetValue(code, out int index))
            {
                row = Rows[index];
                return true;
            }

            row = default;
            return false;
        }

        /// <summary>La fila de un número (1..39); false si no existe.</summary>
        public static bool TryFindByNumber(int number, out LevelEffectRow row)
        {
            if (number >= 1 && number <= Rows.Length && Rows[number - 1].Number == number)
            {
                row = Rows[number - 1];
                return true;
            }

            row = default;
            return false;
        }

        /// <summary>
        /// Revisa la coherencia interna (lo que el esquema del JSON y el anexo B exigen) y devuelve los problemas; vacío
        /// si está bien.
        /// </summary>
        public static List<string> Validate()
        {
            var problems = new List<string>();
            int partial = 0;
            int directP0 = 0;
            for (int i = 0; i < Rows.Length; i++)
            {
                LevelEffectRow row = Rows[i];
                string at = row.Code + ": ";
                if (row.Number != i + 1)
                {
                    problems.Add(at + "número " + row.Number + " fuera de orden (esperado " + (i + 1) + ")");
                }

                if ((row.RequiredIn & ~row.Segments) != SegmentMask.None)
                {
                    problems.Add(at + "requiredIn no está dentro de segments");
                }

                if (row.IsRequired != (row.MinFires >= 1))
                {
                    problems.Add(at + "requiredIn y minFires no coinciden");
                }

                if (row.Priority == EffectPriority.P0 && (!row.OnInGame || !row.IsRequired))
                {
                    problems.Add(at + "un P0 tiene que estar encendido y exigido");
                }

                if (row.IsRequired && !row.OnInGame)
                {
                    problems.Add(at + "se exige un efecto que no se instala");
                }

                if (row.OnInGame && row.GameIntensity01 <= 0f)
                {
                    problems.Add(at + "encendido con intensidad 0");
                }

                if (row.Mode == CoexistenceMode.Cede && row.OnInGame)
                {
                    problems.Add(at + "un efecto que cede no puede quedar encendido en el juego");
                }

                if (row.Mobile == MobileRule.Reduced && (row.MobileFactor01 <= 0f || row.MobileFactor01 >= 1f))
                {
                    problems.Add(at + "Mobile reducido necesita un factor entre 0 y 1");
                }

                bool needsNote = row.Hook == GameHook.Partial || !row.OnInGame || row.Mode != CoexistenceMode.Suma;
                if (needsNote && row.Note.Length == 0)
                {
                    problems.Add(at + "falta el motivo escrito");
                }

                if (row.IsFase1 && row.Hook == GameHook.Partial)
                {
                    partial++;
                }

                if (row.IsFase1 && row.Priority == EffectPriority.P0 && row.Hook == GameHook.Direct)
                {
                    directP0++;
                }
            }

            if (Rows.Length != 39)
            {
                problems.Add("la tabla tiene " + Rows.Length + " filas (esperadas 39)");
            }

            if (directP0 != 21 || partial != 8)
            {
                problems.Add("Fase 1: " + directP0 + " directos P0 y " + partial + " parciales (esperados 21 y 8)");
            }

            return problems;
        }

        private static LevelEffectRow Row(int number, string code, EffectPriority priority, SegmentMask segments,
            SegmentMask requiredIn, int minFires, GameHook hook, CoexistenceMode mode, float intensity, bool onInGame,
            MobileRule mobile, float mobileFactor, string source, string note)
        {
            return new LevelEffectRow(number, code, priority, segments, requiredIn, minFires, hook, mode, intensity, onInGame,
                mobile, mobileFactor, source, note);
        }

        private static Dictionary<string, int> BuildIndex()
        {
            var index = new Dictionary<string, int>(Rows.Length, StringComparer.Ordinal);
            for (int i = 0; i < Rows.Length; i++)
            {
                index[Rows[i].Code] = i;
            }

            return index;
        }
    }
}
