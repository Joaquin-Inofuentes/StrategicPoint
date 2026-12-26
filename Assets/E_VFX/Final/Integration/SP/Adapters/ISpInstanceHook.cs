// VFXFinal · WP-13 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>Gancho puesto en un objeto del juego cuyo evento no trae el objeto (uno por instancia). Se suelta con Dispose.</summary>
    public interface ISpInstanceHook : IDisposable
    {
        /// <summary>El objeto enganchado (null de Unity cuando se destruyó).</summary>
        UnityEngine.Object Target { get; }
    }
}
