// VFXFinal · WP-14 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Raíz de las vistas de un ámbito (en una estación, el objeto "Vistas"). Enlaza con el contexto SÓLO las vistas
    /// de su propia jerarquía: <c>GetComponentsInChildren&lt;ICueView&gt;(true)</c>, activas e inactivas. Nunca busca
    /// fuera de ella. Las instancias que aparecen después (pool) se enlazan con <see cref="BindSpawned"/>.
    /// <list type="bullet">
    /// <item>Si una vista lanza al enlazarse o desenlazarse, se registra con <c>Context.Log.Error</c> y se sigue con
    /// las demás.</item>
    /// <item>Enlazar otra vez desenlaza primero: nunca quedan suscripciones duplicadas.</item>
    /// <item>No anidar <see cref="ViewScope"/>: el de afuera también enlazaría las vistas del de adentro.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ViewScope : MonoBehaviour
    {
        private readonly List<ICueView> _bound = new List<ICueView>();
        private readonly List<ICueView> _found = new List<ICueView>();
        private ViewContext _context;
        private bool _isBound;

        /// <summary>Vistas enlazadas ahora (las de la jerarquía más las de <see cref="BindSpawned"/>).</summary>
        public int BoundCount => _bound.Count;

        /// <summary>true entre <see cref="Bind"/> y <see cref="Unbind"/>.</summary>
        public bool IsBound => _isBound;

        /// <summary>Contexto con el que se enlazó (<c>default</c> si no está enlazado).</summary>
        public ViewContext Context => _context;

        /// <summary>Enlaza todas las vistas de esta jerarquía, incluidas las inactivas.</summary>
        public void Bind(in ViewContext context)
        {
            if (!context.IsValid)
            {
                throw new ArgumentException("ViewScope: el contexto no tiene bus de cues, reloj o log.", nameof(context));
            }

            if (_isBound)
            {
                Unbind();
            }

            _context = context;
            _isBound = true;

            // Se junta la lista antes de enlazar: lo que se cree durante el enlace (prewarm de un pool) entra por
            // BindSpawned, no por acá.
            _found.Clear();
            GetComponentsInChildren(true, _found);
            for (int i = 0; i < _found.Count; i++)
            {
                BindOne(_found[i]);
            }

            _found.Clear();
        }

        /// <summary>
        /// Enlaza las vistas de una instancia creada después de <see cref="Bind"/> (lo usa el pool). La instancia no
        /// tiene por qué colgar de este objeto. Una vista que ya estaba enlazada por este ámbito no se duplica.
        /// </summary>
        public void BindSpawned(GameObject instance)
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            if (!_isBound)
            {
                throw new InvalidOperationException("ViewScope: BindSpawned necesita el ámbito enlazado (llamar antes a Bind).");
            }

            _found.Clear();
            instance.GetComponentsInChildren(true, _found);
            for (int i = 0; i < _found.Count; i++)
            {
                BindOne(_found[i]);
            }

            _found.Clear();
        }

        /// <summary>Desenlaza todas las vistas, en orden inverso al de enlace. Idempotente.</summary>
        public void Unbind()
        {
            if (!_isBound)
            {
                return;
            }

            _isBound = false;
            ILog log = _context.Log;
            for (int i = _bound.Count - 1; i >= 0; i--)
            {
                ICueView view = _bound[i];
                if (IsDestroyed(view))
                {
                    continue;   // se desenlazó sola en su OnDestroy
                }

                try
                {
                    view.Unbind();
                }
                catch (Exception exception)
                {
                    log.Error("ViewScope '" + name + "': " + view.GetType().Name + " lanzó al desenlazarse. " + exception);
                }
            }

            _bound.Clear();
            _context = default;
        }

        private void BindOne(ICueView view)
        {
            if (_bound.Contains(view))
            {
                return;
            }

            try
            {
                view.Bind(in _context);
                _bound.Add(view);
            }
            catch (Exception exception)
            {
                _context.Log.Error("ViewScope '" + name + "': " + view.GetType().Name + " lanzó al enlazarse; queda sin enlazar. " + exception);
            }
        }

        private static bool IsDestroyed(ICueView view)
        {
            // Una vista MonoBehaviour destruida es "null" para Unity aunque la referencia de C# exista.
            return view is UnityEngine.Object unityObject && unityObject == null;
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
