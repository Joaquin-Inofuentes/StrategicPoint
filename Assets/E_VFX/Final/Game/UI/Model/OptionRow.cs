// VFXFinal · WP-26 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Descripción inmutable de una fila del panel: qué es y cómo se muestra. El valor no vive acá (vive en el servicio de
    /// ajustes); lo que se ve ahora lo da <see cref="OptionRowState"/>. Los textos son la clave en español
    /// (<see cref="ITextProvider"/>).
    /// </summary>
    public sealed class OptionRow
    {
        private OptionRow(string id, OptionRowKind kind, string label)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Kind = kind;
            Label = label ?? string.Empty;
            Choices = Array.Empty<string>();
            Step = 1f;
        }

        public string Id { get; }

        public OptionRowKind Kind { get; }

        /// <summary>Texto en español.</summary>
        public string Label { get; private set; }

        /// <summary>Ayuda corta en español (puede estar vacía).</summary>
        public string Hint { get; private set; } = string.Empty;

        public float Min { get; private set; }

        public float Max { get; private set; } = 1f;

        /// <summary>Paso del deslizador (mayor que cero).</summary>
        public float Step { get; private set; }

        public SliderFormat Format { get; private set; }

        /// <summary>Opciones de una fila <see cref="OptionRowKind.Choice"/>, en español.</summary>
        public string[] Choices { get; private set; }

        /// <summary>true en las opciones de color: la fila muestra una muestra de color.</summary>
        public bool HasSwatch { get; private set; }

        /// <summary>true en las acciones que borran algo (botón rojo).</summary>
        public bool Dangerous { get; private set; }

        /// <summary>Código del efecto (sólo filas <see cref="OptionRowKind.Effect"/>).</summary>
        public string EffectCode { get; private set; }

        /// <summary>true si apagarlo cambia lo que se entiende del juego (el panel avisa).</summary>
        public bool WarnWhenDisabled { get; private set; }

        /// <summary>Cantidad de posiciones del deslizador (valores posibles).</summary>
        public int StepCount => Step > 0f ? (int)Math.Round((Max - Min) / Step) + 1 : 1;

        public static OptionRow Header(string id, string label)
        {
            return new OptionRow(id, OptionRowKind.Header, label);
        }

        public static OptionRow Toggle(string id, string label, string hint)
        {
            return new OptionRow(id, OptionRowKind.Toggle, label) { Hint = hint ?? string.Empty };
        }

        public static OptionRow Slider(string id, string label, string hint, float min, float max, float step, SliderFormat format)
        {
            if (!(max > min) || !(step > 0f))
            {
                throw new ArgumentException("Rango o paso inválido en " + id);
            }

            return new OptionRow(id, OptionRowKind.Slider, label)
            {
                Hint = hint ?? string.Empty, Min = min, Max = max, Step = step, Format = format,
            };
        }

        public static OptionRow Choice(string id, string label, string hint, string[] choices, bool swatch)
        {
            if (choices == null || choices.Length < 2)
            {
                throw new ArgumentException("Una lista necesita al menos dos opciones: " + id);
            }

            return new OptionRow(id, OptionRowKind.Choice, label) { Hint = hint ?? string.Empty, Choices = choices, HasSwatch = swatch };
        }

        public static OptionRow Action(string id, string label, string hint, bool dangerous = false)
        {
            return new OptionRow(id, OptionRowKind.Action, label) { Hint = hint ?? string.Empty, Dangerous = dangerous };
        }

        public static OptionRow Info(string id, string label)
        {
            return new OptionRow(id, OptionRowKind.Info, label);
        }

        /// <summary>Fila de un efecto: la intensidad va de 0 a 150 % de a 5 puntos.</summary>
        public static OptionRow Effect(EffectRosterEntry entry)
        {
            return new OptionRow(OptionRowIds.Effect(entry.Code), OptionRowKind.Effect, entry.DisplayName)
            {
                Hint = entry.Code,
                Min = 0f,
                Max = 1.5f,
                Step = 0.05f,
                Format = SliderFormat.Percent,
                EffectCode = entry.Code,
                WarnWhenDisabled = entry.WarnWhenDisabled,
            };
        }
    }
}
