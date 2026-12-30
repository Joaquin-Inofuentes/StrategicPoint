using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Red;

namespace SP.Zombis
{
    // Lo que tiene que hacer un bot con un puzle: ir a 'Destino' y, ya a menos de 'Radio', usar (pulsando o manteniendo) mirando 'Mira'.
    public struct PasoDeBot
    {
        public Vector3 Destino, Mira;
        public float Radio;
        public bool Usar, Sostener;

        // Se para 'separacion' metros por delante de la cosa (del lado al que mira su -Z).
        public static PasoDeBot Frente(Transform cosa, bool sostener = false, float separacion = 0.9f) =>
            new PasoDeBot { Destino = cosa.position - cosa.forward * separacion, Mira = cosa.position, Radio = 0.45f, Usar = true, Sostener = sostener };
    }

    // Pieza de puzle reutilizable. El estado lo decide quien tiene la autoridad (el nivel); todo puzle se puede resolver con una sola
    // persona y bots, da una pista y se puede forzar en pruebas.
    public abstract partial class Puzle
    {
        public bool Resuelto { get; private set; }
        public Action AlResolver;
        public virtual string Estado => "";   // se agrega al objetivo del HUD
        public virtual string Pista => "";

        public virtual void Usables(List<Usable> lista, Func<bool> activo) { }
        public virtual void Paso(IReadOnlyList<SupervivienteZombi> equipo, float dt) { }
        public virtual bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso) { paso = default; return false; }
        public virtual bool ParaAyudante(SupervivienteZombi quien, IReadOnlyList<SupervivienteZombi> equipo, out PasoDeBot paso) { paso = default; return false; }
        public virtual float Progreso(int jugador) => 0f;
        public virtual void Reiniciar() => Resuelto = false;
        public virtual void Forzar() => Resolver();

        protected void Resolver()
        {
            if (Resuelto) return;
            Resuelto = true;
            AlResolver?.Invoke();
        }

        protected static float Plano(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }

        public static bool EsDeOtraPersona(SupervivienteZombi s) => CampanaEnRed.EsDeOtroJugador(s.Cuerpo);

        // Quien cubre el otro puesto: el primero en pie que no guia, y antes un companero de la IA que otra persona. Si le tocaba a tu
        // amigo y el amigo estaba en otra cosa, nadie lo hacia. El puesto sigue abierto para el que lo quiera tomar.
        public static SupervivienteZombi Ayudante(SupervivienteZombi lider, IReadOnlyList<SupervivienteZombi> equipo, Func<SupervivienteZombi, bool> esPersona = null)
        {
            SupervivienteZombi persona = null;
            foreach (var s in equipo)
            {
                if (s == lider || !s.EnPie) continue;
                if (!(esPersona ?? EsDeOtraPersona)(s)) return s;
                if (persona == null) persona = s;
            }
            return persona;
        }

