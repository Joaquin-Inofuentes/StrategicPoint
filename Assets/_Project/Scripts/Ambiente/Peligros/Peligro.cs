using System.Collections.Generic;
using UnityEngine;
using SP.Combat;

namespace SP.Ambiente
{
    // Base de las mecanicas de ambiente. Se colocan en cualquier nivel agregando el componente: avanzan solas en Play; con
    // Manual = true las mueve el nivel (o una prueba) con Paso(dt). El dano y los empujones los decide solo quien tiene la autoridad.
    public abstract class Peligro : MonoBehaviour
    {
        public static readonly List<Peligro> Activos = new List<Peligro>();
        public bool Manual;
        public const int SinAtacante = -1;

        protected bool armado;
        protected readonly List<Health> alcanzados = new List<Health>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Activos.Clear();

        protected virtual void OnEnable() { if (!Activos.Contains(this)) Activos.Add(this); }
        protected virtual void OnDisable() => Activos.Remove(this);
        protected virtual void Start() => Asegurar();
        protected virtual void Update() { if (!Manual) Paso(Time.deltaTime); }

        public void Asegurar()
        {
            if (armado) return;
            armado = true;
            if (!Activos.Contains(this)) Activos.Add(this);
            Armar();
        }

        public void Paso(float dt) { Asegurar(); if (dt > 0f) Avanzar(dt); }

        protected abstract void Armar();
        protected abstract void Avanzar(float dt);
        public virtual Vector3 VientoEn(Vector3 posicion) => Vector3.zero;   // m/s del aire en ese punto
        public virtual string Aviso(Vector3 posicion) => null;              // texto para el HUD
        public virtual float OidoEn(Vector3 posicion) => 1f;                // cuanto del alcance del oido queda (1 = todo)

        public static float FactorDeOido(Vector3 posicion)
        {
            float f = 1f;
            for (int i = 0; i < Activos.Count; i++) if (Activos[i] != null) f = Mathf.Min(f, Activos[i].OidoEn(posicion));
            return f;
        }

        protected static void Danar(Health h, int cuanto, int atacante = SinAtacante)
        {
            if (cuanto > 0 && SP.Red.Sesion.TengoAutoridad) h.TakeDamage(cuanto, atacante);
        }
    }

    // Viento total de los peligros activos. Las balas (SP.Combat.Projectile y las de la demo) se desvian con esto.
    public static class Viento
    {
        public const float DerivaPorMs = 9f;   // aceleracion lateral de una bala (m/s2) por cada m/s de viento

        public static Vector3 En(Vector3 posicion)
        {
            var v = Vector3.zero;
            for (int i = 0; i < Peligro.Activos.Count; i++) if (Peligro.Activos[i] != null) v += Peligro.Activos[i].VientoEn(posicion);
            return v;
        }

        public const float DerivaDeGranadaPorMs = 0.3f;   // una granada es pesada: m/s2 por cada m/s de viento
        public static Vector3 DerivaDeGranada(Vector3 posicion) => Peligro.Activos.Count == 0 ? Vector3.zero : En(posicion) * DerivaDeGranadaPorMs;

        public const float VelocidadDeTiro = 130f, DistanciaDeReferencia = 25f;

        // Disparos instantaneos (rayo): no hay vuelo que curvar, se corre la direccion lo que una bala de 130 m/s se habria
        // desviado a 25 m. Sin viento devuelve la direccion tal cual.
        public static Vector3 DesviarTiro(Vector3 origen, Vector3 direccion)
        {
            var deriva = DerivaDeBala(origen);
            if (deriva == Vector3.zero) return direccion;
            float t = DistanciaDeReferencia / VelocidadDeTiro;
            var lateral = Vector3.ProjectOnPlane(deriva, direccion) * (0.5f * t * t);
            return (direccion * DistanciaDeReferencia + lateral).normalized;
        }

        public static Vector3 DerivaDeBala(Vector3 posicion) => Peligro.Activos.Count == 0 ? Vector3.zero : En(posicion) * DerivaPorMs;
    }
}
