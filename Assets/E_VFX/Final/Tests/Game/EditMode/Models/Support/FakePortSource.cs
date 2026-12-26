// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Composition;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary><see cref="IPortSource"/> que registra lo que le pasa la prueba (o nada).</summary>
    public sealed class FakePortSource : IPortSource
    {
        private readonly Action<IPortRegistry> _register;

        public FakePortSource(Action<IPortRegistry> register = null)
        {
            _register = register;
        }

        public void Register(IPortRegistry registry)
        {
            _register?.Invoke(registry);
        }
    }
}
