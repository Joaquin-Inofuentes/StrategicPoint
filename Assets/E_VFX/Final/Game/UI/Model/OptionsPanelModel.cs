// VFXFinal · WP-26 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Estado propio del panel: abierto o cerrado, pestaña actual y qué confirmación espera. No sabe de Unity ni de la
    /// vista. Los valores de los ajustes no están acá: son del servicio de ajustes.
    /// </summary>
    public sealed class OptionsPanelModel
    {
        private readonly int _pageCount;

        public OptionsPanelModel(int pageCount)
        {
            if (pageCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageCount));
            }

            _pageCount = pageCount;
        }

        public bool IsOpen { get; private set; }

        public int PageIndex { get; private set; }

        /// <summary>Id de la acción que espera un "sí" (reiniciar logros, restablecer todo); null si no hay.</summary>
        public string PendingConfirm { get; private set; }

        /// <summary>Último aviso mostrado; vacío si no hay.</summary>
        public string Status { get; private set; } = string.Empty;

        public bool Open()
        {
            if (IsOpen)
            {
                return false;
            }

            IsOpen = true;
            return true;
        }

        /// <summary>Cierra y descarta toda confirmación pendiente.</summary>
        public bool Close()
        {
            if (!IsOpen)
            {
                return false;
            }

            IsOpen = false;
            PendingConfirm = null;
            Status = string.Empty;
            return true;
        }

        /// <summary>Va a una pestaña (se ignora si no existe). true si cambió.</summary>
        public bool SelectPage(int index)
        {
            if (index < 0 || index >= _pageCount || index == PageIndex)
            {
                return false;
            }

            PageIndex = index;
            PendingConfirm = null;
            return true;
        }

        /// <summary>Pestaña siguiente (+1) o anterior (-1), dando la vuelta.</summary>
        public void StepPage(int delta)
        {
            int next = ((PageIndex + delta) % _pageCount + _pageCount) % _pageCount;
            SelectPage(next);
        }

        public void AskConfirm(string actionId)
        {
            PendingConfirm = actionId;
        }

        public void ClearConfirm()
        {
            PendingConfirm = null;
        }

        public void SetStatus(string text)
        {
            Status = text ?? string.Empty;
        }
    }
}
