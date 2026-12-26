// VFXFinal · WP-10 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Los 39 efectos (29 de Fase 1 y 10 de logro) con lo que necesitan los que no ven el catálogo: el servicio de
    /// ajustes (assembly Settings) y el panel (Game.UI) arman sus 39 filas con esta lista. La fuente de verdad sigue
    /// siendo la semilla de cada efecto; <c>ArchitectureTests.EffectRoster_MatchesSeeds</c> verifica que coincidan.
    /// Clase de control: anexo E SP, 3.5; aviso al apagar: anexo F del plan anterior.
    /// </summary>
    public static class EffectRoster
    {
        /// <summary>Número del primer efecto de logro (LG-01).</summary>
        public const int FirstLogroNumber = 30;

        private static readonly EffectRosterEntry[] Entries =
        {
            new EffectRosterEntry(1, "SH-OP-01", "ShOp01_Degradacion", "Degradación de destruibles", EffectControlKind.Event, false),
            new EffectRosterEntry(2, "SH-OP-02", "ShOp02_TerrenoBosque", "Terreno de bosque", EffectControlKind.Persistent, false),
            new EffectRosterEntry(3, "SH-OP-03", "ShOp03_Carbonizacion", "Quemado y carbonización", EffectControlKind.Event, false),
            new EffectRosterEntry(4, "SH-OP-04", "ShOp04_SangreEscurrida", "Sangre escurrida", EffectControlKind.Event, false),
            new EffectRosterEntry(5, "SH-TR-01", "ShTr01_VegetacionViento", "Vegetación con viento", EffectControlKind.Persistent, false),
            new EffectRosterEntry(6, "SH-TR-02", "ShTr02_VidrioRoto", "Vidrio roto", EffectControlKind.Event, false),
            new EffectRosterEntry(7, "SH-TR-03", "ShTr03_Llamas", "Llamas de la incendiaria", EffectControlKind.Event, true),
            new EffectRosterEntry(8, "SH-TR-04", "ShTr04_CharcoSangre", "Charco de sangre", EffectControlKind.Event, false),
            new EffectRosterEntry(9, "SH-EL-01", "ShEl01_Outline", "Outline de enemigos y armas", EffectControlKind.Persistent, false),
            new EffectRosterEntry(10, "SH-EL-02", "ShEl02_Brasas", "Brasas y escombros calientes", EffectControlKind.Event, false),
            new EffectRosterEntry(11, "SH-EL-03", "ShEl03_Disolucion", "Disolución del soldado caído", EffectControlKind.Event, false),
            new EffectRosterEntry(12, "SH-EL-04", "ShEl04_DistorsionCalor", "Distorsión de calor", EffectControlKind.Event, false),
            new EffectRosterEntry(13, "PP-01", "Pp01_ShockExplosion", "Shock de explosión", EffectControlKind.Screen, false),
            new EffectRosterEntry(14, "PP-02", "Pp02_AtmosferaGuerra", "Humo, polvo y niebla de guerra", EffectControlKind.Screen, false),
            new EffectRosterEntry(15, "PP-03", "Pp03_VinetaDano", "Viñeta roja de daño", EffectControlKind.Screen, false),
            new EffectRosterEntry(16, "PS-01", "Ps01_ExplosionBombardeo", "Explosión de bombardeo", EffectControlKind.Event, false),
            new EffectRosterEntry(17, "PS-02", "Ps02_Escombros", "Escombros y polvo por material", EffectControlKind.Event, false),
            new EffectRosterEntry(18, "PS-03", "Ps03_FuegoChispas", "Fuego y chispas", EffectControlKind.Event, false),
            new EffectRosterEntry(19, "PS-04", "Ps04_SalpicaduraSangre", "Salpicadura de sangre", EffectControlKind.Event, false),
            new EffectRosterEntry(20, "EC-01", "Ec01_BombardeoAereo", "Bombardeo aéreo", EffectControlKind.Event, true),
            new EffectRosterEntry(21, "EC-02", "Ec02_GranadaIncendiaria", "Granada incendiaria", EffectControlKind.Event, true),
            new EffectRosterEntry(22, "EC-03", "Ec03_DestruccionEtapas", "Destrucción por etapas", EffectControlKind.Event, true),
            new EffectRosterEntry(23, "EC-04", "Ec04_MuerteSoldado", "Muerte de soldado", EffectControlKind.Event, false),
            new EffectRosterEntry(24, "EX-01", "Ex01_HumoBengala", "Humo de bengala", EffectControlKind.Event, false),
            new EffectRosterEntry(25, "EX-02", "Ex02_PropagacionFuego", "Fuego que se propaga", EffectControlKind.Event, true),
            new EffectRosterEntry(26, "EX-03", "Ex03_ImpactosBala", "Impactos de bala por superficie", EffectControlKind.Event, false),
            new EffectRosterEntry(27, "EX-04", "Ex04_Trazadoras", "Estela de trazadoras", EffectControlKind.Event, false),
            new EffectRosterEntry(28, "EX-05", "Ex05_Crateres", "Cráteres del bombardeo", EffectControlKind.Event, false),
            new EffectRosterEntry(29, "EX-06", "Ex06_Clima", "Lluvia o ceniza", EffectControlKind.Persistent, false),
            new EffectRosterEntry(30, "LG-01", "Lg01_MarcadorImpacto", "Marcador de impacto", EffectControlKind.Event, false),
            new EffectRosterEntry(31, "LG-02", "Lg02_DestelloCabeza", "Destello de tiro a la cabeza", EffectControlKind.Event, false),
            new EffectRosterEntry(32, "LG-03", "Lg03_BajaConfirmada", "Baja confirmada", EffectControlKind.Event, false),
            new EffectRosterEntry(33, "LG-04", "Lg04_RachaBajas", "Racha de bajas", EffectControlKind.Screen, false),
            new EffectRosterEntry(34, "LG-05", "Lg05_Multibaja", "Multibaja", EffectControlKind.Event, false),
            new EffectRosterEntry(35, "LG-06", "Lg06_ObjetivoCumplido", "Objetivo cumplido", EffectControlKind.Persistent, true),
            new EffectRosterEntry(36, "LG-07", "Lg07_RecogerItem", "Recoger arma o ítem", EffectControlKind.Event, false),
            new EffectRosterEntry(37, "LG-08", "Lg08_MisionCumplida", "Misión cumplida", EffectControlKind.Event, false),
            new EffectRosterEntry(38, "LG-09", "Lg09_MedallaLogro", "Medalla de logro", EffectControlKind.Event, false),
            new EffectRosterEntry(39, "LG-10", "Lg10_Victoria", "Victoria", EffectControlKind.Event, false),
        };

        /// <summary>Cantidad de efectos (39).</summary>
        public static int Count => Entries.Length;

        /// <summary>El efecto de la posición <paramref name="index"/> (0 a Count - 1), ordenados por número.</summary>
        public static EffectRosterEntry At(int index)
        {
            if (index < 0 || index >= Entries.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "Hay " + Entries.Length + " efectos.");
            }

            return Entries[index];
        }

        /// <summary>Busca por código ("SH-OP-01", "LG-04"). false si no existe o el código es nulo o vacío.</summary>
        public static bool TryFind(string code, out EffectRosterEntry entry)
        {
            if (!string.IsNullOrEmpty(code))
            {
                for (int i = 0; i < Entries.Length; i++)
                {
                    if (string.Equals(Entries[i].Code, code, StringComparison.Ordinal))
                    {
                        entry = Entries[i];
                        return true;
                    }
                }
            }

            entry = default;
            return false;
        }

        /// <summary>Busca por número (1 a 39).</summary>
        public static bool TryFindByNumber(int number, out EffectRosterEntry entry)
        {
            for (int i = 0; i < Entries.Length; i++)
            {
                if (Entries[i].Number == number)
                {
                    entry = Entries[i];
                    return true;
                }
            }

            entry = default;
            return false;
        }
    }
}
