// VFXFinal · WP-26 · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Una pestaña: título y sus filas, en orden.</summary>
    public sealed class OptionsPage
    {
        public OptionsPage(OptionsPageId id, string title, IReadOnlyList<OptionRow> rows)
        {
            Id = id;
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Rows = rows ?? throw new ArgumentNullException(nameof(rows));
        }

        public OptionsPageId Id { get; }

        /// <summary>Texto de la pestaña, en español.</summary>
        public string Title { get; }

        public IReadOnlyList<OptionRow> Rows { get; }
    }
}
