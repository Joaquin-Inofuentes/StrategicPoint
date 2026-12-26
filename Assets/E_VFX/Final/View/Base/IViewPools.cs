// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Pools de vistas del ámbito (no es un singleton). La clave de cada pool es el prefab: los ajustes valen los de
    /// la primera llamada con ese prefab.
    /// </summary>
    public interface IViewPools
    {
        /// <summary>Pide <c>settings.Prewarm</c> instancias; se crean repartidas en los próximos Tick del ámbito.</summary>
        void Prewarm<T>(T prefab, in PoolSettings settings) where T : Component, IPooledView;

        /// <summary>
        /// Alquila una instancia, la ubica, la activa y llama a <see cref="IPooledView.OnRent"/>. Con el tope lleno
        /// aplica <c>settings.Overflow</c>; con <see cref="OverflowPolicy.DropNew"/> devuelve null (el llamador lo
        /// tiene que contemplar).
        /// </summary>
        T Rent<T>(T prefab, Vector3 position, Quaternion rotation, in PoolSettings settings) where T : Component, IPooledView;

        /// <summary>Devuelve una instancia alquilada (llama a <see cref="IPooledView.OnReturn"/> y la desactiva). Idempotente.</summary>
        void Return(IPooledView view);

        /// <summary>Devuelve todas las alquiladas.</summary>
        void ReturnAll();

        /// <summary>Instancias alquiladas ahora, de todos los pools.</summary>
        int RentedCount { get; }
    }
}