        protected static SupervivienteZombi PrimeroEnPie(IReadOnlyList<SupervivienteZombi> equipo)
        {
            foreach (var s in equipo) if (s.EnPie) return s;
            return null;
        }
    }

    // Palanca: se baja manteniendo [Usar]. 'Puede' decide si al bajarla resuelve o falla.
    public sealed partial class PuzlePalanca : Puzle
    {
        readonly Transform palanca;
        readonly string texto;
        public Func<bool> Puede = () => true;
        public Action AlFallar;

        public PuzlePalanca(Transform palanca, string texto) { this.palanca = palanca; this.texto = texto; }

        public override void Usables(List<Usable> lista, Func<bool> activo) => lista.Add(new Usable
        {
            Donde = () => palanca.position, Radio = 1.7f, Sostener = 1f,
            Disponible = s => activo() && !Resuelto,
            Texto = s => "Mantené [E] para " + texto,
            Accion = s => Bajar()
        });

        public bool Bajar()
        {
            if (Puede()) { Resolver(); return true; }
            AlFallar?.Invoke();
            return false;
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso) { paso = PasoDeBot.Frente(palanca, true); return !Resuelto; }
    }

    // Recoger: juntar varias cosas sueltas por el mapa (llaves, fusibles, planos).
    public sealed partial class PuzleRecoger : Puzle
    {
        readonly Transform[] cosas;
        readonly string nombre;
        public readonly bool[] Tomada;
        public Action<int> AlTomar;

        public PuzleRecoger(Transform[] cosas, string nombre) { this.cosas = cosas; this.nombre = nombre; Tomada = new bool[cosas.Length]; }

        public int Juntadas { get { int n = 0; foreach (var t in Tomada) if (t) n++; return n; } }
        public override string Estado => $"({Juntadas}/{cosas.Length})";

        public override void Usables(List<Usable> lista, Func<bool> activo)
        {
            for (int i = 0; i < cosas.Length; i++)
            {
                int k = i;
                lista.Add(new Usable
                {
                    Donde = () => cosas[k].position,
                    Disponible = s => activo() && !Tomada[k],
                    Texto = s => "[E] Juntar " + nombre,
                    Accion = s => Tomar(k)
                });
            }
        }

        public void Tomar(int k)
        {
            if (Tomada[k]) return;
            Tomada[k] = true; cosas[k].gameObject.SetActive(false);
            AlTomar?.Invoke(k);
            if (Juntadas == cosas.Length) Resolver();
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            for (int i = 0; i < cosas.Length; i++)
                if (!Tomada[i]) { paso = new PasoDeBot { Destino = cosas[i].position, Mira = cosas[i].position, Radio = 1.3f, Usar = true }; return true; }
            paso = default;
            return false;
        }

        public override void Reiniciar()
        {
            base.Reiniciar();
            for (int i = 0; i < cosas.Length; i++) { Tomada[i] = false; cosas[i].gameObject.SetActive(true); }
        }

        public override void Forzar() { for (int i = 0; i < cosas.Length; i++) Tomar(i); }
    }

    // Codigo: varias ruedas de 0 a 9; las cifras estan escritas en partes repartidos. Leer un parte la anota en pantalla para todos.
    public sealed partial class PuzleCodigo : Puzle
    {
        public readonly int[] Solucion, Puesto, Orden;
        public readonly bool[] Leida;
        readonly Transform[] ruedas, partes;
        public Action<int> AlLeer, AlGirar;

        public PuzleCodigo(Transform[] ruedas, Transform[] partes, System.Random azar)
        {
            this.ruedas = ruedas; this.partes = partes;
            Solucion = new int[ruedas.Length]; Puesto = new int[ruedas.Length]; Leida = new bool[ruedas.Length]; Orden = new int[ruedas.Length];
            for (int i = 0; i < Solucion.Length; i++) Solucion[i] = 1 + azar.Next(8);
        }

        public string Anotado
        {
            get
            {
                var s = "";
                for (int i = 0; i < Solucion.Length; i++) s += (i > 0 ? " · " : "") + (Leida[i] ? Solucion[i].ToString() : "_");
                return s;
            }
        }
        public override string Estado => "(clave anotada: " + Anotado + ")";
        public override string Pista { get { var s = "la clave es"; foreach (var d in Solucion) s += " " + d; return s; } }

        public override void Usables(List<Usable> lista, Func<bool> activo)
        {
            for (int i = 0; i < ruedas.Length; i++)
            {
                int k = i;
                lista.Add(new Usable
                {
                    Donde = () => partes[k].position, Radio = 1.9f,
                    Disponible = s => activo() && !Leida[k],
                    Texto = s => $"[E] Leer el parte {k + 1}",
                    Accion = s => Leer(k)
                });
                lista.Add(new Usable
                {
                    Donde = () => ruedas[k].position, Radio = 1.4f,
                    Disponible = s => activo() && !Resuelto,
                    Texto = s => $"[E] Rueda {k + 1}: {Puesto[k]}",
                    Accion = s => Girar(k)
                });
            }
        }

        public void Leer(int k) { Leida[k] = true; AlLeer?.Invoke(k); }

        public void Girar(int k)
        {
            Puesto[k] = (Puesto[k] + 1) % 10;
            AlGirar?.Invoke(k);
            for (int i = 0; i < Solucion.Length; i++) if (Puesto[i] != Solucion[i]) return;
            Resolver();
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            for (int i = 0; i < partes.Length; i++)
                if (!Leida[i]) { paso = new PasoDeBot { Destino = partes[i].position - partes[i].forward * 0.9f, Mira = partes[i].position, Radio = 0.6f, Usar = true }; return true; }
            for (int i = 0; i < ruedas.Length; i++)
                if (Puesto[i] != Solucion[i]) { paso = PasoDeBot.Frente(ruedas[i], false, 0.8f); paso.Radio = 0.25f; return true; }
            paso = default;
            return false;
        }

        public override void Reiniciar()
        {
            base.Reiniciar();
            for (int i = 0; i < Puesto.Length; i++) { Puesto[i] = 0; Leida[i] = false; AlGirar?.Invoke(i); }
        }

        public override void Forzar() { for (int i = 0; i < Puesto.Length; i++) { Puesto[i] = Solucion[i]; Leida[i] = true; AlGirar?.Invoke(i); } Resolver(); }
    }

    // Dos a la vez: dos puestos separados hay que sostenerlos al mismo tiempo. Con una sola persona, un bot va al otro.
    public sealed partial class PuzleDosALaVez : Puzle
    {
        public const float Segundos = 2f, Alcance = 1.8f;
        readonly Transform[] puestos;
        readonly bool[] sostiene = new bool[IdsDeJugador.Maximo];
        readonly bool[] ocupado = new bool[2];
        readonly string que;
        public float Giro { get; private set; }
        public Action<float> AlGirar;

        public PuzleDosALaVez(Transform a, Transform b, string que) { puestos = new[] { a, b }; this.que = que; }

        public override string Pista => "las dos llaves se giran juntas: uno en cada garita";
        public override string Estado => ocupado[0] != ocupado[1] ? "(falta el otro puesto)" : "";

        public override void Usables(List<Usable> lista, Func<bool> activo)
        {
            foreach (var p in puestos)
            {
                var t = p;
                lista.Add(new Usable
                {
                    Donde = () => t.position, Radio = Alcance, Sostener = 999f,
                    Disponible = s => activo() && !Resuelto,
                    Texto = s => "Mantené [E] para " + que + (ocupado[0] != ocupado[1] ? " (falta el otro)" : " (a la vez que en la otra garita)"),
                    Accion = s => { }
                });
            }
        }

        public override void Paso(IReadOnlyList<SupervivienteZombi> equipo, float dt)
        {
            if (Resuelto) return;
            ocupado[0] = ocupado[1] = false;
            for (int i = 0; i < equipo.Count; i++)
            {
                var s = equipo[i];
                sostiene[s.Jugador] = false;
                if (!s.EnPie || s.AgarradoPor != null || !Sesion.Actual.TryComando(s.Jugador, out var c) || !c.Usar) continue;
                for (int k = 0; k < 2; k++)
                    if (Plano(s.transform.position, puestos[k].position) <= Alcance) { ocupado[k] = true; sostiene[s.Jugador] = true; }
            }
            Giro = ocupado[0] && ocupado[1] ? Giro + dt : Mathf.Max(0f, Giro - dt * 2f);
            AlGirar?.Invoke(Mathf.Clamp01(Giro / Segundos));
            if (Giro >= Segundos) Resolver();
        }

        public override float Progreso(int jugador) => sostiene[jugador] ? Mathf.Max(0.02f, Giro / Segundos) : 0f;

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso) { paso = PasoDeBot.Frente(puestos[0], true); return !Resuelto; }

        // El ayudante es uno solo. Va al puesto mas lejos del lider.
        public override bool ParaAyudante(SupervivienteZombi quien, IReadOnlyList<SupervivienteZombi> equipo, out PasoDeBot paso)
        {
            paso = default;
            if (Resuelto) return false;
            var lider = PrimeroEnPie(equipo);
            if (lider == null || quien != Ayudante(lider, equipo)) return false;
            int k = Plano(lider.transform.position, puestos[0].position) > Plano(lider.transform.position, puestos[1].position) ? 0 : 1;
            paso = PasoDeBot.Frente(puestos[k], true);
            return true;
        }

        public override void Reiniciar() { base.Reiniciar(); Giro = 0f; ocupado[0] = ocupado[1] = false; AlGirar?.Invoke(0f); }
    }

    // Valvulas: cada una tiene cuatro posiciones (cuartos de vuelta). El plano dice cual va; al arrancar la bomba se comprueba.
    public sealed partial class PuzleValvulas : Puzle
    {
        public static readonly string[] Posiciones = { "ARRIBA", "DERECHA", "ABAJO", "IZQUIERDA" };
        public readonly int[] Solucion, Puesta;
        readonly Transform[] valvulas;
        public readonly PuzlePalanca Bomba;
        public Action<int> AlGirar;

        public PuzleValvulas(Transform[] valvulas, Transform bomba, System.Random azar)
        {
            this.valvulas = valvulas;
            Solucion = new int[valvulas.Length]; Puesta = new int[valvulas.Length];
            for (int i = 0; i < Solucion.Length; i++) Solucion[i] = 1 + azar.Next(3);
            Bomba = new PuzlePalanca(bomba, "arrancar la bomba") { Puede = Correctas };
            Bomba.AlResolver = Resolver;
        }

        public bool Correctas()
        {
            for (int i = 0; i < Solucion.Length; i++) if (Puesta[i] != Solucion[i]) return false;
            return true;
        }

        public override string Pista
        {
            get
            {
                var s = "";
                for (int i = 0; i < Solucion.Length; i++) s += (i > 0 ? " · " : "") + "V" + (i + 1) + " " + Posiciones[Solucion[i]];
                return s;
            }
        }

        public override void Usables(List<Usable> lista, Func<bool> activo)
        {
            for (int i = 0; i < valvulas.Length; i++)
            {
                int k = i;
                lista.Add(new Usable
                {
                    Donde = () => valvulas[k].position, Radio = 1.6f,
                    Disponible = s => activo() && !Resuelto,
                    Texto = s => $"[E] Valvula {k + 1}: {Posiciones[Puesta[k]]}",
                    Accion = s => Girar(k)
                });
            }
            Bomba.Usables(lista, activo);
        }

        public void Girar(int k) { Puesta[k] = (Puesta[k] + 1) % 4; AlGirar?.Invoke(k); }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            for (int i = 0; i < valvulas.Length; i++)
                if (Puesta[i] != Solucion[i]) { paso = PasoDeBot.Frente(valvulas[i]); paso.Radio = 0.3f; return true; }
            return Bomba.ParaElLider(lider, out paso);
        }

        public override void Reiniciar()
        {
            base.Reiniciar(); Bomba.Reiniciar();
            for (int i = 0; i < Puesta.Length; i++) { Puesta[i] = 0; AlGirar?.Invoke(i); }
        }

        public override void Forzar() { for (int i = 0; i < Puesta.Length; i++) { Puesta[i] = Solucion[i]; AlGirar?.Invoke(i); } Bomba.Bajar(); }
    }

    // Zona a defender: el mecanismo avanza solo mientras haya alguien en pie adentro.
    public sealed partial class PuzleZona : Puzle
    {
        readonly Transform centro;
        readonly float radio, duracion;
        public float Avance { get; private set; }
        public bool Defendida { get; private set; }
        public Action<float> AlAvanzar;

        public PuzleZona(Transform centro, float radio, float segundos) { this.centro = centro; this.radio = radio; duracion = segundos; }

        public override string Estado => Defendida ? $"({Mathf.CeilToInt(duracion - Avance)} s)" : "(DETENIDO: volvé a la zona)";

        public override void Paso(IReadOnlyList<SupervivienteZombi> equipo, float dt)
        {
            if (Resuelto) return;
            Defendida = false;
            foreach (var s in equipo) if (s.EnPie && Plano(s.transform.position, centro.position) <= radio) Defendida = true;
            if (!Defendida) return;
            Avance += dt;
            AlAvanzar?.Invoke(Mathf.Clamp01(Avance / duracion));
            if (Avance >= duracion) Resolver();
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            paso = new PasoDeBot { Destino = centro.position, Mira = centro.position, Radio = radio * 0.4f };
            return !Resuelto;
        }

        public override void Reiniciar() { base.Reiniciar(); Avance = 0f; AlAvanzar?.Invoke(0f); }
        public override void Forzar() { Avance = duracion; AlAvanzar?.Invoke(1f); Resolver(); }
    }
}
