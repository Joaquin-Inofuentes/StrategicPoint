// VFXFinal · WP-25 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Una fila de la tabla de uso en el juego (anexo B SP, 3, 4 y 9): dónde aparece el efecto, dónde tiene que
    /// dispararse en los checks de misión, cómo llega al juego, cómo convive con el nativo y qué hace en Mobile. Es la
    /// fuente de <c>Seeds/Shared/uso_en_juego.json</c> y de <c>Data/Game/Coexistence/coexistencia_sp.json</c>.
    /// </summary>
    public readonly struct LevelEffectRow
    {
        /// <summary>Número del efecto (1..39, el de <c>EffectRoster</c>).</summary>
        public readonly int Number;

        /// <summary>Código del catálogo ("SH-OP-01", "LG-10").</summary>
        public readonly string Code;

        public readonly EffectPriority Priority;

        /// <summary>Tramos donde puede aparecer; fuera de ellos (pasada la gracia) la compuerta lo calla.</summary>
        public readonly SegmentMask Segments;

        /// <summary>Tramos donde su check de misión exige verlo (subconjunto de <see cref="Segments"/>).</summary>
        public readonly SegmentMask RequiredIn;

        /// <summary>Mínimo de disparos en cada tramo exigido (0 si no se exige).</summary>
        public readonly int MinFires;

        public readonly GameHook Hook;

        public readonly CoexistenceMode Mode;

        /// <summary>Factor de intensidad en el juego (Suma 1, Complementa menor que 1, Cede 0).</summary>
        public readonly float GameIntensity01;

        /// <summary>false = no se instala en el juego (P1 o P2 apagado con motivo).</summary>
        public readonly bool OnInGame;

        public readonly MobileRule Mobile;

        /// <summary>Factor extra en Mobile cuando <see cref="Mobile"/> es <see cref="MobileRule.Reduced"/>.</summary>
        public readonly float MobileFactor01;

        /// <summary>De dónde sale en el juego: adaptador o sonda, comando y hecho que escucha el controller.</summary>
        public readonly string Source;

        /// <summary>Motivo del parcial o nota (vacío si no hace falta).</summary>
        public readonly string Note;

        public LevelEffectRow(int number, string code, EffectPriority priority, SegmentMask segments, SegmentMask requiredIn,
            int minFires, GameHook hook, CoexistenceMode mode, float gameIntensity01, bool onInGame, MobileRule mobile,
            float mobileFactor01, string source, string note)
        {
            Number = number;
            Code = code ?? throw new ArgumentNullException(nameof(code));
            Priority = priority;
            Segments = segments;
            RequiredIn = requiredIn;
            MinFires = minFires;
            Hook = hook;
            Mode = mode;
            GameIntensity01 = gameIntensity01;
            OnInGame = onInGame;
            Mobile = mobile;
            MobileFactor01 = mobileFactor01;
            Source = source ?? string.Empty;
            Note = note ?? string.Empty;
        }

        /// <summary>true para los diez efectos de logro (LG-01..LG-10).</summary>
        public bool IsLogro => Code.StartsWith("LG-", StringComparison.Ordinal);

        /// <summary>true para los 29 efectos de Fase 1.</summary>
        public bool IsFase1 => Number >= 1 && Number <= 29;

        /// <summary>true si algún check de misión lo exige.</summary>
        public bool IsRequired => RequiredIn != SegmentMask.None;
    }
}
