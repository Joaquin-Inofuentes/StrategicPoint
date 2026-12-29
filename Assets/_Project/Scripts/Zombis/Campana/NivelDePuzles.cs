using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SP.Zombis
{
    // Capitulo armado como una cadena de puzles del kit: refugio inicial, etapas (cada una con su puzle y punto de control) y refugio final.
    public abstract partial class NivelDePuzles : NivelZombi
    {
        public const float SegundosEntreOlas = 9f;

        public sealed class Etapa
        {
            public FaseDelNivel Fase;
            public Puzle Puzle;
            public string Objetivo;
            public Action AlEntrar, AlResolver;
        }

        [Header("Capitulo (lo arma el builder)")]
        public Transform[] Controles;   // punto de control al terminar cada etapa

        public readonly List<Etapa> Etapas = new List<Etapa>();
        public int EtapaActual { get; private set; }
        public float TiempoEnLaEtapa { get; private set; }
        public int PuntoDeControl { get; private set; }   // etapas ya superadas
        float proximaOla;

        public Etapa Actual => Fase != FaseDelNivel.Refugio && EtapaActual < Etapas.Count && Fase == Etapas[EtapaActual].Fase ? Etapas[EtapaActual] : null;

        protected abstract void ArmarEtapas(System.Random azar);
        protected abstract string TextoDelRefugioFinal { get; }
        // Cambios de escenario de una etapa ya superada (porton arriba, sotano seco) y vuelta atras.
        protected virtual void RestaurarEscenario() { }

        protected void Sumar(FaseDelNivel fase, Puzle puzle, string objetivo, Action alEntrar = null, Action alResolver = null) =>
            Etapas.Add(new Etapa { Fase = fase, Puzle = puzle, Objetivo = objetivo, AlEntrar = alEntrar, AlResolver = alResolver });

        protected override void PrepararCapitulo(System.Random azar)
        {
            Etapas.Clear(); EtapaActual = 0; PuntoDeControl = 0;
            ArmarEtapas(azar);
        }

        protected override void CrearUsables()
        {
            Usables.Clear();
            Usables.Add(new Usable
            {
                Donde = () => PuertaInicio.transform.position, Radio = 2.4f,
                Disponible = s => Fase == FaseDelNivel.Refugio,
                Texto = s => "[E] Abrir la puerta y salir",
                Accion = s => { Abrir(PuertaInicio, true); EntrarEnEtapa(0); }
            });
            for (int i = 0; i < Etapas.Count; i++)
            {
                int k = i;
                Etapas[i].Puzle.Usables(Usables, () => Actual != null && EtapaActual == k);
            }
            CrearUsablesComunes();
            CrearBotonDeCierre();
        }

        void EntrarEnEtapa(int k)
        {
            EtapaActual = k; TiempoEnLaEtapa = 0f; proximaOla = 2f;
            if (k >= Etapas.Count) { Abrir(PuertaRefugio, true); Cambiar(FaseDelNivel.Refugiarse); Avisar("¡El refugio esta abierto! Adentro"); return; }
            Cambiar(Etapas[k].Fase);
            Etapas[k].AlEntrar?.Invoke();
        }

        protected override void AvanzarFase(float dt)
        {
            var e = Actual;
            if (e == null) return;
            bool habiaPista = HayPista;
            TiempoEnLaEtapa += dt;
            e.Puzle.Paso(Supervivientes, dt);
            if (!habiaPista && HayPista) Avisar("PISTA: " + TextoDePista);
            if (e.Fase == FaseDelNivel.Alarma && !e.Puzle.Resuelto)
            {
                proximaOla -= dt;
                if (proximaOla <= 0f) { Director.Horda(8); proximaOla = SegundosEntreOlas; }
            }
            if (!e.Puzle.Resuelto) return;
            e.AlResolver?.Invoke();
            PuntoDeControl = EtapaActual + 1;
            EntrarEnEtapa(EtapaActual + 1);
        }

        public override bool HayPista => Actual != null && TiempoEnLaEtapa >= SegundosDePista && Actual.Puzle.Pista.Length > 0;
        public override string TextoDePista => Actual != null ? Actual.Puzle.Pista : "";

        public override float Progreso(int jugador)
        {
            float p = Actual != null ? Actual.Puzle.Progreso(jugador) : 0f;
            // El puesto de "dos a la vez" no usa el contador del Usable.
            return Actual != null && Actual.Puzle is PuzleDosALaVez ? p : base.Progreso(jugador);
        }

        public override string TextoDelObjetivo()
        {
            if (Fase == FaseDelNivel.Refugio) return "Abrí la puerta del refugio";
            if (Fase == FaseDelNivel.Refugiarse) return TextoDelRefugioFinal;
            var e = Actual;
            return e == null ? "" : e.Objetivo + " " + e.Puzle.Estado;
        }

        public override bool Objetivo(SupervivienteZombi quien, out Vector3 destino, out bool usar, out float radio, out bool sostener, out Vector3 mira)
        {
            var e = Actual;
            if (e == null) return base.Objetivo(quien, out destino, out usar, out radio, out sostener, out mira);
            mira = quien.transform.position + quien.transform.forward;
            destino = quien.transform.position; usar = false; radio = 1.3f; sostener = false;
            if (HayMuertos() && Vector3.Distance(quien.transform.position, Rescate.position) < 25f) { destino = Rescate.position; usar = sostener = true; return true; }
            // Esperar al grupo en el camino (no al que fue a otro puesto, ni a otra persona: esa va por donde quiere).
            foreach (var s in Supervivientes)
                if (s.EnPie && s != quien && !Puzle.EsDeOtraPersona(s) && !ObjetivoDeAyudante(s, out _, out _, out _) && Vector3.Distance(s.transform.position, quien.transform.position) > 14f) return false;
            if (!e.Puzle.ParaElLider(quien, out var p)) return false;
            destino = p.Destino; usar = p.Usar; radio = p.Radio; sostener = p.Sostener; mira = p.Mira;
            return true;
        }

        public override bool ObjetivoDeAyudante(SupervivienteZombi quien, out Vector3 destino, out float radio, out Vector3 mira)
        {
            destino = mira = default; radio = 0f;
            var e = Actual;
            if (e == null || !e.Puzle.ParaAyudante(quien, Supervivientes, out var p)) return false;
            destino = p.Destino; radio = p.Radio; mira = p.Mira;
            return true;
        }

        // Salta el puzle en curso (pruebas); desde el refugio, ademas, abre la puerta.
        public override void ForzarPuzle()
        {
            if (Fase == FaseDelNivel.Refugio) { Abrir(PuertaInicio, true); EntrarEnEtapa(0); }
            var e = Actual;
            if (e == null) return;
            e.Puzle.Forzar();
            AvanzarFase(0f);
        }

        public override void VolverAlPuntoDeControl()
        {
            int k = PuntoDeControl;
            ReponerGrupo(k > 0 ? Controles[k - 1].position : Salidas[0].position, k > 0);
            for (int i = k; i < Etapas.Count; i++) Etapas[i].Puzle.Reiniciar();
            Abrir(PuertaRefugio, false);
            RestaurarEscenario();
            if (k > 0) { EntrarEnEtapa(k); return; }
            Abrir(PuertaInicio, false);
            Cambiar(FaseDelNivel.Refugio);
            Empezar();
        }

        // ------------------------------------------------------------ cinematicas y capturas
        protected void Caminar(int quien, Vector3 desde, Vector3 hasta, float k)
        {
            float a = Mathf.Clamp01(k);
            Actor(quien, Vector3.Lerp(desde, hasta, a), null);
        }

        readonly List<Infectado> actores = new List<Infectado>();

        // Infectado que solo actua en una cinematica (no esta en la horda ni ataca).
        protected T Figurante<T>(string nombre, Vector3 p) where T : Infectado
        {
            foreach (var a in actores) if (a.name == nombre) return (T)a;
            var i = Infectado.Crear<T>(transform, 900 + actores.Count, nombre);
            i.Aparecer(p);
            actores.Add(i);
            return i;
        }

        public override void FinDeCinematica(bool final)
        {
            foreach (var a in actores) { a.Retirar(); if (Application.isPlaying) Destroy(a.gameObject); else DestroyImmediate(a.gameObject); }
            actores.Clear();
            if (final) return;
            for (int i = 0; i < 4; i++) { Supervivientes[i].Teletransportar(Salidas[i].position); Supervivientes[i].transform.rotation = Quaternion.identity; }
        }

        // Nombre de la captura que la partida automatica deberia sacar ahora (null si ninguna).
        public virtual string FotoSugerida(JuegoZombi juego, float enFase)
        {
            var yo = juego.Yo;
            foreach (var x in Especiales)
            {
                if (!x.Salud.IsAlive || !(x is InfectadoZancudo || x is InfectadoOdre)) continue;
                Vector3 v = x.transform.position - yo.transform.position;
                if (v.magnitude < 13f && Vector3.Angle(juego.Camara.transform.forward, v) < 25f && Vision.Libre(juego.Camara.transform.position, x.transform.position + Vector3.up))
                    return x is InfectadoZancudo ? "especial_zancudo" : "especial_odre";
            }
            if (Fase == FaseDelNivel.Refugio) return enFase > 0.4f ? "2_refugio" : null;
            if (Fase == FaseDelNivel.Refugiarse) return EnElRefugio(yo.transform.position) && enFase > 1f ? "7_refugio_final" : null;
            var e = Actual;
            if (e == null) return null;
            string nombre = (EtapaActual + 3) + "_" + e.Puzle.GetType().Name.Substring("Puzle".Length).ToLowerInvariant();
            switch (e.Puzle)
            {
                case PuzleDosALaVez d: return d.Giro > 0.8f ? nombre : null;
                case PuzleZona z: return z.Avance > 14f ? nombre : null;
                case PuzleCodigo c: return c.Puesto[0] == c.Solucion[0] && c.Puesto[1] == c.Solucion[1] ? nombre : null;
                case PuzleValvulas v: return v.Puesta[0] == v.Solucion[0] && v.Puesta[1] == v.Solucion[1] ? nombre : null;
                default: return TiempoEnLaEtapa > 2f ? nombre : null;
            }
        }

        protected static void Escribir(TMP_Text t, string s) { if (t != null) t.text = s; }
    }
}
