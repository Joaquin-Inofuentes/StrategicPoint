using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Ai;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;

namespace SP.Vida.Tropa
{
    // Marca la clase de un tipo con el id de su ficha.
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class TipoDeTropaAttribute : Attribute
    {
        public readonly string Id;
        public TipoDeTropaAttribute(string id) => Id = id;
    }

    // Hechos propios de la tropa: siguen a los de DominioDeSoldado (bits 0..13).
    public static class HechosTropa
    {
        public const ulong Enemigo = Hechos.HayAmenaza;
        public const ulong EnRango = 1UL << 14;
        public const ulong MuyCerca = 1UL << 15;
        public const ulong Listo = 1UL << 16;          // habilidad sin enfriamiento
        public const ulong Desplegado = 1UL << 17;
        public const ulong AliadoHerido = 1UL << 18;
        public const ulong JuntoAlAliado = 1UL << 19;
        public const ulong Hecho = 1UL << 20;          // la habilidad ya se hizo
        public const ulong BajoFuego = 1UL << 21;
        public const ulong ConCarga = 1UL << 22;
        public const ulong EnPuesto = 1UL << 23;
        public const ulong Observado = 1UL << 24;
    }

    // Base de los soldados de la tropa: conducta que se engancha a AiBrain.Conducta. Cada tipo decide en Decidir() con su
    // propio dominio de acciones GOAP y declara el hecho de arena que solo el cumple.
    public abstract class SoldadoVida : IConductaDeIA, IConductaVida, IMedible
    {
        public SoldadoVivo Vivo { get; private set; }
        public Soldier Yo { get; private set; }
        public AiBrain Cerebro => Yo.Brain;
        public FichaDeSoldado Ficha { get; private set; }
        public ArmaDeTropa Arma { get; private set; }
        public float Reloj { get; private set; }
        public string Estado { get; protected set; } = "guardia";

        // ---------------------------------------------------------------- lo que define el tipo
        public virtual EspecDeArma Especificacion => EspecDeArma.Fusil;
        // Armas del juego (ranuras 1/2/3): las usa cuando lo maneja el jugador o cumple una orden.
        public virtual WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle, WeaponKind.Pistol };
        public virtual bool OcultaArmaDelJuego => false;
        protected abstract bool Decidir(float dt);
        public abstract HechoDeArena Hecho();

        public void Enganchar(SoldadoVivo vivo, Soldier yo, FichaDeSoldado ficha)
        {
            Vivo = vivo; Yo = yo; Ficha = ficha;
            Arma = new ArmaDeTropa(yo, Especificacion);
            Iniciar();
        }
        protected virtual void Iniciar() { }

        public bool Tick(float dt)
        {
            Reloj += dt;
            if (Yo == null || !Yo.Health.IsAlive) return false;
            if (!Cerebro.GoapPuedeDecidir) return false;
            return Decidir(dt);
        }

        public void Paso(float dt) => Tick(dt);

        public Vector3 Alerta { get; private set; }
        public float AlertaHasta { get; private set; } = -1f;
        public bool Alertado => Reloj < AlertaHasta;
        public float UltimoDano { get; private set; } = -99f;
        public bool BajoFuego => Reloj - UltimoDano < 3f;

        public virtual void Estimular(Estimulo que, Vector3 origen, float intensidad)
        {
            Alerta = origen; AlertaHasta = Reloj + 4f;
            if (que == Estimulo.Dano) UltimoDano = Reloj;
        }

        public virtual void AlRecibirDano(int cantidad, int atacante) => Estimular(Estimulo.Dano, Yo.transform.position, cantidad);
        public virtual void AlMorir() { }

        public float DistanciaDelPrimerDisparo { get; private set; } = -1f;
        public virtual void Medir(IDictionary<string, float> salida)
        {
            salida["disparos"] = Arma.Disparos;
            salida["proyectiles"] = Arma.Proyectiles;
            salida["alcance"] = DistanciaDelPrimerDisparo;
            salida["vida"] = Yo.Health.Current;
        }

        // ---------------------------------------------------------------- percepcion (sin asignaciones)
        public static bool Vivo_(Soldier s) => s != null && s.gameObject.activeInHierarchy && s.Health != null && s.Health.IsAlive;

        public float Distancia(Vector3 p) { var d = p - Yo.transform.position; d.y = 0f; return d.magnitude; }

