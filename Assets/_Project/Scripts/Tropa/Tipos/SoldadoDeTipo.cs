using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Presentation;

namespace SP.Tropa.Tipos
{
    // Pone sobre un soldado comun lo que lo hace de un tipo: conducta, arma y equipo colgado de sus huesos. El cuerpo y las animaciones
    // son los originales. El componente queda en el cuerpo y se reusa con el (ReservaDeSoldados): no se crea ni se destruye por tipo.
    public sealed class SoldadoDeTipo : MonoBehaviour
    {
        public static readonly List<SoldadoDeTipo> Activos = new List<SoldadoDeTipo>(64);

        public Soldier Yo { get; private set; }
        public ConductaDeTipo Conducta { get; private set; }
        public EquipoDeTropa Equipo { get; private set; }
        public GestoDeTropa Gesto { get; private set; }

        SoldierAnimatorDriver animacion;
        SoldierMeleeAnim cuchillo;
        IDisposable suscripcion;
        GestoDeTropa pedido;
        float reloj, pedidoHasta, proximoTajo;
        bool agachadoPorGesto, caido;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Activos.Clear();

        public static SoldadoDeTipo De(Soldier s) => s != null && s.TryGetComponent<SoldadoDeTipo>(out var v) && v.Conducta != null ? v : null;

        // Lo llama FabricaDeSoldados al equipar. Una clase comun no lleva nada de esto.
        public static void Poner(Soldier s, FichaDeTropa ficha)
        {
            var tiene = s.TryGetComponent<SoldadoDeTipo>(out var v);
            if (tiene) v.Soltar();
            if (ficha.Tipo == null) return;
            if (!tiene) v = s.gameObject.AddComponent<SoldadoDeTipo>();
            v.Empezar(s, ficha);
        }

        public static void Quitar(Soldier s) { if (s != null && s.TryGetComponent<SoldadoDeTipo>(out var v)) v.Soltar(); }

        void Empezar(Soldier s, FichaDeTropa ficha)
        {
            Yo = s;
            if (Equipo == null) Equipo = new EquipoDeTropa(GetComponentInChildren<Animator>(true));
            Equipo.Vestir(ficha.Clase);
            // En red las decisiones viajan por el arma comun del soldado: ahi el tipo conserva numeros, armas y equipo, no la conducta.
            if (SP.Red.Sesion.EnRed || s.Brain == null) return;
            if (animacion == null) animacion = GetComponent<SoldierAnimatorDriver>();
            if (cuchillo == null) cuchillo = GetComponent<SoldierMeleeAnim>();
            reloj = pedidoHasta = proximoTajo = 0f; pedido = Gesto = GestoDeTropa.Ninguno; agachadoPorGesto = caido = false;
            Conducta = RepartoDeTipos.Sacar(ficha.Clase);
            Conducta.Enganchar(this, s, ficha);
            s.Brain.Conducta = Conducta;
            if (suscripcion == null) suscripcion = EventBus.Instance.Subscribe<DamageTakenEvent>(AlDano);
            if (!Activos.Contains(this)) Activos.Add(this);
        }

        public void Soltar()
        {
            Activos.Remove(this);
            Equipo?.Vestir(ClaseDeTropa.SinDefinir);
            if (Conducta == null) return;
            var c = Conducta;
            c.AlSoltar();
            ObrasDeTropa.Cerrar(c);
            Conducta = null;
            if (Yo.Brain != null && ReferenceEquals(Yo.Brain.Conducta, c)) Yo.Brain.Conducta = null;
            ObrasDeTropa.Olvidar(Yo);
            RepartoDeTipos.Guardar(c);
        }

        void OnEnable() { if (Conducta != null && !Activos.Contains(this)) Activos.Add(this); }
        void OnDisable() => Activos.Remove(this);
        void OnDestroy() { if (Conducta != null) ObrasDeTropa.Cerrar(Conducta); suscripcion?.Dispose(); suscripcion = null; Activos.Remove(this); }

        void AlDano(DamageTakenEvent e)
        {
            if (Conducta != null && Yo != null && e.TargetId == Yo.Id) Conducta.AlRecibirDano(e.Amount, e.AttackerId);
        }

        // La conducta pide un gesto del soldado original; vale mientras lo siga pidiendo.
        public void Pedir(GestoDeTropa g) { pedido = g; pedidoHasta = reloj + 0.2f; }

        // Lo llama ObrasDeTropa.Tick (camino unico de simulacion: juego y pruebas).
        internal void Paso(float dt)
        {
            reloj += dt;
            Conducta.Arma.FactorDeDispersion = ObrasDeTropa.FactorDeDispersion(Yo);
            Conducta.Arma.Tick(dt);
            if (!Yo.Health.IsAlive)
            {
                if (!caido) { caido = true; Conducta.AlMorir(); }
                Gesto = GestoDeTropa.Ninguno;
                return;
            }
            caido = false;
            Gesto = reloj < pedidoHasta ? pedido : GestoDeTropa.Ninguno;
            bool agachar = Gesto == GestoDeTropa.Arrodillarse;
            if (agachar != agachadoPorGesto) { agachadoPorGesto = agachar; Conducta.Agacharse(agachar); }
            if (Gesto == GestoDeTropa.Apuntar && animacion != null) animacion.SostenerApunte();
            else if (Gesto == GestoDeTropa.Tajar && cuchillo != null && reloj >= proximoTajo) { proximoTajo = reloj + 1.1f; cuchillo.Iniciar(); }
        }
    }
}
