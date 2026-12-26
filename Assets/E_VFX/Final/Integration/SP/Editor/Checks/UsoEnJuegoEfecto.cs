// VFXFinal · WP-18 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>Un efecto de <c>uso_en_juego.json</c>.</summary>
    public sealed class UsoEnJuegoEfecto
    {
        public UsoEnJuegoEfecto(int numero, string codigo, string prioridad, VfxTramo[] tramos, VfxTramo[] obligatorioEn, int minimo)
        {
            Numero = numero;
            Codigo = codigo;
            Prioridad = prioridad;
            TramosDondeAparece = tramos;
            ObligatorioEn = obligatorioEn;
            Minimo = minimo;
        }

        public int Numero { get; }

        public string Codigo { get; }

        public string Prioridad { get; }

        public VfxTramo[] TramosDondeAparece { get; }

        public VfxTramo[] ObligatorioEn { get; }

        /// <summary>Disparos mínimos donde es obligatorio.</summary>
        public int Minimo { get; }

        public bool Aparece(VfxTramo tramo) => Array.IndexOf(TramosDondeAparece, tramo) >= 0;

        public bool EsObligatorio(VfxTramo tramo) => Minimo > 0 && Array.IndexOf(ObligatorioEn, tramo) >= 0;
    }
}