        public bool Ve(Vector3 punto)
        {
            var ojo = Yo.transform.position + Vector3.up * 0.7f;
            var d = punto - ojo; float m = d.magnitude;
            if (m < 0.5f) return true;
            int n = Physics.RaycastNonAlloc(ojo, d / m, golpes, m - 0.3f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (golpes[i].collider.GetComponentInParent<Soldier>() == null) return false;
            return true;
        }
        static readonly RaycastHit[] golpes = new RaycastHit[12];

        public Soldier Enemigo(float maximo = 60f, float minimo = 0f, bool conVista = true)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = maximo;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || s.Encarcelado) continue;
                float d = Distancia(s.transform.position);
                if (d > d0 || d < minimo) continue;
                if (conVista && !Ve(s.transform.position + Vector3.up * 0.3f)) continue;
                mejor = s; d0 = d;
            }
            return mejor;
        }

        public int Enemigos(float radio)
        {
            var todos = ActorRegistry.All; int n = 0;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i].Team != Yo.Team && Distancia(todos[i].transform.position) <= radio) n++;
            return n;
        }

        public Soldier AliadoHerido(float radio, float vida01 = 0.9f)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float peor = vida01;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > radio) continue;
                float v = (float)s.Health.Current / Mathf.Max(1, s.Health.MaxHealth);
                if (v < peor) { peor = v; mejor = s; }
            }
            return mejor;
        }

        public Soldier AliadoCercano(float radio, Predicate<Soldier> filtro = null)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = radio;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || (filtro != null && !filtro(s))) continue;
                float d = Distancia(s.transform.position);
                if (d <= d0) { d0 = d; mejor = s; }
            }
            return mejor;
        }

        // ---------------------------------------------------------------- acciones
        public bool Ir(Vector3 destino, float umbral, float dt, bool correr = false)
        {
            destino.y = Yo.transform.position.y;
            if (Distancia(destino) <= umbral) { Yo.Motor.SetRunning(false); return true; }
            Yo.Motor.SetRunning(correr);
            var paso = Esquina(destino) - Yo.transform.position; paso.y = 0f;
            float dist = paso.magnitude;
            if (dist < 0.01f) return false;
            var u = paso / dist;
            Yo.Motor.Move(u * Mathf.Min(1f, dist / Mathf.Max(0.0001f, Yo.Motor.MoveSpeed * dt)), dt);
            Yo.Motor.LookTowards(Yo.transform.position + u, dt);
            return false;
        }

        // Camino propio sobre la malla (igual en edicion y en Play): devuelve la proxima esquina hacia el destino.
        NavMeshPath camino;
        readonly Vector3[] esquinas = new Vector3[8];
        Vector3 destinoCalculado;
        float proximoCalculo;
        int largoDeCamino;
        Vector3 Esquina(Vector3 destino)
        {
            if (camino == null) camino = new NavMeshPath();
            if (Reloj >= proximoCalculo || (destino - destinoCalculado).sqrMagnitude > 1f)
            {
                proximoCalculo = Reloj + 0.5f; destinoCalculado = destino; largoDeCamino = 0;
                var piso = Vector3.down * SoldierMotor.PivoteSobrePiso;
                if (NavMesh.CalculatePath(Yo.transform.position + piso, destino + piso, NavMesh.AllAreas, camino)) largoDeCamino = camino.GetCornersNonAlloc(esquinas);
            }
            for (int i = 1; i < largoDeCamino; i++)
                if (Distancia(esquinas[i]) > 0.4f) return esquinas[i];
            return destino;
        }

        public void Frenar() => Yo.Motor.SetRunning(false);
        public void Mirar(Vector3 p, float dt) => Yo.Motor.LookTowards(p, dt);
        public void Agacharse(bool si) { if (Yo.Motor.IsCrouching != si) Yo.Motor.SetCrouching(si); }
        public void Animar(string clip) => Vivo.Pedir(clip);
        public void Propio() => Vivo.Pedir(Ficha.ClipPropio);

        public Vector3 Boca => Yo.transform.position + Vector3.up * (Yo.Motor.IsCrouching ? 0.15f : 0.5f) + Yo.transform.forward * 0.65f;
        public static Vector3 Centro(Soldier s) => s.transform.position + Vector3.up * 0.2f;

        float apuntandoDesde = -1f, ultimoApunte = -9f;
        // Encara, anuncia (clip de ataque durante Ficha.Aviso) y dispara el arma propia. true = salio un disparo.
        public bool Disparar(Vector3 objetivo, float dt)
        {
            Mirar(objetivo, dt);
            if (Reloj - ultimoApunte > 0.5f) apuntandoDesde = Reloj;
            ultimoApunte = Reloj;
            Animar(Clips.Atacar);
            if (Reloj - apuntandoDesde < Ficha.Aviso) return false;
            var plano = objetivo - Yo.transform.position; plano.y = 0f;
            if (Vector3.Angle(Yo.transform.forward, plano) > 12f) return false;
            var boca = Boca;
            if (!Arma.TryFire(boca, Arma.Apuntar(boca, objetivo))) return false;
            if (DistanciaDelPrimerDisparo < 0f) DistanciaDelPrimerDisparo = Distancia(objetivo);
            return true;
        }
        public bool Disparar(Soldier blanco, float dt) => Disparar(Centro(blanco), dt);

        // Punto a 'metros' de 'desde' en la direccion de alejarse de 'de' (sobre la malla de navegacion si la hay).
        public Vector3 Lejos(Vector3 de, float metros)
        {
            var u = Yo.transform.position - de; u.y = 0f;
            u = u.sqrMagnitude > 0.01f ? u.normalized : -Yo.transform.forward;
            var p = Yo.transform.position + u * metros;
            return NavMesh.SamplePosition(p, out var h, 4f, NavMesh.AllAreas) ? new Vector3(h.position.x, Yo.transform.position.y, h.position.z) : p;
        }

        // ---------------------------------------------------------------- planificacion
        static readonly Planificador planificador = new Planificador(128);
        // Primer acto del plan mas barato desde 'hechos' hasta (mascara, valor) con el dominio del tipo. -1 = no hay plan o ya esta.
        protected static int Planear(AccionGoap[] acciones, ulong hechos, ulong mascara, ulong valor)
        {
            planificador.Empezar(hechos, new MetaGoap("meta", mascara, valor), acciones);
            while (planificador.Avanzar(64) == Busqueda.EnCurso) { }
            return planificador.Estado == Busqueda.Exito && planificador.LargoDelPlan > 0 ? planificador.AccionDelPlan(0) : -1;
        }
        protected static AccionGoap Acto(string nombre, float costo) => new AccionGoap(nombre, costo);
    }
}
