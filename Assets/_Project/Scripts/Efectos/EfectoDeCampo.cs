using System;
using System.Collections.Generic;
using SP.Core;
using UnityEngine;

namespace SP.Efectos
{
    // Base de los 36 efectos (CB-01..CB-36). Clase comun, no MonoBehaviour: el director la enciende, le reparte Tick(dt)
    // (R4: nada de Time.time) y la apaga. Encendida tiene un objeto propio (Raiz) donde cuelgan sus pools; al apagarse se
    // sueltan las suscripciones y se destruye la raiz, asi un efecto apagado no crea nada.
    public abstract class EfectoDeCampo
    {
        readonly List<IDisposable> propios = new List<IDisposable>(4);

        public abstract string Codigo { get; }
        public abstract TopeDeEfecto TopeBase { get; }

        public FichaDeEfecto Ficha => CatalogoDeCampo.Buscar(Codigo);
        public TopeDeEfecto Tope => TopeBase.Escalado(PresupuestoDeEfectos.Factor);
        public float Intensidad => AjustesDeCampo.Intensidad;

        public bool Activo { get; private set; }
        public DirectorDeEfectos Director { get; private set; }
        public ContextoDeNivel Contexto => Director != null ? Director.Contexto : null;
        public Transform Raiz { get; private set; }

        // Contadores para las comprobaciones COH-EFX: veces que se disparo y cosas vivas ahora.
        public int Disparos { get; private set; }
        public virtual int Instancias => 0;

        public void Iniciar(DirectorDeEfectos director)
        {
            if (Activo || director == null) return;
            Director = director;
            Raiz = new GameObject("SP_" + Codigo).transform;
            Raiz.SetParent(director.Raiz, false);
            Activo = true;
            AlIniciar();
        }

        public void Tick(float dt)
        {
            if (Activo) AlTick(dt);
        }

        public void Apagar()
        {
            if (!Activo) return;
            Activo = false;
            try { AlApagar(); }
            finally
            {
                for (int i = propios.Count - 1; i >= 0; i--) propios[i]?.Dispose();
                propios.Clear();
                if (Raiz != null) Destruir(Raiz.gameObject);
                Raiz = null;
                Director = null;
            }
        }

        protected virtual void AlIniciar() { }
        protected virtual void AlTick(float dt) { }
        protected virtual void AlApagar() { }

        protected void ContarDisparo() => Disparos++;

        // Suscripcion al EventBus del juego; se suelta sola al apagar.
        protected void Escuchar<T>(Action<T> manejador) => propios.Add(EventBus.Instance.Subscribe(manejador));

        // Pools, sellos y demas: se liberan solos al apagar.
        protected T Propio<T>(T recurso) where T : IDisposable
        {
            propios.Add(recurso);
            return recurso;
        }

        protected bool EnRango(Vector3 punto) => PresupuestoDeEfectos.EnRango(punto, Tope.Distancia);

        internal static void Destruir(UnityEngine.Object objeto)
        {
            if (objeto == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(objeto);
            else UnityEngine.Object.DestroyImmediate(objeto);
        }
    }
}
