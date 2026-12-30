// VFXFinal · Fase Coherencia · efectos de campo en el panel EFECTOS VFX (D7)
using System;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>
    /// Los seis grupos de los efectos de campo (CB-01..CB-36), en el orden de <c>SP.Efectos.GrupoDeCampo</c>: el índice es
    /// el bit de <see cref="SettingsData.campoOffMask"/>.
    /// </summary>
    public static class CampoSwitches
    {
        public const int Count = 6;

        public static string Name(int index)
        {
            switch (index)
            {
                case 0: return "Suelo y rastro";
                case 1: return "Vehículos";
                case 2: return "Combate";
                case 3: return "Fuego y humo";
                case 4: return "Ambiente";
                case 5: return "Táctico y pantalla";
                default: throw new ArgumentOutOfRangeException(nameof(index));
            }
        }
    }
}
